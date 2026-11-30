using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Vulcan.SolidWorksClient.Models;
using Vulcan.SolidWorksClient.UI;

namespace UiShot
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            var app = new Application();
            string outDir = args.Length > 0 ? args[0] : "ui-frames";
            string docsDir = args.Length > 1 ? args[1] : "docs-assets";
            Directory.CreateDirectory(outDir);
            Directory.CreateDirectory(docsDir);

            RenderPanel(
                outDir, docsDir, 1,
                "用 M8 标准间隙孔做一块 120×80×10 的板，四角各一个孔",
                "已填入标准孔示例，点击开始生成。", false);
            RenderPanel(
                outDir, docsDir, 2,
                "做一块 100×60×20 的板，中心打一个 d8 通孔，并生成 L80、W40、H12 三个配置",
                "正在调用模型并准备预览…", true);
            RenderPanel(
                outDir, docsDir, 3,
                "在前视基准面画一个闭合折线轮廓，并拉伸 20mm",
                "建模完成，已创建 5 个特征。", false);
            RenderPreview(outDir, docsDir, 4);
            RenderResult(outDir, docsDir, 5);
            Console.WriteLine("UI frames written to " + Path.GetFullPath(outDir));
            app.Shutdown();
        }

        private static void RenderPanel(
            string outDir, string docsDir, int index, string prompt, string status, bool busy)
        {
            var panel = new TaskPanePanel { Width = 520, Height = 780 };
            panel.SetPrompt(prompt);
            panel.SetStatus(status);
            if (busy)
            {
                var bar = panel.FindName("BusyBar") as ProgressBar;
                if (bar != null)
                {
                    bar.Visibility = Visibility.Visible;
                }
            }
            var window = new Window
            {
                Content = panel,
                Width = 520,
                Height = 780,
                WindowStyle = WindowStyle.None,
                ResizeMode = ResizeMode.NoResize,
                ShowInTaskbar = false,
                Left = -2000,
                Top = 0,
                Background = Brushes.White
            };
            window.Show();
            window.UpdateLayout();
            panel.Measure(new Size(520, 780));
            panel.Arrange(new Rect(0, 0, 520, 780));
            panel.UpdateLayout();
            string path = Path.Combine(outDir, "frame_" + index.ToString("00") + ".png");
            SaveVisual(panel, 520, 780, path);
            if (index == 1)
            {
                SaveVisual(panel, 520, 780, Path.Combine(docsDir, "ui-task-pane.png"));
            }
            window.Close();
        }

        private static void RenderPreview(string outDir, string docsDir, int index)
        {
            var data = new ModelData
            {
                model_name = "Standard-hole plate",
                features = new List<FeatureItem>
                {
                    new FeatureItem
                    {
                        feature_type = "extrude",
                        name = "Base",
                        @params = new Dictionary<string, object>
                        {
                            { "plane", "前视基准面" },
                            { "shape", "rectangle" },
                            { "length", 120.0 },
                            { "width", 80.0 },
                            { "depth", 10.0 }
                        }
                    },
                    new FeatureItem
                    {
                        feature_type = "cut",
                        name = "M8 clearance",
                        @params = new Dictionary<string, object>
                        {
                            { "plane", "前视基准面" },
                            { "thread", "M8" },
                            { "hole_style", "clearance" },
                            { "fit", "normal" },
                            { "through_all", true },
                            { "center_x", 40.0 },
                            { "center_y", 25.0 }
                        }
                    }
                }
            };
            var window = new PreviewWindow(
                data,
                "用 M8 标准间隙孔做一块 120×80×10 的板，四角各一个孔")
            {
                WindowStyle = WindowStyle.None,
                ShowInTaskbar = false,
                Left = -2400,
                Top = 0
            };
            window.Show();
            window.UpdateLayout();
            var contentElement = window.Content as FrameworkElement;
            if (contentElement != null)
            {
                contentElement.Measure(new Size(window.Width, window.Height));
                contentElement.Arrange(new Rect(0, 0, window.Width, window.Height));
                contentElement.UpdateLayout();
            }
            string path = Path.Combine(outDir, "frame_" + index.ToString("00") + ".png");
            Visual content = (Visual)window.Content;
            SaveVisual(content, (int)window.Width, (int)window.Height, path);
            SaveVisual(
                content,
                (int)window.Width,
                (int)window.Height,
                Path.Combine(docsDir, "ui-preview.png"));
            window.Close();
        }

        private static void RenderResult(string outDir, string docsDir, int index)
        {
            var result = new RunResult
            {
                document_type = "part",
                has_solid_body = true,
                body_count = 1,
                feature_count = 24,
                created_features = 5,
                configuration_count = 3,
                bbox_mm = new[] { -60.0, -40.0, 0.0, 60.0, 40.0, 10.0 },
                volume_mm3 = 93338.0,
                warnings = new List<string>(),
                snapshot_path = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "ui-snapshot.png")
            };
            var window = new RunResultWindow(result)
            {
                WindowStyle = WindowStyle.None,
                ShowInTaskbar = false,
                Left = -2400,
                Top = 0
            };
            window.Show();
            window.UpdateLayout();
            var contentElement = window.Content as FrameworkElement;
            if (contentElement != null)
            {
                contentElement.Measure(new Size(window.Width, window.Height));
                contentElement.Arrange(new Rect(0, 0, window.Width, window.Height));
                contentElement.UpdateLayout();
            }
            string path = Path.Combine(outDir, "frame_" + index.ToString("00") + ".png");
            Visual content = (Visual)window.Content;
            SaveVisual(content, (int)window.Width, (int)window.Height, path);
            SaveVisual(
                content,
                (int)window.Width,
                (int)window.Height,
                Path.Combine(docsDir, "ui-result.png"));
            window.Close();
        }

        private static void SaveVisual(Visual visual, int width, int height, string path)
        {
            var bitmap = new RenderTargetBitmap(
                Math.Max(1, width),
                Math.Max(1, height),
                96,
                96,
                PixelFormats.Pbgra32);
            bitmap.Render(visual);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using (var stream = File.Create(path))
            {
                encoder.Save(stream);
            }
        }
    }
}
