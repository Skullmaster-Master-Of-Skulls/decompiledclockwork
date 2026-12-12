using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020004A8 RID: 1192
	public class TlsSrpLoginParameters
	{
		// Token: 0x06002000 RID: 8192 RVA: 0x000A7C34 File Offset: 0x000A6C34
		public TlsSrpLoginParameters(Srp6GroupParameters group, BigInteger verifier, byte[] salt)
		{
			this.mGroup = group;
			this.mVerifier = verifier;
			this.mSalt = salt;
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06002001 RID: 8193 RVA: 0x000A7C5C File Offset: 0x000A6C5C
		public virtual Srp6GroupParameters Group
		{
			get
			{
				return this.mGroup;
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06002002 RID: 8194 RVA: 0x000A7C70 File Offset: 0x000A6C70
		public virtual byte[] Salt
		{
			get
			{
				return this.mSalt;
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06002003 RID: 8195 RVA: 0x000A7C84 File Offset: 0x000A6C84
		public virtual BigInteger Verifier
		{
			get
			{
				return this.mVerifier;
			}
		}

		// Token: 0x04001478 RID: 5240
		protected readonly Srp6GroupParameters mGroup;

		// Token: 0x04001479 RID: 5241
		protected readonly BigInteger mVerifier;

		// Token: 0x0400147A RID: 5242
		protected readonly byte[] mSalt;
	}
}
