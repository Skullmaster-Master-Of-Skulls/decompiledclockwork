using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003CF RID: 975
	public class RsaKeyParameters : AsymmetricKeyParameter
	{
		// Token: 0x06001A14 RID: 6676 RVA: 0x0008F2E0 File Offset: 0x0008E2E0
		public RsaKeyParameters(bool isPrivate, BigInteger modulus, BigInteger exponent)
			: base(isPrivate)
		{
			if (modulus == null)
			{
				throw new ArgumentNullException("modulus");
			}
			if (exponent == null)
			{
				throw new ArgumentNullException("exponent");
			}
			if (modulus.SignValue <= 0)
			{
				throw new ArgumentException("Not a valid RSA modulus", "modulus");
			}
			if (exponent.SignValue <= 0)
			{
				throw new ArgumentException("Not a valid RSA exponent", "exponent");
			}
			this.modulus = modulus;
			this.exponent = exponent;
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06001A15 RID: 6677 RVA: 0x0008F350 File Offset: 0x0008E350
		public BigInteger Modulus
		{
			get
			{
				return this.modulus;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06001A16 RID: 6678 RVA: 0x0008F364 File Offset: 0x0008E364
		public BigInteger Exponent
		{
			get
			{
				return this.exponent;
			}
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x0008F378 File Offset: 0x0008E378
		public override bool Equals(object obj)
		{
			RsaKeyParameters rsaKeyParameters = obj as RsaKeyParameters;
			return rsaKeyParameters != null && (rsaKeyParameters.IsPrivate == base.IsPrivate && rsaKeyParameters.Modulus.Equals(this.modulus)) && rsaKeyParameters.Exponent.Equals(this.exponent);
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x0008F3C8 File Offset: 0x0008E3C8
		public override int GetHashCode()
		{
			return this.modulus.GetHashCode() ^ this.exponent.GetHashCode() ^ base.IsPrivate.GetHashCode();
		}

		// Token: 0x04000FD6 RID: 4054
		private readonly BigInteger modulus;

		// Token: 0x04000FD7 RID: 4055
		private readonly BigInteger exponent;
	}
}
