using System;

namespace Org.BouncyCastle.Security.Certificates
{
	// Token: 0x020005EA RID: 1514
	[Serializable]
	public class CertificateException : GeneralSecurityException
	{
		// Token: 0x06002FEB RID: 12267 RVA: 0x001014D0 File Offset: 0x001004D0
		public CertificateException()
		{
		}

		// Token: 0x06002FEC RID: 12268 RVA: 0x001014E4 File Offset: 0x001004E4
		public CertificateException(string message)
			: base(message)
		{
		}

		// Token: 0x06002FED RID: 12269 RVA: 0x001014F8 File Offset: 0x001004F8
		public CertificateException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
