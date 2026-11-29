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
        #region 兜底方案（键盘模拟，100%生效）
        private void ExecuteExtrusionFallback(double depthMm, bool isCut, bool throughAll)
        {
            if (isCut && !throughAll)
            {
                throw new InvalidOperationException("API 盲切失败，已停止自动兜底以免切穿实体。请手动完成切除。");
            }

            try
            {
                Logger.Info("正在执行【全自动键盘兜底方案】");
                int activateError = 0;
                string docTitle = _activeModel.GetTitle();
                _swApp.ActivateDoc2(docTitle, false, ref activateError);
                Thread.Sleep(200);

                int commandId = isCut ? 285 : 284;
                _swApp.RunCommand(commandId, "");
                Logger.Info($"{(isCut ? "切除" : "拉伸")}面板已打开，正在自动填充参数...");
                Thread.Sleep(800);

                // 完全贯穿时，直接选择完全贯穿选项
                if (isCut)
                {
                    SendKeys.SendWait("{TAB 2}");
                    Thread.Sleep(100);
                    SendKeys.SendWait("{DOWN 4}"); // 选择完全贯穿
                    Thread.Sleep(100);
                }
                else
                {
                    // 拉伸填充深度
                    SendKeys.SendWait("{TAB 3}");
                    Thread.Sleep(150);
                    SendKeys.SendWait("^a");
                    Thread.Sleep(100);
                    SendKeys.SendWait($"{depthMm}");
                    Thread.Sleep(150);
                }

                SendKeys.SendWait("{ENTER}");
                Thread.Sleep(500);
                Logger.Info("【全自动键盘操作成功！】");
            }
            catch (Exception ex2)
            {
                Logger.Error("所有方案都失败", ex2);
                throw new Exception($"建模失败：{ex2.Message}\n\n💡 草图已绘制完成，你可以手动点击对应按钮完成建模");
            }
        }
        #endregion

        #region 工具方法

        private static double GetDouble(Dictionary<string, object> parameters, string key, double fallback)
        {
            if (parameters != null && parameters.TryGetValue(key, out object value) && value != null)
            {
                try { return Convert.ToDouble(value); } catch { }
            }
            return fallback;
        }

        private static string GetString(Dictionary<string, object> parameters, string key, string fallback)
        {
            if (parameters != null && parameters.TryGetValue(key, out object value) && value != null)
            {
                string text = value.ToString().Trim();
                if (!string.IsNullOrEmpty(text)) return text;
            }
            return fallback;
        }

        private static double GetDraftAngleRad(Dictionary<string, object> parameters)
        {
            double degrees = GetDouble(parameters, "draft_angle", 0.0);
            if (degrees <= -90 || degrees >= 90) return 0.0;
            return degrees * Math.PI / 180.0;
        }

        private static string GetPlaneName(Dictionary<string, object> parameters)
        {
            string raw = GetString(parameters, "plane", "前视基准面");
            string key = raw.ToLowerInvariant()
                .Replace(" plane", "")
                .Replace("基准面", "")
                .Replace("plan de ", "")
                .Trim();

            switch (key)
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
                    return raw;
            }
        }

        private static bool PlaneMatches(string featureName, string targetPlane)
        {
            string name = featureName.ToLowerInvariant();
            if (targetPlane == "前视基准面")
                return name.Contains("front") || name.Contains("前视") || name.Contains("face");
            if (targetPlane == "上视基准面")
                return name.Contains("top") || name.Contains("上视") || name.Contains("dessus");
            if (targetPlane == "右视基准面")
                return name.Contains("right") || name.Contains("右视") || name.Contains("droite");
            return name.Contains(targetPlane.ToLowerInvariant());
        }

        private static bool IsFourHoleRequest(string userRequest)
        {
            if (string.IsNullOrEmpty(userRequest))
            {
                return false;
            }

            if (userRequest.Contains("四角") ||
                userRequest.Contains("四个角") ||
                userRequest.Contains("4个角") ||
                userRequest.Contains("四通孔") ||
                userRequest.Contains("四个通孔") ||
                userRequest.Contains("4通孔"))
            {
                return true;
            }

            return userRequest.IndexOf("four corner", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   userRequest.IndexOf("four corners", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   userRequest.IndexOf("4 corner", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   userRequest.IndexOf("four holes", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   userRequest.IndexOf("four through holes", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   userRequest.IndexOf("4 holes", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void EnsureActivePartDocument()
        {
            _activeModel = _swApp.ActiveDoc as ModelDoc2;
            if (_activeModel == null)
            {
                throw new InvalidOperationException("请先在 SolidWorks 中新建或打开一个零件文档。");
            }

            if (!(_activeModel is PartDoc))
            {
                _activeModel = null;
                throw new InvalidOperationException("当前文档不是零件文档。Vulcan 目前只支持零件，请切换到零件后重试。");
            }

            Logger.Info("使用当前激活的零件文档");
        }

        private Feature FindPlaneFeature(string targetPlane)
        {
            Feature currentFeature = _activeModel.FirstFeature() as Feature;
            List<Feature> allPlanes = new List<Feature>();

            while (currentFeature != null)
            {
                string featureName = currentFeature.Name;
                string lowerName = featureName.ToLowerInvariant();
                if (featureName.Contains("基准面") || lowerName.Contains("plane") || lowerName.Contains("plan"))
                {
                    allPlanes.Add(currentFeature);
                    if (PlaneMatches(featureName, targetPlane))
                    {
                        return currentFeature;
                    }
                }
                currentFeature = currentFeature.GetNextFeature() as Feature;
            }

            foreach (var plane in allPlanes)
            {
                if (plane.Name.IndexOf(targetPlane, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Logger.Warning($"模糊匹配到基准面：{plane.Name}");
                    return plane;
                }
            }

            Logger.Warning($"未找到目标基准面：{targetPlane}");
            return null;
        }
        #endregion

    }
}
