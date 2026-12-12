using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Agreement.Srp
{
	// Token: 0x020002B1 RID: 689
	public class Srp6VerifierGenerator
	{
		// Token: 0x060010EE RID: 4334 RVA: 0x0004489C File Offset: 0x0004389C
		public virtual void Init(BigInteger N, BigInteger g, IDigest digest)
		{
			this.N = N;
			this.g = g;
			this.digest = digest;
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x000448C0 File Offset: 0x000438C0
		public virtual void Init(Srp6GroupParameters group, IDigest digest)
		{
			this.Init(group.N, group.G, digest);
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x000448E0 File Offset: 0x000438E0
		public virtual BigInteger GenerateVerifier(byte[] salt, byte[] identity, byte[] password)
		{
			BigInteger bigInteger = Srp6Utilities.CalculateX(this.digest, this.N, salt, identity, password);
			return this.g.ModPow(bigInteger, this.N);
		}

		// Token: 0x04000A7A RID: 2682
		protected BigInteger N;

		// Token: 0x04000A7B RID: 2683
		protected BigInteger g;

		// Token: 0x04000A7C RID: 2684
		protected IDigest digest;
	}
}
