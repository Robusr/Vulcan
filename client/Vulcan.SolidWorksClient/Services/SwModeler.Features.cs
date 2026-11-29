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
            SelectEdgesForFeature(parameters);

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
            SelectEdgesForFeature(parameters);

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

        private void SelectEdgesForFeature(Dictionary<string, object> parameters)
        {
            string mode = GetString(parameters, "edges", "all").Trim().ToLowerInvariant();
            if (mode.Length == 0 || mode == "all")
            {
                SelectAllEdges();
                return;
            }

            _activeModel.ClearSelection2(true);
            int selected;
            switch (mode)
            {
                case "axis_x":
                    selected = SelectEdgesAlongAxis("x", 0);
                    break;
                case "axis_y":
                    selected = SelectEdgesAlongAxis("y", 0);
                    break;
                case "axis_z":
                    selected = SelectEdgesAlongAxis("z", 0);
                    break;
                case "circular":
                    selected = SelectCircularEdges(0);
                    break;
                default:
                    SelectAllEdges();
                    return;
            }

            if (selected == 0)
            {
                throw new InvalidOperationException(
                    $"没有匹配的边（筛选：{mode}），无法创建圆角或倒角");
            }
            Logger.Info($"已选中 {selected} 条边（筛选：{mode}）");
        }

        private int SelectEdgesAlongAxis(string axis, int mark)
        {
            PartDoc part = _activeModel as PartDoc;
            if (part == null) return 0;
            object[] bodies = part.GetBodies2((int)swBodyType_e.swSolidBody, false) as object[];
            if (bodies == null) return 0;

            SelectData selectData = CreateSelectData(mark);
            int count = 0;
            foreach (object bodyObject in bodies)
            {
                Body2 body = bodyObject as Body2;
                if (body == null) continue;
                object[] edges = body.GetEdges() as object[];
                if (edges == null) continue;
                foreach (object edgeObject in edges)
                {
                    Edge edge = edgeObject as Edge;
                    if (edge == null) continue;
                    Vertex v1 = edge.GetStartVertex() as Vertex;
                    Vertex v2 = edge.GetEndVertex() as Vertex;
                    if (v1 == null || v2 == null) continue;
                    double[] p1 = ToDoubleArray(v1.GetPoint());
                    double[] p2 = ToDoubleArray(v2.GetPoint());
                    if (p1 == null || p2 == null || p1.Length < 3 || p2.Length < 3) continue;

                    double dx = p2[0] - p1[0];
                    double dy = p2[1] - p1[1];
                    double dz = p2[2] - p1[2];
                    double length = Math.Sqrt(dx * dx + dy * dy + dz * dz);
                    if (length < 1e-6) continue;
                    double dominant = axis == "x" ? Math.Abs(dx) / length
                        : axis == "y" ? Math.Abs(dy) / length
                        : Math.Abs(dz) / length;
                    if (dominant <= 0.9) continue;

                    Entity entity = edge as Entity;
                    if (entity != null && entity.Select4(true, selectData))
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        private int SelectCircularEdges(int mark)
        {
            PartDoc part = _activeModel as PartDoc;
            if (part == null) return 0;
            object[] bodies = part.GetBodies2((int)swBodyType_e.swSolidBody, false) as object[];
            if (bodies == null) return 0;

            SelectData selectData = CreateSelectData(mark);
            int count = 0;
            foreach (object bodyObject in bodies)
            {
                Body2 body = bodyObject as Body2;
                if (body == null) continue;
                object[] edges = body.GetEdges() as object[];
                if (edges == null) continue;
                foreach (object edgeObject in edges)
                {
                    Edge edge = edgeObject as Edge;
                    if (edge == null) continue;
                    Curve curve = edge.GetCurve() as Curve;
                    if (curve == null || !curve.IsCircle()) continue;
                    Entity entity = edge as Entity;
                    if (entity != null && entity.Select4(true, selectData))
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        private static string GetEndConditionName(Dictionary<string, object> parameters)
        {
            string endCondition = GetString(parameters, "end_condition", string.Empty)
                .Trim()
                .ToLowerInvariant();
            if (endCondition.Length > 0)
            {
                return endCondition;
            }
            return GetBool(parameters, "through_all", false) ? "through_all" : "blind";
        }

        private static Dictionary<string, object> ResolveThreadParameters(
            Dictionary<string, object> parameters)
        {
            string thread = GetString(parameters, "thread", string.Empty).Trim();
            if (thread.Length == 0)
            {
                return parameters;
            }

            string style = GetString(parameters, "hole_style", "clearance");
            string fit = GetString(parameters, "fit", "normal");
            double diameter;
            string error;
            if (!StandardHoles.TryResolveDiameter(
                thread, style, fit, out diameter, out error))
            {
                throw new InvalidOperationException(error);
            }

            var effective = new Dictionary<string, object>(parameters);
            effective["diameter"] = diameter;
            effective["shape"] = "circle";
            Logger.Info(
                $"标准孔：thread={thread}，hole_style={style}，fit={fit}，diameter={diameter}mm");
            return effective;
        }

        private string DrawSketchForFeature(
            Dictionary<string, object> parameters,
            string targetPlane,
            string shape,
            double centerXM,
            double centerYM)
        {
            Feature offsetPlane = ResolveOffsetPlane(parameters, targetPlane);
            if (offsetPlane != null)
            {
                return DrawSketchOnPlane(
                    offsetPlane,
                    targetPlane + " offset",
                    shape,
                    parameters,
                    centerXM,
                    centerYM);
            }
            return DrawSketch(targetPlane, shape, parameters, centerXM, centerYM);
        }

        private Feature ResolveOffsetPlane(
            Dictionary<string, object> parameters,
            string targetPlane)
        {
            if (parameters == null || !parameters.ContainsKey("plane_offset"))
            {
                return null;
            }
            double offsetMm = GetDouble(parameters, "plane_offset", 0);
            if (Math.Abs(offsetMm) < 1e-9)
            {
                return null;
            }
            return CreateOffsetPlane(targetPlane, offsetMm);
        }

        private Feature CreateOffsetPlane(string targetPlane, double offsetMm)
        {
            Feature basePlane = FindPlaneFeature(targetPlane);
            if (basePlane == null)
            {
                throw new InvalidOperationException("未找到基准面：" + targetPlane);
            }

            _activeModel.ClearSelection2(true);
            if (!basePlane.Select2(false, 0))
            {
                throw new InvalidOperationException("偏移基准面的参考面选择失败");
            }

            double offsetM = Math.Abs(offsetMm) / 1000.0;
            int constraint = (int)swRefPlaneReferenceConstraints_e
                .swRefPlaneReferenceConstraint_Distance;
            if (offsetMm < 0)
            {
                constraint |= (int)swRefPlaneReferenceConstraints_e
                    .swRefPlaneReferenceConstraint_OptionFlip;
            }

            Feature plane = _activeModel.FeatureManager.InsertRefPlane(
                constraint, offsetM, 0, 0, 0, 0);
            _activeModel.ClearSelection2(true);
            if (plane == null)
            {
                throw new InvalidOperationException("偏移基准面创建失败");
            }

            Logger.Info($"已创建偏移基准面：{plane.Name}，偏移 {offsetMm}mm");
            return plane;
        }

        private sealed class DimensionEdit
        {
            public string fullName;
            public double oldValue;
            public double newValue;
        }

        private void ApplyDimensionEdit(Dictionary<string, object> parameters)
        {
            string fullName = GetString(parameters, "dimension", string.Empty).Trim();
            if (fullName.Length == 0)
            {
                throw new InvalidOperationException("修改尺寸时缺少 dimension");
            }
            double valueMm = GetDouble(parameters, "value", double.NaN);
            if (double.IsNaN(valueMm) || valueMm <= 0)
            {
                throw new InvalidOperationException("修改尺寸时 value 必须大于 0");
            }

            Dimension dimension = FindDimension(fullName);
            if (dimension == null)
            {
                throw new InvalidOperationException("找不到尺寸：" + fullName);
            }

            double oldValue = dimension.SystemValue;
            double newValue = valueMm / 1000.0;
            dimension.SetSystemValue3(
                newValue,
                (int)swSetValueInConfiguration_e.swSetValue_InThisConfiguration,
                null);
            _activeModel.EditRebuild3();

            double applied = dimension.SystemValue;
            if (Math.Abs(applied - newValue) > 1e-6)
            {
                throw new InvalidOperationException("尺寸设置未生效：" + fullName);
            }

            _runEdits.Add(new DimensionEdit
            {
                fullName = fullName,
                oldValue = oldValue,
                newValue = newValue
            });
            _lastCreatedFeatureName = null;
            Logger.Info(
                $"尺寸修改：{fullName} {oldValue * 1000.0:0.###}mm -> {valueMm:0.###}mm");
        }

        private Dimension FindDimension(string fullName)
        {
            if (_activeModel == null || string.IsNullOrEmpty(fullName))
            {
                return null;
            }

            Feature feature = _activeModel.FirstFeature() as Feature;
            while (feature != null)
            {
                object current = feature.GetFirstDisplayDimension();
                while (current != null)
                {
                    DisplayDimension display = current as DisplayDimension;
                    Dimension dimension = display == null
                        ? null
                        : display.GetDimension() as Dimension;
                    if (dimension != null
                        && string.Equals(
                            dimension.FullName,
                            fullName,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        return dimension;
                    }
                    current = feature.GetNextDisplayDimension(current);
                }
                feature = feature.GetNextFeature() as Feature;
            }
            return null;
        }

        private int CountSolidBodies()
        {
            PartDoc part = _activeModel as PartDoc;
            if (part == null) return 0;
            object[] bodies = part.GetBodies2(
                (int)swBodyType_e.swSolidBody, false) as object[];
            return bodies == null ? 0 : bodies.Length;
        }

        private static int EndConditionValue(string endCondition)
        {
            switch (endCondition)
            {
                case "through_all":
                    return (int)swEndConditions_e.swEndCondThroughAll;
                case "through_next":
                    return (int)swEndConditions_e.swEndCondUpToNext;
                case "mid_plane":
                    return (int)swEndConditions_e.swEndCondMidPlane;
                default:
                    return (int)swEndConditions_e.swEndCondBlind;
            }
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
            string endCondition = GetEndConditionName(parameters);
            double depth2Mm = GetDouble(parameters, "depth2", 0);
            bool twoSided = endCondition == "blind" && depth2Mm > 0;
            int endConditionValue = EndConditionValue(endCondition);
            double d1 = (endCondition == "blind" || endCondition == "mid_plane") ? depthM : 0;
            double d2 = twoSided ? depth2Mm / 1000.0 : 0;

            parameters.TryGetValue("shape", out object shapeObj);
            string shape = shapeObj?.ToString()?.ToLower() ?? "circle";
            if (!_supportedShapes.Contains(shape))
            {
                Logger.Warning($"不支持的形状：{shape}，默认使用圆形");
                shape = "circle";
            }

            (double centerXM, double centerYM) = GetSketchCoordinate(parameters, false);
            Logger.Info($"拉伸凸台参数：形状={shape}，深度={depthMm}mm，终止条件={endCondition}，双向={twoSided}");

            string sketchReference = GetString(parameters, "seed", string.Empty).Trim();
            string sketchName;
            if (sketchReference.Length > 0)
            {
                sketchName = sketchReference;
                Logger.Info($"使用现有草图：{sketchName}");
            }
            else
            {
                sketchName = DrawSketchForFeature(
                    parameters, targetPlane, shape, centerXM, centerYM);
            }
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

                Feature extrusion = featureManager.FeatureExtrusion3(
                    Sd: !twoSided,
                    Flip: false,
                    Dir: false,
                    T1: endConditionValue,
                    T2: (int)swEndConditions_e.swEndCondBlind,
                    D1: d1,
                    D2: d2,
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
                bool canFallback = !twoSided
                    && (endCondition == "blind" || endCondition == "through_all");
                if (!canFallback)
                {
                    Logger.Warning("纯API拉伸失败，当前终止条件不支持兜底", ex1);
                    throw;
                }
                Logger.Warning("纯API拉伸失败，切换到兜底方案", ex1);
                ExecuteExtrusionFallback(
                    depthMm, false, endCondition == "through_all");
            }
        }
        #endregion

        #region 核心特征：拉伸切除（100%生效最终版）
        private void CreateCutFeature(Dictionary<string, object> parameters)
        {
            parameters = ResolveThreadParameters(parameters);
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

            string endCondition = GetEndConditionName(parameters);
            double depth2Mm = GetDouble(parameters, "depth2", 0);
            bool twoSided = endCondition == "blind" && depth2Mm > 0;

            bool singleDirection;
            bool reverse;
            int endCondition1;
            int endCondition2;
            double depth1;
            double depth2;
            if (endCondition == "through_all")
            {
                // Preserve the existing bidirectional through-all cut.
                singleDirection = false;
                reverse = true;
                endCondition1 = (int)swEndConditions_e.swEndCondThroughAll;
                endCondition2 = endCondition1;
                depth1 = 0;
                depth2 = 0;
            }
            else if (endCondition == "mid_plane")
            {
                singleDirection = true;
                reverse = false;
                endCondition1 = (int)swEndConditions_e.swEndCondMidPlane;
                endCondition2 = (int)swEndConditions_e.swEndCondBlind;
                depth1 = depthM;
                depth2 = 0;
            }
            else if (endCondition == "through_next")
            {
                singleDirection = true;
                reverse = false;
                endCondition1 = (int)swEndConditions_e.swEndCondThroughNext;
                endCondition2 = (int)swEndConditions_e.swEndCondBlind;
                depth1 = 0;
                depth2 = 0;
            }
            else
            {
                singleDirection = false;
                reverse = false;
                endCondition1 = (int)swEndConditions_e.swEndCondBlind;
                endCondition2 = endCondition1;
                depth1 = depthM;
                depth2 = twoSided ? depth2Mm / 1000.0 : depthM;
            }

            (double centerXM, double centerYM) = GetSketchCoordinate(parameters, _isFourHoleRequest);
            Logger.Info($"拉伸切除参数：形状={shape}，深度={depthMm}mm，终止条件={endCondition}，双向={twoSided}，中心坐标=({centerXM * 1000}, {centerYM * 1000})mm");

            string sketchReference = GetString(parameters, "seed", string.Empty).Trim();
            string sketchName;
            if (sketchReference.Length > 0)
            {
                sketchName = sketchReference;
                Logger.Info($"使用现有草图：{sketchName}");
            }
            else
            {
                sketchName = DrawSketchForFeature(
                    parameters, targetPlane, shape, centerXM, centerYM);
            }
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
                    featureManager,
                    singleDirection,
                    reverse,
                    endCondition1,
                    depth1,
                    endCondition2,
                    depth2,
                    draftRad,
                    false);
                if (cut == null && endCondition == "blind" && !twoSided)
                {
                    Logger.Info("盲切第一次方向未切到实体，反向重试");
                    cut = CallFeatureCut4(
                        featureManager,
                        singleDirection,
                        reverse,
                        endCondition1,
                        depth1,
                        endCondition2,
                        depth2,
                        draftRad,
                        true);
                }

                if (cut == null
                    && endCondition == "through_next"
                    && CountSolidBodies() == 1)
                {
                    // A datum-plane sketch may not expose a next face to SolidWorks.
                    // With one solid body, a through-all cut is geometrically equal.
                    Logger.Info("成形到下一面无法解析，单实体时退化为完全贯穿");
                    int throughAllValue = (int)swEndConditions_e.swEndCondThroughAll;
                    cut = CallFeatureCut4(
                        featureManager,
                        false,
                        true,
                        throughAllValue,
                        0,
                        throughAllValue,
                        0,
                        draftRad,
                        false);
                    if (cut != null)
                    {
                        endCondition = "through_all";
                    }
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
                bool canFallback = !twoSided
                    && (endCondition == "blind" || endCondition == "through_all");
                if (!canFallback)
                {
                    Logger.Warning("纯API切除失败，当前终止条件不支持兜底", ex1);
                    throw;
                }
                Logger.Warning("纯API切除失败，切换到兜底方案", ex1);
                ExecuteExtrusionFallback(
                    depthMm, true, endCondition == "through_all");
            }
        }
        private Feature CallFeatureCut4(
            IFeatureManager featureManager,
            bool singleDirection,
            bool reverse,
            int endCondition1,
            double depth1,
            int endCondition2,
            double depth2,
            double draftRad,
            bool flip)
        {
            return featureManager.FeatureCut4(
                Sd: singleDirection,
                Flip: flip,
                Dir: reverse,
                T1: endCondition1,
                T2: endCondition2,
                D1: depth1,
                D2: depth2,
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
