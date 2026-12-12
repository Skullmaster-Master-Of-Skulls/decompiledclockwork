using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Agreement.Srp
{
	// Token: 0x020002AE RID: 686
	public class Srp6Server
	{
		// Token: 0x060010D4 RID: 4308 RVA: 0x0004423C File Offset: 0x0004323C
		public virtual void Init(BigInteger N, BigInteger g, BigInteger v, IDigest digest, SecureRandom random)
		{
			this.N = N;
			this.g = g;
			this.v = v;
			this.random = random;
			this.digest = digest;
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x00044270 File Offset: 0x00043270
		public virtual void Init(Srp6GroupParameters group, BigInteger v, IDigest digest, SecureRandom random)
		{
			this.Init(group.N, group.G, v, digest, random);
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x00044294 File Offset: 0x00043294
		public virtual BigInteger GenerateServerCredentials()
		{
			BigInteger bigInteger = Srp6Utilities.CalculateK(this.digest, this.N, this.g);
			this.privB = this.SelectPrivateValue();
			this.pubB = bigInteger.Multiply(this.v).Mod(this.N).Add(this.g.ModPow(this.privB, this.N))
				.Mod(this.N);
			return this.pubB;
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x00044310 File Offset: 0x00043310
		public virtual BigInteger CalculateSecret(BigInteger clientA)
		{
			this.A = Srp6Utilities.ValidatePublicValue(this.N, clientA);
			this.u = Srp6Utilities.CalculateU(this.digest, this.N, this.A, this.pubB);
			this.S = this.CalculateS();
			return this.S;
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x00044364 File Offset: 0x00043364
		protected virtual BigInteger SelectPrivateValue()
		{
			return Srp6Utilities.GeneratePrivateValue(this.digest, this.N, this.g, this.random);
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x00044390 File Offset: 0x00043390
		private BigInteger CalculateS()
		{
			return this.v.ModPow(this.u, this.N).Multiply(this.A).Mod(this.N)
				.ModPow(this.privB, this.N);
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x000443DC File Offset: 0x000433DC
		public virtual bool VerifyClientEvidenceMessage(BigInteger clientM1)
		{
			if (this.A == null || this.pubB == null || this.S == null)
			{
				throw new CryptoException("Impossible to compute and verify M1: some data are missing from the previous operations (A,B,S)");
			}
			BigInteger bigInteger = Srp6Utilities.CalculateM1(this.digest, this.N, this.A, this.pubB, this.S);
			if (bigInteger.Equals(clientM1))
			{
				this.M1 = clientM1;
				return true;
			}
			return false;
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x00044444 File Offset: 0x00043444
		public virtual BigInteger CalculateServerEvidenceMessage()
		{
			if (this.A == null || this.M1 == null || this.S == null)
			{
				throw new CryptoException("Impossible to compute M2: some data are missing from the previous operations (A,M1,S)");
			}
			this.M2 = Srp6Utilities.CalculateM2(this.digest, this.N, this.A, this.M1, this.S);
			return this.M2;
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x000444A4 File Offset: 0x000434A4
		public virtual BigInteger CalculateSessionKey()
		{
			if (this.S == null || this.M1 == null || this.M2 == null)
			{
				throw new CryptoException("Impossible to compute Key: some data are missing from the previous operations (S,M1,M2)");
			}
			this.Key = Srp6Utilities.CalculateKey(this.digest, this.N, this.S);
			return this.Key;
		}

		// Token: 0x04000A58 RID: 2648
		protected BigInteger N;

		// Token: 0x04000A59 RID: 2649
		protected BigInteger g;

		// Token: 0x04000A5A RID: 2650
		protected BigInteger v;

		// Token: 0x04000A5B RID: 2651
		protected SecureRandom random;

		// Token: 0x04000A5C RID: 2652
		protected IDigest digest;

		// Token: 0x04000A5D RID: 2653
		protected BigInteger A;

		// Token: 0x04000A5E RID: 2654
		protected BigInteger privB;

		// Token: 0x04000A5F RID: 2655
		protected BigInteger pubB;

		// Token: 0x04000A60 RID: 2656
		protected BigInteger u;

		// Token: 0x04000A61 RID: 2657
		protected BigInteger S;

		// Token: 0x04000A62 RID: 2658
		protected BigInteger M1;

		// Token: 0x04000A63 RID: 2659
		protected BigInteger M2;

		// Token: 0x04000A64 RID: 2660
		protected BigInteger Key;
	}
}
