using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Interface representing a state of the JSON writer for entry.
	/// </summary>
	// Token: 0x02000168 RID: 360
	internal interface IODataJsonLightWriterEntryState
	{
		/// <summary>
		/// The entry being written.
		/// </summary>
		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000A03 RID: 2563
		ODataEntry Entry { get; }

		/// <summary>
		/// The entity type for the entry (if available)
		/// </summary>
		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000A04 RID: 2564
		IEdmEntityType EntityType { get; }

		/// <summary>
		/// The entity type which was derived from the model (may be either the same as entity type or its base type.
		/// </summary>
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000A05 RID: 2565
		IEdmEntityType EntityTypeFromMetadata { get; }

		/// <summary>
		/// The serialization info for the current entry.
		/// </summary>
		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000A06 RID: 2566
		ODataFeedAndEntrySerializationInfo SerializationInfo { get; }

		/// <summary>
		/// Flag which indicates that the odata.editLink metadata property has been written.
		/// </summary>
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000A07 RID: 2567
		// (set) Token: 0x06000A08 RID: 2568
		bool EditLinkWritten { get; set; }

		/// <summary>
		/// Flag which indicates that the odata.readLink metadata property has been written.
		/// </summary>
		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000A09 RID: 2569
		// (set) Token: 0x06000A0A RID: 2570
		bool ReadLinkWritten { get; set; }

		/// <summary>
		/// Flag which indicates that the odata.mediaEditLink metadata property has been written.
		/// </summary>
		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000A0B RID: 2571
		// (set) Token: 0x06000A0C RID: 2572
		bool MediaEditLinkWritten { get; set; }

		/// <summary>
		/// Flag which indicates that the odata.mediaReadLink metadata property has been written.
		/// </summary>
		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000A0D RID: 2573
		// (set) Token: 0x06000A0E RID: 2574
		bool MediaReadLinkWritten { get; set; }

		/// <summary>
		/// Flag which indicates that the odata.mediaContentType metadata property has been written.
		/// </summary>
		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000A0F RID: 2575
		// (set) Token: 0x06000A10 RID: 2576
		bool MediaContentTypeWritten { get; set; }

		/// <summary>
		/// Flag which indicates that the odata.mediaETag metadata property has been written.
		/// </summary>
		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000A11 RID: 2577
		// (set) Token: 0x06000A12 RID: 2578
		bool MediaETagWritten { get; set; }

		/// <summary>
		/// Gets or creates the type context to answer basic questions regarding the type info of the entry.
		/// </summary>
		/// <param name="model">The Edm model to use.</param>
		/// <param name="writingResponse">True if writing a response payload, false otherwise.</param>
		/// <returns>The type context to answer basic questions regarding the type info of the entry.</returns>
		// Token: 0x06000A13 RID: 2579
		ODataFeedAndEntryTypeContext GetOrCreateTypeContext(IEdmModel model, bool writingResponse);
	}
}
