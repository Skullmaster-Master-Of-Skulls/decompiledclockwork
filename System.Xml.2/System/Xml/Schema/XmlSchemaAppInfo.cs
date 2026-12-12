using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) <see langword="appinfo" /> element.</summary>
	// Token: 0x02000270 RID: 624
	public class XmlSchemaAppInfo : XmlSchemaObject
	{
		/// <summary>Gets or sets the source of the application information.</summary>
		/// <returns>A Uniform Resource Identifier (URI) reference. The default is <see langword="String.Empty" />.Optional.</returns>
		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06002594 RID: 9620 RVA: 0x000CCFAB File Offset: 0x000CB1AB
		// (set) Token: 0x06002595 RID: 9621 RVA: 0x000CCFB3 File Offset: 0x000CB1B3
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

		/// <summary>Gets or sets an array of <see cref="T:System.Xml.XmlNode" /> objects that represents the <see langword="appinfo" /> child nodes.</summary>
		/// <returns>An array of <see cref="T:System.Xml.XmlNode" /> objects that represents the <see langword="appinfo" /> child nodes.</returns>
		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06002596 RID: 9622 RVA: 0x000CCFBC File Offset: 0x000CB1BC
		// (set) Token: 0x06002597 RID: 9623 RVA: 0x000CCFC4 File Offset: 0x000CB1C4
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

		// Token: 0x04001072 RID: 4210
		private string source;

		// Token: 0x04001073 RID: 4211
		private XmlNode[] markup;
	}
}
