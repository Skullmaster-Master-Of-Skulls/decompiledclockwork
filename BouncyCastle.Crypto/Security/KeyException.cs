using System;

namespace Org.BouncyCastle.Security
{
	// Token: 0x020005F9 RID: 1529
	[Serializable]
	public class KeyException : GeneralSecurityException
	{
		// Token: 0x0600303B RID: 12347 RVA: 0x001044E0 File Offset: 0x001034E0
		public KeyException()
		{
		}

		// Token: 0x0600303C RID: 12348 RVA: 0x001044F4 File Offset: 0x001034F4
		public KeyException(string message)
			: base(message)
		{
		}

		// Token: 0x0600303D RID: 12349 RVA: 0x00104508 File Offset: 0x00103508
		public KeyException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
