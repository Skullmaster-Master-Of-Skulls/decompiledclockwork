using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>The base class for any element that can contain annotation elements.</summary>
	// Token: 0x0200026C RID: 620
	public class XmlSchemaAnnotated : XmlSchemaObject
	{
		/// <summary>Gets or sets the string id.</summary>
		/// <returns>The string id. The default is <see langword="String.Empty" />.Optional.</returns>
		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06002567 RID: 9575 RVA: 0x000CCC02 File Offset: 0x000CAE02
		// (set) Token: 0x06002568 RID: 9576 RVA: 0x000CCC0A File Offset: 0x000CAE0A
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

		/// <summary>Gets or sets the <see langword="annotation" /> property.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaAnnotation" /> representing the <see langword="annotation" /> property.</returns>
		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06002569 RID: 9577 RVA: 0x000CCC13 File Offset: 0x000CAE13
		// (set) Token: 0x0600256A RID: 9578 RVA: 0x000CCC1B File Offset: 0x000CAE1B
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

		/// <summary>Gets or sets the qualified attributes that do not belong to the current schema's target namespace.</summary>
		/// <returns>An array of qualified <see cref="T:System.Xml.XmlAttribute" /> objects that do not belong to the schema's target namespace.</returns>
		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x0600256B RID: 9579 RVA: 0x000CCC24 File Offset: 0x000CAE24
		// (set) Token: 0x0600256C RID: 9580 RVA: 0x000CCC2C File Offset: 0x000CAE2C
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

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x0600256D RID: 9581 RVA: 0x000CCC35 File Offset: 0x000CAE35
		// (set) Token: 0x0600256E RID: 9582 RVA: 0x000CCC3D File Offset: 0x000CAE3D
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

		// Token: 0x0600256F RID: 9583 RVA: 0x000CCC46 File Offset: 0x000CAE46
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
			this.moreAttributes = moreAttributes;
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x000CCC4F File Offset: 0x000CAE4F
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this.annotation = annotation;
		}

		// Token: 0x04001066 RID: 4198
		private string id;

		// Token: 0x04001067 RID: 4199
		private XmlSchemaAnnotation annotation;

		// Token: 0x04001068 RID: 4200
		private XmlAttribute[] moreAttributes;
	}
}
