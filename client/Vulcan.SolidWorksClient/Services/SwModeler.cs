using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using Vulcan.SolidWorksClient.Models;
using Vulcan.SolidWorksClient.Services;

namespace Vulcan.SolidWorksClient.Services
{
    public partial class SwModeler : IFeatureBackend, IModelingBackend
    {
        private readonly ISldWorks _swApp;
        private ModelDoc2 _activeModel;
        private SketchManager _sketchManager => _activeModel?.SketchManager;

        // 基体尺寸缓存
        private double _baseLengthMm = 0;
        private double _baseWidthMm = 0;
        private int _currentFeatureIndex = 0;
        private int _cutFeatureIndex = 0;
        private bool _isFourHoleRequest = false;
        private bool _inputDimPromptWasOn = false;
        private bool _inputDimPromptCaptured = false;
        private string _lastCreatedFeatureName = null;

        // Run journal for "roll back this generation". SolidWorks 2025 faults on
        // API undo of grouped feature creation, so rollback removes the features
        // created by the run, in reverse order, by name.
        private int _runStartFeatureCount = -1;
        private bool _hasRollbackRun = false;
        private string _rollbackDocTitle = null;
        private string _rollbackDocPath = null;
        private int _rollbackStartFeatureCount = -1;
        private int _rollbackEndFeatureCount = -1;
        private List<ContextFeature> _rollbackFeatures = new List<ContextFeature>();
        private HashSet<string> _rollbackEndFeatureNames =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<DimensionEdit> _runEdits = new List<DimensionEdit>();
        private List<DimensionEdit> _rollbackEdits = new List<DimensionEdit>();
        private int _runStartBodyCount = 0;
        private double _runStartVolumeMm3 = 0;
        private double[] _runStartBboxMm = null;
        private readonly Dictionary<string, string> _dimensionRoles =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private string _currentFeatureName;
        private string _currentFeatureType;
        private readonly List<string> _runConfigurationNames = new List<string>();
        private List<string> _rollbackConfigurationNames = new List<string>();
        private string _runBaseConfigurationName;
        private string _rollbackBaseConfigurationName;

        // 支持的草图形状映射
        private readonly HashSet<string> _supportedShapes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "circle", "rectangle", "polygon", "ellipse", "slot"
        };

        public SwModeler(ISldWorks swApp)
        {
            _swApp = swApp ?? throw new ArgumentNullException(nameof(swApp));
            Logger.Info("SwModeler初始化完成，SolidWorks 2025 SP0连接正常");
        }

        #region 建模主入口
        public void ExecuteModeling(ModelData modelData, string userRequest = "")
        {
            new ModelingEngine(this).Execute(modelData, userRequest);
        }

        public void BeginRun(string userRequest)
        {
            _baseLengthMm = 0;
            _baseWidthMm = 0;
            _currentFeatureIndex = 0;
            _cutFeatureIndex = 0;
            _lastCreatedFeatureName = null;
            _currentFeatureName = null;
            _currentFeatureType = null;
            _dimensionRoles.Clear();
            _runConfigurationNames.Clear();
            _runBaseConfigurationName = null;
            _runStartFeatureCount = -1;
            _runEdits.Clear();
            // Keep any previous rollback record: a new run that is cancelled
            // before creating features must not remove the user's way back.
            _isFourHoleRequest = IsFourHoleRequest(userRequest);

            try
            {
                _inputDimPromptWasOn = _swApp.GetUserPreferenceToggle(
                    (int)swUserPreferenceToggle_e.swInputDimValOnCreate);
                _inputDimPromptCaptured = true;
                _swApp.SetUserPreferenceToggle(
                    (int)swUserPreferenceToggle_e.swInputDimValOnCreate, false);
            }
            catch (Exception ex)
            {
                Logger.Warning("无法临时关闭尺寸输入对话框", ex);
            }
        }

        public void EnsureDocument()
        {
            _activeModel = _swApp.ActiveDoc as ModelDoc2;
            if (_activeModel == null)
            {
                throw new InvalidOperationException(
                    "请先在 SolidWorks 中新建或打开一个零件、装配体或工程图文档。");
            }
            _activeModel.ClearSelection2(true);
            _runStartFeatureCount = GetTopLevelFeatureCount(_activeModel);
            _runStartBodyCount = CountSolidBodies();
            _runStartVolumeMm3 = ReadVolumeMm3(_activeModel);
            _runStartBboxMm = ReadBboxMm(_activeModel);
        }

        public void EndRun(bool success)
        {
            CaptureRollbackRecord();

            if (_inputDimPromptCaptured)
            {
                try
                {
                    _swApp.SetUserPreferenceToggle(
                        (int)swUserPreferenceToggle_e.swInputDimValOnCreate,
                        _inputDimPromptWasOn);
                }
                catch (Exception ex)
                {
                    Logger.Warning("恢复尺寸输入对话框设置失败", ex);
                }
                _inputDimPromptCaptured = false;
            }

            if (success && _activeModel != null)
            {
                _activeModel.ShowNamedView2("*上下二等角轴测", 8);
                _activeModel.ViewZoomtofit2();
            }
        }


        public string ExecuteFeature(
            string featureType,
            Dictionary<string, object> parameters,
            string featureName)
        {
            if (string.IsNullOrEmpty(featureType)) return null;
            _currentFeatureIndex++;
            if (!string.IsNullOrEmpty(featureName)) Logger.Info($"开始执行特征：{featureName}");

            string normalizedType = featureType.ToLower().Trim();
            _currentFeatureName = featureName;
            _currentFeatureType = normalizedType;
            _lastCreatedFeatureName = null;

            if (normalizedType == "note")
            {
                CreateNoteFeature(parameters);
                return _lastCreatedFeatureName;
            }
            if (normalizedType == "insert_component")
            {
                CreateInsertComponentFeature(parameters);
                return _lastCreatedFeatureName;
            }
            if (normalizedType == "drawing_view")
            {
                CreateDrawingViewFeature(parameters);
                return _lastCreatedFeatureName;
            }
            if (!(_activeModel is PartDoc))
            {
                throw new InvalidOperationException(
                    "当前文档不是零件文档。Vulcan 的该特征只支持零件，请切换到零件后重试。");
            }

            if (normalizedType == "base_flange")
            {
                CreateBaseFlangeFeature(parameters);
                return _lastCreatedFeatureName;
            }

            if (normalizedType == "cut" || normalizedType == "hole")
            {
                _cutFeatureIndex++;
            }

            // 缓存基体尺寸（仅第一个拉伸特征）
            if (normalizedType == "extrude" && _currentFeatureIndex == 1 && parameters.ContainsKey("length") && parameters.ContainsKey("width"))
            {
                _baseLengthMm = Convert.ToDouble(parameters["length"]);
                _baseWidthMm = Convert.ToDouble(parameters["width"]);
                Logger.Info($"已缓存基体尺寸：长{_baseLengthMm}mm，宽{_baseWidthMm}mm");
            }

            switch (normalizedType)
            {
                case "extrude":
                    CreateExtrusionFeature(parameters);
                    break;
                case "cut":
                case "hole":
                    CreateCutFeature(parameters);
                    break;
                case "fillet":
                    CreateFilletFeature(parameters);
                    break;
                case "chamfer":
                    CreateChamferFeature(parameters);
                    break;
                case "revolve":
                    CreateRevolveFeature(parameters);
                    break;
                case "linear_pattern":
                    CreateLinearPatternFeature(parameters);
                    break;
                case "circular_pattern":
                    CreateCircularPatternFeature(parameters);
                    break;
                case "mirror":
                    CreateMirrorFeature(parameters);
                    break;
                case "shell":
                    CreateShellFeature(parameters);
                    break;
                case "draft":
                    CreateDraftFeature(parameters);
                    break;
                case "sweep":
                    CreateSweepFeature(parameters);
                    break;
                case "loft":
                    CreateLoftFeature(parameters);
                    break;
                case "rib":
                    CreateRibFeature(parameters);
                    break;
                case "counterbore":
                    CreateCounterboreFeature(parameters);
                    break;
                case "countersink":
                    CreateCountersinkFeature(parameters);
                    break;
                case "hole_array":
                    CreateHoleArrayFeature(parameters);
                    break;
                case "edit_dimension":
                    ApplyDimensionEdit(parameters);
                    break;
                case "sketch":
                    CreateFreeformSketch(parameters);
                    break;
                default:
                    Logger.Warning($"暂不支持的特征类型：{featureType}，已跳过");
                    break;
            }

            return _lastCreatedFeatureName;
        }
        #endregion
    }
}