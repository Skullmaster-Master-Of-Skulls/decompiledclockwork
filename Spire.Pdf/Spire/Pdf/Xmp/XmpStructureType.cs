using System;

namespace Spire.Pdf.Xmp
{
	/// <summary>
	/// Enumerates types of the xmp structure.
	/// </summary>
	// Token: 0x02000187 RID: 391
	public enum XmpStructureType
	{
		/// <summary>
		/// A structure containing dimensions for a drawn object.
		/// </summary>
		// Token: 0x04000B66 RID: 2918
		Dimensions,
		/// <summary>
		/// A structure containing the characteristics of a font used in a document.
		/// </summary>
		// Token: 0x04000B67 RID: 2919
		Font,
		/// <summary>
		/// A structure containing the characteristics of a Coloring (swatch) used in a document.
		/// </summary>
		// Token: 0x04000B68 RID: 2920
		Colorant,
		/// <summary>
		/// A thumbnail image for a file.
		/// </summary>
		// Token: 0x04000B69 RID: 2921
		Thumbnail,
		/// <summary>
		/// Job structure.
		/// </summary>
		// Token: 0x04000B6A RID: 2922
		Job
	}
}
