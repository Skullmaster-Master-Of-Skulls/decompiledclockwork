using System;

namespace Org.BouncyCastle.Security.Certificates
{
	// Token: 0x020005ED RID: 1517
	[Serializable]
	public class CertificateNotYetValidException : CertificateException
	{
		// Token: 0x06002FF4 RID: 12276 RVA: 0x00101590 File Offset: 0x00100590
		public CertificateNotYetValidException()
		{
		}

		// Token: 0x06002FF5 RID: 12277 RVA: 0x001015A4 File Offset: 0x001005A4
		public CertificateNotYetValidException(string message)
			: base(message)
		{
		}

		// Token: 0x06002FF6 RID: 12278 RVA: 0x001015B8 File Offset: 0x001005B8
		public CertificateNotYetValidException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
