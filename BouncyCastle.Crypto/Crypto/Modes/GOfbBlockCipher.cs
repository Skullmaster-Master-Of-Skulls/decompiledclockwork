using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x0200037D RID: 893
	public class GOfbBlockCipher : IBlockCipher
	{
		// Token: 0x06001850 RID: 6224 RVA: 0x00089A24 File Offset: 0x00088A24
		public GOfbBlockCipher(IBlockCipher cipher)
		{
			this.cipher = cipher;
			this.blockSize = cipher.GetBlockSize();
			if (this.blockSize != 8)
			{
				throw new ArgumentException("GCTR only for 64 bit block ciphers");
			}
			this.IV = new byte[cipher.GetBlockSize()];
			this.ofbV = new byte[cipher.GetBlockSize()];
			this.ofbOutV = new byte[cipher.GetBlockSize()];
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x00089A98 File Offset: 0x00088A98
		public IBlockCipher GetUnderlyingCipher()
		{
			return this.cipher;
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x00089AAC File Offset: 0x00088AAC
		public void Init(bool forEncryption, ICipherParameters parameters)
		{
			this.firstStep = true;
			this.N3 = 0;
			this.N4 = 0;
			if (parameters is ParametersWithIV)
			{
				ParametersWithIV parametersWithIV = (ParametersWithIV)parameters;
				byte[] iv = parametersWithIV.GetIV();
				if (iv.Length < this.IV.Length)
				{
					Array.Copy(iv, 0, this.IV, this.IV.Length - iv.Length, iv.Length);
					for (int i = 0; i < this.IV.Length - iv.Length; i++)
					{
						this.IV[i] = 0;
					}
				}
				else
				{
					Array.Copy(iv, 0, this.IV, 0, this.IV.Length);
				}
				parameters = parametersWithIV.Parameters;
			}
			this.Reset();
			if (parameters != null)
			{
				this.cipher.Init(true, parameters);
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001853 RID: 6227 RVA: 0x00089B64 File Offset: 0x00088B64
		public string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName + "/GCTR";
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001854 RID: 6228 RVA: 0x00089B88 File Offset: 0x00088B88
		public bool IsPartialBlockOkay
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x00089B98 File Offset: 0x00088B98
		public int GetBlockSize()
		{
			return this.blockSize;
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x00089BAC File Offset: 0x00088BAC
		public int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			if (inOff + this.blockSize > input.Length)
			{
				throw new DataLengthException("input buffer too short");
			}
			if (outOff + this.blockSize > output.Length)
			{
				throw new DataLengthException("output buffer too short");
			}
			if (this.firstStep)
			{
				this.firstStep = false;
				this.cipher.ProcessBlock(this.ofbV, 0, this.ofbOutV, 0);
				this.N3 = this.bytesToint(this.ofbOutV, 0);
				this.N4 = this.bytesToint(this.ofbOutV, 4);
			}
			this.N3 += 16843009;
			this.N4 += 16843012;
			this.intTobytes(this.N3, this.ofbV, 0);
			this.intTobytes(this.N4, this.ofbV, 4);
			this.cipher.ProcessBlock(this.ofbV, 0, this.ofbOutV, 0);
			for (int i = 0; i < this.blockSize; i++)
			{
				output[outOff + i] = this.ofbOutV[i] ^ input[inOff + i];
			}
			Array.Copy(this.ofbV, this.blockSize, this.ofbV, 0, this.ofbV.Length - this.blockSize);
			Array.Copy(this.ofbOutV, 0, this.ofbV, this.ofbV.Length - this.blockSize, this.blockSize);
			return this.blockSize;
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x00089D18 File Offset: 0x00088D18
		public void Reset()
		{
			Array.Copy(this.IV, 0, this.ofbV, 0, this.IV.Length);
			this.cipher.Reset();
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x00089D4C File Offset: 0x00088D4C
		private int bytesToint(byte[] inBytes, int inOff)
		{
			return (int)((long)((long)inBytes[inOff + 3] << 24) & (long)((ulong)(-16777216))) + (((int)inBytes[inOff + 2] << 16) & 16711680) + (((int)inBytes[inOff + 1] << 8) & 65280) + (int)(inBytes[inOff] & byte.MaxValue);
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x00089D94 File Offset: 0x00088D94
		private void intTobytes(int num, byte[] outBytes, int outOff)
		{
			outBytes[outOff + 3] = (byte)(num >> 24);
			outBytes[outOff + 2] = (byte)(num >> 16);
			outBytes[outOff + 1] = (byte)(num >> 8);
			outBytes[outOff] = (byte)num;
		}

		// Token: 0x04000F1E RID: 3870
		private const int C1 = 16843012;

		// Token: 0x04000F1F RID: 3871
		private const int C2 = 16843009;

		// Token: 0x04000F20 RID: 3872
		private byte[] IV;

		// Token: 0x04000F21 RID: 3873
		private byte[] ofbV;

		// Token: 0x04000F22 RID: 3874
		private byte[] ofbOutV;

		// Token: 0x04000F23 RID: 3875
		private readonly int blockSize;

		// Token: 0x04000F24 RID: 3876
		private readonly IBlockCipher cipher;

		// Token: 0x04000F25 RID: 3877
		private bool firstStep = true;

		// Token: 0x04000F26 RID: 3878
		private int N3;

		// Token: 0x04000F27 RID: 3879
		private int N4;
	}
}
