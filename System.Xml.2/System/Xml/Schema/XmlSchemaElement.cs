using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="element" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class is the base class for all particle types and is used to describe an element in an XML document.</summary>
	// Token: 0x02000283 RID: 643
	public class XmlSchemaElement : XmlSchemaParticle
	{
		/// <summary>Gets or sets information to indicate if the element can be used in an instance document.</summary>
		/// <returns>If <see langword="true" />, the element cannot appear in the instance document. The default is <see langword="false" />.Optional.</returns>
		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x0600266F RID: 9839 RVA: 0x000CE9FC File Offset: 0x000CCBFC
		// (set) Token: 0x06002670 RID: 9840 RVA: 0x000CEA04 File Offset: 0x000CCC04
		[XmlAttribute("abstract")]
		[DefaultValue(false)]
		public bool IsAbstract
		{
			get
			{
				return this.isAbstract;
			}
			set
			{
				this.isAbstract = value;
				this.hasAbstractAttribute = true;
			}
		}

		/// <summary>Gets or sets a <see langword="Block" /> derivation.</summary>
		/// <returns>The attribute used to block a type derivation. Default value is <see langword="XmlSchemaDerivationMethod.None" />.Optional.</returns>
		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06002671 RID: 9841 RVA: 0x000CEA14 File Offset: 0x000CCC14
		// (set) Token: 0x06002672 RID: 9842 RVA: 0x000CEA1C File Offset: 0x000CCC1C
		[XmlAttribute("block")]
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		public XmlSchemaDerivationMethod Block
		{
			get
			{
				return this.block;
			}
			set
			{
				this.block = value;
			}
		}

		/// <summary>Gets or sets the default value of the element if its content is a simple type or content of the element is <see langword="textOnly" />.</summary>
		/// <returns>The default value for the element. The default is a null reference.Optional.</returns>
		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06002673 RID: 9843 RVA: 0x000CEA25 File Offset: 0x000CCC25
		// (set) Token: 0x06002674 RID: 9844 RVA: 0x000CEA2D File Offset: 0x000CCC2D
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

		/// <summary>Gets or sets the <see langword="Final" /> property to indicate that no further derivations are allowed.</summary>
		/// <returns>The <see langword="Final" /> property. The default is <see langword="XmlSchemaDerivationMethod.None" />.Optional.</returns>
		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06002675 RID: 9845 RVA: 0x000CEA36 File Offset: 0x000CCC36
		// (set) Token: 0x06002676 RID: 9846 RVA: 0x000CEA3E File Offset: 0x000CCC3E
		[XmlAttribute("final")]
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		public XmlSchemaDerivationMethod Final
		{
			get
			{
				return this.final;
			}
			set
			{
				this.final = value;
			}
		}

		/// <summary>Gets or sets the fixed value.</summary>
		/// <returns>The fixed value that is predetermined and unchangeable. The default is a null reference.Optional.</returns>
		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06002677 RID: 9847 RVA: 0x000CEA47 File Offset: 0x000CCC47
		// (set) Token: 0x06002678 RID: 9848 RVA: 0x000CEA4F File Offset: 0x000CCC4F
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

		/// <summary>Gets or sets the form for the element.</summary>
		/// <returns>The form for the element. The default is the <see cref="P:System.Xml.Schema.XmlSchema.ElementFormDefault" /> value.Optional.</returns>
		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06002679 RID: 9849 RVA: 0x000CEA58 File Offset: 0x000CCC58
		// (set) Token: 0x0600267A RID: 9850 RVA: 0x000CEA60 File Offset: 0x000CCC60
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

		/// <summary>Gets or sets the name of the element.</summary>
		/// <returns>The name of the element. The default is <see langword="String.Empty" />.</returns>
		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x0600267B RID: 9851 RVA: 0x000CEA69 File Offset: 0x000CCC69
		// (set) Token: 0x0600267C RID: 9852 RVA: 0x000CEA71 File Offset: 0x000CCC71
		[XmlAttribute("name")]
		[DefaultValue("")]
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

		/// <summary>Gets or sets information that indicates if <see langword="xsi:nil" /> can occur in the instance data. Indicates if an explicit nil value can be assigned to the element.</summary>
		/// <returns>If nillable is <see langword="true" />, this enables an instance of the element to have the <see langword="nil" /> attribute set to <see langword="true" />. The <see langword="nil" /> attribute is defined as part of the XML Schema namespace for instances. The default is <see langword="false" />.Optional.</returns>
		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x0600267D RID: 9853 RVA: 0x000CEA7A File Offset: 0x000CCC7A
		// (set) Token: 0x0600267E RID: 9854 RVA: 0x000CEA82 File Offset: 0x000CCC82
		[XmlAttribute("nillable")]
		[DefaultValue(false)]
		public bool IsNillable
		{
			get
			{
				return this.isNillable;
			}
			set
			{
				this.isNillable = value;
				this.hasNillableAttribute = true;
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x0600267F RID: 9855 RVA: 0x000CEA92 File Offset: 0x000CCC92
		[XmlIgnore]
		internal bool HasNillableAttribute
		{
			get
			{
				return this.hasNillableAttribute;
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06002680 RID: 9856 RVA: 0x000CEA9A File Offset: 0x000CCC9A
		[XmlIgnore]
		internal bool HasAbstractAttribute
		{
			get
			{
				return this.hasAbstractAttribute;
			}
		}

		/// <summary>Gets or sets the reference name of an element declared in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The reference name of the element.</returns>
		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06002681 RID: 9857 RVA: 0x000CEAA2 File Offset: 0x000CCCA2
		// (set) Token: 0x06002682 RID: 9858 RVA: 0x000CEAAA File Offset: 0x000CCCAA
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

		/// <summary>Gets or sets the name of an element that is being substituted by this element.</summary>
		/// <returns>The qualified name of an element that is being substituted by this element.Optional.</returns>
		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06002683 RID: 9859 RVA: 0x000CEAC3 File Offset: 0x000CCCC3
		// (set) Token: 0x06002684 RID: 9860 RVA: 0x000CEACB File Offset: 0x000CCCCB
		[XmlAttribute("substitutionGroup")]
		public XmlQualifiedName SubstitutionGroup
		{
			get
			{
				return this.substitutionGroup;
			}
			set
			{
				this.substitutionGroup = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		/// <summary>Gets or sets the name of a built-in data type defined in this schema or another schema indicated by the specified namespace.</summary>
		/// <returns>The name of the built-in data type.</returns>
		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06002685 RID: 9861 RVA: 0x000CEAE4 File Offset: 0x000CCCE4
		// (set) Token: 0x06002686 RID: 9862 RVA: 0x000CEAEC File Offset: 0x000CCCEC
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

		/// <summary>Gets or sets the type of the element. This can either be a complex type or a simple type.</summary>
		/// <returns>The type of the element.</returns>
		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06002687 RID: 9863 RVA: 0x000CEB05 File Offset: 0x000CCD05
		// (set) Token: 0x06002688 RID: 9864 RVA: 0x000CEB0D File Offset: 0x000CCD0D
		[XmlElement("complexType", typeof(XmlSchemaComplexType))]
		[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
		public XmlSchemaType SchemaType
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

		/// <summary>Gets the collection of constraints on the element.</summary>
		/// <returns>The collection of constraints.</returns>
		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06002689 RID: 9865 RVA: 0x000CEB16 File Offset: 0x000CCD16
		[XmlElement("key", typeof(XmlSchemaKey))]
		[XmlElement("keyref", typeof(XmlSchemaKeyref))]
		[XmlElement("unique", typeof(XmlSchemaUnique))]
		public XmlSchemaObjectCollection Constraints
		{
			get
			{
				if (this.constraints == null)
				{
					this.constraints = new XmlSchemaObjectCollection();
				}
				return this.constraints;
			}
		}

		/// <summary>Gets the actual qualified name for the given element. </summary>
		/// <returns>The qualified name of the element. The post-compilation value of the <see langword="QualifiedName" /> property.</returns>
		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x0600268A RID: 9866 RVA: 0x000CEB31 File Offset: 0x000CCD31
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			get
			{
				return this.qualifiedName;
			}
		}

		/// <summary>Gets a common language runtime (CLR) object based on the <see cref="T:System.Xml.Schema.XmlSchemaElement" /> or <see cref="T:System.Xml.Schema.XmlSchemaElement" /> of the element, which holds the post-compilation value of the <see langword="ElementType" /> property.</summary>
		/// <returns>The common language runtime object. The post-compilation value of the <see langword="ElementType" /> property.</returns>
		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x0600268B RID: 9867 RVA: 0x000CEB39 File Offset: 0x000CCD39
		[XmlIgnore]
		[Obsolete("This property has been deprecated. Please use ElementSchemaType property that returns a strongly typed element type. http://go.microsoft.com/fwlink/?linkid=14202")]
		public object ElementType
		{
			get
			{
				if (this.elementType == null)
				{
					return null;
				}
				if (this.elementType.QualifiedName.Namespace == "http://www.w3.org/2001/XMLSchema")
				{
					return this.elementType.Datatype;
				}
				return this.elementType;
			}
		}

		/// <summary>Gets an <see cref="T:System.Xml.Schema.XmlSchemaType" /> object representing the type of the element based on the <see cref="P:System.Xml.Schema.XmlSchemaElement.SchemaType" /> or <see cref="P:System.Xml.Schema.XmlSchemaElement.SchemaTypeName" /> values of the element.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaType" /> object.</returns>
		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x0600268C RID: 9868 RVA: 0x000CEB73 File Offset: 0x000CCD73
		[XmlIgnore]
		public XmlSchemaType ElementSchemaType
		{
			get
			{
				return this.elementType;
			}
		}

		/// <summary>Gets the post-compilation value of the <see langword="Block" /> property.</summary>
		/// <returns>The post-compilation value of the <see langword="Block" /> property. The default is the <see langword="BlockDefault" /> value on the <see langword="schema" /> element.</returns>
		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x0600268D RID: 9869 RVA: 0x000CEB7B File Offset: 0x000CCD7B
		[XmlIgnore]
		public XmlSchemaDerivationMethod BlockResolved
		{
			get
			{
				return this.blockResolved;
			}
		}

		/// <summary>Gets the post-compilation value of the <see langword="Final" /> property.</summary>
		/// <returns>The post-compilation value of the <see langword="Final" /> property. Default value is the <see langword="FinalDefault" /> value on the <see langword="schema" /> element.</returns>
		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x0600268E RID: 9870 RVA: 0x000CEB83 File Offset: 0x000CCD83
		[XmlIgnore]
		public XmlSchemaDerivationMethod FinalResolved
		{
			get
			{
				return this.finalResolved;
			}
		}

		// Token: 0x0600268F RID: 9871 RVA: 0x000CEB8C File Offset: 0x000CCD8C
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

		// Token: 0x06002690 RID: 9872 RVA: 0x000CEBC3 File Offset: 0x000CCDC3
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this.qualifiedName = value;
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x000CEBCC File Offset: 0x000CCDCC
		internal void SetElementType(XmlSchemaType value)
		{
			this.elementType = value;
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x000CEBD5 File Offset: 0x000CCDD5
		internal void SetBlockResolved(XmlSchemaDerivationMethod value)
		{
			this.blockResolved = value;
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x000CEBDE File Offset: 0x000CCDDE
		internal void SetFinalResolved(XmlSchemaDerivationMethod value)
		{
			this.finalResolved = value;
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06002694 RID: 9876 RVA: 0x000CEBE7 File Offset: 0x000CCDE7
		[XmlIgnore]
		internal bool HasDefault
		{
			get
			{
				return this.defaultValue != null && this.defaultValue.Length > 0;
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06002695 RID: 9877 RVA: 0x000CEC01 File Offset: 0x000CCE01
		internal bool HasConstraints
		{
			get
			{
				return this.constraints != null && this.constraints.Count > 0;
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06002696 RID: 9878 RVA: 0x000CEC1B File Offset: 0x000CCE1B
		// (set) Token: 0x06002697 RID: 9879 RVA: 0x000CEC23 File Offset: 0x000CCE23
		internal bool IsLocalTypeDerivationChecked
		{
			get
			{
				return this.isLocalTypeDerivationChecked;
			}
			set
			{
				this.isLocalTypeDerivationChecked = value;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06002698 RID: 9880 RVA: 0x000CEC2C File Offset: 0x000CCE2C
		// (set) Token: 0x06002699 RID: 9881 RVA: 0x000CEC34 File Offset: 0x000CCE34
		internal SchemaElementDecl ElementDecl
		{
			get
			{
				return this.elementDecl;
			}
			set
			{
				this.elementDecl = value;
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x0600269A RID: 9882 RVA: 0x000CEC3D File Offset: 0x000CCE3D
		// (set) Token: 0x0600269B RID: 9883 RVA: 0x000CEC45 File Offset: 0x000CCE45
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

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x0600269C RID: 9884 RVA: 0x000CEC4E File Offset: 0x000CCE4E
		[XmlIgnore]
		internal override string NameString
		{
			get
			{
				return this.qualifiedName.ToString();
			}
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x000CEC5B File Offset: 0x000CCE5B
		internal override XmlSchemaObject Clone()
		{
			return this.Clone(null);
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x000CEC64 File Offset: 0x000CCE64
		internal XmlSchemaObject Clone(XmlSchema parentSchema)
		{
			XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)base.MemberwiseClone();
			xmlSchemaElement.refName = this.refName.Clone();
			xmlSchemaElement.substitutionGroup = this.substitutionGroup.Clone();
			xmlSchemaElement.typeName = this.typeName.Clone();
			xmlSchemaElement.qualifiedName = this.qualifiedName.Clone();
			XmlSchemaComplexType xmlSchemaComplexType = this.type as XmlSchemaComplexType;
			if (xmlSchemaComplexType != null && xmlSchemaComplexType.QualifiedName.IsEmpty)
			{
				xmlSchemaElement.type = (XmlSchemaType)xmlSchemaComplexType.Clone(parentSchema);
			}
			xmlSchemaElement.constraints = null;
			return xmlSchemaElement;
		}

		// Token: 0x040010C8 RID: 4296
		private bool isAbstract;

		// Token: 0x040010C9 RID: 4297
		private bool hasAbstractAttribute;

		// Token: 0x040010CA RID: 4298
		private bool isNillable;

		// Token: 0x040010CB RID: 4299
		private bool hasNillableAttribute;

		// Token: 0x040010CC RID: 4300
		private bool isLocalTypeDerivationChecked;

		// Token: 0x040010CD RID: 4301
		private XmlSchemaDerivationMethod block = XmlSchemaDerivationMethod.None;

		// Token: 0x040010CE RID: 4302
		private XmlSchemaDerivationMethod final = XmlSchemaDerivationMethod.None;

		// Token: 0x040010CF RID: 4303
		private XmlSchemaForm form;

		// Token: 0x040010D0 RID: 4304
		private string defaultValue;

		// Token: 0x040010D1 RID: 4305
		private string fixedValue;

		// Token: 0x040010D2 RID: 4306
		private string name;

		// Token: 0x040010D3 RID: 4307
		private XmlQualifiedName refName = XmlQualifiedName.Empty;

		// Token: 0x040010D4 RID: 4308
		private XmlQualifiedName substitutionGroup = XmlQualifiedName.Empty;

		// Token: 0x040010D5 RID: 4309
		private XmlQualifiedName typeName = XmlQualifiedName.Empty;

		// Token: 0x040010D6 RID: 4310
		private XmlSchemaType type;

		// Token: 0x040010D7 RID: 4311
		private XmlQualifiedName qualifiedName = XmlQualifiedName.Empty;

		// Token: 0x040010D8 RID: 4312
		private XmlSchemaType elementType;

		// Token: 0x040010D9 RID: 4313
		private XmlSchemaDerivationMethod blockResolved;

		// Token: 0x040010DA RID: 4314
		private XmlSchemaDerivationMethod finalResolved;

		// Token: 0x040010DB RID: 4315
		private XmlSchemaObjectCollection constraints;

		// Token: 0x040010DC RID: 4316
		private SchemaElementDecl elementDecl;
	}
}
