using System;

namespace Org.BouncyCastle.Crypto.Modes.Gcm
{
	// Token: 0x0200036A RID: 874
	public interface IGcmExponentiator
	{
		// Token: 0x06001781 RID: 6017
		void Init(byte[] x);

		// Token: 0x06001782 RID: 6018
		void ExponentiateX(long pow, byte[] output);
	}
}
