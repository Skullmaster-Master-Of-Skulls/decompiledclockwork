using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Prng.Drbg
{
	// Token: 0x020003D8 RID: 984
	public class HashSP800Drbg : ISP80090Drbg
	{
		// Token: 0x06001A57 RID: 6743 RVA: 0x00090588 File Offset: 0x0008F588
		static HashSP800Drbg()
		{
			HashSP800Drbg.seedlens.Add("SHA-1", 440);
			HashSP800Drbg.seedlens.Add("SHA-224", 440);
			HashSP800Drbg.seedlens.Add("SHA-256", 440);
			HashSP800Drbg.seedlens.Add("SHA-512/256", 440);
			HashSP800Drbg.seedlens.Add("SHA-512/224", 440);
			HashSP800Drbg.seedlens.Add("SHA-384", 888);
			HashSP800Drbg.seedlens.Add("SHA-512", 888);
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x00090678 File Offset: 0x0008F678
		public HashSP800Drbg(IDigest digest, int securityStrength, IEntropySource entropySource, byte[] personalizationString, byte[] nonce)
		{
			if (securityStrength > DrbgUtilities.GetMaxSecurityStrength(digest))
			{
				throw new ArgumentException("Requested security strength is not supported by the derivation function");
			}
			if (entropySource.EntropySize < securityStrength)
			{
				throw new ArgumentException("Not enough entropy for security strength required");
			}
			this.mDigest = digest;
			this.mEntropySource = entropySource;
			this.mSecurityStrength = securityStrength;
			this.mSeedLength = (int)HashSP800Drbg.seedlens[digest.AlgorithmName];
			byte[] entropy = this.GetEntropy();
			byte[] array = Arrays.ConcatenateAll(new byte[][] { entropy, nonce, personalizationString });
			byte[] array2 = DrbgUtilities.HashDF(this.mDigest, array, this.mSeedLength);
			this.mV = array2;
			byte[] array3 = new byte[this.mV.Length + 1];
			Array.Copy(this.mV, 0, array3, 1, this.mV.Length);
			this.mC = DrbgUtilities.HashDF(this.mDigest, array3, this.mSeedLength);
			this.mReseedCounter = 1L;
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06001A59 RID: 6745 RVA: 0x0009076C File Offset: 0x0008F76C
		public int BlockSize
		{
			get
			{
				return this.mDigest.GetDigestSize() * 8;
			}
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x00090788 File Offset: 0x0008F788
		public int Generate(byte[] output, byte[] additionalInput, bool predictionResistant)
		{
			int num = output.Length * 8;
			if (num > HashSP800Drbg.MAX_BITS_REQUEST)
			{
				throw new ArgumentException("Number of bits per request limited to " + HashSP800Drbg.MAX_BITS_REQUEST, "output");
			}
			if (this.mReseedCounter > HashSP800Drbg.RESEED_MAX)
			{
				return -1;
			}
			if (predictionResistant)
			{
				this.Reseed(additionalInput);
				additionalInput = null;
			}
			if (additionalInput != null)
			{
				byte[] array = new byte[1 + this.mV.Length + additionalInput.Length];
				array[0] = 2;
				Array.Copy(this.mV, 0, array, 1, this.mV.Length);
				Array.Copy(additionalInput, 0, array, 1 + this.mV.Length, additionalInput.Length);
				byte[] array2 = this.Hash(array);
				this.AddTo(this.mV, array2);
			}
			byte[] array3 = this.hashgen(this.mV, num);
			byte[] array4 = new byte[this.mV.Length + 1];
			Array.Copy(this.mV, 0, array4, 1, this.mV.Length);
			array4[0] = 3;
			byte[] array5 = this.Hash(array4);
			this.AddTo(this.mV, array5);
			this.AddTo(this.mV, this.mC);
			byte[] array6 = new byte[]
			{
				(byte)(this.mReseedCounter >> 24),
				(byte)(this.mReseedCounter >> 16),
				(byte)(this.mReseedCounter >> 8),
				(byte)this.mReseedCounter
			};
			this.AddTo(this.mV, array6);
			this.mReseedCounter += 1L;
			Array.Copy(array3, 0, output, 0, output.Length);
			return num;
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x00090904 File Offset: 0x0008F904
		private byte[] GetEntropy()
		{
			byte[] entropy = this.mEntropySource.GetEntropy();
			if (entropy.Length < (this.mSecurityStrength + 7) / 8)
			{
				throw new InvalidOperationException("Insufficient entropy provided by entropy source");
			}
			return entropy;
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x00090938 File Offset: 0x0008F938
		private void AddTo(byte[] longer, byte[] shorter)
		{
			int num = longer.Length - shorter.Length;
			uint num2 = 0U;
			int num3 = shorter.Length;
			while (--num3 >= 0)
			{
				num2 += (uint)(longer[num + num3] + shorter[num3]);
				longer[num + num3] = (byte)num2;
				num2 >>= 8;
			}
			num3 = num;
			while (--num3 >= 0)
			{
				num2 += (uint)longer[num3];
				longer[num3] = (byte)num2;
				num2 >>= 8;
			}
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x00090990 File Offset: 0x0008F990
		public void Reseed(byte[] additionalInput)
		{
			byte[] entropy = this.GetEntropy();
			byte[] array = Arrays.ConcatenateAll(new byte[][]
			{
				HashSP800Drbg.ONE,
				this.mV,
				entropy,
				additionalInput
			});
			byte[] array2 = DrbgUtilities.HashDF(this.mDigest, array, this.mSeedLength);
			this.mV = array2;
			byte[] array3 = new byte[this.mV.Length + 1];
			array3[0] = 0;
			Array.Copy(this.mV, 0, array3, 1, this.mV.Length);
			this.mC = DrbgUtilities.HashDF(this.mDigest, array3, this.mSeedLength);
			this.mReseedCounter = 1L;
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x00090A38 File Offset: 0x0008FA38
		private byte[] Hash(byte[] input)
		{
			byte[] array = new byte[this.mDigest.GetDigestSize()];
			this.DoHash(input, array);
			return array;
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x00090A60 File Offset: 0x0008FA60
		private void DoHash(byte[] input, byte[] output)
		{
			this.mDigest.BlockUpdate(input, 0, input.Length);
			this.mDigest.DoFinal(output, 0);
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x00090A8C File Offset: 0x0008FA8C
		private byte[] hashgen(byte[] input, int lengthInBits)
		{
			int digestSize = this.mDigest.GetDigestSize();
			int num = lengthInBits / 8 / digestSize;
			byte[] array = new byte[input.Length];
			Array.Copy(input, 0, array, 0, input.Length);
			byte[] array2 = new byte[lengthInBits / 8];
			byte[] array3 = new byte[this.mDigest.GetDigestSize()];
			for (int i = 0; i <= num; i++)
			{
				this.DoHash(array, array3);
				int num2 = ((array2.Length - i * array3.Length > array3.Length) ? array3.Length : (array2.Length - i * array3.Length));
				Array.Copy(array3, 0, array2, i * array3.Length, num2);
				this.AddTo(array, HashSP800Drbg.ONE);
			}
			return array2;
		}

		// Token: 0x04000FFB RID: 4091
		private static readonly byte[] ONE = new byte[] { 1 };

		// Token: 0x04000FFC RID: 4092
		private static readonly long RESEED_MAX = 140737488355328L;

		// Token: 0x04000FFD RID: 4093
		private static readonly int MAX_BITS_REQUEST = 262144;

		// Token: 0x04000FFE RID: 4094
		private static readonly IDictionary seedlens = Platform.CreateHashtable();

		// Token: 0x04000FFF RID: 4095
		private readonly IDigest mDigest;

		// Token: 0x04001000 RID: 4096
		private readonly IEntropySource mEntropySource;

		// Token: 0x04001001 RID: 4097
		private readonly int mSecurityStrength;

		// Token: 0x04001002 RID: 4098
		private readonly int mSeedLength;

		// Token: 0x04001003 RID: 4099
		private byte[] mV;

		// Token: 0x04001004 RID: 4100
		private byte[] mC;

		// Token: 0x04001005 RID: 4101
		private long mReseedCounter;
	}
}
