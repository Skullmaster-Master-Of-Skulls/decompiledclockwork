using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F4A RID: 3914
	public class LookUpTableFPInterp : LookUpTableFP
	{
		// Token: 0x06007458 RID: 29784 RVA: 0x005E0EFC File Offset: 0x005DFEFC
		public override string ToString()
		{
			int num = 18;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(PdfNamedAction.b("쮏\ude91ﮓ秊\uf397쾙\uec9b쪝솟삡좣쎥鮧颩貫", num)).Append(PdfNamedAction.b("낏ﲑ\uf193\uf895\uec97\ue899\uf59bﮝ펟龡蒣", num) + this.lut.Length);
			return stringBuilder.Append(PdfNamedAction.b("춏", num)).ToString();
		}

		// Token: 0x06007459 RID: 29785 RVA: 0x005E0F94 File Offset: 0x005DFF94
		public LookUpTableFPInterp(ICCCurveType curve, int dwNumInput)
			: base(curve, dwNumInput)
		{
			double num = (double)(curve.nEntries - 1) / (double)(dwNumInput - 1);
			for (int i = 0; i < dwNumInput; i++)
			{
				double num2 = (double)i * num;
				double num3 = Math.Floor(num2);
				int num4 = (int)num3;
				double num5 = Math.Ceiling(num2);
				int num6 = (int)num5;
				if (num4 == num6)
				{
					this.lut[i] = (float)ICCCurveType.CurveToDouble(curve.entry(num4));
				}
				else
				{
					double num7 = ICCCurveType.CurveToDouble(curve.entry(num4));
					double num8 = ICCCurveType.CurveToDouble(curve.entry(num6));
					this.lut[i] = (float)(num7 + (num8 - num7) * (num2 - num3));
				}
			}
		}
	}
}
