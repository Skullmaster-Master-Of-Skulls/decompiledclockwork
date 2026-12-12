using System;

namespace Org.BouncyCastle.Security.Certificates
{
	// Token: 0x020005EC RID: 1516
	[Serializable]
	public class CertificateExpiredException : CertificateException
	{
		// Token: 0x06002FF1 RID: 12273 RVA: 0x00101550 File Offset: 0x00100550
		public CertificateExpiredException()
		{
		}

		// Token: 0x06002FF2 RID: 12274 RVA: 0x00101564 File Offset: 0x00100564
		public CertificateExpiredException(string message)
			: base(message)
		{
		}

		// Token: 0x06002FF3 RID: 12275 RVA: 0x00101578 File Offset: 0x00100578
		public CertificateExpiredException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
