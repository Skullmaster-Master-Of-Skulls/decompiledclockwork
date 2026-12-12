using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Web.Services.Configuration;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Discovery
{
	/// <summary>Represents a discovery document. This class cannot be inherited.</summary>
	// Token: 0x020000AC RID: 172
	[XmlRoot("discovery", Namespace = "http://schemas.xmlsoap.org/disco/")]
	public sealed class DiscoveryDocument
	{
		/// <summary>A list of references contained within the discovery document.</summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> containing the references within the discovery document.</returns>
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x000335D5 File Offset: 0x000317D5
		[XmlIgnore]
		public IList References
		{
			get
			{
				return this.references;
			}
		}

		/// <summary>Reads and returns a <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> from the passed <see cref="T:System.IO.Stream" />.</summary>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> from which to read the <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" />. </param>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> containing the contents of a discovery document from the passed <see cref="T:System.IO.Stream" />.</returns>
		// Token: 0x06000621 RID: 1569 RVA: 0x000335E0 File Offset: 0x000317E0
		public static DiscoveryDocument Read(Stream stream)
		{
			return DiscoveryDocument.Read(new XmlTextReader(stream)
			{
				WhitespaceHandling = WhitespaceHandling.Significant,
				XmlResolver = null,
				DtdProcessing = DtdProcessing.Prohibit
			});
		}

		/// <summary>Reads and returns a <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> from the passed <see cref="T:System.IO.TextReader" />.</summary>
		/// <param name="reader">The <see cref="T:System.IO.TextReader" /> from which to read the <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" />. </param>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> containing the contents of a discovery document from the passed <see cref="T:System.IO.TextReader" />.</returns>
		// Token: 0x06000622 RID: 1570 RVA: 0x00033610 File Offset: 0x00031810
		public static DiscoveryDocument Read(TextReader reader)
		{
			return DiscoveryDocument.Read(new XmlTextReader(reader)
			{
				WhitespaceHandling = WhitespaceHandling.Significant,
				XmlResolver = null,
				DtdProcessing = DtdProcessing.Prohibit
			});
		}

		/// <summary>Reads and returns a <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> from the passed <see cref="T:System.Xml.XmlReader" />.</summary>
		/// <param name="xmlReader">The <see cref="T:System.Xml.XmlReader" /> from which to read the <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" />. </param>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> containing the contents of a discovery document from the passed <see cref="T:System.Xml.XmlReader" />.</returns>
		// Token: 0x06000623 RID: 1571 RVA: 0x0003363F File Offset: 0x0003183F
		public static DiscoveryDocument Read(XmlReader xmlReader)
		{
			return (DiscoveryDocument)WebServicesSection.Current.DiscoveryDocumentSerializer.Deserialize(xmlReader);
		}

		/// <summary>Returns a value indicating whether the passed <see cref="T:System.Xml.XmlReader" /> can be deserialized into a <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" />.</summary>
		/// <param name="xmlReader">The <see cref="T:System.Xml.XmlReader" /> that is tested whether it can be deserialized into a <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" />. </param>
		/// <returns>
		///     <see langword="true" /> if <see cref="T:System.Xml.XmlReader" /> can be deserialized into a <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000624 RID: 1572 RVA: 0x00033656 File Offset: 0x00031856
		public static bool CanRead(XmlReader xmlReader)
		{
			return WebServicesSection.Current.DiscoveryDocumentSerializer.CanDeserialize(xmlReader);
		}

		/// <summary>Writes this <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> into the passed <see cref="T:System.IO.TextWriter" />.</summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> into which this <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> is written. </param>
		// Token: 0x06000625 RID: 1573 RVA: 0x00033668 File Offset: 0x00031868
		public void Write(TextWriter writer)
		{
			this.Write(new XmlTextWriter(writer)
			{
				Formatting = Formatting.Indented,
				Indentation = 2
			});
		}

		/// <summary>Writes this <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> into the passed <see cref="T:System.IO.Stream" />.</summary>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> into which this <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> is written. </param>
		// Token: 0x06000626 RID: 1574 RVA: 0x00033694 File Offset: 0x00031894
		public void Write(Stream stream)
		{
			TextWriter textWriter = new StreamWriter(stream, new UTF8Encoding(false));
			this.Write(textWriter);
		}

		/// <summary>Writes this <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> into the passed <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> into which this <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> is written. </param>
		// Token: 0x06000627 RID: 1575 RVA: 0x000336B8 File Offset: 0x000318B8
		public void Write(XmlWriter writer)
		{
			XmlSerializer discoveryDocumentSerializer = WebServicesSection.Current.DiscoveryDocumentSerializer;
			XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
			discoveryDocumentSerializer.Serialize(writer, this, xmlSerializerNamespaces);
		}

		/// <summary>Namespace of the discovery XML element of a discovery document.</summary>
		// Token: 0x04000474 RID: 1140
		public const string Namespace = "http://schemas.xmlsoap.org/disco/";

		// Token: 0x04000475 RID: 1141
		private ArrayList references = new ArrayList();
	}
}
