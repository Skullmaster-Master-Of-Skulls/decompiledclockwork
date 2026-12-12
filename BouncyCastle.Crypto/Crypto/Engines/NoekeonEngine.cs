using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x0200031C RID: 796
	public class NoekeonEngine : IBlockCipher
	{
		// Token: 0x060014CE RID: 5326 RVA: 0x0006EE3C File Offset: 0x0006DE3C
		public NoekeonEngine()
		{
			this._initialised = false;
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x060014CF RID: 5327 RVA: 0x0006EE7C File Offset: 0x0006DE7C
		public virtual string AlgorithmName
		{
			get
			{
				return "Noekeon";
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x060014D0 RID: 5328 RVA: 0x0006EE90 File Offset: 0x0006DE90
		public virtual bool IsPartialBlockOkay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x0006EEA0 File Offset: 0x0006DEA0
		public virtual int GetBlockSize()
		{
			return 16;
		}

		// Token: 0x060014D2 RID: 5330 RVA: 0x0006EEB0 File Offset: 0x0006DEB0
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (!(parameters is KeyParameter))
			{
				throw new ArgumentException("Invalid parameters passed to Noekeon init - " + Platform.GetTypeName(parameters), "parameters");
			}
			this._forEncryption = forEncryption;
			this._initialised = true;
			KeyParameter keyParameter = (KeyParameter)parameters;
			this.setKey(keyParameter.GetKey());
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x0006EF04 File Offset: 0x0006DF04
		public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			if (!this._initialised)
			{
				throw new InvalidOperationException(this.AlgorithmName + " not initialised");
			}
			Check.DataLength(input, inOff, 16, "input buffer too short");
			Check.OutputLength(output, outOff, 16, "output buffer too short");
			if (!this._forEncryption)
			{
				return this.decryptBlock(input, inOff, output, outOff);
			}
			return this.encryptBlock(input, inOff, output, outOff);
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x0006EF6C File Offset: 0x0006DF6C
		public virtual void Reset()
		{
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x0006EF7C File Offset: 0x0006DF7C
		private void setKey(byte[] key)
		{
			this.subKeys[0] = Pack.BE_To_UInt32(key, 0);
			this.subKeys[1] = Pack.BE_To_UInt32(key, 4);
			this.subKeys[2] = Pack.BE_To_UInt32(key, 8);
			this.subKeys[3] = Pack.BE_To_UInt32(key, 12);
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x0006EFC8 File Offset: 0x0006DFC8
		private int encryptBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			this.state[0] = Pack.BE_To_UInt32(input, inOff);
			this.state[1] = Pack.BE_To_UInt32(input, inOff + 4);
			this.state[2] = Pack.BE_To_UInt32(input, inOff + 8);
			this.state[3] = Pack.BE_To_UInt32(input, inOff + 12);
			int i;
			uint[] array;
			for (i = 0; i < 16; i++)
			{
				(array = this.state)[0] = array[0] ^ NoekeonEngine.roundConstants[i];
				this.theta(this.state, this.subKeys);
				this.pi1(this.state);
				this.gamma(this.state);
				this.pi2(this.state);
			}
			(array = this.state)[0] = array[0] ^ NoekeonEngine.roundConstants[i];
			this.theta(this.state, this.subKeys);
			Pack.UInt32_To_BE(this.state[0], output, outOff);
			Pack.UInt32_To_BE(this.state[1], output, outOff + 4);
			Pack.UInt32_To_BE(this.state[2], output, outOff + 8);
			Pack.UInt32_To_BE(this.state[3], output, outOff + 12);
			return 16;
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x0006F0E0 File Offset: 0x0006E0E0
		private int decryptBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			this.state[0] = Pack.BE_To_UInt32(input, inOff);
			this.state[1] = Pack.BE_To_UInt32(input, inOff + 4);
			this.state[2] = Pack.BE_To_UInt32(input, inOff + 8);
			this.state[3] = Pack.BE_To_UInt32(input, inOff + 12);
			Array.Copy(this.subKeys, 0, this.decryptKeys, 0, this.subKeys.Length);
			this.theta(this.decryptKeys, NoekeonEngine.nullVector);
			int i;
			uint[] array;
			for (i = 16; i > 0; i--)
			{
				this.theta(this.state, this.decryptKeys);
				(array = this.state)[0] = array[0] ^ NoekeonEngine.roundConstants[i];
				this.pi1(this.state);
				this.gamma(this.state);
				this.pi2(this.state);
			}
			this.theta(this.state, this.decryptKeys);
			(array = this.state)[0] = array[0] ^ NoekeonEngine.roundConstants[i];
			Pack.UInt32_To_BE(this.state[0], output, outOff);
			Pack.UInt32_To_BE(this.state[1], output, outOff + 4);
			Pack.UInt32_To_BE(this.state[2], output, outOff + 8);
			Pack.UInt32_To_BE(this.state[3], output, outOff + 12);
			return 16;
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x0006F224 File Offset: 0x0006E224
		private void gamma(uint[] a)
		{
			a[1] = a[1] ^ (~a[3] & ~a[2]);
			a[0] = a[0] ^ (a[2] & a[1]);
			uint num = a[3];
			a[3] = a[0];
			a[0] = num;
			a[2] = a[2] ^ (a[0] ^ a[1] ^ a[3]);
			a[1] = a[1] ^ (~a[3] & ~a[2]);
			a[0] = a[0] ^ (a[2] & a[1]);
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x0006F298 File Offset: 0x0006E298
		private void theta(uint[] a, uint[] k)
		{
			uint num = a[0] ^ a[2];
			num ^= this.rotl(num, 8) ^ this.rotl(num, 24);
			a[1] = a[1] ^ num;
			a[3] = a[3] ^ num;
			for (int i = 0; i < 4; i++)
			{
				IntPtr intPtr;
				a[(int)(intPtr = (IntPtr)i)] = a[(int)intPtr] ^ k[i];
			}
			num = a[1] ^ a[3];
			num ^= this.rotl(num, 8) ^ this.rotl(num, 24);
			a[0] = a[0] ^ num;
			a[2] = a[2] ^ num;
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x0006F324 File Offset: 0x0006E324
		private void pi1(uint[] a)
		{
			a[1] = this.rotl(a[1], 1);
			a[2] = this.rotl(a[2], 5);
			a[3] = this.rotl(a[3], 2);
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x0006F358 File Offset: 0x0006E358
		private void pi2(uint[] a)
		{
			a[1] = this.rotl(a[1], 31);
			a[2] = this.rotl(a[2], 27);
			a[3] = this.rotl(a[3], 30);
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x0006F390 File Offset: 0x0006E390
		private uint rotl(uint x, int y)
		{
			return (x << y) | (x >> 32 - y);
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x0006F3F4 File Offset: 0x0006E3F4
		// Note: this type is marked as 'beforefieldinit'.
		static NoekeonEngine()
		{
			uint[] array = new uint[4];
			NoekeonEngine.nullVector = array;
			NoekeonEngine.roundConstants = new uint[]
			{
				128U, 27U, 54U, 108U, 216U, 171U, 77U, 154U, 47U, 94U,
				188U, 99U, 198U, 151U, 53U, 106U, 212U
			};
		}

		// Token: 0x04000CE1 RID: 3297
		private const int GenericSize = 16;

		// Token: 0x04000CE2 RID: 3298
		private static readonly uint[] nullVector;

		// Token: 0x04000CE3 RID: 3299
		private static readonly uint[] roundConstants;

		// Token: 0x04000CE4 RID: 3300
		private uint[] state = new uint[4];

		// Token: 0x04000CE5 RID: 3301
		private uint[] subKeys = new uint[4];

		// Token: 0x04000CE6 RID: 3302
		private uint[] decryptKeys = new uint[4];

		// Token: 0x04000CE7 RID: 3303
		private bool _initialised;

		// Token: 0x04000CE8 RID: 3304
		private bool _forEncryption;
	}
}
