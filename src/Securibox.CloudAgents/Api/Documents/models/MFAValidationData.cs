namespace Securibox.CloudAgents.Api.Documents.Models
{
    /// <summary>
    /// Represents the data used for multi-factor authentication validation.
    /// </summary>
    public class MFAValidationData
    {
        /// <summary>
        /// Represents the format of data used for multi-factor authentication validation.
        /// </summary>
        public MFAValidationDataType DataType { get; set; }
        /// <summary>
        /// Gets or sets the string value.
        /// </summary>
        public string Value { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; } = string.Empty;
    }
}