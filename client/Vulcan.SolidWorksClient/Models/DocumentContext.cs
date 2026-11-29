using System.Collections.Generic;

namespace Vulcan.SolidWorksClient.Models
{
    /// <summary>
    /// Read-only snapshot of the active SolidWorks document. It travels with a
    /// generate/revise request so the model can resolve references such as
    /// "this part", "the selected face", and "the existing hole".
    /// </summary>
    public class DocumentContext
    {
        public string document_type { get; set; }
        public string document_name { get; set; }
        public string units { get; set; }
        public int body_count { get; set; }
        public int feature_count { get; set; }
        public double[] bbox_mm { get; set; }
        public List<ContextFeature> features { get; set; }
        public List<SelectionItem> selection { get; set; }
    }

    public class ContextFeature
    {
        public string name { get; set; }
        public string type { get; set; }
        public List<ContextDimension> dimensions { get; set; }
    }

    public class ContextDimension
    {
        public string full_name { get; set; }
        public string name { get; set; }
        public double value_mm { get; set; }
    }

    public class SelectionItem
    {
        public string type { get; set; }
        public string name { get; set; }
        public string owner { get; set; }
        public double[] normal { get; set; }
        public double[] direction { get; set; }
        public double[] point { get; set; }
        public double? radius_mm { get; set; }
    }
}
