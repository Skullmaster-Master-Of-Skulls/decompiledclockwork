using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) <see langword="annotation" /> element.</summary>
	// Token: 0x0200026D RID: 621
	public class XmlSchemaAnnotation : XmlSchemaObject
	{
		/// <summary>Gets or sets the string id.</summary>
		/// <returns>The string id. The default is <see langword="String.Empty" />.Optional.</returns>
		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06002572 RID: 9586 RVA: 0x000CCC60 File Offset: 0x000CAE60
		// (set) Token: 0x06002573 RID: 9587 RVA: 0x000CCC68 File Offset: 0x000CAE68
		[XmlAttribute("id", DataType = "ID")]
		public string Id
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		/// <summary>Gets the <see langword="Items" /> collection that is used to store the <see langword="appinfo" /> and <see langword="documentation" /> child elements.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectCollection" /> of <see langword="appinfo" /> and <see langword="documentation" /> child elements.</returns>
		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06002574 RID: 9588 RVA: 0x000CCC71 File Offset: 0x000CAE71
		[XmlElement("documentation", typeof(XmlSchemaDocumentation))]
		[XmlElement("appinfo", typeof(XmlSchemaAppInfo))]
		public XmlSchemaObjectCollection Items
		{
			get
			{
				return this.items;
			}
		}

		/// <summary>Gets or sets the qualified attributes that do not belong to the schema's target namespace.</summary>
		/// <returns>An array of <see cref="T:System.Xml.XmlAttribute" /> objects that do not belong to the schema's target namespace.</returns>
		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06002575 RID: 9589 RVA: 0x000CCC79 File Offset: 0x000CAE79
		// (set) Token: 0x06002576 RID: 9590 RVA: 0x000CCC81 File Offset: 0x000CAE81
		[XmlAnyAttribute]
		public XmlAttribute[] UnhandledAttributes
		{
			get
			{
				return this.moreAttributes;
			}
			set
			{
				this.moreAttributes = value;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06002577 RID: 9591 RVA: 0x000CCC8A File Offset: 0x000CAE8A
		// (set) Token: 0x06002578 RID: 9592 RVA: 0x000CCC92 File Offset: 0x000CAE92
		[XmlIgnore]
		internal override string IdAttribute
		{
			get
			{
				return this.Id;
			}
			set
			{
				this.Id = value;
			}
		}

		// Token: 0x06002579 RID: 9593 RVA: 0x000CCC9B File Offset: 0x000CAE9B
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
			this.moreAttributes = moreAttributes;
		}

		// Token: 0x04001069 RID: 4201
		private string id;

		// Token: 0x0400106A RID: 4202
		private XmlSchemaObjectCollection items = new XmlSchemaObjectCollection();

		// Token: 0x0400106B RID: 4203
		private XmlAttribute[] moreAttributes;
	}
}
