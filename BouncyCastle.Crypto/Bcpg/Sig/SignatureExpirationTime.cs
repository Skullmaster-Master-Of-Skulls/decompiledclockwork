using System;

namespace Org.BouncyCastle.Bcpg.Sig
{
	// Token: 0x02000216 RID: 534
	public class SignatureExpirationTime : SignatureSubpacket
	{
		// Token: 0x06000D37 RID: 3383 RVA: 0x00033A5C File Offset: 0x00032A5C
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

		// Token: 0x06000D38 RID: 3384 RVA: 0x00033A90 File Offset: 0x00032A90
		public SignatureExpirationTime(bool critical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.ExpireTime, critical, isLongLength, data)
		{
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x00033AA8 File Offset: 0x00032AA8
		public SignatureExpirationTime(bool critical, long seconds)
			: base(SignatureSubpacketTag.ExpireTime, critical, false, SignatureExpirationTime.TimeToBytes(seconds))
		{
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000D3A RID: 3386 RVA: 0x00033AC4 File Offset: 0x00032AC4
		public long Time
		{
			get
			{
				return ((long)(this.data[0] & byte.MaxValue) << 24) | ((long)(this.data[1] & byte.MaxValue) << 16) | ((long)(this.data[2] & byte.MaxValue) << 8) | (long)((ulong)this.data[3] & 255UL);
			}
		}
	}
}
