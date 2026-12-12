using System;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// Implementation of the ODataWriter for the Verbose JSON format.
	/// </summary>
	// Token: 0x02000294 RID: 660
	internal sealed class ODataVerboseJsonWriter : ODataWriterCore
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonOutputContext">The output context to write to.</param>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <param name="writingFeed">true if the writer is created for writing a feed; false when it is created for writing an entry.</param>
		// Token: 0x0600163E RID: 5694 RVA: 0x00051613 File Offset: 0x0004F813
		internal ODataVerboseJsonWriter(ODataVerboseJsonOutputContext jsonOutputContext, IEdmEntitySet entitySet, IEdmEntityType entityType, bool writingFeed)
			: base(jsonOutputContext, entitySet, entityType, writingFeed)
		{
			this.verboseJsonOutputContext = jsonOutputContext;
			this.verboseJsonEntryAndFeedSerializer = new ODataVerboseJsonEntryAndFeedSerializer(this.verboseJsonOutputContext);
		}

		/// <summary>
		/// Returns the current VerboseJsonFeedScope.
		/// </summary>
		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x0600163F RID: 5695 RVA: 0x00051638 File Offset: 0x0004F838
		private ODataVerboseJsonWriter.VerboseJsonFeedScope CurrentFeedScope
		{
			get
			{
				return base.CurrentScope as ODataVerboseJsonWriter.VerboseJsonFeedScope;
			}
		}

		/// <summary>
		/// Check if the object has been disposed; called from all public API methods. Throws an ObjectDisposedException if the object
		/// has already been disposed.
		/// </summary>
		// Token: 0x06001640 RID: 5696 RVA: 0x00051652 File Offset: 0x0004F852
		protected override void VerifyNotDisposed()
		{
			this.verboseJsonOutputContext.VerifyNotDisposed();
		}

		/// <summary>
		/// Flush the output.
		/// </summary>
		// Token: 0x06001641 RID: 5697 RVA: 0x0005165F File Offset: 0x0004F85F
		protected override void FlushSynchronously()
		{
			this.verboseJsonOutputContext.Flush();
		}

		/// <summary>
		/// Flush the output.
		/// </summary>
		/// <returns>Task representing the pending flush operation.</returns>
		// Token: 0x06001642 RID: 5698 RVA: 0x0005166C File Offset: 0x0004F86C
		protected override Task FlushAsynchronously()
		{
			return this.verboseJsonOutputContext.FlushAsync();
		}

		/// <summary>
		/// Starts writing a payload (called exactly once before anything else)
		/// </summary>
		// Token: 0x06001643 RID: 5699 RVA: 0x00051679 File Offset: 0x0004F879
		protected override void StartPayload()
		{
			this.verboseJsonEntryAndFeedSerializer.WritePayloadStart();
		}

		/// <summary>
		/// Ends writing a payload (called exactly once after everything else in case of success)
		/// </summary>
		// Token: 0x06001644 RID: 5700 RVA: 0x00051686 File Offset: 0x0004F886
		protected override void EndPayload()
		{
			this.verboseJsonEntryAndFeedSerializer.WritePayloadEnd();
		}

		/// <summary>
		/// Start writing an entry.
		/// </summary>
		/// <param name="entry">The entry to write.</param>
		// Token: 0x06001645 RID: 5701 RVA: 0x00051694 File Offset: 0x0004F894
		protected override void StartEntry(ODataEntry entry)
		{
			if (entry == null)
			{
				this.verboseJsonOutputContext.JsonWriter.WriteValue(null);
				return;
			}
			this.verboseJsonOutputContext.JsonWriter.StartObjectScope();
			ProjectedPropertiesAnnotation projectedPropertiesAnnotation = ODataWriterCore.GetProjectedPropertiesAnnotation(base.CurrentScope);
			this.verboseJsonEntryAndFeedSerializer.WriteEntryMetadata(entry, projectedPropertiesAnnotation, base.EntryEntityType, base.DuplicatePropertyNamesChecker);
		}

		/// <summary>
		/// Finish writing an entry.
		/// </summary>
		/// <param name="entry">The entry to write.</param>
		// Token: 0x06001646 RID: 5702 RVA: 0x000516EC File Offset: 0x0004F8EC
		protected override void EndEntry(ODataEntry entry)
		{
			if (entry == null)
			{
				return;
			}
			ProjectedPropertiesAnnotation projectedPropertiesAnnotation = ODataWriterCore.GetProjectedPropertiesAnnotation(base.CurrentScope);
			this.verboseJsonEntryAndFeedSerializer.WriteProperties(base.EntryEntityType, entry.Properties, false, base.DuplicatePropertyNamesChecker, projectedPropertiesAnnotation);
			this.verboseJsonOutputContext.JsonWriter.EndObjectScope();
		}

		/// <summary>
		/// Start writing a feed.
		/// </summary>
		/// <param name="feed">The feed to write.</param>
		// Token: 0x06001647 RID: 5703 RVA: 0x00051738 File Offset: 0x0004F938
		protected override void StartFeed(ODataFeed feed)
		{
			if (base.ParentNavigationLink == null || this.verboseJsonOutputContext.WritingResponse)
			{
				if (this.verboseJsonOutputContext.Version >= ODataVersion.V2 && this.verboseJsonOutputContext.WritingResponse)
				{
					this.verboseJsonOutputContext.JsonWriter.StartObjectScope();
					this.WriteFeedCount(feed);
					this.verboseJsonOutputContext.JsonWriter.WriteDataArrayName();
				}
				this.verboseJsonOutputContext.JsonWriter.StartArrayScope();
			}
		}

		/// <summary>
		/// Finish writing a feed.
		/// </summary>
		/// <param name="feed">The feed to write.</param>
		// Token: 0x06001648 RID: 5704 RVA: 0x000517AC File Offset: 0x0004F9AC
		protected override void EndFeed(ODataFeed feed)
		{
			if (base.ParentNavigationLink == null || this.verboseJsonOutputContext.WritingResponse)
			{
				this.verboseJsonOutputContext.JsonWriter.EndArrayScope();
				Uri nextPageLink = feed.NextPageLink;
				if (this.verboseJsonOutputContext.Version >= ODataVersion.V2 && this.verboseJsonOutputContext.WritingResponse)
				{
					this.WriteFeedCount(feed);
					if (nextPageLink != null)
					{
						this.verboseJsonOutputContext.JsonWriter.WriteName("__next");
						this.verboseJsonOutputContext.JsonWriter.WriteValue(this.verboseJsonEntryAndFeedSerializer.UriToAbsoluteUriString(nextPageLink));
					}
					this.verboseJsonOutputContext.JsonWriter.EndObjectScope();
				}
			}
		}

		/// <summary>
		/// Start writing a deferred (non-expanded) navigation link.
		/// </summary>
		/// <param name="navigationLink">The navigation link to write.</param>
		// Token: 0x06001649 RID: 5705 RVA: 0x00051854 File Offset: 0x0004FA54
		protected override void WriteDeferredNavigationLink(ODataNavigationLink navigationLink)
		{
			WriterValidationUtils.ValidateNavigationLinkUrlPresent(navigationLink);
			this.verboseJsonOutputContext.JsonWriter.WriteName(navigationLink.Name);
			this.verboseJsonOutputContext.JsonWriter.StartObjectScope();
			this.verboseJsonOutputContext.JsonWriter.WriteName("__deferred");
			this.verboseJsonOutputContext.JsonWriter.StartObjectScope();
			this.verboseJsonOutputContext.JsonWriter.WriteName("uri");
			this.verboseJsonOutputContext.JsonWriter.WriteValue(this.verboseJsonEntryAndFeedSerializer.UriToAbsoluteUriString(navigationLink.Url));
			this.verboseJsonOutputContext.JsonWriter.EndObjectScope();
			this.verboseJsonOutputContext.JsonWriter.EndObjectScope();
		}

		/// <summary>
		/// Start writing a navigation link with content.
		/// </summary>
		/// <param name="navigationLink">The navigation link to write.</param>
		// Token: 0x0600164A RID: 5706 RVA: 0x00051908 File Offset: 0x0004FB08
		protected override void StartNavigationLinkWithContent(ODataNavigationLink navigationLink)
		{
			this.verboseJsonOutputContext.JsonWriter.WriteName(navigationLink.Name);
			if (this.verboseJsonOutputContext.WritingResponse)
			{
				return;
			}
			WriterValidationUtils.ValidateNavigationLinkHasCardinality(navigationLink);
			if (navigationLink.IsCollection.Value)
			{
				this.verboseJsonOutputContext.JsonWriter.StartArrayScope();
			}
		}

		/// <summary>
		/// Finish writing a navigation link with content.
		/// </summary>
		/// <param name="navigationLink">The navigation link to write.</param>
		// Token: 0x0600164B RID: 5707 RVA: 0x00051960 File Offset: 0x0004FB60
		protected override void EndNavigationLinkWithContent(ODataNavigationLink navigationLink)
		{
			if (this.verboseJsonOutputContext.WritingResponse)
			{
				return;
			}
			if (navigationLink.IsCollection.Value)
			{
				this.verboseJsonOutputContext.JsonWriter.EndArrayScope();
			}
		}

		/// <summary>
		/// Write an entity reference link.
		/// </summary>
		/// <param name="parentNavigationLink">The parent navigation link which is being written around the entity reference link.</param>
		/// <param name="entityReferenceLink">The entity reference link to write.</param>
		// Token: 0x0600164C RID: 5708 RVA: 0x0005199C File Offset: 0x0004FB9C
		protected override void WriteEntityReferenceInNavigationLinkContent(ODataNavigationLink parentNavigationLink, ODataEntityReferenceLink entityReferenceLink)
		{
			this.verboseJsonOutputContext.JsonWriter.StartObjectScope();
			this.verboseJsonOutputContext.JsonWriter.WriteName("__metadata");
			this.verboseJsonOutputContext.JsonWriter.StartObjectScope();
			this.verboseJsonOutputContext.JsonWriter.WriteName("uri");
			this.verboseJsonOutputContext.JsonWriter.WriteValue(this.verboseJsonEntryAndFeedSerializer.UriToAbsoluteUriString(entityReferenceLink.Url));
			this.verboseJsonOutputContext.JsonWriter.EndObjectScope();
			this.verboseJsonOutputContext.JsonWriter.EndObjectScope();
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
		// Token: 0x0600164D RID: 5709 RVA: 0x00051A34 File Offset: 0x0004FC34
		protected override ODataWriterCore.FeedScope CreateFeedScope(ODataFeed feed, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, SelectedPropertiesNode selectedProperties)
		{
			return new ODataVerboseJsonWriter.VerboseJsonFeedScope(feed, entitySet, entityType, skipWriting, selectedProperties);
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
		// Token: 0x0600164E RID: 5710 RVA: 0x00051A42 File Offset: 0x0004FC42
		protected override ODataWriterCore.EntryScope CreateEntryScope(ODataEntry entry, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, SelectedPropertiesNode selectedProperties)
		{
			return new ODataWriterCore.EntryScope(entry, base.GetEntrySerializationInfo(entry), entitySet, entityType, skipWriting, this.verboseJsonOutputContext.WritingResponse, this.verboseJsonOutputContext.MessageWriterSettings.WriterBehavior, selectedProperties);
		}

		/// <summary>
		/// Writes the __count property for a feed if it has not been written yet (and the count is specified on the feed).
		/// </summary>
		/// <param name="feed">The feed to write the count for.</param>
		// Token: 0x0600164F RID: 5711 RVA: 0x00051A74 File Offset: 0x0004FC74
		private void WriteFeedCount(ODataFeed feed)
		{
			long? count = feed.Count;
			if (count != null && !this.CurrentFeedScope.CountWritten)
			{
				this.verboseJsonOutputContext.JsonWriter.WriteName("__count");
				this.verboseJsonOutputContext.JsonWriter.WriteValue(count.Value);
				this.CurrentFeedScope.CountWritten = true;
			}
		}

		/// <summary>
		/// The output context to write to.
		/// </summary>
		// Token: 0x040008CA RID: 2250
		private readonly ODataVerboseJsonOutputContext verboseJsonOutputContext;

		/// <summary>
		/// The JSON entry and feed seriazlizer to use.
		/// </summary>
		// Token: 0x040008CB RID: 2251
		private readonly ODataVerboseJsonEntryAndFeedSerializer verboseJsonEntryAndFeedSerializer;

		/// <summary>
		/// A scope for a verbose JSON feed.
		/// </summary>
		// Token: 0x02000295 RID: 661
		private sealed class VerboseJsonFeedScope : ODataWriterCore.FeedScope
		{
			/// <summary>
			/// Constructor to create a new feed scope.
			/// </summary>
			/// <param name="feed">The feed for the new scope.</param>
			/// <param name="entitySet">The entity set we are going to write entities for.</param>
			/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
			/// <param name="skipWriting">true if the content of the scope to create should not be written.</param>
			/// <param name="selectedProperties">The selected properties of this scope.</param>
			// Token: 0x06001650 RID: 5712 RVA: 0x00051AD6 File Offset: 0x0004FCD6
			internal VerboseJsonFeedScope(ODataFeed feed, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, SelectedPropertiesNode selectedProperties)
				: base(feed, entitySet, entityType, skipWriting, selectedProperties)
			{
			}

			/// <summary>
			/// true if the __count was already written, false otherwise.
			/// </summary>
			// Token: 0x1700047A RID: 1146
			// (get) Token: 0x06001651 RID: 5713 RVA: 0x00051AE5 File Offset: 0x0004FCE5
			// (set) Token: 0x06001652 RID: 5714 RVA: 0x00051AED File Offset: 0x0004FCED
			internal bool CountWritten
			{
				get
				{
					return this.countWritten;
				}
				set
				{
					this.countWritten = value;
				}
			}

			/// <summary>true if the __count was already written, false otherwise.</summary>
			// Token: 0x040008CC RID: 2252
			private bool countWritten;
		}
	}
}
