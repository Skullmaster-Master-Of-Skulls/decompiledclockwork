using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="include" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class is used to include declarations and definitions from an external schema. The included declarations and definitions are then available for processing in the containing schema.</summary>
	// Token: 0x0200029F RID: 671
	public class XmlSchemaInclude : XmlSchemaExternal
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaInclude" /> class.</summary>
		// Token: 0x06002714 RID: 10004 RVA: 0x000CF4D9 File Offset: 0x000CD6D9
		public XmlSchemaInclude()
		{
			base.Compositor = Compositor.Include;
		}

		/// <summary>Gets or sets the <see langword="annotation" /> property.</summary>
		/// <returns>The annotation.</returns>
		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06002715 RID: 10005 RVA: 0x000CF4E8 File Offset: 0x000CD6E8
		// (set) Token: 0x06002716 RID: 10006 RVA: 0x000CF4F0 File Offset: 0x000CD6F0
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

		// Token: 0x06002717 RID: 10007 RVA: 0x000CF4F9 File Offset: 0x000CD6F9
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this.annotation = annotation;
		}

		// Token: 0x04001111 RID: 4369
		private XmlSchemaAnnotation annotation;
	}
}
