using System;
using System.IO;

namespace Ionic.Crc
{
	/// <summary>
	///   Computes a CRC-32. The CRC-32 algorithm is parameterized - you
	///   can set the polynomial and enable or disable bit
	///   reversal. This can be used for GZIP, BZip2, or ZIP.
	/// </summary>
	/// <remarks>
	///   This type is used internally by DotNetZip; it is generally not used
	///   directly by applications wishing to create, read, or manipulate zip
	///   archive files.
	/// </remarks>
	// Token: 0x0200001F RID: 31
	public class CRC32
	{
		/// <summary>
		///   Indicates the total number of bytes applied to the CRC.
		/// </summary>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000116 RID: 278 RVA: 0x0000AE1C File Offset: 0x0000901C
		public long TotalBytesRead
		{
			get
			{
				return this._TotalBytesRead;
			}
		}

		/// <summary>
		/// Indicates the current CRC for all blocks slurped in.
		/// </summary>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000117 RID: 279 RVA: 0x0000AE24 File Offset: 0x00009024
		public int Crc32Result
		{
			get
			{
				return (int)(~(int)this._register);
			}
		}

		/// <summary>
		/// Returns the CRC32 for the specified stream.
		/// </summary>
		/// <param name="input">The stream over which to calculate the CRC32</param>
		/// <returns>the CRC32 calculation</returns>
		// Token: 0x06000118 RID: 280 RVA: 0x0000AE2D File Offset: 0x0000902D
		public int GetCrc32(Stream input)
		{
			return this.GetCrc32AndCopy(input, null);
		}

		/// <summary>
		/// Returns the CRC32 for the specified stream, and writes the input into the
		/// output stream.
		/// </summary>
		/// <param name="input">The stream over which to calculate the CRC32</param>
		/// <param name="output">The stream into which to deflate the input</param>
		/// <returns>the CRC32 calculation</returns>
		// Token: 0x06000119 RID: 281 RVA: 0x0000AE38 File Offset: 0x00009038
		public int GetCrc32AndCopy(Stream input, Stream output)
		{
			if (input == null)
			{
				throw new Exception("The input stream must not be null.");
			}
			byte[] array = new byte[8192];
			int num = 8192;
			this._TotalBytesRead = 0L;
			int i = input.Read(array, 0, num);
			if (output != null)
			{
				output.Write(array, 0, i);
			}
			this._TotalBytesRead += (long)i;
			while (i > 0)
			{
				this.SlurpBlock(array, 0, i);
				i = input.Read(array, 0, num);
				if (output != null)
				{
					output.Write(array, 0, i);
				}
				this._TotalBytesRead += (long)i;
			}
			return (int)(~(int)this._register);
		}

		/// <summary>
		///   Get the CRC32 for the given (word,byte) combo.  This is a
		///   computation defined by PKzip for PKZIP 2.0 (weak) encryption.
		/// </summary>
		/// <param name="W">The word to start with.</param>
		/// <param name="B">The byte to combine it with.</param>
		/// <returns>The CRC-ized result.</returns>
		// Token: 0x0600011A RID: 282 RVA: 0x0000AECC File Offset: 0x000090CC
		public int ComputeCrc32(int W, byte B)
		{
			return this._InternalComputeCrc32((uint)W, B);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000AED6 File Offset: 0x000090D6
		internal int _InternalComputeCrc32(uint W, byte B)
		{
			return (int)(this.crc32Table[(int)((W ^ (uint)B) & 255U)] ^ (W >> 8));
		}

		/// <summary>
		/// Update the value for the running CRC32 using the given block of bytes.
		/// This is useful when using the CRC32() class in a Stream.
		/// </summary>
		/// <param name="block">block of bytes to slurp</param>
		/// <param name="offset">starting point in the block</param>
		/// <param name="count">how many bytes within the block to slurp</param>
		// Token: 0x0600011C RID: 284 RVA: 0x0000AEEC File Offset: 0x000090EC
		public void SlurpBlock(byte[] block, int offset, int count)
		{
			if (block == null)
			{
				throw new Exception("The data buffer must not be null.");
			}
			for (int i = 0; i < count; i++)
			{
				int num = offset + i;
				byte b = block[num];
				if (this.reverseBits)
				{
					uint num2 = (this._register >> 24) ^ (uint)b;
					this._register = (this._register << 8) ^ this.crc32Table[(int)num2];
				}
				else
				{
					uint num3 = (this._register & 255U) ^ (uint)b;
					this._register = (this._register >> 8) ^ this.crc32Table[(int)num3];
				}
			}
			this._TotalBytesRead += (long)count;
		}

		/// <summary>
		///   Process one byte in the CRC.
		/// </summary>
		/// <param name="b">the byte to include into the CRC .  </param>
		// Token: 0x0600011D RID: 285 RVA: 0x0000AF80 File Offset: 0x00009180
		public void UpdateCRC(byte b)
		{
			if (this.reverseBits)
			{
				uint num = (this._register >> 24) ^ (uint)b;
				this._register = (this._register << 8) ^ this.crc32Table[(int)num];
				return;
			}
			uint num2 = (this._register & 255U) ^ (uint)b;
			this._register = (this._register >> 8) ^ this.crc32Table[(int)num2];
		}

		/// <summary>
		///   Process a run of N identical bytes into the CRC.
		/// </summary>
		/// <remarks>
		///   <para>
		///     This method serves as an optimization for updating the CRC when a
		///     run of identical bytes is found. Rather than passing in a buffer of
		///     length n, containing all identical bytes b, this method accepts the
		///     byte value and the length of the (virtual) buffer - the length of
		///     the run.
		///   </para>
		/// </remarks>
		/// <param name="b">the byte to include into the CRC.  </param>
		/// <param name="n">the number of times that byte should be repeated. </param>
		// Token: 0x0600011E RID: 286 RVA: 0x0000AFE0 File Offset: 0x000091E0
		public void UpdateCRC(byte b, int n)
		{
			while (n-- > 0)
			{
				if (this.reverseBits)
				{
					uint num = (this._register >> 24) ^ (uint)b;
					this._register = (this._register << 8) ^ this.crc32Table[(int)((num >= 0U) ? num : (num + 256U))];
				}
				else
				{
					uint num2 = (this._register & 255U) ^ (uint)b;
					this._register = (this._register >> 8) ^ this.crc32Table[(int)((num2 >= 0U) ? num2 : (num2 + 256U))];
				}
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000B068 File Offset: 0x00009268
		private static uint ReverseBits(uint data)
		{
			uint num = ((data & 1431655765U) << 1) | ((data >> 1) & 1431655765U);
			num = ((num & 858993459U) << 2) | ((num >> 2) & 858993459U);
			num = ((num & 252645135U) << 4) | ((num >> 4) & 252645135U);
			return (num << 24) | ((num & 65280U) << 8) | ((num >> 8) & 65280U) | (num >> 24);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000B0D4 File Offset: 0x000092D4
		private static byte ReverseBits(byte data)
		{
			int num = (int)data * 131586;
			uint num2 = 17055760U;
			uint num3 = (uint)(num & (int)num2);
			uint num4 = (uint)((num << 2) & (int)((int)num2 << 1));
			return (byte)(16781313U * (num3 + num4) >> 24);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000B108 File Offset: 0x00009308
		private void GenerateLookupTable()
		{
			this.crc32Table = new uint[256];
			byte b = 0;
			do
			{
				uint num = (uint)b;
				for (byte b2 = 8; b2 > 0; b2 -= 1)
				{
					if ((num & 1U) == 1U)
					{
						num = (num >> 1) ^ this.dwPolynomial;
					}
					else
					{
						num >>= 1;
					}
				}
				if (this.reverseBits)
				{
					this.crc32Table[(int)CRC32.ReverseBits(b)] = CRC32.ReverseBits(num);
				}
				else
				{
					this.crc32Table[(int)b] = num;
				}
				b += 1;
			}
			while (b != 0);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000B17C File Offset: 0x0000937C
		private uint gf2_matrix_times(uint[] matrix, uint vec)
		{
			uint num = 0U;
			int num2 = 0;
			while (vec != 0U)
			{
				if ((vec & 1U) == 1U)
				{
					num ^= matrix[num2];
				}
				vec >>= 1;
				num2++;
			}
			return num;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000B1A8 File Offset: 0x000093A8
		private void gf2_matrix_square(uint[] square, uint[] mat)
		{
			for (int i = 0; i < 32; i++)
			{
				square[i] = this.gf2_matrix_times(mat, mat[i]);
			}
		}

		/// <summary>
		///   Combines the given CRC32 value with the current running total.
		/// </summary>
		/// <remarks>
		///   This is useful when using a divide-and-conquer approach to
		///   calculating a CRC.  Multiple threads can each calculate a
		///   CRC32 on a segment of the data, and then combine the
		///   individual CRC32 values at the end.
		/// </remarks>
		/// <param name="crc">the crc value to be combined with this one</param>
		/// <param name="length">the length of data the CRC value was calculated on</param>
		// Token: 0x06000124 RID: 292 RVA: 0x0000B1D0 File Offset: 0x000093D0
		public void Combine(int crc, int length)
		{
			uint[] array = new uint[32];
			uint[] array2 = new uint[32];
			if (length == 0)
			{
				return;
			}
			uint num = ~this._register;
			array2[0] = this.dwPolynomial;
			uint num2 = 1U;
			for (int i = 1; i < 32; i++)
			{
				array2[i] = num2;
				num2 <<= 1;
			}
			this.gf2_matrix_square(array, array2);
			this.gf2_matrix_square(array2, array);
			uint num3 = (uint)length;
			do
			{
				this.gf2_matrix_square(array, array2);
				if ((num3 & 1U) == 1U)
				{
					num = this.gf2_matrix_times(array, num);
				}
				num3 >>= 1;
				if (num3 == 0U)
				{
					break;
				}
				this.gf2_matrix_square(array2, array);
				if ((num3 & 1U) == 1U)
				{
					num = this.gf2_matrix_times(array2, num);
				}
				num3 >>= 1;
			}
			while (num3 != 0U);
			num ^= (uint)crc;
			this._register = ~num;
		}

		/// <summary>
		///   Create an instance of the CRC32 class using the default settings: no
		///   bit reversal, and a polynomial of 0xEDB88320.
		/// </summary>
		// Token: 0x06000125 RID: 293 RVA: 0x0000B287 File Offset: 0x00009487
		public CRC32()
			: this(false)
		{
		}

		/// <summary>
		///   Create an instance of the CRC32 class, specifying whether to reverse
		///   data bits or not.
		/// </summary>
		/// <param name="reverseBits">
		///   specify true if the instance should reverse data bits.
		/// </param>
		/// <remarks>
		///   <para>
		///     In the CRC-32 used by BZip2, the bits are reversed. Therefore if you
		///     want a CRC32 with compatibility with BZip2, you should pass true
		///     here. In the CRC-32 used by GZIP and PKZIP, the bits are not
		///     reversed; Therefore if you want a CRC32 with compatibility with
		///     those, you should pass false.
		///   </para>
		/// </remarks>
		// Token: 0x06000126 RID: 294 RVA: 0x0000B290 File Offset: 0x00009490
		public CRC32(bool reverseBits)
			: this(-306674912, reverseBits)
		{
		}

		/// <summary>
		///   Create an instance of the CRC32 class, specifying the polynomial and
		///   whether to reverse data bits or not.
		/// </summary>
		/// <param name="polynomial">
		///   The polynomial to use for the CRC, expressed in the reversed (LSB)
		///   format: the highest ordered bit in the polynomial value is the
		///   coefficient of the 0th power; the second-highest order bit is the
		///   coefficient of the 1 power, and so on. Expressed this way, the
		///   polynomial for the CRC-32C used in IEEE 802.3, is 0xEDB88320.
		/// </param>
		/// <param name="reverseBits">
		///   specify true if the instance should reverse data bits.
		/// </param>
		///
		/// <remarks>
		///   <para>
		///     In the CRC-32 used by BZip2, the bits are reversed. Therefore if you
		///     want a CRC32 with compatibility with BZip2, you should pass true
		///     here for the <c>reverseBits</c> parameter. In the CRC-32 used by
		///     GZIP and PKZIP, the bits are not reversed; Therefore if you want a
		///     CRC32 with compatibility with those, you should pass false for the
		///     <c>reverseBits</c> parameter.
		///   </para>
		/// </remarks>
		// Token: 0x06000127 RID: 295 RVA: 0x0000B29E File Offset: 0x0000949E
		public CRC32(int polynomial, bool reverseBits)
		{
			this.reverseBits = reverseBits;
			this.dwPolynomial = (uint)polynomial;
			this.GenerateLookupTable();
		}

		/// <summary>
		///   Reset the CRC-32 class - clear the CRC "remainder register."
		/// </summary>
		/// <remarks>
		///   <para>
		///     Use this when employing a single instance of this class to compute
		///     multiple, distinct CRCs on multiple, distinct data blocks.
		///   </para>
		/// </remarks>
		// Token: 0x06000128 RID: 296 RVA: 0x0000B2C1 File Offset: 0x000094C1
		public void Reset()
		{
			this._register = uint.MaxValue;
		}

		// Token: 0x04000158 RID: 344
		private uint dwPolynomial;

		// Token: 0x04000159 RID: 345
		private long _TotalBytesRead;

		// Token: 0x0400015A RID: 346
		private bool reverseBits;

		// Token: 0x0400015B RID: 347
		private uint[] crc32Table;

		// Token: 0x0400015C RID: 348
		private const int BUFFER_SIZE = 8192;

		// Token: 0x0400015D RID: 349
		private uint _register = uint.MaxValue;
	}
}
