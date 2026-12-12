using System;

namespace Org.BouncyCastle.Crypto.Modes
{
	/// A Cipher Text Stealing (CTS) mode cipher. CTS allows block ciphers to
	/// be used to produce cipher text which is the same outLength as the plain text.
	// Token: 0x020002F6 RID: 758
	public class CtsBlockCipher : BufferedBlockCipher
	{
		/// Create a buffered block cipher that uses Cipher Text Stealing
		///
		/// @param cipher the underlying block cipher this buffering object wraps.
		// Token: 0x06001BD5 RID: 7125 RVA: 0x000A662C File Offset: 0x000A562C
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

		/// return the size of the output buffer required for an update of 'length' bytes.
		///
		/// @param length the outLength of the input.
		/// @return the space required to accommodate a call to update
		/// with length bytes of input.
		// Token: 0x06001BD6 RID: 7126 RVA: 0x000A6688 File Offset: 0x000A5688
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

		/// return the size of the output buffer required for an update plus a
		/// doFinal with an input of length bytes.
		///
		/// @param length the outLength of the input.
		/// @return the space required to accommodate a call to update and doFinal
		/// with length bytes of input.
		// Token: 0x06001BD7 RID: 7127 RVA: 0x000A66BA File Offset: 0x000A56BA
		public override int GetOutputSize(int length)
		{
			return length + this.bufOff;
		}

		/// process a single byte, producing an output block if neccessary.
		///
		/// @param in the input byte.
		/// @param out the space for any output that might be produced.
		/// @param outOff the offset from which the output will be copied.
		/// @return the number of output bytes copied to out.
		/// @exception DataLengthException if there isn't enough space in out.
		/// @exception InvalidOperationException if the cipher isn't initialised.
		// Token: 0x06001BD8 RID: 7128 RVA: 0x000A66C4 File Offset: 0x000A56C4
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

		/// process an array of bytes, producing output if necessary.
		///
		/// @param in the input byte array.
		/// @param inOff the offset at which the input data starts.
		/// @param length the number of bytes to be copied out of the input array.
		/// @param out the space for any output that might be produced.
		/// @param outOff the offset from which the output will be copied.
		/// @return the number of output bytes copied to out.
		/// @exception DataLengthException if there isn't enough space in out.
		/// @exception InvalidOperationException if the cipher isn't initialised.
		// Token: 0x06001BD9 RID: 7129 RVA: 0x000A673C File Offset: 0x000A573C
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

		/// Process the last block in the buffer.
		///
		/// @param out the array the block currently being held is copied into.
		/// @param outOff the offset at which the copying starts.
		/// @return the number of output bytes copied to out.
		/// @exception DataLengthException if there is insufficient space in out for
		/// the output.
		/// @exception InvalidOperationException if the underlying cipher is not
		/// initialised.
		/// @exception InvalidCipherTextException if cipher text decrypts wrongly (in
		/// case the exception will never Get thrown).
		// Token: 0x06001BDA RID: 7130 RVA: 0x000A6864 File Offset: 0x000A5864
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
					byte[] buf = this.buf;
					int num5 = num4;
					buf[num5] ^= array[num4 - num];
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
				for (int num6 = num; num6 != this.bufOff; num6++)
				{
					array2[num6 - num] = array[num6 - num] ^ this.buf[num6];
				}
				Array.Copy(this.buf, num, array, 0, num2);
				this.cipher.ProcessBlock(array, 0, output, outOff);
				Array.Copy(array2, 0, output, outOff + num, num2);
			}
			int bufOff = this.bufOff;
			this.Reset();
			return bufOff;
		}

		// Token: 0x04001309 RID: 4873
		private readonly int blockSize;
	}
}
