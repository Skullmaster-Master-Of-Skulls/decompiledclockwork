using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="attribute" /> element from the XML Schema as specified by the World Wide Web Consortium (W3C). Attributes provide additional information for other document elements. The attribute tag is nested between the tags of a document's element for the schema. The XML document displays attributes as named items in the opening tag of an element.</summary>
	// Token: 0x02000271 RID: 625
	public class XmlSchemaAttribute : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the default value for the attribute.</summary>
		/// <returns>The default value for the attribute. The default is a null reference.Optional.</returns>
		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06002599 RID: 9625 RVA: 0x000CCFD5 File Offset: 0x000CB1D5
		// (set) Token: 0x0600259A RID: 9626 RVA: 0x000CCFDD File Offset: 0x000CB1DD
		[XmlAttribute("default")]
		[DefaultValue(null)]
		public string DefaultValue
		{
			get
			{
				return this.defaultValue;
			}
			set
			{
				this.defaultValue = value;
			}
		}

		/// <summary>Gets or sets the fixed value for the attribute.</summary>
		/// <returns>The fixed value for the attribute. The default is null.Optional.</returns>
		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x0600259B RID: 9627 RVA: 0x000CCFE6 File Offset: 0x000CB1E6
		// (set) Token: 0x0600259C RID: 9628 RVA: 0x000CCFEE File Offset: 0x000CB1EE
		[XmlAttribute("fixed")]
		[DefaultValue(null)]
		public string FixedValue
		{
			get
			{
				return this.fixedValue;
			}
			set
			{
				this.fixedValue = value;
			}
		}

		/// <summary>Gets or sets the form for the attribute.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaForm" /> values. The default is the value of the <see cref="P:System.Xml.Schema.XmlSchema.AttributeFormDefault" /> of the schema element containing the attribute.Optional.</returns>
		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x0600259D RID: 9629 RVA: 0x000CCFF7 File Offset: 0x000CB1F7
		// (set) Token: 0x0600259E RID: 9630 RVA: 0x000CCFFF File Offset: 0x000CB1FF
		[XmlAttribute("form")]
		[DefaultValue(XmlSchemaForm.None)]
		public XmlSchemaForm Form
		{
			get
			{
				return this.form;
			}
			set
			{
				this.form = value;
			}
		}

		/// <summary>Gets or sets the name of the attribute.</summary>
		/// <returns>The name of the attribute.</returns>
		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x0600259F RID: 9631 RVA: 0x000CD008 File Offset: 0x000CB208
		// (set) Token: 0x060025A0 RID: 9632 RVA: 0x000CD010 File Offset: 0x000CB210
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

		/// <summary>Gets or sets the name of an attribute declared in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The name of the attribute declared.</returns>
		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060025A1 RID: 9633 RVA: 0x000CD019 File Offset: 0x000CB219
		// (set) Token: 0x060025A2 RID: 9634 RVA: 0x000CD021 File Offset: 0x000CB221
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

		/// <summary>Gets or sets the name of the simple type defined in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The name of the simple type.</returns>
		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x060025A3 RID: 9635 RVA: 0x000CD03A File Offset: 0x000CB23A
		// (set) Token: 0x060025A4 RID: 9636 RVA: 0x000CD042 File Offset: 0x000CB242
		[XmlAttribute("type")]
		public XmlQualifiedName SchemaTypeName
		{
			get
			{
				return this.typeName;
			}
			set
			{
				this.typeName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		/// <summary>Gets or sets the attribute type to a simple type.</summary>
		/// <returns>The simple type defined in this schema.</returns>
		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x060025A5 RID: 9637 RVA: 0x000CD05B File Offset: 0x000CB25B
		// (set) Token: 0x060025A6 RID: 9638 RVA: 0x000CD063 File Offset: 0x000CB263
		[XmlElement("simpleType")]
		public XmlSchemaSimpleType SchemaType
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

		/// <summary>Gets or sets information about how the attribute is used.</summary>
		/// <returns>One of the following values: None, Prohibited, Optional, or Required. The default is Optional.Optional.</returns>
		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x060025A7 RID: 9639 RVA: 0x000CD06C File Offset: 0x000CB26C
		// (set) Token: 0x060025A8 RID: 9640 RVA: 0x000CD074 File Offset: 0x000CB274
		[XmlAttribute("use")]
		[DefaultValue(XmlSchemaUse.None)]
		public XmlSchemaUse Use
		{
			get
			{
				return this.use;
			}
			set
			{
				this.use = value;
			}
		}

		/// <summary>Gets the qualified name for the attribute.</summary>
		/// <returns>The post-compilation value of the <see langword="QualifiedName" /> property.</returns>
		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x060025A9 RID: 9641 RVA: 0x000CD07D File Offset: 0x000CB27D
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			get
			{
				return this.qualifiedName;
			}
		}

		/// <summary>Gets the common language runtime (CLR) object based on the <see cref="P:System.Xml.Schema.XmlSchemaAttribute.SchemaType" /> or <see cref="P:System.Xml.Schema.XmlSchemaAttribute.SchemaTypeName" /> of the attribute that holds the post-compilation value of the <see langword="AttributeType" /> property.</summary>
		/// <returns>The common runtime library (CLR) object that holds the post-compilation value of the <see langword="AttributeType" /> property.</returns>
		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x060025AA RID: 9642 RVA: 0x000CD085 File Offset: 0x000CB285
		[XmlIgnore]
		[Obsolete("This property has been deprecated. Please use AttributeSchemaType property that returns a strongly typed attribute type. http://go.microsoft.com/fwlink/?linkid=14202")]
		public object AttributeType
		{
			get
			{
				if (this.attributeType == null)
				{
					return null;
				}
				if (this.attributeType.QualifiedName.Namespace == "http://www.w3.org/2001/XMLSchema")
				{
					return this.attributeType.Datatype;
				}
				return this.attributeType;
			}
		}

		/// <summary>Gets an <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> object representing the type of the attribute based on the <see cref="P:System.Xml.Schema.XmlSchemaAttribute.SchemaType" /> or <see cref="P:System.Xml.Schema.XmlSchemaAttribute.SchemaTypeName" /> of the attribute.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> object.</returns>
		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x060025AB RID: 9643 RVA: 0x000CD0BF File Offset: 0x000CB2BF
		[XmlIgnore]
		public XmlSchemaSimpleType AttributeSchemaType
		{
			get
			{
				return this.attributeType;
			}
		}

		// Token: 0x060025AC RID: 9644 RVA: 0x000CD0C8 File Offset: 0x000CB2C8
		internal XmlReader Validate(XmlReader reader, XmlResolver resolver, XmlSchemaSet schemaSet, ValidationEventHandler valEventHandler)
		{
			if (schemaSet != null)
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.ValidationType = ValidationType.Schema;
				xmlReaderSettings.Schemas = schemaSet;
				xmlReaderSettings.ValidationEventHandler += valEventHandler;
				return new XsdValidatingReader(reader, resolver, xmlReaderSettings, this);
			}
			return null;
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x060025AD RID: 9645 RVA: 0x000CD0FF File Offset: 0x000CB2FF
		[XmlIgnore]
		internal XmlSchemaDatatype Datatype
		{
			get
			{
				if (this.attributeType != null)
				{
					return this.attributeType.Datatype;
				}
				return null;
			}
		}

		// Token: 0x060025AE RID: 9646 RVA: 0x000CD116 File Offset: 0x000CB316
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this.qualifiedName = value;
		}

		// Token: 0x060025AF RID: 9647 RVA: 0x000CD11F File Offset: 0x000CB31F
		internal void SetAttributeType(XmlSchemaSimpleType value)
		{
			this.attributeType = value;
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x060025B0 RID: 9648 RVA: 0x000CD128 File Offset: 0x000CB328
		// (set) Token: 0x060025B1 RID: 9649 RVA: 0x000CD130 File Offset: 0x000CB330
		internal SchemaAttDef AttDef
		{
			get
			{
				return this.attDef;
			}
			set
			{
				this.attDef = value;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x060025B2 RID: 9650 RVA: 0x000CD139 File Offset: 0x000CB339
		internal bool HasDefault
		{
			get
			{
				return this.defaultValue != null;
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x060025B3 RID: 9651 RVA: 0x000CD144 File Offset: 0x000CB344
		// (set) Token: 0x060025B4 RID: 9652 RVA: 0x000CD14C File Offset: 0x000CB34C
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

		// Token: 0x060025B5 RID: 9653 RVA: 0x000CD158 File Offset: 0x000CB358
		internal override XmlSchemaObject Clone()
		{
			XmlSchemaAttribute xmlSchemaAttribute = (XmlSchemaAttribute)base.MemberwiseClone();
			xmlSchemaAttribute.refName = this.refName.Clone();
			xmlSchemaAttribute.typeName = this.typeName.Clone();
			xmlSchemaAttribute.qualifiedName = this.qualifiedName.Clone();
			return xmlSchemaAttribute;
		}

		// Token: 0x04001074 RID: 4212
		private string defaultValue;

		// Token: 0x04001075 RID: 4213
		private string fixedValue;

		// Token: 0x04001076 RID: 4214
		private string name;

		// Token: 0x04001077 RID: 4215
		private XmlSchemaForm form;

		// Token: 0x04001078 RID: 4216
		private XmlSchemaUse use;

		// Token: 0x04001079 RID: 4217
		private XmlQualifiedName refName = XmlQualifiedName.Empty;

		// Token: 0x0400107A RID: 4218
		private XmlQualifiedName typeName = XmlQualifiedName.Empty;

		// Token: 0x0400107B RID: 4219
		private XmlQualifiedName qualifiedName = XmlQualifiedName.Empty;

		// Token: 0x0400107C RID: 4220
		private XmlSchemaSimpleType type;

		// Token: 0x0400107D RID: 4221
		private XmlSchemaSimpleType attributeType;

		// Token: 0x0400107E RID: 4222
		private SchemaAttDef attDef;
	}
}
