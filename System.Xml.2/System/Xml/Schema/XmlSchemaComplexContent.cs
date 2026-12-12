using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="complexContent" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class represents the complex content model for complex types. It contains extensions or restrictions on a complex type that has either only elements or mixed content.</summary>
	// Token: 0x02000278 RID: 632
	public class XmlSchemaComplexContent : XmlSchemaContentModel
	{
		/// <summary>Gets or sets information that determines if the type has a mixed content model.</summary>
		/// <returns>If this property is <see langword="true" />, character data is allowed to appear between the child elements of the complex type (mixed content model). The default is <see langword="false" />.Optional.</returns>
		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x060025FE RID: 9726 RVA: 0x000CD9AB File Offset: 0x000CBBAB
		// (set) Token: 0x060025FF RID: 9727 RVA: 0x000CD9B3 File Offset: 0x000CBBB3
		[XmlAttribute("mixed")]
		public bool IsMixed
		{
			get
			{
				return this.isMixed;
			}
			set
			{
				this.isMixed = value;
				this.hasMixedAttribute = true;
			}
		}

		/// <summary>Gets or sets the content.</summary>
		/// <returns>One of either the <see cref="T:System.Xml.Schema.XmlSchemaComplexContentRestriction" /> or <see cref="T:System.Xml.Schema.XmlSchemaComplexContentExtension" /> classes.</returns>
		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06002600 RID: 9728 RVA: 0x000CD9C3 File Offset: 0x000CBBC3
		// (set) Token: 0x06002601 RID: 9729 RVA: 0x000CD9CB File Offset: 0x000CBBCB
		[XmlElement("restriction", typeof(XmlSchemaComplexContentRestriction))]
		[XmlElement("extension", typeof(XmlSchemaComplexContentExtension))]
		public override XmlSchemaContent Content
		{
			get
			{
				return this.content;
			}
			set
			{
				this.content = value;
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06002602 RID: 9730 RVA: 0x000CD9D4 File Offset: 0x000CBBD4
		[XmlIgnore]
		internal bool HasMixedAttribute
		{
			get
			{
				return this.hasMixedAttribute;
			}
		}

		// Token: 0x04001095 RID: 4245
		private XmlSchemaContent content;

		// Token: 0x04001096 RID: 4246
		private bool isMixed;

		// Token: 0x04001097 RID: 4247
		private bool hasMixedAttribute;
	}
}
