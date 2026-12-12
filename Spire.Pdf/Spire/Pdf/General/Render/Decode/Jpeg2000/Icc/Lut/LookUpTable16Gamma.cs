using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F50 RID: 3920
	public class LookUpTable16Gamma : LookUpTable16
	{
		// Token: 0x06007468 RID: 29800 RVA: 0x005E18E8 File Offset: 0x005E08E8
		public LookUpTable16Gamma(ICCCurveType curve, int dwNumInput, int dwMaxOutput)
			: base(curve, dwNumInput, dwMaxOutput)
		{
			double num = ICCCurveType.CurveGammaToDouble(curve.entry(0));
			for (int i = 0; i < dwNumInput; i++)
			{
				this.lut[i] = (short)Math.Floor(Math.Pow((double)i / (double)(dwNumInput - 1), num) * (double)dwMaxOutput + 0.5);
			}
		}
	}
}
