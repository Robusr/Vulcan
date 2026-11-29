using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using Vulcan.SolidWorksClient.Models;

namespace Vulcan.SolidWorksClient.Services
{
    public partial class SwModeler
    {
        #region 草图绘制（确保在实体范围内）
        private string DrawSketch(string targetPlane, string shape, Dictionary<string, object> parameters, double centerXM, double centerYM)
        {
            Logger.Info($"正在查找基准面：{targetPlane}");
            Feature targetPlaneFeature = FindPlaneFeature(targetPlane);
            if (targetPlaneFeature == null) throw new Exception($"未找到基准面：{targetPlane}");
            return DrawSketchOnPlane(
                targetPlaneFeature, targetPlane, shape, parameters, centerXM, centerYM);
        }

        private string DrawSketchOnPlane(
            Feature planeFeature,
            string label,
            string shape,
            Dictionary<string, object> parameters,
            double centerXM,
            double centerYM)
        {
            if (planeFeature == null) throw new Exception($"未找到基准面：{label}");

            bool isPlaneSelected = planeFeature.Select2(false, 0);
            if (!isPlaneSelected) throw new Exception($"基准面 {label} 选择失败");
            Logger.Info($"基准面 {label} 选择成功");

            _sketchManager.InsertSketch(true);
            Logger.Info("已进入草图环境");

            switch (shape.ToLower().Trim())
            {
                case "circle":
                    DrawCircle(parameters, centerXM, centerYM);
                    break;
                case "rectangle":
                    DrawRectangle(parameters, centerXM, centerYM);
                    break;
                case "polygon":
                    DrawPolygon(parameters, centerXM, centerYM);
                    break;
                case "ellipse":
                    DrawEllipse(parameters, centerXM, centerYM);
                    break;
                case "slot":
                    DrawSlot(parameters, centerXM, centerYM);
                    break;
            }

            TryAddProfileDimensions(shape, parameters, centerXM, centerYM);

            _activeModel.ClearSelection2(true);
            _sketchManager.InsertSketch(true);
            string sketchName = GetLastSketchName();
            Logger.Info($"已退出草图环境，草图名称：{sketchName}");
            RecordSketchDimensionRoles(shape, sketchName);
            return sketchName;
        }

        private void CreateFreeformSketch(Dictionary<string, object> parameters)
        {
            string targetPlane = GetPlaneName(parameters);
            Feature plane = ResolveOffsetPlane(parameters, targetPlane);
            if (plane == null)
            {
                plane = FindPlaneFeature(targetPlane);
            }
            if (plane == null)
            {
                throw new InvalidOperationException("自由草图：未找到基准面 " + targetPlane);
            }
            if (!plane.Select2(false, 0))
            {
                throw new InvalidOperationException("自由草图：基准面选择失败");
            }

            List<Dictionary<string, object>> segments =
                GetDictionaryList(parameters, "segments");
            if (segments == null || segments.Count == 0)
            {
                throw new InvalidOperationException("自由草图：segments 不能为空");
            }

            _sketchManager.InsertSketch(true);
            bool closed = GetBool(parameters, "closed", false);
            double[] firstPoint = null;
            double[] lastPoint = null;

            foreach (Dictionary<string, object> segment in segments)
            {
                string segmentType = GetString(segment, "type", "line")
                    .Trim()
                    .ToLowerInvariant();
                switch (segmentType)
                {
                    case "line":
                    {
                        double[] p1 = PointMm(segment, "x1", "y1");
                        double[] p2 = PointMm(segment, "x2", "y2");
                        _sketchManager.CreateLine(p1[0], p1[1], 0, p2[0], p2[1], 0);
                        if (firstPoint == null)
                        {
                            firstPoint = p1;
                        }
                        lastPoint = p2;
                        break;
                    }
                    case "circle":
                    {
                        double cx = GetDouble(segment, "cx", 0) / 1000.0;
                        double cy = GetDouble(segment, "cy", 0) / 1000.0;
                        double radius = GetDouble(segment, "radius", 0) / 1000.0;
                        if (radius <= 0)
                        {
                            throw new InvalidOperationException("自由草图：圆的半径必须大于 0");
                        }
                        _sketchManager.CreateCircle(cx, cy, 0, cx + radius, cy, 0);
                        break;
                    }
                    case "arc":
                    {
                        double cx = GetDouble(segment, "cx", 0) / 1000.0;
                        double cy = GetDouble(segment, "cy", 0) / 1000.0;
                        double radius = GetDouble(segment, "radius", 0) / 1000.0;
                        double startAngle = GetDouble(segment, "start_angle", 0);
                        double endAngle = GetDouble(segment, "end_angle", 0);
                        if (radius <= 0)
                        {
                            throw new InvalidOperationException("自由草图：圆弧的半径必须大于 0");
                        }
                        double a1 = startAngle * Math.PI / 180.0;
                        double a2 = endAngle * Math.PI / 180.0;
                        double[] start = { cx + radius * Math.Cos(a1), cy + radius * Math.Sin(a1) };
                        double[] end = { cx + radius * Math.Cos(a2), cy + radius * Math.Sin(a2) };
                        int direction = endAngle >= startAngle ? 1 : -1;
                        _sketchManager.CreateArc(
                            cx, cy, 0, start[0], start[1], 0, end[0], end[1], 0,
                            (short)direction);
                        if (firstPoint == null)
                        {
                            firstPoint = start;
                        }
                        lastPoint = end;
                        break;
                    }
                    case "polyline":
                    {
                        List<double[]> points = GetPointList(segment, "points");
                        if (points == null || points.Count < 2)
                        {
                            throw new InvalidOperationException(
                                "自由草图：polyline 需要至少两个点");
                        }
                        for (int i = 1; i < points.Count; i++)
                        {
                            _sketchManager.CreateLine(
                                points[i - 1][0], points[i - 1][1], 0,
                                points[i][0], points[i][1], 0);
                        }
                        if (firstPoint == null)
                        {
                            firstPoint = points[0];
                        }
                        lastPoint = points[points.Count - 1];
                        break;
                    }
                    default:
                        throw new InvalidOperationException(
                            "自由草图：不支持的段类型 " + segmentType);
                }
            }

            if (closed && firstPoint != null && lastPoint != null
                && (Math.Abs(firstPoint[0] - lastPoint[0]) > 1e-9
                    || Math.Abs(firstPoint[1] - lastPoint[1]) > 1e-9))
            {
                _sketchManager.CreateLine(
                    lastPoint[0], lastPoint[1], 0, firstPoint[0], firstPoint[1], 0);
            }

            _activeModel.ClearSelection2(true);
            _sketchManager.InsertSketch(true);
            string sketchName = GetLastSketchName();
            _lastCreatedFeatureName = sketchName;
            Logger.Info($"已创建自由草图：{sketchName}，段数={segments.Count}");
        }

        private static double[] PointMm(
            Dictionary<string, object> segment, string xKey, string yKey)
        {
            return new[]
            {
                GetDouble(segment, xKey, 0) / 1000.0,
                GetDouble(segment, yKey, 0) / 1000.0
            };
        }

        private static List<Dictionary<string, object>> GetDictionaryList(
            Dictionary<string, object> parameters, string key)
        {
            if (parameters == null
                || !parameters.TryGetValue(key, out object value)
                || value == null)
            {
                return null;
            }

            if (value is List<Dictionary<string, object>> typed)
            {
                return typed;
            }

            var result = new List<Dictionary<string, object>>();
            JArray array = value as JArray;
            if (array != null)
            {
                foreach (JToken token in array)
                {
                    JObject obj = token as JObject;
                    if (obj != null)
                    {
                        result.Add(obj.ToObject<Dictionary<string, object>>());
                    }
                }
                return result;
            }

            object[] items = value as object[];
            if (items != null)
            {
                foreach (object item in items)
                {
                    if (item is Dictionary<string, object> dictionary)
                    {
                        result.Add(dictionary);
                    }
                    else if (item is JObject jObject)
                    {
                        result.Add(jObject.ToObject<Dictionary<string, object>>());
                    }
                }
            }
            return result;
        }

        private static List<double[]> GetPointList(
            Dictionary<string, object> segment, string key)
        {
            if (segment == null
                || !segment.TryGetValue(key, out object value)
                || value == null)
            {
                return null;
            }

            var result = new List<double[]>();
            JArray array = value as JArray;
            if (array != null)
            {
                foreach (JToken token in array)
                {
                    JArray pair = token as JArray;
                    if (pair != null && pair.Count >= 2)
                    {
                        result.Add(new[]
                        {
                            Convert.ToDouble(pair[0]) / 1000.0,
                            Convert.ToDouble(pair[1]) / 1000.0
                        });
                    }
                }
                return result;
            }

            object[] items = value as object[];
            if (items != null)
            {
                foreach (object item in items)
                {
                    if (item is double[] doubles && doubles.Length >= 2)
                    {
                        result.Add(new[] { doubles[0] / 1000.0, doubles[1] / 1000.0 });
                    }
                    else if (item is object[] objects && objects.Length >= 2)
                    {
                        result.Add(new[]
                        {
                            Convert.ToDouble(objects[0]) / 1000.0,
                            Convert.ToDouble(objects[1]) / 1000.0
                        });
                    }
                    else if (item is JArray pair && pair.Count >= 2)
                    {
                        result.Add(new[]
                        {
                            Convert.ToDouble(pair[0]) / 1000.0,
                            Convert.ToDouble(pair[1]) / 1000.0
                        });
                    }
                }
            }
            return result;
        }

        private string GetLastSketchName()
        {
            Feature lastSketchFeature = null;
            Feature currentFeature = _activeModel.FirstFeature() as Feature;

            while (currentFeature != null)
            {
                if (currentFeature.GetTypeName2() == "ProfileFeature")
                {
                    lastSketchFeature = currentFeature;
                }
                currentFeature = currentFeature.GetNextFeature() as Feature;
            }

            return lastSketchFeature?.Name;
        }

        private void DrawCircle(Dictionary<string, object> parameters, double centerXM, double centerYM)
        {
            parameters.TryGetValue("diameter", out object diaObj);
            double diameterMm = diaObj != null ? Convert.ToDouble(diaObj) : 50.0;
            double radiusM = (diameterMm / 2) / 1000.0;

            _sketchManager.CreateCircle(centerXM, centerYM, 0, centerXM + radiusM, centerYM, 0);
            Logger.Info($"已绘制圆形草图，直径：{diameterMm}mm，中心：({centerXM * 1000}, {centerYM * 1000})mm");
        }

        private void DrawRectangle(Dictionary<string, object> parameters, double centerXM, double centerYM)
        {
            parameters.TryGetValue("length", out object lenObj);
            double lengthMm = lenObj != null ? Convert.ToDouble(lenObj) : 100.0;
            double lengthM = lengthMm / 1000.0;

            parameters.TryGetValue("width", out object widthObj);
            double widthMm = widthObj != null ? Convert.ToDouble(widthObj) : 50.0;
            double widthM = widthMm / 1000.0;

            double x1 = centerXM - lengthM / 2;
            double y1 = centerYM - widthM / 2;
            double x2 = centerXM + lengthM / 2;
            double y2 = centerYM + widthM / 2;

            _sketchManager.CreateCornerRectangle(x1, y1, 0, x2, y2, 0);
            Logger.Info($"已绘制矩形草图，尺寸：{lengthMm}mm × {widthMm}mm");
        }

        private void DrawPolygon(Dictionary<string, object> parameters, double centerXM, double centerYM)
        {
            parameters.TryGetValue("sides", out object sidesObj);
            int sides = sidesObj != null ? Convert.ToInt32(sidesObj) : 6;
            sides = sides < 3 ? 3 : sides > 100 ? 100 : sides;

            parameters.TryGetValue("diameter", out object diaObj);
            double diameterMm = diaObj != null ? Convert.ToDouble(diaObj) : 50.0;
            double radiusM = (diameterMm / 2) / 1000.0;

            _sketchManager.CreatePolygon(centerXM, centerYM, 0, centerXM + radiusM, centerYM, sides, 0, true);
            Logger.Info($"已绘制正多边形草图，边数：{sides}，外接圆直径：{diameterMm}mm");
        }

        private void DrawEllipse(Dictionary<string, object> parameters, double centerXM, double centerYM)
        {
            parameters.TryGetValue("major_axis", out object majorObj);
            double majorAxisMm = majorObj != null ? Convert.ToDouble(majorObj) : 100.0;
            double majorRadiusM = (majorAxisMm / 2) / 1000.0;

            parameters.TryGetValue("minor_axis", out object minorObj);
            double minorAxisMm = minorObj != null ? Convert.ToDouble(minorObj) : 50.0;
            double minorRadiusM = (minorAxisMm / 2) / 1000.0;

            _sketchManager.CreateEllipse(centerXM, centerYM, 0, centerXM + majorRadiusM, centerYM, 0, centerXM, centerYM + minorRadiusM, 0);
            Logger.Info($"已绘制椭圆草图，长轴：{majorAxisMm}mm，短轴：{minorAxisMm}mm");
        }

        private void DrawSlot(Dictionary<string, object> parameters, double centerXM, double centerYM)
        {
            parameters.TryGetValue("length", out object lenObj);
            double lengthMm = lenObj != null ? Convert.ToDouble(lenObj) : 100.0;
            double lengthM = lengthMm / 1000.0;

            parameters.TryGetValue("width", out object widthObj);
            double widthMm = widthObj != null ? Convert.ToDouble(widthObj) : 20.0;
            double radiusM = (widthMm / 2) / 1000.0;

            double halfLength = lengthM / 2;
            double centerX1 = centerXM - halfLength + radiusM;
            double centerX2 = centerXM + halfLength - radiusM;

            _sketchManager.CreateArc(centerX1, centerYM, 0, centerX1, centerYM + radiusM, 0, centerX1, centerYM - radiusM, 0, -1);
            _sketchManager.CreateArc(centerX2, centerYM, 0, centerX2, centerYM - radiusM, 0, centerX2, centerYM + radiusM, 0, -1);
            _sketchManager.CreateLine(centerX1, centerYM + radiusM, 0, centerX2, centerYM + radiusM, 0);
            _sketchManager.CreateLine(centerX1, centerYM - radiusM, 0, centerX2, centerYM - radiusM, 0);

            Logger.Info($"已绘制直槽口草图，长度：{lengthMm}mm，宽度：{widthMm}mm");
        }

        #region 草图参数化：驱动尺寸与几何关系
        private void TryAddProfileDimensions(
            string shape,
            Dictionary<string, object> parameters,
            double centerXM,
            double centerYM)
        {
            try
            {
                Sketch sketch = _activeModel.SketchManager.ActiveSketch;
                if (sketch == null)
                {
                    Logger.Info("草图参数化：当前没有活动草图，跳过尺寸");
                    return;
                }

                object[] segments = sketch.GetSketchSegments() as object[];
                if (segments == null || segments.Length == 0)
                {
                    return;
                }

                switch ((shape ?? string.Empty).ToLowerInvariant())
                {
                    case "circle":
                        DimensionCircle(segments, parameters, centerXM, centerYM);
                        break;
                    case "rectangle":
                        DimensionRectangle(segments, parameters, centerXM, centerYM);
                        break;
                    case "polygon":
                        DimensionPolygon(segments, parameters, centerXM, centerYM);
                        break;
                    case "slot":
                        DimensionSlot(sketch, segments, parameters, centerXM, centerYM);
                        break;
                    default:
                        Logger.Info($"草图参数化：{shape} 暂不添加驱动尺寸");
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Warning("草图参数化标注失败，已跳过", ex);
            }
            finally
            {
                _activeModel.ClearSelection2(true);
            }
        }

        private void DimensionCircle(
            object[] segments,
            Dictionary<string, object> parameters,
            double centerXM,
            double centerYM)
        {
            SketchSegment circle = null;
            foreach (object item in segments)
            {
                SketchSegment segment = item as SketchSegment;
                if (segment == null)
                {
                    continue;
                }
                Curve curve = segment.GetCurve() as Curve;
                if (curve != null && curve.IsCircle())
                {
                    circle = segment;
                    break;
                }
            }
            if (circle == null)
            {
                return;
            }

            double diameterM = GetDouble(parameters, "diameter", 50.0) / 1000.0;
            if (diameterM <= 0)
            {
                return;
            }

            SelectSegment(circle);
            DisplayDimension dimension = _activeModel.AddDimension2(
                centerXM + diameterM / 2.0 + 0.02,
                centerYM + diameterM / 2.0 + 0.02,
                0) as DisplayDimension;
            ApplyDimensionValue(dimension, diameterM);
        }

        private void DimensionRectangle(
            object[] segments,
            Dictionary<string, object> parameters,
            double centerXM,
            double centerYM)
        {
            double lengthM = GetDouble(parameters, "length", 100.0) / 1000.0;
            double widthM = GetDouble(parameters, "width", 50.0) / 1000.0;
            if (lengthM <= 0 || widthM <= 0)
            {
                return;
            }

            var lines = new List<SketchSegment>();
            foreach (object item in segments)
            {
                SketchSegment segment = item as SketchSegment;
                if (segment == null)
                {
                    continue;
                }
                Curve curve = segment.GetCurve() as Curve;
                if (curve != null && curve.IsLine())
                {
                    lines.Add(segment);
                }
            }
            if (lines.Count < 2)
            {
                return;
            }

            SketchSegment horizontal = null;
            SketchSegment vertical = null;
            if (Math.Abs(lengthM - widthM) < 1e-9)
            {
                horizontal = lines[0];
                vertical = lines[1];
            }
            else
            {
                foreach (SketchSegment line in lines)
                {
                    double length = line.GetLength();
                    if (horizontal == null && Math.Abs(length - lengthM) < 1e-6)
                    {
                        horizontal = line;
                    }
                    else if (vertical == null && Math.Abs(length - widthM) < 1e-6)
                    {
                        vertical = line;
                    }
                }
            }
            if (horizontal == null || vertical == null)
            {
                Logger.Info("草图参数化：无法区分矩形的长边与宽边，跳过尺寸");
                return;
            }

            SelectSegment(horizontal);
            DisplayDimension lengthDimension = _activeModel.AddDimension2(
                centerXM,
                centerYM - widthM / 2.0 - 0.015,
                0) as DisplayDimension;
            ApplyDimensionValue(lengthDimension, lengthM);

            SelectSegment(vertical);
            DisplayDimension widthDimension = _activeModel.AddDimension2(
                centerXM - lengthM / 2.0 - 0.015,
                centerYM,
                0) as DisplayDimension;
            ApplyDimensionValue(widthDimension, widthM);
        }

        private void DimensionPolygon(
            object[] segments,
            Dictionary<string, object> parameters,
            double centerXM,
            double centerYM)
        {
            SketchSegment edge = null;
            foreach (object item in segments)
            {
                SketchSegment segment = item as SketchSegment;
                if (segment == null)
                {
                    continue;
                }
                Curve curve = segment.GetCurve() as Curve;
                if (curve != null && curve.IsLine())
                {
                    edge = segment;
                    break;
                }
            }
            if (edge == null)
            {
                return;
            }

            int sides = (int)GetDouble(parameters, "sides", 6);
            sides = sides < 3 ? 3 : sides > 100 ? 100 : sides;
            double radiusM = GetDouble(parameters, "diameter", 50.0) / 2000.0;
            if (radiusM <= 0)
            {
                return;
            }

            double sideLengthM = 2.0 * radiusM * Math.Sin(Math.PI / sides);
            SelectSegment(edge);
            DisplayDimension dimension = _activeModel.AddDimension2(
                centerXM,
                centerYM + radiusM + 0.025,
                0) as DisplayDimension;
            ApplyDimensionValue(dimension, sideLengthM);
        }

        private void DimensionSlot(
            Sketch sketch,
            object[] segments,
            Dictionary<string, object> parameters,
            double centerXM,
            double centerYM)
        {
            double lengthM = GetDouble(parameters, "length", 100.0) / 1000.0;
            double widthM = GetDouble(parameters, "width", 20.0) / 1000.0;
            double radiusM = widthM / 2.0;
            if (lengthM <= widthM || radiusM <= 0)
            {
                return;
            }

            var arcs = new List<SketchSegment>();
            var lines = new List<SketchSegment>();
            foreach (object item in segments)
            {
                SketchSegment segment = item as SketchSegment;
                if (segment == null)
                {
                    continue;
                }
                Curve curve = segment.GetCurve() as Curve;
                if (curve == null)
                {
                    continue;
                }
                if (curve.IsCircle())
                {
                    arcs.Add(segment);
                }
                else if (curve.IsLine())
                {
                    lines.Add(segment);
                }
            }

            if (arcs.Count < 2 || lines.Count < 2)
            {
                return;
            }

            double arcCenterX1 = centerXM - lengthM / 2.0 + radiusM;
            double arcCenterX2 = centerXM + lengthM / 2.0 - radiusM;

            SelectSegment(arcs[0]);
            DisplayDimension radiusDimension = _activeModel.AddDimension2(
                arcCenterX1 - radiusM - 0.02,
                centerYM,
                0) as DisplayDimension;
            ApplyDimensionValue(radiusDimension, radiusM);

            AddSlotLengthDimension(arcs[0], arcs[1], centerXM, centerYM, radiusM, lengthM, widthM);

            foreach (SketchSegment line in lines)
            {
                TryAddSketchRelation("sgHORIZONTAL", line, null, "槽口直线水平");
            }

            AddCoincidentJunctions(sketch, centerYM, radiusM, arcCenterX1, arcCenterX2);
        }

        private void AddCoincidentJunctions(
            Sketch sketch,
            double centerYM,
            double radiusM,
            double arcCenterX1,
            double arcCenterX2)
        {
            object[] points = sketch.GetSketchPoints2() as object[];
            if (points == null)
            {
                return;
            }

            var junctions = new[]
            {
                new[] { arcCenterX1, centerYM + radiusM },
                new[] { arcCenterX1, centerYM - radiusM },
                new[] { arcCenterX2, centerYM + radiusM },
                new[] { arcCenterX2, centerYM - radiusM }
            };

            foreach (double[] junction in junctions)
            {
                var matches = new List<SketchPoint>();
                foreach (object item in points)
                {
                    SketchPoint point = item as SketchPoint;
                    if (point == null)
                    {
                        continue;
                    }
                    if (Math.Abs(point.X - junction[0]) < 1e-6 &&
                        Math.Abs(point.Y - junction[1]) < 1e-6)
                    {
                        matches.Add(point);
                        if (matches.Count == 2)
                        {
                            break;
                        }
                    }
                }

                if (matches.Count < 2)
                {
                    continue;
                }

                _activeModel.ClearSelection2(true);
                (matches[0] as Entity)?.Select4(true, null);
                (matches[1] as Entity)?.Select4(true, null);
                try
                {
                    _activeModel.AddRelation("sgCOINCIDENT");
                }
                catch (Exception ex)
                {
                    Logger.Warning("槽口端点重合关系添加失败", ex);
                }
            }
        }

        private bool TryAddSketchRelation(
            string relation,
            SketchSegment first,
            SketchSegment second,
            string description)
        {
            try
            {
                if (first == null)
                {
                    return false;
                }
                _activeModel.ClearSelection2(true);
                if (!first.Select4(false, null))
                {
                    return false;
                }
                if (second != null && !second.Select4(true, null))
                {
                    _activeModel.ClearSelection2(true);
                    return false;
                }
                _activeModel.AddRelation(relation);
                _activeModel.ClearSelection2(true);
                return true;
            }
            catch (Exception ex)
            {
                Logger.Warning($"草图关系添加失败：{description}", ex);
                _activeModel.ClearSelection2(true);
                return false;
            }
        }

        private void AddSlotLengthDimension(
            SketchSegment firstArc,
            SketchSegment secondArc,
            double centerXM,
            double centerYM,
            double radiusM,
            double lengthM,
            double widthM)
        {
            try
            {
                SelectSegment(firstArc);
                if (!secondArc.Select4(true, null))
                {
                    return;
                }

                DisplayDimension displayDimension = _activeModel.SketchManager.AddAlongXDimension(
                    centerXM,
                    centerYM + radiusM + 0.035,
                    0);
                Dimension dimension = displayDimension == null
                    ? null
                    : displayDimension.GetDimension() as Dimension;
                if (dimension == null)
                {
                    return;
                }

                double measured = dimension.SystemValue;
                double centerDistance = lengthM - widthM;
                double gap = centerDistance - widthM;
                if (Math.Abs(measured - centerDistance) < 1e-4)
                {
                    ApplyDimensionValue(displayDimension, centerDistance);
                }
                else if (Math.Abs(measured - gap) < 1e-4)
                {
                    ApplyDimensionValue(displayDimension, gap);
                }
                else
                {
                    Logger.Info(
                        $"槽口长度尺寸测量值 {measured * 1000:0.###}mm 未匹配中心距或间隙，保留测量值");
                }
            }
            catch (Exception ex)
            {
                Logger.Warning("槽口长度尺寸添加失败", ex);
            }
            finally
            {
                _activeModel.ClearSelection2(true);
            }
        }

        private void AddLineLengthDimension(
            SketchSegment segment,
            double placementX,
            double placementY,
            double lengthM)
        {
            if (segment == null || lengthM <= 0)
            {
                return;
            }

            try
            {
                SelectSegment(segment);
                DisplayDimension dimension = _activeModel.AddDimension2(
                    placementX,
                    placementY,
                    0) as DisplayDimension;
                ApplyDimensionValue(dimension, lengthM);
            }
            catch (Exception ex)
            {
                Logger.Warning("草图线段长度尺寸添加失败", ex);
            }
        }

        private void SelectSegment(SketchSegment segment)
        {
            _activeModel.ClearSelection2(true);
            segment.Select4(false, null);
        }

        private void ApplyDimensionValue(DisplayDimension displayDimension, double valueMeters)
        {
            if (displayDimension == null || valueMeters <= 0)
            {
                return;
            }

            Dimension dimension = displayDimension.GetDimension() as Dimension;
            if (dimension == null)
            {
                return;
            }

            dimension.SetSystemValue3(
                valueMeters,
                (int)swSetValueInConfiguration_e.swSetValue_InThisConfiguration,
                null);
        }
        #endregion
        #endregion

    }
}
