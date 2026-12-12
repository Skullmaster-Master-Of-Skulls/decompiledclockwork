using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="import" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class is used to import schema components from other schemas.</summary>
	// Token: 0x0200029E RID: 670
	public class XmlSchemaImport : XmlSchemaExternal
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaImport" /> class.</summary>
		// Token: 0x0600270E RID: 9998 RVA: 0x000CF49F File Offset: 0x000CD69F
		public XmlSchemaImport()
		{
			base.Compositor = Compositor.Import;
		}

		/// <summary>Gets or sets the target namespace for the imported schema as a Uniform Resource Identifier (URI) reference.</summary>
		/// <returns>The target namespace for the imported schema as a URI reference.Optional.</returns>
		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x0600270F RID: 9999 RVA: 0x000CF4AE File Offset: 0x000CD6AE
		// (set) Token: 0x06002710 RID: 10000 RVA: 0x000CF4B6 File Offset: 0x000CD6B6
		[XmlAttribute("namespace", DataType = "anyURI")]
		public string Namespace
		{
			get
			{
				return this.ns;
			}
			set
			{
				this.ns = value;
			}
		}

		/// <summary>Gets or sets the <see langword="annotation" /> property.</summary>
		/// <returns>The annotation.</returns>
		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06002711 RID: 10001 RVA: 0x000CF4BF File Offset: 0x000CD6BF
		// (set) Token: 0x06002712 RID: 10002 RVA: 0x000CF4C7 File Offset: 0x000CD6C7
		[XmlElement("annotation", typeof(XmlSchemaAnnotation))]
		public XmlSchemaAnnotation Annotation
		{
			get
			{
				return this.annotation;
			}
			set
			{
				this.annotation = value;
			}
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x000CF4D0 File Offset: 0x000CD6D0
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this.annotation = annotation;
		}

		// Token: 0x0400110F RID: 4367
		private string ns;

		// Token: 0x04001110 RID: 4368
		private XmlSchemaAnnotation annotation;
	}
}
