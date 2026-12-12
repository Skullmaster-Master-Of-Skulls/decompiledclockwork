using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x02000372 RID: 882
	public class CbcBlockCipher : IBlockCipher
	{
		// Token: 0x060017B5 RID: 6069 RVA: 0x00086FB0 File Offset: 0x00085FB0
		public CbcBlockCipher(IBlockCipher cipher)
		{
			this.cipher = cipher;
			this.blockSize = cipher.GetBlockSize();
			this.IV = new byte[this.blockSize];
			this.cbcV = new byte[this.blockSize];
			this.cbcNextV = new byte[this.blockSize];
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x0008700C File Offset: 0x0008600C
		public IBlockCipher GetUnderlyingCipher()
		{
			return this.cipher;
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x00087020 File Offset: 0x00086020
		public void Init(bool forEncryption, ICipherParameters parameters)
		{
			bool flag = this.encrypting;
			this.encrypting = forEncryption;
			if (parameters is ParametersWithIV)
			{
				ParametersWithIV parametersWithIV = (ParametersWithIV)parameters;
				byte[] iv = parametersWithIV.GetIV();
				if (iv.Length != this.blockSize)
				{
					throw new ArgumentException("initialisation vector must be the same length as block size");
				}
				Array.Copy(iv, 0, this.IV, 0, iv.Length);
				parameters = parametersWithIV.Parameters;
			}
			this.Reset();
			if (parameters != null)
			{
				this.cipher.Init(this.encrypting, parameters);
				return;
			}
			if (flag != this.encrypting)
			{
				throw new ArgumentException("cannot change encrypting state without providing key.");
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x060017B8 RID: 6072 RVA: 0x000870B0 File Offset: 0x000860B0
		public string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName + "/CBC";
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x060017B9 RID: 6073 RVA: 0x000870D4 File Offset: 0x000860D4
		public bool IsPartialBlockOkay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x000870E4 File Offset: 0x000860E4
		public int GetBlockSize()
		{
			return this.cipher.GetBlockSize();
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x000870FC File Offset: 0x000860FC
		public int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			if (!this.encrypting)
			{
				return this.DecryptBlock(input, inOff, output, outOff);
			}
			return this.EncryptBlock(input, inOff, output, outOff);
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x00087128 File Offset: 0x00086128
		public void Reset()
		{
			Array.Copy(this.IV, 0, this.cbcV, 0, this.IV.Length);
			Array.Clear(this.cbcNextV, 0, this.cbcNextV.Length);
			this.cipher.Reset();
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x00087170 File Offset: 0x00086170
		private int EncryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff)
		{
			if (inOff + this.blockSize > input.Length)
			{
				throw new DataLengthException("input buffer too short");
			}
			for (int i = 0; i < this.blockSize; i++)
			{
				byte[] array;
				IntPtr intPtr;
				(array = this.cbcV)[(int)(intPtr = (IntPtr)i)] = array[(int)intPtr] ^ input[inOff + i];
			}
			int num = this.cipher.ProcessBlock(this.cbcV, 0, outBytes, outOff);
			Array.Copy(outBytes, outOff, this.cbcV, 0, this.cbcV.Length);
			return num;
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x000871EC File Offset: 0x000861EC
		private int DecryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff)
		{
			if (inOff + this.blockSize > input.Length)
			{
				throw new DataLengthException("input buffer too short");
			}
			Array.Copy(input, inOff, this.cbcNextV, 0, this.blockSize);
			int num = this.cipher.ProcessBlock(input, inOff, outBytes, outOff);
			for (int i = 0; i < this.blockSize; i++)
			{
				IntPtr intPtr;
				outBytes[(int)(intPtr = (IntPtr)(outOff + i))] = outBytes[(int)intPtr] ^ this.cbcV[i];
			}
			byte[] array = this.cbcV;
			this.cbcV = this.cbcNextV;
			this.cbcNextV = array;
			return num;
		}

		// Token: 0x04000EDC RID: 3804
		private byte[] IV;

		// Token: 0x04000EDD RID: 3805
		private byte[] cbcV;

		// Token: 0x04000EDE RID: 3806
		private byte[] cbcNextV;

		// Token: 0x04000EDF RID: 3807
		private int blockSize;

		// Token: 0x04000EE0 RID: 3808
		private IBlockCipher cipher;

		// Token: 0x04000EE1 RID: 3809
		private bool encrypting;
	}
}
