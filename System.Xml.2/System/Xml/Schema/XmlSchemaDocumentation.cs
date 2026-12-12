using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="documentation" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class specifies information to be read or used by humans within an <see langword="annotation" />.</summary>
	// Token: 0x02000282 RID: 642
	public class XmlSchemaDocumentation : XmlSchemaObject
	{
		/// <summary>Gets or sets the Uniform Resource Identifier (URI) source of the information.</summary>
		/// <returns>A URI reference. The default is <see langword="String.Empty" />.Optional.</returns>
		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06002667 RID: 9831 RVA: 0x000CE990 File Offset: 0x000CCB90
		// (set) Token: 0x06002668 RID: 9832 RVA: 0x000CE998 File Offset: 0x000CCB98
		[XmlAttribute("source", DataType = "anyURI")]
		public string Source
		{
			get
			{
				return this.source;
			}
			set
			{
				this.source = value;
			}
		}

		/// <summary>Gets or sets the <see langword="xml:lang" /> attribute. This serves as an indicator of the language used in the contents.</summary>
		/// <returns>The <see langword="xml:lang" /> attribute.Optional.</returns>
		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06002669 RID: 9833 RVA: 0x000CE9A1 File Offset: 0x000CCBA1
		// (set) Token: 0x0600266A RID: 9834 RVA: 0x000CE9A9 File Offset: 0x000CCBA9
		[XmlAttribute("xml:lang")]
		public string Language
		{
			get
			{
				return this.language;
			}
			set
			{
				this.language = (string)XmlSchemaDocumentation.languageType.Datatype.ParseValue(value, null, null);
			}
		}

		/// <summary>Gets or sets an array of <see langword="XmlNodes" /> that represents the documentation child nodes.</summary>
		/// <returns>The array that represents the documentation child nodes.</returns>
		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x0600266B RID: 9835 RVA: 0x000CE9C8 File Offset: 0x000CCBC8
		// (set) Token: 0x0600266C RID: 9836 RVA: 0x000CE9D0 File Offset: 0x000CCBD0
		[XmlText]
		[XmlAnyElement]
		public XmlNode[] Markup
		{
			get
			{
				return this.markup;
			}
			set
			{
				this.markup = value;
			}
		}

		// Token: 0x040010C4 RID: 4292
		private string source;

		// Token: 0x040010C5 RID: 4293
		private string language;

		// Token: 0x040010C6 RID: 4294
		private XmlNode[] markup;

		// Token: 0x040010C7 RID: 4295
		private static XmlSchemaSimpleType languageType = DatatypeImplementation.GetSimpleTypeFromXsdType(new XmlQualifiedName("language", "http://www.w3.org/2001/XMLSchema"));
	}
}
