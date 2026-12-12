using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Describes a collection of entities.
	/// </summary>
	// Token: 0x020002AC RID: 684
	public sealed class ODataFeed : ODataItem
	{
		/// <summary>Gets or sets the number of items in the feed.</summary>
		/// <returns>The number of items in the feed.</returns>
		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001710 RID: 5904 RVA: 0x00053C04 File Offset: 0x00051E04
		// (set) Token: 0x06001711 RID: 5905 RVA: 0x00053C0C File Offset: 0x00051E0C
		public long? Count { get; set; }

		/// <summary>Gets or sets the URI that identifies the entity set represented by the feed.</summary>
		/// <returns>The URI that identifies the entity set represented by the feed.</returns>
		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06001712 RID: 5906 RVA: 0x00053C15 File Offset: 0x00051E15
		// (set) Token: 0x06001713 RID: 5907 RVA: 0x00053C1D File Offset: 0x00051E1D
		public string Id { get; set; }

		/// <summary>Gets or sets the URI representing the next page link.</summary>
		/// <returns>The URI representing the next page link.</returns>
		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06001714 RID: 5908 RVA: 0x00053C26 File Offset: 0x00051E26
		// (set) Token: 0x06001715 RID: 5909 RVA: 0x00053C2E File Offset: 0x00051E2E
		public Uri NextPageLink
		{
			get
			{
				return this.nextPageLink;
			}
			set
			{
				if (this.DeltaLink != null)
				{
					throw new ODataException(Strings.ODataFeed_MustNotContainBothNextPageLinkAndDeltaLink);
				}
				this.nextPageLink = value;
			}
		}

		/// <summary>
		/// URI representing the delta link.
		/// </summary>
		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06001716 RID: 5910 RVA: 0x00053C50 File Offset: 0x00051E50
		// (set) Token: 0x06001717 RID: 5911 RVA: 0x00053C58 File Offset: 0x00051E58
		public Uri DeltaLink
		{
			get
			{
				return this.deltaLink;
			}
			set
			{
				if (this.NextPageLink != null)
				{
					throw new ODataException(Strings.ODataFeed_MustNotContainBothNextPageLinkAndDeltaLink);
				}
				this.deltaLink = value;
			}
		}

		/// <summary>
		/// Collection of custom instance annotations.
		/// </summary>
		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06001718 RID: 5912 RVA: 0x00053C7A File Offset: 0x00051E7A
		// (set) Token: 0x06001719 RID: 5913 RVA: 0x00053C82 File Offset: 0x00051E82
		public ICollection<ODataInstanceAnnotation> InstanceAnnotations
		{
			get
			{
				return base.GetInstanceAnnotations();
			}
			set
			{
				base.SetInstanceAnnotations(value);
			}
		}

		/// <summary>
		/// Provides additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataWriter" /> for this <see cref="T:Microsoft.Data.OData.ODataFeed" />.
		/// </summary>
		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x0600171A RID: 5914 RVA: 0x00053C8B File Offset: 0x00051E8B
		// (set) Token: 0x0600171B RID: 5915 RVA: 0x00053C93 File Offset: 0x00051E93
		internal ODataFeedAndEntrySerializationInfo SerializationInfo
		{
			get
			{
				return this.serializationInfo;
			}
			set
			{
				this.serializationInfo = ODataFeedAndEntrySerializationInfo.Validate(value);
			}
		}

		/// <summary>
		/// URI representing the next page link.
		/// </summary>
		// Token: 0x04000982 RID: 2434
		private Uri nextPageLink;

		/// <summary>
		/// URI representing the delta link.
		/// </summary>
		// Token: 0x04000983 RID: 2435
		private Uri deltaLink;

		/// <summary>
		/// Provides additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataWriter" /> for this <see cref="T:Microsoft.Data.OData.ODataFeed" />.
		/// </summary>
		// Token: 0x04000984 RID: 2436
		private ODataFeedAndEntrySerializationInfo serializationInfo;
	}
}
