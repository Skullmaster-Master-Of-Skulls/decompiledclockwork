using System;

namespace Spire.Pdf
{
	/// <summary>
	/// Represents mode of document displaying.
	/// </summary>
	// Token: 0x02000DD8 RID: 3544
	public enum PdfPageMode
	{
		/// <summary>
		/// Default value. Neither document outline nor thumbnail images visible.
		/// </summary>
		// Token: 0x04005375 RID: 21365
		UseNone,
		/// <summary>
		/// Document outline visible.
		/// </summary>
		// Token: 0x04005376 RID: 21366
		UseOutlines,
		/// <summary>
		/// Thumbnail images visible.
		/// </summary>
		// Token: 0x04005377 RID: 21367
		UseThumbs,
		/// <summary>
		/// Full-screen mode, with no menu bar, window
		/// controls, or any other window visible.
		/// </summary>
		// Token: 0x04005378 RID: 21368
		FullScreen,
		/// <summary>
		/// Optional content group panel visible.
		/// </summary>
		// Token: 0x04005379 RID: 21369
		UseOC,
		/// <summary>
		/// Attachments are visible.
		/// </summary>
		// Token: 0x0400537A RID: 21370
		UseAttachments
	}
}
