using System;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Ocsp
{
	// Token: 0x0200057E RID: 1406
	public class Req : X509ExtensionBase
	{
		// Token: 0x06002C02 RID: 11266 RVA: 0x000E78B4 File Offset: 0x000E68B4
		public Req(Request req)
		{
			this.req = req;
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x000E78D0 File Offset: 0x000E68D0
		public CertificateID GetCertID()
		{
			return new CertificateID(this.req.ReqCert);
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06002C04 RID: 11268 RVA: 0x000E78F0 File Offset: 0x000E68F0
		public X509Extensions SingleRequestExtensions
		{
			get
			{
				return this.req.SingleRequestExtensions;
			}
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x000E7908 File Offset: 0x000E6908
		protected override X509Extensions GetX509Extensions()
		{
			return this.SingleRequestExtensions;
		}

		// Token: 0x0400161D RID: 5661
		private Request req;
	}
}
