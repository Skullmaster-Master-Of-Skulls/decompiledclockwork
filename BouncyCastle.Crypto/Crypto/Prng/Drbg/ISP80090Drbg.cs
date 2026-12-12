using System;

namespace Org.BouncyCastle.Crypto.Prng.Drbg
{
	// Token: 0x020003D5 RID: 981
	public interface ISP80090Drbg
	{
		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06001A3C RID: 6716
		int BlockSize { get; }

		// Token: 0x06001A3D RID: 6717
		int Generate(byte[] output, byte[] additionalInput, bool predictionResistant);

		// Token: 0x06001A3E RID: 6718
		void Reseed(byte[] additionalInput);
	}
}
