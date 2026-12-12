using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData writer for the ATOM format.
	/// </summary>
	// Token: 0x0200029E RID: 670
	internal sealed class ODataAtomWriter : ODataWriterCore
	{
		/// <summary>
		/// Constructor creating an OData writer using the ATOM format.
		/// </summary>
		/// <param name="atomOutputContext">The output context to write to.</param>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <param name="writingFeed">True if the writer is created for writing a feed; false when it is created for writing an entry.</param>
		// Token: 0x06001699 RID: 5785 RVA: 0x00052644 File Offset: 0x00050844
		internal ODataAtomWriter(ODataAtomOutputContext atomOutputContext, IEdmEntitySet entitySet, IEdmEntityType entityType, bool writingFeed)
			: base(atomOutputContext, entitySet, entityType, writingFeed)
		{
			this.atomOutputContext = atomOutputContext;
			if (this.atomOutputContext.MessageWriterSettings.AtomStartEntryXmlCustomizationCallback != null)
			{
				this.atomOutputContext.InitializeWriterCustomization();
			}
			this.atomEntryAndFeedSerializer = new ODataAtomEntryAndFeedSerializer(this.atomOutputContext);
		}

		/// <summary>
		/// Returns the current AtomEntryScope.
		/// </summary>
		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x0600169A RID: 5786 RVA: 0x000526A4 File Offset: 0x000508A4
		private ODataAtomWriter.AtomEntryScope CurrentEntryScope
		{
			get
			{
				return base.CurrentScope as ODataAtomWriter.AtomEntryScope;
			}
		}

		/// <summary>
		/// Returns the current AtomFeedScope.
		/// </summary>
		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x0600169B RID: 5787 RVA: 0x000526C0 File Offset: 0x000508C0
		private ODataAtomWriter.AtomFeedScope CurrentFeedScope
		{
			get
			{
				return base.CurrentScope as ODataAtomWriter.AtomFeedScope;
			}
		}

		/// <summary>
		/// Check if the object has been disposed; called from all public API methods. Throws an ObjectDisposedException if the object
		/// has already been disposed.
		/// </summary>
		// Token: 0x0600169C RID: 5788 RVA: 0x000526DA File Offset: 0x000508DA
		protected override void VerifyNotDisposed()
		{
			this.atomOutputContext.VerifyNotDisposed();
		}

		/// <summary>
		/// Flush the output.
		/// </summary>
		// Token: 0x0600169D RID: 5789 RVA: 0x000526E7 File Offset: 0x000508E7
		protected override void FlushSynchronously()
		{
			this.atomOutputContext.Flush();
		}

		/// <summary>
		/// Flush the output.
		/// </summary>
		/// <returns>Task representing the pending flush operation.</returns>
		// Token: 0x0600169E RID: 5790 RVA: 0x000526F4 File Offset: 0x000508F4
		protected override Task FlushAsynchronously()
		{
			return this.atomOutputContext.FlushAsync();
		}

		/// <summary>
		/// Start writing an OData payload.
		/// </summary>
		// Token: 0x0600169F RID: 5791 RVA: 0x00052701 File Offset: 0x00050901
		protected override void StartPayload()
		{
			this.atomEntryAndFeedSerializer.WritePayloadStart();
		}

		/// <summary>
		/// Finish writing an OData payload.
		/// </summary>
		// Token: 0x060016A0 RID: 5792 RVA: 0x0005270E File Offset: 0x0005090E
		protected override void EndPayload()
		{
			this.atomEntryAndFeedSerializer.WritePayloadEnd();
		}

		/// <summary>
		/// Start writing an entry.
		/// </summary>
		/// <param name="entry">The entry to write.</param>
		// Token: 0x060016A1 RID: 5793 RVA: 0x0005271C File Offset: 0x0005091C
		protected override void StartEntry(ODataEntry entry)
		{
			this.CheckAndWriteParentNavigationLinkStartForInlineElement();
			if (entry == null)
			{
				return;
			}
			this.StartEntryXmlCustomization(entry);
			this.atomOutputContext.XmlWriter.WriteStartElement("", "entry", "http://www.w3.org/2005/Atom");
			if (base.IsTopLevel)
			{
				this.atomEntryAndFeedSerializer.WriteBaseUriAndDefaultNamespaceAttributes();
			}
			string etag = entry.ETag;
			if (etag != null)
			{
				ODataAtomWriterUtils.WriteETag(this.atomOutputContext.XmlWriter, etag);
			}
			ODataAtomWriter.AtomEntryScope currentEntryScope = this.CurrentEntryScope;
			AtomEntryMetadata atomEntryMetadata = entry.Atom();
			string id = entry.Id;
			if (id != null)
			{
				this.atomEntryAndFeedSerializer.WriteEntryId(id);
				currentEntryScope.SetWrittenElement(ODataAtomWriter.AtomElement.Id);
			}
			string entryTypeNameForWriting = this.atomOutputContext.TypeNameOracle.GetEntryTypeNameForWriting(entry);
			this.atomEntryAndFeedSerializer.WriteEntryTypeName(entryTypeNameForWriting, atomEntryMetadata);
			Uri editLink = entry.EditLink;
			if (editLink != null)
			{
				this.atomEntryAndFeedSerializer.WriteEntryEditLink(editLink, atomEntryMetadata);
				currentEntryScope.SetWrittenElement(ODataAtomWriter.AtomElement.EditLink);
			}
			Uri readLink = entry.ReadLink;
			if (readLink != null)
			{
				this.atomEntryAndFeedSerializer.WriteEntryReadLink(readLink, atomEntryMetadata);
				currentEntryScope.SetWrittenElement(ODataAtomWriter.AtomElement.ReadLink);
			}
			this.WriteInstanceAnnotations(entry.InstanceAnnotations, currentEntryScope.InstanceAnnotationWriteTracker);
		}

		/// <summary>
		/// Finish writing an entry.
		/// </summary>
		/// <param name="entry">The entry to write.</param>
		// Token: 0x060016A2 RID: 5794 RVA: 0x00052834 File Offset: 0x00050A34
		protected override void EndEntry(ODataEntry entry)
		{
			if (entry == null)
			{
				this.CheckAndWriteParentNavigationLinkEndForInlineElement();
				return;
			}
			IEdmEntityType entryEntityType = base.EntryEntityType;
			EntryPropertiesValueCache entryPropertiesValueCache = new EntryPropertiesValueCache(entry);
			ODataEntityPropertyMappingCache odataEntityPropertyMappingCache = this.atomOutputContext.Model.EnsureEpmCache(entryEntityType, int.MaxValue);
			if (odataEntityPropertyMappingCache != null)
			{
				EpmWriterUtils.CacheEpmProperties(entryPropertiesValueCache, odataEntityPropertyMappingCache.EpmSourceTree);
			}
			ODataAtomWriter.AtomEntryScope currentEntryScope = this.CurrentEntryScope;
			ProjectedPropertiesAnnotation projectedPropertiesAnnotation = ODataWriterCore.GetProjectedPropertiesAnnotation(currentEntryScope);
			AtomEntryMetadata atomEntryMetadata = entry.Atom();
			if (!currentEntryScope.IsElementWritten(ODataAtomWriter.AtomElement.Id))
			{
				this.atomEntryAndFeedSerializer.WriteEntryId(entry.Id);
			}
			Uri editLink = entry.EditLink;
			if (editLink != null && !currentEntryScope.IsElementWritten(ODataAtomWriter.AtomElement.EditLink))
			{
				this.atomEntryAndFeedSerializer.WriteEntryEditLink(editLink, atomEntryMetadata);
			}
			Uri readLink = entry.ReadLink;
			if (readLink != null && !currentEntryScope.IsElementWritten(ODataAtomWriter.AtomElement.ReadLink))
			{
				this.atomEntryAndFeedSerializer.WriteEntryReadLink(readLink, atomEntryMetadata);
			}
			AtomEntryMetadata atomEntryMetadata2 = null;
			if (odataEntityPropertyMappingCache != null)
			{
				ODataVersionChecker.CheckEntityPropertyMapping(this.atomOutputContext.Version, entryEntityType, this.atomOutputContext.Model);
				atomEntryMetadata2 = EpmSyndicationWriter.WriteEntryEpm(odataEntityPropertyMappingCache.EpmTargetTree, entryPropertiesValueCache, entryEntityType.ToTypeReference().AsEntity(), this.atomOutputContext);
			}
			this.atomEntryAndFeedSerializer.WriteEntryMetadata(atomEntryMetadata, atomEntryMetadata2, this.updatedTime);
			IEnumerable<ODataProperty> entryStreamProperties = entryPropertiesValueCache.EntryStreamProperties;
			if (entryStreamProperties != null)
			{
				foreach (ODataProperty odataProperty in entryStreamProperties)
				{
					this.atomEntryAndFeedSerializer.WriteStreamProperty(odataProperty, entryEntityType, base.DuplicatePropertyNamesChecker, projectedPropertiesAnnotation);
				}
			}
			IEnumerable<ODataAssociationLink> associationLinks = entry.AssociationLinks;
			if (associationLinks != null)
			{
				foreach (ODataAssociationLink odataAssociationLink in associationLinks)
				{
					this.atomEntryAndFeedSerializer.WriteAssociationLink(odataAssociationLink, entryEntityType, base.DuplicatePropertyNamesChecker, projectedPropertiesAnnotation);
				}
			}
			IEnumerable<ODataAction> actions = entry.Actions;
			if (actions != null)
			{
				foreach (ODataAction odataAction in actions)
				{
					ValidationUtils.ValidateOperationNotNull(odataAction, true);
					this.atomEntryAndFeedSerializer.WriteOperation(odataAction);
				}
			}
			IEnumerable<ODataFunction> functions = entry.Functions;
			if (functions != null)
			{
				foreach (ODataFunction odataFunction in functions)
				{
					ValidationUtils.ValidateOperationNotNull(odataFunction, false);
					this.atomEntryAndFeedSerializer.WriteOperation(odataFunction);
				}
			}
			this.WriteEntryContent(entry, entryEntityType, entryPropertiesValueCache, (odataEntityPropertyMappingCache == null) ? null : odataEntityPropertyMappingCache.EpmSourceTree.Root, projectedPropertiesAnnotation);
			if (odataEntityPropertyMappingCache != null)
			{
				EpmCustomWriter.WriteEntryEpm(this.atomOutputContext.XmlWriter, odataEntityPropertyMappingCache.EpmTargetTree, entryPropertiesValueCache, entryEntityType.ToTypeReference().AsEntity(), this.atomOutputContext);
			}
			this.WriteInstanceAnnotations(entry.InstanceAnnotations, currentEntryScope.InstanceAnnotationWriteTracker);
			this.atomOutputContext.XmlWriter.WriteEndElement();
			this.EndEntryXmlCustomization(entry);
			this.CheckAndWriteParentNavigationLinkEndForInlineElement();
		}

		/// <summary>
		/// Start writing a feed.
		/// </summary>
		/// <param name="feed">The feed to write.</param>
		// Token: 0x060016A3 RID: 5795 RVA: 0x00052B38 File Offset: 0x00050D38
		protected override void StartFeed(ODataFeed feed)
		{
			if (string.IsNullOrEmpty(feed.Id))
			{
				throw new ODataException(Strings.ODataAtomWriter_FeedsMustHaveNonEmptyId);
			}
			this.CheckAndWriteParentNavigationLinkStartForInlineElement();
			this.atomOutputContext.XmlWriter.WriteStartElement("", "feed", "http://www.w3.org/2005/Atom");
			if (base.IsTopLevel)
			{
				this.atomEntryAndFeedSerializer.WriteBaseUriAndDefaultNamespaceAttributes();
				if (feed.Count != null)
				{
					this.atomEntryAndFeedSerializer.WriteCount(feed.Count.Value, false);
				}
			}
			bool flag;
			this.atomEntryAndFeedSerializer.WriteFeedMetadata(feed, this.updatedTime, out flag);
			this.CurrentFeedScope.AuthorWritten = flag;
			this.WriteFeedInstanceAnnotations(feed, this.CurrentFeedScope);
		}

		/// <summary>
		/// Finish writing a feed.
		/// </summary>
		/// <param name="feed">The feed to write.</param>
		// Token: 0x060016A4 RID: 5796 RVA: 0x00052BEC File Offset: 0x00050DEC
		protected override void EndFeed(ODataFeed feed)
		{
			ODataAtomWriter.AtomFeedScope currentFeedScope = this.CurrentFeedScope;
			if (!currentFeedScope.AuthorWritten && currentFeedScope.EntryCount == 0)
			{
				this.atomEntryAndFeedSerializer.WriteFeedDefaultAuthor();
			}
			this.WriteFeedInstanceAnnotations(feed, currentFeedScope);
			this.atomEntryAndFeedSerializer.WriteFeedNextPageLink(feed);
			if (base.IsTopLevel)
			{
				if (this.atomOutputContext.WritingResponse)
				{
					this.atomEntryAndFeedSerializer.WriteFeedDeltaLink(feed);
				}
			}
			else
			{
				base.ValidateNoDeltaLinkForExpandedFeed(feed);
			}
			this.atomOutputContext.XmlWriter.WriteEndElement();
			this.CheckAndWriteParentNavigationLinkEndForInlineElement();
		}

		/// <summary>
		/// Start writing a navigation link.
		/// </summary>
		/// <param name="navigationLink">The navigation link to write.</param>
		// Token: 0x060016A5 RID: 5797 RVA: 0x00052C6F File Offset: 0x00050E6F
		protected override void WriteDeferredNavigationLink(ODataNavigationLink navigationLink)
		{
			this.WriteNavigationLinkStart(navigationLink, null);
			this.WriteNavigationLinkEnd();
		}

		/// <summary>
		/// Start writing a navigation link with content.
		/// </summary>
		/// <param name="navigationLink">The navigation link to write.</param>
		// Token: 0x060016A6 RID: 5798 RVA: 0x00052C7F File Offset: 0x00050E7F
		protected override void StartNavigationLinkWithContent(ODataNavigationLink navigationLink)
		{
		}

		/// <summary>
		/// Finish writing a navigation link with content.
		/// </summary>
		/// <param name="navigationLink">The navigation link to write.</param>
		// Token: 0x060016A7 RID: 5799 RVA: 0x00052C81 File Offset: 0x00050E81
		protected override void EndNavigationLinkWithContent(ODataNavigationLink navigationLink)
		{
		}

		/// <summary>
		/// Write an entity reference link.
		/// </summary>
		/// <param name="parentNavigationLink">The parent navigation link which is being written around the entity reference link.</param>
		/// <param name="entityReferenceLink">The entity reference link to write.</param>
		// Token: 0x060016A8 RID: 5800 RVA: 0x00052C83 File Offset: 0x00050E83
		protected override void WriteEntityReferenceInNavigationLinkContent(ODataNavigationLink parentNavigationLink, ODataEntityReferenceLink entityReferenceLink)
		{
			this.WriteNavigationLinkStart(parentNavigationLink, entityReferenceLink.Url);
			this.WriteNavigationLinkEnd();
		}

		/// <summary>
		/// Create a new feed scope.
		/// </summary>
		/// <param name="feed">The feed for the new scope.</param>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <param name="skipWriting">true if the content of the scope to create should not be written.</param>
		/// <param name="selectedProperties">The selected properties of this scope.</param>
		/// <returns>The newly create scope.</returns>
		// Token: 0x060016A9 RID: 5801 RVA: 0x00052C98 File Offset: 0x00050E98
		protected override ODataWriterCore.FeedScope CreateFeedScope(ODataFeed feed, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, SelectedPropertiesNode selectedProperties)
		{
			return new ODataAtomWriter.AtomFeedScope(feed, entitySet, entityType, skipWriting, selectedProperties);
		}

		/// <summary>
		/// Create a new entry scope.
		/// </summary>
		/// <param name="entry">The entry for the new scope.</param>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <param name="skipWriting">true if the content of the scope to create should not be written.</param>
		/// <param name="selectedProperties">The selected properties of this scope.</param>
		/// <returns>The newly create scope.</returns>
		// Token: 0x060016AA RID: 5802 RVA: 0x00052CA6 File Offset: 0x00050EA6
		protected override ODataWriterCore.EntryScope CreateEntryScope(ODataEntry entry, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, SelectedPropertiesNode selectedProperties)
		{
			return new ODataAtomWriter.AtomEntryScope(entry, base.GetEntrySerializationInfo(entry), entitySet, entityType, skipWriting, this.atomOutputContext.WritingResponse, this.atomOutputContext.MessageWriterSettings.WriterBehavior, selectedProperties);
		}

		/// <summary>
		/// Writes the collection of <see cref="T:Microsoft.Data.OData.ODataInstanceAnnotation" /> to the ATOM payload.
		/// </summary>
		/// <param name="instanceAnnotations">The collection of <see cref="T:Microsoft.Data.OData.ODataInstanceAnnotation" /> to write.</param>
		/// <param name="tracker">Helper class to track if an annotation has been writen.</param>
		// Token: 0x060016AB RID: 5803 RVA: 0x00052CE0 File Offset: 0x00050EE0
		private void WriteInstanceAnnotations(IEnumerable<ODataInstanceAnnotation> instanceAnnotations, InstanceAnnotationWriteTracker tracker)
		{
			IEnumerable<AtomInstanceAnnotation> enumerable = instanceAnnotations.Select<ODataInstanceAnnotation, AtomInstanceAnnotation>((ODataInstanceAnnotation instanceAnnotation) => AtomInstanceAnnotation.CreateFrom(instanceAnnotation, null));
			this.atomEntryAndFeedSerializer.WriteInstanceAnnotations(enumerable, tracker);
		}

		/// <summary>
		/// Writes the collection of <see cref="T:Microsoft.Data.OData.ODataInstanceAnnotation" /> for the given <paramref name="feed" /> to the ATOM payload.
		/// </summary>
		/// <param name="feed">The feed to write the <see cref="T:Microsoft.Data.OData.ODataInstanceAnnotation" /> for.</param>
		/// <param name="currentFeedScope">The current feed scope.</param>
		// Token: 0x060016AC RID: 5804 RVA: 0x00052D1E File Offset: 0x00050F1E
		private void WriteFeedInstanceAnnotations(ODataFeed feed, ODataAtomWriter.AtomFeedScope currentFeedScope)
		{
			if (base.IsTopLevel)
			{
				this.WriteInstanceAnnotations(feed.InstanceAnnotations, currentFeedScope.InstanceAnnotationWriteTracker);
				return;
			}
			if (feed.InstanceAnnotations.Count > 0)
			{
				throw new ODataException(Strings.ODataJsonLightWriter_InstanceAnnotationNotSupportedOnExpandedFeed);
			}
		}

		/// <summary>
		/// Write the content of the given entry.
		/// </summary>
		/// <param name="entry">The entry for which to write properties.</param>
		/// <param name="entryType">The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> of the entry (or null if not metadata is available).</param>
		/// <param name="propertiesValueCache">The cache of properties.</param>
		/// <param name="rootSourcePathSegment">The root of the EPM source tree, if there's an EPM applied.</param>
		/// <param name="projectedProperties">Set of projected properties, or null if all properties should be written.</param>
		// Token: 0x060016AD RID: 5805 RVA: 0x00052D54 File Offset: 0x00050F54
		private void WriteEntryContent(ODataEntry entry, IEdmEntityType entryType, EntryPropertiesValueCache propertiesValueCache, EpmSourcePathSegment rootSourcePathSegment, ProjectedPropertiesAnnotation projectedProperties)
		{
			ODataStreamReferenceValue mediaResource = entry.MediaResource;
			if (mediaResource == null)
			{
				this.atomOutputContext.XmlWriter.WriteStartElement("", "content", "http://www.w3.org/2005/Atom");
				this.atomOutputContext.XmlWriter.WriteAttributeString("type", "application/xml");
				this.atomEntryAndFeedSerializer.WriteProperties(entryType, propertiesValueCache.EntryProperties, false, new Action(this.atomEntryAndFeedSerializer.WriteEntryPropertiesStart), new Action(this.atomEntryAndFeedSerializer.WriteEntryPropertiesEnd), base.DuplicatePropertyNamesChecker, propertiesValueCache, rootSourcePathSegment, projectedProperties);
				this.atomOutputContext.XmlWriter.WriteEndElement();
				return;
			}
			WriterValidationUtils.ValidateStreamReferenceValue(mediaResource, true);
			this.atomEntryAndFeedSerializer.WriteEntryMediaEditLink(mediaResource);
			if (mediaResource.ReadLink != null)
			{
				this.atomOutputContext.XmlWriter.WriteStartElement("", "content", "http://www.w3.org/2005/Atom");
				this.atomOutputContext.XmlWriter.WriteAttributeString("type", mediaResource.ContentType);
				this.atomOutputContext.XmlWriter.WriteAttributeString("src", this.atomEntryAndFeedSerializer.UriToUrlAttributeValue(mediaResource.ReadLink));
				this.atomOutputContext.XmlWriter.WriteEndElement();
			}
			this.atomEntryAndFeedSerializer.WriteProperties(entryType, propertiesValueCache.EntryProperties, false, new Action(this.atomEntryAndFeedSerializer.WriteEntryPropertiesStart), new Action(this.atomEntryAndFeedSerializer.WriteEntryPropertiesEnd), base.DuplicatePropertyNamesChecker, propertiesValueCache, rootSourcePathSegment, projectedProperties);
		}

		/// <summary>
		/// Writes the navigation link start atom:link element including the m:inline element if there's a parent navigation link.
		/// </summary>
		// Token: 0x060016AE RID: 5806 RVA: 0x00052ECC File Offset: 0x000510CC
		private void CheckAndWriteParentNavigationLinkStartForInlineElement()
		{
			ODataNavigationLink parentNavigationLink = base.ParentNavigationLink;
			if (parentNavigationLink != null)
			{
				this.WriteNavigationLinkStart(parentNavigationLink, null);
				this.atomOutputContext.XmlWriter.WriteStartElement("m", "inline", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			}
		}

		/// <summary>
		/// Writes the navigation link end m:inline and end atom:link elements if there's a parent navigation link.
		/// </summary>
		// Token: 0x060016AF RID: 5807 RVA: 0x00052F0C File Offset: 0x0005110C
		private void CheckAndWriteParentNavigationLinkEndForInlineElement()
		{
			ODataNavigationLink parentNavigationLink = base.ParentNavigationLink;
			if (parentNavigationLink != null)
			{
				this.atomOutputContext.XmlWriter.WriteEndElement();
				this.WriteNavigationLinkEnd();
			}
		}

		/// <summary>
		/// Writes the navigation link's start element and atom metadata.
		/// </summary>
		/// <param name="navigationLink">The navigation link to write.</param>
		/// <param name="navigationLinkUrlOverride">Url to use for the navigation link. If this is specified the Url property on the <paramref name="navigationLink" />
		/// will be ignored. If this parameter is null, the Url from the navigation link is used.</param>
		// Token: 0x060016B0 RID: 5808 RVA: 0x00052F39 File Offset: 0x00051139
		private void WriteNavigationLinkStart(ODataNavigationLink navigationLink, Uri navigationLinkUrlOverride)
		{
			WriterValidationUtils.ValidateNavigationLinkHasCardinality(navigationLink);
			WriterValidationUtils.ValidateNavigationLinkUrlPresent(navigationLink);
			this.atomEntryAndFeedSerializer.WriteNavigationLinkStart(navigationLink, navigationLinkUrlOverride);
		}

		/// <summary>
		/// Writes custom extensions and the end element for a navigation link
		/// </summary>
		// Token: 0x060016B1 RID: 5809 RVA: 0x00052F54 File Offset: 0x00051154
		private void WriteNavigationLinkEnd()
		{
			this.atomOutputContext.XmlWriter.WriteEndElement();
		}

		/// <summary>
		/// Determines if XML customization should be applied to the entry and applies it.
		/// </summary>
		/// <param name="entry">The entry to apply the customization to.</param>
		/// <remarks>This method must be called before anything is written for the entry in question.</remarks>
		// Token: 0x060016B2 RID: 5810 RVA: 0x00052F68 File Offset: 0x00051168
		private void StartEntryXmlCustomization(ODataEntry entry)
		{
			if (this.atomOutputContext.MessageWriterSettings.AtomStartEntryXmlCustomizationCallback != null)
			{
				XmlWriter xmlWriter = this.atomOutputContext.MessageWriterSettings.AtomStartEntryXmlCustomizationCallback(entry, this.atomOutputContext.XmlWriter);
				if (xmlWriter != null)
				{
					if (object.ReferenceEquals(this.atomOutputContext.XmlWriter, xmlWriter))
					{
						throw new ODataException(Strings.ODataAtomWriter_StartEntryXmlCustomizationCallbackReturnedSameInstance);
					}
				}
				else
				{
					xmlWriter = this.atomOutputContext.XmlWriter;
				}
				this.atomOutputContext.PushCustomWriter(xmlWriter);
			}
		}

		/// <summary>
		/// Ends XML customization for the entry (if one was applied).
		/// </summary>
		/// <param name="entry">The entry to end the customization for.</param>
		/// <remarks>This method must be called after all the XML for a given entry is written.</remarks>
		// Token: 0x060016B3 RID: 5811 RVA: 0x00052FE4 File Offset: 0x000511E4
		private void EndEntryXmlCustomization(ODataEntry entry)
		{
			if (this.atomOutputContext.MessageWriterSettings.AtomStartEntryXmlCustomizationCallback != null)
			{
				XmlWriter xmlWriter = this.atomOutputContext.PopCustomWriter();
				if (!object.ReferenceEquals(this.atomOutputContext.XmlWriter, xmlWriter))
				{
					this.atomOutputContext.MessageWriterSettings.AtomEndEntryXmlCustomizationCallback(entry, xmlWriter, this.atomOutputContext.XmlWriter);
				}
			}
		}

		/// <summary>Value for the atom:updated element.</summary>
		/// <remarks>
		/// The writer will use the same default value for the atom:updated element in a given payload. While there is no requirement for this,
		/// it saves us from re-querying the system time and converting it to string every time we write an item.
		/// </remarks>
		// Token: 0x04000928 RID: 2344
		private readonly string updatedTime = ODataAtomConvert.ToAtomString(DateTimeOffset.UtcNow);

		/// <summary>The output context to write to.</summary>
		// Token: 0x04000929 RID: 2345
		private readonly ODataAtomOutputContext atomOutputContext;

		/// <summary>The serializer to write payload with.</summary>
		// Token: 0x0400092A RID: 2346
		private readonly ODataAtomEntryAndFeedSerializer atomEntryAndFeedSerializer;

		/// <summary>
		/// Enumeration of ATOM element flags, used to keep track of which elements were already written.
		/// </summary>
		// Token: 0x0200029F RID: 671
		private enum AtomElement
		{
			/// <summary>The atom:id element.</summary>
			// Token: 0x0400092D RID: 2349
			Id = 1,
			/// <summary>The atom:link with rel='self'.</summary>
			// Token: 0x0400092E RID: 2350
			ReadLink,
			/// <summary>The atom:link with rel='edit'.</summary>
			// Token: 0x0400092F RID: 2351
			EditLink = 4
		}

		/// <summary>
		/// A scope for an feed.
		/// </summary>
		// Token: 0x020002A0 RID: 672
		private sealed class AtomFeedScope : ODataWriterCore.FeedScope
		{
			/// <summary>
			/// Constructor to create a new feed scope.
			/// </summary>
			/// <param name="feed">The feed for the new scope.</param>
			/// <param name="entitySet">The entity set we are going to write entities for.</param>
			/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
			/// <param name="skipWriting">true if the content of the scope to create should not be written.</param>
			/// <param name="selectedProperties">The selected properties of this scope.</param>
			// Token: 0x060016B5 RID: 5813 RVA: 0x00053044 File Offset: 0x00051244
			internal AtomFeedScope(ODataFeed feed, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, SelectedPropertiesNode selectedProperties)
				: base(feed, entitySet, entityType, skipWriting, selectedProperties)
			{
			}

			/// <summary>
			/// true if the author element was already written, false otherwise.
			/// </summary>
			// Token: 0x17000490 RID: 1168
			// (get) Token: 0x060016B6 RID: 5814 RVA: 0x00053053 File Offset: 0x00051253
			// (set) Token: 0x060016B7 RID: 5815 RVA: 0x0005305B File Offset: 0x0005125B
			internal bool AuthorWritten
			{
				get
				{
					return this.authorWritten;
				}
				set
				{
					this.authorWritten = value;
				}
			}

			/// <summary>true if the author element was already written, false otherwise.</summary>
			// Token: 0x04000930 RID: 2352
			private bool authorWritten;
		}

		/// <summary>
		/// A scope for an entry in ATOM writer.
		/// </summary>
		// Token: 0x020002A1 RID: 673
		private sealed class AtomEntryScope : ODataWriterCore.EntryScope
		{
			/// <summary>
			/// Constructor to create a new entry scope.
			/// </summary>
			/// <param name="entry">The entry for the new scope.</param>
			/// <param name="serializationInfo">The serialization info for the current entry.</param>
			/// <param name="entitySet">The entity set we are going to write entities for.</param>
			/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
			/// <param name="skipWriting">true if the content of the scope to create should not be written.</param>
			/// <param name="writingResponse">true if we are writing a response, false if it's a request.</param>
			/// <param name="writerBehavior">The <see cref="T:Microsoft.Data.OData.ODataWriterBehavior" /> instance controlling the behavior of the writer.</param>
			/// <param name="selectedProperties">The selected properties of this scope.</param>
			// Token: 0x060016B8 RID: 5816 RVA: 0x00053064 File Offset: 0x00051264
			internal AtomEntryScope(ODataEntry entry, ODataFeedAndEntrySerializationInfo serializationInfo, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, bool writingResponse, ODataWriterBehavior writerBehavior, SelectedPropertiesNode selectedProperties)
				: base(entry, serializationInfo, entitySet, entityType, skipWriting, writingResponse, writerBehavior, selectedProperties)
			{
			}

			/// <summary>
			/// Marks the <paramref name="atomElement" /> as written in this entry scope.
			/// </summary>
			/// <param name="atomElement">The ATOM element which was written.</param>
			// Token: 0x060016B9 RID: 5817 RVA: 0x00053084 File Offset: 0x00051284
			internal void SetWrittenElement(ODataAtomWriter.AtomElement atomElement)
			{
				this.alreadyWrittenElements |= (int)atomElement;
			}

			/// <summary>
			/// Determines if the <paramref name="atomElement" /> was already written for this entry scope.
			/// </summary>
			/// <param name="atomElement">The ATOM element to test for.</param>
			/// <returns>true if the <paramref name="atomElement" /> was already written for this entry scope; false otherwise.</returns>
			// Token: 0x060016BA RID: 5818 RVA: 0x00053094 File Offset: 0x00051294
			internal bool IsElementWritten(ODataAtomWriter.AtomElement atomElement)
			{
				return (this.alreadyWrittenElements & (int)atomElement) == (int)atomElement;
			}

			/// <summary>Bit field of the ATOM elements written so far.</summary>
			// Token: 0x04000931 RID: 2353
			private int alreadyWrittenElements;
		}
	}
}
