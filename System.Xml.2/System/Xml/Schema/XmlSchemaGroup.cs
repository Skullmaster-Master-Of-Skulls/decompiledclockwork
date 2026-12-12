using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="group" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class defines groups at the <see langword="schema" /> level that are referenced from the complex types. It groups a set of element declarations so that they can be incorporated as a group into complex type definitions.</summary>
	// Token: 0x02000296 RID: 662
	public class XmlSchemaGroup : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the schema group.</summary>
		/// <returns>The name of the schema group.</returns>
		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x060026DF RID: 9951 RVA: 0x000CF28C File Offset: 0x000CD48C
		// (set) Token: 0x060026E0 RID: 9952 RVA: 0x000CF294 File Offset: 0x000CD494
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

		/// <summary>Gets or sets one of the <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes.</returns>
		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x060026E1 RID: 9953 RVA: 0x000CF29D File Offset: 0x000CD49D
		// (set) Token: 0x060026E2 RID: 9954 RVA: 0x000CF2A5 File Offset: 0x000CD4A5
		[XmlElement("choice", typeof(XmlSchemaChoice))]
		[XmlElement("all", typeof(XmlSchemaAll))]
		[XmlElement("sequence", typeof(XmlSchemaSequence))]
		public XmlSchemaGroupBase Particle
		{
			get
			{
				return this.particle;
			}
			set
			{
				this.particle = value;
			}
		}

		/// <summary>Gets the qualified name of the schema group.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlQualifiedName" /> object representing the qualified name of the schema group.</returns>
		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x060026E3 RID: 9955 RVA: 0x000CF2AE File Offset: 0x000CD4AE
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			get
			{
				return this.qname;
			}
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x060026E4 RID: 9956 RVA: 0x000CF2B6 File Offset: 0x000CD4B6
		// (set) Token: 0x060026E5 RID: 9957 RVA: 0x000CF2BE File Offset: 0x000CD4BE
		[XmlIgnore]
		internal XmlSchemaParticle CanonicalParticle
		{
			get
			{
				return this.canonicalParticle;
			}
			set
			{
				this.canonicalParticle = value;
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x060026E6 RID: 9958 RVA: 0x000CF2C7 File Offset: 0x000CD4C7
		// (set) Token: 0x060026E7 RID: 9959 RVA: 0x000CF2CF File Offset: 0x000CD4CF
		[XmlIgnore]
		internal XmlSchemaGroup Redefined
		{
			get
			{
				return this.redefined;
			}
			set
			{
				this.redefined = value;
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x060026E8 RID: 9960 RVA: 0x000CF2D8 File Offset: 0x000CD4D8
		// (set) Token: 0x060026E9 RID: 9961 RVA: 0x000CF2E0 File Offset: 0x000CD4E0
		[XmlIgnore]
		internal int SelfReferenceCount
		{
			get
			{
				return this.selfReferenceCount;
			}
			set
			{
				this.selfReferenceCount = value;
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x060026EA RID: 9962 RVA: 0x000CF2E9 File Offset: 0x000CD4E9
		// (set) Token: 0x060026EB RID: 9963 RVA: 0x000CF2F1 File Offset: 0x000CD4F1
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

		// Token: 0x060026EC RID: 9964 RVA: 0x000CF2FA File Offset: 0x000CD4FA
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this.qname = value;
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x000CF303 File Offset: 0x000CD503
		internal override XmlSchemaObject Clone()
		{
			return this.Clone(null);
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x000CF30C File Offset: 0x000CD50C
		internal XmlSchemaObject Clone(XmlSchema parentSchema)
		{
			XmlSchemaGroup xmlSchemaGroup = (XmlSchemaGroup)base.MemberwiseClone();
			if (XmlSchemaComplexType.HasParticleRef(this.particle, parentSchema))
			{
				xmlSchemaGroup.particle = XmlSchemaComplexType.CloneParticle(this.particle, parentSchema) as XmlSchemaGroupBase;
			}
			xmlSchemaGroup.canonicalParticle = XmlSchemaParticle.Empty;
			return xmlSchemaGroup;
		}

		// Token: 0x040010FF RID: 4351
		private string name;

		// Token: 0x04001100 RID: 4352
		private XmlSchemaGroupBase particle;

		// Token: 0x04001101 RID: 4353
		private XmlSchemaParticle canonicalParticle;

		// Token: 0x04001102 RID: 4354
		private XmlQualifiedName qname = XmlQualifiedName.Empty;

		// Token: 0x04001103 RID: 4355
		private XmlSchemaGroup redefined;

		// Token: 0x04001104 RID: 4356
		private int selfReferenceCount;
	}
}
