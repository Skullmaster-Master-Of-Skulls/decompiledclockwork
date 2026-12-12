using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000323 RID: 803
	public class RC6Engine : IBlockCipher
	{
		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06001520 RID: 5408 RVA: 0x00070FE0 File Offset: 0x0006FFE0
		public virtual string AlgorithmName
		{
			get
			{
				return "RC6";
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x00070FF4 File Offset: 0x0006FFF4
		public virtual bool IsPartialBlockOkay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001522 RID: 5410 RVA: 0x00071004 File Offset: 0x00070004
		public virtual int GetBlockSize()
		{
			return 4 * RC6Engine.bytesPerWord;
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x00071018 File Offset: 0x00070018
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (!(parameters is KeyParameter))
			{
				throw new ArgumentException("invalid parameter passed to RC6 init - " + Platform.GetTypeName(parameters));
			}
			this.forEncryption = forEncryption;
			KeyParameter keyParameter = (KeyParameter)parameters;
			this.SetKey(keyParameter.GetKey());
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x00071060 File Offset: 0x00070060
		public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			int blockSize = this.GetBlockSize();
			if (this._S == null)
			{
				throw new InvalidOperationException("RC6 engine not initialised");
			}
			Check.DataLength(input, inOff, blockSize, "input buffer too short");
			Check.OutputLength(output, outOff, blockSize, "output buffer too short");
			if (!this.forEncryption)
			{
				return this.DecryptBlock(input, inOff, output, outOff);
			}
			return this.EncryptBlock(input, inOff, output, outOff);
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x000710C4 File Offset: 0x000700C4
		public virtual void Reset()
		{
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x000710D4 File Offset: 0x000700D4
		private void SetKey(byte[] key)
		{
			if ((key.Length + (RC6Engine.bytesPerWord - 1)) / RC6Engine.bytesPerWord == 0)
			{
			}
			int[] array = new int[(key.Length + RC6Engine.bytesPerWord - 1) / RC6Engine.bytesPerWord];
			for (int i = key.Length - 1; i >= 0; i--)
			{
				array[i / RC6Engine.bytesPerWord] = (array[i / RC6Engine.bytesPerWord] << 8) + (int)(key[i] & byte.MaxValue);
			}
			this._S = new int[2 + 2 * RC6Engine._noRounds + 2];
			this._S[0] = RC6Engine.P32;
			for (int j = 1; j < this._S.Length; j++)
			{
				this._S[j] = this._S[j - 1] + RC6Engine.Q32;
			}
			int num;
			if (array.Length > this._S.Length)
			{
				num = 3 * array.Length;
			}
			else
			{
				num = 3 * this._S.Length;
			}
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			for (int k = 0; k < num; k++)
			{
				num2 = (this._S[num4] = this.RotateLeft(this._S[num4] + num2 + num3, 3));
				num3 = (array[num5] = this.RotateLeft(array[num5] + num2 + num3, num2 + num3));
				num4 = (num4 + 1) % this._S.Length;
				num5 = (num5 + 1) % array.Length;
			}
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x0007122C File Offset: 0x0007022C
		private int EncryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff)
		{
			int num = this.BytesToWord(input, inOff);
			int num2 = this.BytesToWord(input, inOff + RC6Engine.bytesPerWord);
			int num3 = this.BytesToWord(input, inOff + RC6Engine.bytesPerWord * 2);
			int num4 = this.BytesToWord(input, inOff + RC6Engine.bytesPerWord * 3);
			num2 += this._S[0];
			num4 += this._S[1];
			for (int i = 1; i <= RC6Engine._noRounds; i++)
			{
				int num5 = num2 * (2 * num2 + 1);
				num5 = this.RotateLeft(num5, 5);
				int num6 = num4 * (2 * num4 + 1);
				num6 = this.RotateLeft(num6, 5);
				num ^= num5;
				num = this.RotateLeft(num, num6);
				num += this._S[2 * i];
				num3 ^= num6;
				num3 = this.RotateLeft(num3, num5);
				num3 += this._S[2 * i + 1];
				int num7 = num;
				num = num2;
				num2 = num3;
				num3 = num4;
				num4 = num7;
			}
			num += this._S[2 * RC6Engine._noRounds + 2];
			num3 += this._S[2 * RC6Engine._noRounds + 3];
			this.WordToBytes(num, outBytes, outOff);
			this.WordToBytes(num2, outBytes, outOff + RC6Engine.bytesPerWord);
			this.WordToBytes(num3, outBytes, outOff + RC6Engine.bytesPerWord * 2);
			this.WordToBytes(num4, outBytes, outOff + RC6Engine.bytesPerWord * 3);
			return 4 * RC6Engine.bytesPerWord;
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x00071384 File Offset: 0x00070384
		private int DecryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff)
		{
			int num = this.BytesToWord(input, inOff);
			int num2 = this.BytesToWord(input, inOff + RC6Engine.bytesPerWord);
			int num3 = this.BytesToWord(input, inOff + RC6Engine.bytesPerWord * 2);
			int num4 = this.BytesToWord(input, inOff + RC6Engine.bytesPerWord * 3);
			num3 -= this._S[2 * RC6Engine._noRounds + 3];
			num -= this._S[2 * RC6Engine._noRounds + 2];
			for (int i = RC6Engine._noRounds; i >= 1; i--)
			{
				int num5 = num4;
				num4 = num3;
				num3 = num2;
				num2 = num;
				num = num5;
				int num6 = num2 * (2 * num2 + 1);
				num6 = this.RotateLeft(num6, RC6Engine.LGW);
				int num7 = num4 * (2 * num4 + 1);
				num7 = this.RotateLeft(num7, RC6Engine.LGW);
				num3 -= this._S[2 * i + 1];
				num3 = this.RotateRight(num3, num6);
				num3 ^= num7;
				num -= this._S[2 * i];
				num = this.RotateRight(num, num7);
				num ^= num6;
			}
			num4 -= this._S[1];
			num2 -= this._S[0];
			this.WordToBytes(num, outBytes, outOff);
			this.WordToBytes(num2, outBytes, outOff + RC6Engine.bytesPerWord);
			this.WordToBytes(num3, outBytes, outOff + RC6Engine.bytesPerWord * 2);
			this.WordToBytes(num4, outBytes, outOff + RC6Engine.bytesPerWord * 3);
			return 4 * RC6Engine.bytesPerWord;
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x000714E4 File Offset: 0x000704E4
		private int RotateLeft(int x, int y)
		{
			return (x << (y & (RC6Engine.wordSize - 1))) | (int)((uint)x >> RC6Engine.wordSize - (y & (RC6Engine.wordSize - 1)));
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x00071514 File Offset: 0x00070514
		private int RotateRight(int x, int y)
		{
			return (int)(((uint)x >> (y & (RC6Engine.wordSize - 1))) | (uint)((uint)x << RC6Engine.wordSize - (y & (RC6Engine.wordSize - 1))));
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x00071544 File Offset: 0x00070544
		private int BytesToWord(byte[] src, int srcOff)
		{
			int num = 0;
			for (int i = RC6Engine.bytesPerWord - 1; i >= 0; i--)
			{
				num = (num << 8) + (int)(src[i + srcOff] & byte.MaxValue);
			}
			return num;
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x00071578 File Offset: 0x00070578
		private void WordToBytes(int word, byte[] dst, int dstOff)
		{
			for (int i = 0; i < RC6Engine.bytesPerWord; i++)
			{
				dst[i + dstOff] = (byte)word;
				word = (int)((uint)word >> 8);
			}
		}

		// Token: 0x04000D09 RID: 3337
		private static readonly int wordSize = 32;

		// Token: 0x04000D0A RID: 3338
		private static readonly int bytesPerWord = RC6Engine.wordSize / 8;

		// Token: 0x04000D0B RID: 3339
		private static readonly int _noRounds = 20;

		// Token: 0x04000D0C RID: 3340
		private int[] _S;

		// Token: 0x04000D0D RID: 3341
		private static readonly int P32 = -1209970333;

		// Token: 0x04000D0E RID: 3342
		private static readonly int Q32 = -1640531527;

		// Token: 0x04000D0F RID: 3343
		private static readonly int LGW = 5;

		// Token: 0x04000D10 RID: 3344
		private bool forEncryption;
	}
}
