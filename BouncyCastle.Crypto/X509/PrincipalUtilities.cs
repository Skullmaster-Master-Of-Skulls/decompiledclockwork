using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security.Certificates;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000663 RID: 1635
	public class PrincipalUtilities
	{
		// Token: 0x060033B3 RID: 13235 RVA: 0x00119BC8 File Offset: 0x00118BC8
		public static X509Name GetIssuerX509Principal(X509Certificate cert)
		{
			X509Name issuer;
			try
			{
				TbsCertificateStructure instance = TbsCertificateStructure.GetInstance(Asn1Object.FromByteArray(cert.GetTbsCertificate()));
				issuer = instance.Issuer;
			}
			catch (Exception ex)
			{
				throw new CertificateEncodingException("Could not extract issuer", ex);
			}
			return issuer;
		}

		// Token: 0x060033B4 RID: 13236 RVA: 0x00119C1C File Offset: 0x00118C1C
		public static X509Name GetSubjectX509Principal(X509Certificate cert)
		{
			X509Name subject;
			try
			{
				TbsCertificateStructure instance = TbsCertificateStructure.GetInstance(Asn1Object.FromByteArray(cert.GetTbsCertificate()));
				subject = instance.Subject;
			}
			catch (Exception ex)
			{
				throw new CertificateEncodingException("Could not extract subject", ex);
			}
			return subject;
		}

		// Token: 0x060033B5 RID: 13237 RVA: 0x00119C70 File Offset: 0x00118C70
		public static X509Name GetIssuerX509Principal(X509Crl crl)
		{
			X509Name issuer;
			try
			{
				TbsCertificateList instance = TbsCertificateList.GetInstance(Asn1Object.FromByteArray(crl.GetTbsCertList()));
				issuer = instance.Issuer;
			}
			catch (Exception ex)
			{
				throw new CrlException("Could not extract issuer", ex);
			}
			return issuer;
		}
	}
}
