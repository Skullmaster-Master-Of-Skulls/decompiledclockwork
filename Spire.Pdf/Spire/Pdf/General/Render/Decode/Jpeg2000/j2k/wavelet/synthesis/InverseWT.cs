using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis
{
	// Token: 0x02000E54 RID: 3668
	public abstract class InverseWT : InvWTAdapter, BlkImgDataSrc
	{
		// Token: 0x06006CE1 RID: 27873 RVA: 0x00586C0C File Offset: 0x00585C0C
		public InverseWT(MultiResImgData src, DecoderSpecs decSpec)
			: base(src, decSpec)
		{
		}

		// Token: 0x06006CE2 RID: 27874 RVA: 0x00586C24 File Offset: 0x00585C24
		public static InverseWT createInstance(CBlkWTDataSrcDec src, DecoderSpecs decSpec)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return new InvWTFull(src, decSpec);
		}

		// Token: 0x06006CE3 RID: 27875
		public abstract int getFixedPoint(int param1);

		// Token: 0x06006CE4 RID: 27876
		public abstract DataBlk getInternCompData(DataBlk param1, int param2);

		// Token: 0x06006CE5 RID: 27877
		public abstract DataBlk getCompData(DataBlk param1, int param2);
	}
}
