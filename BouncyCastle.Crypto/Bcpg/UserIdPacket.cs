using System;
using System.Text;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200024B RID: 587
	public class UserIdPacket : ContainedPacket
	{
		// Token: 0x06000E56 RID: 3670 RVA: 0x000386EC File Offset: 0x000376EC
		public UserIdPacket(BcpgInputStream bcpgIn)
		{
			this.idData = bcpgIn.ReadAll();
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x0003870C File Offset: 0x0003770C
		public UserIdPacket(string id)
		{
			this.idData = Encoding.UTF8.GetBytes(id);
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x00038730 File Offset: 0x00037730
		public string GetId()
		{
			return Encoding.UTF8.GetString(this.idData, 0, this.idData.Length);
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x00038758 File Offset: 0x00037758
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WritePacket(PacketTag.UserId, this.idData, true);
		}

		// Token: 0x040008F4 RID: 2292
		private readonly byte[] idData;
	}
}
