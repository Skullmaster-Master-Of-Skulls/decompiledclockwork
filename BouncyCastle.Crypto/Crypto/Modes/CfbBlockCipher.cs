using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x02000375 RID: 885
	public class CfbBlockCipher : IBlockCipher
	{
		// Token: 0x060017E0 RID: 6112 RVA: 0x00087A88 File Offset: 0x00086A88
		public CfbBlockCipher(IBlockCipher cipher, int bitBlockSize)
		{
			this.cipher = cipher;
			this.blockSize = bitBlockSize / 8;
			this.IV = new byte[cipher.GetBlockSize()];
			this.cfbV = new byte[cipher.GetBlockSize()];
			this.cfbOutV = new byte[cipher.GetBlockSize()];
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x00087AE0 File Offset: 0x00086AE0
		public IBlockCipher GetUnderlyingCipher()
		{
			return this.cipher;
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x00087AF4 File Offset: 0x00086AF4
		public void Init(bool forEncryption, ICipherParameters parameters)
		{
			this.encrypting = forEncryption;
			if (parameters is ParametersWithIV)
			{
				ParametersWithIV parametersWithIV = (ParametersWithIV)parameters;
				byte[] iv = parametersWithIV.GetIV();
				int num = this.IV.Length - iv.Length;
				Array.Copy(iv, 0, this.IV, num, iv.Length);
				Array.Clear(this.IV, 0, num);
				parameters = parametersWithIV.Parameters;
			}
			this.Reset();
			if (parameters != null)
			{
				this.cipher.Init(true, parameters);
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x060017E3 RID: 6115 RVA: 0x00087B68 File Offset: 0x00086B68
		public string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName + "/CFB" + this.blockSize * 8;
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x00087B98 File Offset: 0x00086B98
		public bool IsPartialBlockOkay
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x00087BA8 File Offset: 0x00086BA8
		public int GetBlockSize()
		{
			return this.blockSize;
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x00087BBC File Offset: 0x00086BBC
		public int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			if (!this.encrypting)
			{
				return this.DecryptBlock(input, inOff, output, outOff);
			}
			return this.EncryptBlock(input, inOff, output, outOff);
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x00087BE8 File Offset: 0x00086BE8
		public int EncryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff)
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

		// Token: 0x060017E8 RID: 6120 RVA: 0x00087CB8 File Offset: 0x00086CB8
		public int DecryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff)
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
			Array.Copy(this.cfbV, this.blockSize, this.cfbV, 0, this.cfbV.Length - this.blockSize);
			Array.Copy(input, inOff, this.cfbV, this.cfbV.Length - this.blockSize, this.blockSize);
			for (int i = 0; i < this.blockSize; i++)
			{
				outBytes[outOff + i] = this.cfbOutV[i] ^ input[inOff + i];
			}
			return this.blockSize;
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x00087D88 File Offset: 0x00086D88
		public void Reset()
		{
			Array.Copy(this.IV, 0, this.cfbV, 0, this.IV.Length);
			this.cipher.Reset();
		}

		// Token: 0x04000EEC RID: 3820
		private byte[] IV;

		// Token: 0x04000EED RID: 3821
		private byte[] cfbV;

		// Token: 0x04000EEE RID: 3822
		private byte[] cfbOutV;

		// Token: 0x04000EEF RID: 3823
		private bool encrypting;

		// Token: 0x04000EF0 RID: 3824
		private readonly int blockSize;

		// Token: 0x04000EF1 RID: 3825
		private readonly IBlockCipher cipher;
	}
}
