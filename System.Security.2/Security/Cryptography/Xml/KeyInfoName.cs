using System;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	/// <summary>Represents a <see langword="&lt;KeyName&gt;" /> subelement of an XMLDSIG or XML Encryption <see langword="&lt;KeyInfo&gt;" /> element.</summary>
	// Token: 0x02000046 RID: 70
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class KeyInfoName : KeyInfoClause
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoName" /> class.</summary>
		// Token: 0x06000230 RID: 560 RVA: 0x00009EE1 File Offset: 0x000080E1
		public KeyInfoName()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoName" /> class by specifying the string identifier that is the value of the <see langword="&lt;KeyName&gt;" /> element.</summary>
		/// <param name="keyName">The string identifier that is the value of the <see langword="&lt;KeyName&gt;" /> element.</param>
		// Token: 0x06000231 RID: 561 RVA: 0x00009EEA File Offset: 0x000080EA
		public KeyInfoName(string keyName)
		{
			this.Value = keyName;
		}

		/// <summary>Gets or sets the string identifier contained within a <see langword="&lt;KeyName&gt;" /> element.</summary>
		/// <returns>The string identifier that is the value of the <see langword="&lt;KeyName&gt;" /> element.</returns>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00009EF9 File Offset: 0x000080F9
		// (set) Token: 0x06000233 RID: 563 RVA: 0x00009F01 File Offset: 0x00008101
		public string Value
		{
			get
			{
				return this.m_keyName;
			}
			set
			{
				this.m_keyName = value;
			}
		}

		/// <summary>Returns an XML representation of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoName" /> object.</summary>
		/// <returns>An XML representation of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoName" /> object.</returns>
		// Token: 0x06000234 RID: 564 RVA: 0x00009F0C File Offset: 0x0000810C
		public override XmlElement GetXml()
		{
			return this.GetXml(new XmlDocument
			{
				PreserveWhitespace = true
			});
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00009F30 File Offset: 0x00008130
		internal override XmlElement GetXml(XmlDocument xmlDocument)
		{
			XmlElement xmlElement = xmlDocument.CreateElement("KeyName", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement.AppendChild(xmlDocument.CreateTextNode(this.m_keyName));
			return xmlElement;
		}

		/// <summary>Parses the input <see cref="T:System.Xml.XmlElement" /> object and configures the internal state of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoName" /> object to match.</summary>
		/// <param name="value">The <see cref="T:System.Xml.XmlElement" /> object that specifies the state of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoName" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="value" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06000236 RID: 566 RVA: 0x00009F64 File Offset: 0x00008164
		public override void LoadXml(XmlElement value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.m_keyName = value.InnerText.Trim();
		}

		// Token: 0x040003E8 RID: 1000
		private string m_keyName;
	}
}
