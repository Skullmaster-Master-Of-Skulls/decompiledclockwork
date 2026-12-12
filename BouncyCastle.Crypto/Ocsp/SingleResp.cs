using System;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities.Date;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Ocsp
{
	// Token: 0x02000582 RID: 1410
	public class SingleResp : X509ExtensionBase
	{
		// Token: 0x06002C18 RID: 11288 RVA: 0x000E7BE0 File Offset: 0x000E6BE0
		public SingleResp(SingleResponse resp)
		{
			this.resp = resp;
		}

		// Token: 0x06002C19 RID: 11289 RVA: 0x000E7BFC File Offset: 0x000E6BFC
		public CertificateID GetCertID()
		{
			return new CertificateID(this.resp.CertId);
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x000E7C1C File Offset: 0x000E6C1C
		public object GetCertStatus()
		{
			CertStatus certStatus = this.resp.CertStatus;
			if (certStatus.TagNo == 0)
			{
				return null;
			}
			if (certStatus.TagNo == 1)
			{
				return new RevokedStatus(RevokedInfo.GetInstance(certStatus.Status));
			}
			return new UnknownStatus();
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06002C1B RID: 11291 RVA: 0x000E7C60 File Offset: 0x000E6C60
		public DateTime ThisUpdate
		{
			get
			{
				return this.resp.ThisUpdate.ToDateTime();
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06002C1C RID: 11292 RVA: 0x000E7C80 File Offset: 0x000E6C80
		public DateTimeObject NextUpdate
		{
			get
			{
				if (this.resp.NextUpdate != null)
				{
					return new DateTimeObject(this.resp.NextUpdate.ToDateTime());
				}
				return null;
			}
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06002C1D RID: 11293 RVA: 0x000E7CB4 File Offset: 0x000E6CB4
		public X509Extensions SingleExtensions
		{
			get
			{
				return this.resp.SingleExtensions;
			}
		}

		// Token: 0x06002C1E RID: 11294 RVA: 0x000E7CCC File Offset: 0x000E6CCC
		protected override X509Extensions GetX509Extensions()
		{
			return this.SingleExtensions;
		}

		// Token: 0x04001621 RID: 5665
		internal readonly SingleResponse resp;
	}
}
