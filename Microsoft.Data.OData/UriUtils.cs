using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Uri utility methods.
	/// </summary>
	// Token: 0x02000296 RID: 662
	internal static class UriUtils
	{
		/// <summary>
		/// Returns an absolute URI constructed from the specified base URI and a relative URI
		/// </summary>
		/// <param name="baseUri">The base URI to use.</param>
		/// <param name="relativeUri">The relative URI to use.</param>
		/// <returns>The absolute URI as a result of combining the base URI with the relative URI.</returns>
		// Token: 0x06001653 RID: 5715 RVA: 0x00051AF6 File Offset: 0x0004FCF6
		internal static Uri UriToAbsoluteUri(Uri baseUri, Uri relativeUri)
		{
			return new Uri(baseUri, relativeUri);
		}

		/// <summary>
		/// A method to ensure that the original string of a relative URI is escaped.
		/// </summary>
		/// <param name="uri">The relative <see cref="T:System.Uri" /> to escape.</param>
		/// <returns>A relative URI instance with guaranteed escaped original string.</returns>
		// Token: 0x06001654 RID: 5716 RVA: 0x00051B00 File Offset: 0x0004FD00
		internal static Uri EnsureEscapedRelativeUri(Uri uri)
		{
			string components = uri.GetComponents(UriComponents.SerializationInfoString, UriFormat.UriEscaped);
			if (string.CompareOrdinal(uri.OriginalString, components) == 0)
			{
				return uri;
			}
			return new Uri(components, UriKind.Relative);
		}

		/// <summary>
		/// Gets the escaped metadata reference property name.
		/// </summary>
		/// <param name="fragmentString">The metadata reference property name in question.</param>
		/// <returns>The Uri escaped metadata reference property name.</returns>
		// Token: 0x06001655 RID: 5717 RVA: 0x00051B31 File Offset: 0x0004FD31
		internal static string EnsureEscapedFragment(string fragmentString)
		{
			return new Uri(UriUtils.ExampleMetadataAbsoluteUri, fragmentString).Fragment;
		}

		/// <summary>
		/// An absolute Uri to use as the base Uri for escaping a Uri fragment.
		/// </summary>
		// Token: 0x040008CD RID: 2253
		private static Uri ExampleMetadataAbsoluteUri = new Uri("http://www.example.com/$metadata", UriKind.Absolute);
	}
}
