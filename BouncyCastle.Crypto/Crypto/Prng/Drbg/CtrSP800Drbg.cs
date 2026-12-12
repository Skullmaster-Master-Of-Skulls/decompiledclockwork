using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Crypto.Prng.Drbg
{
	// Token: 0x020003D6 RID: 982
	public class CtrSP800Drbg : ISP80090Drbg
	{
		// Token: 0x06001A3F RID: 6719 RVA: 0x0008FA94 File Offset: 0x0008EA94
		public CtrSP800Drbg(IBlockCipher engine, int keySizeInBits, int securityStrength, IEntropySource entropySource, byte[] personalizationString, byte[] nonce)
		{
			if (securityStrength > 256)
			{
				throw new ArgumentException("Requested security strength is not supported by the derivation function");
			}
			if (this.GetMaxSecurityStrength(engine, keySizeInBits) < securityStrength)
			{
				throw new ArgumentException("Requested security strength is not supported by block cipher and key size");
			}
			if (entropySource.EntropySize < securityStrength)
			{
				throw new ArgumentException("Not enough entropy for security strength required");
			}
			this.mEntropySource = entropySource;
			this.mEngine = engine;
			this.mKeySizeInBits = keySizeInBits;
			this.mSecurityStrength = securityStrength;
			this.mSeedLength = keySizeInBits + engine.GetBlockSize() * 8;
			this.mIsTdea = this.IsTdea(engine);
			byte[] entropy = this.GetEntropy();
			this.CTR_DRBG_Instantiate_algorithm(entropy, nonce, personalizationString);
		}

		// Token: 0x06001A40 RID: 6720 RVA: 0x0008FB40 File Offset: 0x0008EB40
		private void CTR_DRBG_Instantiate_algorithm(byte[] entropy, byte[] nonce, byte[] personalisationString)
		{
			byte[] array = Arrays.ConcatenateAll(new byte[][] { entropy, nonce, personalisationString });
			byte[] array2 = this.Block_Cipher_df(array, this.mSeedLength);
			int blockSize = this.mEngine.GetBlockSize();
			this.mKey = new byte[(this.mKeySizeInBits + 7) / 8];
			this.mV = new byte[blockSize];
			this.CTR_DRBG_Update(array2, this.mKey, this.mV);
			this.mReseedCounter = 1L;
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x0008FBC0 File Offset: 0x0008EBC0
		private void CTR_DRBG_Update(byte[] seed, byte[] key, byte[] v)
		{
			byte[] array = new byte[seed.Length];
			byte[] array2 = new byte[this.mEngine.GetBlockSize()];
			int num = 0;
			int blockSize = this.mEngine.GetBlockSize();
			this.mEngine.Init(true, new KeyParameter(this.ExpandKey(key)));
			while (num * blockSize < seed.Length)
			{
				this.AddOneTo(v);
				this.mEngine.ProcessBlock(v, 0, array2, 0);
				int num2 = ((array.Length - num * blockSize > blockSize) ? blockSize : (array.Length - num * blockSize));
				Array.Copy(array2, 0, array, num * blockSize, num2);
				num++;
			}
			this.XOR(array, seed, array, 0);
			Array.Copy(array, 0, key, 0, key.Length);
			Array.Copy(array, key.Length, v, 0, v.Length);
		}

		// Token: 0x06001A42 RID: 6722 RVA: 0x0008FC7C File Offset: 0x0008EC7C
		private void CTR_DRBG_Reseed_algorithm(byte[] additionalInput)
		{
			byte[] array = Arrays.Concatenate(this.GetEntropy(), additionalInput);
			array = this.Block_Cipher_df(array, this.mSeedLength);
			this.CTR_DRBG_Update(array, this.mKey, this.mV);
			this.mReseedCounter = 1L;
		}

		// Token: 0x06001A43 RID: 6723 RVA: 0x0008FCC0 File Offset: 0x0008ECC0
		private void XOR(byte[] output, byte[] a, byte[] b, int bOff)
		{
			for (int i = 0; i < output.Length; i++)
			{
				output[i] = a[i] ^ b[bOff + i];
			}
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x0008FCEC File Offset: 0x0008ECEC
		private void AddOneTo(byte[] longer)
		{
			uint num = 1U;
			int num2 = longer.Length;
			while (--num2 >= 0)
			{
				num += (uint)longer[num2];
				longer[num2] = (byte)num;
				num >>= 8;
			}
		}

		// Token: 0x06001A45 RID: 6725 RVA: 0x0008FD18 File Offset: 0x0008ED18
		private byte[] GetEntropy()
		{
			byte[] entropy = this.mEntropySource.GetEntropy();
			if (entropy.Length < (this.mSecurityStrength + 7) / 8)
			{
				throw new InvalidOperationException("Insufficient entropy provided by entropy source");
			}
			return entropy;
		}

		// Token: 0x06001A46 RID: 6726 RVA: 0x0008FD4C File Offset: 0x0008ED4C
		private byte[] Block_Cipher_df(byte[] inputString, int bitLength)
		{
			int blockSize = this.mEngine.GetBlockSize();
			int num = inputString.Length;
			int num2 = bitLength / 8;
			int num3 = 8 + num + 1;
			int num4 = (num3 + blockSize - 1) / blockSize * blockSize;
			byte[] array = new byte[num4];
			this.copyIntToByteArray(array, num, 0);
			this.copyIntToByteArray(array, num2, 4);
			Array.Copy(inputString, 0, array, 8, num);
			array[8 + num] = 128;
			byte[] array2 = new byte[this.mKeySizeInBits / 8 + blockSize];
			byte[] array3 = new byte[blockSize];
			byte[] array4 = new byte[blockSize];
			int num5 = 0;
			byte[] array5 = new byte[this.mKeySizeInBits / 8];
			Array.Copy(CtrSP800Drbg.K_BITS, 0, array5, 0, array5.Length);
			while (num5 * blockSize * 8 < this.mKeySizeInBits + blockSize * 8)
			{
				this.copyIntToByteArray(array4, num5, 0);
				this.BCC(array3, array5, array4, array);
				int num6 = ((array2.Length - num5 * blockSize > blockSize) ? blockSize : (array2.Length - num5 * blockSize));
				Array.Copy(array3, 0, array2, num5 * blockSize, num6);
				num5++;
			}
			byte[] array6 = new byte[blockSize];
			Array.Copy(array2, 0, array5, 0, array5.Length);
			Array.Copy(array2, array5.Length, array6, 0, array6.Length);
			array2 = new byte[bitLength / 2];
			num5 = 0;
			this.mEngine.Init(true, new KeyParameter(this.ExpandKey(array5)));
			while (num5 * blockSize < array2.Length)
			{
				this.mEngine.ProcessBlock(array6, 0, array6, 0);
				int num7 = ((array2.Length - num5 * blockSize > blockSize) ? blockSize : (array2.Length - num5 * blockSize));
				Array.Copy(array6, 0, array2, num5 * blockSize, num7);
				num5++;
			}
			return array2;
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x0008FEF4 File Offset: 0x0008EEF4
		private void BCC(byte[] bccOut, byte[] k, byte[] iV, byte[] data)
		{
			int blockSize = this.mEngine.GetBlockSize();
			byte[] array = new byte[blockSize];
			int num = data.Length / blockSize;
			byte[] array2 = new byte[blockSize];
			this.mEngine.Init(true, new KeyParameter(this.ExpandKey(k)));
			this.mEngine.ProcessBlock(iV, 0, array, 0);
			for (int i = 0; i < num; i++)
			{
				this.XOR(array2, array, data, i * blockSize);
				this.mEngine.ProcessBlock(array2, 0, array, 0);
			}
			Array.Copy(array, 0, bccOut, 0, bccOut.Length);
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x0008FF84 File Offset: 0x0008EF84
		private void copyIntToByteArray(byte[] buf, int value, int offSet)
		{
			buf[offSet] = (byte)(value >> 24);
			buf[offSet + 1] = (byte)(value >> 16);
			buf[offSet + 2] = (byte)(value >> 8);
			buf[offSet + 3] = (byte)value;
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001A49 RID: 6729 RVA: 0x0008FFB4 File Offset: 0x0008EFB4
		public int BlockSize
		{
			get
			{
				return this.mV.Length * 8;
			}
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x0008FFCC File Offset: 0x0008EFCC
		public int Generate(byte[] output, byte[] additionalInput, bool predictionResistant)
		{
			if (this.mIsTdea)
			{
				if (this.mReseedCounter > CtrSP800Drbg.TDEA_RESEED_MAX)
				{
					return -1;
				}
				if (DrbgUtilities.IsTooLarge(output, CtrSP800Drbg.TDEA_MAX_BITS_REQUEST / 8))
				{
					throw new ArgumentException("Number of bits per request limited to " + CtrSP800Drbg.TDEA_MAX_BITS_REQUEST, "output");
				}
			}
			else
			{
				if (this.mReseedCounter > CtrSP800Drbg.AES_RESEED_MAX)
				{
					return -1;
				}
				if (DrbgUtilities.IsTooLarge(output, CtrSP800Drbg.AES_MAX_BITS_REQUEST / 8))
				{
					throw new ArgumentException("Number of bits per request limited to " + CtrSP800Drbg.AES_MAX_BITS_REQUEST, "output");
				}
			}
			if (predictionResistant)
			{
				this.CTR_DRBG_Reseed_algorithm(additionalInput);
				additionalInput = null;
			}
			if (additionalInput != null)
			{
				additionalInput = this.Block_Cipher_df(additionalInput, this.mSeedLength);
				this.CTR_DRBG_Update(additionalInput, this.mKey, this.mV);
			}
			else
			{
				additionalInput = new byte[this.mSeedLength];
			}
			byte[] array = new byte[this.mV.Length];
			this.mEngine.Init(true, new KeyParameter(this.ExpandKey(this.mKey)));
			for (int i = 0; i <= output.Length / array.Length; i++)
			{
				int num = ((output.Length - i * array.Length > array.Length) ? array.Length : (output.Length - i * this.mV.Length));
				if (num != 0)
				{
					this.AddOneTo(this.mV);
					this.mEngine.ProcessBlock(this.mV, 0, array, 0);
					Array.Copy(array, 0, output, i * array.Length, num);
				}
			}
			this.CTR_DRBG_Update(additionalInput, this.mKey, this.mV);
			this.mReseedCounter += 1L;
			return output.Length * 8;
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x00090154 File Offset: 0x0008F154
		public void Reseed(byte[] additionalInput)
		{
			this.CTR_DRBG_Reseed_algorithm(additionalInput);
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x00090168 File Offset: 0x0008F168
		private bool IsTdea(IBlockCipher cipher)
		{
			return cipher.AlgorithmName.Equals("DESede") || cipher.AlgorithmName.Equals("TDEA");
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x0009019C File Offset: 0x0008F19C
		private int GetMaxSecurityStrength(IBlockCipher cipher, int keySizeInBits)
		{
			if (this.IsTdea(cipher) && keySizeInBits == 168)
			{
				return 112;
			}
			if (cipher.AlgorithmName.Equals("AES"))
			{
				return keySizeInBits;
			}
			return -1;
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x000901D4 File Offset: 0x0008F1D4
		private byte[] ExpandKey(byte[] key)
		{
			if (this.mIsTdea)
			{
				byte[] array = new byte[24];
				this.PadKey(key, 0, array, 0);
				this.PadKey(key, 7, array, 8);
				this.PadKey(key, 14, array, 16);
				return array;
			}
			return key;
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x00090214 File Offset: 0x0008F214
		private void PadKey(byte[] keyMaster, int keyOff, byte[] tmp, int tmpOff)
		{
			tmp[tmpOff] = keyMaster[keyOff] & 254;
			tmp[tmpOff + 1] = (byte)(((int)keyMaster[keyOff] << 7) | ((keyMaster[keyOff + 1] & 252) >> 1));
			tmp[tmpOff + 2] = (byte)(((int)keyMaster[keyOff + 1] << 6) | ((keyMaster[keyOff + 2] & 248) >> 2));
			tmp[tmpOff + 3] = (byte)(((int)keyMaster[keyOff + 2] << 5) | ((keyMaster[keyOff + 3] & 240) >> 3));
			tmp[tmpOff + 4] = (byte)(((int)keyMaster[keyOff + 3] << 4) | ((keyMaster[keyOff + 4] & 224) >> 4));
			tmp[tmpOff + 5] = (byte)(((int)keyMaster[keyOff + 4] << 3) | ((keyMaster[keyOff + 5] & 192) >> 5));
			tmp[tmpOff + 6] = (byte)(((int)keyMaster[keyOff + 5] << 2) | ((keyMaster[keyOff + 6] & 128) >> 6));
			tmp[tmpOff + 7] = (byte)(keyMaster[keyOff + 6] << 1);
			DesParameters.SetOddParity(tmp, tmpOff, 8);
		}

		// Token: 0x04000FEC RID: 4076
		private static readonly long TDEA_RESEED_MAX = (long)((ulong)int.MinValue);

		// Token: 0x04000FED RID: 4077
		private static readonly long AES_RESEED_MAX = 140737488355328L;

		// Token: 0x04000FEE RID: 4078
		private static readonly int TDEA_MAX_BITS_REQUEST = 4096;

		// Token: 0x04000FEF RID: 4079
		private static readonly int AES_MAX_BITS_REQUEST = 262144;

		// Token: 0x04000FF0 RID: 4080
		private readonly IEntropySource mEntropySource;

		// Token: 0x04000FF1 RID: 4081
		private readonly IBlockCipher mEngine;

		// Token: 0x04000FF2 RID: 4082
		private readonly int mKeySizeInBits;

		// Token: 0x04000FF3 RID: 4083
		private readonly int mSeedLength;

		// Token: 0x04000FF4 RID: 4084
		private readonly int mSecurityStrength;

		// Token: 0x04000FF5 RID: 4085
		private byte[] mKey;

		// Token: 0x04000FF6 RID: 4086
		private byte[] mV;

		// Token: 0x04000FF7 RID: 4087
		private long mReseedCounter = 0L;

		// Token: 0x04000FF8 RID: 4088
		private bool mIsTdea = false;

		// Token: 0x04000FF9 RID: 4089
		private static readonly byte[] K_BITS = Hex.Decode("000102030405060708090A0B0C0D0E0F101112131415161718191A1B1C1D1E1F");
	}
}
