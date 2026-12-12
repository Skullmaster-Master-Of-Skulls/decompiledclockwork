using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.JBIG2
{
	// Token: 0x02000D32 RID: 3378
	public class GenericRegionFlags : JBIG2BaseFlags
	{
		// Token: 0x06006655 RID: 26197 RVA: 0x0052B278 File Offset: 0x0052A278
		public override void setFlags(int flagsAsInt)
		{
			int num = 6;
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
			this.flags.Add(PdfNamedAction.b("즃쮅\uda87", num), new int?(flagsAsInt & 1));
			this.flags.Add(PdfNamedAction.b("쎃쒅힇\ude89즋쎍삏\ude91햓슕\udd97", num), new int?((flagsAsInt >> 1) & 3));
			this.flags.Add(PdfNamedAction.b("킃횅쾇캉쎋삍", num), new int?((flagsAsInt >> 3) & 1));
		}

		// Token: 0x04004CFF RID: 19711
		private byte \u2593\u00A8\u0082\u00A7;

		// Token: 0x04004D00 RID: 19712
		private bool[] \u25D9\u0081\u00A9\u0083;

		// Token: 0x04004D01 RID: 19713
		private bool \u2593\u00A3\u0098\u009D;

		// Token: 0x04004D02 RID: 19714
		public const string MMR = "MMR";

		// Token: 0x04004D03 RID: 19715
		private byte \u2609\u008E\u00A5\u00A3;

		// Token: 0x04004D04 RID: 19716
		private int[] \u2460\u0095\u0090\u009A;

		// Token: 0x04004D05 RID: 19717
		public const string GB_TEMPLATE = "GB_TEMPLATE";

		// Token: 0x04004D06 RID: 19718
		private long[] \u25D9\u00A8\u009A\u00AE;

		// Token: 0x04004D07 RID: 19719
		public const string TPGDON = "TPGDON";
	}
}
