using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Paddings
{
	/// A wrapper class that allows block ciphers to be used to process data in
	/// a piecemeal fashion with padding. The PaddedBufferedBlockCipher
	/// outputs a block only when the buffer is full and more data is being added,
	/// or on a doFinal (unless the current block in the buffer is a pad block).
	/// The default padding mechanism used is the one outlined in Pkcs5/Pkcs7.
	// Token: 0x020002F5 RID: 757
	public class PaddedBufferedBlockCipher : BufferedBlockCipher
	{
		/// Create a buffered block cipher with the desired padding.
		///
		/// @param cipher the underlying block cipher this buffering object wraps.
		/// @param padding the padding type.
		// Token: 0x06001BCD RID: 7117 RVA: 0x000A62C5 File Offset: 0x000A52C5
		public PaddedBufferedBlockCipher(IBlockCipher cipher, IBlockCipherPadding padding)
		{
			this.cipher = cipher;
			this.padding = padding;
			this.buf = new byte[cipher.GetBlockSize()];
			this.bufOff = 0;
		}

		/// Create a buffered block cipher Pkcs7 padding
		///
		/// @param cipher the underlying block cipher this buffering object wraps.
		// Token: 0x06001BCE RID: 7118 RVA: 0x000A62F3 File Offset: 0x000A52F3
		public PaddedBufferedBlockCipher(IBlockCipher cipher)
			: this(cipher, new Pkcs7Padding())
		{
		}

		/// initialise the cipher.
		///
		/// @param forEncryption if true the cipher is initialised for
		///  encryption, if false for decryption.
		/// @param param the key and other data required by the cipher.
		/// @exception ArgumentException if the parameters argument is
		/// inappropriate.
		// Token: 0x06001BCF RID: 7119 RVA: 0x000A6304 File Offset: 0x000A5304
		public override void Init(bool forEncryption, ICipherParameters parameters)
		{
			this.forEncryption = forEncryption;
			SecureRandom secureRandom = null;
			if (parameters is ParametersWithRandom)
			{
				ParametersWithRandom parametersWithRandom = (ParametersWithRandom)parameters;
				secureRandom = parametersWithRandom.Random;
				parameters = parametersWithRandom.Parameters;
			}
			this.Reset();
			this.padding.Init(secureRandom);
			this.cipher.Init(forEncryption, parameters);
		}

		/// return the minimum size of the output buffer required for an update
		/// plus a doFinal with an input of len bytes.
		///
		/// @param len the length of the input.
		/// @return the space required to accommodate a call to update and doFinal
		/// with len bytes of input.
		// Token: 0x06001BD0 RID: 7120 RVA: 0x000A6358 File Offset: 0x000A5358
		public override int GetOutputSize(int length)
		{
			int num = length + this.bufOff;
			int num2 = num % this.buf.Length;
			if (num2 != 0)
			{
				return num - num2 + this.buf.Length;
			}
			if (this.forEncryption)
			{
				return num + this.buf.Length;
			}
			return num;
		}

		/// return the size of the output buffer required for an update
		/// an input of len bytes.
		///
		/// @param len the length of the input.
		/// @return the space required to accommodate a call to update
		/// with len bytes of input.
		// Token: 0x06001BD1 RID: 7121 RVA: 0x000A63A0 File Offset: 0x000A53A0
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

		/// process a single byte, producing an output block if neccessary.
		///
		/// @param in the input byte.
		/// @param out the space for any output that might be produced.
		/// @param outOff the offset from which the output will be copied.
		/// @return the number of output bytes copied to out.
		/// @exception DataLengthException if there isn't enough space in out.
		/// @exception InvalidOperationException if the cipher isn't initialised.
		// Token: 0x06001BD2 RID: 7122 RVA: 0x000A63D4 File Offset: 0x000A53D4
		public override int ProcessByte(byte input, byte[] output, int outOff)
		{
			int num = 0;
			if (this.bufOff == this.buf.Length)
			{
				num = this.cipher.ProcessBlock(this.buf, 0, output, outOff);
				this.bufOff = 0;
			}
			this.buf[this.bufOff++] = input;
			return num;
		}

		/// process an array of bytes, producing output if necessary.
		///
		/// @param in the input byte array.
		/// @param inOff the offset at which the input data starts.
		/// @param len the number of bytes to be copied out of the input array.
		/// @param out the space for any output that might be produced.
		/// @param outOff the offset from which the output will be copied.
		/// @return the number of output bytes copied to out.
		/// @exception DataLengthException if there isn't enough space in out.
		/// @exception InvalidOperationException if the cipher isn't initialised.
		// Token: 0x06001BD3 RID: 7123 RVA: 0x000A642C File Offset: 0x000A542C
		public override int ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff)
		{
			if (length < 0)
			{
				throw new ArgumentException("Can't have a negative input length!");
			}
			int blockSize = this.GetBlockSize();
			int updateOutputSize = this.GetUpdateOutputSize(length);
			if (updateOutputSize > 0 && outOff + updateOutputSize > output.Length)
			{
				throw new DataLengthException("output buffer too short");
			}
			int num = 0;
			int num2 = this.buf.Length - this.bufOff;
			if (length > num2)
			{
				Array.Copy(input, inOff, this.buf, this.bufOff, num2);
				num += this.cipher.ProcessBlock(this.buf, 0, output, outOff);
				this.bufOff = 0;
				length -= num2;
				inOff += num2;
				while (length > this.buf.Length)
				{
					num += this.cipher.ProcessBlock(input, inOff, output, outOff + num);
					length -= blockSize;
					inOff += blockSize;
				}
			}
			Array.Copy(input, inOff, this.buf, this.bufOff, length);
			this.bufOff += length;
			return num;
		}

		/// Process the last block in the buffer. If the buffer is currently
		/// full and padding needs to be added a call to doFinal will produce
		/// 2 * GetBlockSize() bytes.
		///
		/// @param out the array the block currently being held is copied into.
		/// @param outOff the offset at which the copying starts.
		/// @return the number of output bytes copied to out.
		/// @exception DataLengthException if there is insufficient space in out for
		/// the output or we are decrypting and the input is not block size aligned.
		/// @exception InvalidOperationException if the underlying cipher is not
		/// initialised.
		/// @exception InvalidCipherTextException if padding is expected and not found.
		// Token: 0x06001BD4 RID: 7124 RVA: 0x000A6514 File Offset: 0x000A5514
		public override int DoFinal(byte[] output, int outOff)
		{
			int blockSize = this.cipher.GetBlockSize();
			int num = 0;
			if (this.forEncryption)
			{
				if (this.bufOff == blockSize)
				{
					if (outOff + 2 * blockSize > output.Length)
					{
						this.Reset();
						throw new DataLengthException("output buffer too short");
					}
					num = this.cipher.ProcessBlock(this.buf, 0, output, outOff);
					this.bufOff = 0;
				}
				this.padding.AddPadding(this.buf, this.bufOff);
				num += this.cipher.ProcessBlock(this.buf, 0, output, outOff + num);
				this.Reset();
			}
			else
			{
				if (this.bufOff != blockSize)
				{
					this.Reset();
					throw new DataLengthException("last block incomplete in decryption");
				}
				num = this.cipher.ProcessBlock(this.buf, 0, this.buf, 0);
				this.bufOff = 0;
				try
				{
					num -= this.padding.PadCount(this.buf);
					Array.Copy(this.buf, 0, output, outOff, num);
				}
				finally
				{
					this.Reset();
				}
			}
			return num;
		}

		// Token: 0x04001308 RID: 4872
		private readonly IBlockCipherPadding padding;
	}
}
