using System;
using System.Xml;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Base class for all OData ATOM serializers.
	/// </summary>
	// Token: 0x020000EF RID: 239
	internal class ODataAtomSerializer : ODataSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomOutputContext">The output context to write to.</param>
		// Token: 0x06000600 RID: 1536 RVA: 0x0001510A File Offset: 0x0001330A
		internal ODataAtomSerializer(ODataAtomOutputContext atomOutputContext)
			: base(atomOutputContext)
		{
			this.atomOutputContext = atomOutputContext;
		}

		/// <summary>
		/// Returns the <see cref="P:Microsoft.Data.OData.Atom.ODataAtomSerializer.XmlWriter" /> which is to be used to write the content of the message.
		/// </summary>
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x0001511A File Offset: 0x0001331A
		internal XmlWriter XmlWriter
		{
			get
			{
				return this.atomOutputContext.XmlWriter;
			}
		}

		/// <summary>
		/// The ODataAtomOutputContext used by the serializer.
		/// </summary>
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x00015127 File Offset: 0x00013327
		protected ODataAtomOutputContext AtomOutputContext
		{
			get
			{
				return this.atomOutputContext;
			}
		}

		/// <summary>
		/// Converts the given <paramref name="uri" /> Uri to a string. 
		/// If the provided baseUri is not null and is a base Uri of the <paramref name="uri" /> Uri 
		/// the method returns the string form of the relative Uri.
		/// </summary>
		/// <param name="uri">The Uri to convert.</param>
		/// <returns>The string form of the <paramref name="uri" /> Uri. If the Uri is absolute it returns the
		/// string form of the <paramref name="uri" />. If the <paramref name="uri" /> Uri is not absolute 
		/// it returns the original string of the Uri.</returns>
		// Token: 0x06000603 RID: 1539 RVA: 0x0001512F File Offset: 0x0001332F
		internal string UriToUrlAttributeValue(Uri uri)
		{
			return this.UriToUrlAttributeValue(uri, true);
		}

		/// <summary>
		/// Converts the given <paramref name="uri" /> Uri to a string. 
		/// If the provided baseUri is not null and is a base Uri of the <paramref name="uri" /> Uri 
		/// the method returns the string form of the relative Uri.
		/// </summary>
		/// <param name="uri">The Uri to convert.</param>
		/// <param name="failOnRelativeUriWithoutBaseUri">If set to true then this method will fail if the uri specified by <paramref name="uri" /> is relative 
		/// and no base uri is specified.</param>
		/// <returns>The string form of the <paramref name="uri" /> Uri. If the Uri is absolute it returns the
		/// string form of the <paramref name="uri" />. If the <paramref name="uri" /> Uri is not absolute 
		/// it returns the original string of the Uri.</returns>
		// Token: 0x06000604 RID: 1540 RVA: 0x0001513C File Offset: 0x0001333C
		internal string UriToUrlAttributeValue(Uri uri, bool failOnRelativeUriWithoutBaseUri)
		{
			if (base.UrlResolver != null)
			{
				Uri uri2 = base.UrlResolver.ResolveUrl(base.MessageWriterSettings.BaseUri, uri);
				if (uri2 != null)
				{
					return UriUtilsCommon.UriToString(uri2);
				}
			}
			if (!uri.IsAbsoluteUri)
			{
				if (base.MessageWriterSettings.BaseUri == null && failOnRelativeUriWithoutBaseUri)
				{
					throw new ODataException(Strings.ODataWriter_RelativeUriUsedWithoutBaseUriSpecified(UriUtilsCommon.UriToString(uri)));
				}
				uri = UriUtils.EnsureEscapedRelativeUri(uri);
			}
			return UriUtilsCommon.UriToString(uri);
		}

		/// <summary>
		/// Start writing an ATOM payload.
		/// </summary>
		// Token: 0x06000605 RID: 1541 RVA: 0x000151B6 File Offset: 0x000133B6
		internal void WritePayloadStart()
		{
			this.XmlWriter.WriteStartDocument();
		}

		/// <summary>
		/// Finish writing an ATOM payload.
		/// </summary>
		/// <remarks>This method MUST NOT be called after writing an in-stream error 
		/// as it would fail on unclosed elements (or try to close them).</remarks>
		// Token: 0x06000606 RID: 1542 RVA: 0x000151C3 File Offset: 0x000133C3
		internal void WritePayloadEnd()
		{
			this.XmlWriter.WriteEndDocument();
		}

		/// <summary>
		/// Writes a top-level error payload.
		/// </summary>
		/// <param name="error">The error instance to write.</param>
		/// <param name="includeDebugInformation">A flag indicating whether error details should be written (in debug mode only) or not.</param>
		// Token: 0x06000607 RID: 1543 RVA: 0x000151D0 File Offset: 0x000133D0
		internal void WriteTopLevelError(ODataError error, bool includeDebugInformation)
		{
			this.WritePayloadStart();
			ODataAtomWriterUtils.WriteError(this.XmlWriter, error, includeDebugInformation, base.MessageWriterSettings.MessageQuotas.MaxNestingDepth);
			this.WritePayloadEnd();
		}

		/// <summary>
		/// Write the namespaces for OData (prefix 'd') and OData metadata (prefix 'm')
		/// </summary>
		/// <param name="flags">An enumeration value to indicate what default namespace attributes to write.</param>
		// Token: 0x06000608 RID: 1544 RVA: 0x000151FC File Offset: 0x000133FC
		internal void WriteDefaultNamespaceAttributes(ODataAtomSerializer.DefaultNamespaceFlags flags)
		{
			if ((flags & ODataAtomSerializer.DefaultNamespaceFlags.Atom) == ODataAtomSerializer.DefaultNamespaceFlags.Atom)
			{
				this.XmlWriter.WriteAttributeString("xmlns", "http://www.w3.org/2000/xmlns/", "http://www.w3.org/2005/Atom");
			}
			if ((flags & ODataAtomSerializer.DefaultNamespaceFlags.OData) == ODataAtomSerializer.DefaultNamespaceFlags.OData)
			{
				this.XmlWriter.WriteAttributeString("d", "http://www.w3.org/2000/xmlns/", base.MessageWriterSettings.WriterBehavior.ODataNamespace);
			}
			if ((flags & ODataAtomSerializer.DefaultNamespaceFlags.ODataMetadata) == ODataAtomSerializer.DefaultNamespaceFlags.ODataMetadata)
			{
				this.XmlWriter.WriteAttributeString("m", "http://www.w3.org/2000/xmlns/", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			}
			if (base.MessageWriterSettings.Version.Value >= ODataVersion.V3)
			{
				if ((flags & ODataAtomSerializer.DefaultNamespaceFlags.GeoRss) == ODataAtomSerializer.DefaultNamespaceFlags.GeoRss)
				{
					this.XmlWriter.WriteAttributeString("georss", "http://www.w3.org/2000/xmlns/", "http://www.georss.org/georss");
				}
				if ((flags & ODataAtomSerializer.DefaultNamespaceFlags.Gml) == ODataAtomSerializer.DefaultNamespaceFlags.Gml)
				{
					this.XmlWriter.WriteAttributeString("gml", "http://www.w3.org/2000/xmlns/", "http://www.opengis.net/gml");
				}
			}
		}

		/// <summary>
		/// Writes the count.
		/// </summary>
		/// <param name="count">Count value.</param>
		/// <param name="includeNamespaceDeclaration">True if the namespace declaration for the metadata namespace should be included; otherwise false.</param>
		// Token: 0x06000609 RID: 1545 RVA: 0x000152CC File Offset: 0x000134CC
		internal void WriteCount(long count, bool includeNamespaceDeclaration)
		{
			this.XmlWriter.WriteStartElement("m", "count", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			if (includeNamespaceDeclaration)
			{
				this.WriteDefaultNamespaceAttributes(ODataAtomSerializer.DefaultNamespaceFlags.ODataMetadata);
			}
			this.XmlWriter.WriteValue(count);
			this.XmlWriter.WriteEndElement();
		}

		/// <summary>
		/// Write the base Uri of the document (if specified) and the namespaces for OData (prefix 'd') and OData metadata (prefix 'm')
		/// </summary>
		// Token: 0x0600060A RID: 1546 RVA: 0x0001530C File Offset: 0x0001350C
		internal void WriteBaseUriAndDefaultNamespaceAttributes()
		{
			Uri baseUri = base.MessageWriterSettings.BaseUri;
			if (baseUri != null)
			{
				this.XmlWriter.WriteAttributeString("base", "http://www.w3.org/XML/1998/namespace", baseUri.AbsoluteUri);
			}
			this.WriteDefaultNamespaceAttributes(ODataAtomSerializer.DefaultNamespaceFlags.All);
		}

		/// <summary>
		/// Writes an Xml element with the specified primitive value as content.
		/// </summary>
		/// <param name="prefix">The prefix for the element's namespace.</param>
		/// <param name="localName">The local name of the element.</param>
		/// <param name="ns">The namespace of the element.</param>
		/// <param name="textContent">The value to be used as element content.</param>
		// Token: 0x0600060B RID: 1547 RVA: 0x00015351 File Offset: 0x00013551
		internal void WriteElementWithTextContent(string prefix, string localName, string ns, string textContent)
		{
			this.XmlWriter.WriteStartElement(prefix, localName, ns);
			if (textContent != null)
			{
				ODataAtomWriterUtils.WriteString(this.XmlWriter, textContent);
			}
			this.XmlWriter.WriteEndElement();
		}

		/// <summary>
		/// Writes an Xml element with empty content.
		/// </summary>
		/// <param name="prefix">The prefix for the element's namespace.</param>
		/// <param name="localName">The local name of the element.</param>
		/// <param name="ns">The namespace of the element.</param>
		// Token: 0x0600060C RID: 1548 RVA: 0x0001537D File Offset: 0x0001357D
		internal void WriteEmptyElement(string prefix, string localName, string ns)
		{
			this.XmlWriter.WriteStartElement(prefix, localName, ns);
			this.XmlWriter.WriteEndElement();
		}

		/// <summary>
		/// The ATOM output context to write to.
		/// </summary>
		// Token: 0x04000272 RID: 626
		private ODataAtomOutputContext atomOutputContext;

		/// <summary>
		/// Flags to describe a set of default namespaces.
		/// </summary>
		// Token: 0x020000F0 RID: 240
		[Flags]
		internal enum DefaultNamespaceFlags
		{
			/// <summary>No namespaces.</summary>
			// Token: 0x04000274 RID: 628
			None = 0,
			/// <summary>OData namespace.</summary>
			// Token: 0x04000275 RID: 629
			OData = 1,
			/// <summary>OData metadata namespace.</summary>
			// Token: 0x04000276 RID: 630
			ODataMetadata = 2,
			/// <summary>ATOM namespace</summary>
			// Token: 0x04000277 RID: 631
			Atom = 4,
			/// <summary>GeoRss namespace.</summary>
			// Token: 0x04000278 RID: 632
			GeoRss = 8,
			/// <summary>GML namespace.</summary>
			// Token: 0x04000279 RID: 633
			Gml = 16,
			/// <summary>All default namespaces.</summary>
			// Token: 0x0400027A RID: 634
			All = 31
		}
	}
}
