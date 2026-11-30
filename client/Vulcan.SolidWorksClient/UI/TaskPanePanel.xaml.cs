using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Vulcan.SolidWorksClient.Models;
using Vulcan.SolidWorksClient.Services;

namespace Vulcan.SolidWorksClient.UI
{
    /// <summary>
    /// Compact prompt panel hosted in the SolidWorks task pane. The modal
    /// window remains available as a fallback when the task pane is unavailable.
    /// </summary>
    public partial class TaskPanePanel : UserControl
    {
        private enum StatusKind
        {
            Info,
            Busy,
            Success,
            Error
        }

        private SwModeler _swModeler;
        private ModelingWorkflow _workflow;
        private StatusKind _statusKind = StatusKind.Info;

        public TaskPanePanel()
        {
            InitializeComponent();
        }

        public void Initialize(SwModeler swModeler)
        {
            _swModeler = swModeler;
            _workflow = new ModelingWorkflow(
                swModeler,
                () => new ApiClient(),
                (tree, prompt) => ShowPreview(tree, prompt),
                Confirm,
                (message, status) => SetStatus(message),
                SetBusy,
                UpdateRunActions,
                SetPrompt,
                RunHistoryService.Default);

            SetStatus("就绪。生成后可在预览窗口继续修改。");
            _workflow.RefreshRunActions();
            UpdateResultButton();
        }

        public void SetPrompt(string prompt)
        {
            PromptTextBox.Text = prompt ?? string.Empty;
            PromptTextBox.CaretIndex = PromptTextBox.Text.Length;
            PromptTextBox.Focus();
        }

        private ModelData ShowPreview(ModelData tree, string prompt)
        {
            var preview = new PreviewWindow(tree, prompt, _swModeler)
            {
                Owner = Window.GetWindow(this)
            };
            return preview.ShowDialog() == true ? preview.Result : null;
        }

        private bool Confirm(string message, string title)
        {
            return MessageBox.Show(
                Window.GetWindow(this),
                message,
                title,
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning) == MessageBoxResult.Yes;
        }

        private void CylinderExample_Click(object sender, RoutedEventArgs e)
        {
            SetPrompt("在前视基准面拉伸一个直径 50、高度 100 的圆柱体");
            SetStatus("已填入圆柱示例，点击开始生成。");
        }

        private void PlateExample_Click(object sender, RoutedEventArgs e)
        {
            SetPrompt("在前视基准面拉伸 200×100×20 的安装板，四角各打一个直径 10mm 的通孔");
            SetStatus("已填入安装板示例，点击开始生成。");
        }

        private void StandardHolesExample_Click(object sender, RoutedEventArgs e)
        {
            SetPrompt("用 M8 标准间隙孔做一块 120×80×10 的板，四角各一个孔");
            SetStatus("已填入标准孔示例，点击开始生成。");
        }

        private void FreeformExample_Click(object sender, RoutedEventArgs e)
        {
            SetPrompt("在前视基准面画一个闭合折线轮廓，并拉伸 20mm");
            SetStatus("已填入自由草图示例，点击开始生成。");
        }

        private void ConfigurationsExample_Click(object sender, RoutedEventArgs e)
        {
            SetPrompt("做一块 100×60×20 的板，中心打一个 d8 通孔，并生成 L80、W40、H12 三个配置");
            SetStatus("已填入零件族示例，点击开始生成。");
        }

        private void SheetMetalExample_Click(object sender, RoutedEventArgs e)
        {
            SetPrompt("在前视基准面用 100×60 的矩形创建厚度 2mm、折弯半径 1mm 的钣金基体法兰");
            SetStatus("已填入钣金示例，点击开始生成。");
        }

        private void DrawingViewExample_Click(object sender, RoutedEventArgs e)
        {
            SetPrompt(
                @"在当前工程图插入 C:\Users\Robus\AppData\Local\Temp\vulcan_demo_part.sldprt 的前视图");
            SetStatus("已填入工程图视图示例，请确认模型路径存在。");
        }

        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            SetPrompt(string.Empty);
            SetStatus("已清空建模需求。");
        }

        private void Panel_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            {
                e.Handled = true;
                if (!_workflow.IsBusy)
                {
                    GenerateBtn_Click(sender, e);
                }
            }
        }

        private async void TestConnection_Click(object sender, RoutedEventArgs e)
        {
            SetStatus("正在检测服务端连接...");
            try
            {
                string body = await new ApiClient().CheckHealthAsync();
                VulcanStatus.ReportHealth(true, "连接正常：" + body);
                SetStatus("服务端连接正常。");
            }
            catch (Exception ex)
            {
                VulcanStatus.ReportHealth(false, "连接失败：" + ex.Message);
                SetStatus("连接失败：" + ex.Message);
            }
        }

        private void Status_Click(object sender, RoutedEventArgs e)
        {
            var window = new StatusWindow { Owner = Window.GetWindow(this) };
            window.ShowDialog();
        }

        private void HistoryBtn_Click(object sender, RoutedEventArgs e)
        {
            var window = new HistoryWindow { Owner = Window.GetWindow(this) };
            if (window.ShowDialog() != true || window.SelectedEntry == null)
            {
                return;
            }

            if (window.UsePromptOnly)
            {
                SetPrompt(window.SelectedEntry.prompt);
                SetStatus("已载入历史需求，可编辑后重新生成。");
                return;
            }

            _workflow.Replay(window.SelectedEntry);
            UpdateResultButton();
        }

        private void Logs_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string folder = System.IO.Path.Combine(
                    System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop),
                    "Vulcan_Logs");
                System.IO.Directory.CreateDirectory(folder);
                System.Diagnostics.Process.Start("explorer.exe", folder);
            }
            catch (Exception ex)
            {
                SetStatus("无法打开日志目录：" + ex.Message);
            }
        }

        private void SettingsBtn_Click(object sender, RoutedEventArgs e)
        {
            var window = new SettingsWindow { Owner = Window.GetWindow(this) };
            if (window.ShowDialog() == true)
            {
                SetStatus("设置已保存。");
                VulcanStatus.ReportAction("设置已保存");
            }
        }

        private void ResultBtn_Click(object sender, RoutedEventArgs e)
        {
            RunResult result = VulcanStatus.LastResult;
            if (result == null)
            {
                SetStatus("还没有运行结果。");
                UpdateResultButton();
                return;
            }
            var window = new RunResultWindow(result) { Owner = Window.GetWindow(this) };
            window.ShowDialog();
        }

        private void UpdateResultButton()
        {
            ResultBtn.Visibility = VulcanStatus.LastResult != null
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void ModifyRunBtn_Click(object sender, RoutedEventArgs e)
        {
            _workflow.ModifyLastRun();
            UpdateResultButton();
        }

        private void UndoRunBtn_Click(object sender, RoutedEventArgs e)
        {
            _workflow.Rollback();
        }

        private async void GenerateBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_workflow.IsBusy)
            {
                _workflow.Cancel();
                return;
            }

            await _workflow.GenerateAsync(PromptTextBox.Text);
            UpdateResultButton();
        }

        private void UpdateRunActions(bool canRollback)
        {
            Visibility visibility = canRollback
                ? Visibility.Visible
                : Visibility.Collapsed;
            ModifyRunBtn.Visibility = visibility;
            UndoRunBtn.Visibility = visibility;
        }

        private void SetBusy(bool busy)
        {
            GenerateBtn.IsEnabled = true;
            GenerateBtn.Content = busy ? "取消生成" : "开始生成";
            PromptTextBox.IsEnabled = !busy;
            SettingsBtn.IsEnabled = !busy;
            HistoryBtn.IsEnabled = !busy;
            ResultBtn.IsEnabled = !busy;
            ModifyRunBtn.IsEnabled = !busy;
            UndoRunBtn.IsEnabled = !busy;
            ClearBtn.IsEnabled = !busy;
            BusyBar.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
            if (busy)
            {
                ApplyStatus("正在调用模型并准备预览…", StatusKind.Busy);
            }
            else
            {
                if (_statusKind == StatusKind.Busy)
                {
                    ApplyStatus("就绪", StatusKind.Info);
                }
                UpdateResultButton();
            }
        }

        public void SetStatus(string message)
        {
            string text = message ?? string.Empty;
            StatusKind kind = StatusKind.Info;
            if (text.Contains("失败") || text.Contains("错误")
                || text.Contains("无法") || text.Contains("超时")
                || text.Contains("异常"))
            {
                kind = StatusKind.Error;
            }
            else if (text.Contains("正在") || text.Contains("生成中"))
            {
                kind = StatusKind.Busy;
            }
            else if (text.Contains("完成") || text.Contains("成功")
                || text.Contains("已创建") || text.Contains("已回滚")
                || text.Contains("已载入") || text.Contains("已保存"))
            {
                kind = StatusKind.Success;
            }
            ApplyStatus(text, kind);
        }

        private void ApplyStatus(string message, StatusKind kind)
        {
            _statusKind = kind;
            StatusText.Text = message;
            switch (kind)
            {
                case StatusKind.Busy:
                    StatusBanner.Background = (System.Windows.Media.Brush)FindResource("BusyBgBrush");
                    StatusBanner.BorderBrush = (System.Windows.Media.Brush)FindResource("BusyBorderBrush");
                    StatusDot.Fill = (System.Windows.Media.Brush)FindResource("BusyBrush");
                    StatusText.Foreground = (System.Windows.Media.Brush)FindResource("BusyBrush");
                    BusyBar.Visibility = Visibility.Visible;
                    break;
                case StatusKind.Success:
                    StatusBanner.Background = (System.Windows.Media.Brush)FindResource("SuccessBgBrush");
                    StatusBanner.BorderBrush = (System.Windows.Media.Brush)FindResource("SuccessBorderBrush");
                    StatusDot.Fill = (System.Windows.Media.Brush)FindResource("SuccessBrush");
                    StatusText.Foreground = (System.Windows.Media.Brush)FindResource("SuccessBrush");
                    BusyBar.Visibility = Visibility.Collapsed;
                    break;
                case StatusKind.Error:
                    StatusBanner.Background = (System.Windows.Media.Brush)FindResource("ErrorBgBrush");
                    StatusBanner.BorderBrush = (System.Windows.Media.Brush)FindResource("ErrorBorderBrush");
                    StatusDot.Fill = (System.Windows.Media.Brush)FindResource("ErrorBrush");
                    StatusText.Foreground = (System.Windows.Media.Brush)FindResource("ErrorBrush");
                    BusyBar.Visibility = Visibility.Collapsed;
                    break;
                default:
                    StatusBanner.Background = (System.Windows.Media.Brush)FindResource("PageBrush");
                    StatusBanner.BorderBrush = (System.Windows.Media.Brush)FindResource("BorderBrush");
                    StatusDot.Fill = (System.Windows.Media.Brush)FindResource("TextMutedBrush");
                    StatusText.Foreground = (System.Windows.Media.Brush)FindResource("TextMutedBrush");
                    BusyBar.Visibility = Visibility.Collapsed;
                    break;
            }
        }
    }
}
