using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F48 RID: 3912
	public abstract class LookUpTableFP : LookUpTable
	{
		// Token: 0x06007452 RID: 29778 RVA: 0x005E0CD0 File Offset: 0x005DFCD0
		public static LookUpTableFP createInstance(ICCCurveType curve, int dwNumInput)
		{
			while (curve.nEntries == 1)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					return new LookUpTableFPGamma(curve, dwNumInput);
				}
			}
			return new LookUpTableFPInterp(curve, dwNumInput);
		}

		// Token: 0x06007453 RID: 29779 RVA: 0x005E0D28 File Offset: 0x005DFD28
		protected internal LookUpTableFP(ICCCurveType curve, int dwNumInput)
			: base(curve, dwNumInput)
		{
			this.lut = new float[dwNumInput];
		}

		// Token: 0x06007454 RID: 29780 RVA: 0x005E0D4C File Offset: 0x005DFD4C
		public float elementAt(int index)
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
			return this.lut[index];
		}

		// Token: 0x04005FEB RID: 24555
		private byte \u2593\u0092ª\u008C;

		// Token: 0x04005FEC RID: 24556
		private int \u2460\u009A\u0090\u0088;

		// Token: 0x04005FED RID: 24557
		private bool[] \u2593\u008B\u009B\u0088;

		// Token: 0x04005FEE RID: 24558
		private byte[] \u2593\u00AF\u00AE\u0093;

		// Token: 0x04005FEF RID: 24559
		private long[] \u25D9\u00AB\u0091\u008F;

		// Token: 0x04005FF0 RID: 24560
		public float[] lut;
	}
}
