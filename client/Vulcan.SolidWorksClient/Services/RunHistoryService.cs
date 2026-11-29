using System.Collections.Generic;
using Vulcan.SolidWorksClient.Models;

namespace Vulcan.SolidWorksClient.Services
{
    /// <summary>
    /// Instance wrapper over the static run-history store.
    /// </summary>
    public sealed class RunHistoryService : IRunHistory
    {
        public static readonly RunHistoryService Default = new RunHistoryService();

        public RunHistoryEntry Record(
            string prompt,
            ModelData tree,
            bool executed,
            string error = null,
            RunResult result = null)
        {
            return RunHistoryStore.Record(prompt, tree, executed, error, result);
        }

        public void MarkLastRolledBack()
        {
            RunHistoryStore.MarkLastRolledBack();
        }

        public List<RunHistoryEntry> Load()
        {
            return RunHistoryStore.Load();
        }

        public int CountFeatures(ModelData tree)
        {
            return RunHistoryStore.CountFeatures(tree);
        }

        public void Clear()
        {
            RunHistoryStore.Clear();
        }
    }
}
