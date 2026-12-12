using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents the abstract base class from which several classes in the <see cref="N:System.Web.Services.Description" /> namespace are derived.</summary>
	// Token: 0x02000053 RID: 83
	public abstract class DocumentableItem
	{
		/// <summary>Gets or sets the text documentation for the instance of the <see cref="T:System.Web.Services.Description.DocumentableItem" />.</summary>
		/// <returns>A string that represents the documentation for the <see cref="T:System.Web.Services.Description.DocumentableItem" />.</returns>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000283 RID: 643 RVA: 0x0000A8A1 File Offset: 0x00008AA1
		// (set) Token: 0x06000284 RID: 644 RVA: 0x0000A8CC File Offset: 0x00008ACC
		[XmlIgnore]
		public string Documentation
		{
			get
			{
				if (this.documentation != null)
				{
					return this.documentation;
				}
				if (this.documentationElement == null)
				{
					return string.Empty;
				}
				return this.documentationElement.InnerXml;
			}
			set
			{
				this.documentation = value;
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
				xmlTextWriter.WriteElementString("wsdl", "documentation", "http://schemas.xmlsoap.org/wsdl/", value);
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringWriter.ToString())))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Ignore;
					this.Parent.Load(xmlTextReader);
				}
				this.documentationElement = this.parent.DocumentElement;
				xmlTextWriter.Close();
			}
		}

		/// <summary>Gets or sets the documentation element for the <see cref="T:System.Web.Services.Description.DocumentableItem" />.</summary>
		/// <returns>A <see cref="T:System.Xml.XmlElement" /> that represents the documentation for the <see cref="T:System.Web.Services.Description.DocumentableItem" />.</returns>
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000A960 File Offset: 0x00008B60
		// (set) Token: 0x06000286 RID: 646 RVA: 0x0000A968 File Offset: 0x00008B68
		[XmlAnyElement("documentation", Namespace = "http://schemas.xmlsoap.org/wsdl/")]
		[ComVisible(false)]
		public XmlElement DocumentationElement
		{
			get
			{
				return this.documentationElement;
			}
			set
			{
				this.documentationElement = value;
				this.documentation = null;
			}
		}

		/// <summary>Gets or sets an array of type <see cref="T:System.Xml.XmlAttribute" /> that represents attribute extensions of WSDL to comply with Web Services Interoperability (WS-I) Basic Profile 1.1.</summary>
		/// <returns>An array of type <see cref="T:System.Xml.XmlAttribute" /> that represents attribute extensions of WSDL to comply with Web Services Interoperability (WS-I) Basic Profile 1.1.</returns>
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0000A978 File Offset: 0x00008B78
		// (set) Token: 0x06000288 RID: 648 RVA: 0x0000A980 File Offset: 0x00008B80
		[XmlAnyAttribute]
		public XmlAttribute[] ExtensibleAttributes
		{
			get
			{
				return this.anyAttribute;
			}
			set
			{
				this.anyAttribute = value;
			}
		}

		/// <summary>Gets or sets the dictionary of namespace prefixes and namespaces used to preserve namespace prefixes and namespaces when a <see cref="T:System.Web.Services.Description.ServiceDescription" /> object is constructed.</summary>
		/// <returns>A <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> dictionary containing prefix/namespace pairs.</returns>
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000A989 File Offset: 0x00008B89
		// (set) Token: 0x0600028A RID: 650 RVA: 0x0000A9A4 File Offset: 0x00008BA4
		[XmlNamespaceDeclarations]
		public XmlSerializerNamespaces Namespaces
		{
			get
			{
				if (this.namespaces == null)
				{
					this.namespaces = new XmlSerializerNamespaces();
				}
				return this.namespaces;
			}
			set
			{
				this.namespaces = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.DocumentableItem" />.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.DocumentableItem" />.</returns>
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600028B RID: 651
		[XmlIgnore]
		public abstract ServiceDescriptionFormatExtensionCollection Extensions { get; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0000A9AD File Offset: 0x00008BAD
		internal XmlDocument Parent
		{
			get
			{
				if (this.parent == null)
				{
					this.parent = new XmlDocument();
				}
				return this.parent;
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000A9C8 File Offset: 0x00008BC8
		internal XmlElement GetDocumentationElement()
		{
			if (this.documentationElement == null)
			{
				this.documentationElement = this.Parent.CreateElement("wsdl", "documentation", "http://schemas.xmlsoap.org/wsdl/");
				this.Parent.InsertBefore(this.documentationElement, null);
			}
			return this.documentationElement;
		}

		// Token: 0x040002B6 RID: 694
		private XmlDocument parent;

		// Token: 0x040002B7 RID: 695
		private string documentation;

		// Token: 0x040002B8 RID: 696
		private XmlElement documentationElement;

		// Token: 0x040002B9 RID: 697
		private XmlAttribute[] anyAttribute;

		// Token: 0x040002BA RID: 698
		private XmlSerializerNamespaces namespaces;
	}
}
