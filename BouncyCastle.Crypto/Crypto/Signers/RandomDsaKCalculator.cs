using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x02000403 RID: 1027
	public class RandomDsaKCalculator : IDsaKCalculator
	{
		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001B6D RID: 7021 RVA: 0x00096098 File Offset: 0x00095098
		public virtual bool IsDeterministic
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001B6E RID: 7022 RVA: 0x000960A8 File Offset: 0x000950A8
		public virtual void Init(BigInteger n, SecureRandom random)
		{
			this.q = n;
			this.random = random;
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x000960C4 File Offset: 0x000950C4
		public virtual void Init(BigInteger n, BigInteger d, byte[] message)
		{
			throw new InvalidOperationException("Operation not supported");
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x000960DC File Offset: 0x000950DC
		public virtual BigInteger NextK()
		{
			int bitLength = this.q.BitLength;
			BigInteger bigInteger;
			do
			{
				bigInteger = new BigInteger(bitLength, this.random);
			}
			while (bigInteger.SignValue < 1 || bigInteger.CompareTo(this.q) >= 0);
			return bigInteger;
		}

		// Token: 0x040010B5 RID: 4277
		private BigInteger q;

		// Token: 0x040010B6 RID: 4278
		private SecureRandom random;
	}
}
