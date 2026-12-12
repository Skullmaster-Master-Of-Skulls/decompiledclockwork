using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Interface representing a state of the ATOM reader for feed.
	/// </summary>
	// Token: 0x02000219 RID: 537
	internal interface IODataAtomReaderFeedState
	{
		/// <summary>
		/// The feed being read.
		/// </summary>
		// Token: 0x1700038E RID: 910
		// (get) Token: 0x060010A3 RID: 4259
		ODataFeed Feed { get; }

		/// <summary>
		/// Flag which indicates that the ATOM feed element representing the feed is empty.
		/// </summary>
		// Token: 0x1700038F RID: 911
		// (get) Token: 0x060010A4 RID: 4260
		// (set) Token: 0x060010A5 RID: 4261
		bool FeedElementEmpty { get; set; }

		/// <summary>
		/// The ATOM feed metadata to fill as we read the content of the feed.
		/// </summary>
		// Token: 0x17000390 RID: 912
		// (get) Token: 0x060010A6 RID: 4262
		AtomFeedMetadata AtomFeedMetadata { get; }

		/// <summary>
		/// Flag which indicates if a m:count element was found.
		/// </summary>
		// Token: 0x17000391 RID: 913
		// (get) Token: 0x060010A7 RID: 4263
		// (set) Token: 0x060010A8 RID: 4264
		bool HasCount { get; set; }

		/// <summary>
		/// Flag which indicates if a link[@rel='next'] element was found.
		/// </summary>
		// Token: 0x17000392 RID: 914
		// (get) Token: 0x060010A9 RID: 4265
		// (set) Token: 0x060010AA RID: 4266
		bool HasNextPageLink { get; set; }

		/// <summary>
		/// Flag which indicates if a link[@rel='self'] element was found.
		/// </summary>
		// Token: 0x17000393 RID: 915
		// (get) Token: 0x060010AB RID: 4267
		// (set) Token: 0x060010AC RID: 4268
		bool HasReadLink { get; set; }

		/// <summary>
		/// Flag which indicates if a link[@rel='http://docs.oasis-open.org/odata/ns/delta'] element was found.
		/// </summary>
		// Token: 0x17000394 RID: 916
		// (get) Token: 0x060010AD RID: 4269
		// (set) Token: 0x060010AE RID: 4270
		bool HasDeltaLink { get; set; }
	}
}
