using System;

namespace Org.BouncyCastle.Math.EC.Endo
{
	// Token: 0x02000533 RID: 1331
	public interface GlvEndomorphism : ECEndomorphism
	{
		// Token: 0x0600285C RID: 10332
		BigInteger[] DecomposeScalar(BigInteger k);
	}
}
