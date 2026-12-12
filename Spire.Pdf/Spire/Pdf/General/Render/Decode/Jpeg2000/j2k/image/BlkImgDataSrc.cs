using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image
{
	// Token: 0x02000135 RID: 309
	public interface BlkImgDataSrc : ImgData
	{
		// Token: 0x060009D7 RID: 2519
		int getFixedPoint(int c);

		// Token: 0x060009D8 RID: 2520
		DataBlk getInternCompData(DataBlk blk, int c);

		// Token: 0x060009D9 RID: 2521
		DataBlk getCompData(DataBlk blk, int c);
	}
}
