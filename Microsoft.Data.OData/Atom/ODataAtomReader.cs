using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData reader for the ATOM format.
	/// </summary>
	// Token: 0x0200022A RID: 554
	internal sealed class ODataAtomReader : ODataReaderCore
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The input to read the payload from.</param>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedEntityType">The expected entity type for the entry to be read (in case of entry reader) or entries in the feed to be read (in case of feed reader).</param>
		/// <param name="readingFeed">true if the reader is created for reading a feed; false when it is created for reading an entry.</param>
		// Token: 0x0600116C RID: 4460 RVA: 0x000412A4 File Offset: 0x0003F4A4
		internal ODataAtomReader(ODataAtomInputContext atomInputContext, IEdmEntitySet entitySet, IEdmEntityType expectedEntityType, bool readingFeed)
			: base(atomInputContext, readingFeed, null)
		{
			this.atomInputContext = atomInputContext;
			this.atomEntryAndFeedDeserializer = new ODataAtomEntryAndFeedDeserializer(atomInputContext);
			if (this.atomInputContext.MessageReaderSettings.AtomEntryXmlCustomizationCallback != null)
			{
				this.atomInputContext.InitializeReaderCustomization();
				this.atomEntryAndFeedDeserializersStack = new Stack<ODataAtomEntryAndFeedDeserializer>();
				this.atomEntryAndFeedDeserializersStack.Push(this.atomEntryAndFeedDeserializer);
			}
			base.EnterScope(new ODataReaderCore.Scope(ODataReaderState.Start, null, entitySet, expectedEntityType));
		}

		/// <summary>
		/// Returns the current entry state.
		/// </summary>
		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x0600116D RID: 4461 RVA: 0x00041316 File Offset: 0x0003F516
		private IODataAtomReaderEntryState CurrentEntryState
		{
			get
			{
				return (IODataAtomReaderEntryState)base.CurrentScope;
			}
		}

		/// <summary>
		/// Returns the current feed state.
		/// </summary>
		// Token: 0x170003BA RID: 954
		// (get) Token: 0x0600116E RID: 4462 RVA: 0x00041323 File Offset: 0x0003F523
		private IODataAtomReaderFeedState CurrentFeedState
		{
			get
			{
				return (IODataAtomReaderFeedState)base.CurrentScope;
			}
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'Start'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  PayloadStart - assumes that the XML reader has not been used yet.
		/// Post-Condition: XmlNodeType.Element (empty) atom:entry   - The entry element when reading top-level entry and the entry element is empty.
		///                 XmlNodeType.EndElement atom:entry        - The end element of the top-level entry (if there were no nav. links. in it).
		///                 XmlNodeType.Element atom:link            - the atom:link element representing the first navigation link in the top-level entry.
		///                 XmlNodeType.Element (empty) atom:feed    - The feed element when reading top-level feed and the feed element is empty.
		///                 XmlNodeType.EndElement atom:feed         - The end element of the top-level feed (if there were no entries in it).
		///                 XmlNodeType.Element atom:entry           - if the feed contains an entry (the start tag of the first entry).
		/// </remarks>
		// Token: 0x0600116F RID: 4463 RVA: 0x00041330 File Offset: 0x0003F530
		protected override bool ReadAtStartImplementation()
		{
			this.atomEntryAndFeedDeserializer.ReadPayloadStart();
			if (base.ReadingFeed)
			{
				this.ReadFeedStart();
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
		/// Pre-Condition:   XmlNodeType.Element atom:feed (empty)  - The empty start tag of atom:feed.
		///                  XmlNodeType.EndElement atom:feed       - The end tag of the atom:feed.
		///                  XmlNodeType.Element atom:entry         - The start tag of the first entry element to read.
		///                  XmlNodeType.Element m:inline (empty)   - The empty start tag of an expanded navigation link m:inline element which we report as empty feed.
		///                  XmlNodeType.EndElement m:inline        - The end tag of an expanded navigation link m:inline element which we report as empty feed.
		/// Post-Condition:  XmlNodeType.Element atom:feed (empty)  - The empty start tag of atom:feed.
		///                  XmlNodeType.EndElement atom:feed       - The end tag of the atom:feed.
		///                  XmlNodeType.Element atom:entry (empty) - The empty start tag of the first entry in the feed.
		///                  XmlNodeType.EndElement atom:entry      - The end tag of the first entry in the feed (if it had no nav. links).
		///                  XmlNodeType.Element atom:link          - the atom:link element representing the first navigation link in the first entry in the feed.
		///                  XmlNodeType.Element m:inline (empty)   - The empty start tag of an expanded navigation link m:inline element which we report as empty feed.
		///                  XmlNodeType.EndElement m:inline        - The end tag of an expanded navigation link m:inline element which we report as empty feed.
		/// </remarks>
		// Token: 0x06001170 RID: 4464 RVA: 0x00041354 File Offset: 0x0003F554
		protected override bool ReadAtFeedStartImplementation()
		{
			if (this.atomEntryAndFeedDeserializer.XmlReader.NodeType == XmlNodeType.EndElement || this.CurrentFeedState.FeedElementEmpty)
			{
				this.ReplaceScopeToFeedEnd();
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
		/// Pre-Condition:   XmlNodeType.Element (empty) atom:feed  - The empty start tag of atom:feed
		///                  XmlNodeType.EndElement atom:feed       - The end element of the atom:feed
		///                  XmlNodeType.Element m:inline (empty)   - The empty start tag of an expanded navigation link m:inline element which we report as empty feed.
		///                  XmlNodeType.EndElement m:inline        - The end tag of an expanded navigation link m:inline element which we report as empty feed.
		/// Post-Condition:  Any                                    - The node right after the top-level atom:feed element
		///                  XmlNodeType.EndElement atom:link       - The end of parent expanded link.
		/// </remarks>
		// Token: 0x06001171 RID: 4465 RVA: 0x00041388 File Offset: 0x0003F588
		protected override bool ReadAtFeedEndImplementation()
		{
			bool isTopLevel = base.IsTopLevel;
			bool flag = this.atomEntryAndFeedDeserializer.IsReaderOnInlineEndElement();
			if (!flag)
			{
				this.atomEntryAndFeedDeserializer.ReadFeedEnd();
			}
			base.PopScope(ODataReaderState.FeedEnd);
			bool flag2;
			if (isTopLevel)
			{
				this.atomEntryAndFeedDeserializer.ReadPayloadEnd();
				this.ReplaceScope(ODataReaderState.Completed);
				flag2 = false;
			}
			else
			{
				this.atomEntryAndFeedDeserializer.ReadNavigationLinkContentAfterExpansion(flag);
				this.ReplaceScope(ODataReaderState.NavigationLinkEnd);
				flag2 = true;
			}
			return flag2;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'EntryStart'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element atom:entry (empty) - The empty start tag of atom:entry.
		///                  XmlNodeType.EndElement atom:entry      - The end tag of the atom:entry.
		///                  XmlNodeType.Element atom:link          - The start tag of the atom:link which represents the first navigation link.
		///                  XmlNodeType.Element (empty) m:inline   - the empty m:inline element of an expanded null entry.
		///                  XmlNodeType.EndElement m:inline        - the end element m:inline of an expanded null entry.
		/// Post-Condition:  XmlNodeType.Element atom:entry (empty) - The empty start tag of atom:entry.
		///                  XmlNodeType.EndElement atom:entry      - The end tag of the atom:entry.
		///                  XmlNodeType.Element atom:link          - The start tag of the atom:link which represents the first navigation link.
		///                  XmlNodeType.Element (empty) m:inline   - the empty m:inline element of an expanded null entry.
		///                  XmlNodeType.EndElement m:inline        - the end element m:inline of an expanded null entry.
		/// </remarks>
		// Token: 0x06001172 RID: 4466 RVA: 0x000413F0 File Offset: 0x0003F5F0
		protected override bool ReadAtEntryStartImplementation()
		{
			if (base.CurrentEntry == null)
			{
				this.EndEntry();
			}
			else if (this.atomEntryAndFeedDeserializer.XmlReader.NodeType == XmlNodeType.EndElement || this.CurrentEntryState.EntryElementEmpty)
			{
				this.EndEntry();
			}
			else if (this.atomInputContext.UseServerApiBehavior)
			{
				ODataAtomReaderNavigationLinkDescriptor odataAtomReaderNavigationLinkDescriptor = this.atomEntryAndFeedDeserializer.ReadEntryContent(this.CurrentEntryState);
				if (odataAtomReaderNavigationLinkDescriptor == null)
				{
					this.EndEntry();
				}
				else
				{
					this.StartNavigationLink(odataAtomReaderNavigationLinkDescriptor);
				}
			}
			else
			{
				this.StartNavigationLink(this.CurrentEntryState.FirstNavigationLinkDescriptor);
			}
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'EntryEnd'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element (empty) atom:entry - The empty start tag of atom:entry.
		///                  XmlNodeType.EndElement atom:entry      - The end element of the atom:entry.
		///                  XmlNodeType.Element (empty) m:inline   - the empty m:inline element of an expanded null entry.
		///                  XmlNodeType.EndElement m:inline        - the end element m:inline of an expanded null entry.
		/// Post-Condition:  Any                                    - The node right after the top-level atom:entry element.
		///                  XmlNodeType.EndElement atom:feed       - The end element of the parent feed for the entry.
		///                  XmlNodeType.Element (empty) atom:entry - The empty start tag of the next entry in the parent feed.
		///                  XmlNodeType.EndElement atom:entry      - The end element of the next entry in the parent feed (if it had no nav. links).
		///                  XmlNodeType.Element atom:link          - The start tag of the atom:link which represents the first navigation link in the next entry in the parent feed.
		///                  XmlNodeType.EndElement atom:link       - The end of parent expanded link.
		/// </remarks>
		// Token: 0x06001173 RID: 4467 RVA: 0x0004147C File Offset: 0x0003F67C
		protected override bool ReadAtEntryEndImplementation()
		{
			bool isTopLevel = base.IsTopLevel;
			bool isExpandedLinkContent = base.IsExpandedLinkContent;
			bool flag = base.CurrentEntry == null;
			base.PopScope(ODataReaderState.EntryEnd);
			if (!flag)
			{
				bool flag2 = false;
				if (this.atomInputContext.MessageReaderSettings.AtomEntryXmlCustomizationCallback != null)
				{
					XmlReader xmlReader = this.atomInputContext.PopCustomReader();
					if (!object.ReferenceEquals(this.atomInputContext.XmlReader, xmlReader))
					{
						flag2 = true;
						this.atomEntryAndFeedDeserializersStack.Pop();
						this.atomEntryAndFeedDeserializer = this.atomEntryAndFeedDeserializersStack.Peek();
					}
				}
				if (!flag2)
				{
					this.atomEntryAndFeedDeserializer.ReadEntryEnd();
				}
			}
			bool flag3 = true;
			if (isTopLevel)
			{
				this.atomEntryAndFeedDeserializer.ReadPayloadEnd();
				this.ReplaceScope(ODataReaderState.Completed);
				flag3 = false;
			}
			else if (isExpandedLinkContent)
			{
				this.atomEntryAndFeedDeserializer.ReadNavigationLinkContentAfterExpansion(flag);
				this.ReplaceScope(ODataReaderState.NavigationLinkEnd);
			}
			else if (this.atomEntryAndFeedDeserializer.ReadFeedContent(this.CurrentFeedState, base.IsExpandedLinkContent))
			{
				this.ReadEntryStart();
			}
			else
			{
				this.ReplaceScopeToFeedEnd();
			}
			return flag3;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'NavigationLinkStart'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element atom:link          - the atom:link element representing the navigation link.
		/// Post-Condition: XmlNodeType.Element (empty) atom:link  - the empty atom:link element of a deferred navigation link.
		///                 XmlNodeType.EndElement atom:link       - the end element atom:link of a deferred navigation link.
		///                 XmlNodeType.Element atom:entry         - the atom:entry element of the expanded entry.
		///                 XmlNodeType.Element atom:feed          - the atom:feed element of the expanded feed.
		///                 XmlNodeType.Element (empty) m:inline   - the empty m:inline element of an expanded null entry.
		///                 XmlNodeType.EndElement m:inline        - the end element m:inline of an expanded null entry.
		/// </remarks>
		// Token: 0x06001174 RID: 4468 RVA: 0x0004156C File Offset: 0x0003F76C
		protected override bool ReadAtNavigationLinkStartImplementation()
		{
			ODataNavigationLink currentNavigationLink = base.CurrentNavigationLink;
			IODataAtomReaderEntryState iodataAtomReaderEntryState = (IODataAtomReaderEntryState)base.LinkParentEntityScope;
			ODataAtomReader.AtomScope atomScope = (ODataAtomReader.AtomScope)base.CurrentScope;
			IEdmNavigationProperty navigationProperty = atomScope.NavigationProperty;
			if (this.atomEntryAndFeedDeserializer.XmlReader.IsEmptyElement)
			{
				this.ReadAtNonExpandedNavigationLinkStart();
			}
			else
			{
				this.atomEntryAndFeedDeserializer.XmlReader.Read();
				ODataAtomDeserializerExpandedNavigationLinkContent odataAtomDeserializerExpandedNavigationLinkContent = this.atomEntryAndFeedDeserializer.ReadNavigationLinkContentBeforeExpansion();
				if (odataAtomDeserializerExpandedNavigationLinkContent != ODataAtomDeserializerExpandedNavigationLinkContent.None && navigationProperty == null && this.atomInputContext.Model.IsUserModel() && this.atomInputContext.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.ReportUndeclaredLinkProperty))
				{
					if (this.atomInputContext.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty))
					{
						this.atomEntryAndFeedDeserializer.SkipNavigationLinkContentOnExpansion();
						this.ReadAtNonExpandedNavigationLinkStart();
						return true;
					}
					throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(currentNavigationLink.Name, base.LinkParentEntityScope.EntityType.ODataFullName()));
				}
				else
				{
					switch (odataAtomDeserializerExpandedNavigationLinkContent)
					{
					case ODataAtomDeserializerExpandedNavigationLinkContent.None:
						this.ReadAtNonExpandedNavigationLinkStart();
						break;
					case ODataAtomDeserializerExpandedNavigationLinkContent.Empty:
						if (currentNavigationLink.IsCollection == true)
						{
							ReaderUtils.CheckForDuplicateNavigationLinkNameAndSetAssociationLink(iodataAtomReaderEntryState.DuplicatePropertyNamesChecker, currentNavigationLink, true, new bool?(true));
							this.EnterScope(ODataReaderState.FeedStart, new ODataFeed(), base.CurrentEntityType);
							this.CurrentFeedState.FeedElementEmpty = true;
						}
						else
						{
							currentNavigationLink.IsCollection = new bool?(false);
							ReaderUtils.CheckForDuplicateNavigationLinkNameAndSetAssociationLink(iodataAtomReaderEntryState.DuplicatePropertyNamesChecker, currentNavigationLink, true, new bool?(false));
							this.EnterScope(ODataReaderState.EntryStart, null, base.CurrentEntityType);
						}
						break;
					case ODataAtomDeserializerExpandedNavigationLinkContent.Entry:
						if (currentNavigationLink.IsCollection == true || (navigationProperty != null && navigationProperty.Type.IsCollection()))
						{
							throw new ODataException(Strings.ODataAtomReader_ExpandedEntryInFeedNavigationLink);
						}
						currentNavigationLink.IsCollection = new bool?(false);
						ReaderUtils.CheckForDuplicateNavigationLinkNameAndSetAssociationLink(iodataAtomReaderEntryState.DuplicatePropertyNamesChecker, currentNavigationLink, true, new bool?(false));
						this.ReadEntryStart();
						break;
					case ODataAtomDeserializerExpandedNavigationLinkContent.Feed:
						if (currentNavigationLink.IsCollection == false)
						{
							throw new ODataException(Strings.ODataAtomReader_ExpandedFeedInEntryNavigationLink);
						}
						currentNavigationLink.IsCollection = new bool?(true);
						ReaderUtils.CheckForDuplicateNavigationLinkNameAndSetAssociationLink(iodataAtomReaderEntryState.DuplicatePropertyNamesChecker, currentNavigationLink, true, new bool?(true));
						this.ReadFeedStart();
						break;
					default:
						throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataAtomReader_ReadAtNavigationLinkStartImplementation));
					}
				}
			}
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'NavigationLinkEnd'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (empty) atom:link  - the empty atom:link element of a deferred navigation link.
		///                 XmlNodeType.EndElement atom:link       - the end element atom:link.
		/// Post-Condition: XmlNodeType.EndElement atom:entry      - the end element atom:entry of the parent entry if there are no more navigation links.
		///                 XmlNodeType.Element atom:link          - the atom:link element of the next navigation link of the parent entry.
		/// </remarks>
		// Token: 0x06001175 RID: 4469 RVA: 0x000417C0 File Offset: 0x0003F9C0
		protected override bool ReadAtNavigationLinkEndImplementation()
		{
			this.atomEntryAndFeedDeserializer.ReadNavigationLinkEnd();
			base.PopScope(ODataReaderState.NavigationLinkEnd);
			ODataAtomReaderNavigationLinkDescriptor odataAtomReaderNavigationLinkDescriptor = this.atomEntryAndFeedDeserializer.ReadEntryContent(this.CurrentEntryState);
			if (odataAtomReaderNavigationLinkDescriptor == null)
			{
				this.EndEntry();
			}
			else
			{
				this.StartNavigationLink(odataAtomReaderNavigationLinkDescriptor);
			}
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'EntityReferenceLink'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (empty) atom:link - the empty atom:link element of an entity reference link.
		///                 XmlNodeType.EndElement atom:link      - the end element atom:link of the entity reference link.
		/// Post-Condition: Unchanged                             - the reader doesn't change its position.
		/// </remarks>
		// Token: 0x06001176 RID: 4470 RVA: 0x00041804 File Offset: 0x0003FA04
		protected override bool ReadAtEntityReferenceLink()
		{
			base.PopScope(ODataReaderState.EntityReferenceLink);
			this.ReplaceScope(ODataReaderState.NavigationLinkEnd);
			return true;
		}

		/// <summary>
		/// Reads the start of a feed and sets up the reader state correctly.
		/// </summary>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element                    - The method will fail if it's not atom:feed.
		/// Post-Condition: XmlNodeType.Element (empty) atom:feed  - The feed element when reading top-level feed and the feed element is empty.
		///                 XmlNodeType.EndElement atom:feed       - The end element of the top-level feed (if there were no entries in it).
		///                 XmlNodeType.Element atom:entry         - if the feed contains an entry (the start tag of the first entry)
		/// </remarks>
		// Token: 0x06001177 RID: 4471 RVA: 0x00041818 File Offset: 0x0003FA18
		private void ReadFeedStart()
		{
			ODataFeed odataFeed = new ODataFeed();
			this.atomEntryAndFeedDeserializer.ReadFeedStart();
			this.EnterScope(ODataReaderState.FeedStart, odataFeed, base.CurrentEntityType);
			if (this.atomEntryAndFeedDeserializer.XmlReader.IsEmptyElement)
			{
				this.CurrentFeedState.FeedElementEmpty = true;
				return;
			}
			this.atomEntryAndFeedDeserializer.XmlReader.Read();
			this.atomEntryAndFeedDeserializer.ReadFeedContent(this.CurrentFeedState, base.IsExpandedLinkContent);
		}

		/// <summary>
		/// Reads the start of an entry and sets up the reader state correctly.
		/// </summary>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element                    - The method will fail if it's not atom:entry.
		/// Post-Condition: XmlNodeType.Element (empty) atom:entry - The entry element when reading entry and the entry element is empty.
		///                 XmlNodeType.EndElement atom:entry      - The end element of the entry (if there were no nav. links. in it)
		///                 XmlNodeType.Element atom:link          - The start tag of the atom:link which represents the first navigation link in the entry.
		/// </remarks>
		// Token: 0x06001178 RID: 4472 RVA: 0x0004188C File Offset: 0x0003FA8C
		private void ReadEntryStart()
		{
			ODataEntry odataEntry = ReaderUtils.CreateNewEntry();
			if (this.atomInputContext.MessageReaderSettings.AtomEntryXmlCustomizationCallback != null)
			{
				this.atomEntryAndFeedDeserializer.VerifyEntryStart();
				Uri xmlBaseUri = this.atomInputContext.XmlReader.XmlBaseUri;
				XmlReader xmlReader = this.atomInputContext.MessageReaderSettings.AtomEntryXmlCustomizationCallback(odataEntry, this.atomInputContext.XmlReader, this.atomInputContext.XmlReader.ParentXmlBaseUri);
				if (xmlReader != null)
				{
					if (object.ReferenceEquals(this.atomInputContext.XmlReader, xmlReader))
					{
						throw new ODataException(Strings.ODataAtomReader_EntryXmlCustomizationCallbackReturnedSameInstance);
					}
					this.atomInputContext.PushCustomReader(xmlReader, xmlBaseUri);
					this.atomEntryAndFeedDeserializer = new ODataAtomEntryAndFeedDeserializer(this.atomInputContext);
					this.atomEntryAndFeedDeserializersStack.Push(this.atomEntryAndFeedDeserializer);
				}
				else
				{
					this.atomInputContext.PushCustomReader(this.atomInputContext.XmlReader, null);
				}
			}
			this.atomEntryAndFeedDeserializer.ReadEntryStart(odataEntry);
			this.EnterScope(ODataReaderState.EntryStart, odataEntry, base.CurrentEntityType);
			ODataAtomReader.AtomScope atomScope = (ODataAtomReader.AtomScope)base.CurrentScope;
			atomScope.DuplicatePropertyNamesChecker = this.atomInputContext.CreateDuplicatePropertyNamesChecker();
			string text = this.atomEntryAndFeedDeserializer.FindTypeName();
			base.ApplyEntityTypeNameFromPayload(text);
			if (base.CurrentFeedValidator != null)
			{
				base.CurrentFeedValidator.ValidateEntry(base.CurrentEntityType);
			}
			ODataEntityPropertyMappingCache odataEntityPropertyMappingCache = this.atomInputContext.Model.EnsureEpmCache(this.CurrentEntryState.EntityType, int.MaxValue);
			if (odataEntityPropertyMappingCache != null)
			{
				atomScope.CachedEpm = odataEntityPropertyMappingCache;
			}
			if (this.atomEntryAndFeedDeserializer.XmlReader.IsEmptyElement)
			{
				this.CurrentEntryState.EntryElementEmpty = true;
				return;
			}
			this.atomEntryAndFeedDeserializer.XmlReader.Read();
			if (this.atomInputContext.UseServerApiBehavior)
			{
				this.CurrentEntryState.FirstNavigationLinkDescriptor = null;
				return;
			}
			this.CurrentEntryState.FirstNavigationLinkDescriptor = this.atomEntryAndFeedDeserializer.ReadEntryContent(this.CurrentEntryState);
		}

		/// <summary>
		/// End the entry.
		/// </summary>
		// Token: 0x06001179 RID: 4473 RVA: 0x00041A64 File Offset: 0x0003FC64
		private void EndEntry()
		{
			IODataAtomReaderEntryState currentEntryState = this.CurrentEntryState;
			ODataEntry entry = currentEntryState.Entry;
			if (entry != null)
			{
				if (currentEntryState.CachedEpm != null)
				{
					ODataAtomReader.AtomScope atomScope = (ODataAtomReader.AtomScope)base.CurrentScope;
					if (atomScope.HasAtomEntryMetadata)
					{
						EpmSyndicationReader.ReadEntryEpm(currentEntryState, this.atomInputContext);
					}
					if (atomScope.HasEpmCustomReaderValueCache)
					{
						EpmCustomReader.ReadEntryEpm(currentEntryState, this.atomInputContext);
					}
				}
				if (currentEntryState.AtomEntryMetadata != null)
				{
					entry.SetAnnotation<AtomEntryMetadata>(currentEntryState.AtomEntryMetadata);
				}
				IEdmEntityType entityType = currentEntryState.EntityType;
				if (currentEntryState.MediaLinkEntry == null && entityType != null && this.atomInputContext.Model.HasDefaultStream(entityType))
				{
					ODataAtomEntryAndFeedDeserializer.EnsureMediaResource(currentEntryState, true);
				}
				bool flag = this.atomInputContext.UseDefaultFormatBehavior || this.atomInputContext.UseServerFormatBehavior;
				ValidationUtils.ValidateEntryMetadataResource(entry, entityType, this.atomInputContext.Model, flag);
			}
			base.EndEntry(new ODataAtomReader.AtomScope(ODataReaderState.EntryEnd, this.Item, base.CurrentEntityType));
		}

		/// <summary>
		/// Starts the navigation link.
		/// Does metadata validation of the navigation link and sets up the reader to report it.
		/// </summary>
		/// <param name="navigationLinkDescriptor">The navigation link descriptor for the navigation link to start.</param>
		// Token: 0x0600117A RID: 4474 RVA: 0x00041B54 File Offset: 0x0003FD54
		private void StartNavigationLink(ODataAtomReaderNavigationLinkDescriptor navigationLinkDescriptor)
		{
			IEdmEntityType edmEntityType = null;
			if (navigationLinkDescriptor.NavigationProperty != null)
			{
				IEdmTypeReference type = navigationLinkDescriptor.NavigationProperty.Type;
				if (!type.IsCollection())
				{
					if (navigationLinkDescriptor.NavigationLink.IsCollection == true)
					{
						throw new ODataException(Strings.ODataAtomReader_FeedNavigationLinkForResourceReferenceProperty(navigationLinkDescriptor.NavigationLink.Name));
					}
					navigationLinkDescriptor.NavigationLink.IsCollection = new bool?(false);
					edmEntityType = type.AsEntity().EntityDefinition();
				}
				else
				{
					if (navigationLinkDescriptor.NavigationLink.IsCollection == null)
					{
						navigationLinkDescriptor.NavigationLink.IsCollection = new bool?(true);
					}
					edmEntityType = type.AsCollection().ElementType().AsEntity()
						.EntityDefinition();
				}
			}
			this.EnterScope(ODataReaderState.NavigationLinkStart, navigationLinkDescriptor.NavigationLink, edmEntityType);
			((ODataAtomReader.AtomScope)base.CurrentScope).NavigationProperty = navigationLinkDescriptor.NavigationProperty;
		}

		/// <summary>
		/// Moves the reader from the start state of a non-expanded navigation link.
		/// </summary>
		// Token: 0x0600117B RID: 4475 RVA: 0x00041C38 File Offset: 0x0003FE38
		private void ReadAtNonExpandedNavigationLinkStart()
		{
			ODataNavigationLink currentNavigationLink = base.CurrentNavigationLink;
			IODataAtomReaderEntryState iodataAtomReaderEntryState = (IODataAtomReaderEntryState)base.LinkParentEntityScope;
			ReaderUtils.CheckForDuplicateNavigationLinkNameAndSetAssociationLink(iodataAtomReaderEntryState.DuplicatePropertyNamesChecker, currentNavigationLink, false, currentNavigationLink.IsCollection);
			if (!this.atomInputContext.ReadingResponse)
			{
				this.EnterScope(ODataReaderState.EntityReferenceLink, new ODataEntityReferenceLink
				{
					Url = currentNavigationLink.Url
				}, null);
				return;
			}
			ODataAtomReader.AtomScope atomScope = (ODataAtomReader.AtomScope)base.CurrentScope;
			IEdmNavigationProperty navigationProperty = atomScope.NavigationProperty;
			if (currentNavigationLink.IsCollection == false && navigationProperty != null && navigationProperty.Type.IsCollection())
			{
				throw new ODataException(Strings.ODataAtomReader_DeferredEntryInFeedNavigationLink);
			}
			this.ReplaceScope(ODataReaderState.NavigationLinkEnd);
		}

		/// <summary>
		/// Creates a new <see cref="T:Microsoft.Data.OData.Atom.ODataAtomReader.AtomScope" /> for the specified <paramref name="state" /> and
		/// with the provided <paramref name="item" /> and pushes it on the stack of scopes.
		/// </summary>
		/// <param name="state">The <see cref="T:Microsoft.Data.OData.ODataReaderState" /> to use for the new scope.</param>
		/// <param name="item">The item to attach with the state in the new scope.</param>
		/// <param name="expectedEntityType">The expected type for the new scope.</param>
		// Token: 0x0600117C RID: 4476 RVA: 0x00041CE9 File Offset: 0x0003FEE9
		private void EnterScope(ODataReaderState state, ODataItem item, IEdmEntityType expectedEntityType)
		{
			base.EnterScope(new ODataAtomReader.AtomScope(state, item, expectedEntityType));
		}

		/// <summary>
		/// Replaces the current scope with a new <see cref="T:Microsoft.Data.OData.Atom.ODataAtomReader.AtomScope" /> with the specified <paramref name="state" /> and
		/// the item of the current scope.
		/// </summary>
		/// <param name="state">The <see cref="T:Microsoft.Data.OData.ODataReaderState" /> to use for the new scope.</param>
		// Token: 0x0600117D RID: 4477 RVA: 0x00041CF9 File Offset: 0x0003FEF9
		private void ReplaceScope(ODataReaderState state)
		{
			base.ReplaceScope(new ODataAtomReader.AtomScope(state, this.Item, base.CurrentEntityType));
		}

		/// <summary>
		/// Replaces the current scope with a new FeedEnd scope and the item of the current scope.
		/// </summary>
		// Token: 0x0600117E RID: 4478 RVA: 0x00041D14 File Offset: 0x0003FF14
		private void ReplaceScopeToFeedEnd()
		{
			IODataAtomReaderFeedState currentFeedState = this.CurrentFeedState;
			ODataFeed currentFeed = base.CurrentFeed;
			if (this.atomInputContext.MessageReaderSettings.EnableAtomMetadataReading)
			{
				currentFeed.SetAnnotation<AtomFeedMetadata>(currentFeedState.AtomFeedMetadata);
			}
			this.ReplaceScope(ODataReaderState.FeedEnd);
		}

		/// <summary>The input to read the payload from.</summary>
		// Token: 0x04000661 RID: 1633
		private readonly ODataAtomInputContext atomInputContext;

		/// <summary>The deserializer to use to read input.</summary>
		// Token: 0x04000662 RID: 1634
		private ODataAtomEntryAndFeedDeserializer atomEntryAndFeedDeserializer;

		/// <summary>Stack of entry and feed deserializers, we need to create a new one for each XML customization
		/// so that the strings get atomized again and so that we can return to the original one without reatomizing everything.</summary>
		// Token: 0x04000663 RID: 1635
		private Stack<ODataAtomEntryAndFeedDeserializer> atomEntryAndFeedDeserializersStack;

		/// <summary>
		/// A reader scope; keeping track of the current reader state and an item associated with this state.
		/// </summary>
		// Token: 0x0200022B RID: 555
		private sealed class AtomScope : ODataReaderCore.Scope, IODataAtomReaderEntryState, IODataAtomReaderFeedState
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
			// Token: 0x0600117F RID: 4479 RVA: 0x00041D54 File Offset: 0x0003FF54
			internal AtomScope(ODataReaderState state, ODataItem item, IEdmEntityType expectedEntityType)
				: base(state, item, null, expectedEntityType)
			{
			}

			/// <summary>
			/// Flag which indicates that the element representing the current state is empty.
			/// </summary>
			// Token: 0x170003BB RID: 955
			// (get) Token: 0x06001180 RID: 4480 RVA: 0x00041D60 File Offset: 0x0003FF60
			// (set) Token: 0x06001181 RID: 4481 RVA: 0x00041D6D File Offset: 0x0003FF6D
			public bool ElementEmpty
			{
				get
				{
					return (this.atomScopeState & ODataAtomReader.AtomScope.AtomScopeStateBitMask.EmptyElement) == ODataAtomReader.AtomScope.AtomScopeStateBitMask.EmptyElement;
				}
				set
				{
					if (value)
					{
						this.atomScopeState |= ODataAtomReader.AtomScope.AtomScopeStateBitMask.EmptyElement;
						return;
					}
					this.atomScopeState &= ~ODataAtomReader.AtomScope.AtomScopeStateBitMask.EmptyElement;
				}
			}

			/// <summary>
			/// Flag indicating if we have already made a decision about the current Entry (represented by this scope)
			/// and its being MLE or not.
			/// If this property has a null value, we don't know for sure yet (both are possible), if it has non-null value
			/// then we already know for sure and if we find something different we should fail.
			/// </summary>
			// Token: 0x170003BC RID: 956
			// (get) Token: 0x06001182 RID: 4482 RVA: 0x00041D90 File Offset: 0x0003FF90
			// (set) Token: 0x06001183 RID: 4483 RVA: 0x00041D98 File Offset: 0x0003FF98
			public bool? MediaLinkEntry
			{
				get
				{
					return this.mediaLinkEntry;
				}
				set
				{
					if (this.mediaLinkEntry != null && this.mediaLinkEntry.Value != value)
					{
						throw new ODataException(Strings.ODataAtomReader_MediaLinkEntryMismatch);
					}
					this.mediaLinkEntry = value;
				}
			}

			/// <summary>
			/// If the reader finds a navigation link to report, but it must first report the parent entry
			/// it will store the navigation link descriptor in this property. So this will only ever store the first navigation link of an entry.
			/// </summary>
			// Token: 0x170003BD RID: 957
			// (get) Token: 0x06001184 RID: 4484 RVA: 0x00041DEB File Offset: 0x0003FFEB
			// (set) Token: 0x06001185 RID: 4485 RVA: 0x00041DF3 File Offset: 0x0003FFF3
			public ODataAtomReaderNavigationLinkDescriptor FirstNavigationLinkDescriptor { get; set; }

			/// <summary>
			/// The duplicate property names checker for the entry represented by the current state.
			/// </summary>
			// Token: 0x170003BE RID: 958
			// (get) Token: 0x06001186 RID: 4486 RVA: 0x00041DFC File Offset: 0x0003FFFC
			// (set) Token: 0x06001187 RID: 4487 RVA: 0x00041E04 File Offset: 0x00040004
			public DuplicatePropertyNamesChecker DuplicatePropertyNamesChecker { get; set; }

			/// <summary>
			/// The EPM information for the entry, or null if there's no EPM for this entry.
			/// </summary>
			// Token: 0x170003BF RID: 959
			// (get) Token: 0x06001188 RID: 4488 RVA: 0x00041E0D File Offset: 0x0004000D
			// (set) Token: 0x06001189 RID: 4489 RVA: 0x00041E15 File Offset: 0x00040015
			public ODataEntityPropertyMappingCache CachedEpm { get; set; }

			/// <summary>
			/// trye if the EpmCustomReaderValueCache has been initialized; false otherwise.
			/// </summary>
			// Token: 0x170003C0 RID: 960
			// (get) Token: 0x0600118A RID: 4490 RVA: 0x00041E1E File Offset: 0x0004001E
			public bool HasEpmCustomReaderValueCache
			{
				get
				{
					return this.epmCustomReaderValueCache != null;
				}
			}

			/// <summary>
			/// true if the AtomEntryMetadata has been initialized; false otherwise.
			/// </summary>
			// Token: 0x170003C1 RID: 961
			// (get) Token: 0x0600118B RID: 4491 RVA: 0x00041E2C File Offset: 0x0004002C
			public bool HasAtomEntryMetadata
			{
				get
				{
					return this.atomEntryMetadata != null;
				}
			}

			/// <summary>
			/// The navigation property retrieved from the metadata when reading a navigation link.
			/// </summary>
			// Token: 0x170003C2 RID: 962
			// (get) Token: 0x0600118C RID: 4492 RVA: 0x00041E3A File Offset: 0x0004003A
			// (set) Token: 0x0600118D RID: 4493 RVA: 0x00041E42 File Offset: 0x00040042
			public IEdmNavigationProperty NavigationProperty { get; set; }

			/// <summary>
			/// The entry being read.
			/// </summary>
			// Token: 0x170003C3 RID: 963
			// (get) Token: 0x0600118E RID: 4494 RVA: 0x00041E4B File Offset: 0x0004004B
			ODataEntry IODataAtomReaderEntryState.Entry
			{
				get
				{
					return (ODataEntry)base.Item;
				}
			}

			/// <summary>
			/// The entity type for the entry (if available)
			/// </summary>
			// Token: 0x170003C4 RID: 964
			// (get) Token: 0x0600118F RID: 4495 RVA: 0x00041E58 File Offset: 0x00040058
			IEdmEntityType IODataAtomReaderEntryState.EntityType
			{
				get
				{
					return base.EntityType;
				}
			}

			/// <summary>
			/// Flag which indicates that the ATOM entry element representing the entry is empty.
			/// </summary>
			// Token: 0x170003C5 RID: 965
			// (get) Token: 0x06001190 RID: 4496 RVA: 0x00041E60 File Offset: 0x00040060
			// (set) Token: 0x06001191 RID: 4497 RVA: 0x00041E68 File Offset: 0x00040068
			bool IODataAtomReaderEntryState.EntryElementEmpty
			{
				get
				{
					return this.ElementEmpty;
				}
				set
				{
					this.ElementEmpty = value;
				}
			}

			/// <summary>
			/// Flag which indicates whether we have found a read link for this entry (even if it had a null URI value).
			/// </summary>
			// Token: 0x170003C6 RID: 966
			// (get) Token: 0x06001192 RID: 4498 RVA: 0x00041E71 File Offset: 0x00040071
			// (set) Token: 0x06001193 RID: 4499 RVA: 0x00041E7A File Offset: 0x0004007A
			bool IODataAtomReaderEntryState.HasReadLink
			{
				get
				{
					return this.GetAtomScopeState(ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasReadLink);
				}
				set
				{
					this.SetAtomScopeState(value, ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasReadLink);
				}
			}

			/// <summary>
			/// Flag which indicates whether we have found an edit link for this entry (even if it had a null URI value).
			/// </summary>
			// Token: 0x170003C7 RID: 967
			// (get) Token: 0x06001194 RID: 4500 RVA: 0x00041E84 File Offset: 0x00040084
			// (set) Token: 0x06001195 RID: 4501 RVA: 0x00041E8D File Offset: 0x0004008D
			bool IODataAtomReaderEntryState.HasEditLink
			{
				get
				{
					return this.GetAtomScopeState(ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasEditLink);
				}
				set
				{
					this.SetAtomScopeState(value, ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasEditLink);
				}
			}

			/// <summary>
			/// Flag which indicates whether we have found an edit-media link for this entry (even if it had a null URI value).
			/// </summary>
			// Token: 0x170003C8 RID: 968
			// (get) Token: 0x06001196 RID: 4502 RVA: 0x00041E97 File Offset: 0x00040097
			// (set) Token: 0x06001197 RID: 4503 RVA: 0x00041EA4 File Offset: 0x000400A4
			bool IODataAtomReaderEntryState.HasEditMediaLink
			{
				get
				{
					return this.GetAtomScopeState(ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasEditMediaLink);
				}
				set
				{
					this.SetAtomScopeState(value, ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasEditMediaLink);
				}
			}

			/// <summary>
			/// Flag which indicates whether we have found an id element for this entry.
			/// </summary>
			// Token: 0x170003C9 RID: 969
			// (get) Token: 0x06001198 RID: 4504 RVA: 0x00041EB2 File Offset: 0x000400B2
			// (set) Token: 0x06001199 RID: 4505 RVA: 0x00041EBB File Offset: 0x000400BB
			bool IODataAtomReaderEntryState.HasId
			{
				get
				{
					return this.GetAtomScopeState(ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasId);
				}
				set
				{
					this.SetAtomScopeState(value, ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasId);
				}
			}

			/// <summary>
			/// Flag which indicates whether we have found a content element for this entry.
			/// </summary>
			// Token: 0x170003CA RID: 970
			// (get) Token: 0x0600119A RID: 4506 RVA: 0x00041EC5 File Offset: 0x000400C5
			// (set) Token: 0x0600119B RID: 4507 RVA: 0x00041ECF File Offset: 0x000400CF
			bool IODataAtomReaderEntryState.HasContent
			{
				get
				{
					return this.GetAtomScopeState(ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasContent);
				}
				set
				{
					this.SetAtomScopeState(value, ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasContent);
				}
			}

			/// <summary>
			/// Flag which indicates whether we have found a category element for this entry.
			/// </summary>
			// Token: 0x170003CB RID: 971
			// (get) Token: 0x0600119C RID: 4508 RVA: 0x00041EDA File Offset: 0x000400DA
			// (set) Token: 0x0600119D RID: 4509 RVA: 0x00041EE4 File Offset: 0x000400E4
			bool IODataAtomReaderEntryState.HasTypeNameCategory
			{
				get
				{
					return this.GetAtomScopeState(ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasTypeNameCategory);
				}
				set
				{
					this.SetAtomScopeState(value, ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasTypeNameCategory);
				}
			}

			/// <summary>
			/// Flag which indicates whether we have found a m:properties element for this entry.
			/// </summary>
			// Token: 0x170003CC RID: 972
			// (get) Token: 0x0600119E RID: 4510 RVA: 0x00041EEF File Offset: 0x000400EF
			// (set) Token: 0x0600119F RID: 4511 RVA: 0x00041EF9 File Offset: 0x000400F9
			bool IODataAtomReaderEntryState.HasProperties
			{
				get
				{
					return this.GetAtomScopeState(ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasProperties);
				}
				set
				{
					this.SetAtomScopeState(value, ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasProperties);
				}
			}

			/// <summary>
			/// Flag which indicates whether we have found a m:count elemnent for this feed.
			/// </summary>
			// Token: 0x170003CD RID: 973
			// (get) Token: 0x060011A0 RID: 4512 RVA: 0x00041F04 File Offset: 0x00040104
			// (set) Token: 0x060011A1 RID: 4513 RVA: 0x00041F11 File Offset: 0x00040111
			bool IODataAtomReaderFeedState.HasCount
			{
				get
				{
					return this.GetAtomScopeState(ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasCount);
				}
				set
				{
					this.SetAtomScopeState(value, ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasCount);
				}
			}

			/// <summary>
			/// Flag which indicates whether we have found a link[@rel='next'] elemnent for this feed.
			/// </summary>
			// Token: 0x170003CE RID: 974
			// (get) Token: 0x060011A2 RID: 4514 RVA: 0x00041F1F File Offset: 0x0004011F
			// (set) Token: 0x060011A3 RID: 4515 RVA: 0x00041F2C File Offset: 0x0004012C
			bool IODataAtomReaderFeedState.HasNextPageLink
			{
				get
				{
					return this.GetAtomScopeState(ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasNextPageLinkInFeed);
				}
				set
				{
					this.SetAtomScopeState(value, ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasNextPageLinkInFeed);
				}
			}

			/// <summary>
			/// Flag which indicates whether we have found a link[@rel='self'] elemnent for this feed.
			/// </summary>
			// Token: 0x170003CF RID: 975
			// (get) Token: 0x060011A4 RID: 4516 RVA: 0x00041F3A File Offset: 0x0004013A
			// (set) Token: 0x060011A5 RID: 4517 RVA: 0x00041F47 File Offset: 0x00040147
			bool IODataAtomReaderFeedState.HasReadLink
			{
				get
				{
					return this.GetAtomScopeState(ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasReadLinkInFeed);
				}
				set
				{
					this.SetAtomScopeState(value, ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasReadLinkInFeed);
				}
			}

			/// <summary>
			/// Flag which indicates if a link[@rel='http://docs.oasis-open.org/odata/ns/delta'] element was found.
			/// </summary>
			// Token: 0x170003D0 RID: 976
			// (get) Token: 0x060011A6 RID: 4518 RVA: 0x00041F55 File Offset: 0x00040155
			// (set) Token: 0x060011A7 RID: 4519 RVA: 0x00041F62 File Offset: 0x00040162
			bool IODataAtomReaderFeedState.HasDeltaLink
			{
				get
				{
					return this.GetAtomScopeState(ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasDeltaLink);
				}
				set
				{
					this.SetAtomScopeState(value, ODataAtomReader.AtomScope.AtomScopeStateBitMask.HasDeltaLink);
				}
			}

			/// <summary>
			/// The ATOM entry metadata to fill as we read the content of the entry.
			/// </summary>
			// Token: 0x170003D1 RID: 977
			// (get) Token: 0x060011A8 RID: 4520 RVA: 0x00041F70 File Offset: 0x00040170
			AtomEntryMetadata IODataAtomReaderEntryState.AtomEntryMetadata
			{
				get
				{
					if (this.atomEntryMetadata == null)
					{
						this.atomEntryMetadata = AtomMetadataReaderUtils.CreateNewAtomEntryMetadata();
					}
					return this.atomEntryMetadata;
				}
			}

			/// <summary>
			/// The cache for values read from custom EPM.
			/// </summary>
			/// <remarks>
			/// This should only be accessed if there's CachedEpm available for this entry.
			/// </remarks>
			// Token: 0x170003D2 RID: 978
			// (get) Token: 0x060011A9 RID: 4521 RVA: 0x00041F8C File Offset: 0x0004018C
			EpmCustomReaderValueCache IODataAtomReaderEntryState.EpmCustomReaderValueCache
			{
				get
				{
					EpmCustomReaderValueCache epmCustomReaderValueCache;
					if ((epmCustomReaderValueCache = this.epmCustomReaderValueCache) == null)
					{
						epmCustomReaderValueCache = (this.epmCustomReaderValueCache = new EpmCustomReaderValueCache());
					}
					return epmCustomReaderValueCache;
				}
			}

			/// <summary>
			/// The feed metadata to fill as we read the content of a feed.
			/// </summary>
			// Token: 0x170003D3 RID: 979
			// (get) Token: 0x060011AA RID: 4522 RVA: 0x00041FB1 File Offset: 0x000401B1
			AtomFeedMetadata IODataAtomReaderFeedState.AtomFeedMetadata
			{
				get
				{
					if (this.atomFeedMetadata == null)
					{
						this.atomFeedMetadata = AtomMetadataReaderUtils.CreateNewAtomFeedMetadata();
					}
					return this.atomFeedMetadata;
				}
			}

			/// <summary>
			/// The feed being read.
			/// </summary>
			// Token: 0x170003D4 RID: 980
			// (get) Token: 0x060011AB RID: 4523 RVA: 0x00041FCC File Offset: 0x000401CC
			ODataFeed IODataAtomReaderFeedState.Feed
			{
				get
				{
					return (ODataFeed)base.Item;
				}
			}

			/// <summary>
			/// Flag which indicates that the ATOM feed element representing the feed is empty.
			/// </summary>
			// Token: 0x170003D5 RID: 981
			// (get) Token: 0x060011AC RID: 4524 RVA: 0x00041FD9 File Offset: 0x000401D9
			// (set) Token: 0x060011AD RID: 4525 RVA: 0x00041FE1 File Offset: 0x000401E1
			bool IODataAtomReaderFeedState.FeedElementEmpty
			{
				get
				{
					return this.ElementEmpty;
				}
				set
				{
					this.ElementEmpty = value;
				}
			}

			/// <summary>
			/// Sets the bit identified by the <paramref name="bitMask" /> if <paramref name="value" /> is true, otherwise clears it.
			/// </summary>
			/// <param name="value">Indicates if the <paramref name="bitMask" /> should be set</param>
			/// <param name="bitMask">Identifies the bit to set in atomScopeState</param>
			// Token: 0x060011AE RID: 4526 RVA: 0x00041FEA File Offset: 0x000401EA
			private void SetAtomScopeState(bool value, ODataAtomReader.AtomScope.AtomScopeStateBitMask bitMask)
			{
				if (value)
				{
					this.atomScopeState |= bitMask;
					return;
				}
				this.atomScopeState &= ~bitMask;
			}

			/// <summary>
			/// Returns true if the bit identified by <paramref name="bitMask" /> is set, false otherwise.
			/// </summary>
			/// <param name="bitMask">Identifies the bit to set in atomScopeState</param>
			/// <returns>True if the bit identified by the <paramref name="bitMask" /> is set, false otherwise</returns>
			// Token: 0x060011AF RID: 4527 RVA: 0x0004200D File Offset: 0x0004020D
			private bool GetAtomScopeState(ODataAtomReader.AtomScope.AtomScopeStateBitMask bitMask)
			{
				return (this.atomScopeState & bitMask) == bitMask;
			}

			/// <summary>
			/// Flag indicating if we have already made a decision about the current Entry (represented by this scope)
			/// and its being MLE or not.
			/// If this property have null value, we don't know for sure yet (both are possible), it it has non-null value
			/// then we already know for sure and if we find something different we should fail.
			/// </summary>
			// Token: 0x04000664 RID: 1636
			private bool? mediaLinkEntry;

			/// <summary>
			/// Bitfield to track the current state of the ATOM scope.
			/// </summary>
			// Token: 0x04000665 RID: 1637
			private ODataAtomReader.AtomScope.AtomScopeStateBitMask atomScopeState;

			/// <summary>
			/// The ATOM entry metadata to fill as we read the content of the entry.
			/// </summary>
			/// <remarks>
			/// This is lazily initialized only when it's actually needed.
			/// </remarks>
			// Token: 0x04000666 RID: 1638
			private AtomEntryMetadata atomEntryMetadata;

			/// <summary>
			/// The ATOM feed metadata to fill as we read the content of the entry.
			/// </summary>
			/// <remarks>
			/// This is lazily initialized only when it's actually needed.
			/// </remarks>
			// Token: 0x04000667 RID: 1639
			private AtomFeedMetadata atomFeedMetadata;

			/// <summary>
			/// The cache for values read from custom EPM.
			/// </summary>
			/// <remarks>
			/// This is lazily initialized only when it's actually needed.
			/// </remarks>
			// Token: 0x04000668 RID: 1640
			private EpmCustomReaderValueCache epmCustomReaderValueCache;

			/// <summary>
			/// An enumeration of the various kinds of properties on an entity reference link collection.
			/// </summary>
			// Token: 0x0200022C RID: 556
			[Flags]
			private enum AtomScopeStateBitMask
			{
				/// <summary>No state information.</summary>
				// Token: 0x0400066E RID: 1646
				None = 0,
				/// <summary>Empty element.</summary>
				// Token: 0x0400066F RID: 1647
				EmptyElement = 1,
				/// <summary>A read link has been detected for this entry.</summary>
				// Token: 0x04000670 RID: 1648
				HasReadLink = 2,
				/// <summary>An edit link has been detected for this entry.</summary>
				// Token: 0x04000671 RID: 1649
				HasEditLink = 4,
				/// <summary>An id link has been detected for this entry.</summary>
				// Token: 0x04000672 RID: 1650
				HasId = 8,
				/// <summary>A content element has been detected for this entry.</summary>
				// Token: 0x04000673 RID: 1651
				HasContent = 16,
				/// <summary>A category element which has the required type name has been detected for this entry.</summary>
				// Token: 0x04000674 RID: 1652
				HasTypeNameCategory = 32,
				/// <summary>A m:properties element has been detected for this entry.</summary>
				// Token: 0x04000675 RID: 1653
				HasProperties = 64,
				/// <summary>A m:count link has been detected for this feed.</summary>
				// Token: 0x04000676 RID: 1654
				HasCount = 128,
				/// <summary>A link[@rel='next'] link has been detected for this feed.</summary>
				// Token: 0x04000677 RID: 1655
				HasNextPageLinkInFeed = 256,
				/// <summary>A link[@rel='self'] link has been detected for this feed.</summary>
				// Token: 0x04000678 RID: 1656
				HasReadLinkInFeed = 512,
				/// <summary>An edit-media link has been detected for this entry.</summary>
				// Token: 0x04000679 RID: 1657
				HasEditMediaLink = 1024,
				/// <summary>A link[@rel='http://docs.oasis-open.org/odata/ns/delta'] has been detected for this entry.</summary>
				// Token: 0x0400067A RID: 1658
				HasDeltaLink = 2048
			}
		}
	}
}
