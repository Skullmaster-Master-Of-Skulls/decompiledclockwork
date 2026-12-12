using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020003DC RID: 988
	public interface IEntropySource
	{
		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001A6C RID: 6764
		bool IsPredictionResistant { get; }

		// Token: 0x06001A6D RID: 6765
		byte[] GetEntropy();

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001A6E RID: 6766
		int EntropySize { get; }
	}
}
