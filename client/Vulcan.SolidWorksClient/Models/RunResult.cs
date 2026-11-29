using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;

namespace Vulcan.SolidWorksClient.Models
{
    /// <summary>
    /// Snapshot of the geometry after a run, plus the checks and image path
    /// shown in the result window and stored with run history.
    /// </summary>
    public class RunResult
    {
        public string document_type;
        public bool has_solid_body;
        public int body_count;
        public int feature_count;
        public int created_features;
        public int edited_dimensions;
        public int configuration_count;
        public double[] bbox_mm;
        public double[] bbox_before_mm;
        public double volume_mm3;
        public double volume_before_mm3;
        public double volume_delta_mm3;
        public string snapshot_path;
        public List<string> warnings;

        [JsonIgnore]
        public string Summary
        {
            get
            {
                var parts = new List<string>();
                if (edited_dimensions > 0)
                {
                    parts.Add("修改 " + edited_dimensions + " 处尺寸");
                }
                if (created_features > 0)
                {
                    parts.Add("新增 " + created_features + " 个特征");
                }
                if (configuration_count > 0)
                {
                    parts.Add(configuration_count + " 个配置");
                }
                if (has_solid_body)
                {
                    parts.Add(body_count + " 个实体");
                }
                if (bbox_mm != null && bbox_mm.Length >= 6)
                {
                    parts.Add(
                        Format(bbox_mm[3] - bbox_mm[0]) + "×"
                        + Format(bbox_mm[4] - bbox_mm[1]) + "×"
                        + Format(bbox_mm[5] - bbox_mm[2]) + " mm");
                }
                if (warnings != null && warnings.Count > 0)
                {
                    parts.Add(warnings.Count + " 条提示");
                }
                if (parts.Count == 0)
                {
                    return "运行完成";
                }
                return string.Join(" · ", parts);
            }
        }

        private static string Format(double value)
        {
            return value.ToString("0.###", CultureInfo.InvariantCulture);
        }
    }
}
