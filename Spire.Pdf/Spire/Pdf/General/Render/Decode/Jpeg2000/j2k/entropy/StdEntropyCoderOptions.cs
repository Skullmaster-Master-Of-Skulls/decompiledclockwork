using System;
using System.Runtime.InteropServices;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy
{
	// Token: 0x02000E6D RID: 3693
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct StdEntropyCoderOptions
	{
		// Token: 0x06006D2C RID: 27948 RVA: 0x0058AE04 File Offset: 0x00589E04
		static StdEntropyCoderOptions()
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
			StdEntropyCoderOptions.OPT_BYPASS = 1;
			StdEntropyCoderOptions.OPT_RESET_MQ = 2;
			StdEntropyCoderOptions.OPT_TERM_PASS = 4;
			StdEntropyCoderOptions.OPT_VERT_STR_CAUSAL = 8;
			StdEntropyCoderOptions.OPT_PRED_TERM = 16;
			StdEntropyCoderOptions.OPT_SEG_SYMBOLS = 32;
			StdEntropyCoderOptions.MIN_CB_DIM = 4;
			StdEntropyCoderOptions.MAX_CB_DIM = 1024;
			StdEntropyCoderOptions.MAX_CB_AREA = 4096;
			StdEntropyCoderOptions.STRIPE_HEIGHT = 4;
			StdEntropyCoderOptions.NUM_PASSES = 3;
			StdEntropyCoderOptions.NUM_NON_BYPASS_MS_BP = 4;
			StdEntropyCoderOptions.NUM_EMPTY_PASSES_IN_MS_BP = 2;
			StdEntropyCoderOptions.FIRST_BYPASS_PASS_IDX = StdEntropyCoderOptions.NUM_PASSES * StdEntropyCoderOptions.NUM_NON_BYPASS_MS_BP - StdEntropyCoderOptions.NUM_EMPTY_PASSES_IN_MS_BP;
		}

		// Token: 0x04005A06 RID: 23046
		private byte \u2460\u008E\u00A7\u0096;

		// Token: 0x04005A07 RID: 23047
		public static readonly int OPT_BYPASS;

		// Token: 0x04005A08 RID: 23048
		public static readonly int OPT_RESET_MQ;

		// Token: 0x04005A09 RID: 23049
		public static readonly int OPT_TERM_PASS;

		// Token: 0x04005A0A RID: 23050
		private string[] \u25D8\u00A6\u00A4\u009B;

		// Token: 0x04005A0B RID: 23051
		public static readonly int OPT_VERT_STR_CAUSAL;

		// Token: 0x04005A0C RID: 23052
		public static readonly int OPT_PRED_TERM;

		// Token: 0x04005A0D RID: 23053
		public static readonly int OPT_SEG_SYMBOLS;

		// Token: 0x04005A0E RID: 23054
		public static readonly int MIN_CB_DIM;

		// Token: 0x04005A0F RID: 23055
		public static readonly int MAX_CB_DIM;

		// Token: 0x04005A10 RID: 23056
		private string \u25D9\u00AB\u009F\u008D;

		// Token: 0x04005A11 RID: 23057
		public static readonly int MAX_CB_AREA;

		// Token: 0x04005A12 RID: 23058
		public static readonly int STRIPE_HEIGHT;

		// Token: 0x04005A13 RID: 23059
		private string \u2609\u0089\u0090\u00AD;

		// Token: 0x04005A14 RID: 23060
		public static readonly int NUM_PASSES;

		// Token: 0x04005A15 RID: 23061
		public static readonly int NUM_NON_BYPASS_MS_BP;

		// Token: 0x04005A16 RID: 23062
		private long \u25D8\u0089\u0096\u0086;

		// Token: 0x04005A17 RID: 23063
		public static readonly int NUM_EMPTY_PASSES_IN_MS_BP;

		// Token: 0x04005A18 RID: 23064
		public static readonly int FIRST_BYPASS_PASS_IDX;
	}
}
