using System;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x02000595 RID: 1429
	public class PgpExperimental : PgpObject
	{
		// Token: 0x06002C90 RID: 11408 RVA: 0x000EB3EC File Offset: 0x000EA3EC
		public PgpExperimental(BcpgInputStream bcpgIn)
		{
			this.p = (ExperimentalPacket)bcpgIn.ReadPacket();
		}

		// Token: 0x0400166F RID: 5743
		private readonly ExperimentalPacket p;
	}
}
