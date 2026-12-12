using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData;

namespace System.Data.Services.Client.Materialization
{
	/// <summary>
	/// Materializes feeds and entities from an ODataReader
	/// </summary>
	// Token: 0x0200003A RID: 58
	internal class ODataReaderEntityMaterializer : ODataEntityMaterializer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.Materialization.ODataReaderEntityMaterializer" /> class.
		/// </summary>
		/// <param name="odataMessageReader">The odata message reader.</param>
		/// <param name="reader">The reader.</param>
		/// <param name="materializerContext">The materializer context.</param>
		/// <param name="entityTrackingAdapter">The entity tracking adapter.</param>
		/// <param name="queryComponents">The query components.</param>
		/// <param name="expectedType">The expected type.</param>
		/// <param name="materializeEntryPlan">The materialize entry plan.</param>
		// Token: 0x060001E7 RID: 487 RVA: 0x0000A8FC File Offset: 0x00008AFC
		public ODataReaderEntityMaterializer(ODataMessageReader odataMessageReader, ODataReaderWrapper reader, IODataMaterializerContext materializerContext, EntityTrackingAdapter entityTrackingAdapter, QueryComponents queryComponents, Type expectedType, ProjectionPlan materializeEntryPlan)
			: base(materializerContext, entityTrackingAdapter, queryComponents, expectedType, materializeEntryPlan)
		{
			this.messageReader = odataMessageReader;
			this.feedEntryAdapter = new FeedAndEntryMaterializerAdapter(odataMessageReader, reader, materializerContext.Model, entityTrackingAdapter.MergeOption);
		}

		/// <summary>
		/// Feed being materialized; possibly null.
		/// </summary>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000A92E File Offset: 0x00008B2E
		internal override ODataFeed CurrentFeed
		{
			get
			{
				return this.feedEntryAdapter.CurrentFeed;
			}
		}

		/// <summary>
		/// Entry being materialized; possibly null.
		/// </summary>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000A93B File Offset: 0x00008B3B
		internal override ODataEntry CurrentEntry
		{
			get
			{
				return this.feedEntryAdapter.CurrentEntry;
			}
		}

		/// <summary>
		/// Whether we have finished processing the current data stream.
		/// </summary>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000A948 File Offset: 0x00008B48
		internal override bool IsEndOfStream
		{
			get
			{
				return this.IsDisposed || this.feedEntryAdapter.IsEndOfStream;
			}
		}

		/// <summary>
		/// The count tag's value, if requested
		/// </summary>
		/// <returns>The count value returned from the server</returns>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000A95F File Offset: 0x00008B5F
		internal override long CountValue
		{
			get
			{
				return this.feedEntryAdapter.GetCountValue(!this.IsDisposed);
			}
		}

		/// <summary>
		/// Returns true if the underlying object used for counting is available
		/// </summary>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001EC RID: 492 RVA: 0x0000A975 File Offset: 0x00008B75
		internal override bool IsCountable
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Returns true if the materializer has been disposed
		/// </summary>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000A978 File Offset: 0x00008B78
		protected override bool IsDisposed
		{
			get
			{
				return this.messageReader == null;
			}
		}

		/// <summary>
		/// The format of the response being materialized.
		/// </summary>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001EE RID: 494 RVA: 0x0000A983 File Offset: 0x00008B83
		protected override ODataFormat Format
		{
			get
			{
				return ODataUtils.GetReadFormat(this.messageReader);
			}
		}

		/// <summary>
		/// This method is for parsing CUD operation payloads which should contain
		/// 1 a single entry
		/// 2 An Error
		/// </summary>
		/// <param name="message">the message for the payload</param>
		/// <param name="responseInfo">The current ResponseInfo object</param>
		/// <param name="expectedType">The expected type</param>
		/// <returns>the MaterializerEntry that was read</returns>
		// Token: 0x060001EF RID: 495 RVA: 0x0000A990 File Offset: 0x00008B90
		internal static MaterializerEntry ParseSingleEntityPayload(IODataResponseMessage message, ResponseInfo responseInfo, Type expectedType)
		{
			ODataPayloadKind odataPayloadKind = ODataPayloadKind.Entry;
			MaterializerEntry entry;
			using (ODataMessageReader odataMessageReader = ODataMaterializer.CreateODataMessageReader(message, responseInfo, ref odataPayloadKind))
			{
				IEdmType edmType = responseInfo.TypeResolver.ResolveExpectedTypeForReading(expectedType);
				ODataReaderWrapper odataReaderWrapper = ODataReaderWrapper.Create(odataMessageReader, odataPayloadKind, edmType, responseInfo.ResponsePipeline);
				FeedAndEntryMaterializerAdapter feedAndEntryMaterializerAdapter = new FeedAndEntryMaterializerAdapter(odataMessageReader, odataReaderWrapper, responseInfo.Model, responseInfo.MergeOption);
				ODataEntry odataEntry = null;
				bool flag = false;
				while (feedAndEntryMaterializerAdapter.Read())
				{
					flag |= feedAndEntryMaterializerAdapter.CurrentFeed != null;
					if (feedAndEntryMaterializerAdapter.CurrentEntry != null)
					{
						if (odataEntry != null)
						{
							throw new InvalidOperationException(Strings.AtomParser_SingleEntry_MultipleFound);
						}
						odataEntry = feedAndEntryMaterializerAdapter.CurrentEntry;
					}
				}
				if (odataEntry == null)
				{
					if (flag)
					{
						throw new InvalidOperationException(Strings.AtomParser_SingleEntry_NoneFound);
					}
					throw new InvalidOperationException(Strings.AtomParser_SingleEntry_ExpectedFeedOrEntry);
				}
				else
				{
					entry = MaterializerEntry.GetEntry(odataEntry);
				}
			}
			return entry;
		}

		/// <summary>
		/// Called when IDisposable.Dispose is called.
		/// </summary>
		// Token: 0x060001F0 RID: 496 RVA: 0x0000AA64 File Offset: 0x00008C64
		protected override void OnDispose()
		{
			if (this.messageReader != null)
			{
				this.messageReader.Dispose();
				this.messageReader = null;
			}
			this.feedEntryAdapter.Dispose();
		}

		/// <summary>
		/// Reads the next feed or entry.
		/// </summary>
		/// <returns>
		/// True if an entry was read, otherwise false
		/// </returns>
		// Token: 0x060001F1 RID: 497 RVA: 0x0000AA8B File Offset: 0x00008C8B
		protected override bool ReadNextFeedOrEntry()
		{
			return this.feedEntryAdapter.Read();
		}

		/// <summary>The enty or feed reader.</summary>
		// Token: 0x04000210 RID: 528
		private FeedAndEntryMaterializerAdapter feedEntryAdapter;

		/// <summary>The message reader.</summary>
		// Token: 0x04000211 RID: 529
		private ODataMessageReader messageReader;
	}
}
