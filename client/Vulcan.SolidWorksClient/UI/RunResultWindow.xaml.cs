using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Vulcan.SolidWorksClient.Models;

namespace Vulcan.SolidWorksClient.UI
{
    public partial class RunResultWindow : Window
    {
        private readonly RunResult _result;

        public RunResultWindow(RunResult result)
        {
            InitializeComponent();
            UiAssets.ApplyIcon(this);
            _result = result;
            BindResult();
        }

        private void BindResult()
        {
            if (_result == null)
            {
                SummaryText.Text = "没有可显示的运行结果。";
                NoSnapshotText.Text = "没有运行结果";
                OpenSnapshotBtn.IsEnabled = false;
                NoWarningsText.Visibility = Visibility.Visible;
                return;
            }

            SummaryText.Text = "结果：" + _result.Summary;
            DocumentText.Text = DocumentLabel(_result.document_type);
            BodyText.Text = _result.has_solid_body
                ? _result.body_count + " 个实体"
                : "无实体";
            FeatureText.Text = _result.feature_count + " 个（新增 "
                + _result.created_features + "）";
            ChangeText.Text = "新增 " + _result.created_features
                + " 个特征，修改 " + _result.edited_dimensions + " 处尺寸";

            BboxText.Text = _result.bbox_mm != null && _result.bbox_mm.Length >= 6
                ? Format(_result.bbox_mm[3] - _result.bbox_mm[0]) + " × "
                  + Format(_result.bbox_mm[4] - _result.bbox_mm[1]) + " × "
                  + Format(_result.bbox_mm[5] - _result.bbox_mm[2]) + " mm"
                : "无";

            string volume = _result.volume_mm3 > 0
                ? Format(_result.volume_mm3 / 1000.0) + " cm³"
                : "无";
            if (_result.volume_delta_mm3 != 0)
            {
                volume += "（" + (_result.volume_delta_mm3 > 0 ? "+" : "")
                    + Format(_result.volume_delta_mm3 / 1000.0) + " cm³）";
            }
            VolumeText.Text = volume;

            if (!string.IsNullOrEmpty(_result.snapshot_path)
                && File.Exists(_result.snapshot_path))
            {
                try
                {
                    var image = new BitmapImage();
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.UriSource = new Uri(_result.snapshot_path);
                    image.EndInit();
                    SnapshotImage.Source = image;
                    NoSnapshotText.Visibility = Visibility.Collapsed;
                    OpenSnapshotBtn.IsEnabled = true;
                }
                catch (Exception)
                {
                    NoSnapshotText.Visibility = Visibility.Visible;
                    OpenSnapshotBtn.IsEnabled = false;
                }
            }
            else
            {
                NoSnapshotText.Visibility = Visibility.Visible;
                OpenSnapshotBtn.IsEnabled = false;
            }

            List<string> warnings = _result.warnings ?? new List<string>();
            WarningsList.ItemsSource = warnings;
            NoWarningsText.Visibility = warnings.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void OpenSnapshotBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_result == null
                || string.IsNullOrEmpty(_result.snapshot_path)
                || !File.Exists(_result.snapshot_path))
            {
                return;
            }
            try
            {
                Process.Start(_result.snapshot_path);
            }
            catch (Exception)
            {
            }
        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private static string DocumentLabel(string type)
        {
            switch (type)
            {
                case "part":
                    return "零件";
                case "assembly":
                    return "装配体";
                case "drawing":
                    return "工程图";
                default:
                    return string.IsNullOrEmpty(type) ? "未知" : type;
            }
        }

        private static string Format(double value)
        {
            return value.ToString("0.###", CultureInfo.InvariantCulture);
        }
    }
}
