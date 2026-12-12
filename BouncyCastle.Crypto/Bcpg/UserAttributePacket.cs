using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000248 RID: 584
	public class UserAttributePacket : ContainedPacket
	{
		// Token: 0x06000E50 RID: 3664 RVA: 0x000384EC File Offset: 0x000374EC
		public UserAttributePacket(BcpgInputStream bcpgIn)
		{
			UserAttributeSubpacketsParser userAttributeSubpacketsParser = new UserAttributeSubpacketsParser(bcpgIn);
			IList list = Platform.CreateArrayList();
			UserAttributeSubpacket userAttributeSubpacket;
			while ((userAttributeSubpacket = userAttributeSubpacketsParser.ReadPacket()) != null)
			{
				list.Add(userAttributeSubpacket);
			}
			this.subpackets = new UserAttributeSubpacket[list.Count];
			for (int num = 0; num != this.subpackets.Length; num++)
			{
				this.subpackets[num] = (UserAttributeSubpacket)list[num];
			}
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x00038558 File Offset: 0x00037558
		public UserAttributePacket(UserAttributeSubpacket[] subpackets)
		{
			this.subpackets = subpackets;
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x00038574 File Offset: 0x00037574
		public UserAttributeSubpacket[] GetSubpackets()
		{
			return this.subpackets;
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x00038588 File Offset: 0x00037588
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			MemoryStream memoryStream = new MemoryStream();
			for (int num = 0; num != this.subpackets.Length; num++)
			{
				this.subpackets[num].Encode(memoryStream);
			}
			bcpgOut.WritePacket(PacketTag.UserAttribute, memoryStream.ToArray(), false);
		}

		// Token: 0x040008F0 RID: 2288
		private readonly UserAttributeSubpacket[] subpackets;
	}
}
