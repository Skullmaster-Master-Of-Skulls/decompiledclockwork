using System;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x0200055A RID: 1370
	public interface IPolynomial
	{
		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x060029A2 RID: 10658
		int Degree { get; }

		// Token: 0x060029A3 RID: 10659
		int[] GetExponentsPresent();
	}
}
