using System;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x02000379 RID: 889
	public class CtsBlockCipher : BufferedBlockCipher
	{
		// Token: 0x0600181F RID: 6175 RVA: 0x000883F8 File Offset: 0x000873F8
		public CtsBlockCipher(IBlockCipher cipher)
		{
			if (cipher is OfbBlockCipher || cipher is CfbBlockCipher)
			{
				throw new ArgumentException("CtsBlockCipher can only accept ECB, or CBC ciphers");
			}
			this.cipher = cipher;
			this.blockSize = cipher.GetBlockSize();
			this.buf = new byte[this.blockSize * 2];
			this.bufOff = 0;
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x00088454 File Offset: 0x00087454
		public override int GetUpdateOutputSize(int length)
		{
			int num = length + this.bufOff;
			int num2 = num % this.buf.Length;
			if (num2 == 0)
			{
				return num - this.buf.Length;
			}
			return num - num2;
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x00088488 File Offset: 0x00087488
		public override int GetOutputSize(int length)
		{
			return length + this.bufOff;
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x000884A0 File Offset: 0x000874A0
		public override int ProcessByte(byte input, byte[] output, int outOff)
		{
			int num = 0;
			if (this.bufOff == this.buf.Length)
			{
				num = this.cipher.ProcessBlock(this.buf, 0, output, outOff);
				Array.Copy(this.buf, this.blockSize, this.buf, 0, this.blockSize);
				this.bufOff = this.blockSize;
			}
			this.buf[this.bufOff++] = input;
			return num;
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x00088518 File Offset: 0x00087518
		public override int ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff)
		{
			if (length < 0)
			{
				throw new ArgumentException("Can't have a negative input outLength!");
			}
			int num = this.GetBlockSize();
			int updateOutputSize = this.GetUpdateOutputSize(length);
			if (updateOutputSize > 0 && outOff + updateOutputSize > output.Length)
			{
				throw new DataLengthException("output buffer too short");
			}
			int num2 = 0;
			int num3 = this.buf.Length - this.bufOff;
			if (length > num3)
			{
				Array.Copy(input, inOff, this.buf, this.bufOff, num3);
				num2 += this.cipher.ProcessBlock(this.buf, 0, output, outOff);
				Array.Copy(this.buf, num, this.buf, 0, num);
				this.bufOff = num;
				length -= num3;
				inOff += num3;
				while (length > num)
				{
					Array.Copy(input, inOff, this.buf, this.bufOff, num);
					num2 += this.cipher.ProcessBlock(this.buf, 0, output, outOff + num2);
					Array.Copy(this.buf, num, this.buf, 0, num);
					length -= num;
					inOff += num;
				}
			}
			Array.Copy(input, inOff, this.buf, this.bufOff, length);
			this.bufOff += length;
			return num2;
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x00088640 File Offset: 0x00087640
		public override int DoFinal(byte[] output, int outOff)
		{
			if (this.bufOff + outOff > output.Length)
			{
				throw new DataLengthException("output buffer too small in doFinal");
			}
			int num = this.cipher.GetBlockSize();
			int num2 = this.bufOff - num;
			byte[] array = new byte[num];
			if (this.forEncryption)
			{
				this.cipher.ProcessBlock(this.buf, 0, array, 0);
				if (this.bufOff < num)
				{
					throw new DataLengthException("need at least one block of input for CTS");
				}
				for (int num3 = this.bufOff; num3 != this.buf.Length; num3++)
				{
					this.buf[num3] = array[num3 - num];
				}
				for (int num4 = num; num4 != this.bufOff; num4++)
				{
					byte[] buf;
					IntPtr intPtr;
					(buf = this.buf)[(int)(intPtr = (IntPtr)num4)] = buf[(int)intPtr] ^ array[num4 - num];
				}
				IBlockCipher blockCipher = ((this.cipher is CbcBlockCipher) ? ((CbcBlockCipher)this.cipher).GetUnderlyingCipher() : this.cipher);
				blockCipher.ProcessBlock(this.buf, num, output, outOff);
				Array.Copy(array, 0, output, outOff + num, num2);
			}
			else
			{
				byte[] array2 = new byte[num];
				IBlockCipher blockCipher2 = ((this.cipher is CbcBlockCipher) ? ((CbcBlockCipher)this.cipher).GetUnderlyingCipher() : this.cipher);
				blockCipher2.ProcessBlock(this.buf, 0, array, 0);
				for (int num5 = num; num5 != this.bufOff; num5++)
				{
					array2[num5 - num] = array[num5 - num] ^ this.buf[num5];
				}
				Array.Copy(this.buf, num, array, 0, num2);
				this.cipher.ProcessBlock(array, 0, output, outOff);
				Array.Copy(array2, 0, output, outOff + num, num2);
			}
			int bufOff = this.bufOff;
			this.Reset();
			return bufOff;
		}

		// Token: 0x04000EF7 RID: 3831
		private readonly int blockSize;
	}
}
