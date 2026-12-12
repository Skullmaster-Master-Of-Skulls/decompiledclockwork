using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F4D RID: 3917
	public class LookUpTable8Gamma : LookUpTable8
	{
		// Token: 0x06007460 RID: 29792 RVA: 0x005E13A8 File Offset: 0x005E03A8
		public LookUpTable8Gamma(ICCCurveType curve, int dwNumInput, byte dwMaxOutput)
			: base(curve, dwNumInput, dwMaxOutput)
		{
			double num = ICCCurveType.CurveGammaToDouble(curve.entry(0));
			for (int i = 0; i < dwNumInput; i++)
			{
				this.lut[i] = (byte)Math.Floor(Math.Pow((double)i / (double)(dwNumInput - 1), num) * (double)dwMaxOutput + 0.5);
			}
		}
	}
}
