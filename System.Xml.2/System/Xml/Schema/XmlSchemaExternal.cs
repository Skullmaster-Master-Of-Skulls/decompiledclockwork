using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>An abstract class. Provides information about the included schema.</summary>
	// Token: 0x02000285 RID: 645
	public abstract class XmlSchemaExternal : XmlSchemaObject
	{
		/// <summary>Gets or sets the Uniform Resource Identifier (URI) location for the schema, which tells the schema processor where the schema physically resides.</summary>
		/// <returns>The URI location for the schema.Optional for imported schemas.</returns>
		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x060026BB RID: 9915 RVA: 0x000CF0F9 File Offset: 0x000CD2F9
		// (set) Token: 0x060026BC RID: 9916 RVA: 0x000CF101 File Offset: 0x000CD301
		[XmlAttribute("schemaLocation", DataType = "anyURI")]
		public string SchemaLocation
		{
			get
			{
				return this.location;
			}
			set
			{
				this.location = value;
			}
		}

		/// <summary>Gets or sets the <see langword="XmlSchema" /> for the referenced schema.</summary>
		/// <returns>The <see langword="XmlSchema" /> for the referenced schema.</returns>
		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x060026BD RID: 9917 RVA: 0x000CF10A File Offset: 0x000CD30A
		// (set) Token: 0x060026BE RID: 9918 RVA: 0x000CF112 File Offset: 0x000CD312
		[XmlIgnore]
		public XmlSchema Schema
		{
			get
			{
				return this.schema;
			}
			set
			{
				this.schema = value;
			}
		}

		/// <summary>Gets or sets the string id.</summary>
		/// <returns>The string id. The default is <see langword="String.Empty" />.Optional.</returns>
		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x060026BF RID: 9919 RVA: 0x000CF11B File Offset: 0x000CD31B
		// (set) Token: 0x060026C0 RID: 9920 RVA: 0x000CF123 File Offset: 0x000CD323
		[XmlAttribute("id", DataType = "ID")]
		public string Id
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		/// <summary>Gets and sets the qualified attributes, which do not belong to the schema target namespace.</summary>
		/// <returns>Qualified attributes that belong to another target namespace.</returns>
		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x060026C1 RID: 9921 RVA: 0x000CF12C File Offset: 0x000CD32C
		// (set) Token: 0x060026C2 RID: 9922 RVA: 0x000CF134 File Offset: 0x000CD334
		[XmlAnyAttribute]
		public XmlAttribute[] UnhandledAttributes
		{
			get
			{
				return this.moreAttributes;
			}
			set
			{
				this.moreAttributes = value;
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x060026C3 RID: 9923 RVA: 0x000CF13D File Offset: 0x000CD33D
		// (set) Token: 0x060026C4 RID: 9924 RVA: 0x000CF145 File Offset: 0x000CD345
		[XmlIgnore]
		internal Uri BaseUri
		{
			get
			{
				return this.baseUri;
			}
			set
			{
				this.baseUri = value;
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x060026C5 RID: 9925 RVA: 0x000CF14E File Offset: 0x000CD34E
		// (set) Token: 0x060026C6 RID: 9926 RVA: 0x000CF156 File Offset: 0x000CD356
		[XmlIgnore]
		internal override string IdAttribute
		{
			get
			{
				return this.Id;
			}
			set
			{
				this.Id = value;
			}
		}

		// Token: 0x060026C7 RID: 9927 RVA: 0x000CF15F File Offset: 0x000CD35F
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
			this.moreAttributes = moreAttributes;
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x060026C8 RID: 9928 RVA: 0x000CF168 File Offset: 0x000CD368
		// (set) Token: 0x060026C9 RID: 9929 RVA: 0x000CF170 File Offset: 0x000CD370
		internal Compositor Compositor
		{
			get
			{
				return this.compositor;
			}
			set
			{
				this.compositor = value;
			}
		}

		// Token: 0x040010E4 RID: 4324
		private string location;

		// Token: 0x040010E5 RID: 4325
		private Uri baseUri;

		// Token: 0x040010E6 RID: 4326
		private XmlSchema schema;

		// Token: 0x040010E7 RID: 4327
		private string id;

		// Token: 0x040010E8 RID: 4328
		private XmlAttribute[] moreAttributes;

		// Token: 0x040010E9 RID: 4329
		private Compositor compositor;
	}
}
