using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x0200030F RID: 783
	public class Salsa20Engine : IStreamCipher
	{
		// Token: 0x0600143A RID: 5178 RVA: 0x00069A60 File Offset: 0x00068A60
		public Salsa20Engine()
			: this(Salsa20Engine.DEFAULT_ROUNDS)
		{
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x00069A78 File Offset: 0x00068A78
		public Salsa20Engine(int rounds)
		{
			if (rounds <= 0 || (rounds & 1) != 0)
			{
				throw new ArgumentException("'rounds' must be a positive, even number");
			}
			this.rounds = rounds;
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x00069ADC File Offset: 0x00068ADC
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			ParametersWithIV parametersWithIV = parameters as ParametersWithIV;
			if (parametersWithIV == null)
			{
				throw new ArgumentException(this.AlgorithmName + " Init requires an IV", "parameters");
			}
			byte[] iv = parametersWithIV.GetIV();
			if (iv == null || iv.Length != this.NonceSize)
			{
				throw new ArgumentException(string.Concat(new object[] { this.AlgorithmName, " requires exactly ", this.NonceSize, " bytes of IV" }));
			}
			KeyParameter keyParameter = parametersWithIV.Parameters as KeyParameter;
			if (keyParameter == null)
			{
				throw new ArgumentException(this.AlgorithmName + " Init requires a key", "parameters");
			}
			this.SetKey(keyParameter.GetKey(), iv);
			this.Reset();
			this.initialised = true;
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x0600143D RID: 5181 RVA: 0x00069BA4 File Offset: 0x00068BA4
		protected virtual int NonceSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x0600143E RID: 5182 RVA: 0x00069BB4 File Offset: 0x00068BB4
		public virtual string AlgorithmName
		{
			get
			{
				string text = "Salsa20";
				if (this.rounds != Salsa20Engine.DEFAULT_ROUNDS)
				{
					text = text + "/" + this.rounds;
				}
				return text;
			}
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x00069BEC File Offset: 0x00068BEC
		public virtual byte ReturnByte(byte input)
		{
			if (this.LimitExceeded())
			{
				throw new MaxBytesExceededException("2^70 byte limit per IV; Change IV");
			}
			if (this.index == 0)
			{
				this.GenerateKeyStream(this.keyStream);
				this.AdvanceCounter();
			}
			byte b = this.keyStream[this.index] ^ input;
			this.index = (this.index + 1) & 63;
			return b;
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x00069C4C File Offset: 0x00068C4C
		protected virtual void AdvanceCounter()
		{
			uint[] array;
			if (((array = this.engineState)[8] = array[8] + 1U) == 0U)
			{
				(array = this.engineState)[9] = array[9] + 1U;
			}
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x00069C80 File Offset: 0x00068C80
		public virtual void ProcessBytes(byte[] inBytes, int inOff, int len, byte[] outBytes, int outOff)
		{
			if (!this.initialised)
			{
				throw new InvalidOperationException(this.AlgorithmName + " not initialised");
			}
			Check.DataLength(inBytes, inOff, len, "input buffer too short");
			Check.OutputLength(outBytes, outOff, len, "output buffer too short");
			if (this.LimitExceeded((uint)len))
			{
				throw new MaxBytesExceededException("2^70 byte limit per IV would be exceeded; Change IV");
			}
			for (int i = 0; i < len; i++)
			{
				if (this.index == 0)
				{
					this.GenerateKeyStream(this.keyStream);
					this.AdvanceCounter();
				}
				outBytes[i + outOff] = this.keyStream[this.index] ^ inBytes[i + inOff];
				this.index = (this.index + 1) & 63;
			}
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x00069D30 File Offset: 0x00068D30
		public virtual void Reset()
		{
			this.index = 0;
			this.ResetLimitCounter();
			this.ResetCounter();
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x00069D50 File Offset: 0x00068D50
		protected virtual void ResetCounter()
		{
			this.engineState[8] = (this.engineState[9] = 0U);
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x00069D74 File Offset: 0x00068D74
		protected virtual void SetKey(byte[] keyBytes, byte[] ivBytes)
		{
			if (keyBytes.Length != 16 && keyBytes.Length != 32)
			{
				throw new ArgumentException(this.AlgorithmName + " requires 128 bit or 256 bit key");
			}
			int num = 0;
			this.engineState[1] = Pack.LE_To_UInt32(keyBytes, 0);
			this.engineState[2] = Pack.LE_To_UInt32(keyBytes, 4);
			this.engineState[3] = Pack.LE_To_UInt32(keyBytes, 8);
			this.engineState[4] = Pack.LE_To_UInt32(keyBytes, 12);
			byte[] array;
			if (keyBytes.Length == 32)
			{
				array = Salsa20Engine.sigma;
				num = 16;
			}
			else
			{
				array = Salsa20Engine.tau;
			}
			this.engineState[11] = Pack.LE_To_UInt32(keyBytes, num);
			this.engineState[12] = Pack.LE_To_UInt32(keyBytes, num + 4);
			this.engineState[13] = Pack.LE_To_UInt32(keyBytes, num + 8);
			this.engineState[14] = Pack.LE_To_UInt32(keyBytes, num + 12);
			this.engineState[0] = Pack.LE_To_UInt32(array, 0);
			this.engineState[5] = Pack.LE_To_UInt32(array, 4);
			this.engineState[10] = Pack.LE_To_UInt32(array, 8);
			this.engineState[15] = Pack.LE_To_UInt32(array, 12);
			this.engineState[6] = Pack.LE_To_UInt32(ivBytes, 0);
			this.engineState[7] = Pack.LE_To_UInt32(ivBytes, 4);
			this.ResetCounter();
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x00069EA8 File Offset: 0x00068EA8
		protected virtual void GenerateKeyStream(byte[] output)
		{
			Salsa20Engine.SalsaCore(this.rounds, this.engineState, this.x);
			Pack.UInt32_To_LE(this.x, output, 0);
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x00069EDC File Offset: 0x00068EDC
		internal static void SalsaCore(int rounds, uint[] input, uint[] x)
		{
			if (input.Length != 16)
			{
				throw new ArgumentException();
			}
			if (x.Length != 16)
			{
				throw new ArgumentException();
			}
			if (rounds % 2 != 0)
			{
				throw new ArgumentException("Number of rounds must be even");
			}
			uint num = input[0];
			uint num2 = input[1];
			uint num3 = input[2];
			uint num4 = input[3];
			uint num5 = input[4];
			uint num6 = input[5];
			uint num7 = input[6];
			uint num8 = input[7];
			uint num9 = input[8];
			uint num10 = input[9];
			uint num11 = input[10];
			uint num12 = input[11];
			uint num13 = input[12];
			uint num14 = input[13];
			uint num15 = input[14];
			uint num16 = input[15];
			for (int i = rounds; i > 0; i -= 2)
			{
				num5 ^= Salsa20Engine.R(num + num13, 7);
				num9 ^= Salsa20Engine.R(num5 + num, 9);
				num13 ^= Salsa20Engine.R(num9 + num5, 13);
				num ^= Salsa20Engine.R(num13 + num9, 18);
				num10 ^= Salsa20Engine.R(num6 + num2, 7);
				num14 ^= Salsa20Engine.R(num10 + num6, 9);
				num2 ^= Salsa20Engine.R(num14 + num10, 13);
				num6 ^= Salsa20Engine.R(num2 + num14, 18);
				num15 ^= Salsa20Engine.R(num11 + num7, 7);
				num3 ^= Salsa20Engine.R(num15 + num11, 9);
				num7 ^= Salsa20Engine.R(num3 + num15, 13);
				num11 ^= Salsa20Engine.R(num7 + num3, 18);
				num4 ^= Salsa20Engine.R(num16 + num12, 7);
				num8 ^= Salsa20Engine.R(num4 + num16, 9);
				num12 ^= Salsa20Engine.R(num8 + num4, 13);
				num16 ^= Salsa20Engine.R(num12 + num8, 18);
				num2 ^= Salsa20Engine.R(num + num4, 7);
				num3 ^= Salsa20Engine.R(num2 + num, 9);
				num4 ^= Salsa20Engine.R(num3 + num2, 13);
				num ^= Salsa20Engine.R(num4 + num3, 18);
				num7 ^= Salsa20Engine.R(num6 + num5, 7);
				num8 ^= Salsa20Engine.R(num7 + num6, 9);
				num5 ^= Salsa20Engine.R(num8 + num7, 13);
				num6 ^= Salsa20Engine.R(num5 + num8, 18);
				num12 ^= Salsa20Engine.R(num11 + num10, 7);
				num9 ^= Salsa20Engine.R(num12 + num11, 9);
				num10 ^= Salsa20Engine.R(num9 + num12, 13);
				num11 ^= Salsa20Engine.R(num10 + num9, 18);
				num13 ^= Salsa20Engine.R(num16 + num15, 7);
				num14 ^= Salsa20Engine.R(num13 + num16, 9);
				num15 ^= Salsa20Engine.R(num14 + num13, 13);
				num16 ^= Salsa20Engine.R(num15 + num14, 18);
			}
			x[0] = num + input[0];
			x[1] = num2 + input[1];
			x[2] = num3 + input[2];
			x[3] = num4 + input[3];
			x[4] = num5 + input[4];
			x[5] = num6 + input[5];
			x[6] = num7 + input[6];
			x[7] = num8 + input[7];
			x[8] = num9 + input[8];
			x[9] = num10 + input[9];
			x[10] = num11 + input[10];
			x[11] = num12 + input[11];
			x[12] = num13 + input[12];
			x[13] = num14 + input[13];
			x[14] = num15 + input[14];
			x[15] = num16 + input[15];
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x0006A210 File Offset: 0x00069210
		internal static uint R(uint x, int y)
		{
			return (x << y) | (x >> 32 - y);
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x0006A230 File Offset: 0x00069230
		private void ResetLimitCounter()
		{
			this.cW0 = 0U;
			this.cW1 = 0U;
			this.cW2 = 0U;
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x0006A254 File Offset: 0x00069254
		private bool LimitExceeded()
		{
			return (this.cW0 += 1U) == 0U && (this.cW1 += 1U) == 0U && ((this.cW2 += 1U) & 32U) != 0U;
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x0006A2A4 File Offset: 0x000692A4
		private bool LimitExceeded(uint len)
		{
			uint num = this.cW0;
			this.cW0 += len;
			return this.cW0 < num && (this.cW1 += 1U) == 0U && ((this.cW2 += 1U) & 32U) != 0U;
		}

		// Token: 0x04000C7D RID: 3197
		private const int StateSize = 16;

		// Token: 0x04000C7E RID: 3198
		public static readonly int DEFAULT_ROUNDS = 20;

		// Token: 0x04000C7F RID: 3199
		protected static readonly byte[] sigma = Strings.ToAsciiByteArray("expand 32-byte k");

		// Token: 0x04000C80 RID: 3200
		protected static readonly byte[] tau = Strings.ToAsciiByteArray("expand 16-byte k");

		// Token: 0x04000C81 RID: 3201
		protected int rounds;

		// Token: 0x04000C82 RID: 3202
		private int index = 0;

		// Token: 0x04000C83 RID: 3203
		internal uint[] engineState = new uint[16];

		// Token: 0x04000C84 RID: 3204
		internal uint[] x = new uint[16];

		// Token: 0x04000C85 RID: 3205
		private byte[] keyStream = new byte[64];

		// Token: 0x04000C86 RID: 3206
		private bool initialised = false;

		// Token: 0x04000C87 RID: 3207
		private uint cW0;

		// Token: 0x04000C88 RID: 3208
		private uint cW1;

		// Token: 0x04000C89 RID: 3209
		private uint cW2;
	}
}
