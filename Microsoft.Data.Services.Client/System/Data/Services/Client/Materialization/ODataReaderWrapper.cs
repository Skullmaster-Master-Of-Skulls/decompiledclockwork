using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData;

namespace System.Data.Services.Client.Materialization
{
	/// <summary>
	/// Contains an odata reader that is wrapped
	/// </summary>
	// Token: 0x02000047 RID: 71
	internal class ODataReaderWrapper
	{
		/// <summary>
		/// Prevents a default instance of the <see cref="T:System.Data.Services.Client.Materialization.ODataReaderWrapper" /> class from being created.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <param name="responsePipeline">The data service response pipeling configuration object.</param>
		// Token: 0x0600024C RID: 588 RVA: 0x0000C2E8 File Offset: 0x0000A4E8
		private ODataReaderWrapper(ODataReader reader, DataServiceClientResponsePipelineConfiguration responsePipeline)
		{
			this.reader = reader;
			this.responsePipeline = responsePipeline;
		}

		/// <summary>
		/// The current state of the reader.
		/// </summary>
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0000C2FE File Offset: 0x0000A4FE
		public ODataReaderState State
		{
			get
			{
				return this.reader.State;
			}
		}

		/// <summary>
		/// The most recent <see cref="T:Microsoft.Data.OData.ODataItem" /> that has been read.
		/// </summary>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000C30B File Offset: 0x0000A50B
		public ODataItem Item
		{
			get
			{
				return this.reader.Item;
			}
		}

		/// <summary>
		/// Reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>true if more items were read; otherwise false.</returns>
		// Token: 0x0600024F RID: 591 RVA: 0x0000C318 File Offset: 0x0000A518
		public bool Read()
		{
			bool flag = this.reader.Read();
			if (flag && this.responsePipeline.HasConfigurations)
			{
				switch (this.reader.State)
				{
				case ODataReaderState.FeedStart:
					this.responsePipeline.ExecuteOnFeedStartActions((ODataFeed)this.reader.Item);
					break;
				case ODataReaderState.FeedEnd:
					this.responsePipeline.ExecuteOnFeedEndActions((ODataFeed)this.reader.Item);
					break;
				case ODataReaderState.EntryStart:
					this.responsePipeline.ExecuteOnEntryStartActions((ODataEntry)this.reader.Item);
					break;
				case ODataReaderState.EntryEnd:
					this.responsePipeline.ExecuteOnEntryEndActions((ODataEntry)this.reader.Item);
					break;
				case ODataReaderState.NavigationLinkStart:
					this.responsePipeline.ExecuteOnNavigationStartActions((ODataNavigationLink)this.reader.Item);
					break;
				case ODataReaderState.NavigationLinkEnd:
					this.responsePipeline.ExecuteOnNavigationEndActions((ODataNavigationLink)this.reader.Item);
					break;
				}
			}
			return flag;
		}

		/// <summary>
		/// Creates and Wraps an ODataReader for feeds or entries.
		/// </summary>
		/// <param name="messageReader">The message reader.</param>
		/// <param name="messageType">The message type.</param>
		/// <param name="expectedType">The expected EDM type.</param>
		/// <param name="responsePipeline">The data service response pipeling configuration object.</param>
		/// <returns>A reader.</returns>
		// Token: 0x06000250 RID: 592 RVA: 0x0000C428 File Offset: 0x0000A628
		internal static ODataReaderWrapper Create(ODataMessageReader messageReader, ODataPayloadKind messageType, IEdmType expectedType, DataServiceClientResponsePipelineConfiguration responsePipeline)
		{
			IEdmEntityType edmEntityType = expectedType as IEdmEntityType;
			if (messageType == ODataPayloadKind.Entry)
			{
				return new ODataReaderWrapper(messageReader.CreateODataEntryReader(edmEntityType), responsePipeline);
			}
			return new ODataReaderWrapper(messageReader.CreateODataFeedReader(edmEntityType), responsePipeline);
		}

		/// <summary>
		/// Wraps an ODataReader
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <param name="responsePipeline">The data service response pipeling configuration object.</param>
		/// <returns>A reader.</returns>
		// Token: 0x06000251 RID: 593 RVA: 0x0000C45B File Offset: 0x0000A65B
		internal static ODataReaderWrapper CreateForTest(ODataReader reader, DataServiceClientResponsePipelineConfiguration responsePipeline)
		{
			return new ODataReaderWrapper(reader, responsePipeline);
		}

		/// <summary> The reader. </summary>
		// Token: 0x04000236 RID: 566
		private readonly ODataReader reader;

		/// <summary> The payload reading events. </summary>
		// Token: 0x04000237 RID: 567
		private readonly DataServiceClientResponsePipelineConfiguration responsePipeline;
	}
}
