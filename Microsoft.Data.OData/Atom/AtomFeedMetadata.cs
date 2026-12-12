using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Type for Atom Syndication Format (Atom) feed annotationsAsArray.
	/// </summary>
	// Token: 0x0200027D RID: 637
	public sealed class AtomFeedMetadata : ODataAnnotatable
	{
		/// <summary>Gets or sets a collection of authors of a feed.</summary>
		/// <returns>A collection of authors of a feed.</returns>
		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x0004E362 File Offset: 0x0004C562
		// (set) Token: 0x060014FF RID: 5375 RVA: 0x0004E36A File Offset: 0x0004C56A
		public IEnumerable<AtomPersonMetadata> Authors { get; set; }

		/// <summary>Gets or sets the categories of a feed.</summary>
		/// <returns>The categories of a feed.</returns>
		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06001500 RID: 5376 RVA: 0x0004E373 File Offset: 0x0004C573
		// (set) Token: 0x06001501 RID: 5377 RVA: 0x0004E37B File Offset: 0x0004C57B
		public IEnumerable<AtomCategoryMetadata> Categories { get; set; }

		/// <summary>Gets or sets a collection of contributors of a feed.</summary>
		/// <returns>A collection of contributors of a feed.</returns>
		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06001502 RID: 5378 RVA: 0x0004E384 File Offset: 0x0004C584
		// (set) Token: 0x06001503 RID: 5379 RVA: 0x0004E38C File Offset: 0x0004C58C
		public IEnumerable<AtomPersonMetadata> Contributors { get; set; }

		/// <summary>Gets or sets the generator of a feed.</summary>
		/// <returns>The generator of a feed.</returns>
		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06001504 RID: 5380 RVA: 0x0004E395 File Offset: 0x0004C595
		// (set) Token: 0x06001505 RID: 5381 RVA: 0x0004E39D File Offset: 0x0004C59D
		public AtomGeneratorMetadata Generator { get; set; }

		/// <summary>Gets or sets the URI of the icon for a feed.</summary>
		/// <returns>The URI of the icon for a feed.</returns>
		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06001506 RID: 5382 RVA: 0x0004E3A6 File Offset: 0x0004C5A6
		// (set) Token: 0x06001507 RID: 5383 RVA: 0x0004E3AE File Offset: 0x0004C5AE
		public Uri Icon { get; set; }

		/// <summary>Gets or sets the collection of all Atom link information except for the next page and self links.</summary>
		/// <returns>The collection of all Atom link information except for the next page and self links.</returns>
		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06001508 RID: 5384 RVA: 0x0004E3B7 File Offset: 0x0004C5B7
		// (set) Token: 0x06001509 RID: 5385 RVA: 0x0004E3BF File Offset: 0x0004C5BF
		public IEnumerable<AtomLinkMetadata> Links { get; set; }

		/// <summary>Gets or sets the URI for the feed's logo.</summary>
		/// <returns>The URI for the feed’s logo.</returns>
		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x0600150A RID: 5386 RVA: 0x0004E3C8 File Offset: 0x0004C5C8
		// (set) Token: 0x0600150B RID: 5387 RVA: 0x0004E3D0 File Offset: 0x0004C5D0
		public Uri Logo { get; set; }

		/// <summary>Gets or sets the rights text of a feed.</summary>
		/// <returns>The rights text of a feed.</returns>
		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x0600150C RID: 5388 RVA: 0x0004E3D9 File Offset: 0x0004C5D9
		// (set) Token: 0x0600150D RID: 5389 RVA: 0x0004E3E1 File Offset: 0x0004C5E1
		public AtomTextConstruct Rights { get; set; }

		/// <summary>Gets or sets the self link of the feed. This link should point to the source of the feed.</summary>
		/// <returns>The self link of the feed.</returns>
		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x0600150E RID: 5390 RVA: 0x0004E3EA File Offset: 0x0004C5EA
		// (set) Token: 0x0600150F RID: 5391 RVA: 0x0004E3F2 File Offset: 0x0004C5F2
		public AtomLinkMetadata SelfLink { get; set; }

		/// <summary>Gets the next page link of the feed. This link should point to the next page of results.</summary>
		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06001510 RID: 5392 RVA: 0x0004E3FB File Offset: 0x0004C5FB
		// (set) Token: 0x06001511 RID: 5393 RVA: 0x0004E403 File Offset: 0x0004C603
		public AtomLinkMetadata NextPageLink { get; set; }

		/// <summary>Gets or sets the identifier for the feed if used as metadata of an Atom:source element.</summary>
		/// <returns>The identifier for the feed if used as metadata of an Atom:source element.</returns>
		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001512 RID: 5394 RVA: 0x0004E40C File Offset: 0x0004C60C
		// (set) Token: 0x06001513 RID: 5395 RVA: 0x0004E414 File Offset: 0x0004C614
		public string SourceId { get; set; }

		/// <summary>Gets or sets the subtitle of a feed.</summary>
		/// <returns>The subtitle of a feed.</returns>
		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001514 RID: 5396 RVA: 0x0004E41D File Offset: 0x0004C61D
		// (set) Token: 0x06001515 RID: 5397 RVA: 0x0004E425 File Offset: 0x0004C625
		public AtomTextConstruct Subtitle { get; set; }

		/// <summary>Gets or sets the title of the feed.</summary>
		/// <returns>The title of the feed.</returns>
		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06001516 RID: 5398 RVA: 0x0004E42E File Offset: 0x0004C62E
		// (set) Token: 0x06001517 RID: 5399 RVA: 0x0004E436 File Offset: 0x0004C636
		public AtomTextConstruct Title { get; set; }

		/// <summary>Gets or sets the date and time of last update to the source.</summary>
		/// <returns>The date and time of last update to the source.</returns>
		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06001518 RID: 5400 RVA: 0x0004E43F File Offset: 0x0004C63F
		// (set) Token: 0x06001519 RID: 5401 RVA: 0x0004E447 File Offset: 0x0004C647
		public DateTimeOffset? Updated { get; set; }
	}
}
