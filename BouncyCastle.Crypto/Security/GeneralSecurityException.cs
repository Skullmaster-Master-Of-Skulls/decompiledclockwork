using System;

namespace Org.BouncyCastle.Security
{
	// Token: 0x020005DA RID: 1498
	[Serializable]
	public class GeneralSecurityException : Exception
	{
		// Token: 0x06002F1D RID: 12061 RVA: 0x000F9AB0 File Offset: 0x000F8AB0
		public GeneralSecurityException()
		{
		}

		// Token: 0x06002F1E RID: 12062 RVA: 0x000F9AC4 File Offset: 0x000F8AC4
		public GeneralSecurityException(string message)
			: base(message)
		{
		}

		// Token: 0x06002F1F RID: 12063 RVA: 0x000F9AD8 File Offset: 0x000F8AD8
		public GeneralSecurityException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
