using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x020003F0 RID: 1008
	public class X931SecureRandom : SecureRandom
	{
		// Token: 0x06001AD4 RID: 6868 RVA: 0x000925E4 File Offset: 0x000915E4
		internal X931SecureRandom(SecureRandom randomSource, X931Rng drbg, bool predictionResistant)
			: base(null)
		{
			this.mRandomSource = randomSource;
			this.mDrbg = drbg;
			this.mPredictionResistant = predictionResistant;
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x00092610 File Offset: 0x00091610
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

		// Token: 0x06001AD6 RID: 6870 RVA: 0x00092660 File Offset: 0x00091660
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

		// Token: 0x06001AD7 RID: 6871 RVA: 0x000926B0 File Offset: 0x000916B0
		public override void NextBytes(byte[] bytes)
		{
			lock (this)
			{
				if (this.mDrbg.Generate(bytes, this.mPredictionResistant) < 0)
				{
					this.mDrbg.Reseed();
					this.mDrbg.Generate(bytes, this.mPredictionResistant);
				}
			}
		}

		// Token: 0x06001AD8 RID: 6872 RVA: 0x00092720 File Offset: 0x00091720
		public override void NextBytes(byte[] buf, int off, int len)
		{
			byte[] array = new byte[len];
			this.NextBytes(array);
			Array.Copy(array, 0, buf, off, len);
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x00092748 File Offset: 0x00091748
		public override byte[] GenerateSeed(int numBytes)
		{
			return EntropyUtilities.GenerateSeed(this.mDrbg.EntropySource, numBytes);
		}

		// Token: 0x0400104D RID: 4173
		private readonly bool mPredictionResistant;

		// Token: 0x0400104E RID: 4174
		private readonly SecureRandom mRandomSource;

		// Token: 0x0400104F RID: 4175
		private readonly X931Rng mDrbg;
	}
}
