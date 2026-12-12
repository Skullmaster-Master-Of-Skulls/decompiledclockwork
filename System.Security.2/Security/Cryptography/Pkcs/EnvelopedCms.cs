using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Text;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.EnvelopedCms" /> class represents a CMS/PKCS #7 structure for enveloped data.</summary>
	// Token: 0x0200006A RID: 106
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class EnvelopedCms
	{
		// Token: 0x06000402 RID: 1026 RVA: 0x00013ED4 File Offset: 0x000120D4
		private static AlgorithmIdentifier GetDefaultEncryptionAlgorithm()
		{
			string text = (LocalAppContextSwitches.EnvelopedCmsUseLegacyDefaultAlgorithm ? "1.2.840.113549.3.7" : "2.16.840.1.101.3.4.1.42");
			return new AlgorithmIdentifier(Oid.FromOidValue(text, OidGroup.EncryptionAlgorithm));
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.#ctor" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.EnvelopedCms" /> class.</summary>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		// Token: 0x06000403 RID: 1027 RVA: 0x00013F01 File Offset: 0x00012101
		public EnvelopedCms()
			: this(SubjectIdentifierType.IssuerAndSerialNumber, new ContentInfo(Oid.FromOidValue("1.2.840.113549.1.7.1", OidGroup.ExtensionOrAttribute), new byte[0]), EnvelopedCms.GetDefaultEncryptionAlgorithm())
		{
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.#ctor(System.Security.Cryptography.Pkcs.ContentInfo)" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.EnvelopedCms" /> class by using the specified content information as the inner content type.</summary>
		/// <param name="contentInfo">An instance of the <see cref="P:System.Security.Cryptography.Pkcs.EnvelopedCms.ContentInfo" /> class that represents the content and its type.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		// Token: 0x06000404 RID: 1028 RVA: 0x00013F25 File Offset: 0x00012125
		public EnvelopedCms(ContentInfo contentInfo)
			: this(SubjectIdentifierType.IssuerAndSerialNumber, contentInfo, EnvelopedCms.GetDefaultEncryptionAlgorithm())
		{
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.#ctor(System.Security.Cryptography.Pkcs.SubjectIdentifierType,System.Security.Cryptography.Pkcs.ContentInfo)" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.EnvelopedCms" /> class by using the specified subject identifier type and content information. The specified content information is to be used as the inner content type.</summary>
		/// <param name="recipientIdentifierType">A member of the <see cref="T:System.Security.Cryptography.Pkcs.SubjectIdentifierType" /> enumeration that specifies the means of identifying the recipient.</param>
		/// <param name="contentInfo">A <see cref="T:System.Security.Cryptography.Pkcs.ContentInfo" /> object that represents the content and its type.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		// Token: 0x06000405 RID: 1029 RVA: 0x00013F34 File Offset: 0x00012134
		public EnvelopedCms(SubjectIdentifierType recipientIdentifierType, ContentInfo contentInfo)
			: this(recipientIdentifierType, contentInfo, EnvelopedCms.GetDefaultEncryptionAlgorithm())
		{
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.#ctor(System.Security.Cryptography.Pkcs.ContentInfo,System.Security.Cryptography.Pkcs.AlgorithmIdentifier)" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.EnvelopedCms" /> class by using the specified content information and encryption algorithm. The specified content information is to be used as the inner content type.</summary>
		/// <param name="contentInfo">A  <see cref="T:System.Security.Cryptography.Pkcs.ContentInfo" /> object that represents the content and its type.</param>
		/// <param name="encryptionAlgorithm">An <see cref="T:System.Security.Cryptography.Pkcs.AlgorithmIdentifier" /> object that specifies the encryption algorithm.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		// Token: 0x06000406 RID: 1030 RVA: 0x00013F43 File Offset: 0x00012143
		public EnvelopedCms(ContentInfo contentInfo, AlgorithmIdentifier encryptionAlgorithm)
			: this(SubjectIdentifierType.IssuerAndSerialNumber, contentInfo, encryptionAlgorithm)
		{
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.#ctor(System.Security.Cryptography.Pkcs.SubjectIdentifierType,System.Security.Cryptography.Pkcs.ContentInfo,System.Security.Cryptography.Pkcs.AlgorithmIdentifier)" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.EnvelopedCms" /> class by using the specified subject identifier type, content information, and encryption algorithm. The specified content information is to be used as the inner content type.</summary>
		/// <param name="recipientIdentifierType">A member of the <see cref="T:System.Security.Cryptography.Pkcs.SubjectIdentifierType" /> enumeration that specifies the means of identifying the recipient.</param>
		/// <param name="contentInfo">A <see cref="T:System.Security.Cryptography.Pkcs.ContentInfo" /> object that represents the content and its type.</param>
		/// <param name="encryptionAlgorithm">An <see cref="T:System.Security.Cryptography.Pkcs.AlgorithmIdentifier" /> object that specifies the encryption algorithm.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		// Token: 0x06000407 RID: 1031 RVA: 0x00013F50 File Offset: 0x00012150
		[SecuritySafeCritical]
		public EnvelopedCms(SubjectIdentifierType recipientIdentifierType, ContentInfo contentInfo, AlgorithmIdentifier encryptionAlgorithm)
		{
			if (contentInfo == null)
			{
				throw new ArgumentNullException("contentInfo");
			}
			if (contentInfo.Content == null)
			{
				throw new ArgumentNullException("contentInfo.Content");
			}
			if (encryptionAlgorithm == null)
			{
				throw new ArgumentNullException("encryptionAlgorithm");
			}
			this.m_safeCryptMsgHandle = SafeCryptMsgHandle.InvalidHandle;
			this.m_version = ((recipientIdentifierType == SubjectIdentifierType.SubjectKeyIdentifier) ? 2 : 0);
			this.m_recipientIdentifierType = recipientIdentifierType;
			this.m_contentInfo = contentInfo;
			this.m_encryptionAlgorithm = encryptionAlgorithm;
			this.m_encryptionAlgorithm.Parameters = new byte[0];
			this.m_certificates = new X509Certificate2Collection();
			this.m_unprotectedAttributes = new CryptographicAttributeObjectCollection();
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.EnvelopedCms.Version" /> property retrieves the version of the enveloped CMS/PKCS #7 message.</summary>
		/// <returns>An int value that represents the version of the enveloped CMS/PKCS #7 message.</returns>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00013FE7 File Offset: 0x000121E7
		public int Version
		{
			get
			{
				return this.m_version;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.EnvelopedCms.ContentInfo" /> property retrieves the inner content information for the enveloped CMS/PKCS #7 message.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.ContentInfo" /> object that represents the inner content information from the enveloped CMS/PKCS #7 message.</returns>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00013FEF File Offset: 0x000121EF
		public ContentInfo ContentInfo
		{
			get
			{
				return this.m_contentInfo;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.EnvelopedCms.ContentEncryptionAlgorithm" /> property retrieves the identifier of the algorithm used to encrypt the content.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.Pkcs.AlgorithmIdentifier" /> object that represents the algorithm identifier.</returns>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00013FF7 File Offset: 0x000121F7
		public AlgorithmIdentifier ContentEncryptionAlgorithm
		{
			get
			{
				return this.m_encryptionAlgorithm;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.EnvelopedCms.Certificates" /> property retrieves the set of certificates associated with the enveloped CMS/PKCS #7 message.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2Collection" /> collection that represents the X.509 certificates used with the enveloped CMS/PKCS #7 message. If no certificates exist, the property value is an empty collection.</returns>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00013FFF File Offset: 0x000121FF
		public X509Certificate2Collection Certificates
		{
			get
			{
				return this.m_certificates;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.EnvelopedCms.UnprotectedAttributes" /> property retrieves the unprotected (unencrypted) attributes associated with the enveloped CMS/PKCS #7 message. Unprotected attributes are not encrypted, and so do not have data confidentiality within an <see cref="T:System.Security.Cryptography.Pkcs.EnvelopedCms" /> object.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> collection that represents the unprotected attributes. If no unprotected attributes exist, the property value is an empty collection.</returns>
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x00014007 File Offset: 0x00012207
		public CryptographicAttributeObjectCollection UnprotectedAttributes
		{
			get
			{
				return this.m_unprotectedAttributes;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.EnvelopedCms.RecipientInfos" /> property retrieves the recipient information associated with the enveloped CMS/PKCS #7 message.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection that represents the recipient information. If no recipients exist, the property value is an empty collection.</returns>
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0001400F File Offset: 0x0001220F
		public RecipientInfoCollection RecipientInfos
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_safeCryptMsgHandle == null || this.m_safeCryptMsgHandle.IsInvalid)
				{
					return new RecipientInfoCollection();
				}
				return new RecipientInfoCollection(this.m_safeCryptMsgHandle);
			}
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.Encode" /> method encodes the contents of the enveloped CMS/PKCS #7 message and returns it as an array of byte values. Encryption must be done before encoding.</summary>
		/// <returns>If the method succeeds, the method returns an array of byte values that represent the encoded information.  
		///  If the method fails, it throws an exception.</returns>
		/// <exception cref="T:System.InvalidOperationException">A method call was invalid for the object's current state.</exception>
		// Token: 0x0600040E RID: 1038 RVA: 0x00014037 File Offset: 0x00012237
		[SecuritySafeCritical]
		public byte[] Encode()
		{
			if (this.m_safeCryptMsgHandle == null || this.m_safeCryptMsgHandle.IsInvalid)
			{
				throw new InvalidOperationException(SecurityResources.GetResourceString("Cryptography_Cms_MessageNotEncrypted"));
			}
			return PkcsUtils.GetContent(this.m_safeCryptMsgHandle);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.Decode(System.Byte[])" /> method decodes the specified enveloped CMS/PKCS #7 message and resets all member variables in the <see cref="T:System.Security.Cryptography.Pkcs.EnvelopedCms" /> object.</summary>
		/// <param name="encodedMessage">An array of byte values that represent the information to be decoded.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		// Token: 0x0600040F RID: 1039 RVA: 0x0001406C File Offset: 0x0001226C
		[SecuritySafeCritical]
		public void Decode(byte[] encodedMessage)
		{
			if (encodedMessage == null)
			{
				throw new ArgumentNullException("encodedMessage");
			}
			if (this.m_safeCryptMsgHandle != null && !this.m_safeCryptMsgHandle.IsInvalid)
			{
				this.m_safeCryptMsgHandle.Dispose();
			}
			this.m_safeCryptMsgHandle = EnvelopedCms.OpenToDecode(encodedMessage);
			this.m_version = (int)PkcsUtils.GetVersion(this.m_safeCryptMsgHandle);
			Oid contentType = PkcsUtils.GetContentType(this.m_safeCryptMsgHandle);
			byte[] content = PkcsUtils.GetContent(this.m_safeCryptMsgHandle);
			this.m_contentInfo = new ContentInfo(contentType, content);
			this.m_encryptionAlgorithm = PkcsUtils.GetAlgorithmIdentifier(this.m_safeCryptMsgHandle);
			this.m_certificates = PkcsUtils.GetCertificates(this.m_safeCryptMsgHandle);
			this.m_unprotectedAttributes = PkcsUtils.GetUnprotectedAttributes(this.m_safeCryptMsgHandle);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.Encrypt" /> method encrypts the contents of the CMS/PKCS #7 message.</summary>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		// Token: 0x06000410 RID: 1040 RVA: 0x0001411C File Offset: 0x0001231C
		public void Encrypt()
		{
			this.Encrypt(new CmsRecipientCollection());
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.Encrypt(System.Security.Cryptography.Pkcs.CmsRecipient)" /> method encrypts the contents of the CMS/PKCS #7 message by using the specified recipient information.</summary>
		/// <param name="recipient">A <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipient" /> object that represents the recipient information.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		// Token: 0x06000411 RID: 1041 RVA: 0x00014129 File Offset: 0x00012329
		public void Encrypt(CmsRecipient recipient)
		{
			if (recipient == null)
			{
				throw new ArgumentNullException("recipient");
			}
			this.Encrypt(new CmsRecipientCollection(recipient));
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.Encrypt(System.Security.Cryptography.Pkcs.CmsRecipientCollection)" /> method encrypts the contents of the CMS/PKCS #7 message by using the information for the specified list of recipients. The message is encrypted by using a message encryption key with a symmetric encryption algorithm such as triple DES. The message encryption key is then encrypted with the public key of each recipient.</summary>
		/// <param name="recipients">A <see cref="T:System.Security.Cryptography.Pkcs.CmsRecipientCollection" /> collection that represents the information for the list of recipients.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		// Token: 0x06000412 RID: 1042 RVA: 0x00014148 File Offset: 0x00012348
		public void Encrypt(CmsRecipientCollection recipients)
		{
			if (recipients == null)
			{
				throw new ArgumentNullException("recipients");
			}
			if (this.ContentInfo.Content.Length == 0)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Cms_Envelope_Empty_Content"));
			}
			if (recipients.Count == 0)
			{
				recipients = PkcsUtils.SelectRecipients(this.m_recipientIdentifierType);
			}
			this.EncryptContent(recipients);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.Decrypt" /> method decrypts the contents of the decoded enveloped CMS/PKCS #7 message. The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.Decrypt" /> method searches the current user and computer My stores for the appropriate certificate and private key.</summary>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		/// <exception cref="T:System.InvalidOperationException">A method call was invalid for the object's current state.</exception>
		// Token: 0x06000413 RID: 1043 RVA: 0x0001419D File Offset: 0x0001239D
		public void Decrypt()
		{
			this.DecryptContent(this.RecipientInfos, null);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.Decrypt(System.Security.Cryptography.Pkcs.RecipientInfo)" /> method decrypts the contents of the decoded enveloped CMS/PKCS #7 message by using the private key associated with the certificate identified by the specified recipient information.</summary>
		/// <param name="recipientInfo">A <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> object that represents the recipient information that identifies the certificate associated with the private key to use for the decryption.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		/// <exception cref="T:System.InvalidOperationException">A method call was invalid for the object's current state.</exception>
		// Token: 0x06000414 RID: 1044 RVA: 0x000141AC File Offset: 0x000123AC
		public void Decrypt(RecipientInfo recipientInfo)
		{
			if (recipientInfo == null)
			{
				throw new ArgumentNullException("recipientInfo");
			}
			this.DecryptContent(new RecipientInfoCollection(recipientInfo), null);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.Decrypt(System.Security.Cryptography.X509Certificates.X509Certificate2Collection)" /> method decrypts the contents of the decoded enveloped CMS/PKCS #7 message by using the specified certificate collection. The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.Decrypt(System.Security.Cryptography.X509Certificates.X509Certificate2Collection)" /> method searches the specified certificate collection and the My certificate store for the proper certificate to use for the decryption.</summary>
		/// <param name="extraStore">An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2Collection" /> collection that represents additional certificates to use for the decryption. The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.Decrypt(System.Security.Cryptography.X509Certificates.X509Certificate2Collection)" /> method searches this certificate collection and the My certificate store for the proper certificate to use for the decryption.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		/// <exception cref="T:System.InvalidOperationException">A method call was invalid for the object's current state.</exception>
		// Token: 0x06000415 RID: 1045 RVA: 0x000141C9 File Offset: 0x000123C9
		public void Decrypt(X509Certificate2Collection extraStore)
		{
			if (extraStore == null)
			{
				throw new ArgumentNullException("extraStore");
			}
			this.DecryptContent(this.RecipientInfos, extraStore);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.Decrypt(System.Security.Cryptography.Pkcs.RecipientInfo,System.Security.Cryptography.X509Certificates.X509Certificate2Collection)" /> method decrypts the contents of the decoded enveloped CMS/PKCS #7 message by using the private key associated with the certificate identified by the specified recipient information and by using the specified certificate collection.  The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.Decrypt(System.Security.Cryptography.Pkcs.RecipientInfo,System.Security.Cryptography.X509Certificates.X509Certificate2Collection)" /> method searches the specified certificate collection and the My certificate store for the proper certificate to use for the decryption.</summary>
		/// <param name="recipientInfo">A <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> object that represents the recipient information to use for the decryption.</param>
		/// <param name="extraStore">An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2Collection" /> collection that represents additional certificates to use for the decryption. The <see cref="M:System.Security.Cryptography.Pkcs.EnvelopedCms.Decrypt(System.Security.Cryptography.Pkcs.RecipientInfo,System.Security.Cryptography.X509Certificates.X509Certificate2Collection)" /> method searches this certificate collection and the My certificate store for the proper certificate to use for the decryption.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		/// <exception cref="T:System.InvalidOperationException">A method call was invalid for the object's current state.</exception>
		// Token: 0x06000416 RID: 1046 RVA: 0x000141E6 File Offset: 0x000123E6
		public void Decrypt(RecipientInfo recipientInfo, X509Certificate2Collection extraStore)
		{
			if (recipientInfo == null)
			{
				throw new ArgumentNullException("recipientInfo");
			}
			if (extraStore == null)
			{
				throw new ArgumentNullException("extraStore");
			}
			this.DecryptContent(new RecipientInfoCollection(recipientInfo), extraStore);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00014214 File Offset: 0x00012414
		[SecuritySafeCritical]
		private unsafe void DecryptContent(RecipientInfoCollection recipientInfos, X509Certificate2Collection extraStore)
		{
			int num = -2146889717;
			if (this.m_safeCryptMsgHandle == null || this.m_safeCryptMsgHandle.IsInvalid)
			{
				throw new InvalidOperationException(SecurityResources.GetResourceString("Cryptography_Cms_NoEncryptedMessageToEncode"));
			}
			for (int i = 0; i < recipientInfos.Count; i++)
			{
				RecipientInfo recipientInfo = recipientInfos[i];
				EnvelopedCms.CMSG_DECRYPT_PARAM cmsg_DECRYPT_PARAM = default(EnvelopedCms.CMSG_DECRYPT_PARAM);
				int num2 = EnvelopedCms.GetCspParams(recipientInfo, extraStore, ref cmsg_DECRYPT_PARAM);
				if (num2 == 0)
				{
					CspParameters cspParameters = new CspParameters();
					if (X509Utils.GetPrivateKeyInfo(cmsg_DECRYPT_PARAM.safeCertContextHandle, ref cspParameters))
					{
						KeyContainerPermission keyContainerPermission = new KeyContainerPermission(KeyContainerPermissionFlags.NoFlags);
						KeyContainerPermissionAccessEntry keyContainerPermissionAccessEntry = new KeyContainerPermissionAccessEntry(cspParameters, KeyContainerPermissionFlags.Open | KeyContainerPermissionFlags.Decrypt);
						keyContainerPermission.AccessEntries.Add(keyContainerPermissionAccessEntry);
						keyContainerPermission.Demand();
					}
					RecipientInfoType type = recipientInfo.Type;
					if (type != RecipientInfoType.KeyTransport)
					{
						if (type != RecipientInfoType.KeyAgreement)
						{
							throw new CryptographicException(-2147483647);
						}
						SafeCertContextHandle safeCertContextHandle = SafeCertContextHandle.InvalidHandle;
						KeyAgreeRecipientInfo keyAgreeRecipientInfo = (KeyAgreeRecipientInfo)recipientInfo;
						CAPI.CMSG_CMS_RECIPIENT_INFO cmsg_CMS_RECIPIENT_INFO = (CAPI.CMSG_CMS_RECIPIENT_INFO)Marshal.PtrToStructure(keyAgreeRecipientInfo.pCmsgRecipientInfo.DangerousGetHandle(), typeof(CAPI.CMSG_CMS_RECIPIENT_INFO));
						CAPI.CMSG_CTRL_KEY_AGREE_DECRYPT_PARA cmsg_CTRL_KEY_AGREE_DECRYPT_PARA = new CAPI.CMSG_CTRL_KEY_AGREE_DECRYPT_PARA(Marshal.SizeOf(typeof(CAPI.CMSG_CTRL_KEY_AGREE_DECRYPT_PARA)));
						cmsg_CTRL_KEY_AGREE_DECRYPT_PARA.hCryptProv = cmsg_DECRYPT_PARAM.safeCryptProvHandle.DangerousGetHandle();
						cmsg_CTRL_KEY_AGREE_DECRYPT_PARA.dwKeySpec = cmsg_DECRYPT_PARAM.keySpec;
						cmsg_CTRL_KEY_AGREE_DECRYPT_PARA.pKeyAgree = cmsg_CMS_RECIPIENT_INFO.pRecipientInfo;
						cmsg_CTRL_KEY_AGREE_DECRYPT_PARA.dwRecipientIndex = keyAgreeRecipientInfo.Index;
						cmsg_CTRL_KEY_AGREE_DECRYPT_PARA.dwRecipientEncryptedKeyIndex = keyAgreeRecipientInfo.SubIndex;
						if (keyAgreeRecipientInfo.SubType == RecipientSubType.CertIdKeyAgreement)
						{
							CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO cmsg_KEY_AGREE_CERT_ID_RECIPIENT_INFO = (CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO)keyAgreeRecipientInfo.CmsgRecipientInfo;
							SafeCertStoreHandle safeCertStoreHandle = EnvelopedCms.BuildOriginatorStore(this.Certificates, extraStore);
							safeCertContextHandle = CAPI.CertFindCertificateInStore(safeCertStoreHandle, 65537U, 0U, 1048576U, new IntPtr((void*)(&cmsg_KEY_AGREE_CERT_ID_RECIPIENT_INFO.OriginatorCertId)), SafeCertContextHandle.InvalidHandle);
							if (safeCertContextHandle == null || safeCertContextHandle.IsInvalid)
							{
								num2 = -2146885628;
								goto IL_02C5;
							}
							CAPI.CERT_CONTEXT cert_CONTEXT = (CAPI.CERT_CONTEXT)Marshal.PtrToStructure(safeCertContextHandle.DangerousGetHandle(), typeof(CAPI.CERT_CONTEXT));
							CAPI.CERT_INFO cert_INFO = (CAPI.CERT_INFO)Marshal.PtrToStructure(cert_CONTEXT.pCertInfo, typeof(CAPI.CERT_INFO));
							cmsg_CTRL_KEY_AGREE_DECRYPT_PARA.OriginatorPublicKey = cert_INFO.SubjectPublicKeyInfo.PublicKey;
						}
						else
						{
							CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO cmsg_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO = (CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO)keyAgreeRecipientInfo.CmsgRecipientInfo;
							cmsg_CTRL_KEY_AGREE_DECRYPT_PARA.OriginatorPublicKey = cmsg_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO.OriginatorPublicKeyInfo.PublicKey;
						}
						if (!CAPI.CryptMsgControl(this.m_safeCryptMsgHandle, 0U, 17U, new IntPtr((void*)(&cmsg_CTRL_KEY_AGREE_DECRYPT_PARA))))
						{
							num2 = Marshal.GetHRForLastWin32Error();
						}
						GC.KeepAlive(cmsg_CTRL_KEY_AGREE_DECRYPT_PARA);
						GC.KeepAlive(safeCertContextHandle);
					}
					else
					{
						CAPI.CMSG_CTRL_DECRYPT_PARA cmsg_CTRL_DECRYPT_PARA = new CAPI.CMSG_CTRL_DECRYPT_PARA(Marshal.SizeOf(typeof(CAPI.CMSG_CTRL_DECRYPT_PARA)));
						cmsg_CTRL_DECRYPT_PARA.hCryptProv = cmsg_DECRYPT_PARAM.safeCryptProvHandle.DangerousGetHandle();
						cmsg_CTRL_DECRYPT_PARA.dwKeySpec = cmsg_DECRYPT_PARAM.keySpec;
						cmsg_CTRL_DECRYPT_PARA.dwRecipientIndex = recipientInfo.Index;
						if (!CAPI.CryptMsgControl(this.m_safeCryptMsgHandle, 0U, 2U, new IntPtr((void*)(&cmsg_CTRL_DECRYPT_PARA))))
						{
							num2 = Marshal.GetHRForLastWin32Error();
						}
						GC.KeepAlive(cmsg_CTRL_DECRYPT_PARA);
					}
					IL_02C5:
					GC.KeepAlive(cmsg_DECRYPT_PARAM);
				}
				if (num2 == 0)
				{
					uint num3 = 0U;
					SafeLocalAllocHandle invalidHandle = SafeLocalAllocHandle.InvalidHandle;
					PkcsUtils.GetParam(this.m_safeCryptMsgHandle, 2U, 0U, out invalidHandle, out num3);
					if (num3 > 0U)
					{
						Oid contentType = PkcsUtils.GetContentType(this.m_safeCryptMsgHandle);
						byte[] array = new byte[num3];
						Marshal.Copy(invalidHandle.DangerousGetHandle(), array, 0, (int)num3);
						this.m_contentInfo = new ContentInfo(contentType, array);
					}
					invalidHandle.Dispose();
					num = 0;
					break;
				}
				num = num2;
			}
			if (num != 0)
			{
				throw new CryptographicException(num);
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00014574 File Offset: 0x00012774
		[SecuritySafeCritical]
		private unsafe void EncryptContent(CmsRecipientCollection recipients)
		{
			EnvelopedCms.CMSG_ENCRYPT_PARAM cmsg_ENCRYPT_PARAM = default(EnvelopedCms.CMSG_ENCRYPT_PARAM);
			if (recipients.Count < 1)
			{
				throw new CryptographicException(-2146889717);
			}
			foreach (CmsRecipient cmsRecipient in recipients)
			{
				if (cmsRecipient.Certificate == null)
				{
					throw new ArgumentNullException(SecurityResources.GetResourceString("Cryptography_Cms_RecipientCertificateNotFound"));
				}
				if (PkcsUtils.GetRecipientInfoType(cmsRecipient.Certificate) == RecipientInfoType.KeyAgreement || cmsRecipient.RecipientIdentifierType == SubjectIdentifierType.SubjectKeyIdentifier)
				{
					cmsg_ENCRYPT_PARAM.useCms = true;
				}
			}
			if (!cmsg_ENCRYPT_PARAM.useCms && (this.Certificates.Count > 0 || this.UnprotectedAttributes.Count > 0))
			{
				cmsg_ENCRYPT_PARAM.useCms = true;
			}
			if (cmsg_ENCRYPT_PARAM.useCms && !PkcsUtils.CmsSupported())
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Cms_Not_Supported"));
			}
			CAPI.CMSG_ENVELOPED_ENCODE_INFO cmsg_ENVELOPED_ENCODE_INFO = new CAPI.CMSG_ENVELOPED_ENCODE_INFO(Marshal.SizeOf(typeof(CAPI.CMSG_ENVELOPED_ENCODE_INFO)));
			SafeLocalAllocHandle safeLocalAllocHandle = CAPI.LocalAlloc(64U, new IntPtr(Marshal.SizeOf(typeof(CAPI.CMSG_ENVELOPED_ENCODE_INFO))));
			EnvelopedCms.SetCspParams(this.ContentEncryptionAlgorithm, ref cmsg_ENCRYPT_PARAM);
			cmsg_ENVELOPED_ENCODE_INFO.ContentEncryptionAlgorithm.pszObjId = this.ContentEncryptionAlgorithm.Oid.Value;
			if (cmsg_ENCRYPT_PARAM.pvEncryptionAuxInfo != null && !cmsg_ENCRYPT_PARAM.pvEncryptionAuxInfo.IsInvalid)
			{
				cmsg_ENVELOPED_ENCODE_INFO.pvEncryptionAuxInfo = cmsg_ENCRYPT_PARAM.pvEncryptionAuxInfo.DangerousGetHandle();
			}
			cmsg_ENVELOPED_ENCODE_INFO.cRecipients = (uint)recipients.Count;
			List<SafeCertContextHandle> list = null;
			if (cmsg_ENCRYPT_PARAM.useCms)
			{
				EnvelopedCms.SetCmsRecipientParams(recipients, this.Certificates, this.UnprotectedAttributes, this.ContentEncryptionAlgorithm, ref cmsg_ENCRYPT_PARAM);
				cmsg_ENVELOPED_ENCODE_INFO.rgCmsRecipients = cmsg_ENCRYPT_PARAM.rgpRecipients.DangerousGetHandle();
				if (cmsg_ENCRYPT_PARAM.rgCertEncoded != null && !cmsg_ENCRYPT_PARAM.rgCertEncoded.IsInvalid)
				{
					cmsg_ENVELOPED_ENCODE_INFO.cCertEncoded = (uint)this.Certificates.Count;
					cmsg_ENVELOPED_ENCODE_INFO.rgCertEncoded = cmsg_ENCRYPT_PARAM.rgCertEncoded.DangerousGetHandle();
				}
				if (cmsg_ENCRYPT_PARAM.rgUnprotectedAttr != null && !cmsg_ENCRYPT_PARAM.rgUnprotectedAttr.IsInvalid)
				{
					cmsg_ENVELOPED_ENCODE_INFO.cUnprotectedAttr = (uint)this.UnprotectedAttributes.Count;
					cmsg_ENVELOPED_ENCODE_INFO.rgUnprotectedAttr = cmsg_ENCRYPT_PARAM.rgUnprotectedAttr.DangerousGetHandle();
				}
			}
			else
			{
				EnvelopedCms.SetPkcs7RecipientParams(recipients, ref cmsg_ENCRYPT_PARAM, out list);
				cmsg_ENVELOPED_ENCODE_INFO.rgpRecipients = cmsg_ENCRYPT_PARAM.rgpRecipients.DangerousGetHandle();
			}
			Marshal.StructureToPtr(cmsg_ENVELOPED_ENCODE_INFO, safeLocalAllocHandle.DangerousGetHandle(), false);
			try
			{
				SafeCryptMsgHandle safeCryptMsgHandle = CAPI.CryptMsgOpenToEncode(65537U, 0U, 3U, safeLocalAllocHandle.DangerousGetHandle(), this.ContentInfo.ContentType.Value, IntPtr.Zero);
				if (safeCryptMsgHandle == null || safeCryptMsgHandle.IsInvalid)
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				if (this.m_safeCryptMsgHandle != null && !this.m_safeCryptMsgHandle.IsInvalid)
				{
					this.m_safeCryptMsgHandle.Dispose();
				}
				this.m_safeCryptMsgHandle = safeCryptMsgHandle;
			}
			finally
			{
				Marshal.DestroyStructure(safeLocalAllocHandle.DangerousGetHandle(), typeof(CAPI.CMSG_ENVELOPED_ENCODE_INFO));
				safeLocalAllocHandle.Dispose();
			}
			byte[] array = new byte[0];
			if (string.Compare(this.ContentInfo.ContentType.Value, "1.2.840.113549.1.7.1", StringComparison.OrdinalIgnoreCase) == 0)
			{
				byte[] content = this.ContentInfo.Content;
				byte[] array2;
				byte* ptr;
				if ((array2 = content) == null || array2.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array2[0];
				}
				CAPI.CRYPTOAPI_BLOB cryptoapi_BLOB = default(CAPI.CRYPTOAPI_BLOB);
				cryptoapi_BLOB.cbData = (uint)content.Length;
				cryptoapi_BLOB.pbData = new IntPtr((void*)ptr);
				if (!CAPI.EncodeObject(new IntPtr(25L), new IntPtr((void*)(&cryptoapi_BLOB)), out array))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				array2 = null;
			}
			else
			{
				array = this.ContentInfo.Content;
			}
			if (array.Length != 0 && !CAPI.CAPISafe.CryptMsgUpdate(this.m_safeCryptMsgHandle, array, (uint)array.Length, true))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			GC.KeepAlive(cmsg_ENCRYPT_PARAM);
			GC.KeepAlive(recipients);
			GC.KeepAlive(list);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00014924 File Offset: 0x00012B24
		[SecuritySafeCritical]
		private static SafeCryptMsgHandle OpenToDecode(byte[] encodedMessage)
		{
			SafeCryptMsgHandle safeCryptMsgHandle = CAPI.CAPISafe.CryptMsgOpenToDecode(65537U, 0U, 0U, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
			if (safeCryptMsgHandle == null || safeCryptMsgHandle.IsInvalid)
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			if (!CAPI.CAPISafe.CryptMsgUpdate(safeCryptMsgHandle, encodedMessage, (uint)encodedMessage.Length, true))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			if (3U != PkcsUtils.GetMessageType(safeCryptMsgHandle))
			{
				throw new CryptographicException(-2146889724);
			}
			return safeCryptMsgHandle;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00014994 File Offset: 0x00012B94
		[SecurityCritical]
		private unsafe static int GetCspParams(RecipientInfo recipientInfo, X509Certificate2Collection extraStore, ref EnvelopedCms.CMSG_DECRYPT_PARAM cmsgDecryptParam)
		{
			int num = -2146889717;
			SafeCertContextHandle safeCertContextHandle = SafeCertContextHandle.InvalidHandle;
			SafeCertStoreHandle safeCertStoreHandle = EnvelopedCms.BuildDecryptorStore(extraStore);
			RecipientInfoType type = recipientInfo.Type;
			if (type != RecipientInfoType.KeyTransport)
			{
				if (type != RecipientInfoType.KeyAgreement)
				{
					num = -2147483647;
				}
				else
				{
					KeyAgreeRecipientInfo keyAgreeRecipientInfo = (KeyAgreeRecipientInfo)recipientInfo;
					CAPI.CERT_ID recipientId = keyAgreeRecipientInfo.RecipientId;
					safeCertContextHandle = CAPI.CertFindCertificateInStore(safeCertStoreHandle, 65537U, 0U, 1048576U, new IntPtr((void*)(&recipientId)), SafeCertContextHandle.InvalidHandle);
				}
			}
			else if (recipientInfo.SubType == RecipientSubType.Pkcs7KeyTransport)
			{
				safeCertContextHandle = CAPI.CertFindCertificateInStore(safeCertStoreHandle, 65537U, 0U, 720896U, recipientInfo.pCmsgRecipientInfo.DangerousGetHandle(), SafeCertContextHandle.InvalidHandle);
			}
			else
			{
				safeCertContextHandle = CAPI.CertFindCertificateInStore(safeCertStoreHandle, 65537U, 0U, 1048576U, new IntPtr((void*)(&((CAPI.CMSG_KEY_TRANS_RECIPIENT_INFO)recipientInfo.CmsgRecipientInfo).RecipientId)), SafeCertContextHandle.InvalidHandle);
			}
			safeCertStoreHandle.Dispose();
			if (safeCertContextHandle != null && !safeCertContextHandle.IsInvalid)
			{
				SafeCryptProvHandle safeCryptProvHandle;
				uint num2;
				num = PkcsUtils.GetCertPrivateKey(safeCertContextHandle, out safeCryptProvHandle, out num2);
				if (safeCryptProvHandle != null && !safeCryptProvHandle.IsInvalid)
				{
					cmsgDecryptParam.safeCryptProvHandle = safeCryptProvHandle;
				}
				else
				{
					cmsgDecryptParam.safeCryptProvHandle = null;
				}
				cmsgDecryptParam.safeCertContextHandle = safeCertContextHandle;
				cmsgDecryptParam.keySpec = num2;
			}
			return num;
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00014AAC File Offset: 0x00012CAC
		[SecurityCritical]
		private static void SetCspParams(AlgorithmIdentifier contentEncryptionAlgorithm, ref EnvelopedCms.CMSG_ENCRYPT_PARAM encryptParam)
		{
			encryptParam.safeCryptProvHandle = SafeCryptProvHandle.InvalidHandle;
			encryptParam.pvEncryptionAuxInfo = SafeLocalAllocHandle.InvalidHandle;
			SafeCryptProvHandle invalidHandle = SafeCryptProvHandle.InvalidHandle;
			if (!CAPI.CryptAcquireContext(ref invalidHandle, IntPtr.Zero, IntPtr.Zero, 1U, 4026531840U))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			uint num = X509Utils.OidToAlgId(contentEncryptionAlgorithm.Oid.Value);
			if (num == 26114U || num == 26625U)
			{
				CAPI.CMSG_RC2_AUX_INFO cmsg_RC2_AUX_INFO = new CAPI.CMSG_RC2_AUX_INFO(Marshal.SizeOf(typeof(CAPI.CMSG_RC2_AUX_INFO)));
				uint num2 = (uint)contentEncryptionAlgorithm.KeyLength;
				if (num2 == 0U)
				{
					num2 = (uint)PkcsUtils.GetMaxKeyLength(invalidHandle, num);
				}
				cmsg_RC2_AUX_INFO.dwBitLen = num2;
				SafeLocalAllocHandle safeLocalAllocHandle = CAPI.LocalAlloc(64U, new IntPtr(Marshal.SizeOf(typeof(CAPI.CMSG_RC2_AUX_INFO))));
				Marshal.StructureToPtr(cmsg_RC2_AUX_INFO, safeLocalAllocHandle.DangerousGetHandle(), false);
				encryptParam.pvEncryptionAuxInfo = safeLocalAllocHandle;
			}
			encryptParam.safeCryptProvHandle = invalidHandle;
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00014B8C File Offset: 0x00012D8C
		[SecurityCritical]
		private unsafe static void SetCmsRecipientParams(CmsRecipientCollection recipients, X509Certificate2Collection certificates, CryptographicAttributeObjectCollection unprotectedAttributes, AlgorithmIdentifier contentEncryptionAlgorithm, ref EnvelopedCms.CMSG_ENCRYPT_PARAM encryptParam)
		{
			recipients = recipients.DeepCopy();
			certificates = new X509Certificate2Collection(certificates);
			uint[] array = new uint[recipients.Count];
			int num = 0;
			checked
			{
				int num2 = recipients.Count * Marshal.SizeOf(typeof(CAPI.CMSG_RECIPIENT_ENCODE_INFO));
				int num3 = num2;
				for (int i = 0; i < recipients.Count; i++)
				{
					array[i] = (uint)PkcsUtils.GetRecipientInfoType(recipients[i].Certificate);
					if (array[i] == 1U)
					{
						num3 += Marshal.SizeOf(typeof(CAPI.CMSG_KEY_TRANS_RECIPIENT_ENCODE_INFO));
					}
					else
					{
						if (array[i] != 2U)
						{
							throw new CryptographicException(-2146889726);
						}
						num++;
						num3 += Marshal.SizeOf(typeof(CAPI.CMSG_KEY_AGREE_RECIPIENT_ENCODE_INFO));
					}
				}
				encryptParam.rgpRecipients = CAPI.LocalAlloc(64U, new IntPtr(num3));
				encryptParam.rgCertEncoded = SafeLocalAllocHandle.InvalidHandle;
				encryptParam.rgUnprotectedAttr = SafeLocalAllocHandle.InvalidHandle;
				encryptParam.rgSubjectKeyIdentifier = new SafeLocalAllocHandle[recipients.Count];
				encryptParam.rgszObjId = new SafeLocalAllocHandle[recipients.Count];
				if (num > 0)
				{
					encryptParam.rgszKeyWrapObjId = new SafeLocalAllocHandle[num];
					encryptParam.rgKeyWrapAuxInfo = new SafeLocalAllocHandle[num];
					encryptParam.rgEphemeralIdentifier = new SafeLocalAllocHandle[num];
					encryptParam.rgszEphemeralObjId = new SafeLocalAllocHandle[num];
					encryptParam.rgUserKeyingMaterial = new SafeLocalAllocHandle[num];
					encryptParam.prgpEncryptedKey = new SafeLocalAllocHandle[num];
					encryptParam.rgpEncryptedKey = new SafeLocalAllocHandle[num];
				}
				if (certificates.Count > 0)
				{
					encryptParam.rgCertEncoded = CAPI.LocalAlloc(64U, new IntPtr(certificates.Count * Marshal.SizeOf(typeof(CAPI.CRYPTOAPI_BLOB))));
					for (int i = 0; i < certificates.Count; i++)
					{
						CAPI.CERT_CONTEXT cert_CONTEXT = (CAPI.CERT_CONTEXT)Marshal.PtrToStructure(X509Utils.GetCertContext(certificates[i]).DangerousGetHandle(), typeof(CAPI.CERT_CONTEXT));
						CAPI.CRYPTOAPI_BLOB* ptr = (CAPI.CRYPTOAPI_BLOB*)(void*)new IntPtr((long)encryptParam.rgCertEncoded.DangerousGetHandle() + unchecked((long)(checked(i * Marshal.SizeOf(typeof(CAPI.CRYPTOAPI_BLOB))))));
						ptr->cbData = cert_CONTEXT.cbCertEncoded;
						ptr->pbData = cert_CONTEXT.pbCertEncoded;
					}
				}
				if (unprotectedAttributes.Count > 0)
				{
					encryptParam.rgUnprotectedAttr = new SafeLocalAllocHandle(PkcsUtils.CreateCryptAttributes(unprotectedAttributes));
				}
				num = 0;
				IntPtr intPtr = new IntPtr((long)encryptParam.rgpRecipients.DangerousGetHandle() + unchecked((long)num2));
				for (int i = 0; i < recipients.Count; i++)
				{
					CmsRecipient cmsRecipient = recipients[i];
					X509Certificate2 certificate = cmsRecipient.Certificate;
					CAPI.CERT_CONTEXT cert_CONTEXT2 = (CAPI.CERT_CONTEXT)Marshal.PtrToStructure(X509Utils.GetCertContext(certificate).DangerousGetHandle(), typeof(CAPI.CERT_CONTEXT));
					CAPI.CERT_INFO cert_INFO = (CAPI.CERT_INFO)Marshal.PtrToStructure(cert_CONTEXT2.pCertInfo, typeof(CAPI.CERT_INFO));
					CAPI.CMSG_RECIPIENT_ENCODE_INFO* ptr2 = (CAPI.CMSG_RECIPIENT_ENCODE_INFO*)(void*)new IntPtr((long)encryptParam.rgpRecipients.DangerousGetHandle() + unchecked((long)(checked(i * Marshal.SizeOf(typeof(CAPI.CMSG_RECIPIENT_ENCODE_INFO))))));
					ptr2->dwRecipientChoice = array[i];
					ptr2->pRecipientInfo = intPtr;
					if (array[i] == 1U)
					{
						IntPtr intPtr2 = new IntPtr((long)intPtr + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_KEY_TRANS_RECIPIENT_ENCODE_INFO), "cbSize"));
						Marshal.WriteInt32(intPtr2, Marshal.SizeOf(typeof(CAPI.CMSG_KEY_TRANS_RECIPIENT_ENCODE_INFO)));
						IntPtr intPtr3 = new IntPtr((long)intPtr + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_KEY_TRANS_RECIPIENT_ENCODE_INFO), "KeyEncryptionAlgorithm"));
						byte[] bytes = Encoding.ASCII.GetBytes(cert_INFO.SubjectPublicKeyInfo.Algorithm.pszObjId);
						encryptParam.rgszObjId[i] = CAPI.LocalAlloc(64U, new IntPtr(bytes.Length + 1));
						Marshal.Copy(bytes, 0, encryptParam.rgszObjId[i].DangerousGetHandle(), bytes.Length);
						IntPtr intPtr4 = new IntPtr((long)intPtr3 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPT_ALGORITHM_IDENTIFIER), "pszObjId"));
						Marshal.WriteIntPtr(intPtr4, encryptParam.rgszObjId[i].DangerousGetHandle());
						IntPtr intPtr5 = new IntPtr((long)intPtr3 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPT_ALGORITHM_IDENTIFIER), "Parameters"));
						IntPtr intPtr6 = new IntPtr((long)intPtr5 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "cbData"));
						Marshal.WriteInt32(intPtr6, (int)cert_INFO.SubjectPublicKeyInfo.Algorithm.Parameters.cbData);
						IntPtr intPtr7 = new IntPtr((long)intPtr5 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "pbData"));
						Marshal.WriteIntPtr(intPtr7, cert_INFO.SubjectPublicKeyInfo.Algorithm.Parameters.pbData);
						IntPtr intPtr8 = new IntPtr((long)intPtr + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_KEY_TRANS_RECIPIENT_ENCODE_INFO), "RecipientPublicKey"));
						intPtr6 = new IntPtr((long)intPtr8 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPT_BIT_BLOB), "cbData"));
						Marshal.WriteInt32(intPtr6, (int)cert_INFO.SubjectPublicKeyInfo.PublicKey.cbData);
						intPtr7 = new IntPtr((long)intPtr8 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPT_BIT_BLOB), "pbData"));
						Marshal.WriteIntPtr(intPtr7, cert_INFO.SubjectPublicKeyInfo.PublicKey.pbData);
						IntPtr intPtr9 = new IntPtr((long)intPtr8 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPT_BIT_BLOB), "cUnusedBits"));
						Marshal.WriteInt32(intPtr9, (int)cert_INFO.SubjectPublicKeyInfo.PublicKey.cUnusedBits);
						IntPtr intPtr10 = new IntPtr((long)intPtr + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_KEY_TRANS_RECIPIENT_ENCODE_INFO), "RecipientId"));
						if (cmsRecipient.RecipientIdentifierType == SubjectIdentifierType.SubjectKeyIdentifier)
						{
							uint num4 = 0U;
							SafeLocalAllocHandle safeLocalAllocHandle = SafeLocalAllocHandle.InvalidHandle;
							if (!CAPI.CAPISafe.CertGetCertificateContextProperty(X509Utils.GetCertContext(certificate), 20U, safeLocalAllocHandle, ref num4))
							{
								throw new CryptographicException(Marshal.GetLastWin32Error());
							}
							safeLocalAllocHandle = CAPI.LocalAlloc(64U, new IntPtr((long)(unchecked((ulong)num4))));
							if (!CAPI.CAPISafe.CertGetCertificateContextProperty(X509Utils.GetCertContext(certificate), 20U, safeLocalAllocHandle, ref num4))
							{
								throw new CryptographicException(Marshal.GetLastWin32Error());
							}
							encryptParam.rgSubjectKeyIdentifier[i] = safeLocalAllocHandle;
							IntPtr intPtr11 = new IntPtr((long)intPtr10 + (long)Marshal.OffsetOf(typeof(CAPI.CERT_ID), "dwIdChoice"));
							Marshal.WriteInt32(intPtr11, 2);
							IntPtr intPtr12 = new IntPtr((long)intPtr10 + (long)Marshal.OffsetOf(typeof(CAPI.CERT_ID), "Value"));
							intPtr6 = new IntPtr((long)intPtr12 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "cbData"));
							Marshal.WriteInt32(intPtr6, (int)num4);
							intPtr7 = new IntPtr((long)intPtr12 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "pbData"));
							Marshal.WriteIntPtr(intPtr7, safeLocalAllocHandle.DangerousGetHandle());
						}
						else
						{
							IntPtr intPtr13 = new IntPtr((long)intPtr10 + (long)Marshal.OffsetOf(typeof(CAPI.CERT_ID), "dwIdChoice"));
							Marshal.WriteInt32(intPtr13, 1);
							IntPtr intPtr14 = new IntPtr((long)intPtr10 + (long)Marshal.OffsetOf(typeof(CAPI.CERT_ID), "Value"));
							IntPtr intPtr15 = new IntPtr((long)intPtr14 + (long)Marshal.OffsetOf(typeof(CAPI.CERT_ISSUER_SERIAL_NUMBER), "Issuer"));
							intPtr6 = new IntPtr((long)intPtr15 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "cbData"));
							Marshal.WriteInt32(intPtr6, (int)cert_INFO.Issuer.cbData);
							intPtr7 = new IntPtr((long)intPtr15 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "pbData"));
							Marshal.WriteIntPtr(intPtr7, cert_INFO.Issuer.pbData);
							IntPtr intPtr16 = new IntPtr((long)intPtr14 + (long)Marshal.OffsetOf(typeof(CAPI.CERT_ISSUER_SERIAL_NUMBER), "SerialNumber"));
							intPtr6 = new IntPtr((long)intPtr16 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "cbData"));
							Marshal.WriteInt32(intPtr6, (int)cert_INFO.SerialNumber.cbData);
							intPtr7 = new IntPtr((long)intPtr16 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "pbData"));
							Marshal.WriteIntPtr(intPtr7, cert_INFO.SerialNumber.pbData);
						}
						intPtr = new IntPtr((long)intPtr + unchecked((long)Marshal.SizeOf(typeof(CAPI.CMSG_KEY_TRANS_RECIPIENT_ENCODE_INFO))));
					}
					else if (array[i] == 2U)
					{
						IntPtr intPtr17 = new IntPtr((long)intPtr + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_KEY_AGREE_RECIPIENT_ENCODE_INFO), "cbSize"));
						Marshal.WriteInt32(intPtr17, Marshal.SizeOf(typeof(CAPI.CMSG_KEY_AGREE_RECIPIENT_ENCODE_INFO)));
						IntPtr intPtr18 = new IntPtr((long)intPtr + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_KEY_AGREE_RECIPIENT_ENCODE_INFO), "KeyEncryptionAlgorithm"));
						byte[] array2 = Encoding.ASCII.GetBytes("1.2.840.113549.1.9.16.3.5");
						encryptParam.rgszObjId[i] = CAPI.LocalAlloc(64U, new IntPtr(array2.Length + 1));
						Marshal.Copy(array2, 0, encryptParam.rgszObjId[i].DangerousGetHandle(), array2.Length);
						IntPtr intPtr19 = new IntPtr((long)intPtr18 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPT_ALGORITHM_IDENTIFIER), "pszObjId"));
						Marshal.WriteIntPtr(intPtr19, encryptParam.rgszObjId[i].DangerousGetHandle());
						IntPtr intPtr20 = new IntPtr((long)intPtr + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_KEY_AGREE_RECIPIENT_ENCODE_INFO), "KeyWrapAlgorithm"));
						uint num5 = X509Utils.OidToAlgId(contentEncryptionAlgorithm.Oid.Value);
						if (num5 == 26114U)
						{
							array2 = Encoding.ASCII.GetBytes("1.2.840.113549.1.9.16.3.7");
						}
						else
						{
							array2 = Encoding.ASCII.GetBytes("1.2.840.113549.1.9.16.3.6");
						}
						encryptParam.rgszKeyWrapObjId[num] = CAPI.LocalAlloc(64U, new IntPtr(array2.Length + 1));
						Marshal.Copy(array2, 0, encryptParam.rgszKeyWrapObjId[num].DangerousGetHandle(), array2.Length);
						intPtr19 = new IntPtr((long)intPtr20 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPT_ALGORITHM_IDENTIFIER), "pszObjId"));
						Marshal.WriteIntPtr(intPtr19, encryptParam.rgszKeyWrapObjId[num].DangerousGetHandle());
						if (num5 == 26114U)
						{
							IntPtr intPtr21 = new IntPtr((long)intPtr + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_KEY_AGREE_RECIPIENT_ENCODE_INFO), "pvKeyWrapAuxInfo"));
							Marshal.WriteIntPtr(intPtr21, encryptParam.pvEncryptionAuxInfo.DangerousGetHandle());
						}
						IntPtr intPtr22 = new IntPtr((long)intPtr + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_KEY_AGREE_RECIPIENT_ENCODE_INFO), "dwKeyChoice"));
						Marshal.WriteInt32(intPtr22, 1);
						IntPtr intPtr23 = new IntPtr((long)intPtr + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_KEY_AGREE_RECIPIENT_ENCODE_INFO), "pEphemeralAlgorithmOrSenderId"));
						encryptParam.rgEphemeralIdentifier[num] = CAPI.LocalAlloc(64U, new IntPtr(Marshal.SizeOf(typeof(CAPI.CRYPT_ALGORITHM_IDENTIFIER))));
						Marshal.WriteIntPtr(intPtr23, encryptParam.rgEphemeralIdentifier[num].DangerousGetHandle());
						array2 = Encoding.ASCII.GetBytes(cert_INFO.SubjectPublicKeyInfo.Algorithm.pszObjId);
						encryptParam.rgszEphemeralObjId[num] = CAPI.LocalAlloc(64U, new IntPtr(array2.Length + 1));
						Marshal.Copy(array2, 0, encryptParam.rgszEphemeralObjId[num].DangerousGetHandle(), array2.Length);
						intPtr19 = new IntPtr((long)encryptParam.rgEphemeralIdentifier[num].DangerousGetHandle() + (long)Marshal.OffsetOf(typeof(CAPI.CRYPT_ALGORITHM_IDENTIFIER), "pszObjId"));
						Marshal.WriteIntPtr(intPtr19, encryptParam.rgszEphemeralObjId[num].DangerousGetHandle());
						IntPtr intPtr24 = new IntPtr((long)encryptParam.rgEphemeralIdentifier[num].DangerousGetHandle() + (long)Marshal.OffsetOf(typeof(CAPI.CRYPT_ALGORITHM_IDENTIFIER), "Parameters"));
						IntPtr intPtr25 = new IntPtr((long)intPtr24 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "cbData"));
						Marshal.WriteInt32(intPtr25, (int)cert_INFO.SubjectPublicKeyInfo.Algorithm.Parameters.cbData);
						IntPtr intPtr26 = new IntPtr((long)intPtr24 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "pbData"));
						Marshal.WriteIntPtr(intPtr26, cert_INFO.SubjectPublicKeyInfo.Algorithm.Parameters.pbData);
						IntPtr intPtr27 = new IntPtr((long)intPtr + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_KEY_AGREE_RECIPIENT_ENCODE_INFO), "cRecipientEncryptedKeys"));
						Marshal.WriteInt32(intPtr27, 1);
						encryptParam.prgpEncryptedKey[num] = CAPI.LocalAlloc(64U, new IntPtr(Marshal.SizeOf(typeof(IntPtr))));
						IntPtr intPtr28 = new IntPtr((long)intPtr + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_KEY_AGREE_RECIPIENT_ENCODE_INFO), "rgpRecipientEncryptedKeys"));
						Marshal.WriteIntPtr(intPtr28, encryptParam.prgpEncryptedKey[num].DangerousGetHandle());
						encryptParam.rgpEncryptedKey[num] = CAPI.LocalAlloc(64U, new IntPtr(Marshal.SizeOf(typeof(CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_ENCODE_INFO))));
						Marshal.WriteIntPtr(encryptParam.prgpEncryptedKey[num].DangerousGetHandle(), encryptParam.rgpEncryptedKey[num].DangerousGetHandle());
						intPtr17 = new IntPtr((long)encryptParam.rgpEncryptedKey[num].DangerousGetHandle() + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_ENCODE_INFO), "cbSize"));
						Marshal.WriteInt32(intPtr17, Marshal.SizeOf(typeof(CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_ENCODE_INFO)));
						IntPtr intPtr29 = new IntPtr((long)encryptParam.rgpEncryptedKey[num].DangerousGetHandle() + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_ENCODE_INFO), "RecipientPublicKey"));
						intPtr25 = new IntPtr((long)intPtr29 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPT_BIT_BLOB), "cbData"));
						Marshal.WriteInt32(intPtr25, (int)cert_INFO.SubjectPublicKeyInfo.PublicKey.cbData);
						intPtr26 = new IntPtr((long)intPtr29 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPT_BIT_BLOB), "pbData"));
						Marshal.WriteIntPtr(intPtr26, cert_INFO.SubjectPublicKeyInfo.PublicKey.pbData);
						IntPtr intPtr30 = new IntPtr((long)intPtr29 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPT_BIT_BLOB), "cUnusedBits"));
						Marshal.WriteInt32(intPtr30, (int)cert_INFO.SubjectPublicKeyInfo.PublicKey.cUnusedBits);
						IntPtr intPtr31 = new IntPtr((long)encryptParam.rgpEncryptedKey[num].DangerousGetHandle() + (long)Marshal.OffsetOf(typeof(CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_ENCODE_INFO), "RecipientId"));
						IntPtr intPtr32 = new IntPtr((long)intPtr31 + (long)Marshal.OffsetOf(typeof(CAPI.CERT_ID), "dwIdChoice"));
						if (cmsRecipient.RecipientIdentifierType == SubjectIdentifierType.SubjectKeyIdentifier)
						{
							Marshal.WriteInt32(intPtr32, 2);
							IntPtr intPtr33 = new IntPtr((long)intPtr31 + (long)Marshal.OffsetOf(typeof(CAPI.CERT_ID), "Value"));
							uint num6 = 0U;
							SafeLocalAllocHandle safeLocalAllocHandle2 = SafeLocalAllocHandle.InvalidHandle;
							if (!CAPI.CAPISafe.CertGetCertificateContextProperty(X509Utils.GetCertContext(certificate), 20U, safeLocalAllocHandle2, ref num6))
							{
								throw new CryptographicException(Marshal.GetLastWin32Error());
							}
							safeLocalAllocHandle2 = CAPI.LocalAlloc(64U, new IntPtr((long)(unchecked((ulong)num6))));
							if (!CAPI.CAPISafe.CertGetCertificateContextProperty(X509Utils.GetCertContext(certificate), 20U, safeLocalAllocHandle2, ref num6))
							{
								throw new CryptographicException(Marshal.GetLastWin32Error());
							}
							encryptParam.rgSubjectKeyIdentifier[num] = safeLocalAllocHandle2;
							intPtr25 = new IntPtr((long)intPtr33 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "cbData"));
							Marshal.WriteInt32(intPtr25, (int)num6);
							intPtr26 = new IntPtr((long)intPtr33 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "pbData"));
							Marshal.WriteIntPtr(intPtr26, safeLocalAllocHandle2.DangerousGetHandle());
						}
						else
						{
							Marshal.WriteInt32(intPtr32, 1);
							IntPtr intPtr34 = new IntPtr((long)intPtr31 + (long)Marshal.OffsetOf(typeof(CAPI.CERT_ID), "Value"));
							IntPtr intPtr35 = new IntPtr((long)intPtr34 + (long)Marshal.OffsetOf(typeof(CAPI.CERT_ISSUER_SERIAL_NUMBER), "Issuer"));
							intPtr25 = new IntPtr((long)intPtr35 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "cbData"));
							Marshal.WriteInt32(intPtr25, (int)cert_INFO.Issuer.cbData);
							intPtr26 = new IntPtr((long)intPtr35 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "pbData"));
							Marshal.WriteIntPtr(intPtr26, cert_INFO.Issuer.pbData);
							IntPtr intPtr36 = new IntPtr((long)intPtr34 + (long)Marshal.OffsetOf(typeof(CAPI.CERT_ISSUER_SERIAL_NUMBER), "SerialNumber"));
							intPtr25 = new IntPtr((long)intPtr36 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "cbData"));
							Marshal.WriteInt32(intPtr25, (int)cert_INFO.SerialNumber.cbData);
							intPtr26 = new IntPtr((long)intPtr36 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "pbData"));
							Marshal.WriteIntPtr(intPtr26, cert_INFO.SerialNumber.pbData);
						}
						num++;
						intPtr = new IntPtr((long)intPtr + unchecked((long)Marshal.SizeOf(typeof(CAPI.CMSG_KEY_AGREE_RECIPIENT_ENCODE_INFO))));
					}
				}
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00015D4C File Offset: 0x00013F4C
		[SecurityCritical]
		private static void SetPkcs7RecipientParams(CmsRecipientCollection recipients, ref EnvelopedCms.CMSG_ENCRYPT_PARAM encryptParam, out List<SafeCertContextHandle> certContexts)
		{
			int count = recipients.Count;
			certContexts = new List<SafeCertContextHandle>();
			uint num = checked((uint)count * (uint)Marshal.SizeOf(typeof(IntPtr)));
			encryptParam.rgpRecipients = CAPI.LocalAlloc(64U, new IntPtr((long)((ulong)num)));
			IntPtr intPtr = encryptParam.rgpRecipients.DangerousGetHandle();
			checked
			{
				for (int i = 0; i < count; i++)
				{
					SafeCertContextHandle certContext = X509Utils.GetCertContext(recipients[i].Certificate);
					certContexts.Add(certContext);
					IntPtr intPtr2 = certContext.DangerousGetHandle();
					CAPI.CERT_CONTEXT cert_CONTEXT = (CAPI.CERT_CONTEXT)Marshal.PtrToStructure(intPtr2, typeof(CAPI.CERT_CONTEXT));
					Marshal.WriteIntPtr(intPtr, cert_CONTEXT.pCertInfo);
					intPtr = new IntPtr((long)intPtr + unchecked((long)Marshal.SizeOf(typeof(IntPtr))));
				}
			}
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00015E14 File Offset: 0x00014014
		[SecurityCritical]
		private static SafeCertStoreHandle BuildDecryptorStore(X509Certificate2Collection extraStore)
		{
			X509Certificate2Collection x509Certificate2Collection = new X509Certificate2Collection();
			try
			{
				X509Store x509Store = new X509Store("MY", StoreLocation.CurrentUser);
				x509Store.Open(OpenFlags.OpenExistingOnly | OpenFlags.IncludeArchived);
				x509Certificate2Collection.AddRange(x509Store.Certificates);
				x509Store.Close();
			}
			catch (SecurityException)
			{
			}
			try
			{
				X509Store x509Store2 = new X509Store("MY", StoreLocation.LocalMachine);
				x509Store2.Open(OpenFlags.OpenExistingOnly | OpenFlags.IncludeArchived);
				x509Certificate2Collection.AddRange(x509Store2.Certificates);
				x509Store2.Close();
			}
			catch (SecurityException)
			{
			}
			if (x509Certificate2Collection.Count == 0 && extraStore.Count == 0)
			{
				throw new CryptographicException(-2146889717);
			}
			SafeCertStoreHandle safeCertStoreHandle;
			try
			{
				safeCertStoreHandle = X509Utils.ExportToMemoryStore(x509Certificate2Collection, extraStore);
			}
			finally
			{
				foreach (X509Certificate2 x509Certificate in x509Certificate2Collection)
				{
					x509Certificate.Reset();
				}
			}
			return safeCertStoreHandle;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00015EF4 File Offset: 0x000140F4
		[SecurityCritical]
		private static SafeCertStoreHandle BuildOriginatorStore(X509Certificate2Collection bagOfCerts, X509Certificate2Collection extraStore)
		{
			X509Certificate2Collection x509Certificate2Collection = new X509Certificate2Collection();
			try
			{
				X509Store x509Store = new X509Store("AddressBook", StoreLocation.CurrentUser);
				x509Store.Open(OpenFlags.OpenExistingOnly | OpenFlags.IncludeArchived);
				x509Certificate2Collection.AddRange(x509Store.Certificates);
				x509Store.Close();
			}
			catch (SecurityException)
			{
			}
			try
			{
				X509Store x509Store2 = new X509Store("AddressBook", StoreLocation.LocalMachine);
				x509Store2.Open(OpenFlags.OpenExistingOnly | OpenFlags.IncludeArchived);
				x509Certificate2Collection.AddRange(x509Store2.Certificates);
				x509Store2.Close();
			}
			catch (SecurityException)
			{
			}
			X509Certificate2Collection x509Certificate2Collection2;
			if (bagOfCerts != null && extraStore != null)
			{
				x509Certificate2Collection2 = new X509Certificate2Collection();
				x509Certificate2Collection2.AddRange(bagOfCerts);
				x509Certificate2Collection2.AddRange(extraStore);
			}
			else if (bagOfCerts != null)
			{
				x509Certificate2Collection2 = bagOfCerts;
			}
			else if (extraStore != null)
			{
				x509Certificate2Collection2 = extraStore;
			}
			else
			{
				x509Certificate2Collection2 = null;
			}
			if (x509Certificate2Collection.Count == 0 && x509Certificate2Collection2.Count == 0)
			{
				throw new CryptographicException(-2146885628);
			}
			SafeCertStoreHandle safeCertStoreHandle;
			try
			{
				safeCertStoreHandle = X509Utils.ExportToMemoryStore(x509Certificate2Collection, x509Certificate2Collection2);
			}
			finally
			{
				foreach (X509Certificate2 x509Certificate in x509Certificate2Collection)
				{
					x509Certificate.Reset();
				}
			}
			return safeCertStoreHandle;
		}

		// Token: 0x040004A8 RID: 1192
		[SecurityCritical]
		private SafeCryptMsgHandle m_safeCryptMsgHandle;

		// Token: 0x040004A9 RID: 1193
		private int m_version;

		// Token: 0x040004AA RID: 1194
		private SubjectIdentifierType m_recipientIdentifierType;

		// Token: 0x040004AB RID: 1195
		private ContentInfo m_contentInfo;

		// Token: 0x040004AC RID: 1196
		private AlgorithmIdentifier m_encryptionAlgorithm;

		// Token: 0x040004AD RID: 1197
		private X509Certificate2Collection m_certificates;

		// Token: 0x040004AE RID: 1198
		private CryptographicAttributeObjectCollection m_unprotectedAttributes;

		// Token: 0x020000DF RID: 223
		[SecurityCritical]
		private struct CMSG_DECRYPT_PARAM
		{
			// Token: 0x04000677 RID: 1655
			internal SafeCertContextHandle safeCertContextHandle;

			// Token: 0x04000678 RID: 1656
			internal SafeCryptProvHandle safeCryptProvHandle;

			// Token: 0x04000679 RID: 1657
			internal uint keySpec;
		}

		// Token: 0x020000E0 RID: 224
		[SecurityCritical]
		private struct CMSG_ENCRYPT_PARAM
		{
			// Token: 0x0400067A RID: 1658
			internal bool useCms;

			// Token: 0x0400067B RID: 1659
			internal SafeCryptProvHandle safeCryptProvHandle;

			// Token: 0x0400067C RID: 1660
			internal SafeLocalAllocHandle pvEncryptionAuxInfo;

			// Token: 0x0400067D RID: 1661
			internal SafeLocalAllocHandle rgpRecipients;

			// Token: 0x0400067E RID: 1662
			internal SafeLocalAllocHandle rgCertEncoded;

			// Token: 0x0400067F RID: 1663
			internal SafeLocalAllocHandle rgUnprotectedAttr;

			// Token: 0x04000680 RID: 1664
			internal SafeLocalAllocHandle[] rgSubjectKeyIdentifier;

			// Token: 0x04000681 RID: 1665
			internal SafeLocalAllocHandle[] rgszObjId;

			// Token: 0x04000682 RID: 1666
			internal SafeLocalAllocHandle[] rgszKeyWrapObjId;

			// Token: 0x04000683 RID: 1667
			internal SafeLocalAllocHandle[] rgKeyWrapAuxInfo;

			// Token: 0x04000684 RID: 1668
			internal SafeLocalAllocHandle[] rgEphemeralIdentifier;

			// Token: 0x04000685 RID: 1669
			internal SafeLocalAllocHandle[] rgszEphemeralObjId;

			// Token: 0x04000686 RID: 1670
			internal SafeLocalAllocHandle[] rgUserKeyingMaterial;

			// Token: 0x04000687 RID: 1671
			internal SafeLocalAllocHandle[] prgpEncryptedKey;

			// Token: 0x04000688 RID: 1672
			internal SafeLocalAllocHandle[] rgpEncryptedKey;
		}
	}
}
