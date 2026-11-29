using System;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using Vulcan.SolidWorksClient.Models;

namespace Vulcan.SolidWorksClient.Services
{
    public partial class SwModeler
    {
        /// <summary>
        /// Records model feature roles to dimension full names while a sketch is
        /// created, so configurations can override length, width, or diameter.
        /// </summary>
        private void RecordSketchDimensionRoles(string shape, string sketchName)
        {
            if (string.IsNullOrEmpty(_currentFeatureName))
            {
                return;
            }
            if (_currentFeatureType != "extrude"
                && _currentFeatureType != "cut"
                && _currentFeatureType != "hole")
            {
                return;
            }

            string normalizedShape = (shape ?? string.Empty).Trim().ToLowerInvariant();
            string[] roles;
            if (normalizedShape == "circle")
            {
                roles = new[] { "diameter" };
            }
            else if (normalizedShape == "rectangle")
            {
                roles = new[] { "length", "width" };
            }
            else
            {
                return;
            }

            Feature sketch = FindFeatureByName(sketchName);
            if (sketch == null)
            {
                return;
            }

            var dimensionNames = new List<string>();
            object current = sketch.GetFirstDisplayDimension();
            while (current != null && dimensionNames.Count < roles.Length)
            {
                DisplayDimension display = current as DisplayDimension;
                Dimension dimension = display == null
                    ? null
                    : display.GetDimension() as Dimension;
                if (dimension != null && !string.IsNullOrEmpty(dimension.FullName))
                {
                    dimensionNames.Add(dimension.FullName);
                }
                current = sketch.GetNextDisplayDimension(current);
            }

            for (int i = 0; i < roles.Length && i < dimensionNames.Count; i++)
            {
                string key = _currentFeatureName + "." + roles[i];
                if (!_dimensionRoles.ContainsKey(key))
                {
                    _dimensionRoles[key] = dimensionNames[i];
                    Logger.Info($"配置尺寸角色：{key} -> {dimensionNames[i]}");
                }
            }
        }

        private Feature FindFeatureByName(string name)
        {
            if (_activeModel == null || string.IsNullOrEmpty(name))
            {
                return null;
            }
            Feature feature = _activeModel.FirstFeature() as Feature;
            while (feature != null)
            {
                string featureName = null;
                try
                {
                    featureName = feature.Name;
                }
                catch (Exception)
                {
                }
                if (string.Equals(featureName, name, StringComparison.OrdinalIgnoreCase))
                {
                    return feature;
                }
                feature = feature.GetNextFeature() as Feature;
            }
            return null;
        }

        /// <summary>
        /// Creates one SolidWorks configuration per spec, activates it, and sets
        /// the requested dimensions in that configuration only.
        /// </summary>
        public void ApplyConfigurations(List<ConfigurationSpec> configurations)
        {
            if (configurations == null || configurations.Count == 0)
            {
                return;
            }
            if (_activeModel == null)
            {
                throw new InvalidOperationException("没有活动文档，无法创建配置");
            }

            IConfigurationManager manager =
                _activeModel.ConfigurationManager as IConfigurationManager;
            if (manager == null)
            {
                throw new InvalidOperationException("当前文档不支持配置");
            }

            string baseConfig = null;
            try
            {
                baseConfig = manager.ActiveConfiguration == null
                    ? null
                    : manager.ActiveConfiguration.Name;
            }
            catch (Exception ex)
            {
                Logger.Warning("读取当前配置失败", ex);
            }
            _runBaseConfigurationName = baseConfig;

            int applied = 0;
            foreach (ConfigurationSpec spec in configurations)
            {
                if (spec == null || string.IsNullOrWhiteSpace(spec.name))
                {
                    throw new InvalidOperationException("配置名称不能为空");
                }

                Configuration created = manager.AddConfiguration2(
                    spec.name.Trim(),
                    string.Empty,
                    string.Empty,
                    0,
                    baseConfig ?? string.Empty,
                    string.Empty,
                    true);
                if (created == null)
                {
                    throw new InvalidOperationException(
                        "创建配置失败：" + spec.name);
                }
                string targetName = spec.name.Trim();
                if (!_runConfigurationNames.Contains(targetName))
                {
                    _runConfigurationNames.Add(targetName);
                }
                // SolidWorks 2025 returns false even when activation succeeds,
                // so verify the active configuration instead of the return value.
                _activeModel.ShowConfiguration2(targetName);
                string activeName = manager.ActiveConfiguration == null
                    ? null
                    : manager.ActiveConfiguration.Name;
                if (!string.Equals(activeName, targetName, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "激活配置失败：" + spec.name + "（当前：" + (activeName ?? "<none>") + "）");
                }

                if (spec.overrides != null)
                {
                    foreach (KeyValuePair<string, double> pair in spec.overrides)
                    {
                        string fullName;
                        if (!_dimensionRoles.TryGetValue(pair.Key, out fullName))
                        {
                            throw new InvalidOperationException(
                                "配置引用了未知参数：" + pair.Key);
                        }
                        Dimension dimension = FindDimension(fullName);
                        if (dimension == null)
                        {
                            throw new InvalidOperationException(
                                "配置找不到尺寸：" + fullName);
                        }
                        if (pair.Value <= 0)
                        {
                            throw new InvalidOperationException(
                                "配置尺寸必须大于 0：" + pair.Key);
                        }

                        double valueMeters = pair.Value / 1000.0;
                        dimension.SetSystemValue3(
                            valueMeters,
                            (int)swSetValueInConfiguration_e
                                .swSetValue_InThisConfiguration,
                            null);
                        if (Math.Abs(dimension.SystemValue - valueMeters) > 1e-6)
                        {
                            throw new InvalidOperationException(
                                "配置尺寸设置未生效：" + pair.Key);
                        }
                    }
                }

                _activeModel.EditRebuild3();
                applied++;
            }

            if (!string.IsNullOrEmpty(baseConfig))
            {
                _activeModel.ShowConfiguration2(baseConfig);
            }
            Logger.Info($"已创建 {applied} 个配置");
        }
    }
}
