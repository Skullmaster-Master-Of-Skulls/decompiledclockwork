using System;
using System.Security.Cryptography;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x020003DE RID: 990
	public class CryptoApiEntropySourceProvider : IEntropySourceProvider
	{
		// Token: 0x06001A73 RID: 6771 RVA: 0x00090F80 File Offset: 0x0008FF80
		public CryptoApiEntropySourceProvider()
			: this(new RNGCryptoServiceProvider(), true)
		{
		}

		// Token: 0x06001A74 RID: 6772 RVA: 0x00090F9C File Offset: 0x0008FF9C
		public CryptoApiEntropySourceProvider(RandomNumberGenerator rng, bool isPredictionResistant)
		{
			if (rng == null)
			{
				throw new ArgumentNullException("rng");
			}
			this.mRng = rng;
			this.mPredictionResistant = isPredictionResistant;
		}

		// Token: 0x06001A75 RID: 6773 RVA: 0x00090FCC File Offset: 0x0008FFCC
		public IEntropySource Get(int bitsRequired)
		{
			return new CryptoApiEntropySourceProvider.CryptoApiEntropySource(this.mRng, this.mPredictionResistant, bitsRequired);
		}

		// Token: 0x04001013 RID: 4115
		private readonly RandomNumberGenerator mRng;

		// Token: 0x04001014 RID: 4116
		private readonly bool mPredictionResistant;

		// Token: 0x020003DF RID: 991
		private class CryptoApiEntropySource : IEntropySource
		{
			// Token: 0x06001A76 RID: 6774 RVA: 0x00090FEC File Offset: 0x0008FFEC
			internal CryptoApiEntropySource(RandomNumberGenerator rng, bool predictionResistant, int entropySize)
			{
				this.mRng = rng;
				this.mPredictionResistant = predictionResistant;
				this.mEntropySize = entropySize;
			}

			// Token: 0x170004CE RID: 1230
			// (get) Token: 0x06001A77 RID: 6775 RVA: 0x00091014 File Offset: 0x00090014
			bool IEntropySource.IsPredictionResistant
			{
				get
				{
					return this.mPredictionResistant;
				}
			}

			// Token: 0x06001A78 RID: 6776 RVA: 0x00091028 File Offset: 0x00090028
			byte[] IEntropySource.GetEntropy()
			{
				byte[] array = new byte[(this.mEntropySize + 7) / 8];
				this.mRng.GetBytes(array);
				return array;
			}

			// Token: 0x170004CF RID: 1231
			// (get) Token: 0x06001A79 RID: 6777 RVA: 0x00091054 File Offset: 0x00090054
			int IEntropySource.EntropySize
			{
				get
				{
					return this.mEntropySize;
				}
			}

			// Token: 0x04001015 RID: 4117
			private readonly RandomNumberGenerator mRng;

			// Token: 0x04001016 RID: 4118
			private readonly bool mPredictionResistant;

			// Token: 0x04001017 RID: 4119
			private readonly int mEntropySize;
		}
	}
}
