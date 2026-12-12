using System;

namespace Spire.Doc
{
	/// <summary>
	/// Specifies view mode in Microsoft word.
	/// </summary>
	// Token: 0x020000AB RID: 171
	public enum DocumentViewType
	{
		/// <summary>
		/// Specifies that the document will be rendered in the default view of the application.
		/// </summary>
		// Token: 0x04000A66 RID: 2662
		None,
		/// <summary>
		/// Everything that will appear in the printed document appears on the screen.
		/// </summary>
		// Token: 0x04000A67 RID: 2663
		PrintLayout,
		/// <summary>
		/// Shows the headings and subheadings in the word document.
		/// </summary>
		// Token: 0x04000A68 RID: 2664
		OutlineLayout = 3,
		/// <summary>
		/// Document appears with a dotted line separating the pages and/or document sections.
		/// Columns, drawings, headers/footers, footnotes/endnotes, and comments do not appear. 
		/// </summary>
		// Token: 0x04000A69 RID: 2665
		NormalLayout,
		/// <summary>
		/// Designed to show the word document will look as a web page.
		/// </summary>
		// Token: 0x04000A6A RID: 2666
		WebLayout
	}
}
