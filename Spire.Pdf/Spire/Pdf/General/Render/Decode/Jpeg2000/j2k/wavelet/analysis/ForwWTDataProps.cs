using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis
{
	// Token: 0x02000038 RID: 56
	public interface ForwWTDataProps : ImgData
	{
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001D8 RID: 472
		int CbULX { get; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001D9 RID: 473
		int CbULY { get; }

		// Token: 0x060001DA RID: 474
		bool isReversible(int t, int c);

		// Token: 0x060001DB RID: 475
		SubbandAn getAnSubbandTree(int t, int c);
	}
}
