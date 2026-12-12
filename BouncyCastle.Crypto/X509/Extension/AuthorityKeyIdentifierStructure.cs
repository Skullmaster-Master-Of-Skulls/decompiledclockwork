using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;

namespace Org.BouncyCastle.X509.Extension
{
	// Token: 0x02000652 RID: 1618
	public class AuthorityKeyIdentifierStructure : AuthorityKeyIdentifier
	{
		// Token: 0x06003327 RID: 13095 RVA: 0x00117F18 File Offset: 0x00116F18
		public AuthorityKeyIdentifierStructure(Asn1OctetString encodedValue)
			: base((Asn1Sequence)X509ExtensionUtilities.FromExtensionValue(encodedValue))
		{
		}

		// Token: 0x06003328 RID: 13096 RVA: 0x00117F38 File Offset: 0x00116F38
		private static Asn1Sequence FromCertificate(X509Certificate certificate)
		{
			Asn1Sequence asn1Sequence;
			try
			{
				GeneralName generalName = new GeneralName(PrincipalUtilities.GetIssuerX509Principal(certificate));
				if (certificate.Version == 3)
				{
					Asn1OctetString extensionValue = certificate.GetExtensionValue(X509Extensions.SubjectKeyIdentifier);
					if (extensionValue != null)
					{
						Asn1OctetString asn1OctetString = (Asn1OctetString)X509ExtensionUtilities.FromExtensionValue(extensionValue);
						return (Asn1Sequence)new AuthorityKeyIdentifier(asn1OctetString.GetOctets(), new GeneralNames(generalName), certificate.SerialNumber).ToAsn1Object();
					}
				}
				SubjectPublicKeyInfo subjectPublicKeyInfo = SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(certificate.GetPublicKey());
				asn1Sequence = (Asn1Sequence)new AuthorityKeyIdentifier(subjectPublicKeyInfo, new GeneralNames(generalName), certificate.SerialNumber).ToAsn1Object();
			}
			catch (Exception ex)
			{
				throw new CertificateParsingException("Exception extracting certificate details", ex);
			}
			return asn1Sequence;
		}

		// Token: 0x06003329 RID: 13097 RVA: 0x00117FF4 File Offset: 0x00116FF4
		private static Asn1Sequence FromKey(AsymmetricKeyParameter pubKey)
		{
			Asn1Sequence asn1Sequence;
			try
			{
				SubjectPublicKeyInfo subjectPublicKeyInfo = SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(pubKey);
				asn1Sequence = (Asn1Sequence)new AuthorityKeyIdentifier(subjectPublicKeyInfo).ToAsn1Object();
			}
			catch (Exception ex)
			{
				throw new InvalidKeyException("can't process key: " + ex);
			}
			return asn1Sequence;
		}

		// Token: 0x0600332A RID: 13098 RVA: 0x0011804C File Offset: 0x0011704C
		public AuthorityKeyIdentifierStructure(X509Certificate certificate)
			: base(AuthorityKeyIdentifierStructure.FromCertificate(certificate))
		{
		}

		// Token: 0x0600332B RID: 13099 RVA: 0x00118068 File Offset: 0x00117068
		public AuthorityKeyIdentifierStructure(AsymmetricKeyParameter pubKey)
			: base(AuthorityKeyIdentifierStructure.FromKey(pubKey))
		{
		}
	}
}
