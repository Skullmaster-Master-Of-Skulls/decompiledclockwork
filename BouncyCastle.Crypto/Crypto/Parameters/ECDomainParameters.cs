using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003AD RID: 941
	public class ECDomainParameters
	{
		// Token: 0x0600196B RID: 6507 RVA: 0x0008DACC File Offset: 0x0008CACC
		public ECDomainParameters(ECCurve curve, ECPoint g, BigInteger n)
			: this(curve, g, n, BigInteger.One)
		{
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x0008DAE8 File Offset: 0x0008CAE8
		public ECDomainParameters(ECCurve curve, ECPoint g, BigInteger n, BigInteger h)
			: this(curve, g, n, h, null)
		{
		}

		// Token: 0x0600196D RID: 6509 RVA: 0x0008DB04 File Offset: 0x0008CB04
		public ECDomainParameters(ECCurve curve, ECPoint g, BigInteger n, BigInteger h, byte[] seed)
		{
			if (curve == null)
			{
				throw new ArgumentNullException("curve");
			}
			if (g == null)
			{
				throw new ArgumentNullException("g");
			}
			if (n == null)
			{
				throw new ArgumentNullException("n");
			}
			if (h == null)
			{
				throw new ArgumentNullException("h");
			}
			this.curve = curve;
			this.g = g.Normalize();
			this.n = n;
			this.h = h;
			this.seed = Arrays.Clone(seed);
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x0600196E RID: 6510 RVA: 0x0008DB80 File Offset: 0x0008CB80
		public ECCurve Curve
		{
			get
			{
				return this.curve;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x0600196F RID: 6511 RVA: 0x0008DB94 File Offset: 0x0008CB94
		public ECPoint G
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001970 RID: 6512 RVA: 0x0008DBA8 File Offset: 0x0008CBA8
		public BigInteger N
		{
			get
			{
				return this.n;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001971 RID: 6513 RVA: 0x0008DBBC File Offset: 0x0008CBBC
		public BigInteger H
		{
			get
			{
				return this.h;
			}
		}

		// Token: 0x06001972 RID: 6514 RVA: 0x0008DBD0 File Offset: 0x0008CBD0
		public byte[] GetSeed()
		{
			return Arrays.Clone(this.seed);
		}

		// Token: 0x06001973 RID: 6515 RVA: 0x0008DBE8 File Offset: 0x0008CBE8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ECDomainParameters ecdomainParameters = obj as ECDomainParameters;
			return ecdomainParameters != null && this.Equals(ecdomainParameters);
		}

		// Token: 0x06001974 RID: 6516 RVA: 0x0008DC10 File Offset: 0x0008CC10
		protected bool Equals(ECDomainParameters other)
		{
			return this.curve.Equals(other.curve) && this.g.Equals(other.g) && this.n.Equals(other.n) && this.h.Equals(other.h) && Arrays.AreEqual(this.seed, other.seed);
		}

		// Token: 0x06001975 RID: 6517 RVA: 0x0008DC7C File Offset: 0x0008CC7C
		public override int GetHashCode()
		{
			return this.curve.GetHashCode() ^ this.g.GetHashCode() ^ this.n.GetHashCode() ^ this.h.GetHashCode() ^ Arrays.GetHashCode(this.seed);
		}

		// Token: 0x04000F92 RID: 3986
		internal ECCurve curve;

		// Token: 0x04000F93 RID: 3987
		internal byte[] seed;

		// Token: 0x04000F94 RID: 3988
		internal ECPoint g;

		// Token: 0x04000F95 RID: 3989
		internal BigInteger n;

		// Token: 0x04000F96 RID: 3990
		internal BigInteger h;
	}
}
