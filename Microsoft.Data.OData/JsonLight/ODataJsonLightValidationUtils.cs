using System;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Helper methods used by the OData reader for the JsonLight format.
	/// </summary>
	// Token: 0x02000141 RID: 321
	internal static class ODataJsonLightValidationUtils
	{
		/// <summary>
		/// Validates that a string is either a valid absolute URI, or (if it begins with '#') it is a valid URI fragment.
		/// </summary>
		/// <param name="metadataDocumentUri">The metadata document uri.</param>
		/// <param name="propertyName">The property name to validate.</param>
		// Token: 0x06000891 RID: 2193 RVA: 0x0001BD58 File Offset: 0x00019F58
		internal static void ValidateMetadataReferencePropertyName(Uri metadataDocumentUri, string propertyName)
		{
			string text = propertyName;
			if (propertyName[0] == '#')
			{
				text = UriUtilsCommon.UriToString(metadataDocumentUri) + UriUtils.EnsureEscapedFragment(propertyName);
			}
			if (!Uri.IsWellFormedUriString(text, UriKind.Absolute) || !ODataJsonLightUtils.IsMetadataReferenceProperty(propertyName) || propertyName[propertyName.Length - 1] == '#')
			{
				throw new ODataException(Strings.ValidationUtils_InvalidMetadataReferenceProperty(propertyName));
			}
			if (ODataJsonLightValidationUtils.IsOpenMetadataReferencePropertyName(metadataDocumentUri, propertyName))
			{
				throw new ODataException(Strings.ODataJsonLightValidationUtils_OpenMetadataReferencePropertyNotSupported(propertyName, UriUtilsCommon.UriToString(metadataDocumentUri)));
			}
		}

		/// <summary>
		/// Validates an operation is valid.
		/// </summary>
		/// <param name="metadataDocumentUri">The metadata document uri.</param>
		/// <param name="operation">The operation to validate.</param>
		// Token: 0x06000892 RID: 2194 RVA: 0x0001BDD0 File Offset: 0x00019FD0
		internal static void ValidateOperation(Uri metadataDocumentUri, ODataOperation operation)
		{
			ValidationUtils.ValidateOperationMetadataNotNull(operation);
			string text = UriUtilsCommon.UriToString(operation.Metadata);
			if (metadataDocumentUri != null)
			{
				ODataJsonLightValidationUtils.ValidateMetadataReferencePropertyName(metadataDocumentUri, text);
			}
		}

		/// <summary>
		/// Determines if the specified property name is a name of an open metadata reference property.
		/// </summary>
		/// <param name="metadataDocumentUri">The metadata document uri.</param>
		/// <param name="propertyName">The property name in question.</param>
		/// <returns>true if the specified property name is a name of an open metadata reference property; false otherwise.</returns>
		// Token: 0x06000893 RID: 2195 RVA: 0x0001BDFF File Offset: 0x00019FFF
		internal static bool IsOpenMetadataReferencePropertyName(Uri metadataDocumentUri, string propertyName)
		{
			return ODataJsonLightUtils.IsMetadataReferenceProperty(propertyName) && propertyName[0] != '#' && !propertyName.StartsWith(UriUtilsCommon.UriToString(metadataDocumentUri), StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Validates that the property in an operation (an action or a function) is valid.
		/// </summary>
		/// <param name="propertyValue">The value of the property.</param>
		/// <param name="propertyName">The name of the property (used for error reporting).</param>
		/// <param name="metadata">The metadata value for the operation (used for error reporting).</param>
		// Token: 0x06000894 RID: 2196 RVA: 0x0001BE26 File Offset: 0x0001A026
		internal static void ValidateOperationPropertyValueIsNotNull(object propertyValue, string propertyName, string metadata)
		{
			if (propertyValue == null)
			{
				throw new ODataException(Strings.ODataJsonLightValidationUtils_OperationPropertyCannotBeNull(propertyName, metadata));
			}
		}
	}
}
