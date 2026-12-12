using System;
using System.CodeDom.Compiler;

namespace System.Xml.Serialization
{
	/// <summary>Maps a code entity in a .NET Framework Web service method to an element in a Web Services Description Language (WSDL) message.</summary>
	// Token: 0x02000199 RID: 409
	public class XmlMemberMapping
	{
		// Token: 0x06001AF1 RID: 6897 RVA: 0x00077009 File Offset: 0x00075209
		internal XmlMemberMapping(MemberMapping mapping)
		{
			this.mapping = mapping;
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001AF2 RID: 6898 RVA: 0x00077018 File Offset: 0x00075218
		internal MemberMapping Mapping
		{
			get
			{
				return this.mapping;
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x00077020 File Offset: 0x00075220
		internal Accessor Accessor
		{
			get
			{
				return this.mapping.Accessor;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the .NET Framework type maps to an XML element or attribute of any type. </summary>
		/// <returns>
		///     <see langword="true" />, if the type maps to an XML any element or attribute; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x0007702D File Offset: 0x0007522D
		public bool Any
		{
			get
			{
				return this.Accessor.Any;
			}
		}

		/// <summary>Gets the unqualified name of the XML element declaration that applies to this mapping. </summary>
		/// <returns>The unqualified name of the XML element declaration that applies to this mapping.</returns>
		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001AF5 RID: 6901 RVA: 0x0007703A File Offset: 0x0007523A
		public string ElementName
		{
			get
			{
				return Accessor.UnescapeName(this.Accessor.Name);
			}
		}

		/// <summary>Gets the XML element name as it appears in the service description document.</summary>
		/// <returns>The XML element name.</returns>
		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001AF6 RID: 6902 RVA: 0x0007704C File Offset: 0x0007524C
		public string XsdElementName
		{
			get
			{
				return this.Accessor.Name;
			}
		}

		/// <summary>Gets the XML namespace that applies to this mapping. </summary>
		/// <returns>The XML namespace that applies to this mapping.</returns>
		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001AF7 RID: 6903 RVA: 0x00077059 File Offset: 0x00075259
		public string Namespace
		{
			get
			{
				return this.Accessor.Namespace;
			}
		}

		/// <summary>Gets the name of the Web service method member that is represented by this mapping. </summary>
		/// <returns>The name of the Web service method member represented by this mapping.</returns>
		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001AF8 RID: 6904 RVA: 0x00077066 File Offset: 0x00075266
		public string MemberName
		{
			get
			{
				return this.mapping.Name;
			}
		}

		/// <summary>Gets the type name of the .NET Framework type for this mapping. </summary>
		/// <returns>The type name of the .NET Framework type for this mapping.</returns>
		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001AF9 RID: 6905 RVA: 0x00077073 File Offset: 0x00075273
		public string TypeName
		{
			get
			{
				if (this.Accessor.Mapping == null)
				{
					return string.Empty;
				}
				return this.Accessor.Mapping.TypeName;
			}
		}

		/// <summary>Gets the namespace of the .NET Framework type for this mapping.</summary>
		/// <returns>The namespace of the .NET Framework type for this mapping.</returns>
		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001AFA RID: 6906 RVA: 0x00077098 File Offset: 0x00075298
		public string TypeNamespace
		{
			get
			{
				if (this.Accessor.Mapping == null)
				{
					return null;
				}
				return this.Accessor.Mapping.Namespace;
			}
		}

		/// <summary>Gets the fully qualified type name of the .NET Framework type for this mapping. </summary>
		/// <returns>The fully qualified type name of the .NET Framework type for this mapping.</returns>
		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001AFB RID: 6907 RVA: 0x000770B9 File Offset: 0x000752B9
		public string TypeFullName
		{
			get
			{
				return this.mapping.TypeDesc.FullName;
			}
		}

		/// <summary>Gets a value that indicates whether the accompanying field in the .NET Framework type has a value specified.</summary>
		/// <returns>
		///     <see langword="true" />, if the accompanying field has a value specified; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06001AFC RID: 6908 RVA: 0x000770CB File Offset: 0x000752CB
		public bool CheckSpecified
		{
			get
			{
				return this.mapping.CheckSpecified > SpecifiedAccessor.None;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001AFD RID: 6909 RVA: 0x000770DB File Offset: 0x000752DB
		internal bool IsNullable
		{
			get
			{
				return this.mapping.IsNeedNullable;
			}
		}

		/// <summary>Returns the name of the type associated with the specified <see cref="T:System.CodeDom.Compiler.CodeDomProvider" />.</summary>
		/// <param name="codeProvider">A <see cref="T:System.CodeDom.Compiler.CodeDomProvider" />  that contains the name of the type.</param>
		/// <returns>The name of the type.</returns>
		// Token: 0x06001AFE RID: 6910 RVA: 0x000770E8 File Offset: 0x000752E8
		public string GenerateTypeName(CodeDomProvider codeProvider)
		{
			return this.mapping.GetTypeName(codeProvider);
		}

		// Token: 0x04000C01 RID: 3073
		private MemberMapping mapping;
	}
}
