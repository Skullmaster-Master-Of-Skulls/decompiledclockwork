using System;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Paddings;

namespace Org.BouncyCastle.Crypto.Macs
{
	// Token: 0x0200035E RID: 862
	public class CbcBlockCipherMac : IMac
	{
		// Token: 0x06001701 RID: 5889 RVA: 0x00082E1C File Offset: 0x00081E1C
		public CbcBlockCipherMac(IBlockCipher cipher)
			: this(cipher, cipher.GetBlockSize() * 8 / 2, null)
		{
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x00082E3C File Offset: 0x00081E3C
		public CbcBlockCipherMac(IBlockCipher cipher, IBlockCipherPadding padding)
			: this(cipher, cipher.GetBlockSize() * 8 / 2, padding)
		{
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x00082E5C File Offset: 0x00081E5C
		public CbcBlockCipherMac(IBlockCipher cipher, int macSizeInBits)
			: this(cipher, macSizeInBits, null)
		{
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x00082E74 File Offset: 0x00081E74
		public CbcBlockCipherMac(IBlockCipher cipher, int macSizeInBits, IBlockCipherPadding padding)
		{
			if (macSizeInBits % 8 != 0)
			{
				throw new ArgumentException("MAC size must be multiple of 8");
			}
			this.cipher = new CbcBlockCipher(cipher);
			this.padding = padding;
			this.macSize = macSizeInBits / 8;
			this.buf = new byte[cipher.GetBlockSize()];
			this.bufOff = 0;
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x00082ECC File Offset: 0x00081ECC
		public string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName;
			}
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x00082EE4 File Offset: 0x00081EE4
		public void Init(ICipherParameters parameters)
		{
			this.Reset();
			this.cipher.Init(true, parameters);
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x00082F04 File Offset: 0x00081F04
		public int GetMacSize()
		{
			return this.macSize;
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x00082F18 File Offset: 0x00081F18
		public void Update(byte input)
		{
			if (this.bufOff == this.buf.Length)
			{
				this.cipher.ProcessBlock(this.buf, 0, this.buf, 0);
				this.bufOff = 0;
			}
			this.buf[this.bufOff++] = input;
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x00082F70 File Offset: 0x00081F70
		public void BlockUpdate(byte[] input, int inOff, int len)
		{
			if (len < 0)
			{
				throw new ArgumentException("Can't have a negative input length!");
			}
			int blockSize = this.cipher.GetBlockSize();
			int num = blockSize - this.bufOff;
			if (len > num)
			{
				Array.Copy(input, inOff, this.buf, this.bufOff, num);
				this.cipher.ProcessBlock(this.buf, 0, this.buf, 0);
				this.bufOff = 0;
				len -= num;
				inOff += num;
				while (len > blockSize)
				{
					this.cipher.ProcessBlock(input, inOff, this.buf, 0);
					len -= blockSize;
					inOff += blockSize;
				}
			}
			Array.Copy(input, inOff, this.buf, this.bufOff, len);
			this.bufOff += len;
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x0008302C File Offset: 0x0008202C
		public int DoFinal(byte[] output, int outOff)
		{
			int blockSize = this.cipher.GetBlockSize();
			if (this.padding == null)
			{
				while (this.bufOff < blockSize)
				{
					this.buf[this.bufOff++] = 0;
				}
			}
			else
			{
				if (this.bufOff == blockSize)
				{
					this.cipher.ProcessBlock(this.buf, 0, this.buf, 0);
					this.bufOff = 0;
				}
				this.padding.AddPadding(this.buf, this.bufOff);
			}
			this.cipher.ProcessBlock(this.buf, 0, this.buf, 0);
			Array.Copy(this.buf, 0, output, outOff, this.macSize);
			this.Reset();
			return this.macSize;
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x000830F0 File Offset: 0x000820F0
		public void Reset()
		{
			Array.Clear(this.buf, 0, this.buf.Length);
			this.bufOff = 0;
			this.cipher.Reset();
		}

		// Token: 0x04000E6B RID: 3691
		private byte[] buf;

		// Token: 0x04000E6C RID: 3692
		private int bufOff;

		// Token: 0x04000E6D RID: 3693
		private IBlockCipher cipher;

		// Token: 0x04000E6E RID: 3694
		private IBlockCipherPadding padding;

		// Token: 0x04000E6F RID: 3695
		private int macSize;
	}
}
