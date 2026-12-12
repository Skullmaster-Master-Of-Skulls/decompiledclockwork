using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM serializer for ATOM metadata in an entry
	/// </summary>
	// Token: 0x020000F6 RID: 246
	internal sealed class ODataAtomEntryMetadataSerializer : ODataAtomMetadataSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomOutputContext">The output context to write to.</param>
		// Token: 0x06000649 RID: 1609 RVA: 0x000169B9 File Offset: 0x00014BB9
		internal ODataAtomEntryMetadataSerializer(ODataAtomOutputContext atomOutputContext)
			: base(atomOutputContext)
		{
		}

		/// <summary>
		/// Feed ATOM metadata serializer for serializing the atom:source element in an entry.
		/// This is created on-demand only when needed, but then it's cached.
		/// </summary>
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x000169C4 File Offset: 0x00014BC4
		private ODataAtomFeedMetadataSerializer SourceMetadataSerializer
		{
			get
			{
				ODataAtomFeedMetadataSerializer odataAtomFeedMetadataSerializer;
				if ((odataAtomFeedMetadataSerializer = this.sourceMetadataSerializer) == null)
				{
					odataAtomFeedMetadataSerializer = (this.sourceMetadataSerializer = new ODataAtomFeedMetadataSerializer(base.AtomOutputContext));
				}
				return odataAtomFeedMetadataSerializer;
			}
		}

		/// <summary>
		/// Write the ATOM metadata for an entry
		/// </summary>
		/// <param name="entryMetadata">The entry metadata to write.</param>
		/// <param name="epmEntryMetadata">The ATOM metadata for the entry which came from EPM.</param>
		/// <param name="updatedTime">Value for the atom:updated element.</param>
		// Token: 0x0600064B RID: 1611 RVA: 0x000169F0 File Offset: 0x00014BF0
		internal void WriteEntryMetadata(AtomEntryMetadata entryMetadata, AtomEntryMetadata epmEntryMetadata, string updatedTime)
		{
			AtomEntryMetadata atomEntryMetadata = ODataAtomWriterMetadataEpmMergeUtils.MergeCustomAndEpmEntryMetadata(entryMetadata, epmEntryMetadata, base.MessageWriterSettings.WriterBehavior);
			if (atomEntryMetadata == null)
			{
				base.WriteEmptyElement("", "title", "http://www.w3.org/2005/Atom");
				base.WriteElementWithTextContent("", "updated", "http://www.w3.org/2005/Atom", updatedTime);
				base.WriteEmptyAuthor();
				return;
			}
			base.WriteTextConstruct("", "title", "http://www.w3.org/2005/Atom", atomEntryMetadata.Title);
			AtomTextConstruct summary = atomEntryMetadata.Summary;
			if (summary != null)
			{
				base.WriteTextConstruct("", "summary", "http://www.w3.org/2005/Atom", summary);
			}
			string text = (base.UseClientFormatBehavior ? atomEntryMetadata.PublishedString : ((atomEntryMetadata.Published != null) ? ODataAtomConvert.ToAtomString(atomEntryMetadata.Published.Value) : null));
			if (text != null)
			{
				base.WriteElementWithTextContent("", "published", "http://www.w3.org/2005/Atom", text);
			}
			string text2 = (base.UseClientFormatBehavior ? atomEntryMetadata.UpdatedString : ((atomEntryMetadata.Updated != null) ? ODataAtomConvert.ToAtomString(atomEntryMetadata.Updated.Value) : null));
			text2 = text2 ?? updatedTime;
			base.WriteElementWithTextContent("", "updated", "http://www.w3.org/2005/Atom", text2);
			bool flag = false;
			IEnumerable<AtomPersonMetadata> authors = atomEntryMetadata.Authors;
			if (authors != null)
			{
				foreach (AtomPersonMetadata atomPersonMetadata in authors)
				{
					if (atomPersonMetadata == null)
					{
						throw new ODataException(Strings.ODataAtomWriterMetadataUtils_AuthorMetadataMustNotContainNull);
					}
					base.XmlWriter.WriteStartElement("", "author", "http://www.w3.org/2005/Atom");
					base.WritePersonMetadata(atomPersonMetadata);
					base.XmlWriter.WriteEndElement();
					flag = true;
				}
			}
			if (!flag)
			{
				base.WriteEmptyAuthor();
			}
			IEnumerable<AtomPersonMetadata> contributors = atomEntryMetadata.Contributors;
			if (contributors != null)
			{
				foreach (AtomPersonMetadata atomPersonMetadata2 in contributors)
				{
					if (atomPersonMetadata2 == null)
					{
						throw new ODataException(Strings.ODataAtomWriterMetadataUtils_ContributorMetadataMustNotContainNull);
					}
					base.XmlWriter.WriteStartElement("", "contributor", "http://www.w3.org/2005/Atom");
					base.WritePersonMetadata(atomPersonMetadata2);
					base.XmlWriter.WriteEndElement();
				}
			}
			IEnumerable<AtomLinkMetadata> links = atomEntryMetadata.Links;
			if (links != null)
			{
				foreach (AtomLinkMetadata atomLinkMetadata in links)
				{
					if (atomLinkMetadata == null)
					{
						throw new ODataException(Strings.ODataAtomWriterMetadataUtils_LinkMetadataMustNotContainNull);
					}
					base.WriteAtomLink(atomLinkMetadata, null);
				}
			}
			IEnumerable<AtomCategoryMetadata> categories = atomEntryMetadata.Categories;
			if (categories != null)
			{
				foreach (AtomCategoryMetadata atomCategoryMetadata in categories)
				{
					if (atomCategoryMetadata == null)
					{
						throw new ODataException(Strings.ODataAtomWriterMetadataUtils_CategoryMetadataMustNotContainNull);
					}
					base.WriteCategory(atomCategoryMetadata);
				}
			}
			if (atomEntryMetadata.Rights != null)
			{
				base.WriteTextConstruct("", "rights", "http://www.w3.org/2005/Atom", atomEntryMetadata.Rights);
			}
			AtomFeedMetadata source = atomEntryMetadata.Source;
			if (source != null)
			{
				base.XmlWriter.WriteStartElement("", "source", "http://www.w3.org/2005/Atom");
				bool flag2;
				this.SourceMetadataSerializer.WriteFeedMetadata(source, null, updatedTime, out flag2);
				base.XmlWriter.WriteEndElement();
			}
		}

		/// <summary>
		/// Feed ATOM metadata serializer for serializing the atom:source element in an entry.
		/// This is created on-demand only when needed, but then it's cached.
		/// </summary>
		// Token: 0x04000282 RID: 642
		private ODataAtomFeedMetadataSerializer sourceMetadataSerializer;
	}
}
