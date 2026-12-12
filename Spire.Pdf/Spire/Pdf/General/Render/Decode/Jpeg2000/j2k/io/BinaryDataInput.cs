using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io
{
	// Token: 0x02000D87 RID: 3463
	public interface BinaryDataInput
	{
		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06006797 RID: 26519
		int ByteOrdering { get; }

		// Token: 0x06006798 RID: 26520
		byte readByte();

		// Token: 0x06006799 RID: 26521
		byte readUnsignedByte();

		// Token: 0x0600679A RID: 26522
		short readShort();

		// Token: 0x0600679B RID: 26523
		int readUnsignedShort();

		// Token: 0x0600679C RID: 26524
		int readInt();

		// Token: 0x0600679D RID: 26525
		long readUnsignedInt();

		// Token: 0x0600679E RID: 26526
		long readLong();

		// Token: 0x0600679F RID: 26527
		float readFloat();

		// Token: 0x060067A0 RID: 26528
		double readDouble();

		// Token: 0x060067A1 RID: 26529
		int skipBytes(int n);
	}
}
