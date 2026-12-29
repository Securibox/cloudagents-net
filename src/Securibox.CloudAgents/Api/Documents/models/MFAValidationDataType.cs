namespace Securibox.CloudAgents.Api.Documents.Models
{
    /// <summary>
    /// Represents the format of data used for multi-factor authentication validation.
    /// </summary>
    /// <remarks>Use this enumeration to indicate whether validation data is provided as a code, a QR code, or
    /// a mobile link.</remarks>
    public enum MFAValidationDataType
    {
        /// <summary>
        /// Represents code.
        /// </summary>
        Code,
        /// <summary>
        /// Represents a QR code.
        /// </summary>
        QRCode,
        /// <summary>
        /// Represents a mobile link.
        /// </summary>
        MobileLink
    }
}