using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000012 RID: 18
	public class CmpCertificate : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x06000050 RID: 80 RVA: 0x00003198 File Offset: 0x00002198
		public CmpCertificate(AttributeCertificate x509v2AttrCert)
		{
			this.x509v2AttrCert = x509v2AttrCert;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000031B4 File Offset: 0x000021B4
		public CmpCertificate(X509CertificateStructure x509v3PKCert)
		{
			if (x509v3PKCert.Version != 3)
			{
				throw new ArgumentException("only version 3 certificates allowed", "x509v3PKCert");
			}
			this.x509v3PKCert = x509v3PKCert;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000031E8 File Offset: 0x000021E8
		public static CmpCertificate GetInstance(object obj)
		{
			if (obj is CmpCertificate)
			{
				return (CmpCertificate)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CmpCertificate(X509CertificateStructure.GetInstance(obj));
			}
			if (obj is Asn1TaggedObject)
			{
				return new CmpCertificate(AttributeCertificate.GetInstance(((Asn1TaggedObject)obj).GetObject()));
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003250 File Offset: 0x00002250
		public virtual bool IsX509v3PKCert
		{
			get
			{
				return this.x509v3PKCert != null;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000054 RID: 84 RVA: 0x0000326C File Offset: 0x0000226C
		public virtual X509CertificateStructure X509v3PKCert
		{
			get
			{
				return this.x509v3PKCert;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00003280 File Offset: 0x00002280
		public virtual AttributeCertificate X509v2AttrCert
		{
			get
			{
				return this.x509v2AttrCert;
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003294 File Offset: 0x00002294
		public override Asn1Object ToAsn1Object()
		{
			if (this.x509v2AttrCert != null)
			{
				return new DerTaggedObject(true, 1, this.x509v2AttrCert);
			}
			return this.x509v3PKCert.ToAsn1Object();
		}

		// Token: 0x0400002F RID: 47
		private readonly X509CertificateStructure x509v3PKCert;

		// Token: 0x04000030 RID: 48
		private readonly AttributeCertificate x509v2AttrCert;
	}
}
