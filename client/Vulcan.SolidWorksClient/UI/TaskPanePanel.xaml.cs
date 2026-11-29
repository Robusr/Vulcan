using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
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
        private SwModeler _swModeler;
        private bool _isBusy;
        private CancellationTokenSource _generationCts;
        private ModelData _lastRunTree;
        private string _lastRunPrompt;

        public TaskPanePanel()
        {
            InitializeComponent();
        }

        public void Initialize(SwModeler swModeler)
        {
            _swModeler = swModeler;
            SetStatus("就绪。生成后可在预览窗口继续修改。");
            UpdateUndoButton();
        }

        public void SetPrompt(string prompt)
        {
            PromptTextBox.Text = prompt ?? string.Empty;
            PromptTextBox.CaretIndex = PromptTextBox.Text.Length;
            PromptTextBox.Focus();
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

            RunHistoryEntry entry = window.SelectedEntry;
            if (window.UsePromptOnly)
            {
                SetPrompt(entry.prompt);
                SetStatus("已载入历史需求，可编辑后重新生成。");
                return;
            }

            if (entry.tree == null)
            {
                SetStatus("这条历史记录没有可载入的特征树。");
                return;
            }

            var preview = new PreviewWindow(entry.tree, entry.prompt, _swModeler)
            {
                Owner = Window.GetWindow(this)
            };
            if (preview.ShowDialog() != true || preview.Result == null)
            {
                SetStatus("已取消执行历史记录。");
                return;
            }

            ExecuteConfirmed(preview.Result, entry.prompt);
            SetPrompt(entry.prompt);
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

        private void ModifyRunBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_swModeler == null)
            {
                return;
            }

            string reason;
            if (!_swModeler.CanRollbackLastRun(out reason))
            {
                SetStatus(reason);
                UpdateRunActions();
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
                SetStatus("找不到本次生成的特征树，请先从历史重新载入。");
                return;
            }

            MessageBoxResult answer = MessageBox.Show(
                Window.GetWindow(this),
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
                SetStatus(message);
                UpdateRunActions();
                return;
            }

            RunHistoryStore.MarkLastRolledBack();
            UpdateRunActions();
            SetPrompt(prompt);

            var preview = new PreviewWindow(tree, prompt, _swModeler)
            {
                Owner = Window.GetWindow(this)
            };
            if (preview.ShowDialog() != true || preview.Result == null)
            {
                SetStatus("已回滚本次生成，预览已取消。可从历史重新载入。");
                return;
            }

            SetStatus("已回滚 " + undone + " 个特征，正在写入修改后的结果...");
            ExecuteConfirmed(preview.Result, prompt);
        }

        private void UndoRunBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_swModeler == null)
            {
                return;
            }

            string reason;
            if (!_swModeler.CanRollbackLastRun(out reason))
            {
                SetStatus(reason);
                UpdateUndoButton();
                return;
            }

            MessageBoxResult answer = MessageBox.Show(
                Window.GetWindow(this),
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
                SetStatus(message);
                VulcanStatus.ReportAction("已回滚本次生成", 0, message);
            }
            else
            {
                SetStatus(message);
            }
            UpdateRunActions();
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
                SetStatus("请先输入建模需求。");
                return;
            }

            SetBusy(true);
            SetStatus("正在请求模型生成参数...");
            _generationCts = new CancellationTokenSource();

            try
            {
                DocumentContext context = _swModeler == null
                    ? null
                    : _swModeler.CaptureDocumentContext();
                var apiClient = new ApiClient();
                var progress = new Progress<string>(SetStatus);
                ModelData modelData = await apiClient.GenerateModelStreamAsync(
                    userPrompt, progress, _generationCts.Token, null, context);

                if (apiClient.LastRepairAttempts > 0)
                {
                    SetStatus("服务端已自动修正模型输出，正在校验...");
                }

                var validationErrors = FeatureTreeValidator.Validate(modelData);
                if (validationErrors.Count > 0)
                {
                    string message = "模型返回参数无效：" + string.Join("；", validationErrors.Take(3));
                    SetStatus(message);
                    VulcanStatus.ReportAction("校验失败", 0, message);
                    return;
                }

                var preview = new PreviewWindow(modelData, userPrompt, _swModeler)
                {
                    Owner = Window.GetWindow(this)
                };
                if (preview.ShowDialog() != true || preview.Result == null)
                {
                    SetStatus("已取消执行。");
                    return;
                }

                ExecuteConfirmed(preview.Result, userPrompt);
            }
            catch (OperationCanceledException)
            {
                Logger.Info("用户取消了生成请求");
                SetStatus("已取消生成。");
                VulcanStatus.ReportAction("生成已取消");
            }
            catch (Exception ex)
            {
                Logger.Error("任务窗格生成失败", ex);
                SetStatus("生成失败：" + ex.Message);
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
            SetStatus("正在写入 SolidWorks 特征...");
            try
            {
                _swModeler.ExecuteModeling(tree, prompt);
                SetStatus("模型生成完成。");
                RunHistoryStore.Record(prompt, tree, true);
                VulcanStatus.ReportAction("模型生成完成", RunHistoryStore.CountFeatures(tree));
            }
            catch (Exception ex)
            {
                Logger.Error("任务窗格写入特征失败", ex);
                SetStatus("生成失败：" + ex.Message);
                RunHistoryStore.Record(prompt, tree, false, ex.Message);
                VulcanStatus.ReportAction("生成失败", 0, ex.Message);
            }
            finally
            {
                UpdateUndoButton();
            }
        }

        private void UpdateRunActions()
        {
            bool canRollback = false;
            if (_swModeler != null)
            {
                string reason;
                canRollback = _swModeler.CanRollbackLastRun(out reason);
            }
            Visibility visibility = canRollback ? Visibility.Visible : Visibility.Collapsed;
            ModifyRunBtn.Visibility = visibility;
            UndoRunBtn.Visibility = visibility;
        }

        private void UpdateUndoButton()
        {
            UpdateRunActions();
        }

        private void SetBusy(bool busy)
        {
            _isBusy = busy;
            GenerateBtn.IsEnabled = true;
            GenerateBtn.Content = busy ? "取消生成" : "开始生成";
            PromptTextBox.IsEnabled = !busy;
            SettingsBtn.IsEnabled = !busy;
            HistoryBtn.IsEnabled = !busy;
            ModifyRunBtn.IsEnabled = !busy;
            UndoRunBtn.IsEnabled = !busy;
        }

        public void SetStatus(string message)
        {
            StatusText.Text = message;
        }
    }
}
