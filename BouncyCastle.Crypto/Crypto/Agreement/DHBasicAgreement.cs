using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Agreement
{
	// Token: 0x020002B4 RID: 692
	public class DHBasicAgreement : IBasicAgreement
	{
		// Token: 0x060010F8 RID: 4344 RVA: 0x00044A7C File Offset: 0x00043A7C
		public virtual void Init(ICipherParameters parameters)
		{
			if (parameters is ParametersWithRandom)
			{
				parameters = ((ParametersWithRandom)parameters).Parameters;
			}
			if (!(parameters is DHPrivateKeyParameters))
			{
				throw new ArgumentException("DHEngine expects DHPrivateKeyParameters");
			}
			this.key = (DHPrivateKeyParameters)parameters;
			this.dhParams = this.key.Parameters;
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x00044AD0 File Offset: 0x00043AD0
		public virtual int GetFieldSize()
		{
			return (this.key.Parameters.P.BitLength + 7) / 8;
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x00044AF8 File Offset: 0x00043AF8
		public virtual BigInteger CalculateAgreement(ICipherParameters pubKey)
		{
			if (this.key == null)
			{
				throw new InvalidOperationException("Agreement algorithm not initialised");
			}
			DHPublicKeyParameters dhpublicKeyParameters = (DHPublicKeyParameters)pubKey;
			if (!dhpublicKeyParameters.Parameters.Equals(this.dhParams))
			{
				throw new ArgumentException("Diffie-Hellman public key has wrong parameters.");
			}
			return dhpublicKeyParameters.Y.ModPow(this.key.X, this.dhParams.P);
		}

		// Token: 0x04000A81 RID: 2689
		private DHPrivateKeyParameters key;

		// Token: 0x04000A82 RID: 2690
		private DHParameters dhParams;
	}
}
