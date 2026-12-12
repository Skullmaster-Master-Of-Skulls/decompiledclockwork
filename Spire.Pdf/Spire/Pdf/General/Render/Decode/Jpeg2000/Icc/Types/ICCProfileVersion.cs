using System;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Types
{
	// Token: 0x02000E81 RID: 3713
	public class ICCProfileVersion
	{
		// Token: 0x06006D72 RID: 28018 RVA: 0x0058ED74 File Offset: 0x0058DD74
		public ICCProfileVersion(byte major, byte minor, byte res1, byte res2)
		{
			this.uMajor = major;
			this.uMinor = minor;
			this.ᜀ = res1;
			this.ᜁ = res2;
		}

		// Token: 0x06006D73 RID: 28019 RVA: 0x0058EDA4 File Offset: 0x0058DDA4
		public virtual void write(FileStream raf)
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
			raf.WriteByte(this.uMajor);
			raf.WriteByte(this.uMinor);
			raf.WriteByte(this.ᜀ);
			raf.WriteByte(this.ᜁ);
		}

		// Token: 0x06006D74 RID: 28020 RVA: 0x0058EE10 File Offset: 0x0058DE10
		public override string ToString()
		{
			int num = 9;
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
				PdfNamedAction.b("톆\uec88力ﺌ\ue68eﺐﶒ떔", num),
				this.uMajor,
				PdfNamedAction.b("ꦆ", num),
				this.uMinor
			});
		}

		// Token: 0x06006D75 RID: 28021 RVA: 0x0058EEA0 File Offset: 0x0058DEA0
		static ICCProfileVersion()
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			ICCProfileVersion.size = 4;
		}

		// Token: 0x04005AD1 RID: 23249
		public static readonly int size;

		// Token: 0x04005AD2 RID: 23250
		public byte uMajor;

		// Token: 0x04005AD3 RID: 23251
		private byte \u2609\u00A7\u0093\u009B;

		// Token: 0x04005AD4 RID: 23252
		private string \u2460\u00A7\u009D\u0082;

		// Token: 0x04005AD5 RID: 23253
		public byte uMinor;

		// Token: 0x04005AD6 RID: 23254
		private byte ᜀ;

		// Token: 0x04005AD7 RID: 23255
		private byte ᜁ;
	}
}
