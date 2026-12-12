using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x0200031A RID: 794
	public class IsaacEngine : IStreamCipher
	{
		// Token: 0x060014B9 RID: 5305 RVA: 0x0006E25C File Offset: 0x0006D25C
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (!(parameters is KeyParameter))
			{
				throw new ArgumentException("invalid parameter passed to ISAAC Init - " + Platform.GetTypeName(parameters), "parameters");
			}
			KeyParameter keyParameter = (KeyParameter)parameters;
			this.setKey(keyParameter.GetKey());
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x0006E2A0 File Offset: 0x0006D2A0
		public virtual byte ReturnByte(byte input)
		{
			if (this.index == 0)
			{
				this.isaac();
				this.keyStream = Pack.UInt32_To_BE(this.results);
			}
			byte b = this.keyStream[this.index] ^ input;
			this.index = (this.index + 1) & 1023;
			return b;
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x0006E2F4 File Offset: 0x0006D2F4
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
				if (this.index == 0)
				{
					this.isaac();
					this.keyStream = Pack.UInt32_To_BE(this.results);
				}
				output[i + outOff] = this.keyStream[this.index] ^ input[i + inOff];
				this.index = (this.index + 1) & 1023;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x0006E398 File Offset: 0x0006D398
		public virtual string AlgorithmName
		{
			get
			{
				return "ISAAC";
			}
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x0006E3AC File Offset: 0x0006D3AC
		public virtual void Reset()
		{
			this.setKey(this.workingKey);
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x0006E3C8 File Offset: 0x0006D3C8
		private void setKey(byte[] keyBytes)
		{
			this.workingKey = keyBytes;
			if (this.engineState == null)
			{
				this.engineState = new uint[IsaacEngine.stateArraySize];
			}
			if (this.results == null)
			{
				this.results = new uint[IsaacEngine.stateArraySize];
			}
			for (int i = 0; i < IsaacEngine.stateArraySize; i++)
			{
				this.engineState[i] = (this.results[i] = 0U);
			}
			this.a = (this.b = (this.c = 0U));
			this.index = 0;
			byte[] array = new byte[keyBytes.Length + (keyBytes.Length & 3)];
			Array.Copy(keyBytes, 0, array, 0, keyBytes.Length);
			for (int i = 0; i < array.Length; i += 4)
			{
				this.results[i >> 2] = Pack.LE_To_UInt32(array, i);
			}
			uint[] array2 = new uint[IsaacEngine.sizeL];
			for (int i = 0; i < IsaacEngine.sizeL; i++)
			{
				array2[i] = 2654435769U;
			}
			for (int i = 0; i < 4; i++)
			{
				this.mix(array2);
			}
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < IsaacEngine.stateArraySize; j += IsaacEngine.sizeL)
				{
					for (int k = 0; k < IsaacEngine.sizeL; k++)
					{
						uint[] array3;
						IntPtr intPtr;
						(array3 = array2)[(int)(intPtr = (IntPtr)k)] = array3[(int)intPtr] + ((i < 1) ? this.results[j + k] : this.engineState[j + k]);
					}
					this.mix(array2);
					for (int k = 0; k < IsaacEngine.sizeL; k++)
					{
						this.engineState[j + k] = array2[k];
					}
				}
			}
			this.isaac();
			this.initialised = true;
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x0006E558 File Offset: 0x0006D558
		private void isaac()
		{
			this.b += (this.c += 1U);
			for (int i = 0; i < IsaacEngine.stateArraySize; i++)
			{
				uint num = this.engineState[i];
				switch (i & 3)
				{
				case 0:
					this.a ^= this.a << 13;
					break;
				case 1:
					this.a ^= this.a >> 6;
					break;
				case 2:
					this.a ^= this.a << 2;
					break;
				case 3:
					this.a ^= this.a >> 16;
					break;
				}
				this.a += this.engineState[(i + 128) & 255];
				uint num2 = (this.engineState[i] = this.engineState[(int)((num >> 2) & 255U)] + this.a + this.b);
				this.results[i] = (this.b = this.engineState[(int)((num2 >> 10) & 255U)] + num);
			}
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x0006E68C File Offset: 0x0006D68C
		private void mix(uint[] x)
		{
			x[0] = x[0] ^ (x[1] << 11);
			x[3] = x[3] + x[0];
			x[1] = x[1] + x[2];
			x[1] = x[1] ^ (x[2] >> 2);
			x[4] = x[4] + x[1];
			x[2] = x[2] + x[3];
			x[2] = x[2] ^ (x[3] << 8);
			x[5] = x[5] + x[2];
			x[3] = x[3] + x[4];
			x[3] = x[3] ^ (x[4] >> 16);
			x[6] = x[6] + x[3];
			x[4] = x[4] + x[5];
			x[4] = x[4] ^ (x[5] << 10);
			x[7] = x[7] + x[4];
			x[5] = x[5] + x[6];
			x[5] = x[5] ^ (x[6] >> 4);
			x[0] = x[0] + x[5];
			x[6] = x[6] + x[7];
			x[6] = x[6] ^ (x[7] << 8);
			x[1] = x[1] + x[6];
			x[7] = x[7] + x[0];
			x[7] = x[7] ^ (x[0] >> 9);
			x[2] = x[2] + x[7];
			x[0] = x[0] + x[1];
		}

		// Token: 0x04000CD3 RID: 3283
		private static readonly int sizeL = 8;

		// Token: 0x04000CD4 RID: 3284
		private static readonly int stateArraySize = IsaacEngine.sizeL << 5;

		// Token: 0x04000CD5 RID: 3285
		private uint[] engineState = null;

		// Token: 0x04000CD6 RID: 3286
		private uint[] results = null;

		// Token: 0x04000CD7 RID: 3287
		private uint a = 0U;

		// Token: 0x04000CD8 RID: 3288
		private uint b = 0U;

		// Token: 0x04000CD9 RID: 3289
		private uint c = 0U;

		// Token: 0x04000CDA RID: 3290
		private int index = 0;

		// Token: 0x04000CDB RID: 3291
		private byte[] keyStream = new byte[IsaacEngine.stateArraySize << 2];

		// Token: 0x04000CDC RID: 3292
		private byte[] workingKey = null;

		// Token: 0x04000CDD RID: 3293
		private bool initialised = false;
	}
}
