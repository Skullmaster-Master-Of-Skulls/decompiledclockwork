using System;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Types
{
	// Token: 0x02000E83 RID: 3715
	public class ICCDateTime
	{
		// Token: 0x06006D7C RID: 28028 RVA: 0x0058F124 File Offset: 0x0058E124
		public ICCDateTime(short year, short month, short day, short hour, short minute, short second)
		{
			this.wYear = year;
			this.wMonth = month;
			this.wDay = day;
			this.wHours = hour;
			this.wMinutes = minute;
			this.wSeconds = second;
		}

		// Token: 0x06006D7D RID: 28029 RVA: 0x0058F164 File Offset: 0x0058E164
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
			BinaryWriter binaryWriter = new BinaryWriter(raf);
			binaryWriter.Write(this.wYear);
			BinaryWriter binaryWriter2 = new BinaryWriter(raf);
			binaryWriter2.Write(this.wMonth);
			BinaryWriter binaryWriter3 = new BinaryWriter(raf);
			binaryWriter3.Write(this.wDay);
			BinaryWriter binaryWriter4 = new BinaryWriter(raf);
			binaryWriter4.Write(this.wHours);
			BinaryWriter binaryWriter5 = new BinaryWriter(raf);
			binaryWriter5.Write(this.wMinutes);
			BinaryWriter binaryWriter6 = new BinaryWriter(raf);
			binaryWriter6.Write(this.wSeconds);
		}

		// Token: 0x06006D7E RID: 28030 RVA: 0x0058F218 File Offset: 0x0058E218
		public override string ToString()
		{
			int num = 14;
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
				Convert.ToString(this.wYear),
				PdfNamedAction.b("ꎋ", num),
				Convert.ToString(this.wMonth),
				PdfNamedAction.b("ꎋ", num),
				Convert.ToString(this.wDay),
				PdfNamedAction.b("겋", num),
				Convert.ToString(this.wHours),
				PdfNamedAction.b("뚋", num),
				Convert.ToString(this.wMinutes),
				PdfNamedAction.b("뚋", num),
				Convert.ToString(this.wSeconds)
			});
		}

		// Token: 0x06006D7F RID: 28031 RVA: 0x0058F318 File Offset: 0x0058E318
		static ICCDateTime()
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
			ICCDateTime.size = 12;
		}

		// Token: 0x04005AE2 RID: 23266
		private float \u25D8\u0087\u00A4\u00A1;

		// Token: 0x04005AE3 RID: 23267
		public static readonly int size;

		// Token: 0x04005AE4 RID: 23268
		public short wYear;

		// Token: 0x04005AE5 RID: 23269
		public short wMonth;

		// Token: 0x04005AE6 RID: 23270
		public short wDay;

		// Token: 0x04005AE7 RID: 23271
		public short wHours;

		// Token: 0x04005AE8 RID: 23272
		public short wMinutes;

		// Token: 0x04005AE9 RID: 23273
		public short wSeconds;
	}
}
