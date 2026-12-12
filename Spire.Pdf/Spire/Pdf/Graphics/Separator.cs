using System;

namespace Spire.Pdf.Graphics
{
	// Token: 0x02000EEB RID: 3819
	internal enum Separator
	{
		/// <summary>
		/// Is not a separator
		/// </summary>
		// Token: 0x04005D6F RID: 23919
		None,
		/// <summary>
		/// Is a separator, but can not be the first char of a new line
		/// </summary>
		// Token: 0x04005D70 RID: 23920
		Separator,
		/// <summary>
		/// Is a separator which can be the first char of a new line
		/// </summary>
		// Token: 0x04005D71 RID: 23921
		LineBreakSeparator,
		/// <summary>
		/// Indicates that the character is an opening or initial quotation mark.
		/// </summary>
		// Token: 0x04005D72 RID: 23922
		InitialQuotePunctuation,
		/// <summary>
		/// Letter, whoes code &gt; 0x7ff
		/// </summary>
		// Token: 0x04005D73 RID: 23923
		G7FFLetter
	}
}
