using System;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	/// <summary>Handles <see cref="T:System.Security.Cryptography.Xml.KeyInfo" /> subelements that do not have specific implementations or handlers registered on the machine.</summary>
	// Token: 0x0200004D RID: 77
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class KeyInfoNode : KeyInfoClause
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoNode" /> class.</summary>
		// Token: 0x0600026F RID: 623 RVA: 0x0000A2F3 File Offset: 0x000084F3
		public KeyInfoNode()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoNode" /> class with content taken from the specified <see cref="T:System.Xml.XmlElement" />.</summary>
		/// <param name="node">An XML element from which to take the content used to create the new instance of <see cref="T:System.Security.Cryptography.Xml.KeyInfoNode" />.</param>
		// Token: 0x06000270 RID: 624 RVA: 0x0000ADAC File Offset: 0x00008FAC
		public KeyInfoNode(XmlElement node)
		{
			this.m_node = node;
		}

		/// <summary>Gets or sets the XML content of the current <see cref="T:System.Security.Cryptography.Xml.KeyInfoNode" />.</summary>
		/// <returns>The XML content of the current <see cref="T:System.Security.Cryptography.Xml.KeyInfoNode" />.</returns>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000ADBB File Offset: 0x00008FBB
		// (set) Token: 0x06000272 RID: 626 RVA: 0x0000ADC3 File Offset: 0x00008FC3
		public XmlElement Value
		{
			get
			{
				return this.m_node;
			}
			set
			{
				this.m_node = value;
			}
		}

		/// <summary>Returns an XML representation of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoNode" />.</summary>
		/// <returns>An XML representation of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoNode" />.</returns>
		// Token: 0x06000273 RID: 627 RVA: 0x0000ADCC File Offset: 0x00008FCC
		public override XmlElement GetXml()
		{
			return this.GetXml(new XmlDocument
			{
				PreserveWhitespace = true
			});
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000ADED File Offset: 0x00008FED
		internal override XmlElement GetXml(XmlDocument xmlDocument)
		{
			return xmlDocument.ImportNode(this.m_node, true) as XmlElement;
		}

		/// <summary>Parses the input <see cref="T:System.Xml.XmlElement" /> and configures the internal state of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoNode" /> to match.</summary>
		/// <param name="value">The <see cref="T:System.Xml.XmlElement" /> that specifies the state of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoNode" />.</param>
		// Token: 0x06000275 RID: 629 RVA: 0x0000ADC3 File Offset: 0x00008FC3
		public override void LoadXml(XmlElement value)
		{
			this.m_node = value;
		}

		// Token: 0x040003F5 RID: 1013
		private XmlElement m_node;
	}
}
