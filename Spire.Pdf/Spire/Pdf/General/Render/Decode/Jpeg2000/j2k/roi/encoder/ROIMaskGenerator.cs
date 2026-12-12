using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.roi.encoder
{
	// Token: 0x02000194 RID: 404
	public abstract class ROIMaskGenerator
	{
		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000B71 RID: 2929 RVA: 0x000C2B28 File Offset: 0x000C1B28
		public virtual ROI[] ROIs
		{
			get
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
				return this.roi_array;
			}
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x000C2B6C File Offset: 0x000C1B6C
		public ROIMaskGenerator(ROI[] rois, int nrc)
		{
			this.roi_array = rois;
			this.nrc = nrc;
			this.tileMaskMade = new bool[nrc];
		}

		// Token: 0x06000B73 RID: 2931
		public abstract bool getROIMask(DataBlkInt db, Subband sb, int magbits, int c);

		// Token: 0x06000B74 RID: 2932
		public abstract void makeMask(Subband sb, int magbits, int n);

		// Token: 0x06000B75 RID: 2933 RVA: 0x000C2B9C File Offset: 0x000C1B9C
		public virtual void tileChanged()
		{
			for (;;)
			{
				IL_0018:
				int num = 0;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0048:
					num2 = 1;
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 2;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if (num >= this.nrc)
						{
							num2 = 0;
							continue;
						}
						this.tileMaskMade[num] = false;
						num++;
						num2 = 3;
						continue;
					case 2:
						goto IL_0046;
					case 3:
						goto IL_0082;
					}
					goto IL_0018;
				}
				IL_0046:
				IL_0082:
				goto IL_0048;
			}
		}

		// Token: 0x04000BB7 RID: 2999
		private long \u2609\u0083\u009B\u008E;

		// Token: 0x04000BB8 RID: 3000
		private bool[] \u2460\u0096\u008F\u00AE;

		// Token: 0x04000BB9 RID: 3001
		protected internal ROI[] roi_array;

		// Token: 0x04000BBA RID: 3002
		private float \u25D9\u00AE\u00AF\u0085;

		// Token: 0x04000BBB RID: 3003
		private float[] \u2593\u0099\u0092\u00A3;

		// Token: 0x04000BBC RID: 3004
		protected internal int nrc;

		// Token: 0x04000BBD RID: 3005
		private bool[] \u25D8\u0083\u00A5\u0080;

		// Token: 0x04000BBE RID: 3006
		protected internal bool[] tileMaskMade;

		// Token: 0x04000BBF RID: 3007
		protected internal bool roiInTile;
	}
}
