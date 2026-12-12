using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;

namespace Org.BouncyCastle.X509.Extension
{
	/// <remarks>A high level authority key identifier.</remarks>
	// Token: 0x020004FA RID: 1274
	public class AuthorityKeyIdentifierStructure : AuthorityKeyIdentifier
	{
		/// Constructor which will take the byte[] returned from getExtensionValue()
		///
		/// @param encodedValue a DER octet encoded string with the extension structure in it.
		/// @throws IOException on parsing errors.
		// Token: 0x06002B93 RID: 11155 RVA: 0x00108315 File Offset: 0x00107315
		public AuthorityKeyIdentifierStructure(Asn1OctetString encodedValue)
			: base((Asn1Sequence)X509ExtensionUtilities.FromExtensionValue(encodedValue))
		{
		}

		// Token: 0x06002B94 RID: 11156 RVA: 0x00108328 File Offset: 0x00107328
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

		// Token: 0x06002B95 RID: 11157 RVA: 0x001083D8 File Offset: 0x001073D8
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

		/// Create an AuthorityKeyIdentifier using the passed in certificate's public
		/// key, issuer and serial number.
		///
		/// @param certificate the certificate providing the information.
		/// @throws CertificateParsingException if there is a problem processing the certificate
		// Token: 0x06002B96 RID: 11158 RVA: 0x00108424 File Offset: 0x00107424
		public AuthorityKeyIdentifierStructure(X509Certificate certificate)
			: base(AuthorityKeyIdentifierStructure.FromCertificate(certificate))
		{
		}

		/// Create an AuthorityKeyIdentifier using just the hash of the
		/// public key.
		///
		/// @param pubKey the key to generate the hash from.
		/// @throws InvalidKeyException if there is a problem using the key.
		// Token: 0x06002B97 RID: 11159 RVA: 0x00108432 File Offset: 0x00107432
		public AuthorityKeyIdentifierStructure(AsymmetricKeyParameter pubKey)
			: base(AuthorityKeyIdentifierStructure.FromKey(pubKey))
		{
		}
	}
}
