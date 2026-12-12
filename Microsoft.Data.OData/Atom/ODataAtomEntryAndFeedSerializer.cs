using System;
using System.Linq;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM serializer for entries and feeds.
	/// </summary>
	// Token: 0x020000F4 RID: 244
	internal sealed class ODataAtomEntryAndFeedSerializer : ODataAtomPropertyAndValueSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomOutputContext">The output context to write to.</param>
		// Token: 0x0600062A RID: 1578 RVA: 0x000160C6 File Offset: 0x000142C6
		internal ODataAtomEntryAndFeedSerializer(ODataAtomOutputContext atomOutputContext)
			: base(atomOutputContext)
		{
			this.atomEntryMetadataSerializer = new ODataAtomEntryMetadataSerializer(atomOutputContext);
			this.atomFeedMetadataSerializer = new ODataAtomFeedMetadataSerializer(atomOutputContext);
		}

		/// <summary>
		/// Writes the start element for the m:properties element on the entry.
		/// </summary>
		// Token: 0x0600062B RID: 1579 RVA: 0x000160E7 File Offset: 0x000142E7
		internal void WriteEntryPropertiesStart()
		{
			base.XmlWriter.WriteStartElement("m", "properties", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
		}

		/// <summary>
		/// Writes the end element for the m:properties element on the entry.
		/// </summary>
		// Token: 0x0600062C RID: 1580 RVA: 0x00016103 File Offset: 0x00014303
		internal void WriteEntryPropertiesEnd()
		{
			base.XmlWriter.WriteEndElement();
		}

		/// <summary>
		/// Writes the type name category element for the entry.
		/// </summary>
		/// <param name="typeName">The type name to write.</param>
		/// <param name="entryMetadata">The entry metadata if available.</param>
		// Token: 0x0600062D RID: 1581 RVA: 0x00016110 File Offset: 0x00014310
		internal void WriteEntryTypeName(string typeName, AtomEntryMetadata entryMetadata)
		{
			if (typeName != null)
			{
				AtomCategoryMetadata atomCategoryMetadata = ODataAtomWriterMetadataUtils.MergeCategoryMetadata((entryMetadata == null) ? null : entryMetadata.CategoryWithTypeName, typeName, base.MessageWriterSettings.WriterBehavior.ODataTypeScheme);
				this.atomEntryMetadataSerializer.WriteCategory(atomCategoryMetadata);
			}
		}

		/// <summary>
		/// Write the ATOM metadata for an entry
		/// </summary>
		/// <param name="entryMetadata">The entry metadata to write.</param>
		/// <param name="epmEntryMetadata">The ATOM metadata for the entry which came from EPM.</param>
		/// <param name="updatedTime">Value for the atom:updated element.</param>
		// Token: 0x0600062E RID: 1582 RVA: 0x0001614F File Offset: 0x0001434F
		internal void WriteEntryMetadata(AtomEntryMetadata entryMetadata, AtomEntryMetadata epmEntryMetadata, string updatedTime)
		{
			this.atomEntryMetadataSerializer.WriteEntryMetadata(entryMetadata, epmEntryMetadata, updatedTime);
		}

		/// <summary>
		/// Writes the entry atom:id element.
		/// </summary>
		/// <param name="entryId">The value of the ODataEntry.Id property to write.</param>
		// Token: 0x0600062F RID: 1583 RVA: 0x0001615F File Offset: 0x0001435F
		internal void WriteEntryId(string entryId)
		{
			base.WriteElementWithTextContent("", "id", "http://www.w3.org/2005/Atom", entryId);
		}

		/// <summary>
		/// Writes the read link element for an entry.
		/// </summary>
		/// <param name="readLink">The read link URL.</param>
		/// <param name="entryMetadata">The ATOM entry metatadata for the current entry.</param>
		// Token: 0x06000630 RID: 1584 RVA: 0x00016178 File Offset: 0x00014378
		internal void WriteEntryReadLink(Uri readLink, AtomEntryMetadata entryMetadata)
		{
			AtomLinkMetadata atomLinkMetadata = ((entryMetadata == null) ? null : entryMetadata.SelfLink);
			this.WriteReadOrEditLink(readLink, atomLinkMetadata, "self");
		}

		/// <summary>
		/// Writes the edit link element for an entry.
		/// </summary>
		/// <param name="editLink">The edit link URL.</param>
		/// <param name="entryMetadata">The ATOM entry metatadata for the current entry.</param>
		// Token: 0x06000631 RID: 1585 RVA: 0x000161A0 File Offset: 0x000143A0
		internal void WriteEntryEditLink(Uri editLink, AtomEntryMetadata entryMetadata)
		{
			AtomLinkMetadata atomLinkMetadata = ((entryMetadata == null) ? null : entryMetadata.EditLink);
			this.WriteReadOrEditLink(editLink, atomLinkMetadata, "edit");
		}

		/// <summary>
		/// Writes the edit-media link for an entry.
		/// </summary>
		/// <param name="mediaResource">The media resource representing the MR of the entry to write.</param>
		// Token: 0x06000632 RID: 1586 RVA: 0x000161C8 File Offset: 0x000143C8
		internal void WriteEntryMediaEditLink(ODataStreamReferenceValue mediaResource)
		{
			Uri editLink = mediaResource.EditLink;
			if (editLink != null)
			{
				AtomStreamReferenceMetadata annotation = mediaResource.GetAnnotation<AtomStreamReferenceMetadata>();
				AtomLinkMetadata atomLinkMetadata = ((annotation == null) ? null : annotation.EditLink);
				AtomLinkMetadata atomLinkMetadata2 = ODataAtomWriterMetadataUtils.MergeLinkMetadata(atomLinkMetadata, "edit-media", editLink, null, null);
				this.atomEntryMetadataSerializer.WriteAtomLink(atomLinkMetadata2, mediaResource.ETag);
			}
		}

		/// <summary>
		/// Write the metadata for an OData association link; makes sure any duplicate of the link's values duplicated in metadata are equal.
		/// </summary>
		/// <param name="associationLink">The association link for which to write the metadata.</param>
		/// <param name="owningType">The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> instance the association link is defined on.</param>
		/// <param name="duplicatePropertyNamesChecker">The checker instance for duplicate property names.</param>
		/// <param name="projectedProperties">Set of projected properties, or null if all properties should be written.</param>
		// Token: 0x06000633 RID: 1587 RVA: 0x0001621C File Offset: 0x0001441C
		internal void WriteAssociationLink(ODataAssociationLink associationLink, IEdmEntityType owningType, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, ProjectedPropertiesAnnotation projectedProperties)
		{
			ValidationUtils.ValidateAssociationLinkNotNull(associationLink);
			string name = associationLink.Name;
			if (projectedProperties.ShouldSkipProperty(name))
			{
				return;
			}
			base.ValidateAssociationLink(associationLink, owningType);
			duplicatePropertyNamesChecker.CheckForDuplicateAssociationLinkNames(associationLink);
			AtomLinkMetadata annotation = associationLink.GetAnnotation<AtomLinkMetadata>();
			string text = AtomUtils.ComputeODataAssociationLinkRelation(associationLink);
			AtomLinkMetadata atomLinkMetadata = ODataAtomWriterMetadataUtils.MergeLinkMetadata(annotation, text, associationLink.Url, name, "application/xml");
			this.atomEntryMetadataSerializer.WriteAtomLink(atomLinkMetadata, null);
		}

		/// <summary>
		/// Writes the navigation link's start element and atom metadata.
		/// </summary>
		/// <param name="navigationLink">The navigation link to write.</param>
		/// <param name="navigationLinkUrlOverride">Url to use for the navigation link. If this is specified the Url property on the <paramref name="navigationLink" />
		/// will be ignored. If this parameter is null, the Url from the navigation link is used.</param>
		// Token: 0x06000634 RID: 1588 RVA: 0x00016280 File Offset: 0x00014480
		internal void WriteNavigationLinkStart(ODataNavigationLink navigationLink, Uri navigationLinkUrlOverride)
		{
			base.XmlWriter.WriteStartElement("", "link", "http://www.w3.org/2005/Atom");
			string text = AtomUtils.ComputeODataNavigationLinkRelation(navigationLink);
			string text2 = AtomUtils.ComputeODataNavigationLinkType(navigationLink);
			string name = navigationLink.Name;
			Uri uri = navigationLinkUrlOverride ?? navigationLink.Url;
			AtomLinkMetadata annotation = navigationLink.GetAnnotation<AtomLinkMetadata>();
			AtomLinkMetadata atomLinkMetadata = ODataAtomWriterMetadataUtils.MergeLinkMetadata(annotation, text, uri, name, text2);
			this.atomEntryMetadataSerializer.WriteAtomLinkAttributes(atomLinkMetadata, null);
		}

		/// <summary>
		/// Write the given feed metadata in atom format
		/// </summary>
		/// <param name="feed">The feed for which to write the meadata or null if it is the metadata of an atom:source element.</param>
		/// <param name="updatedTime">Value for the atom:updated element.</param>
		/// <param name="authorWritten">Set to true if the author element was written, false otherwise.</param>
		// Token: 0x06000635 RID: 1589 RVA: 0x000162EC File Offset: 0x000144EC
		internal void WriteFeedMetadata(ODataFeed feed, string updatedTime, out bool authorWritten)
		{
			AtomFeedMetadata annotation = feed.GetAnnotation<AtomFeedMetadata>();
			if (annotation == null)
			{
				base.WriteElementWithTextContent("", "id", "http://www.w3.org/2005/Atom", feed.Id);
				base.WriteEmptyElement("", "title", "http://www.w3.org/2005/Atom");
				base.WriteElementWithTextContent("", "updated", "http://www.w3.org/2005/Atom", updatedTime);
				authorWritten = false;
				return;
			}
			this.atomFeedMetadataSerializer.WriteFeedMetadata(annotation, feed, updatedTime, out authorWritten);
		}

		/// <summary>
		/// Writes the default empty author for a feed.
		/// </summary>
		// Token: 0x06000636 RID: 1590 RVA: 0x0001635C File Offset: 0x0001455C
		internal void WriteFeedDefaultAuthor()
		{
			this.atomFeedMetadataSerializer.WriteEmptyAuthor();
		}

		/// <summary>
		/// Writes the next page link for a feed.
		/// </summary>
		/// <param name="feed">The feed to write the next page link for.</param>
		// Token: 0x06000637 RID: 1591 RVA: 0x00016378 File Offset: 0x00014578
		internal void WriteFeedNextPageLink(ODataFeed feed)
		{
			Uri nextPageLink = feed.NextPageLink;
			if (nextPageLink != null)
			{
				this.WriteFeedLink(feed, "next", nextPageLink, delegate(AtomFeedMetadata feedMetadata)
				{
					if (feedMetadata != null)
					{
						return feedMetadata.NextPageLink;
					}
					return null;
				});
			}
		}

		/// <summary>
		/// Writes the delta link for a feed.
		/// </summary>
		/// <param name="feed">The feed to write the delta link for.</param>
		// Token: 0x06000638 RID: 1592 RVA: 0x00016400 File Offset: 0x00014600
		internal void WriteFeedDeltaLink(ODataFeed feed)
		{
			Uri deltaLink = feed.DeltaLink;
			if (deltaLink != null)
			{
				this.WriteFeedLink(feed, "http://docs.oasis-open.org/odata/ns/delta", deltaLink, delegate(AtomFeedMetadata feedMetadata)
				{
					if (feedMetadata != null)
					{
						return feedMetadata.Links.FirstOrDefault<AtomLinkMetadata>((AtomLinkMetadata link) => link.Relation == "http://docs.oasis-open.org/odata/ns/delta");
					}
					return null;
				});
			}
		}

		/// <summary>
		/// Writes a feed link.
		/// </summary>
		/// <param name="feed">The feed that contains the link.</param>
		/// <param name="relation">Relation attribute of the link.</param>
		/// <param name="href">href attribute of the link.</param>
		/// <param name="getLinkMetadata">Function to get the AtomLinkMetadata for the feed link.</param>
		// Token: 0x06000639 RID: 1593 RVA: 0x00016448 File Offset: 0x00014648
		internal void WriteFeedLink(ODataFeed feed, string relation, Uri href, Func<AtomFeedMetadata, AtomLinkMetadata> getLinkMetadata)
		{
			AtomFeedMetadata annotation = feed.GetAnnotation<AtomFeedMetadata>();
			AtomLinkMetadata atomLinkMetadata = ODataAtomWriterMetadataUtils.MergeLinkMetadata(getLinkMetadata(annotation), relation, href, null, null);
			this.atomFeedMetadataSerializer.WriteAtomLink(atomLinkMetadata, null);
		}

		/// <summary>
		/// Writes a stream property to the ATOM payload
		/// </summary>
		/// <param name="streamProperty">The stream property to create the payload for.</param>
		/// <param name="owningType">The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> instance for which the stream property defined on.</param>
		/// <param name="duplicatePropertyNamesChecker">The checker instance for duplicate property names.</param>
		/// <param name="projectedProperties">Set of projected properties, or null if all properties should be written.</param>
		// Token: 0x0600063A RID: 1594 RVA: 0x0001647C File Offset: 0x0001467C
		internal void WriteStreamProperty(ODataProperty streamProperty, IEdmEntityType owningType, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, ProjectedPropertiesAnnotation projectedProperties)
		{
			WriterValidationUtils.ValidatePropertyNotNull(streamProperty);
			string name = streamProperty.Name;
			if (projectedProperties.ShouldSkipProperty(name))
			{
				return;
			}
			WriterValidationUtils.ValidatePropertyName(name);
			duplicatePropertyNamesChecker.CheckForDuplicatePropertyNames(streamProperty);
			IEdmProperty edmProperty = WriterValidationUtils.ValidatePropertyDefined(streamProperty.Name, owningType, base.MessageWriterSettings.UndeclaredPropertyBehaviorKinds);
			WriterValidationUtils.ValidateStreamReferenceProperty(streamProperty, edmProperty, base.Version, base.WritingResponse);
			ODataStreamReferenceValue odataStreamReferenceValue = (ODataStreamReferenceValue)streamProperty.Value;
			WriterValidationUtils.ValidateStreamReferenceValue(odataStreamReferenceValue, false);
			if (owningType != null && owningType.IsOpen && edmProperty == null)
			{
				ValidationUtils.ValidateOpenPropertyValue(streamProperty.Name, odataStreamReferenceValue, base.MessageWriterSettings.UndeclaredPropertyBehaviorKinds);
			}
			AtomStreamReferenceMetadata annotation = odataStreamReferenceValue.GetAnnotation<AtomStreamReferenceMetadata>();
			string contentType = odataStreamReferenceValue.ContentType;
			string name2 = streamProperty.Name;
			Uri readLink = odataStreamReferenceValue.ReadLink;
			if (readLink != null)
			{
				string text = AtomUtils.ComputeStreamPropertyRelation(streamProperty, false);
				AtomLinkMetadata atomLinkMetadata = ((annotation == null) ? null : annotation.SelfLink);
				AtomLinkMetadata atomLinkMetadata2 = ODataAtomWriterMetadataUtils.MergeLinkMetadata(atomLinkMetadata, text, readLink, name2, contentType);
				this.atomEntryMetadataSerializer.WriteAtomLink(atomLinkMetadata2, null);
			}
			Uri editLink = odataStreamReferenceValue.EditLink;
			if (editLink != null)
			{
				string text2 = AtomUtils.ComputeStreamPropertyRelation(streamProperty, true);
				AtomLinkMetadata atomLinkMetadata3 = ((annotation == null) ? null : annotation.EditLink);
				AtomLinkMetadata atomLinkMetadata4 = ODataAtomWriterMetadataUtils.MergeLinkMetadata(atomLinkMetadata3, text2, editLink, name2, contentType);
				this.atomEntryMetadataSerializer.WriteAtomLink(atomLinkMetadata4, odataStreamReferenceValue.ETag);
			}
		}

		/// <summary>
		/// Writes an operation (an action or a function).
		/// </summary>
		/// <param name="operation">The association link to write.</param>
		// Token: 0x0600063B RID: 1595 RVA: 0x000165C0 File Offset: 0x000147C0
		internal void WriteOperation(ODataOperation operation)
		{
			WriterValidationUtils.ValidateCanWriteOperation(operation, base.WritingResponse);
			ValidationUtils.ValidateOperationMetadataNotNull(operation);
			ValidationUtils.ValidateOperationTargetNotNull(operation);
			string text;
			if (operation is ODataAction)
			{
				text = "action";
			}
			else
			{
				text = "function";
			}
			base.XmlWriter.WriteStartElement("m", text, "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			string text2 = base.UriToUrlAttributeValue(operation.Metadata, false);
			base.XmlWriter.WriteAttributeString("metadata", text2);
			if (operation.Title != null)
			{
				base.XmlWriter.WriteAttributeString("title", operation.Title);
			}
			string text3 = base.UriToUrlAttributeValue(operation.Target);
			base.XmlWriter.WriteAttributeString("target", text3);
			base.XmlWriter.WriteEndElement();
		}

		/// <summary>
		/// Writes the self or edit link.
		/// </summary>
		/// <param name="link">Uri object for the link.</param>
		/// <param name="linkMetadata">The atom link metadata for the link to specify title, type, hreflang and length of the link.</param>
		/// <param name="linkRelation">Relationship value. Either "edit" or "self".</param>
		// Token: 0x0600063C RID: 1596 RVA: 0x00016678 File Offset: 0x00014878
		private void WriteReadOrEditLink(Uri link, AtomLinkMetadata linkMetadata, string linkRelation)
		{
			if (link != null)
			{
				AtomLinkMetadata atomLinkMetadata = ODataAtomWriterMetadataUtils.MergeLinkMetadata(linkMetadata, linkRelation, link, null, null);
				this.atomEntryMetadataSerializer.WriteAtomLink(atomLinkMetadata, null);
			}
		}

		/// <summary>
		/// The serializer for writing ATOM metadata for entries.
		/// </summary>
		// Token: 0x0400027D RID: 637
		private readonly ODataAtomEntryMetadataSerializer atomEntryMetadataSerializer;

		/// <summary>
		/// The serializer for writing ATOM metadata for feeds.
		/// </summary>
		// Token: 0x0400027E RID: 638
		private readonly ODataAtomFeedMetadataSerializer atomFeedMetadataSerializer;
	}
}
