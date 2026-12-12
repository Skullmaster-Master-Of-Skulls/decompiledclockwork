using System;

namespace Spire.Doc
{
	/// <summary>
	/// Specifies zooming type in Microsoft Word.
	/// </summary>
	// Token: 0x020000AC RID: 172
	public enum ZoomType
	{
		/// <summary>
		/// Indicates to use the explicit zoom percentage. 
		/// </summary>
		// Token: 0x04000A6C RID: 2668
		None,
		/// <summary>
		/// Zoom percentage is automatically recalculated to fit one full page. 
		/// </summary>
		// Token: 0x04000A6D RID: 2669
		FullPage,
		/// <summary>
		/// Zoom percentage is automatically recalculated to fit page width. 
		/// </summary>
		// Token: 0x04000A6E RID: 2670
		PageWidth,
		/// <summary>
		/// Zoom percentage is automatically recalculated to fit text. 
		/// </summary>
		// Token: 0x04000A6F RID: 2671
		TextFit
	}
}
