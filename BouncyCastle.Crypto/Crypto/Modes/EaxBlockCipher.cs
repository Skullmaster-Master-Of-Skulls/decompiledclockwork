using System;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x0200037A RID: 890
	public class EaxBlockCipher : IAeadBlockCipher
	{
		// Token: 0x06001825 RID: 6181 RVA: 0x00088800 File Offset: 0x00087800
		public EaxBlockCipher(IBlockCipher cipher)
		{
			this.blockSize = cipher.GetBlockSize();
			this.mac = new CMac(cipher);
			this.macBlock = new byte[this.blockSize];
			this.associatedTextMac = new byte[this.mac.GetMacSize()];
			this.nonceMac = new byte[this.mac.GetMacSize()];
			this.cipher = new SicBlockCipher(cipher);
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06001826 RID: 6182 RVA: 0x00088874 File Offset: 0x00087874
		public virtual string AlgorithmName
		{
			get
			{
				return this.cipher.GetUnderlyingCipher().AlgorithmName + "/EAX";
			}
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x0008889C File Offset: 0x0008789C
		public virtual IBlockCipher GetUnderlyingCipher()
		{
			return this.cipher;
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x000888B0 File Offset: 0x000878B0
		public virtual int GetBlockSize()
		{
			return this.cipher.GetBlockSize();
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x000888C8 File Offset: 0x000878C8
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			this.forEncryption = forEncryption;
			byte[] array;
			ICipherParameters cipherParameters;
			if (parameters is AeadParameters)
			{
				AeadParameters aeadParameters = (AeadParameters)parameters;
				array = aeadParameters.GetNonce();
				this.initialAssociatedText = aeadParameters.GetAssociatedText();
				this.macSize = aeadParameters.MacSize / 8;
				cipherParameters = aeadParameters.Key;
			}
			else
			{
				if (!(parameters is ParametersWithIV))
				{
					throw new ArgumentException("invalid parameters passed to EAX");
				}
				ParametersWithIV parametersWithIV = (ParametersWithIV)parameters;
				array = parametersWithIV.GetIV();
				this.initialAssociatedText = null;
				this.macSize = this.mac.GetMacSize() / 2;
				cipherParameters = parametersWithIV.Parameters;
			}
			this.bufBlock = new byte[forEncryption ? this.blockSize : (this.blockSize + this.macSize)];
			byte[] array2 = new byte[this.blockSize];
			this.mac.Init(cipherParameters);
			array2[this.blockSize - 1] = 0;
			this.mac.BlockUpdate(array2, 0, this.blockSize);
			this.mac.BlockUpdate(array, 0, array.Length);
			this.mac.DoFinal(this.nonceMac, 0);
			this.cipher.Init(true, new ParametersWithIV(null, this.nonceMac));
			this.Reset();
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x000889F8 File Offset: 0x000879F8
		private void InitCipher()
		{
			if (this.cipherInitialized)
			{
				return;
			}
			this.cipherInitialized = true;
			this.mac.DoFinal(this.associatedTextMac, 0);
			byte[] array = new byte[this.blockSize];
			array[this.blockSize - 1] = 2;
			this.mac.BlockUpdate(array, 0, this.blockSize);
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x00088A54 File Offset: 0x00087A54
		private void CalculateMac()
		{
			byte[] array = new byte[this.blockSize];
			this.mac.DoFinal(array, 0);
			for (int i = 0; i < this.macBlock.Length; i++)
			{
				this.macBlock[i] = this.nonceMac[i] ^ this.associatedTextMac[i] ^ array[i];
			}
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x00088AAC File Offset: 0x00087AAC
		public virtual void Reset()
		{
			this.Reset(true);
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x00088AC0 File Offset: 0x00087AC0
		private void Reset(bool clearMac)
		{
			this.cipher.Reset();
			this.mac.Reset();
			this.bufOff = 0;
			Array.Clear(this.bufBlock, 0, this.bufBlock.Length);
			if (clearMac)
			{
				Array.Clear(this.macBlock, 0, this.macBlock.Length);
			}
			byte[] array = new byte[this.blockSize];
			array[this.blockSize - 1] = 1;
			this.mac.BlockUpdate(array, 0, this.blockSize);
			this.cipherInitialized = false;
			if (this.initialAssociatedText != null)
			{
				this.ProcessAadBytes(this.initialAssociatedText, 0, this.initialAssociatedText.Length);
			}
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x00088B64 File Offset: 0x00087B64
		public virtual void ProcessAadByte(byte input)
		{
			if (this.cipherInitialized)
			{
				throw new InvalidOperationException("AAD data cannot be added after encryption/decryption processing has begun.");
			}
			this.mac.Update(input);
		}

		// Token: 0x0600182F RID: 6191 RVA: 0x00088B90 File Offset: 0x00087B90
		public virtual void ProcessAadBytes(byte[] inBytes, int inOff, int len)
		{
			if (this.cipherInitialized)
			{
				throw new InvalidOperationException("AAD data cannot be added after encryption/decryption processing has begun.");
			}
			this.mac.BlockUpdate(inBytes, inOff, len);
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x00088BC0 File Offset: 0x00087BC0
		public virtual int ProcessByte(byte input, byte[] outBytes, int outOff)
		{
			this.InitCipher();
			return this.Process(input, outBytes, outOff);
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x00088BDC File Offset: 0x00087BDC
		public virtual int ProcessBytes(byte[] inBytes, int inOff, int len, byte[] outBytes, int outOff)
		{
			this.InitCipher();
			int num = 0;
			for (int num2 = 0; num2 != len; num2++)
			{
				num += this.Process(inBytes[inOff + num2], outBytes, outOff + num);
			}
			return num;
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x00088C14 File Offset: 0x00087C14
		public virtual int DoFinal(byte[] outBytes, int outOff)
		{
			this.InitCipher();
			int num = this.bufOff;
			byte[] array = new byte[this.bufBlock.Length];
			this.bufOff = 0;
			if (this.forEncryption)
			{
				Check.OutputLength(outBytes, outOff, num + this.macSize, "Output buffer too short");
				this.cipher.ProcessBlock(this.bufBlock, 0, array, 0);
				Array.Copy(array, 0, outBytes, outOff, num);
				this.mac.BlockUpdate(array, 0, num);
				this.CalculateMac();
				Array.Copy(this.macBlock, 0, outBytes, outOff + num, this.macSize);
				this.Reset(false);
				return num + this.macSize;
			}
			if (num < this.macSize)
			{
				throw new InvalidCipherTextException("data too short");
			}
			Check.OutputLength(outBytes, outOff, num - this.macSize, "Output buffer too short");
			if (num > this.macSize)
			{
				this.mac.BlockUpdate(this.bufBlock, 0, num - this.macSize);
				this.cipher.ProcessBlock(this.bufBlock, 0, array, 0);
				Array.Copy(array, 0, outBytes, outOff, num - this.macSize);
			}
			this.CalculateMac();
			if (!this.VerifyMac(this.bufBlock, num - this.macSize))
			{
				throw new InvalidCipherTextException("mac check in EAX failed");
			}
			this.Reset(false);
			return num - this.macSize;
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x00088D60 File Offset: 0x00087D60
		public virtual byte[] GetMac()
		{
			byte[] array = new byte[this.macSize];
			Array.Copy(this.macBlock, 0, array, 0, this.macSize);
			return array;
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x00088D90 File Offset: 0x00087D90
		public virtual int GetUpdateOutputSize(int len)
		{
			int num = len + this.bufOff;
			if (!this.forEncryption)
			{
				if (num < this.macSize)
				{
					return 0;
				}
				num -= this.macSize;
			}
			return num - num % this.blockSize;
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x00088DCC File Offset: 0x00087DCC
		public virtual int GetOutputSize(int len)
		{
			int num = len + this.bufOff;
			if (this.forEncryption)
			{
				return num + this.macSize;
			}
			if (num >= this.macSize)
			{
				return num - this.macSize;
			}
			return 0;
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x00088E08 File Offset: 0x00087E08
		private int Process(byte b, byte[] outBytes, int outOff)
		{
			this.bufBlock[this.bufOff++] = b;
			if (this.bufOff == this.bufBlock.Length)
			{
				Check.OutputLength(outBytes, outOff, this.blockSize, "Output buffer is too short");
				int num;
				if (this.forEncryption)
				{
					num = this.cipher.ProcessBlock(this.bufBlock, 0, outBytes, outOff);
					this.mac.BlockUpdate(outBytes, outOff, this.blockSize);
				}
				else
				{
					this.mac.BlockUpdate(this.bufBlock, 0, this.blockSize);
					num = this.cipher.ProcessBlock(this.bufBlock, 0, outBytes, outOff);
				}
				this.bufOff = 0;
				if (!this.forEncryption)
				{
					Array.Copy(this.bufBlock, this.blockSize, this.bufBlock, 0, this.macSize);
					this.bufOff = this.macSize;
				}
				return num;
			}
			return 0;
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x00088EF0 File Offset: 0x00087EF0
		private bool VerifyMac(byte[] mac, int off)
		{
			int num = 0;
			for (int i = 0; i < this.macSize; i++)
			{
				num |= (int)(this.macBlock[i] ^ mac[off + i]);
			}
			return num == 0;
		}

		// Token: 0x04000EF8 RID: 3832
		private SicBlockCipher cipher;

		// Token: 0x04000EF9 RID: 3833
		private bool forEncryption;

		// Token: 0x04000EFA RID: 3834
		private int blockSize;

		// Token: 0x04000EFB RID: 3835
		private IMac mac;

		// Token: 0x04000EFC RID: 3836
		private byte[] nonceMac;

		// Token: 0x04000EFD RID: 3837
		private byte[] associatedTextMac;

		// Token: 0x04000EFE RID: 3838
		private byte[] macBlock;

		// Token: 0x04000EFF RID: 3839
		private int macSize;

		// Token: 0x04000F00 RID: 3840
		private byte[] bufBlock;

		// Token: 0x04000F01 RID: 3841
		private int bufOff;

		// Token: 0x04000F02 RID: 3842
		private bool cipherInitialized;

		// Token: 0x04000F03 RID: 3843
		private byte[] initialAssociatedText;

		// Token: 0x0200037B RID: 891
		private enum Tag : byte
		{
			// Token: 0x04000F05 RID: 3845
			N,
			// Token: 0x04000F06 RID: 3846
			H,
			// Token: 0x04000F07 RID: 3847
			C
		}
	}
}
