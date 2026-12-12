using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000231 RID: 561
	public class MarkerPacket : ContainedPacket
	{
		// Token: 0x06000DD8 RID: 3544 RVA: 0x000363DC File Offset: 0x000353DC
		public MarkerPacket(BcpgInputStream bcpgIn)
		{
			bcpgIn.ReadFully(this.marker);
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x00036414 File Offset: 0x00035414
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WritePacket(PacketTag.Marker, this.marker, true);
		}

		// Token: 0x04000858 RID: 2136
		private byte[] marker = new byte[] { 80, 71, 80 };
	}
}
