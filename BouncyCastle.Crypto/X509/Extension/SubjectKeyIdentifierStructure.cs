using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security.Certificates;

namespace Org.BouncyCastle.X509.Extension
{
	// Token: 0x02000653 RID: 1619
	public class SubjectKeyIdentifierStructure : SubjectKeyIdentifier
	{
		// Token: 0x0600332C RID: 13100 RVA: 0x00118084 File Offset: 0x00117084
		public SubjectKeyIdentifierStructure(Asn1OctetString encodedValue)
			: base((Asn1OctetString)X509ExtensionUtilities.FromExtensionValue(encodedValue))
		{
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x001180A4 File Offset: 0x001170A4
		private static Asn1OctetString FromPublicKey(AsymmetricKeyParameter pubKey)
		{
			Asn1OctetString asn1OctetString;
			try
			{
				SubjectPublicKeyInfo subjectPublicKeyInfo = SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(pubKey);
				asn1OctetString = (Asn1OctetString)new SubjectKeyIdentifier(subjectPublicKeyInfo).ToAsn1Object();
			}
			catch (Exception ex)
			{
				throw new CertificateParsingException("Exception extracting certificate details: " + ex.ToString());
			}
			return asn1OctetString;
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x00118100 File Offset: 0x00117100
		public SubjectKeyIdentifierStructure(AsymmetricKeyParameter pubKey)
			: base(SubjectKeyIdentifierStructure.FromPublicKey(pubKey))
		{
		}
	}
}
