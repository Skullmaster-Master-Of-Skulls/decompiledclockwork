using System;

namespace System.Xml.Serialization
{
	/// <summary>Controls the XML schema that is generated when the attribute target is serialized by the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</summary>
	// Token: 0x020001BF RID: 447
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface)]
	[__DynamicallyInvokable]
	public class XmlTypeAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlTypeAttribute" /> class.</summary>
		// Token: 0x06001EE5 RID: 7909 RVA: 0x000A8F96 File Offset: 0x000A7196
		[__DynamicallyInvokable]
		public XmlTypeAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlTypeAttribute" /> class and specifies the name of the XML type.</summary>
		/// <param name="typeName">The name of the XML type that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates when it serializes the class instance (and recognizes when it deserializes the class instance). </param>
		// Token: 0x06001EE6 RID: 7910 RVA: 0x000A8FA5 File Offset: 0x000A71A5
		[__DynamicallyInvokable]
		public XmlTypeAttribute(string typeName)
		{
			this.typeName = typeName;
		}

		/// <summary>Gets or sets a value that determines whether the resulting schema type is an XSD anonymous type.</summary>
		/// <returns>
		///     <see langword="true" />, if the resulting schema type is an XSD anonymous type; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06001EE7 RID: 7911 RVA: 0x000A8FBB File Offset: 0x000A71BB
		// (set) Token: 0x06001EE8 RID: 7912 RVA: 0x000A8FC3 File Offset: 0x000A71C3
		[__DynamicallyInvokable]
		public bool AnonymousType
		{
			[__DynamicallyInvokable]
			get
			{
				return this.anonymousType;
			}
			[__DynamicallyInvokable]
			set
			{
				this.anonymousType = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to include the type in XML schema documents.</summary>
		/// <returns>
		///     <see langword="true" /> to include the type in XML schema documents; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001EE9 RID: 7913 RVA: 0x000A8FCC File Offset: 0x000A71CC
		// (set) Token: 0x06001EEA RID: 7914 RVA: 0x000A8FD4 File Offset: 0x000A71D4
		[__DynamicallyInvokable]
		public bool IncludeInSchema
		{
			[__DynamicallyInvokable]
			get
			{
				return this.includeInSchema;
			}
			[__DynamicallyInvokable]
			set
			{
				this.includeInSchema = value;
			}
		}

		/// <summary>Gets or sets the name of the XML type.</summary>
		/// <returns>The name of the XML type.</returns>
		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06001EEB RID: 7915 RVA: 0x000A8FDD File Offset: 0x000A71DD
		// (set) Token: 0x06001EEC RID: 7916 RVA: 0x000A8FF3 File Offset: 0x000A71F3
		[__DynamicallyInvokable]
		public string TypeName
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.typeName != null)
				{
					return this.typeName;
				}
				return string.Empty;
			}
			[__DynamicallyInvokable]
			set
			{
				this.typeName = value;
			}
		}

		/// <summary>Gets or sets the namespace of the XML type.</summary>
		/// <returns>The namespace of the XML type.</returns>
		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001EED RID: 7917 RVA: 0x000A8FFC File Offset: 0x000A71FC
		// (set) Token: 0x06001EEE RID: 7918 RVA: 0x000A9004 File Offset: 0x000A7204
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

		// Token: 0x04000CF0 RID: 3312
		private bool includeInSchema = true;

		// Token: 0x04000CF1 RID: 3313
		private bool anonymousType;

		// Token: 0x04000CF2 RID: 3314
		private string ns;

		// Token: 0x04000CF3 RID: 3315
		private string typeName;
	}
}
