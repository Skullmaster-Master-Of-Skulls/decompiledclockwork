using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet
{
	// Token: 0x02000E73 RID: 3699
	public abstract class WTFilterSpec
	{
		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06006D41 RID: 27969
		public abstract int WTDataType { get; }

		// Token: 0x06006D42 RID: 27970 RVA: 0x0058D088 File Offset: 0x0058C088
		protected internal WTFilterSpec(int nc)
		{
			this.specValType = new byte[nc];
		}

		// Token: 0x06006D43 RID: 27971 RVA: 0x0058D0A8 File Offset: 0x0058C0A8
		public virtual byte getKerSpecType(int n)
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
			return this.specValType[n];
		}

		// Token: 0x04005A2C RID: 23084
		public const byte FILTER_SPEC_MAIN_DEF = 0;

		// Token: 0x04005A2D RID: 23085
		private int[] \u25D8\u008E\u0081\u00AD;

		// Token: 0x04005A2E RID: 23086
		public const byte FILTER_SPEC_COMP_DEF = 1;

		// Token: 0x04005A2F RID: 23087
		public const byte FILTER_SPEC_TILE_DEF = 2;

		// Token: 0x04005A30 RID: 23088
		private string \u2593\u00A7\u009B\u0096;

		// Token: 0x04005A31 RID: 23089
		public const byte FILTER_SPEC_TILE_COMP = 3;

		// Token: 0x04005A32 RID: 23090
		protected internal byte[] specValType;
	}
}
