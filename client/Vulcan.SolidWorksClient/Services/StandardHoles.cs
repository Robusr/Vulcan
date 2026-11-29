using System;
using System.Collections.Generic;

namespace Vulcan.SolidWorksClient.Services
{
    /// <summary>
    /// Metric standard-hole lookup: ISO 273 clearance holes and common coarse
    /// tap-drill diameters. Cosmetic thread annotations are not created yet.
    /// </summary>
    public static class StandardHoles
    {
        private static readonly Dictionary<string, double[]> Clearance =
            new Dictionary<string, double[]>(StringComparer.OrdinalIgnoreCase)
            {
                // close, normal, loose (mm)
                { "m3", new[] { 3.2, 3.4, 3.6 } },
                { "m4", new[] { 4.3, 4.5, 4.8 } },
                { "m5", new[] { 5.3, 5.5, 5.8 } },
                { "m6", new[] { 6.4, 6.6, 7.0 } },
                { "m8", new[] { 8.4, 9.0, 10.0 } },
                { "m10", new[] { 10.5, 11.0, 12.0 } },
                { "m12", new[] { 13.0, 13.5, 14.5 } },
                { "m16", new[] { 17.0, 17.5, 18.5 } },
                { "m20", new[] { 21.0, 22.0, 24.0 } },
                { "m24", new[] { 25.0, 26.0, 28.0 } }
            };

        private static readonly Dictionary<string, double> TapDrill =
            new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            {
                { "m3", 2.5 },
                { "m4", 3.3 },
                { "m5", 4.2 },
                { "m6", 5.0 },
                { "m8", 6.8 },
                { "m10", 8.5 },
                { "m12", 10.2 },
                { "m16", 14.0 },
                { "m20", 17.5 },
                { "m24", 21.0 }
            };

        public static bool TryResolveDiameter(
            string thread,
            string holeStyle,
            string fit,
            out double diameter,
            out string error)
        {
            diameter = 0;
            error = null;

            string key = Normalize(thread);
            if (key == null)
            {
                error = "标准孔缺少 thread";
                return false;
            }

            string style = (holeStyle ?? "clearance").Trim().ToLowerInvariant();
            if (style == "tapped" || style == "tap")
            {
                if (TapDrill.TryGetValue(key, out diameter))
                {
                    return true;
                }
                error = "不支持的螺纹规格: " + thread;
                return false;
            }
            if (style != "clearance")
            {
                error = "hole_style 仅支持 clearance 或 tapped";
                return false;
            }

            double[] values;
            if (!Clearance.TryGetValue(key, out values))
            {
                error = "不支持的螺纹规格: " + thread;
                return false;
            }

            string normalizedFit = (fit ?? "normal").Trim().ToLowerInvariant();
            int index = normalizedFit == "close" ? 0 : normalizedFit == "loose" ? 2 : 1;
            diameter = values[index];
            return true;
        }

        private static string Normalize(string thread)
        {
            if (string.IsNullOrWhiteSpace(thread))
            {
                return null;
            }
            string key = thread.Trim().ToUpperInvariant();
            int pitch = key.IndexOf('X');
            if (pitch > 0)
            {
                key = key.Substring(0, pitch);
            }
            if (!key.StartsWith("M", StringComparison.Ordinal))
            {
                key = "M" + key;
            }
            return key;
        }
    }
}
