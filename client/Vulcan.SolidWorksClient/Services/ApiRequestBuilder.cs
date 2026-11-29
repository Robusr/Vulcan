using System.Collections.Generic;
using Newtonsoft.Json;
using Vulcan.SolidWorksClient.Models;

namespace Vulcan.SolidWorksClient.Services
{
    /// <summary>
    /// Serializes generate/revise requests. Null fields are omitted so a plain
    /// create request keeps the original wire shape.
    /// </summary>
    public static class ApiRequestBuilder
    {
        // Stay below the server's default MAX_CONTEXT_LENGTH (16384) with headroom
        // for the rest of the request.
        private const int MaxContextChars = 14000;

        public static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            Formatting = Formatting.None
        };

        public static string Build(
            string prompt,
            ModelData currentTree = null,
            DocumentContext context = null)
        {
            var request = new ApiRequest
            {
                prompt = prompt ?? string.Empty,
                current_tree = currentTree,
                context = context == null ? null : FitContext(context)
            };
            return JsonConvert.SerializeObject(request, Settings);
        }

        private static DocumentContext FitContext(DocumentContext context)
        {
            if (JsonConvert.SerializeObject(context, Settings).Length <= MaxContextChars)
            {
                return context;
            }

            var copy = new DocumentContext
            {
                document_type = context.document_type,
                document_name = context.document_name,
                units = context.units,
                body_count = context.body_count,
                feature_count = context.feature_count,
                bbox_mm = context.bbox_mm,
                features = context.features == null
                    ? null
                    : new List<ContextFeature>(context.features),
                selection = context.selection == null
                    ? null
                    : new List<SelectionItem>(context.selection)
            };

            string json = JsonConvert.SerializeObject(copy, Settings);
            while (json.Length > MaxContextChars)
            {
                if (copy.selection != null && copy.selection.Count > 0)
                {
                    copy.selection.RemoveAt(copy.selection.Count - 1);
                }
                else if (copy.features != null && copy.features.Count > 0)
                {
                    copy.features.RemoveAt(copy.features.Count - 1);
                }
                else if (copy.bbox_mm != null)
                {
                    copy.bbox_mm = null;
                }
                else if (!string.IsNullOrEmpty(copy.document_name))
                {
                    copy.document_name = null;
                }
                else
                {
                    // Nothing else can be trimmed without losing the context's meaning.
                    return null;
                }
                json = JsonConvert.SerializeObject(copy, Settings);
            }
            return copy;
        }
    }
}
