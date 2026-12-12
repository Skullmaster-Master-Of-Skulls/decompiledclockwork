using System;
using System.IO;

namespace Org.BouncyCastle.Security
{
	// Token: 0x020005B8 RID: 1464
	[Serializable]
	public class EncryptionException : IOException
	{
		// Token: 0x06002E31 RID: 11825 RVA: 0x000F34C4 File Offset: 0x000F24C4
		public EncryptionException(string message)
			: base(message)
		{
		}

		// Token: 0x06002E32 RID: 11826 RVA: 0x000F34D8 File Offset: 0x000F24D8
		public EncryptionException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
