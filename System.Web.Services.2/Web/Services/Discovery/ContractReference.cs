using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.Services.Description;
using System.Web.Services.Diagnostics;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Web.Services.Discovery
{
	/// <summary>Represents a reference in a discovery document to a service description.</summary>
	// Token: 0x020000A5 RID: 165
	[XmlRoot("contractRef", Namespace = "http://schemas.xmlsoap.org/disco/scl/")]
	public class ContractReference : DiscoveryReference
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Discovery.ContractReference" /> class using default values.</summary>
		// Token: 0x060005D9 RID: 1497 RVA: 0x00031F18 File Offset: 0x00030118
		public ContractReference()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Discovery.ContractReference" /> class using the supplied reference to a Service Description.</summary>
		/// <param name="href">The URL for a Sevice Descritpion. Initializes the <see cref="P:System.Web.Services.Discovery.ContractReference.Ref" /> property value. </param>
		// Token: 0x060005DA RID: 1498 RVA: 0x00031F20 File Offset: 0x00030120
		public ContractReference(string href)
		{
			this.Ref = href;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Discovery.ContractReference" /> class using the supplied references to a service description and a XML Web service implementing the service description.</summary>
		/// <param name="href">The URL for a service description. Initializes the <see cref="P:System.Web.Services.Discovery.ContractReference.Ref" /> property value. </param>
		/// <param name="docRef">The URL for a XML Web service implementing the service description at <paramref name="href" />. Initializes the <see cref="P:System.Web.Services.Discovery.ContractReference.DocRef" /> property value. </param>
		// Token: 0x060005DB RID: 1499 RVA: 0x00031F2F File Offset: 0x0003012F
		public ContractReference(string href, string docRef)
		{
			this.Ref = href;
			this.DocRef = docRef;
		}

		/// <summary>Gets or sets the URL to the referenced service description.</summary>
		/// <returns>The URL to the referenced service description.</returns>
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x00031F45 File Offset: 0x00030145
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x00031F4D File Offset: 0x0003014D
		[XmlAttribute("ref")]
		public string Ref
		{
			get
			{
				return this.reference;
			}
			set
			{
				this.reference = value;
			}
		}

		/// <summary>Gets and sets the URL for a XML Web service implementing the service description referenced in the <see cref="P:System.Web.Services.Discovery.ContractReference.Ref" /> property.</summary>
		/// <returns>The URL for a XML Web service implementing the Service Description referenced in the <see cref="P:System.Web.Services.Discovery.ContractReference.Ref" /> property.</returns>
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x00031F56 File Offset: 0x00030156
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x00031F5E File Offset: 0x0003015E
		[XmlAttribute("docRef")]
		public string DocRef
		{
			get
			{
				return this.docRef;
			}
			set
			{
				this.docRef = value;
			}
		}

		/// <summary>Gets or sets the URL for the referenced Service Description.</summary>
		/// <returns>The URL for the referenced service description.</returns>
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x00031F67 File Offset: 0x00030167
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x00031F6F File Offset: 0x0003016F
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

		// Token: 0x060005E2 RID: 1506 RVA: 0x00031F78 File Offset: 0x00030178
		internal override void LoadExternals(Hashtable loadedExternals)
		{
			ServiceDescription serviceDescription = null;
			try
			{
				serviceDescription = this.Contract;
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				base.ClientProtocol.Errors[this.Url] = ex;
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Warning, this, "LoadExternals", ex);
				}
			}
			if (serviceDescription != null)
			{
				foreach (object obj in this.Contract.Types.Schemas)
				{
					XmlSchema xmlSchema = (XmlSchema)obj;
					SchemaReference.LoadExternals(xmlSchema, this.Url, base.ClientProtocol, loadedExternals);
				}
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Services.Description.ServiceDescription" /> object representing the service description.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.ServiceDescription" /> object representing the service description.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///         <see cref="P:System.Web.Services.Discovery.DiscoveryReference.ClientProtocol" /> property is <see langword="null" />. </exception>
		/// <exception cref="T:System.Exception">The <see cref="P:System.Web.Services.Discovery.DiscoveryClientProtocol.Documents" /> property of <see cref="P:System.Web.Services.Discovery.DiscoveryReference.ClientProtocol" /> does not contain a discovery document with an URL of <see cref="P:System.Web.Services.Discovery.ContractReference.Url" />. </exception>
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00032050 File Offset: 0x00030250
		[XmlIgnore]
		public ServiceDescription Contract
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
				ServiceDescription serviceDescription = obj as ServiceDescription;
				if (serviceDescription == null)
				{
					throw new InvalidOperationException(Res.GetString("WebInvalidDocType", new object[]
					{
						typeof(ServiceDescription).FullName,
						(obj == null) ? string.Empty : obj.GetType().FullName,
						this.Url
					}));
				}
				return serviceDescription;
			}
		}

		/// <summary>Gets the name of the file to use by default when saving the referenced service description.</summary>
		/// <returns>Name of the default file to use when saving the referenced service description to a file.</returns>
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x00032100 File Offset: 0x00030300
		[XmlIgnore]
		public override string DefaultFilename
		{
			get
			{
				string text = DiscoveryReference.MakeValidFilename(this.Contract.Name);
				if (text == null || text.Length == 0)
				{
					text = DiscoveryReference.FilenameFromUrl(this.Url);
				}
				return Path.ChangeExtension(text, ".wsdl");
			}
		}

		/// <summary>Writes the passed-in service description into the passed-in <see cref="T:System.IO.Stream" />.</summary>
		/// <param name="document">The <see cref="T:System.Web.Services.Description.ServiceDescription" /> to write into <paramref name="stream" />. </param>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> into which the serialized <see cref="T:System.Web.Services.Description.ServiceDescription" /> is written. </param>
		// Token: 0x060005E5 RID: 1509 RVA: 0x00032140 File Offset: 0x00030340
		public override void WriteDocument(object document, Stream stream)
		{
			((ServiceDescription)document).Write(new StreamWriter(stream, new UTF8Encoding(false)));
		}

		/// <summary>Reads the service description from the passed <see cref="T:System.IO.Stream" /> and returns the service description.</summary>
		/// <param name="stream">
		///       <see cref="T:System.IO.Stream" /> containing the service description. </param>
		/// <returns>A <see cref="T:System.Web.Services.Description.ServiceDescription" /> containing the contents of the referenced service description.</returns>
		// Token: 0x060005E6 RID: 1510 RVA: 0x00032159 File Offset: 0x00030359
		public override object ReadDocument(Stream stream)
		{
			return ServiceDescription.Read(stream, true);
		}

		/// <summary>Resolves whether the the referenced document is valid.</summary>
		/// <param name="contentType">The MIME content type of <paramref name="stream" />. </param>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> containing the referenced document. </param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.Services.Discovery.DiscoveryReference.ClientProtocol" /> property is <see langword="null" />.-or- The service description could not be downloaded and verified successfully. </exception>
		// Token: 0x060005E7 RID: 1511 RVA: 0x00032164 File Offset: 0x00030364
		protected internal override void Resolve(string contentType, Stream stream)
		{
			if (ContentType.IsHtml(contentType))
			{
				throw new InvalidContentTypeException(Res.GetString("WebInvalidContentType", new object[] { contentType }), contentType);
			}
			ServiceDescription serviceDescription = base.ClientProtocol.Documents[this.Url] as ServiceDescription;
			if (serviceDescription == null)
			{
				serviceDescription = ServiceDescription.Read(stream, true);
				serviceDescription.RetrievalUrl = this.Url;
				base.ClientProtocol.Documents[this.Url] = serviceDescription;
			}
			base.ClientProtocol.References[this.Url] = this;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in serviceDescription.Imports)
			{
				Import import = (Import)obj;
				if (import.Location != null)
				{
					arrayList.Add(import.Location);
				}
			}
			foreach (object obj2 in serviceDescription.Types.Schemas)
			{
				XmlSchema xmlSchema = (XmlSchema)obj2;
				foreach (XmlSchemaObject xmlSchemaObject in xmlSchema.Includes)
				{
					XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)xmlSchemaObject;
					if (xmlSchemaExternal.SchemaLocation != null && xmlSchemaExternal.SchemaLocation.Length > 0)
					{
						arrayList.Add(xmlSchemaExternal.SchemaLocation);
					}
				}
			}
			foreach (object obj3 in arrayList)
			{
				string text = (string)obj3;
				string text2 = DiscoveryReference.UriToString(this.Url, text);
				if (base.ClientProtocol.Documents[text2] == null)
				{
					string text3 = text2;
					try
					{
						stream = base.ClientProtocol.Download(ref text2, ref contentType);
						try
						{
							if (base.ClientProtocol.Documents[text2] == null)
							{
								XmlTextReader xmlTextReader = new XmlTextReader(new StreamReader(stream, RequestResponseUtils.GetEncoding(contentType)));
								xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
								xmlTextReader.XmlResolver = null;
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								if (ServiceDescription.CanRead(xmlTextReader))
								{
									ServiceDescription serviceDescription2 = ServiceDescription.Read(xmlTextReader, true);
									serviceDescription2.RetrievalUrl = text2;
									base.ClientProtocol.Documents[text2] = serviceDescription2;
									ContractReference contractReference = new ContractReference(text2, null);
									contractReference.ClientProtocol = base.ClientProtocol;
									try
									{
										contractReference.Resolve(contentType, stream);
										continue;
									}
									catch (Exception ex)
									{
										if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
										{
											throw;
										}
										contractReference.Url = text3;
										if (Tracing.On)
										{
											Tracing.ExceptionCatch(TraceEventType.Warning, this, "Resolve", ex);
										}
										continue;
									}
								}
								if (xmlTextReader.IsStartElement("schema", "http://www.w3.org/2001/XMLSchema"))
								{
									base.ClientProtocol.Documents[text2] = XmlSchema.Read(xmlTextReader, null);
									SchemaReference schemaReference = new SchemaReference(text2);
									schemaReference.ClientProtocol = base.ClientProtocol;
									try
									{
										schemaReference.Resolve(contentType, stream);
									}
									catch (Exception ex2)
									{
										if (ex2 is ThreadAbortException || ex2 is StackOverflowException || ex2 is OutOfMemoryException)
										{
											throw;
										}
										schemaReference.Url = text3;
										if (Tracing.On)
										{
											Tracing.ExceptionCatch(TraceEventType.Warning, this, "Resolve", ex2);
										}
									}
								}
							}
						}
						finally
						{
							stream.Close();
						}
					}
					catch (Exception ex3)
					{
						if (ex3 is ThreadAbortException || ex3 is StackOverflowException || ex3 is OutOfMemoryException)
						{
							throw;
						}
						throw new InvalidDocumentContentsException(Res.GetString("TheWSDLDocumentContainsLinksThatCouldNotBeResolved", new object[] { text2 }), ex3);
					}
				}
			}
		}

		/// <summary>XML namespace for service description references in discovery documents.</summary>
		// Token: 0x04000469 RID: 1129
		public const string Namespace = "http://schemas.xmlsoap.org/disco/scl/";

		// Token: 0x0400046A RID: 1130
		private string docRef;

		// Token: 0x0400046B RID: 1131
		private string reference;
	}
}
