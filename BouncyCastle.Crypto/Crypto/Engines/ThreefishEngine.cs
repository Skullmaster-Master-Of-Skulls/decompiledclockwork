using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000330 RID: 816
	public class ThreefishEngine : IBlockCipher
	{
		// Token: 0x060015B6 RID: 5558 RVA: 0x00078030 File Offset: 0x00077030
		static ThreefishEngine()
		{
			for (int i = 0; i < ThreefishEngine.MOD9.Length; i++)
			{
				ThreefishEngine.MOD17[i] = i % 17;
				ThreefishEngine.MOD9[i] = i % 9;
				ThreefishEngine.MOD5[i] = i % 5;
				ThreefishEngine.MOD3[i] = i % 3;
			}
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x000780B8 File Offset: 0x000770B8
		public ThreefishEngine(int blocksizeBits)
		{
			this.blocksizeBytes = blocksizeBits / 8;
			this.blocksizeWords = this.blocksizeBytes / 8;
			this.currentBlock = new ulong[this.blocksizeWords];
			this.kw = new ulong[2 * this.blocksizeWords + 1];
			if (blocksizeBits == 256)
			{
				this.cipher = new ThreefishEngine.Threefish256Cipher(this.kw, this.t);
				return;
			}
			if (blocksizeBits == 512)
			{
				this.cipher = new ThreefishEngine.Threefish512Cipher(this.kw, this.t);
				return;
			}
			if (blocksizeBits != 1024)
			{
				throw new ArgumentException("Invalid blocksize - Threefish is defined with block size of 256, 512, or 1024 bits");
			}
			this.cipher = new ThreefishEngine.Threefish1024Cipher(this.kw, this.t);
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x00078184 File Offset: 0x00077184
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			byte[] array;
			byte[] array2;
			if (parameters is TweakableBlockCipherParameters)
			{
				TweakableBlockCipherParameters tweakableBlockCipherParameters = (TweakableBlockCipherParameters)parameters;
				array = tweakableBlockCipherParameters.Key.GetKey();
				array2 = tweakableBlockCipherParameters.Tweak;
			}
			else
			{
				if (!(parameters is KeyParameter))
				{
					throw new ArgumentException("Invalid parameter passed to Threefish init - " + Platform.GetTypeName(parameters));
				}
				array = ((KeyParameter)parameters).GetKey();
				array2 = null;
			}
			ulong[] array3 = null;
			ulong[] array4 = null;
			if (array != null)
			{
				if (array.Length != this.blocksizeBytes)
				{
					throw new ArgumentException("Threefish key must be same size as block (" + this.blocksizeBytes + " bytes)");
				}
				array3 = new ulong[this.blocksizeWords];
				for (int i = 0; i < array3.Length; i++)
				{
					array3[i] = ThreefishEngine.BytesToWord(array, i * 8);
				}
			}
			if (array2 != null)
			{
				if (array2.Length != 16)
				{
					throw new ArgumentException("Threefish tweak must be " + 16 + " bytes");
				}
				array4 = new ulong[]
				{
					ThreefishEngine.BytesToWord(array2, 0),
					ThreefishEngine.BytesToWord(array2, 8)
				};
			}
			this.Init(forEncryption, array3, array4);
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x00078294 File Offset: 0x00077294
		internal void Init(bool forEncryption, ulong[] key, ulong[] tweak)
		{
			this.forEncryption = forEncryption;
			if (key != null)
			{
				this.SetKey(key);
			}
			if (tweak != null)
			{
				this.SetTweak(tweak);
			}
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x000782BC File Offset: 0x000772BC
		private void SetKey(ulong[] key)
		{
			if (key.Length != this.blocksizeWords)
			{
				throw new ArgumentException("Threefish key must be same size as block (" + this.blocksizeWords + " words)");
			}
			ulong num = 2004413935125273122UL;
			for (int i = 0; i < this.blocksizeWords; i++)
			{
				this.kw[i] = key[i];
				num ^= this.kw[i];
			}
			this.kw[this.blocksizeWords] = num;
			Array.Copy(this.kw, 0, this.kw, this.blocksizeWords + 1, this.blocksizeWords);
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x00078354 File Offset: 0x00077354
		private void SetTweak(ulong[] tweak)
		{
			if (tweak.Length != 2)
			{
				throw new ArgumentException("Tweak must be " + 2 + " words.");
			}
			this.t[0] = tweak[0];
			this.t[1] = tweak[1];
			this.t[2] = this.t[0] ^ this.t[1];
			this.t[3] = this.t[0];
			this.t[4] = this.t[1];
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x000783D4 File Offset: 0x000773D4
		public virtual string AlgorithmName
		{
			get
			{
				return "Threefish-" + this.blocksizeBytes * 8;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x060015BD RID: 5565 RVA: 0x000783F8 File Offset: 0x000773F8
		public virtual bool IsPartialBlockOkay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x00078408 File Offset: 0x00077408
		public virtual int GetBlockSize()
		{
			return this.blocksizeBytes;
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x0007841C File Offset: 0x0007741C
		public virtual void Reset()
		{
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x0007842C File Offset: 0x0007742C
		public virtual int ProcessBlock(byte[] inBytes, int inOff, byte[] outBytes, int outOff)
		{
			if (outOff + this.blocksizeBytes > outBytes.Length)
			{
				throw new DataLengthException("Output buffer too short");
			}
			if (inOff + this.blocksizeBytes > inBytes.Length)
			{
				throw new DataLengthException("Input buffer too short");
			}
			for (int i = 0; i < this.blocksizeBytes; i += 8)
			{
				this.currentBlock[i >> 3] = ThreefishEngine.BytesToWord(inBytes, inOff + i);
			}
			this.ProcessBlock(this.currentBlock, this.currentBlock);
			for (int j = 0; j < this.blocksizeBytes; j += 8)
			{
				ThreefishEngine.WordToBytes(this.currentBlock[j >> 3], outBytes, outOff + j);
			}
			return this.blocksizeBytes;
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x000784CC File Offset: 0x000774CC
		internal int ProcessBlock(ulong[] inWords, ulong[] outWords)
		{
			if (this.kw[this.blocksizeWords] == 0UL)
			{
				throw new InvalidOperationException("Threefish engine not initialised");
			}
			if (inWords.Length != this.blocksizeWords)
			{
				throw new DataLengthException("Input buffer too short");
			}
			if (outWords.Length != this.blocksizeWords)
			{
				throw new DataLengthException("Output buffer too short");
			}
			if (this.forEncryption)
			{
				this.cipher.EncryptBlock(inWords, outWords);
			}
			else
			{
				this.cipher.DecryptBlock(inWords, outWords);
			}
			return this.blocksizeWords;
		}

		// Token: 0x060015C2 RID: 5570 RVA: 0x0007854C File Offset: 0x0007754C
		internal static ulong BytesToWord(byte[] bytes, int off)
		{
			if (off + 8 > bytes.Length)
			{
				throw new ArgumentException();
			}
			int num = off + 1;
			ulong num2 = (ulong)bytes[off] & 255UL;
			num2 |= ((ulong)bytes[num++] & 255UL) << 8;
			num2 |= ((ulong)bytes[num++] & 255UL) << 16;
			num2 |= ((ulong)bytes[num++] & 255UL) << 24;
			num2 |= ((ulong)bytes[num++] & 255UL) << 32;
			num2 |= ((ulong)bytes[num++] & 255UL) << 40;
			num2 |= ((ulong)bytes[num++] & 255UL) << 48;
			return num2 | (((ulong)bytes[num++] & 255UL) << 56);
		}

		// Token: 0x060015C3 RID: 5571 RVA: 0x00078610 File Offset: 0x00077610
		internal static void WordToBytes(ulong word, byte[] bytes, int off)
		{
			if (off + 8 > bytes.Length)
			{
				throw new ArgumentException();
			}
			int num = off + 1;
			bytes[off] = (byte)word;
			bytes[num++] = (byte)(word >> 8);
			bytes[num++] = (byte)(word >> 16);
			bytes[num++] = (byte)(word >> 24);
			bytes[num++] = (byte)(word >> 32);
			bytes[num++] = (byte)(word >> 40);
			bytes[num++] = (byte)(word >> 48);
			bytes[num++] = (byte)(word >> 56);
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x0007868C File Offset: 0x0007768C
		private static ulong RotlXor(ulong x, int n, ulong xor)
		{
			return ((x << n) | (x >> 64 - n)) ^ xor;
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x000786AC File Offset: 0x000776AC
		private static ulong XorRotr(ulong x, int n, ulong xor)
		{
			ulong num = x ^ xor;
			return (num >> n) | (num << 64 - n);
		}

		// Token: 0x04000D57 RID: 3415
		public const int BLOCKSIZE_256 = 256;

		// Token: 0x04000D58 RID: 3416
		public const int BLOCKSIZE_512 = 512;

		// Token: 0x04000D59 RID: 3417
		public const int BLOCKSIZE_1024 = 1024;

		// Token: 0x04000D5A RID: 3418
		private const int TWEAK_SIZE_BYTES = 16;

		// Token: 0x04000D5B RID: 3419
		private const int TWEAK_SIZE_WORDS = 2;

		// Token: 0x04000D5C RID: 3420
		private const int ROUNDS_256 = 72;

		// Token: 0x04000D5D RID: 3421
		private const int ROUNDS_512 = 72;

		// Token: 0x04000D5E RID: 3422
		private const int ROUNDS_1024 = 80;

		// Token: 0x04000D5F RID: 3423
		private const int MAX_ROUNDS = 80;

		// Token: 0x04000D60 RID: 3424
		private const ulong C_240 = 2004413935125273122UL;

		// Token: 0x04000D61 RID: 3425
		private static readonly int[] MOD9 = new int[80];

		// Token: 0x04000D62 RID: 3426
		private static readonly int[] MOD17 = new int[ThreefishEngine.MOD9.Length];

		// Token: 0x04000D63 RID: 3427
		private static readonly int[] MOD5 = new int[ThreefishEngine.MOD9.Length];

		// Token: 0x04000D64 RID: 3428
		private static readonly int[] MOD3 = new int[ThreefishEngine.MOD9.Length];

		// Token: 0x04000D65 RID: 3429
		private readonly int blocksizeBytes;

		// Token: 0x04000D66 RID: 3430
		private readonly int blocksizeWords;

		// Token: 0x04000D67 RID: 3431
		private readonly ulong[] currentBlock;

		// Token: 0x04000D68 RID: 3432
		private readonly ulong[] t = new ulong[5];

		// Token: 0x04000D69 RID: 3433
		private readonly ulong[] kw;

		// Token: 0x04000D6A RID: 3434
		private readonly ThreefishEngine.ThreefishCipher cipher;

		// Token: 0x04000D6B RID: 3435
		private bool forEncryption;

		// Token: 0x02000331 RID: 817
		private abstract class ThreefishCipher
		{
			// Token: 0x060015C6 RID: 5574 RVA: 0x000786D0 File Offset: 0x000776D0
			protected ThreefishCipher(ulong[] kw, ulong[] t)
			{
				this.kw = kw;
				this.t = t;
			}

			// Token: 0x060015C7 RID: 5575
			internal abstract void EncryptBlock(ulong[] block, ulong[] outWords);

			// Token: 0x060015C8 RID: 5576
			internal abstract void DecryptBlock(ulong[] block, ulong[] outWords);

			// Token: 0x04000D6C RID: 3436
			protected readonly ulong[] t;

			// Token: 0x04000D6D RID: 3437
			protected readonly ulong[] kw;
		}

		// Token: 0x02000332 RID: 818
		private sealed class Threefish256Cipher : ThreefishEngine.ThreefishCipher
		{
			// Token: 0x060015C9 RID: 5577 RVA: 0x000786F4 File Offset: 0x000776F4
			public Threefish256Cipher(ulong[] kw, ulong[] t)
				: base(kw, t)
			{
			}

			// Token: 0x060015CA RID: 5578 RVA: 0x0007870C File Offset: 0x0007770C
			internal override void EncryptBlock(ulong[] block, ulong[] outWords)
			{
				ulong[] kw = this.kw;
				ulong[] t = this.t;
				int[] mod = ThreefishEngine.MOD5;
				int[] mod2 = ThreefishEngine.MOD3;
				if (kw.Length != 9)
				{
					throw new ArgumentException();
				}
				if (t.Length != 5)
				{
					throw new ArgumentException();
				}
				ulong num = block[0];
				ulong num2 = block[1];
				ulong num3 = block[2];
				ulong num4 = block[3];
				num += kw[0];
				num2 += kw[1] + t[0];
				num3 += kw[2] + t[1];
				num4 += kw[3];
				for (int i = 1; i < 18; i += 2)
				{
					int num5 = mod[i];
					int num6 = mod2[i];
					num2 = ThreefishEngine.RotlXor(num2, 14, num += num2);
					num4 = ThreefishEngine.RotlXor(num4, 16, num3 += num4);
					num4 = ThreefishEngine.RotlXor(num4, 52, num += num4);
					num2 = ThreefishEngine.RotlXor(num2, 57, num3 += num2);
					num2 = ThreefishEngine.RotlXor(num2, 23, num += num2);
					num4 = ThreefishEngine.RotlXor(num4, 40, num3 += num4);
					num4 = ThreefishEngine.RotlXor(num4, 5, num += num4);
					num2 = ThreefishEngine.RotlXor(num2, 37, num3 += num2);
					num += kw[num5];
					num2 += kw[num5 + 1] + t[num6];
					num3 += kw[num5 + 2] + t[num6 + 1];
					num4 += kw[num5 + 3] + (ulong)i;
					num2 = ThreefishEngine.RotlXor(num2, 25, num += num2);
					num4 = ThreefishEngine.RotlXor(num4, 33, num3 += num4);
					num4 = ThreefishEngine.RotlXor(num4, 46, num += num4);
					num2 = ThreefishEngine.RotlXor(num2, 12, num3 += num2);
					num2 = ThreefishEngine.RotlXor(num2, 58, num += num2);
					num4 = ThreefishEngine.RotlXor(num4, 22, num3 += num4);
					num4 = ThreefishEngine.RotlXor(num4, 32, num += num4);
					num2 = ThreefishEngine.RotlXor(num2, 32, num3 += num2);
					num += kw[num5 + 1];
					num2 += kw[num5 + 2] + t[num6 + 1];
					num3 += kw[num5 + 3] + t[num6 + 2];
					num4 += kw[num5 + 4] + (ulong)i + 1UL;
				}
				outWords[0] = num;
				outWords[1] = num2;
				outWords[2] = num3;
				outWords[3] = num4;
			}

			// Token: 0x060015CB RID: 5579 RVA: 0x0007896C File Offset: 0x0007796C
			internal override void DecryptBlock(ulong[] block, ulong[] state)
			{
				ulong[] kw = this.kw;
				ulong[] t = this.t;
				int[] mod = ThreefishEngine.MOD5;
				int[] mod2 = ThreefishEngine.MOD3;
				if (kw.Length != 9)
				{
					throw new ArgumentException();
				}
				if (t.Length != 5)
				{
					throw new ArgumentException();
				}
				ulong num = block[0];
				ulong num2 = block[1];
				ulong num3 = block[2];
				ulong num4 = block[3];
				for (int i = 17; i >= 1; i -= 2)
				{
					int num5 = mod[i];
					int num6 = mod2[i];
					num -= kw[num5 + 1];
					num2 -= kw[num5 + 2] + t[num6 + 1];
					num3 -= kw[num5 + 3] + t[num6 + 2];
					num4 -= kw[num5 + 4] + (ulong)i + 1UL;
					num4 = ThreefishEngine.XorRotr(num4, 32, num);
					num -= num4;
					num2 = ThreefishEngine.XorRotr(num2, 32, num3);
					num3 -= num2;
					num2 = ThreefishEngine.XorRotr(num2, 58, num);
					num -= num2;
					num4 = ThreefishEngine.XorRotr(num4, 22, num3);
					num3 -= num4;
					num4 = ThreefishEngine.XorRotr(num4, 46, num);
					num -= num4;
					num2 = ThreefishEngine.XorRotr(num2, 12, num3);
					num3 -= num2;
					num2 = ThreefishEngine.XorRotr(num2, 25, num);
					num -= num2;
					num4 = ThreefishEngine.XorRotr(num4, 33, num3);
					num3 -= num4;
					num -= kw[num5];
					num2 -= kw[num5 + 1] + t[num6];
					num3 -= kw[num5 + 2] + t[num6 + 1];
					num4 -= kw[num5 + 3] + (ulong)i;
					num4 = ThreefishEngine.XorRotr(num4, 5, num);
					num -= num4;
					num2 = ThreefishEngine.XorRotr(num2, 37, num3);
					num3 -= num2;
					num2 = ThreefishEngine.XorRotr(num2, 23, num);
					num -= num2;
					num4 = ThreefishEngine.XorRotr(num4, 40, num3);
					num3 -= num4;
					num4 = ThreefishEngine.XorRotr(num4, 52, num);
					num -= num4;
					num2 = ThreefishEngine.XorRotr(num2, 57, num3);
					num3 -= num2;
					num2 = ThreefishEngine.XorRotr(num2, 14, num);
					num -= num2;
					num4 = ThreefishEngine.XorRotr(num4, 16, num3);
					num3 -= num4;
				}
				num -= kw[0];
				num2 -= kw[1] + t[0];
				num3 -= kw[2] + t[1];
				num4 -= kw[3];
				state[0] = num;
				state[1] = num2;
				state[2] = num3;
				state[3] = num4;
			}

			// Token: 0x04000D6E RID: 3438
			private const int ROTATION_0_0 = 14;

			// Token: 0x04000D6F RID: 3439
			private const int ROTATION_0_1 = 16;

			// Token: 0x04000D70 RID: 3440
			private const int ROTATION_1_0 = 52;

			// Token: 0x04000D71 RID: 3441
			private const int ROTATION_1_1 = 57;

			// Token: 0x04000D72 RID: 3442
			private const int ROTATION_2_0 = 23;

			// Token: 0x04000D73 RID: 3443
			private const int ROTATION_2_1 = 40;

			// Token: 0x04000D74 RID: 3444
			private const int ROTATION_3_0 = 5;

			// Token: 0x04000D75 RID: 3445
			private const int ROTATION_3_1 = 37;

			// Token: 0x04000D76 RID: 3446
			private const int ROTATION_4_0 = 25;

			// Token: 0x04000D77 RID: 3447
			private const int ROTATION_4_1 = 33;

			// Token: 0x04000D78 RID: 3448
			private const int ROTATION_5_0 = 46;

			// Token: 0x04000D79 RID: 3449
			private const int ROTATION_5_1 = 12;

			// Token: 0x04000D7A RID: 3450
			private const int ROTATION_6_0 = 58;

			// Token: 0x04000D7B RID: 3451
			private const int ROTATION_6_1 = 22;

			// Token: 0x04000D7C RID: 3452
			private const int ROTATION_7_0 = 32;

			// Token: 0x04000D7D RID: 3453
			private const int ROTATION_7_1 = 32;
		}

		// Token: 0x02000333 RID: 819
		private sealed class Threefish512Cipher : ThreefishEngine.ThreefishCipher
		{
			// Token: 0x060015CC RID: 5580 RVA: 0x00078BDC File Offset: 0x00077BDC
			internal Threefish512Cipher(ulong[] kw, ulong[] t)
				: base(kw, t)
			{
			}

			// Token: 0x060015CD RID: 5581 RVA: 0x00078BF4 File Offset: 0x00077BF4
			internal override void EncryptBlock(ulong[] block, ulong[] outWords)
			{
				ulong[] kw = this.kw;
				ulong[] t = this.t;
				int[] mod = ThreefishEngine.MOD9;
				int[] mod2 = ThreefishEngine.MOD3;
				if (kw.Length != 17)
				{
					throw new ArgumentException();
				}
				if (t.Length != 5)
				{
					throw new ArgumentException();
				}
				ulong num = block[0];
				ulong num2 = block[1];
				ulong num3 = block[2];
				ulong num4 = block[3];
				ulong num5 = block[4];
				ulong num6 = block[5];
				ulong num7 = block[6];
				ulong num8 = block[7];
				num += kw[0];
				num2 += kw[1];
				num3 += kw[2];
				num4 += kw[3];
				num5 += kw[4];
				num6 += kw[5] + t[0];
				num7 += kw[6] + t[1];
				num8 += kw[7];
				for (int i = 1; i < 18; i += 2)
				{
					int num9 = mod[i];
					int num10 = mod2[i];
					num2 = ThreefishEngine.RotlXor(num2, 46, num += num2);
					num4 = ThreefishEngine.RotlXor(num4, 36, num3 += num4);
					num6 = ThreefishEngine.RotlXor(num6, 19, num5 += num6);
					num8 = ThreefishEngine.RotlXor(num8, 37, num7 += num8);
					num2 = ThreefishEngine.RotlXor(num2, 33, num3 += num2);
					num8 = ThreefishEngine.RotlXor(num8, 27, num5 += num8);
					num6 = ThreefishEngine.RotlXor(num6, 14, num7 += num6);
					num4 = ThreefishEngine.RotlXor(num4, 42, num += num4);
					num2 = ThreefishEngine.RotlXor(num2, 17, num5 += num2);
					num4 = ThreefishEngine.RotlXor(num4, 49, num7 += num4);
					num6 = ThreefishEngine.RotlXor(num6, 36, num += num6);
					num8 = ThreefishEngine.RotlXor(num8, 39, num3 += num8);
					num2 = ThreefishEngine.RotlXor(num2, 44, num7 += num2);
					num8 = ThreefishEngine.RotlXor(num8, 9, num += num8);
					num6 = ThreefishEngine.RotlXor(num6, 54, num3 += num6);
					num4 = ThreefishEngine.RotlXor(num4, 56, num5 += num4);
					num += kw[num9];
					num2 += kw[num9 + 1];
					num3 += kw[num9 + 2];
					num4 += kw[num9 + 3];
					num5 += kw[num9 + 4];
					num6 += kw[num9 + 5] + t[num10];
					num7 += kw[num9 + 6] + t[num10 + 1];
					num8 += kw[num9 + 7] + (ulong)i;
					num2 = ThreefishEngine.RotlXor(num2, 39, num += num2);
					num4 = ThreefishEngine.RotlXor(num4, 30, num3 += num4);
					num6 = ThreefishEngine.RotlXor(num6, 34, num5 += num6);
					num8 = ThreefishEngine.RotlXor(num8, 24, num7 += num8);
					num2 = ThreefishEngine.RotlXor(num2, 13, num3 += num2);
					num8 = ThreefishEngine.RotlXor(num8, 50, num5 += num8);
					num6 = ThreefishEngine.RotlXor(num6, 10, num7 += num6);
					num4 = ThreefishEngine.RotlXor(num4, 17, num += num4);
					num2 = ThreefishEngine.RotlXor(num2, 25, num5 += num2);
					num4 = ThreefishEngine.RotlXor(num4, 29, num7 += num4);
					num6 = ThreefishEngine.RotlXor(num6, 39, num += num6);
					num8 = ThreefishEngine.RotlXor(num8, 43, num3 += num8);
					num2 = ThreefishEngine.RotlXor(num2, 8, num7 += num2);
					num8 = ThreefishEngine.RotlXor(num8, 35, num += num8);
					num6 = ThreefishEngine.RotlXor(num6, 56, num3 += num6);
					num4 = ThreefishEngine.RotlXor(num4, 22, num5 += num4);
					num += kw[num9 + 1];
					num2 += kw[num9 + 2];
					num3 += kw[num9 + 3];
					num4 += kw[num9 + 4];
					num5 += kw[num9 + 5];
					num6 += kw[num9 + 6] + t[num10 + 1];
					num7 += kw[num9 + 7] + t[num10 + 2];
					num8 += kw[num9 + 8] + (ulong)i + 1UL;
				}
				outWords[0] = num;
				outWords[1] = num2;
				outWords[2] = num3;
				outWords[3] = num4;
				outWords[4] = num5;
				outWords[5] = num6;
				outWords[6] = num7;
				outWords[7] = num8;
			}

			// Token: 0x060015CE RID: 5582 RVA: 0x00079024 File Offset: 0x00078024
			internal override void DecryptBlock(ulong[] block, ulong[] state)
			{
				ulong[] kw = this.kw;
				ulong[] t = this.t;
				int[] mod = ThreefishEngine.MOD9;
				int[] mod2 = ThreefishEngine.MOD3;
				if (kw.Length != 17)
				{
					throw new ArgumentException();
				}
				if (t.Length != 5)
				{
					throw new ArgumentException();
				}
				ulong num = block[0];
				ulong num2 = block[1];
				ulong num3 = block[2];
				ulong num4 = block[3];
				ulong num5 = block[4];
				ulong num6 = block[5];
				ulong num7 = block[6];
				ulong num8 = block[7];
				for (int i = 17; i >= 1; i -= 2)
				{
					int num9 = mod[i];
					int num10 = mod2[i];
					num -= kw[num9 + 1];
					num2 -= kw[num9 + 2];
					num3 -= kw[num9 + 3];
					num4 -= kw[num9 + 4];
					num5 -= kw[num9 + 5];
					num6 -= kw[num9 + 6] + t[num10 + 1];
					num7 -= kw[num9 + 7] + t[num10 + 2];
					num8 -= kw[num9 + 8] + (ulong)i + 1UL;
					num2 = ThreefishEngine.XorRotr(num2, 8, num7);
					num7 -= num2;
					num8 = ThreefishEngine.XorRotr(num8, 35, num);
					num -= num8;
					num6 = ThreefishEngine.XorRotr(num6, 56, num3);
					num3 -= num6;
					num4 = ThreefishEngine.XorRotr(num4, 22, num5);
					num5 -= num4;
					num2 = ThreefishEngine.XorRotr(num2, 25, num5);
					num5 -= num2;
					num4 = ThreefishEngine.XorRotr(num4, 29, num7);
					num7 -= num4;
					num6 = ThreefishEngine.XorRotr(num6, 39, num);
					num -= num6;
					num8 = ThreefishEngine.XorRotr(num8, 43, num3);
					num3 -= num8;
					num2 = ThreefishEngine.XorRotr(num2, 13, num3);
					num3 -= num2;
					num8 = ThreefishEngine.XorRotr(num8, 50, num5);
					num5 -= num8;
					num6 = ThreefishEngine.XorRotr(num6, 10, num7);
					num7 -= num6;
					num4 = ThreefishEngine.XorRotr(num4, 17, num);
					num -= num4;
					num2 = ThreefishEngine.XorRotr(num2, 39, num);
					num -= num2;
					num4 = ThreefishEngine.XorRotr(num4, 30, num3);
					num3 -= num4;
					num6 = ThreefishEngine.XorRotr(num6, 34, num5);
					num5 -= num6;
					num8 = ThreefishEngine.XorRotr(num8, 24, num7);
					num7 -= num8;
					num -= kw[num9];
					num2 -= kw[num9 + 1];
					num3 -= kw[num9 + 2];
					num4 -= kw[num9 + 3];
					num5 -= kw[num9 + 4];
					num6 -= kw[num9 + 5] + t[num10];
					num7 -= kw[num9 + 6] + t[num10 + 1];
					num8 -= kw[num9 + 7] + (ulong)i;
					num2 = ThreefishEngine.XorRotr(num2, 44, num7);
					num7 -= num2;
					num8 = ThreefishEngine.XorRotr(num8, 9, num);
					num -= num8;
					num6 = ThreefishEngine.XorRotr(num6, 54, num3);
					num3 -= num6;
					num4 = ThreefishEngine.XorRotr(num4, 56, num5);
					num5 -= num4;
					num2 = ThreefishEngine.XorRotr(num2, 17, num5);
					num5 -= num2;
					num4 = ThreefishEngine.XorRotr(num4, 49, num7);
					num7 -= num4;
					num6 = ThreefishEngine.XorRotr(num6, 36, num);
					num -= num6;
					num8 = ThreefishEngine.XorRotr(num8, 39, num3);
					num3 -= num8;
					num2 = ThreefishEngine.XorRotr(num2, 33, num3);
					num3 -= num2;
					num8 = ThreefishEngine.XorRotr(num8, 27, num5);
					num5 -= num8;
					num6 = ThreefishEngine.XorRotr(num6, 14, num7);
					num7 -= num6;
					num4 = ThreefishEngine.XorRotr(num4, 42, num);
					num -= num4;
					num2 = ThreefishEngine.XorRotr(num2, 46, num);
					num -= num2;
					num4 = ThreefishEngine.XorRotr(num4, 36, num3);
					num3 -= num4;
					num6 = ThreefishEngine.XorRotr(num6, 19, num5);
					num5 -= num6;
					num8 = ThreefishEngine.XorRotr(num8, 37, num7);
					num7 -= num8;
				}
				num -= kw[0];
				num2 -= kw[1];
				num3 -= kw[2];
				num4 -= kw[3];
				num5 -= kw[4];
				num6 -= kw[5] + t[0];
				num7 -= kw[6] + t[1];
				num8 -= kw[7];
				state[0] = num;
				state[1] = num2;
				state[2] = num3;
				state[3] = num4;
				state[4] = num5;
				state[5] = num6;
				state[6] = num7;
				state[7] = num8;
			}

			// Token: 0x04000D7E RID: 3454
			private const int ROTATION_0_0 = 46;

			// Token: 0x04000D7F RID: 3455
			private const int ROTATION_0_1 = 36;

			// Token: 0x04000D80 RID: 3456
			private const int ROTATION_0_2 = 19;

			// Token: 0x04000D81 RID: 3457
			private const int ROTATION_0_3 = 37;

			// Token: 0x04000D82 RID: 3458
			private const int ROTATION_1_0 = 33;

			// Token: 0x04000D83 RID: 3459
			private const int ROTATION_1_1 = 27;

			// Token: 0x04000D84 RID: 3460
			private const int ROTATION_1_2 = 14;

			// Token: 0x04000D85 RID: 3461
			private const int ROTATION_1_3 = 42;

			// Token: 0x04000D86 RID: 3462
			private const int ROTATION_2_0 = 17;

			// Token: 0x04000D87 RID: 3463
			private const int ROTATION_2_1 = 49;

			// Token: 0x04000D88 RID: 3464
			private const int ROTATION_2_2 = 36;

			// Token: 0x04000D89 RID: 3465
			private const int ROTATION_2_3 = 39;

			// Token: 0x04000D8A RID: 3466
			private const int ROTATION_3_0 = 44;

			// Token: 0x04000D8B RID: 3467
			private const int ROTATION_3_1 = 9;

			// Token: 0x04000D8C RID: 3468
			private const int ROTATION_3_2 = 54;

			// Token: 0x04000D8D RID: 3469
			private const int ROTATION_3_3 = 56;

			// Token: 0x04000D8E RID: 3470
			private const int ROTATION_4_0 = 39;

			// Token: 0x04000D8F RID: 3471
			private const int ROTATION_4_1 = 30;

			// Token: 0x04000D90 RID: 3472
			private const int ROTATION_4_2 = 34;

			// Token: 0x04000D91 RID: 3473
			private const int ROTATION_4_3 = 24;

			// Token: 0x04000D92 RID: 3474
			private const int ROTATION_5_0 = 13;

			// Token: 0x04000D93 RID: 3475
			private const int ROTATION_5_1 = 50;

			// Token: 0x04000D94 RID: 3476
			private const int ROTATION_5_2 = 10;

			// Token: 0x04000D95 RID: 3477
			private const int ROTATION_5_3 = 17;

			// Token: 0x04000D96 RID: 3478
			private const int ROTATION_6_0 = 25;

			// Token: 0x04000D97 RID: 3479
			private const int ROTATION_6_1 = 29;

			// Token: 0x04000D98 RID: 3480
			private const int ROTATION_6_2 = 39;

			// Token: 0x04000D99 RID: 3481
			private const int ROTATION_6_3 = 43;

			// Token: 0x04000D9A RID: 3482
			private const int ROTATION_7_0 = 8;

			// Token: 0x04000D9B RID: 3483
			private const int ROTATION_7_1 = 35;

			// Token: 0x04000D9C RID: 3484
			private const int ROTATION_7_2 = 56;

			// Token: 0x04000D9D RID: 3485
			private const int ROTATION_7_3 = 22;
		}

		// Token: 0x02000334 RID: 820
		private sealed class Threefish1024Cipher : ThreefishEngine.ThreefishCipher
		{
			// Token: 0x060015CF RID: 5583 RVA: 0x00079474 File Offset: 0x00078474
			public Threefish1024Cipher(ulong[] kw, ulong[] t)
				: base(kw, t)
			{
			}

			// Token: 0x060015D0 RID: 5584 RVA: 0x0007948C File Offset: 0x0007848C
			internal override void EncryptBlock(ulong[] block, ulong[] outWords)
			{
				ulong[] kw = this.kw;
				ulong[] t = this.t;
				int[] mod = ThreefishEngine.MOD17;
				int[] mod2 = ThreefishEngine.MOD3;
				if (kw.Length != 33)
				{
					throw new ArgumentException();
				}
				if (t.Length != 5)
				{
					throw new ArgumentException();
				}
				ulong num = block[0];
				ulong num2 = block[1];
				ulong num3 = block[2];
				ulong num4 = block[3];
				ulong num5 = block[4];
				ulong num6 = block[5];
				ulong num7 = block[6];
				ulong num8 = block[7];
				ulong num9 = block[8];
				ulong num10 = block[9];
				ulong num11 = block[10];
				ulong num12 = block[11];
				ulong num13 = block[12];
				ulong num14 = block[13];
				ulong num15 = block[14];
				ulong num16 = block[15];
				num += kw[0];
				num2 += kw[1];
				num3 += kw[2];
				num4 += kw[3];
				num5 += kw[4];
				num6 += kw[5];
				num7 += kw[6];
				num8 += kw[7];
				num9 += kw[8];
				num10 += kw[9];
				num11 += kw[10];
				num12 += kw[11];
				num13 += kw[12];
				num14 += kw[13] + t[0];
				num15 += kw[14] + t[1];
				num16 += kw[15];
				for (int i = 1; i < 20; i += 2)
				{
					int num17 = mod[i];
					int num18 = mod2[i];
					num2 = ThreefishEngine.RotlXor(num2, 24, num += num2);
					num4 = ThreefishEngine.RotlXor(num4, 13, num3 += num4);
					num6 = ThreefishEngine.RotlXor(num6, 8, num5 += num6);
					num8 = ThreefishEngine.RotlXor(num8, 47, num7 += num8);
					num10 = ThreefishEngine.RotlXor(num10, 8, num9 += num10);
					num12 = ThreefishEngine.RotlXor(num12, 17, num11 += num12);
					num14 = ThreefishEngine.RotlXor(num14, 22, num13 += num14);
					num16 = ThreefishEngine.RotlXor(num16, 37, num15 += num16);
					num10 = ThreefishEngine.RotlXor(num10, 38, num += num10);
					num14 = ThreefishEngine.RotlXor(num14, 19, num3 += num14);
					num12 = ThreefishEngine.RotlXor(num12, 10, num7 += num12);
					num16 = ThreefishEngine.RotlXor(num16, 55, num5 += num16);
					num8 = ThreefishEngine.RotlXor(num8, 49, num11 += num8);
					num4 = ThreefishEngine.RotlXor(num4, 18, num13 += num4);
					num6 = ThreefishEngine.RotlXor(num6, 23, num15 += num6);
					num2 = ThreefishEngine.RotlXor(num2, 52, num9 += num2);
					num8 = ThreefishEngine.RotlXor(num8, 33, num += num8);
					num6 = ThreefishEngine.RotlXor(num6, 4, num3 += num6);
					num4 = ThreefishEngine.RotlXor(num4, 51, num5 += num4);
					num2 = ThreefishEngine.RotlXor(num2, 13, num7 += num2);
					num16 = ThreefishEngine.RotlXor(num16, 34, num13 += num16);
					num14 = ThreefishEngine.RotlXor(num14, 41, num15 += num14);
					num12 = ThreefishEngine.RotlXor(num12, 59, num9 += num12);
					num10 = ThreefishEngine.RotlXor(num10, 17, num11 += num10);
					num16 = ThreefishEngine.RotlXor(num16, 5, num += num16);
					num12 = ThreefishEngine.RotlXor(num12, 20, num3 += num12);
					num14 = ThreefishEngine.RotlXor(num14, 48, num7 += num14);
					num10 = ThreefishEngine.RotlXor(num10, 41, num5 += num10);
					num2 = ThreefishEngine.RotlXor(num2, 47, num15 += num2);
					num6 = ThreefishEngine.RotlXor(num6, 28, num9 += num6);
					num4 = ThreefishEngine.RotlXor(num4, 16, num11 += num4);
					num8 = ThreefishEngine.RotlXor(num8, 25, num13 += num8);
					num += kw[num17];
					num2 += kw[num17 + 1];
					num3 += kw[num17 + 2];
					num4 += kw[num17 + 3];
					num5 += kw[num17 + 4];
					num6 += kw[num17 + 5];
					num7 += kw[num17 + 6];
					num8 += kw[num17 + 7];
					num9 += kw[num17 + 8];
					num10 += kw[num17 + 9];
					num11 += kw[num17 + 10];
					num12 += kw[num17 + 11];
					num13 += kw[num17 + 12];
					num14 += kw[num17 + 13] + t[num18];
					num15 += kw[num17 + 14] + t[num18 + 1];
					num16 += kw[num17 + 15] + (ulong)i;
					num2 = ThreefishEngine.RotlXor(num2, 41, num += num2);
					num4 = ThreefishEngine.RotlXor(num4, 9, num3 += num4);
					num6 = ThreefishEngine.RotlXor(num6, 37, num5 += num6);
					num8 = ThreefishEngine.RotlXor(num8, 31, num7 += num8);
					num10 = ThreefishEngine.RotlXor(num10, 12, num9 += num10);
					num12 = ThreefishEngine.RotlXor(num12, 47, num11 += num12);
					num14 = ThreefishEngine.RotlXor(num14, 44, num13 += num14);
					num16 = ThreefishEngine.RotlXor(num16, 30, num15 += num16);
					num10 = ThreefishEngine.RotlXor(num10, 16, num += num10);
					num14 = ThreefishEngine.RotlXor(num14, 34, num3 += num14);
					num12 = ThreefishEngine.RotlXor(num12, 56, num7 += num12);
					num16 = ThreefishEngine.RotlXor(num16, 51, num5 += num16);
					num8 = ThreefishEngine.RotlXor(num8, 4, num11 += num8);
					num4 = ThreefishEngine.RotlXor(num4, 53, num13 += num4);
					num6 = ThreefishEngine.RotlXor(num6, 42, num15 += num6);
					num2 = ThreefishEngine.RotlXor(num2, 41, num9 += num2);
					num8 = ThreefishEngine.RotlXor(num8, 31, num += num8);
					num6 = ThreefishEngine.RotlXor(num6, 44, num3 += num6);
					num4 = ThreefishEngine.RotlXor(num4, 47, num5 += num4);
					num2 = ThreefishEngine.RotlXor(num2, 46, num7 += num2);
					num16 = ThreefishEngine.RotlXor(num16, 19, num13 += num16);
					num14 = ThreefishEngine.RotlXor(num14, 42, num15 += num14);
					num12 = ThreefishEngine.RotlXor(num12, 44, num9 += num12);
					num10 = ThreefishEngine.RotlXor(num10, 25, num11 += num10);
					num16 = ThreefishEngine.RotlXor(num16, 9, num += num16);
					num12 = ThreefishEngine.RotlXor(num12, 48, num3 += num12);
					num14 = ThreefishEngine.RotlXor(num14, 35, num7 += num14);
					num10 = ThreefishEngine.RotlXor(num10, 52, num5 += num10);
					num2 = ThreefishEngine.RotlXor(num2, 23, num15 += num2);
					num6 = ThreefishEngine.RotlXor(num6, 31, num9 += num6);
					num4 = ThreefishEngine.RotlXor(num4, 37, num11 += num4);
					num8 = ThreefishEngine.RotlXor(num8, 20, num13 += num8);
					num += kw[num17 + 1];
					num2 += kw[num17 + 2];
					num3 += kw[num17 + 3];
					num4 += kw[num17 + 4];
					num5 += kw[num17 + 5];
					num6 += kw[num17 + 6];
					num7 += kw[num17 + 7];
					num8 += kw[num17 + 8];
					num9 += kw[num17 + 9];
					num10 += kw[num17 + 10];
					num11 += kw[num17 + 11];
					num12 += kw[num17 + 12];
					num13 += kw[num17 + 13];
					num14 += kw[num17 + 14] + t[num18 + 1];
					num15 += kw[num17 + 15] + t[num18 + 2];
					num16 += kw[num17 + 16] + (ulong)i + 1UL;
				}
				outWords[0] = num;
				outWords[1] = num2;
				outWords[2] = num3;
				outWords[3] = num4;
				outWords[4] = num5;
				outWords[5] = num6;
				outWords[6] = num7;
				outWords[7] = num8;
				outWords[8] = num9;
				outWords[9] = num10;
				outWords[10] = num11;
				outWords[11] = num12;
				outWords[12] = num13;
				outWords[13] = num14;
				outWords[14] = num15;
				outWords[15] = num16;
			}

			// Token: 0x060015D1 RID: 5585 RVA: 0x00079C7C File Offset: 0x00078C7C
			internal override void DecryptBlock(ulong[] block, ulong[] state)
			{
				ulong[] kw = this.kw;
				ulong[] t = this.t;
				int[] mod = ThreefishEngine.MOD17;
				int[] mod2 = ThreefishEngine.MOD3;
				if (kw.Length != 33)
				{
					throw new ArgumentException();
				}
				if (t.Length != 5)
				{
					throw new ArgumentException();
				}
				ulong num = block[0];
				ulong num2 = block[1];
				ulong num3 = block[2];
				ulong num4 = block[3];
				ulong num5 = block[4];
				ulong num6 = block[5];
				ulong num7 = block[6];
				ulong num8 = block[7];
				ulong num9 = block[8];
				ulong num10 = block[9];
				ulong num11 = block[10];
				ulong num12 = block[11];
				ulong num13 = block[12];
				ulong num14 = block[13];
				ulong num15 = block[14];
				ulong num16 = block[15];
				for (int i = 19; i >= 1; i -= 2)
				{
					int num17 = mod[i];
					int num18 = mod2[i];
					num -= kw[num17 + 1];
					num2 -= kw[num17 + 2];
					num3 -= kw[num17 + 3];
					num4 -= kw[num17 + 4];
					num5 -= kw[num17 + 5];
					num6 -= kw[num17 + 6];
					num7 -= kw[num17 + 7];
					num8 -= kw[num17 + 8];
					num9 -= kw[num17 + 9];
					num10 -= kw[num17 + 10];
					num11 -= kw[num17 + 11];
					num12 -= kw[num17 + 12];
					num13 -= kw[num17 + 13];
					num14 -= kw[num17 + 14] + t[num18 + 1];
					num15 -= kw[num17 + 15] + t[num18 + 2];
					num16 -= kw[num17 + 16] + (ulong)i + 1UL;
					num16 = ThreefishEngine.XorRotr(num16, 9, num);
					num -= num16;
					num12 = ThreefishEngine.XorRotr(num12, 48, num3);
					num3 -= num12;
					num14 = ThreefishEngine.XorRotr(num14, 35, num7);
					num7 -= num14;
					num10 = ThreefishEngine.XorRotr(num10, 52, num5);
					num5 -= num10;
					num2 = ThreefishEngine.XorRotr(num2, 23, num15);
					num15 -= num2;
					num6 = ThreefishEngine.XorRotr(num6, 31, num9);
					num9 -= num6;
					num4 = ThreefishEngine.XorRotr(num4, 37, num11);
					num11 -= num4;
					num8 = ThreefishEngine.XorRotr(num8, 20, num13);
					num13 -= num8;
					num8 = ThreefishEngine.XorRotr(num8, 31, num);
					num -= num8;
					num6 = ThreefishEngine.XorRotr(num6, 44, num3);
					num3 -= num6;
					num4 = ThreefishEngine.XorRotr(num4, 47, num5);
					num5 -= num4;
					num2 = ThreefishEngine.XorRotr(num2, 46, num7);
					num7 -= num2;
					num16 = ThreefishEngine.XorRotr(num16, 19, num13);
					num13 -= num16;
					num14 = ThreefishEngine.XorRotr(num14, 42, num15);
					num15 -= num14;
					num12 = ThreefishEngine.XorRotr(num12, 44, num9);
					num9 -= num12;
					num10 = ThreefishEngine.XorRotr(num10, 25, num11);
					num11 -= num10;
					num10 = ThreefishEngine.XorRotr(num10, 16, num);
					num -= num10;
					num14 = ThreefishEngine.XorRotr(num14, 34, num3);
					num3 -= num14;
					num12 = ThreefishEngine.XorRotr(num12, 56, num7);
					num7 -= num12;
					num16 = ThreefishEngine.XorRotr(num16, 51, num5);
					num5 -= num16;
					num8 = ThreefishEngine.XorRotr(num8, 4, num11);
					num11 -= num8;
					num4 = ThreefishEngine.XorRotr(num4, 53, num13);
					num13 -= num4;
					num6 = ThreefishEngine.XorRotr(num6, 42, num15);
					num15 -= num6;
					num2 = ThreefishEngine.XorRotr(num2, 41, num9);
					num9 -= num2;
					num2 = ThreefishEngine.XorRotr(num2, 41, num);
					num -= num2;
					num4 = ThreefishEngine.XorRotr(num4, 9, num3);
					num3 -= num4;
					num6 = ThreefishEngine.XorRotr(num6, 37, num5);
					num5 -= num6;
					num8 = ThreefishEngine.XorRotr(num8, 31, num7);
					num7 -= num8;
					num10 = ThreefishEngine.XorRotr(num10, 12, num9);
					num9 -= num10;
					num12 = ThreefishEngine.XorRotr(num12, 47, num11);
					num11 -= num12;
					num14 = ThreefishEngine.XorRotr(num14, 44, num13);
					num13 -= num14;
					num16 = ThreefishEngine.XorRotr(num16, 30, num15);
					num15 -= num16;
					num -= kw[num17];
					num2 -= kw[num17 + 1];
					num3 -= kw[num17 + 2];
					num4 -= kw[num17 + 3];
					num5 -= kw[num17 + 4];
					num6 -= kw[num17 + 5];
					num7 -= kw[num17 + 6];
					num8 -= kw[num17 + 7];
					num9 -= kw[num17 + 8];
					num10 -= kw[num17 + 9];
					num11 -= kw[num17 + 10];
					num12 -= kw[num17 + 11];
					num13 -= kw[num17 + 12];
					num14 -= kw[num17 + 13] + t[num18];
					num15 -= kw[num17 + 14] + t[num18 + 1];
					num16 -= kw[num17 + 15] + (ulong)i;
					num16 = ThreefishEngine.XorRotr(num16, 5, num);
					num -= num16;
					num12 = ThreefishEngine.XorRotr(num12, 20, num3);
					num3 -= num12;
					num14 = ThreefishEngine.XorRotr(num14, 48, num7);
					num7 -= num14;
					num10 = ThreefishEngine.XorRotr(num10, 41, num5);
					num5 -= num10;
					num2 = ThreefishEngine.XorRotr(num2, 47, num15);
					num15 -= num2;
					num6 = ThreefishEngine.XorRotr(num6, 28, num9);
					num9 -= num6;
					num4 = ThreefishEngine.XorRotr(num4, 16, num11);
					num11 -= num4;
					num8 = ThreefishEngine.XorRotr(num8, 25, num13);
					num13 -= num8;
					num8 = ThreefishEngine.XorRotr(num8, 33, num);
					num -= num8;
					num6 = ThreefishEngine.XorRotr(num6, 4, num3);
					num3 -= num6;
					num4 = ThreefishEngine.XorRotr(num4, 51, num5);
					num5 -= num4;
					num2 = ThreefishEngine.XorRotr(num2, 13, num7);
					num7 -= num2;
					num16 = ThreefishEngine.XorRotr(num16, 34, num13);
					num13 -= num16;
					num14 = ThreefishEngine.XorRotr(num14, 41, num15);
					num15 -= num14;
					num12 = ThreefishEngine.XorRotr(num12, 59, num9);
					num9 -= num12;
					num10 = ThreefishEngine.XorRotr(num10, 17, num11);
					num11 -= num10;
					num10 = ThreefishEngine.XorRotr(num10, 38, num);
					num -= num10;
					num14 = ThreefishEngine.XorRotr(num14, 19, num3);
					num3 -= num14;
					num12 = ThreefishEngine.XorRotr(num12, 10, num7);
					num7 -= num12;
					num16 = ThreefishEngine.XorRotr(num16, 55, num5);
					num5 -= num16;
					num8 = ThreefishEngine.XorRotr(num8, 49, num11);
					num11 -= num8;
					num4 = ThreefishEngine.XorRotr(num4, 18, num13);
					num13 -= num4;
					num6 = ThreefishEngine.XorRotr(num6, 23, num15);
					num15 -= num6;
					num2 = ThreefishEngine.XorRotr(num2, 52, num9);
					num9 -= num2;
					num2 = ThreefishEngine.XorRotr(num2, 24, num);
					num -= num2;
					num4 = ThreefishEngine.XorRotr(num4, 13, num3);
					num3 -= num4;
					num6 = ThreefishEngine.XorRotr(num6, 8, num5);
					num5 -= num6;
					num8 = ThreefishEngine.XorRotr(num8, 47, num7);
					num7 -= num8;
					num10 = ThreefishEngine.XorRotr(num10, 8, num9);
					num9 -= num10;
					num12 = ThreefishEngine.XorRotr(num12, 17, num11);
					num11 -= num12;
					num14 = ThreefishEngine.XorRotr(num14, 22, num13);
					num13 -= num14;
					num16 = ThreefishEngine.XorRotr(num16, 37, num15);
					num15 -= num16;
				}
				num -= kw[0];
				num2 -= kw[1];
				num3 -= kw[2];
				num4 -= kw[3];
				num5 -= kw[4];
				num6 -= kw[5];
				num7 -= kw[6];
				num8 -= kw[7];
				num9 -= kw[8];
				num10 -= kw[9];
				num11 -= kw[10];
				num12 -= kw[11];
				num13 -= kw[12];
				num14 -= kw[13] + t[0];
				num15 -= kw[14] + t[1];
				num16 -= kw[15];
				state[0] = num;
				state[1] = num2;
				state[2] = num3;
				state[3] = num4;
				state[4] = num5;
				state[5] = num6;
				state[6] = num7;
				state[7] = num8;
				state[8] = num9;
				state[9] = num10;
				state[10] = num11;
				state[11] = num12;
				state[12] = num13;
				state[13] = num14;
				state[14] = num15;
				state[15] = num16;
			}

			// Token: 0x04000D9E RID: 3486
			private const int ROTATION_0_0 = 24;

			// Token: 0x04000D9F RID: 3487
			private const int ROTATION_0_1 = 13;

			// Token: 0x04000DA0 RID: 3488
			private const int ROTATION_0_2 = 8;

			// Token: 0x04000DA1 RID: 3489
			private const int ROTATION_0_3 = 47;

			// Token: 0x04000DA2 RID: 3490
			private const int ROTATION_0_4 = 8;

			// Token: 0x04000DA3 RID: 3491
			private const int ROTATION_0_5 = 17;

			// Token: 0x04000DA4 RID: 3492
			private const int ROTATION_0_6 = 22;

			// Token: 0x04000DA5 RID: 3493
			private const int ROTATION_0_7 = 37;

			// Token: 0x04000DA6 RID: 3494
			private const int ROTATION_1_0 = 38;

			// Token: 0x04000DA7 RID: 3495
			private const int ROTATION_1_1 = 19;

			// Token: 0x04000DA8 RID: 3496
			private const int ROTATION_1_2 = 10;

			// Token: 0x04000DA9 RID: 3497
			private const int ROTATION_1_3 = 55;

			// Token: 0x04000DAA RID: 3498
			private const int ROTATION_1_4 = 49;

			// Token: 0x04000DAB RID: 3499
			private const int ROTATION_1_5 = 18;

			// Token: 0x04000DAC RID: 3500
			private const int ROTATION_1_6 = 23;

			// Token: 0x04000DAD RID: 3501
			private const int ROTATION_1_7 = 52;

			// Token: 0x04000DAE RID: 3502
			private const int ROTATION_2_0 = 33;

			// Token: 0x04000DAF RID: 3503
			private const int ROTATION_2_1 = 4;

			// Token: 0x04000DB0 RID: 3504
			private const int ROTATION_2_2 = 51;

			// Token: 0x04000DB1 RID: 3505
			private const int ROTATION_2_3 = 13;

			// Token: 0x04000DB2 RID: 3506
			private const int ROTATION_2_4 = 34;

			// Token: 0x04000DB3 RID: 3507
			private const int ROTATION_2_5 = 41;

			// Token: 0x04000DB4 RID: 3508
			private const int ROTATION_2_6 = 59;

			// Token: 0x04000DB5 RID: 3509
			private const int ROTATION_2_7 = 17;

			// Token: 0x04000DB6 RID: 3510
			private const int ROTATION_3_0 = 5;

			// Token: 0x04000DB7 RID: 3511
			private const int ROTATION_3_1 = 20;

			// Token: 0x04000DB8 RID: 3512
			private const int ROTATION_3_2 = 48;

			// Token: 0x04000DB9 RID: 3513
			private const int ROTATION_3_3 = 41;

			// Token: 0x04000DBA RID: 3514
			private const int ROTATION_3_4 = 47;

			// Token: 0x04000DBB RID: 3515
			private const int ROTATION_3_5 = 28;

			// Token: 0x04000DBC RID: 3516
			private const int ROTATION_3_6 = 16;

			// Token: 0x04000DBD RID: 3517
			private const int ROTATION_3_7 = 25;

			// Token: 0x04000DBE RID: 3518
			private const int ROTATION_4_0 = 41;

			// Token: 0x04000DBF RID: 3519
			private const int ROTATION_4_1 = 9;

			// Token: 0x04000DC0 RID: 3520
			private const int ROTATION_4_2 = 37;

			// Token: 0x04000DC1 RID: 3521
			private const int ROTATION_4_3 = 31;

			// Token: 0x04000DC2 RID: 3522
			private const int ROTATION_4_4 = 12;

			// Token: 0x04000DC3 RID: 3523
			private const int ROTATION_4_5 = 47;

			// Token: 0x04000DC4 RID: 3524
			private const int ROTATION_4_6 = 44;

			// Token: 0x04000DC5 RID: 3525
			private const int ROTATION_4_7 = 30;

			// Token: 0x04000DC6 RID: 3526
			private const int ROTATION_5_0 = 16;

			// Token: 0x04000DC7 RID: 3527
			private const int ROTATION_5_1 = 34;

			// Token: 0x04000DC8 RID: 3528
			private const int ROTATION_5_2 = 56;

			// Token: 0x04000DC9 RID: 3529
			private const int ROTATION_5_3 = 51;

			// Token: 0x04000DCA RID: 3530
			private const int ROTATION_5_4 = 4;

			// Token: 0x04000DCB RID: 3531
			private const int ROTATION_5_5 = 53;

			// Token: 0x04000DCC RID: 3532
			private const int ROTATION_5_6 = 42;

			// Token: 0x04000DCD RID: 3533
			private const int ROTATION_5_7 = 41;

			// Token: 0x04000DCE RID: 3534
			private const int ROTATION_6_0 = 31;

			// Token: 0x04000DCF RID: 3535
			private const int ROTATION_6_1 = 44;

			// Token: 0x04000DD0 RID: 3536
			private const int ROTATION_6_2 = 47;

			// Token: 0x04000DD1 RID: 3537
			private const int ROTATION_6_3 = 46;

			// Token: 0x04000DD2 RID: 3538
			private const int ROTATION_6_4 = 19;

			// Token: 0x04000DD3 RID: 3539
			private const int ROTATION_6_5 = 42;

			// Token: 0x04000DD4 RID: 3540
			private const int ROTATION_6_6 = 44;

			// Token: 0x04000DD5 RID: 3541
			private const int ROTATION_6_7 = 25;

			// Token: 0x04000DD6 RID: 3542
			private const int ROTATION_7_0 = 9;

			// Token: 0x04000DD7 RID: 3543
			private const int ROTATION_7_1 = 48;

			// Token: 0x04000DD8 RID: 3544
			private const int ROTATION_7_2 = 35;

			// Token: 0x04000DD9 RID: 3545
			private const int ROTATION_7_3 = 52;

			// Token: 0x04000DDA RID: 3546
			private const int ROTATION_7_4 = 23;

			// Token: 0x04000DDB RID: 3547
			private const int ROTATION_7_5 = 31;

			// Token: 0x04000DDC RID: 3548
			private const int ROTATION_7_6 = 37;

			// Token: 0x04000DDD RID: 3549
			private const int ROTATION_7_7 = 20;
		}
	}
}
