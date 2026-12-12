using System;

namespace Org.BouncyCastle.Crypto.Modes.Gcm
{
	// Token: 0x0200036C RID: 876
	public interface IGcmMultiplier
	{
		// Token: 0x06001786 RID: 6022
		void Init(byte[] H);

		// Token: 0x06001787 RID: 6023
		void MultiplyH(byte[] x);
	}
}
