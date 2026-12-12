using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Type for Atom Syndication Format (Atom) entry annotationsAsArray.
	/// </summary>
	// Token: 0x0200027E RID: 638
	public sealed class AtomEntryMetadata : ODataAnnotatable
	{
		/// <summary>Gets or sets a collection of authors of an entry.</summary>
		/// <returns>A collection of authors of an entry.</returns>
		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x0600151B RID: 5403 RVA: 0x0004E458 File Offset: 0x0004C658
		// (set) Token: 0x0600151C RID: 5404 RVA: 0x0004E460 File Offset: 0x0004C660
		public IEnumerable<AtomPersonMetadata> Authors { get; set; }

		/// <summary>Gets or sets the ATOM metadata for the category element which stores the type name of the entry.</summary>
		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x0600151D RID: 5405 RVA: 0x0004E469 File Offset: 0x0004C669
		// (set) Token: 0x0600151E RID: 5406 RVA: 0x0004E471 File Offset: 0x0004C671
		public AtomCategoryMetadata CategoryWithTypeName { get; set; }

		/// <summary>Gets or sets the categories of an entry.</summary>
		/// <returns>The categories of an entry.</returns>
		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x0600151F RID: 5407 RVA: 0x0004E47A File Offset: 0x0004C67A
		// (set) Token: 0x06001520 RID: 5408 RVA: 0x0004E482 File Offset: 0x0004C682
		public IEnumerable<AtomCategoryMetadata> Categories { get; set; }

		/// <summary>Gets or sets a collection of contributors of an entry.</summary>
		/// <returns>A collection of contributors of an entry.</returns>
		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x0004E48B File Offset: 0x0004C68B
		// (set) Token: 0x06001522 RID: 5410 RVA: 0x0004E493 File Offset: 0x0004C693
		public IEnumerable<AtomPersonMetadata> Contributors { get; set; }

		/// <summary>Gets or sets an Atom link metadata for the self link.</summary>
		/// <returns>An Atom link metadata for the self link.</returns>
		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001523 RID: 5411 RVA: 0x0004E49C File Offset: 0x0004C69C
		// (set) Token: 0x06001524 RID: 5412 RVA: 0x0004E4A4 File Offset: 0x0004C6A4
		public AtomLinkMetadata SelfLink { get; set; }

		/// <summary>Gets or sets an Atom link metadata for the edit link.</summary>
		/// <returns>An Atom link metadata for the edit link.</returns>
		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06001525 RID: 5413 RVA: 0x0004E4AD File Offset: 0x0004C6AD
		// (set) Token: 0x06001526 RID: 5414 RVA: 0x0004E4B5 File Offset: 0x0004C6B5
		public AtomLinkMetadata EditLink { get; set; }

		/// <summary>Gets or sets the collection of all Atom link information except for the self/edit links and the navigation property links.</summary>
		/// <returns>The collection of all Atom link information except for the self/edit links and the navigation property links.</returns>
		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06001527 RID: 5415 RVA: 0x0004E4BE File Offset: 0x0004C6BE
		// (set) Token: 0x06001528 RID: 5416 RVA: 0x0004E4C6 File Offset: 0x0004C6C6
		public IEnumerable<AtomLinkMetadata> Links { get; set; }

		/// <summary>Gets or sets the date and time when the entry was published.</summary>
		/// <returns>The date and time when the entry was published.</returns>
		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06001529 RID: 5417 RVA: 0x0004E4CF File Offset: 0x0004C6CF
		// (set) Token: 0x0600152A RID: 5418 RVA: 0x0004E4D7 File Offset: 0x0004C6D7
		public DateTimeOffset? Published { get; set; }

		/// <summary>Gets or sets the rights text of an entry.</summary>
		/// <returns>The rights text of an entry.</returns>
		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600152B RID: 5419 RVA: 0x0004E4E0 File Offset: 0x0004C6E0
		// (set) Token: 0x0600152C RID: 5420 RVA: 0x0004E4E8 File Offset: 0x0004C6E8
		public AtomTextConstruct Rights { get; set; }

		/// <summary>Gets or sets the source of an entry and if the entry was copied from a different stream the property contains the feed metadata of the original feed.</summary>
		/// <returns>The source of an entry.</returns>
		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x0600152D RID: 5421 RVA: 0x0004E4F1 File Offset: 0x0004C6F1
		// (set) Token: 0x0600152E RID: 5422 RVA: 0x0004E4F9 File Offset: 0x0004C6F9
		public AtomFeedMetadata Source { get; set; }

		/// <summary>Gets or sets the summary of the entry.</summary>
		/// <returns>The summary of the entry.</returns>
		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x0600152F RID: 5423 RVA: 0x0004E502 File Offset: 0x0004C702
		// (set) Token: 0x06001530 RID: 5424 RVA: 0x0004E50A File Offset: 0x0004C70A
		public AtomTextConstruct Summary { get; set; }

		/// <summary>Gets or sets the title of the entry.</summary>
		/// <returns>The title of the entry.</returns>
		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001531 RID: 5425 RVA: 0x0004E513 File Offset: 0x0004C713
		// (set) Token: 0x06001532 RID: 5426 RVA: 0x0004E51B File Offset: 0x0004C71B
		public AtomTextConstruct Title { get; set; }

		/// <summary>Gets or sets the date and time of last update to the source.</summary>
		/// <returns>The date and time of last update to the source.</returns>
		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001533 RID: 5427 RVA: 0x0004E524 File Offset: 0x0004C724
		// (set) Token: 0x06001534 RID: 5428 RVA: 0x0004E52C File Offset: 0x0004C72C
		public DateTimeOffset? Updated { get; set; }

		/// <summary>
		/// The date/time when the entry was published.
		/// </summary>
		/// <remarks>
		/// This property is only used in WCF DS client mode (and replaces the 'Published' property then).
		/// </remarks>
		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001535 RID: 5429 RVA: 0x0004E535 File Offset: 0x0004C735
		// (set) Token: 0x06001536 RID: 5430 RVA: 0x0004E53D File Offset: 0x0004C73D
		internal string PublishedString
		{
			get
			{
				return this.publishedString;
			}
			set
			{
				this.publishedString = value;
			}
		}

		/// <summary>
		/// Date/Time of last update to the source in string format.
		/// </summary>
		/// <remarks>
		/// This property is only used in WCF DS client mode (and replaces the 'Updated' property then).
		/// </remarks>
		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001537 RID: 5431 RVA: 0x0004E546 File Offset: 0x0004C746
		// (set) Token: 0x06001538 RID: 5432 RVA: 0x0004E54E File Offset: 0x0004C74E
		internal string UpdatedString
		{
			get
			{
				return this.updatedString;
			}
			set
			{
				this.updatedString = value;
			}
		}

		/// <summary>
		/// The date/time when the entry was published.
		/// </summary>
		// Token: 0x040007AC RID: 1964
		private string publishedString;

		/// <summary>
		/// Date/Time of last update to the source in string format.
		/// </summary>
		// Token: 0x040007AD RID: 1965
		private string updatedString;
	}
}
