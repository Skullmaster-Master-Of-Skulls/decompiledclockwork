using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000220 RID: 544
	public class InputStreamPacket : Packet
	{
		// Token: 0x06000D8B RID: 3467 RVA: 0x000358E8 File Offset: 0x000348E8
		public InputStreamPacket(BcpgInputStream bcpgIn)
		{
			this.bcpgIn = bcpgIn;
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x00035904 File Offset: 0x00034904
		public BcpgInputStream GetInputStream()
		{
			return this.bcpgIn;
		}

		// Token: 0x0400082E RID: 2094
		private readonly BcpgInputStream bcpgIn;
	}
}
