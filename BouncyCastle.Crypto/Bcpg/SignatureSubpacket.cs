using System;
using System.IO;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000206 RID: 518
	public class SignatureSubpacket
	{
		// Token: 0x06000CF7 RID: 3319 RVA: 0x00032EBC File Offset: 0x00031EBC
		protected internal SignatureSubpacket(SignatureSubpacketTag type, bool critical, bool isLongLength, byte[] data)
		{
			this.type = type;
			this.critical = critical;
			this.isLongLength = isLongLength;
			this.data = data;
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x00032EEC File Offset: 0x00031EEC
		public SignatureSubpacketTag SubpacketType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00032F00 File Offset: 0x00031F00
		public bool IsCritical()
		{
			return this.critical;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00032F14 File Offset: 0x00031F14
		public bool IsLongLength()
		{
			return this.isLongLength;
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00032F28 File Offset: 0x00031F28
		public byte[] GetData()
		{
			return (byte[])this.data.Clone();
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x00032F48 File Offset: 0x00031F48
		public void Encode(Stream os)
		{
			int num = this.data.Length + 1;
			if (this.isLongLength)
			{
				os.WriteByte(byte.MaxValue);
				os.WriteByte((byte)(num >> 24));
				os.WriteByte((byte)(num >> 16));
				os.WriteByte((byte)(num >> 8));
				os.WriteByte((byte)num);
			}
			else if (num < 192)
			{
				os.WriteByte((byte)num);
			}
			else if (num <= 8383)
			{
				num -= 192;
				os.WriteByte((byte)(((num >> 8) & 255) + 192));
				os.WriteByte((byte)num);
			}
			else
			{
				os.WriteByte(byte.MaxValue);
				os.WriteByte((byte)(num >> 24));
				os.WriteByte((byte)(num >> 16));
				os.WriteByte((byte)(num >> 8));
				os.WriteByte((byte)num);
			}
			if (this.critical)
			{
				os.WriteByte((byte)((SignatureSubpacketTag)128 | this.type));
			}
			else
			{
				os.WriteByte((byte)this.type);
			}
			os.Write(this.data, 0, this.data.Length);
		}

		// Token: 0x040007E9 RID: 2025
		private readonly SignatureSubpacketTag type;

		// Token: 0x040007EA RID: 2026
		private readonly bool critical;

		// Token: 0x040007EB RID: 2027
		private readonly bool isLongLength;

		// Token: 0x040007EC RID: 2028
		internal byte[] data;
	}
}
