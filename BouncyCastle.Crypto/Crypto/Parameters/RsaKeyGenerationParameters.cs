using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003CE RID: 974
	public class RsaKeyGenerationParameters : KeyGenerationParameters
	{
		// Token: 0x06001A0F RID: 6671 RVA: 0x0008F230 File Offset: 0x0008E230
		public RsaKeyGenerationParameters(BigInteger publicExponent, SecureRandom random, int strength, int certainty)
			: base(random, strength)
		{
			this.publicExponent = publicExponent;
			this.certainty = certainty;
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06001A10 RID: 6672 RVA: 0x0008F254 File Offset: 0x0008E254
		public BigInteger PublicExponent
		{
			get
			{
				return this.publicExponent;
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06001A11 RID: 6673 RVA: 0x0008F268 File Offset: 0x0008E268
		public int Certainty
		{
			get
			{
				return this.certainty;
			}
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x0008F27C File Offset: 0x0008E27C
		public override bool Equals(object obj)
		{
			RsaKeyGenerationParameters rsaKeyGenerationParameters = obj as RsaKeyGenerationParameters;
			return rsaKeyGenerationParameters != null && this.certainty == rsaKeyGenerationParameters.certainty && this.publicExponent.Equals(rsaKeyGenerationParameters.publicExponent);
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x0008F2B8 File Offset: 0x0008E2B8
		public override int GetHashCode()
		{
			return this.certainty.GetHashCode() ^ this.publicExponent.GetHashCode();
		}

		// Token: 0x04000FD4 RID: 4052
		private readonly BigInteger publicExponent;

		// Token: 0x04000FD5 RID: 4053
		private readonly int certainty;
	}
}
