using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SwView = SolidWorks.Interop.sldworks.View;
using Vulcan.SolidWorksClient.Models;

namespace Vulcan.SolidWorksClient.Services
{
    public partial class SwModeler
    {
        #region 关系型特征：阵列、镜像、抽壳、拔模
        private void CreateLinearPatternFeature(Dictionary<string, object> parameters)
        {
            string seed = GetSeedFeatureName(parameters);
            string direction = GetString(parameters, "direction", "x").ToLowerInvariant();
            int count = Math.Max(2, (int)GetDouble(parameters, "count", 2));
            double spacingMm = GetDouble(parameters, "spacing", 20.0);
            int count2 = (int)GetDouble(parameters, "count2", 1);
            double spacing2Mm = GetDouble(parameters, "spacing2", 0.0);
            bool flip = GetBool(parameters, "flip", false);

            _activeModel.ClearSelection2(true);
            if (!SelectFeatureByName(seed, 4))
            {
                throw new InvalidOperationException($"线性阵列：找不到种子特征 {seed}");
            }
            if (!SelectEdgeAlongAxis(direction, 1))
            {
                throw new InvalidOperationException($"线性阵列：找不到沿 {direction} 方向的边作为方向参考");
            }
            if (count2 > 1 && spacing2Mm > 0)
            {
                string secondDirection = GetPerpendicularDirection(direction);
                if (!SelectEdgeAlongAxis(secondDirection, 2))
                {
                    throw new InvalidOperationException($"线性阵列：找不到沿 {secondDirection} 方向的边作为第二方向参考");
                }
            }

            Feature pattern = _activeModel.FeatureManager.FeatureLinearPattern5(
                count, spacingMm / 1000.0,
                count2 > 1 ? count2 : 1, spacing2Mm / 1000.0,
                flip, false,
                string.Empty, string.Empty,
                true, false,
                false, false, false, false, false, false, false, false,
                0, 0, false, false);

            if (pattern == null) throw new InvalidOperationException("线性阵列创建失败：FeatureLinearPattern5 返回空");
            _lastCreatedFeatureName = pattern.Name;
            Logger.Info($"线性阵列创建完成：种子={seed}，方向={direction}，数量={count}，间距={spacingMm}mm");
        }

        private void CreateCircularPatternFeature(Dictionary<string, object> parameters)
        {
            string seed = GetSeedFeatureName(parameters);
            string axis = GetString(parameters, "axis", "z").ToLowerInvariant();
            int count = Math.Max(2, (int)GetDouble(parameters, "count", 4));
            double angleDeg = GetDouble(parameters, "angle", 360.0);
            bool equalSpacing = GetBool(parameters, "equal_spacing", true);
            bool flip = GetBool(parameters, "flip", false);
            double angleRad = angleDeg * Math.PI / 180.0;

            string axisName = CreateAxisFromPlanes(axis);
            if (string.IsNullOrEmpty(axisName))
            {
                Logger.Warning("圆周阵列：未能通过两基准面创建基准轴，将使用圆形边兜底");
            }

            Feature pattern = TryCreateCircularViaCreateFeature(seed, axisName, count, angleRad, flip, equalSpacing);
            if (pattern == null)
            {
                pattern = TryCreateCircularLegacy(seed, axisName, count, angleRad, flip, equalSpacing);
            }

            if (pattern == null)
            {
                throw new InvalidOperationException("圆周阵列创建失败：CreateFeature 与旧接口均返回空");
            }
            _lastCreatedFeatureName = pattern.Name;
            Logger.Info($"圆周阵列创建完成：种子={seed}，数量={count}，总角度={angleDeg}度");
        }

        private Feature TryCreateCircularViaCreateFeature(string seed, string axisName, int count, double angleRad, bool flip, bool equalSpacing)
        {
            double spacingRad = equalSpacing ? angleRad / count : angleRad / Math.Max(1, count - 1);
            for (int directionMode = 0; directionMode < 2; directionMode++)
            {
                _activeModel.ClearSelection2(true);
                if (!SelectFeatureByName(seed, 4)) continue;

                bool directionOk;
                if (directionMode == 0)
                {
                    directionOk = !string.IsNullOrEmpty(axisName) &&
                        _activeModel.Extension.SelectByID2(axisName, "AXIS", 0, 0, 0, true, 1, null, 0);
                }
                else
                {
                    directionOk = SelectCircularEdge(1);
                }
                Logger.Info($"圆周 CreateFeature 尝试：方向={(directionMode == 0 ? "基准轴" : "圆形边")}，选择={directionOk}");
                if (!directionOk) continue;

                Feature pattern = null;
                try
                {
                    ICircularPatternFeatureData data = _activeModel.FeatureManager.CreateDefinition(
                        (int)swFeatureNameID_e.swFmCirPattern) as ICircularPatternFeatureData;
                    if (data == null)
                    {
                        Logger.Warning("圆周 CreateFeature：CreateDefinition 返回空");
                        continue;
                    }
                    try
                    {
                        data.TotalInstances = count;
                        data.EqualSpacing = equalSpacing;
                        data.Spacing = spacingRad;
                        data.ReverseDirection = flip;
                        data.GeometryPattern = false;
                        data.Direction2 = false;
                        data.InstancesToVary = false;
                    }
                    catch (Exception settingEx)
                    {
                        Logger.Warning($"圆周 CreateFeature：设置参数失败 {settingEx.Message}，将使用默认参数");
                    }
                    pattern = _activeModel.FeatureManager.CreateFeature(data) as Feature;
                }
                catch (Exception ex)
                {
                    Logger.Warning($"圆周 CreateFeature 异常：{ex.Message}");
                }
                Logger.Info($"圆周 CreateFeature 尝试：方向={(directionMode == 0 ? "基准轴" : "圆形边")}，结果={(pattern != null)}");
                if (pattern != null) return pattern;
            }
            return null;
        }

        private Feature TryCreateCircularLegacy(string seed, string axisName, int count, double angleRad, bool flip, bool equalSpacing)
        {
            int[] seedMarks = new[] { 4, 1, 2 };
            int[] axisMarks = new[] { 1, 16, 2 };
            foreach (int seedMark in seedMarks)
            {
                if (!string.IsNullOrEmpty(axisName))
                {
                    foreach (int axisMark in axisMarks)
                    {
                        _activeModel.ClearSelection2(true);
                        bool seedOk = SelectFeatureByName(seed, seedMark);
                        bool axisOk = _activeModel.Extension.SelectByID2(axisName, "AXIS", 0, 0, 0, true, axisMark, null, 0);
                        if (!seedOk || !axisOk) continue;

                        Feature pattern = CallCircularPatternLegacy(count, angleRad, flip, equalSpacing);
                        Logger.Info($"圆周旧接口尝试：种子Mark={seedMark}，轴Mark={axisMark}，结果={(pattern != null)}");
                        if (pattern != null) return pattern;
                    }
                }

                _activeModel.ClearSelection2(true);
                if (SelectFeatureByName(seed, seedMark) && SelectCircularEdge(1))
                {
                    Feature pattern = CallCircularPatternLegacy(count, angleRad, flip, equalSpacing);
                    Logger.Info($"圆周旧接口尝试：圆边直选，种子Mark={seedMark}，结果={(pattern != null)}");
                    if (pattern != null) return pattern;
                }
            }
            return null;
        }

        private Feature CallCircularPatternLegacy(int count, double angleRad, bool flip, bool equalSpacing)
        {
            Feature pattern = _activeModel.FeatureManager.FeatureCircularPattern4(
                count, angleRad, flip, "NULL", false, equalSpacing, false);
            if (pattern == null)
            {
                pattern = _activeModel.FeatureManager.FeatureCircularPattern5(
                    count, angleRad, flip, "NULL",
                    false, equalSpacing, false, false,
                    false, false, 1, 0, "NULL", false);
            }
            return pattern;
        }

        private string CreateAxisFromPlanes(string axis)
        {
            string[] planes;
            if (axis == "x")
            {
                planes = new[] { "上视基准面", "前视基准面" };
            }
            else if (axis == "y")
            {
                planes = new[] { "前视基准面", "右视基准面" };
            }
            else
            {
                planes = new[] { "上视基准面", "右视基准面" };
            }

            Feature first = FindPlaneFeature(planes[0]);
            Feature second = FindPlaneFeature(planes[1]);
            if (first == null || second == null)
            {
                Logger.Warning($"圆周阵列：找不到用于建轴的基准面 {planes[0]} / {planes[1]}");
                return null;
            }

            _activeModel.ClearSelection2(true);
            if (!first.Select2(true, 0) || !second.Select2(true, 0))
            {
                Logger.Warning("圆周阵列：两基准面选择失败");
                return null;
            }
            if (!_activeModel.InsertAxis2(true))
            {
                Logger.Warning("圆周阵列：InsertAxis2 返回 false");
                return null;
            }

            string axisName = GetLastAxisFeatureName();
            Logger.Info($"圆周阵列：已创建基准轴 {axisName ?? "无"}（方向={axis}）");
            return axisName;
        }

        private string GetLastAxisFeatureName()
        {
            string last = null;
            Feature feature = _activeModel.FirstFeature() as Feature;
            while (feature != null)
            {
                if (feature.GetTypeName2() == "RefAxis")
                {
                    last = feature.Name;
                }
                feature = feature.GetNextFeature() as Feature;
            }
            return last;
        }

        private bool HasCircularEdge()
        {
            PartDoc part = _activeModel as PartDoc;
            if (part == null) return false;
            object[] bodies = part.GetBodies2((int)swBodyType_e.swSolidBody, false) as object[];
            if (bodies == null) return false;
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
                    if (curve != null && curve.IsCircle()) return true;
                }
            }
            return false;
        }

        private bool HasCylindricalFace()
        {
            return FindCylindricalFace() != null;
        }

        private bool SelectCylindricalFace(int mark)
        {
            Face2 face = FindCylindricalFace();
            if (face == null) return false;
            Entity entity = face as Entity;
            return entity != null && entity.Select4(true, CreateSelectData(mark));
        }

        private Face2 FindCylindricalFace()
        {
            PartDoc part = _activeModel as PartDoc;
            if (part == null) return null;
            object[] bodies = part.GetBodies2((int)swBodyType_e.swSolidBody, false) as object[];
            if (bodies == null) return null;
            foreach (object bodyObject in bodies)
            {
                Body2 body = bodyObject as Body2;
                if (body == null) continue;
                object[] faces = body.GetFaces() as object[];
                if (faces == null) continue;
                foreach (object faceObject in faces)
                {
                    Face2 face = faceObject as Face2;
                    if (face == null) continue;
                    Surface surface = face.GetSurface() as Surface;
                    if (surface != null && surface.IsCylinder()) return face;
                }
            }
            return null;
        }

        private void CreateMirrorFeature(Dictionary<string, object> parameters)
        {
            string seed = GetSeedFeatureName(parameters);
            string planeKey = GetString(parameters, "plane", "right").ToLowerInvariant();
            string planeName = NormalizePlaneKey(planeKey);
            bool merge = GetBool(parameters, "merge", true);

            Feature planeFeature = FindPlaneFeature(planeName);
            if (planeFeature == null)
            {
                throw new InvalidOperationException($"镜像：找不到镜像面 {planeName}");
            }

            Feature mirror = null;
            bool success = false;
            int[] seedMarks = new[] { 1, 4, 2 };
            int[] planeMarks = new[] { 2, 1 };
            bool[] geometryModes = new[] { true, false };

            foreach (int seedMark in seedMarks)
            {
                foreach (int planeMark in planeMarks)
                {
                    foreach (bool geometry in geometryModes)
                    {
                        _activeModel.ClearSelection2(true);
                        bool seedOk = SelectFeatureByName(seed, seedMark);
                        bool planeOk = planeFeature.Select2(true, planeMark);
                        if (!seedOk || !planeOk)
                        {
                            Logger.Info($"镜像尝试：种子Mark={seedMark}，面Mark={planeMark}，选择失败");
                            continue;
                        }

                        mirror = _activeModel.FeatureManager.InsertMirrorFeature2(false, geometry, merge, true, 0);
                        if (mirror == null)
                        {
                            mirror = _activeModel.FeatureManager.InsertMirrorFeature(false, geometry, merge, true);
                        }
                        Logger.Info($"镜像尝试：种子Mark={seedMark}，面Mark={planeMark}，几何阵列={geometry}，结果={(mirror != null)}");
                        if (mirror != null)
                        {
                            success = true;
                            break;
                        }
                    }
                    if (success) break;
                }
                if (success) break;
            }

            if (mirror == null)
            {
                throw new InvalidOperationException("镜像创建失败：所有选择方式均返回空");
            }
            _lastCreatedFeatureName = mirror.Name;
            Logger.Info($"镜像创建完成：种子={seed}，镜像面={planeName}");
        }

        private void CreateShellFeature(Dictionary<string, object> parameters)
        {
            double thicknessMm = GetDouble(parameters, "thickness", 2.0);
            bool outward = GetBool(parameters, "outward", false);
            string removeFaces = GetString(parameters, "remove_faces", "top").ToLowerInvariant();

            string before = GetLastSolidFeatureName();

            _activeModel.ClearSelection2(true);
            if (removeFaces != "none" && !SelectFaceByNormal(removeFaces, 1))
            {
                Logger.Warning($"抽壳：未找到 {removeFaces} 方向的面，将创建封闭抽壳");
            }
            _activeModel.InsertFeatureShell(thicknessMm / 1000.0, outward);

            string after = GetLastSolidFeatureName();
            if (string.IsNullOrEmpty(after) || after == before)
            {
                throw new InvalidOperationException("抽壳创建失败：特征树没有新增抽壳特征");
            }
            _lastCreatedFeatureName = after;
            Logger.Info($"抽壳创建完成：壁厚={thicknessMm}mm，移除面={removeFaces}");
        }

        private void CreateDraftFeature(Dictionary<string, object> parameters)
        {
            double angleDeg = GetDouble(parameters, "angle", 3.0);
            string faces = GetString(parameters, "faces", "sides").ToLowerInvariant();
            string neutral = GetString(parameters, "neutral_plane", "top").ToLowerInvariant();
            string planeName = NormalizePlaneKey(neutral);
            double angleRad = angleDeg * Math.PI / 180.0;

            Feature planeFeature = FindPlaneFeature(planeName);
            Feature draft = null;
            bool success = false;
            string[] directionModes = new[] { "plane", "face" };
            int preferredPropagation = Math.Max(0, Math.Min(4, (int)GetDouble(parameters, "propagation", 0)));
            int[] propTypes = BuildPropagationOrder(preferredPropagation);
            int[] faceMarks = new[] { 2, 1 };

            foreach (string directionMode in directionModes)
            {
                foreach (int propagation in propTypes)
                {
                    foreach (int faceMark in faceMarks)
                    {
                        _activeModel.ClearSelection2(true);
                        bool directionOk;
                        if (directionMode == "plane")
                        {
                            directionOk = planeFeature != null && planeFeature.Select2(true, 1);
                        }
                        else
                        {
                            directionOk = SelectFaceByNormal(neutral, 1);
                        }
                        bool facesOk = directionOk && SelectDraftFaces(faces, faceMark);
                        if (!directionOk || !facesOk)
                        {
                            Logger.Info($"拔模尝试：方向={directionMode}，传播={propagation}，面Mark={faceMark}，选择失败");
                            continue;
                        }

                        draft = _activeModel.FeatureManager.InsertMultiFaceDraft(
                            angleRad, false, false, propagation, false, false);
                        if (draft == null)
                        {
                            draft = _activeModel.FeatureManager.InsertMultiFaceDraft(
                                angleRad, true, false, propagation, false, false);
                        }
                        Logger.Info($"拔模尝试：方向={directionMode}，传播={propagation}，面Mark={faceMark}，结果={(draft != null)}");
                        if (draft != null)
                        {
                            success = true;
                            break;
                        }
                    }
                    if (success) break;
                }
                if (success) break;
            }

            if (draft == null)
            {
                throw new InvalidOperationException("拔模创建失败：所有选择方式均返回空");
            }
            _lastCreatedFeatureName = draft.Name;
            Logger.Info($"拔模创建完成：角度={angleDeg}度，面={faces}，中性面={neutral}");
        }

        private static int[] BuildPropagationOrder(int preferred)
        {
            var values = new List<int> { preferred };
            foreach (int candidate in new[] { 0, 1, 4 })
            {
                if (!values.Contains(candidate))
                {
                    values.Add(candidate);
                }
            }
            return values.ToArray();
        }

        private void CreateSweepFeature(Dictionary<string, object> parameters)
        {
            double diameterMm = GetDouble(parameters, "diameter", 10.0);
            double pathLengthMm = GetDouble(parameters, "path_length", 60.0);
            if (diameterMm <= 0) throw new InvalidOperationException("扫掠：圆形轮廓直径必须大于0");
            if (pathLengthMm <= 0) throw new InvalidOperationException("扫掠：路径长度必须大于0");

            string pathPlane = NormalizePlaneKey(GetString(parameters, "path_plane", "right"));
            string pathShape = GetString(parameters, "path_shape", "line").ToLowerInvariant();
            double pathStartXMm = GetDouble(parameters, "path_center_x", 0.0);
            double pathStartYMm = GetDouble(parameters, "path_center_y", 0.0);

            string pathSketch = DrawSweepPathSketch(pathPlane, pathShape, pathLengthMm, pathStartXMm, pathStartYMm);
            if (string.IsNullOrEmpty(pathSketch)) throw new InvalidOperationException("扫掠：路径草图创建失败");

            Feature sweep = TryCreateSweepWithCircularProfile(pathSketch, diameterMm);
            if (sweep == null) throw new InvalidOperationException("扫掠创建失败：圆形轮廓扫掠返回空");
            _lastCreatedFeatureName = sweep.Name;
            Logger.Info($"扫掠创建完成：路径={pathSketch}，直径={diameterMm}mm");
        }

        private Feature TryCreateSweepWithCircularProfile(string pathSketch, double diameterMm)
        {
            _activeModel.ClearSelection2(true);
            if (!_activeModel.Extension.SelectByID2(pathSketch, "SKETCH", 0, 0, 0, false, 4, null, 0))
            {
                Logger.Warning("扫掠圆形轮廓：路径选择失败");
                return null;
            }

            Feature sweep = _activeModel.FeatureManager.InsertProtrusionSwept4(
                false, false, 0, false, false, 0, 0, false, 0, 0,
                0, 0, true, true, true, 0, true, true, diameterMm / 1000.0, 0);
            Logger.Info($"扫掠圆形轮廓尝试：结果={(sweep != null)}");
            return sweep;
        }

        private string DrawSweepPathSketch(string planeName, string pathShape, double lengthMm, double startXMm, double startYMm)
        {
            Feature planeFeature = FindPlaneFeature(planeName);
            if (planeFeature == null) throw new InvalidOperationException($"扫掠：找不到路径基准面 {planeName}");
            _activeModel.ClearSelection2(true);
            if (!planeFeature.Select2(false, 0)) throw new InvalidOperationException($"扫掠：路径基准面 {planeName} 选择失败");

            _sketchManager.InsertSketch(true);
            double ox = startXMm / 1000.0;
            double oy = startYMm / 1000.0;
            double lengthM = lengthMm / 1000.0;
            if (pathShape == "arc")
            {
                _sketchManager.CreateArc(ox + lengthM, oy, 0, ox, oy, 0, ox + lengthM, oy + lengthM, 0, -1);
            }
            else
            {
                SketchSegment pathLine = _sketchManager.CreateLine(ox, oy, 0, ox, oy + lengthM, 0);
                AddLineLengthDimension(pathLine, ox + 0.02, oy + lengthM / 2.0, lengthM);
            }

            _activeModel.ClearSelection2(true);
            _sketchManager.InsertSketch(true);
            string sketchName = GetLastSketchName();
            Logger.Info($"扫掠路径草图：{sketchName}，形状={pathShape}，长度={lengthMm}mm");
            return sketchName;
        }

        private void CreateLoftFeature(Dictionary<string, object> parameters)
        {
            string planeName = NormalizePlaneKey(GetString(parameters, "plane", "front"));
            double heightMm = GetDouble(parameters, "height", 50.0);
            if (heightMm <= 0) throw new InvalidOperationException("放样：截面间距必须大于0");

            Dictionary<string, object> profile1 = GetDictionary(parameters, "profile1");
            Dictionary<string, object> profile2 = GetDictionary(parameters, "profile2");
            if (profile1 == null || profile2 == null)
            {
                throw new InvalidOperationException("放样：需要 profile1 与 profile2 两个截面");
            }

            string shape1 = GetString(profile1, "shape", "circle").ToLowerInvariant();
            double cx1 = GetDouble(profile1, "center_x", 0.0) / 1000.0;
            double cy1 = GetDouble(profile1, "center_y", 0.0) / 1000.0;
            string sketch1 = DrawSketch(planeName, shape1, profile1, cx1, cy1);
            if (string.IsNullOrEmpty(sketch1)) throw new InvalidOperationException("放样：第一个截面创建失败");

            Feature planeFeature = FindPlaneFeature(planeName);
            if (planeFeature == null) throw new InvalidOperationException($"放样：找不到基准面 {planeName}");
            _activeModel.ClearSelection2(true);
            if (!planeFeature.Select2(true, 0)) throw new InvalidOperationException("放样：偏移基准面选择失败");
            _activeModel.FeatureManager.InsertRefPlane(8, heightMm / 1000.0, 0, 0, 0, 0);
            string offsetPlaneName = GetLastRefPlaneName();
            if (string.IsNullOrEmpty(offsetPlaneName)) throw new InvalidOperationException("放样：偏移基准面创建失败");

            string shape2 = GetString(profile2, "shape", "circle").ToLowerInvariant();
            double cx2 = GetDouble(profile2, "center_x", 0.0) / 1000.0;
            double cy2 = GetDouble(profile2, "center_y", 0.0) / 1000.0;
            string sketch2 = DrawSketch(offsetPlaneName, shape2, profile2, cx2, cy2);
            if (string.IsNullOrEmpty(sketch2)) throw new InvalidOperationException("放样：第二个截面创建失败");

            _activeModel.ClearSelection2(true);
            bool s1 = _activeModel.Extension.SelectByID2(sketch1, "SKETCH", 0, 0, 0, false, 1, null, 0);
            bool s2 = _activeModel.Extension.SelectByID2(sketch2, "SKETCH", 0, 0, 0, true, 1, null, 0);
            Logger.Info($"放样选择：截面1={sketch1}({s1})，截面2={sketch2}({s2})");
            if (!s1 || !s2) throw new InvalidOperationException("放样：截面选择失败");

            Feature loft = _activeModel.FeatureManager.InsertProtrusionBlend2(
                false, true, false, 1, 0, 0, 1, 1, true, true,
                false, 0, 0, 0, true, true, true, 0);
            if (loft == null) throw new InvalidOperationException("放样创建失败：InsertProtrusionBlend2 返回空");
            _lastCreatedFeatureName = loft.Name;
            Logger.Info($"放样创建完成：截面1={sketch1}，截面2={sketch2}，间距={heightMm}mm");
        }

        private void CreateRibFeature(Dictionary<string, object> parameters)
        {
            double thicknessMm = GetDouble(parameters, "thickness", 3.0);
            if (thicknessMm <= 0) throw new InvalidOperationException("筋：厚度必须大于0");
            string planeName = NormalizePlaneKey(GetString(parameters, "plane", "front"));
            double lengthMm = GetDouble(parameters, "length", 40.0);
            if (lengthMm <= 0) throw new InvalidOperationException("筋：草图长度必须大于0");
            double startXMm = GetDouble(parameters, "center_x", 0.0);
            double startYMm = GetDouble(parameters, "center_y", 0.0);
            double draftAngleDeg = GetDouble(parameters, "draft_angle", 0.0);
            bool twoSided = GetBool(parameters, "two_sided", true);

            Feature planeFeature = FindPlaneFeature(planeName);
            if (planeFeature == null) throw new InvalidOperationException($"筋：找不到草图基准面 {planeName}");
            _activeModel.ClearSelection2(true);
            if (!planeFeature.Select2(false, 0)) throw new InvalidOperationException($"筋：草图基准面 {planeName} 选择失败");

            string direction = GetString(parameters, "direction", "y").ToLowerInvariant();
            _sketchManager.InsertSketch(true);
            double ox = startXMm / 1000.0;
            double oy = startYMm / 1000.0;
            double lengthM = lengthMm / 1000.0;
            SketchSegment ribLine;
            if (direction == "x")
            {
                ribLine = _sketchManager.CreateLine(ox, oy, 0, ox + lengthM, oy, 0);
                AddLineLengthDimension(ribLine, ox + lengthM / 2.0, oy + 0.02, lengthM);
            }
            else
            {
                ribLine = _sketchManager.CreateLine(ox, oy, 0, ox, oy + lengthM, 0);
                AddLineLengthDimension(ribLine, ox + 0.02, oy + lengthM / 2.0, lengthM);
            }
            Logger.Info($"筋草图线段：起点=({startXMm},{startYMm})，方向={direction}，长度={lengthMm}mm");
            _activeModel.ClearSelection2(true);
            _sketchManager.InsertSketch(true);
            string sketchName = GetLastSketchName();
            if (string.IsNullOrEmpty(sketchName)) throw new InvalidOperationException("筋：草图创建失败");

            _activeModel.ClearSelection2(true);
            if (!_activeModel.Extension.SelectByID2(sketchName, "SKETCH", 0, 0, 0, false, 0, null, 0))
            {
                throw new InvalidOperationException("筋：草图选择失败");
            }

            string before = GetLastSolidFeatureName();
            _activeModel.FeatureManager.InsertRib(
                twoSided, false, thicknessMm / 1000.0, 0, false,
                Math.Abs(draftAngleDeg) > 0.0001, false,
                draftAngleDeg * Math.PI / 180.0, false, false);
            string after = GetLastSolidFeatureName();
            if (string.IsNullOrEmpty(after) || after == before)
            {
                throw new InvalidOperationException("筋创建失败：InsertRib 未产生新特征");
            }
            _lastCreatedFeatureName = after;
            Logger.Info($"筋创建完成：草图={sketchName}，厚度={thicknessMm}mm，长度={lengthMm}mm");
        }

        private void CreateCounterboreFeature(Dictionary<string, object> parameters)
        {
            double holeDiameterMm = GetDouble(parameters, "hole_diameter", 6.0);
            double counterboreDiameterMm = GetDouble(parameters, "counterbore_diameter", 11.0);
            double counterboreDepthMm = GetDouble(parameters, "counterbore_depth", 6.0);
            if (holeDiameterMm <= 0 || counterboreDiameterMm <= holeDiameterMm)
            {
                throw new InvalidOperationException("沉孔：counterbore_diameter 必须大于 hole_diameter");
            }
            if (counterboreDepthMm <= 0)
            {
                throw new InvalidOperationException("沉孔：counterbore_depth 必须大于 0");
            }

            string plane = GetString(parameters, "plane", "前视基准面");
            double centerX = GetDouble(parameters, "center_x", 0.0);
            double centerY = GetDouble(parameters, "center_y", 0.0);

            CreateCutFeature(new Dictionary<string, object>
            {
                { "plane", plane },
                { "shape", "circle" },
                { "diameter", counterboreDiameterMm },
                { "depth", counterboreDepthMm },
                { "center_x", centerX },
                { "center_y", centerY }
            });

            CreateCutFeature(BuildHoleCut(parameters, plane, centerX, centerY));
            Logger.Info(
                $"沉孔创建完成：孔={holeDiameterMm}mm，沉孔={counterboreDiameterMm}x{counterboreDepthMm}mm");
        }

        private void CreateCountersinkFeature(Dictionary<string, object> parameters)
        {
            double holeDiameterMm = GetDouble(parameters, "hole_diameter", 6.0);
            double countersinkDiameterMm = GetDouble(parameters, "countersink_diameter", 11.0);
            double angleDeg = GetDouble(parameters, "countersink_angle", 90.0);
            if (holeDiameterMm <= 0 || countersinkDiameterMm <= holeDiameterMm)
            {
                throw new InvalidOperationException("埋头孔：countersink_diameter 必须大于 hole_diameter");
            }

            double halfAngleDeg = Math.Max(1.0, Math.Min(89.0, angleDeg / 2.0));
            double halfAngleRad = halfAngleDeg * Math.PI / 180.0;
            double sinkDepthMm = (countersinkDiameterMm - holeDiameterMm) / 2.0 / Math.Tan(halfAngleRad);
            if (sinkDepthMm <= 0)
            {
                throw new InvalidOperationException("埋头孔：计算出的锥面深度无效");
            }

            string plane = GetString(parameters, "plane", "前视基准面");
            double centerX = GetDouble(parameters, "center_x", 0.0);
            double centerY = GetDouble(parameters, "center_y", 0.0);

            CreateCutFeature(new Dictionary<string, object>
            {
                { "plane", plane },
                { "shape", "circle" },
                { "diameter", countersinkDiameterMm },
                { "depth", sinkDepthMm },
                { "draft_angle", -halfAngleDeg },
                { "center_x", centerX },
                { "center_y", centerY }
            });

            CreateCutFeature(BuildHoleCut(parameters, plane, centerX, centerY));
            Logger.Info(
                $"埋头孔创建完成：孔={holeDiameterMm}mm，锥面={countersinkDiameterMm}mm/{angleDeg}度，锥深={sinkDepthMm:0.###}mm");
        }

        private void CreateHoleArrayFeature(Dictionary<string, object> parameters)
        {
            parameters = ResolveThreadParameters(parameters);
            double diameterMm = GetDouble(parameters, "diameter", 8.0);
            if (diameterMm <= 0)
            {
                throw new InvalidOperationException("孔阵列：diameter 必须大于 0");
            }

            int count = Math.Max(2, Math.Min(100, (int)GetDouble(parameters, "count", 2)));
            double spacingMm = GetDouble(parameters, "spacing", 20.0);
            if (spacingMm <= 0)
            {
                throw new InvalidOperationException("孔阵列：spacing 必须大于 0");
            }

            string direction = GetString(parameters, "direction", "x").ToLowerInvariant();
            double angleDeg = GetDouble(parameters, "angle", 0.0);
            double angleRad = angleDeg * Math.PI / 180.0;
            double baseDx = direction == "y" ? 0.0 : 1.0;
            double baseDy = direction == "y" ? 1.0 : 0.0;
            double stepX = (baseDx * Math.Cos(angleRad) - baseDy * Math.Sin(angleRad)) * spacingMm;
            double stepY = (baseDx * Math.Sin(angleRad) + baseDy * Math.Cos(angleRad)) * spacingMm;

            string plane = GetString(parameters, "plane", "前视基准面");
            double startX = GetDouble(parameters, "center_x", 0.0);
            double startY = GetDouble(parameters, "center_y", 0.0);

            for (int index = 0; index < count; index++)
            {
                double centerX = startX + stepX * index;
                double centerY = startY + stepY * index;
                Dictionary<string, object> hole = BuildHoleCut(parameters, plane, centerX, centerY);
                hole["diameter"] = diameterMm;
                CreateCutFeature(hole);
            }

            Logger.Info(
                $"孔阵列创建完成：数量={count}，间距={spacingMm}mm，方向={direction}，角度={angleDeg}度");
        }

        private static Dictionary<string, object> BuildHoleCut(
            Dictionary<string, object> parameters,
            string plane,
            double centerX,
            double centerY)
        {
            var cut = new Dictionary<string, object>
            {
                { "plane", plane },
                { "shape", "circle" },
                { "center_x", centerX },
                { "center_y", centerY }
            };

            bool throughAll = GetBool(parameters, "through_all", true);
            if (throughAll)
            {
                cut["through_all"] = true;
            }
            else
            {
                cut["depth"] = GetDouble(parameters, "depth", 10.0);
            }

            double draftAngle = GetDouble(parameters, "draft_angle", 0.0);
            if (Math.Abs(draftAngle) > 1e-9)
            {
                cut["draft_angle"] = draftAngle;
            }

            return cut;
        }

        private void CreateInsertComponentFeature(Dictionary<string, object> parameters)
        {
            AssemblyDoc assembly = _activeModel as AssemblyDoc;
            if (assembly == null)
            {
                throw new InvalidOperationException("插入零部件需要装配体文档，请先切换到装配体。");
            }

            string path = GetString(parameters, "path", null);
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new InvalidOperationException("插入零部件：path 不能为空");
            }

            double xMm = GetDouble(parameters, "x", 0.0);
            double yMm = GetDouble(parameters, "y", 0.0);
            double zMm = GetDouble(parameters, "z", 0.0);

            double xM = xMm / 1000.0;
            double yM = yMm / 1000.0;
            double zM = zMm / 1000.0;

            Component2 component = TryAddComponent(assembly, path, xM, yM, zM);
            if (component == null)
            {
                component = TryAddAfterOpeningComponent(assembly, path, xM, yM, zM);
            }
            if (component == null)
            {
                component = TryImportComponent(assembly, path, xM, yM, zM);
            }

            if (component == null)
            {
                throw new InvalidOperationException($"插入零部件失败：{path}");
            }

            if (GetBool(parameters, "fixed", false))
            {
                _activeModel.ClearSelection2(true);
                if (component.Select4(false, null, false))
                {
                    assembly.FixComponent();
                    _activeModel.ClearSelection2(true);
                }
                else
                {
                    Logger.Warning("插入零部件：固定时未能选中零部件");
                }
            }

            _lastCreatedFeatureName = component.Name2;
            Logger.Info($"已插入零部件：{path}，位置=({xMm}, {yMm}, {zMm})mm");
        }

        private static Component2 TryAddComponent(
            AssemblyDoc assembly,
            string path,
            double xM,
            double yM,
            double zM)
        {
            Component2 component = assembly.AddComponent5(
                path, 0, string.Empty, false, string.Empty, xM, yM, zM);
            if (component != null)
            {
                return component;
            }

            component = assembly.AddComponent4(path, string.Empty, xM, yM, zM);
            if (component != null)
            {
                return component;
            }

            return assembly.AddComponent2(path, xM, yM, zM) as Component2;
        }

        private Component2 TryAddAfterOpeningComponent(
            AssemblyDoc assembly,
            string path,
            double xM,
            double yM,
            double zM)
        {
            string assemblyTitle = _activeModel.GetTitle();
            int openErrors = 0;
            int openWarnings = 0;
            int docType = path.ToLowerInvariant().EndsWith(".sldasm")
                ? (int)swDocumentTypes_e.swDocASSEMBLY
                : (int)swDocumentTypes_e.swDocPART;
            ModelDoc2 opened = _swApp.OpenDoc6(
                path,
                docType,
                (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
                string.Empty,
                ref openErrors,
                ref openWarnings) as ModelDoc2;

            if (opened == null)
            {
                Logger.Warning(
                    $"插入零部件：静默打开 {path} 失败，错误码={openErrors}");
                return null;
            }

            try
            {
                int activateError = 0;
                _swApp.ActivateDoc2(assemblyTitle, false, ref activateError);
                Logger.Info($"插入零部件：已打开并激活装配体，重新插入 {path}");
                return TryAddComponent(assembly, path, xM, yM, zM);
            }
            finally
            {
                try
                {
                    _swApp.QuitDoc(opened.GetTitle());
                }
                catch (Exception ex)
                {
                    Logger.Warning("插入零部件：关闭临时打开的零件失败", ex);
                }
            }
        }

        private Component2 TryImportComponent(
            AssemblyDoc assembly,
            string path,
            double xM,
            double yM,
            double zM)
        {
            try
            {
                object imported;
                int result = assembly.InsertImportedComponent(path, xM, yM, zM, out imported);
                Component2 component = imported as Component2;
                if (component != null)
                {
                    Logger.Info($"插入零部件：导入接口成功，结果码={result}");
                    return component;
                }
            }
            catch (Exception ex)
            {
                Logger.Warning("插入零部件：导入接口失败", ex);
            }
            return null;
        }

        private void CreateBaseFlangeFeature(Dictionary<string, object> parameters)
        {
            double thicknessMm = GetDouble(parameters, "thickness", 0.0);
            if (thicknessMm <= 0)
            {
                throw new InvalidOperationException("钣金基体法兰：thickness 必须大于 0");
            }
            double radiusMm = GetDouble(parameters, "radius", thicknessMm);
            if (radiusMm <= 0)
            {
                radiusMm = thicknessMm;
            }

            string targetPlane = GetPlaneName(parameters);
            string shape = GetString(parameters, "shape", "rectangle")
                .Trim()
                .ToLowerInvariant();
            double centerXM = GetDouble(parameters, "center_x", 0.0) / 1000.0;
            double centerYM = GetDouble(parameters, "center_y", 0.0) / 1000.0;
            string sketchName = DrawSketchForFeature(
                parameters, targetPlane, shape, centerXM, centerYM);

            _activeModel.ClearSelection2(true);
            bool selected = _activeModel.Extension.SelectByID2(
                sketchName,
                "SKETCH",
                0,
                0,
                0,
                false,
                0,
                null,
                0);
            if (!selected)
            {
                throw new InvalidOperationException(
                    "钣金基体法兰：无法选择草图 " + sketchName);
            }

            bool reverse = GetBool(parameters, "reverse", false);
            Feature flange = _activeModel.FeatureManager.InsertSheetMetalBaseFlange(
                thicknessMm / 1000.0,
                reverse,
                radiusMm / 1000.0,
                0.0,
                0.0,
                false,
                (int)swEndConditions_e.swEndCondBlind,
                0,
                0,
                null,
                true,
                0,
                0.0,
                0.0,
                0.0,
                true);
            if (flange == null)
            {
                throw new InvalidOperationException(
                    "钣金基体法兰创建失败：InsertSheetMetalBaseFlange 返回空");
            }

            _lastCreatedFeatureName = flange.Name;
            Logger.Info(
                $"已创建钣金基体法兰：{flange.Name}，厚度={thicknessMm}mm，"
                + $"折弯半径={radiusMm}mm");
        }

        private void CreateDrawingViewFeature(Dictionary<string, object> parameters)
        {
            DrawingDoc drawing = _activeModel as DrawingDoc;
            if (drawing == null)
            {
                throw new InvalidOperationException(
                    "工程图视图需要工程图文档，请先切换到工程图。");
            }

            string modelPath = GetString(parameters, "model_path", null);
            if (string.IsNullOrWhiteSpace(modelPath))
            {
                throw new InvalidOperationException("工程图视图：model_path 不能为空");
            }
            modelPath = modelPath.Trim();
            if (!File.Exists(modelPath))
            {
                throw new InvalidOperationException(
                    "工程图视图：模型文件不存在：" + modelPath);
            }
            string extension = Path.GetExtension(modelPath).ToLowerInvariant();
            if (extension != ".sldprt" && extension != ".sldasm")
            {
                throw new InvalidOperationException(
                    "工程图视图：model_path 必须是 .sldprt 或 .sldasm");
            }

            string orientation = GetString(parameters, "view", "front")
                .Trim()
                .ToLowerInvariant();
            string viewName = ResolveDrawingViewName(
                modelPath, extension, orientation);
            double xMm = GetDouble(parameters, "x", 100.0);
            double yMm = GetDouble(parameters, "y", 100.0);

            int activationErrors = 0;
            _swApp.ActivateDoc3(
                _activeModel.GetTitle(), false, 0, ref activationErrors);
            if (!(_swApp.ActiveDoc is DrawingDoc))
            {
                throw new InvalidOperationException(
                    "工程图视图：无法重新激活工程图文档");
            }

            SwView view = drawing.CreateDrawViewFromModelView3(
                modelPath,
                viewName,
                xMm / 1000.0,
                yMm / 1000.0,
                0.0) as SwView;
            if (view == null)
            {
                view = drawing.CreateDrawViewFromModelView2(
                    modelPath,
                    viewName,
                    xMm / 1000.0,
                    yMm / 1000.0,
                    0.0) as SwView;
            }
            if (view == null)
            {
                throw new InvalidOperationException(
                    "工程图视图创建失败：" + viewName + " / " + modelPath);
            }

            double scale = GetDouble(parameters, "scale", 0.0);
            if (scale > 0)
            {
                try
                {
                    view.UseSheetScale = 0;
                    view.ScaleDecimal = scale;
                }
                catch (Exception ex)
                {
                    Logger.Warning("设置工程图视图比例失败", ex);
                }
            }

            _lastCreatedFeatureName = view.GetName2() ?? view.Name;
            Logger.Info(
                $"已创建工程图视图：{_lastCreatedFeatureName}，方向={viewName}，"
                + $"位置=({xMm},{yMm})mm");
        }

        private string ResolveDrawingViewName(
            string modelPath, string extension, string orientation)
        {
            ModelDoc2 model = _swApp.GetOpenDocumentByName(modelPath) as ModelDoc2;
            if (model == null)
            {
                int errors = 0;
                int warnings = 0;
                int documentType = extension == ".sldasm"
                    ? (int)swDocumentTypes_e.swDocASSEMBLY
                    : (int)swDocumentTypes_e.swDocPART;
                model = _swApp.OpenDoc6(
                    modelPath,
                    documentType,
                    (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
                    string.Empty,
                    ref errors,
                    ref warnings) as ModelDoc2;
            }
            if (model == null)
            {
                throw new InvalidOperationException(
                    "工程图视图：无法打开模型：" + modelPath);
            }

            string[] names = model.GetModelViewNames() as string[];
            if (names == null || names.Length == 0)
            {
                throw new InvalidOperationException(
                    "工程图视图：模型没有可用的标准视图");
            }

            int index;
            switch ((orientation ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "current":
                    index = 0;
                    break;
                case "front":
                    index = 1;
                    break;
                case "back":
                    index = 2;
                    break;
                case "left":
                    index = 3;
                    break;
                case "right":
                    index = 4;
                    break;
                case "top":
                    index = 5;
                    break;
                case "bottom":
                    index = 6;
                    break;
                case "isometric":
                case "iso":
                    index = 7;
                    break;
                case "trimetric":
                    index = 8;
                    break;
                case "dimetric":
                    index = 9;
                    break;
                default:
                    index = 1;
                    break;
            }

            if (index < names.Length && !string.IsNullOrEmpty(names[index]))
            {
                return names[index];
            }
            return names[Math.Min(names.Length - 1, Math.Max(0, index))];
        }

        private void CreateNoteFeature(Dictionary<string, object> parameters)
        {
            DrawingDoc drawing = _activeModel as DrawingDoc;
            if (drawing == null)
            {
                throw new InvalidOperationException("工程图注释需要工程图文档，请先切换到工程图。");
            }

            string text = GetString(parameters, "text", null);
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new InvalidOperationException("注释：text 不能为空");
            }
            if (text.Length > 500)
            {
                throw new InvalidOperationException("注释：text 不能超过 500 个字符");
            }

            double xMm = GetDouble(parameters, "x", 20.0);
            double yMm = GetDouble(parameters, "y", 20.0);
            double heightMm = GetDouble(parameters, "height", 5.0);
            Note note = drawing.CreateText2(
                text,
                xMm / 1000.0,
                yMm / 1000.0,
                0.0,
                heightMm / 1000.0,
                0.0) as Note;

            if (note == null)
            {
                throw new InvalidOperationException("注释创建失败：CreateText2 返回空");
            }

            _lastCreatedFeatureName = note.GetName();
            Logger.Info($"已创建工程图注释：{text}");
        }

        private string GetLastRefPlaneName()
        {
            string last = null;
            Feature feature = _activeModel.FirstFeature() as Feature;
            while (feature != null)
            {
                if (feature.GetTypeName2() == "RefPlane")
                {
                    last = feature.Name;
                }
                feature = feature.GetNextFeature() as Feature;
            }
            return last;
        }

        private static Dictionary<string, object> GetDictionary(Dictionary<string, object> parameters, string key)
        {
            if (parameters == null || !parameters.TryGetValue(key, out object value) || value == null)
            {
                return null;
            }
            if (value is Dictionary<string, object> dict) return dict;
            Newtonsoft.Json.Linq.JObject jObject = value as Newtonsoft.Json.Linq.JObject;
            if (jObject != null) return jObject.ToObject<Dictionary<string, object>>();
            return null;
        }

        private string GetSeedFeatureName(Dictionary<string, object> parameters)
        {
            string seed = GetString(parameters, "seed", null);
            return string.IsNullOrEmpty(seed) ? GetLastSolidFeatureName() : seed;
        }

        private string GetLastSolidFeatureName()
        {
            string last = null;
            Feature feature = _activeModel.FirstFeature() as Feature;
            while (feature != null)
            {
                string type = feature.GetTypeName2();
                if (type != "RefPlane" && type != "RefAxis" && type != "RefPoint" && type != "RefCurve" && type != "RefSurface" && type != "ProfileFeature" && type != "OriginProfileFeature")
                {
                    last = feature.Name;
                }
                feature = feature.GetNextFeature() as Feature;
            }
            return last;
        }

        private bool SelectFeatureByName(string featureName, int mark)
        {
            if (string.IsNullOrEmpty(featureName)) return false;
            return _activeModel.Extension.SelectByID2(featureName, "BODYFEATURE", 0, 0, 0, true, mark, null, 0);
        }

        private SelectData CreateSelectData(int mark)
        {
            SelectData data = _activeModel.SelectionManager.CreateSelectData();
            data.Mark = mark;
            return data;
        }

        private static double[] ToDoubleArray(object value)
        {
            if (value is double[] doubles) return doubles;
            if (value is object[] objects)
            {
                double[] result = new double[objects.Length];
                for (int i = 0; i < objects.Length; i++)
                {
                    result[i] = Convert.ToDouble(objects[i]);
                }
                return result;
            }
            return null;
        }

        private static string GetPerpendicularDirection(string direction)
        {
            if (direction == "x")
            {
                return "y";
            }
            if (direction == "y")
            {
                return "x";
            }
            return "x";
        }

        private bool SelectEdgeAlongAxis(string axis, int mark)
        {
            PartDoc part = _activeModel as PartDoc;
            if (part == null) return false;
            object[] bodies = part.GetBodies2((int)swBodyType_e.swSolidBody, false) as object[];
            if (bodies == null) return false;

            SelectData selectData = CreateSelectData(mark);
            double bestLength = 0;
            Entity bestEdge = null;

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
                    if (dominant > 0.9 && length > bestLength)
                    {
                        bestLength = length;
                        bestEdge = edge as Entity;
                    }
                }
            }

            if (bestEdge == null) return false;
            return bestEdge.Select4(true, selectData);
        }

        private bool SelectCircularEdge(int mark)
        {
            PartDoc part = _activeModel as PartDoc;
            if (part == null) return false;
            object[] bodies = part.GetBodies2((int)swBodyType_e.swSolidBody, false) as object[];
            if (bodies == null) return false;

            SelectData selectData = CreateSelectData(mark);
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
                    if (curve != null && curve.IsCircle())
                    {
                        Entity entity = edge as Entity;
                        if (entity != null && entity.Select4(true, selectData))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool SelectFaceByNormal(string spec, int mark)
        {
            if (spec == "sides")
            {
                return SelectFacesByPredicate(n => Math.Abs(n[2]) < 0.5, mark);
            }
            if (spec == "top") return SelectFacesByPredicate(n => n[2] > 0.9, mark);
            if (spec == "bottom") return SelectFacesByPredicate(n => n[2] < -0.9, mark);
            if (spec == "front") return SelectFacesByPredicate(n => n[1] < -0.9, mark);
            if (spec == "back") return SelectFacesByPredicate(n => n[1] > 0.9, mark);
            if (spec == "left") return SelectFacesByPredicate(n => n[0] < -0.9, mark);
            if (spec == "right") return SelectFacesByPredicate(n => n[0] > 0.9, mark);
            return false;
        }

        private bool SelectDraftFaces(string faces, int mark)
        {
            if (faces == "sides")
            {
                return SelectFacesByPredicate(n => Math.Abs(n[2]) < 0.5, mark);
            }
            if (faces == "top") return SelectFacesByPredicate(n => n[2] > 0.9, mark);
            if (faces == "bottom") return SelectFacesByPredicate(n => n[2] < -0.9, mark);
            return false;
        }

        private bool SelectFacesByPredicate(Func<double[], bool> predicate, int mark)
        {
            PartDoc part = _activeModel as PartDoc;
            if (part == null) return false;
            object[] bodies = part.GetBodies2((int)swBodyType_e.swSolidBody, false) as object[];
            if (bodies == null) return false;

            SelectData selectData = CreateSelectData(mark);
            int selected = 0;
            foreach (object bodyObject in bodies)
            {
                Body2 body = bodyObject as Body2;
                if (body == null) continue;
                object[] faces = body.GetFaces() as object[];
                if (faces == null) continue;
                foreach (object faceObject in faces)
                {
                    Face2 face = faceObject as Face2;
                    if (face == null) continue;
                    double[] normal = ToDoubleArray(face.Normal);
                    if (normal == null || normal.Length < 3) continue;
                    if (!predicate(normal)) continue;
                    Entity entity = face as Entity;
                    if (entity != null && entity.Select4(true, selectData)) selected++;
                }
            }
            return selected > 0;
        }

        private static bool GetBool(Dictionary<string, object> parameters, string key, bool fallback)
        {
            if (parameters != null && parameters.TryGetValue(key, out object value) && value != null)
            {
                try { return Convert.ToBoolean(value); } catch { }
            }
            return fallback;
        }

        private static string NormalizePlaneKey(string key)
        {
            switch ((key ?? string.Empty).ToLowerInvariant())
            {
                case "front":
                case "face":
                case "前视":
                    return "前视基准面";
                case "top":
                case "dessus":
                case "上视":
                    return "上视基准面";
                case "right":
                case "droite":
                case "右视":
                    return "右视基准面";
                default:
                    return key;
            }
        }
        #endregion

    }
}
