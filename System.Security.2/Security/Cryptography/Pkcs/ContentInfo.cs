using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.ContentInfo" /> class represents the CMS/PKCS #7 ContentInfo data structure as defined in the CMS/PKCS #7 standards document. This data structure is the basis for all CMS/PKCS #7 messages.</summary>
	// Token: 0x02000083 RID: 131
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class ContentInfo
	{
		// Token: 0x060004C1 RID: 1217 RVA: 0x00017DD1 File Offset: 0x00015FD1
		private ContentInfo()
			: this(Oid.FromOidValue("1.2.840.113549.1.7.1", OidGroup.ExtensionOrAttribute), new byte[0])
		{
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.ContentInfo.#ctor(System.Byte[])" /> constructor  creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.ContentInfo" /> class by using an array of byte values as the data and a default <paramref name="object identifier" /> (OID) that represents the content type.</summary>
		/// <param name="content">An array of byte values that represents the data from which to create the <see cref="T:System.Security.Cryptography.Pkcs.ContentInfo" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference  was passed to a method that does not accept it as a valid argument.</exception>
		// Token: 0x060004C2 RID: 1218 RVA: 0x00017DEA File Offset: 0x00015FEA
		public ContentInfo(byte[] content)
			: this(Oid.FromOidValue("1.2.840.113549.1.7.1", OidGroup.ExtensionOrAttribute), content)
		{
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.ContentInfo.#ctor(System.Security.Cryptography.Oid,System.Byte[])" /> constructor  creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.ContentInfo" /> class by using the specified content type and an array of byte values as the data.</summary>
		/// <param name="contentType">An <see cref="T:System.Security.Cryptography.Oid" /> object that contains an object identifier (OID) that specifies the content type of the content. This can be data, digestedData, encryptedData, envelopedData, hashedData, signedAndEnvelopedData, or signedData.  For more information, see  Remarks.</param>
		/// <param name="content">An array of byte values that represents the data from which to create the <see cref="T:System.Security.Cryptography.Pkcs.ContentInfo" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference  was passed to a method that does not accept it as a valid argument.</exception>
		// Token: 0x060004C3 RID: 1219 RVA: 0x00017DFE File Offset: 0x00015FFE
		public ContentInfo(Oid contentType, byte[] content)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			this.m_contentType = contentType;
			this.m_content = content;
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.ContentInfo.ContentType" /> property  retrieves the <see cref="T:System.Security.Cryptography.Oid" /> object that contains the <paramref name="object identifier" /> (OID)  of the content type of the inner content of the CMS/PKCS #7 message.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.Oid" /> object that contains the OID value that represents the content type.</returns>
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00017E3B File Offset: 0x0001603B
		public Oid ContentType
		{
			get
			{
				return this.m_contentType;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.ContentInfo.Content" /> property  retrieves the content of the CMS/PKCS #7 message.</summary>
		/// <returns>An array of byte values that represents the content data.</returns>
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00017E43 File Offset: 0x00016043
		public byte[] Content
		{
			get
			{
				return this.m_content;
			}
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00017E4C File Offset: 0x0001604C
		[SecuritySafeCritical]
		~ContentInfo()
		{
			if (this.m_gcHandle.IsAllocated)
			{
				this.m_gcHandle.Free();
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00017E8C File Offset: 0x0001608C
		internal IntPtr pContent
		{
			[SecurityCritical]
			get
			{
				if (IntPtr.Zero == this.m_pContent && this.m_content != null && this.m_content.Length != 0)
				{
					this.m_gcHandle = GCHandle.Alloc(this.m_content, GCHandleType.Pinned);
					this.m_pContent = Marshal.UnsafeAddrOfPinnedArrayElement(this.m_content, 0);
				}
				return this.m_pContent;
			}
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.ContentInfo.GetContentType(System.Byte[])" /> static method  retrieves the outer content type of the encoded <see cref="T:System.Security.Cryptography.Pkcs.ContentInfo" /> message represented by an array of byte values.</summary>
		/// <param name="encodedMessage">An array of byte values that represents the encoded <see cref="T:System.Security.Cryptography.Pkcs.ContentInfo" /> message from which to retrieve the outer content type.</param>
		/// <returns>If the method succeeds, the method returns an <see cref="T:System.Security.Cryptography.Oid" /> object that contains the outer content type of the specified encoded <see cref="T:System.Security.Cryptography.Pkcs.ContentInfo" /> message.  
		///  If the method fails, it throws an exception.</returns>
		/// <exception cref="T:System.ArgumentNullException">A null reference  was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">An error occurred during a cryptographic operation.</exception>
		// Token: 0x060004C8 RID: 1224 RVA: 0x00017EE8 File Offset: 0x000160E8
		[SecuritySafeCritical]
		public static Oid GetContentType(byte[] encodedMessage)
		{
			if (encodedMessage == null)
			{
				throw new ArgumentNullException("encodedMessage");
			}
			SafeCryptMsgHandle safeCryptMsgHandle = CAPI.CAPISafe.CryptMsgOpenToDecode(65537U, 0U, 0U, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
			if (safeCryptMsgHandle == null || safeCryptMsgHandle.IsInvalid)
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			if (!CAPI.CAPISafe.CryptMsgUpdate(safeCryptMsgHandle, encodedMessage, (uint)encodedMessage.Length, true))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			Oid oid;
			switch (PkcsUtils.GetMessageType(safeCryptMsgHandle))
			{
			case 1U:
				oid = Oid.FromOidValue("1.2.840.113549.1.7.1", OidGroup.ExtensionOrAttribute);
				break;
			case 2U:
				oid = Oid.FromOidValue("1.2.840.113549.1.7.2", OidGroup.ExtensionOrAttribute);
				break;
			case 3U:
				oid = Oid.FromOidValue("1.2.840.113549.1.7.3", OidGroup.ExtensionOrAttribute);
				break;
			case 4U:
				oid = Oid.FromOidValue("1.2.840.113549.1.7.4", OidGroup.ExtensionOrAttribute);
				break;
			case 5U:
				oid = Oid.FromOidValue("1.2.840.113549.1.7.5", OidGroup.ExtensionOrAttribute);
				break;
			case 6U:
				oid = Oid.FromOidValue("1.2.840.113549.1.7.6", OidGroup.ExtensionOrAttribute);
				break;
			default:
				throw new CryptographicException(-2146889724);
			}
			safeCryptMsgHandle.Dispose();
			return oid;
		}

		// Token: 0x04000500 RID: 1280
		private Oid m_contentType;

		// Token: 0x04000501 RID: 1281
		private byte[] m_content;

		// Token: 0x04000502 RID: 1282
		private IntPtr m_pContent = IntPtr.Zero;

		// Token: 0x04000503 RID: 1283
		private GCHandle m_gcHandle;
	}
}
