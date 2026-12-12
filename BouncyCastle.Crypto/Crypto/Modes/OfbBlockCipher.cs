using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x0200037F RID: 895
	public class OfbBlockCipher : IBlockCipher
	{
		// Token: 0x06001874 RID: 6260 RVA: 0x0008A9D8 File Offset: 0x000899D8
		public OfbBlockCipher(IBlockCipher cipher, int blockSize)
		{
			this.cipher = cipher;
			this.blockSize = blockSize / 8;
			this.IV = new byte[cipher.GetBlockSize()];
			this.ofbV = new byte[cipher.GetBlockSize()];
			this.ofbOutV = new byte[cipher.GetBlockSize()];
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x0008AA30 File Offset: 0x00089A30
		public IBlockCipher GetUnderlyingCipher()
		{
			return this.cipher;
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x0008AA44 File Offset: 0x00089A44
		public void Init(bool forEncryption, ICipherParameters parameters)
		{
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

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001877 RID: 6263 RVA: 0x0008AAE8 File Offset: 0x00089AE8
		public string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName + "/OFB" + this.blockSize * 8;
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001878 RID: 6264 RVA: 0x0008AB18 File Offset: 0x00089B18
		public bool IsPartialBlockOkay
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x0008AB28 File Offset: 0x00089B28
		public int GetBlockSize()
		{
			return this.blockSize;
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x0008AB3C File Offset: 0x00089B3C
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
			this.cipher.ProcessBlock(this.ofbV, 0, this.ofbOutV, 0);
			for (int i = 0; i < this.blockSize; i++)
			{
				output[outOff + i] = this.ofbOutV[i] ^ input[inOff + i];
			}
			Array.Copy(this.ofbV, this.blockSize, this.ofbV, 0, this.ofbV.Length - this.blockSize);
			Array.Copy(this.ofbOutV, 0, this.ofbV, this.ofbV.Length - this.blockSize, this.blockSize);
			return this.blockSize;
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x0008AC10 File Offset: 0x00089C10
		public void Reset()
		{
			Array.Copy(this.IV, 0, this.ofbV, 0, this.IV.Length);
			this.cipher.Reset();
		}

		// Token: 0x04000F3F RID: 3903
		private byte[] IV;

		// Token: 0x04000F40 RID: 3904
		private byte[] ofbV;

		// Token: 0x04000F41 RID: 3905
		private byte[] ofbOutV;

		// Token: 0x04000F42 RID: 3906
		private readonly int blockSize;

		// Token: 0x04000F43 RID: 3907
		private readonly IBlockCipher cipher;
	}
}
