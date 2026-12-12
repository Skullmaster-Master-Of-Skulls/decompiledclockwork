using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200041F RID: 1055
	public class BasicTlsPskIdentity : TlsPskIdentity
	{
		// Token: 0x06001C5D RID: 7261 RVA: 0x00097944 File Offset: 0x00096944
		public BasicTlsPskIdentity(byte[] identity, byte[] psk)
		{
			this.mIdentity = Arrays.Clone(identity);
			this.mPsk = Arrays.Clone(psk);
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x00097970 File Offset: 0x00096970
		public BasicTlsPskIdentity(string identity, byte[] psk)
		{
			this.mIdentity = Strings.ToUtf8ByteArray(identity);
			this.mPsk = Arrays.Clone(psk);
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x0009799C File Offset: 0x0009699C
		public virtual void SkipIdentityHint()
		{
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x000979AC File Offset: 0x000969AC
		public virtual void NotifyIdentityHint(byte[] psk_identity_hint)
		{
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x000979BC File Offset: 0x000969BC
		public virtual byte[] GetPskIdentity()
		{
			return this.mIdentity;
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x000979D0 File Offset: 0x000969D0
		public virtual byte[] GetPsk()
		{
			return this.mPsk;
		}

		// Token: 0x04001112 RID: 4370
		protected byte[] mIdentity;

		// Token: 0x04001113 RID: 4371
		protected byte[] mPsk;
	}
}
