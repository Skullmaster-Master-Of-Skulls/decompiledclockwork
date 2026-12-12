using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x0200033A RID: 826
	public class XteaEngine : IBlockCipher
	{
		// Token: 0x060015FF RID: 5631 RVA: 0x0007E25C File Offset: 0x0007D25C
		public XteaEngine()
		{
			this._initialised = false;
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06001600 RID: 5632 RVA: 0x0007E29C File Offset: 0x0007D29C
		public virtual string AlgorithmName
		{
			get
			{
				return "XTEA";
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06001601 RID: 5633 RVA: 0x0007E2B0 File Offset: 0x0007D2B0
		public virtual bool IsPartialBlockOkay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x0007E2C0 File Offset: 0x0007D2C0
		public virtual int GetBlockSize()
		{
			return 8;
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x0007E2D0 File Offset: 0x0007D2D0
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

		// Token: 0x06001604 RID: 5636 RVA: 0x0007E31C File Offset: 0x0007D31C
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

		// Token: 0x06001605 RID: 5637 RVA: 0x0007E384 File Offset: 0x0007D384
		public virtual void Reset()
		{
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x0007E394 File Offset: 0x0007D394
		private void setKey(byte[] key)
		{
			int i;
			int num = (i = 0);
			while (i < 4)
			{
				this._S[i] = Pack.BE_To_UInt32(key, num);
				i++;
				num += 4;
			}
			num = (i = 0);
			while (i < 32)
			{
				this._sum0[i] = (uint)(num + (int)this._S[num & 3]);
				num += -1640531527;
				this._sum1[i] = (uint)(num + (int)this._S[(num >> 11) & 3]);
				i++;
			}
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x0007E404 File Offset: 0x0007D404
		private int encryptBlock(byte[] inBytes, int inOff, byte[] outBytes, int outOff)
		{
			uint num = Pack.BE_To_UInt32(inBytes, inOff);
			uint num2 = Pack.BE_To_UInt32(inBytes, inOff + 4);
			for (int i = 0; i < 32; i++)
			{
				num += (((num2 << 4) ^ (num2 >> 5)) + num2) ^ this._sum0[i];
				num2 += (((num << 4) ^ (num >> 5)) + num) ^ this._sum1[i];
			}
			Pack.UInt32_To_BE(num, outBytes, outOff);
			Pack.UInt32_To_BE(num2, outBytes, outOff + 4);
			return 8;
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x0007E470 File Offset: 0x0007D470
		private int decryptBlock(byte[] inBytes, int inOff, byte[] outBytes, int outOff)
		{
			uint num = Pack.BE_To_UInt32(inBytes, inOff);
			uint num2 = Pack.BE_To_UInt32(inBytes, inOff + 4);
			for (int i = 31; i >= 0; i--)
			{
				num2 -= (((num << 4) ^ (num >> 5)) + num) ^ this._sum1[i];
				num -= (((num2 << 4) ^ (num2 >> 5)) + num2) ^ this._sum0[i];
			}
			Pack.UInt32_To_BE(num, outBytes, outOff);
			Pack.UInt32_To_BE(num2, outBytes, outOff + 4);
			return 8;
		}

		// Token: 0x04000E10 RID: 3600
		private const int rounds = 32;

		// Token: 0x04000E11 RID: 3601
		private const int block_size = 8;

		// Token: 0x04000E12 RID: 3602
		private const int delta = -1640531527;

		// Token: 0x04000E13 RID: 3603
		private uint[] _S = new uint[4];

		// Token: 0x04000E14 RID: 3604
		private uint[] _sum0 = new uint[32];

		// Token: 0x04000E15 RID: 3605
		private uint[] _sum1 = new uint[32];

		// Token: 0x04000E16 RID: 3606
		private bool _initialised;

		// Token: 0x04000E17 RID: 3607
		private bool _forEncryption;
	}
}
