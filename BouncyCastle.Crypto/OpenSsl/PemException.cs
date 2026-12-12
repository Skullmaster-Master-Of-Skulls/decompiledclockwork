using System;
using System.IO;

namespace Org.BouncyCastle.OpenSsl
{
	// Token: 0x020005BD RID: 1469
	[Serializable]
	public class PemException : IOException
	{
		// Token: 0x06002E3D RID: 11837 RVA: 0x000F39FC File Offset: 0x000F29FC
		public PemException(string message)
			: base(message)
		{
		}

		// Token: 0x06002E3E RID: 11838 RVA: 0x000F3A10 File Offset: 0x000F2A10
		public PemException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
