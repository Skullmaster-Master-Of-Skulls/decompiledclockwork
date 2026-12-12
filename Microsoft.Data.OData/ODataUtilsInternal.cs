using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Internal utility methods used in the OData library.
	/// </summary>
	// Token: 0x0200029D RID: 669
	internal static class ODataUtilsInternal
	{
		/// <summary>
		/// Converts a given <paramref name="version" /> to its <see cref="T:System.Version" /> representation.
		/// </summary>
		/// <param name="version">The <see cref="T:Microsoft.Data.OData.ODataVersion" /> instance to convert.</param>
		/// <returns>The <see cref="T:System.Version" /> representation of the <paramref name="version" />.</returns>
		// Token: 0x06001693 RID: 5779 RVA: 0x00052500 File Offset: 0x00050700
		internal static Version ToDataServiceVersion(this ODataVersion version)
		{
			switch (version)
			{
			case ODataVersion.V1:
				return new Version(1, 0);
			case ODataVersion.V2:
				return new Version(2, 0);
			case ODataVersion.V3:
				return new Version(3, 0);
			default:
			{
				string text = Strings.General_InternalError(InternalErrorCodes.ODataUtilsInternal_ToDataServiceVersion_UnreachableCodePath);
				throw new ODataException(text);
			}
			}
		}

		/// <summary>
		/// Sets the 'DataServiceVersion' HTTP header on the message based on the protocol version specified in the settings.
		/// </summary>
		/// <param name="message">The message to set the data service version header on.</param>
		/// <param name="settings">The <see cref="T:Microsoft.Data.OData.ODataMessageWriterSettings" /> determining the protocol version to use.</param>
		// Token: 0x06001694 RID: 5780 RVA: 0x00052550 File Offset: 0x00050750
		internal static void SetDataServiceVersion(ODataMessage message, ODataMessageWriterSettings settings)
		{
			string text = ODataUtils.ODataVersionToString(settings.Version.Value) + ";";
			message.SetHeader("DataServiceVersion", text);
		}

		/// <summary>
		/// Reads the DataServiceVersion header from the <paramref name="message" /> and parses it.
		/// If no DataServiceVersion header is found it sets the default version to be used for reading.
		/// </summary>
		/// <param name="message">The message to get the data service version header from.</param>
		/// <param name="defaultVersion">The default version to use if the header was not specified.</param>
		/// <returns>
		/// The <see cref="T:Microsoft.Data.OData.ODataVersion" /> retrieved from the DataServiceVersion header of the message.
		/// The default version if none is specified in the header.
		/// </returns>
		// Token: 0x06001695 RID: 5781 RVA: 0x00052588 File Offset: 0x00050788
		internal static ODataVersion GetDataServiceVersion(ODataMessage message, ODataVersion defaultVersion)
		{
			string header = message.GetHeader("DataServiceVersion");
			string text = header;
			if (!string.IsNullOrEmpty(text))
			{
				return ODataUtils.StringToODataVersion(text);
			}
			return defaultVersion;
		}

		/// <summary>
		/// Checks whether a payload kind is supported in a request or a response.
		/// </summary>
		/// <param name="payloadKind">The <see cref="T:Microsoft.Data.OData.ODataPayloadKind" /> to check.</param>
		/// <param name="inRequest">true if the check is for a request; false for a response.</param>
		/// <returns>true if the <paramref name="payloadKind" /> is valid in a request or response respectively based on <paramref name="inRequest" />.</returns>
		// Token: 0x06001696 RID: 5782 RVA: 0x000525B4 File Offset: 0x000507B4
		internal static bool IsPayloadKindSupported(ODataPayloadKind payloadKind, bool inRequest)
		{
			switch (payloadKind)
			{
			case ODataPayloadKind.Feed:
			case ODataPayloadKind.EntityReferenceLinks:
			case ODataPayloadKind.Collection:
			case ODataPayloadKind.ServiceDocument:
			case ODataPayloadKind.MetadataDocument:
			case ODataPayloadKind.Error:
				return !inRequest;
			case ODataPayloadKind.Entry:
			case ODataPayloadKind.Property:
			case ODataPayloadKind.EntityReferenceLink:
			case ODataPayloadKind.Value:
			case ODataPayloadKind.BinaryValue:
			case ODataPayloadKind.Batch:
				return true;
			case ODataPayloadKind.Parameter:
				return inRequest;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataUtilsInternal_IsPayloadKindSupported_UnreachableCodePath));
			}
		}

		/// <summary>
		/// Concats two enumerables.
		/// </summary>
		/// <typeparam name="T">Element type of the enumerable.</typeparam>
		/// <param name="enumerable1">Enumerable 1 to concat.</param>
		/// <param name="enumerable2">Enumerable 2 to concat.</param>
		/// <returns>Returns the combined enumerable.</returns>
		// Token: 0x06001697 RID: 5783 RVA: 0x00052618 File Offset: 0x00050818
		internal static IEnumerable<T> ConcatEnumerables<T>(IEnumerable<T> enumerable1, IEnumerable<T> enumerable2)
		{
			if (enumerable1 == null)
			{
				return enumerable2;
			}
			if (enumerable2 == null)
			{
				return enumerable1;
			}
			return enumerable1.Concat<T>(enumerable2);
		}

		/// <summary>
		/// Gets the selected properties from the given <paramref name="metadataDocumentUri" />.
		/// </summary>
		/// <param name="metadataDocumentUri">The <see cref="T:Microsoft.Data.OData.ODataMetadataDocumentUri" /> instance to get the selected properties node from.</param>
		/// <returns>The selected properties node instance.</returns>
		/// <remarks>This can be a property on <see cref="T:Microsoft.Data.OData.ODataMetadataDocumentUri" />. Having it as an extension method here so we don't have to do the null check at the call site.</remarks>
		// Token: 0x06001698 RID: 5784 RVA: 0x0005262B File Offset: 0x0005082B
		internal static SelectedPropertiesNode SelectedProperties(this ODataMetadataDocumentUri metadataDocumentUri)
		{
			if (metadataDocumentUri == null)
			{
				return SelectedPropertiesNode.Create(null);
			}
			return SelectedPropertiesNode.Create(metadataDocumentUri.SelectClause);
		}
	}
}
