using System;

namespace Org.BouncyCastle.Security.Certificates
{
	// Token: 0x020005EB RID: 1515
	[Serializable]
	public class CertificateEncodingException : CertificateException
	{
		// Token: 0x06002FEE RID: 12270 RVA: 0x00101510 File Offset: 0x00100510
		public CertificateEncodingException()
		{
		}

		// Token: 0x06002FEF RID: 12271 RVA: 0x00101524 File Offset: 0x00100524
		public CertificateEncodingException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06002FF0 RID: 12272 RVA: 0x00101538 File Offset: 0x00100538
		public CertificateEncodingException(string msg, Exception e)
			: base(msg, e)
		{
		}
	}
}
