using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.Services.Configuration;
using System.Web.Services.Diagnostics;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Discovery
{
	/// <summary>Represents a reference to a discovery document. This class cannot be inherited.</summary>
	// Token: 0x020000AF RID: 175
	[XmlRoot("discoveryRef", Namespace = "http://schemas.xmlsoap.org/disco/")]
	public sealed class DiscoveryDocumentReference : DiscoveryReference
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Discovery.DiscoveryDocumentReference" /> class.</summary>
		// Token: 0x06000631 RID: 1585 RVA: 0x00031F18 File Offset: 0x00030118
		public DiscoveryDocumentReference()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Discovery.DiscoveryDocumentReference" /> class, setting the <see cref="P:System.Web.Services.Discovery.DiscoveryDocumentReference.Ref" /> property to the value of <paramref name="href" />.</summary>
		/// <param name="href">Reference to a discovery document. The <see cref="P:System.Web.Services.Discovery.DiscoveryDocumentReference.Ref" /> property is set to the value of <paramref name="href" />. </param>
		// Token: 0x06000632 RID: 1586 RVA: 0x00033729 File Offset: 0x00031929
		public DiscoveryDocumentReference(string href)
		{
			this.Ref = href;
		}

		/// <summary>Gets or sets the reference to a discovery document.</summary>
		/// <returns>Reference to a discovery document.</returns>
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x00033738 File Offset: 0x00031938
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x0003374E File Offset: 0x0003194E
		[XmlAttribute("ref")]
		public string Ref
		{
			get
			{
				if (this.reference != null)
				{
					return this.reference;
				}
				return "";
			}
			set
			{
				this.reference = value;
			}
		}

		/// <summary>Gets the name of the default file to use when saving the referenced discovery document.</summary>
		/// <returns>Name of the default file to use when saving the referenced document to a file.</returns>
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x00033758 File Offset: 0x00031958
		[XmlIgnore]
		public override string DefaultFilename
		{
			get
			{
				string text = DiscoveryReference.FilenameFromUrl(this.Url);
				return Path.ChangeExtension(text, ".disco");
			}
		}

		/// <summary>Gets the contents of the referenced discovery document as a <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> object.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> representing the contents of the referenced discovery document.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///         <see cref="P:System.Web.Services.Discovery.DiscoveryReference.ClientProtocol" /> property is <see langword="null" />.-or- An error occurred during the download or resolution of the XSD schema using <see cref="P:System.Web.Services.Discovery.DiscoveryReference.ClientProtocol" />. </exception>
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x0003377C File Offset: 0x0003197C
		[XmlIgnore]
		public DiscoveryDocument Document
		{
			get
			{
				if (base.ClientProtocol == null)
				{
					throw new InvalidOperationException(Res.GetString("WebMissingClientProtocol"));
				}
				object obj = base.ClientProtocol.Documents[this.Url];
				if (obj == null)
				{
					base.Resolve();
					obj = base.ClientProtocol.Documents[this.Url];
				}
				DiscoveryDocument discoveryDocument = obj as DiscoveryDocument;
				if (discoveryDocument == null)
				{
					throw new InvalidOperationException(Res.GetString("WebInvalidDocType", new object[]
					{
						typeof(DiscoveryDocument).FullName,
						(obj == null) ? string.Empty : obj.GetType().FullName,
						this.Url
					}));
				}
				return discoveryDocument;
			}
		}

		/// <summary>Writes the passed <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> into the passed <see cref="T:System.IO.Stream" />.</summary>
		/// <param name="document">The <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> to write into <paramref name="stream" />. </param>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> into which the serialized discovery document is written. </param>
		// Token: 0x06000637 RID: 1591 RVA: 0x0003382C File Offset: 0x00031A2C
		public override void WriteDocument(object document, Stream stream)
		{
			WebServicesSection.Current.DiscoveryDocumentSerializer.Serialize(new StreamWriter(stream, new UTF8Encoding(false)), document);
		}

		/// <summary>Reads and returns the discovery document from the passed <see cref="T:System.IO.Stream" />.</summary>
		/// <param name="stream">
		///       <see cref="T:System.IO.Stream" /> containing the discovery document. </param>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> containing the contents of the referenced discovery document.</returns>
		// Token: 0x06000638 RID: 1592 RVA: 0x0003384A File Offset: 0x00031A4A
		public override object ReadDocument(Stream stream)
		{
			return WebServicesSection.Current.DiscoveryDocumentSerializer.Deserialize(stream);
		}

		/// <summary>Gets or sets the URL of the referenced discovery document.</summary>
		/// <returns>The URL of the referenced discovery document.</returns>
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0003385C File Offset: 0x00031A5C
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x00033864 File Offset: 0x00031A64
		[XmlIgnore]
		public override string Url
		{
			get
			{
				return this.Ref;
			}
			set
			{
				this.Ref = value;
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00033870 File Offset: 0x00031A70
		private static DiscoveryDocument GetDocumentNoParse(ref string url, DiscoveryClientProtocol client)
		{
			DiscoveryDocument discoveryDocument = (DiscoveryDocument)client.Documents[url];
			if (discoveryDocument != null)
			{
				return discoveryDocument;
			}
			string text = null;
			Stream stream = client.Download(ref url, ref text);
			DiscoveryDocument discoveryDocument2;
			try
			{
				XmlTextReader xmlTextReader = new XmlTextReader(new StreamReader(stream, RequestResponseUtils.GetEncoding(text)));
				xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
				xmlTextReader.XmlResolver = null;
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				if (!DiscoveryDocument.CanRead(xmlTextReader))
				{
					ArgumentException ex = new ArgumentException(Res.GetString("WebInvalidFormat"));
					throw new InvalidOperationException(Res.GetString("WebMissingDocument", new object[] { url }), ex);
				}
				discoveryDocument2 = DiscoveryDocument.Read(xmlTextReader);
			}
			finally
			{
				stream.Close();
			}
			return discoveryDocument2;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00033924 File Offset: 0x00031B24
		protected internal override void Resolve(string contentType, Stream stream)
		{
			DiscoveryDocument discoveryDocument = null;
			if (ContentType.IsHtml(contentType))
			{
				string text = LinkGrep.SearchForLink(stream);
				if (text == null)
				{
					throw new InvalidContentTypeException(Res.GetString("WebInvalidContentType", new object[] { contentType }), contentType);
				}
				string text2 = DiscoveryReference.UriToString(this.Url, text);
				discoveryDocument = DiscoveryDocumentReference.GetDocumentNoParse(ref text2, base.ClientProtocol);
				this.Url = text2;
			}
			if (discoveryDocument == null)
			{
				XmlTextReader xmlTextReader = new XmlTextReader(new StreamReader(stream, RequestResponseUtils.GetEncoding(contentType)));
				xmlTextReader.XmlResolver = null;
				xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				if (DiscoveryDocument.CanRead(xmlTextReader))
				{
					discoveryDocument = DiscoveryDocument.Read(xmlTextReader);
				}
				else
				{
					stream.Position = 0L;
					XmlTextReader xmlTextReader2 = new XmlTextReader(new StreamReader(stream, RequestResponseUtils.GetEncoding(contentType)));
					xmlTextReader2.XmlResolver = null;
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					while (xmlTextReader2.NodeType != XmlNodeType.Element)
					{
						if (xmlTextReader2.NodeType == XmlNodeType.ProcessingInstruction)
						{
							StringBuilder stringBuilder = new StringBuilder("<pi ");
							stringBuilder.Append(xmlTextReader2.Value);
							stringBuilder.Append("/>");
							XmlTextReader xmlTextReader3 = new XmlTextReader(new StringReader(stringBuilder.ToString()));
							xmlTextReader3.XmlResolver = null;
							xmlTextReader3.DtdProcessing = DtdProcessing.Prohibit;
							xmlTextReader3.Read();
							string text3 = xmlTextReader3["type"];
							string text4 = xmlTextReader3["alternate"];
							string text5 = xmlTextReader3["href"];
							if (text3 != null && ContentType.MatchesBase(text3, "text/xml") && text4 != null && string.Compare(text4, "yes", StringComparison.OrdinalIgnoreCase) == 0 && text5 != null)
							{
								string text6 = DiscoveryReference.UriToString(this.Url, text5);
								discoveryDocument = DiscoveryDocumentReference.GetDocumentNoParse(ref text6, base.ClientProtocol);
								this.Url = text6;
								break;
							}
						}
						xmlTextReader2.Read();
					}
				}
			}
			if (discoveryDocument == null)
			{
				Exception ex;
				if (ContentType.IsXml(contentType))
				{
					ex = new ArgumentException(Res.GetString("WebInvalidFormat"));
				}
				else
				{
					ex = new InvalidContentTypeException(Res.GetString("WebInvalidContentType", new object[] { contentType }), contentType);
				}
				throw new InvalidOperationException(Res.GetString("WebMissingDocument", new object[] { this.Url }), ex);
			}
			base.ClientProtocol.References[this.Url] = this;
			base.ClientProtocol.Documents[this.Url] = discoveryDocument;
			foreach (object obj in discoveryDocument.References)
			{
				if (obj is DiscoveryReference)
				{
					DiscoveryReference discoveryReference = (DiscoveryReference)obj;
					if (discoveryReference.Url.Length == 0)
					{
						throw new InvalidOperationException(Res.GetString("WebEmptyRef", new object[]
						{
							discoveryReference.GetType().FullName,
							this.Url
						}));
					}
					discoveryReference.Url = DiscoveryReference.UriToString(this.Url, discoveryReference.Url);
					ContractReference contractReference = discoveryReference as ContractReference;
					if (contractReference != null && contractReference.DocRef != null)
					{
						contractReference.DocRef = DiscoveryReference.UriToString(this.Url, contractReference.DocRef);
					}
					discoveryReference.ClientProtocol = base.ClientProtocol;
					base.ClientProtocol.References[discoveryReference.Url] = discoveryReference;
				}
				else
				{
					base.ClientProtocol.AdditionalInformation.Add(obj);
				}
			}
		}

		/// <summary>Verifies that all referenced documents within the discovery document are valid.</summary>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.Services.Discovery.DiscoveryReference.ClientProtocol" /> property is <see langword="null" />.-or- The discovery document could not be downloaded and verified successfully. </exception>
		// Token: 0x0600063D RID: 1597 RVA: 0x00033C90 File Offset: 0x00031E90
		public void ResolveAll()
		{
			this.ResolveAll(true);
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00033C9C File Offset: 0x00031E9C
		internal void ResolveAll(bool throwOnError)
		{
			try
			{
				base.Resolve();
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (throwOnError)
				{
					throw;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Warning, this, "ResolveAll", ex);
				}
				return;
			}
			foreach (object obj in this.Document.References)
			{
				DiscoveryDocumentReference discoveryDocumentReference = obj as DiscoveryDocumentReference;
				if (discoveryDocumentReference != null && base.ClientProtocol.Documents[discoveryDocumentReference.Url] == null)
				{
					discoveryDocumentReference.ClientProtocol = base.ClientProtocol;
					discoveryDocumentReference.ResolveAll(throwOnError);
				}
			}
		}

		// Token: 0x04000476 RID: 1142
		private string reference;
	}
}
