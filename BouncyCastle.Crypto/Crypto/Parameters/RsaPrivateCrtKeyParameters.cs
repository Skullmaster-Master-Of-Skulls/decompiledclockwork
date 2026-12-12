using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003D0 RID: 976
	public class RsaPrivateCrtKeyParameters : RsaKeyParameters
	{
		// Token: 0x06001A19 RID: 6681 RVA: 0x0008F3FC File Offset: 0x0008E3FC
		public RsaPrivateCrtKeyParameters(BigInteger modulus, BigInteger publicExponent, BigInteger privateExponent, BigInteger p, BigInteger q, BigInteger dP, BigInteger dQ, BigInteger qInv)
			: base(true, modulus, privateExponent)
		{
			RsaPrivateCrtKeyParameters.ValidateValue(publicExponent, "publicExponent", "exponent");
			RsaPrivateCrtKeyParameters.ValidateValue(p, "p", "P value");
			RsaPrivateCrtKeyParameters.ValidateValue(q, "q", "Q value");
			RsaPrivateCrtKeyParameters.ValidateValue(dP, "dP", "DP value");
			RsaPrivateCrtKeyParameters.ValidateValue(dQ, "dQ", "DQ value");
			RsaPrivateCrtKeyParameters.ValidateValue(qInv, "qInv", "InverseQ value");
			this.e = publicExponent;
			this.p = p;
			this.q = q;
			this.dP = dP;
			this.dQ = dQ;
			this.qInv = qInv;
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001A1A RID: 6682 RVA: 0x0008F4A8 File Offset: 0x0008E4A8
		public BigInteger PublicExponent
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06001A1B RID: 6683 RVA: 0x0008F4BC File Offset: 0x0008E4BC
		public BigInteger P
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001A1C RID: 6684 RVA: 0x0008F4D0 File Offset: 0x0008E4D0
		public BigInteger Q
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06001A1D RID: 6685 RVA: 0x0008F4E4 File Offset: 0x0008E4E4
		public BigInteger DP
		{
			get
			{
				return this.dP;
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06001A1E RID: 6686 RVA: 0x0008F4F8 File Offset: 0x0008E4F8
		public BigInteger DQ
		{
			get
			{
				return this.dQ;
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06001A1F RID: 6687 RVA: 0x0008F50C File Offset: 0x0008E50C
		public BigInteger QInv
		{
			get
			{
				return this.qInv;
			}
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x0008F520 File Offset: 0x0008E520
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			RsaPrivateCrtKeyParameters rsaPrivateCrtKeyParameters = obj as RsaPrivateCrtKeyParameters;
			return rsaPrivateCrtKeyParameters != null && (rsaPrivateCrtKeyParameters.DP.Equals(this.dP) && rsaPrivateCrtKeyParameters.DQ.Equals(this.dQ) && rsaPrivateCrtKeyParameters.Exponent.Equals(base.Exponent) && rsaPrivateCrtKeyParameters.Modulus.Equals(base.Modulus) && rsaPrivateCrtKeyParameters.P.Equals(this.p) && rsaPrivateCrtKeyParameters.Q.Equals(this.q) && rsaPrivateCrtKeyParameters.PublicExponent.Equals(this.e)) && rsaPrivateCrtKeyParameters.QInv.Equals(this.qInv);
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x0008F5DC File Offset: 0x0008E5DC
		public override int GetHashCode()
		{
			return this.DP.GetHashCode() ^ this.DQ.GetHashCode() ^ base.Exponent.GetHashCode() ^ base.Modulus.GetHashCode() ^ this.P.GetHashCode() ^ this.Q.GetHashCode() ^ this.PublicExponent.GetHashCode() ^ this.QInv.GetHashCode();
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x0008F648 File Offset: 0x0008E648
		private static void ValidateValue(BigInteger x, string name, string desc)
		{
			if (x == null)
			{
				throw new ArgumentNullException(name);
			}
			if (x.SignValue <= 0)
			{
				throw new ArgumentException("Not a valid RSA " + desc, name);
			}
		}

		// Token: 0x04000FD8 RID: 4056
		private readonly BigInteger e;

		// Token: 0x04000FD9 RID: 4057
		private readonly BigInteger p;

		// Token: 0x04000FDA RID: 4058
		private readonly BigInteger q;

		// Token: 0x04000FDB RID: 4059
		private readonly BigInteger dP;

		// Token: 0x04000FDC RID: 4060
		private readonly BigInteger dQ;

		// Token: 0x04000FDD RID: 4061
		private readonly BigInteger qInv;
	}
}
