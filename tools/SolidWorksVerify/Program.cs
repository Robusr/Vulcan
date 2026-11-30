using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using Vulcan.SolidWorksClient.Models;
using Vulcan.SolidWorksClient.Services;

namespace SwVerify
{
    internal static class Program
    {
        private static ISldWorks _swApp;
        private static string _captureDir;

        [STAThread]
        private static int Main(string[] args)
        {
            SetProcessDPIAware();
            Console.OutputEncoding = Encoding.UTF8;
            var log = new StringBuilder();
            int failures = 0;
            int captureIndex = Array.IndexOf(args, "--capture");
            if (captureIndex >= 0 && captureIndex + 1 < args.Length)
            {
                _captureDir = args[captureIndex + 1];
                System.IO.Directory.CreateDirectory(_captureDir);
            }

            try
            {
                _swApp = (ISldWorks)Activator.CreateInstance(Type.GetTypeFromProgID("SldWorks.Application"));
                _swApp.Visible = true;
                Console.WriteLine("SolidWorks revision: " + _swApp.RevisionNumber());
                DisablePrompts();

                string template = ResolvePartTemplate();
                Console.WriteLine("Part template: " + (template ?? "<none>"));
                if (string.IsNullOrEmpty(template))
                {
                    Console.WriteLine("NO TEMPLATE");
                    return 2;
                }

                failures += RunScenario(template, "cylinder", Cylinder(), "拉伸直径50圆柱");
                failures += RunParametricEdit(template);
                failures += RunScenario(template, "plate-4holes", Plate(), "四角各打一个直径10mm通孔");
                failures += RunBoxScenario(
                    template,
                    "extrude-midplane",
                    MidPlane(),
                    "中面拉伸 20mm",
                    box => Math.Abs(box[2] + 10.0) < 0.6 && Math.Abs(box[5] - 10.0) < 0.6);
                failures += RunBoxScenario(
                    template,
                    "extrude-two-sided",
                    TwoSided(),
                    "双向拉伸 10 + 30mm",
                    box =>
                    {
                        double span = box[5] - box[2];
                        bool forward = Math.Abs(box[2] + 30.0) < 0.6 && Math.Abs(box[5] - 10.0) < 0.6;
                        bool reverse = Math.Abs(box[2] + 10.0) < 0.6 && Math.Abs(box[5] - 30.0) < 0.6;
                        return Math.Abs(span - 40.0) < 0.6 && (forward || reverse);
                    });
                failures += RunScenario(template, "cut-midplane", CutMidPlane(), "中面切除 40mm");
                failures += RunScenario(template, "cut-through-next", CutThroughNext(), "成形到下一面切除");
                failures += RunScenario(template, "cut-two-sided", CutTwoSided(), "双向盲切 5 + 30mm");
                failures += RunFeatureEdit(template);
                failures += RunBoxScenario(
                    template,
                    "offset-extrude",
                    OffsetExtrude(),
                    "在偏移 20mm 的基准面上拉伸",
                    box =>
                        (Math.Abs(box[2] - 20.0) < 0.6 && Math.Abs(box[5] - 40.0) < 0.6)
                        || (Math.Abs(box[2] + 40.0) < 0.6 && Math.Abs(box[5] + 20.0) < 0.6));
                failures += RunScenario(template, "offset-cut", OffsetCut(), "在偏移 10mm 的基准面上切除");
                failures += RunOffsetRollback(template);
                failures += RunRuntimeVerification(template);
                failures += RunBoxScenario(
                    template,
                    "freeform-sketch",
                    FreeformSketch(),
                    "自由折线草图拉伸",
                    box => Math.Abs((box[3] - box[0]) - 40.0) < 0.6
                        && Math.Abs((box[4] - box[1]) - 40.0) < 0.6
                        && Math.Abs((box[5] - box[2]) - 20.0) < 0.6);
                failures += RunStandardHole(
                    template, "standard-hole-clearance",
                    StandardHole("M8", "clearance", "normal"), 9.0);
                failures += RunStandardHole(
                    template, "standard-hole-tapped",
                    StandardHole("M8", "tapped", "normal"), 6.8);
                failures += RunConfigurations(template);
                failures += RunBoxScenario(
                    template,
                    "base-flange",
                    BaseFlange(),
                    "钣金基体法兰 100×60×2",
                    box => Math.Abs((box[3] - box[0]) - 100.0) < 0.6
                        && Math.Abs((box[4] - box[1]) - 60.0) < 0.6
                        && Math.Abs((box[5] - box[2]) - 2.0) < 0.2);
                failures += RunScenario(template, "slot-cut", SlotCut(), "拉伸板后切一个直槽口");
                failures += RunScenario(template, "polygon", Polygon(), "六边形拉伸");
                failures += RunScenario(template, "revolve", Revolve(), "旋转矩形轮廓");
                failures += RunScenario(template, "ellipse", Ellipse(), "椭圆拉伸");
                failures += RunScenario(template, "sweep-line", SweepLine(), "圆形轮廓扫掠直线路径");
                failures += RunScenario(template, "blind-cut", BlindCut(), "盲切一个深度8mm的孔");
                failures += RunScenario(template, "counterbore", Counterbore(), "沉孔");
                failures += RunScenario(template, "countersink", Countersink(), "埋头孔");
                failures += RunScenario(template, "hole-array", HoleArray(), "孔阵列");
                failures += RunScenario(template, "fillet-axis-z", FilletAxisZ(), "只圆角竖直边");
                failures += RunScenario(template, "chamfer-circular", ChamferCircular(), "只倒角圆形边");
                failures += RunRollback(template);
                string drawingTemplate = ResolveTemplate("*.drwdot");
                if (drawingTemplate != null)
                {
                    failures += RunDrawingNote(drawingTemplate);
                    failures += RunDrawingView(template, drawingTemplate);
                }
                string assemblyTemplate = ResolveTemplate("*.asmdot");
                if (assemblyTemplate != null)
                {
                    failures += RunAssemblyInsert(template, assemblyTemplate);
                }
            }
            catch (Exception ex)
            {
                failures++;
                Console.WriteLine("HARNESS ERROR: " + ex);
            }
            finally
            {
                RestorePrompts();
            }

            Console.WriteLine(failures == 0 ? "SW VERIFY PASSED" : "SW VERIFY FAILURES: " + failures);
            return failures == 0 ? 0 : 1;
        }

        private static readonly int[] PromptToggles =
        {
            (int)swUserPreferenceToggle_e.swInputDimValOnCreate,
            (int)swUserPreferenceToggle_e.swSketchPromptToCloseSketch,
            (int)swUserPreferenceToggle_e.swSketchOverdefiningDimsPromptToSetState,
            (int)swUserPreferenceToggle_e.swExtRefNoPromptOrSave
        };

        private static bool[] _originalPromptToggles;

        private static void DisablePrompts()
        {
            try
            {
                _originalPromptToggles = new bool[PromptToggles.Length];
                for (int i = 0; i < PromptToggles.Length; i++)
                {
                    _originalPromptToggles[i] = _swApp.GetUserPreferenceToggle(PromptToggles[i]);
                }

                _swApp.SetUserPreferenceToggle(PromptToggles[0], false);
                _swApp.SetUserPreferenceToggle(PromptToggles[1], false);
                _swApp.SetUserPreferenceToggle(PromptToggles[2], false);
                _swApp.SetUserPreferenceToggle(PromptToggles[3], true);
                Console.WriteLine("prompts disabled: input-dim, close-sketch, over-define, ext-ref");
            }
            catch (Exception ex)
            {
                Console.WriteLine("prompt preference update failed: " + ex.Message);
            }
        }

        private static void RestorePrompts()
        {
            if (_originalPromptToggles == null)
            {
                return;
            }

            try
            {
                for (int i = 0; i < PromptToggles.Length; i++)
                {
                    _swApp.SetUserPreferenceToggle(PromptToggles[i], _originalPromptToggles[i]);
                }
                Console.WriteLine("prompts restored");
            }
            catch (Exception ex)
            {
                Console.WriteLine("prompt restore failed: " + ex.Message);
            }
        }

        private static void CaptureScreen(string name)
        {
            if (string.IsNullOrEmpty(_captureDir))
            {
                return;
            }
            try
            {
                ModelDoc2 doc = _swApp.ActiveDoc as ModelDoc2;
                if (doc != null)
                {
                    doc.ViewZoomtofit2();
                }
                Process process = Process.GetProcessesByName("SLDWORKS")
                    .FirstOrDefault(p => p.MainWindowHandle != IntPtr.Zero);
                if (process == null)
                {
                    return;
                }
                SetForegroundWindow(process.MainWindowHandle);
                Thread.Sleep(350);
                RECT rect;
                if (!GetWindowRect(process.MainWindowHandle, out rect))
                {
                    return;
                }
                int width = Math.Max(1, rect.Right - rect.Left);
                int height = Math.Max(1, rect.Bottom - rect.Top);
                using (var bitmap = new Bitmap(width, height))
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.CopyFromScreen(rect.Left, rect.Top, 0, 0, new Size(width, height));
                    string safe = string.Join("_", name.Split(System.IO.Path.GetInvalidFileNameChars()));
                    bitmap.Save(
                        System.IO.Path.Combine(_captureDir, safe + ".png"),
                        ImageFormat.Png);
                }
                Console.WriteLine("  captured " + name);
            }
            catch (Exception ex)
            {
                Console.WriteLine("  capture failed: " + ex.Message);
            }
        }

        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        private static string ResolvePartTemplate()
        {
            string[] candidates =
            {
                _swApp.GetUserPreferenceStringValue(
                    (int)swUserPreferenceStringValue_e.swDefaultTemplatePart),
                _swApp.GetDocumentTemplate((int)swDocumentTypes_e.swDocPART, "", 0, 0, 0)
            };

            foreach (string candidate in candidates)
            {
                if (!string.IsNullOrEmpty(candidate) && System.IO.File.Exists(candidate))
                {
                    return candidate;
                }
            }

            string programData = System.Environment.GetFolderPath(System.Environment.SpecialFolder.CommonApplicationData);
            string templates = System.IO.Path.Combine(programData, "SolidWorks", "SOLIDWORKS 2025", "templates");
            if (System.IO.Directory.Exists(templates))
            {
                string[] partTemplates = System.IO.Directory.GetFiles(templates, "*.prtdot");
                if (partTemplates.Length > 0)
                {
                    Array.Sort(partTemplates);
                    return partTemplates[0];
                }
            }

            return null;
        }

        private static void PrintErrors(string context)
        {
            try
            {
                object msgs;
                object ids;
                object types;
                _swApp.GetErrorMessages(out msgs, out ids, out types);
                if (msgs is string[] messages && messages.Length > 0)
                {
                    Console.WriteLine(context + " errors: " + string.Join(" | ", messages));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(context + " error query failed: " + ex.Message);
            }
        }

        private static int RunScenario(string template, string name, ModelData data, string prompt)
        {
            Console.WriteLine("=== SCENARIO " + name + " ===");
            ModelDoc2 doc = null;
            try
            {
                doc = _swApp.NewDocument(template, 0, 0, 0) as ModelDoc2;
                if (doc == null)
                {
                    PrintErrors(name);
                    Console.WriteLine("FAIL " + name + ": NewDocument returned null");
                    return 1;
                }

                var modeler = new SwModeler(_swApp);
                modeler.ExecuteModeling(data, prompt);

                Inspect(doc);
                CaptureScreen(name);
                Console.WriteLine("PASS " + name);
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL " + name + ": " + ex.Message);
                return 1;
            }
            finally
            {
                if (doc != null)
                {
                    try
                    {
                        _swApp.QuitDoc(doc.GetTitle());
                    }
                    catch (Exception closeEx)
                    {
                        Console.WriteLine("close failed: " + closeEx.Message);
                    }
                }
            }
        }

        private static int RunFeatureEdit(string template)
        {
            Console.WriteLine("=== SCENARIO feature-edit ===");
            ModelDoc2 doc = null;
            try
            {
                doc = _swApp.NewDocument(template, 0, 0, 0) as ModelDoc2;
                if (doc == null)
                {
                    PrintErrors("feature-edit");
                    Console.WriteLine("FAIL feature-edit: NewDocument returned null");
                    return 1;
                }

                var modeler = new SwModeler(_swApp);
                modeler.ExecuteModeling(Plate(), "feature edit smoke");
                DocumentContext beforeContext = modeler.CaptureDocumentContext();
                ContextDimension dimension = beforeContext == null
                    ? null
                    : beforeContext.features
                        .Where(f => f.dimensions != null)
                        .SelectMany(f => f.dimensions)
                        .FirstOrDefault(d => Math.Abs(d.value_mm - 10.0) < 0.01);
                if (dimension == null)
                {
                    Console.WriteLine("FAIL feature-edit: no 10 mm dimension in context");
                    return 1;
                }

                var edit = new ModelData
                {
                    features = new List<FeatureItem>
                    {
                        new FeatureItem
                        {
                            feature_type = "edit_dimension",
                            @params = P(
                                "dimension", dimension.full_name,
                                "value", 12.0)
                        }
                    }
                };
                modeler.ExecuteModeling(edit, "change the hole to 12 mm");
                CaptureScreen("RunFeatureEdit");

                DocumentContext afterContext = modeler.CaptureDocumentContext();
                ContextDimension changed = afterContext == null
                    ? null
                    : afterContext.features
                        .Where(f => f.dimensions != null)
                        .SelectMany(f => f.dimensions)
                        .FirstOrDefault(d => string.Equals(
                            d.full_name, dimension.full_name, StringComparison.OrdinalIgnoreCase));
                if (changed == null || Math.Abs(changed.value_mm - 12.0) > 0.01)
                {
                    Console.WriteLine(
                        "FAIL feature-edit: value after edit = "
                        + (changed == null ? "<missing>" : changed.value_mm.ToString("0.###")));
                    return 1;
                }

                int undone;
                string message;
                if (!modeler.TryRollbackLastRun(out undone, out message))
                {
                    Console.WriteLine("FAIL feature-edit: rollback failed: " + message);
                    return 1;
                }

                DocumentContext rolledBack = modeler.CaptureDocumentContext();
                ContextDimension restored = rolledBack == null
                    ? null
                    : rolledBack.features
                        .Where(f => f.dimensions != null)
                        .SelectMany(f => f.dimensions)
                        .FirstOrDefault(d => string.Equals(
                            d.full_name, dimension.full_name, StringComparison.OrdinalIgnoreCase));
                if (restored == null || Math.Abs(restored.value_mm - 10.0) > 0.01)
                {
                    Console.WriteLine(
                        "FAIL feature-edit: value after rollback = "
                        + (restored == null ? "<missing>" : restored.value_mm.ToString("0.###")));
                    return 1;
                }

                Console.WriteLine(
                    "  dimension: " + dimension.full_name
                    + " 10 -> 12 -> " + restored.value_mm.ToString("0.###"));
                Console.WriteLine("  rollback: " + message);
                Console.WriteLine("PASS feature-edit");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL feature-edit: " + ex.Message);
                return 1;
            }
            finally
            {
                if (doc != null)
                {
                    try
                    {
                        _swApp.QuitDoc(doc.GetTitle());
                    }
                    catch (Exception closeEx)
                    {
                        Console.WriteLine("close failed: " + closeEx.Message);
                    }
                }
            }
        }

        private static int RunOffsetRollback(string template)
        {
            Console.WriteLine("=== SCENARIO offset-rollback ===");
            ModelDoc2 doc = null;
            try
            {
                doc = _swApp.NewDocument(template, 0, 0, 0) as ModelDoc2;
                if (doc == null)
                {
                    Console.WriteLine("FAIL offset-rollback: NewDocument returned null");
                    return 1;
                }

                var modeler = new SwModeler(_swApp);
                int before = CountFeatures(doc);
                modeler.ExecuteModeling(OffsetExtrude(), "offset rollback smoke");
                CaptureScreen("RunOffsetRollback");
                if (!modeler.HasRollbackRun())
                {
                    Console.WriteLine("FAIL offset-rollback: no rollback record");
                    return 1;
                }

                int undone;
                string message;
                if (!modeler.TryRollbackLastRun(out undone, out message))
                {
                    Console.WriteLine("FAIL offset-rollback: " + message);
                    return 1;
                }

                int after = CountFeatures(doc);
                if (after != before)
                {
                    Console.WriteLine(
                        "FAIL offset-rollback: before=" + before + " after=" + after);
                    return 1;
                }
                Console.WriteLine("  rollback: " + message);
                Console.WriteLine("PASS offset-rollback");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL offset-rollback: " + ex.Message);
                return 1;
            }
            finally
            {
                if (doc != null)
                {
                    try
                    {
                        _swApp.QuitDoc(doc.GetTitle());
                    }
                    catch (Exception closeEx)
                    {
                        Console.WriteLine("close failed: " + closeEx.Message);
                    }
                }
            }
        }

        private static int RunRuntimeVerification(string template)
        {
            Console.WriteLine("=== SCENARIO runtime-verify ===");
            ModelDoc2 doc = null;
            try
            {
                doc = _swApp.NewDocument(template, 0, 0, 0) as ModelDoc2;
                if (doc == null)
                {
                    Console.WriteLine("FAIL runtime-verify: NewDocument returned null");
                    return 1;
                }

                var modeler = new SwModeler(_swApp);
                modeler.ExecuteModeling(Plate(), "runtime verification smoke");
                CaptureScreen("RunRuntimeVerification");
                RunResult result = modeler.CaptureRunResult();
                if (result == null)
                {
                    Console.WriteLine("FAIL runtime-verify: no result");
                    return 1;
                }

                Console.WriteLine(
                    "  result: " + result.Summary
                    + " | volume=" + result.volume_mm3.ToString("0")
                    + "mm3 | created=" + result.created_features
                    + " | warnings=" + string.Join(";", result.warnings ?? new List<string>()));
                if (result.document_type != "part"
                    || result.body_count != 1
                    || !result.has_solid_body
                    || result.bbox_mm == null
                    || Math.Abs((result.bbox_mm[3] - result.bbox_mm[0]) - 200.0) > 0.6
                    || Math.Abs((result.bbox_mm[4] - result.bbox_mm[1]) - 100.0) > 0.6
                    || Math.Abs((result.bbox_mm[5] - result.bbox_mm[2]) - 20.0) > 0.6
                    || result.volume_mm3 < 380000
                    || result.volume_mm3 > 405000
                    || string.IsNullOrEmpty(result.snapshot_path)
                    || !System.IO.File.Exists(result.snapshot_path)
                    || (result.warnings != null && result.warnings.Count > 0))
                {
                    Console.WriteLine("FAIL runtime-verify: unexpected result");
                    return 1;
                }

                Console.WriteLine("PASS runtime-verify");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL runtime-verify: " + ex.Message);
                return 1;
            }
            finally
            {
                if (doc != null)
                {
                    try
                    {
                        _swApp.QuitDoc(doc.GetTitle());
                    }
                    catch (Exception closeEx)
                    {
                        Console.WriteLine("close failed: " + closeEx.Message);
                    }
                }
            }
        }

        private static int RunRollback(string template)
        {
            Console.WriteLine("=== SCENARIO rollback ===");
            ModelDoc2 doc = null;
            try
            {
                doc = _swApp.NewDocument(template, 0, 0, 0) as ModelDoc2;
                if (doc == null)
                {
                    PrintErrors("rollback");
                    Console.WriteLine("FAIL rollback: NewDocument returned null");
                    return 1;
                }

                var modeler = new SwModeler(_swApp);
                int before = CountFeatures(doc);
                modeler.ExecuteModeling(Plate(), "rollback smoke");
                CaptureScreen("RunRollback");
                int afterRun = CountFeatures(doc);

                if (!modeler.HasRollbackRun())
                {
                    Console.WriteLine("FAIL rollback: no rollback record");
                    return 1;
                }

                DocumentContext context = modeler.CaptureDocumentContext();
                bool contextOk = context != null
                    && context.document_type == "part"
                    && context.body_count >= 1
                    && context.feature_count > 0
                    && context.bbox_mm != null
                    && context.bbox_mm.Length >= 6
                    && Math.Abs((context.bbox_mm[3] - context.bbox_mm[0]) - 200.0) < 0.6
                    && Math.Abs((context.bbox_mm[4] - context.bbox_mm[1]) - 100.0) < 0.6
                    && Math.Abs((context.bbox_mm[5] - context.bbox_mm[2]) - 20.0) < 0.6;
                if (!contextOk)
                {
                    Console.WriteLine(
                        "FAIL rollback: unexpected context "
                        + (context == null
                            ? "<null>"
                            : context.document_type + "/" + context.body_count + "/" + context.feature_count
                              + "/bbox=" + (context.bbox_mm == null
                                  ? "<null>"
                                  : string.Join(",", context.bbox_mm.Select(v => v.ToString("0.###"))))));
                    return 1;
                }

                int undone;
                string message;
                if (!modeler.TryRollbackLastRun(out undone, out message))
                {
                    Console.WriteLine("FAIL rollback: " + message);
                    return 1;
                }

                int afterUndo = CountFeatures(doc);
                if (afterUndo != before || undone <= 0)
                {
                    Console.WriteLine(
                        "FAIL rollback: before=" + before
                        + " afterRun=" + afterRun
                        + " afterUndo=" + afterUndo
                        + " undone=" + undone);
                    return 1;
                }

                Console.WriteLine(
                    "  context: " + context.feature_count + " features, "
                    + context.body_count + " bodies, units=" + context.units);
                Console.WriteLine("  rollback: removed " + undone + " features");
                Console.WriteLine("PASS rollback");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL rollback: " + ex.Message);
                return 1;
            }
            finally
            {
                if (doc != null)
                {
                    try
                    {
                        _swApp.QuitDoc(doc.GetTitle());
                    }
                    catch (Exception closeEx)
                    {
                        Console.WriteLine("close failed: " + closeEx.Message);
                    }
                }
            }
        }

        private static int CountFeatures(ModelDoc2 doc)
        {
            int count = 0;
            Feature feature = doc.FirstFeature() as Feature;
            while (feature != null)
            {
                count++;
                feature = feature.GetNextFeature() as Feature;
            }
            return count;
        }

        private static int RunBoxScenario(
            string template,
            string name,
            ModelData data,
            string prompt,
            Func<double[], bool> checkBox)
        {
            Console.WriteLine("=== SCENARIO " + name + " ===");
            ModelDoc2 doc = null;
            try
            {
                doc = _swApp.NewDocument(template, 0, 0, 0) as ModelDoc2;
                if (doc == null)
                {
                    PrintErrors(name);
                    Console.WriteLine("FAIL " + name + ": NewDocument returned null");
                    return 1;
                }

                var modeler = new SwModeler(_swApp);
                modeler.ExecuteModeling(data, prompt);
                Inspect(doc);

                PartDoc part = doc as PartDoc;
                double[] box = part == null ? null : part.GetPartBox(true) as double[];
                if (box == null || box.Length < 6)
                {
                    Console.WriteLine("FAIL " + name + ": no bounding box");
                    return 1;
                }

                var mm = new double[6];
                for (int i = 0; i < 6; i++)
                {
                    mm[i] = box[i] * 1000.0;
                }
                Console.WriteLine(
                    "  bbox mm: [" + string.Join(", ", mm.Select(v => v.ToString("0.###"))) + "]");
                if (!checkBox(mm))
                {
                    Console.WriteLine("FAIL " + name + ": bounding box check failed");
                    return 1;
                }

                CaptureScreen(name);
                Console.WriteLine("PASS " + name);
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL " + name + ": " + ex.Message);
                return 1;
            }
            finally
            {
                if (doc != null)
                {
                    try
                    {
                        _swApp.QuitDoc(doc.GetTitle());
                    }
                    catch (Exception closeEx)
                    {
                        Console.WriteLine("close failed: " + closeEx.Message);
                    }
                }
            }
        }

        private static void Inspect(ModelDoc2 doc)
        {
            Feature feature = doc.FirstFeature() as Feature;
            int featureCount = 0;
            while (feature != null)
            {
                featureCount++;
                string type = feature.GetTypeName2();
                Console.WriteLine("  feature: " + feature.Name + " [" + type + "]");

                if (type == "ProfileFeature" || type == "3DProfileFeature")
                {
                    Sketch sketch = feature.GetSpecificFeature2() as Sketch;
                    int status = sketch == null ? -1 : sketch.GetConstrainedStatus();
                    var dims = new List<string>();
                    DisplayDimension dd = feature.GetFirstDisplayDimension();
                    while (dd != null)
                    {
                        Dimension dimension = dd.GetDimension() as Dimension;
                        if (dimension != null)
                        {
                            double value = 0;
                            try
                            {
                                value = dimension.SystemValue;
                            }
                            catch
                            {
                            }
                            dims.Add(dimension.FullName + "=" + (value * 1000.0).ToString("0.###") + "mm");
                        }
                        dd = feature.GetNextDisplayDimension(dd);
                    }
                    Console.WriteLine(
                        "    sketch: dims=" + dims.Count +
                        " constrained=" + ConstrainedStatusName(status) +
                        " [" + string.Join("; ", dims) + "]");
                    PrintRelations(sketch);
                }

                feature = feature.GetNextFeature() as Feature;
            }
            Console.WriteLine("  feature count: " + featureCount);
        }

        private static void PrintRelations(Sketch sketch)
        {
            if (sketch == null)
            {
                return;
            }

            object[] segments = sketch.GetSketchSegments() as object[];
            if (segments == null)
            {
                return;
            }

            var counts = new Dictionary<string, int>();
            foreach (object item in segments)
            {
                SketchSegment segment = item as SketchSegment;
                if (segment == null)
                {
                    continue;
                }
                int relationCount = segment.GetRelationsCount();
                if (relationCount <= 0)
                {
                    continue;
                }
                object[] relations = segment.GetRelations() as object[];
                if (relations == null)
                {
                    continue;
                }
                foreach (object relationItem in relations)
                {
                    SketchRelation relation = relationItem as SketchRelation;
                    if (relation == null)
                    {
                        continue;
                    }
                    string name = ConstraintName(relation.GetRelationType());
                    int value;
                    counts.TryGetValue(name, out value);
                    counts[name] = value + 1;
                }
            }

            if (counts.Count > 0)
            {
                var parts = new List<string>();
                foreach (KeyValuePair<string, int> pair in counts)
                {
                    parts.Add(pair.Key + "=" + pair.Value);
                }
                Console.WriteLine("    relations: " + string.Join(", ", parts));
            }
        }

        private static string ConstraintName(int type)
        {
            switch (type)
            {
                case 1: return "DISTANCE";
                case 4: return "HORIZONTAL";
                case 5: return "VERTICAL";
                case 6: return "TANGENT";
                case 9: return "COINCIDENT";
                case 14: return "SAMELENGTH";
                case 15: return "DIAMETER";
                case 17: return "FIXED";
                default: return "TYPE" + type;
            }
        }

        private static string ConstrainedStatusName(int status)
        {
            switch (status)
            {
                case 1: return "unknown(1)";
                case 2: return "under(2)";
                case 3: return "fully(3)";
                case 4: return "over(4)";
                case 5: return "no-solution(5)";
                case 6: return "invalid(6)";
                case 7: return "autosolve-off(7)";
                default: return status.ToString();
            }
        }

        private static int RunParametricEdit(string template)
        {
            Console.WriteLine("=== SCENARIO parametric-edit ===");
            ModelDoc2 doc = null;
            try
            {
                doc = _swApp.NewDocument(template, 0, 0, 0) as ModelDoc2;
                if (doc == null)
                {
                    Console.WriteLine("FAIL parametric-edit: NewDocument returned null");
                    return 1;
                }

                new SwModeler(_swApp).ExecuteModeling(Cylinder(), "验证尺寸驱动");
                CaptureScreen("RunParametricEdit");

                Feature sketchFeature = null;
                Feature feature = doc.FirstFeature() as Feature;
                while (feature != null)
                {
                    if (feature.GetTypeName2() == "ProfileFeature")
                    {
                        sketchFeature = feature;
                        break;
                    }
                    feature = feature.GetNextFeature() as Feature;
                }

                DisplayDimension dd = sketchFeature == null ? null : sketchFeature.GetFirstDisplayDimension();
                Dimension dimension = dd == null ? null : dd.GetDimension() as Dimension;
                if (dimension == null)
                {
                    Console.WriteLine("FAIL parametric-edit: no sketch dimension found");
                    return 1;
                }

                double before = dimension.SystemValue * 1000.0;
                int setResult = dimension.SetSystemValue3(0.060, 1, null);
                doc.EditRebuild3();
                double after = dimension.SystemValue * 1000.0;
                double extent = BodyExtentX(doc) * 1000.0;

                Console.WriteLine(
                    "  dim=" + dimension.FullName +
                    " before=" + before.ToString("0.###") + "mm" +
                    " setResult=" + setResult +
                    " after=" + after.ToString("0.###") + "mm" +
                    " bodyX=" + extent.ToString("0.###") + "mm");

                bool ok = Math.Abs(after - 60.0) < 0.001 && Math.Abs(extent - 60.0) < 0.5;
                Console.WriteLine(ok ? "PASS parametric-edit" : "FAIL parametric-edit: geometry did not follow the dimension");
                return ok ? 0 : 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL parametric-edit: " + ex.Message);
                return 1;
            }
            finally
            {
                if (doc != null)
                {
                    try
                    {
                        _swApp.QuitDoc(doc.GetTitle());
                    }
                    catch (Exception closeEx)
                    {
                        Console.WriteLine("close failed: " + closeEx.Message);
                    }
                }
            }
        }

        private static double BodyExtentX(ModelDoc2 doc)
        {
            PartDoc part = doc as PartDoc;
            if (part == null)
            {
                return 0;
            }
            object[] bodies = part.GetBodies2((int)swBodyType_e.swSolidBody, false) as object[];
            if (bodies == null || bodies.Length == 0)
            {
                return 0;
            }
            Body2 body = bodies[0] as Body2;
            double[] box = body.GetBodyBox() as double[];
            if (box == null || box.Length < 6)
            {
                return 0;
            }
            return box[3] - box[0];
        }

        private static ModelData Cylinder()
        {
            return Feature("extrude", P(
                "plane", "前视基准面",
                "shape", "circle",
                "diameter", 50.0,
                "depth", 100.0));
        }

        private static ModelData Plate()
        {
            return new ModelData
            {
                model_name = "Plate",
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", name = "Base", @params = P(
                        "plane", "前视基准面", "shape", "rectangle",
                        "length", 200.0, "width", 100.0, "depth", 20.0) },
                    Hole(90, 40), Hole(90, -40), Hole(-90, 40), Hole(-90, -40)
                }
            };
        }

        private static FeatureItem Hole(double x, double y)
        {
            return new FeatureItem
            {
                feature_type = "cut",
                @params = P(
                    "plane", "前视基准面", "shape", "circle",
                    "diameter", 10.0, "through_all", true,
                    "center_x", x, "center_y", y)
            };
        }

        private static ModelData MidPlane()
        {
            return Feature("extrude", P(
                "plane", "前视基准面",
                "shape", "rectangle",
                "length", 40.0,
                "width", 40.0,
                "depth", 20.0,
                "end_condition", "mid_plane"));
        }

        private static ModelData TwoSided()
        {
            return Feature("extrude", P(
                "plane", "前视基准面",
                "shape", "rectangle",
                "length", 40.0,
                "width", 40.0,
                "depth", 10.0,
                "depth2", 30.0));
        }

        private static ModelData CutMidPlane()
        {
            return new ModelData
            {
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P(
                        "plane", "前视基准面", "shape", "rectangle",
                        "length", 100.0, "width", 60.0, "depth", 20.0) },
                    new FeatureItem { feature_type = "cut", @params = P(
                        "plane", "前视基准面", "shape", "circle",
                        "diameter", 10.0, "depth", 40.0,
                        "end_condition", "mid_plane",
                        "center_x", 0.0, "center_y", 0.0) }
                }
            };
        }

        private static ModelData CutThroughNext()
        {
            return new ModelData
            {
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P(
                        "plane", "前视基准面", "shape", "rectangle",
                        "length", 100.0, "width", 60.0, "depth", 20.0) },
                    new FeatureItem { feature_type = "cut", @params = P(
                        "plane", "前视基准面", "shape", "circle",
                        "diameter", 10.0,
                        "end_condition", "through_next",
                        "center_x", 0.0, "center_y", 0.0) }
                }
            };
        }

        private static ModelData CutTwoSided()
        {
            return new ModelData
            {
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P(
                        "plane", "前视基准面", "shape", "rectangle",
                        "length", 100.0, "width", 60.0, "depth", 20.0) },
                    new FeatureItem { feature_type = "cut", @params = P(
                        "plane", "前视基准面", "shape", "circle",
                        "diameter", 10.0, "depth", 5.0, "depth2", 30.0,
                        "center_x", 0.0, "center_y", 0.0) }
                }
            };
        }

        private static ModelData FreeformSketch()
        {
            var segments = new object[]
            {
                new Dictionary<string, object>
                {
                    { "type", "polyline" },
                    {
                        "points",
                        new object[]
                        {
                            new double[] { -20.0, -20.0 },
                            new double[] { 20.0, -20.0 },
                            new double[] { 20.0, 20.0 },
                            new double[] { -20.0, 20.0 }
                        }
                    }
                }
            };

            return new ModelData
            {
                features = new List<FeatureItem>
                {
                    new FeatureItem
                    {
                        feature_type = "sketch",
                        name = "Profile",
                        @params = P(
                            "plane", "前视基准面",
                            "closed", true,
                            "segments", segments)
                    },
                    new FeatureItem
                    {
                        feature_type = "extrude",
                        name = "Body",
                        @params = P("seed", "Profile", "depth", 20.0)
                    }
                }
            };
        }

        private static ModelData BaseFlange()
        {
            return new ModelData
            {
                feature_type = "base_flange",
                name = "SheetBase",
                @params = P(
                    "plane", "前视基准面",
                    "shape", "rectangle",
                    "length", 100.0,
                    "width", 60.0,
                    "thickness", 2.0,
                    "radius", 1.0)
            };
        }

        private static ModelData ConfigurationsModel()
        {
            return new ModelData
            {
                features = new List<FeatureItem>
                {
                    new FeatureItem
                    {
                        feature_type = "extrude",
                        name = "Base",
                        @params = P(
                            "plane", "前视基准面",
                            "shape", "rectangle",
                            "length", 100.0,
                            "width", 60.0,
                            "depth", 20.0)
                    },
                    new FeatureItem
                    {
                        feature_type = "cut",
                        name = "Hole",
                        @params = P(
                            "plane", "前视基准面",
                            "shape", "circle",
                            "diameter", 8.0,
                            "through_all", true,
                            "center_x", 0.0,
                            "center_y", 0.0)
                    }
                },
                configurations = new List<ConfigurationSpec>
                {
                    new ConfigurationSpec
                    {
                        name = "L80",
                        overrides = new Dictionary<string, double>
                        {
                            { "Base.length", 80.0 }
                        }
                    },
                    new ConfigurationSpec
                    {
                        name = "W40",
                        overrides = new Dictionary<string, double>
                        {
                            { "Base.width", 40.0 }
                        }
                    },
                    new ConfigurationSpec
                    {
                        name = "H12",
                        overrides = new Dictionary<string, double>
                        {
                            { "Hole.diameter", 12.0 }
                        }
                    }
                }
            };
        }

        private static double BodyExtentY(ModelDoc2 doc)
        {
            PartDoc part = doc as PartDoc;
            if (part == null) return 0;
            object[] bodies = part.GetBodies2((int)swBodyType_e.swSolidBody, false) as object[];
            if (bodies == null || bodies.Length == 0) return 0;
            Body2 body = bodies[0] as Body2;
            double[] box = body.GetBodyBox() as double[];
            if (box == null || box.Length < 6) return 0;
            return box[4] - box[1];
        }

        private static int RunConfigurations(string template)
        {
            Console.WriteLine("=== SCENARIO configurations ===");
            ModelDoc2 doc = null;
            try
            {
                doc = _swApp.NewDocument(template, 0, 0, 0) as ModelDoc2;
                if (doc == null)
                {
                    Console.WriteLine("FAIL configurations: NewDocument returned null");
                    return 1;
                }

                string[] namesBefore = doc.GetConfigurationNames() as string[];
                string baseConfig = namesBefore == null || namesBefore.Length == 0
                    ? null
                    : namesBefore[0];

                var modeler = new SwModeler(_swApp);
                modeler.ExecuteModeling(ConfigurationsModel(), "configurations smoke");
                CaptureScreen("RunConfigurations");

                string[] created = doc.GetConfigurationNames() as string[];
                if (created == null
                    || !created.Contains("L80")
                    || !created.Contains("W40")
                    || !created.Contains("H12"))
                {
                    Console.WriteLine(
                        "FAIL configurations: names=" + string.Join(",", created ?? new string[0]));
                    return 1;
                }

                doc.ShowConfiguration2("L80");
                double length80 = BodyExtentX(doc) * 1000.0;
                doc.ShowConfiguration2("W40");
                double width40 = BodyExtentY(doc) * 1000.0;
                doc.ShowConfiguration2("H12");
                double hole12 = LastSketchDimensionMm(doc) ?? 0;
                if (!string.IsNullOrEmpty(baseConfig))
                {
                    doc.ShowConfiguration2(baseConfig);
                }
                double baseLength = BodyExtentX(doc) * 1000.0;
                double baseWidth = BodyExtentY(doc) * 1000.0;
                double baseHole = LastSketchDimensionMm(doc) ?? 0;
                Console.WriteLine(
                    "  L80 length=" + length80.ToString("0.###")
                    + "mm, W40 width=" + width40.ToString("0.###")
                    + "mm, H12 hole=" + hole12.ToString("0.###")
                    + "mm, base=" + baseLength.ToString("0.###")
                    + "x" + baseWidth.ToString("0.###")
                    + " hole=" + baseHole.ToString("0.###") + "mm");
                if (Math.Abs(length80 - 80.0) > 0.6
                    || Math.Abs(width40 - 40.0) > 0.6
                    || Math.Abs(hole12 - 12.0) > 0.01
                    || Math.Abs(baseLength - 100.0) > 0.6
                    || Math.Abs(baseWidth - 60.0) > 0.6
                    || Math.Abs(baseHole - 8.0) > 0.01)
                {
                    Console.WriteLine("FAIL configurations: dimension check failed");
                    return 1;
                }

                int undone;
                string message;
                if (!modeler.TryRollbackLastRun(out undone, out message))
                {
                    Console.WriteLine("FAIL configurations: rollback failed: " + message);
                    return 1;
                }
                string[] afterRollback = doc.GetConfigurationNames() as string[];
                if (afterRollback != null
                    && (afterRollback.Contains("L80")
                        || afterRollback.Contains("W40")
                        || afterRollback.Contains("H12")))
                {
                    Console.WriteLine(
                        "FAIL configurations: rollback left configs "
                        + string.Join(",", afterRollback));
                    return 1;
                }

                Console.WriteLine("  rollback: " + message);
                Console.WriteLine("PASS configurations");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL configurations: " + ex.Message);
                return 1;
            }
            finally
            {
                if (doc != null)
                {
                    try
                    {
                        _swApp.QuitDoc(doc.GetTitle());
                    }
                    catch (Exception closeEx)
                    {
                        Console.WriteLine("close failed: " + closeEx.Message);
                    }
                }
            }
        }

        private static ModelData StandardHole(string thread, string style, string fit)
        {
            return new ModelData
            {
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P(
                        "plane", "前视基准面", "shape", "rectangle",
                        "length", 100.0, "width", 60.0, "depth", 20.0) },
                    new FeatureItem { feature_type = "cut", @params = P(
                        "plane", "前视基准面", "shape", "circle",
                        "thread", thread, "hole_style", style, "fit", fit,
                        "through_all", true,
                        "center_x", 0.0, "center_y", 0.0) }
                }
            };
        }

        private static double? LastSketchDimensionMm(ModelDoc2 doc)
        {
            Feature last = null;
            Feature feature = doc.FirstFeature() as Feature;
            while (feature != null)
            {
                if (feature.GetTypeName2() == "ProfileFeature")
                {
                    last = feature;
                }
                feature = feature.GetNextFeature() as Feature;
            }
            DisplayDimension display = last == null ? null : last.GetFirstDisplayDimension();
            Dimension dimension = display == null ? null : display.GetDimension() as Dimension;
            return dimension == null ? (double?)null : dimension.SystemValue * 1000.0;
        }

        private static int RunStandardHole(
            string template, string name, ModelData data, double expectedDiameterMm)
        {
            Console.WriteLine("=== SCENARIO " + name + " ===");
            ModelDoc2 doc = null;
            try
            {
                doc = _swApp.NewDocument(template, 0, 0, 0) as ModelDoc2;
                if (doc == null)
                {
                    Console.WriteLine("FAIL " + name + ": NewDocument returned null");
                    return 1;
                }

                var modeler = new SwModeler(_swApp);
                modeler.ExecuteModeling(data, "standard hole smoke");
                CaptureScreen("RunStandardHole");
                double? diameter = LastSketchDimensionMm(doc);
                Console.WriteLine(
                    "  hole diameter: "
                    + (diameter.HasValue ? diameter.Value.ToString("0.###") : "<missing>")
                    + "mm, expected " + expectedDiameterMm.ToString("0.###") + "mm");
                if (!diameter.HasValue
                    || Math.Abs(diameter.Value - expectedDiameterMm) > 0.01)
                {
                    Console.WriteLine("FAIL " + name + ": diameter mismatch");
                    return 1;
                }

                Console.WriteLine("PASS " + name);
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL " + name + ": " + ex.Message);
                return 1;
            }
            finally
            {
                if (doc != null)
                {
                    try
                    {
                        _swApp.QuitDoc(doc.GetTitle());
                    }
                    catch (Exception closeEx)
                    {
                        Console.WriteLine("close failed: " + closeEx.Message);
                    }
                }
            }
        }

        private static ModelData OffsetExtrude()
        {
            return Feature("extrude", P(
                "plane", "前视基准面",
                "shape", "rectangle",
                "length", 40.0,
                "width", 40.0,
                "depth", 20.0,
                "plane_offset", 20.0));
        }

        private static ModelData OffsetCut()
        {
            return new ModelData
            {
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P(
                        "plane", "前视基准面", "shape", "rectangle",
                        "length", 100.0, "width", 60.0, "depth", 20.0) },
                    new FeatureItem { feature_type = "cut", @params = P(
                        "plane", "前视基准面", "shape", "circle",
                        "diameter", 10.0, "through_all", true,
                        "plane_offset", 10.0,
                        "center_x", 0.0, "center_y", 0.0) }
                }
            };
        }

        private static ModelData FilletAxisZ()
        {
            return new ModelData
            {
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P(
                        "plane", "前视基准面", "shape", "rectangle",
                        "length", 100.0, "width", 60.0, "depth", 20.0) },
                    new FeatureItem { feature_type = "fillet", @params = P(
                        "radius", 3.0, "edges", "axis_z") }
                }
            };
        }

        private static ModelData ChamferCircular()
        {
            return new ModelData
            {
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P(
                        "plane", "前视基准面", "shape", "circle",
                        "diameter", 50.0, "depth", 60.0) },
                    new FeatureItem { feature_type = "chamfer", @params = P(
                        "distance", 2.0, "edges", "circular") }
                }
            };
        }

        private static ModelData SlotCut()
        {
            return new ModelData
            {
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P(
                        "plane", "前视基准面", "shape", "rectangle",
                        "length", 120.0, "width", 60.0, "depth", 10.0) },
                    new FeatureItem { feature_type = "cut", @params = P(
                        "plane", "前视基准面", "shape", "slot",
                        "length", 60.0, "width", 16.0, "through_all", true,
                        "center_x", 0.0, "center_y", 0.0) }
                }
            };
        }

        private static ModelData Polygon()
        {
            return Feature("extrude", P(
                "plane", "前视基准面",
                "shape", "polygon",
                "diameter", 60.0,
                "sides", 6.0,
                "depth", 20.0));
        }

        private static ModelData Revolve()
        {
            return Feature("revolve", P(
                "plane", "前视基准面",
                "shape", "rectangle",
                "length", 50.0,
                "width", 100.0,
                "center_x", 25.0,
                "center_y", 0.0,
                "axis", "y",
                "angle", 360.0));
        }

        private static ModelData Ellipse()
        {
            return Feature("extrude", P(
                "plane", "前视基准面",
                "shape", "ellipse",
                "major_axis", 80.0,
                "minor_axis", 40.0,
                "depth", 20.0));
        }

        private static ModelData SweepLine()
        {
            return Feature("sweep", P(
                "diameter", 10.0,
                "path_plane", "右视基准面",
                "path_shape", "line",
                "path_length", 40.0));
        }

        private static ModelData BlindCut()
        {
            return new ModelData
            {
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P(
                        "plane", "前视基准面", "shape", "rectangle",
                        "length", 100.0, "width", 60.0, "depth", 20.0) },
                    new FeatureItem { feature_type = "cut", @params = P(
                        "plane", "前视基准面", "shape", "circle",
                        "diameter", 10.0, "depth", 8.0,
                        "center_x", 0.0, "center_y", 0.0) }
                }
            };
        }

        private static string ResolveTemplate(string pattern)
        {
            string programData = System.Environment.GetFolderPath(
                System.Environment.SpecialFolder.CommonApplicationData);
            string templates = System.IO.Path.Combine(
                programData, "SolidWorks", "SOLIDWORKS 2025", "templates");
            if (!System.IO.Directory.Exists(templates))
            {
                return null;
            }

            string[] files = System.IO.Directory.GetFiles(templates, pattern);
            if (files.Length == 0)
            {
                return null;
            }
            Array.Sort(files);
            foreach (string file in files)
            {
                if (System.IO.Path.GetFileName(file).StartsWith("gb_", StringComparison.OrdinalIgnoreCase))
                {
                    return file;
                }
            }
            return files[0];
        }

        private static int RunDrawingNote(string drawingTemplate)
        {
            Console.WriteLine("=== SCENARIO drawing-note ===");
            ModelDoc2 doc = null;
            try
            {
                doc = _swApp.NewDocument(drawingTemplate, 0, 0, 0) as ModelDoc2;
                if (doc == null)
                {
                    Console.WriteLine("FAIL drawing-note: NewDocument returned null");
                    return 1;
                }

                int baseline = SheetAnnotationCount(doc);
                new SwModeler(_swApp).ExecuteModeling(
                    Feature("note", P("text", "Vulcan annotation", "x", 20.0, "y", 20.0, "height", 5.0)),
                    "工程图注释");
                CaptureScreen("drawing-note");

                int after = SheetAnnotationCount(doc);
                Console.WriteLine("  sheet annotations: " + baseline + " -> " + after);
                bool ok = after > baseline;
                Console.WriteLine(ok ? "PASS drawing-note" : "FAIL drawing-note: no annotation created");
                return ok ? 0 : 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL drawing-note: " + ex.Message);
                return 1;
            }
            finally
            {
                if (doc != null)
                {
                    try { _swApp.QuitDoc(doc.GetTitle()); } catch { }
                }
            }
        }

        private static int RunAssemblyInsert(string partTemplate, string assemblyTemplate)
        {
            Console.WriteLine("=== SCENARIO assembly-insert ===");
            string tempPart = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(), "vulcan_verify_component.SLDPRT");
            ModelDoc2 part = null;
            ModelDoc2 assemblyDoc = null;
            try
            {
                part = _swApp.NewDocument(partTemplate, 0, 0, 0) as ModelDoc2;
                if (part == null)
                {
                    Console.WriteLine("FAIL assembly-insert: part document failed");
                    return 1;
                }

                new SwModeler(_swApp).ExecuteModeling(
                    Feature("extrude", P(
                        "plane", "前视基准面", "shape", "circle",
                        "diameter", 30.0, "depth", 10.0)),
                    "");

                int saveErrors = 0;
                int saveWarnings = 0;
                if (!part.SaveAs4(tempPart, 0, 1, ref saveErrors, ref saveWarnings))
                {
                    Console.WriteLine("FAIL assembly-insert: SaveAs4 failed (" + saveErrors + ")");
                    return 1;
                }
                _swApp.QuitDoc(part.GetTitle());
                part = null;

                assemblyDoc = _swApp.NewDocument(assemblyTemplate, 0, 0, 0) as ModelDoc2;
                if (assemblyDoc == null)
                {
                    Console.WriteLine("FAIL assembly-insert: assembly document failed");
                    return 1;
                }

                new SwModeler(_swApp).ExecuteModeling(
                    Feature("insert_component", P("path", tempPart, "fixed", true)),
                    "插入零部件");

                var assembly = assemblyDoc as AssemblyDoc;
                int components = assembly == null ? -1 : assembly.GetComponentCount(false);
                Console.WriteLine("  components: " + components);
                CaptureScreen("assembly-insert");
                bool ok = components >= 1;
                Console.WriteLine(ok ? "PASS assembly-insert" : "FAIL assembly-insert: no component");
                return ok ? 0 : 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL assembly-insert: " + ex.Message);
                return 1;
            }
            finally
            {
                if (part != null)
                {
                    try { _swApp.QuitDoc(part.GetTitle()); } catch { }
                }
                if (assemblyDoc != null)
                {
                    try { _swApp.QuitDoc(assemblyDoc.GetTitle()); } catch { }
                }
                try { System.IO.File.Delete(tempPart); } catch { }
            }
        }

        private static int RunDrawingView(string partTemplate, string drawingTemplate)
        {
            Console.WriteLine("=== SCENARIO drawing-view ===");
            string partPath = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(), "vulcan_verify_view_part.sldprt");
            ModelDoc2 part = null;
            ModelDoc2 drawingDoc = null;
            try
            {
                try { System.IO.File.Delete(partPath); } catch { }

                part = _swApp.NewDocument(partTemplate, 0, 0, 0) as ModelDoc2;
                if (part == null)
                {
                    Console.WriteLine("FAIL drawing-view: part NewDocument returned null");
                    return 1;
                }
                new SwModeler(_swApp).ExecuteModeling(Cylinder(), "drawing view source");

                int errors = 0;
                int warnings = 0;
                bool saved = part.SaveAs4(
                    partPath,
                    (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
                    (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
                    ref errors,
                    ref warnings);
                if (!saved || !System.IO.File.Exists(partPath))
                {
                    Console.WriteLine(
                        "FAIL drawing-view: SaveAs4 failed, errors=" + errors
                        + " warnings=" + warnings);
                    return 1;
                }
                _swApp.QuitDoc(part.GetTitle());
                part = null;

                drawingDoc = _swApp.NewDocument(drawingTemplate, 0, 0, 0) as ModelDoc2;
                DrawingDoc drawing = drawingDoc as DrawingDoc;
                if (drawing == null)
                {
                    Console.WriteLine("FAIL drawing-view: NewDocument returned null");
                    return 1;
                }

                int before = DrawingViewCount(drawing);
                new SwModeler(_swApp).ExecuteModeling(
                    Feature("drawing_view", P(
                        "model_path", partPath,
                        "view", "front",
                        "x", 100.0,
                        "y", 100.0,
                        "scale", 1.0)),
                    "工程图视图");
                CaptureScreen("drawing-view");

                var views = DrawingViews(drawing);
                View modelView = null;
                foreach (View candidate in views)
                {
                    string referenced = null;
                    try { referenced = candidate.GetReferencedModelName(); } catch { }
                    if (!string.IsNullOrEmpty(referenced))
                    {
                        modelView = candidate;
                    }
                }
                int after = views.Count;
                Console.WriteLine(
                    "  drawing views: " + before + " -> " + after
                    + ", model view=" + (modelView == null ? "<none>" : modelView.GetName2())
                    + ", scale=" + (modelView == null ? "?" : modelView.ScaleDecimal.ToString("0.###"))
                    + ", ref=" + (modelView == null ? "?" : modelView.GetReferencedModelName()));
                if (after <= before || modelView == null)
                {
                    Console.WriteLine("FAIL drawing-view: view was not created");
                    return 1;
                }

                Console.WriteLine("PASS drawing-view");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL drawing-view: " + ex.Message);
                return 1;
            }
            finally
            {
                if (drawingDoc != null)
                {
                    try { _swApp.QuitDoc(drawingDoc.GetTitle()); } catch { }
                }
                if (part != null)
                {
                    try { _swApp.QuitDoc(part.GetTitle()); } catch { }
                }
                try
                {
                    ModelDoc2 reopened = _swApp.GetOpenDocumentByName(partPath) as ModelDoc2;
                    if (reopened != null)
                    {
                        _swApp.QuitDoc(reopened.GetTitle());
                    }
                }
                catch { }
                try { System.IO.File.Delete(partPath); } catch { }
            }
        }

        private static List<View> DrawingViews(DrawingDoc drawing)
        {
            var result = new List<View>();
            object[] views = drawing.GetViews() as object[];
            if (views == null)
            {
                return result;
            }
            foreach (object item in views)
            {
                object[] group = item as object[];
                if (group != null)
                {
                    foreach (object entry in group)
                    {
                        if (entry is View)
                        {
                            result.Add((View)entry);
                        }
                    }
                }
                else if (item is View)
                {
                    result.Add((View)item);
                }
            }
            return result;
        }

        private static int DrawingViewCount(DrawingDoc drawing)
        {
            return DrawingViews(drawing).Count;
        }

        private static int SheetAnnotationCount(ModelDoc2 doc)
        {
            var drawing = doc as DrawingDoc;
            if (drawing == null)
            {
                return 0;
            }
            object[] views = drawing.GetViews() as object[];
            if (views == null || views.Length == 0)
            {
                return 0;
            }
            object[] group = views[0] as object[];
            object entry = group != null && group.Length > 0 ? group[0] : views[0];
            View view = entry as View;
            return view == null ? 0 : view.GetAnnotationCount();
        }

        private static ModelData Counterbore()
        {
            return new ModelData
            {
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P(
                        "plane", "前视基准面", "shape", "rectangle",
                        "length", 100.0, "width", 60.0, "depth", 20.0) },
                    new FeatureItem { feature_type = "counterbore", @params = P(
                        "plane", "前视基准面",
                        "hole_diameter", 6.0,
                        "counterbore_diameter", 11.0,
                        "counterbore_depth", 6.0,
                        "through_all", true) }
                }
            };
        }

        private static ModelData Countersink()
        {
            return new ModelData
            {
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P(
                        "plane", "前视基准面", "shape", "rectangle",
                        "length", 100.0, "width", 60.0, "depth", 20.0) },
                    new FeatureItem { feature_type = "countersink", @params = P(
                        "plane", "前视基准面",
                        "hole_diameter", 6.0,
                        "countersink_diameter", 12.0,
                        "countersink_angle", 90.0,
                        "through_all", true) }
                }
            };
        }

        private static ModelData HoleArray()
        {
            return new ModelData
            {
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P(
                        "plane", "前视基准面", "shape", "rectangle",
                        "length", 100.0, "width", 60.0, "depth", 20.0) },
                    new FeatureItem { feature_type = "hole_array", @params = P(
                        "plane", "前视基准面",
                        "diameter", 6.0,
                        "count", 4.0,
                        "spacing", 15.0,
                        "direction", "x",
                        "through_all", true,
                        "center_x", -22.5,
                        "center_y", 0.0) }
                }
            };
        }

        private static ModelData Feature(string type, Dictionary<string, object> parameters)
        {
            return new ModelData { feature_type = type, @params = parameters };
        }

        private static Dictionary<string, object> P(params object[] pairs)
        {
            var result = new Dictionary<string, object>();
            for (int i = 0; i + 1 < pairs.Length; i += 2)
            {
                result[(string)pairs[i]] = pairs[i + 1];
            }
            return result;
        }
    }
}
