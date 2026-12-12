using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020002BF RID: 703
	public class KeccakDigest : IDigest, IMemoable
	{
		// Token: 0x06001144 RID: 4420 RVA: 0x000460BC File Offset: 0x000450BC
		private static ulong[] KeccakInitializeRoundConstants()
		{
			ulong[] array = new ulong[24];
			byte b = 1;
			for (int i = 0; i < 24; i++)
			{
				array[i] = 0UL;
				for (int j = 0; j < 7; j++)
				{
					int num = (1 << j) - 1;
					bool flag = (b & 1) != 0;
					if (flag)
					{
						ulong[] array2;
						IntPtr intPtr;
						(array2 = array)[(int)(intPtr = (IntPtr)i)] = array2[(int)intPtr] ^ (1UL << num);
					}
					bool flag2 = (b & 128) != 0;
					b = (byte)(b << 1);
					if (flag2)
					{
						b ^= 113;
					}
				}
			}
			return array;
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x00046140 File Offset: 0x00045140
		private static int[] KeccakInitializeRhoOffsets()
		{
			int[] array = new int[25];
			int num = 0;
			array[0] = num;
			int num2 = 1;
			int num3 = 0;
			for (int i = 1; i < 25; i++)
			{
				num = (num + i) & 63;
				array[num2 % 5 + 5 * (num3 % 5)] = num;
				int num4 = num3 % 5;
				int num5 = (2 * num2 + 3 * num3) % 5;
				num2 = num4;
				num3 = num5;
			}
			return array;
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0004619C File Offset: 0x0004519C
		private void ClearDataQueueSection(int off, int len)
		{
			for (int num = off; num != off + len; num++)
			{
				this.dataQueue[num] = 0;
			}
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x000461C0 File Offset: 0x000451C0
		public KeccakDigest()
			: this(288)
		{
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x000461D8 File Offset: 0x000451D8
		public KeccakDigest(int bitLength)
		{
			this.state = new byte[200];
			this.dataQueue = new byte[192];
			this.C = new ulong[5];
			this.tempA = new ulong[25];
			this.chiC = new ulong[5];
			base..ctor();
			this.Init(bitLength);
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x00046238 File Offset: 0x00045238
		public KeccakDigest(KeccakDigest source)
		{
			this.state = new byte[200];
			this.dataQueue = new byte[192];
			this.C = new ulong[5];
			this.tempA = new ulong[25];
			this.chiC = new ulong[5];
			base..ctor();
			this.CopyIn(source);
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x00046298 File Offset: 0x00045298
		private void CopyIn(KeccakDigest source)
		{
			Array.Copy(source.state, 0, this.state, 0, source.state.Length);
			Array.Copy(source.dataQueue, 0, this.dataQueue, 0, source.dataQueue.Length);
			this.rate = source.rate;
			this.bitsInQueue = source.bitsInQueue;
			this.fixedOutputLength = source.fixedOutputLength;
			this.squeezing = source.squeezing;
			this.bitsAvailableForSqueezing = source.bitsAvailableForSqueezing;
			this.chunk = Arrays.Clone(source.chunk);
			this.oneByte = Arrays.Clone(source.oneByte);
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x0004633C File Offset: 0x0004533C
		public virtual string AlgorithmName
		{
			get
			{
				return "Keccak-" + this.fixedOutputLength;
			}
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x00046360 File Offset: 0x00045360
		public virtual int GetDigestSize()
		{
			return this.fixedOutputLength / 8;
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x00046378 File Offset: 0x00045378
		public virtual void Update(byte input)
		{
			this.oneByte[0] = input;
			this.Absorb(this.oneByte, 0, 8L);
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x000463A0 File Offset: 0x000453A0
		public virtual void BlockUpdate(byte[] input, int inOff, int len)
		{
			this.Absorb(input, inOff, (long)len * 8L);
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x000463BC File Offset: 0x000453BC
		public virtual int DoFinal(byte[] output, int outOff)
		{
			this.Squeeze(output, outOff, (long)this.fixedOutputLength);
			this.Reset();
			return this.GetDigestSize();
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x000463E4 File Offset: 0x000453E4
		protected virtual int DoFinal(byte[] output, int outOff, byte partialByte, int partialBits)
		{
			if (partialBits > 0)
			{
				this.oneByte[0] = partialByte;
				this.Absorb(this.oneByte, 0, (long)partialBits);
			}
			this.Squeeze(output, outOff, (long)this.fixedOutputLength);
			this.Reset();
			return this.GetDigestSize();
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x0004642C File Offset: 0x0004542C
		public virtual void Reset()
		{
			this.Init(this.fixedOutputLength);
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x00046448 File Offset: 0x00045448
		public virtual int GetByteLength()
		{
			return this.rate / 8;
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x00046460 File Offset: 0x00045460
		private void Init(int bitLength)
		{
			if (bitLength <= 256)
			{
				if (bitLength == 128)
				{
					this.InitSponge(1344, 256);
					return;
				}
				if (bitLength == 224)
				{
					this.InitSponge(1152, 448);
					return;
				}
				if (bitLength == 256)
				{
					this.InitSponge(1088, 512);
					return;
				}
			}
			else
			{
				if (bitLength == 288)
				{
					this.InitSponge(1024, 576);
					return;
				}
				if (bitLength == 384)
				{
					this.InitSponge(832, 768);
					return;
				}
				if (bitLength == 512)
				{
					this.InitSponge(576, 1024);
					return;
				}
			}
			throw new ArgumentException("must be one of 128, 224, 256, 288, 384, or 512.", "bitLength");
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x00046524 File Offset: 0x00045524
		private void InitSponge(int rate, int capacity)
		{
			if (rate + capacity != 1600)
			{
				throw new InvalidOperationException("rate + capacity != 1600");
			}
			if (rate <= 0 || rate >= 1600 || rate % 64 != 0)
			{
				throw new InvalidOperationException("invalid rate value");
			}
			this.rate = rate;
			this.fixedOutputLength = 0;
			Arrays.Fill(this.state, 0);
			Arrays.Fill(this.dataQueue, 0);
			this.bitsInQueue = 0;
			this.squeezing = false;
			this.bitsAvailableForSqueezing = 0;
			this.fixedOutputLength = capacity / 2;
			this.chunk = new byte[rate / 8];
			this.oneByte = new byte[1];
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x000465C4 File Offset: 0x000455C4
		private void AbsorbQueue()
		{
			this.KeccakAbsorb(this.state, this.dataQueue, this.rate / 8);
			this.bitsInQueue = 0;
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x000465F4 File Offset: 0x000455F4
		protected virtual void Absorb(byte[] data, int off, long databitlen)
		{
			if (this.bitsInQueue % 8 != 0)
			{
				throw new InvalidOperationException("attempt to absorb with odd length queue.");
			}
			if (this.squeezing)
			{
				throw new InvalidOperationException("attempt to absorb while squeezing.");
			}
			long num = 0L;
			while (num < databitlen)
			{
				if (this.bitsInQueue == 0 && databitlen >= (long)this.rate && num <= databitlen - (long)this.rate)
				{
					long num2 = (databitlen - num) / (long)this.rate;
					for (long num3 = 0L; num3 < num2; num3 += 1L)
					{
						Array.Copy(data, (int)((long)off + num / 8L + num3 * (long)this.chunk.Length), this.chunk, 0, this.chunk.Length);
						this.KeccakAbsorb(this.state, this.chunk, this.chunk.Length);
					}
					num += num2 * (long)this.rate;
				}
				else
				{
					int num4 = (int)(databitlen - num);
					if (num4 + this.bitsInQueue > this.rate)
					{
						num4 = this.rate - this.bitsInQueue;
					}
					int num5 = num4 % 8;
					num4 -= num5;
					Array.Copy(data, off + (int)(num / 8L), this.dataQueue, this.bitsInQueue / 8, num4 / 8);
					this.bitsInQueue += num4;
					num += (long)num4;
					if (this.bitsInQueue == this.rate)
					{
						this.AbsorbQueue();
					}
					if (num5 > 0)
					{
						int num6 = (1 << num5) - 1;
						this.dataQueue[this.bitsInQueue / 8] = (byte)((int)data[off + (int)(num / 8L)] & num6);
						this.bitsInQueue += num5;
						num += (long)num5;
					}
				}
			}
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0004677C File Offset: 0x0004577C
		private void PadAndSwitchToSqueezingPhase()
		{
			byte[] array;
			IntPtr intPtr;
			if (this.bitsInQueue + 1 == this.rate)
			{
				(array = this.dataQueue)[(int)(intPtr = (IntPtr)(this.bitsInQueue / 8))] = array[(int)intPtr] | (byte)(1 << this.bitsInQueue % 8);
				this.AbsorbQueue();
				this.ClearDataQueueSection(0, this.rate / 8);
			}
			else
			{
				this.ClearDataQueueSection((this.bitsInQueue + 7) / 8, this.rate / 8 - (this.bitsInQueue + 7) / 8);
				(array = this.dataQueue)[(int)(intPtr = (IntPtr)(this.bitsInQueue / 8))] = array[(int)intPtr] | (byte)(1 << this.bitsInQueue % 8);
			}
			(array = this.dataQueue)[(int)(intPtr = (IntPtr)((this.rate - 1) / 8))] = array[(int)intPtr] | (byte)(1 << (this.rate - 1) % 8);
			this.AbsorbQueue();
			if (this.rate == 1024)
			{
				this.KeccakExtract1024bits(this.state, this.dataQueue);
				this.bitsAvailableForSqueezing = 1024;
			}
			else
			{
				this.KeccakExtract(this.state, this.dataQueue, this.rate / 64);
				this.bitsAvailableForSqueezing = this.rate;
			}
			this.squeezing = true;
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x000468AC File Offset: 0x000458AC
		protected virtual void Squeeze(byte[] output, int offset, long outputLength)
		{
			if (!this.squeezing)
			{
				this.PadAndSwitchToSqueezingPhase();
			}
			if (outputLength % 8L != 0L)
			{
				throw new InvalidOperationException("outputLength not a multiple of 8");
			}
			int num2;
			for (long num = 0L; num < outputLength; num += (long)num2)
			{
				if (this.bitsAvailableForSqueezing == 0)
				{
					this.KeccakPermutation(this.state);
					if (this.rate == 1024)
					{
						this.KeccakExtract1024bits(this.state, this.dataQueue);
						this.bitsAvailableForSqueezing = 1024;
					}
					else
					{
						this.KeccakExtract(this.state, this.dataQueue, this.rate / 64);
						this.bitsAvailableForSqueezing = this.rate;
					}
				}
				num2 = this.bitsAvailableForSqueezing;
				if ((long)num2 > outputLength - num)
				{
					num2 = (int)(outputLength - num);
				}
				Array.Copy(this.dataQueue, (this.rate - this.bitsAvailableForSqueezing) / 8, output, offset + (int)(num / 8L), num2 / 8);
				this.bitsAvailableForSqueezing -= num2;
			}
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x0004699C File Offset: 0x0004599C
		private static void FromBytesToWords(ulong[] stateAsWords, byte[] state)
		{
			for (int i = 0; i < 25; i++)
			{
				stateAsWords[i] = 0UL;
				int num = i * 8;
				for (int j = 0; j < 8; j++)
				{
					IntPtr intPtr;
					stateAsWords[(int)(intPtr = (IntPtr)i)] = stateAsWords[(int)intPtr] | (((ulong)state[num + j] & 255UL) << 8 * j);
				}
			}
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x000469EC File Offset: 0x000459EC
		private static void FromWordsToBytes(byte[] state, ulong[] stateAsWords)
		{
			for (int i = 0; i < 25; i++)
			{
				int num = i * 8;
				for (int j = 0; j < 8; j++)
				{
					state[num + j] = (byte)(stateAsWords[i] >> 8 * j);
				}
			}
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x00046A28 File Offset: 0x00045A28
		private void KeccakPermutation(byte[] state)
		{
			ulong[] array = new ulong[state.Length / 8];
			KeccakDigest.FromBytesToWords(array, state);
			this.KeccakPermutationOnWords(array);
			KeccakDigest.FromWordsToBytes(state, array);
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x00046A58 File Offset: 0x00045A58
		private void KeccakPermutationAfterXor(byte[] state, byte[] data, int dataLengthInBytes)
		{
			for (int i = 0; i < dataLengthInBytes; i++)
			{
				IntPtr intPtr;
				state[(int)(intPtr = (IntPtr)i)] = state[(int)intPtr] ^ data[i];
			}
			this.KeccakPermutation(state);
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x00046A88 File Offset: 0x00045A88
		private void KeccakPermutationOnWords(ulong[] state)
		{
			for (int i = 0; i < 24; i++)
			{
				this.Theta(state);
				this.Rho(state);
				this.Pi(state);
				this.Chi(state);
				KeccakDigest.Iota(state, i);
			}
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x00046AC8 File Offset: 0x00045AC8
		private void Theta(ulong[] A)
		{
			for (int i = 0; i < 5; i++)
			{
				this.C[i] = 0UL;
				for (int j = 0; j < 5; j++)
				{
					ulong[] c;
					IntPtr intPtr;
					(c = this.C)[(int)(intPtr = (IntPtr)i)] = c[(int)intPtr] ^ A[i + 5 * j];
				}
			}
			for (int k = 0; k < 5; k++)
			{
				ulong num = (this.C[(k + 1) % 5] << 1) ^ (this.C[(k + 1) % 5] >> 63) ^ this.C[(k + 4) % 5];
				for (int l = 0; l < 5; l++)
				{
					IntPtr intPtr;
					A[(int)(intPtr = (IntPtr)(k + 5 * l))] = A[(int)intPtr] ^ num;
				}
			}
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x00046B70 File Offset: 0x00045B70
		private void Rho(ulong[] A)
		{
			for (int i = 0; i < 5; i++)
			{
				for (int j = 0; j < 5; j++)
				{
					int num = i + 5 * j;
					A[num] = ((KeccakDigest.KeccakRhoOffsets[num] != 0) ? ((A[num] << KeccakDigest.KeccakRhoOffsets[num]) ^ (A[num] >> 64 - KeccakDigest.KeccakRhoOffsets[num])) : A[num]);
				}
			}
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x00046BCC File Offset: 0x00045BCC
		private void Pi(ulong[] A)
		{
			Array.Copy(A, 0, this.tempA, 0, this.tempA.Length);
			for (int i = 0; i < 5; i++)
			{
				for (int j = 0; j < 5; j++)
				{
					A[j + 5 * ((2 * i + 3 * j) % 5)] = this.tempA[i + 5 * j];
				}
			}
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x00046C24 File Offset: 0x00045C24
		private void Chi(ulong[] A)
		{
			for (int i = 0; i < 5; i++)
			{
				for (int j = 0; j < 5; j++)
				{
					this.chiC[j] = A[j + 5 * i] ^ (~A[(j + 1) % 5 + 5 * i] & A[(j + 2) % 5 + 5 * i]);
				}
				for (int k = 0; k < 5; k++)
				{
					A[k + 5 * i] = this.chiC[k];
				}
			}
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x00046C8C File Offset: 0x00045C8C
		private static void Iota(ulong[] A, int indexRound)
		{
			A[0] = A[0] ^ KeccakDigest.KeccakRoundConstants[indexRound];
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x00046CAC File Offset: 0x00045CAC
		private void KeccakAbsorb(byte[] byteState, byte[] data, int dataInBytes)
		{
			this.KeccakPermutationAfterXor(byteState, data, dataInBytes);
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x00046CC4 File Offset: 0x00045CC4
		private void KeccakExtract1024bits(byte[] byteState, byte[] data)
		{
			Array.Copy(byteState, 0, data, 0, 128);
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x00046CE0 File Offset: 0x00045CE0
		private void KeccakExtract(byte[] byteState, byte[] data, int laneCount)
		{
			Array.Copy(byteState, 0, data, 0, laneCount * 8);
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x00046CFC File Offset: 0x00045CFC
		public virtual IMemoable Copy()
		{
			return new KeccakDigest(this);
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x00046D10 File Offset: 0x00045D10
		public virtual void Reset(IMemoable other)
		{
			KeccakDigest keccakDigest = (KeccakDigest)other;
			this.CopyIn(keccakDigest);
		}

		// Token: 0x04000ACA RID: 2762
		private static readonly ulong[] KeccakRoundConstants = KeccakDigest.KeccakInitializeRoundConstants();

		// Token: 0x04000ACB RID: 2763
		private static readonly int[] KeccakRhoOffsets = KeccakDigest.KeccakInitializeRhoOffsets();

		// Token: 0x04000ACC RID: 2764
		protected byte[] state;

		// Token: 0x04000ACD RID: 2765
		protected byte[] dataQueue;

		// Token: 0x04000ACE RID: 2766
		protected int rate;

		// Token: 0x04000ACF RID: 2767
		protected int bitsInQueue;

		// Token: 0x04000AD0 RID: 2768
		protected int fixedOutputLength;

		// Token: 0x04000AD1 RID: 2769
		protected bool squeezing;

		// Token: 0x04000AD2 RID: 2770
		protected int bitsAvailableForSqueezing;

		// Token: 0x04000AD3 RID: 2771
		protected byte[] chunk;

		// Token: 0x04000AD4 RID: 2772
		protected byte[] oneByte;

		// Token: 0x04000AD5 RID: 2773
		private ulong[] C;

		// Token: 0x04000AD6 RID: 2774
		private ulong[] tempA;

		// Token: 0x04000AD7 RID: 2775
		private ulong[] chiC;
	}
}
