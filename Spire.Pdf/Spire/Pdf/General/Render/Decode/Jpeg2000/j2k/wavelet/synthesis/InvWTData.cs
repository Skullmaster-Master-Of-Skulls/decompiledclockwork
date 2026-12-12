using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis
{
	// Token: 0x02000D1B RID: 3355
	public interface InvWTData : MultiResImgData
	{
		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06006598 RID: 26008
		int CbULX { get; }

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06006599 RID: 26009
		int CbULY { get; }

		// Token: 0x0600659A RID: 26010
		SubbandSyn getSynSubbandTree(int t, int c);
	}
}
