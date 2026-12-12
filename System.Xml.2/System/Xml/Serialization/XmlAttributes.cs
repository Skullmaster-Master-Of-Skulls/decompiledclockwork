using System;
using System.ComponentModel;
using System.Reflection;

namespace System.Xml.Serialization
{
	/// <summary>Represents a collection of attribute objects that control how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes and deserializes an object.</summary>
	// Token: 0x0200018D RID: 397
	[__DynamicallyInvokable]
	public class XmlAttributes
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAttributes" /> class.</summary>
		// Token: 0x060019EE RID: 6638 RVA: 0x000735DB File Offset: 0x000717DB
		[__DynamicallyInvokable]
		public XmlAttributes()
		{
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x060019EF RID: 6639 RVA: 0x00073604 File Offset: 0x00071804
		internal XmlAttributeFlags XmlFlags
		{
			get
			{
				XmlAttributeFlags xmlAttributeFlags = (XmlAttributeFlags)0;
				if (this.xmlElements.Count > 0)
				{
					xmlAttributeFlags |= XmlAttributeFlags.Elements;
				}
				if (this.xmlArrayItems.Count > 0)
				{
					xmlAttributeFlags |= XmlAttributeFlags.ArrayItems;
				}
				if (this.xmlAnyElements.Count > 0)
				{
					xmlAttributeFlags |= XmlAttributeFlags.AnyElements;
				}
				if (this.xmlArray != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.Array;
				}
				if (this.xmlAttribute != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.Attribute;
				}
				if (this.xmlText != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.Text;
				}
				if (this.xmlEnum != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.Enum;
				}
				if (this.xmlRoot != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.Root;
				}
				if (this.xmlType != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.Type;
				}
				if (this.xmlAnyAttribute != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.AnyAttribute;
				}
				if (this.xmlChoiceIdentifier != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.ChoiceIdentifier;
				}
				if (this.xmlns)
				{
					xmlAttributeFlags |= XmlAttributeFlags.XmlnsDeclarations;
				}
				return xmlAttributeFlags;
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x060019F0 RID: 6640 RVA: 0x000736D0 File Offset: 0x000718D0
		private static Type IgnoreAttribute
		{
			get
			{
				if (XmlAttributes.ignoreAttributeType == null)
				{
					XmlAttributes.ignoreAttributeType = typeof(object).Assembly.GetType("System.XmlIgnoreMemberAttribute");
					if (XmlAttributes.ignoreAttributeType == null)
					{
						XmlAttributes.ignoreAttributeType = typeof(XmlIgnoreAttribute);
					}
				}
				return XmlAttributes.ignoreAttributeType;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAttributes" /> class and customizes how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes and deserializes an object. </summary>
		/// <param name="provider">A class that can provide alternative implementations of attributes that control XML serialization.</param>
		// Token: 0x060019F1 RID: 6641 RVA: 0x00073734 File Offset: 0x00071934
		public XmlAttributes(ICustomAttributeProvider provider)
		{
			object[] customAttributes = provider.GetCustomAttributes(false);
			XmlAnyElementAttribute xmlAnyElementAttribute = null;
			for (int i = 0; i < customAttributes.Length; i++)
			{
				if (customAttributes[i] is XmlIgnoreAttribute || customAttributes[i] is ObsoleteAttribute || customAttributes[i].GetType() == XmlAttributes.IgnoreAttribute)
				{
					this.xmlIgnore = true;
					break;
				}
				if (customAttributes[i] is XmlElementAttribute)
				{
					this.xmlElements.Add((XmlElementAttribute)customAttributes[i]);
				}
				else if (customAttributes[i] is XmlArrayItemAttribute)
				{
					this.xmlArrayItems.Add((XmlArrayItemAttribute)customAttributes[i]);
				}
				else if (customAttributes[i] is XmlAnyElementAttribute)
				{
					XmlAnyElementAttribute xmlAnyElementAttribute2 = (XmlAnyElementAttribute)customAttributes[i];
					if ((xmlAnyElementAttribute2.Name == null || xmlAnyElementAttribute2.Name.Length == 0) && xmlAnyElementAttribute2.NamespaceSpecified && xmlAnyElementAttribute2.Namespace == null)
					{
						xmlAnyElementAttribute = xmlAnyElementAttribute2;
					}
					else
					{
						this.xmlAnyElements.Add((XmlAnyElementAttribute)customAttributes[i]);
					}
				}
				else if (customAttributes[i] is DefaultValueAttribute)
				{
					this.xmlDefaultValue = ((DefaultValueAttribute)customAttributes[i]).Value;
				}
				else if (customAttributes[i] is XmlAttributeAttribute)
				{
					this.xmlAttribute = (XmlAttributeAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlArrayAttribute)
				{
					this.xmlArray = (XmlArrayAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlTextAttribute)
				{
					this.xmlText = (XmlTextAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlEnumAttribute)
				{
					this.xmlEnum = (XmlEnumAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlRootAttribute)
				{
					this.xmlRoot = (XmlRootAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlTypeAttribute)
				{
					this.xmlType = (XmlTypeAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlAnyAttributeAttribute)
				{
					this.xmlAnyAttribute = (XmlAnyAttributeAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlChoiceIdentifierAttribute)
				{
					this.xmlChoiceIdentifier = (XmlChoiceIdentifierAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlNamespaceDeclarationsAttribute)
				{
					this.xmlns = true;
				}
			}
			if (this.xmlIgnore)
			{
				this.xmlElements.Clear();
				this.xmlArrayItems.Clear();
				this.xmlAnyElements.Clear();
				this.xmlDefaultValue = null;
				this.xmlAttribute = null;
				this.xmlArray = null;
				this.xmlText = null;
				this.xmlEnum = null;
				this.xmlType = null;
				this.xmlAnyAttribute = null;
				this.xmlChoiceIdentifier = null;
				this.xmlns = false;
				return;
			}
			if (xmlAnyElementAttribute != null)
			{
				this.xmlAnyElements.Add(xmlAnyElementAttribute);
			}
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x000739E0 File Offset: 0x00071BE0
		internal static object GetAttr(ICustomAttributeProvider provider, Type attrType)
		{
			object[] customAttributes = provider.GetCustomAttributes(attrType, false);
			if (customAttributes.Length == 0)
			{
				return null;
			}
			return customAttributes[0];
		}

		/// <summary>Gets a collection of objects that specify how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a public field or read/write property as an XML element.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlElementAttributes" /> that contains a collection of <see cref="T:System.Xml.Serialization.XmlElementAttribute" /> objects.</returns>
		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x060019F3 RID: 6643 RVA: 0x000739FF File Offset: 0x00071BFF
		[__DynamicallyInvokable]
		public XmlElementAttributes XmlElements
		{
			[__DynamicallyInvokable]
			get
			{
				return this.xmlElements;
			}
		}

		/// <summary>Gets or sets an object that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a public field or public read/write property as an XML attribute.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlAttributeAttribute" /> that controls the serialization of a public field or read/write property as an XML attribute.</returns>
		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x060019F4 RID: 6644 RVA: 0x00073A07 File Offset: 0x00071C07
		// (set) Token: 0x060019F5 RID: 6645 RVA: 0x00073A0F File Offset: 0x00071C0F
		[__DynamicallyInvokable]
		public XmlAttributeAttribute XmlAttribute
		{
			[__DynamicallyInvokable]
			get
			{
				return this.xmlAttribute;
			}
			[__DynamicallyInvokable]
			set
			{
				this.xmlAttribute = value;
			}
		}

		/// <summary>Gets or sets an object that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes an enumeration member.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlEnumAttribute" /> that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes an enumeration member.</returns>
		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x060019F6 RID: 6646 RVA: 0x00073A18 File Offset: 0x00071C18
		// (set) Token: 0x060019F7 RID: 6647 RVA: 0x00073A20 File Offset: 0x00071C20
		[__DynamicallyInvokable]
		public XmlEnumAttribute XmlEnum
		{
			[__DynamicallyInvokable]
			get
			{
				return this.xmlEnum;
			}
			[__DynamicallyInvokable]
			set
			{
				this.xmlEnum = value;
			}
		}

		/// <summary>Gets or sets an object that instructs the <see cref="T:System.Xml.Serialization.XmlSerializer" /> to serialize a public field or public read/write property as XML text.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlTextAttribute" /> that overrides the default serialization of a public property or field.</returns>
		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x060019F8 RID: 6648 RVA: 0x00073A29 File Offset: 0x00071C29
		// (set) Token: 0x060019F9 RID: 6649 RVA: 0x00073A31 File Offset: 0x00071C31
		[__DynamicallyInvokable]
		public XmlTextAttribute XmlText
		{
			[__DynamicallyInvokable]
			get
			{
				return this.xmlText;
			}
			[__DynamicallyInvokable]
			set
			{
				this.xmlText = value;
			}
		}

		/// <summary>Gets or sets an object that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a public field or read/write property that returns an array.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlArrayAttribute" /> that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a public field or read/write property that returns an array.</returns>
		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x060019FA RID: 6650 RVA: 0x00073A3A File Offset: 0x00071C3A
		// (set) Token: 0x060019FB RID: 6651 RVA: 0x00073A42 File Offset: 0x00071C42
		[__DynamicallyInvokable]
		public XmlArrayAttribute XmlArray
		{
			[__DynamicallyInvokable]
			get
			{
				return this.xmlArray;
			}
			[__DynamicallyInvokable]
			set
			{
				this.xmlArray = value;
			}
		}

		/// <summary>Gets or sets a collection of objects that specify how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes items inserted into an array returned by a public field or read/write property.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlArrayItemAttributes" /> object that contains a collection of <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> objects.</returns>
		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x060019FC RID: 6652 RVA: 0x00073A4B File Offset: 0x00071C4B
		[__DynamicallyInvokable]
		public XmlArrayItemAttributes XmlArrayItems
		{
			[__DynamicallyInvokable]
			get
			{
				return this.xmlArrayItems;
			}
		}

		/// <summary>Gets or sets the default value of an XML element or attribute.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the default value of an XML element or attribute.</returns>
		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x060019FD RID: 6653 RVA: 0x00073A53 File Offset: 0x00071C53
		// (set) Token: 0x060019FE RID: 6654 RVA: 0x00073A5B File Offset: 0x00071C5B
		[__DynamicallyInvokable]
		public object XmlDefaultValue
		{
			[__DynamicallyInvokable]
			get
			{
				return this.xmlDefaultValue;
			}
			[__DynamicallyInvokable]
			set
			{
				this.xmlDefaultValue = value;
			}
		}

		/// <summary>Gets or sets a value that specifies whether or not the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a public field or public read/write property.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Xml.Serialization.XmlSerializer" /> must not serialize the field or property; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060019FF RID: 6655 RVA: 0x00073A64 File Offset: 0x00071C64
		// (set) Token: 0x06001A00 RID: 6656 RVA: 0x00073A6C File Offset: 0x00071C6C
		[__DynamicallyInvokable]
		public bool XmlIgnore
		{
			[__DynamicallyInvokable]
			get
			{
				return this.xmlIgnore;
			}
			[__DynamicallyInvokable]
			set
			{
				this.xmlIgnore = value;
			}
		}

		/// <summary>Gets or sets an object that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a class to which the <see cref="T:System.Xml.Serialization.XmlTypeAttribute" /> has been applied.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlTypeAttribute" /> that overrides an <see cref="T:System.Xml.Serialization.XmlTypeAttribute" /> applied to a class declaration.</returns>
		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06001A01 RID: 6657 RVA: 0x00073A75 File Offset: 0x00071C75
		// (set) Token: 0x06001A02 RID: 6658 RVA: 0x00073A7D File Offset: 0x00071C7D
		[__DynamicallyInvokable]
		public XmlTypeAttribute XmlType
		{
			[__DynamicallyInvokable]
			get
			{
				return this.xmlType;
			}
			[__DynamicallyInvokable]
			set
			{
				this.xmlType = value;
			}
		}

		/// <summary>Gets or sets an object that specifies how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes a class as an XML root element.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> that overrides a class attributed as an XML root element.</returns>
		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06001A03 RID: 6659 RVA: 0x00073A86 File Offset: 0x00071C86
		// (set) Token: 0x06001A04 RID: 6660 RVA: 0x00073A8E File Offset: 0x00071C8E
		[__DynamicallyInvokable]
		public XmlRootAttribute XmlRoot
		{
			[__DynamicallyInvokable]
			get
			{
				return this.xmlRoot;
			}
			[__DynamicallyInvokable]
			set
			{
				this.xmlRoot = value;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> objects to override.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlAnyElementAttributes" /> object that represents the collection of <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> objects.</returns>
		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06001A05 RID: 6661 RVA: 0x00073A97 File Offset: 0x00071C97
		[__DynamicallyInvokable]
		public XmlAnyElementAttributes XmlAnyElements
		{
			[__DynamicallyInvokable]
			get
			{
				return this.xmlAnyElements;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Serialization.XmlAnyAttributeAttribute" /> to override.</summary>
		/// <returns>The <see cref="T:System.Xml.Serialization.XmlAnyAttributeAttribute" /> to override.</returns>
		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06001A06 RID: 6662 RVA: 0x00073A9F File Offset: 0x00071C9F
		// (set) Token: 0x06001A07 RID: 6663 RVA: 0x00073AA7 File Offset: 0x00071CA7
		[__DynamicallyInvokable]
		public XmlAnyAttributeAttribute XmlAnyAttribute
		{
			[__DynamicallyInvokable]
			get
			{
				return this.xmlAnyAttribute;
			}
			[__DynamicallyInvokable]
			set
			{
				this.xmlAnyAttribute = value;
			}
		}

		/// <summary>Gets or sets an object that allows you to distinguish between a set of choices.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlChoiceIdentifierAttribute" /> that can be applied to a class member that is serialized as an <see langword="xsi:choice" /> element.</returns>
		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06001A08 RID: 6664 RVA: 0x00073AB0 File Offset: 0x00071CB0
		[__DynamicallyInvokable]
		public XmlChoiceIdentifierAttribute XmlChoiceIdentifier
		{
			[__DynamicallyInvokable]
			get
			{
				return this.xmlChoiceIdentifier;
			}
		}

		/// <summary>Gets or sets a value that specifies whether to keep all namespace declarations when an object containing a member that returns an <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> object is overridden.</summary>
		/// <returns>
		///     <see langword="true" /> if the namespace declarations should be kept; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06001A09 RID: 6665 RVA: 0x00073AB8 File Offset: 0x00071CB8
		// (set) Token: 0x06001A0A RID: 6666 RVA: 0x00073AC0 File Offset: 0x00071CC0
		[__DynamicallyInvokable]
		public bool Xmlns
		{
			[__DynamicallyInvokable]
			get
			{
				return this.xmlns;
			}
			[__DynamicallyInvokable]
			set
			{
				this.xmlns = value;
			}
		}

		// Token: 0x04000BD5 RID: 3029
		private XmlElementAttributes xmlElements = new XmlElementAttributes();

		// Token: 0x04000BD6 RID: 3030
		private XmlArrayItemAttributes xmlArrayItems = new XmlArrayItemAttributes();

		// Token: 0x04000BD7 RID: 3031
		private XmlAnyElementAttributes xmlAnyElements = new XmlAnyElementAttributes();

		// Token: 0x04000BD8 RID: 3032
		private XmlArrayAttribute xmlArray;

		// Token: 0x04000BD9 RID: 3033
		private XmlAttributeAttribute xmlAttribute;

		// Token: 0x04000BDA RID: 3034
		private XmlTextAttribute xmlText;

		// Token: 0x04000BDB RID: 3035
		private XmlEnumAttribute xmlEnum;

		// Token: 0x04000BDC RID: 3036
		private bool xmlIgnore;

		// Token: 0x04000BDD RID: 3037
		private bool xmlns;

		// Token: 0x04000BDE RID: 3038
		private object xmlDefaultValue;

		// Token: 0x04000BDF RID: 3039
		private XmlRootAttribute xmlRoot;

		// Token: 0x04000BE0 RID: 3040
		private XmlTypeAttribute xmlType;

		// Token: 0x04000BE1 RID: 3041
		private XmlAnyAttributeAttribute xmlAnyAttribute;

		// Token: 0x04000BE2 RID: 3042
		private XmlChoiceIdentifierAttribute xmlChoiceIdentifier;

		// Token: 0x04000BE3 RID: 3043
		private static volatile Type ignoreAttributeType;
	}
}
