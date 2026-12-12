using System;
using System.IO;

namespace System.Web.Instrumentation
{
	/// <summary>Provides information about the current position in the page execution cycle.</summary>
	// Token: 0x020001B2 RID: 434
	public class PageExecutionContext
	{
		/// <summary>Gets a flag that indicates whether the block contains literal content that should be deeply scanned for selection mapping purposes.</summary>
		/// <returns>
		///     <see langword="true" /> if the block contains literal content that should be deeply scanned for selection mapping purposes; otherwise, <see langword="false" />;</returns>
		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x0600166D RID: 5741 RVA: 0x00047423 File Offset: 0x00045623
		// (set) Token: 0x0600166E RID: 5742 RVA: 0x0004742B File Offset: 0x0004562B
		public bool IsLiteral { get; set; }

		/// <summary>Gets or sets the length, in characters, of the block.</summary>
		/// <returns>The length, in characters, of the block.</returns>
		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x0600166F RID: 5743 RVA: 0x00047434 File Offset: 0x00045634
		// (set) Token: 0x06001670 RID: 5744 RVA: 0x0004743C File Offset: 0x0004563C
		public int Length { get; set; }

		/// <summary>Gets or sets the zero-based start position of the block from the start of the rendered document.</summary>
		/// <returns>The zero-based start position of the block from the start of the rendered document</returns>
		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001671 RID: 5745 RVA: 0x00047445 File Offset: 0x00045645
		// (set) Token: 0x06001672 RID: 5746 RVA: 0x0004744D File Offset: 0x0004564D
		public int StartPosition { get; set; }

		/// <summary>Gets or sets the text writer that is used to render the document. </summary>
		/// <returns>The text writer that is used to render the document.</returns>
		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001673 RID: 5747 RVA: 0x00047456 File Offset: 0x00045656
		// (set) Token: 0x06001674 RID: 5748 RVA: 0x0004745E File Offset: 0x0004565E
		public TextWriter TextWriter { get; set; }

		/// <summary>Gets or sets the virtual path of the source file.</summary>
		/// <returns>The virtual path of the source file.</returns>
		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001675 RID: 5749 RVA: 0x00047467 File Offset: 0x00045667
		// (set) Token: 0x06001676 RID: 5750 RVA: 0x0004746F File Offset: 0x0004566F
		public string VirtualPath { get; set; }
	}
}
