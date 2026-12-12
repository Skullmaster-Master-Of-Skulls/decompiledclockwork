using System;

namespace System.Xml.Serialization
{
	/// <summary>Supports mappings between .NET Framework types and XML Schema data types. </summary>
	// Token: 0x02000198 RID: 408
	[__DynamicallyInvokable]
	public abstract class XmlMapping
	{
		// Token: 0x06001ADE RID: 6878 RVA: 0x00076E8F File Offset: 0x0007508F
		internal XmlMapping(TypeScope scope, ElementAccessor accessor)
			: this(scope, accessor, XmlMappingAccess.Read | XmlMappingAccess.Write)
		{
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x00076E9A File Offset: 0x0007509A
		internal XmlMapping(TypeScope scope, ElementAccessor accessor, XmlMappingAccess access)
		{
			this.scope = scope;
			this.accessor = accessor;
			this.access = access;
			this.shallow = scope == null;
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001AE0 RID: 6880 RVA: 0x00076EC1 File Offset: 0x000750C1
		internal ElementAccessor Accessor
		{
			get
			{
				return this.accessor;
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001AE1 RID: 6881 RVA: 0x00076EC9 File Offset: 0x000750C9
		internal TypeScope Scope
		{
			get
			{
				return this.scope;
			}
		}

		/// <summary>Get the name of the mapped element.</summary>
		/// <returns>The name of the mapped element.</returns>
		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001AE2 RID: 6882 RVA: 0x00076ED1 File Offset: 0x000750D1
		[__DynamicallyInvokable]
		public string ElementName
		{
			[__DynamicallyInvokable]
			get
			{
				return global::System.Xml.Serialization.Accessor.UnescapeName(this.Accessor.Name);
			}
		}

		/// <summary>Gets the name of the XSD element of the mapping.</summary>
		/// <returns>The XSD element name.</returns>
		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001AE3 RID: 6883 RVA: 0x00076EE3 File Offset: 0x000750E3
		[__DynamicallyInvokable]
		public string XsdElementName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Accessor.Name;
			}
		}

		/// <summary>Gets the namespace of the mapped element.</summary>
		/// <returns>The namespace of the mapped element.</returns>
		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001AE4 RID: 6884 RVA: 0x00076EF0 File Offset: 0x000750F0
		[__DynamicallyInvokable]
		public string Namespace
		{
			[__DynamicallyInvokable]
			get
			{
				return this.accessor.Namespace;
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x00076EFD File Offset: 0x000750FD
		// (set) Token: 0x06001AE6 RID: 6886 RVA: 0x00076F05 File Offset: 0x00075105
		internal bool GenerateSerializer
		{
			get
			{
				return this.generateSerializer;
			}
			set
			{
				this.generateSerializer = value;
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001AE7 RID: 6887 RVA: 0x00076F0E File Offset: 0x0007510E
		internal bool IsReadable
		{
			get
			{
				return (this.access & XmlMappingAccess.Read) > XmlMappingAccess.None;
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x00076F1B File Offset: 0x0007511B
		internal bool IsWriteable
		{
			get
			{
				return (this.access & XmlMappingAccess.Write) > XmlMappingAccess.None;
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x00076F28 File Offset: 0x00075128
		// (set) Token: 0x06001AEA RID: 6890 RVA: 0x00076F30 File Offset: 0x00075130
		internal bool IsSoap
		{
			get
			{
				return this.isSoap;
			}
			set
			{
				this.isSoap = value;
			}
		}

		/// <summary>Sets the key used to look up the mapping.</summary>
		/// <param name="key">A <see cref="T:System.String" /> that contains the lookup key.</param>
		// Token: 0x06001AEB RID: 6891 RVA: 0x00076F39 File Offset: 0x00075139
		[__DynamicallyInvokable]
		public void SetKey(string key)
		{
			this.SetKeyInternal(key);
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x00076F42 File Offset: 0x00075142
		internal void SetKeyInternal(string key)
		{
			this.key = key;
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x00076F4C File Offset: 0x0007514C
		internal static string GenerateKey(Type type, XmlRootAttribute root, string ns)
		{
			if (root == null)
			{
				root = (XmlRootAttribute)XmlAttributes.GetAttr(type, typeof(XmlRootAttribute));
			}
			return string.Concat(new string[]
			{
				type.FullName,
				":",
				(root == null) ? string.Empty : root.Key,
				":",
				(ns == null) ? string.Empty : ns
			});
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001AEE RID: 6894 RVA: 0x00076FB8 File Offset: 0x000751B8
		internal string Key
		{
			get
			{
				return this.key;
			}
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x00076FC0 File Offset: 0x000751C0
		internal void CheckShallow()
		{
			if (this.shallow)
			{
				throw new InvalidOperationException(Res.GetString("XmlMelformMapping"));
			}
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x00076FDC File Offset: 0x000751DC
		internal static bool IsShallow(XmlMapping[] mappings)
		{
			for (int i = 0; i < mappings.Length; i++)
			{
				if (mappings[i] == null || mappings[i].shallow)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000BFA RID: 3066
		private TypeScope scope;

		// Token: 0x04000BFB RID: 3067
		private bool generateSerializer;

		// Token: 0x04000BFC RID: 3068
		private bool isSoap;

		// Token: 0x04000BFD RID: 3069
		private ElementAccessor accessor;

		// Token: 0x04000BFE RID: 3070
		private string key;

		// Token: 0x04000BFF RID: 3071
		private bool shallow;

		// Token: 0x04000C00 RID: 3072
		private XmlMappingAccess access;
	}
}
