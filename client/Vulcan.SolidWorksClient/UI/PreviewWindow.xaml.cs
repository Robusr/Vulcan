using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Vulcan.SolidWorksClient.Models;
using Vulcan.SolidWorksClient.Services;

namespace Vulcan.SolidWorksClient.UI
{
    public partial class PreviewWindow : Window
    {
        private readonly DispatcherTimer _validationTimer;
        private readonly string _originalJson;
        private readonly SwModeler _swModeler;
        private readonly List<string> _revisionUndoStack = new List<string>();
        private string _latestPrompt;
        private string _contextSummary;
        private DocumentContext _documentContext;
        private CancellationTokenSource _revisionCts;
        private bool _isBusy;
        private int _revisionCount;

        public ModelData Result { get; private set; }

        private static readonly JsonSerializerSettings DisplayJsonSettings =
            new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                Formatting = Formatting.Indented
            };

        public PreviewWindow(ModelData modelData, string prompt, SwModeler swModeler = null)
        {
            InitializeComponent();
            UiAssets.ApplyIcon(this);

            _swModeler = swModeler;
            _latestPrompt = prompt ?? string.Empty;

            _validationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(350)
            };
            _validationTimer.Tick += ValidationTimer_Tick;

            _originalJson = JsonConvert.SerializeObject(modelData, DisplayJsonSettings);
            JsonEditor.Text = _originalJson;

            UpdatePromptText();

            Loaded += (sender, args) =>
            {
                CaptureContext();
                JsonEditor.Focus();
                ValidateEditor();
            };

            Closing += (sender, args) =>
            {
                if (_revisionCts != null)
                {
                    try
                    {
                        _revisionCts.Cancel();
                    }
                    catch (ObjectDisposedException)
                    {
                    }
                }
            };
        }

        private void CaptureContext()
        {
            if (_swModeler == null)
            {
                _contextSummary = "未附带文档上下文；修改只更新 JSON。";
                RevisionHint.Text = _contextSummary;
                return;
            }

            try
            {
                _documentContext = _swModeler.CaptureDocumentContext();
            }
            catch (Exception ex)
            {
                Logger.Warning("读取预览上下文失败", ex);
                _documentContext = null;
            }

            if (_documentContext == null)
            {
                _contextSummary = "未检测到活动文档；修改只更新 JSON。";
            }
            else
            {
                var parts = new List<string>();
                if (!string.IsNullOrEmpty(_documentContext.document_type))
                {
                    parts.Add(_documentContext.document_type);
                }
                if (_documentContext.body_count > 0)
                {
                    parts.Add(_documentContext.body_count + " 个实体");
                }
                if (_documentContext.feature_count > 0)
                {
                    parts.Add(_documentContext.feature_count + " 个特征");
                }
                if (_documentContext.selection != null && _documentContext.selection.Count > 0)
                {
                    parts.Add(_documentContext.selection.Count + " 个选中对象");
                }
                _contextSummary = "上下文：" + string.Join(" · ", parts) + "；修改只更新 JSON。";
            }
            RevisionHint.Text = _contextSummary;
        }

        private void JsonEditor_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (_validationTimer == null)
            {
                return;
            }
            _validationTimer.Stop();
            _validationTimer.Start();
        }

        private void ValidationTimer_Tick(object sender, EventArgs e)
        {
            _validationTimer.Stop();
            ValidateEditor();
        }

        private bool ValidateEditor()
        {
            List<string> errors;
            ParseAndValidate(out errors);

            if (errors.Count == 0)
            {
                ValidationBanner.Visibility = Visibility.Collapsed;
                ValidationHint.Text = "JSON 有效";
                ValidationHint.Foreground = (Brush)FindResource("SuccessBrush");
                ExecuteBtn.IsEnabled = !_isBusy;
                return true;
            }

            ShowErrors(errors);
            return false;
        }

        private ModelData ParseAndValidate(out List<string> errors)
        {
            errors = new List<string>();

            ModelData parsed;
            try
            {
                parsed = JsonConvert.DeserializeObject<ModelData>(JsonEditor.Text);
            }
            catch (Exception ex)
            {
                errors.Add("JSON 解析失败：" + ex.Message);
                return null;
            }

            if (parsed == null)
            {
                errors.Add("JSON 内容为空");
                return null;
            }

            errors.AddRange(FeatureTreeValidator.Validate(parsed));
            return parsed;
        }

        private void ShowErrors(IReadOnlyList<string> errors)
        {
            ValidationBanner.Visibility = Visibility.Visible;
            ValidationBanner.Background = (Brush)FindResource("ErrorBgBrush");
            ValidationBanner.BorderBrush = (Brush)FindResource("ErrorBorderBrush");
            ValidationIcon.Text = "";
            ValidationIcon.Foreground = (Brush)FindResource("ErrorBrush");
            ValidationText.Foreground = (Brush)FindResource("ErrorBrush");

            ValidationText.Text = string.Join("\n", errors.Take(6));
            if (errors.Count > 6)
            {
                ValidationText.Text += "\n...";
            }

            ValidationHint.Text = "有错误";
            ValidationHint.Foreground = (Brush)FindResource("ErrorBrush");
            ExecuteBtn.IsEnabled = false;
        }

        private async void ReviseBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_isBusy)
            {
                if (_revisionCts != null)
                {
                    _revisionCts.Cancel();
                }
                return;
            }

            string instruction = (RevisionTextBox.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(instruction))
            {
                RevisionHint.Text = "请先输入修改内容。";
                RevisionTextBox.Focus();
                return;
            }

            List<string> errors;
            ModelData currentTree = ParseAndValidate(out errors);
            if (currentTree == null || errors.Count > 0)
            {
                ShowErrors(errors);
                RevisionHint.Text = "当前 JSON 有错误，请先修正后再继续修改。";
                return;
            }

            SetBusy(true, "正在请求修改...");
            _revisionCts = new CancellationTokenSource();

            try
            {
                var api = new ApiClient();
                var progress = new Progress<string>(message =>
                {
                    RevisionHint.Text = message;
                });

                ModelData revised = await api.GenerateModelStreamAsync(
                    instruction,
                    progress,
                    _revisionCts.Token,
                    currentTree,
                    _documentContext);

                if (revised == null)
                {
                    throw new InvalidOperationException("服务端未返回修改后的特征树");
                }

                List<string> revisedErrors = FeatureTreeValidator.Validate(revised);
                if (revisedErrors.Count > 0)
                {
                    RevisionHint.Text = "修改结果未通过校验，已保留原树："
                        + string.Join("；", revisedErrors.Take(2));
                    return;
                }

                _revisionUndoStack.Add(JsonEditor.Text);
                if (_revisionUndoStack.Count > 20)
                {
                    _revisionUndoStack.RemoveAt(0);
                }
                UndoRevisionBtn.IsEnabled = true;

                JsonEditor.Text = JsonConvert.SerializeObject(revised, DisplayJsonSettings);
                _revisionCount++;
                UpdatePromptText();
                RevisionTextBox.Clear();

                if (api.LastRepairAttempts > 0)
                {
                    RevisionHint.Text = "修改已应用（服务端自动修正了 "
                        + api.LastRepairAttempts + " 次）。";
                }
                else
                {
                    RevisionHint.Text = "修改已应用。";
                }
            }
            catch (OperationCanceledException)
            {
                RevisionHint.Text = "已取消修改。";
            }
            catch (Exception ex)
            {
                Logger.Error("继续修改失败", ex);
                RevisionHint.Text = "修改失败：" + ex.Message;
            }
            finally
            {
                CancellationTokenSource completed = _revisionCts;
                _revisionCts = null;
                if (completed != null)
                {
                    completed.Dispose();
                }
                SetBusy(false, null);
            }
        }

        private void UndoRevisionBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_isBusy || _revisionUndoStack.Count == 0)
            {
                return;
            }

            int last = _revisionUndoStack.Count - 1;
            JsonEditor.Text = _revisionUndoStack[last];
            _revisionUndoStack.RemoveAt(last);
            UndoRevisionBtn.IsEnabled = _revisionUndoStack.Count > 0;
            _revisionCount = Math.Max(0, _revisionCount - 1);
            UpdatePromptText();
            RevisionHint.Text = "已撤销上一次修改。";
            ValidateEditor();
        }

        private void UpdatePromptText()
        {
            string suffix = _revisionCount > 0 ? " · 已修改 " + _revisionCount + " 次" : string.Empty;
            PromptText.Text = "需求：" + Truncate(_latestPrompt, 120) + suffix;
            PromptText.ToolTip = _latestPrompt;
        }

        private void SetBusy(bool busy, string message)
        {
            _isBusy = busy;
            JsonEditor.IsEnabled = !busy;
            RevisionTextBox.IsEnabled = !busy;
            FormatBtn.IsEnabled = !busy;
            ResetBtn.IsEnabled = !busy;
            CancelBtn.IsEnabled = !busy;
            UndoRevisionBtn.IsEnabled = !busy && _revisionUndoStack.Count > 0;
            ReviseBtn.Content = busy ? "取消修改" : "应用修改";
            ExecuteBtn.IsEnabled = !busy;

            if (busy)
            {
                ExecuteBtn.IsEnabled = false;
                if (!string.IsNullOrEmpty(message))
                {
                    RevisionHint.Text = message;
                }
            }
            else
            {
                ValidateEditor();
            }
        }

        private void FormatBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                JsonEditor.Text = JToken.Parse(JsonEditor.Text).ToString(Formatting.Indented);
                ValidateEditor();
            }
            catch (Exception ex)
            {
                ShowErrors(new List<string> { "JSON 格式化失败：" + ex.Message });
            }
        }

        private void ResetBtn_Click(object sender, RoutedEventArgs e)
        {
            JsonEditor.Text = _originalJson;
            _revisionUndoStack.Clear();
            UndoRevisionBtn.IsEnabled = false;
            _revisionCount = 0;
            UpdatePromptText();
            RevisionHint.Text = _contextSummary ?? "已恢复原始特征树。";
            ValidateEditor();
        }

        private void ExecuteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_isBusy)
            {
                return;
            }

            List<string> errors;
            ModelData parsed = ParseAndValidate(out errors);
            if (errors.Count > 0)
            {
                ShowErrors(errors);
                return;
            }

            Result = parsed;
            DialogResult = true;
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Control)
            {
                e.Handled = true;
                if (RevisionTextBox.IsKeyboardFocusWithin)
                {
                    ReviseBtn_Click(ReviseBtn, new RoutedEventArgs());
                    return;
                }
                if (ExecuteBtn.IsEnabled)
                {
                    ExecuteBtn_Click(ExecuteBtn, new RoutedEventArgs());
                }
            }
            else if (e.Key == Key.Escape)
            {
                e.Handled = true;
                if (_isBusy)
                {
                    if (_revisionCts != null)
                    {
                        _revisionCts.Cancel();
                    }
                    return;
                }
                DialogResult = false;
            }
        }

        private static string Truncate(string value, int length)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= length)
            {
                return value ?? string.Empty;
            }
            return value.Substring(0, length) + "...";
        }
    }
}
