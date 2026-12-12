using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Helper methods related to the ATOM Format
	/// </summary>
	// Token: 0x02000283 RID: 643
	internal static class AtomUtils
	{
		/// <summary>
		/// Creates the value for the navigation property's link relation attribute.
		/// </summary>
		/// <param name="navigationLink">The link representing the navigation property for which the relation value is created.</param>
		/// <returns>The relation attribute value for the navigation property's link relation.</returns>
		// Token: 0x06001562 RID: 5474 RVA: 0x0004E750 File Offset: 0x0004C950
		internal static string ComputeODataNavigationLinkRelation(ODataNavigationLink navigationLink)
		{
			return string.Join("/", new string[] { "http://schemas.microsoft.com/ado/2007/08/dataservices", "related", navigationLink.Name });
		}

		/// <summary>
		/// Creates the value for the navigation property's type attribute.
		/// </summary>
		/// <param name="navigationLink">The link representing the navigation property for which the type value is created.</param>
		/// <returns>The type attribute value for the navigation property.</returns>
		// Token: 0x06001563 RID: 5475 RVA: 0x0004E788 File Offset: 0x0004C988
		internal static string ComputeODataNavigationLinkType(ODataNavigationLink navigationLink)
		{
			if (!navigationLink.IsCollection.Value)
			{
				return "application/atom+xml;type=entry";
			}
			return "application/atom+xml;type=feed";
		}

		/// <summary>
		/// Creates the value for the navigation property's association link relation attribute.
		/// </summary>
		/// <param name="associationLink">The link representing the navigation property's association for which the relation value is created.</param>
		/// <returns>The relation attribute value for the navigation property's association link relation.</returns>
		// Token: 0x06001564 RID: 5476 RVA: 0x0004E7B0 File Offset: 0x0004C9B0
		internal static string ComputeODataAssociationLinkRelation(ODataAssociationLink associationLink)
		{
			return string.Join("/", new string[] { "http://schemas.microsoft.com/ado/2007/08/dataservices", "relatedlinks", associationLink.Name });
		}

		/// <summary>
		/// Creates the value for the stream property's link relation attribute.
		/// </summary>
		/// <param name="streamProperty">The stream property to create the relation for.</param>
		/// <param name="forEditLink">'true' if the relation is computed for an edit link; otherwise 'false'.</param>
		/// <returns>The relation attribute value for the stream property's link relation.</returns>
		// Token: 0x06001565 RID: 5477 RVA: 0x0004E7E8 File Offset: 0x0004C9E8
		internal static string ComputeStreamPropertyRelation(ODataProperty streamProperty, bool forEditLink)
		{
			string text = (forEditLink ? "edit-media" : "mediaresource");
			return string.Join("/", new string[] { "http://schemas.microsoft.com/ado/2007/08/dataservices", text, streamProperty.Name });
		}

		/// <summary>
		/// Unescape the <paramref name="relation" /> attribute value for ATOM link element.
		/// </summary>
		/// <param name="relation">ATOM link relation attribute value.</param>
		/// <returns>
		/// The unescaped relation attribute string if it's a valid URI.
		/// null if relation attribute is not a valid URI.
		/// </returns>
		// Token: 0x06001566 RID: 5478 RVA: 0x0004E82C File Offset: 0x0004CA2C
		internal static string UnescapeAtomLinkRelationAttribute(string relation)
		{
			Uri uri;
			if (!string.IsNullOrEmpty(relation) && Uri.TryCreate(relation, UriKind.RelativeOrAbsolute, out uri) && uri.IsAbsoluteUri)
			{
				return uri.GetComponents(UriComponents.AbsoluteUri, UriFormat.SafeUnescaped);
			}
			return null;
		}

		/// <summary>
		/// Return name following the specified <paramref name="namespacePrefix" /> in the <paramref name="relation" />.
		/// </summary>
		/// <param name="relation">ATOM link relation attribute value, unescaped parsed URI string.</param>
		/// <param name="namespacePrefix">Value which the rel attribute should start with.</param>
		/// <returns>
		/// The name if the <paramref name="relation" /> starts with the given <paramref name="namespacePrefix" />.
		/// If the <paramref name="relation" /> value does not start with the <paramref name="namespacePrefix" /> a null value is returned.
		/// </returns>
		// Token: 0x06001567 RID: 5479 RVA: 0x0004E85F File Offset: 0x0004CA5F
		internal static string GetNameFromAtomLinkRelationAttribute(string relation, string namespacePrefix)
		{
			if (relation != null && relation.StartsWith(namespacePrefix, StringComparison.Ordinal))
			{
				return relation.Substring(namespacePrefix.Length);
			}
			return null;
		}

		/// <summary>
		/// Determines whether the type of a navigation link has one of the expected standard values.
		/// </summary>
		/// <param name="navigationLinkType">The navigation link type to check.</param>
		/// <param name="hasEntryType">true if the navigation link type has a 'type' parameter with the value 'entry'; otherwise false.</param>
		/// <param name="hasFeedType">true if the navigation link type has a 'type' parameter with the value 'feed'; otherwise false.</param>
		/// <returns>true if the navigation link type is the expected application/atom+xml; otherwise false.</returns>
		// Token: 0x06001568 RID: 5480 RVA: 0x0004E87C File Offset: 0x0004CA7C
		internal static bool IsExactNavigationLinkTypeMatch(string navigationLinkType, out bool hasEntryType, out bool hasFeedType)
		{
			hasEntryType = false;
			hasFeedType = false;
			if (!navigationLinkType.StartsWith("application/atom+xml", StringComparison.Ordinal))
			{
				return false;
			}
			int length = navigationLinkType.Length;
			int num = length;
			switch (num)
			{
			case 20:
				return true;
			case 21:
				return navigationLinkType[length - 1] == ';';
			default:
				switch (num)
				{
				case 30:
					hasFeedType = string.Compare(";type=feed", 0, navigationLinkType, 20, ";type=feed".Length, StringComparison.Ordinal) == 0;
					return hasFeedType;
				case 31:
					hasEntryType = string.Compare(";type=entry", 0, navigationLinkType, 20, ";type=entry".Length, StringComparison.Ordinal) == 0;
					return hasEntryType;
				default:
					return false;
				}
				break;
			}
		}

		/// <summary>The length of the media type for ATOM payloads (application/atom+xml).</summary>
		// Token: 0x040007CC RID: 1996
		private const int MimeApplicationAtomXmlLength = 20;

		/// <summary>The length of the media type for ATOM payloads when terminated by a ';' (application/atom+xml;).</summary>
		// Token: 0x040007CD RID: 1997
		private const int MimeApplicationAtomXmlLengthWithSemicolon = 21;

		/// <summary>The length of the media type for links referencing a single entry (application/atom+xml;type=entry).</summary>
		// Token: 0x040007CE RID: 1998
		private const int MimeApplicationAtomXmlTypeEntryLength = 31;

		/// <summary>The length of the media type for links referencing a collection of entries (application/atom+xml;type=feed).</summary>
		// Token: 0x040007CF RID: 1999
		private const int MimeApplicationAtomXmlTypeFeedLength = 30;

		/// <summary>Parameter string for the media type for links referencing a single entry.</summary>
		// Token: 0x040007D0 RID: 2000
		private const string MimeApplicationAtomXmlTypeEntryParameter = ";type=entry";

		/// <summary>Parameter string for the media type for links referencing a collection of entries.</summary>
		// Token: 0x040007D1 RID: 2001
		private const string MimeApplicationAtomXmlTypeFeedParameter = ";type=feed";
	}
}
