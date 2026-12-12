using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security.Certificates;

namespace Org.BouncyCastle.X509
{
	/// <remarks>
	/// A utility class that will extract X509Principal objects from X.509 certificates.
	/// <p>
	/// Use this in preference to trying to recreate a principal from a string, not all
	/// DNs are what they should be, so it's best to leave them encoded where they
	/// can be.</p>
	/// </remarks>
	// Token: 0x020000FE RID: 254
	public class PrincipalUtilities
	{
		/// <summary>Return the issuer of the given cert as an X509Principal.</summary>
		// Token: 0x06000A1B RID: 2587 RVA: 0x0003363C File Offset: 0x0003263C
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

		/// <summary>Return the subject of the given cert as an X509Principal.</summary>
		// Token: 0x06000A1C RID: 2588 RVA: 0x00033684 File Offset: 0x00032684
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

		/// <summary>Return the issuer of the given CRL as an X509Principal.</summary>
		// Token: 0x06000A1D RID: 2589 RVA: 0x000336CC File Offset: 0x000326CC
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
