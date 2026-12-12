using System;

namespace Telerik.Web.UI
{
	// Token: 0x020011EE RID: 4590
	[Flags]
	public enum WordIgnoreOptions
	{
		// Token: 0x040031DC RID: 12764
		None = 0,
		/// <summary>
		/// Specifies whether or not to check words in CAPITALS (e.g. 'UNESCO')
		/// </summary>
		// Token: 0x040031DD RID: 12765
		UPPERCASE = 1,
		/// <summary>
		/// Specifies whether or not to check words in Capitals (e.g. 'Washington')
		/// </summary>
		// Token: 0x040031DE RID: 12766
		WordsWithCapitalLetters = 2,
		/// <summary>
		/// Specifies whether or not to count repeating words as errors (e.g. 'very very')
		/// </summary>
		// Token: 0x040031DF RID: 12767
		RepeatedWords = 4,
		/// <summary>
		/// Specifies whether or not to check words containing numbers (e.g. 'l8r')
		/// </summary>
		// Token: 0x040031E0 RID: 12768
		WordsWithNumbers = 8
	}
}
