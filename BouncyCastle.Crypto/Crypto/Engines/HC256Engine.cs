using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000317 RID: 791
	public class HC256Engine : IStreamCipher
	{
		// Token: 0x06001497 RID: 5271 RVA: 0x0006D184 File Offset: 0x0006C184
		private uint Step()
		{
			uint num = this.cnt & 1023U;
			uint num4;
			if (this.cnt < 1024U)
			{
				uint num2 = this.p[(int)((UIntPtr)((num - 3U) & 1023U))];
				uint num3 = this.p[(int)((UIntPtr)((num - 1023U) & 1023U))];
				uint[] array;
				IntPtr intPtr;
				(array = this.p)[(int)(intPtr = (IntPtr)((UIntPtr)num))] = array[(int)intPtr] + (this.p[(int)((UIntPtr)((num - 10U) & 1023U))] + (HC256Engine.RotateRight(num2, 10) ^ HC256Engine.RotateRight(num3, 23)) + this.q[(int)((UIntPtr)((num2 ^ num3) & 1023U))]);
				num2 = this.p[(int)((UIntPtr)((num - 12U) & 1023U))];
				num4 = (this.q[(int)((UIntPtr)(num2 & 255U))] + this.q[(int)((UIntPtr)(((num2 >> 8) & 255U) + 256U))] + this.q[(int)((UIntPtr)(((num2 >> 16) & 255U) + 512U))] + this.q[(int)((UIntPtr)(((num2 >> 24) & 255U) + 768U))]) ^ this.p[(int)((UIntPtr)num)];
			}
			else
			{
				uint num5 = this.q[(int)((UIntPtr)((num - 3U) & 1023U))];
				uint num6 = this.q[(int)((UIntPtr)((num - 1023U) & 1023U))];
				uint[] array;
				IntPtr intPtr;
				(array = this.q)[(int)(intPtr = (IntPtr)((UIntPtr)num))] = array[(int)intPtr] + (this.q[(int)((UIntPtr)((num - 10U) & 1023U))] + (HC256Engine.RotateRight(num5, 10) ^ HC256Engine.RotateRight(num6, 23)) + this.p[(int)((UIntPtr)((num5 ^ num6) & 1023U))]);
				num5 = this.q[(int)((UIntPtr)((num - 12U) & 1023U))];
				num4 = (this.p[(int)((UIntPtr)(num5 & 255U))] + this.p[(int)((UIntPtr)(((num5 >> 8) & 255U) + 256U))] + this.p[(int)((UIntPtr)(((num5 >> 16) & 255U) + 512U))] + this.p[(int)((UIntPtr)(((num5 >> 24) & 255U) + 768U))]) ^ this.q[(int)((UIntPtr)num)];
			}
			this.cnt = (this.cnt + 1U) & 2047U;
			return num4;
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x0006D3A8 File Offset: 0x0006C3A8
		private void Init()
		{
			if (this.key.Length != 32 && this.key.Length != 16)
			{
				throw new ArgumentException("The key must be 128/256 bits long");
			}
			if (this.iv.Length < 16)
			{
				throw new ArgumentException("The IV must be at least 128 bits long");
			}
			if (this.key.Length != 32)
			{
				byte[] array = new byte[32];
				Array.Copy(this.key, 0, array, 0, this.key.Length);
				Array.Copy(this.key, 0, array, 16, this.key.Length);
				this.key = array;
			}
			if (this.iv.Length < 32)
			{
				byte[] array2 = new byte[32];
				Array.Copy(this.iv, 0, array2, 0, this.iv.Length);
				Array.Copy(this.iv, 0, array2, this.iv.Length, array2.Length - this.iv.Length);
				this.iv = array2;
			}
			this.cnt = 0U;
			uint[] array3 = new uint[2560];
			for (int i = 0; i < 32; i++)
			{
				uint[] array4;
				IntPtr intPtr;
				(array4 = array3)[(int)(intPtr = (IntPtr)(i >> 2))] = array4[(int)intPtr] | (uint)((uint)this.key[i] << 8 * (i & 3));
			}
			for (int j = 0; j < 32; j++)
			{
				uint[] array4;
				IntPtr intPtr;
				(array4 = array3)[(int)(intPtr = (IntPtr)((j >> 2) + 8))] = array4[(int)intPtr] | (uint)((uint)this.iv[j] << 8 * (j & 3));
			}
			for (uint num = 16U; num < 2560U; num += 1U)
			{
				uint num2 = array3[(int)((UIntPtr)(num - 2U))];
				uint num3 = array3[(int)((UIntPtr)(num - 15U))];
				array3[(int)((UIntPtr)num)] = (HC256Engine.RotateRight(num2, 17) ^ HC256Engine.RotateRight(num2, 19) ^ (num2 >> 10)) + array3[(int)((UIntPtr)(num - 7U))] + (HC256Engine.RotateRight(num3, 7) ^ HC256Engine.RotateRight(num3, 18) ^ (num3 >> 3)) + array3[(int)((UIntPtr)(num - 16U))] + num;
			}
			Array.Copy(array3, 512, this.p, 0, 1024);
			Array.Copy(array3, 1536, this.q, 0, 1024);
			for (int k = 0; k < 4096; k++)
			{
				this.Step();
			}
			this.cnt = 0U;
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06001499 RID: 5273 RVA: 0x0006D5C4 File Offset: 0x0006C5C4
		public virtual string AlgorithmName
		{
			get
			{
				return "HC-256";
			}
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x0006D5D8 File Offset: 0x0006C5D8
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
			throw new ArgumentException("Invalid parameter passed to HC256 init - " + Platform.GetTypeName(parameters), "parameters");
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x0006D660 File Offset: 0x0006C660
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

		// Token: 0x0600149C RID: 5276 RVA: 0x0006D6A8 File Offset: 0x0006C6A8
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

		// Token: 0x0600149D RID: 5277 RVA: 0x0006D710 File Offset: 0x0006C710
		public virtual void Reset()
		{
			this.idx = 0;
			this.Init();
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x0006D72C File Offset: 0x0006C72C
		public virtual byte ReturnByte(byte input)
		{
			return input ^ this.GetByte();
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x0006D744 File Offset: 0x0006C744
		private static uint RotateRight(uint x, int bits)
		{
			return (x >> bits) | (x << -bits);
		}

		// Token: 0x04000CBE RID: 3262
		private uint[] p = new uint[1024];

		// Token: 0x04000CBF RID: 3263
		private uint[] q = new uint[1024];

		// Token: 0x04000CC0 RID: 3264
		private uint cnt = 0U;

		// Token: 0x04000CC1 RID: 3265
		private byte[] key;

		// Token: 0x04000CC2 RID: 3266
		private byte[] iv;

		// Token: 0x04000CC3 RID: 3267
		private bool initialised;

		// Token: 0x04000CC4 RID: 3268
		private byte[] buf = new byte[4];

		// Token: 0x04000CC5 RID: 3269
		private int idx = 0;
	}
}
