using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Base class for all OData ATOM Metadata serializers.
	/// </summary>
	// Token: 0x020000F5 RID: 245
	internal abstract class ODataAtomMetadataSerializer : ODataAtomSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomOutputContext">The output context to write to.</param>
		// Token: 0x06000640 RID: 1600 RVA: 0x000166A6 File Offset: 0x000148A6
		internal ODataAtomMetadataSerializer(ODataAtomOutputContext atomOutputContext)
			: base(atomOutputContext)
		{
		}

		/// <summary>
		/// Writes an Xml element with the specified primitive value as content.
		/// </summary>
		/// <param name="prefix">The prefix for the element's namespace.</param>
		/// <param name="localName">The local name of the element.</param>
		/// <param name="ns">The namespace of the element.</param>
		/// <param name="textConstruct">The <see cref="T:Microsoft.Data.OData.Atom.AtomTextConstruct" /> value to be used as element content.</param>
		// Token: 0x06000641 RID: 1601 RVA: 0x000166B0 File Offset: 0x000148B0
		internal void WriteTextConstruct(string prefix, string localName, string ns, AtomTextConstruct textConstruct)
		{
			base.XmlWriter.WriteStartElement(prefix, localName, ns);
			if (textConstruct != null)
			{
				AtomTextConstructKind kind = textConstruct.Kind;
				base.XmlWriter.WriteAttributeString("type", AtomValueUtils.ToString(textConstruct.Kind));
				string text = textConstruct.Text;
				if (text == null)
				{
					text = string.Empty;
				}
				if (kind == AtomTextConstructKind.Xhtml)
				{
					ODataAtomWriterUtils.WriteRaw(base.XmlWriter, text);
				}
				else
				{
					ODataAtomWriterUtils.WriteString(base.XmlWriter, text);
				}
			}
			base.XmlWriter.WriteEndElement();
		}

		/// <summary>
		/// Writes the 'atom:category' element given category metadata.
		/// </summary>
		/// <param name="category">The category information to write.</param>
		// Token: 0x06000642 RID: 1602 RVA: 0x0001672D File Offset: 0x0001492D
		internal void WriteCategory(AtomCategoryMetadata category)
		{
			this.WriteCategory("", category.Term, category.Scheme, category.Label);
		}

		/// <summary>
		/// Writes the 'atom:category' element with the specified attributes.
		/// </summary>
		/// <param name="atomPrefix">The prefix to use for the 'category' element.</param>
		/// <param name="term">The value for the 'term' attribute (required).</param>
		/// <param name="scheme">The value for the 'scheme' attribute (optional).</param>
		/// <param name="label">The value for the 'label' attribute (optional).</param>
		// Token: 0x06000643 RID: 1603 RVA: 0x0001674C File Offset: 0x0001494C
		internal void WriteCategory(string atomPrefix, string term, string scheme, string label)
		{
			base.XmlWriter.WriteStartElement(atomPrefix, "category", "http://www.w3.org/2005/Atom");
			if (term == null)
			{
				throw new ODataException(Strings.ODataAtomWriterMetadataUtils_CategoryMustSpecifyTerm);
			}
			base.XmlWriter.WriteAttributeString("term", term);
			if (scheme != null)
			{
				base.XmlWriter.WriteAttributeString("scheme", scheme);
			}
			if (label != null)
			{
				base.XmlWriter.WriteAttributeString("label", label);
			}
			base.XmlWriter.WriteEndElement();
		}

		/// <summary>
		/// Write an empty author element that has the required name element
		/// </summary>
		// Token: 0x06000644 RID: 1604 RVA: 0x000167C3 File Offset: 0x000149C3
		internal void WriteEmptyAuthor()
		{
			base.XmlWriter.WriteStartElement("", "author", "http://www.w3.org/2005/Atom");
			base.WriteEmptyElement("", "name", "http://www.w3.org/2005/Atom");
			base.XmlWriter.WriteEndElement();
		}

		/// <summary>
		/// Writes the specified start/end tags and the specified person metadata as content
		/// </summary>
		/// <param name="personMetadata">The person metadata to write.</param>
		// Token: 0x06000645 RID: 1605 RVA: 0x00016800 File Offset: 0x00014A00
		internal void WritePersonMetadata(AtomPersonMetadata personMetadata)
		{
			base.WriteElementWithTextContent("", "name", "http://www.w3.org/2005/Atom", personMetadata.Name);
			string text = personMetadata.UriFromEpm;
			if (text == null)
			{
				Uri uri = personMetadata.Uri;
				if (uri != null)
				{
					text = base.UriToUrlAttributeValue(uri);
				}
			}
			if (text != null)
			{
				base.WriteElementWithTextContent("", "uri", "http://www.w3.org/2005/Atom", text);
			}
			string email = personMetadata.Email;
			if (email != null)
			{
				base.WriteElementWithTextContent("", "email", "http://www.w3.org/2005/Atom", email);
			}
		}

		/// <summary>
		/// Write the metadata of a link in ATOM format
		/// </summary>
		/// <param name="linkMetadata">The link metadata to write.</param>
		/// <param name="etag">The (optional) ETag for a link.</param>
		// Token: 0x06000646 RID: 1606 RVA: 0x00016883 File Offset: 0x00014A83
		internal void WriteAtomLink(AtomLinkMetadata linkMetadata, string etag)
		{
			base.XmlWriter.WriteStartElement("", "link", "http://www.w3.org/2005/Atom");
			this.WriteAtomLinkAttributes(linkMetadata, etag);
			base.XmlWriter.WriteEndElement();
		}

		/// <summary>
		/// Write the metadata of a link in ATOM format
		/// </summary>
		/// <param name="linkMetadata">The link metadata to write.</param>
		/// <param name="etag">The (optional) ETag for a link.</param>
		// Token: 0x06000647 RID: 1607 RVA: 0x000168B4 File Offset: 0x00014AB4
		internal void WriteAtomLinkAttributes(AtomLinkMetadata linkMetadata, string etag)
		{
			string text = ((linkMetadata.Href == null) ? null : base.UriToUrlAttributeValue(linkMetadata.Href));
			this.WriteAtomLinkMetadataAttributes(linkMetadata.Relation, text, linkMetadata.HrefLang, linkMetadata.Title, linkMetadata.MediaType, linkMetadata.Length);
			if (etag != null)
			{
				ODataAtomWriterUtils.WriteETag(base.XmlWriter, etag);
			}
		}

		/// <summary>
		/// Write the metadata attributes of a link in ATOM format
		/// </summary>
		/// <param name="relation">The value for the 'rel' attribute.</param>
		/// <param name="href">The value for the 'href' attribute.</param>
		/// <param name="hrefLang">The value for the 'hreflang' attribute.</param>
		/// <param name="title">The value for the 'title' attribute.</param>
		/// <param name="mediaType">The value for the 'type' attribute.</param>
		/// <param name="length">The value for the 'length' attribute.</param>
		// Token: 0x06000648 RID: 1608 RVA: 0x00016914 File Offset: 0x00014B14
		private void WriteAtomLinkMetadataAttributes(string relation, string href, string hrefLang, string title, string mediaType, int? length)
		{
			if (relation != null)
			{
				base.XmlWriter.WriteAttributeString("rel", relation);
			}
			if (mediaType != null)
			{
				base.XmlWriter.WriteAttributeString("type", mediaType);
			}
			if (title != null)
			{
				base.XmlWriter.WriteAttributeString("title", title);
			}
			if (href == null)
			{
				throw new ODataException(Strings.ODataAtomWriterMetadataUtils_LinkMustSpecifyHref);
			}
			base.XmlWriter.WriteAttributeString("href", href);
			if (hrefLang != null)
			{
				base.XmlWriter.WriteAttributeString("hreflang", hrefLang);
			}
			if (length != null)
			{
				base.XmlWriter.WriteAttributeString("length", length.Value.ToString());
			}
		}
	}
}
