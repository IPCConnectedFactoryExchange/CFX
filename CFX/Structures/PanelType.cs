using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace CFX.Structures
{
    /// <summary>
    /// <para>** NOTE: ADDED in CFX 2.2 **</para>
    /// Describe the type of a panel
    /// </summary>
    [CFX.Utilities.CreatedVersion("2.2")]
    [JsonConverter(typeof(StringEnumConverter))]
    public enum PanelType
    {
        /// <summary>
        /// Unspecified panel type
        /// </summary>
        Unspecified,
        /// <summary>
        /// Single sided panel
        /// </summary>
        SingleSided,
        /// <summary>
        /// Double sided panel
        /// </summary>
        Doublesided,
    }
}
