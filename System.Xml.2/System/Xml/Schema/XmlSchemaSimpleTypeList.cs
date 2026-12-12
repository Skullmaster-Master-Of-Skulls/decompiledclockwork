using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="list" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class can be used to define a <see langword="simpleType" /> element as a list of values of a specified data type.</summary>
	// Token: 0x020002B0 RID: 688
	public class XmlSchemaSimpleTypeList : XmlSchemaSimpleTypeContent
	{
		/// <summary>Gets or sets the name of a built-in data type or <see langword="simpleType" /> element defined in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The type name of the simple type list.</returns>
		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x060027E4 RID: 10212 RVA: 0x000D1F4C File Offset: 0x000D014C
		// (set) Token: 0x060027E5 RID: 10213 RVA: 0x000D1F54 File Offset: 0x000D0154
		[XmlAttribute("itemType")]
		public XmlQualifiedName ItemTypeName
		{
			get
			{
				return this.itemTypeName;
			}
			set
			{
				this.itemTypeName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		/// <summary>Gets or sets the <see langword="simpleType" /> element that is derived from the type specified by the base value.</summary>
		/// <returns>The item type for the simple type element.</returns>
		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x060027E6 RID: 10214 RVA: 0x000D1F6D File Offset: 0x000D016D
		// (set) Token: 0x060027E7 RID: 10215 RVA: 0x000D1F75 File Offset: 0x000D0175
		[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
		public XmlSchemaSimpleType ItemType
		{
			get
			{
				return this.itemType;
			}
			set
			{
				this.itemType = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> representing the type of the <see langword="simpleType" /> element based on the <see cref="P:System.Xml.Schema.XmlSchemaSimpleTypeList.ItemType" /> and <see cref="P:System.Xml.Schema.XmlSchemaSimpleTypeList.ItemTypeName" /> values of the simple type.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> representing the type of the <see langword="simpleType" /> element.</returns>
		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x060027E8 RID: 10216 RVA: 0x000D1F7E File Offset: 0x000D017E
		// (set) Token: 0x060027E9 RID: 10217 RVA: 0x000D1F86 File Offset: 0x000D0186
		[XmlIgnore]
		public XmlSchemaSimpleType BaseItemType
		{
			get
			{
				return this.baseItemType;
			}
			set
			{
				this.baseItemType = value;
			}
		}

		// Token: 0x060027EA RID: 10218 RVA: 0x000D1F90 File Offset: 0x000D0190
		internal override XmlSchemaObject Clone()
		{
			XmlSchemaSimpleTypeList xmlSchemaSimpleTypeList = (XmlSchemaSimpleTypeList)base.MemberwiseClone();
			xmlSchemaSimpleTypeList.ItemTypeName = this.itemTypeName.Clone();
			return xmlSchemaSimpleTypeList;
		}

		// Token: 0x04001150 RID: 4432
		private XmlQualifiedName itemTypeName = XmlQualifiedName.Empty;

		// Token: 0x04001151 RID: 4433
		private XmlSchemaSimpleType itemType;

		// Token: 0x04001152 RID: 4434
		private XmlSchemaSimpleType baseItemType;
	}
}
