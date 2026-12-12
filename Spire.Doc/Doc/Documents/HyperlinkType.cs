using System;

namespace Spire.Doc.Documents
{
	/// <summary>
	/// Specifies type of the link. 
	/// </summary>
	// Token: 0x020004B0 RID: 1200
	public enum HyperlinkType
	{
		/// <summary>
		/// No links. 
		/// </summary>
		// Token: 0x040030F7 RID: 12535
		None,
		/// <summary>
		/// Links to another file. 
		/// </summary>
		// Token: 0x040030F8 RID: 12536
		FileLink,
		/// <summary>
		/// Links to a web page. 
		/// </summary>
		// Token: 0x040030F9 RID: 12537
		WebLink,
		/// <summary>
		/// Link to e-mail.
		/// </summary>
		// Token: 0x040030FA RID: 12538
		EMailLink,
		/// <summary>
		/// Bookmark link.
		/// </summary>
		// Token: 0x040030FB RID: 12539
		Bookmark
	}
}
