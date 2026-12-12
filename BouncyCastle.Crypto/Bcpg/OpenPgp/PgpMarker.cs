using System;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x0200059D RID: 1437
	public class PgpMarker : PgpObject
	{
		// Token: 0x06002CBA RID: 11450 RVA: 0x000EBDB0 File Offset: 0x000EADB0
		public PgpMarker(BcpgInputStream bcpgIn)
		{
			this.p = (MarkerPacket)bcpgIn.ReadPacket();
		}

		// Token: 0x0400168E RID: 5774
		private readonly MarkerPacket p;
	}
}
