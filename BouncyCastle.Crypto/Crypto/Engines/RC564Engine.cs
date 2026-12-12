using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000322 RID: 802
	public class RC564Engine : IBlockCipher
	{
		// Token: 0x06001510 RID: 5392 RVA: 0x00070B58 File Offset: 0x0006FB58
		public RC564Engine()
		{
			this._noRounds = 12;
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001511 RID: 5393 RVA: 0x00070B74 File Offset: 0x0006FB74
		public virtual string AlgorithmName
		{
			get
			{
				return "RC5-64";
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001512 RID: 5394 RVA: 0x00070B88 File Offset: 0x0006FB88
		public virtual bool IsPartialBlockOkay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x00070B98 File Offset: 0x0006FB98
		public virtual int GetBlockSize()
		{
			return 2 * RC564Engine.bytesPerWord;
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x00070BAC File Offset: 0x0006FBAC
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (!typeof(RC5Parameters).IsInstanceOfType(parameters))
			{
				throw new ArgumentException("invalid parameter passed to RC564 init - " + Platform.GetTypeName(parameters));
			}
			RC5Parameters rc5Parameters = (RC5Parameters)parameters;
			this.forEncryption = forEncryption;
			this._noRounds = rc5Parameters.Rounds;
			this.SetKey(rc5Parameters.GetKey());
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x00070C08 File Offset: 0x0006FC08
		public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			if (!this.forEncryption)
			{
				return this.DecryptBlock(input, inOff, output, outOff);
			}
			return this.EncryptBlock(input, inOff, output, outOff);
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x00070C34 File Offset: 0x0006FC34
		public virtual void Reset()
		{
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x00070C44 File Offset: 0x0006FC44
		private void SetKey(byte[] key)
		{
			long[] array = new long[(key.Length + (RC564Engine.bytesPerWord - 1)) / RC564Engine.bytesPerWord];
			for (int num = 0; num != key.Length; num++)
			{
				long[] array2;
				IntPtr intPtr;
				(array2 = array)[(int)(intPtr = (IntPtr)(num / RC564Engine.bytesPerWord))] = array2[(int)intPtr] + ((long)(key[num] & byte.MaxValue) << 8 * (num % RC564Engine.bytesPerWord));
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

		// Token: 0x06001518 RID: 5400 RVA: 0x00070D90 File Offset: 0x0006FD90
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

		// Token: 0x06001519 RID: 5401 RVA: 0x00070E28 File Offset: 0x0006FE28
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

		// Token: 0x0600151A RID: 5402 RVA: 0x00070EC0 File Offset: 0x0006FEC0
		private long RotateLeft(long x, long y)
		{
			return (x << (int)(y & (long)(RC564Engine.wordSize - 1))) | (long)((ulong)x >> (int)((long)RC564Engine.wordSize - (y & (long)(RC564Engine.wordSize - 1))));
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x00070EF8 File Offset: 0x0006FEF8
		private long RotateRight(long x, long y)
		{
			return (long)(((ulong)x >> (int)(y & (long)(RC564Engine.wordSize - 1))) | (ulong)((ulong)x << (int)((long)RC564Engine.wordSize - (y & (long)(RC564Engine.wordSize - 1)))));
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x00070F30 File Offset: 0x0006FF30
		private long BytesToWord(byte[] src, int srcOff)
		{
			long num = 0L;
			for (int i = RC564Engine.bytesPerWord - 1; i >= 0; i--)
			{
				num = (num << 8) + (long)(src[i + srcOff] & byte.MaxValue);
			}
			return num;
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x00070F64 File Offset: 0x0006FF64
		private void WordToBytes(long word, byte[] dst, int dstOff)
		{
			for (int i = 0; i < RC564Engine.bytesPerWord; i++)
			{
				dst[i + dstOff] = (byte)word;
				word = (long)((ulong)word >> 8);
			}
		}

		// Token: 0x04000D02 RID: 3330
		private static readonly int wordSize = 64;

		// Token: 0x04000D03 RID: 3331
		private static readonly int bytesPerWord = RC564Engine.wordSize / 8;

		// Token: 0x04000D04 RID: 3332
		private int _noRounds;

		// Token: 0x04000D05 RID: 3333
		private long[] _S;

		// Token: 0x04000D06 RID: 3334
		private static readonly long P64 = -5196783011329398165L;

		// Token: 0x04000D07 RID: 3335
		private static readonly long Q64 = -7046029254386353131L;

		// Token: 0x04000D08 RID: 3336
		private bool forEncryption;
	}
}
