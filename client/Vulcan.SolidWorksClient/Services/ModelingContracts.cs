using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vulcan.SolidWorksClient.Models;

namespace Vulcan.SolidWorksClient.Services
{
    /// <summary>
    /// Seam over the model server so the workflow can be tested without HTTP.
    /// </summary>
    public interface IGenerationClient
    {
        int LastRepairAttempts { get; }

        Task<ModelData> GenerateModelStreamAsync(
            string userPrompt,
            IProgress<string> progress,
            CancellationToken cancellationToken,
            ModelData currentTree = null,
            DocumentContext context = null);
    }

    /// <summary>
    /// Seam over the SolidWorks modeler for the workflow and tests.
    /// </summary>
    public interface IModelingBackend
    {
        void ExecuteModeling(ModelData modelData, string userRequest = "");

        DocumentContext CaptureDocumentContext();

        bool HasRollbackRun();

        bool CanRollbackLastRun(out string reason);

        bool TryRollbackLastRun(out int undone, out string message);

        RunResult CaptureRunResult();
    }

    /// <summary>
    /// Seam over the local run history so tests do not touch %APPDATA%.
    /// </summary>
    public interface IRunHistory
    {
        RunHistoryEntry Record(
            string prompt,
            ModelData tree,
            bool executed,
            string error = null,
            RunResult result = null);

        void MarkLastRolledBack();

        List<RunHistoryEntry> Load();

        int CountFeatures(ModelData tree);

        void Clear();
    }
}
