using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003B5 RID: 949
	public class ElGamalPrivateKeyParameters : ElGamalKeyParameters
	{
		// Token: 0x060019A6 RID: 6566 RVA: 0x0008E444 File Offset: 0x0008D444
		public ElGamalPrivateKeyParameters(BigInteger x, ElGamalParameters parameters)
			: base(true, parameters)
		{
			if (x == null)
			{
				throw new ArgumentNullException("x");
			}
			this.x = x;
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060019A7 RID: 6567 RVA: 0x0008E470 File Offset: 0x0008D470
		public BigInteger X
		{
			get
			{
				return this.x;
			}
		}

		// Token: 0x060019A8 RID: 6568 RVA: 0x0008E484 File Offset: 0x0008D484
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ElGamalPrivateKeyParameters elGamalPrivateKeyParameters = obj as ElGamalPrivateKeyParameters;
			return elGamalPrivateKeyParameters != null && this.Equals(elGamalPrivateKeyParameters);
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x0008E4AC File Offset: 0x0008D4AC
		protected bool Equals(ElGamalPrivateKeyParameters other)
		{
			return other.x.Equals(this.x) && base.Equals(other);
		}

		// Token: 0x060019AA RID: 6570 RVA: 0x0008E4D8 File Offset: 0x0008D4D8
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x04000FA4 RID: 4004
		private readonly BigInteger x;
	}
}
