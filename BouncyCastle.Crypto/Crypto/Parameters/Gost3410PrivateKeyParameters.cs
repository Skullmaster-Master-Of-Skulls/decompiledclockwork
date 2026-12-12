using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003BA RID: 954
	public class Gost3410PrivateKeyParameters : Gost3410KeyParameters
	{
		// Token: 0x060019C3 RID: 6595 RVA: 0x0008E888 File Offset: 0x0008D888
		public Gost3410PrivateKeyParameters(BigInteger x, Gost3410Parameters parameters)
			: base(true, parameters)
		{
			if (x.SignValue < 1 || x.BitLength > 256 || x.CompareTo(base.Parameters.Q) >= 0)
			{
				throw new ArgumentException("Invalid x for GOST3410 private key", "x");
			}
			this.x = x;
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x0008E8E0 File Offset: 0x0008D8E0
		public Gost3410PrivateKeyParameters(BigInteger x, DerObjectIdentifier publicKeyParamSet)
			: base(true, publicKeyParamSet)
		{
			if (x.SignValue < 1 || x.BitLength > 256 || x.CompareTo(base.Parameters.Q) >= 0)
			{
				throw new ArgumentException("Invalid x for GOST3410 private key", "x");
			}
			this.x = x;
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x060019C5 RID: 6597 RVA: 0x0008E938 File Offset: 0x0008D938
		public BigInteger X
		{
			get
			{
				return this.x;
			}
		}

		// Token: 0x04000FAE RID: 4014
		private readonly BigInteger x;
	}
}
