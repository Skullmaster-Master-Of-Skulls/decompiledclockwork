using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Engines
{
	/// The specification for RC5 came from the <code>RC5 Encryption Algorithm</code>
	/// publication in RSA CryptoBytes, Spring of 1995.
	/// <em>http://www.rsasecurity.com/rsalabs/cryptobytes</em>.
	/// <p>
	/// This implementation is set to work with a 64 bit word size.</p>
	// Token: 0x02000350 RID: 848
	public class RC564Engine : IBlockCipher
	{
		/// Create an instance of the RC5 encryption algorithm
		/// and set some defaults
		// Token: 0x06001E89 RID: 7817 RVA: 0x000B68CB File Offset: 0x000B58CB
		public RC564Engine()
		{
			this._noRounds = 12;
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001E8A RID: 7818 RVA: 0x000B68DB File Offset: 0x000B58DB
		public string AlgorithmName
		{
			get
			{
				return "RC5-64";
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06001E8B RID: 7819 RVA: 0x000B68E2 File Offset: 0x000B58E2
		public bool IsPartialBlockOkay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x000B68E5 File Offset: 0x000B58E5
		public int GetBlockSize()
		{
			return 2 * RC564Engine.bytesPerWord;
		}

		/// initialise a RC5-64 cipher.
		///
		/// @param forEncryption whether or not we are for encryption.
		/// @param parameters the parameters required to set up the cipher.
		/// @exception ArgumentException if the parameters argument is
		/// inappropriate.
		// Token: 0x06001E8D RID: 7821 RVA: 0x000B68F0 File Offset: 0x000B58F0
		public void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (!typeof(RC5Parameters).IsInstanceOfType(parameters))
			{
				throw new ArgumentException("invalid parameter passed to RC564 init - " + parameters.GetType().ToString());
			}
			RC5Parameters rc5Parameters = (RC5Parameters)parameters;
			this.forEncryption = forEncryption;
			this._noRounds = rc5Parameters.Rounds;
			this.SetKey(rc5Parameters.GetKey());
		}

		// Token: 0x06001E8E RID: 7822 RVA: 0x000B6950 File Offset: 0x000B5950
		public int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			if (!this.forEncryption)
			{
				return this.DecryptBlock(input, inOff, output, outOff);
			}
			return this.EncryptBlock(input, inOff, output, outOff);
		}

		// Token: 0x06001E8F RID: 7823 RVA: 0x000B6971 File Offset: 0x000B5971
		public void Reset()
		{
		}

		/// Re-key the cipher.
		///
		/// @param  key  the key to be used
		// Token: 0x06001E90 RID: 7824 RVA: 0x000B6974 File Offset: 0x000B5974
		private void SetKey(byte[] key)
		{
			long[] array = new long[(key.Length + (RC564Engine.bytesPerWord - 1)) / RC564Engine.bytesPerWord];
			for (int num = 0; num != key.Length; num++)
			{
				array[num / RC564Engine.bytesPerWord] += (long)(key[num] & byte.MaxValue) << 8 * (num % RC564Engine.bytesPerWord);
			}
			this._S = new long[2 * (this._noRounds + 1)];
			this._S[0] = RC564Engine.P64;
			for (int i = 1; i < this._S.Length; i++)
			{
				this._S[i] = this._S[i - 1] + RC564Engine.Q64;
			}
			int num2;
			if (array.Length > this._S.Length)
			{
				num2 = 3 * array.Length;
			}
			else
			{
				num2 = 3 * this._S.Length;
			}
			long num3 = 0L;
			long num4 = 0L;
			int num5 = 0;
			int num6 = 0;
			for (int j = 0; j < num2; j++)
			{
				num3 = (this._S[num5] = this.RotateLeft(this._S[num5] + num3 + num4, 3L));
				num4 = (array[num6] = this.RotateLeft(array[num6] + num3 + num4, num3 + num4));
				num5 = (num5 + 1) % this._S.Length;
				num6 = (num6 + 1) % array.Length;
			}
		}

		/// Encrypt the given block starting at the given offset and place
		/// the result in the provided buffer starting at the given offset.
		///
		/// @param  in      in byte buffer containing data to encrypt
		/// @param  inOff   offset into src buffer
		/// @param  out     out buffer where encrypted data is written
		/// @param  outOff  offset into out buffer
		// Token: 0x06001E91 RID: 7825 RVA: 0x000B6AC4 File Offset: 0x000B5AC4
		private int EncryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff)
		{
			long num = this.BytesToWord(input, inOff) + this._S[0];
			long num2 = this.BytesToWord(input, inOff + RC564Engine.bytesPerWord) + this._S[1];
			for (int i = 1; i <= this._noRounds; i++)
			{
				num = this.RotateLeft(num ^ num2, num2) + this._S[2 * i];
				num2 = this.RotateLeft(num2 ^ num, num) + this._S[2 * i + 1];
			}
			this.WordToBytes(num, outBytes, outOff);
			this.WordToBytes(num2, outBytes, outOff + RC564Engine.bytesPerWord);
			return 2 * RC564Engine.bytesPerWord;
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x000B6B5C File Offset: 0x000B5B5C
		private int DecryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff)
		{
			long num = this.BytesToWord(input, inOff);
			long num2 = this.BytesToWord(input, inOff + RC564Engine.bytesPerWord);
			for (int i = this._noRounds; i >= 1; i--)
			{
				num2 = this.RotateRight(num2 - this._S[2 * i + 1], num) ^ num;
				num = this.RotateRight(num - this._S[2 * i], num2) ^ num2;
			}
			this.WordToBytes(num - this._S[0], outBytes, outOff);
			this.WordToBytes(num2 - this._S[1], outBytes, outOff + RC564Engine.bytesPerWord);
			return 2 * RC564Engine.bytesPerWord;
		}

		/// Perform a left "spin" of the word. The rotation of the given
		/// word <em>x</em> is rotated left by <em>y</em> bits.
		/// Only the <em>lg(wordSize)</em> low-order bits of <em>y</em>
		/// are used to determine the rotation amount. Here it is
		/// assumed that the wordsize used is a power of 2.
		///
		/// @param  x  word to rotate
		/// @param  y    number of bits to rotate % wordSize
		// Token: 0x06001E93 RID: 7827 RVA: 0x000B6BF3 File Offset: 0x000B5BF3
		private long RotateLeft(long x, long y)
		{
			return (x << (int)(y & (long)(RC564Engine.wordSize - 1))) | (long)((ulong)x >> (int)((long)RC564Engine.wordSize - (y & (long)(RC564Engine.wordSize - 1))));
		}

		/// Perform a right "spin" of the word. The rotation of the given
		/// word <em>x</em> is rotated left by <em>y</em> bits.
		/// Only the <em>lg(wordSize)</em> low-order bits of <em>y</em>
		/// are used to determine the rotation amount. Here it is
		/// assumed that the wordsize used is a power of 2.
		///
		/// @param x word to rotate
		/// @param y number of bits to rotate % wordSize
		// Token: 0x06001E94 RID: 7828 RVA: 0x000B6C1D File Offset: 0x000B5C1D
		private long RotateRight(long x, long y)
		{
			return (long)(((ulong)x >> (int)(y & (long)(RC564Engine.wordSize - 1))) | (ulong)((ulong)x << (int)((long)RC564Engine.wordSize - (y & (long)(RC564Engine.wordSize - 1)))));
		}

		// Token: 0x06001E95 RID: 7829 RVA: 0x000B6C48 File Offset: 0x000B5C48
		private long BytesToWord(byte[] src, int srcOff)
		{
			long num = 0L;
			for (int i = RC564Engine.bytesPerWord - 1; i >= 0; i--)
			{
				num = (num << 8) + (long)(src[i + srcOff] & byte.MaxValue);
			}
			return num;
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x000B6C7C File Offset: 0x000B5C7C
		private void WordToBytes(long word, byte[] dst, int dstOff)
		{
			for (int i = 0; i < RC564Engine.bytesPerWord; i++)
			{
				dst[i + dstOff] = (byte)word;
				word = (long)((ulong)word >> 8);
			}
		}

		// Token: 0x04001522 RID: 5410
		private static readonly int wordSize = 64;

		// Token: 0x04001523 RID: 5411
		private static readonly int bytesPerWord = RC564Engine.wordSize / 8;

		// Token: 0x04001524 RID: 5412
		private int _noRounds;

		// Token: 0x04001525 RID: 5413
		private long[] _S;

		// Token: 0x04001526 RID: 5414
		private static readonly long P64 = -5196783011329398165L;

		// Token: 0x04001527 RID: 5415
		private static readonly long Q64 = -7046029254386353131L;

		// Token: 0x04001528 RID: 5416
		private bool forEncryption;
	}
}
