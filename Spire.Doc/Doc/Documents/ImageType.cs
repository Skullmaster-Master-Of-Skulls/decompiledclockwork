using System;

namespace Spire.Doc.Documents
{
	/// <summary>
	/// Specifies the image type.
	/// </summary>
	// Token: 0x020004DD RID: 1245
	public enum ImageType
	{
		/// <summary>
		/// The is no image data.
		/// </summary>
		/// <dev>
		/// The spec says: "An error occurred during loading."
		/// I've seen this in some places, more likely it means "this blip record is unused".
		/// </dev>
		// Token: 0x0400330B RID: 13067
		NoImage,
		/// <summary>
		/// An unknown image type or image type that cannot be directly stored inside a Microsoft Word document.
		/// </summary>
		// Token: 0x0400330C RID: 13068
		Unknown,
		/// <summary>
		/// Windows Enhanced Metafile.
		/// </summary>
		// Token: 0x0400330D RID: 13069
		Emf,
		/// <summary>
		/// Macintosh PICT. An existing image will be preserved in a document, but inserting new
		/// PICT images into a document is not supported.
		/// </summary>
		// Token: 0x0400330E RID: 13070
		Pict,
		/// <summary>
		/// JPEG JFIF.
		/// </summary>
		// Token: 0x0400330F RID: 13071
		Jpeg,
		/// <summary>
		/// Portable Network Graphics.
		/// </summary>
		// Token: 0x04003310 RID: 13072
		Png,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04003311 RID: 13073
		Metafile,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04003312 RID: 13074
		Bitmap,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04003313 RID: 13075
		Xaml,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04003314 RID: 13076
		DrawingGroup,
		// Token: 0x04003315 RID: 13077
		Tiff
	}
}
