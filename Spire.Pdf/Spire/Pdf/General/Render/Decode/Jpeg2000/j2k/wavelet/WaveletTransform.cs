using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet
{
	// Token: 0x02000D0F RID: 3343
	public interface WaveletTransform : ImgData
	{
		// Token: 0x0600651D RID: 25885
		bool isReversible(int t, int c);

		// Token: 0x0600651E RID: 25886
		int getImplementationType(int c);
	}
}
