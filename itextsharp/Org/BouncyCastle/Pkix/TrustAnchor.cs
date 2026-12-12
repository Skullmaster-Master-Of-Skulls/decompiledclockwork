using System;
using System.Text;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Pkix
{
	/// <summary>
	/// A trust anchor or most-trusted Certification Authority (CA).
	///
	/// This class represents a "most-trusted CA", which is used as a trust anchor
	/// for validating X.509 certification paths. A most-trusted CA includes the
	/// public key of the CA, the CA's name, and any constraints upon the set of
	/// paths which may be validated using this key. These parameters can be
	/// specified in the form of a trusted X509Certificate or as individual
	/// parameters.
	/// </summary>
	// Token: 0x02000543 RID: 1347
	public class TrustAnchor
	{
		/// <summary>
		/// Creates an instance of TrustAnchor with the specified X509Certificate and
		/// optional name constraints, which are intended to be used as additional
		/// constraints when validating an X.509 certification path.
		///             	The name constraints are specified as a byte array. This byte array
		///             	should contain the DER encoded form of the name constraints, as they
		///             	would appear in the NameConstraints structure defined in RFC 2459 and
		///             	X.509. The ASN.1 definition of this structure appears below.
		///
		///             	<pre>
		///             	NameConstraints ::= SEQUENCE {
		///             		permittedSubtrees       [0]     GeneralSubtrees OPTIONAL,
		///             		excludedSubtrees        [1]     GeneralSubtrees OPTIONAL }
		///
		/// GeneralSubtrees ::= SEQUENCE SIZE (1..MAX) OF GeneralSubtree
		///
		///             		GeneralSubtree ::= SEQUENCE {
		///             		base                    GeneralName,
		///             		minimum         [0]     BaseDistance DEFAULT 0,
		///             		maximum         [1]     BaseDistance OPTIONAL }
		///
		///             		BaseDistance ::= INTEGER (0..MAX)
		///
		///             		GeneralName ::= CHOICE {
		///             		otherName                       [0]     OtherName,
		///             		rfc822Name                      [1]     IA5String,
		///             		dNSName                         [2]     IA5String,
		///             		x400Address                     [3]     ORAddress,
		///             		directoryName                   [4]     Name,
		///             		ediPartyName                    [5]     EDIPartyName,
		///             		uniformResourceIdentifier       [6]     IA5String,
		///             		iPAddress                       [7]     OCTET STRING,
		///             		registeredID                    [8]     OBJECT IDENTIFIER}
		///             	</pre>
		///
		///             	Note that the name constraints byte array supplied is cloned to protect
		///             	against subsequent modifications.
		/// </summary>
		/// <param name="trustedCert">a trusted X509Certificate</param>
		/// <param name="nameConstraints">a byte array containing the ASN.1 DER encoding of a
		/// NameConstraints extension to be used for checking name
		/// constraints. Only the value of the extension is included, not
		/// the OID or criticality flag. Specify null to omit the
		/// parameter.</param>
		/// <exception cref="T:System.ArgumentNullException">if the specified X509Certificate is null</exception>
		// Token: 0x06002E47 RID: 11847 RVA: 0x0011E5A3 File Offset: 0x0011D5A3
		public TrustAnchor(X509Certificate trustedCert, byte[] nameConstraints)
		{
			if (trustedCert == null)
			{
				throw new ArgumentNullException("trustedCert");
			}
			this.trustedCert = trustedCert;
			this.pubKey = null;
			this.caName = null;
			this.caPrincipal = null;
			this.setNameConstraints(nameConstraints);
		}

		/// <summary>
		/// Creates an instance of <c>TrustAnchor</c> where the
		/// most-trusted CA is specified as an X500Principal and public key.
		/// </summary>
		/// <remarks>
		/// <p>
		/// Name constraints are an optional parameter, and are intended to be used
		/// as additional constraints when validating an X.509 certification path.
		/// </p><p>
		/// The name constraints are specified as a byte array. This byte array
		/// contains the DER encoded form of the name constraints, as they
		/// would appear in the NameConstraints structure defined in RFC 2459
		/// and X.509. The ASN.1 notation for this structure is supplied in the
		/// documentation for the other constructors.
		/// </p><p>
		/// Note that the name constraints byte array supplied here is cloned to
		/// protect against subsequent modifications.
		/// </p>
		/// </remarks>
		/// <param name="caPrincipal">the name of the most-trusted CA as X509Name</param>
		/// <param name="pubKey">the public key of the most-trusted CA</param>
		/// <param name="nameConstraints">
		/// a byte array containing the ASN.1 DER encoding of a NameConstraints extension to
		/// be used for checking name constraints. Only the value of the extension is included,
		/// not the OID or criticality flag. Specify <c>null</c> to omit the parameter.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// if <c>caPrincipal</c> or <c>pubKey</c> is null
		/// </exception>
		// Token: 0x06002E48 RID: 11848 RVA: 0x0011E5DC File Offset: 0x0011D5DC
		public TrustAnchor(X509Name caPrincipal, AsymmetricKeyParameter pubKey, byte[] nameConstraints)
		{
			if (caPrincipal == null)
			{
				throw new ArgumentNullException("caPrincipal");
			}
			if (pubKey == null)
			{
				throw new ArgumentNullException("pubKey");
			}
			this.trustedCert = null;
			this.caPrincipal = caPrincipal;
			this.caName = caPrincipal.ToString();
			this.pubKey = pubKey;
			this.setNameConstraints(nameConstraints);
		}

		/// <summary>
		/// Creates an instance of <code>TrustAnchor</code> where the most-trusted
		/// CA is specified as a distinguished name and public key. Name constraints
		/// are an optional parameter, and are intended to be used as additional
		/// constraints when validating an X.509 certification path.
		/// <br />
		/// The name constraints are specified as a byte array. This byte array
		/// contains the DER encoded form of the name constraints, as they would
		/// appear in the NameConstraints structure defined in RFC 2459 and X.509.
		/// </summary>
		/// <param name="caName">the X.500 distinguished name of the most-trusted CA in RFC
		/// 2253 string format</param>
		/// <param name="pubKey">the public key of the most-trusted CA</param>
		/// <param name="nameConstraints">a byte array containing the ASN.1 DER encoding of a
		/// NameConstraints extension to be used for checking name
		/// constraints. Only the value of the extension is included, not 
		/// the OID or criticality flag. Specify null to omit the 
		/// parameter.</param>
		/// throws NullPointerException, IllegalArgumentException
		// Token: 0x06002E49 RID: 11849 RVA: 0x0011E634 File Offset: 0x0011D634
		public TrustAnchor(string caName, AsymmetricKeyParameter pubKey, byte[] nameConstraints)
		{
			if (caName == null)
			{
				throw new ArgumentNullException("caName");
			}
			if (pubKey == null)
			{
				throw new ArgumentNullException("pubKey");
			}
			if (caName.Length == 0)
			{
				throw new ArgumentException("caName can not be an empty string");
			}
			this.caPrincipal = new X509Name(caName);
			this.pubKey = pubKey;
			this.caName = caName;
			this.trustedCert = null;
			this.setNameConstraints(nameConstraints);
		}

		/// <summary>
		/// Returns the most-trusted CA certificate.
		/// </summary>
		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06002E4A RID: 11850 RVA: 0x0011E69E File Offset: 0x0011D69E
		public X509Certificate TrustedCert
		{
			get
			{
				return this.trustedCert;
			}
		}

		/// <summary>
		/// Returns the name of the most-trusted CA as an X509Name.
		/// </summary>
		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06002E4B RID: 11851 RVA: 0x0011E6A6 File Offset: 0x0011D6A6
		public X509Name CA
		{
			get
			{
				return this.caPrincipal;
			}
		}

		/// <summary>
		/// Returns the name of the most-trusted CA in RFC 2253 string format.
		/// </summary>
		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06002E4C RID: 11852 RVA: 0x0011E6AE File Offset: 0x0011D6AE
		public string CAName
		{
			get
			{
				return this.caName;
			}
		}

		/// <summary>
		/// Returns the public key of the most-trusted CA.
		/// </summary>
		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06002E4D RID: 11853 RVA: 0x0011E6B6 File Offset: 0x0011D6B6
		public AsymmetricKeyParameter CAPublicKey
		{
			get
			{
				return this.pubKey;
			}
		}

		/// <summary>
		/// Decode the name constraints and clone them if not null.
		/// </summary>
		// Token: 0x06002E4E RID: 11854 RVA: 0x0011E6BE File Offset: 0x0011D6BE
		private void setNameConstraints(byte[] bytes)
		{
			if (bytes == null)
			{
				this.ncBytes = null;
				this.nc = null;
				return;
			}
			this.ncBytes = (byte[])bytes.Clone();
			this.nc = NameConstraints.GetInstance(Asn1Object.FromByteArray(bytes));
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06002E4F RID: 11855 RVA: 0x0011E6F4 File Offset: 0x0011D6F4
		public byte[] GetNameConstraints
		{
			get
			{
				return Arrays.Clone(this.ncBytes);
			}
		}

		/// <summary>
		/// Returns a formatted string describing the <code>TrustAnchor</code>.
		/// </summary>
		/// <returns>a formatted string describing the <code>TrustAnchor</code></returns>
		// Token: 0x06002E50 RID: 11856 RVA: 0x0011E704 File Offset: 0x0011D704
		public override string ToString()
		{
			string newLine = Platform.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			stringBuilder.Append(newLine);
			if (this.pubKey != null)
			{
				stringBuilder.Append("  Trusted CA Public Key: ").Append(this.pubKey).Append(newLine);
				stringBuilder.Append("  Trusted CA Issuer Name: ").Append(this.caName).Append(newLine);
			}
			else
			{
				stringBuilder.Append("  Trusted CA cert: ").Append(this.TrustedCert).Append(newLine);
			}
			if (this.nc != null)
			{
				stringBuilder.Append("  Name Constraints: ").Append(this.nc).Append(newLine);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04001FFD RID: 8189
		private readonly AsymmetricKeyParameter pubKey;

		// Token: 0x04001FFE RID: 8190
		private readonly string caName;

		// Token: 0x04001FFF RID: 8191
		private readonly X509Name caPrincipal;

		// Token: 0x04002000 RID: 8192
		private readonly X509Certificate trustedCert;

		// Token: 0x04002001 RID: 8193
		private byte[] ncBytes;

		// Token: 0x04002002 RID: 8194
		private NameConstraints nc;
	}
}
