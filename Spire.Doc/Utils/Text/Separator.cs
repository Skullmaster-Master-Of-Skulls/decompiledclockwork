using System;

namespace Spire.Utils.Text
{
	// Token: 0x0200008C RID: 140
	internal enum Separator
	{
		/// <summary>
		/// Is not a separator
		/// </summary>
		// Token: 0x04000926 RID: 2342
		None,
		/// <summary>
		/// Is a separator, but can not be the first char of a new line
		/// </summary>
		// Token: 0x04000927 RID: 2343
		Separator,
		/// <summary>
		/// Is a separator which can be the first char of a new line
		/// </summary>
		// Token: 0x04000928 RID: 2344
		LineBreakSeparator,
		/// <summary>
		/// Indicates that the character is an opening or initial quotation mark.
		/// </summary>
		// Token: 0x04000929 RID: 2345
		InitialQuotePunctuation,
		/// <summary>
		/// Letter, whoes code &gt; 0x7ff
		/// </summary>
		// Token: 0x0400092A RID: 2346
		G7FFLetter
	}
}
