using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003BB RID: 955
	public class Gost3410PublicKeyParameters : Gost3410KeyParameters
	{
		// Token: 0x060019C6 RID: 6598 RVA: 0x0008E94C File Offset: 0x0008D94C
		public Gost3410PublicKeyParameters(BigInteger y, Gost3410Parameters parameters)
			: base(false, parameters)
		{
			if (y.SignValue < 1 || y.CompareTo(base.Parameters.P) >= 0)
			{
				throw new ArgumentException("Invalid y for GOST3410 public key", "y");
			}
			this.y = y;
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x0008E998 File Offset: 0x0008D998
		public Gost3410PublicKeyParameters(BigInteger y, DerObjectIdentifier publicKeyParamSet)
			: base(false, publicKeyParamSet)
		{
			if (y.SignValue < 1 || y.CompareTo(base.Parameters.P) >= 0)
			{
				throw new ArgumentException("Invalid y for GOST3410 public key", "y");
			}
			this.y = y;
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x060019C8 RID: 6600 RVA: 0x0008E9E4 File Offset: 0x0008D9E4
		public BigInteger Y
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x04000FAF RID: 4015
		private readonly BigInteger y;
	}
}
