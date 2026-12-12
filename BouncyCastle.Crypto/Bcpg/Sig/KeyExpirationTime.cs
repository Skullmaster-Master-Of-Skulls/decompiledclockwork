using System;

namespace Org.BouncyCastle.Bcpg.Sig
{
	// Token: 0x0200020B RID: 523
	public class KeyExpirationTime : SignatureSubpacket
	{
		// Token: 0x06000D0D RID: 3341 RVA: 0x00033340 File Offset: 0x00032340
		protected static byte[] TimeToBytes(long t)
		{
			return new byte[]
			{
				(byte)(t >> 24),
				(byte)(t >> 16),
				(byte)(t >> 8),
				(byte)t
			};
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x00033374 File Offset: 0x00032374
		public KeyExpirationTime(bool critical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.KeyExpireTime, critical, isLongLength, data)
		{
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0003338C File Offset: 0x0003238C
		public KeyExpirationTime(bool critical, long seconds)
			: base(SignatureSubpacketTag.KeyExpireTime, critical, false, KeyExpirationTime.TimeToBytes(seconds))
		{
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x000333AC File Offset: 0x000323AC
		public long Time
		{
			get
			{
				return ((long)(this.data[0] & byte.MaxValue) << 24) | ((long)(this.data[1] & byte.MaxValue) << 16) | ((long)(this.data[2] & byte.MaxValue) << 8) | (long)((ulong)this.data[3] & 255UL);
			}
		}
	}
}
