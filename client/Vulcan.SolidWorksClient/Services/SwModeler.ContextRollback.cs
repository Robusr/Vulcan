using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using Vulcan.SolidWorksClient.Models;

namespace Vulcan.SolidWorksClient.Services
{
    public partial class SwModeler
    {
        #region 文档上下文与回滚

        /// <summary>
        /// Snapshot of the active document for the model: units, bounding box,
        /// existing features, and the current selection. Returns null when no
        /// document is open or the snapshot cannot be read.
        /// </summary>
        public DocumentContext CaptureDocumentContext()
        {
            ModelDoc2 doc = null;
            try
            {
                doc = _swApp.ActiveDoc as ModelDoc2;
            }
            catch (Exception ex)
            {
                Logger.Warning("读取活动文档失败", ex);
                return null;
            }
            if (doc == null)
            {
                return null;
            }

            try
            {
                var context = new DocumentContext
                {
                    document_type = DocumentTypeName(SafeGetDocumentType(doc)),
                    units = UnitName(SafeGetUnits(doc)),
                    feature_count = GetTopLevelFeatureCount(doc)
                };

                string path = SafeGetPathName(doc);
                context.document_name = string.IsNullOrEmpty(path)
                    ? SafeGetTitle(doc)
                    : Path.GetFileName(path);
                context.features = ReadContextFeatures(doc, 40);
                context.selection = ReadSelection(doc, 10);

                IPartDoc part = doc as IPartDoc;
                if (part != null)
                {
                    try
                    {
                        object[] bodies = part.GetBodies2((int)swBodyType_e.swSolidBody, false) as object[];
                        if (bodies != null)
                        {
                            context.body_count = bodies.Length;
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Warning("读取实体数量失败", ex);
                    }

                    try
                    {
                        // True returns system units (meters); false returns document units.
                        double[] box = part.GetPartBox(true) as double[];
                        if (box != null && box.Length >= 6)
                        {
                            context.bbox_mm = new double[6];
                            for (int i = 0; i < 6; i++)
                            {
                                context.bbox_mm[i] = RoundMm(box[i] * 1000.0);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Warning("读取包围盒失败", ex);
                    }
                }

                if (context.features != null && context.features.Count == 0)
                {
                    context.features = null;
                }
                if (context.selection != null && context.selection.Count == 0)
                {
                    context.selection = null;
                }
                return context;
            }
            catch (Exception ex)
            {
                Logger.Warning("读取文档上下文失败", ex);
                return null;
            }
        }

        /// <summary>
        /// Captures the post-run geometry, sanity checks, and a snapshot image.
        /// </summary>
        public RunResult CaptureRunResult()
        {
            var result = new RunResult();
            var warnings = new List<string>();
            result.warnings = warnings;

            ModelDoc2 doc = _swApp.ActiveDoc as ModelDoc2;
            if (doc == null)
            {
                result.document_type = "none";
                warnings.Add("没有活动文档");
                return result;
            }

            result.document_type = DocumentTypeName(SafeGetDocumentType(doc));
            result.feature_count = GetTopLevelFeatureCount(doc);
            result.created_features = Math.Max(
                0, result.feature_count - Math.Max(0, _runStartFeatureCount));
            result.edited_dimensions = _runEdits.Count;
            result.configuration_count = _runConfigurationNames.Count;

            PartDoc part = doc as PartDoc;
            if (part != null)
            {
                try
                {
                    object[] bodies = part.GetBodies2(
                        (int)swBodyType_e.swSolidBody, false) as object[];
                    result.body_count = bodies == null ? 0 : bodies.Length;
                }
                catch (Exception ex)
                {
                    Logger.Warning("运行结果读取实体数量失败", ex);
                }
                result.has_solid_body = result.body_count > 0;
                result.bbox_mm = ReadBboxMm(doc);
                result.bbox_before_mm = _runStartBboxMm;
                result.volume_mm3 = ReadVolumeMm3(doc);
                result.volume_before_mm3 = _runStartVolumeMm3;
                result.volume_delta_mm3 = result.volume_mm3 - result.volume_before_mm3;
            }

            if (result.document_type == "part")
            {
                if (!result.has_solid_body)
                {
                    warnings.Add("生成后没有实体");
                }
                if (!HasExtent(result.bbox_mm))
                {
                    warnings.Add("包围盒为空");
                }

                bool hasBoss = false;
                bool hasCut = false;
                foreach (ContextFeature feature in _rollbackFeatures)
                {
                    string type = feature.type ?? string.Empty;
                    if (type == "Extrusion" || type == "Revolution"
                        || type == "Sweep" || type == "Loft" || type == "Rib")
                    {
                        hasBoss = true;
                    }
                    if (type == "ICE" || type.StartsWith("Cut")
                        || type == "HoleWzd")
                    {
                        hasCut = true;
                    }
                }
                if (hasBoss && result.volume_delta_mm3 <= 0)
                {
                    warnings.Add("拉伸后体积未增加");
                }
                if (hasCut && !hasBoss && result.volume_delta_mm3 >= 0)
                {
                    warnings.Add("切除后体积未减少");
                }
            }

            result.snapshot_path = SaveSnapshot(doc);
            if (string.IsNullOrEmpty(result.snapshot_path))
            {
                warnings.Add("快照生成失败");
            }

            Logger.Info("运行结果：" + result.Summary);
            return result;
        }

        private static double ReadVolumeMm3(ModelDoc2 doc)
        {
            try
            {
                double[] values = doc.GetMassProperties() as double[];
                if (values != null && values.Length >= 4)
                {
                    return Math.Round(values[3] * 1e9, 3);
                }
            }
            catch (Exception ex)
            {
                Logger.Warning("读取体积失败", ex);
            }
            return 0;
        }

        private static double[] ReadBboxMm(ModelDoc2 doc)
        {
            PartDoc part = doc as PartDoc;
            if (part == null)
            {
                return null;
            }
            try
            {
                double[] box = part.GetPartBox(true) as double[];
                if (box == null || box.Length < 6)
                {
                    return null;
                }
                var mm = new double[6];
                for (int i = 0; i < 6; i++)
                {
                    mm[i] = Math.Round(box[i] * 1000.0, 3);
                }
                return mm;
            }
            catch (Exception ex)
            {
                Logger.Warning("读取运行结果包围盒失败", ex);
                return null;
            }
        }

        private static bool HasExtent(double[] bbox)
        {
            return bbox != null
                && bbox.Length >= 6
                && (bbox[3] - bbox[0] > 1e-6
                    || bbox[4] - bbox[1] > 1e-6
                    || bbox[5] - bbox[2] > 1e-6);
        }

        private static string SaveSnapshot(ModelDoc2 doc)
        {
            try
            {
                string folder = Path.Combine(
                    System.Environment.GetFolderPath(
                        System.Environment.SpecialFolder.ApplicationData),
                    "Vulcan",
                    "snapshots");
                Directory.CreateDirectory(folder);
                string path = Path.Combine(
                    folder,
                    "run-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".bmp");
                try
                {
                    doc.ViewZoomtofit2();
                }
                catch (Exception)
                {
                }
                bool saved = doc.SaveBMP(path, 1024, 768);
                if (saved && File.Exists(path))
                {
                    PruneSnapshots(folder);
                    return path;
                }
            }
            catch (Exception ex)
            {
                Logger.Warning("保存运行快照失败", ex);
            }
            return null;
        }

        private static void PruneSnapshots(string folder)
        {
            try
            {
                string[] files = Directory.GetFiles(folder, "run-*.bmp");
                if (files.Length <= 50)
                {
                    return;
                }
                Array.Sort(files, StringComparer.Ordinal);
                for (int i = 0; i < files.Length - 50; i++)
                {
                    File.Delete(files[i]);
                }
            }
            catch (Exception ex)
            {
                Logger.Warning("清理旧运行快照失败", ex);
            }
        }

        /// <summary>
        /// True when the last successful or partial run can still be rolled back.
        /// </summary>
        public bool HasRollbackRun()
        {
            return _hasRollbackRun;
        }

        public bool CanRollbackLastRun(out string reason)
        {
            if (!_hasRollbackRun)
            {
                reason = "没有可回滚的生成记录。";
                return false;
            }

            ModelDoc2 doc = _swApp.ActiveDoc as ModelDoc2;
            if (doc == null)
            {
                reason = "当前没有活动文档。";
                return false;
            }
            if (!IsSameDocument(doc))
            {
                reason = "活动文档已切换，无法回滚上一次生成。";
                return false;
            }

            int count = GetTopLevelFeatureCount(doc);
            if (count != _rollbackEndFeatureCount)
            {
                reason = "本次生成之后文档特征数已变化，无法安全回滚。";
                return false;
            }

            List<ContextFeature> current = GetTopLevelFeatures(doc, int.MaxValue);
            var currentNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (ContextFeature feature in current)
            {
                currentNames.Add(feature.name);
            }
            if (currentNames.Count != _rollbackEndFeatureNames.Count)
            {
                reason = "本次生成之后文档又有新的改动，无法安全回滚。";
                return false;
            }
            foreach (string name in _rollbackEndFeatureNames)
            {
                if (!currentNames.Contains(name))
                {
                    reason = "本次生成之后文档又有新的改动，无法安全回滚。";
                    return false;
                }
            }

            foreach (DimensionEdit edit in _rollbackEdits)
            {
                Dimension dimension = FindDimension(edit.fullName);
                if (dimension == null
                    || Math.Abs(dimension.SystemValue - edit.newValue) > 1e-6)
                {
                    reason = "本次修改的尺寸已被手动改动，无法安全回滚。";
                    return false;
                }
            }

            reason = null;
            return true;
        }

        /// <summary>
        /// Remove the features created by the last run, in reverse order. Returns
        /// false and leaves what it could not delete when the run cannot be
        /// identified safely or some features cannot be removed.
        /// </summary>
        public bool TryRollbackLastRun(out int undone, out string message)
        {
            undone = 0;
            string reason;
            if (!CanRollbackLastRun(out reason))
            {
                message = reason;
                return false;
            }

            ModelDoc2 doc = _swApp.ActiveDoc as ModelDoc2;
            int target = _rollbackStartFeatureCount;
            int before = GetTopLevelFeatureCount(doc);
            bool hasCreated = before > target;
            if (!hasCreated
                && _rollbackEdits.Count == 0
                && _rollbackConfigurationNames.Count == 0)
            {
                _hasRollbackRun = false;
                message = "当前文档没有可回滚的生成内容。";
                return false;
            }

            int removedConfigs = 0;
            if (_rollbackConfigurationNames.Count > 0)
            {
                if (!string.IsNullOrEmpty(_rollbackBaseConfigurationName))
                {
                    try
                    {
                        doc.ShowConfiguration2(_rollbackBaseConfigurationName);
                    }
                    catch (Exception)
                    {
                    }
                }
                foreach (string configurationName in _rollbackConfigurationNames)
                {
                    try
                    {
                        if (doc.DeleteConfiguration2(configurationName))
                        {
                            removedConfigs++;
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Warning("删除配置失败：" + configurationName, ex);
                    }
                }
                if (removedConfigs < _rollbackConfigurationNames.Count)
                {
                    _hasRollbackRun = false;
                    message = "回滚未完全成功：部分配置未删除，请检查配置管理器。";
                    return false;
                }
            }

            int restored = RestoreRollbackEdits(doc);
            if (restored < _rollbackEdits.Count)
            {
                _hasRollbackRun = false;
                message = "回滚未完全成功：部分尺寸未恢复，请检查模型。";
                return false;
            }

            if (hasCreated)
            {
                for (int i = _rollbackFeatures.Count - 1; i >= 0; i--)
                {
                    DeleteRollbackFeature(doc, _rollbackFeatures[i]);
                }

                int afterDelete = GetTopLevelFeatureCount(doc);
                if (afterDelete != target)
                {
                    // Deleting a parent can absorb a sketch or leave a dependent
                    // feature behind; retry the current suffix once.
                    List<ContextFeature> remaining = GetTopLevelFeatures(doc, int.MaxValue);
                    int startIndex = Math.Min(target, remaining.Count);
                    for (int i = remaining.Count - 1; i >= startIndex; i--)
                    {
                        DeleteRollbackFeature(doc, remaining[i]);
                    }
                }
            }

            int after = GetTopLevelFeatureCount(doc);
            if (after == target)
            {
                undone = before - after;
                _hasRollbackRun = false;
                _rollbackEdits.Clear();
                _rollbackConfigurationNames.Clear();
                try
                {
                    doc.EditRebuild3();
                }
                catch (Exception ex)
                {
                    Logger.Warning("回滚后重建失败", ex);
                }
                message = $"已回滚本次生成：{undone} 个特征，{restored} 处尺寸，{removedConfigs} 个配置。";
                return true;
            }

            _hasRollbackRun = false;
            message = "回滚未完全成功：仍有 "
                + Math.Max(0, after - target)
                + " 个本次生成的特征未删除，请检查特征树。";
            return false;
        }

        private int RestoreRollbackEdits(ModelDoc2 doc)
        {
            if (_rollbackEdits.Count == 0)
            {
                return 0;
            }

            int restored = 0;
            foreach (DimensionEdit edit in _rollbackEdits)
            {
                Dimension dimension = FindDimension(edit.fullName);
                if (dimension == null)
                {
                    continue;
                }
                try
                {
                    dimension.SetSystemValue3(
                        edit.oldValue,
                        (int)swSetValueInConfiguration_e.swSetValue_InThisConfiguration,
                        null);
                    if (Math.Abs(dimension.SystemValue - edit.oldValue) <= 1e-6)
                    {
                        restored++;
                    }
                }
                catch (Exception ex)
                {
                    Logger.Warning("恢复尺寸失败：" + edit.fullName, ex);
                }
            }

            try
            {
                doc.EditRebuild3();
            }
            catch (Exception ex)
            {
                Logger.Warning("恢复尺寸后重建失败", ex);
            }
            return restored;
        }

        private static int DeleteRollbackFeature(ModelDoc2 doc, ContextFeature feature)
        {
            if (doc == null || feature == null || string.IsNullOrEmpty(feature.name))
            {
                return 0;
            }

            foreach (string selectionType in SelectionTypesFor(feature))
            {
                try
                {
                    doc.ClearSelection2(true);
                    bool selected = doc.Extension.SelectByID2(
                        feature.name, selectionType, 0, 0, 0, false, 0, null, 0);
                    if (!selected)
                    {
                        // Absorbed sketches are removed with their parent feature.
                        continue;
                    }

                    bool deleted = doc.Extension.DeleteSelection2(
                        (int)swDeleteSelectionOptions_e.swDelete_Absorbed);
                    doc.ClearSelection2(true);
                    if (deleted)
                    {
                        return 1;
                    }
                }
                catch (Exception ex)
                {
                    Logger.Warning(
                        $"删除回滚特征失败：{feature.name} ({selectionType})", ex);
                }
            }

            try
            {
                doc.ClearSelection2(true);
            }
            catch (Exception)
            {
            }
            return 0;
        }

        private static string[] SelectionTypesFor(ContextFeature feature)
        {
            string type = feature.type ?? string.Empty;
            if (type == "ProfileFeature" || type == "3DProfileFeature" || type == "Sketch")
            {
                return new[] { "SKETCH" };
            }
            if (type == "Note")
            {
                return new[] { "NOTE" };
            }
            if (type == "Reference")
            {
                return new[] { "COMPONENT" };
            }
            if (type == "RefPlane")
            {
                return new[] { "PLANE", "DATUMPLANE" };
            }
            return new[] { "BODYFEATURE", "SKETCH", "NOTE", "COMPONENT" };
        }

        private void CaptureRollbackRecord()
        {
            if (_activeModel == null || _runStartFeatureCount < 0)
            {
                return;
            }

            int endCount = GetTopLevelFeatureCount(_activeModel);
            List<ContextFeature> all = GetTopLevelFeatures(_activeModel, int.MaxValue);
            if (all.Count == 0 || endCount < _runStartFeatureCount)
            {
                return;
            }

            bool hasCreated = endCount > _runStartFeatureCount;
            if (!hasCreated && _runEdits.Count == 0 && _runConfigurationNames.Count == 0)
            {
                return;
            }

            int startIndex = Math.Min(_runStartFeatureCount, all.Count);
            List<ContextFeature> created = startIndex < all.Count
                ? all.GetRange(startIndex, all.Count - startIndex)
                : new List<ContextFeature>();

            var endNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (ContextFeature feature in all)
            {
                endNames.Add(feature.name);
            }

            _rollbackDocTitle = SafeGetTitle(_activeModel);
            _rollbackDocPath = SafeGetPathName(_activeModel);
            _rollbackStartFeatureCount = _runStartFeatureCount;
            _rollbackEndFeatureCount = endCount;
            _rollbackFeatures = created;
            _rollbackEndFeatureNames = endNames;
            _rollbackEdits = new List<DimensionEdit>(_runEdits);
            _rollbackConfigurationNames = new List<string>(_runConfigurationNames);
            _rollbackBaseConfigurationName = _runBaseConfigurationName;
            _hasRollbackRun = true;
            Logger.Info(
                $"已记录本次生成：{created.Count} 个新特征，{_runEdits.Count} 处尺寸修改，{_runConfigurationNames.Count} 个配置，可回滚");
        }

        private bool IsSameDocument(ModelDoc2 doc)
        {
            if (!string.Equals(SafeGetTitle(doc), _rollbackDocTitle, StringComparison.Ordinal))
            {
                return false;
            }

            string path = SafeGetPathName(doc);
            if (!string.IsNullOrEmpty(_rollbackDocPath) || !string.IsNullOrEmpty(path))
            {
                if (!string.Equals(path, _rollbackDocPath, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            return true;
        }

        private static int GetTopLevelFeatureCount(ModelDoc2 doc)
        {
            if (doc == null)
            {
                return 0;
            }
            try
            {
                IFeatureManager features = doc.FeatureManager as IFeatureManager;
                if (features != null)
                {
                    return features.GetFeatureCount(true);
                }
            }
            catch (Exception)
            {
                // Fall through to the document-wide count.
            }
            try
            {
                return doc.GetFeatureCount();
            }
            catch (Exception)
            {
                return 0;
            }
        }

        private static List<ContextFeature> ReadContextFeatures(ModelDoc2 doc, int limit)
        {
            return GetTopLevelFeatures(doc, limit, true);
        }

        private static List<ContextFeature> GetTopLevelFeatures(
            ModelDoc2 doc,
            int limit,
            bool includeDimensions = false)
        {
            var result = new List<ContextFeature>();
            if (doc == null)
            {
                return result;
            }

            try
            {
                // Traverse FirstFeature/GetNextFeature, not
                // IFeatureManager.GetFeatures: the latter also returns lights,
                // annotations, and configuration tables, which makes its order
                // and count disagree with GetFeatureCount.
                Feature feature = doc.FirstFeature() as Feature;
                while (feature != null && result.Count < limit)
                {
                    string name = null;
                    string type = null;
                    try
                    {
                        name = feature.Name;
                    }
                    catch (Exception)
                    {
                    }
                    try
                    {
                        type = feature.GetTypeName2();
                    }
                    catch (Exception)
                    {
                    }
                    if (!string.IsNullOrEmpty(name))
                    {
                        result.Add(new ContextFeature
                        {
                            name = name,
                            type = type,
                            dimensions = includeDimensions
                                ? ReadFeatureDimensions(feature, 8)
                                : null
                        });
                    }
                    try
                    {
                        feature = feature.GetNextFeature() as Feature;
                    }
                    catch (Exception ex)
                    {
                        Logger.Warning("遍历特征列表中断", ex);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Warning("读取特征列表失败", ex);
            }
            return result;
        }

        private static List<ContextDimension> ReadFeatureDimensions(Feature feature, int limit)
        {
            var result = new List<ContextDimension>();
            if (feature == null)
            {
                return result;
            }

            try
            {
                object current = feature.GetFirstDisplayDimension();
                while (current != null && result.Count < limit)
                {
                    DisplayDimension display = current as DisplayDimension;
                    Dimension dimension = display == null
                        ? null
                        : display.GetDimension() as Dimension;
                    if (dimension != null)
                    {
                        string fullName = null;
                        string name = null;
                        double valueMm = 0;
                        try
                        {
                            fullName = dimension.FullName;
                        }
                        catch (Exception)
                        {
                        }
                        try
                        {
                            name = dimension.Name;
                        }
                        catch (Exception)
                        {
                        }
                        try
                        {
                            valueMm = Math.Round(dimension.SystemValue * 1000.0, 3);
                        }
                        catch (Exception)
                        {
                        }
                        if (!string.IsNullOrEmpty(fullName))
                        {
                            result.Add(new ContextDimension
                            {
                                full_name = fullName,
                                name = name,
                                value_mm = valueMm
                            });
                        }
                    }
                    current = feature.GetNextDisplayDimension(current);
                }
            }
            catch (Exception ex)
            {
                Logger.Warning("读取特征尺寸失败", ex);
            }
            return result;
        }

        private static List<SelectionItem> ReadSelection(ModelDoc2 doc, int limit)
        {
            var result = new List<SelectionItem>();
            ISelectionMgr selection = null;
            try
            {
                selection = doc.SelectionManager as ISelectionMgr;
            }
            catch (Exception ex)
            {
                Logger.Warning("读取选择管理器失败", ex);
            }
            if (selection == null)
            {
                return result;
            }

            int count = 0;
            try
            {
                count = selection.GetSelectedObjectCount2(-1);
            }
            catch (Exception ex)
            {
                Logger.Warning("读取选择数量失败", ex);
                return result;
            }

            for (int index = 1; index <= count && result.Count < limit; index++)
            {
                try
                {
                    int rawType = selection.GetSelectedObjectType3(index, -1);
                    object obj = selection.GetSelectedObject6(index, -1);
                    if (obj == null)
                    {
                        continue;
                    }
                    SelectionItem item = DescribeSelection((swSelectType_e)rawType, obj);
                    if (item != null)
                    {
                        result.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Warning("读取选中对象失败", ex);
                }
            }
            return result;
        }

        private static SelectionItem DescribeSelection(swSelectType_e type, object obj)
        {
            switch (type)
            {
                case swSelectType_e.swSelFACES:
                {
                    IFace2 face = obj as IFace2;
                    if (face == null)
                    {
                        return null;
                    }
                    var item = new SelectionItem
                    {
                        type = "face",
                        normal = ToVector(face.Normal)
                    };
                    try
                    {
                        IFeature owner = face.GetFeature() as IFeature;
                        if (owner != null)
                        {
                            item.owner = owner.Name;
                        }
                    }
                    catch (Exception)
                    {
                    }
                    try
                    {
                        double[] box = face.GetBox() as double[];
                        if (box != null && box.Length >= 6)
                        {
                            item.point = new[]
                            {
                                RoundMm((box[0] + box[3]) / 2.0 * 1000.0),
                                RoundMm((box[1] + box[4]) / 2.0 * 1000.0),
                                RoundMm((box[2] + box[5]) / 2.0 * 1000.0)
                            };
                        }
                    }
                    catch (Exception)
                    {
                    }
                    try
                    {
                        ISurface surface = face.GetSurface() as ISurface;
                        if (surface != null && surface.IsCylinder())
                        {
                            double[] cylinder = surface.CylinderParams as double[];
                            if (cylinder != null && cylinder.Length >= 7)
                            {
                                item.point = ToPointMm(cylinder);
                                item.direction = ToVector(new[] { cylinder[3], cylinder[4], cylinder[5] });
                                item.radius_mm = RoundMm(cylinder[6] * 1000.0);
                            }
                        }
                    }
                    catch (Exception)
                    {
                    }
                    return item;
                }

                case swSelectType_e.swSelEDGES:
                {
                    IEdge edge = obj as IEdge;
                    if (edge == null)
                    {
                        return null;
                    }
                    var item = new SelectionItem { type = "edge" };
                    try
                    {
                        ICurve curve = edge.GetCurve() as ICurve;
                        if (curve != null && curve.IsCircle())
                        {
                            double[] circle = curve.CircleParams as double[];
                            if (circle != null && circle.Length >= 7)
                            {
                                item.point = ToPointMm(circle);
                                item.direction = ToVector(new[] { circle[3], circle[4], circle[5] });
                                item.radius_mm = RoundMm(circle[6] * 1000.0);
                            }
                        }
                        else if (curve != null && curve.IsLine())
                        {
                            double[] line = curve.LineParams as double[];
                            if (line != null && line.Length >= 6)
                            {
                                item.point = ToPointMm(line);
                                item.direction = ToVector(new[] { line[3], line[4], line[5] });
                            }
                        }
                    }
                    catch (Exception)
                    {
                    }
                    return item;
                }

                case swSelectType_e.swSelCOMPONENTS:
                {
                    IComponent2 component = obj as IComponent2;
                    if (component == null)
                    {
                        return null;
                    }
                    var item = new SelectionItem { type = "component" };
                    try
                    {
                        item.name = component.Name2;
                    }
                    catch (Exception)
                    {
                    }
                    return item;
                }

                case swSelectType_e.swSelDATUMPLANES:
                case swSelectType_e.swSelBODYFEATURES:
                case swSelectType_e.swSelSKETCHES:
                {
                    IFeature feature = obj as IFeature;
                    string featureType = type == swSelectType_e.swSelDATUMPLANES
                        ? "plane"
                        : type == swSelectType_e.swSelSKETCHES ? "sketch" : "feature";
                    var item = new SelectionItem { type = featureType };
                    if (feature != null)
                    {
                        try
                        {
                            item.name = feature.Name;
                        }
                        catch (Exception)
                        {
                        }
                    }
                    return item;
                }

                default:
                {
                    IFeature feature = obj as IFeature;
                    var item = new SelectionItem { type = "other" };
                    if (feature != null)
                    {
                        try
                        {
                            item.name = feature.Name;
                        }
                        catch (Exception)
                        {
                        }
                    }
                    return item;
                }
            }
        }

        private static double[] ToVector(object raw)
        {
            double[] values = raw as double[];
            if (values == null || values.Length < 3)
            {
                return null;
            }
            return new[] { RoundValue(values[0]), RoundValue(values[1]), RoundValue(values[2]) };
        }

        private static double[] ToPointMm(double[] values)
        {
            if (values == null || values.Length < 3)
            {
                return null;
            }
            return new[]
            {
                RoundMm(values[0] * 1000.0),
                RoundMm(values[1] * 1000.0),
                RoundMm(values[2] * 1000.0)
            };
        }

        private static double RoundValue(double value)
        {
            return Math.Round(value, 4);
        }

        private static double RoundMm(double value)
        {
            return Math.Round(value, 3);
        }

        private static int SafeGetDocumentType(ModelDoc2 doc)
        {
            try
            {
                return doc.GetType();
            }
            catch (Exception)
            {
                return 0;
            }
        }

        private static string SafeGetTitle(ModelDoc2 doc)
        {
            try
            {
                return doc.GetTitle();
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static string SafeGetPathName(ModelDoc2 doc)
        {
            try
            {
                return doc.GetPathName();
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        private static int SafeGetUnits(ModelDoc2 doc)
        {
            try
            {
                return doc.GetUserPreferenceIntegerValue(
                    (int)swUserPreferenceIntegerValue_e.swUnitsLinear);
            }
            catch (Exception)
            {
                return -1;
            }
        }

        private static string DocumentTypeName(int documentType)
        {
            switch ((swDocumentTypes_e)documentType)
            {
                case swDocumentTypes_e.swDocPART:
                    return "part";
                case swDocumentTypes_e.swDocASSEMBLY:
                    return "assembly";
                case swDocumentTypes_e.swDocDRAWING:
                    return "drawing";
                default:
                    return "unknown";
            }
        }

        private static string UnitName(int unitCode)
        {
            switch ((swLengthUnit_e)unitCode)
            {
                case swLengthUnit_e.swMM:
                    return "mm";
                case swLengthUnit_e.swCM:
                    return "cm";
                case swLengthUnit_e.swMETER:
                    return "m";
                case swLengthUnit_e.swINCHES:
                    return "in";
                case swLengthUnit_e.swFEET:
                    return "ft";
                case swLengthUnit_e.swFEETINCHES:
                    return "ft-in";
                case swLengthUnit_e.swMICRON:
                    return "um";
                case swLengthUnit_e.swMIL:
                    return "mil";
                default:
                    return "unknown";
            }
        }

        #endregion

    }
}
