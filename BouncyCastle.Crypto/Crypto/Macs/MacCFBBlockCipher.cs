using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Macs
{
	// Token: 0x0200035F RID: 863
	internal class MacCFBBlockCipher : IBlockCipher
	{
		// Token: 0x0600170C RID: 5900 RVA: 0x00083124 File Offset: 0x00082124
		public MacCFBBlockCipher(IBlockCipher cipher, int bitBlockSize)
		{
			this.cipher = cipher;
			this.blockSize = bitBlockSize / 8;
			this.IV = new byte[cipher.GetBlockSize()];
			this.cfbV = new byte[cipher.GetBlockSize()];
			this.cfbOutV = new byte[cipher.GetBlockSize()];
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x0008317C File Offset: 0x0008217C
		public void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (parameters is ParametersWithIV)
			{
				ParametersWithIV parametersWithIV = (ParametersWithIV)parameters;
				byte[] iv = parametersWithIV.GetIV();
				if (iv.Length < this.IV.Length)
				{
					Array.Copy(iv, 0, this.IV, this.IV.Length - iv.Length, iv.Length);
				}
				else
				{
					Array.Copy(iv, 0, this.IV, 0, this.IV.Length);
				}
				parameters = parametersWithIV.Parameters;
			}
			this.Reset();
			this.cipher.Init(true, parameters);
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x0600170E RID: 5902 RVA: 0x000831FC File Offset: 0x000821FC
		public string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName + "/CFB" + this.blockSize * 8;
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x0600170F RID: 5903 RVA: 0x0008322C File Offset: 0x0008222C
		public bool IsPartialBlockOkay
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x0008323C File Offset: 0x0008223C
		public int GetBlockSize()
		{
			return this.blockSize;
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x00083250 File Offset: 0x00082250
		public int ProcessBlock(byte[] input, int inOff, byte[] outBytes, int outOff)
		{
			if (inOff + this.blockSize > input.Length)
			{
				throw new DataLengthException("input buffer too short");
			}
			if (outOff + this.blockSize > outBytes.Length)
			{
				throw new DataLengthException("output buffer too short");
			}
			this.cipher.ProcessBlock(this.cfbV, 0, this.cfbOutV, 0);
			for (int i = 0; i < this.blockSize; i++)
			{
				outBytes[outOff + i] = this.cfbOutV[i] ^ input[inOff + i];
			}
			Array.Copy(this.cfbV, this.blockSize, this.cfbV, 0, this.cfbV.Length - this.blockSize);
			Array.Copy(outBytes, outOff, this.cfbV, this.cfbV.Length - this.blockSize, this.blockSize);
			return this.blockSize;
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x00083320 File Offset: 0x00082320
		public void Reset()
		{
			this.IV.CopyTo(this.cfbV, 0);
			this.cipher.Reset();
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x0008334C File Offset: 0x0008234C
		public void GetMacBlock(byte[] mac)
		{
			this.cipher.ProcessBlock(this.cfbV, 0, mac, 0);
		}

		// Token: 0x04000E70 RID: 3696
		private byte[] IV;

		// Token: 0x04000E71 RID: 3697
		private byte[] cfbV;

		// Token: 0x04000E72 RID: 3698
		private byte[] cfbOutV;

		// Token: 0x04000E73 RID: 3699
		private readonly int blockSize;

		// Token: 0x04000E74 RID: 3700
		private readonly IBlockCipher cipher;
	}
}
