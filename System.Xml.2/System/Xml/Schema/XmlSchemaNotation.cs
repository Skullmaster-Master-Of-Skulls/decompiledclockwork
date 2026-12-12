using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="notation" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). An XML Schema <see langword="notation" /> declaration is a reconstruction of <see langword="XML 1.0 NOTATION" /> declarations. The purpose of notations is to describe the format of non-XML data within an XML document.</summary>
	// Token: 0x020002A1 RID: 673
	public class XmlSchemaNotation : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the notation.</summary>
		/// <returns>The name of the notation.</returns>
		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x0600272E RID: 10030 RVA: 0x000CF678 File Offset: 0x000CD878
		// (set) Token: 0x0600272F RID: 10031 RVA: 0x000CF680 File Offset: 0x000CD880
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

		/// <summary>Gets or sets the <see langword="public" /> identifier.</summary>
		/// <returns>The <see langword="public" /> identifier. The value must be a valid Uniform Resource Identifier (URI).</returns>
		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06002730 RID: 10032 RVA: 0x000CF689 File Offset: 0x000CD889
		// (set) Token: 0x06002731 RID: 10033 RVA: 0x000CF691 File Offset: 0x000CD891
		[XmlAttribute("public")]
		public string Public
		{
			get
			{
				return this.publicId;
			}
			set
			{
				this.publicId = value;
			}
		}

		/// <summary>Gets or sets the <see langword="system" /> identifier.</summary>
		/// <returns>The <see langword="system" /> identifier. The value must be a valid URI.</returns>
		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06002732 RID: 10034 RVA: 0x000CF69A File Offset: 0x000CD89A
		// (set) Token: 0x06002733 RID: 10035 RVA: 0x000CF6A2 File Offset: 0x000CD8A2
		[XmlAttribute("system")]
		public string System
		{
			get
			{
				return this.systemId;
			}
			set
			{
				this.systemId = value;
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06002734 RID: 10036 RVA: 0x000CF6AB File Offset: 0x000CD8AB
		// (set) Token: 0x06002735 RID: 10037 RVA: 0x000CF6B3 File Offset: 0x000CD8B3
		[XmlIgnore]
		internal XmlQualifiedName QualifiedName
		{
			get
			{
				return this.qname;
			}
			set
			{
				this.qname = value;
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06002736 RID: 10038 RVA: 0x000CF6BC File Offset: 0x000CD8BC
		// (set) Token: 0x06002737 RID: 10039 RVA: 0x000CF6C4 File Offset: 0x000CD8C4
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

		// Token: 0x0400111A RID: 4378
		private string name;

		// Token: 0x0400111B RID: 4379
		private string publicId;

		// Token: 0x0400111C RID: 4380
		private string systemId;

		// Token: 0x0400111D RID: 4381
		private XmlQualifiedName qname = XmlQualifiedName.Empty;
	}
}
