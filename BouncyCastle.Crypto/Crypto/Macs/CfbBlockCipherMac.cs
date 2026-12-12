using System;
using Org.BouncyCastle.Crypto.Paddings;

namespace Org.BouncyCastle.Crypto.Macs
{
	// Token: 0x02000360 RID: 864
	public class CfbBlockCipherMac : IMac
	{
		// Token: 0x06001714 RID: 5908 RVA: 0x00083370 File Offset: 0x00082370
		public CfbBlockCipherMac(IBlockCipher cipher)
			: this(cipher, 8, cipher.GetBlockSize() * 8 / 2, null)
		{
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x00083390 File Offset: 0x00082390
		public CfbBlockCipherMac(IBlockCipher cipher, IBlockCipherPadding padding)
			: this(cipher, 8, cipher.GetBlockSize() * 8 / 2, padding)
		{
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x000833B0 File Offset: 0x000823B0
		public CfbBlockCipherMac(IBlockCipher cipher, int cfbBitSize, int macSizeInBits)
			: this(cipher, cfbBitSize, macSizeInBits, null)
		{
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x000833C8 File Offset: 0x000823C8
		public CfbBlockCipherMac(IBlockCipher cipher, int cfbBitSize, int macSizeInBits, IBlockCipherPadding padding)
		{
			if (macSizeInBits % 8 != 0)
			{
				throw new ArgumentException("MAC size must be multiple of 8");
			}
			this.mac = new byte[cipher.GetBlockSize()];
			this.cipher = new MacCFBBlockCipher(cipher, cfbBitSize);
			this.padding = padding;
			this.macSize = macSizeInBits / 8;
			this.Buffer = new byte[this.cipher.GetBlockSize()];
			this.bufOff = 0;
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001718 RID: 5912 RVA: 0x00083438 File Offset: 0x00082438
		public string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName;
			}
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x00083450 File Offset: 0x00082450
		public void Init(ICipherParameters parameters)
		{
			this.Reset();
			this.cipher.Init(true, parameters);
		}

		// Token: 0x0600171A RID: 5914 RVA: 0x00083470 File Offset: 0x00082470
		public int GetMacSize()
		{
			return this.macSize;
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x00083484 File Offset: 0x00082484
		public void Update(byte input)
		{
			if (this.bufOff == this.Buffer.Length)
			{
				this.cipher.ProcessBlock(this.Buffer, 0, this.mac, 0);
				this.bufOff = 0;
			}
			this.Buffer[this.bufOff++] = input;
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x000834DC File Offset: 0x000824DC
		public void BlockUpdate(byte[] input, int inOff, int len)
		{
			if (len < 0)
			{
				throw new ArgumentException("Can't have a negative input length!");
			}
			int blockSize = this.cipher.GetBlockSize();
			int num = 0;
			int num2 = blockSize - this.bufOff;
			if (len > num2)
			{
				Array.Copy(input, inOff, this.Buffer, this.bufOff, num2);
				num += this.cipher.ProcessBlock(this.Buffer, 0, this.mac, 0);
				this.bufOff = 0;
				len -= num2;
				inOff += num2;
				while (len > blockSize)
				{
					num += this.cipher.ProcessBlock(input, inOff, this.mac, 0);
					len -= blockSize;
					inOff += blockSize;
				}
			}
			Array.Copy(input, inOff, this.Buffer, this.bufOff, len);
			this.bufOff += len;
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x000835A0 File Offset: 0x000825A0
		public int DoFinal(byte[] output, int outOff)
		{
			int blockSize = this.cipher.GetBlockSize();
			if (this.padding == null)
			{
				while (this.bufOff < blockSize)
				{
					this.Buffer[this.bufOff++] = 0;
				}
			}
			else
			{
				this.padding.AddPadding(this.Buffer, this.bufOff);
			}
			this.cipher.ProcessBlock(this.Buffer, 0, this.mac, 0);
			this.cipher.GetMacBlock(this.mac);
			Array.Copy(this.mac, 0, output, outOff, this.macSize);
			this.Reset();
			return this.macSize;
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x0008364C File Offset: 0x0008264C
		public void Reset()
		{
			Array.Clear(this.Buffer, 0, this.Buffer.Length);
			this.bufOff = 0;
			this.cipher.Reset();
		}

		// Token: 0x04000E75 RID: 3701
		private byte[] mac;

		// Token: 0x04000E76 RID: 3702
		private byte[] Buffer;

		// Token: 0x04000E77 RID: 3703
		private int bufOff;

		// Token: 0x04000E78 RID: 3704
		private MacCFBBlockCipher cipher;

		// Token: 0x04000E79 RID: 3705
		private IBlockCipherPadding padding;

		// Token: 0x04000E7A RID: 3706
		private int macSize;
	}
}
