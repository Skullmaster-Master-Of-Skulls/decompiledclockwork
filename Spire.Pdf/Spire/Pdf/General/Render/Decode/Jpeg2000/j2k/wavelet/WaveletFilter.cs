using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet
{
	// Token: 0x02000D0B RID: 3339
	public interface WaveletFilter
	{
		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x060064F2 RID: 25842
		int AnLowNegSupport { get; }

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x060064F3 RID: 25843
		int AnLowPosSupport { get; }

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x060064F4 RID: 25844
		int AnHighNegSupport { get; }

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x060064F5 RID: 25845
		int AnHighPosSupport { get; }

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x060064F6 RID: 25846
		int SynLowNegSupport { get; }

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x060064F7 RID: 25847
		int SynLowPosSupport { get; }

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x060064F8 RID: 25848
		int SynHighNegSupport { get; }

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x060064F9 RID: 25849
		int SynHighPosSupport { get; }

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x060064FA RID: 25850
		int ImplType { get; }

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x060064FB RID: 25851
		int DataType { get; }

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x060064FC RID: 25852
		bool Reversible { get; }

		// Token: 0x060064FD RID: 25853
		bool isSameAsFullWT(int tailOvrlp, int headOvrlp, int inLen);
	}
}
