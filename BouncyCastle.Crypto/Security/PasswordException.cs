using System;
using System.IO;

namespace Org.BouncyCastle.Security
{
	// Token: 0x020005BC RID: 1468
	[Serializable]
	public class PasswordException : IOException
	{
		// Token: 0x06002E3B RID: 11835 RVA: 0x000F39D0 File Offset: 0x000F29D0
		public PasswordException(string message)
			: base(message)
		{
		}

		// Token: 0x06002E3C RID: 11836 RVA: 0x000F39E4 File Offset: 0x000F29E4
		public PasswordException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
