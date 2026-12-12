using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000235 RID: 565
	public abstract class OutputStreamPacket
	{
		// Token: 0x06000DEA RID: 3562 RVA: 0x000367F0 File Offset: 0x000357F0
		internal OutputStreamPacket(BcpgOutputStream bcpgOut)
		{
			if (bcpgOut == null)
			{
				throw new ArgumentNullException("bcpgOut");
			}
			this.bcpgOut = bcpgOut;
		}

		// Token: 0x06000DEB RID: 3563
		public abstract BcpgOutputStream Open();

		// Token: 0x06000DEC RID: 3564
		public abstract void Close();

		// Token: 0x04000861 RID: 2145
		private readonly BcpgOutputStream bcpgOut;
	}
}
