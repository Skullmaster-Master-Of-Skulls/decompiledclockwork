using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000316 RID: 790
	public class HC128Engine : IStreamCipher
	{
		// Token: 0x06001483 RID: 5251 RVA: 0x0006CBB4 File Offset: 0x0006BBB4
		private static uint F1(uint x)
		{
			return HC128Engine.RotateRight(x, 7) ^ HC128Engine.RotateRight(x, 18) ^ (x >> 3);
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x0006CBD8 File Offset: 0x0006BBD8
		private static uint F2(uint x)
		{
			return HC128Engine.RotateRight(x, 17) ^ HC128Engine.RotateRight(x, 19) ^ (x >> 10);
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x0006CBFC File Offset: 0x0006BBFC
		private uint G1(uint x, uint y, uint z)
		{
			return (HC128Engine.RotateRight(x, 10) ^ HC128Engine.RotateRight(z, 23)) + HC128Engine.RotateRight(y, 8);
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x0006CC24 File Offset: 0x0006BC24
		private uint G2(uint x, uint y, uint z)
		{
			return (HC128Engine.RotateLeft(x, 10) ^ HC128Engine.RotateLeft(z, 23)) + HC128Engine.RotateLeft(y, 8);
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x0006CC4C File Offset: 0x0006BC4C
		private static uint RotateLeft(uint x, int bits)
		{
			return (x << bits) | (x >> -bits);
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x0006CC68 File Offset: 0x0006BC68
		private static uint RotateRight(uint x, int bits)
		{
			return (x >> bits) | (x << -bits);
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x0006CC84 File Offset: 0x0006BC84
		private uint H1(uint x)
		{
			return this.q[(int)((UIntPtr)(x & 255U))] + this.q[(int)((UIntPtr)(((x >> 16) & 255U) + 256U))];
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x0006CCBC File Offset: 0x0006BCBC
		private uint H2(uint x)
		{
			return this.p[(int)((UIntPtr)(x & 255U))] + this.p[(int)((UIntPtr)(((x >> 16) & 255U) + 256U))];
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x0006CCF4 File Offset: 0x0006BCF4
		private static uint Mod1024(uint x)
		{
			return x & 1023U;
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x0006CD08 File Offset: 0x0006BD08
		private static uint Mod512(uint x)
		{
			return x & 511U;
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x0006CD1C File Offset: 0x0006BD1C
		private static uint Dim(uint x, uint y)
		{
			return HC128Engine.Mod512(x - y);
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x0006CD34 File Offset: 0x0006BD34
		private uint Step()
		{
			uint num = HC128Engine.Mod512(this.cnt);
			uint num2;
			if (this.cnt < 512U)
			{
				uint[] array;
				IntPtr intPtr;
				(array = this.p)[(int)(intPtr = (IntPtr)((UIntPtr)num))] = array[(int)intPtr] + this.G1(this.p[(int)((UIntPtr)HC128Engine.Dim(num, 3U))], this.p[(int)((UIntPtr)HC128Engine.Dim(num, 10U))], this.p[(int)((UIntPtr)HC128Engine.Dim(num, 511U))]);
				num2 = this.H1(this.p[(int)((UIntPtr)HC128Engine.Dim(num, 12U))]) ^ this.p[(int)((UIntPtr)num)];
			}
			else
			{
				uint[] array;
				IntPtr intPtr;
				(array = this.q)[(int)(intPtr = (IntPtr)((UIntPtr)num))] = array[(int)intPtr] + this.G2(this.q[(int)((UIntPtr)HC128Engine.Dim(num, 3U))], this.q[(int)((UIntPtr)HC128Engine.Dim(num, 10U))], this.q[(int)((UIntPtr)HC128Engine.Dim(num, 511U))]);
				num2 = this.H2(this.q[(int)((UIntPtr)HC128Engine.Dim(num, 12U))]) ^ this.q[(int)((UIntPtr)num)];
			}
			this.cnt = HC128Engine.Mod1024(this.cnt + 1U);
			return num2;
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x0006CE44 File Offset: 0x0006BE44
		private void Init()
		{
			if (this.key.Length != 16)
			{
				throw new ArgumentException("The key must be 128 bits long");
			}
			this.cnt = 0U;
			uint[] array = new uint[1280];
			for (int i = 0; i < 16; i++)
			{
				uint[] array2;
				IntPtr intPtr;
				(array2 = array)[(int)(intPtr = (IntPtr)(i >> 2))] = array2[(int)intPtr] | (uint)((uint)this.key[i] << 8 * (i & 3));
			}
			Array.Copy(array, 0, array, 4, 4);
			int num = 0;
			while (num < this.iv.Length && num < 16)
			{
				uint[] array2;
				IntPtr intPtr;
				(array2 = array)[(int)(intPtr = (IntPtr)((num >> 2) + 8))] = array2[(int)intPtr] | (uint)((uint)this.iv[num] << 8 * (num & 3));
				num++;
			}
			Array.Copy(array, 8, array, 12, 4);
			for (uint num2 = 16U; num2 < 1280U; num2 += 1U)
			{
				array[(int)((UIntPtr)num2)] = HC128Engine.F2(array[(int)((UIntPtr)(num2 - 2U))]) + array[(int)((UIntPtr)(num2 - 7U))] + HC128Engine.F1(array[(int)((UIntPtr)(num2 - 15U))]) + array[(int)((UIntPtr)(num2 - 16U))] + num2;
			}
			Array.Copy(array, 256, this.p, 0, 512);
			Array.Copy(array, 768, this.q, 0, 512);
			for (int j = 0; j < 512; j++)
			{
				this.p[j] = this.Step();
			}
			for (int k = 0; k < 512; k++)
			{
				this.q[k] = this.Step();
			}
			this.cnt = 0U;
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06001490 RID: 5264 RVA: 0x0006CFB4 File Offset: 0x0006BFB4
		public virtual string AlgorithmName
		{
			get
			{
				return "HC-128";
			}
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x0006CFC8 File Offset: 0x0006BFC8
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			ICipherParameters cipherParameters = parameters;
			if (parameters is ParametersWithIV)
			{
				this.iv = ((ParametersWithIV)parameters).GetIV();
				cipherParameters = ((ParametersWithIV)parameters).Parameters;
			}
			else
			{
				this.iv = new byte[0];
			}
			if (cipherParameters is KeyParameter)
			{
				this.key = ((KeyParameter)cipherParameters).GetKey();
				this.Init();
				this.initialised = true;
				return;
			}
			throw new ArgumentException("Invalid parameter passed to HC128 init - " + Platform.GetTypeName(parameters), "parameters");
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x0006D050 File Offset: 0x0006C050
		private byte GetByte()
		{
			if (this.idx == 0)
			{
				Pack.UInt32_To_LE(this.Step(), this.buf);
			}
			byte b = this.buf[this.idx];
			this.idx = (this.idx + 1) & 3;
			return b;
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x0006D098 File Offset: 0x0006C098
		public virtual void ProcessBytes(byte[] input, int inOff, int len, byte[] output, int outOff)
		{
			if (!this.initialised)
			{
				throw new InvalidOperationException(this.AlgorithmName + " not initialised");
			}
			Check.DataLength(input, inOff, len, "input buffer too short");
			Check.OutputLength(output, outOff, len, "output buffer too short");
			for (int i = 0; i < len; i++)
			{
				output[outOff + i] = input[inOff + i] ^ this.GetByte();
			}
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x0006D100 File Offset: 0x0006C100
		public virtual void Reset()
		{
			this.idx = 0;
			this.Init();
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x0006D11C File Offset: 0x0006C11C
		public virtual byte ReturnByte(byte input)
		{
			return input ^ this.GetByte();
		}

		// Token: 0x04000CB6 RID: 3254
		private uint[] p = new uint[512];

		// Token: 0x04000CB7 RID: 3255
		private uint[] q = new uint[512];

		// Token: 0x04000CB8 RID: 3256
		private uint cnt = 0U;

		// Token: 0x04000CB9 RID: 3257
		private byte[] key;

		// Token: 0x04000CBA RID: 3258
		private byte[] iv;

		// Token: 0x04000CBB RID: 3259
		private bool initialised;

		// Token: 0x04000CBC RID: 3260
		private byte[] buf = new byte[4];

		// Token: 0x04000CBD RID: 3261
		private int idx = 0;
	}
}
