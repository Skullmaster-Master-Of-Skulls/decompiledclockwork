using System;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000329 RID: 809
	public class RsaEngine : IAsymmetricBlockCipher
	{
		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001563 RID: 5475 RVA: 0x00073370 File Offset: 0x00072370
		public virtual string AlgorithmName
		{
			get
			{
				return "RSA";
			}
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x00073384 File Offset: 0x00072384
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (this.core == null)
			{
				this.core = new RsaCoreEngine();
			}
			this.core.Init(forEncryption, parameters);
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x000733B4 File Offset: 0x000723B4
		public virtual int GetInputBlockSize()
		{
			return this.core.GetInputBlockSize();
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x000733CC File Offset: 0x000723CC
		public virtual int GetOutputBlockSize()
		{
			return this.core.GetOutputBlockSize();
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x000733E4 File Offset: 0x000723E4
		public virtual byte[] ProcessBlock(byte[] inBuf, int inOff, int inLen)
		{
			if (this.core == null)
			{
				throw new InvalidOperationException("RSA engine not initialised");
			}
			return this.core.ConvertOutput(this.core.ProcessBlock(this.core.ConvertInput(inBuf, inOff, inLen)));
		}

		// Token: 0x04000D34 RID: 3380
		private RsaCoreEngine core;
	}
}
