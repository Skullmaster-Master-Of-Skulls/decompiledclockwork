using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020003DA RID: 986
	public interface IEntropySourceProvider
	{
		// Token: 0x06001A69 RID: 6761
		IEntropySource Get(int bitsRequired);
	}
}
