using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) <see langword="selector" /> element.</summary>
	// Token: 0x0200029A RID: 666
	public class XmlSchemaXPath : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the attribute for the XPath expression.</summary>
		/// <returns>The string attribute value for the XPath expression.</returns>
		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06002706 RID: 9990 RVA: 0x000CF442 File Offset: 0x000CD642
		// (set) Token: 0x06002707 RID: 9991 RVA: 0x000CF44A File Offset: 0x000CD64A
		[XmlAttribute("xpath")]
		[DefaultValue("")]
		public string XPath
		{
			get
			{
				return this.xpath;
			}
			set
			{
				this.xpath = value;
			}
		}

		// Token: 0x0400110D RID: 4365
		private string xpath;
	}
}
