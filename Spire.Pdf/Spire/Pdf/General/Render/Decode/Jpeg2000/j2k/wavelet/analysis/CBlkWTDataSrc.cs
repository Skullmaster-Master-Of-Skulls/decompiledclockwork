using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis
{
	// Token: 0x02000D10 RID: 3344
	public interface CBlkWTDataSrc : ForwWTDataProps
	{
		// Token: 0x0600651F RID: 25887
		int getFixedPoint(int c);

		// Token: 0x06006520 RID: 25888
		int getDataType(int t, int c);

		// Token: 0x06006521 RID: 25889
		CBlkWTData getNextCodeBlock(int c, CBlkWTData cblk);

		// Token: 0x06006522 RID: 25890
		CBlkWTData getNextInternCodeBlock(int c, CBlkWTData cblk);
	}
}
