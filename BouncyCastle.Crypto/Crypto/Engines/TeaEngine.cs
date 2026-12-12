using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x0200032F RID: 815
	public class TeaEngine : IBlockCipher
	{
		// Token: 0x060015AC RID: 5548 RVA: 0x00077DCC File Offset: 0x00076DCC
		public TeaEngine()
		{
			this._initialised = false;
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x060015AD RID: 5549 RVA: 0x00077DE8 File Offset: 0x00076DE8
		public virtual string AlgorithmName
		{
			get
			{
				return "TEA";
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x060015AE RID: 5550 RVA: 0x00077DFC File Offset: 0x00076DFC
		public virtual bool IsPartialBlockOkay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x00077E0C File Offset: 0x00076E0C
		public virtual int GetBlockSize()
		{
			return 8;
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x00077E1C File Offset: 0x00076E1C
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (!(parameters is KeyParameter))
			{
				throw new ArgumentException("invalid parameter passed to TEA init - " + Platform.GetTypeName(parameters));
			}
			this._forEncryption = forEncryption;
			this._initialised = true;
			KeyParameter keyParameter = (KeyParameter)parameters;
			this.setKey(keyParameter.GetKey());
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x00077E68 File Offset: 0x00076E68
		public virtual int ProcessBlock(byte[] inBytes, int inOff, byte[] outBytes, int outOff)
		{
			if (!this._initialised)
			{
				throw new InvalidOperationException(this.AlgorithmName + " not initialised");
			}
			Check.DataLength(inBytes, inOff, 8, "input buffer too short");
			Check.OutputLength(outBytes, outOff, 8, "output buffer too short");
			if (!this._forEncryption)
			{
				return this.decryptBlock(inBytes, inOff, outBytes, outOff);
			}
			return this.encryptBlock(inBytes, inOff, outBytes, outOff);
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x00077ED0 File Offset: 0x00076ED0
		public virtual void Reset()
		{
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x00077EE0 File Offset: 0x00076EE0
		private void setKey(byte[] key)
		{
			this._a = Pack.BE_To_UInt32(key, 0);
			this._b = Pack.BE_To_UInt32(key, 4);
			this._c = Pack.BE_To_UInt32(key, 8);
			this._d = Pack.BE_To_UInt32(key, 12);
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x00077F24 File Offset: 0x00076F24
		private int encryptBlock(byte[] inBytes, int inOff, byte[] outBytes, int outOff)
		{
			uint num = Pack.BE_To_UInt32(inBytes, inOff);
			uint num2 = Pack.BE_To_UInt32(inBytes, inOff + 4);
			uint num3 = 0U;
			for (int num4 = 0; num4 != 32; num4++)
			{
				num3 += 2654435769U;
				num += ((num2 << 4) + this._a) ^ (num2 + num3) ^ ((num2 >> 5) + this._b);
				num2 += ((num << 4) + this._c) ^ (num + num3) ^ ((num >> 5) + this._d);
			}
			Pack.UInt32_To_BE(num, outBytes, outOff);
			Pack.UInt32_To_BE(num2, outBytes, outOff + 4);
			return 8;
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x00077FA8 File Offset: 0x00076FA8
		private int decryptBlock(byte[] inBytes, int inOff, byte[] outBytes, int outOff)
		{
			uint num = Pack.BE_To_UInt32(inBytes, inOff);
			uint num2 = Pack.BE_To_UInt32(inBytes, inOff + 4);
			uint num3 = 3337565984U;
			for (int num4 = 0; num4 != 32; num4++)
			{
				num2 -= ((num << 4) + this._c) ^ (num + num3) ^ ((num >> 5) + this._d);
				num -= ((num2 << 4) + this._a) ^ (num2 + num3) ^ ((num2 >> 5) + this._b);
				num3 -= 2654435769U;
			}
			Pack.UInt32_To_BE(num, outBytes, outOff);
			Pack.UInt32_To_BE(num2, outBytes, outOff + 4);
			return 8;
		}

		// Token: 0x04000D4D RID: 3405
		private const int rounds = 32;

		// Token: 0x04000D4E RID: 3406
		private const int block_size = 8;

		// Token: 0x04000D4F RID: 3407
		private const uint delta = 2654435769U;

		// Token: 0x04000D50 RID: 3408
		private const uint d_sum = 3337565984U;

		// Token: 0x04000D51 RID: 3409
		private uint _a;

		// Token: 0x04000D52 RID: 3410
		private uint _b;

		// Token: 0x04000D53 RID: 3411
		private uint _c;

		// Token: 0x04000D54 RID: 3412
		private uint _d;

		// Token: 0x04000D55 RID: 3413
		private bool _initialised;

		// Token: 0x04000D56 RID: 3414
		private bool _forEncryption;
	}
}
