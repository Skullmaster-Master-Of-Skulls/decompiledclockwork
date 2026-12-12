using System;

namespace Org.BouncyCastle.Asn1.X509
{
	/// This class helps to support crossCerfificatePairs in a LDAP directory
	/// according RFC 2587
	///
	/// <pre>
	///     crossCertificatePairATTRIBUTE::={
	///       WITH SYNTAX   CertificatePair
	///       EQUALITY MATCHING RULE certificatePairExactMatch
	///       ID joint-iso-ccitt(2) ds(5) attributeType(4) crossCertificatePair(40)}
	/// </pre>
	///
	/// <blockquote> The forward elements of the crossCertificatePair attribute of a
	/// CA's directory entry shall be used to store all, except self-issued
	/// certificates issued to this CA. Optionally, the reverse elements of the
	/// crossCertificatePair attribute, of a CA's directory entry may contain a
	/// subset of certificates issued by this CA to other CAs. When both the forward
	/// and the reverse elements are present in a single attribute value, issuer name
	/// in one certificate shall match the subject name in the other and vice versa,
	/// and the subject public key in one certificate shall be capable of verifying
	/// the digital signature on the other certificate and vice versa.
	///
	/// When a reverse element is present, the forward element value and the reverse
	/// element value need not be stored in the same attribute value; in other words,
	/// they can be stored in either a single attribute value or two attribute
	/// values. </blockquote>
	///
	/// <pre>
	///       CertificatePair ::= SEQUENCE {
	///         forward		[0]	Certificate OPTIONAL,
	///         reverse		[1]	Certificate OPTIONAL,
	///         -- at least one of the pair shall be present -- }
	/// </pre>
	// Token: 0x020005B8 RID: 1464
	public class CertificatePair : Asn1Encodable
	{
		// Token: 0x06003264 RID: 12900 RVA: 0x00138C28 File Offset: 0x00137C28
		public static CertificatePair GetInstance(object obj)
		{
			if (obj == null || obj is CertificatePair)
			{
				return (CertificatePair)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CertificatePair((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + obj.GetType().Name, "obj");
		}

		/// Constructor from Asn1Sequence.
		/// <p />
		/// The sequence is of type CertificatePair:
		/// <p />
		/// <pre>
		///       CertificatePair ::= SEQUENCE {
		///         forward		[0]	Certificate OPTIONAL,
		///         reverse		[1]	Certificate OPTIONAL,
		///         -- at least one of the pair shall be present -- }
		/// </pre>
		///
		/// @param seq The ASN.1 sequence.
		// Token: 0x06003265 RID: 12901 RVA: 0x00138C7C File Offset: 0x00137C7C
		private CertificatePair(Asn1Sequence seq)
		{
			if (seq.Count != 1 && seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			foreach (object obj in seq)
			{
				Asn1TaggedObject instance = Asn1TaggedObject.GetInstance(obj);
				if (instance.TagNo == 0)
				{
					this.forward = X509CertificateStructure.GetInstance(instance, true);
				}
				else
				{
					if (instance.TagNo != 1)
					{
						throw new ArgumentException("Bad tag number: " + instance.TagNo);
					}
					this.reverse = X509CertificateStructure.GetInstance(instance, true);
				}
			}
		}

		/// Constructor from a given details.
		///
		/// @param forward Certificates issued to this CA.
		/// @param reverse Certificates issued by this CA to other CAs.
		// Token: 0x06003266 RID: 12902 RVA: 0x00138D50 File Offset: 0x00137D50
		public CertificatePair(X509CertificateStructure forward, X509CertificateStructure reverse)
		{
			this.forward = forward;
			this.reverse = reverse;
		}

		/// Produce an object suitable for an Asn1OutputStream.
		/// <p />
		/// Returns:
		/// <p />
		/// <pre>
		///       CertificatePair ::= SEQUENCE {
		///         forward		[0]	Certificate OPTIONAL,
		///         reverse		[1]	Certificate OPTIONAL,
		///         -- at least one of the pair shall be present -- }
		/// </pre>
		///
		/// @return a DERObject
		// Token: 0x06003267 RID: 12903 RVA: 0x00138D68 File Offset: 0x00137D68
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.forward != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(0, this.forward)
				});
			}
			if (this.reverse != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(1, this.reverse)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		/// @return Returns the forward.
		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06003268 RID: 12904 RVA: 0x00138DD1 File Offset: 0x00137DD1
		public X509CertificateStructure Forward
		{
			get
			{
				return this.forward;
			}
		}

		/// @return Returns the reverse.
		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06003269 RID: 12905 RVA: 0x00138DD9 File Offset: 0x00137DD9
		public X509CertificateStructure Reverse
		{
			get
			{
				return this.reverse;
			}
		}

		// Token: 0x04002280 RID: 8832
		private X509CertificateStructure forward;

		// Token: 0x04002281 RID: 8833
		private X509CertificateStructure reverse;
	}
}
