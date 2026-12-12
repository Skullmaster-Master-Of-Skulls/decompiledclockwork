using System;

namespace System.Xml.Serialization
{
	/// <summary>Controls XML serialization of the attribute target as an XML root element.</summary>
	// Token: 0x020001A1 RID: 417
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.ReturnValue)]
	[__DynamicallyInvokable]
	public class XmlRootAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> class.</summary>
		// Token: 0x06001B6A RID: 7018 RVA: 0x0007C330 File Offset: 0x0007A530
		[__DynamicallyInvokable]
		public XmlRootAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> class and specifies the name of the XML root element.</summary>
		/// <param name="elementName">The name of the XML root element. </param>
		// Token: 0x06001B6B RID: 7019 RVA: 0x0007C33F File Offset: 0x0007A53F
		[__DynamicallyInvokable]
		public XmlRootAttribute(string elementName)
		{
			this.elementName = elementName;
		}

		/// <summary>Gets or sets the name of the XML element that is generated and recognized by the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class's <see cref="M:System.Xml.Serialization.XmlSerializer.Serialize(System.IO.TextWriter,System.Object)" /> and <see cref="M:System.Xml.Serialization.XmlSerializer.Deserialize(System.IO.Stream)" /> methods, respectively.</summary>
		/// <returns>The name of the XML root element that is generated and recognized in an XML-document instance. The default is the name of the serialized class.</returns>
		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06001B6C RID: 7020 RVA: 0x0007C355 File Offset: 0x0007A555
		// (set) Token: 0x06001B6D RID: 7021 RVA: 0x0007C36B File Offset: 0x0007A56B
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

		/// <summary>Gets or sets the namespace for the XML root element.</summary>
		/// <returns>The namespace for the XML element.</returns>
		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001B6E RID: 7022 RVA: 0x0007C374 File Offset: 0x0007A574
		// (set) Token: 0x06001B6F RID: 7023 RVA: 0x0007C37C File Offset: 0x0007A57C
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

		/// <summary>Gets or sets the XSD data type of the XML root element.</summary>
		/// <returns>An XSD (XML Schema Document) data type, as defined by the World Wide Web Consortium (www.w3.org) document named "XML Schema: DataTypes".</returns>
		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001B70 RID: 7024 RVA: 0x0007C385 File Offset: 0x0007A585
		// (set) Token: 0x06001B71 RID: 7025 RVA: 0x0007C39B File Offset: 0x0007A59B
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

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.Serialization.XmlSerializer" /> must serialize a member that is set to <see langword="null" /> into the <see langword="xsi:nil" /> attribute set to <see langword="true" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates the <see langword="xsi:nil" /> attribute; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06001B72 RID: 7026 RVA: 0x0007C3A4 File Offset: 0x0007A5A4
		// (set) Token: 0x06001B73 RID: 7027 RVA: 0x0007C3AC File Offset: 0x0007A5AC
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

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001B74 RID: 7028 RVA: 0x0007C3BC File Offset: 0x0007A5BC
		internal bool IsNullableSpecified
		{
			get
			{
				return this.nullableSpecified;
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001B75 RID: 7029 RVA: 0x0007C3C4 File Offset: 0x0007A5C4
		internal string Key
		{
			get
			{
				return string.Concat(new string[]
				{
					(this.ns == null) ? string.Empty : this.ns,
					":",
					this.ElementName,
					":",
					this.nullable.ToString()
				});
			}
		}

		// Token: 0x04000C20 RID: 3104
		private string elementName;

		// Token: 0x04000C21 RID: 3105
		private string ns;

		// Token: 0x04000C22 RID: 3106
		private string dataType;

		// Token: 0x04000C23 RID: 3107
		private bool nullable = true;

		// Token: 0x04000C24 RID: 3108
		private bool nullableSpecified;
	}
}
