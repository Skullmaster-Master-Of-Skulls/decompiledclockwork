using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003A9 RID: 937
	public class DsaParameters : ICipherParameters
	{
		// Token: 0x06001950 RID: 6480 RVA: 0x0008D6E0 File Offset: 0x0008C6E0
		public DsaParameters(BigInteger p, BigInteger q, BigInteger g)
			: this(p, q, g, null)
		{
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x0008D6F8 File Offset: 0x0008C6F8
		public DsaParameters(BigInteger p, BigInteger q, BigInteger g, DsaValidationParameters parameters)
		{
			if (p == null)
			{
				throw new ArgumentNullException("p");
			}
			if (q == null)
			{
				throw new ArgumentNullException("q");
			}
			if (g == null)
			{
				throw new ArgumentNullException("g");
			}
			this.p = p;
			this.q = q;
			this.g = g;
			this.validation = parameters;
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001952 RID: 6482 RVA: 0x0008D754 File Offset: 0x0008C754
		public BigInteger P
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001953 RID: 6483 RVA: 0x0008D768 File Offset: 0x0008C768
		public BigInteger Q
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001954 RID: 6484 RVA: 0x0008D77C File Offset: 0x0008C77C
		public BigInteger G
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001955 RID: 6485 RVA: 0x0008D790 File Offset: 0x0008C790
		public DsaValidationParameters ValidationParameters
		{
			get
			{
				return this.validation;
			}
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x0008D7A4 File Offset: 0x0008C7A4
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DsaParameters dsaParameters = obj as DsaParameters;
			return dsaParameters != null && this.Equals(dsaParameters);
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x0008D7CC File Offset: 0x0008C7CC
		protected bool Equals(DsaParameters other)
		{
			return this.p.Equals(other.p) && this.q.Equals(other.q) && this.g.Equals(other.g);
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x0008D814 File Offset: 0x0008C814
		public override int GetHashCode()
		{
			return this.p.GetHashCode() ^ this.q.GetHashCode() ^ this.g.GetHashCode();
		}

		// Token: 0x04000F89 RID: 3977
		private readonly BigInteger p;

		// Token: 0x04000F8A RID: 3978
		private readonly BigInteger q;

		// Token: 0x04000F8B RID: 3979
		private readonly BigInteger g;

		// Token: 0x04000F8C RID: 3980
		private readonly DsaValidationParameters validation;
	}
}
