using System;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x02000557 RID: 1367
	public interface IExtensionField : IFiniteField
	{
		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06002997 RID: 10647
		IFiniteField Subfield { get; }

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06002998 RID: 10648
		int Degree { get; }
	}
}
