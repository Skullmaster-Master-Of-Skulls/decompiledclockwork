using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.KeyAgreeRecipientInfo" /> class defines key agreement recipient information. Key agreement algorithms typically use the Diffie-Hellman key agreement algorithm, in which the two parties that establish a shared cryptographic key both take part in its generation and, by definition, agree on that key. This is in contrast to key transport algorithms, in which one party generates the key unilaterally and sends, or transports it, to the other party.</summary>
	// Token: 0x02000079 RID: 121
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class KeyAgreeRecipientInfo : RecipientInfo
	{
		// Token: 0x06000483 RID: 1155 RVA: 0x00016C0F File Offset: 0x00014E0F
		private KeyAgreeRecipientInfo()
		{
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00016C18 File Offset: 0x00014E18
		[SecurityCritical]
		internal KeyAgreeRecipientInfo(SafeLocalAllocHandle pRecipientInfo, CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO certIdRecipient, uint index, uint subIndex)
			: base(RecipientInfoType.KeyAgreement, RecipientSubType.CertIdKeyAgreement, pRecipientInfo, certIdRecipient, index)
		{
			checked
			{
				IntPtr intPtr = Marshal.ReadIntPtr(new IntPtr((long)certIdRecipient.rgpRecipientEncryptedKeys + (long)(unchecked((ulong)subIndex) * (ulong)(unchecked((long)Marshal.SizeOf(typeof(IntPtr)))))));
				CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO cmsg_RECIPIENT_ENCRYPTED_KEY_INFO = (CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO)Marshal.PtrToStructure(intPtr, typeof(CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO));
				this.Reset(1U, certIdRecipient.dwVersion, cmsg_RECIPIENT_ENCRYPTED_KEY_INFO, subIndex);
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00016C88 File Offset: 0x00014E88
		[SecurityCritical]
		internal KeyAgreeRecipientInfo(SafeLocalAllocHandle pRecipientInfo, CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO publicKeyRecipient, uint index, uint subIndex)
			: base(RecipientInfoType.KeyAgreement, RecipientSubType.PublicKeyAgreement, pRecipientInfo, publicKeyRecipient, index)
		{
			checked
			{
				IntPtr intPtr = Marshal.ReadIntPtr(new IntPtr((long)publicKeyRecipient.rgpRecipientEncryptedKeys + (long)(unchecked((ulong)subIndex) * (ulong)(unchecked((long)Marshal.SizeOf(typeof(IntPtr)))))));
				CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO cmsg_RECIPIENT_ENCRYPTED_KEY_INFO = (CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO)Marshal.PtrToStructure(intPtr, typeof(CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO));
				this.Reset(2U, publicKeyRecipient.dwVersion, cmsg_RECIPIENT_ENCRYPTED_KEY_INFO, subIndex);
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.KeyAgreeRecipientInfo.Version" /> property retrieves the version of the key agreement recipient. This is automatically set for  objects in this class, and the value  implies that the recipient is taking part in a key agreement algorithm.</summary>
		/// <returns>The version of the <see cref="T:System.Security.Cryptography.Pkcs.KeyAgreeRecipientInfo" /> object.</returns>
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x00016CF6 File Offset: 0x00014EF6
		public override int Version
		{
			get
			{
				return this.m_version;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.KeyAgreeRecipientInfo.OriginatorIdentifierOrKey" /> property retrieves information about the originator of the key agreement for key agreement algorithms that warrant it.</summary>
		/// <returns>An object that contains information about the originator of the key agreement.</returns>
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00016D00 File Offset: 0x00014F00
		public SubjectIdentifierOrKey OriginatorIdentifierOrKey
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_originatorIdentifier == null)
				{
					if (this.m_originatorChoice == 1U)
					{
						CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO cmsg_KEY_AGREE_CERT_ID_RECIPIENT_INFO = (CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO)base.CmsgRecipientInfo;
						this.m_originatorIdentifier = new SubjectIdentifierOrKey(cmsg_KEY_AGREE_CERT_ID_RECIPIENT_INFO.OriginatorCertId);
					}
					else
					{
						CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO cmsg_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO = (CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO)base.CmsgRecipientInfo;
						this.m_originatorIdentifier = new SubjectIdentifierOrKey(cmsg_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO.OriginatorPublicKeyInfo);
					}
				}
				return this.m_originatorIdentifier;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.KeyAgreeRecipientInfo.RecipientIdentifier" /> property retrieves the identifier of the recipient.</summary>
		/// <returns>The identifier of the recipient.</returns>
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00016D60 File Offset: 0x00014F60
		public override SubjectIdentifier RecipientIdentifier
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_recipientIdentifier == null)
				{
					this.m_recipientIdentifier = new SubjectIdentifier(this.m_encryptedKeyInfo.RecipientId);
				}
				return this.m_recipientIdentifier;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.KeyAgreeRecipientInfo.Date" /> property retrieves the date and time of the start of the key agreement protocol by the originator.</summary>
		/// <returns>The date and time of the start of the key agreement protocol by the originator.</returns>
		/// <exception cref="T:System.InvalidOperationException">The recipient identifier type is not a subject key identifier.</exception>
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00016D88 File Offset: 0x00014F88
		public DateTime Date
		{
			get
			{
				if (this.m_date == DateTime.MinValue)
				{
					if (this.RecipientIdentifier.Type != SubjectIdentifierType.SubjectKeyIdentifier)
					{
						throw new InvalidOperationException(SecurityResources.GetResourceString("Cryptography_Cms_Key_Agree_Date_Not_Available"));
					}
					long num = (long)(((ulong)this.m_encryptedKeyInfo.Date.dwHighDateTime << 32) | (ulong)this.m_encryptedKeyInfo.Date.dwLowDateTime);
					this.m_date = DateTime.FromFileTimeUtc(num);
				}
				return this.m_date;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.KeyAgreeRecipientInfo.OtherKeyAttribute" /> property retrieves attributes of the keying material.</summary>
		/// <returns>The attributes of the keying material.</returns>
		/// <exception cref="T:System.InvalidOperationException">The recipient identifier type is not a subject key identifier.</exception>
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00016E00 File Offset: 0x00015000
		public CryptographicAttributeObject OtherKeyAttribute
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_otherKeyAttribute == null)
				{
					if (this.RecipientIdentifier.Type != SubjectIdentifierType.SubjectKeyIdentifier)
					{
						throw new InvalidOperationException(SecurityResources.GetResourceString("Cryptography_Cms_Key_Agree_Other_Key_Attribute_Not_Available"));
					}
					if (this.m_encryptedKeyInfo.pOtherAttr != IntPtr.Zero)
					{
						CAPI.CRYPT_ATTRIBUTE_TYPE_VALUE crypt_ATTRIBUTE_TYPE_VALUE = (CAPI.CRYPT_ATTRIBUTE_TYPE_VALUE)Marshal.PtrToStructure(this.m_encryptedKeyInfo.pOtherAttr, typeof(CAPI.CRYPT_ATTRIBUTE_TYPE_VALUE));
						this.m_otherKeyAttribute = new CryptographicAttributeObject(crypt_ATTRIBUTE_TYPE_VALUE);
					}
				}
				return this.m_otherKeyAttribute;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.KeyAgreeRecipientInfo.KeyEncryptionAlgorithm" /> property retrieves the algorithm used to perform the key agreement.</summary>
		/// <returns>The value of the algorithm used to perform the key agreement.</returns>
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00016E7C File Offset: 0x0001507C
		public override AlgorithmIdentifier KeyEncryptionAlgorithm
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_encryptionAlgorithm == null)
				{
					if (this.m_originatorChoice == 1U)
					{
						CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO cmsg_KEY_AGREE_CERT_ID_RECIPIENT_INFO = (CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO)base.CmsgRecipientInfo;
						this.m_encryptionAlgorithm = new AlgorithmIdentifier(cmsg_KEY_AGREE_CERT_ID_RECIPIENT_INFO.KeyEncryptionAlgorithm);
					}
					else
					{
						CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO cmsg_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO = (CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO)base.CmsgRecipientInfo;
						this.m_encryptionAlgorithm = new AlgorithmIdentifier(cmsg_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO.KeyEncryptionAlgorithm);
					}
				}
				return this.m_encryptionAlgorithm;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.KeyAgreeRecipientInfo.EncryptedKey" /> property retrieves the encrypted recipient keying material.</summary>
		/// <returns>An array of byte values that contain the encrypted recipient keying material.</returns>
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x00016EDC File Offset: 0x000150DC
		public override byte[] EncryptedKey
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_encryptedKey.Length == 0 && this.m_encryptedKeyInfo.EncryptedKey.cbData > 0U)
				{
					this.m_encryptedKey = new byte[this.m_encryptedKeyInfo.EncryptedKey.cbData];
					Marshal.Copy(this.m_encryptedKeyInfo.EncryptedKey.pbData, this.m_encryptedKey, 0, this.m_encryptedKey.Length);
				}
				return this.m_encryptedKey;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00016F4A File Offset: 0x0001514A
		internal CAPI.CERT_ID RecipientId
		{
			get
			{
				return this.m_encryptedKeyInfo.RecipientId;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00016F57 File Offset: 0x00015157
		internal uint SubIndex
		{
			get
			{
				return this.m_subIndex;
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00016F60 File Offset: 0x00015160
		private void Reset(uint originatorChoice, uint version, CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO encryptedKeyInfo, uint subIndex)
		{
			this.m_encryptedKeyInfo = encryptedKeyInfo;
			this.m_originatorChoice = originatorChoice;
			this.m_version = (int)version;
			this.m_originatorIdentifier = null;
			this.m_userKeyMaterial = new byte[0];
			this.m_encryptionAlgorithm = null;
			this.m_recipientIdentifier = null;
			this.m_encryptedKey = new byte[0];
			this.m_date = DateTime.MinValue;
			this.m_otherKeyAttribute = null;
			this.m_subIndex = subIndex;
		}

		// Token: 0x040004DA RID: 1242
		private CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO m_encryptedKeyInfo;

		// Token: 0x040004DB RID: 1243
		private uint m_originatorChoice;

		// Token: 0x040004DC RID: 1244
		private int m_version;

		// Token: 0x040004DD RID: 1245
		private SubjectIdentifierOrKey m_originatorIdentifier;

		// Token: 0x040004DE RID: 1246
		private byte[] m_userKeyMaterial;

		// Token: 0x040004DF RID: 1247
		private AlgorithmIdentifier m_encryptionAlgorithm;

		// Token: 0x040004E0 RID: 1248
		private SubjectIdentifier m_recipientIdentifier;

		// Token: 0x040004E1 RID: 1249
		private byte[] m_encryptedKey;

		// Token: 0x040004E2 RID: 1250
		private DateTime m_date;

		// Token: 0x040004E3 RID: 1251
		private CryptographicAttributeObject m_otherKeyAttribute;

		// Token: 0x040004E4 RID: 1252
		private uint m_subIndex;
	}
}
