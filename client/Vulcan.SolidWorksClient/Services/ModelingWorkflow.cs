using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vulcan.SolidWorksClient.Models;

namespace Vulcan.SolidWorksClient.Services
{
    public enum WorkflowStatus
    {
        Ready,
        Busy,
        Success,
        Error
    }

    /// <summary>
    /// One generation loop shared by the task pane and the modal fallback:
    /// request, validate, preview, execute, record history, and roll back.
    /// UI concerns are injected as callbacks so this class stays testable.
    /// </summary>
    public sealed class ModelingWorkflow
    {
        private readonly IModelingBackend _backend;
        private readonly Func<IGenerationClient> _clientFactory;
        private readonly Func<ModelData, string, ModelData> _preview;
        private readonly Func<string, string, bool> _confirm;
        private readonly Action<string, WorkflowStatus> _status;
        private readonly Action<bool> _busy;
        private readonly Action<bool> _runActions;
        private readonly Action<string> _setPrompt;
        private readonly IRunHistory _history;

        private ModelData _lastTree;
        private string _lastPrompt;
        private CancellationTokenSource _cts;
        private bool _isBusy;

        public ModelingWorkflow(
            IModelingBackend backend,
            Func<IGenerationClient> clientFactory,
            Func<ModelData, string, ModelData> preview,
            Func<string, string, bool> confirm,
            Action<string, WorkflowStatus> status,
            Action<bool> busy,
            Action<bool> runActions,
            Action<string> setPrompt,
            IRunHistory history)
        {
            _backend = backend ?? throw new ArgumentNullException(nameof(backend));
            _clientFactory = clientFactory ?? throw new ArgumentNullException(nameof(clientFactory));
            _preview = preview ?? throw new ArgumentNullException(nameof(preview));
            _confirm = confirm ?? throw new ArgumentNullException(nameof(confirm));
            _status = status ?? throw new ArgumentNullException(nameof(status));
            _busy = busy ?? throw new ArgumentNullException(nameof(busy));
            _runActions = runActions ?? throw new ArgumentNullException(nameof(runActions));
            _setPrompt = setPrompt ?? throw new ArgumentNullException(nameof(setPrompt));
            _history = history ?? throw new ArgumentNullException(nameof(history));
        }

        public bool IsBusy
        {
            get { return _isBusy; }
        }

        public void RefreshRunActions()
        {
            UpdateRunActions();
        }

        public void Cancel()
        {
            if (_cts != null)
            {
                _cts.Cancel();
            }
        }

        public async Task GenerateAsync(string prompt)
        {
            if (_isBusy)
            {
                Cancel();
                return;
            }

            string userPrompt = (prompt ?? string.Empty).Trim();
            if (userPrompt.Length == 0)
            {
                Report("请先输入建模需求。", WorkflowStatus.Error);
                return;
            }

            SetBusy(true);
            Report("正在请求模型生成参数...", WorkflowStatus.Busy);
            _cts = new CancellationTokenSource();

            try
            {
                DocumentContext context = _backend.CaptureDocumentContext();
                IGenerationClient client = _clientFactory();
                var progress = new ActionProgress<string>(
                    message => Report(message, WorkflowStatus.Busy));

                ModelData tree = await client.GenerateModelStreamAsync(
                    userPrompt, progress, _cts.Token, null, context);

                if (tree == null)
                {
                    Report("服务端未返回特征树。", WorkflowStatus.Error);
                    return;
                }
                if (client.LastRepairAttempts > 0)
                {
                    Report("服务端已自动修正模型输出，正在校验...", WorkflowStatus.Busy);
                }

                List<string> errors = FeatureTreeValidator.Validate(tree);
                if (errors.Count > 0)
                {
                    string message = "模型返回参数无效：" + string.Join("；", errors.Take(3));
                    Report(message, WorkflowStatus.Error);
                    VulcanStatus.ReportAction("校验失败", 0, message);
                    return;
                }

                ModelData confirmed = _preview(tree, userPrompt);
                if (confirmed == null)
                {
                    Report("已取消执行。", WorkflowStatus.Ready);
                    return;
                }
                ExecuteConfirmed(confirmed, userPrompt);
            }
            catch (OperationCanceledException)
            {
                Logger.Info("用户取消了生成请求");
                Report("已取消生成。", WorkflowStatus.Ready);
                VulcanStatus.ReportAction("生成已取消");
            }
            catch (Exception ex)
            {
                Logger.Error("生成失败", ex);
                Report("生成失败：" + ex.Message, WorkflowStatus.Error);
                VulcanStatus.ReportAction("生成失败", 0, ex.Message);
            }
            finally
            {
                CancellationTokenSource completed = _cts;
                _cts = null;
                if (completed != null)
                {
                    completed.Dispose();
                }
                SetBusy(false);
                UpdateRunActions();
            }
        }

        public void Replay(RunHistoryEntry entry)
        {
            if (_isBusy)
            {
                return;
            }
            if (entry == null || entry.tree == null)
            {
                Report("这条历史记录没有可载入的特征树。", WorkflowStatus.Error);
                return;
            }

            ModelData confirmed = _preview(entry.tree, entry.prompt ?? string.Empty);
            if (confirmed == null)
            {
                Report("已取消执行历史记录。", WorkflowStatus.Ready);
                return;
            }

            _setPrompt(entry.prompt ?? string.Empty);
            ExecuteConfirmed(confirmed, entry.prompt ?? string.Empty);
        }

        public void ModifyLastRun()
        {
            if (_isBusy)
            {
                return;
            }

            string reason;
            if (!_backend.CanRollbackLastRun(out reason))
            {
                Report(reason, WorkflowStatus.Error);
                UpdateRunActions();
                return;
            }

            ModelData tree = _lastTree;
            string prompt = _lastPrompt;
            if (tree == null)
            {
                List<RunHistoryEntry> entries = _history.Load();
                RunHistoryEntry last = entries.Count > 0 ? entries[0] : null;
                if (last != null)
                {
                    tree = last.tree;
                    prompt = last.prompt;
                }
            }
            if (tree == null)
            {
                Report("找不到本次生成的特征树，请先从历史重新载入。", WorkflowStatus.Error);
                return;
            }

            if (!_confirm(
                "将先回滚本次生成，再打开预览继续修改。若在预览中取消，模型会保持已回滚状态，可从历史重新载入。确定继续吗？",
                "修改本次结果"))
            {
                return;
            }

            int undone;
            string message;
            if (!_backend.TryRollbackLastRun(out undone, out message))
            {
                Report(message, WorkflowStatus.Error);
                UpdateRunActions();
                return;
            }

            _history.MarkLastRolledBack();
            UpdateRunActions();
            _setPrompt(prompt ?? string.Empty);

            ModelData confirmed = _preview(tree, prompt ?? string.Empty);
            if (confirmed == null)
            {
                Report("已回滚本次生成，预览已取消。可从历史重新载入。", WorkflowStatus.Ready);
                return;
            }

            Report(
                "已回滚 " + undone + " 个特征，正在写入修改后的结果...",
                WorkflowStatus.Busy);
            ExecuteConfirmed(confirmed, prompt ?? string.Empty);
        }

        public void Rollback()
        {
            if (_isBusy)
            {
                return;
            }

            string reason;
            if (!_backend.CanRollbackLastRun(out reason))
            {
                Report(reason, WorkflowStatus.Error);
                UpdateRunActions();
                return;
            }

            if (!_confirm(
                "将回滚本次 Vulcan 生成创建的特征。若生成后还手动改过模型，请先确认没有需要保留的改动。",
                "回滚本次生成"))
            {
                return;
            }

            int undone;
            string message;
            if (_backend.TryRollbackLastRun(out undone, out message))
            {
                _history.MarkLastRolledBack();
                Report(message, WorkflowStatus.Success);
                VulcanStatus.ReportAction("已回滚本次生成", 0, message);
            }
            else
            {
                Report(message, WorkflowStatus.Error);
            }
            UpdateRunActions();
        }

        private void ExecuteConfirmed(ModelData tree, string prompt)
        {
            _lastTree = tree;
            _lastPrompt = prompt;
            Report("正在写入 SolidWorks 特征...", WorkflowStatus.Busy);

            try
            {
                _backend.ExecuteModeling(tree, prompt);
                RunResult result = CaptureResult();
                _history.Record(prompt, tree, true, null, result);
                if (result != null)
                {
                    VulcanStatus.ReportRun(result);
                    Report("模型生成完成：" + result.Summary, WorkflowStatus.Success);
                    VulcanStatus.ReportAction("模型生成完成", result.feature_count);
                }
                else
                {
                    Report("模型生成完成。", WorkflowStatus.Success);
                    VulcanStatus.ReportAction(
                        "模型生成完成", _history.CountFeatures(tree));
                }
            }
            catch (Exception ex)
            {
                Logger.Error("写入特征失败", ex);
                RunResult result = CaptureResult();
                _history.Record(prompt, tree, false, ex.Message, result);
                if (result != null)
                {
                    VulcanStatus.ReportRun(result);
                }
                Report("生成失败：" + ex.Message, WorkflowStatus.Error);
                VulcanStatus.ReportAction(
                    "生成失败", result == null ? 0 : result.feature_count, ex.Message);
            }
            finally
            {
                UpdateRunActions();
            }
        }

        private RunResult CaptureResult()
        {
            try
            {
                return _backend.CaptureRunResult();
            }
            catch (Exception ex)
            {
                Logger.Warning("运行时几何验证失败", ex);
                return null;
            }
        }

        private void UpdateRunActions()
        {
            string reason;
            bool canRollback = _backend.CanRollbackLastRun(out reason);
            _runActions(canRollback);
        }

        private void SetBusy(bool busy)
        {
            _isBusy = busy;
            _busy(busy);
        }

        private void Report(string message, WorkflowStatus status)
        {
            _status(message, status);
        }
    }

    /// <summary>
    /// Reports progress synchronously; the streaming client resumes on the UI
    /// context, so the final status is never overwritten by a queued update.
    /// </summary>
    internal sealed class ActionProgress<T> : IProgress<T>
    {
        private readonly Action<T> _action;

        public ActionProgress(Action<T> action)
        {
            _action = action ?? throw new ArgumentNullException(nameof(action));
        }

        public void Report(T value)
        {
            _action(value);
        }
    }
}
