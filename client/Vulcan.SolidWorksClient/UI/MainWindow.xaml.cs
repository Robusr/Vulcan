using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Vulcan.SolidWorksClient.Models;
using Vulcan.SolidWorksClient.Services;

namespace Vulcan.SolidWorksClient.UI
{
    public partial class MainWindow : Window
    {
        private readonly SwModeler _swModeler;
        private readonly ModelingWorkflow _workflow;

        public MainWindow(SwModeler swModeler)
        {
            InitializeComponent();
            _swModeler = swModeler ?? throw new ArgumentNullException(nameof(swModeler));
            _workflow = new ModelingWorkflow(
                swModeler,
                () => new ApiClient(),
                (tree, prompt) => ShowPreview(tree, prompt),
                Confirm,
                (message, status) => SetStatus(message, status),
                SetBusy,
                UpdateRunActions,
                SetPrompt,
                RunHistoryService.Default);

            UiAssets.ApplyIcon(this);
            UpdatePlaceholder();
            UpdateCharCount();
            _workflow.RefreshRunActions();
            UpdateResultButton();
            SetStatus("就绪", WorkflowStatus.Ready);
        }

        public void SetPrompt(string prompt)
        {
            PromptTextBox.Text = prompt ?? string.Empty;
            PromptTextBox.CaretIndex = PromptTextBox.Text.Length;
            PromptTextBox.Focus();
        }

        private ModelData ShowPreview(ModelData tree, string prompt)
        {
            var preview = new PreviewWindow(tree, prompt, _swModeler) { Owner = this };
            return preview.ShowDialog() == true ? preview.Result : null;
        }

        private bool Confirm(string message, string title)
        {
            return MessageBox.Show(
                this,
                message,
                title,
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning) == MessageBoxResult.Yes;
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
                SetStatus("设置已保存。", WorkflowStatus.Success);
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

            if (window.UsePromptOnly)
            {
                SetPrompt(window.SelectedEntry.prompt);
                SetStatus("已载入历史需求，可编辑后重新生成。", WorkflowStatus.Success);
                return;
            }

            _workflow.Replay(window.SelectedEntry);
            UpdateResultButton();
        }

        private void ResultBtn_Click(object sender, RoutedEventArgs e)
        {
            RunResult result = VulcanStatus.LastResult;
            if (result == null)
            {
                SetStatus("还没有运行结果。", WorkflowStatus.Ready);
                UpdateResultButton();
                return;
            }
            var window = new RunResultWindow(result) { Owner = this };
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
            BusyBar.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
            PromptTextBox.IsEnabled = !busy;
            ExamplePanel.IsEnabled = !busy;
            SettingsBtn.IsEnabled = !busy;
            HistoryBtn.IsEnabled = !busy;
            ResultBtn.IsEnabled = !busy;
            ModifyRunBtn.IsEnabled = !busy;
            UndoRunBtn.IsEnabled = !busy;
            if (!busy)
            {
                UpdateResultButton();
            }
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Control)
            {
                e.Handled = true;
                GenerateBtn_Click(GenerateBtn, new RoutedEventArgs());
            }
        }

        private void SetStatus(string message, WorkflowStatus status)
        {
            string icon;
            string backgroundKey;
            string borderKey;
            string foregroundKey;

            switch (status)
            {
                case WorkflowStatus.Busy:
                    icon = "";
                    backgroundKey = "BusyBgBrush";
                    borderKey = "BusyBorderBrush";
                    foregroundKey = "BusyBrush";
                    break;
                case WorkflowStatus.Error:
                    icon = "";
                    backgroundKey = "ErrorBgBrush";
                    borderKey = "ErrorBorderBrush";
                    foregroundKey = "ErrorBrush";
                    break;
                case WorkflowStatus.Success:
                case WorkflowStatus.Ready:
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
    }
}
