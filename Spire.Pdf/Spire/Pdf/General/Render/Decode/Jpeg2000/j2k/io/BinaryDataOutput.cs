using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io
{
	// Token: 0x02000D88 RID: 3464
	public interface BinaryDataOutput
	{
		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x060067A2 RID: 26530
		int ByteOrdering { get; }

		// Token: 0x060067A3 RID: 26531
		void writeByte(int v);

		// Token: 0x060067A4 RID: 26532
		void writeShort(int v);

		// Token: 0x060067A5 RID: 26533
		void writeInt(int v);

		// Token: 0x060067A6 RID: 26534
		void writeLong(long v);

		// Token: 0x060067A7 RID: 26535
		void writeFloat(float v);

		// Token: 0x060067A8 RID: 26536
		void writeDouble(double v);

		// Token: 0x060067A9 RID: 26537
		void flush();
	}
}
