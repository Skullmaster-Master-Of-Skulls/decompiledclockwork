using System;
using Org.BouncyCastle.Crypto.Prng.Drbg;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x020003E8 RID: 1000
	public class SP800SecureRandomBuilder
	{
		// Token: 0x06001AB3 RID: 6835 RVA: 0x00091B00 File Offset: 0x00090B00
		public SP800SecureRandomBuilder()
			: this(new SecureRandom(), false)
		{
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x00091B1C File Offset: 0x00090B1C
		public SP800SecureRandomBuilder(SecureRandom entropySource, bool predictionResistant)
		{
			this.mPersonalizationString = null;
			this.mSecurityStrength = 256;
			this.mEntropyBitsRequired = 256;
			base..ctor();
			this.mRandom = entropySource;
			this.mEntropySourceProvider = new BasicEntropySourceProvider(entropySource, predictionResistant);
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x00091B60 File Offset: 0x00090B60
		public SP800SecureRandomBuilder(IEntropySourceProvider entropySourceProvider)
		{
			this.mPersonalizationString = null;
			this.mSecurityStrength = 256;
			this.mEntropyBitsRequired = 256;
			base..ctor();
			this.mRandom = null;
			this.mEntropySourceProvider = entropySourceProvider;
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x00091BA0 File Offset: 0x00090BA0
		public SP800SecureRandomBuilder SetPersonalizationString(byte[] personalizationString)
		{
			this.mPersonalizationString = personalizationString;
			return this;
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x00091BB8 File Offset: 0x00090BB8
		public SP800SecureRandomBuilder SetSecurityStrength(int securityStrength)
		{
			this.mSecurityStrength = securityStrength;
			return this;
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x00091BD0 File Offset: 0x00090BD0
		public SP800SecureRandomBuilder SetEntropyBitsRequired(int entropyBitsRequired)
		{
			this.mEntropyBitsRequired = entropyBitsRequired;
			return this;
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x00091BE8 File Offset: 0x00090BE8
		public SP800SecureRandom BuildHash(IDigest digest, byte[] nonce, bool predictionResistant)
		{
			return new SP800SecureRandom(this.mRandom, this.mEntropySourceProvider.Get(this.mEntropyBitsRequired), new SP800SecureRandomBuilder.HashDrbgProvider(digest, nonce, this.mPersonalizationString, this.mSecurityStrength), predictionResistant);
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x00091C28 File Offset: 0x00090C28
		public SP800SecureRandom BuildCtr(IBlockCipher cipher, int keySizeInBits, byte[] nonce, bool predictionResistant)
		{
			return new SP800SecureRandom(this.mRandom, this.mEntropySourceProvider.Get(this.mEntropyBitsRequired), new SP800SecureRandomBuilder.CtrDrbgProvider(cipher, keySizeInBits, nonce, this.mPersonalizationString, this.mSecurityStrength), predictionResistant);
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x00091C68 File Offset: 0x00090C68
		public SP800SecureRandom BuildHMac(IMac hMac, byte[] nonce, bool predictionResistant)
		{
			return new SP800SecureRandom(this.mRandom, this.mEntropySourceProvider.Get(this.mEntropyBitsRequired), new SP800SecureRandomBuilder.HMacDrbgProvider(hMac, nonce, this.mPersonalizationString, this.mSecurityStrength), predictionResistant);
		}

		// Token: 0x0400102B RID: 4139
		private readonly SecureRandom mRandom;

		// Token: 0x0400102C RID: 4140
		private readonly IEntropySourceProvider mEntropySourceProvider;

		// Token: 0x0400102D RID: 4141
		private byte[] mPersonalizationString;

		// Token: 0x0400102E RID: 4142
		private int mSecurityStrength;

		// Token: 0x0400102F RID: 4143
		private int mEntropyBitsRequired;

		// Token: 0x020003E9 RID: 1001
		private class HashDrbgProvider : IDrbgProvider
		{
			// Token: 0x06001ABC RID: 6844 RVA: 0x00091CA8 File Offset: 0x00090CA8
			public HashDrbgProvider(IDigest digest, byte[] nonce, byte[] personalizationString, int securityStrength)
			{
				this.mDigest = digest;
				this.mNonce = nonce;
				this.mPersonalizationString = personalizationString;
				this.mSecurityStrength = securityStrength;
			}

			// Token: 0x06001ABD RID: 6845 RVA: 0x00091CD8 File Offset: 0x00090CD8
			public ISP80090Drbg Get(IEntropySource entropySource)
			{
				return new HashSP800Drbg(this.mDigest, this.mSecurityStrength, entropySource, this.mPersonalizationString, this.mNonce);
			}

			// Token: 0x04001030 RID: 4144
			private readonly IDigest mDigest;

			// Token: 0x04001031 RID: 4145
			private readonly byte[] mNonce;

			// Token: 0x04001032 RID: 4146
			private readonly byte[] mPersonalizationString;

			// Token: 0x04001033 RID: 4147
			private readonly int mSecurityStrength;
		}

		// Token: 0x020003EA RID: 1002
		private class HMacDrbgProvider : IDrbgProvider
		{
			// Token: 0x06001ABE RID: 6846 RVA: 0x00091D04 File Offset: 0x00090D04
			public HMacDrbgProvider(IMac hMac, byte[] nonce, byte[] personalizationString, int securityStrength)
			{
				this.mHMac = hMac;
				this.mNonce = nonce;
				this.mPersonalizationString = personalizationString;
				this.mSecurityStrength = securityStrength;
			}

			// Token: 0x06001ABF RID: 6847 RVA: 0x00091D34 File Offset: 0x00090D34
			public ISP80090Drbg Get(IEntropySource entropySource)
			{
				return new HMacSP800Drbg(this.mHMac, this.mSecurityStrength, entropySource, this.mPersonalizationString, this.mNonce);
			}

			// Token: 0x04001034 RID: 4148
			private readonly IMac mHMac;

			// Token: 0x04001035 RID: 4149
			private readonly byte[] mNonce;

			// Token: 0x04001036 RID: 4150
			private readonly byte[] mPersonalizationString;

			// Token: 0x04001037 RID: 4151
			private readonly int mSecurityStrength;
		}

		// Token: 0x020003EB RID: 1003
		private class CtrDrbgProvider : IDrbgProvider
		{
			// Token: 0x06001AC0 RID: 6848 RVA: 0x00091D60 File Offset: 0x00090D60
			public CtrDrbgProvider(IBlockCipher blockCipher, int keySizeInBits, byte[] nonce, byte[] personalizationString, int securityStrength)
			{
				this.mBlockCipher = blockCipher;
				this.mKeySizeInBits = keySizeInBits;
				this.mNonce = nonce;
				this.mPersonalizationString = personalizationString;
				this.mSecurityStrength = securityStrength;
			}

			// Token: 0x06001AC1 RID: 6849 RVA: 0x00091D98 File Offset: 0x00090D98
			public ISP80090Drbg Get(IEntropySource entropySource)
			{
				return new CtrSP800Drbg(this.mBlockCipher, this.mKeySizeInBits, this.mSecurityStrength, entropySource, this.mPersonalizationString, this.mNonce);
			}

			// Token: 0x04001038 RID: 4152
			private readonly IBlockCipher mBlockCipher;

			// Token: 0x04001039 RID: 4153
			private readonly int mKeySizeInBits;

			// Token: 0x0400103A RID: 4154
			private readonly byte[] mNonce;

			// Token: 0x0400103B RID: 4155
			private readonly byte[] mPersonalizationString;

			// Token: 0x0400103C RID: 4156
			private readonly int mSecurityStrength;
		}
	}
}
