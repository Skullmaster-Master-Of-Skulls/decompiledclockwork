using System;

namespace System.Xml.Serialization
{
	/// <summary>When applied to a type, stores the name of a static method of the type that returns an XML schema and a <see cref="T:System.Xml.XmlQualifiedName" /> (or <see cref="T:System.Xml.Schema.XmlSchemaType" /> for anonymous types) that controls the serialization of the type.</summary>
	// Token: 0x020001A4 RID: 420
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
	[__DynamicallyInvokable]
	public sealed class XmlSchemaProviderAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSchemaProviderAttribute" /> class, taking the name of the static method that supplies the type's XML schema.</summary>
		/// <param name="methodName">The name of the static method that must be implemented.</param>
		// Token: 0x06001BE7 RID: 7143 RVA: 0x0008261F File Offset: 0x0008081F
		[__DynamicallyInvokable]
		public XmlSchemaProviderAttribute(string methodName)
		{
			this.methodName = methodName;
		}

		/// <summary>Gets the name of the static method that supplies the type's XML schema and the name of its XML Schema data type.</summary>
		/// <returns>The name of the method that is invoked by the XML infrastructure to return an XML schema.</returns>
		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001BE8 RID: 7144 RVA: 0x0008262E File Offset: 0x0008082E
		[__DynamicallyInvokable]
		public string MethodName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.methodName;
			}
		}

		/// <summary>Gets or sets a value that determines whether the target class is a wildcard, or that the schema for the class has contains only an <see langword="xs:any" /> element.</summary>
		/// <returns>
		///     <see langword="true" />, if the class is a wildcard, or if the schema contains only the <see langword="xs:any" /> element; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001BE9 RID: 7145 RVA: 0x00082636 File Offset: 0x00080836
		// (set) Token: 0x06001BEA RID: 7146 RVA: 0x0008263E File Offset: 0x0008083E
		[__DynamicallyInvokable]
		public bool IsAny
		{
			[__DynamicallyInvokable]
			get
			{
				return this.any;
			}
			[__DynamicallyInvokable]
			set
			{
				this.any = value;
			}
		}

		// Token: 0x04000C2E RID: 3118
		private string methodName;

		// Token: 0x04000C2F RID: 3119
		private bool any;
	}
}
