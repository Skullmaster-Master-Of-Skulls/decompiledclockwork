using System;
using System.IO;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200021D RID: 541
	public abstract class BcpgObject
	{
		// Token: 0x06000D70 RID: 3440 RVA: 0x000351D0 File Offset: 0x000341D0
		public virtual byte[] GetEncoded()
		{
			MemoryStream memoryStream = new MemoryStream();
			BcpgOutputStream bcpgOutputStream = new BcpgOutputStream(memoryStream);
			bcpgOutputStream.WriteObject(this);
			return memoryStream.ToArray();
		}

		// Token: 0x06000D71 RID: 3441
		public abstract void Encode(BcpgOutputStream bcpgOut);
	}
}
