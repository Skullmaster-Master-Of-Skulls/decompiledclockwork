using System;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags
{
	// Token: 0x0200005A RID: 90
	public class ICCTextDescriptionType : ICCTag
	{
		// Token: 0x06000229 RID: 553 RVA: 0x0006D180 File Offset: 0x0006C180
		protected internal ICCTextDescriptionType(int signature, byte[] data, int offset, int length)
			: base(signature, data, offset, length)
		{
			this.type = ICCProfile.getInt(data, offset);
			offset += 4;
			this.reserved = ICCProfile.getInt(data, offset);
			offset += 4;
			this.size = ICCProfile.getInt(data, offset);
			offset += 4;
			this.ascii = new byte[this.size - 1];
			Array.Copy(data, offset, this.ascii, 0, this.size - 1);
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0006D1F8 File Offset: 0x0006C1F8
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
			return string.Concat(new string[]
			{
				PdfNamedAction.b("쪐", num),
				base.ToString(),
				PdfNamedAction.b("놐높", num),
				Encoding.ASCII.GetString(this.ascii),
				PdfNamedAction.b("뎐캒", num)
			});
		}

		// Token: 0x04000443 RID: 1091
		private byte \u25D9\u00A8\u0082\u0098;

		// Token: 0x04000444 RID: 1092
		private string \u25D8\u0084\u0098\u0080;

		// Token: 0x04000445 RID: 1093
		public new int type;

		// Token: 0x04000446 RID: 1094
		public int reserved;

		// Token: 0x04000447 RID: 1095
		public int size;

		// Token: 0x04000448 RID: 1096
		public byte[] ascii;
	}
}
