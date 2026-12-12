using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F49 RID: 3913
	public class LookUpTableFPGamma : LookUpTableFP
	{
		// Token: 0x06007455 RID: 29781 RVA: 0x005E0D90 File Offset: 0x005DFD90
		public LookUpTableFPGamma(ICCCurveType curve, int dwNumInput)
			: base(curve, dwNumInput)
		{
			this.ᜀ = ICCCurveType.CurveGammaToDouble(curve.entry(0));
			for (int i = 0; i < dwNumInput; i++)
			{
				this.lut[i] = (float)Math.Pow((double)i / (double)(dwNumInput - 1), this.ᜀ);
			}
		}

		// Token: 0x06007456 RID: 29782 RVA: 0x005E0DF4 File Offset: 0x005DFDF4
		public override string ToString()
		{
			int num = 10;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(PdfNamedAction.b("펇욉\ue38b\ue18dﮏ작\ue493슕聯\uf899\uf09bﮝ\ue79f쎡즣쮥즧誩", num));
			stringBuilder.Append(PdfNamedAction.b("\uec87\uec89\ue98b뎍낏", num) + this.ᜀ);
			stringBuilder.Append(PdfNamedAction.b("ꒇꪉ\ue28b\ueb8dﺏ\ue691\ue693ﾕﶗ\ue999ꆛ뺝", num) + this.lut.Length);
			return stringBuilder.Append(PdfNamedAction.b("햇", num)).ToString();
		}

		// Token: 0x06007457 RID: 29783 RVA: 0x005E0EB4 File Offset: 0x005DFEB4
		// Note: this type is marked as 'beforefieldinit'.
		static LookUpTableFPGamma()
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
			LookUpTableFPGamma.ᜁ = Environment.NewLine;
		}

		// Token: 0x04005FF1 RID: 24561
		private long \u25D8\u0089\u0091\u008E;

		// Token: 0x04005FF2 RID: 24562
		private byte \u25D9\u009F\u00AE\u009C;

		// Token: 0x04005FF3 RID: 24563
		private float[] \u25D9\u0084\u00A7\u00A1;

		// Token: 0x04005FF4 RID: 24564
		internal double ᜀ = -1.0;

		// Token: 0x04005FF5 RID: 24565
		private static readonly string ᜁ;
	}
}
