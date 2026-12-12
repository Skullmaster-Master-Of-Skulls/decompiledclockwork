using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020004B2 RID: 1202
	public class AsymmetricCipherKeyPair
	{
		// Token: 0x060020D5 RID: 8405 RVA: 0x000ABA8C File Offset: 0x000AAA8C
		public AsymmetricCipherKeyPair(AsymmetricKeyParameter publicParameter, AsymmetricKeyParameter privateParameter)
		{
			if (publicParameter.IsPrivate)
			{
				throw new ArgumentException("Expected a public key", "publicParameter");
			}
			if (!privateParameter.IsPrivate)
			{
				throw new ArgumentException("Expected a private key", "privateParameter");
			}
			this.publicParameter = publicParameter;
			this.privateParameter = privateParameter;
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x060020D6 RID: 8406 RVA: 0x000ABAE0 File Offset: 0x000AAAE0
		public AsymmetricKeyParameter Public
		{
			get
			{
				return this.publicParameter;
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x060020D7 RID: 8407 RVA: 0x000ABAF4 File Offset: 0x000AAAF4
		public AsymmetricKeyParameter Private
		{
			get
			{
				return this.privateParameter;
			}
		}

		// Token: 0x0400148E RID: 5262
		private readonly AsymmetricKeyParameter publicParameter;

		// Token: 0x0400148F RID: 5263
		private readonly AsymmetricKeyParameter privateParameter;
	}
}
