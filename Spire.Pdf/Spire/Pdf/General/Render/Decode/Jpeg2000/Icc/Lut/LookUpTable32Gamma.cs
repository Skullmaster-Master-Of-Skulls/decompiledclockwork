using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F56 RID: 3926
	public class LookUpTable32Gamma : LookUpTable32
	{
		// Token: 0x06007476 RID: 29814 RVA: 0x005E24D0 File Offset: 0x005E14D0
		public LookUpTable32Gamma(ICCCurveType curve, int dwNumInput, int dwMaxOutput)
			: base(curve, dwNumInput, dwMaxOutput)
		{
			double num = ICCCurveType.CurveGammaToDouble(curve.entry(0));
			for (int i = 0; i < dwNumInput; i++)
			{
				this.lut[i] = (int)Math.Floor(Math.Pow((double)i / (double)(dwNumInput - 1), num) * (double)dwMaxOutput + 0.5);
			}
		}
	}
}
