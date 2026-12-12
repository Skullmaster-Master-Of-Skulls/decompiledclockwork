using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math.EC;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003B1 RID: 945
	public class ECPublicKeyParameters : ECKeyParameters
	{
		// Token: 0x0600198E RID: 6542 RVA: 0x0008E0CC File Offset: 0x0008D0CC
		public ECPublicKeyParameters(ECPoint q, ECDomainParameters parameters)
			: this("EC", q, parameters)
		{
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x0008E0E8 File Offset: 0x0008D0E8
		[Obsolete("Use version with explicit 'algorithm' parameter")]
		public ECPublicKeyParameters(ECPoint q, DerObjectIdentifier publicKeyParamSet)
			: base("ECGOST3410", false, publicKeyParamSet)
		{
			if (q == null)
			{
				throw new ArgumentNullException("q");
			}
			this.q = q.Normalize();
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x0008E11C File Offset: 0x0008D11C
		public ECPublicKeyParameters(string algorithm, ECPoint q, ECDomainParameters parameters)
			: base(algorithm, false, parameters)
		{
			if (q == null)
			{
				throw new ArgumentNullException("q");
			}
			this.q = q.Normalize();
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x0008E14C File Offset: 0x0008D14C
		public ECPublicKeyParameters(string algorithm, ECPoint q, DerObjectIdentifier publicKeyParamSet)
			: base(algorithm, false, publicKeyParamSet)
		{
			if (q == null)
			{
				throw new ArgumentNullException("q");
			}
			this.q = q.Normalize();
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06001992 RID: 6546 RVA: 0x0008E17C File Offset: 0x0008D17C
		public ECPoint Q
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x0008E190 File Offset: 0x0008D190
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ECPublicKeyParameters ecpublicKeyParameters = obj as ECPublicKeyParameters;
			return ecpublicKeyParameters != null && this.Equals(ecpublicKeyParameters);
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x0008E1B8 File Offset: 0x0008D1B8
		protected bool Equals(ECPublicKeyParameters other)
		{
			return this.q.Equals(other.q) && base.Equals(other);
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x0008E1E4 File Offset: 0x0008D1E4
		public override int GetHashCode()
		{
			return this.q.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x04000F9E RID: 3998
		private readonly ECPoint q;
	}
}
