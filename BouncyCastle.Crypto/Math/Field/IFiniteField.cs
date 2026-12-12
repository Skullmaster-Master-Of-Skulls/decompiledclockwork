using System;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x02000556 RID: 1366
	public interface IFiniteField
	{
		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06002995 RID: 10645
		BigInteger Characteristic { get; }

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06002996 RID: 10646
		int Dimension { get; }
	}
}
