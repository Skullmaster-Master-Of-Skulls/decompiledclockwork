using System;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	/// <summary>Represents an attribute that specifies the derived types that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> can place in a serialized array.</summary>
	// Token: 0x02000188 RID: 392
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true)]
	[__DynamicallyInvokable]
	public class XmlArrayItemAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> class.</summary>
		// Token: 0x060019BF RID: 6591 RVA: 0x00073301 File Offset: 0x00071501
		[__DynamicallyInvokable]
		public XmlArrayItemAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> class and specifies the name of the XML element generated in the XML document.</summary>
		/// <param name="elementName">The name of the XML element. </param>
		// Token: 0x060019C0 RID: 6592 RVA: 0x00073309 File Offset: 0x00071509
		[__DynamicallyInvokable]
		public XmlArrayItemAttribute(string elementName)
		{
			this.elementName = elementName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> class and specifies the <see cref="T:System.Type" /> that can be inserted into the serialized array.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the object to serialize. </param>
		// Token: 0x060019C1 RID: 6593 RVA: 0x00073318 File Offset: 0x00071518
		[__DynamicallyInvokable]
		public XmlArrayItemAttribute(Type type)
		{
			this.type = type;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> class and specifies the name of the XML element generated in the XML document and the <see cref="T:System.Type" /> that can be inserted into the generated XML document.</summary>
		/// <param name="elementName">The name of the XML element. </param>
		/// <param name="type">The <see cref="T:System.Type" /> of the object to serialize. </param>
		// Token: 0x060019C2 RID: 6594 RVA: 0x00073327 File Offset: 0x00071527
		[__DynamicallyInvokable]
		public XmlArrayItemAttribute(string elementName, Type type)
		{
			this.elementName = elementName;
			this.type = type;
		}

		/// <summary>Gets or sets the type allowed in an array.</summary>
		/// <returns>A <see cref="T:System.Type" /> that is allowed in the array.</returns>
		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x060019C3 RID: 6595 RVA: 0x0007333D File Offset: 0x0007153D
		// (set) Token: 0x060019C4 RID: 6596 RVA: 0x00073345 File Offset: 0x00071545
		[__DynamicallyInvokable]
		public Type Type
		{
			[__DynamicallyInvokable]
			get
			{
				return this.type;
			}
			[__DynamicallyInvokable]
			set
			{
				this.type = value;
			}
		}

		/// <summary>Gets or sets the name of the generated XML element.</summary>
		/// <returns>The name of the generated XML element. The default is the member identifier.</returns>
		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x060019C5 RID: 6597 RVA: 0x0007334E File Offset: 0x0007154E
		// (set) Token: 0x060019C6 RID: 6598 RVA: 0x00073364 File Offset: 0x00071564
		[__DynamicallyInvokable]
		public string ElementName
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.elementName != null)
				{
					return this.elementName;
				}
				return string.Empty;
			}
			[__DynamicallyInvokable]
			set
			{
				this.elementName = value;
			}
		}

		/// <summary>Gets or sets the namespace of the generated XML element.</summary>
		/// <returns>The namespace of the generated XML element.</returns>
		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x060019C7 RID: 6599 RVA: 0x0007336D File Offset: 0x0007156D
		// (set) Token: 0x060019C8 RID: 6600 RVA: 0x00073375 File Offset: 0x00071575
		[__DynamicallyInvokable]
		public string Namespace
		{
			[__DynamicallyInvokable]
			get
			{
				return this.ns;
			}
			[__DynamicallyInvokable]
			set
			{
				this.ns = value;
			}
		}

		/// <summary>Gets or sets the level in a hierarchy of XML elements that the <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> affects.</summary>
		/// <returns>The zero-based index of a set of indexes in an array of arrays.</returns>
		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x0007337E File Offset: 0x0007157E
		// (set) Token: 0x060019CA RID: 6602 RVA: 0x00073386 File Offset: 0x00071586
		[__DynamicallyInvokable]
		public int NestingLevel
		{
			[__DynamicallyInvokable]
			get
			{
				return this.nestingLevel;
			}
			[__DynamicallyInvokable]
			set
			{
				this.nestingLevel = value;
			}
		}

		/// <summary>Gets or sets the XML data type of the generated XML element.</summary>
		/// <returns>An XML schema definition (XSD) data type, as defined by the World Wide Web Consortium (www.w3.org) document "XML Schema Part 2: DataTypes".</returns>
		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x060019CB RID: 6603 RVA: 0x0007338F File Offset: 0x0007158F
		// (set) Token: 0x060019CC RID: 6604 RVA: 0x000733A5 File Offset: 0x000715A5
		[__DynamicallyInvokable]
		public string DataType
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.dataType != null)
				{
					return this.dataType;
				}
				return string.Empty;
			}
			[__DynamicallyInvokable]
			set
			{
				this.dataType = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.Serialization.XmlSerializer" /> must serialize a member as an empty XML tag with the <see langword="xsi:nil" /> attribute set to <see langword="true" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates the <see langword="xsi:nil" /> attribute; otherwise, <see langword="false" />, and no instance is generated. The default is <see langword="true" />.</returns>
		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x060019CD RID: 6605 RVA: 0x000733AE File Offset: 0x000715AE
		// (set) Token: 0x060019CE RID: 6606 RVA: 0x000733B6 File Offset: 0x000715B6
		[__DynamicallyInvokable]
		public bool IsNullable
		{
			[__DynamicallyInvokable]
			get
			{
				return this.nullable;
			}
			[__DynamicallyInvokable]
			set
			{
				this.nullable = value;
				this.nullableSpecified = true;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x060019CF RID: 6607 RVA: 0x000733C6 File Offset: 0x000715C6
		internal bool IsNullableSpecified
		{
			get
			{
				return this.nullableSpecified;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the name of the generated XML element is qualified.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaForm" /> values. The default is <see langword="XmlSchemaForm.None" />.</returns>
		/// <exception cref="T:System.Exception">The <see cref="P:System.Xml.Serialization.XmlArrayItemAttribute.Form" /> property is set to <see langword="XmlSchemaForm.Unqualified" /> and a <see cref="P:System.Xml.Serialization.XmlArrayItemAttribute.Namespace" /> value is specified. </exception>
		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x060019D0 RID: 6608 RVA: 0x000733CE File Offset: 0x000715CE
		// (set) Token: 0x060019D1 RID: 6609 RVA: 0x000733D6 File Offset: 0x000715D6
		[__DynamicallyInvokable]
		public XmlSchemaForm Form
		{
			[__DynamicallyInvokable]
			get
			{
				return this.form;
			}
			[__DynamicallyInvokable]
			set
			{
				this.form = value;
			}
		}

		// Token: 0x04000BBA RID: 3002
		private string elementName;

		// Token: 0x04000BBB RID: 3003
		private Type type;

		// Token: 0x04000BBC RID: 3004
		private string ns;

		// Token: 0x04000BBD RID: 3005
		private string dataType;

		// Token: 0x04000BBE RID: 3006
		private bool nullable;

		// Token: 0x04000BBF RID: 3007
		private bool nullableSpecified;

		// Token: 0x04000BC0 RID: 3008
		private XmlSchemaForm form;

		// Token: 0x04000BC1 RID: 3009
		private int nestingLevel;
	}
}
