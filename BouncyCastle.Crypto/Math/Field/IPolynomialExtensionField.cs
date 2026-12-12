using System;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x02000558 RID: 1368
	public interface IPolynomialExtensionField : IExtensionField, IFiniteField
	{
		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06002999 RID: 10649
		IPolynomial MinimalPolynomial { get; }
	}
}
