using System;

namespace Spire.Pdf.HtmlConverter
{
	/// <summary>
	/// Options of converting html to pdf
	/// </summary>
	// Token: 0x02000F3A RID: 3898
	public enum Clip
	{
		/// <summary>
		/// Not clip
		/// </summary>
		// Token: 0x04005F75 RID: 24437
		None,
		/// <summary>
		/// Clips width
		/// </summary>
		// Token: 0x04005F76 RID: 24438
		Width,
		/// <summary>
		/// Clips height
		/// </summary>
		// Token: 0x04005F77 RID: 24439
		Height,
		/// <summary>
		/// Clips width and height
		/// </summary>
		// Token: 0x04005F78 RID: 24440
		Both = 4
	}
}
