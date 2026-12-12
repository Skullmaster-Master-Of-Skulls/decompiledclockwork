using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Evaluation;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData reader for the JsonLight format.
	/// </summary>
	// Token: 0x0200019C RID: 412
	internal sealed class ODataJsonLightReader : ODataReaderCoreAsync
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightInputContext">The input to read the payload from.</param>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedEntityType">The expected entity type for the entry to be read (in case of entry reader) or entries in the feed to be read (in case of feed reader).</param>
		/// <param name="readingFeed">true if the reader is created for reading a feed; false when it is created for reading an entry.</param>
		/// <param name="listener">If not null, the Json reader will notify the implementer of the interface of relevant state changes in the Json reader.</param>
		// Token: 0x06000C74 RID: 3188 RVA: 0x0002B111 File Offset: 0x00029311
		internal ODataJsonLightReader(ODataJsonLightInputContext jsonLightInputContext, IEdmEntitySet entitySet, IEdmEntityType expectedEntityType, bool readingFeed, IODataReaderWriterListener listener)
			: base(jsonLightInputContext, readingFeed, listener)
		{
			this.jsonLightInputContext = jsonLightInputContext;
			this.jsonLightEntryAndFeedDeserializer = new ODataJsonLightEntryAndFeedDeserializer(jsonLightInputContext);
			this.topLevelScope = new ODataJsonLightReader.JsonLightTopLevelScope(entitySet, expectedEntityType);
			base.EnterScope(this.topLevelScope);
		}

		/// <summary>
		/// Returns the current entry state.
		/// </summary>
		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x0002B14A File Offset: 0x0002934A
		private IODataJsonLightReaderEntryState CurrentEntryState
		{
			get
			{
				return (IODataJsonLightReaderEntryState)base.CurrentScope;
			}
		}

		/// <summary>
		/// Returns current scope cast to JsonLightFeedScope
		/// </summary>
		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x0002B157 File Offset: 0x00029357
		private ODataJsonLightReader.JsonLightFeedScope CurrentJsonLightFeedScope
		{
			get
			{
				return (ODataJsonLightReader.JsonLightFeedScope)base.CurrentScope;
			}
		}

		/// <summary>
		/// Returns current scope cast to JsonLightNavigationLinkScope
		/// </summary>
		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x0002B164 File Offset: 0x00029364
		private ODataJsonLightReader.JsonLightNavigationLinkScope CurrentJsonLightNavigationLinkScope
		{
			get
			{
				return (ODataJsonLightReader.JsonLightNavigationLinkScope)base.CurrentScope;
			}
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'Start'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet when not reading a nested payload.
		/// Post-Condition: when reading a feed:    the reader is positioned on the first item in the feed or the end array node of an empty feed
		///                 when reading an entry:  the first node of the first navigation link value, null for a null expanded link or an end object 
		///                                         node if there are no navigation links.
		/// </remarks>
		// Token: 0x06000C78 RID: 3192 RVA: 0x0002B174 File Offset: 0x00029374
		protected override bool ReadAtStartImplementation()
		{
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = this.jsonLightInputContext.CreateDuplicatePropertyNamesChecker();
			ODataPayloadKind odataPayloadKind = (base.ReadingFeed ? ODataPayloadKind.Feed : ODataPayloadKind.Entry);
			this.jsonLightEntryAndFeedDeserializer.ReadPayloadStart(odataPayloadKind, duplicatePropertyNamesChecker, base.IsReadingNestedPayload, false);
			return this.ReadAtStartImplementationSynchronously(duplicatePropertyNamesChecker);
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'Start'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet when not reading a nested payload.
		/// Post-Condition: when reading a feed:    the reader is positioned on the first item in the feed or the end array node of an empty feed
		///                 when reading an entry:  the first node of the first navigation link value, null for a null expanded link or an end object 
		///                                         node if there are no navigation links.
		/// </remarks>
		// Token: 0x06000C79 RID: 3193 RVA: 0x0002B1D0 File Offset: 0x000293D0
		protected override Task<bool> ReadAtStartImplementationAsync()
		{
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = this.jsonLightInputContext.CreateDuplicatePropertyNamesChecker();
			ODataPayloadKind odataPayloadKind = (base.ReadingFeed ? ODataPayloadKind.Feed : ODataPayloadKind.Entry);
			return this.jsonLightEntryAndFeedDeserializer.ReadPayloadStartAsync(odataPayloadKind, duplicatePropertyNamesChecker, base.IsReadingNestedPayload, false).FollowOnSuccessWith<bool>((Task t) => this.ReadAtStartImplementationSynchronously(duplicatePropertyNamesChecker));
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'FeedStart'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  Any start node            - The first entry in the feed
		///                 JsonNodeType.EndArray     - The end of the feed
		/// Post-Condition: The reader is positioned over the StartObject node of the first entry in the feed or 
		///                 on the node following the feed end in case of an empty feed
		/// </remarks>
		// Token: 0x06000C7A RID: 3194 RVA: 0x0002B232 File Offset: 0x00029432
		protected override bool ReadAtFeedStartImplementation()
		{
			return this.ReadAtFeedStartImplementationSynchronously();
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'FeedStart'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  Any start node            - The first entry in the feed
		///                 JsonNodeType.EndArray     - The end of the feed
		/// Post-Condition: The reader is positioned over the StartObject node of the first entry in the feed or 
		///                 on the node following the feed end in case of an empty feed
		/// </remarks>
		// Token: 0x06000C7B RID: 3195 RVA: 0x0002B23A File Offset: 0x0002943A
		protected override Task<bool> ReadAtFeedStartImplementationAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadAtFeedStartImplementationSynchronously));
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'FeedEnd'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition: JsonNodeType.Property        if the feed has further instance or property annotations after the feed property
		///                JsonNodeType.EndObject       if the feed has no further instance or property annotations after the feed property
		/// Post-Condition: JsonNodeType.EndOfInput     for a top-level feed when not reading a nested payload
		///                 JsonNodeType.Property       more properties exist on the owning entry after the expanded link containing the feed
		///                 JsonNodeType.EndObject      no further properties exist on the owning entry after the expanded link containing the feed
		///                 JsonNodeType.EndArray       end of expanded link in request, in this case the feed doesn't actually own the array object and it won't read it.
		///                 Any                         in case of expanded feed in request, this might be the next item in the expanded array, which is not an entry
		/// </remarks>
		// Token: 0x06000C7C RID: 3196 RVA: 0x0002B24D File Offset: 0x0002944D
		protected override bool ReadAtFeedEndImplementation()
		{
			return this.ReadAtFeedEndImplementationSynchronously();
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'FeedEnd'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition: JsonNodeType.Property        if the feed has further instance or property annotations after the feed property
		///                JsonNodeType.EndObject       if the feed has no further instance or property annotations after the feed property
		/// Post-Condition: JsonNodeType.EndOfInput     for a top-level feed when not reading a nested payload
		///                 JsonNodeType.Property       more properties exist on the owning entry after the expanded link containing the feed
		///                 JsonNodeType.EndObject      no further properties exist on the owning entry after the expanded link containing the feed
		///                 JsonNodeType.EndArray       end of expanded link in request, in this case the feed doesn't actually own the array object and it won't read it.
		///                 Any                         in case of expanded feed in request, this might be the next item in the expanded array, which is not an entry
		/// </remarks>
		// Token: 0x06000C7D RID: 3197 RVA: 0x0002B255 File Offset: 0x00029455
		protected override Task<bool> ReadAtFeedEndImplementationAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadAtFeedEndImplementationSynchronously));
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'EntryStart'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject            Start of the expanded entry of the navigation link to read next.
		///                 JsonNodeType.StartArray             Start of the expanded feed of the navigation link to read next.
		///                 JsonNodeType.PrimitiveValue (null)  Expanded null entry of the navigation link to read next.
		///                 JsonNodeType.Property               The next property after a deferred link or entity reference link
		///                 JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		/// Post-Condition: JsonNodeType.StartObject            Start of the expanded entry of the navigation link to read next.
		///                 JsonNodeType.StartArray             Start of the expanded feed of the navigation link to read next.
		///                 JsonNodeType.PrimitiveValue (null)  Expanded null entry of the navigation link to read next.
		///                 JsonNodeType.Property               The next property after a deferred link or entity reference link
		///                 JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		/// </remarks>
		// Token: 0x06000C7E RID: 3198 RVA: 0x0002B268 File Offset: 0x00029468
		protected override bool ReadAtEntryStartImplementation()
		{
			return this.ReadAtEntryStartImplementationSynchronously();
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'EntryStart'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject            Start of the expanded entry of the navigation link to read next.
		///                 JsonNodeType.StartArray             Start of the expanded feed of the navigation link to read next.
		///                 JsonNodeType.PrimitiveValue (null)  Expanded null entry of the navigation link to read next.
		///                 JsonNodeType.Property               The next property after a deferred link or entity reference link
		///                 JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		/// Post-Condition: JsonNodeType.StartObject            Start of the expanded entry of the navigation link to read next.
		///                 JsonNodeType.StartArray             Start of the expanded feed of the navigation link to read next.
		///                 JsonNodeType.PrimitiveValue (null)  Expanded null entry of the navigation link to read next.
		///                 JsonNodeType.Property               The next property after a deferred link or entity reference link
		///                 JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		/// </remarks>
		// Token: 0x06000C7F RID: 3199 RVA: 0x0002B270 File Offset: 0x00029470
		protected override Task<bool> ReadAtEntryStartImplementationAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadAtEntryStartImplementationSynchronously));
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'EntryEnd'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.EndObject              end of object of the entry
		///                 JsonNodeType.PrimitiveValue (null)  end of null expanded entry
		/// Post-Condition: The reader is positioned on the first node after the entry's end-object node
		/// </remarks>
		// Token: 0x06000C80 RID: 3200 RVA: 0x0002B283 File Offset: 0x00029483
		protected override bool ReadAtEntryEndImplementation()
		{
			return this.ReadAtEntryEndImplementationSynchronously();
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'EntryEnd'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.EndObject              end of object of the entry
		///                 JsonNodeType.PrimitiveValue (null)  end of null expanded entry
		/// Post-Condition: The reader is positioned on the first node after the entry's end-object node
		/// </remarks>
		// Token: 0x06000C81 RID: 3201 RVA: 0x0002B28B File Offset: 0x0002948B
		protected override Task<bool> ReadAtEntryEndImplementationAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadAtEntryEndImplementationSynchronously));
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'NavigationLinkStart'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject            start of an expanded entry
		///                 JsonNodeType.StartArray             start of an expanded feed
		///                 JsonNodeType.PrimitiveValue (null)  expanded null entry
		///                 JsonNodeType.Property               deferred link with more properties in owning entry
		///                 JsonNodeType.EndObject              deferred link as last property of the owning entry
		/// Post-Condition: JsonNodeType.StartArray:            start of expanded entry
		///                 JsonNodeType.StartObject            start of expanded feed
		///                 JsonNodeType.PrimitiveValue (null)  expanded null entry
		///                 JsonNodeType.Property               deferred link with more properties in owning entry
		///                 JsonNodeType.EndObject              deferred link as last property of the owning entry
		/// </remarks>
		// Token: 0x06000C82 RID: 3202 RVA: 0x0002B29E File Offset: 0x0002949E
		protected override bool ReadAtNavigationLinkStartImplementation()
		{
			return this.ReadAtNavigationLinkStartImplementationSynchronously();
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'NavigationLinkStart'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject            start of an expanded entry
		///                 JsonNodeType.StartArray             start of an expanded feed
		///                 JsonNodeType.PrimitiveValue (null)  expanded null entry
		///                 JsonNodeType.Property               deferred link with more properties in owning entry
		///                 JsonNodeType.EndObject              deferred link as last property of the owning entry
		/// Post-Condition: JsonNodeType.StartArray:            start of expanded entry
		///                 JsonNodeType.StartObject            start of expanded feed
		///                 JsonNodeType.PrimitiveValue (null)  expanded null entry
		///                 JsonNodeType.Property               deferred link with more properties in owning entry
		///                 JsonNodeType.EndObject              deferred link as last property of the owning entry
		/// </remarks>
		// Token: 0x06000C83 RID: 3203 RVA: 0x0002B2A6 File Offset: 0x000294A6
		protected override Task<bool> ReadAtNavigationLinkStartImplementationAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadAtNavigationLinkStartImplementationSynchronously));
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'NavigationLinkEnd'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.EndObject:         navigation link is last property in owning entry
		///                 JsonNodeType.Property:          there are more properties after the navigation link in the owning entry
		/// Post-Condition: JsonNodeType.StartObject        start of the expanded entry navigation link to read next
		///                 JsonNodeType.StartArray         start of the expanded feed navigation link to read next
		///                 JsonNoteType.Primitive (null)   expanded null entry navigation link to read next
		///                 JsonNoteType.Property           property after deferred link or entity reference link
		///                 JsonNodeType.EndObject          end of the parent entry
		/// </remarks>
		// Token: 0x06000C84 RID: 3204 RVA: 0x0002B2B9 File Offset: 0x000294B9
		protected override bool ReadAtNavigationLinkEndImplementation()
		{
			return this.ReadAtNavigationLinkEndImplementationSynchronously();
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'NavigationLinkEnd'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.EndObject:         navigation link is last property in owning entry
		///                 JsonNodeType.Property:          there are more properties after the navigation link in the owning entry
		/// Post-Condition: JsonNodeType.StartObject        start of the expanded entry navigation link to read next
		///                 JsonNodeType.StartArray         start of the expanded feed navigation link to read next
		///                 JsonNoteType.Primitive (null)   expanded null entry navigation link to read next
		///                 JsonNoteType.Property           property after deferred link or entity reference link
		///                 JsonNodeType.EndObject          end of the parent entry
		/// </remarks>
		// Token: 0x06000C85 RID: 3205 RVA: 0x0002B2C1 File Offset: 0x000294C1
		protected override Task<bool> ReadAtNavigationLinkEndImplementationAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadAtNavigationLinkEndImplementationSynchronously));
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'EntityReferenceLink'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// This method doesn't move the reader
		/// Pre-Condition:  JsonNodeType.EndObject:         expanded link property is last property in owning entry
		///                 JsonNodeType.Property:          there are more properties after the expanded link property in the owning entry
		///                 Any:                            expanded collection link - the node after the entity reference link.
		/// Post-Condition: JsonNodeType.EndObject:         expanded link property is last property in owning entry
		///                 JsonNodeType.Property:          there are more properties after the expanded link property in the owning entry
		///                 Any:                            expanded collection link - the node after the entity reference link.
		/// </remarks>
		// Token: 0x06000C86 RID: 3206 RVA: 0x0002B2D4 File Offset: 0x000294D4
		protected override bool ReadAtEntityReferenceLink()
		{
			return this.ReadAtEntityReferenceLinkSynchronously();
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'EntityReferenceLink'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// This method doesn't move the reader
		/// Pre-Condition:  JsonNodeType.EndObject:         expanded link property is last property in owning entry
		///                 JsonNodeType.Property:          there are more properties after the expanded link property in the owning entry
		///                 Any:                            expanded collection link - the node after the entity reference link.
		/// Post-Condition: JsonNodeType.EndObject:         expanded link property is last property in owning entry
		///                 JsonNodeType.Property:          there are more properties after the expanded link property in the owning entry
		///                 Any:                            expanded collection link - the node after the entity reference link.
		/// </remarks>
		// Token: 0x06000C87 RID: 3207 RVA: 0x0002B2DC File Offset: 0x000294DC
		protected override Task<bool> ReadAtEntityReferenceLinkAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadAtEntityReferenceLinkSynchronously));
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'Start'.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use for the top-level scope.</param>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet when not reading a nested payload.
		/// Post-Condition: when reading a feed:    the reader is positioned on the first item in the feed or the end array node of an empty feed
		///                 when reading an entry:  the first node of the first navigation link value, null for a null expanded link or an end object 
		///                                         node if there are no navigation links.
		/// </remarks>
		// Token: 0x06000C88 RID: 3208 RVA: 0x0002B2F0 File Offset: 0x000294F0
		private bool ReadAtStartImplementationSynchronously(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			if (this.jsonLightInputContext.ReadingResponse)
			{
				ReaderValidationUtils.ValidateFeedOrEntryMetadataUri(this.jsonLightEntryAndFeedDeserializer.MetadataUriParseResult, base.CurrentScope);
			}
			string text = ((this.jsonLightEntryAndFeedDeserializer.MetadataUriParseResult == null) ? null : this.jsonLightEntryAndFeedDeserializer.MetadataUriParseResult.SelectQueryOption);
			SelectedPropertiesNode selectedPropertiesNode = SelectedPropertiesNode.Create(text);
			if (base.ReadingFeed)
			{
				ODataFeed odataFeed = new ODataFeed();
				this.topLevelScope.DuplicatePropertyNamesChecker = duplicatePropertyNamesChecker;
				bool flag = this.jsonLightInputContext.JsonReader is ReorderingJsonReader;
				this.jsonLightEntryAndFeedDeserializer.ReadTopLevelFeedAnnotations(odataFeed, duplicatePropertyNamesChecker, true, flag);
				this.ReadFeedStart(odataFeed, selectedPropertiesNode);
				return true;
			}
			this.ReadEntryStart(duplicatePropertyNamesChecker, selectedPropertiesNode);
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'FeedStart'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  Any start node            - The first entry in the feed
		///                 JsonNodeType.EndArray     - The end of the feed
		/// Post-Condition: The reader is positioned over the StartObject node of the first entry in the feed or 
		///                 on the node following the feed end in case of an empty feed
		/// </remarks>
		// Token: 0x06000C89 RID: 3209 RVA: 0x0002B398 File Offset: 0x00029598
		private bool ReadAtFeedStartImplementationSynchronously()
		{
			JsonNodeType nodeType = this.jsonLightEntryAndFeedDeserializer.JsonReader.NodeType;
			if (nodeType != JsonNodeType.StartObject)
			{
				if (nodeType != JsonNodeType.EndArray)
				{
					throw new ODataException(Strings.ODataJsonReader_CannotReadEntriesOfFeed(this.jsonLightEntryAndFeedDeserializer.JsonReader.NodeType));
				}
				this.ReadFeedEnd();
			}
			else
			{
				this.ReadEntryStart(null, this.CurrentJsonLightFeedScope.SelectedProperties);
			}
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'FeedEnd'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition: JsonNodeType.Property        if the feed has further instance or property annotations after the feed property
		///                JsonNodeType.EndObject       if the feed has no further instance or property annotations after the feed property
		/// Post-Condition: JsonNodeType.EndOfInput     for a top-level feed when not reading a nested payload
		///                 JsonNodeType.Property       more properties exist on the owning entry after the expanded link containing the feed
		///                 JsonNodeType.EndObject      no further properties exist on the owning entry after the expanded link containing the feed
		///                 JsonNodeType.EndArray       end of expanded link in request, in this case the feed doesn't actually own the array object and it won't read it.
		///                 Any                         in case of expanded feed in request, this might be the next item in the expanded array, which is not an entry
		/// </remarks>
		// Token: 0x06000C8A RID: 3210 RVA: 0x0002B400 File Offset: 0x00029600
		private bool ReadAtFeedEndImplementationSynchronously()
		{
			bool isTopLevel = base.IsTopLevel;
			base.PopScope(ODataReaderState.FeedEnd);
			if (isTopLevel)
			{
				this.jsonLightEntryAndFeedDeserializer.JsonReader.Read();
				this.jsonLightEntryAndFeedDeserializer.ReadPayloadEnd(base.IsReadingNestedPayload);
				this.ReplaceScope(ODataReaderState.Completed);
				return false;
			}
			this.ReadExpandedNavigationLinkEnd(true);
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'EntryStart'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject            Start of the expanded entry of the navigation link to read next.
		///                 JsonNodeType.StartArray             Start of the expanded feed of the navigation link to read next.
		///                 JsonNodeType.PrimitiveValue (null)  Expanded null entry of the navigation link to read next.
		///                 JsonNodeType.Property               The next property after a deferred link or entity reference link
		///                 JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		/// Post-Condition: JsonNodeType.StartObject            Start of the expanded entry of the navigation link to read next.
		///                 JsonNodeType.StartArray             Start of the expanded feed of the navigation link to read next.
		///                 JsonNodeType.PrimitiveValue (null)  Expanded null entry of the navigation link to read next.
		///                 JsonNodeType.Property               The next property after a deferred link or entity reference link
		///                 JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		/// </remarks>
		// Token: 0x06000C8B RID: 3211 RVA: 0x0002B454 File Offset: 0x00029654
		private bool ReadAtEntryStartImplementationSynchronously()
		{
			if (base.CurrentEntry == null)
			{
				this.EndEntry();
			}
			else if (this.jsonLightInputContext.UseServerApiBehavior)
			{
				ODataJsonLightReaderNavigationLinkInfo odataJsonLightReaderNavigationLinkInfo = this.jsonLightEntryAndFeedDeserializer.ReadEntryContent(this.CurrentEntryState);
				if (odataJsonLightReaderNavigationLinkInfo != null)
				{
					this.StartNavigationLink(odataJsonLightReaderNavigationLinkInfo);
				}
				else
				{
					this.EndEntry();
				}
			}
			else if (this.CurrentEntryState.FirstNavigationLinkInfo != null)
			{
				this.StartNavigationLink(this.CurrentEntryState.FirstNavigationLinkInfo);
			}
			else
			{
				this.EndEntry();
			}
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'EntryEnd'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.EndObject              end of object of the entry
		///                 JsonNodeType.PrimitiveValue (null)  end of null expanded entry
		/// Post-Condition: The reader is positioned on the first node after the entry's end-object node
		/// </remarks>
		// Token: 0x06000C8C RID: 3212 RVA: 0x0002B4CC File Offset: 0x000296CC
		private bool ReadAtEntryEndImplementationSynchronously()
		{
			bool isTopLevel = base.IsTopLevel;
			bool isExpandedLinkContent = base.IsExpandedLinkContent;
			base.PopScope(ODataReaderState.EntryEnd);
			this.jsonLightEntryAndFeedDeserializer.JsonReader.Read();
			JsonNodeType nodeType = this.jsonLightEntryAndFeedDeserializer.JsonReader.NodeType;
			bool flag = true;
			if (isTopLevel)
			{
				this.jsonLightEntryAndFeedDeserializer.ReadPayloadEnd(base.IsReadingNestedPayload);
				this.ReplaceScope(ODataReaderState.Completed);
				flag = false;
			}
			else if (isExpandedLinkContent)
			{
				this.ReadExpandedNavigationLinkEnd(false);
			}
			else
			{
				JsonNodeType jsonNodeType = nodeType;
				if (jsonNodeType != JsonNodeType.StartObject)
				{
					if (jsonNodeType != JsonNodeType.EndArray)
					{
						throw new ODataException(Strings.ODataJsonReader_CannotReadEntriesOfFeed(this.jsonLightEntryAndFeedDeserializer.JsonReader.NodeType));
					}
					this.ReadFeedEnd();
				}
				else
				{
					this.ReadEntryStart(null, this.CurrentJsonLightFeedScope.SelectedProperties);
				}
			}
			return flag;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'NavigationLinkStart'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject            start of an expanded entry
		///                 JsonNodeType.StartArray             start of an expanded feed
		///                 JsonNodeType.PrimitiveValue (null)  expanded null entry
		///                 JsonNodeType.Property               deferred link with more properties in owning entry
		///                 JsonNodeType.EndObject              deferred link as last property of the owning entry or
		///                                                     reporting projected navigation links missing in the payload
		/// Post-Condition: JsonNodeType.StartArray:            start of expanded entry
		///                 JsonNodeType.StartObject            start of expanded feed
		///                 JsonNodeType.PrimitiveValue (null)  expanded null entry
		///                 JsonNodeType.Property               deferred link with more properties in owning entry
		///                 JsonNodeType.EndObject              deferred link as last property of the owning entry or
		///                                                     reporting projected navigation links missing in the payload
		/// </remarks>
		// Token: 0x06000C8D RID: 3213 RVA: 0x0002B58C File Offset: 0x0002978C
		private bool ReadAtNavigationLinkStartImplementationSynchronously()
		{
			ODataNavigationLink currentNavigationLink = base.CurrentNavigationLink;
			IODataJsonLightReaderEntryState iodataJsonLightReaderEntryState = (IODataJsonLightReaderEntryState)base.LinkParentEntityScope;
			if (this.jsonLightInputContext.ReadingResponse)
			{
				if (iodataJsonLightReaderEntryState.ProcessingMissingProjectedNavigationLinks)
				{
					this.ReplaceScope(ODataReaderState.NavigationLinkEnd);
				}
				else if (!this.jsonLightEntryAndFeedDeserializer.JsonReader.IsOnValueNode())
				{
					ReaderUtils.CheckForDuplicateNavigationLinkNameAndSetAssociationLink(iodataJsonLightReaderEntryState.DuplicatePropertyNamesChecker, currentNavigationLink, false, currentNavigationLink.IsCollection);
					iodataJsonLightReaderEntryState.NavigationPropertiesRead.Add(currentNavigationLink.Name);
					this.ReplaceScope(ODataReaderState.NavigationLinkEnd);
				}
				else if (!currentNavigationLink.IsCollection.Value)
				{
					ReaderUtils.CheckForDuplicateNavigationLinkNameAndSetAssociationLink(iodataJsonLightReaderEntryState.DuplicatePropertyNamesChecker, currentNavigationLink, true, new bool?(false));
					this.ReadExpandedEntryStart(currentNavigationLink);
				}
				else
				{
					ReaderUtils.CheckForDuplicateNavigationLinkNameAndSetAssociationLink(iodataJsonLightReaderEntryState.DuplicatePropertyNamesChecker, currentNavigationLink, true, new bool?(true));
					ODataJsonLightReaderNavigationLinkInfo navigationLinkInfo = this.CurrentJsonLightNavigationLinkScope.NavigationLinkInfo;
					ODataJsonLightReader.JsonLightEntryScope jsonLightEntryScope = (ODataJsonLightReader.JsonLightEntryScope)base.LinkParentEntityScope;
					SelectedPropertiesNode selectedProperties = jsonLightEntryScope.SelectedProperties;
					this.ReadFeedStart(navigationLinkInfo.ExpandedFeed, selectedProperties.GetSelectedPropertiesForNavigationProperty(jsonLightEntryScope.EntityType, currentNavigationLink.Name));
				}
			}
			else
			{
				ODataJsonLightReaderNavigationLinkInfo navigationLinkInfo2 = this.CurrentJsonLightNavigationLinkScope.NavigationLinkInfo;
				ReaderUtils.CheckForDuplicateNavigationLinkNameAndSetAssociationLink(iodataJsonLightReaderEntryState.DuplicatePropertyNamesChecker, currentNavigationLink, navigationLinkInfo2.IsExpanded, currentNavigationLink.IsCollection);
				this.ReadNextNavigationLinkContentItemInRequest();
			}
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'NavigationLinkEnd'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.EndObject:         navigation link is last property in owning entry or
		///                                                 reporting projected navigation links missing in the payload
		///                 JsonNodeType.Property:          there are more properties after the navigation link in the owning entry
		/// Post-Condition: JsonNodeType.StartObject        start of the expanded entry navigation link to read next
		///                 JsonNodeType.StartArray         start of the expanded feed navigation link to read next
		///                 JsonNoteType.Primitive (null)   expanded null entry navigation link to read next
		///                 JsonNoteType.Property           property after deferred link or entity reference link
		///                 JsonNodeType.EndObject          end of the parent entry
		/// </remarks>
		// Token: 0x06000C8E RID: 3214 RVA: 0x0002B6C4 File Offset: 0x000298C4
		private bool ReadAtNavigationLinkEndImplementationSynchronously()
		{
			base.PopScope(ODataReaderState.NavigationLinkEnd);
			IODataJsonLightReaderEntryState currentEntryState = this.CurrentEntryState;
			ODataJsonLightReaderNavigationLinkInfo odataJsonLightReaderNavigationLinkInfo;
			if (this.jsonLightInputContext.ReadingResponse && currentEntryState.ProcessingMissingProjectedNavigationLinks)
			{
				odataJsonLightReaderNavigationLinkInfo = currentEntryState.Entry.MetadataBuilder.GetNextUnprocessedNavigationLink();
			}
			else
			{
				odataJsonLightReaderNavigationLinkInfo = this.jsonLightEntryAndFeedDeserializer.ReadEntryContent(currentEntryState);
			}
			if (odataJsonLightReaderNavigationLinkInfo == null)
			{
				this.EndEntry();
			}
			else
			{
				this.StartNavigationLink(odataJsonLightReaderNavigationLinkInfo);
			}
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'EntityReferenceLink'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// This method doesn't move the reader
		/// Pre-Condition:  JsonNodeType.EndObject:         expanded link property is last property in owning entry
		///                 JsonNodeType.Property:          there are more properties after the expanded link property in the owning entry
		///                 Any:                            expanded collection link - the node after the entity reference link.
		/// Post-Condition: JsonNodeType.EndObject:         expanded link property is last property in owning entry
		///                 JsonNodeType.Property:          there are more properties after the expanded link property in the owning entry
		///                 Any:                            expanded collection link - the node after the entity reference link.
		/// </remarks>
		// Token: 0x06000C8F RID: 3215 RVA: 0x0002B729 File Offset: 0x00029929
		private bool ReadAtEntityReferenceLinkSynchronously()
		{
			base.PopScope(ODataReaderState.EntityReferenceLink);
			this.ReadNextNavigationLinkContentItemInRequest();
			return true;
		}

		/// <summary>
		/// Reads the start of the JSON array for the content of the feed and sets up the reader state correctly.
		/// </summary>
		/// <param name="feed">The feed to read the contents for.</param>
		/// <param name="selectedProperties">The selected properties node capturing what properties should be expanded during template evaluation.</param>
		/// <remarks>
		/// Pre-Condition:  The first node of the feed property value; this method will throw if the node is not
		///                 JsonNodeType.StartArray
		/// Post-Condition: The reader is positioned on the first item in the feed, or on the end array of the feed.
		/// </remarks>
		// Token: 0x06000C90 RID: 3216 RVA: 0x0002B739 File Offset: 0x00029939
		private void ReadFeedStart(ODataFeed feed, SelectedPropertiesNode selectedProperties)
		{
			this.jsonLightEntryAndFeedDeserializer.ReadFeedContentStart();
			base.EnterScope(new ODataJsonLightReader.JsonLightFeedScope(feed, base.CurrentEntitySet, base.CurrentEntityType, selectedProperties));
		}

		/// <summary>
		/// Reads the end of the current feed.
		/// </summary>
		// Token: 0x06000C91 RID: 3217 RVA: 0x0002B760 File Offset: 0x00029960
		private void ReadFeedEnd()
		{
			this.jsonLightEntryAndFeedDeserializer.ReadFeedContentEnd();
			ODataJsonLightReaderNavigationLinkInfo odataJsonLightReaderNavigationLinkInfo = null;
			ODataJsonLightReader.JsonLightNavigationLinkScope jsonLightNavigationLinkScope = (ODataJsonLightReader.JsonLightNavigationLinkScope)base.ExpandedLinkContentParentScope;
			if (jsonLightNavigationLinkScope != null)
			{
				odataJsonLightReaderNavigationLinkInfo = jsonLightNavigationLinkScope.NavigationLinkInfo;
			}
			this.jsonLightEntryAndFeedDeserializer.ReadNextLinkAnnotationAtFeedEnd(base.CurrentFeed, odataJsonLightReaderNavigationLinkInfo, this.topLevelScope.DuplicatePropertyNamesChecker);
			this.ReplaceScope(ODataReaderState.FeedEnd);
		}

		/// <summary>
		/// Reads the start of an expanded entry (null or non-null).
		/// </summary>
		/// <param name="navigationLink">The navigation link that is being expanded.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject            The start of the entry object
		///                 JsonNodeType.PrimitiveValue (null)  The null entry value
		/// Post-Condition: JsonNodeType.StartObject            Start of expanded entry of the navigation link to read next
		///                 JsonNodeType.StartArray             Start of expanded feed of the navigation link to read next
		///                 JsonNodeType.PrimitiveValue (null)  Expanded null entry of the navigation link to read next, or the null value of the current null entry
		///                 JsonNodeType.Property               Property after deferred link or expanded entity reference
		///                 JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		/// </remarks>
		// Token: 0x06000C92 RID: 3218 RVA: 0x0002B7B4 File Offset: 0x000299B4
		private void ReadExpandedEntryStart(ODataNavigationLink navigationLink)
		{
			if (this.jsonLightEntryAndFeedDeserializer.JsonReader.NodeType == JsonNodeType.PrimitiveValue)
			{
				base.EnterScope(new ODataJsonLightReader.JsonLightEntryScope(ODataReaderState.EntryStart, null, base.CurrentEntitySet, base.CurrentEntityType, null, null));
				return;
			}
			ODataJsonLightReader.JsonLightEntryScope jsonLightEntryScope = (ODataJsonLightReader.JsonLightEntryScope)base.LinkParentEntityScope;
			SelectedPropertiesNode selectedProperties = jsonLightEntryScope.SelectedProperties;
			this.ReadEntryStart(null, selectedProperties.GetSelectedPropertiesForNavigationProperty(jsonLightEntryScope.EntityType, navigationLink.Name));
		}

		/// <summary>
		/// Reads the start of an entry and sets up the reader state correctly
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use for the entry; 
		/// or null if a new one should be created.</param>
		/// <param name="selectedProperties">The selected properties node capturing what properties should be expanded during template evaluation.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject            If the entry is in a feed - the start of the entry object
		///                 JsonNodeType.Property               If the entry is a top-level entry and has at least one property
		///                 JsonNodeType.EndObject              If the entry is a top-level entry and has no properties
		/// Post-Condition: JsonNodeType.StartObject            Start of expanded entry of the navigation link to read next
		///                 JsonNodeType.StartArray             Start of expanded feed of the navigation link to read next
		///                 JsonNodeType.PrimitiveValue (null)  Expanded null entry of the navigation link to read next
		///                 JsonNodeType.Property               Property after deferred link or expanded entity reference
		///                 JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		/// </remarks>
		// Token: 0x06000C93 RID: 3219 RVA: 0x0002B81C File Offset: 0x00029A1C
		private void ReadEntryStart(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, SelectedPropertiesNode selectedProperties)
		{
			if (this.jsonLightEntryAndFeedDeserializer.JsonReader.NodeType == JsonNodeType.StartObject)
			{
				this.jsonLightEntryAndFeedDeserializer.JsonReader.Read();
			}
			this.StartEntry(duplicatePropertyNamesChecker, selectedProperties);
			if (this.jsonLightInputContext.JsonReader.NodeType == JsonNodeType.Property)
			{
				this.jsonLightEntryAndFeedDeserializer.ApplyAnnotationGroupIfPresent(this.CurrentEntryState);
			}
			this.jsonLightEntryAndFeedDeserializer.ReadEntryTypeName(this.CurrentEntryState);
			base.ApplyEntityTypeNameFromPayload(base.CurrentEntry.TypeName);
			if (base.CurrentFeedValidator != null)
			{
				base.CurrentFeedValidator.ValidateEntry(base.CurrentEntityType);
			}
			if (base.CurrentEntityType != null)
			{
				base.CurrentEntry.SetAnnotation<ODataTypeAnnotation>(new ODataTypeAnnotation(base.CurrentEntitySet, base.CurrentEntityType));
			}
			if (this.jsonLightInputContext.UseServerApiBehavior)
			{
				this.CurrentEntryState.FirstNavigationLinkInfo = null;
				return;
			}
			this.CurrentEntryState.FirstNavigationLinkInfo = this.jsonLightEntryAndFeedDeserializer.ReadEntryContent(this.CurrentEntryState);
		}

		/// <summary>
		/// Verifies that the current item is an <see cref="T:Microsoft.Data.OData.ODataNavigationLink" /> instance,
		/// sets the cardinality of the link (IsCollection property) and moves the reader
		/// into state 'NavigationLinkEnd'.
		/// </summary>
		/// <param name="isCollection">A flag indicating whether the link represents a collection or not.</param>
		// Token: 0x06000C94 RID: 3220 RVA: 0x0002B910 File Offset: 0x00029B10
		private void ReadExpandedNavigationLinkEnd(bool isCollection)
		{
			base.CurrentNavigationLink.IsCollection = new bool?(isCollection);
			IODataJsonLightReaderEntryState iodataJsonLightReaderEntryState = (IODataJsonLightReaderEntryState)base.LinkParentEntityScope;
			iodataJsonLightReaderEntryState.NavigationPropertiesRead.Add(base.CurrentNavigationLink.Name);
			this.ReplaceScope(ODataReaderState.NavigationLinkEnd);
		}

		/// <summary>
		/// Reads the next item in a navigation link content in a request payload.
		/// </summary>
		// Token: 0x06000C95 RID: 3221 RVA: 0x0002B958 File Offset: 0x00029B58
		private void ReadNextNavigationLinkContentItemInRequest()
		{
			ODataJsonLightReaderNavigationLinkInfo navigationLinkInfo = this.CurrentJsonLightNavigationLinkScope.NavigationLinkInfo;
			if (navigationLinkInfo.HasEntityReferenceLink)
			{
				base.EnterScope(new ODataReaderCore.Scope(ODataReaderState.EntityReferenceLink, navigationLinkInfo.ReportEntityReferenceLink(), null, null));
				return;
			}
			if (!navigationLinkInfo.IsExpanded)
			{
				this.ReplaceScope(ODataReaderState.NavigationLinkEnd);
				return;
			}
			if (navigationLinkInfo.NavigationLink.IsCollection == true)
			{
				SelectedPropertiesNode selectedPropertiesNode = SelectedPropertiesNode.Create(null);
				this.ReadFeedStart(new ODataFeed(), selectedPropertiesNode);
				return;
			}
			this.ReadExpandedEntryStart(navigationLinkInfo.NavigationLink);
		}

		/// <summary>
		/// Starts the entry, initializing the scopes and such. This method starts a non-null entry only.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use for the entry; 
		/// or null if a new one should be created.</param>
		/// <param name="selectedProperties">The selected properties node capturing what properties should be expanded during template evaluation.</param>
		// Token: 0x06000C96 RID: 3222 RVA: 0x0002B9DF File Offset: 0x00029BDF
		private void StartEntry(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, SelectedPropertiesNode selectedProperties)
		{
			base.EnterScope(new ODataJsonLightReader.JsonLightEntryScope(ODataReaderState.EntryStart, ReaderUtils.CreateNewEntry(), base.CurrentEntitySet, base.CurrentEntityType, duplicatePropertyNamesChecker ?? this.jsonLightInputContext.CreateDuplicatePropertyNamesChecker(), selectedProperties));
		}

		/// <summary>
		/// Starts the navigation link.
		/// Does metadata validation of the navigation link and sets up the reader to report it.
		/// </summary>
		/// <param name="navigationLinkInfo">The navigation link info for the navigation link to start.</param>
		// Token: 0x06000C97 RID: 3223 RVA: 0x0002BA10 File Offset: 0x00029C10
		private void StartNavigationLink(ODataJsonLightReaderNavigationLinkInfo navigationLinkInfo)
		{
			ODataNavigationLink navigationLink = navigationLinkInfo.NavigationLink;
			IEdmNavigationProperty navigationProperty = navigationLinkInfo.NavigationProperty;
			IEdmEntityType edmEntityType = null;
			if (navigationProperty != null)
			{
				IEdmTypeReference type = navigationProperty.Type;
				edmEntityType = (type.IsCollection() ? type.AsCollection().ElementType().AsEntity()
					.EntityDefinition() : type.AsEntity().EntityDefinition());
			}
			if (this.jsonLightInputContext.ReadingResponse)
			{
				ODataAssociationLink odataAssociationLink = new ODataAssociationLink
				{
					Name = navigationLink.Name
				};
				if (navigationLink.AssociationLinkUrl != null)
				{
					odataAssociationLink.Url = navigationLink.AssociationLinkUrl;
				}
				base.CurrentEntry.AddAssociationLink(odataAssociationLink);
				ODataEntityMetadataBuilder entityMetadataBuilderForReader = this.jsonLightEntryAndFeedDeserializer.MetadataContext.GetEntityMetadataBuilderForReader(this.CurrentEntryState);
				navigationLink.SetMetadataBuilder(entityMetadataBuilderForReader);
				odataAssociationLink.SetMetadataBuilder(entityMetadataBuilderForReader);
			}
			IEdmEntitySet edmEntitySet = ((navigationProperty == null) ? null : base.CurrentEntitySet.FindNavigationTarget(navigationProperty));
			base.EnterScope(new ODataJsonLightReader.JsonLightNavigationLinkScope(navigationLinkInfo, edmEntitySet, edmEntityType));
		}

		/// <summary>
		/// Replaces the current scope with a new scope with the specified <paramref name="state" /> and
		/// the item of the current scope.
		/// </summary>
		/// <param name="state">The <see cref="T:Microsoft.Data.OData.ODataReaderState" /> to use for the new scope.</param>
		// Token: 0x06000C98 RID: 3224 RVA: 0x0002BAFB File Offset: 0x00029CFB
		private void ReplaceScope(ODataReaderState state)
		{
			base.ReplaceScope(new ODataReaderCore.Scope(state, this.Item, base.CurrentEntitySet, base.CurrentEntityType));
		}

		/// <summary>
		/// Called to transition into the EntryEnd state.
		/// </summary>
		// Token: 0x06000C99 RID: 3225 RVA: 0x0002BB1C File Offset: 0x00029D1C
		private void EndEntry()
		{
			IODataJsonLightReaderEntryState currentEntryState = this.CurrentEntryState;
			if (currentEntryState.DuplicatePropertyNamesChecker != null)
			{
				foreach (string text in currentEntryState.DuplicatePropertyNamesChecker.GetAllUnprocessedProperties())
				{
					currentEntryState.AnyPropertyFound = true;
					ODataJsonLightReaderNavigationLinkInfo odataJsonLightReaderNavigationLinkInfo = this.jsonLightEntryAndFeedDeserializer.ReadEntryPropertyWithoutValue(currentEntryState, text);
					currentEntryState.DuplicatePropertyNamesChecker.MarkPropertyAsProcessed(text);
					if (odataJsonLightReaderNavigationLinkInfo != null)
					{
						this.StartNavigationLink(odataJsonLightReaderNavigationLinkInfo);
						return;
					}
				}
			}
			if (base.CurrentEntry != null)
			{
				ODataEntityMetadataBuilder entityMetadataBuilderForReader = this.jsonLightEntryAndFeedDeserializer.MetadataContext.GetEntityMetadataBuilderForReader(this.CurrentEntryState);
				if (entityMetadataBuilderForReader != base.CurrentEntry.MetadataBuilder)
				{
					foreach (string text2 in this.CurrentEntryState.NavigationPropertiesRead)
					{
						entityMetadataBuilderForReader.MarkNavigationLinkProcessed(text2);
					}
					base.CurrentEntry.MetadataBuilder = entityMetadataBuilderForReader;
				}
			}
			this.jsonLightEntryAndFeedDeserializer.ValidateEntryMetadata(currentEntryState);
			if (this.jsonLightInputContext.ReadingResponse && base.CurrentEntry != null)
			{
				ODataJsonLightReaderNavigationLinkInfo nextUnprocessedNavigationLink = base.CurrentEntry.MetadataBuilder.GetNextUnprocessedNavigationLink();
				if (nextUnprocessedNavigationLink != null)
				{
					this.CurrentEntryState.ProcessingMissingProjectedNavigationLinks = true;
					this.StartNavigationLink(nextUnprocessedNavigationLink);
					return;
				}
			}
			base.EndEntry(new ODataJsonLightReader.JsonLightEntryScope(ODataReaderState.EntryEnd, (ODataEntry)this.Item, base.CurrentEntitySet, base.CurrentEntityType, this.CurrentEntryState.DuplicatePropertyNamesChecker, this.CurrentEntryState.SelectedProperties));
		}

		/// <summary>The input to read the payload from.</summary>
		// Token: 0x04000441 RID: 1089
		private readonly ODataJsonLightInputContext jsonLightInputContext;

		/// <summary>The entry and feed deserializer to read input with.</summary>
		// Token: 0x04000442 RID: 1090
		private readonly ODataJsonLightEntryAndFeedDeserializer jsonLightEntryAndFeedDeserializer;

		/// <summary>The scope associated with the top level of this payload.</summary>
		// Token: 0x04000443 RID: 1091
		private readonly ODataJsonLightReader.JsonLightTopLevelScope topLevelScope;

		/// <summary>
		/// A reader top-level scope; keeping track of the current reader state and an item associated with this state.
		/// </summary>
		// Token: 0x0200019D RID: 413
		private sealed class JsonLightTopLevelScope : ODataReaderCore.Scope
		{
			/// <summary>
			/// Constructor creating a new reader scope.
			/// </summary>
			/// <param name="entitySet">The entity set we are going to read entities for.</param>
			/// <param name="expectedEntityType">The expected type for the scope.</param>
			/// <remarks>The <paramref name="expectedEntityType" /> has the following meaning
			///   it's the expected base type of the top-level entry or entries in the top-level feed.
			/// In all cases the specified type must be an entity type.</remarks>
			// Token: 0x06000C9A RID: 3226 RVA: 0x0002BCB4 File Offset: 0x00029EB4
			internal JsonLightTopLevelScope(IEdmEntitySet entitySet, IEdmEntityType expectedEntityType)
				: base(ODataReaderState.Start, null, entitySet, expectedEntityType)
			{
			}

			/// <summary>
			/// The duplicate property names checker for the top level scope represented by the current state.
			/// </summary>
			// Token: 0x170002B5 RID: 693
			// (get) Token: 0x06000C9B RID: 3227 RVA: 0x0002BCC0 File Offset: 0x00029EC0
			// (set) Token: 0x06000C9C RID: 3228 RVA: 0x0002BCC8 File Offset: 0x00029EC8
			public DuplicatePropertyNamesChecker DuplicatePropertyNamesChecker { get; set; }
		}

		/// <summary>
		/// A reader entry scope; keeping track of the current reader state and an item associated with this state.
		/// </summary>
		// Token: 0x0200019E RID: 414
		private sealed class JsonLightEntryScope : ODataReaderCore.Scope, IODataJsonLightReaderEntryState
		{
			/// <summary>
			/// Constructor creating a new reader scope.
			/// </summary>
			/// <param name="readerState">The reader state of the new scope that is being created.</param>
			/// <param name="entry">The item attached to this scope.</param>
			/// <param name="entitySet">The entity set we are going to read entities for.</param>
			/// <param name="expectedEntityType">The expected type for the scope.</param>
			/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker for this entry scope.</param>
			/// <param name="selectedProperties">The selected properties node capturing what properties should be expanded during template evaluation.</param>
			/// <remarks>The <paramref name="expectedEntityType" /> has the following meaning
			///   it's the expected base type of the entry. If the entry has no type name specified
			///   this type will be assumed. Otherwise the specified type name must be
			///   the expected type or a more derived type.
			/// In all cases the specified type must be an entity type.</remarks>
			// Token: 0x06000C9D RID: 3229 RVA: 0x0002BCD1 File Offset: 0x00029ED1
			internal JsonLightEntryScope(ODataReaderState readerState, ODataEntry entry, IEdmEntitySet entitySet, IEdmEntityType expectedEntityType, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, SelectedPropertiesNode selectedProperties)
				: base(readerState, entry, entitySet, expectedEntityType)
			{
				this.DuplicatePropertyNamesChecker = duplicatePropertyNamesChecker;
				this.SelectedProperties = selectedProperties;
			}

			/// <summary>
			/// The metadata builder instance for the entry.
			/// </summary>
			// Token: 0x170002B6 RID: 694
			// (get) Token: 0x06000C9E RID: 3230 RVA: 0x0002BCEE File Offset: 0x00029EEE
			// (set) Token: 0x06000C9F RID: 3231 RVA: 0x0002BCF6 File Offset: 0x00029EF6
			public ODataEntityMetadataBuilder MetadataBuilder { get; set; }

			/// <summary>
			/// Flag which indicates that during parsing of the entry represented by this state,
			/// any property which is not an instance annotation was found. This includes property annotations
			/// for property which is not present in the payload.
			/// </summary>
			/// <remarks>
			/// This is used to detect incorrect ordering of the payload (for example odata.id must not come after the first property).
			/// </remarks>
			// Token: 0x170002B7 RID: 695
			// (get) Token: 0x06000CA0 RID: 3232 RVA: 0x0002BCFF File Offset: 0x00029EFF
			// (set) Token: 0x06000CA1 RID: 3233 RVA: 0x0002BD07 File Offset: 0x00029F07
			public bool AnyPropertyFound { get; set; }

			/// <summary>
			/// If the reader finds a navigation link to report, but it must first report the parent entry
			/// it will store the navigation link info in this property. So this will only ever store the first navigation link of an entry.
			/// </summary>
			// Token: 0x170002B8 RID: 696
			// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x0002BD10 File Offset: 0x00029F10
			// (set) Token: 0x06000CA3 RID: 3235 RVA: 0x0002BD18 File Offset: 0x00029F18
			public ODataJsonLightReaderNavigationLinkInfo FirstNavigationLinkInfo { get; set; }

			/// <summary>
			/// The duplicate property names checker for the entry represented by the current state.
			/// </summary>
			// Token: 0x170002B9 RID: 697
			// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x0002BD21 File Offset: 0x00029F21
			// (set) Token: 0x06000CA5 RID: 3237 RVA: 0x0002BD29 File Offset: 0x00029F29
			public DuplicatePropertyNamesChecker DuplicatePropertyNamesChecker { get; private set; }

			/// <summary>
			/// The selected properties that should be expanded during template evaluation.
			/// </summary>
			// Token: 0x170002BA RID: 698
			// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x0002BD32 File Offset: 0x00029F32
			// (set) Token: 0x06000CA7 RID: 3239 RVA: 0x0002BD3A File Offset: 0x00029F3A
			public SelectedPropertiesNode SelectedProperties { get; private set; }

			/// <summary>
			/// The set of names of the navigation properties we have read so far while reading the entry.
			/// true if we have started processing missing projected navigation links, false otherwise.
			/// </summary>
			// Token: 0x170002BB RID: 699
			// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x0002BD44 File Offset: 0x00029F44
			public List<string> NavigationPropertiesRead
			{
				get
				{
					List<string> list;
					if ((list = this.navigationPropertiesRead) == null)
					{
						list = (this.navigationPropertiesRead = new List<string>());
					}
					return list;
				}
			}

			/// <summary>
			/// true if we have started processing missing projected navigation links, false otherwise.
			/// </summary>
			// Token: 0x170002BC RID: 700
			// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x0002BD69 File Offset: 0x00029F69
			// (set) Token: 0x06000CAA RID: 3242 RVA: 0x0002BD71 File Offset: 0x00029F71
			public bool ProcessingMissingProjectedNavigationLinks { get; set; }

			/// <summary>
			/// The entry being read.
			/// </summary>
			// Token: 0x170002BD RID: 701
			// (get) Token: 0x06000CAB RID: 3243 RVA: 0x0002BD7A File Offset: 0x00029F7A
			ODataEntry IODataJsonLightReaderEntryState.Entry
			{
				get
				{
					return (ODataEntry)base.Item;
				}
			}

			/// <summary>
			/// The entity type for the entry (if available).
			/// </summary>
			// Token: 0x170002BE RID: 702
			// (get) Token: 0x06000CAC RID: 3244 RVA: 0x0002BD87 File Offset: 0x00029F87
			IEdmEntityType IODataJsonLightReaderEntryState.EntityType
			{
				get
				{
					return base.EntityType;
				}
			}

			/// <summary>The set of names of the navigation properties we have read so far while reading the entry.</summary>
			// Token: 0x04000445 RID: 1093
			private List<string> navigationPropertiesRead;
		}

		/// <summary>
		/// A reader feed scope; keeping track of the current reader state and an item associated with this state.
		/// </summary>
		// Token: 0x0200019F RID: 415
		private sealed class JsonLightFeedScope : ODataReaderCore.Scope
		{
			/// <summary>
			/// Constructor creating a new reader scope.
			/// </summary>
			/// <param name="feed">The item attached to this scope.</param>
			/// <param name="entitySet">The entity set we are going to read entities for.</param>
			/// <param name="expectedEntityType">The expected type for the scope.</param>
			/// <param name="selectedProperties">The selected properties node capturing what properties should be expanded during template evaluation.</param>
			/// <remarks>The <paramref name="expectedEntityType" /> has the following meaning
			///   it's the expected base type of the entries in the feed.
			///   note that it might be a more derived type than the base type of the entity set for the feed.
			/// In all cases the specified type must be an entity type.</remarks>
			// Token: 0x06000CAD RID: 3245 RVA: 0x0002BD8F File Offset: 0x00029F8F
			internal JsonLightFeedScope(ODataFeed feed, IEdmEntitySet entitySet, IEdmEntityType expectedEntityType, SelectedPropertiesNode selectedProperties)
				: base(ODataReaderState.FeedStart, feed, entitySet, expectedEntityType)
			{
				this.SelectedProperties = selectedProperties;
			}

			/// <summary>
			/// The selected properties that should be expanded during template evaluation.
			/// </summary>
			// Token: 0x170002BF RID: 703
			// (get) Token: 0x06000CAE RID: 3246 RVA: 0x0002BDA3 File Offset: 0x00029FA3
			// (set) Token: 0x06000CAF RID: 3247 RVA: 0x0002BDAB File Offset: 0x00029FAB
			public SelectedPropertiesNode SelectedProperties { get; private set; }
		}

		/// <summary>
		/// A reader scope; keeping track of the current reader state and an item associated with this state.
		/// </summary>
		// Token: 0x020001A0 RID: 416
		private sealed class JsonLightNavigationLinkScope : ODataReaderCore.Scope
		{
			/// <summary>
			/// Constructor creating a new reader scope.
			/// </summary>
			/// <param name="navigationLinkInfo">The navigation link info attached to this scope.</param>
			/// <param name="entitySet">The entity set we are going to read entities for.</param>
			/// <param name="expectedEntityType">The expected type for the scope.</param>
			/// <remarks>The <paramref name="expectedEntityType" /> has the following meaning
			///   it's the expected base type the entries in the expanded link (either the single entry
			///   or entries in the expanded feed).
			/// In all cases the specified type must be an entity type.</remarks>
			// Token: 0x06000CB0 RID: 3248 RVA: 0x0002BDB4 File Offset: 0x00029FB4
			internal JsonLightNavigationLinkScope(ODataJsonLightReaderNavigationLinkInfo navigationLinkInfo, IEdmEntitySet entitySet, IEdmEntityType expectedEntityType)
				: base(ODataReaderState.NavigationLinkStart, navigationLinkInfo.NavigationLink, entitySet, expectedEntityType)
			{
				this.NavigationLinkInfo = navigationLinkInfo;
			}

			/// <summary>
			/// The navigation link info for the navigation link to report.
			/// This is only used on a StartNavigationLink scope in responses.
			/// </summary>
			// Token: 0x170002C0 RID: 704
			// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x0002BDCC File Offset: 0x00029FCC
			// (set) Token: 0x06000CB2 RID: 3250 RVA: 0x0002BDD4 File Offset: 0x00029FD4
			public ODataJsonLightReaderNavigationLinkInfo NavigationLinkInfo { get; private set; }
		}
	}
}
