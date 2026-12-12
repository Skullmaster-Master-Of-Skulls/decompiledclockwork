using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F55 RID: 3925
	public class LookUpTable16LinearSRGBtoSRGB : LookUpTable16
	{
		// Token: 0x06007474 RID: 29812 RVA: 0x005E23FC File Offset: 0x005E13FC
		public static LookUpTable16LinearSRGBtoSRGB createInstance(int wShadowCutoff, double dfShadowSlope, int ksRGBLinearMaxValue, double ksRGB8ScaleAfterExp, double ksRGBExponent, double ksRGB8ReduceAfterEx)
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
			return new LookUpTable16LinearSRGBtoSRGB(wShadowCutoff, dfShadowSlope, ksRGBLinearMaxValue, ksRGB8ScaleAfterExp, ksRGBExponent, ksRGB8ReduceAfterEx);
		}

		// Token: 0x06007475 RID: 29813 RVA: 0x005E2444 File Offset: 0x005E1444
		protected internal LookUpTable16LinearSRGBtoSRGB(int wShadowCutoff, double dfShadowSlope, int ksRGBLinearMaxValue, double ksRGB8ScaleAfterExp, double ksRGBExponent, double ksRGB8ReduceAfterExp)
			: base(ksRGBLinearMaxValue + 1, 0)
		{
			double num = 1.0 / (double)((float)ksRGBLinearMaxValue);
			int i;
			for (i = 0; i <= wShadowCutoff; i++)
			{
				this.lut[i] = (short)((byte)Math.Floor(dfShadowSlope * (double)i + 0.5));
			}
			while (i <= ksRGBLinearMaxValue)
			{
				this.lut[i] = (short)((byte)Math.Floor(ksRGB8ScaleAfterExp * Math.Pow((double)i * num, ksRGBExponent) - ksRGB8ReduceAfterExp + 0.5));
				i++;
			}
		}
	}
}
