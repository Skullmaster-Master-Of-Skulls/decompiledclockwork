using System;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x0200031D RID: 797
	public class NullEngine : IBlockCipher
	{
		// Token: 0x060014DF RID: 5343 RVA: 0x0006F43C File Offset: 0x0006E43C
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			this.initialised = true;
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x060014E0 RID: 5344 RVA: 0x0006F450 File Offset: 0x0006E450
		public virtual string AlgorithmName
		{
			get
			{
				return "Null";
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x060014E1 RID: 5345 RVA: 0x0006F464 File Offset: 0x0006E464
		public virtual bool IsPartialBlockOkay
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x0006F474 File Offset: 0x0006E474
		public virtual int GetBlockSize()
		{
			return 1;
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x0006F484 File Offset: 0x0006E484
		public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			if (!this.initialised)
			{
				throw new InvalidOperationException("Null engine not initialised");
			}
			Check.DataLength(input, inOff, 1, "input buffer too short");
			Check.OutputLength(output, outOff, 1, "output buffer too short");
			for (int i = 0; i < 1; i++)
			{
				output[outOff + i] = input[inOff + i];
			}
			return 1;
		}

		// Token: 0x060014E4 RID: 5348 RVA: 0x0006F4D8 File Offset: 0x0006E4D8
		public virtual void Reset()
		{
		}

		// Token: 0x04000CE9 RID: 3305
		private const int BlockSize = 1;

		// Token: 0x04000CEA RID: 3306
		private bool initialised;
	}
}
