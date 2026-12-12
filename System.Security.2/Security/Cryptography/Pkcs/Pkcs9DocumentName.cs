using System;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.Pkcs9DocumentName" /> class defines the name of a CMS/PKCS #7 message.</summary>
	// Token: 0x02000071 RID: 113
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class Pkcs9DocumentName : Pkcs9AttributeObject
	{
		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.Pkcs9DocumentName.#ctor" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.Pkcs9DocumentName" /> class.</summary>
		// Token: 0x06000459 RID: 1113 RVA: 0x00016746 File Offset: 0x00014946
		public Pkcs9DocumentName()
			: base(new Oid("1.3.6.1.4.1.311.88.2.1"))
		{
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.Pkcs9DocumentName.#ctor(System.String)" /> constructor creates an instance of the  <see cref="T:System.Security.Cryptography.Pkcs.Pkcs9DocumentName" /> class by using the specified name for the CMS/PKCS #7 message.</summary>
		/// <param name="documentName">A  <see cref="T:System.String" /> object that specifies the name for the CMS/PKCS #7 message.</param>
		// Token: 0x0600045A RID: 1114 RVA: 0x00016758 File Offset: 0x00014958
		public Pkcs9DocumentName(string documentName)
			: base("1.3.6.1.4.1.311.88.2.1", Pkcs9DocumentName.Encode(documentName))
		{
			this.m_documentName = documentName;
			this.m_decoded = true;
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.Pkcs9DocumentName.#ctor(System.Byte[])" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.Pkcs9DocumentName" /> class by using the specified array of byte values as the encoded name of the content of a CMS/PKCS #7 message.</summary>
		/// <param name="encodedDocumentName">An array of byte values that specifies the encoded name of the CMS/PKCS #7 message.</param>
		// Token: 0x0600045B RID: 1115 RVA: 0x00016779 File Offset: 0x00014979
		public Pkcs9DocumentName(byte[] encodedDocumentName)
			: base("1.3.6.1.4.1.311.88.2.1", encodedDocumentName)
		{
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.Pkcs9DocumentName.DocumentName" /> property retrieves the document name.</summary>
		/// <returns>A <see cref="T:System.String" /> object that contains the document name.</returns>
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x00016787 File Offset: 0x00014987
		public string DocumentName
		{
			get
			{
				if (!this.m_decoded && base.RawData != null)
				{
					this.Decode();
				}
				return this.m_documentName;
			}
		}

		/// <summary>Copies information from an <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object.</summary>
		/// <param name="asnEncodedData">The <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object from which to copy information.</param>
		// Token: 0x0600045D RID: 1117 RVA: 0x000167A5 File Offset: 0x000149A5
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			base.CopyFrom(asnEncodedData);
			this.m_decoded = false;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x000167B5 File Offset: 0x000149B5
		private void Decode()
		{
			this.m_documentName = PkcsUtils.DecodeOctetString(base.RawData);
			this.m_decoded = true;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x000167CF File Offset: 0x000149CF
		private static byte[] Encode(string documentName)
		{
			if (string.IsNullOrEmpty(documentName))
			{
				throw new ArgumentNullException("documentName");
			}
			return PkcsUtils.EncodeOctetString(documentName);
		}

		// Token: 0x040004BF RID: 1215
		private string m_documentName;

		// Token: 0x040004C0 RID: 1216
		private bool m_decoded;
	}
}
