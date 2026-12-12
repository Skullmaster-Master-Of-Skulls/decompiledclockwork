using System;

namespace Spire.Doc
{
	/// <summary>
	/// Specifies FootnoteRestartIndex.
	/// </summary>
	// Token: 0x020000BF RID: 191
	public enum FootnoteRestartRule
	{
		/// <summary>
		/// Numbering continuous throughout the document. 
		/// </summary>
		// Token: 0x04000AE4 RID: 2788
		DoNotRestart,
		/// <summary>
		/// Numbering restarts at each section.
		/// </summary>
		// Token: 0x04000AE5 RID: 2789
		RestartSection,
		/// <summary>
		/// Numbering restarts at each page.
		/// </summary>
		// Token: 0x04000AE6 RID: 2790
		RestartPage,
		/// <summary>
		/// Equals <see cref="!:Continuous" />.
		/// </summary>
		// Token: 0x04000AE7 RID: 2791
		Default = 0
	}
}
