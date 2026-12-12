using System;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Paddings;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Macs
{
	// Token: 0x02000361 RID: 865
	public class CMac : IMac
	{
		// Token: 0x0600171F RID: 5919 RVA: 0x00083680 File Offset: 0x00082680
		public CMac(IBlockCipher cipher)
			: this(cipher, cipher.GetBlockSize() * 8)
		{
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x0008369C File Offset: 0x0008269C
		public CMac(IBlockCipher cipher, int macSizeInBits)
		{
			if (macSizeInBits % 8 != 0)
			{
				throw new ArgumentException("MAC size must be multiple of 8");
			}
			if (macSizeInBits > cipher.GetBlockSize() * 8)
			{
				throw new ArgumentException("MAC size must be less or equal to " + cipher.GetBlockSize() * 8);
			}
			if (cipher.GetBlockSize() != 8 && cipher.GetBlockSize() != 16)
			{
				throw new ArgumentException("Block size must be either 64 or 128 bits");
			}
			this.cipher = new CbcBlockCipher(cipher);
			this.macSize = macSizeInBits / 8;
			this.mac = new byte[cipher.GetBlockSize()];
			this.buf = new byte[cipher.GetBlockSize()];
			this.ZEROES = new byte[cipher.GetBlockSize()];
			this.bufOff = 0;
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001721 RID: 5921 RVA: 0x00083754 File Offset: 0x00082754
		public string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName;
			}
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x0008376C File Offset: 0x0008276C
		private static int ShiftLeft(byte[] block, byte[] output)
		{
			int num = block.Length;
			uint num2 = 0U;
			while (--num >= 0)
			{
				uint num3 = (uint)block[num];
				output[num] = (byte)((num3 << 1) | num2);
				num2 = (num3 >> 7) & 1U;
			}
			return (int)num2;
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x000837A0 File Offset: 0x000827A0
		private static byte[] DoubleLu(byte[] input)
		{
			byte[] array = new byte[input.Length];
			int num = CMac.ShiftLeft(input, array);
			int num2 = ((input.Length == 16) ? 135 : 27);
			byte[] array2;
			IntPtr intPtr;
			(array2 = array)[(int)(intPtr = (IntPtr)(input.Length - 1))] = array2[(int)intPtr] ^ (byte)(num2 >> (1 - num << 3));
			return array;
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x000837F0 File Offset: 0x000827F0
		public void Init(ICipherParameters parameters)
		{
			if (parameters is KeyParameter)
			{
				this.cipher.Init(true, parameters);
				this.L = new byte[this.ZEROES.Length];
				this.cipher.ProcessBlock(this.ZEROES, 0, this.L, 0);
				this.Lu = CMac.DoubleLu(this.L);
				this.Lu2 = CMac.DoubleLu(this.Lu);
			}
			else if (parameters != null)
			{
				throw new ArgumentException("CMac mode only permits key to be set.", "parameters");
			}
			this.Reset();
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x0008387C File Offset: 0x0008287C
		public int GetMacSize()
		{
			return this.macSize;
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x00083890 File Offset: 0x00082890
		public void Update(byte input)
		{
			if (this.bufOff == this.buf.Length)
			{
				this.cipher.ProcessBlock(this.buf, 0, this.mac, 0);
				this.bufOff = 0;
			}
			this.buf[this.bufOff++] = input;
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x000838E8 File Offset: 0x000828E8
		public void BlockUpdate(byte[] inBytes, int inOff, int len)
		{
			if (len < 0)
			{
				throw new ArgumentException("Can't have a negative input length!");
			}
			int blockSize = this.cipher.GetBlockSize();
			int num = blockSize - this.bufOff;
			if (len > num)
			{
				Array.Copy(inBytes, inOff, this.buf, this.bufOff, num);
				this.cipher.ProcessBlock(this.buf, 0, this.mac, 0);
				this.bufOff = 0;
				len -= num;
				inOff += num;
				while (len > blockSize)
				{
					this.cipher.ProcessBlock(inBytes, inOff, this.mac, 0);
					len -= blockSize;
					inOff += blockSize;
				}
			}
			Array.Copy(inBytes, inOff, this.buf, this.bufOff, len);
			this.bufOff += len;
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x000839A4 File Offset: 0x000829A4
		public int DoFinal(byte[] outBytes, int outOff)
		{
			int blockSize = this.cipher.GetBlockSize();
			byte[] array;
			if (this.bufOff == blockSize)
			{
				array = this.Lu;
			}
			else
			{
				new ISO7816d4Padding().AddPadding(this.buf, this.bufOff);
				array = this.Lu2;
			}
			for (int i = 0; i < this.mac.Length; i++)
			{
				byte[] array2;
				IntPtr intPtr;
				(array2 = this.buf)[(int)(intPtr = (IntPtr)i)] = array2[(int)intPtr] ^ array[i];
			}
			this.cipher.ProcessBlock(this.buf, 0, this.mac, 0);
			Array.Copy(this.mac, 0, outBytes, outOff, this.macSize);
			this.Reset();
			return this.macSize;
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x00083A50 File Offset: 0x00082A50
		public void Reset()
		{
			Array.Clear(this.buf, 0, this.buf.Length);
			this.bufOff = 0;
			this.cipher.Reset();
		}

		// Token: 0x04000E7B RID: 3707
		private const byte CONSTANT_128 = 135;

		// Token: 0x04000E7C RID: 3708
		private const byte CONSTANT_64 = 27;

		// Token: 0x04000E7D RID: 3709
		private byte[] ZEROES;

		// Token: 0x04000E7E RID: 3710
		private byte[] mac;

		// Token: 0x04000E7F RID: 3711
		private byte[] buf;

		// Token: 0x04000E80 RID: 3712
		private int bufOff;

		// Token: 0x04000E81 RID: 3713
		private IBlockCipher cipher;

		// Token: 0x04000E82 RID: 3714
		private int macSize;

		// Token: 0x04000E83 RID: 3715
		private byte[] L;

		// Token: 0x04000E84 RID: 3716
		private byte[] Lu;

		// Token: 0x04000E85 RID: 3717
		private byte[] Lu2;
	}
}
