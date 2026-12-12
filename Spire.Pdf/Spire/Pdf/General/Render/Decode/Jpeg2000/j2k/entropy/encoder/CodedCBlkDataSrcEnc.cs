using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.encoder
{
	// Token: 0x02000D2A RID: 3370
	public interface CodedCBlkDataSrcEnc : ForwWTDataProps
	{
		// Token: 0x0600660F RID: 26127
		CBlkRateDistStats getNextCodeBlock(int c, CBlkRateDistStats ccb);

		// Token: 0x06006610 RID: 26128
		int getPPX(int t, int c, int r);

		// Token: 0x06006611 RID: 26129
		int getPPY(int t, int c, int r);

		// Token: 0x06006612 RID: 26130
		bool precinctPartitionUsed(int c, int t);
	}
}
