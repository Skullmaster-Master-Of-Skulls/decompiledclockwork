using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F45 RID: 3909
	public abstract class LookUpTable
	{
		// Token: 0x06007442 RID: 29762 RVA: 0x005DEE30 File Offset: 0x005DDE30
		protected internal LookUpTable(ICCCurveType curve, int dwNumInput)
		{
			this.curve = curve;
			this.dwNumInput = dwNumInput;
		}

		// Token: 0x06007443 RID: 29763 RVA: 0x005DEE54 File Offset: 0x005DDE54
		// Note: this type is marked as 'beforefieldinit'.
		static LookUpTable()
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
			LookUpTable.eol = Environment.NewLine;
		}

		// Token: 0x04005FB8 RID: 24504
		private float \u2460\u00B0\u00A1\u008D;

		// Token: 0x04005FB9 RID: 24505
		private float \u25D9\u008A\u00AF\u0082;

		// Token: 0x04005FBA RID: 24506
		private byte \u25D8\u0087\u00A7\u007F;

		// Token: 0x04005FBB RID: 24507
		protected internal static readonly string eol;

		// Token: 0x04005FBC RID: 24508
		protected internal ICCCurveType curve;

		// Token: 0x04005FBD RID: 24509
		private float[] \u2609\u0081\u008B\u00A4;

		// Token: 0x04005FBE RID: 24510
		protected internal int dwNumInput;
	}
}
