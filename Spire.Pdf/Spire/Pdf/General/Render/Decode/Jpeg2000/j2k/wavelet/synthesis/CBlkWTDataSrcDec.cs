using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis
{
	// Token: 0x02000E23 RID: 3619
	public interface CBlkWTDataSrcDec : InvWTData
	{
		// Token: 0x06006B87 RID: 27527
		int getNomRangeBits(int c);

		// Token: 0x06006B88 RID: 27528
		int getFixedPoint(int c);

		// Token: 0x06006B89 RID: 27529
		DataBlk getCodeBlock(int c, int m, int n, SubbandSyn sb, DataBlk cblk);

		// Token: 0x06006B8A RID: 27530
		DataBlk getInternCodeBlock(int c, int m, int n, SubbandSyn sb, DataBlk cblk);
	}
}
