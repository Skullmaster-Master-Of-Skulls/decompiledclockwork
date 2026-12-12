using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto
{
	/// A wrapper class that allows block ciphers to be used to process data in
	/// a piecemeal fashion. The BufferedBlockCipher outputs a block only when the
	/// buffer is full and more data is being added, or on a doFinal.
	/// <p>
	/// Note: in the case where the underlying cipher is either a CFB cipher or an
	/// OFB one the last block may not be a multiple of the block size.
	/// </p>
	// Token: 0x02000094 RID: 148
	public class BufferedBlockCipher : BufferedCipherBase
	{
		/// constructor for subclasses
		// Token: 0x060004BE RID: 1214 RVA: 0x0001A244 File Offset: 0x00019244
		protected BufferedBlockCipher()
		{
		}

		/// Create a buffered block cipher without padding.
		///
		/// @param cipher the underlying block cipher this buffering object wraps.
		/// false otherwise.
		// Token: 0x060004BF RID: 1215 RVA: 0x0001A24C File Offset: 0x0001924C
		public BufferedBlockCipher(IBlockCipher cipher)
		{
			if (cipher == null)
			{
				throw new ArgumentNullException("cipher");
			}
			this.cipher = cipher;
			this.buf = new byte[cipher.GetBlockSize()];
			this.bufOff = 0;
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x0001A281 File Offset: 0x00019281
		public override string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName;
			}
		}

		/// initialise the cipher.
		///
		/// @param forEncryption if true the cipher is initialised for
		///  encryption, if false for decryption.
		/// @param param the key and other data required by the cipher.
		/// @exception ArgumentException if the parameters argument is
		/// inappropriate.
		// Token: 0x060004C1 RID: 1217 RVA: 0x0001A28E File Offset: 0x0001928E
		public override void Init(bool forEncryption, ICipherParameters parameters)
		{
			this.forEncryption = forEncryption;
			if (parameters is ParametersWithRandom)
			{
				parameters = ((ParametersWithRandom)parameters).Parameters;
			}
			this.Reset();
			this.cipher.Init(forEncryption, parameters);
		}

		/// return the blocksize for the underlying cipher.
		///
		/// @return the blocksize for the underlying cipher.
		// Token: 0x060004C2 RID: 1218 RVA: 0x0001A2BF File Offset: 0x000192BF
		public override int GetBlockSize()
		{
			return this.cipher.GetBlockSize();
		}

		/// return the size of the output buffer required for an update
		/// an input of len bytes.
		///
		/// @param len the length of the input.
		/// @return the space required to accommodate a call to update
		/// with len bytes of input.
		// Token: 0x060004C3 RID: 1219 RVA: 0x0001A2CC File Offset: 0x000192CC
		public override int GetUpdateOutputSize(int length)
		{
			int num = length + this.bufOff;
			int num2 = num % this.buf.Length;
			return num - num2;
		}

		/// return the size of the output buffer required for an update plus a
		/// doFinal with an input of len bytes.
		///
		/// @param len the length of the input.
		/// @return the space required to accommodate a call to update and doFinal
		/// with len bytes of input.
		// Token: 0x060004C4 RID: 1220 RVA: 0x0001A2F0 File Offset: 0x000192F0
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
		// Token: 0x060004C5 RID: 1221 RVA: 0x0001A2FC File Offset: 0x000192FC
		public override int ProcessByte(byte input, byte[] output, int outOff)
		{
			this.buf[this.bufOff++] = input;
			if (this.bufOff != this.buf.Length)
			{
				return 0;
			}
			if (outOff + this.buf.Length > output.Length)
			{
				throw new DataLengthException("output buffer too short");
			}
			this.bufOff = 0;
			return this.cipher.ProcessBlock(this.buf, 0, output, outOff);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0001A36C File Offset: 0x0001936C
		public override byte[] ProcessByte(byte input)
		{
			int updateOutputSize = this.GetUpdateOutputSize(1);
			byte[] array = ((updateOutputSize > 0) ? new byte[updateOutputSize] : null);
			int num = this.ProcessByte(input, array, 0);
			if (updateOutputSize > 0 && num < updateOutputSize)
			{
				byte[] array2 = new byte[num];
				Array.Copy(array, 0, array2, 0, num);
				array = array2;
			}
			return array;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0001A3B8 File Offset: 0x000193B8
		public override byte[] ProcessBytes(byte[] input, int inOff, int length)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (length < 1)
			{
				return null;
			}
			int updateOutputSize = this.GetUpdateOutputSize(length);
			byte[] array = ((updateOutputSize > 0) ? new byte[updateOutputSize] : null);
			int num = this.ProcessBytes(input, inOff, length, array, 0);
			if (updateOutputSize > 0 && num < updateOutputSize)
			{
				byte[] array2 = new byte[num];
				Array.Copy(array, 0, array2, 0, num);
				array = array2;
			}
			return array;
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
		// Token: 0x060004C8 RID: 1224 RVA: 0x0001A418 File Offset: 0x00019418
		public override int ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff)
		{
			if (length < 1)
			{
				if (length < 0)
				{
					throw new ArgumentException("Can't have a negative input length!");
				}
				return 0;
			}
			else
			{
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
				if (this.bufOff == this.buf.Length)
				{
					num += this.cipher.ProcessBlock(this.buf, 0, output, outOff + num);
					this.bufOff = 0;
				}
				return num;
			}
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001A538 File Offset: 0x00019538
		public override byte[] DoFinal()
		{
			byte[] array = BufferedCipherBase.EmptyBuffer;
			int outputSize = this.GetOutputSize(0);
			if (outputSize > 0)
			{
				array = new byte[outputSize];
				int num = this.DoFinal(array, 0);
				if (num < array.Length)
				{
					byte[] array2 = new byte[num];
					Array.Copy(array, 0, array2, 0, num);
					array = array2;
				}
			}
			else
			{
				this.Reset();
			}
			return array;
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0001A58C File Offset: 0x0001958C
		public override byte[] DoFinal(byte[] input, int inOff, int inLen)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			int outputSize = this.GetOutputSize(inLen);
			byte[] array = BufferedCipherBase.EmptyBuffer;
			if (outputSize > 0)
			{
				array = new byte[outputSize];
				int num = ((inLen > 0) ? this.ProcessBytes(input, inOff, inLen, array, 0) : 0);
				num += this.DoFinal(array, num);
				if (num < array.Length)
				{
					byte[] array2 = new byte[num];
					Array.Copy(array, 0, array2, 0, num);
					array = array2;
				}
			}
			else
			{
				this.Reset();
			}
			return array;
		}

		/// Process the last block in the buffer.
		///
		/// @param out the array the block currently being held is copied into.
		/// @param outOff the offset at which the copying starts.
		/// @return the number of output bytes copied to out.
		/// @exception DataLengthException if there is insufficient space in out for
		/// the output, or the input is not block size aligned and should be.
		/// @exception InvalidOperationException if the underlying cipher is not
		/// initialised.
		/// @exception InvalidCipherTextException if padding is expected and not found.
		/// @exception DataLengthException if the input is not block size
		/// aligned.
		// Token: 0x060004CB RID: 1227 RVA: 0x0001A600 File Offset: 0x00019600
		public override int DoFinal(byte[] output, int outOff)
		{
			if (this.bufOff != 0)
			{
				if (!this.cipher.IsPartialBlockOkay)
				{
					throw new DataLengthException("data not block size aligned");
				}
				if (outOff + this.bufOff > output.Length)
				{
					throw new DataLengthException("output buffer too short for DoFinal()");
				}
				this.cipher.ProcessBlock(this.buf, 0, this.buf, 0);
				Array.Copy(this.buf, 0, output, outOff, this.bufOff);
			}
			int num = this.bufOff;
			this.Reset();
			return num;
		}

		/// Reset the buffer and cipher. After resetting the object is in the same
		/// state as it was after the last init (if there was one).
		// Token: 0x060004CC RID: 1228 RVA: 0x0001A681 File Offset: 0x00019681
		public override void Reset()
		{
			Array.Clear(this.buf, 0, this.buf.Length);
			this.bufOff = 0;
			this.cipher.Reset();
		}

		// Token: 0x04000267 RID: 615
		internal byte[] buf;

		// Token: 0x04000268 RID: 616
		internal int bufOff;

		// Token: 0x04000269 RID: 617
		internal bool forEncryption;

		// Token: 0x0400026A RID: 618
		internal IBlockCipher cipher;
	}
}
