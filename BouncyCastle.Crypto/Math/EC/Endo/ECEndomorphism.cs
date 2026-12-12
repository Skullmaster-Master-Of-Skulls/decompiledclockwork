using System;

namespace Org.BouncyCastle.Math.EC.Endo
{
	// Token: 0x02000532 RID: 1330
	public interface ECEndomorphism
	{
		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x0600285A RID: 10330
		ECPointMap PointMap { get; }

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x0600285B RID: 10331
		bool HasEfficientPointMap { get; }
	}
}
