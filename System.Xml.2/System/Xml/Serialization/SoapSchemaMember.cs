using System;

namespace System.Xml.Serialization
{
	/// <summary>Represents certain attributes of a XSD &lt;<see langword="part" />&gt; element in a WSDL document for generating classes from the document. </summary>
	// Token: 0x02000179 RID: 377
	public class SoapSchemaMember
	{
		/// <summary>Gets or sets a value that corresponds to the type attribute of the WSDL part element.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlQualifiedName" /> that corresponds to the XML type.</returns>
		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06001917 RID: 6423 RVA: 0x00070571 File Offset: 0x0006E771
		// (set) Token: 0x06001918 RID: 6424 RVA: 0x00070579 File Offset: 0x0006E779
		public XmlQualifiedName MemberType
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		/// <summary>Gets or sets a value that corresponds to the name attribute of the WSDL part element. </summary>
		/// <returns>The element name.</returns>
		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06001919 RID: 6425 RVA: 0x00070582 File Offset: 0x0006E782
		// (set) Token: 0x0600191A RID: 6426 RVA: 0x00070598 File Offset: 0x0006E798
		public string MemberName
		{
			get
			{
				if (this.memberName != null)
				{
					return this.memberName;
				}
				return string.Empty;
			}
			set
			{
				this.memberName = value;
			}
		}

		// Token: 0x04000B60 RID: 2912
		private string memberName;

		// Token: 0x04000B61 RID: 2913
		private XmlQualifiedName type = XmlQualifiedName.Empty;
	}
}
