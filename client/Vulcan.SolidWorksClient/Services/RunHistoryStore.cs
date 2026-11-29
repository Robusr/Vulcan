using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Vulcan.SolidWorksClient.Models;

namespace Vulcan.SolidWorksClient.Services
{
    /// <summary>
    /// One recorded Vulcan run. Trees are stored so a run can be reviewed or
    /// replayed later without calling the model again.
    /// </summary>
    public class RunHistoryEntry
    {
        public string id;
        public string timestamp;
        public string prompt;
        public bool executed;
        public bool rolled_back;
        public string error;
        public int feature_count;
        public string model_name;
        public ModelData tree;
        public RunResult result;
    }

    /// <summary>
    /// Local, bounded run history under %APPDATA%\Vulcan\history.json.
    /// </summary>
    public static class RunHistoryStore
    {
        private const int MaxEntries = 50;
        private static readonly object Sync = new object();

        public static string HistoryPath
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "Vulcan",
                    "history.json");
            }
        }

        public static List<RunHistoryEntry> Load()
        {
            lock (Sync)
            {
                return LoadUnlocked();
            }
        }

        public static RunHistoryEntry Record(
            string prompt,
            ModelData tree,
            bool executed,
            string error = null,
            RunResult result = null)
        {
            var entry = new RunHistoryEntry
            {
                id = Guid.NewGuid().ToString("N"),
                timestamp = DateTimeOffset.Now.ToString("o"),
                prompt = prompt ?? string.Empty,
                executed = executed,
                rolled_back = false,
                error = error,
                feature_count = CountFeatures(tree),
                model_name = tree == null ? null : tree.model_name,
                tree = tree,
                result = result
            };

            lock (Sync)
            {
                List<RunHistoryEntry> entries = LoadUnlocked();
                entries.Insert(0, entry);
                if (entries.Count > MaxEntries)
                {
                    entries.RemoveRange(MaxEntries, entries.Count - MaxEntries);
                }
                SaveUnlocked(entries);
            }
            return entry;
        }

        public static void MarkLastRolledBack()
        {
            lock (Sync)
            {
                List<RunHistoryEntry> entries = LoadUnlocked();
                if (entries.Count == 0)
                {
                    return;
                }
                entries[0].rolled_back = true;
                SaveUnlocked(entries);
            }
        }

        public static void Clear()
        {
            lock (Sync)
            {
                SaveUnlocked(new List<RunHistoryEntry>());
            }
        }

        public static int CountFeatures(ModelData data)
        {
            if (data == null)
            {
                return 0;
            }
            if (data.features != null && data.features.Count > 0)
            {
                return data.features.Count;
            }
            return string.IsNullOrEmpty(data.feature_type) ? 0 : 1;
        }

        private static List<RunHistoryEntry> LoadUnlocked()
        {
            try
            {
                string path = HistoryPath;
                if (!File.Exists(path))
                {
                    return new List<RunHistoryEntry>();
                }
                string json = File.ReadAllText(path, Encoding.UTF8);
                List<RunHistoryEntry> entries =
                    JsonConvert.DeserializeObject<List<RunHistoryEntry>>(json);
                if (entries == null)
                {
                    return new List<RunHistoryEntry>();
                }
                entries.RemoveAll(entry => entry == null);
                return entries;
            }
            catch (Exception ex)
            {
                Logger.Warning("读取运行历史失败，已忽略历史文件", ex);
                return new List<RunHistoryEntry>();
            }
        }

        private static void SaveUnlocked(List<RunHistoryEntry> entries)
        {
            try
            {
                string path = HistoryPath;
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string temp = path + ".tmp";
                File.WriteAllText(
                    temp,
                    JsonConvert.SerializeObject(entries, Formatting.Indented),
                    new UTF8Encoding(false));
                File.Copy(temp, path, true);
                File.Delete(temp);
            }
            catch (Exception ex)
            {
                Logger.Warning("写入运行历史失败", ex);
            }
        }
    }
}
