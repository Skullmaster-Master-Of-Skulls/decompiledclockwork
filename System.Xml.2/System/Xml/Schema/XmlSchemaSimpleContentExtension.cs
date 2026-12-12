using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="extension" /> element for simple content from XML Schema as specified by the World Wide Web Consortium (W3C). This class can be used to derive simple types by extension. Such derivations are used to extend the simple type content of the element by adding attributes.</summary>
	// Token: 0x020002AC RID: 684
	public class XmlSchemaSimpleContentExtension : XmlSchemaContent
	{
		/// <summary>Gets or sets the name of a built-in data type or simple type from which this type is extended.</summary>
		/// <returns>The base type name.</returns>
		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x060027CD RID: 10189 RVA: 0x000D1DDA File Offset: 0x000CFFDA
		// (set) Token: 0x060027CE RID: 10190 RVA: 0x000D1DE2 File Offset: 0x000CFFE2
		[XmlAttribute("base")]
		public XmlQualifiedName BaseTypeName
		{
			get
			{
				return this.baseTypeName;
			}
			set
			{
				this.baseTypeName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Xml.Schema.XmlSchemaAttribute" /> and <see cref="T:System.Xml.Schema.XmlSchemaAttributeGroupRef" />.</summary>
		/// <returns>The collection of attributes for the <see langword="simpleType" /> element.</returns>
		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x060027CF RID: 10191 RVA: 0x000D1DFB File Offset: 0x000CFFFB
		[XmlElement("attribute", typeof(XmlSchemaAttribute))]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
		public XmlSchemaObjectCollection Attributes
		{
			get
			{
				return this.attributes;
			}
		}

		/// <summary>Gets or sets the <see langword="XmlSchemaAnyAttribute" /> to be used for the attribute value.</summary>
		/// <returns>The <see langword="XmlSchemaAnyAttribute" />.Optional.</returns>
		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x060027D0 RID: 10192 RVA: 0x000D1E03 File Offset: 0x000D0003
		// (set) Token: 0x060027D1 RID: 10193 RVA: 0x000D1E0B File Offset: 0x000D000B
		[XmlElement("anyAttribute")]
		public XmlSchemaAnyAttribute AnyAttribute
		{
			get
			{
				return this.anyAttribute;
			}
			set
			{
				this.anyAttribute = value;
			}
		}

		// Token: 0x060027D2 RID: 10194 RVA: 0x000D1E14 File Offset: 0x000D0014
		internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
			this.attributes = newAttributes;
		}

		// Token: 0x04001147 RID: 4423
		private XmlSchemaObjectCollection attributes = new XmlSchemaObjectCollection();

		// Token: 0x04001148 RID: 4424
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x04001149 RID: 4425
		private XmlQualifiedName baseTypeName = XmlQualifiedName.Empty;
	}
}
