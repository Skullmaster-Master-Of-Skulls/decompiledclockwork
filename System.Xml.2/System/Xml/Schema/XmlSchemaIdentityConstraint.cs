using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Class for the identity constraints: <see langword="key" />, <see langword="keyref" />, and <see langword="unique" /> elements.</summary>
	// Token: 0x02000299 RID: 665
	public class XmlSchemaIdentityConstraint : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the identity constraint.</summary>
		/// <returns>The name of the identity constraint.</returns>
		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x060026FA RID: 9978 RVA: 0x000CF3C7 File Offset: 0x000CD5C7
		// (set) Token: 0x060026FB RID: 9979 RVA: 0x000CF3CF File Offset: 0x000CD5CF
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

		/// <summary>Gets or sets the XPath expression <see langword="selector" /> element.</summary>
		/// <returns>The XPath expression <see langword="selector" /> element.</returns>
		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x060026FC RID: 9980 RVA: 0x000CF3D8 File Offset: 0x000CD5D8
		// (set) Token: 0x060026FD RID: 9981 RVA: 0x000CF3E0 File Offset: 0x000CD5E0
		[XmlElement("selector", typeof(XmlSchemaXPath))]
		public XmlSchemaXPath Selector
		{
			get
			{
				return this.selector;
			}
			set
			{
				this.selector = value;
			}
		}

		/// <summary>Gets the collection of fields that apply as children for the XML Path Language (XPath) expression selector.</summary>
		/// <returns>The collection of fields.</returns>
		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x060026FE RID: 9982 RVA: 0x000CF3E9 File Offset: 0x000CD5E9
		[XmlElement("field", typeof(XmlSchemaXPath))]
		public XmlSchemaObjectCollection Fields
		{
			get
			{
				return this.fields;
			}
		}

		/// <summary>Gets the qualified name of the identity constraint, which holds the post-compilation value of the <see langword="QualifiedName" /> property.</summary>
		/// <returns>The post-compilation value of the <see langword="QualifiedName" /> property.</returns>
		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x060026FF RID: 9983 RVA: 0x000CF3F1 File Offset: 0x000CD5F1
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			get
			{
				return this.qualifiedName;
			}
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x000CF3F9 File Offset: 0x000CD5F9
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this.qualifiedName = value;
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06002701 RID: 9985 RVA: 0x000CF402 File Offset: 0x000CD602
		// (set) Token: 0x06002702 RID: 9986 RVA: 0x000CF40A File Offset: 0x000CD60A
		[XmlIgnore]
		internal CompiledIdentityConstraint CompiledConstraint
		{
			get
			{
				return this.compiledConstraint;
			}
			set
			{
				this.compiledConstraint = value;
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06002703 RID: 9987 RVA: 0x000CF413 File Offset: 0x000CD613
		// (set) Token: 0x06002704 RID: 9988 RVA: 0x000CF41B File Offset: 0x000CD61B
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

		// Token: 0x04001108 RID: 4360
		private string name;

		// Token: 0x04001109 RID: 4361
		private XmlSchemaXPath selector;

		// Token: 0x0400110A RID: 4362
		private XmlSchemaObjectCollection fields = new XmlSchemaObjectCollection();

		// Token: 0x0400110B RID: 4363
		private XmlQualifiedName qualifiedName = XmlQualifiedName.Empty;

		// Token: 0x0400110C RID: 4364
		private CompiledIdentityConstraint compiledConstraint;
	}
}
