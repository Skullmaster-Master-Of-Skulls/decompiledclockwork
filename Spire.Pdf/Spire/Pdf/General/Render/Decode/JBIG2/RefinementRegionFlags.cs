using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.JBIG2
{
	// Token: 0x02000D30 RID: 3376
	public class RefinementRegionFlags : JBIG2BaseFlags
	{
		// Token: 0x06006651 RID: 26193 RVA: 0x0052B148 File Offset: 0x0052A148
		public override void setFlags(int flagsAsInt)
		{
			int num = 8;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.flagsAsInt = flagsAsInt;
			this.flags.Add(PdfNamedAction.b("솅\uda87행\ud88b쮍\udd8f슑\ud893힕첗\udf99", num), new int?(flagsAsInt & 1));
			this.flags.Add(PdfNamedAction.b("튅\ud887춉좋속\ude8f", num), new int?((flagsAsInt >> 1) & 1));
		}

		// Token: 0x04004CF9 RID: 19705
		public const string GR_TEMPLATE = "GR_TEMPLATE";

		// Token: 0x04004CFA RID: 19706
		private string[] \u2593\u008B\u00A8\u0081;

		// Token: 0x04004CFB RID: 19707
		private int \u25D8ª\u0096\u0086;

		// Token: 0x04004CFC RID: 19708
		public const string TPGDON = "TPGDON";
	}
}
