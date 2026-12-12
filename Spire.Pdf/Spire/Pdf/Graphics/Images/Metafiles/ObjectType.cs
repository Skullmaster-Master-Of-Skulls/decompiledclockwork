using System;

namespace Spire.Pdf.Graphics.Images.Metafiles
{
	// Token: 0x02000E41 RID: 3649
	internal enum ObjectType
	{
		/// <summary>
		/// Invalid object type.
		/// </summary>
		// Token: 0x04005720 RID: 22304
		Invalid,
		/// <summary>
		/// Brush object.
		/// </summary>
		// Token: 0x04005721 RID: 22305
		Brush = 256,
		/// <summary>
		/// Pen object.
		/// </summary>
		// Token: 0x04005722 RID: 22306
		Pen = 512,
		/// <summary>
		/// Path object.
		/// </summary>
		// Token: 0x04005723 RID: 22307
		Path = 768,
		/// <summary>
		/// Region object.
		/// </summary>
		// Token: 0x04005724 RID: 22308
		Region = 1024,
		/// <summary>
		/// Image object.
		/// </summary>
		// Token: 0x04005725 RID: 22309
		Image = 1280,
		/// <summary>
		/// Font object.
		/// </summary>
		// Token: 0x04005726 RID: 22310
		Font = 1536,
		/// <summary>
		/// String format object.
		/// </summary>
		// Token: 0x04005727 RID: 22311
		StringFormat = 1792,
		/// <summary>
		/// Image attributes object.
		/// </summary>
		// Token: 0x04005728 RID: 22312
		ImageAttributes = 2048,
		/// <summary>
		/// Custom line cap object.
		/// </summary>
		// Token: 0x04005729 RID: 22313
		CustomLineCap = 2304
	}
}
