using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003B9 RID: 953
	public class Gost3410Parameters : ICipherParameters
	{
		// Token: 0x060019BA RID: 6586 RVA: 0x0008E724 File Offset: 0x0008D724
		public Gost3410Parameters(BigInteger p, BigInteger q, BigInteger a)
			: this(p, q, a, null)
		{
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x0008E73C File Offset: 0x0008D73C
		public Gost3410Parameters(BigInteger p, BigInteger q, BigInteger a, Gost3410ValidationParameters validation)
		{
			if (p == null)
			{
				throw new ArgumentNullException("p");
			}
			if (q == null)
			{
				throw new ArgumentNullException("q");
			}
			if (a == null)
			{
				throw new ArgumentNullException("a");
			}
			this.p = p;
			this.q = q;
			this.a = a;
			this.validation = validation;
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x060019BC RID: 6588 RVA: 0x0008E798 File Offset: 0x0008D798
		public BigInteger P
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x060019BD RID: 6589 RVA: 0x0008E7AC File Offset: 0x0008D7AC
		public BigInteger Q
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x060019BE RID: 6590 RVA: 0x0008E7C0 File Offset: 0x0008D7C0
		public BigInteger A
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x0008E7D4 File Offset: 0x0008D7D4
		public Gost3410ValidationParameters ValidationParameters
		{
			get
			{
				return this.validation;
			}
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x0008E7E8 File Offset: 0x0008D7E8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			Gost3410Parameters gost3410Parameters = obj as Gost3410Parameters;
			return gost3410Parameters != null && this.Equals(gost3410Parameters);
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x0008E810 File Offset: 0x0008D810
		protected bool Equals(Gost3410Parameters other)
		{
			return this.p.Equals(other.p) && this.q.Equals(other.q) && this.a.Equals(other.a);
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x0008E858 File Offset: 0x0008D858
		public override int GetHashCode()
		{
			return this.p.GetHashCode() ^ this.q.GetHashCode() ^ this.a.GetHashCode();
		}

		// Token: 0x04000FAA RID: 4010
		private readonly BigInteger p;

		// Token: 0x04000FAB RID: 4011
		private readonly BigInteger q;

		// Token: 0x04000FAC RID: 4012
		private readonly BigInteger a;

		// Token: 0x04000FAD RID: 4013
		private readonly Gost3410ValidationParameters validation;
	}
}
