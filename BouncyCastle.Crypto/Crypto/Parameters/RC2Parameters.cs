using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003CB RID: 971
	public class RC2Parameters : KeyParameter
	{
		// Token: 0x06001A05 RID: 6661 RVA: 0x0008F0EC File Offset: 0x0008E0EC
		public RC2Parameters(byte[] key)
			: this(key, (key.Length > 128) ? 1024 : (key.Length * 8))
		{
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x0008F118 File Offset: 0x0008E118
		public RC2Parameters(byte[] key, int keyOff, int keyLen)
			: this(key, keyOff, keyLen, (keyLen > 128) ? 1024 : (keyLen * 8))
		{
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x0008F140 File Offset: 0x0008E140
		public RC2Parameters(byte[] key, int bits)
			: base(key)
		{
			this.bits = bits;
		}

		// Token: 0x06001A08 RID: 6664 RVA: 0x0008F15C File Offset: 0x0008E15C
		public RC2Parameters(byte[] key, int keyOff, int keyLen, int bits)
			: base(key, keyOff, keyLen)
		{
			this.bits = bits;
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06001A09 RID: 6665 RVA: 0x0008F17C File Offset: 0x0008E17C
		public int EffectiveKeyBits
		{
			get
			{
				return this.bits;
			}
		}

		// Token: 0x04000FD0 RID: 4048
		private readonly int bits;
	}
}
