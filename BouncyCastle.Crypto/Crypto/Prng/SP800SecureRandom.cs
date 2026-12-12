using System;
using Org.BouncyCastle.Crypto.Prng.Drbg;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x020003E7 RID: 999
	public class SP800SecureRandom : SecureRandom
	{
		// Token: 0x06001AAD RID: 6829 RVA: 0x00091958 File Offset: 0x00090958
		internal SP800SecureRandom(SecureRandom randomSource, IEntropySource entropySource, IDrbgProvider drbgProvider, bool predictionResistant)
			: base(null)
		{
			this.mRandomSource = randomSource;
			this.mEntropySource = entropySource;
			this.mDrbgProvider = drbgProvider;
			this.mPredictionResistant = predictionResistant;
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x0009198C File Offset: 0x0009098C
		public override void SetSeed(byte[] seed)
		{
			lock (this)
			{
				if (this.mRandomSource != null)
				{
					this.mRandomSource.SetSeed(seed);
				}
			}
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x000919DC File Offset: 0x000909DC
		public override void SetSeed(long seed)
		{
			lock (this)
			{
				if (this.mRandomSource != null)
				{
					this.mRandomSource.SetSeed(seed);
				}
			}
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x00091A2C File Offset: 0x00090A2C
		public override void NextBytes(byte[] bytes)
		{
			lock (this)
			{
				if (this.mDrbg == null)
				{
					this.mDrbg = this.mDrbgProvider.Get(this.mEntropySource);
				}
				if (this.mDrbg.Generate(bytes, null, this.mPredictionResistant) < 0)
				{
					this.mDrbg.Reseed(null);
					this.mDrbg.Generate(bytes, null, this.mPredictionResistant);
				}
			}
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x00091ABC File Offset: 0x00090ABC
		public override void NextBytes(byte[] buf, int off, int len)
		{
			byte[] array = new byte[len];
			this.NextBytes(array);
			Array.Copy(array, 0, buf, off, len);
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x00091AE4 File Offset: 0x00090AE4
		public override byte[] GenerateSeed(int numBytes)
		{
			return EntropyUtilities.GenerateSeed(this.mEntropySource, numBytes);
		}

		// Token: 0x04001026 RID: 4134
		private readonly IDrbgProvider mDrbgProvider;

		// Token: 0x04001027 RID: 4135
		private readonly bool mPredictionResistant;

		// Token: 0x04001028 RID: 4136
		private readonly SecureRandom mRandomSource;

		// Token: 0x04001029 RID: 4137
		private readonly IEntropySource mEntropySource;

		// Token: 0x0400102A RID: 4138
		private ISP80090Drbg mDrbg;
	}
}
