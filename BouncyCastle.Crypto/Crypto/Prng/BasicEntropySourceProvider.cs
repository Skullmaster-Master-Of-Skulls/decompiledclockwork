using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x020003DB RID: 987
	public class BasicEntropySourceProvider : IEntropySourceProvider
	{
		// Token: 0x06001A6A RID: 6762 RVA: 0x00090EC8 File Offset: 0x0008FEC8
		public BasicEntropySourceProvider(SecureRandom secureRandom, bool isPredictionResistant)
		{
			this.mSecureRandom = secureRandom;
			this.mPredictionResistant = isPredictionResistant;
		}

		// Token: 0x06001A6B RID: 6763 RVA: 0x00090EEC File Offset: 0x0008FEEC
		public IEntropySource Get(int bitsRequired)
		{
			return new BasicEntropySourceProvider.BasicEntropySource(this.mSecureRandom, this.mPredictionResistant, bitsRequired);
		}

		// Token: 0x0400100E RID: 4110
		private readonly SecureRandom mSecureRandom;

		// Token: 0x0400100F RID: 4111
		private readonly bool mPredictionResistant;

		// Token: 0x020003DD RID: 989
		private class BasicEntropySource : IEntropySource
		{
			// Token: 0x06001A6F RID: 6767 RVA: 0x00090F0C File Offset: 0x0008FF0C
			internal BasicEntropySource(SecureRandom secureRandom, bool predictionResistant, int entropySize)
			{
				this.mSecureRandom = secureRandom;
				this.mPredictionResistant = predictionResistant;
				this.mEntropySize = entropySize;
			}

			// Token: 0x170004CC RID: 1228
			// (get) Token: 0x06001A70 RID: 6768 RVA: 0x00090F34 File Offset: 0x0008FF34
			bool IEntropySource.IsPredictionResistant
			{
				get
				{
					return this.mPredictionResistant;
				}
			}

			// Token: 0x06001A71 RID: 6769 RVA: 0x00090F48 File Offset: 0x0008FF48
			byte[] IEntropySource.GetEntropy()
			{
				return SecureRandom.GetNextBytes(this.mSecureRandom, (this.mEntropySize + 7) / 8);
			}

			// Token: 0x170004CD RID: 1229
			// (get) Token: 0x06001A72 RID: 6770 RVA: 0x00090F6C File Offset: 0x0008FF6C
			int IEntropySource.EntropySize
			{
				get
				{
					return this.mEntropySize;
				}
			}

			// Token: 0x04001010 RID: 4112
			private readonly SecureRandom mSecureRandom;

			// Token: 0x04001011 RID: 4113
			private readonly bool mPredictionResistant;

			// Token: 0x04001012 RID: 4114
			private readonly int mEntropySize;
		}
	}
}
