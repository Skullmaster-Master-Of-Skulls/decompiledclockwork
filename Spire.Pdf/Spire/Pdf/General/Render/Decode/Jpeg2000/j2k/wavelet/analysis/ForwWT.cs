using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis
{
	// Token: 0x02000D0E RID: 3342
	public interface ForwWT : WaveletTransform, ForwWTDataProps
	{
		// Token: 0x06006519 RID: 25881
		AnWTFilter[] getHorAnWaveletFilters(int t, int c);

		// Token: 0x0600651A RID: 25882
		AnWTFilter[] getVertAnWaveletFilters(int t, int c);

		// Token: 0x0600651B RID: 25883
		int getDecompLevels(int t, int c);

		// Token: 0x0600651C RID: 25884
		int getDecomp(int t, int c);
	}
}
