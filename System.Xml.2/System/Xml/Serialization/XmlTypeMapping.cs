using System;

namespace System.Xml.Serialization
{
	/// <summary>Contains a mapping of one type to another.</summary>
	// Token: 0x020001C0 RID: 448
	[__DynamicallyInvokable]
	public class XmlTypeMapping : XmlMapping
	{
		// Token: 0x06001EEF RID: 7919 RVA: 0x000A900D File Offset: 0x000A720D
		internal XmlTypeMapping(TypeScope scope, ElementAccessor accessor)
			: base(scope, accessor)
		{
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001EF0 RID: 7920 RVA: 0x000A9017 File Offset: 0x000A7217
		internal TypeMapping Mapping
		{
			get
			{
				return base.Accessor.Mapping;
			}
		}

		/// <summary>Gets the type name of the mapped object.</summary>
		/// <returns>The type name of the mapped object.</returns>
		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001EF1 RID: 7921 RVA: 0x000A9024 File Offset: 0x000A7224
		[__DynamicallyInvokable]
		public string TypeName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Mapping.TypeDesc.Name;
			}
		}

		/// <summary>The fully qualified type name that includes the namespace (or namespaces) and type.</summary>
		/// <returns>The fully qualified type name.</returns>
		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001EF2 RID: 7922 RVA: 0x000A9036 File Offset: 0x000A7236
		[__DynamicallyInvokable]
		public string TypeFullName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Mapping.TypeDesc.FullName;
			}
		}

		/// <summary>Gets the XML element name of the mapped object.</summary>
		/// <returns>The XML element name of the mapped object. The default is the class name of the object.</returns>
		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001EF3 RID: 7923 RVA: 0x000A9048 File Offset: 0x000A7248
		[__DynamicallyInvokable]
		public string XsdTypeName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Mapping.TypeName;
			}
		}

		/// <summary>Gets the XML namespace of the mapped object.</summary>
		/// <returns>The XML namespace of the mapped object. The default is an empty string ("").</returns>
		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001EF4 RID: 7924 RVA: 0x000A9055 File Offset: 0x000A7255
		[__DynamicallyInvokable]
		public string XsdTypeNamespace
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Mapping.Namespace;
			}
		}
	}
}
