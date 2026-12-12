using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags
{
	// Token: 0x0200005D RID: 93
	public class ICCXYZTypeReverse : ICCXYZType
	{
		// Token: 0x06000233 RID: 563 RVA: 0x0006D5AC File Offset: 0x0006C5AC
		protected internal ICCXYZTypeReverse(int signature, byte[] data, int offset, int length)
			: base(signature, data, offset, length)
		{
			this.z = (long)ICCProfile.getInt(data, offset + 8);
			this.y = (long)ICCProfile.getInt(data, offset + 12);
			this.x = (long)ICCProfile.getInt(data, offset + 16);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0006D5F8 File Offset: 0x0006C5F8
		public override string ToString()
		{
			int num = 19;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return string.Concat(new object[]
			{
				PdfNamedAction.b("쪐", num),
				base.ToString(),
				PdfNamedAction.b("릐", num),
				this.x,
				PdfNamedAction.b("붐뎒", num),
				this.y,
				PdfNamedAction.b("붐뎒", num),
				this.z,
				PdfNamedAction.b("뢐캒", num)
			});
		}

		// Token: 0x0400045C RID: 1116
		private long \u25D9\u0099\u0080\u0087;

		// Token: 0x0400045D RID: 1117
		private int[] \u2460\u0084\u00AE\u009A;

		// Token: 0x0400045E RID: 1118
		public new long x;

		// Token: 0x0400045F RID: 1119
		private bool[] \u25D8\u009A\u00A2\u00AB;

		// Token: 0x04000460 RID: 1120
		private float[] \u25D8\u00A6\u009B\u0096;

		// Token: 0x04000461 RID: 1121
		public new long y;

		// Token: 0x04000462 RID: 1122
		private bool \u2609\u0087\u0086\u00A1;

		// Token: 0x04000463 RID: 1123
		public new long z;
	}
}
