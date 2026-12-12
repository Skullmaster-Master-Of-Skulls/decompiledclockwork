using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Enumeration for classifying the different kinds of text content in ATOM metadata.
	/// </summary>
	// Token: 0x02000222 RID: 546
	public enum AtomTextConstructKind
	{
		/// <summary>Plain text.</summary>
		// Token: 0x04000639 RID: 1593
		Text,
		/// <summary>Html text.</summary>
		// Token: 0x0400063A RID: 1594
		Html,
		/// <summary>XHtml text.</summary>
		// Token: 0x0400063B RID: 1595
		Xhtml
	}
}
