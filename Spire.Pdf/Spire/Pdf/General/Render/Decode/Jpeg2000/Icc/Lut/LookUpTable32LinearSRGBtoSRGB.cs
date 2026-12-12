using System;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F52 RID: 3922
	public class LookUpTable32LinearSRGBtoSRGB : LookUpTable32
	{
		// Token: 0x0600746E RID: 29806 RVA: 0x005E2198 File Offset: 0x005E1198
		public static LookUpTable32LinearSRGBtoSRGB createInstance(int inMax, int outMax, double shadowCutoff, double shadowSlope, double scaleAfterExp, double exponent, double reduceAfterExp)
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
			return new LookUpTable32LinearSRGBtoSRGB(inMax, outMax, shadowCutoff, shadowSlope, scaleAfterExp, exponent, reduceAfterExp);
		}

		// Token: 0x0600746F RID: 29807 RVA: 0x005E21E4 File Offset: 0x005E11E4
		protected internal LookUpTable32LinearSRGBtoSRGB(int inMax, int outMax, double shadowCutoff, double shadowSlope, double scaleAfterExp, double exponent, double reduceAfterExp)
			: base(inMax + 1, outMax)
		{
			double num = 1.0 / (double)inMax;
			int num2 = (int)Math.Floor(shadowCutoff * (double)inMax);
			shadowSlope *= (double)outMax;
			int num3 = (outMax + 1) / 2;
			int i;
			for (i = 0; i <= num2; i++)
			{
				this.lut[i] = (int)(Math.Floor(shadowSlope * ((double)i * num) + 0.5) - (double)num3);
			}
			scaleAfterExp *= (double)outMax;
			reduceAfterExp *= (double)outMax;
			while (i <= inMax)
			{
				this.lut[i] = (int)(Math.Floor(scaleAfterExp * Math.Pow((double)i * num, exponent) - reduceAfterExp + 0.5) - (double)num3);
				i++;
			}
		}

		// Token: 0x06007470 RID: 29808 RVA: 0x005E229C File Offset: 0x005E129C
		public override string ToString()
		{
			int num = 1;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(PdfNamedAction.b("⑾춀\uec82\uea84\uec86\udc88ﮊ\ud98c\uee8e\uf390ﾒ\uf094꒖ꮘ힚\uf49c\uf19e쒠슢\ud7a4\uf4a6ﮨ\uecaa\uefac\udbae\udeb0\ue0b2\ue7b4\uf0b6\ufbb8膺", num));
			return stringBuilder.Append(PdfNamedAction.b("≾", num)).ToString();
		}
	}
}
