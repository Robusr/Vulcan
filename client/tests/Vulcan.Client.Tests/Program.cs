using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Vulcan.SolidWorksClient.Models;
using Vulcan.SolidWorksClient.Services;

namespace Vulcan.Client.Tests
{
    /// <summary>
    /// Dependency-free test runner for the client-side feature validator and
    /// request configuration. Build the client first, then run this executable.
    /// </summary>
    internal static class Program
    {
        private static int _failures;

        private static int Main()
        {
            Run("valid plate", () => ExpectErrors(Plate(), 0));
            Run("valid multi-feature tree", () => ExpectErrors(Multi(), 0));
            Run("unknown feature type", () => ExpectErrors(Feature("teleport", P()), 1));
            Run("missing params", () => ExpectErrors(new ModelData { feature_type = "extrude" }, 1));
            Run("missing feature envelope", () => ExpectErrors(new ModelData(), 1));
            Run("conflicting envelopes", () => ExpectErrors(Conflicting(), 1));
            Run("negative diameter", () =>
                ExpectErrors(Feature("extrude", P("plane", "前视基准面", "shape", "circle", "diameter", -1.0, "depth", 20.0)), 1));
            Run("cut through_all without depth", () =>
                ExpectErrors(Feature("cut", P("plane", "前视基准面", "shape", "circle", "diameter", 10.0, "through_all", true)), 0));
            Run("cut blind requires depth", () =>
                ExpectErrors(Feature("cut", P("plane", "前视基准面", "shape", "circle", "diameter", 10.0)), 1));
            Run("fillet requires radius", () => ExpectErrors(Feature("fillet", P()), 1));
            Run("revolve must be offset from axis", () =>
                ExpectErrors(Feature("revolve", P("plane", "前视基准面", "shape", "rectangle", "length", 50.0, "width", 100.0, "center_x", 0.0, "center_y", 0.0)), 1));
            Run("valid revolve", () =>
                ExpectErrors(Feature("revolve", P("plane", "前视基准面", "shape", "rectangle", "length", 50.0, "width", 100.0, "center_x", 25.0, "center_y", 0.0, "angle", 360.0)), 0));
            Run("linear pattern count2 needs spacing2", () =>
                ExpectErrors(Feature("linear_pattern", P("direction", "x", "count", 2, "spacing", 10.0, "count2", 2)), 1));
            Run("circular pattern angle range", () =>
                ExpectErrors(Feature("circular_pattern", P("axis", "z", "count", 4, "angle", 400.0)), 1));
            Run("mirror plane must be known", () =>
                ExpectErrors(Feature("mirror", P("plane", "diagonal")), 1));
            Run("shell thickness must be positive", () =>
                ExpectErrors(Feature("shell", P("thickness", 0.0)), 1));
            Run("draft angle range", () =>
                ExpectErrors(Feature("draft", P("angle", 95.0)), 1));
            Run("sweep requires path_length", () =>
                ExpectErrors(Feature("sweep", P("diameter", 10.0)), 1));
            Run("loft requires two profiles", () =>
                ExpectErrors(Feature("loft", P("height", 60.0)), 2));
            Run("rib direction must be x or y", () =>
                ExpectErrors(Feature("rib", P("thickness", 3.0, "length", 30.0, "direction", "z")), 1));
            Run("cut center outside base", () =>
                ExpectErrors(PlateWithCut(99.0, 0.0), 1));
            Run("cut center inside base", () =>
                ExpectErrors(PlateWithCut(90.0, 40.0), 0));
            Run("fillet radius larger than half base", () =>
                ExpectErrors(PlateWithExtra(Feature("fillet", P("radius", 11.0))), 1));
            Run("shell thicker than half base", () =>
                ExpectErrors(PlateWithExtra(Feature("shell", P("thickness", 10.0))), 1));
            Run("valid counterbore", () =>
                ExpectErrors(Feature("counterbore", P("plane", "前视基准面", "hole_diameter", 6.0, "counterbore_diameter", 11.0, "counterbore_depth", 6.0, "through_all", true)), 0));
            Run("counterbore diameter must exceed hole", () =>
                ExpectErrors(Feature("counterbore", P("plane", "前视基准面", "hole_diameter", 10.0, "counterbore_diameter", 10.0, "counterbore_depth", 5.0, "through_all", true)), 1));
            Run("valid countersink", () =>
                ExpectErrors(Feature("countersink", P("plane", "前视基准面", "hole_diameter", 6.0, "countersink_diameter", 12.0, "through_all", true)), 0));
            Run("countersink angle range", () =>
                ExpectErrors(Feature("countersink", P("plane", "前视基准面", "hole_diameter", 6.0, "countersink_diameter", 12.0, "countersink_angle", 200.0, "through_all", true)), 1));
            Run("valid hole array", () =>
                ExpectErrors(Feature("hole_array", P("plane", "前视基准面", "diameter", 6.0, "count", 4, "spacing", 15.0, "through_all", true)), 0));
            Run("hole array count range", () =>
                ExpectErrors(Feature("hole_array", P("plane", "前视基准面", "diameter", 6.0, "count", 1, "spacing", 15.0, "through_all", true)), 1));
            Run("hole array bounds against base", () =>
                ExpectErrors(PlateWithFeature(new FeatureItem { feature_type = "hole_array", @params = P("plane", "前视基准面", "diameter", 10.0, "count", 3, "spacing", 15.0, "through_all", true, "center_x", 99.0, "center_y", 0.0) }), 1));
            Run("engine runs a single feature", () =>
            {
                var backend = new FakeBackend();
                new ModelingEngine(backend).Execute(Feature("extrude", P("plane", "前视基准面")), "prompt");
                Expect(backend.Calls.Count == 1, "one call");
                Expect(backend.Calls[0] == "extrude", "type");
                Expect(backend.BeginRunCount == 1 && backend.EndRunCount == 1 && backend.LastEndRunSuccess, "lifecycle");
            });
            Run("engine keeps feature order", () =>
            {
                var backend = new FakeBackend();
                new ModelingEngine(backend).Execute(PlateWithExtra(Feature("fillet", P("radius", 3.0))), "prompt");
                Expect(backend.Calls.Count == 2, "two calls");
                Expect(backend.Calls[1] == "fillet", "second type");
            });
            Run("engine resolves seed names", () =>
            {
                var backend = new FakeBackend();
                var tree = new ModelData
                {
                    features = new List<FeatureItem>
                    {
                        new FeatureItem { feature_type = "extrude", name = "Base", @params = P("plane", "前视基准面") },
                        new FeatureItem { feature_type = "linear_pattern", name = "Pattern", @params = P("seed", "Base", "direction", "x", "count", 2, "spacing", 10.0) }
                    }
                };
                new ModelingEngine(backend).Execute(tree, "prompt");
                Expect((string)backend.Parameters[1]["seed"] == "Feat1", "seed mapped");
            });
            Run("engine reports partial results", () =>
            {
                var backend = new FakeBackend { FailAtCall = 2 };
                var tree = new ModelData
                {
                    features = new List<FeatureItem>
                    {
                        new FeatureItem { feature_type = "extrude", name = "Base", @params = P("plane", "前视基准面") },
                        new FeatureItem { feature_type = "fillet", name = "Round", @params = P("radius", 3.0) }
                    }
                };
                try
                {
                    new ModelingEngine(backend).Execute(tree, "prompt");
                }
                catch (InvalidOperationException ex)
                {
                    Expect(ex.Message.Contains("已创建 1 个特征"), "count in message");
                    Expect(ex.Message.Contains("Feat1"), "name in message");
                    return;
                }
                throw new Exception("expected failure");
            });
            Run("engine rejects conflicting envelopes", () =>
            {
                var backend = new FakeBackend();
                var tree = new ModelData
                {
                    feature_type = "extrude",
                    @params = P("plane", "前视基准面"),
                    features = new List<FeatureItem>
                    {
                        new FeatureItem { feature_type = "extrude", @params = P("plane", "前视基准面") }
                    }
                };
                try
                {
                    new ModelingEngine(backend).Execute(tree, "prompt");
                }
                catch (InvalidOperationException)
                {
                    Expect(backend.BeginRunCount == 0, "backend untouched");
                    return;
                }
                throw new Exception("expected rejection");
            });
            Run("engine rejects empty envelope", () =>
            {
                try
                {
                    new ModelingEngine(new FakeBackend()).Execute(new ModelData(), "prompt");
                }
                catch (InvalidOperationException)
                {
                    return;
                }
                throw new Exception("expected rejection");
            });
            Run("valid mid-plane extrude", () =>
                ExpectErrors(Feature("extrude", P("plane", "前视基准面", "shape", "rectangle", "length", 50.0, "width", 50.0, "depth", 20.0, "end_condition", "mid_plane")), 0));
            Run("mid-plane extrude requires depth", () =>
                ExpectErrors(Feature("extrude", P("plane", "前视基准面", "shape", "rectangle", "length", 50.0, "width", 50.0, "end_condition", "mid_plane")), 1));
            Run("valid two-sided blind extrude", () =>
                ExpectErrors(Feature("extrude", P("plane", "前视基准面", "shape", "rectangle", "length", 50.0, "width", 50.0, "depth", 10.0, "depth2", 20.0)), 0));
            Run("depth2 rejected with mid-plane", () =>
                ExpectErrors(Feature("extrude", P("plane", "前视基准面", "shape", "rectangle", "length", 50.0, "width", 50.0, "depth", 10.0, "depth2", 20.0, "end_condition", "mid_plane")), 1));
            Run("extrude rejects through_all", () =>
                ExpectErrors(Feature("extrude", P("plane", "前视基准面", "shape", "rectangle", "length", 50.0, "width", 50.0, "depth", 20.0, "through_all", true)), 1));
            Run("extrude rejects through_next", () =>
                ExpectErrors(Feature("extrude", P("plane", "前视基准面", "shape", "rectangle", "length", 50.0, "width", 50.0, "depth", 20.0, "end_condition", "through_next")), 1));
            Run("through-next cut needs no depth", () =>
                ExpectErrors(Feature("cut", P("plane", "前视基准面", "shape", "circle", "diameter", 10.0, "end_condition", "through_next", "center_x", 10.0, "center_y", 10.0)), 0));
            Run("end_condition conflicts with through_all", () =>
                ExpectErrors(Feature("cut", P("plane", "前视基准面", "shape", "circle", "diameter", 10.0, "through_all", true, "end_condition", "mid_plane", "depth", 10.0, "center_x", 10.0, "center_y", 10.0)), 1));
            Run("fillet axis edge filter", () =>
                ExpectErrors(Feature("fillet", P("radius", 3.0, "edges", "axis_z")), 0));
            Run("fillet rejects unknown edge filter", () =>
                ExpectErrors(Feature("fillet", P("radius", 3.0, "edges", "diagonal")), 1));
            Run("chamfer circular edges", () =>
                ExpectErrors(Feature("chamfer", P("distance", 2.0, "edges", "circular")), 0));
            Run("valid freeform sketch", () =>
                ExpectErrors(Feature("sketch", P("plane", "前视基准面", "closed", true, "segments", new object[] { new Dictionary<string, object> { { "type", "polyline" }, { "points", new object[] { new double[] { -20, -20 }, new double[] { 20, 20 } } } } })), 0));
            Run("freeform sketch requires segments", () =>
                ExpectErrors(Feature("sketch", P("plane", "前视基准面")), 1));
            Run("freeform sketch rejects unknown segment", () =>
                ExpectErrors(Feature("sketch", P("plane", "前视基准面", "segments", new object[] { P("type", "bezier") })), 1));
            Run("extrude can reference a sketch", () =>
                ExpectErrors(Feature("extrude", P("seed", "Profile", "depth", 20.0)), 0));
            Run("standard hole M8 clearance normal", () => ExpectStandardHole("M8", "clearance", "normal", 9.0));
            Run("standard hole M8 tapped", () => ExpectStandardHole("M8", "tapped", "normal", 6.8));
            Run("standard hole M12 loose", () => ExpectStandardHole("M12", "clearance", "loose", 14.5));
            Run("standard hole M10 close", () => ExpectStandardHole("M10", "clearance", "close", 10.5));
            Run("standard hole unknown thread", () =>
            {
                double diameter;
                string error;
                Expect(!StandardHoles.TryResolveDiameter("M7", "clearance", "normal", out diameter, out error), "unknown rejected");
            });
            Run("valid standard clearance hole", () =>
                ExpectErrors(Feature("cut", P("plane", "前视基准面", "thread", "M8", "hole_style", "clearance", "fit", "normal", "through_all", true, "center_x", 0.0, "center_y", 0.0)), 0));
            Run("valid standard tapped hole array", () =>
                ExpectErrors(Feature("hole_array", P("plane", "前视基准面", "thread", "M6", "hole_style", "tapped", "count", 3, "spacing", 20.0, "through_all", true, "center_x", 0.0, "center_y", 0.0)), 0));
            Run("thread rejects non-circle shape", () =>
                ExpectErrors(Feature("cut", P("plane", "前视基准面", "shape", "rectangle", "length", 20.0, "width", 10.0, "thread", "M8", "through_all", true)), 1));
            Run("thread conflicts with sketch seed", () =>
                ExpectErrors(Feature("cut", P("seed", "Profile", "thread", "M8", "through_all", true)), 1));
            Run("valid plane offset", () =>
                ExpectErrors(Feature("extrude", P("plane", "前视基准面", "shape", "rectangle", "length", 40.0, "width", 40.0, "depth", 20.0, "plane_offset", 20.0)), 0));
            Run("plane offset range", () =>
                ExpectErrors(Feature("extrude", P("plane", "前视基准面", "shape", "rectangle", "length", 40.0, "width", 40.0, "depth", 20.0, "plane_offset", 20000.0)), 1));
            Run("valid edit_dimension", () =>
                ExpectErrors(Feature("edit_dimension", P("dimension", "D1@Sketch1@Part.Part", "value", 12.0, "target", "Hole")), 0));
            Run("edit_dimension requires dimension", () =>
                ExpectErrors(Feature("edit_dimension", P("value", 12.0)), 1));
            Run("edit_dimension value must be positive", () =>
                ExpectErrors(Feature("edit_dimension", P("dimension", "D1@Sketch1@Part.Part", "value", -1.0)), 1));
            Run("valid configurations", () =>
            {
                var model = Plate();
                model.configurations = new List<ConfigurationSpec>
                {
                    new ConfigurationSpec
                    {
                        name = "L80",
                        overrides = new Dictionary<string, double> { { "Base.length", 80.0 } }
                    }
                };
                ExpectErrors(model, 0);
            });
            Run("configuration names must be unique", () =>
            {
                var model = Plate();
                model.configurations = new List<ConfigurationSpec>
                {
                    new ConfigurationSpec { name = "L80", overrides = new Dictionary<string, double> { { "Base.length", 80.0 } } },
                    new ConfigurationSpec { name = "L80", overrides = new Dictionary<string, double> { { "Base.width", 40.0 } } }
                };
                ExpectErrors(model, 1);
            });
            Run("configuration override key needs a feature and parameter", () =>
            {
                var model = Plate();
                model.configurations = new List<ConfigurationSpec>
                {
                    new ConfigurationSpec { name = "L80", overrides = new Dictionary<string, double> { { "Base", 80.0 } } }
                };
                ExpectErrors(model, 1);
            });
            Run("engine applies configurations", () =>
            {
                var backend = new FakeBackend();
                var tree = Plate();
                tree.configurations = new List<ConfigurationSpec>
                {
                    new ConfigurationSpec
                    {
                        name = "L80",
                        overrides = new Dictionary<string, double> { { "Base.length", 80.0 } }
                    }
                };
                new ModelingEngine(backend).Execute(tree, "prompt");
                Expect(backend.AppliedConfigurations.Count == 1, "configurations applied");
                Expect(backend.AppliedConfigurations[0][0].name == "L80", "config name");
            });
            Run("valid base flange", () =>
                ExpectErrors(Feature("base_flange", P("plane", "前视基准面", "shape", "rectangle", "length", 100.0, "width", 60.0, "thickness", 2.0, "radius", 1.0)), 0));
            Run("base flange requires thickness", () =>
                ExpectErrors(Feature("base_flange", P("plane", "前视基准面", "shape", "rectangle", "length", 100.0, "width", 60.0)), 1));
            Run("valid drawing view", () =>
                ExpectErrors(Feature("drawing_view", P("model_path", "C:/temp/part.sldprt", "view", "front", "x", 100.0, "y", 100.0, "scale", 1.0)), 0));
            Run("drawing view requires a part or assembly", () =>
                ExpectErrors(Feature("drawing_view", P("model_path", "C:/temp/part.step")), 1));
            Run("valid note", () =>
                ExpectErrors(Feature("note", P("text", "Vulcan", "x", 20.0, "y", 20.0, "height", 5.0)), 0));
            Run("note text length limit", () =>
                ExpectErrors(Feature("note", P("text", new string('a', 501))), 1));
            Run("valid insert component", () =>
                ExpectErrors(Feature("insert_component", P("path", "C:/models/base.sldprt", "fixed", true)), 0));
            Run("insert component requires CAD file", () =>
                ExpectErrors(Feature("insert_component", P("path", "C:/models/base.step")), 1));
            Run("client timeout allows a repair retry", () => ExpectApiTimeout(120));
            Run("request omits empty revision fields", () =>
            {
                JObject request = JObject.Parse(ApiRequestBuilder.Build("a plate"));
                Expect((string)request["prompt"] == "a plate", "prompt");
                Expect(request["current_tree"] == null, "no current_tree");
                Expect(request["context"] == null, "no context");
            });
            Run("request carries the current tree", () =>
            {
                JObject request = JObject.Parse(
                    ApiRequestBuilder.Build("make the holes 12mm", Plate()));
                Expect(request["current_tree"] != null, "current_tree");
                Expect((string)request["current_tree"]["feature_type"] == "extrude", "tree type");
                Expect(request["context"] == null, "no context");
            });
            Run("request carries document context", () =>
            {
                var context = new DocumentContext
                {
                    document_type = "part",
                    units = "mm",
                    body_count = 1,
                    feature_count = 2,
                    bbox_mm = new[] { 0.0, 0.0, 0.0, 200.0, 100.0, 20.0 },
                    features = new List<ContextFeature>
                    {
                        new ContextFeature
                        {
                            name = "Boss-Extrude1",
                            type = "Extrusion",
                            dimensions = new List<ContextDimension>
                            {
                                new ContextDimension
                                {
                                    full_name = "D1@Sketch1@Part.Part",
                                    name = "D1@Sketch1",
                                    value_mm = 50.0
                                }
                            }
                        }
                    },
                    selection = new List<SelectionItem>
                    {
                        new SelectionItem
                        {
                            type = "face",
                            normal = new[] { 0.0, 0.0, 1.0 },
                            point = new[] { 10.0, 20.0, 30.0 }
                        }
                    }
                };

                JObject request = JObject.Parse(
                    ApiRequestBuilder.Build("add a hole", Multi(), context));
                Expect(request["current_tree"] != null, "current_tree");
                Expect((string)request["context"]["document_type"] == "part", "document type");
                Expect((int)request["context"]["body_count"] == 1, "body count");
                Expect(request["context"]["features"][0]["name"] != null, "feature name");
                Expect(request["context"]["selection"][0]["normal"] != null, "normal");
                Expect(request["context"]["selection"][0]["radius_mm"] == null, "null radius omitted");
                Expect((string)request["context"]["features"][0]["dimensions"][0]["full_name"]
                    == "D1@Sketch1@Part.Part", "dimension full_name");
                Expect((double)request["context"]["features"][0]["dimensions"][0]["value_mm"]
                    == 50.0, "dimension value");
            });
            Run("history feature count", () =>
            {
                Expect(RunHistoryStore.CountFeatures(Plate()) == 1, "single");
                Expect(RunHistoryStore.CountFeatures(Multi()) == 4, "multi");
                Expect(RunHistoryStore.CountFeatures(null) == 0, "null");
            });
            Run("oversized context is trimmed", () =>
            {
                var context = new DocumentContext
                {
                    document_type = "part",
                    units = "mm",
                    feature_count = 100,
                    features = new List<ContextFeature>()
                };
                for (int i = 0; i < 100; i++)
                {
                    context.features.Add(new ContextFeature
                    {
                        name = new string('x', 120) + i,
                        type = "Extrusion"
                    });
                }

                string json = ApiRequestBuilder.Build("edit", Plate(), context);
                Expect(json.Length < 16000, "request stays bounded");
                JObject request = JObject.Parse(json);
                Expect(request["context"] != null, "context kept");
                Expect(((JArray)request["context"]["features"]).Count < 100, "features trimmed");
            });
            Run("workflow generates, previews, executes, and records", () =>
            {
                var harness = new WorkflowHarness { PreviewResult = Plate() };
                harness.Client.NextTree = Plate();

                harness.Workflow.GenerateAsync("a plate").GetAwaiter().GetResult();

                Expect(harness.Client.Calls == 1, "one generation call");
                Expect(harness.Client.Context != null, "context captured");
                Expect(harness.Backend.ExecuteCount == 1, "executed");
                Expect(harness.History.Entries.Count == 1, "history recorded");
                Expect(harness.History.Entries[0].executed, "history success");
                Expect(harness.History.Entries[0].result != null, "run result stored");
                Expect(harness.BusyStates.Count >= 2, "busy toggled");
                Expect(harness.BusyStates.First(), "busy started");
                Expect(!harness.BusyStates.Last(), "busy ended");
                Expect(harness.CanRollback == true, "run actions enabled");
            });
            Run("workflow preview cancel does not execute", () =>
            {
                var harness = new WorkflowHarness { PreviewResult = null };
                harness.Client.NextTree = Plate();

                harness.Workflow.GenerateAsync("a plate").GetAwaiter().GetResult();

                Expect(harness.Backend.ExecuteCount == 0, "not executed");
                Expect(harness.History.Entries.Count == 0, "not recorded");
                Expect(harness.CanRollback == false, "run actions disabled");
            });
            Run("workflow rejects an invalid tree", () =>
            {
                var harness = new WorkflowHarness { PreviewResult = Plate() };
                harness.Client.NextTree = new ModelData();

                harness.Workflow.GenerateAsync("bad").GetAwaiter().GetResult();

                Expect(harness.Backend.ExecuteCount == 0, "not executed");
                Expect(harness.History.Entries.Count == 0, "not recorded");
                Expect(harness.Statuses.Last().StartsWith("Error:"), "error status");
            });
            Run("workflow reports an API failure", () =>
            {
                var harness = new WorkflowHarness();
                harness.Client.Error = new Exception("provider down");

                harness.Workflow.GenerateAsync("down").GetAwaiter().GetResult();

                Expect(harness.Backend.ExecuteCount == 0, "not executed");
                Expect(!harness.BusyStates.Last(), "busy ended");
                Expect(harness.Statuses.Last().StartsWith("Error:"), "error status");
            });
            Run("workflow rollback marks history", () =>
            {
                var harness = new WorkflowHarness();
                harness.Backend.CanRollback = true;
                harness.ConfirmResult = true;

                harness.Workflow.Rollback();

                Expect(harness.Backend.RollbackCount == 1, "rolled back");
                Expect(harness.History.MarkCount == 1, "history marked");
                Expect(harness.CanRollback == false, "run actions disabled after rollback");
            });
            Run("workflow modifies the last run", () =>
            {
                var harness = new WorkflowHarness { PreviewResult = Plate() };
                harness.Client.NextTree = Plate();
                harness.Workflow.GenerateAsync("a plate").GetAwaiter().GetResult();

                harness.PreviewResult = Plate();
                harness.Workflow.ModifyLastRun();

                Expect(harness.Backend.RollbackCount == 1, "rolled back first");
                Expect(harness.Backend.ExecuteCount == 2, "executed the revised tree");
                Expect(harness.History.MarkCount == 1, "history marked");
                Expect(harness.PromptSet == "a plate", "prompt restored");
            });

            Console.WriteLine(
                _failures == 0
                    ? "ALL CLIENT TESTS PASSED"
                    : _failures + " CLIENT TEST(S) FAILED");
            return _failures == 0 ? 0 : 1;
        }

        private static void Run(string name, Action check)
        {
            try
            {
                check();
                Console.WriteLine("PASS " + name);
            }
            catch (Exception ex)
            {
                _failures++;
                Console.WriteLine("FAIL " + name + " -> " + ex.Message);
            }
        }

        private static void ExpectErrors(ModelData model, int expected)
        {
            List<string> errors = FeatureTreeValidator.Validate(model);
            if (errors.Count != expected)
            {
                throw new Exception(
                    "expected " + expected + " error(s), got " + errors.Count + ": " +
                    string.Join(" | ", errors));
            }
        }

        private static void ExpectStandardHole(
            string thread, string style, string fit, double expected)
        {
            double diameter;
            string error;
            if (!StandardHoles.TryResolveDiameter(thread, style, fit, out diameter, out error))
            {
                throw new Exception("unexpected failure: " + error);
            }
            if (Math.Abs(diameter - expected) > 0.001)
            {
                throw new Exception("diameter " + diameter + ", expected " + expected);
            }
        }

        private static void ExpectApiTimeout(int seconds)
        {
            var client = new ApiClient("http://127.0.0.1:5000", null);
            FieldInfo field = typeof(ApiClient).GetField("_httpClient", BindingFlags.Instance | BindingFlags.NonPublic);
            var httpClient = (HttpClient)field.GetValue(client);
            if (Math.Abs(httpClient.Timeout.TotalSeconds - seconds) > 0.001)
            {
                throw new Exception("timeout is " + httpClient.Timeout.TotalSeconds + "s, expected " + seconds + "s");
            }
        }

        private sealed class FakeBackend : IFeatureBackend
        {
            public readonly List<string> Calls = new List<string>();
            public readonly List<Dictionary<string, object>> Parameters = new List<Dictionary<string, object>>();
            public int BeginRunCount;
            public int EndRunCount;
            public bool LastEndRunSuccess;
            public int FailAtCall = int.MaxValue;

            public void BeginRun(string userRequest)
            {
                BeginRunCount++;
            }

            public void EnsureDocument()
            {
            }

            public string ExecuteFeature(
                string featureType,
                Dictionary<string, object> parameters,
                string featureName)
            {
                Calls.Add(featureType);
                Parameters.Add(parameters);
                if (Calls.Count == FailAtCall)
                {
                    throw new InvalidOperationException("boom");
                }
                return "Feat" + Calls.Count;
            }

            public readonly List<List<ConfigurationSpec>> AppliedConfigurations =
                new List<List<ConfigurationSpec>>();

            public void ApplyConfigurations(List<ConfigurationSpec> configurations)
            {
                AppliedConfigurations.Add(configurations);
            }

            public void EndRun(bool success)
            {
                EndRunCount++;
                LastEndRunSuccess = success;
            }
        }

        private sealed class WorkflowHarness
        {
            public readonly FakeModelingBackend Backend = new FakeModelingBackend();
            public readonly FakeGenerationClient Client = new FakeGenerationClient();
            public readonly FakeHistory History = new FakeHistory();
            public readonly List<string> Statuses = new List<string>();
            public readonly List<bool> BusyStates = new List<bool>();

            public ModelData PreviewResult;
            public bool ConfirmResult = true;
            public bool? CanRollback;
            public string PromptSet;
            public readonly ModelingWorkflow Workflow;

            public WorkflowHarness()
            {
                Workflow = new ModelingWorkflow(
                    Backend,
                    () => Client,
                    (tree, prompt) => PreviewResult,
                    (message, title) => ConfirmResult,
                    (message, status) => Statuses.Add(status + ":" + message),
                    busy => BusyStates.Add(busy),
                    can => CanRollback = can,
                    prompt => PromptSet = prompt,
                    History);
            }
        }

        private sealed class FakeGenerationClient : IGenerationClient
        {
            public int LastRepairAttempts { get; set; }
            public int Calls;
            public ModelData NextTree;
            public Exception Error;
            public DocumentContext Context;

            public Task<ModelData> GenerateModelStreamAsync(
                string userPrompt,
                IProgress<string> progress,
                CancellationToken cancellationToken,
                ModelData currentTree = null,
                DocumentContext context = null)
            {
                Calls++;
                Context = context;
                if (Error != null)
                {
                    throw Error;
                }
                if (progress != null)
                {
                    progress.Report("progress");
                }
                return Task.FromResult(NextTree);
            }
        }

        private sealed class FakeModelingBackend : IModelingBackend
        {
            public int ExecuteCount;
            public ModelData Executed;
            public int RollbackCount;
            public bool CanRollback;
            public bool RollbackResult = true;
            public RunResult Result = new RunResult
            {
                document_type = "part",
                has_solid_body = true,
                body_count = 1,
                feature_count = 2,
                created_features = 1
            };

            public void ExecuteModeling(ModelData modelData, string userRequest = "")
            {
                ExecuteCount++;
                Executed = modelData;
                CanRollback = true;
            }

            public DocumentContext CaptureDocumentContext()
            {
                return new DocumentContext { document_type = "part", units = "mm" };
            }

            public bool HasRollbackRun()
            {
                return CanRollback;
            }

            public bool CanRollbackLastRun(out string reason)
            {
                reason = null;
                return CanRollback;
            }

            public bool TryRollbackLastRun(out int undone, out string message)
            {
                RollbackCount++;
                undone = 1;
                message = "rolled back";
                if (RollbackResult)
                {
                    CanRollback = false;
                }
                return RollbackResult;
            }

            public RunResult CaptureRunResult()
            {
                return Result;
            }
        }

        private sealed class FakeHistory : IRunHistory
        {
            public readonly List<RunHistoryEntry> Entries = new List<RunHistoryEntry>();
            public int MarkCount;

            public RunHistoryEntry Record(
                string prompt,
                ModelData tree,
                bool executed,
                string error = null,
                RunResult result = null)
            {
                var entry = new RunHistoryEntry
                {
                    prompt = prompt,
                    tree = tree,
                    executed = executed,
                    error = error,
                    feature_count = RunHistoryStore.CountFeatures(tree),
                    result = result
                };
                Entries.Insert(0, entry);
                return entry;
            }

            public void MarkLastRolledBack()
            {
                MarkCount++;
            }

            public List<RunHistoryEntry> Load()
            {
                return Entries;
            }

            public int CountFeatures(ModelData tree)
            {
                return RunHistoryStore.CountFeatures(tree);
            }

            public void Clear()
            {
                Entries.Clear();
            }
        }

        private static void Expect(bool condition, string label)
        {
            if (!condition)
            {
                throw new Exception("expectation failed: " + label);
            }
        }

        private static ModelData Plate()
        {
            return Feature("extrude", P("plane", "前视基准面", "shape", "rectangle", "length", 200.0, "width", 100.0, "depth", 20.0));
        }

        private static ModelData Multi()
        {
            return new ModelData
            {
                model_name = "Plate",
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P("plane", "前视基准面", "shape", "rectangle", "length", 200.0, "width", 100.0, "depth", 20.0) },
                    new FeatureItem { feature_type = "cut", @params = P("plane", "前视基准面", "shape", "circle", "diameter", 10.0, "through_all", true, "center_x", 90.0, "center_y", 40.0) },
                    new FeatureItem { feature_type = "fillet", @params = P("radius", 3.0) },
                    new FeatureItem { feature_type = "chamfer", @params = P("distance", 2.0) }
                }
            };
        }

        private static ModelData Conflicting()
        {
            return new ModelData
            {
                feature_type = "extrude",
                @params = P("plane", "前视基准面", "shape", "circle", "diameter", 10.0, "depth", 5.0),
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P("plane", "前视基准面", "shape", "circle", "diameter", 10.0, "depth", 5.0) }
                }
            };
        }

        private static ModelData PlateWithCut(double centerX, double centerY)
        {
            return PlateWithFeature(new FeatureItem
            {
                feature_type = "cut",
                @params = P("plane", "前视基准面", "shape", "circle", "diameter", 10.0, "through_all", true, "center_x", centerX, "center_y", centerY)
            });
        }

        private static ModelData PlateWithExtra(ModelData extra)
        {
            return PlateWithFeature(new FeatureItem { feature_type = extra.feature_type, @params = extra.@params });
        }

        private static ModelData PlateWithFeature(FeatureItem feature)
        {
            return new ModelData
            {
                model_name = "Plate",
                features = new List<FeatureItem>
                {
                    new FeatureItem { feature_type = "extrude", @params = P("plane", "前视基准面", "shape", "rectangle", "length", 200.0, "width", 100.0, "depth", 20.0) },
                    feature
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
