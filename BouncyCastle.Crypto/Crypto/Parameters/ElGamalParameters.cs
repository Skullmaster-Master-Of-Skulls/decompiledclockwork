using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003B4 RID: 948
	public class ElGamalParameters : ICipherParameters
	{
		// Token: 0x0600199E RID: 6558 RVA: 0x0008E314 File Offset: 0x0008D314
		public ElGamalParameters(BigInteger p, BigInteger g)
			: this(p, g, 0)
		{
		}

		// Token: 0x0600199F RID: 6559 RVA: 0x0008E32C File Offset: 0x0008D32C
		public ElGamalParameters(BigInteger p, BigInteger g, int l)
		{
			if (p == null)
			{
				throw new ArgumentNullException("p");
			}
			if (g == null)
			{
				throw new ArgumentNullException("g");
			}
			this.p = p;
			this.g = g;
			this.l = l;
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x060019A0 RID: 6560 RVA: 0x0008E370 File Offset: 0x0008D370
		public BigInteger P
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x060019A1 RID: 6561 RVA: 0x0008E384 File Offset: 0x0008D384
		public BigInteger G
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x060019A2 RID: 6562 RVA: 0x0008E398 File Offset: 0x0008D398
		public int L
		{
			get
			{
				return this.l;
			}
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x0008E3AC File Offset: 0x0008D3AC
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ElGamalParameters elGamalParameters = obj as ElGamalParameters;
			return elGamalParameters != null && this.Equals(elGamalParameters);
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x0008E3D4 File Offset: 0x0008D3D4
		protected bool Equals(ElGamalParameters other)
		{
			return this.p.Equals(other.p) && this.g.Equals(other.g) && this.l == other.l;
		}

		// Token: 0x060019A5 RID: 6565 RVA: 0x0008E418 File Offset: 0x0008D418
		public override int GetHashCode()
		{
			return this.p.GetHashCode() ^ this.g.GetHashCode() ^ this.l;
		}

		// Token: 0x04000FA1 RID: 4001
		private readonly BigInteger p;

		// Token: 0x04000FA2 RID: 4002
		private readonly BigInteger g;

		// Token: 0x04000FA3 RID: 4003
		private readonly int l;
	}
}
