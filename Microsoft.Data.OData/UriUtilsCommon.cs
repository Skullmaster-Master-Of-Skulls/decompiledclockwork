using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Uri utility methods.
	/// </summary>
	// Token: 0x02000248 RID: 584
	internal static class UriUtilsCommon
	{
		/// <summary>
		/// Returns the unescaped string representation of the Uri; if the Uri is absolute returns the absolute Uri otherwise the original string.
		/// </summary>
		/// <param name="uri">The Uri to convert to a string.</param>
		/// <returns>For absolute Uris the string representation of the absolute Uri; otherwise the Uri's original string.</returns>
		// Token: 0x060012B4 RID: 4788 RVA: 0x0004678A File Offset: 0x0004498A
		internal static string UriToString(Uri uri)
		{
			if (!uri.IsAbsoluteUri)
			{
				return uri.OriginalString;
			}
			return uri.AbsoluteUri;
		}
	}
}
