using System;

namespace Org.BouncyCastle.X509.Store
{
	// Token: 0x02000657 RID: 1623
	[Serializable]
	public class X509StoreException : Exception
	{
		// Token: 0x06003335 RID: 13109 RVA: 0x00118318 File Offset: 0x00117318
		public X509StoreException()
		{
		}

		// Token: 0x06003336 RID: 13110 RVA: 0x0011832C File Offset: 0x0011732C
		public X509StoreException(string message)
			: base(message)
		{
		}

		// Token: 0x06003337 RID: 13111 RVA: 0x00118340 File Offset: 0x00117340
		public X509StoreException(string message, Exception e)
			: base(message, e)
		{
		}
	}
}
