using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="group" /> element with <see langword="ref" /> attribute from the XML Schema as specified by the World Wide Web Consortium (W3C). This class is used within complex types that reference a <see langword="group" /> defined at the <see langword="schema" /> level.</summary>
	// Token: 0x02000298 RID: 664
	public class XmlSchemaGroupRef : XmlSchemaParticle
	{
		/// <summary>Gets or sets the name of a group defined in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The name of a group defined in this schema.</returns>
		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x060026F3 RID: 9971 RVA: 0x000CF371 File Offset: 0x000CD571
		// (set) Token: 0x060026F4 RID: 9972 RVA: 0x000CF379 File Offset: 0x000CD579
		[XmlAttribute("ref")]
		public XmlQualifiedName RefName
		{
			get
			{
				return this.refName;
			}
			set
			{
				this.refName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		/// <summary>Gets one of the <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes, which holds the post-compilation value of the <see langword="Particle" /> property.</summary>
		/// <returns>The post-compilation value of the <see langword="Particle" /> property, which is one of the <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes.</returns>
		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x060026F5 RID: 9973 RVA: 0x000CF392 File Offset: 0x000CD592
		[XmlIgnore]
		public XmlSchemaGroupBase Particle
		{
			get
			{
				return this.particle;
			}
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x000CF39A File Offset: 0x000CD59A
		internal void SetParticle(XmlSchemaGroupBase value)
		{
			this.particle = value;
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x060026F7 RID: 9975 RVA: 0x000CF3A3 File Offset: 0x000CD5A3
		// (set) Token: 0x060026F8 RID: 9976 RVA: 0x000CF3AB File Offset: 0x000CD5AB
		[XmlIgnore]
		internal XmlSchemaGroup Redefined
		{
			get
			{
				return this.refined;
			}
			set
			{
				this.refined = value;
			}
		}

		// Token: 0x04001105 RID: 4357
		private XmlQualifiedName refName = XmlQualifiedName.Empty;

		// Token: 0x04001106 RID: 4358
		private XmlSchemaGroupBase particle;

		// Token: 0x04001107 RID: 4359
		private XmlSchemaGroup refined;
	}
}
