using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.quantizer
{
	// Token: 0x02000037 RID: 55
	public interface CBlkQuantDataSrcEnc : ForwWTDataProps
	{
		// Token: 0x060001D6 RID: 470
		CBlkWTData getNextCodeBlock(int c, CBlkWTData cblk);

		// Token: 0x060001D7 RID: 471
		CBlkWTData getNextInternCodeBlock(int c, CBlkWTData cblk);
	}
}
