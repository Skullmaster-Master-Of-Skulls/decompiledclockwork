using System;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x020003E0 RID: 992
	public interface IRandomGenerator
	{
		// Token: 0x06001A7A RID: 6778
		void AddSeedMaterial(byte[] seed);

		// Token: 0x06001A7B RID: 6779
		void AddSeedMaterial(long seed);

		// Token: 0x06001A7C RID: 6780
		void NextBytes(byte[] bytes);

		// Token: 0x06001A7D RID: 6781
		void NextBytes(byte[] bytes, int start, int len);
	}
}
