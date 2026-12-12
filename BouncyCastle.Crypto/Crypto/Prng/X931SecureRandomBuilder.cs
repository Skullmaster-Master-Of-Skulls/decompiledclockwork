using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.Date;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x020003F1 RID: 1009
	public class X931SecureRandomBuilder
	{
		// Token: 0x06001ADA RID: 6874 RVA: 0x00092768 File Offset: 0x00091768
		public X931SecureRandomBuilder()
			: this(new SecureRandom(), false)
		{
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x00092784 File Offset: 0x00091784
		public X931SecureRandomBuilder(SecureRandom entropySource, bool predictionResistant)
		{
			this.mRandom = entropySource;
			this.mEntropySourceProvider = new BasicEntropySourceProvider(this.mRandom, predictionResistant);
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x000927B0 File Offset: 0x000917B0
		public X931SecureRandomBuilder(IEntropySourceProvider entropySourceProvider)
		{
			this.mRandom = null;
			this.mEntropySourceProvider = entropySourceProvider;
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x000927D4 File Offset: 0x000917D4
		public X931SecureRandomBuilder SetDateTimeVector(byte[] dateTimeVector)
		{
			this.mDateTimeVector = dateTimeVector;
			return this;
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x000927EC File Offset: 0x000917EC
		public X931SecureRandom Build(IBlockCipher engine, KeyParameter key, bool predictionResistant)
		{
			if (this.mDateTimeVector == null)
			{
				this.mDateTimeVector = new byte[engine.GetBlockSize()];
				Pack.UInt64_To_BE((ulong)DateTimeUtilities.CurrentUnixMs(), this.mDateTimeVector, 0);
			}
			engine.Init(true, key);
			return new X931SecureRandom(this.mRandom, new X931Rng(engine, this.mDateTimeVector, this.mEntropySourceProvider.Get(engine.GetBlockSize() * 8)), predictionResistant);
		}

		// Token: 0x04001050 RID: 4176
		private readonly SecureRandom mRandom;

		// Token: 0x04001051 RID: 4177
		private IEntropySourceProvider mEntropySourceProvider;

		// Token: 0x04001052 RID: 4178
		private byte[] mDateTimeVector;
	}
}
