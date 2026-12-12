using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.Pkcs9SigningTime" /> class defines the signing date and time of a signature. A <see cref="T:System.Security.Cryptography.Pkcs.Pkcs9SigningTime" /> object can  be used as an authenticated attribute of a <see cref="T:System.Security.Cryptography.Pkcs.CmsSigner" /> object when an authenticated date and time are to accompany a digital signature.</summary>
	// Token: 0x02000070 RID: 112
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class Pkcs9SigningTime : Pkcs9AttributeObject
	{
		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.Pkcs9SigningTime.#ctor" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.Pkcs9SigningTime" /> class.</summary>
		// Token: 0x06000452 RID: 1106 RVA: 0x00016614 File Offset: 0x00014814
		public Pkcs9SigningTime()
			: this(DateTime.Now)
		{
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.Pkcs9SigningTime.#ctor(System.DateTime)" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.Pkcs9SigningTime" /> class by using the specified signing date and time.</summary>
		/// <param name="signingTime">A <see cref="T:System.DateTime" /> structure that represents the signing date and time of the signature.</param>
		// Token: 0x06000453 RID: 1107 RVA: 0x00016621 File Offset: 0x00014821
		public Pkcs9SigningTime(DateTime signingTime)
			: base("1.2.840.113549.1.9.5", Pkcs9SigningTime.Encode(signingTime))
		{
			this.m_signingTime = signingTime;
			this.m_decoded = true;
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.Pkcs9SigningTime.#ctor(System.Byte[])" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.Pkcs9SigningTime" /> class by using the specified array of byte values as the encoded signing date and time of the content of a CMS/PKCS #7 message.</summary>
		/// <param name="encodedSigningTime">An array of byte values that specifies the encoded signing date and time of the CMS/PKCS #7 message.</param>
		// Token: 0x06000454 RID: 1108 RVA: 0x00016642 File Offset: 0x00014842
		public Pkcs9SigningTime(byte[] encodedSigningTime)
			: base("1.2.840.113549.1.9.5", encodedSigningTime)
		{
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.Pkcs9SigningTime.SigningTime" /> property retrieves a <see cref="T:System.DateTime" /> structure that represents the date and time that the message was signed.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> structure that contains the date and time the document was signed.</returns>
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00016650 File Offset: 0x00014850
		public DateTime SigningTime
		{
			get
			{
				if (!this.m_decoded && base.RawData != null)
				{
					this.Decode();
				}
				return this.m_signingTime;
			}
		}

		/// <summary>Copies information from a <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object.</summary>
		/// <param name="asnEncodedData">The <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object from which to copy information.</param>
		// Token: 0x06000456 RID: 1110 RVA: 0x0001666E File Offset: 0x0001486E
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			base.CopyFrom(asnEncodedData);
			this.m_decoded = false;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00016680 File Offset: 0x00014880
		[SecuritySafeCritical]
		private void Decode()
		{
			uint num = 0U;
			SafeLocalAllocHandle safeLocalAllocHandle = null;
			if (!CAPI.DecodeObject(new IntPtr(17L), base.RawData, out safeLocalAllocHandle, out num))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			long num2 = Marshal.ReadInt64(safeLocalAllocHandle.DangerousGetHandle());
			safeLocalAllocHandle.Dispose();
			this.m_signingTime = DateTime.FromFileTimeUtc(num2);
			this.m_decoded = true;
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x000166DC File Offset: 0x000148DC
		[SecuritySafeCritical]
		private static byte[] Encode(DateTime signingTime)
		{
			long num = signingTime.ToFileTimeUtc();
			SafeLocalAllocHandle safeLocalAllocHandle = CAPI.LocalAlloc(64U, new IntPtr(Marshal.SizeOf(typeof(long))));
			Marshal.WriteInt64(safeLocalAllocHandle.DangerousGetHandle(), num);
			byte[] array = new byte[0];
			if (!CAPI.EncodeObject("1.2.840.113549.1.9.5", safeLocalAllocHandle.DangerousGetHandle(), out array))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			safeLocalAllocHandle.Dispose();
			return array;
		}

		// Token: 0x040004BD RID: 1213
		private DateTime m_signingTime;

		// Token: 0x040004BE RID: 1214
		private bool m_decoded;
	}
}
