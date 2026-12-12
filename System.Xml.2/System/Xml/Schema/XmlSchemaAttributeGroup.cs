using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="attributeGroup" /> element from the XML Schema as specified by the World Wide Web Consortium (W3C). AttributesGroups provides a mechanism to group a set of attribute declarations so that they can be incorporated as a group into complex type definitions.</summary>
	// Token: 0x02000272 RID: 626
	public class XmlSchemaAttributeGroup : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the attribute group.</summary>
		/// <returns>The name of the attribute group.</returns>
		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x060025B7 RID: 9655 RVA: 0x000CD1CE File Offset: 0x000CB3CE
		// (set) Token: 0x060025B8 RID: 9656 RVA: 0x000CD1D6 File Offset: 0x000CB3D6
		[XmlAttribute("name")]
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		/// <summary>Gets the collection of attributes for the attribute group. Contains <see langword="XmlSchemaAttribute" /> and <see langword="XmlSchemaAttributeGroupRef" /> elements.</summary>
		/// <returns>The collection of attributes for the attribute group.</returns>
		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x060025B9 RID: 9657 RVA: 0x000CD1DF File Offset: 0x000CB3DF
		[XmlElement("attribute", typeof(XmlSchemaAttribute))]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
		public XmlSchemaObjectCollection Attributes
		{
			get
			{
				return this.attributes;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaAnyAttribute" /> component of the attribute group.</summary>
		/// <returns>The World Wide Web Consortium (W3C) <see langword="anyAttribute" /> element.</returns>
		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x060025BA RID: 9658 RVA: 0x000CD1E7 File Offset: 0x000CB3E7
		// (set) Token: 0x060025BB RID: 9659 RVA: 0x000CD1EF File Offset: 0x000CB3EF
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

		/// <summary>Gets the qualified name of the attribute group.</summary>
		/// <returns>The qualified name of the attribute group.</returns>
		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x060025BC RID: 9660 RVA: 0x000CD1F8 File Offset: 0x000CB3F8
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			get
			{
				return this.qname;
			}
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x060025BD RID: 9661 RVA: 0x000CD200 File Offset: 0x000CB400
		[XmlIgnore]
		internal XmlSchemaObjectTable AttributeUses
		{
			get
			{
				if (this.attributeUses == null)
				{
					this.attributeUses = new XmlSchemaObjectTable();
				}
				return this.attributeUses;
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x060025BE RID: 9662 RVA: 0x000CD21B File Offset: 0x000CB41B
		// (set) Token: 0x060025BF RID: 9663 RVA: 0x000CD223 File Offset: 0x000CB423
		[XmlIgnore]
		internal XmlSchemaAnyAttribute AttributeWildcard
		{
			get
			{
				return this.attributeWildcard;
			}
			set
			{
				this.attributeWildcard = value;
			}
		}

		/// <summary>Gets the redefined attribute group property from the XML Schema.</summary>
		/// <returns>The redefined attribute group property.</returns>
		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x060025C0 RID: 9664 RVA: 0x000CD22C File Offset: 0x000CB42C
		[XmlIgnore]
		public XmlSchemaAttributeGroup RedefinedAttributeGroup
		{
			get
			{
				return this.redefined;
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x060025C1 RID: 9665 RVA: 0x000CD234 File Offset: 0x000CB434
		// (set) Token: 0x060025C2 RID: 9666 RVA: 0x000CD23C File Offset: 0x000CB43C
		[XmlIgnore]
		internal XmlSchemaAttributeGroup Redefined
		{
			get
			{
				return this.redefined;
			}
			set
			{
				this.redefined = value;
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x060025C3 RID: 9667 RVA: 0x000CD245 File Offset: 0x000CB445
		// (set) Token: 0x060025C4 RID: 9668 RVA: 0x000CD24D File Offset: 0x000CB44D
		[XmlIgnore]
		internal int SelfReferenceCount
		{
			get
			{
				return this.selfReferenceCount;
			}
			set
			{
				this.selfReferenceCount = value;
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x060025C5 RID: 9669 RVA: 0x000CD256 File Offset: 0x000CB456
		// (set) Token: 0x060025C6 RID: 9670 RVA: 0x000CD25E File Offset: 0x000CB45E
		[XmlIgnore]
		internal override string NameAttribute
		{
			get
			{
				return this.Name;
			}
			set
			{
				this.Name = value;
			}
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x000CD267 File Offset: 0x000CB467
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this.qname = value;
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x000CD270 File Offset: 0x000CB470
		internal override XmlSchemaObject Clone()
		{
			XmlSchemaAttributeGroup xmlSchemaAttributeGroup = (XmlSchemaAttributeGroup)base.MemberwiseClone();
			if (XmlSchemaComplexType.HasAttributeQNameRef(this.attributes))
			{
				xmlSchemaAttributeGroup.attributes = XmlSchemaComplexType.CloneAttributes(this.attributes);
				xmlSchemaAttributeGroup.attributeUses = null;
			}
			return xmlSchemaAttributeGroup;
		}

		// Token: 0x0400107F RID: 4223
		private string name;

		// Token: 0x04001080 RID: 4224
		private XmlSchemaObjectCollection attributes = new XmlSchemaObjectCollection();

		// Token: 0x04001081 RID: 4225
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x04001082 RID: 4226
		private XmlQualifiedName qname = XmlQualifiedName.Empty;

		// Token: 0x04001083 RID: 4227
		private XmlSchemaAttributeGroup redefined;

		// Token: 0x04001084 RID: 4228
		private XmlSchemaObjectTable attributeUses;

		// Token: 0x04001085 RID: 4229
		private XmlSchemaAnyAttribute attributeWildcard;

		// Token: 0x04001086 RID: 4230
		private int selfReferenceCount;
	}
}
