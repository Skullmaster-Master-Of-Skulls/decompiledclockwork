using System;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.Pkcs9ContentType" /> class defines the type of the content of a CMS/PKCS #7 message.</summary>
	// Token: 0x02000073 RID: 115
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class Pkcs9ContentType : Pkcs9AttributeObject
	{
		// Token: 0x06000467 RID: 1127 RVA: 0x0001688E File Offset: 0x00014A8E
		internal Pkcs9ContentType(byte[] encodedContentType)
			: base(Oid.FromOidValue("1.2.840.113549.1.9.3", OidGroup.ExtensionOrAttribute), encodedContentType)
		{
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.Pkcs9ContentType.#ctor" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.Pkcs9ContentType" /> class.</summary>
		// Token: 0x06000468 RID: 1128 RVA: 0x000168A2 File Offset: 0x00014AA2
		public Pkcs9ContentType()
			: base(Oid.FromOidValue("1.2.840.113549.1.9.3", OidGroup.ExtensionOrAttribute))
		{
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.Pkcs9ContentType.ContentType" /> property gets an <see cref="T:System.Security.Cryptography.Oid" /> object that contains the content type.</summary>
		/// <returns>An  <see cref="T:System.Security.Cryptography.Oid" /> object that contains the content type.</returns>
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x000168B5 File Offset: 0x00014AB5
		public Oid ContentType
		{
			get
			{
				if (!this.m_decoded && base.RawData != null)
				{
					this.Decode();
				}
				return this.m_contentType;
			}
		}

		/// <summary>Copies information from an <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object.</summary>
		/// <param name="asnEncodedData">The <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object from which to copy information.</param>
		// Token: 0x0600046A RID: 1130 RVA: 0x000168D3 File Offset: 0x00014AD3
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			base.CopyFrom(asnEncodedData);
			this.m_decoded = false;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x000168E4 File Offset: 0x00014AE4
		private void Decode()
		{
			if (base.RawData.Length < 2 || (int)base.RawData[1] != base.RawData.Length - 2)
			{
				throw new CryptographicException(-2146885630);
			}
			if (base.RawData[0] != 6)
			{
				throw new CryptographicException(-2146881269);
			}
			this.m_contentType = new Oid(PkcsUtils.DecodeObjectIdentifier(base.RawData, 2));
			this.m_decoded = true;
		}

		// Token: 0x040004C3 RID: 1219
		private Oid m_contentType;

		// Token: 0x040004C4 RID: 1220
		private bool m_decoded;
	}
}
