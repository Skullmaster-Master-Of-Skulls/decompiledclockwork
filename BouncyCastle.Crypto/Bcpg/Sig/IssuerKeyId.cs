using System;

namespace Org.BouncyCastle.Bcpg.Sig
{
	// Token: 0x0200020A RID: 522
	public class IssuerKeyId : SignatureSubpacket
	{
		// Token: 0x06000D09 RID: 3337 RVA: 0x00033210 File Offset: 0x00032210
		protected static byte[] KeyIdToBytes(long keyId)
		{
			return new byte[]
			{
				(byte)(keyId >> 56),
				(byte)(keyId >> 48),
				(byte)(keyId >> 40),
				(byte)(keyId >> 32),
				(byte)(keyId >> 24),
				(byte)(keyId >> 16),
				(byte)(keyId >> 8),
				(byte)keyId
			};
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00033264 File Offset: 0x00032264
		public IssuerKeyId(bool critical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.IssuerKeyId, critical, isLongLength, data)
		{
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0003327C File Offset: 0x0003227C
		public IssuerKeyId(bool critical, long keyId)
			: base(SignatureSubpacketTag.IssuerKeyId, critical, false, IssuerKeyId.KeyIdToBytes(keyId))
		{
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x0003329C File Offset: 0x0003229C
		public long KeyId
		{
			get
			{
				return ((long)(this.data[0] & byte.MaxValue) << 56) | ((long)(this.data[1] & byte.MaxValue) << 48) | ((long)(this.data[2] & byte.MaxValue) << 40) | ((long)(this.data[3] & byte.MaxValue) << 32) | ((long)(this.data[4] & byte.MaxValue) << 24) | ((long)(this.data[5] & byte.MaxValue) << 16) | ((long)(this.data[6] & byte.MaxValue) << 8) | (long)((ulong)this.data[7] & 255UL);
			}
		}
	}
}
