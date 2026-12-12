using System;

namespace Telerik.Web.UI.Editor.MarkdownSharp
{
	// Token: 0x02000B50 RID: 2896
	public class MarkdownOptions
	{
		/// <summary>
		/// when true, (most) bare plain URLs are auto-hyperlinked  
		/// WARNING: this is a significant deviation from the markdown spec
		/// </summary>
		// Token: 0x170023C7 RID: 9159
		// (get) Token: 0x06006CFC RID: 27900 RVA: 0x001949CD File Offset: 0x00192BCD
		// (set) Token: 0x06006CFD RID: 27901 RVA: 0x001949D5 File Offset: 0x00192BD5
		public bool AutoHyperlink { get; set; }

		/// <summary>
		/// when true, RETURN becomes a literal newline  
		/// WARNING: this is a significant deviation from the markdown spec
		/// </summary>
		// Token: 0x170023C8 RID: 9160
		// (get) Token: 0x06006CFE RID: 27902 RVA: 0x001949DE File Offset: 0x00192BDE
		// (set) Token: 0x06006CFF RID: 27903 RVA: 0x001949E6 File Offset: 0x00192BE6
		public bool AutoNewlines { get; set; }

		/// <summary>
		/// use "&gt;" for HTML output, or " /&gt;" for XHTML output
		/// </summary>
		// Token: 0x170023C9 RID: 9161
		// (get) Token: 0x06006D00 RID: 27904 RVA: 0x001949EF File Offset: 0x00192BEF
		// (set) Token: 0x06006D01 RID: 27905 RVA: 0x001949F7 File Offset: 0x00192BF7
		public string EmptyElementSuffix { get; set; }

		/// <summary>
		/// when true, problematic URL characters like [, ], (, and so forth will be encoded 
		/// WARNING: this is a significant deviation from the markdown spec
		/// </summary>
		// Token: 0x170023CA RID: 9162
		// (get) Token: 0x06006D02 RID: 27906 RVA: 0x00194A00 File Offset: 0x00192C00
		// (set) Token: 0x06006D03 RID: 27907 RVA: 0x00194A08 File Offset: 0x00192C08
		public bool EncodeProblemUrlCharacters { get; set; }

		/// <summary>
		/// when false, email addresses will never be auto-linked  
		/// WARNING: this is a significant deviation from the markdown spec
		/// </summary>
		// Token: 0x170023CB RID: 9163
		// (get) Token: 0x06006D04 RID: 27908 RVA: 0x00194A11 File Offset: 0x00192C11
		// (set) Token: 0x06006D05 RID: 27909 RVA: 0x00194A19 File Offset: 0x00192C19
		public bool LinkEmails { get; set; }

		/// <summary>
		/// when true, bold and italic require non-word characters on either side  
		/// WARNING: this is a significant deviation from the markdown spec
		/// </summary>
		// Token: 0x170023CC RID: 9164
		// (get) Token: 0x06006D06 RID: 27910 RVA: 0x00194A22 File Offset: 0x00192C22
		// (set) Token: 0x06006D07 RID: 27911 RVA: 0x00194A2A File Offset: 0x00192C2A
		public bool StrictBoldItalic { get; set; }
	}
}
