using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the containment mode for Contains search filters.
	/// </summary>
	// Token: 0x020001F4 RID: 500
	public enum ContainmentMode
	{
		/// <summary>
		/// The comparison is between the full string and the constant. The property value and the supplied constant are precisely the same.
		/// </summary>
		// Token: 0x04000D7B RID: 3451
		FullString,
		/// <summary>
		/// The comparison is between the string prefix and the constant.
		/// </summary>
		// Token: 0x04000D7C RID: 3452
		Prefixed,
		/// <summary>
		/// The comparison is between a substring of the string and the constant.
		/// </summary>
		// Token: 0x04000D7D RID: 3453
		Substring,
		/// <summary>
		/// The comparison is between a prefix on individual words in the string and the constant.
		/// </summary>
		// Token: 0x04000D7E RID: 3454
		PrefixOnWords,
		/// <summary>
		/// The comparison is between an exact phrase in the string and the constant.
		/// </summary>
		// Token: 0x04000D7F RID: 3455
		ExactPhrase
	}
}
