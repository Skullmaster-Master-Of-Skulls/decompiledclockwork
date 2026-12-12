using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003B0 RID: 944
	public class ECPrivateKeyParameters : ECKeyParameters
	{
		// Token: 0x06001986 RID: 6534 RVA: 0x0008DFA0 File Offset: 0x0008CFA0
		public ECPrivateKeyParameters(BigInteger d, ECDomainParameters parameters)
			: this("EC", d, parameters)
		{
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x0008DFBC File Offset: 0x0008CFBC
		[Obsolete("Use version with explicit 'algorithm' parameter")]
		public ECPrivateKeyParameters(BigInteger d, DerObjectIdentifier publicKeyParamSet)
			: base("ECGOST3410", true, publicKeyParamSet)
		{
			if (d == null)
			{
				throw new ArgumentNullException("d");
			}
			this.d = d;
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x0008DFEC File Offset: 0x0008CFEC
		public ECPrivateKeyParameters(string algorithm, BigInteger d, ECDomainParameters parameters)
			: base(algorithm, true, parameters)
		{
			if (d == null)
			{
				throw new ArgumentNullException("d");
			}
			this.d = d;
		}

		// Token: 0x06001989 RID: 6537 RVA: 0x0008E018 File Offset: 0x0008D018
		public ECPrivateKeyParameters(string algorithm, BigInteger d, DerObjectIdentifier publicKeyParamSet)
			: base(algorithm, true, publicKeyParamSet)
		{
			if (d == null)
			{
				throw new ArgumentNullException("d");
			}
			this.d = d;
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x0600198A RID: 6538 RVA: 0x0008E044 File Offset: 0x0008D044
		public BigInteger D
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x0008E058 File Offset: 0x0008D058
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ECPrivateKeyParameters ecprivateKeyParameters = obj as ECPrivateKeyParameters;
			return ecprivateKeyParameters != null && this.Equals(ecprivateKeyParameters);
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x0008E080 File Offset: 0x0008D080
		protected bool Equals(ECPrivateKeyParameters other)
		{
			return this.d.Equals(other.d) && base.Equals(other);
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x0008E0AC File Offset: 0x0008D0AC
		public override int GetHashCode()
		{
			return this.d.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x04000F9D RID: 3997
		private readonly BigInteger d;
	}
}
