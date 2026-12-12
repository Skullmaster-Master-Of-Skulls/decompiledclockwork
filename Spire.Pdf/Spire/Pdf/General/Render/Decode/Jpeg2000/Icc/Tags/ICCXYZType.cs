using System;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags
{
	// Token: 0x02000057 RID: 87
	public class ICCXYZType : ICCTag
	{
		// Token: 0x0600021B RID: 539 RVA: 0x0006CAE8 File Offset: 0x0006BAE8
		public static long DoubleToXYZ(double x)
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
			return (long)Math.Floor(x * 65536.0 + 0.5);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0006CB40 File Offset: 0x0006BB40
		public static double XYZToDouble(long x)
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
			return (double)x / 65536.0;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0006CB88 File Offset: 0x0006BB88
		protected internal ICCXYZType(int signature, byte[] data, int offset, int length)
			: base(signature, data, offset, length)
		{
			this.x = (long)ICCProfile.getInt(data, offset + 8);
			this.y = (long)ICCProfile.getInt(data, offset + 12);
			this.z = (long)ICCProfile.getInt(data, offset + 16);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0006CBD4 File Offset: 0x0006BBD4
		public override string ToString()
		{
			int num = 10;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return string.Concat(new object[]
			{
				PdfNamedAction.b("펇", num),
				base.ToString(),
				PdfNamedAction.b("ꂇ", num),
				this.x,
				PdfNamedAction.b("ꒇꪉ", num),
				this.y,
				PdfNamedAction.b("ꒇꪉ", num),
				this.z,
				PdfNamedAction.b("ꆇ힉", num)
			});
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0006CCB0 File Offset: 0x0006BCB0
		public virtual void write(FileStream raf)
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
			byte[] array = ICCProfile.setLong(this.x);
			byte[] array2 = ICCProfile.setLong(this.y);
			byte[] array3 = ICCProfile.setLong(this.z);
			raf.Write(array, 4, 0);
			raf.Write(array2, 4, 0);
			raf.Write(array3, 4, 0);
		}

		// Token: 0x0400042F RID: 1071
		private bool \u25D9\u008D\u00A3\u008C;

		// Token: 0x04000430 RID: 1072
		public long x;

		// Token: 0x04000431 RID: 1073
		private float \u25D9\u008C\u0086\u00A4;

		// Token: 0x04000432 RID: 1074
		private byte \u25D9\u008D\u0091\u008A;

		// Token: 0x04000433 RID: 1075
		public long y;

		// Token: 0x04000434 RID: 1076
		public long z;
	}
}
