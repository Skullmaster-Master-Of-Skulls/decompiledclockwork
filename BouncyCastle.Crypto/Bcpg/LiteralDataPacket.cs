using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000230 RID: 560
	public class LiteralDataPacket : InputStreamPacket
	{
		// Token: 0x06000DD3 RID: 3539 RVA: 0x000362FC File Offset: 0x000352FC
		internal LiteralDataPacket(BcpgInputStream bcpgIn)
			: base(bcpgIn)
		{
			this.format = bcpgIn.ReadByte();
			int num = bcpgIn.ReadByte();
			this.fileName = new byte[num];
			for (int num2 = 0; num2 != num; num2++)
			{
				this.fileName[num2] = (byte)bcpgIn.ReadByte();
			}
			this.modDate = (long)((ulong)((bcpgIn.ReadByte() << 24) | (bcpgIn.ReadByte() << 16) | (bcpgIn.ReadByte() << 8) | bcpgIn.ReadByte()) * 1000UL);
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x0003637C File Offset: 0x0003537C
		public int Format
		{
			get
			{
				return this.format;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x00036390 File Offset: 0x00035390
		public long ModificationTime
		{
			get
			{
				return this.modDate;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x000363A4 File Offset: 0x000353A4
		public string FileName
		{
			get
			{
				return Strings.FromUtf8ByteArray(this.fileName);
			}
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x000363BC File Offset: 0x000353BC
		public byte[] GetRawFileName()
		{
			return Arrays.Clone(this.fileName);
		}

		// Token: 0x04000855 RID: 2133
		private int format;

		// Token: 0x04000856 RID: 2134
		private byte[] fileName;

		// Token: 0x04000857 RID: 2135
		private long modDate;
	}
}
