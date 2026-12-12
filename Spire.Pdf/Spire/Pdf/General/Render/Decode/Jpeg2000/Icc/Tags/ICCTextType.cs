using System;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags
{
	// Token: 0x02000059 RID: 89
	public class ICCTextType : ICCTag
	{
		// Token: 0x06000227 RID: 551 RVA: 0x0006D068 File Offset: 0x0006C068
		protected internal ICCTextType(int signature, byte[] data, int offset, int length)
			: base(signature, data, offset, length)
		{
			this.type = ICCProfile.getInt(data, offset);
			offset += 4;
			this.reserved = ICCProfile.getInt(data, offset);
			offset += 4;
			int num = 0;
			while (data[offset + num] != 0)
			{
				num++;
			}
			this.ascii = new byte[num];
			Array.Copy(data, offset, this.ascii, 0, num);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0006D0D4 File Offset: 0x0006C0D4
		public override string ToString()
		{
			int num = 1;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return string.Concat(new string[]
			{
				PdfNamedAction.b("⑾", num),
				base.ToString(),
				PdfNamedAction.b("彾ꎀ", num),
				Encoding.ASCII.GetString(this.ascii, 0, this.ascii.Length),
				PdfNamedAction.b("嵾\udc80", num)
			});
		}

		// Token: 0x0400043D RID: 1085
		public new int type;

		// Token: 0x0400043E RID: 1086
		private long[] \u25D9\u0097\u008E\u0097;

		// Token: 0x0400043F RID: 1087
		private float \u25D9\u0085\u00A0\u00A5;

		// Token: 0x04000440 RID: 1088
		private float[] \u25D9\u00A7\u008A\u008F;

		// Token: 0x04000441 RID: 1089
		public int reserved;

		// Token: 0x04000442 RID: 1090
		public byte[] ascii;
	}
}
