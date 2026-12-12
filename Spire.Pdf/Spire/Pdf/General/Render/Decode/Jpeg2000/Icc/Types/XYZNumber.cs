using System;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Types
{
	// Token: 0x02000E82 RID: 3714
	public class XYZNumber
	{
		// Token: 0x06006D76 RID: 28022 RVA: 0x0058EEE4 File Offset: 0x0058DEE4
		public XYZNumber(int x, int y, int z)
		{
			this.dwX = x;
			this.dwY = y;
			this.dwZ = z;
		}

		// Token: 0x06006D77 RID: 28023 RVA: 0x0058EF0C File Offset: 0x0058DF0C
		public static int DoubleToXYZ(double x)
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
			return (int)Math.Floor(x * 65536.0 + 0.5);
		}

		// Token: 0x06006D78 RID: 28024 RVA: 0x0058EF64 File Offset: 0x0058DF64
		public static double XYZToDouble(int x)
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

		// Token: 0x06006D79 RID: 28025 RVA: 0x0058EFAC File Offset: 0x0058DFAC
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
			BinaryWriter binaryWriter = new BinaryWriter(raf);
			binaryWriter.Write(this.dwX);
			BinaryWriter binaryWriter2 = new BinaryWriter(raf);
			binaryWriter2.Write(this.dwY);
			BinaryWriter binaryWriter3 = new BinaryWriter(raf);
			binaryWriter3.Write(this.dwZ);
		}

		// Token: 0x06006D7A RID: 28026 RVA: 0x0058F020 File Offset: 0x0058E020
		public override string ToString()
		{
			int num = 19;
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
				PdfNamedAction.b("쪐", num),
				this.dwX,
				PdfNamedAction.b("붐뎒", num),
				this.dwY,
				PdfNamedAction.b("붐뎒", num),
				this.dwZ,
				PdfNamedAction.b("첐", num)
			});
		}

		// Token: 0x06006D7B RID: 28027 RVA: 0x0058F0E0 File Offset: 0x0058E0E0
		static XYZNumber()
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
			XYZNumber.size = 12;
		}

		// Token: 0x04005AD8 RID: 23256
		private byte \u25D9\u0080\u0090\u008D;

		// Token: 0x04005AD9 RID: 23257
		private float[] \u2609\u008A\u009F\u0084;

		// Token: 0x04005ADA RID: 23258
		private long[] \u2593\u00AB\u0091\u00AB;

		// Token: 0x04005ADB RID: 23259
		private int \u2609ª\u00AB\u0096;

		// Token: 0x04005ADC RID: 23260
		public static readonly int size;

		// Token: 0x04005ADD RID: 23261
		public int dwX;

		// Token: 0x04005ADE RID: 23262
		private int \u2609\u009A\u0095\u00A8;

		// Token: 0x04005ADF RID: 23263
		private string \u25D9\u009F\u008D\u0096;

		// Token: 0x04005AE0 RID: 23264
		public int dwY;

		// Token: 0x04005AE1 RID: 23265
		public int dwZ;
	}
}
