using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F4F RID: 3919
	public class LookUpTable16Interp : LookUpTable16
	{
		// Token: 0x06007467 RID: 29799 RVA: 0x005E1824 File Offset: 0x005E0824
		public LookUpTable16Interp(ICCCurveType curve, int dwNumInput, int dwMaxOutput)
			: base(curve, dwNumInput, dwMaxOutput)
		{
			double num = (double)(curve.count - 1) / (double)(dwNumInput - 1);
			for (int i = 0; i < dwNumInput; i++)
			{
				double num2 = (double)i * num;
				double num3 = Math.Floor(num2);
				int num4 = (int)num3;
				double num5 = Math.Ceiling(num2);
				int num6 = (int)num5;
				double num7;
				if (num4 == num6)
				{
					num7 = ICCCurveType.CurveToDouble(curve.entry(num4));
				}
				else
				{
					double num8 = ICCCurveType.CurveToDouble(curve.entry(num4));
					double num9 = ICCCurveType.CurveToDouble(curve.entry(num6));
					num7 = num8 + (num9 - num8) * (num2 - num3);
				}
				this.lut[i] = (short)Math.Floor(num7 * (double)dwMaxOutput + 0.5);
			}
		}
	}
}
