using System;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> class represents information about a CMS/PKCS #7 message recipient. The <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> class is an abstract class inherited by the <see cref="T:System.Security.Cryptography.Pkcs.KeyAgreeRecipientInfo" /> and <see cref="T:System.Security.Cryptography.Pkcs.KeyTransRecipientInfo" /> classes.</summary>
	// Token: 0x02000077 RID: 119
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public abstract class RecipientInfo
	{
		// Token: 0x06000471 RID: 1137 RVA: 0x000044A9 File Offset: 0x000026A9
		internal RecipientInfo()
		{
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x000169C0 File Offset: 0x00014BC0
		[SecurityCritical]
		internal RecipientInfo(RecipientInfoType recipientInfoType, RecipientSubType recipientSubType, SafeLocalAllocHandle pCmsgRecipientInfo, object cmsgRecipientInfo, uint index)
		{
			if (recipientInfoType < RecipientInfoType.Unknown || recipientInfoType > RecipientInfoType.KeyAgreement)
			{
				recipientInfoType = RecipientInfoType.Unknown;
			}
			if (recipientSubType < RecipientSubType.Unknown || recipientSubType > RecipientSubType.PublicKeyAgreement)
			{
				recipientSubType = RecipientSubType.Unknown;
			}
			this.m_recipentInfoType = recipientInfoType;
			this.m_recipientSubType = recipientSubType;
			this.m_pCmsgRecipientInfo = pCmsgRecipientInfo;
			this.m_cmsgRecipientInfo = cmsgRecipientInfo;
			this.m_index = index;
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.RecipientInfo.Type" /> property retrieves the type of the recipient. The type of the recipient determines which of two major protocols is used to establish a key between the originator and the recipient of a CMS/PKCS #7 message.</summary>
		/// <returns>A value of the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoType" /> enumeration that defines the type of the recipient.</returns>
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x00016A0E File Offset: 0x00014C0E
		public RecipientInfoType Type
		{
			get
			{
				return this.m_recipentInfoType;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.RecipientInfo.Version" /> abstract property retrieves the version of the recipient information. Derived classes automatically set this property for their objects, and the value indicates whether it is using PKCS #7 or Cryptographic Message Syntax (CMS) to protect messages. The version also implies whether the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> object establishes a cryptographic key by a key agreement algorithm or a key transport algorithm.</summary>
		/// <returns>An <see cref="T:System.Int32" /> value that represents the version of the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> object.</returns>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000474 RID: 1140
		public abstract int Version { get; }

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.RecipientInfo.RecipientIdentifier" /> abstract property retrieves the identifier of the recipient.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.SubjectIdentifier" /> object that contains the identifier of the recipient.</returns>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000475 RID: 1141
		public abstract SubjectIdentifier RecipientIdentifier { get; }

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.RecipientInfo.KeyEncryptionAlgorithm" /> abstract property retrieves the algorithm used to perform the key establishment.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.Pkcs.AlgorithmIdentifier" /> object that contains the value of the algorithm used to establish the key between the originator and recipient of the CMS/PKCS #7 message.</returns>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000476 RID: 1142
		public abstract AlgorithmIdentifier KeyEncryptionAlgorithm { get; }

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.RecipientInfo.EncryptedKey" /> abstract property retrieves the encrypted recipient keying material.</summary>
		/// <returns>An array of byte values that contain the encrypted recipient keying material.</returns>
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000477 RID: 1143
		public abstract byte[] EncryptedKey { get; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x00016A16 File Offset: 0x00014C16
		internal RecipientSubType SubType
		{
			get
			{
				return this.m_recipientSubType;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00016A1E File Offset: 0x00014C1E
		internal SafeLocalAllocHandle pCmsgRecipientInfo
		{
			[SecurityCritical]
			get
			{
				return this.m_pCmsgRecipientInfo;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00016A26 File Offset: 0x00014C26
		internal object CmsgRecipientInfo
		{
			get
			{
				return this.m_cmsgRecipientInfo;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00016A2E File Offset: 0x00014C2E
		internal uint Index
		{
			get
			{
				return this.m_index;
			}
		}

		// Token: 0x040004D1 RID: 1233
		private RecipientInfoType m_recipentInfoType;

		// Token: 0x040004D2 RID: 1234
		private RecipientSubType m_recipientSubType;

		// Token: 0x040004D3 RID: 1235
		[SecurityCritical]
		private SafeLocalAllocHandle m_pCmsgRecipientInfo;

		// Token: 0x040004D4 RID: 1236
		private object m_cmsgRecipientInfo;

		// Token: 0x040004D5 RID: 1237
		private uint m_index;
	}
}
