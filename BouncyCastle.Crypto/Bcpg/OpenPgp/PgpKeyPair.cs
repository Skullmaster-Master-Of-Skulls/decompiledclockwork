using System;
using Org.BouncyCastle.Crypto;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x02000597 RID: 1431
	public class PgpKeyPair
	{
		// Token: 0x06002C92 RID: 11410 RVA: 0x000EB424 File Offset: 0x000EA424
		public PgpKeyPair(PublicKeyAlgorithmTag algorithm, AsymmetricCipherKeyPair keyPair, DateTime time)
			: this(algorithm, keyPair.Public, keyPair.Private, time)
		{
		}

		// Token: 0x06002C93 RID: 11411 RVA: 0x000EB448 File Offset: 0x000EA448
		public PgpKeyPair(PublicKeyAlgorithmTag algorithm, AsymmetricKeyParameter pubKey, AsymmetricKeyParameter privKey, DateTime time)
		{
			this.pub = new PgpPublicKey(algorithm, pubKey, time);
			this.priv = new PgpPrivateKey(this.pub.KeyId, this.pub.PublicKeyPacket, privKey);
		}

		// Token: 0x06002C94 RID: 11412 RVA: 0x000EB48C File Offset: 0x000EA48C
		public PgpKeyPair(PgpPublicKey pub, PgpPrivateKey priv)
		{
			this.pub = pub;
			this.priv = priv;
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06002C95 RID: 11413 RVA: 0x000EB4B0 File Offset: 0x000EA4B0
		public long KeyId
		{
			get
			{
				return this.pub.KeyId;
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06002C96 RID: 11414 RVA: 0x000EB4C8 File Offset: 0x000EA4C8
		public PgpPublicKey PublicKey
		{
			get
			{
				return this.pub;
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06002C97 RID: 11415 RVA: 0x000EB4DC File Offset: 0x000EA4DC
		public PgpPrivateKey PrivateKey
		{
			get
			{
				return this.priv;
			}
		}

		// Token: 0x04001676 RID: 5750
		private readonly PgpPublicKey pub;

		// Token: 0x04001677 RID: 5751
		private readonly PgpPrivateKey priv;
	}
}
