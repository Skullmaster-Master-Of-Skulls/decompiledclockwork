using System;

namespace Org.BouncyCastle.X509.Store
{
	// Token: 0x02000658 RID: 1624
	[Serializable]
	public class NoSuchStoreException : X509StoreException
	{
		// Token: 0x06003338 RID: 13112 RVA: 0x00118358 File Offset: 0x00117358
		public NoSuchStoreException()
		{
		}

		// Token: 0x06003339 RID: 13113 RVA: 0x0011836C File Offset: 0x0011736C
		public NoSuchStoreException(string message)
			: base(message)
		{
		}

		// Token: 0x0600333A RID: 13114 RVA: 0x00118380 File Offset: 0x00117380
		public NoSuchStoreException(string message, Exception e)
			: base(message, e)
		{
		}
	}
}
