using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Agreement.Srp
{
	// Token: 0x020002AD RID: 685
	public class Srp6Client
	{
		// Token: 0x060010CA RID: 4298 RVA: 0x00043F54 File Offset: 0x00042F54
		public virtual void Init(BigInteger N, BigInteger g, IDigest digest, SecureRandom random)
		{
			this.N = N;
			this.g = g;
			this.digest = digest;
			this.random = random;
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x00043F80 File Offset: 0x00042F80
		public virtual void Init(Srp6GroupParameters group, IDigest digest, SecureRandom random)
		{
			this.Init(group.N, group.G, digest, random);
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x00043FA4 File Offset: 0x00042FA4
		public virtual BigInteger GenerateClientCredentials(byte[] salt, byte[] identity, byte[] password)
		{
			this.x = Srp6Utilities.CalculateX(this.digest, this.N, salt, identity, password);
			this.privA = this.SelectPrivateValue();
			this.pubA = this.g.ModPow(this.privA, this.N);
			return this.pubA;
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x00043FFC File Offset: 0x00042FFC
		public virtual BigInteger CalculateSecret(BigInteger serverB)
		{
			this.B = Srp6Utilities.ValidatePublicValue(this.N, serverB);
			this.u = Srp6Utilities.CalculateU(this.digest, this.N, this.pubA, this.B);
			this.S = this.CalculateS();
			return this.S;
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x00044050 File Offset: 0x00043050
		protected virtual BigInteger SelectPrivateValue()
		{
			return Srp6Utilities.GeneratePrivateValue(this.digest, this.N, this.g, this.random);
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x0004407C File Offset: 0x0004307C
		private BigInteger CalculateS()
		{
			BigInteger bigInteger = Srp6Utilities.CalculateK(this.digest, this.N, this.g);
			BigInteger bigInteger2 = this.u.Multiply(this.x).Add(this.privA);
			BigInteger bigInteger3 = this.g.ModPow(this.x, this.N).Multiply(bigInteger).Mod(this.N);
			return this.B.Subtract(bigInteger3).Mod(this.N).ModPow(bigInteger2, this.N);
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x0004410C File Offset: 0x0004310C
		public virtual BigInteger CalculateClientEvidenceMessage()
		{
			if (this.pubA == null || this.B == null || this.S == null)
			{
				throw new CryptoException("Impossible to compute M1: some data are missing from the previous operations (A,B,S)");
			}
			this.M1 = Srp6Utilities.CalculateM1(this.digest, this.N, this.pubA, this.B, this.S);
			return this.M1;
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x0004416C File Offset: 0x0004316C
		public virtual bool VerifyServerEvidenceMessage(BigInteger serverM2)
		{
			if (this.pubA == null || this.M1 == null || this.S == null)
			{
				throw new CryptoException("Impossible to compute and verify M2: some data are missing from the previous operations (A,M1,S)");
			}
			BigInteger bigInteger = Srp6Utilities.CalculateM2(this.digest, this.N, this.pubA, this.M1, this.S);
			if (bigInteger.Equals(serverM2))
			{
				this.M2 = serverM2;
				return true;
			}
			return false;
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x000441D4 File Offset: 0x000431D4
		public virtual BigInteger CalculateSessionKey()
		{
			if (this.S == null || this.M1 == null || this.M2 == null)
			{
				throw new CryptoException("Impossible to compute Key: some data are missing from the previous operations (S,M1,M2)");
			}
			this.Key = Srp6Utilities.CalculateKey(this.digest, this.N, this.S);
			return this.Key;
		}

		// Token: 0x04000A4B RID: 2635
		protected BigInteger N;

		// Token: 0x04000A4C RID: 2636
		protected BigInteger g;

		// Token: 0x04000A4D RID: 2637
		protected BigInteger privA;

		// Token: 0x04000A4E RID: 2638
		protected BigInteger pubA;

		// Token: 0x04000A4F RID: 2639
		protected BigInteger B;

		// Token: 0x04000A50 RID: 2640
		protected BigInteger x;

		// Token: 0x04000A51 RID: 2641
		protected BigInteger u;

		// Token: 0x04000A52 RID: 2642
		protected BigInteger S;

		// Token: 0x04000A53 RID: 2643
		protected BigInteger M1;

		// Token: 0x04000A54 RID: 2644
		protected BigInteger M2;

		// Token: 0x04000A55 RID: 2645
		protected BigInteger Key;

		// Token: 0x04000A56 RID: 2646
		protected IDigest digest;

		// Token: 0x04000A57 RID: 2647
		protected SecureRandom random;
	}
}
