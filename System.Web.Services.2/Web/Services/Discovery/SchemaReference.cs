using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.Services.Diagnostics;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Web.Services.Discovery
{
	/// <summary>Represents a reference in a discovery document to an XML Schema Definition (XSD) language schema. This class cannot be inherited.</summary>
	// Token: 0x020000C0 RID: 192
	[XmlRoot("schemaRef", Namespace = "http://schemas.xmlsoap.org/disco/schema/")]
	public sealed class SchemaReference : DiscoveryReference
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Discovery.SchemaReference" /> class using default values.</summary>
		// Token: 0x060006A8 RID: 1704 RVA: 0x00031F18 File Offset: 0x00030118
		public SchemaReference()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Discovery.SchemaReference" /> class using the supplied URL as the XSD schema reference.</summary>
		/// <param name="url">The URL for the XSD schema. Initializes the <see cref="P:System.Web.Services.Discovery.SchemaReference.Ref" /> property. </param>
		// Token: 0x060006A9 RID: 1705 RVA: 0x00035FD5 File Offset: 0x000341D5
		public SchemaReference(string url)
		{
			this.Ref = url;
		}

		/// <summary>Gets or sets the URL to the referenced XSD schema.</summary>
		/// <returns>The URL for the referenced XSD schema. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x00035FE4 File Offset: 0x000341E4
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x00035FFA File Offset: 0x000341FA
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

		/// <summary>Gets or sets the <see langword="targetNamespace" /> XML attribute of the XSD schema.</summary>
		/// <returns>The <see langword="targetNamespace" /> XML attribute of the XSD schema. The default value is <see langword="null" />.</returns>
		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x00036003 File Offset: 0x00034203
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x0003600B File Offset: 0x0003420B
		[XmlAttribute("targetNamespace")]
		[DefaultValue(null)]
		public string TargetNamespace
		{
			get
			{
				return this.targetNamespace;
			}
			set
			{
				this.targetNamespace = value;
			}
		}

		/// <summary>Gets or sets the URL for the schema reference.</summary>
		/// <returns>The URL for the referenced XSD schema. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x00036014 File Offset: 0x00034214
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x0003601C File Offset: 0x0003421C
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

		// Token: 0x060006B0 RID: 1712 RVA: 0x00036028 File Offset: 0x00034228
		internal XmlSchema GetSchema()
		{
			try
			{
				return this.Schema;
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
					Tracing.ExceptionCatch(TraceEventType.Warning, this, "GetSchema", ex);
				}
			}
			return null;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0003609C File Offset: 0x0003429C
		internal override void LoadExternals(Hashtable loadedExternals)
		{
			SchemaReference.LoadExternals(this.GetSchema(), this.Url, base.ClientProtocol, loadedExternals);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x000360B8 File Offset: 0x000342B8
		internal static void LoadExternals(XmlSchema schema, string url, DiscoveryClientProtocol client, Hashtable loadedExternals)
		{
			if (schema == null)
			{
				return;
			}
			foreach (XmlSchemaObject xmlSchemaObject in schema.Includes)
			{
				XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)xmlSchemaObject;
				if (xmlSchemaExternal.SchemaLocation != null && xmlSchemaExternal.SchemaLocation.Length != 0 && xmlSchemaExternal.Schema == null && (xmlSchemaExternal is XmlSchemaInclude || xmlSchemaExternal is XmlSchemaRedefine))
				{
					string text = DiscoveryReference.UriToString(url, xmlSchemaExternal.SchemaLocation);
					if (client.References[text] is SchemaReference)
					{
						SchemaReference schemaReference = (SchemaReference)client.References[text];
						xmlSchemaExternal.Schema = schemaReference.GetSchema();
						if (xmlSchemaExternal.Schema != null)
						{
							loadedExternals[text] = xmlSchemaExternal.Schema;
						}
						schemaReference.LoadExternals(loadedExternals);
					}
				}
			}
		}

		/// <summary>Writes the passed XSD schema into the passed <see cref="T:System.IO.Stream" />.</summary>
		/// <param name="document">The <see cref="T:System.Xml.Schema.XmlSchema" /> to write into <paramref name="stream" />. </param>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> into which the serialized XSD schema is written. </param>
		// Token: 0x060006B3 RID: 1715 RVA: 0x000361A0 File Offset: 0x000343A0
		public override void WriteDocument(object document, Stream stream)
		{
			((XmlSchema)document).Write(new StreamWriter(stream, new UTF8Encoding(false)));
		}

		/// <summary>Reads and returns the XSD schema from the passed <see cref="T:System.IO.Stream" />.</summary>
		/// <param name="stream">
		///       <see cref="T:System.IO.Stream" /> containing the XSD schema. </param>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchema" /> containing the contents of the referenced XSD schema.</returns>
		// Token: 0x060006B4 RID: 1716 RVA: 0x000361BC File Offset: 0x000343BC
		public override object ReadDocument(Stream stream)
		{
			return XmlSchema.Read(new XmlTextReader(this.Url, stream)
			{
				DtdProcessing = DtdProcessing.Ignore,
				XmlResolver = null
			}, null);
		}

		/// <summary>Gets the name of the default file to use when saving the referenced XSD schema.</summary>
		/// <returns>Default name to use when saving the referenced XSD schema to a file.</returns>
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x000361EC File Offset: 0x000343EC
		[XmlIgnore]
		public override string DefaultFilename
		{
			get
			{
				string text = DiscoveryReference.MakeValidFilename(this.Schema.Id);
				if (text == null || text.Length == 0)
				{
					text = DiscoveryReference.FilenameFromUrl(this.Url);
				}
				return Path.ChangeExtension(text, ".xsd");
			}
		}

		/// <summary>Gets an <see cref="T:System.Xml.Schema.XmlSchema" /> object representing the XSD schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchema" /> object representing the XSD schema.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///         <see cref="P:System.Web.Services.Discovery.DiscoveryReference.ClientProtocol" /> property is <see langword="null" />.-or- An error occurred during the download or resolution of the XSD schema using <see cref="P:System.Web.Services.Discovery.DiscoveryReference.ClientProtocol" />. </exception>
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0003622C File Offset: 0x0003442C
		[XmlIgnore]
		public XmlSchema Schema
		{
			get
			{
				if (base.ClientProtocol == null)
				{
					throw new InvalidOperationException(Res.GetString("WebMissingClientProtocol"));
				}
				object obj = base.ClientProtocol.InlinedSchemas[this.Url];
				if (obj == null)
				{
					obj = base.ClientProtocol.Documents[this.Url];
				}
				if (obj == null)
				{
					base.Resolve();
					obj = base.ClientProtocol.Documents[this.Url];
				}
				XmlSchema xmlSchema = obj as XmlSchema;
				if (xmlSchema == null)
				{
					throw new InvalidOperationException(Res.GetString("WebInvalidDocType", new object[]
					{
						typeof(XmlSchema).FullName,
						(obj == null) ? string.Empty : obj.GetType().FullName,
						this.Url
					}));
				}
				return xmlSchema;
			}
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x000362F8 File Offset: 0x000344F8
		protected internal override void Resolve(string contentType, Stream stream)
		{
			if (ContentType.IsHtml(contentType))
			{
				base.ClientProtocol.Errors[this.Url] = new InvalidContentTypeException(Res.GetString("WebInvalidContentType", new object[] { contentType }), contentType);
			}
			XmlSchema xmlSchema = base.ClientProtocol.Documents[this.Url] as XmlSchema;
			if (xmlSchema == null)
			{
				if (base.ClientProtocol.Errors[this.Url] != null)
				{
					throw base.ClientProtocol.Errors[this.Url];
				}
				xmlSchema = (XmlSchema)this.ReadDocument(stream);
				base.ClientProtocol.Documents[this.Url] = xmlSchema;
			}
			if (base.ClientProtocol.References[this.Url] != this)
			{
				base.ClientProtocol.References[this.Url] = this;
			}
			foreach (XmlSchemaObject xmlSchemaObject in xmlSchema.Includes)
			{
				XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)xmlSchemaObject;
				string text = null;
				try
				{
					if (xmlSchemaExternal.SchemaLocation != null && xmlSchemaExternal.SchemaLocation.Length > 0)
					{
						text = DiscoveryReference.UriToString(this.Url, xmlSchemaExternal.SchemaLocation);
						SchemaReference schemaReference = new SchemaReference(text);
						schemaReference.ClientProtocol = base.ClientProtocol;
						base.ClientProtocol.References[text] = schemaReference;
						schemaReference.Resolve();
					}
				}
				catch (Exception ex)
				{
					if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
					{
						throw;
					}
					throw new InvalidDocumentContentsException(Res.GetString("TheSchemaDocumentContainsLinksThatCouldNotBeResolved", new object[] { text }), ex);
				}
			}
		}

		/// <summary>XML namespace for XSD schema references in discovery documents.</summary>
		// Token: 0x040004A5 RID: 1189
		public const string Namespace = "http://schemas.xmlsoap.org/disco/schema/";

		// Token: 0x040004A6 RID: 1190
		private string reference;

		// Token: 0x040004A7 RID: 1191
		private string targetNamespace;
	}
}
