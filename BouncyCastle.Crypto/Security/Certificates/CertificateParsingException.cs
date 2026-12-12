using System;

namespace Org.BouncyCastle.Security.Certificates
{
	// Token: 0x020005EE RID: 1518
	[Serializable]
	public class CertificateParsingException : CertificateException
	{
		// Token: 0x06002FF7 RID: 12279 RVA: 0x001015D0 File Offset: 0x001005D0
		public CertificateParsingException()
		{
		}

		// Token: 0x06002FF8 RID: 12280 RVA: 0x001015E4 File Offset: 0x001005E4
		public CertificateParsingException(string message)
			: base(message)
		{
		}

		// Token: 0x06002FF9 RID: 12281 RVA: 0x001015F8 File Offset: 0x001005F8
		public CertificateParsingException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
