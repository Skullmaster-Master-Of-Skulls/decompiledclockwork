using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.dequantizer
{
	// Token: 0x02000D1F RID: 3359
	public interface CBlkQuantDataSrcDec : InvWTData
	{
		// Token: 0x060065C4 RID: 26052
		DataBlk getCodeBlock(int c, int m, int n, SubbandSyn sb, DataBlk cblk);

		// Token: 0x060065C5 RID: 26053
		DataBlk getInternCodeBlock(int c, int m, int n, SubbandSyn sb, DataBlk cblk);
	}
}
