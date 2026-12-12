using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x0200055B RID: 1371
	internal class GF2Polynomial : IPolynomial
	{
		// Token: 0x060029A4 RID: 10660 RVA: 0x000D6218 File Offset: 0x000D5218
		internal GF2Polynomial(int[] exponents)
		{
			this.exponents = Arrays.Clone(exponents);
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x060029A5 RID: 10661 RVA: 0x000D6238 File Offset: 0x000D5238
		public virtual int Degree
		{
			get
			{
				return this.exponents[this.exponents.Length - 1];
			}
		}

		// Token: 0x060029A6 RID: 10662 RVA: 0x000D6258 File Offset: 0x000D5258
		public virtual int[] GetExponentsPresent()
		{
			return Arrays.Clone(this.exponents);
		}

		// Token: 0x060029A7 RID: 10663 RVA: 0x000D6270 File Offset: 0x000D5270
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			GF2Polynomial gf2Polynomial = obj as GF2Polynomial;
			return gf2Polynomial != null && Arrays.AreEqual(this.exponents, gf2Polynomial.exponents);
		}

		// Token: 0x060029A8 RID: 10664 RVA: 0x000D62A0 File Offset: 0x000D52A0
		public override int GetHashCode()
		{
			return Arrays.GetHashCode(this.exponents);
		}

		// Token: 0x040015C3 RID: 5571
		protected readonly int[] exponents;
	}
}
