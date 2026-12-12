using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.roi.encoder
{
	// Token: 0x0200019A RID: 410
	public class SubbandRectROIMask : SubbandROIMask
	{
		// Token: 0x06000B96 RID: 2966 RVA: 0x000C7570 File Offset: 0x000C6570
		public SubbandRectROIMask(Subband sb, int[] ulxs, int[] ulys, int[] lrxs, int[] lrys, int nr)
			: base(sb.ulx, sb.uly, sb.w, sb.h)
		{
			this.ulxs = ulxs;
			this.ulys = ulys;
			this.lrxs = lrxs;
			this.lrys = lrys;
			if (sb.isNode)
			{
				this.isNode = true;
				int num = sb.ulcx % 2;
				int num2 = sb.ulcy % 2;
				WaveletFilter horWFilter = sb.HorWFilter;
				WaveletFilter verWFilter = sb.VerWFilter;
				int synLowNegSupport = horWFilter.SynLowNegSupport;
				int synHighNegSupport = horWFilter.SynHighNegSupport;
				int synLowPosSupport = horWFilter.SynLowPosSupport;
				int synHighPosSupport = horWFilter.SynHighPosSupport;
				int synLowNegSupport2 = verWFilter.SynLowNegSupport;
				int synHighNegSupport2 = verWFilter.SynHighNegSupport;
				int synLowPosSupport2 = verWFilter.SynLowPosSupport;
				int synHighPosSupport2 = verWFilter.SynHighPosSupport;
				int[] array = new int[nr];
				int[] array2 = new int[nr];
				int[] array3 = new int[nr];
				int[] array4 = new int[nr];
				int[] array5 = new int[nr];
				int[] array6 = new int[nr];
				int[] array7 = new int[nr];
				int[] array8 = new int[nr];
				for (int i = nr - 1; i >= 0; i--)
				{
					int num3 = ulxs[i];
					if (num == 0)
					{
						array[i] = (num3 + 1 - synLowNegSupport) / 2;
						array5[i] = (num3 - synHighNegSupport) / 2;
					}
					else
					{
						array[i] = (num3 - synLowNegSupport) / 2;
						array5[i] = (num3 + 1 - synHighNegSupport) / 2;
					}
					int num4 = ulys[i];
					if (num2 == 0)
					{
						array2[i] = (num4 + 1 - synLowNegSupport2) / 2;
						array6[i] = (num4 - synHighNegSupport2) / 2;
					}
					else
					{
						array2[i] = (num4 - synLowNegSupport2) / 2;
						array6[i] = (num4 + 1 - synHighNegSupport2) / 2;
					}
					num3 = lrxs[i];
					if (num == 0)
					{
						array3[i] = (num3 + synLowPosSupport) / 2;
						array7[i] = (num3 - 1 + synHighPosSupport) / 2;
					}
					else
					{
						array3[i] = (num3 - 1 + synLowPosSupport) / 2;
						array7[i] = (num3 + synHighPosSupport) / 2;
					}
					num4 = lrys[i];
					if (num2 == 0)
					{
						array4[i] = (num4 + synLowPosSupport2) / 2;
						array8[i] = (num4 - 1 + synHighPosSupport2) / 2;
					}
					else
					{
						array4[i] = (num4 - 1 + synLowPosSupport2) / 2;
						array8[i] = (num4 + synHighPosSupport2) / 2;
					}
				}
				this.hh = new SubbandRectROIMask(sb.HH, array5, array6, array7, array8, nr);
				this.lh = new SubbandRectROIMask(sb.LH, array, array6, array3, array8, nr);
				this.hl = new SubbandRectROIMask(sb.HL, array5, array2, array7, array4, nr);
				this.ll = new SubbandRectROIMask(sb.LL, array, array2, array3, array4, nr);
			}
		}

		// Token: 0x04000BF6 RID: 3062
		private float \u25D8\u0080\u00A1\u008C;

		// Token: 0x04000BF7 RID: 3063
		public int[] ulxs;

		// Token: 0x04000BF8 RID: 3064
		public int[] ulys;

		// Token: 0x04000BF9 RID: 3065
		public int[] lrxs;

		// Token: 0x04000BFA RID: 3066
		public int[] lrys;
	}
}
