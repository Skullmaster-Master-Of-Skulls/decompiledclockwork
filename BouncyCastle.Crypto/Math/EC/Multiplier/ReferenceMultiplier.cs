using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x02000542 RID: 1346
	public class ReferenceMultiplier : AbstractECMultiplier
	{
		// Token: 0x06002889 RID: 10377 RVA: 0x000CD84C File Offset: 0x000CC84C
		protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k)
		{
			return ECAlgorithms.ReferenceMultiply(p, k);
		}
	}
}
