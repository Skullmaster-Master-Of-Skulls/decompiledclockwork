using System;
using System.IO;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000223 RID: 547
	public abstract class ContainedPacket : Packet
	{
		// Token: 0x06000D8F RID: 3471 RVA: 0x0003594C File Offset: 0x0003494C
		public byte[] GetEncoded()
		{
			MemoryStream memoryStream = new MemoryStream();
			BcpgOutputStream bcpgOutputStream = new BcpgOutputStream(memoryStream);
			bcpgOutputStream.WritePacket(this);
			return memoryStream.ToArray();
		}

		// Token: 0x06000D90 RID: 3472
		public abstract void Encode(BcpgOutputStream bcpgOut);
	}
}
