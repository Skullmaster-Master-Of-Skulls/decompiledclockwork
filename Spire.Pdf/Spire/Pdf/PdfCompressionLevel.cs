using System;

namespace Spire.Pdf
{
	/// <summary>
	/// Defines data compression level.
	/// </summary>
	// Token: 0x02000E03 RID: 3587
	public enum PdfCompressionLevel
	{
		/// <summary>
		/// Pack without compression.
		/// </summary>
		// Token: 0x040054C7 RID: 21703
		None,
		/// <summary>
		/// Use high speed compression, reduce of data size is low.
		/// </summary>
		// Token: 0x040054C8 RID: 21704
		BestSpeed,
		/// <summary>
		/// Something middle between normal and BestSpeed compressions.
		/// </summary>
		// Token: 0x040054C9 RID: 21705
		BelowNormal = 3,
		/// <summary>
		/// Use normal compression, middle between speed and size.
		/// </summary>
		// Token: 0x040054CA RID: 21706
		Normal = 5,
		/// <summary>
		/// Pack better but require a little more time.
		/// </summary>
		// Token: 0x040054CB RID: 21707
		AboveNormal = 7,
		/// <summary>
		/// Use best compression, slow enough.
		/// </summary>
		// Token: 0x040054CC RID: 21708
		Best = 9
	}
}
