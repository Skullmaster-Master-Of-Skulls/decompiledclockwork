using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="attributeGroup" /> element with the <see langword="ref" /> attribute from the XML Schema as specified by the World Wide Web Consortium (W3C). AttributesGroupRef is the reference for an attributeGroup, name property contains the attribute group being referenced. </summary>
	// Token: 0x02000273 RID: 627
	public class XmlSchemaAttributeGroupRef : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the referenced <see langword="attributeGroup" /> element.</summary>
		/// <returns>The name of the referenced attribute group. The value must be a QName.</returns>
		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x060025CA RID: 9674 RVA: 0x000CD2CD File Offset: 0x000CB4CD
		// (set) Token: 0x060025CB RID: 9675 RVA: 0x000CD2D5 File Offset: 0x000CB4D5
		[XmlAttribute("ref")]
		public XmlQualifiedName RefName
		{
			get
			{
				return this.refName;
			}
			set
			{
				this.refName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x04001087 RID: 4231
		private XmlQualifiedName refName = XmlQualifiedName.Empty;
	}
}
