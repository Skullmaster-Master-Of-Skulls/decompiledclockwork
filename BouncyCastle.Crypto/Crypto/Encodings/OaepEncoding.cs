using System;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Encodings
{
	// Token: 0x020002FF RID: 767
	public class OaepEncoding : IAsymmetricBlockCipher
	{
		// Token: 0x06001379 RID: 4985 RVA: 0x000595A4 File Offset: 0x000585A4
		public OaepEncoding(IAsymmetricBlockCipher cipher)
			: this(cipher, new Sha1Digest(), null)
		{
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x000595C0 File Offset: 0x000585C0
		public OaepEncoding(IAsymmetricBlockCipher cipher, IDigest hash)
			: this(cipher, hash, null)
		{
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x000595D8 File Offset: 0x000585D8
		public OaepEncoding(IAsymmetricBlockCipher cipher, IDigest hash, byte[] encodingParams)
			: this(cipher, hash, hash, encodingParams)
		{
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x000595F0 File Offset: 0x000585F0
		public OaepEncoding(IAsymmetricBlockCipher cipher, IDigest hash, IDigest mgf1Hash, byte[] encodingParams)
		{
			this.engine = cipher;
			this.hash = hash;
			this.mgf1Hash = mgf1Hash;
			this.defHash = new byte[hash.GetDigestSize()];
			if (encodingParams != null)
			{
				hash.BlockUpdate(encodingParams, 0, encodingParams.Length);
			}
			hash.DoFinal(this.defHash, 0);
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x00059648 File Offset: 0x00058648
		public IAsymmetricBlockCipher GetUnderlyingCipher()
		{
			return this.engine;
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x0600137E RID: 4990 RVA: 0x0005965C File Offset: 0x0005865C
		public string AlgorithmName
		{
			get
			{
				return this.engine.AlgorithmName + "/OAEPPadding";
			}
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x00059680 File Offset: 0x00058680
		public void Init(bool forEncryption, ICipherParameters param)
		{
			if (param is ParametersWithRandom)
			{
				ParametersWithRandom parametersWithRandom = (ParametersWithRandom)param;
				this.random = parametersWithRandom.Random;
			}
			else
			{
				this.random = new SecureRandom();
			}
			this.engine.Init(forEncryption, param);
			this.forEncryption = forEncryption;
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x000596CC File Offset: 0x000586CC
		public int GetInputBlockSize()
		{
			int inputBlockSize = this.engine.GetInputBlockSize();
			if (this.forEncryption)
			{
				return inputBlockSize - 1 - 2 * this.defHash.Length;
			}
			return inputBlockSize;
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x00059700 File Offset: 0x00058700
		public int GetOutputBlockSize()
		{
			int outputBlockSize = this.engine.GetOutputBlockSize();
			if (this.forEncryption)
			{
				return outputBlockSize;
			}
			return outputBlockSize - 1 - 2 * this.defHash.Length;
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x00059734 File Offset: 0x00058734
		public byte[] ProcessBlock(byte[] inBytes, int inOff, int inLen)
		{
			if (this.forEncryption)
			{
				return this.EncodeBlock(inBytes, inOff, inLen);
			}
			return this.DecodeBlock(inBytes, inOff, inLen);
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x0005975C File Offset: 0x0005875C
		private byte[] EncodeBlock(byte[] inBytes, int inOff, int inLen)
		{
			byte[] array = new byte[this.GetInputBlockSize() + 1 + 2 * this.defHash.Length];
			Array.Copy(inBytes, inOff, array, array.Length - inLen, inLen);
			array[array.Length - inLen - 1] = 1;
			Array.Copy(this.defHash, 0, array, this.defHash.Length, this.defHash.Length);
			byte[] nextBytes = SecureRandom.GetNextBytes(this.random, this.defHash.Length);
			byte[] array2 = this.maskGeneratorFunction1(nextBytes, 0, nextBytes.Length, array.Length - this.defHash.Length);
			for (int num = this.defHash.Length; num != array.Length; num++)
			{
				byte[] array3;
				IntPtr intPtr;
				(array3 = array)[(int)(intPtr = (IntPtr)num)] = array3[(int)intPtr] ^ array2[num - this.defHash.Length];
			}
			Array.Copy(nextBytes, 0, array, 0, this.defHash.Length);
			array2 = this.maskGeneratorFunction1(array, this.defHash.Length, array.Length - this.defHash.Length, this.defHash.Length);
			for (int num2 = 0; num2 != this.defHash.Length; num2++)
			{
				byte[] array3;
				IntPtr intPtr;
				(array3 = array)[(int)(intPtr = (IntPtr)num2)] = array3[(int)intPtr] ^ array2[num2];
			}
			return this.engine.ProcessBlock(array, 0, array.Length);
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x00059888 File Offset: 0x00058888
		private byte[] DecodeBlock(byte[] inBytes, int inOff, int inLen)
		{
			byte[] array = this.engine.ProcessBlock(inBytes, inOff, inLen);
			byte[] array2;
			if (array.Length < this.engine.GetOutputBlockSize())
			{
				array2 = new byte[this.engine.GetOutputBlockSize()];
				Array.Copy(array, 0, array2, array2.Length - array.Length, array.Length);
			}
			else
			{
				array2 = array;
			}
			if (array2.Length < 2 * this.defHash.Length + 1)
			{
				throw new InvalidCipherTextException("data too short");
			}
			byte[] array3 = this.maskGeneratorFunction1(array2, this.defHash.Length, array2.Length - this.defHash.Length, this.defHash.Length);
			for (int num = 0; num != this.defHash.Length; num++)
			{
				byte[] array4;
				IntPtr intPtr;
				(array4 = array2)[(int)(intPtr = (IntPtr)num)] = array4[(int)intPtr] ^ array3[num];
			}
			array3 = this.maskGeneratorFunction1(array2, 0, this.defHash.Length, array2.Length - this.defHash.Length);
			for (int num2 = this.defHash.Length; num2 != array2.Length; num2++)
			{
				byte[] array4;
				IntPtr intPtr;
				(array4 = array2)[(int)(intPtr = (IntPtr)num2)] = array4[(int)intPtr] ^ array3[num2 - this.defHash.Length];
			}
			int num3 = 0;
			for (int i = 0; i < this.defHash.Length; i++)
			{
				num3 |= (int)(this.defHash[i] ^ array2[this.defHash.Length + i]);
			}
			if (num3 != 0)
			{
				throw new InvalidCipherTextException("data hash wrong");
			}
			int num4 = 2 * this.defHash.Length;
			while (num4 != array2.Length && array2[num4] == 0)
			{
				num4++;
			}
			if (num4 >= array2.Length - 1 || array2[num4] != 1)
			{
				throw new InvalidCipherTextException("data start wrong " + num4);
			}
			num4++;
			byte[] array5 = new byte[array2.Length - num4];
			Array.Copy(array2, num4, array5, 0, array5.Length);
			return array5;
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x00059A48 File Offset: 0x00058A48
		private void ItoOSP(int i, byte[] sp)
		{
			sp[0] = (byte)((uint)i >> 24);
			sp[1] = (byte)((uint)i >> 16);
			sp[2] = (byte)((uint)i >> 8);
			sp[3] = (byte)i;
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x00059A74 File Offset: 0x00058A74
		private byte[] maskGeneratorFunction1(byte[] Z, int zOff, int zLen, int length)
		{
			byte[] array = new byte[length];
			byte[] array2 = new byte[this.mgf1Hash.GetDigestSize()];
			byte[] array3 = new byte[4];
			int num = 0;
			this.hash.Reset();
			do
			{
				this.ItoOSP(num, array3);
				this.mgf1Hash.BlockUpdate(Z, zOff, zLen);
				this.mgf1Hash.BlockUpdate(array3, 0, array3.Length);
				this.mgf1Hash.DoFinal(array2, 0);
				Array.Copy(array2, 0, array, num * array2.Length, array2.Length);
			}
			while (++num < length / array2.Length);
			if (num * array2.Length < length)
			{
				this.ItoOSP(num, array3);
				this.mgf1Hash.BlockUpdate(Z, zOff, zLen);
				this.mgf1Hash.BlockUpdate(array3, 0, array3.Length);
				this.mgf1Hash.DoFinal(array2, 0);
				Array.Copy(array2, 0, array, num * array2.Length, array.Length - num * array2.Length);
			}
			return array;
		}

		// Token: 0x04000BF3 RID: 3059
		private byte[] defHash;

		// Token: 0x04000BF4 RID: 3060
		private IDigest hash;

		// Token: 0x04000BF5 RID: 3061
		private IDigest mgf1Hash;

		// Token: 0x04000BF6 RID: 3062
		private IAsymmetricBlockCipher engine;

		// Token: 0x04000BF7 RID: 3063
		private SecureRandom random;

		// Token: 0x04000BF8 RID: 3064
		private bool forEncryption;
	}
}
