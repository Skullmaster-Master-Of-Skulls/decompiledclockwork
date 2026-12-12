using System;
using Org.BouncyCastle.Crypto;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005A3 RID: 1443
	public class PgpPrivateKey
	{
		// Token: 0x06002CE0 RID: 11488 RVA: 0x000EC79C File Offset: 0x000EB79C
		public PgpPrivateKey(long keyID, PublicKeyPacket publicKeyPacket, AsymmetricKeyParameter privateKey)
		{
			if (!privateKey.IsPrivate)
			{
				throw new ArgumentException("Expected a private key", "privateKey");
			}
			this.keyID = keyID;
			this.publicKeyPacket = publicKeyPacket;
			this.privateKey = privateKey;
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06002CE1 RID: 11489 RVA: 0x000EC7DC File Offset: 0x000EB7DC
		public long KeyId
		{
			get
			{
				return this.keyID;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06002CE2 RID: 11490 RVA: 0x000EC7F0 File Offset: 0x000EB7F0
		public PublicKeyPacket PublicKeyPacket
		{
			get
			{
				return this.publicKeyPacket;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06002CE3 RID: 11491 RVA: 0x000EC804 File Offset: 0x000EB804
		public AsymmetricKeyParameter Key
		{
			get
			{
				return this.privateKey;
			}
		}

		// Token: 0x04001696 RID: 5782
		private readonly long keyID;

		// Token: 0x04001697 RID: 5783
		private readonly PublicKeyPacket publicKeyPacket;

		// Token: 0x04001698 RID: 5784
		private readonly AsymmetricKeyParameter privateKey;
	}
}
