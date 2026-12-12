using System;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Paddings;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Macs
{
	// Token: 0x02000365 RID: 869
	public class ISO9797Alg3Mac : IMac
	{
		// Token: 0x0600174B RID: 5963 RVA: 0x00084584 File Offset: 0x00083584
		public ISO9797Alg3Mac(IBlockCipher cipher)
			: this(cipher, cipher.GetBlockSize() * 8, null)
		{
		}

		// Token: 0x0600174C RID: 5964 RVA: 0x000845A4 File Offset: 0x000835A4
		public ISO9797Alg3Mac(IBlockCipher cipher, IBlockCipherPadding padding)
			: this(cipher, cipher.GetBlockSize() * 8, padding)
		{
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x000845C4 File Offset: 0x000835C4
		public ISO9797Alg3Mac(IBlockCipher cipher, int macSizeInBits)
			: this(cipher, macSizeInBits, null)
		{
		}

		// Token: 0x0600174E RID: 5966 RVA: 0x000845DC File Offset: 0x000835DC
		public ISO9797Alg3Mac(IBlockCipher cipher, int macSizeInBits, IBlockCipherPadding padding)
		{
			if (macSizeInBits % 8 != 0)
			{
				throw new ArgumentException("MAC size must be multiple of 8");
			}
			if (!(cipher is DesEngine))
			{
				throw new ArgumentException("cipher must be instance of DesEngine");
			}
			this.cipher = new CbcBlockCipher(cipher);
			this.padding = padding;
			this.macSize = macSizeInBits / 8;
			this.mac = new byte[cipher.GetBlockSize()];
			this.buf = new byte[cipher.GetBlockSize()];
			this.bufOff = 0;
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x0600174F RID: 5967 RVA: 0x00084658 File Offset: 0x00083658
		public string AlgorithmName
		{
			get
			{
				return "ISO9797Alg3";
			}
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x0008466C File Offset: 0x0008366C
		public void Init(ICipherParameters parameters)
		{
			this.Reset();
			if (!(parameters is KeyParameter) && !(parameters is ParametersWithIV))
			{
				throw new ArgumentException("parameters must be an instance of KeyParameter or ParametersWithIV");
			}
			KeyParameter keyParameter;
			if (parameters is KeyParameter)
			{
				keyParameter = (KeyParameter)parameters;
			}
			else
			{
				keyParameter = (KeyParameter)((ParametersWithIV)parameters).Parameters;
			}
			byte[] key = keyParameter.GetKey();
			KeyParameter keyParameter2;
			if (key.Length == 16)
			{
				keyParameter2 = new KeyParameter(key, 0, 8);
				this.lastKey2 = new KeyParameter(key, 8, 8);
				this.lastKey3 = keyParameter2;
			}
			else
			{
				if (key.Length != 24)
				{
					throw new ArgumentException("Key must be either 112 or 168 bit long");
				}
				keyParameter2 = new KeyParameter(key, 0, 8);
				this.lastKey2 = new KeyParameter(key, 8, 8);
				this.lastKey3 = new KeyParameter(key, 16, 8);
			}
			if (parameters is ParametersWithIV)
			{
				this.cipher.Init(true, new ParametersWithIV(keyParameter2, ((ParametersWithIV)parameters).GetIV()));
				return;
			}
			this.cipher.Init(true, keyParameter2);
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x00084758 File Offset: 0x00083758
		public int GetMacSize()
		{
			return this.macSize;
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x0008476C File Offset: 0x0008376C
		public void Update(byte input)
		{
			if (this.bufOff == this.buf.Length)
			{
				this.cipher.ProcessBlock(this.buf, 0, this.mac, 0);
				this.bufOff = 0;
			}
			this.buf[this.bufOff++] = input;
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x000847C4 File Offset: 0x000837C4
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
				Array.Copy(input, inOff, this.buf, this.bufOff, num2);
				num += this.cipher.ProcessBlock(this.buf, 0, this.mac, 0);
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
			Array.Copy(input, inOff, this.buf, this.bufOff, len);
			this.bufOff += len;
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x00084888 File Offset: 0x00083888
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
					this.cipher.ProcessBlock(this.buf, 0, this.mac, 0);
					this.bufOff = 0;
				}
				this.padding.AddPadding(this.buf, this.bufOff);
			}
			this.cipher.ProcessBlock(this.buf, 0, this.mac, 0);
			DesEngine desEngine = new DesEngine();
			desEngine.Init(false, this.lastKey2);
			desEngine.ProcessBlock(this.mac, 0, this.mac, 0);
			desEngine.Init(true, this.lastKey3);
			desEngine.ProcessBlock(this.mac, 0, this.mac, 0);
			Array.Copy(this.mac, 0, output, outOff, this.macSize);
			this.Reset();
			return this.macSize;
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x00084998 File Offset: 0x00083998
		public void Reset()
		{
			Array.Clear(this.buf, 0, this.buf.Length);
			this.bufOff = 0;
			this.cipher.Reset();
		}

		// Token: 0x04000E99 RID: 3737
		private byte[] mac;

		// Token: 0x04000E9A RID: 3738
		private byte[] buf;

		// Token: 0x04000E9B RID: 3739
		private int bufOff;

		// Token: 0x04000E9C RID: 3740
		private IBlockCipher cipher;

		// Token: 0x04000E9D RID: 3741
		private IBlockCipherPadding padding;

		// Token: 0x04000E9E RID: 3742
		private int macSize;

		// Token: 0x04000E9F RID: 3743
		private KeyParameter lastKey2;

		// Token: 0x04000EA0 RID: 3744
		private KeyParameter lastKey3;
	}
}
