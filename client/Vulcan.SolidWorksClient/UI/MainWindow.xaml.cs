using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Vulcan.SolidWorksClient.Models;
using Vulcan.SolidWorksClient.Services;

namespace Vulcan.SolidWorksClient.UI
{
    public partial class MainWindow : Window
    {
        private readonly SwModeler _swModeler;
        private bool _isBusy;
        private CancellationTokenSource _generationCts;
        private ModelData _lastRunTree;
        private string _lastRunPrompt;

        public MainWindow(SwModeler swModeler)
        {
            InitializeComponent();
            _swModeler = swModeler ?? throw new ArgumentNullException(nameof(swModeler));
            UiAssets.ApplyIcon(this);
            UpdatePlaceholder();
            UpdateCharCount();
            UpdateUndoButton();
            SetStatus("就绪", StatusKind.Ready);
        }



        public void SetPrompt(string prompt)
        {
            PromptTextBox.Text = prompt ?? string.Empty;
            PromptTextBox.CaretIndex = PromptTextBox.Text.Length;
            PromptTextBox.Focus();
        }

        private void PromptTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdatePlaceholder();
            UpdateCharCount();
        }

        private void UpdatePlaceholder()
        {
            PlaceholderText.Visibility = string.IsNullOrEmpty(PromptTextBox.Text)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void UpdateCharCount()
        {
            int length = PromptTextBox.Text == null ? 0 : PromptTextBox.Text.Length;
            CharCountText.Text = length + " / 4000";
            if (length >= 3900)
            {
                CharCountText.Foreground = (Brush)FindResource("ErrorBrush");
            }
            else if (length >= 3500)
            {
                CharCountText.Foreground = (Brush)FindResource("BusyBrush");
            }
            else
            {
                CharCountText.Foreground = (Brush)FindResource("TextMutedBrush");
            }
        }

        private void ExampleChip_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            string text = button == null ? null : button.Tag as string;
            if (string.IsNullOrEmpty(text))
            {
                return;
            }
            PromptTextBox.Text = text;
            PromptTextBox.CaretIndex = text.Length;
            PromptTextBox.Focus();
        }

        private void SettingsBtn_Click(object sender, RoutedEventArgs e)
        {
            var window = new SettingsWindow { Owner = this };
            if (window.ShowDialog() == true)
            {
                SetStatus("设置已保存。", StatusKind.Success);
                VulcanStatus.ReportAction("设置已保存");
            }
        }

        private void HistoryBtn_Click(object sender, RoutedEventArgs e)
        {
            var window = new HistoryWindow { Owner = this };
            if (window.ShowDialog() != true || window.SelectedEntry == null)
            {
                return;
            }

            RunHistoryEntry entry = window.SelectedEntry;
            if (window.UsePromptOnly)
            {
                SetPrompt(entry.prompt);
                SetStatus("已载入历史需求，可编辑后重新生成。", StatusKind.Success);
                return;
            }

            if (entry.tree == null)
            {
                SetStatus("这条历史记录没有可载入的特征树。", StatusKind.Error);
                return;
            }

            var preview = new PreviewWindow(entry.tree, entry.prompt, _swModeler) { Owner = this };
            if (preview.ShowDialog() != true || preview.Result == null)
            {
                SetStatus("已取消执行历史记录。", StatusKind.Ready);
                return;
            }

            ExecuteConfirmed(preview.Result, entry.prompt);
            SetPrompt(entry.prompt);
        }

        private void ModifyRunBtn_Click(object sender, RoutedEventArgs e)
        {
            string reason;
            if (!_swModeler.CanRollbackLastRun(out reason))
            {
                SetStatus(reason, StatusKind.Error);
                UpdateUndoButton();
                return;
            }

            ModelData tree = _lastRunTree;
            string prompt = _lastRunPrompt;
            if (tree == null)
            {
                var history = RunHistoryStore.Load();
                RunHistoryEntry last = history.Count > 0 ? history[0] : null;
                if (last != null)
                {
                    tree = last.tree;
                    prompt = last.prompt;
                }
            }
            if (tree == null)
            {
                SetStatus("找不到本次生成的特征树，请先从历史重新载入。", StatusKind.Error);
                return;
            }

            MessageBoxResult answer = MessageBox.Show(
                this,
                "将先回滚本次生成，再打开预览继续修改。若在预览中取消，模型会保持已回滚状态，可从历史重新载入。确定继续吗？",
                "修改本次结果",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            int undone;
            string message;
            if (!_swModeler.TryRollbackLastRun(out undone, out message))
            {
                SetStatus(message, StatusKind.Error);
                UpdateUndoButton();
                return;
            }

            RunHistoryStore.MarkLastRolledBack();
            UpdateUndoButton();
            SetPrompt(prompt);

            var preview = new PreviewWindow(tree, prompt, _swModeler) { Owner = this };
            if (preview.ShowDialog() != true || preview.Result == null)
            {
                SetStatus("已回滚本次生成，预览已取消。可从历史重新载入。", StatusKind.Ready);
                return;
            }

            SetStatus("已回滚 " + undone + " 个特征，正在写入修改后的结果...", StatusKind.Busy);
            ExecuteConfirmed(preview.Result, prompt);
        }

        private void UndoRunBtn_Click(object sender, RoutedEventArgs e)
        {
            string reason;
            if (!_swModeler.CanRollbackLastRun(out reason))
            {
                SetStatus(reason, StatusKind.Error);
                UpdateUndoButton();
                return;
            }

            MessageBoxResult answer = MessageBox.Show(
                this,
                "将回滚本次 Vulcan 生成创建的特征。若生成后还手动改过模型，请先确认没有需要保留的改动。",
                "回滚本次生成",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            int undone;
            string message;
            if (_swModeler.TryRollbackLastRun(out undone, out message))
            {
                RunHistoryStore.MarkLastRolledBack();
                SetStatus(message, StatusKind.Success);
                VulcanStatus.ReportAction("已回滚本次生成", 0, message);
            }
            else
            {
                SetStatus(message, StatusKind.Error);
            }
            UpdateUndoButton();
        }

        private async void GenerateBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_isBusy)
            {
                if (_generationCts != null)
                {
                    _generationCts.Cancel();
                }
                return;
            }

            string userPrompt = (PromptTextBox.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(userPrompt))
            {
                SetStatus("请先输入建模需求。", StatusKind.Error);
                PromptTextBox.Focus();
                return;
            }

            SetBusy(true);
            SetStatus("正在请求模型生成参数...", StatusKind.Busy);
            _generationCts = new CancellationTokenSource();

            try
            {
                DocumentContext context = _swModeler.CaptureDocumentContext();
                var apiClient = new ApiClient();
                var progress = new Progress<string>(message =>
                    StatusText.Text = message);
                ModelData modelData = await apiClient.GenerateModelStreamAsync(
                    userPrompt, progress, _generationCts.Token, null, context);

                if (apiClient.LastRepairAttempts > 0)
                {
                    SetStatus("服务端已自动修正模型输出，正在校验...", StatusKind.Busy);
                }

                var validationErrors = FeatureTreeValidator.Validate(modelData);
                if (validationErrors.Count > 0)
                {
                    Logger.Warning(
                        "模型返回参数未通过客户端校验: " + string.Join("; ", validationErrors.Take(3)),
                        null);
                    SetStatus(
                        "模型返回参数无效：" + string.Join("；", validationErrors.Take(3)),
                        StatusKind.Error);
                    return;
                }

                var preview = new PreviewWindow(modelData, userPrompt, _swModeler) { Owner = this };
                if (preview.ShowDialog() != true || preview.Result == null)
                {
                    SetStatus("已取消执行。", StatusKind.Ready);
                    return;
                }

                ExecuteConfirmed(preview.Result, userPrompt);
            }
            catch (OperationCanceledException)
            {
                Logger.Info("用户取消了生成请求");
                SetStatus("已取消生成。", StatusKind.Ready);
                VulcanStatus.ReportAction("生成已取消");
            }
            catch (Exception ex)
            {
                Logger.Error("生成失败", ex);
                SetStatus("生成失败：" + ex.Message, StatusKind.Error);
                VulcanStatus.ReportAction("生成失败", 0, ex.Message);
            }
            finally
            {
                _generationCts.Dispose();
                _generationCts = null;
                SetBusy(false);
                UpdateUndoButton();
            }
        }

        private void ExecuteConfirmed(ModelData tree, string prompt)
        {
            _lastRunTree = tree;
            _lastRunPrompt = prompt;
            SetStatus("正在写入 SolidWorks 特征...", StatusKind.Busy);
            try
            {
                _swModeler.ExecuteModeling(tree, prompt);
                SetStatus("模型生成完成。", StatusKind.Success);
                RunHistoryStore.Record(prompt, tree, true);
                VulcanStatus.ReportAction("模型生成完成", RunHistoryStore.CountFeatures(tree));
            }
            catch (Exception ex)
            {
                Logger.Error("写入特征失败", ex);
                SetStatus("生成失败：" + ex.Message, StatusKind.Error);
                RunHistoryStore.Record(prompt, tree, false, ex.Message);
                VulcanStatus.ReportAction("生成失败", 0, ex.Message);
            }
            finally
            {
                UpdateUndoButton();
            }
        }

        private void UpdateUndoButton()
        {
            string reason;
            bool canRollback = _swModeler.CanRollbackLastRun(out reason);
            Visibility visibility = canRollback ? Visibility.Visible : Visibility.Collapsed;
            ModifyRunBtn.Visibility = visibility;
            UndoRunBtn.Visibility = visibility;
        }

        private void SetBusy(bool busy)
        {
            _isBusy = busy;
            GenerateBtn.IsEnabled = true;
            GenerateBtn.Content = busy ? "取消生成" : "开始生成";
            BusyBar.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
            PromptTextBox.IsEnabled = !busy;
            ExamplePanel.IsEnabled = !busy;
            SettingsBtn.IsEnabled = !busy;
            HistoryBtn.IsEnabled = !busy;
            ModifyRunBtn.IsEnabled = !busy;
            UndoRunBtn.IsEnabled = !busy;
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Control)
            {
                e.Handled = true;
                GenerateBtn_Click(GenerateBtn, new RoutedEventArgs());
            }
        }

        private void SetStatus(string message, StatusKind kind)
        {
            string icon;
            string backgroundKey;
            string borderKey;
            string foregroundKey;

            switch (kind)
            {
                case StatusKind.Busy:
                    icon = "";
                    backgroundKey = "BusyBgBrush";
                    borderKey = "BusyBorderBrush";
                    foregroundKey = "BusyBrush";
                    break;
                case StatusKind.Error:
                    icon = "";
                    backgroundKey = "ErrorBgBrush";
                    borderKey = "ErrorBorderBrush";
                    foregroundKey = "ErrorBrush";
                    break;
                case StatusKind.Success:
                case StatusKind.Ready:
                default:
                    icon = "";
                    backgroundKey = "SuccessBgBrush";
                    borderKey = "SuccessBorderBrush";
                    foregroundKey = "SuccessBrush";
                    break;
            }

            StatusIcon.Text = icon;
            StatusText.Text = message;
            StatusBanner.Background = (Brush)FindResource(backgroundKey);
            StatusBanner.BorderBrush = (Brush)FindResource(borderKey);
            StatusIcon.Foreground = (Brush)FindResource(foregroundKey);
            StatusText.Foreground = (Brush)FindResource(foregroundKey);
        }

        private enum StatusKind
        {
            Ready,
            Busy,
            Success,
            Error
        }
    }
}
