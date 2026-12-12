using System;
using System.Collections.Generic;
using Microsoft.Exchange.WebServices.Data;

namespace MailBee.EwsMail
{
	/// <summary>
	/// Represents a collection o <see cref="T:MailBee.EwsMail.EwsItem" /> objects, with optional paging capability.
	/// </summary>
	/// <remarks><see cref="T:MailBee.EwsMail.EwsItemList" /> extends normal <see cref="T:System.Collections.Generic.List`1" /> with extra properties taken from Exchange server which let the app know how many items matching
	/// the current criteria haven't been requested yet (this is helpful if the app implements paging and thus requests only certain number of items to be returned rather than all the items).
	/// These extra properties are obtained from <see cref="T:Microsoft.Exchange.WebServices.Data.FindItemsResults`1" /> object of the underlying EWS Managed API.</remarks>
	// Token: 0x02000525 RID: 1317
	public class EwsItemList : List<EwsItem>
	{
		// Token: 0x06002B4E RID: 11086 RVA: 0x000CC6CE File Offset: 0x000CB6CE
		internal EwsItemList(FindItemsResults<Item> A_0)
		{
			this.a = A_0;
		}

		/// <summary>
		/// Gets a value that indicates whether more items that match the search criteria are available in the searched folder.
		/// </summary>
		/// <value>If <b>true</b>, more items are available and you can request the next page of items. If <b>false</b>, no more pages are available or this value itself is not available.</value>
		/// <remarks>See example in <see cref="T:MailBee.EwsMail.Ews" /> topic.</remarks>
		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06002B4F RID: 11087 RVA: 0x000CC6DD File Offset: 0x000CB6DD
		public bool MoreAvailable
		{
			get
			{
				return this.a != null && this.a.MoreAvailable;
			}
		}

		/// <summary>
		/// Gets the offset that should be used with an <see cref="T:Microsoft.Exchange.WebServices.Data.ItemView" /> object to retrieve the next page of items.
		/// </summary>
		/// <value>An integer to be used as offset for the next operation to download the next page of items, or -1 if this value is not available.</value>
		/// <remarks>See example in <see cref="T:MailBee.EwsMail.Ews" /> topic.</remarks>
		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06002B50 RID: 11088 RVA: 0x000CC6F4 File Offset: 0x000CB6F4
		public int NextPageOffset
		{
			get
			{
				if (this.a == null || this.a.NextPageOffset == null)
				{
					return -1;
				}
				return this.a.NextPageOffset.Value;
			}
		}

		/// <summary>
		/// Gets the total number of items that match the search criteria that are available in the searched folder.
		/// </summary>
		/// <value>An integer value that indicates the total number of items that match the search criteria, or zero if this value is not available.</value>
		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06002B51 RID: 11089 RVA: 0x000CC733 File Offset: 0x000CB733
		public int TotalCount
		{
			get
			{
				if (this.a != null)
				{
					return this.a.TotalCount;
				}
				return 0;
			}
		}

		// Token: 0x04001DDE RID: 7646
		private FindItemsResults<Item> a;
	}
}
