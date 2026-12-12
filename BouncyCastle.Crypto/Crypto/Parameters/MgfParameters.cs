using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003C1 RID: 961
	public class MgfParameters : IDerivationParameters
	{
		// Token: 0x060019DC RID: 6620 RVA: 0x0008EC34 File Offset: 0x0008DC34
		public MgfParameters(byte[] seed)
			: this(seed, 0, seed.Length)
		{
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x0008EC4C File Offset: 0x0008DC4C
		public MgfParameters(byte[] seed, int off, int len)
		{
			this.seed = new byte[len];
			Array.Copy(seed, off, this.seed, 0, len);
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x0008EC7C File Offset: 0x0008DC7C
		public byte[] GetSeed()
		{
			return (byte[])this.seed.Clone();
		}

		// Token: 0x04000FBB RID: 4027
		private readonly byte[] seed;
	}
}
