using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003B6 RID: 950
	public class ElGamalPublicKeyParameters : ElGamalKeyParameters
	{
		// Token: 0x060019AB RID: 6571 RVA: 0x0008E4F8 File Offset: 0x0008D4F8
		public ElGamalPublicKeyParameters(BigInteger y, ElGamalParameters parameters)
			: base(false, parameters)
		{
			if (y == null)
			{
				throw new ArgumentNullException("y");
			}
			this.y = y;
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060019AC RID: 6572 RVA: 0x0008E524 File Offset: 0x0008D524
		public BigInteger Y
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x0008E538 File Offset: 0x0008D538
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ElGamalPublicKeyParameters elGamalPublicKeyParameters = obj as ElGamalPublicKeyParameters;
			return elGamalPublicKeyParameters != null && this.Equals(elGamalPublicKeyParameters);
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x0008E560 File Offset: 0x0008D560
		protected bool Equals(ElGamalPublicKeyParameters other)
		{
			return this.y.Equals(other.y) && base.Equals(other);
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x0008E58C File Offset: 0x0008D58C
		public override int GetHashCode()
		{
			return this.y.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x04000FA5 RID: 4005
		private readonly BigInteger y;
	}
}
