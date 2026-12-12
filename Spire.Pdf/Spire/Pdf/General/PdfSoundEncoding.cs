using System;

namespace Spire.Pdf.General
{
	/// <summary>
	/// The encoding format for the sample data.
	/// </summary>
	// Token: 0x02000E7D RID: 3709
	public enum PdfSoundEncoding
	{
		/// <summary>
		/// Unspecified or unsigned values in the range 0 to 2^B - 1.
		/// </summary>
		// Token: 0x04005A91 RID: 23185
		Raw,
		/// <summary>
		/// Twos-complement values.
		/// </summary>
		// Token: 0x04005A92 RID: 23186
		Signed,
		/// <summary>
		/// M-lawencoded samples.
		/// </summary>
		// Token: 0x04005A93 RID: 23187
		MuLaw,
		/// <summary>
		/// A-lawencoded samples.
		/// </summary>
		// Token: 0x04005A94 RID: 23188
		ALaw
	}
}
