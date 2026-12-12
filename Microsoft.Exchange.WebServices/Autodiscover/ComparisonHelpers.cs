using System;
using System.Collections;

namespace Microsoft.Exchange.WebServices.Autodiscover
{
	/// <summary>
	/// Represents a set of helper methods for performing string comparisons.
	/// </summary>
	// Token: 0x0200000D RID: 13
	internal static class ComparisonHelpers
	{
		/// <summary>
		/// Case insensitive check if the collection contains the string.
		/// </summary>
		/// <param name="collection">The collection of objects, only strings are checked</param>
		/// <param name="match">String to match</param>
		/// <returns>true, if match contained in the collection</returns>
		// Token: 0x0600003B RID: 59 RVA: 0x000028C8 File Offset: 0x000018C8
		internal static bool CaseInsensitiveContains(this ICollection collection, string match)
		{
			foreach (object obj in collection)
			{
				string text = obj as string;
				if (text != null && string.Compare(text, match, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
			return false;
		}
	}
}
