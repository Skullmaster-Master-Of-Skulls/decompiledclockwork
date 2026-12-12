using System;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.Pkcs9MessageDigest" /> class defines the message digest of a CMS/PKCS #7 message.</summary>
	// Token: 0x02000074 RID: 116
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class Pkcs9MessageDigest : Pkcs9AttributeObject
	{
		// Token: 0x0600046C RID: 1132 RVA: 0x0001694F File Offset: 0x00014B4F
		internal Pkcs9MessageDigest(byte[] encodedMessageDigest)
			: base(Oid.FromOidValue("1.2.840.113549.1.9.4", OidGroup.ExtensionOrAttribute), encodedMessageDigest)
		{
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.Pkcs9MessageDigest.#ctor" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.Pkcs9MessageDigest" /> class.</summary>
		// Token: 0x0600046D RID: 1133 RVA: 0x00016963 File Offset: 0x00014B63
		public Pkcs9MessageDigest()
			: base(Oid.FromOidValue("1.2.840.113549.1.9.4", OidGroup.ExtensionOrAttribute))
		{
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.Pkcs9MessageDigest.MessageDigest" /> property retrieves the message digest.</summary>
		/// <returns>An array of byte values that contains the message digest.</returns>
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x00016976 File Offset: 0x00014B76
		public byte[] MessageDigest
		{
			get
			{
				if (!this.m_decoded && base.RawData != null)
				{
					this.Decode();
				}
				return this.m_messageDigest;
			}
		}

		/// <summary>Copies information from an <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object.</summary>
		/// <param name="asnEncodedData">The <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object from which to copy information.</param>
		// Token: 0x0600046F RID: 1135 RVA: 0x00016994 File Offset: 0x00014B94
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			base.CopyFrom(asnEncodedData);
			this.m_decoded = false;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x000169A4 File Offset: 0x00014BA4
		private void Decode()
		{
			this.m_messageDigest = PkcsUtils.DecodeOctetBytes(base.RawData);
			this.m_decoded = true;
		}

		// Token: 0x040004C5 RID: 1221
		private byte[] m_messageDigest;

		// Token: 0x040004C6 RID: 1222
		private bool m_decoded;
	}
}
