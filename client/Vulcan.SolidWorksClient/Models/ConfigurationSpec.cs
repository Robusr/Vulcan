using System.Collections.Generic;

namespace Vulcan.SolidWorksClient.Models
{
    /// <summary>
    /// One SolidWorks configuration produced from the base feature tree.
    /// Override keys use the model's feature name and a role, for example
    /// "Base.length" or "Hole1.diameter", in millimetres.
    /// </summary>
    public class ConfigurationSpec
    {
        public string name { get; set; }
        public Dictionary<string, double> overrides { get; set; }
    }
}
