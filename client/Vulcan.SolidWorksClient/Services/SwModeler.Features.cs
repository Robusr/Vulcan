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
        #region 新增特征：圆角、倒角、旋转
        private void CreateFilletFeature(Dictionary<string, object> parameters)
        {
            double radiusMm = GetDouble(parameters, "radius", 5.0);
            if (radiusMm <= 0) throw new InvalidOperationException("圆角半径必须大于0");
            SelectAllEdges();

            IFeatureManager featureManager = _activeModel.FeatureManager;
            object result = featureManager.FeatureFillet3(
                (int)swFeatureFilletOptions_e.swFeatureFilletUniformRadius,
                radiusMm / 1000.0,
                0,
                0,
                (int)swFeatureFilletType_e.swFeatureFilletType_Simple,
                (int)swFilletOverFlowType_e.swFilletOverFlowType_Default,
                0,
                null, null, null, null, null, null, null);

            Feature fillet = result as Feature;
            if (fillet == null) throw new InvalidOperationException("圆角创建失败：FeatureFillet3 返回空");
            _lastCreatedFeatureName = fillet.Name;
            Logger.Info($"圆角创建完成，半径：{radiusMm}mm");
        }

        private void CreateChamferFeature(Dictionary<string, object> parameters)
        {
            double distanceMm = GetDouble(parameters, "distance", 2.0);
            if (distanceMm <= 0) throw new InvalidOperationException("倒角距离必须大于0");
            SelectAllEdges();

            IFeatureManager featureManager = _activeModel.FeatureManager;
            Feature chamfer = featureManager.InsertFeatureChamfer(
                0,
                (int)swChamferType_e.swChamferEqualDistance,
                distanceMm / 1000.0,
                0, 0, 0, 0, 0);

            if (chamfer == null) throw new InvalidOperationException("倒角创建失败：InsertFeatureChamfer 返回空");
            _lastCreatedFeatureName = chamfer.Name;
            Logger.Info($"倒角创建完成，距离：{distanceMm}mm");
        }

        private void CreateRevolveFeature(Dictionary<string, object> parameters)
        {
            string targetPlane = GetPlaneName(parameters);
            string shape = GetString(parameters, "shape", "rectangle").ToLowerInvariant();
            if (!_supportedShapes.Contains(shape))
            {
                Logger.Warning($"不支持的形状：{shape}，默认使用矩形");
                shape = "rectangle";
            }

            (double centerXM, double centerYM) = GetSketchCoordinate(parameters, false);
            (string sketchName, string axisId) = DrawRevolveSketch(
                targetPlane, shape, parameters, centerXM, centerYM,
                GetString(parameters, "axis", "y").ToLowerInvariant());

            if (string.IsNullOrEmpty(sketchName)) throw new Exception("旋转草图绘制失败");

            _activeModel.ClearSelection2(true);
            bool sketchSelected = _activeModel.Extension.SelectByID2(sketchName, "SKETCH", 0, 0, 0, true, 0, null, 0);
            if (!sketchSelected) throw new Exception("旋转草图选中失败");
            bool axisSelected = !string.IsNullOrEmpty(axisId) &&
                _activeModel.Extension.SelectByID2(axisId, "SKETCHSEGMENT", 0, 0, 0, true, 0, null, 0);
            if (!axisSelected) Logger.Warning("旋转轴选中失败，将尝试让 SolidWorks 自动识别");

            double angleDeg = GetDouble(parameters, "angle", 360.0);
            if (angleDeg <= 0 || angleDeg > 360) angleDeg = 360.0;
            double angleRad = angleDeg * Math.PI / 180.0;
            int revolveType = angleDeg >= 359.999
                ? (int)swRevolveType_e.swRevolveTypeOneDirection360Degrees
                : (int)swRevolveType_e.swRevolveTypeOneDirection;

            Feature revolve = _activeModel.FeatureManager.FeatureRevolve(
                angleRad, false, 0, revolveType,
                (int)swRevolveOptions_e.swRevolveOptionsNone,
                true, false, true);

            if (revolve == null)
            {
                throw new InvalidOperationException("旋转特征创建失败：FeatureRevolve 返回空");
            }
            _lastCreatedFeatureName = revolve.Name;
            Logger.Info($"旋转特征创建完成，角度：{angleDeg}度");
        }

        private (string sketchName, string axisId) DrawRevolveSketch(
            string targetPlane,
            string shape,
            Dictionary<string, object> parameters,
            double centerXM,
            double centerYM,
            string axis)
        {
            Feature targetPlaneFeature = FindPlaneFeature(targetPlane);
            if (targetPlaneFeature == null) throw new Exception($"未找到基准面：{targetPlane}");
            if (!targetPlaneFeature.Select2(false, 0)) throw new Exception($"基准面 {targetPlane} 选择失败");

            _sketchManager.InsertSketch(true);
            switch (shape)
            {
                case "circle": DrawCircle(parameters, centerXM, centerYM); break;
                case "rectangle": DrawRectangle(parameters, centerXM, centerYM); break;
                case "polygon": DrawPolygon(parameters, centerXM, centerYM); break;
                case "ellipse": DrawEllipse(parameters, centerXM, centerYM); break;
                case "slot": DrawSlot(parameters, centerXM, centerYM); break;
            }

            TryAddProfileDimensions(shape, parameters, centerXM, centerYM);

            SketchSegment axisSegment = axis == "x"
                ? _sketchManager.CreateCenterLine(-1, 0, 0, 1, 0, 0)
                : _sketchManager.CreateCenterLine(0, -1, 0, 0, 1, 0);
            string axisId = axisSegment?.GetID()?.ToString();

            _activeModel.ClearSelection2(true);
            _sketchManager.InsertSketch(true);
            string sketchName = GetLastSketchName();
            Logger.Info($"已绘制旋转草图：{sketchName}，旋转轴：{axis}，轴ID：{axisId}");
            return (sketchName, axisId);
        }

        private void SelectAllEdges()
        {
            _activeModel.ClearSelection2(true);
            PartDoc part = _activeModel as PartDoc;
            if (part == null) throw new Exception("当前文档不是零件文档");

            object[] bodies = part.GetBodies2((int)swBodyType_e.swSolidBody, false) as object[];
            if (bodies == null || bodies.Length == 0) throw new Exception("零件中没有实体");

            int selected = 0;
            foreach (object bodyObject in bodies)
            {
                Body2 body = bodyObject as Body2;
                if (body == null) continue;
                object[] edges = body.GetEdges() as object[];
                if (edges == null) continue;
                foreach (object edgeObject in edges)
                {
                    Entity edge = edgeObject as Entity;
                    if (edge != null && edge.Select4(true, null)) selected++;
                }
            }

            if (selected == 0) throw new Exception("没有可选择的边");
            Logger.Info($"已选中 {selected} 条边");
        }
        #endregion

        #region 核心工具：坐标计算
        private (double centerXM, double centerYM) GetSketchCoordinate(Dictionary<string, object> parameters, bool useAutoHolePosition)
        {
            // 自动四角孔位逻辑：只对圆形切除和明确请求生效。
            string shape = GetString(parameters, "shape", "circle").ToLowerInvariant();
            double diameterMm = GetDouble(parameters, "diameter", 10.0);
            double marginMm = Math.Max(10.0, diameterMm / 2.0 + 2.0);
            bool autoPositionFits = shape == "circle"
                && _baseLengthMm > 2.0 * marginMm + diameterMm
                && _baseWidthMm > 2.0 * marginMm + diameterMm;

            if (useAutoHolePosition && autoPositionFits)
            {
                int holeIndex = _cutFeatureIndex - 1;
                var holePositions = new List<Tuple<double, double>>()
                {
                    Tuple.Create(_baseLengthMm / 2.0 - marginMm, _baseWidthMm / 2.0 - marginMm),
                    Tuple.Create(_baseLengthMm / 2.0 - marginMm, -_baseWidthMm / 2.0 + marginMm),
                    Tuple.Create(-_baseLengthMm / 2.0 + marginMm, _baseWidthMm / 2.0 - marginMm),
                    Tuple.Create(-_baseLengthMm / 2.0 + marginMm, -_baseWidthMm / 2.0 + marginMm)
                };

                if (holeIndex >= 0 && holeIndex < holePositions.Count)
                {
                    double centerXMm = holePositions[holeIndex].Item1;
                    double centerYMm = holePositions[holeIndex].Item2;
                    Logger.Info($"四角孔自动坐标：({centerXMm}, {centerYMm})mm，边距={marginMm}mm");
                    return (centerXMm / 1000.0, centerYMm / 1000.0);
                }
            }

            // 其他情况：100%使用LLM返回的坐标
            parameters.TryGetValue("center_x", out object cxObj);
            parameters.TryGetValue("center_y", out object cyObj);
            double centerXMmFinal = cxObj != null ? Convert.ToDouble(cxObj) : 0.0;
            double centerYMmFinal = cyObj != null ? Convert.ToDouble(cyObj) : 0.0;
            return (centerXMmFinal / 1000.0, centerYMmFinal / 1000.0);
        }
        #endregion

        #region 核心特征：拉伸凸台（修复版）
        private void CreateExtrusionFeature(Dictionary<string, object> parameters)
        {
            string targetPlane = GetPlaneName(parameters);

            parameters.TryGetValue("depth", out object depthObj);
            double depthMm = depthObj != null ? Convert.ToDouble(depthObj) : 10.0;
            double depthM = depthMm / 1000.0;

            parameters.TryGetValue("shape", out object shapeObj);
            string shape = shapeObj?.ToString()?.ToLower() ?? "circle";
            if (!_supportedShapes.Contains(shape))
            {
                Logger.Warning($"不支持的形状：{shape}，默认使用圆形");
                shape = "circle";
            }

            (double centerXM, double centerYM) = GetSketchCoordinate(parameters, false);
            Logger.Info($"拉伸凸台参数：形状={shape}，深度={depthMm}mm");

            string sketchName = DrawSketch(targetPlane, shape, parameters, centerXM, centerYM);
            if (string.IsNullOrEmpty(sketchName)) throw new Exception("草图绘制失败");

            // 强制选中草图
            _activeModel.ClearSelection2(true);
            bool sketchSelected = _activeModel.Extension.SelectByID2(sketchName, "SKETCH", 0, 0, 0, true, 0, null, 0);
            if (!sketchSelected) throw new Exception("草图选中失败");
            Logger.Info("草图已选中，准备执行拉伸");

            try
            {
                Logger.Info("正在执行【纯API拉伸凸台】");
                IFeatureManager featureManager = _activeModel.FeatureManager;

                // 标准拉伸凸台，单向，沿Z轴正方向
                Feature extrusion = featureManager.FeatureExtrusion3(
                    Sd: true,
                    Flip: false,
                    Dir: false,
                    T1: (int)swEndConditions_e.swEndCondBlind,
                    T2: (int)swEndConditions_e.swEndCondBlind,
                    D1: depthM,
                    D2: 0,
                    Dchk1: false,
                    Dchk2: false,
                    Ddir1: false,
                    Ddir2: false,
                    Dang1: GetDraftAngleRad(parameters),
                    Dang2: 0,
                    OffsetReverse1: false,
                    OffsetReverse2: false,
                    TranslateSurface1: false,
                    TranslateSurface2: false,
                    Merge: true,
                    UseFeatScope: false,
                    UseAutoSelect: true,
                    T0: (int)swStartConditions_e.swStartSketchPlane,
                    StartOffset: 0,
                    FlipStartOffset: false
                );

                if (extrusion == null)
                {
                    throw new InvalidOperationException("拉伸凸台创建失败：FeatureExtrusion3 返回空");
                }

                _lastCreatedFeatureName = extrusion.Name;
                Logger.Info("【纯API拉伸凸台成功！】特征创建完成");
            }
            catch (Exception ex1)
            {
                Logger.Warning("纯API拉伸失败，切换到兜底方案", ex1);
                ExecuteExtrusionFallback(depthMm, false, false);
            }
        }
        #endregion

        #region 核心特征：拉伸切除（100%生效最终版）
        private void CreateCutFeature(Dictionary<string, object> parameters)
        {
            string targetPlane = GetPlaneName(parameters);

            parameters.TryGetValue("depth", out object depthObj);
            double depthMm = depthObj != null ? Convert.ToDouble(depthObj) : 10.0;
            double depthM = depthMm / 1000.0;

            parameters.TryGetValue("shape", out object shapeObj);
            string shape = shapeObj?.ToString()?.ToLower() ?? "circle";
            if (!_supportedShapes.Contains(shape))
            {
                Logger.Warning($"不支持的形状：{shape}，默认使用圆形");
                shape = "circle";
            }

            parameters.TryGetValue("through_all", out object throughAllObj);
            bool throughAll = throughAllObj != null && Convert.ToBoolean(throughAllObj);

            // 核心修复：终止条件设置
            int endCondition = throughAll ? (int)swEndConditions_e.swEndCondThroughAll : (int)swEndConditions_e.swEndCondBlind;
            // 完全贯穿时，强制双向切除，确保100%切穿
            bool isBidirectional = throughAll;

            (double centerXM, double centerYM) = GetSketchCoordinate(parameters, _isFourHoleRequest);
            Logger.Info($"拉伸切除参数：形状={shape}，深度={depthMm}mm，完全贯穿={throughAll}，中心坐标=({centerXM * 1000}, {centerYM * 1000})mm");

            string sketchName = DrawSketch(targetPlane, shape, parameters, centerXM, centerYM);
            if (string.IsNullOrEmpty(sketchName)) throw new Exception("草图绘制失败");

            // 核心修复1：强制选中草图+实体，确保切除有目标
            _activeModel.ClearSelection2(true);
            // 1. 选中草图
            bool sketchSelected = _activeModel.Extension.SelectByID2(sketchName, "SKETCH", 0, 0, 0, true, 0, null, 0);
            if (!sketchSelected) throw new Exception("草图选中失败");
            // 2. 选中零件中的所有实体，确保切除目标正确
            bool bodySelected = _activeModel.Extension.SelectByID2("", "SOLIDBODY", 0, 0, 0, true, 0, null, 0);
            if (!bodySelected) Logger.Warning("实体选中失败，将使用自动选择");
            Logger.Info("草图+实体已选中，准备执行切除");

            try
            {
                Logger.Info("正在执行【纯API拉伸切除】");
                IFeatureManager featureManager = _activeModel.FeatureManager;

                // 核心修复2：FeatureCut4参数100%对齐SolidWorks规范
                double draftRad = GetDraftAngleRad(parameters);
                Feature cut = CallFeatureCut4(
                    featureManager, isBidirectional, endCondition, depthM, throughAll, draftRad, false);
                if (cut == null && !throughAll)
                {
                    Logger.Info("盲切第一次方向未切到实体，反向重试");
                    cut = CallFeatureCut4(
                        featureManager, isBidirectional, endCondition, depthM, throughAll, draftRad, true);
                }

                if (cut == null)
                {
                    throw new InvalidOperationException("拉伸切除创建失败：FeatureCut4 返回空");
                }

                _lastCreatedFeatureName = cut.Name;
                Logger.Info("【纯API拉伸切除成功！】特征创建完成");
            }
            catch (Exception ex1)
            {
                Logger.Warning("纯API切除失败，切换到兜底方案", ex1);
                ExecuteExtrusionFallback(depthMm, true, throughAll);
            }
        }
        private Feature CallFeatureCut4(
            IFeatureManager featureManager,
            bool isBidirectional,
            int endCondition,
            double depthM,
            bool throughAll,
            double draftRad,
            bool flip)
        {
            return featureManager.FeatureCut4(
                Sd: false,
                Flip: flip,
                Dir: isBidirectional,
                T1: endCondition,
                T2: isBidirectional ? endCondition : (int)swEndConditions_e.swEndCondBlind,
                D1: throughAll ? 0 : depthM,
                D2: throughAll ? 0 : depthM,
                Dchk1: false,
                Dchk2: false,
                Ddir1: false,
                Ddir2: false,
                Dang1: draftRad,
                Dang2: 0,
                OffsetReverse1: false,
                OffsetReverse2: false,
                TranslateSurface1: false,
                TranslateSurface2: false,
                NormalCut: false,
                UseFeatScope: false,
                UseAutoSelect: true,
                AssemblyFeatureScope: false,
                AutoSelectComponents: false,
                PropagateFeatureToParts: false,
                T0: (int)swStartConditions_e.swStartSketchPlane,
                StartOffset: 0,
                FlipStartOffset: false,
                OptimizeGeometry: true);
        }
        #endregion

    }
}
