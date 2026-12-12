using System;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x020003EF RID: 1007
	internal class X931Rng
	{
		// Token: 0x06001ACD RID: 6861 RVA: 0x000922A4 File Offset: 0x000912A4
		internal X931Rng(IBlockCipher engine, byte[] dateTimeVector, IEntropySource entropySource)
		{
			this.mEngine = engine;
			this.mEntropySource = entropySource;
			this.mDT = new byte[engine.GetBlockSize()];
			Array.Copy(dateTimeVector, 0, this.mDT, 0, this.mDT.Length);
			this.mI = new byte[engine.GetBlockSize()];
			this.mR = new byte[engine.GetBlockSize()];
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x00092318 File Offset: 0x00091318
		internal int Generate(byte[] output, bool predictionResistant)
		{
			if (this.mR.Length == 8)
			{
				if (this.mReseedCounter > 32768L)
				{
					return -1;
				}
				if (X931Rng.IsTooLarge(output, 512))
				{
					throw new ArgumentException("Number of bits per request limited to " + 4096, "output");
				}
			}
			else
			{
				if (this.mReseedCounter > 8388608L)
				{
					return -1;
				}
				if (X931Rng.IsTooLarge(output, 32768))
				{
					throw new ArgumentException("Number of bits per request limited to " + 262144, "output");
				}
			}
			if (predictionResistant || this.mV == null)
			{
				this.mV = this.mEntropySource.GetEntropy();
				if (this.mV.Length != this.mEngine.GetBlockSize())
				{
					throw new InvalidOperationException("Insufficient entropy returned");
				}
			}
			int num = output.Length / this.mR.Length;
			for (int i = 0; i < num; i++)
			{
				this.mEngine.ProcessBlock(this.mDT, 0, this.mI, 0);
				this.Process(this.mR, this.mI, this.mV);
				this.Process(this.mV, this.mR, this.mI);
				Array.Copy(this.mR, 0, output, i * this.mR.Length, this.mR.Length);
				this.Increment(this.mDT);
			}
			int num2 = output.Length - num * this.mR.Length;
			if (num2 > 0)
			{
				this.mEngine.ProcessBlock(this.mDT, 0, this.mI, 0);
				this.Process(this.mR, this.mI, this.mV);
				this.Process(this.mV, this.mR, this.mI);
				Array.Copy(this.mR, 0, output, num * this.mR.Length, num2);
				this.Increment(this.mDT);
			}
			this.mReseedCounter += 1L;
			return output.Length;
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x00092508 File Offset: 0x00091508
		internal void Reseed()
		{
			this.mV = this.mEntropySource.GetEntropy();
			if (this.mV.Length != this.mEngine.GetBlockSize())
			{
				throw new InvalidOperationException("Insufficient entropy returned");
			}
			this.mReseedCounter = 1L;
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06001AD0 RID: 6864 RVA: 0x00092550 File Offset: 0x00091550
		internal IEntropySource EntropySource
		{
			get
			{
				return this.mEntropySource;
			}
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x00092564 File Offset: 0x00091564
		private void Process(byte[] res, byte[] a, byte[] b)
		{
			for (int num = 0; num != res.Length; num++)
			{
				res[num] = a[num] ^ b[num];
			}
			this.mEngine.ProcessBlock(res, 0, res, 0);
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x0009259C File Offset: 0x0009159C
		private void Increment(byte[] val)
		{
			for (int i = val.Length - 1; i >= 0; i--)
			{
				IntPtr intPtr;
				if ((val[(int)(intPtr = (IntPtr)i)] = val[(int)intPtr] + 1) != 0)
				{
					return;
				}
			}
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x000925CC File Offset: 0x000915CC
		private static bool IsTooLarge(byte[] bytes, int maxBytes)
		{
			return bytes != null && bytes.Length > maxBytes;
		}

		// Token: 0x04001042 RID: 4162
		private const long BLOCK64_RESEED_MAX = 32768L;

		// Token: 0x04001043 RID: 4163
		private const long BLOCK128_RESEED_MAX = 8388608L;

		// Token: 0x04001044 RID: 4164
		private const int BLOCK64_MAX_BITS_REQUEST = 4096;

		// Token: 0x04001045 RID: 4165
		private const int BLOCK128_MAX_BITS_REQUEST = 262144;

		// Token: 0x04001046 RID: 4166
		private readonly IBlockCipher mEngine;

		// Token: 0x04001047 RID: 4167
		private readonly IEntropySource mEntropySource;

		// Token: 0x04001048 RID: 4168
		private readonly byte[] mDT;

		// Token: 0x04001049 RID: 4169
		private readonly byte[] mI;

		// Token: 0x0400104A RID: 4170
		private readonly byte[] mR;

		// Token: 0x0400104B RID: 4171
		private byte[] mV;

		// Token: 0x0400104C RID: 4172
		private long mReseedCounter = 1L;
	}
}
