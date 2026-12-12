using System;

namespace Org.BouncyCastle.Asn1.IsisMtt
{
	// Token: 0x02000311 RID: 785
	public abstract class IsisMttObjectIdentifiers
	{
		// Token: 0x040013B6 RID: 5046
		public static readonly DerObjectIdentifier IdIsisMtt = new DerObjectIdentifier("1.3.36.8");

		// Token: 0x040013B7 RID: 5047
		public static readonly DerObjectIdentifier IdIsisMttCP = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMtt + ".1");

		/// The id-isismtt-cp-accredited OID indicates that the certificate is a
		/// qualified certificate according to Directive 1999/93/EC of the European
		/// Parliament and of the Council of 13 December 1999 on a Community
		/// Framework for Electronic Signatures, which additionally conforms the
		/// special requirements of the SigG and has been issued by an accredited CA.
		// Token: 0x040013B8 RID: 5048
		public static readonly DerObjectIdentifier IdIsisMttCPAccredited = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttCP + ".1");

		// Token: 0x040013B9 RID: 5049
		public static readonly DerObjectIdentifier IdIsisMttAT = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMtt + ".3");

		/// Certificate extensionDate of certificate generation
		///
		/// <pre>
		///             		DateOfCertGenSyntax ::= GeneralizedTime
		/// </pre>
		// Token: 0x040013BA RID: 5050
		public static readonly DerObjectIdentifier IdIsisMttATDateOfCertGen = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".1");

		/// Attribute to indicate that the certificate holder may sign in the name of
		/// a third person. May also be used as extension in a certificate.
		// Token: 0x040013BB RID: 5051
		public static readonly DerObjectIdentifier IdIsisMttATProcuration = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".2");

		/// Attribute to indicate admissions to certain professions. May be used as
		/// attribute in attribute certificate or as extension in a certificate
		// Token: 0x040013BC RID: 5052
		public static readonly DerObjectIdentifier IdIsisMttATAdmission = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".3");

		/// Monetary limit for transactions. The QcEuMonetaryLimit QC statement MUST
		/// be used in new certificates in place of the extension/attribute
		/// MonetaryLimit since January 1, 2004. For the sake of backward
		/// compatibility with certificates already in use, SigG conforming
		/// components MUST support MonetaryLimit (as well as QcEuLimitValue).
		// Token: 0x040013BD RID: 5053
		public static readonly DerObjectIdentifier IdIsisMttATMonetaryLimit = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".4");

		/// A declaration of majority. May be used as attribute in attribute
		/// certificate or as extension in a certificate
		// Token: 0x040013BE RID: 5054
		public static readonly DerObjectIdentifier IdIsisMttATDeclarationOfMajority = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".5");

		/// Serial number of the smart card containing the corresponding private key
		///
		/// <pre>
		///             		ICCSNSyntax ::= OCTET STRING (SIZE(8..20))
		/// </pre>
		// Token: 0x040013BF RID: 5055
		public static readonly DerObjectIdentifier IdIsisMttATIccsn = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".6");

		/// Reference for a file of a smartcard that stores the public key of this
		/// certificate and that is used as �security anchor�.
		///
		/// <pre>
		///             		PKReferenceSyntax ::= OCTET STRING (SIZE(20))
		/// </pre>
		// Token: 0x040013C0 RID: 5056
		public static readonly DerObjectIdentifier IdIsisMttATPKReference = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".7");

		/// Some other restriction regarding the usage of this certificate. May be
		/// used as attribute in attribute certificate or as extension in a
		/// certificate.
		///
		/// <pre>
		///             		RestrictionSyntax ::= DirectoryString (SIZE(1..1024))
		/// </pre>
		///
		/// @see Org.BouncyCastle.Asn1.IsisMtt.X509.Restriction
		// Token: 0x040013C1 RID: 5057
		public static readonly DerObjectIdentifier IdIsisMttATRestriction = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".8");

		/// (Single)Request extension: Clients may include this extension in a
		/// (single) Request to request the responder to send the certificate in the
		/// response message along with the status information. Besides the LDAP
		/// service, this extension provides another mechanism for the distribution
		/// of certificates, which MAY optionally be provided by certificate
		/// repositories.
		///
		/// <pre>
		///             		RetrieveIfAllowed ::= BOOLEAN
		/// </pre>
		// Token: 0x040013C2 RID: 5058
		public static readonly DerObjectIdentifier IdIsisMttATRetrieveIfAllowed = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".9");

		/// SingleOCSPResponse extension: The certificate requested by the client by
		/// inserting the RetrieveIfAllowed extension in the request, will be
		/// returned in this extension.
		///
		/// @see Org.BouncyCastle.Asn1.IsisMtt.Ocsp.RequestedCertificate
		// Token: 0x040013C3 RID: 5059
		public static readonly DerObjectIdentifier IdIsisMttATRequestedCertificate = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".10");

		/// Base ObjectIdentifier for naming authorities
		// Token: 0x040013C4 RID: 5060
		public static readonly DerObjectIdentifier IdIsisMttATNamingAuthorities = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".11");

		/// SingleOCSPResponse extension: Date, when certificate has been published
		/// in the directory and status information has become available. Currently,
		/// accrediting authorities enforce that SigG-conforming OCSP servers include
		/// this extension in the responses.
		///
		/// <pre>
		///             		CertInDirSince ::= GeneralizedTime
		/// </pre>
		// Token: 0x040013C5 RID: 5061
		public static readonly DerObjectIdentifier IdIsisMttATCertInDirSince = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".12");

		/// Hash of a certificate in OCSP.
		///
		/// @see Org.BouncyCastle.Asn1.IsisMtt.Ocsp.CertHash
		// Token: 0x040013C6 RID: 5062
		public static readonly DerObjectIdentifier IdIsisMttATCertHash = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".13");

		/// <pre>
		///             		NameAtBirth ::= DirectoryString(SIZE(1..64)
		/// </pre>
		///
		/// Used in
		/// {@link Org.BouncyCastle.Asn1.X509.SubjectDirectoryAttributes SubjectDirectoryAttributes}
		// Token: 0x040013C7 RID: 5063
		public static readonly DerObjectIdentifier IdIsisMttATNameAtBirth = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".14");

		/// Some other information of non-restrictive nature regarding the usage of
		/// this certificate. May be used as attribute in atribute certificate or as
		/// extension in a certificate.
		///
		/// <pre>
		///               AdditionalInformationSyntax ::= DirectoryString (SIZE(1..2048))
		/// </pre>
		///
		/// @see Org.BouncyCastle.Asn1.IsisMtt.X509.AdditionalInformationSyntax
		// Token: 0x040013C8 RID: 5064
		public static readonly DerObjectIdentifier IdIsisMttATAdditionalInformation = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttAT + ".15");

		/// Indicates that an attribute certificate exists, which limits the
		/// usability of this public key certificate. Whenever verifying a signature
		/// with the help of this certificate, the content of the corresponding
		/// attribute certificate should be concerned. This extension MUST be
		/// included in a PKC, if a corresponding attribute certificate (having the
		/// PKC as base certificate) contains some attribute that restricts the
		/// usability of the PKC too. Attribute certificates with restricting content
		/// MUST always be included in the signed document.
		///
		/// <pre>
		///             		LiabilityLimitationFlagSyntax ::= BOOLEAN
		/// </pre>
		// Token: 0x040013C9 RID: 5065
		public static readonly DerObjectIdentifier IdIsisMttATLiabilityLimitationFlag = new DerObjectIdentifier("0.2.262.1.10.12.0");
	}
}
