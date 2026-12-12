using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io
{
	// Token: 0x02000CF3 RID: 3315
	public interface RandomAccessIO : BinaryDataInput, BinaryDataOutput
	{
		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x0600649B RID: 25755
		int Pos { get; }

		// Token: 0x0600649C RID: 25756
		void close();

		// Token: 0x0600649D RID: 25757
		int length();

		// Token: 0x0600649E RID: 25758
		void seek(int off);

		// Token: 0x0600649F RID: 25759
		byte read();

		// Token: 0x060064A0 RID: 25760
		void readFully(byte[] b, int off, int len);

		// Token: 0x060064A1 RID: 25761
		void write(byte b);
	}
}
