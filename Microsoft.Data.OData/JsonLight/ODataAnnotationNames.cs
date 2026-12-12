using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Well known OData annotation names reserved for OData Lib.
	/// </summary>
	// Token: 0x0200013D RID: 317
	internal static class ODataAnnotationNames
	{
		/// <summary>
		/// Returns true if the <paramref name="annotationName" /> starts with "odata.", false otherwise.
		/// </summary>
		/// <param name="annotationName">The name of the annotation in question.</param>
		/// <returns>Returns true if the <paramref name="annotationName" /> starts with "odata.", false otherwise.</returns>
		// Token: 0x06000873 RID: 2163 RVA: 0x0001B788 File Offset: 0x00019988
		internal static bool IsODataAnnotationName(string annotationName)
		{
			return annotationName.StartsWith("odata.", StringComparison.Ordinal);
		}

		/// <summary>
		/// Returns true if the <paramref name="annotationName" /> starts with "odata." and is not one of the reserved odata annotation names; returns false otherwise.
		/// </summary>
		/// <param name="annotationName">The annotation name in question.</param>
		/// <returns>Returns true if the <paramref name="annotationName" /> starts with "odata." and is not one of the reserved odata annotation names; returns false otherwise.</returns>
		// Token: 0x06000874 RID: 2164 RVA: 0x0001B79B File Offset: 0x0001999B
		internal static bool IsUnknownODataAnnotationName(string annotationName)
		{
			return ODataAnnotationNames.IsODataAnnotationName(annotationName) && !ODataAnnotationNames.KnownODataAnnotationNames.Contains(annotationName);
		}

		/// <summary>
		/// Validates that the <paramref name="annotationName" /> is not a reserved OData instance annotation.
		/// </summary>
		/// <param name="annotationName">The instance annotation name to check.</param>
		// Token: 0x06000875 RID: 2165 RVA: 0x0001B7B5 File Offset: 0x000199B5
		internal static void ValidateIsCustomAnnotationName(string annotationName)
		{
			if (ODataAnnotationNames.KnownODataAnnotationNames.Contains(annotationName))
			{
				throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(annotationName));
			}
		}

		/// <summary>The OData Metadata annotation name.</summary>
		// Token: 0x04000334 RID: 820
		internal const string ODataMetadata = "odata.metadata";

		/// <summary>The OData 'null' annotation name.</summary>
		// Token: 0x04000335 RID: 821
		internal const string ODataNull = "odata.null";

		/// <summary>The OData Type annotation name.</summary>
		// Token: 0x04000336 RID: 822
		internal const string ODataType = "odata.type";

		/// <summary>The OData ID annotation name.</summary>
		// Token: 0x04000337 RID: 823
		internal const string ODataId = "odata.id";

		/// <summary>The OData etag annotation name.</summary>
		// Token: 0x04000338 RID: 824
		internal const string ODataETag = "odata.etag";

		/// <summary>The OData edit link annotation name.</summary>
		// Token: 0x04000339 RID: 825
		internal const string ODataEditLink = "odata.editLink";

		/// <summary>The OData read link annotation name.</summary>
		// Token: 0x0400033A RID: 826
		internal const string ODataReadLink = "odata.readLink";

		/// <summary>The OData media edit link annotation name.</summary>
		// Token: 0x0400033B RID: 827
		internal const string ODataMediaEditLink = "odata.mediaEditLink";

		/// <summary>The OData media read link annotation name.</summary>
		// Token: 0x0400033C RID: 828
		internal const string ODataMediaReadLink = "odata.mediaReadLink";

		/// <summary>The OData media content type annotation name.</summary>
		// Token: 0x0400033D RID: 829
		internal const string ODataMediaContentType = "odata.mediaContentType";

		/// <summary>The OData media etag annotation name.</summary>
		// Token: 0x0400033E RID: 830
		internal const string ODataMediaETag = "odata.mediaETag";

		/// <summary>The 'odata.count' annotation name.</summary>
		// Token: 0x0400033F RID: 831
		internal const string ODataCount = "odata.count";

		/// <summary>The 'odata.nextLink' annotation name.</summary>
		// Token: 0x04000340 RID: 832
		internal const string ODataNextLink = "odata.nextLink";

		/// <summary>The 'odata.navigationLinkUrl' annotation name.</summary>
		// Token: 0x04000341 RID: 833
		internal const string ODataNavigationLinkUrl = "odata.navigationLinkUrl";

		/// <summary>The 'odata.bind' annotation name.</summary>
		// Token: 0x04000342 RID: 834
		internal const string ODataBind = "odata.bind";

		/// <summary>The 'odata.associationLinkUrl' annotation name.</summary>
		// Token: 0x04000343 RID: 835
		internal const string ODataAssociationLinkUrl = "odata.associationLinkUrl";

		/// <summary>The 'odata.annotationGroup' annotation name.</summary>
		// Token: 0x04000344 RID: 836
		internal const string ODataAnnotationGroup = "odata.annotationGroup";

		/// <summary>The 'odata.annotationGroupReference' annotation name.</summary>
		// Token: 0x04000345 RID: 837
		internal const string ODataAnnotationGroupReference = "odata.annotationGroupReference";

		/// <summary>The 'odata.error' annotation name.</summary>
		// Token: 0x04000346 RID: 838
		internal const string ODataError = "odata.error";

		/// <summary>The 'odata.deltaLink' annotation name.</summary>
		// Token: 0x04000347 RID: 839
		internal const string ODataDeltaLink = "odata.deltaLink";

		/// <summary>
		/// Hash set of known odata annotation names that have special meanings to OData Lib.
		/// </summary>
		// Token: 0x04000348 RID: 840
		internal static readonly HashSet<string> KnownODataAnnotationNames = new HashSet<string>(new string[]
		{
			"odata.metadata", "odata.null", "odata.type", "odata.id", "odata.etag", "odata.editLink", "odata.readLink", "odata.mediaEditLink", "odata.mediaReadLink", "odata.mediaContentType",
			"odata.mediaETag", "odata.count", "odata.nextLink", "odata.bind", "odata.associationLinkUrl", "odata.navigationLinkUrl", "odata.annotationGroup", "odata.annotationGroupReference", "odata.error", "odata.deltaLink"
		}, StringComparer.Ordinal);
	}
}
