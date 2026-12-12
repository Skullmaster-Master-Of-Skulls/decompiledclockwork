using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData reader for the Verbose JSON format.
	/// </summary>
	// Token: 0x0200020C RID: 524
	internal sealed class ODataVerboseJsonReader : ODataReaderCore
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonInputContext">The input to read the payload from.</param>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedEntityType">The expected entity type for the entry to be read (in case of entry reader) or entries in the feed to be read (in case of feed reader).</param>
		/// <param name="readingFeed">true if the reader is created for reading a feed; false when it is created for reading an entry.</param>
		/// <param name="listener">If not null, the Json reader will notify the implementer of the interface of relevant state changes in the Json reader.</param>
		// Token: 0x06000FF7 RID: 4087 RVA: 0x0003A64C File Offset: 0x0003884C
		internal ODataVerboseJsonReader(ODataVerboseJsonInputContext verboseJsonInputContext, IEdmEntitySet entitySet, IEdmEntityType expectedEntityType, bool readingFeed, IODataReaderWriterListener listener)
			: base(verboseJsonInputContext, readingFeed, listener)
		{
			this.verboseJsonInputContext = verboseJsonInputContext;
			this.verboseJsonEntryAndFeedDeserializer = new ODataVerboseJsonEntryAndFeedDeserializer(verboseJsonInputContext);
			if (!this.verboseJsonInputContext.Model.IsUserModel())
			{
				throw new ODataException(Strings.ODataJsonReader_ParsingWithoutMetadata);
			}
			base.EnterScope(new ODataReaderCore.Scope(ODataReaderState.Start, null, entitySet, expectedEntityType));
		}

		/// <summary>
		/// Returns the current entry state.
		/// </summary>
		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x0003A6A3 File Offset: 0x000388A3
		private IODataVerboseJsonReaderEntryState CurrentEntryState
		{
			get
			{
				return (IODataVerboseJsonReaderEntryState)base.CurrentScope;
			}
		}

		/// <summary>
		/// Returns current scope cast to JsonScope
		/// </summary>
		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x0003A6B0 File Offset: 0x000388B0
		private ODataVerboseJsonReader.JsonScope CurrentJsonScope
		{
			get
			{
				return (ODataVerboseJsonReader.JsonScope)base.CurrentScope;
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
		// Token: 0x06000FFA RID: 4090 RVA: 0x0003A6BD File Offset: 0x000388BD
		protected override bool ReadAtStartImplementation()
		{
			this.verboseJsonEntryAndFeedDeserializer.ReadPayloadStart(base.IsReadingNestedPayload);
			if (base.ReadingFeed)
			{
				this.ReadFeedStart(false);
				return true;
			}
			this.ReadEntryStart();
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
		// Token: 0x06000FFB RID: 4091 RVA: 0x0003A6E8 File Offset: 0x000388E8
		protected override bool ReadAtFeedStartImplementation()
		{
			JsonNodeType nodeType = this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType;
			if (nodeType != JsonNodeType.StartObject)
			{
				if (nodeType != JsonNodeType.EndArray)
				{
					throw new ODataException(Strings.ODataJsonReader_CannotReadEntriesOfFeed(this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType));
				}
				this.verboseJsonEntryAndFeedDeserializer.ReadFeedEnd(base.CurrentFeed, this.CurrentJsonScope.FeedHasResultsWrapper, base.IsExpandedLinkContent);
				this.ReplaceScope(ODataReaderState.FeedEnd);
			}
			else
			{
				this.ReadEntryStart();
			}
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'FeedEnd'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition: JsonNodeType.EndArray        if the feed is not wrapped in the 'results' wrapper
		///                JsonNodeType.EndObject       if the feed is wrapped in the 'results' wrapper
		/// Post-Condition: JsonNodeType.EndOfInput     for a top-level feed when not reading a nested payload
		///                 JsonNodeType.Property       more properties exist on the owning entry after the expanded link containing the feed
		///                 JsonNodeType.EndObject      no further properties exist on the owning entry after the expanded link containing the feed
		///                 JsonNodeType.EndArray       end of expanded link in request, in this case the feed doesn't actually own the array object and it won't read it.
		///                 Any                         in case of expanded feed in request, this might be the next item in the expanded array, which is not an entry
		/// </remarks>
		// Token: 0x06000FFC RID: 4092 RVA: 0x0003A764 File Offset: 0x00038964
		protected override bool ReadAtFeedEndImplementation()
		{
			bool isTopLevel = base.IsTopLevel;
			base.PopScope(ODataReaderState.FeedEnd);
			bool flag;
			if (isTopLevel)
			{
				this.verboseJsonEntryAndFeedDeserializer.JsonReader.Read();
				this.verboseJsonEntryAndFeedDeserializer.ReadPayloadEnd(base.IsReadingNestedPayload);
				this.ReplaceScope(ODataReaderState.Completed);
				flag = false;
			}
			else
			{
				if (this.verboseJsonInputContext.ReadingResponse)
				{
					this.verboseJsonEntryAndFeedDeserializer.JsonReader.Read();
					this.ReadExpandedNavigationLinkEnd(true);
				}
				else
				{
					this.ReadExpandedCollectionNavigationLinkContentInRequest();
				}
				flag = true;
			}
			return flag;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'EntryStart'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject            The first node of the navigation link property value to read next (feed wrapped in 'results' wrapper)
		///                 JsonNodeType.StartArray             The first node of the navigation link property value to read next (feed not wrapped in 'results' wrapper)
		///                 JsonNodeType.PrimitiveValue (null)  The null expanded entry value (representing the end of that entry)
		///                 JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		/// Post-Condition: JsonNodeType.StartObject            The first node of the navigation link property value to read next (feed wrapped in 'results' wrapper)
		///                 JsonNodeType.StartArray             The first node of the navigation link property value to read next (feed not wrapped in 'results' wrapper)
		///                 JsonNodeType.PrimitiveValue (null)  The null expanded entry value (representing the end of that entry)
		///                 JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		/// </remarks>
		// Token: 0x06000FFD RID: 4093 RVA: 0x0003A7E0 File Offset: 0x000389E0
		protected override bool ReadAtEntryStartImplementation()
		{
			if (base.CurrentEntry == null)
			{
				this.EndEntry();
			}
			else if (this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType == JsonNodeType.EndObject)
			{
				this.EndEntry();
			}
			else if (this.verboseJsonInputContext.UseServerApiBehavior)
			{
				IEdmNavigationProperty edmNavigationProperty;
				ODataNavigationLink odataNavigationLink = this.verboseJsonEntryAndFeedDeserializer.ReadEntryContent(this.CurrentEntryState, out edmNavigationProperty);
				if (odataNavigationLink != null)
				{
					this.StartNavigationLink(odataNavigationLink, edmNavigationProperty);
				}
				else
				{
					this.EndEntry();
				}
			}
			else
			{
				this.StartNavigationLink(this.CurrentEntryState.FirstNavigationLink, this.CurrentEntryState.FirstNavigationProperty);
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
		// Token: 0x06000FFE RID: 4094 RVA: 0x0003A86C File Offset: 0x00038A6C
		protected override bool ReadAtEntryEndImplementation()
		{
			bool isTopLevel = base.IsTopLevel;
			bool isExpandedLinkContent = base.IsExpandedLinkContent;
			base.PopScope(ODataReaderState.EntryEnd);
			this.verboseJsonEntryAndFeedDeserializer.JsonReader.Read();
			JsonNodeType nodeType = this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType;
			bool flag = true;
			if (isTopLevel)
			{
				this.verboseJsonEntryAndFeedDeserializer.ReadPayloadEnd(base.IsReadingNestedPayload);
				this.ReplaceScope(ODataReaderState.Completed);
				flag = false;
			}
			else if (isExpandedLinkContent)
			{
				this.ReadExpandedNavigationLinkEnd(false);
			}
			else if (this.CurrentJsonScope.FeedInExpandedNavigationLinkInRequest)
			{
				this.ReadExpandedCollectionNavigationLinkContentInRequest();
			}
			else
			{
				JsonNodeType jsonNodeType = nodeType;
				if (jsonNodeType != JsonNodeType.StartObject)
				{
					if (jsonNodeType != JsonNodeType.EndArray)
					{
						throw new ODataException(Strings.ODataJsonReader_CannotReadEntriesOfFeed(this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType));
					}
					this.verboseJsonEntryAndFeedDeserializer.ReadFeedEnd(base.CurrentFeed, this.CurrentJsonScope.FeedHasResultsWrapper, base.IsExpandedLinkContent);
					this.ReplaceScope(ODataReaderState.FeedEnd);
				}
				else
				{
					this.ReadEntryStart();
				}
			}
			return flag;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'NavigationLinkStart'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject            The first node of the navigation link property value to read next 
		///                                                     (deferred link or entry inside expanded link or wrapped feed inside expanded link)
		///                 JsonNodeType.StartArray             feed not wrapped with 'results' wrapper inside of expanded link
		///                 JsonNodeType.PrimitiveValue (null)  expanded null entry
		/// Post-Condition: JsonNodeType.StartArray:            expanded link with a feed that is not wrapped with 'results' wrapper
		///                 JsonNodeType.StartObject            expanded link with a feed that is warpped with 'results' wrapper
		///                 JsonNodeType.PrimitiveValue (null)  expanded null entry
		///                 JsonNodeType.Property               deferred link with more properties in owning entry
		///                 JsonNodeType.EndObject              deferred link as last property of the owning entry
		/// </remarks>
		// Token: 0x06000FFF RID: 4095 RVA: 0x0003A95C File Offset: 0x00038B5C
		protected override bool ReadAtNavigationLinkStartImplementation()
		{
			ODataNavigationLink currentNavigationLink = base.CurrentNavigationLink;
			IODataVerboseJsonReaderEntryState iodataVerboseJsonReaderEntryState = (IODataVerboseJsonReaderEntryState)base.LinkParentEntityScope;
			if (this.verboseJsonInputContext.ReadingResponse && this.verboseJsonEntryAndFeedDeserializer.IsDeferredLink(true))
			{
				ReaderUtils.CheckForDuplicateNavigationLinkNameAndSetAssociationLink(iodataVerboseJsonReaderEntryState.DuplicatePropertyNamesChecker, currentNavigationLink, false, currentNavigationLink.IsCollection);
				this.verboseJsonEntryAndFeedDeserializer.ReadDeferredNavigationLink(currentNavigationLink);
				this.ReplaceScope(ODataReaderState.NavigationLinkEnd);
			}
			else if (!currentNavigationLink.IsCollection.Value)
			{
				if (!this.verboseJsonInputContext.ReadingResponse && this.verboseJsonEntryAndFeedDeserializer.IsEntityReferenceLink())
				{
					ReaderUtils.CheckForDuplicateNavigationLinkNameAndSetAssociationLink(iodataVerboseJsonReaderEntryState.DuplicatePropertyNamesChecker, currentNavigationLink, false, new bool?(false));
					ODataEntityReferenceLink odataEntityReferenceLink = this.verboseJsonEntryAndFeedDeserializer.ReadEntityReferenceLink();
					this.EnterScope(ODataReaderState.EntityReferenceLink, odataEntityReferenceLink, null);
				}
				else
				{
					ReaderUtils.CheckForDuplicateNavigationLinkNameAndSetAssociationLink(iodataVerboseJsonReaderEntryState.DuplicatePropertyNamesChecker, currentNavigationLink, true, new bool?(false));
					if (this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType == JsonNodeType.PrimitiveValue)
					{
						this.EnterScope(ODataReaderState.EntryStart, null, base.CurrentEntityType);
					}
					else
					{
						this.ReadEntryStart();
					}
				}
			}
			else
			{
				ReaderUtils.CheckForDuplicateNavigationLinkNameAndSetAssociationLink(iodataVerboseJsonReaderEntryState.DuplicatePropertyNamesChecker, currentNavigationLink, true, new bool?(true));
				if (this.verboseJsonInputContext.ReadingResponse)
				{
					this.ReadFeedStart(true);
				}
				else
				{
					if (this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType != JsonNodeType.StartObject && this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType != JsonNodeType.StartArray)
					{
						throw new ODataException(Strings.ODataJsonReader_CannotReadFeedStart(this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType));
					}
					bool flag = this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType == JsonNodeType.StartObject;
					this.verboseJsonEntryAndFeedDeserializer.ReadFeedStart(new ODataFeed(), flag, true);
					this.CurrentJsonScope.FeedHasResultsWrapper = flag;
					this.ReadExpandedCollectionNavigationLinkContentInRequest();
				}
			}
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'NavigationLinkEnd'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.EndObject:         expanded link property is last property in owning entry
		///                 JsonNodeType.Property:          there are more properties after the expanded link property in the owning entry
		/// Post-Condition: JsonNodeType.StartObject        The first node of the navigation link property value to read next
		///                 JsonNodeType.StartArray         The first node of the navigation link property value with a non-wrapped feed to read next
		///                 JsonNodeType.EndObject          If no (more) properties exist in the entry's content
		///                 JsonNoteType.Primitive (null)   If an expanded link with null entity instance was found.
		/// </remarks>
		// Token: 0x06001000 RID: 4096 RVA: 0x0003AB0C File Offset: 0x00038D0C
		protected override bool ReadAtNavigationLinkEndImplementation()
		{
			base.PopScope(ODataReaderState.NavigationLinkEnd);
			IEdmNavigationProperty edmNavigationProperty;
			ODataNavigationLink odataNavigationLink = this.verboseJsonEntryAndFeedDeserializer.ReadEntryContent(this.CurrentEntryState, out edmNavigationProperty);
			if (odataNavigationLink == null)
			{
				this.EndEntry();
			}
			else
			{
				this.StartNavigationLink(odataNavigationLink, edmNavigationProperty);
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
		// Token: 0x06001001 RID: 4097 RVA: 0x0003AB48 File Offset: 0x00038D48
		protected override bool ReadAtEntityReferenceLink()
		{
			base.PopScope(ODataReaderState.EntityReferenceLink);
			if (base.CurrentNavigationLink.IsCollection == true)
			{
				this.ReadExpandedCollectionNavigationLinkContentInRequest();
			}
			else
			{
				this.ReplaceScope(ODataReaderState.NavigationLinkEnd);
			}
			return true;
		}

		/// <summary>
		/// Reads the start of a feed and sets up the reader state correctly.
		/// </summary>
		/// <param name="isExpandedLinkContent">true if the feed is inside an expanded link.</param>
		/// <remarks>
		/// Pre-Condition:  The first node of the feed; this method will throw if the node is not
		///                 JsonNodeType.StartArray:    a feed without 'results' wrapper
		///                 JsonNodeType.StartObject:   a feed with 'results' wrapper
		/// Post-Condition: The reader is positioned on the first item in the feed, or on the end array of the feed.
		/// </remarks>
		// Token: 0x06001002 RID: 4098 RVA: 0x0003AB90 File Offset: 0x00038D90
		private void ReadFeedStart(bool isExpandedLinkContent)
		{
			ODataFeed odataFeed = new ODataFeed();
			if (this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType != JsonNodeType.StartObject && this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType != JsonNodeType.StartArray)
			{
				throw new ODataException(Strings.ODataJsonReader_CannotReadFeedStart(this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType));
			}
			bool flag = this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType == JsonNodeType.StartObject;
			this.verboseJsonEntryAndFeedDeserializer.ReadFeedStart(odataFeed, flag, isExpandedLinkContent);
			this.EnterScope(ODataReaderState.FeedStart, odataFeed, base.CurrentEntityType);
			this.CurrentJsonScope.FeedHasResultsWrapper = flag;
		}

		/// <summary>
		/// Reads the next node in the content of an expanded navigation link which represents a collection and is in a request payload.
		/// </summary>
		/// <remarks>
		/// This method deals with all the special cases in request payload expanded navigation link for collections.
		/// It should be called when the array start of the content of such a link was already read.
		/// It should be called in these cases:
		/// - Start of the navigation link (to report the first content item of it)
		/// - Entity reference link was reported (to report the next item of the navigation link content)
		/// - Feed end was reported, to report the next non-entry item in the navigation link content
		/// - Entry end was reported, to determine if the next entry should be reported, or if the feed should be closed.
		/// </remarks>
		// Token: 0x06001003 RID: 4099 RVA: 0x0003AC28 File Offset: 0x00038E28
		private void ReadExpandedCollectionNavigationLinkContentInRequest()
		{
			if (this.verboseJsonEntryAndFeedDeserializer.IsEntityReferenceLink())
			{
				if (this.State == ODataReaderState.FeedStart)
				{
					this.ReplaceScope(ODataReaderState.FeedEnd);
					return;
				}
				this.CurrentJsonScope.ExpandedNavigationLinkInRequestHasContent = true;
				ODataEntityReferenceLink odataEntityReferenceLink = this.verboseJsonEntryAndFeedDeserializer.ReadEntityReferenceLink();
				this.EnterScope(ODataReaderState.EntityReferenceLink, odataEntityReferenceLink, null);
				return;
			}
			else if (this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType == JsonNodeType.EndArray || this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType == JsonNodeType.EndObject)
			{
				if (this.State == ODataReaderState.FeedStart)
				{
					this.verboseJsonEntryAndFeedDeserializer.ReadFeedEnd(base.CurrentFeed, this.CurrentJsonScope.FeedHasResultsWrapper, true);
					this.ReplaceScope(ODataReaderState.FeedEnd);
					return;
				}
				if (!this.CurrentJsonScope.ExpandedNavigationLinkInRequestHasContent)
				{
					this.CurrentJsonScope.ExpandedNavigationLinkInRequestHasContent = true;
					this.EnterScope(ODataReaderState.FeedStart, new ODataFeed(), base.CurrentEntityType);
					this.CurrentJsonScope.FeedInExpandedNavigationLinkInRequest = true;
					return;
				}
				if (this.CurrentJsonScope.FeedHasResultsWrapper)
				{
					ODataFeed odataFeed = new ODataFeed();
					this.verboseJsonEntryAndFeedDeserializer.ReadFeedEnd(odataFeed, true, true);
				}
				this.verboseJsonEntryAndFeedDeserializer.JsonReader.Read();
				this.ReadExpandedNavigationLinkEnd(true);
				return;
			}
			else
			{
				if (this.State != ODataReaderState.FeedStart)
				{
					this.CurrentJsonScope.ExpandedNavigationLinkInRequestHasContent = true;
					this.EnterScope(ODataReaderState.FeedStart, new ODataFeed(), base.CurrentEntityType);
					this.CurrentJsonScope.FeedInExpandedNavigationLinkInRequest = true;
					return;
				}
				if (this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType != JsonNodeType.StartObject)
				{
					throw new ODataException(Strings.ODataJsonReader_CannotReadEntriesOfFeed(this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType));
				}
				this.ReadEntryStart();
				return;
			}
		}

		/// <summary>
		/// Reads the start of an entry and sets up the reader state correctly
		/// </summary>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject            Will fail if it's anything else
		/// Post-Condition: JsonNodeType.StartObject            The first node of the navigation link property value to read next (deferred link or entry or &gt;=v2 feed wrapper)
		///                 JsonNodeType.StartArray             The first node of the navigation link property value with a non-wrapped feed to read next
		///                 JsonNodeType.PrimitiveValue (null)  The null value of the navigation link property value to read next (expanded null entry)
		///                 JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		/// </remarks>
		// Token: 0x06001004 RID: 4100 RVA: 0x0003ADAC File Offset: 0x00038FAC
		private void ReadEntryStart()
		{
			this.verboseJsonEntryAndFeedDeserializer.ReadEntryStart();
			this.StartEntry();
			this.ReadEntryMetadata();
			if (this.verboseJsonInputContext.UseServerApiBehavior)
			{
				this.CurrentEntryState.FirstNavigationLink = null;
				this.CurrentEntryState.FirstNavigationProperty = null;
				return;
			}
			IEdmNavigationProperty edmNavigationProperty;
			this.CurrentEntryState.FirstNavigationLink = this.verboseJsonEntryAndFeedDeserializer.ReadEntryContent(this.CurrentEntryState, out edmNavigationProperty);
			this.CurrentEntryState.FirstNavigationProperty = edmNavigationProperty;
		}

		/// <summary>
		/// Reads the __metadata property for an entry and resolves its type.
		/// </summary>
		// Token: 0x06001005 RID: 4101 RVA: 0x0003AE20 File Offset: 0x00039020
		private void ReadEntryMetadata()
		{
			this.verboseJsonEntryAndFeedDeserializer.JsonReader.StartBuffering();
			bool flag = false;
			while (this.verboseJsonEntryAndFeedDeserializer.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = this.verboseJsonEntryAndFeedDeserializer.JsonReader.ReadPropertyName();
				if (string.CompareOrdinal(text, "__metadata") == 0)
				{
					flag = true;
					break;
				}
				this.verboseJsonEntryAndFeedDeserializer.JsonReader.SkipValue();
			}
			string text2 = null;
			object obj = null;
			if (flag)
			{
				obj = this.verboseJsonEntryAndFeedDeserializer.JsonReader.BookmarkCurrentPosition();
				text2 = this.verboseJsonEntryAndFeedDeserializer.ReadTypeNameFromMetadataPropertyValue();
			}
			base.ApplyEntityTypeNameFromPayload(text2);
			if (base.CurrentFeedValidator != null)
			{
				base.CurrentFeedValidator.ValidateEntry(base.CurrentEntityType);
			}
			if (flag)
			{
				this.verboseJsonEntryAndFeedDeserializer.JsonReader.MoveToBookmark(obj);
				this.verboseJsonEntryAndFeedDeserializer.ReadEntryMetadataPropertyValue(this.CurrentEntryState);
			}
			this.verboseJsonEntryAndFeedDeserializer.JsonReader.StopBuffering();
			this.verboseJsonEntryAndFeedDeserializer.ValidateEntryMetadata(this.CurrentEntryState);
		}

		/// <summary>
		/// Verifies that the current item is an <see cref="T:Microsoft.Data.OData.ODataNavigationLink" /> instance,
		/// sets the cardinality of the link (IsCollection property) and moves the reader
		/// into state 'NavigationLinkEnd'.
		/// </summary>
		/// <param name="isCollection">A flag indicating whether the link represents a collection or not.</param>
		// Token: 0x06001006 RID: 4102 RVA: 0x0003AF10 File Offset: 0x00039110
		private void ReadExpandedNavigationLinkEnd(bool isCollection)
		{
			base.CurrentNavigationLink.IsCollection = new bool?(isCollection);
			this.ReplaceScope(ODataReaderState.NavigationLinkEnd);
		}

		/// <summary>
		/// Starts the entry, initializing the scopes and such. This method starts a non-null entry only.
		/// </summary>
		// Token: 0x06001007 RID: 4103 RVA: 0x0003AF2A File Offset: 0x0003912A
		private void StartEntry()
		{
			this.EnterScope(ODataReaderState.EntryStart, ReaderUtils.CreateNewEntry(), base.CurrentEntityType);
			this.CurrentJsonScope.DuplicatePropertyNamesChecker = this.verboseJsonInputContext.CreateDuplicatePropertyNamesChecker();
		}

		/// <summary>
		/// Starts the navigation link.
		/// Does metadata validation of the navigation link and sets up the reader to report it.
		/// </summary>
		/// <param name="navigationLink">The navigation link to start.</param>
		/// <param name="navigationProperty">The navigation property for the navigation link to start.</param>
		// Token: 0x06001008 RID: 4104 RVA: 0x0003AF54 File Offset: 0x00039154
		private void StartNavigationLink(ODataNavigationLink navigationLink, IEdmNavigationProperty navigationProperty)
		{
			IEdmEntityType edmEntityType = null;
			if (navigationProperty != null)
			{
				IEdmTypeReference type = navigationProperty.Type;
				edmEntityType = (type.IsCollection() ? type.AsCollection().ElementType().AsEntity()
					.EntityDefinition() : type.AsEntity().EntityDefinition());
			}
			this.EnterScope(ODataReaderState.NavigationLinkStart, navigationLink, edmEntityType);
		}

		/// <summary>
		/// Creates a new <see cref="T:Microsoft.Data.OData.VerboseJson.ODataVerboseJsonReader.JsonScope" /> for the specified <paramref name="state" /> and
		/// with the provided <paramref name="item" /> and pushes it on the stack of scopes.
		/// </summary>
		/// <param name="state">The <see cref="T:Microsoft.Data.OData.ODataReaderState" /> to use for the new scope.</param>
		/// <param name="item">The item to attach with the state in the new scope.</param>
		/// <param name="expectedEntityType">The expected type for the new scope.</param>
		// Token: 0x06001009 RID: 4105 RVA: 0x0003AFA1 File Offset: 0x000391A1
		private void EnterScope(ODataReaderState state, ODataItem item, IEdmEntityType expectedEntityType)
		{
			base.EnterScope(new ODataVerboseJsonReader.JsonScope(state, item, expectedEntityType));
		}

		/// <summary>
		/// Replaces the current scope with a new <see cref="T:Microsoft.Data.OData.VerboseJson.ODataVerboseJsonReader.JsonScope" /> with the specified <paramref name="state" /> and
		/// the item of the current scope.
		/// </summary>
		/// <param name="state">The <see cref="T:Microsoft.Data.OData.ODataReaderState" /> to use for the new scope.</param>
		// Token: 0x0600100A RID: 4106 RVA: 0x0003AFB1 File Offset: 0x000391B1
		private void ReplaceScope(ODataReaderState state)
		{
			base.ReplaceScope(new ODataVerboseJsonReader.JsonScope(state, this.Item, base.CurrentEntityType));
		}

		/// <summary>
		/// Called to transition into the EntryEnd state.
		/// </summary>
		// Token: 0x0600100B RID: 4107 RVA: 0x0003AFCB File Offset: 0x000391CB
		private void EndEntry()
		{
			base.EndEntry(new ODataVerboseJsonReader.JsonScope(ODataReaderState.EntryEnd, this.Item, base.CurrentEntityType));
		}

		/// <summary>The input to read the payload from.</summary>
		// Token: 0x040005E5 RID: 1509
		private readonly ODataVerboseJsonInputContext verboseJsonInputContext;

		/// <summary>The entry and feed deserializer to read input with.</summary>
		// Token: 0x040005E6 RID: 1510
		private readonly ODataVerboseJsonEntryAndFeedDeserializer verboseJsonEntryAndFeedDeserializer;

		/// <summary>
		/// A reader scope; keeping track of the current reader state and an item associated with this state.
		/// </summary>
		// Token: 0x0200020E RID: 526
		private sealed class JsonScope : ODataReaderCore.Scope, IODataVerboseJsonReaderEntryState
		{
			/// <summary>
			/// Constructor creating a new reader scope.
			/// </summary>
			/// <param name="state">The reader state of this scope.</param>
			/// <param name="item">The item attached to this scope.</param>
			/// <param name="expectedEntityType">The expected type for the scope.</param>
			/// <remarks>The <paramref name="expectedEntityType" /> has the following meanings for given state:
			/// Start -               it's the expected base type of the top-level entry or entries in the top-level feed.
			/// FeedStart -           it's the expected base type of the entries in the feed.
			///                       note that it might be a more derived type than the base type of the entity set for the feed.
			/// EntryStart -          it's the expected base type of the entry. If the entry has no type name specified
			///                       this type will be assumed. Otherwise the specified type name must be
			///                       the expected type or a more derived type.
			/// NavigationLinkStart - it's the expected base type the entries in the expanded link (either the single entry
			///                       or entries in the expanded feed).
			/// In all cases the specified type must be an entity type.</remarks>
			// Token: 0x06001015 RID: 4117 RVA: 0x0003AFE5 File Offset: 0x000391E5
			internal JsonScope(ODataReaderState state, ODataItem item, IEdmEntityType expectedEntityType)
				: base(state, item, null, expectedEntityType)
			{
			}

			/// <summary>
			/// Flag which indicates that during parsing of the entry represented by this scope,
			/// the __metadata property was already found.
			/// </summary>
			// Token: 0x1700035C RID: 860
			// (get) Token: 0x06001016 RID: 4118 RVA: 0x0003AFF1 File Offset: 0x000391F1
			// (set) Token: 0x06001017 RID: 4119 RVA: 0x0003AFF9 File Offset: 0x000391F9
			public bool MetadataPropertyFound { get; set; }

			/// <summary>
			/// If the reader finds a navigation link to report, but it must first report the parent entry
			/// it will store the navigation link in this property. So this will only ever store the first navigation link of an entry.
			/// </summary>
			// Token: 0x1700035D RID: 861
			// (get) Token: 0x06001018 RID: 4120 RVA: 0x0003B002 File Offset: 0x00039202
			// (set) Token: 0x06001019 RID: 4121 RVA: 0x0003B00A File Offset: 0x0003920A
			public ODataNavigationLink FirstNavigationLink { get; set; }

			/// <summary>
			/// If the reader finds a navigation link to report, but it must first report the parent entry
			/// it will store the navigation property in this property. So this will only ever store the first navigation proeprty of an entry.
			/// </summary>
			// Token: 0x1700035E RID: 862
			// (get) Token: 0x0600101A RID: 4122 RVA: 0x0003B013 File Offset: 0x00039213
			// (set) Token: 0x0600101B RID: 4123 RVA: 0x0003B01B File Offset: 0x0003921B
			public IEdmNavigationProperty FirstNavigationProperty { get; set; }

			/// <summary>
			/// The duplicate property names checker for the entry represented by the current state.
			/// </summary>
			// Token: 0x1700035F RID: 863
			// (get) Token: 0x0600101C RID: 4124 RVA: 0x0003B024 File Offset: 0x00039224
			// (set) Token: 0x0600101D RID: 4125 RVA: 0x0003B02C File Offset: 0x0003922C
			public DuplicatePropertyNamesChecker DuplicatePropertyNamesChecker { get; set; }

			/// <summary>
			/// Flag which is only used on a StartFeed scope.
			/// true - if the feed is the special feed reported as content of an expanded navigation link in request.
			/// false - if the feed is any other (regular) feed.
			/// </summary>
			// Token: 0x17000360 RID: 864
			// (get) Token: 0x0600101E RID: 4126 RVA: 0x0003B035 File Offset: 0x00039235
			// (set) Token: 0x0600101F RID: 4127 RVA: 0x0003B03D File Offset: 0x0003923D
			public bool FeedInExpandedNavigationLinkInRequest { get; set; }

			/// <summary>
			/// Flag which is used to remember whether the feed was wrapped in with 'results' wrapper and which indicates
			/// whether to expect (and read) '}' character at the end of the feed. Used on StartFeed scope for top level
			/// feeds and on NavigationLinkStart scope for nested expanded feed.
			/// true - if the feed was wrapped in results wrapper
			/// false - if the feed was not wrapped in results wrapper
			/// </summary>
			// Token: 0x17000361 RID: 865
			// (get) Token: 0x06001020 RID: 4128 RVA: 0x0003B046 File Offset: 0x00039246
			// (set) Token: 0x06001021 RID: 4129 RVA: 0x0003B04E File Offset: 0x0003924E
			public bool FeedHasResultsWrapper { get; set; }

			/// <summary>
			/// Flag which is only used on a StartNavigationLink scope in requests.
			/// true - we already found some content for the navigation link in question and it was (or is going to be) reported to the caller.
			/// false - we haven't found any content for the navigation link yet.
			/// </summary>
			// Token: 0x17000362 RID: 866
			// (get) Token: 0x06001022 RID: 4130 RVA: 0x0003B057 File Offset: 0x00039257
			// (set) Token: 0x06001023 RID: 4131 RVA: 0x0003B05F File Offset: 0x0003925F
			public bool ExpandedNavigationLinkInRequestHasContent { get; set; }

			/// <summary>
			/// The entry being read.
			/// </summary>
			// Token: 0x17000363 RID: 867
			// (get) Token: 0x06001024 RID: 4132 RVA: 0x0003B068 File Offset: 0x00039268
			ODataEntry IODataVerboseJsonReaderEntryState.Entry
			{
				get
				{
					return (ODataEntry)base.Item;
				}
			}

			/// <summary>
			/// The entity type for the entry (if available).
			/// </summary>
			// Token: 0x17000364 RID: 868
			// (get) Token: 0x06001025 RID: 4133 RVA: 0x0003B075 File Offset: 0x00039275
			IEdmEntityType IODataVerboseJsonReaderEntryState.EntityType
			{
				get
				{
					return base.EntityType;
				}
			}
		}
	}
}
