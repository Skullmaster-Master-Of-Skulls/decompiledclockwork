using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.CmsSigner" /> class provides signing functionality.</summary>
	// Token: 0x0200006E RID: 110
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class CmsSigner
	{
		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.CmsSigner.#ctor" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.CmsSigner" /> class by using a default subject identifier type.</summary>
		// Token: 0x0600043B RID: 1083 RVA: 0x0001633C File Offset: 0x0001453C
		public CmsSigner()
			: this(SubjectIdentifierType.IssuerAndSerialNumber, null)
		{
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.CmsSigner.#ctor(System.Security.Cryptography.Pkcs.SubjectIdentifierType)" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.CmsSigner" /> class with the specified subject identifier type.</summary>
		/// <param name="signerIdentifierType">A member of the <see cref="T:System.Security.Cryptography.Pkcs.SubjectIdentifierType" /> enumeration that specifies the signer identifier type.</param>
		// Token: 0x0600043C RID: 1084 RVA: 0x00016346 File Offset: 0x00014546
		public CmsSigner(SubjectIdentifierType signerIdentifierType)
			: this(signerIdentifierType, null)
		{
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.CmsSigner.#ctor(System.Security.Cryptography.X509Certificates.X509Certificate2)" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.CmsSigner" /> class with the specified signing certificate.</summary>
		/// <param name="certificate">An    <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> object that represents the signing certificate.</param>
		// Token: 0x0600043D RID: 1085 RVA: 0x00016350 File Offset: 0x00014550
		public CmsSigner(X509Certificate2 certificate)
			: this(SubjectIdentifierType.IssuerAndSerialNumber, certificate)
		{
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.CmsSigner.#ctor(System.Security.Cryptography.CspParameters)" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.CmsSigner" /> class with the specified cryptographic service provider (CSP) parameters. <see cref="M:System.Security.Cryptography.Pkcs.CmsSigner.#ctor(System.Security.Cryptography.CspParameters)" /> is useful when you know the specific CSP and private key to use for signing.</summary>
		/// <param name="parameters">A <see cref="T:System.Security.Cryptography.CspParameters" /> object that represents the set of CSP parameters to use.</param>
		// Token: 0x0600043E RID: 1086 RVA: 0x0001635A File Offset: 0x0001455A
		[SecuritySafeCritical]
		public CmsSigner(CspParameters parameters)
			: this(SubjectIdentifierType.SubjectKeyIdentifier, PkcsUtils.CreateDummyCertificate(parameters))
		{
			this.m_dummyCert = true;
			this.IncludeOption = X509IncludeOption.None;
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.CmsSigner.#ctor(System.Security.Cryptography.Pkcs.SubjectIdentifierType,System.Security.Cryptography.X509Certificates.X509Certificate2)" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.CmsSigner" /> class with the specified signer identifier type and signing certificate.</summary>
		/// <param name="signerIdentifierType">A member of the <see cref="T:System.Security.Cryptography.Pkcs.SubjectIdentifierType" /> enumeration that specifies the signer identifier type.</param>
		/// <param name="certificate">An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> object that represents the signing certificate.</param>
		// Token: 0x0600043F RID: 1087 RVA: 0x00016378 File Offset: 0x00014578
		public CmsSigner(SubjectIdentifierType signerIdentifierType, X509Certificate2 certificate)
		{
			switch (signerIdentifierType)
			{
			case SubjectIdentifierType.Unknown:
				this.SignerIdentifierType = SubjectIdentifierType.IssuerAndSerialNumber;
				this.IncludeOption = X509IncludeOption.ExcludeRoot;
				break;
			case SubjectIdentifierType.IssuerAndSerialNumber:
				this.SignerIdentifierType = signerIdentifierType;
				this.IncludeOption = X509IncludeOption.ExcludeRoot;
				break;
			case SubjectIdentifierType.SubjectKeyIdentifier:
				this.SignerIdentifierType = signerIdentifierType;
				this.IncludeOption = X509IncludeOption.ExcludeRoot;
				break;
			case SubjectIdentifierType.NoSignature:
				this.SignerIdentifierType = signerIdentifierType;
				this.IncludeOption = X509IncludeOption.None;
				break;
			default:
				this.SignerIdentifierType = SubjectIdentifierType.IssuerAndSerialNumber;
				this.IncludeOption = X509IncludeOption.ExcludeRoot;
				break;
			}
			this.Certificate = certificate;
			string text = (LocalAppContextSwitches.CmsUseInsecureHashAlgorithms ? "1.3.14.3.2.26" : "2.16.840.1.101.3.4.2.1");
			this.DigestAlgorithm = Oid.FromOidValue(text, OidGroup.HashAlgorithm);
			this.m_signedAttributes = new CryptographicAttributeObjectCollection();
			this.m_unsignedAttributes = new CryptographicAttributeObjectCollection();
			this.m_certificates = new X509Certificate2Collection();
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.CmsSigner.SignerIdentifierType" /> property sets or retrieves the type of the identifier of the signer.</summary>
		/// <returns>A member of the <see cref="T:System.Security.Cryptography.Pkcs.SubjectIdentifierType" /> enumeration that specifies the type of the identifier of the signer.</returns>
		/// <exception cref="T:System.ArgumentException">One of the arguments provided to a method was not valid.</exception>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0001643A File Offset: 0x0001463A
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x00016444 File Offset: 0x00014644
		public SubjectIdentifierType SignerIdentifierType
		{
			get
			{
				return this.m_signerIdentifierType;
			}
			set
			{
				if (value != SubjectIdentifierType.IssuerAndSerialNumber && value != SubjectIdentifierType.SubjectKeyIdentifier && value != SubjectIdentifierType.NoSignature)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SecurityResources.GetResourceString("Arg_EnumIllegalVal"), new object[] { "value" }));
				}
				if (this.m_dummyCert && value != SubjectIdentifierType.SubjectKeyIdentifier)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SecurityResources.GetResourceString("Arg_EnumIllegalVal"), new object[] { "value" }));
				}
				this.m_signerIdentifierType = value;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.CmsSigner.Certificate" /> property sets or retrieves the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> object that represents the signing certificate.</summary>
		/// <returns>An  <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> object that represents the signing certificate.</returns>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x000164C0 File Offset: 0x000146C0
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x000164C8 File Offset: 0x000146C8
		public X509Certificate2 Certificate
		{
			get
			{
				return this.m_certificate;
			}
			set
			{
				this.m_certificate = value;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.CmsSigner.DigestAlgorithm" /> property sets or retrieves the <see cref="T:System.Security.Cryptography.Oid" /> that represents the hash algorithm used with the signature.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.Oid" /> object that represents the hash algorithm used with the signature.</returns>
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x000164D1 File Offset: 0x000146D1
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x000164D9 File Offset: 0x000146D9
		public Oid DigestAlgorithm
		{
			get
			{
				return this.m_digestAlgorithm;
			}
			set
			{
				this.m_digestAlgorithm = value;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.CmsSigner.SignedAttributes" /> property retrieves the <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> collection of signed attributes to be associated with the resulting <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> content. Signed attributes are signed along with the specified content.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> collection that represents the signed attributes. If there are no signed attributes, the property is an empty collection.</returns>
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x000164E2 File Offset: 0x000146E2
		public CryptographicAttributeObjectCollection SignedAttributes
		{
			get
			{
				return this.m_signedAttributes;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.CmsSigner.UnsignedAttributes" /> property retrieves the <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> collection of unsigned PKCS #9 attributes to be associated with the resulting <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> content. Unsigned attributes can be modified without invalidating the signature.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> collection that represents the unsigned attributes. If there are no unsigned attributes, the property is an empty collection.</returns>
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x000164EA File Offset: 0x000146EA
		public CryptographicAttributeObjectCollection UnsignedAttributes
		{
			get
			{
				return this.m_unsignedAttributes;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.CmsSigner.Certificates" /> property retrieves the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2Collection" /> collection that contains certificates associated with the message to be signed.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2Collection" /> collection that represents the collection of  certificates associated with the message to be signed.</returns>
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x000164F2 File Offset: 0x000146F2
		public X509Certificate2Collection Certificates
		{
			get
			{
				return this.m_certificates;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.CmsSigner.IncludeOption" /> property sets or retrieves the option that controls whether the root and entire chain associated with the signing certificate are included with the created CMS/PKCS #7 message.</summary>
		/// <returns>A member of the <see cref="T:System.Security.Cryptography.X509Certificates.X509IncludeOption" /> enumeration that specifies how much of the X509 certificate chain should be included in the <see cref="T:System.Security.Cryptography.Pkcs.CmsSigner" /> object. The <see cref="P:System.Security.Cryptography.Pkcs.CmsSigner.IncludeOption" /> property can be one of the following <see cref="T:System.Security.Cryptography.X509Certificates.X509IncludeOption" /> members.  
		///   Name  
		///
		///   Value  
		///
		///   Meaning  
		///
		///  <see cref="F:System.Security.Cryptography.X509Certificates.X509IncludeOption.None" /> 0  
		///
		///   The certificate chain is not included.  
		///
		///  <see cref="F:System.Security.Cryptography.X509Certificates.X509IncludeOption.ExcludeRoot" /> 1  
		///
		///   The certificate chain, except for the root certificate, is included.  
		///
		///  <see cref="F:System.Security.Cryptography.X509Certificates.X509IncludeOption.EndCertOnly" /> 2  
		///
		///   Only the end certificate is included.  
		///
		///  <see cref="F:System.Security.Cryptography.X509Certificates.X509IncludeOption.WholeChain" /> 3  
		///
		///   The certificate chain, including the root certificate, is included.</returns>
		/// <exception cref="T:System.ArgumentException">One of the arguments provided to a method was not valid.</exception>
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x000164FA File Offset: 0x000146FA
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00016502 File Offset: 0x00014702
		public X509IncludeOption IncludeOption
		{
			get
			{
				return this.m_includeOption;
			}
			set
			{
				if (value < X509IncludeOption.None || value > X509IncludeOption.WholeChain)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SecurityResources.GetResourceString("Arg_EnumIllegalVal"), new object[] { "value" }));
				}
				this.m_includeOption = value;
			}
		}

		// Token: 0x040004B4 RID: 1204
		private SubjectIdentifierType m_signerIdentifierType;

		// Token: 0x040004B5 RID: 1205
		private X509Certificate2 m_certificate;

		// Token: 0x040004B6 RID: 1206
		private Oid m_digestAlgorithm;

		// Token: 0x040004B7 RID: 1207
		private CryptographicAttributeObjectCollection m_signedAttributes;

		// Token: 0x040004B8 RID: 1208
		private CryptographicAttributeObjectCollection m_unsignedAttributes;

		// Token: 0x040004B9 RID: 1209
		private X509Certificate2Collection m_certificates;

		// Token: 0x040004BA RID: 1210
		private X509IncludeOption m_includeOption;

		// Token: 0x040004BB RID: 1211
		private bool m_dummyCert;

		// Token: 0x040004BC RID: 1212
		private const string Sha256Oid = "2.16.840.1.101.3.4.2.1";
	}
}
