using System;
using System.Collections;
using System.Collections.Generic;

namespace Spire.Pdf.General.Render.Decode.JBIG2
{
	// Token: 0x020005AB RID: 1451
	public abstract class JBIG2BaseFlags
	{
		// Token: 0x060029FB RID: 10747 RVA: 0x00210BD4 File Offset: 0x0020FBD4
		public int GetFlagValue(string key)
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
			return ((int?)this.flags[key]).Value;
		}

		// Token: 0x060029FC RID: 10748
		public abstract void setFlags(int flagsAsInt);

		// Token: 0x04002163 RID: 8547
		private byte \u2593\u0096\u0084\u0081;

		// Token: 0x04002164 RID: 8548
		private bool \u2609\u0080\u0093\u00A5;

		// Token: 0x04002165 RID: 8549
		protected internal int flagsAsInt;

		// Token: 0x04002166 RID: 8550
		private long[] \u2609\u00AC\u0082\u00A5;

		// Token: 0x04002167 RID: 8551
		private int \u2593\u00A3\u0090\u00A5;

		// Token: 0x04002168 RID: 8552
		private byte \u2460\u008E\u0087\u0086;

		// Token: 0x04002169 RID: 8553
		protected internal IDictionary flags = new Dictionary<string, int>();
	}
}
