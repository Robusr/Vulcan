using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Newtonsoft.Json;
using Vulcan.SolidWorksClient.Services;

namespace Vulcan.SolidWorksClient.UI
{
    /// <summary>
    /// Browsable run history. The caller decides whether the selected tree opens
    /// in the preview gate or only its prompt is reused.
    /// </summary>
    public partial class HistoryWindow : Window
    {
        private readonly IRunHistory _history = RunHistoryService.Default;

        public RunHistoryEntry SelectedEntry { get; private set; }
        public bool UsePromptOnly { get; private set; }

        public HistoryWindow()
        {
            InitializeComponent();
            UiAssets.ApplyIcon(this);
            Reload();
        }

        private void Reload()
        {
            var items = new List<HistoryListItem>();
            foreach (RunHistoryEntry entry in _history.Load())
            {
                items.Add(new HistoryListItem(entry));
            }

            HistoryList.ItemsSource = items;
            EmptyText.Visibility = items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            if (items.Count > 0)
            {
                HistoryList.SelectedIndex = 0;
            }
            HintText.Text = items.Count == 0
                ? "暂无记录。"
                : "共 " + items.Count + " 条记录；双击可直接载入。";
            UpdateButtons();
        }

        private HistoryListItem Current
        {
            get { return HistoryList.SelectedItem as HistoryListItem; }
        }

        private void UpdateButtons()
        {
            HistoryListItem current = Current;
            bool hasTree = current != null && current.Entry != null && current.Entry.tree != null;
            LoadBtn.IsEnabled = hasTree;
            CopyBtn.IsEnabled = hasTree;
            ReuseBtn.IsEnabled = current != null && current.Entry != null;
            ViewResultBtn.IsEnabled = current != null
                && current.Entry != null
                && current.Entry.result != null;
        }

        private void ViewResultBtn_Click(object sender, RoutedEventArgs e)
        {
            HistoryListItem current = Current;
            if (current == null || current.Entry == null || current.Entry.result == null)
            {
                return;
            }
            var window = new RunResultWindow(current.Entry.result) { Owner = this };
            window.ShowDialog();
        }

        private void HistoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateButtons();
        }

        private void HistoryList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            LoadSelected(false);
        }

        private void LoadBtn_Click(object sender, RoutedEventArgs e)
        {
            LoadSelected(false);
        }

        private void ReuseBtn_Click(object sender, RoutedEventArgs e)
        {
            LoadSelected(true);
        }

        private void LoadSelected(bool promptOnly)
        {
            HistoryListItem current = Current;
            if (current == null || current.Entry == null)
            {
                return;
            }
            if (!promptOnly && current.Entry.tree == null)
            {
                return;
            }

            SelectedEntry = current.Entry;
            UsePromptOnly = promptOnly;
            DialogResult = true;
        }

        private void CopyBtn_Click(object sender, RoutedEventArgs e)
        {
            HistoryListItem current = Current;
            if (current == null || current.Entry == null || current.Entry.tree == null)
            {
                return;
            }

            try
            {
                Clipboard.SetText(
                    JsonConvert.SerializeObject(current.Entry.tree, Formatting.Indented));
                HintText.Text = "JSON 已复制到剪贴板。";
            }
            catch (Exception ex)
            {
                HintText.Text = "复制失败：" + ex.Message;
            }
        }

        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult answer = MessageBox.Show(
                this,
                "清空后无法恢复，确定要删除全部运行历史吗？",
                "清空运行历史",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            _history.Clear();
            Reload();
        }
    }

    public class HistoryListItem
    {
        public RunHistoryEntry Entry { get; private set; }
        public string Title { get; private set; }
        public string Detail { get; private set; }
        public string Status { get; private set; }
        public Brush StatusBrush { get; private set; }

        public HistoryListItem(RunHistoryEntry entry)
        {
            Entry = entry;

            string prompt = (entry.prompt ?? string.Empty)
                .Replace("\r", " ")
                .Replace("\n", " ")
                .Trim();
            if (prompt.Length > 90)
            {
                prompt = prompt.Substring(0, 90) + "...";
            }
            if (string.IsNullOrEmpty(prompt))
            {
                prompt = "(无需求)";
            }

            Title = FormatWhen(entry.timestamp) + " · " + prompt;

            string detail = entry.feature_count + " 个特征";
            if (!string.IsNullOrEmpty(entry.model_name))
            {
                detail += " · " + entry.model_name;
            }
            if (!string.IsNullOrEmpty(entry.error))
            {
                detail += " · " + entry.error;
            }
            Detail = detail;

            if (entry.rolled_back)
            {
                Status = "已回滚";
                StatusBrush = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93));
            }
            else if (entry.executed)
            {
                Status = "已执行";
                StatusBrush = new SolidColorBrush(Color.FromRgb(0x1A, 0x7F, 0x37));
            }
            else if (!string.IsNullOrEmpty(entry.error))
            {
                Status = "失败";
                StatusBrush = new SolidColorBrush(Color.FromRgb(0xB4, 0x23, 0x18));
            }
            else
            {
                Status = "未执行";
                StatusBrush = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93));
            }
        }

        private static string FormatWhen(string timestamp)
        {
            DateTimeOffset parsed;
            if (!string.IsNullOrEmpty(timestamp)
                && DateTimeOffset.TryParse(timestamp, out parsed))
            {
                return parsed.ToLocalTime().ToString("MM-dd HH:mm");
            }
            return timestamp ?? string.Empty;
        }
    }
}
