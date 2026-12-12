using System;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020002BE RID: 702
	public class Gost3411Digest : IDigest, IMemoable
	{
		// Token: 0x0600112D RID: 4397 RVA: 0x00045588 File Offset: 0x00044588
		private static byte[][] MakeC()
		{
			byte[][] array = new byte[4][];
			for (int i = 0; i < 4; i++)
			{
				array[i] = new byte[32];
			}
			return array;
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x000455B4 File Offset: 0x000445B4
		public Gost3411Digest()
		{
			this.sBox = Gost28147Engine.GetSBox("D-A");
			this.cipher.Init(true, new ParametersWithSBox(null, this.sBox));
			this.Reset();
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x000456B4 File Offset: 0x000446B4
		public Gost3411Digest(byte[] sBoxParam)
		{
			this.sBox = Arrays.Clone(sBoxParam);
			this.cipher.Init(true, new ParametersWithSBox(null, this.sBox));
			this.Reset();
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x000457B0 File Offset: 0x000447B0
		public Gost3411Digest(Gost3411Digest t)
		{
			this.Reset(t);
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x00045888 File Offset: 0x00044888
		public string AlgorithmName
		{
			get
			{
				return "Gost3411";
			}
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x0004589C File Offset: 0x0004489C
		public int GetDigestSize()
		{
			return 32;
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x000458AC File Offset: 0x000448AC
		public void Update(byte input)
		{
			this.xBuf[this.xBufOff++] = input;
			if (this.xBufOff == this.xBuf.Length)
			{
				this.sumByteArray(this.xBuf);
				this.processBlock(this.xBuf, 0);
				this.xBufOff = 0;
			}
			this.byteCount += 1UL;
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x00045914 File Offset: 0x00044914
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			while (this.xBufOff != 0)
			{
				if (length <= 0)
				{
					break;
				}
				this.Update(input[inOff]);
				inOff++;
				length--;
			}
			while (length > this.xBuf.Length)
			{
				Array.Copy(input, inOff, this.xBuf, 0, this.xBuf.Length);
				this.sumByteArray(this.xBuf);
				this.processBlock(this.xBuf, 0);
				inOff += this.xBuf.Length;
				length -= this.xBuf.Length;
				this.byteCount += (ulong)this.xBuf.Length;
			}
			while (length > 0)
			{
				this.Update(input[inOff]);
				inOff++;
				length--;
			}
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x000459C8 File Offset: 0x000449C8
		private byte[] P(byte[] input)
		{
			int num = 0;
			for (int i = 0; i < 8; i++)
			{
				this.K[num++] = input[i];
				this.K[num++] = input[8 + i];
				this.K[num++] = input[16 + i];
				this.K[num++] = input[24 + i];
			}
			return this.K;
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x00045A30 File Offset: 0x00044A30
		private byte[] A(byte[] input)
		{
			for (int i = 0; i < 8; i++)
			{
				this.a[i] = input[i] ^ input[i + 8];
			}
			Array.Copy(input, 8, input, 0, 24);
			Array.Copy(this.a, 0, input, 24, 8);
			return input;
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x00045A78 File Offset: 0x00044A78
		private void E(byte[] key, byte[] s, int sOff, byte[] input, int inOff)
		{
			this.cipher.Init(true, new KeyParameter(key));
			this.cipher.ProcessBlock(input, inOff, s, sOff);
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x00045AAC File Offset: 0x00044AAC
		private void fw(byte[] input)
		{
			Gost3411Digest.cpyBytesToShort(input, this.wS);
			this.w_S[15] = this.wS[0] ^ this.wS[1] ^ this.wS[2] ^ this.wS[3] ^ this.wS[12] ^ this.wS[15];
			Array.Copy(this.wS, 1, this.w_S, 0, 15);
			Gost3411Digest.cpyShortToBytes(this.w_S, input);
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x00045B28 File Offset: 0x00044B28
		private void processBlock(byte[] input, int inOff)
		{
			Array.Copy(input, inOff, this.M, 0, 32);
			this.H.CopyTo(this.U, 0);
			this.M.CopyTo(this.V, 0);
			for (int i = 0; i < 32; i++)
			{
				this.W[i] = this.U[i] ^ this.V[i];
			}
			this.E(this.P(this.W), this.S, 0, this.H, 0);
			for (int j = 1; j < 4; j++)
			{
				byte[] array = this.A(this.U);
				for (int k = 0; k < 32; k++)
				{
					this.U[k] = array[k] ^ this.C[j][k];
				}
				this.V = this.A(this.A(this.V));
				for (int l = 0; l < 32; l++)
				{
					this.W[l] = this.U[l] ^ this.V[l];
				}
				this.E(this.P(this.W), this.S, j * 8, this.H, j * 8);
			}
			for (int m = 0; m < 12; m++)
			{
				this.fw(this.S);
			}
			for (int n = 0; n < 32; n++)
			{
				this.S[n] = this.S[n] ^ this.M[n];
			}
			this.fw(this.S);
			for (int num = 0; num < 32; num++)
			{
				this.S[num] = this.H[num] ^ this.S[num];
			}
			for (int num2 = 0; num2 < 61; num2++)
			{
				this.fw(this.S);
			}
			Array.Copy(this.S, 0, this.H, 0, this.H.Length);
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x00045D1C File Offset: 0x00044D1C
		private void finish()
		{
			ulong num = this.byteCount * 8UL;
			Pack.UInt64_To_LE(num, this.L);
			while (this.xBufOff != 0)
			{
				this.Update(0);
			}
			this.processBlock(this.L, 0);
			this.processBlock(this.Sum, 0);
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x00045D6C File Offset: 0x00044D6C
		public int DoFinal(byte[] output, int outOff)
		{
			this.finish();
			this.H.CopyTo(output, outOff);
			this.Reset();
			return 32;
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x00045D94 File Offset: 0x00044D94
		public void Reset()
		{
			this.byteCount = 0UL;
			this.xBufOff = 0;
			Array.Clear(this.H, 0, this.H.Length);
			Array.Clear(this.L, 0, this.L.Length);
			Array.Clear(this.M, 0, this.M.Length);
			Array.Clear(this.C[1], 0, this.C[1].Length);
			Array.Clear(this.C[3], 0, this.C[3].Length);
			Array.Clear(this.Sum, 0, this.Sum.Length);
			Array.Clear(this.xBuf, 0, this.xBuf.Length);
			Gost3411Digest.C2.CopyTo(this.C[2], 0);
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x00045E58 File Offset: 0x00044E58
		private void sumByteArray(byte[] input)
		{
			int num = 0;
			for (int num2 = 0; num2 != this.Sum.Length; num2++)
			{
				int num3 = (int)((this.Sum[num2] & byte.MaxValue) + (input[num2] & byte.MaxValue)) + num;
				this.Sum[num2] = (byte)num3;
				num = num3 >> 8;
			}
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x00045EA4 File Offset: 0x00044EA4
		private static void cpyBytesToShort(byte[] S, short[] wS)
		{
			for (int i = 0; i < S.Length / 2; i++)
			{
				wS[i] = (short)((((int)S[i * 2 + 1] << 8) & 65280) | (int)(S[i * 2] & byte.MaxValue));
			}
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x00045EE0 File Offset: 0x00044EE0
		private static void cpyShortToBytes(short[] wS, byte[] S)
		{
			for (int i = 0; i < S.Length / 2; i++)
			{
				S[i * 2 + 1] = (byte)(wS[i] >> 8);
				S[i * 2] = (byte)wS[i];
			}
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x00045F14 File Offset: 0x00044F14
		public int GetByteLength()
		{
			return 32;
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x00045F24 File Offset: 0x00044F24
		public IMemoable Copy()
		{
			return new Gost3411Digest(this);
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x00045F38 File Offset: 0x00044F38
		public void Reset(IMemoable other)
		{
			Gost3411Digest gost3411Digest = (Gost3411Digest)other;
			this.sBox = gost3411Digest.sBox;
			this.cipher.Init(true, new ParametersWithSBox(null, this.sBox));
			this.Reset();
			Array.Copy(gost3411Digest.H, 0, this.H, 0, gost3411Digest.H.Length);
			Array.Copy(gost3411Digest.L, 0, this.L, 0, gost3411Digest.L.Length);
			Array.Copy(gost3411Digest.M, 0, this.M, 0, gost3411Digest.M.Length);
			Array.Copy(gost3411Digest.Sum, 0, this.Sum, 0, gost3411Digest.Sum.Length);
			Array.Copy(gost3411Digest.C[1], 0, this.C[1], 0, gost3411Digest.C[1].Length);
			Array.Copy(gost3411Digest.C[2], 0, this.C[2], 0, gost3411Digest.C[2].Length);
			Array.Copy(gost3411Digest.C[3], 0, this.C[3], 0, gost3411Digest.C[3].Length);
			Array.Copy(gost3411Digest.xBuf, 0, this.xBuf, 0, gost3411Digest.xBuf.Length);
			this.xBufOff = gost3411Digest.xBufOff;
			this.byteCount = gost3411Digest.byteCount;
		}

		// Token: 0x04000AB6 RID: 2742
		private const int DIGEST_LENGTH = 32;

		// Token: 0x04000AB7 RID: 2743
		private byte[] H = new byte[32];

		// Token: 0x04000AB8 RID: 2744
		private byte[] L = new byte[32];

		// Token: 0x04000AB9 RID: 2745
		private byte[] M = new byte[32];

		// Token: 0x04000ABA RID: 2746
		private byte[] Sum = new byte[32];

		// Token: 0x04000ABB RID: 2747
		private byte[][] C = Gost3411Digest.MakeC();

		// Token: 0x04000ABC RID: 2748
		private byte[] xBuf = new byte[32];

		// Token: 0x04000ABD RID: 2749
		private int xBufOff;

		// Token: 0x04000ABE RID: 2750
		private ulong byteCount;

		// Token: 0x04000ABF RID: 2751
		private readonly IBlockCipher cipher = new Gost28147Engine();

		// Token: 0x04000AC0 RID: 2752
		private byte[] sBox;

		// Token: 0x04000AC1 RID: 2753
		private byte[] K = new byte[32];

		// Token: 0x04000AC2 RID: 2754
		private byte[] a = new byte[8];

		// Token: 0x04000AC3 RID: 2755
		internal short[] wS = new short[16];

		// Token: 0x04000AC4 RID: 2756
		internal short[] w_S = new short[16];

		// Token: 0x04000AC5 RID: 2757
		internal byte[] S = new byte[32];

		// Token: 0x04000AC6 RID: 2758
		internal byte[] U = new byte[32];

		// Token: 0x04000AC7 RID: 2759
		internal byte[] V = new byte[32];

		// Token: 0x04000AC8 RID: 2760
		internal byte[] W = new byte[32];

		// Token: 0x04000AC9 RID: 2761
		private static readonly byte[] C2 = new byte[]
		{
			0, byte.MaxValue, 0, byte.MaxValue, 0, byte.MaxValue, 0, byte.MaxValue, byte.MaxValue, 0,
			byte.MaxValue, 0, byte.MaxValue, 0, byte.MaxValue, 0, 0, byte.MaxValue, byte.MaxValue, 0,
			byte.MaxValue, 0, 0, byte.MaxValue, byte.MaxValue, 0, 0, 0, byte.MaxValue, byte.MaxValue,
			0, byte.MaxValue
		};
	}
}
