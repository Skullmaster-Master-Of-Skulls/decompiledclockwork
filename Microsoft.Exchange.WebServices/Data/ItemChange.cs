using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a change on an item as returned by a synchronization operation.
	/// </summary>
	// Token: 0x02000308 RID: 776
	public sealed class ItemChange : Change
	{
		/// <summary>
		/// Initializes a new instance of ItemChange.
		/// </summary>
		// Token: 0x06001B95 RID: 7061 RVA: 0x00049999 File Offset: 0x00048999
		internal ItemChange()
		{
		}

		/// <summary>
		/// Creates an ItemId instance.
		/// </summary>
		/// <returns>A ItemId.</returns>
		// Token: 0x06001B96 RID: 7062 RVA: 0x000499A1 File Offset: 0x000489A1
		internal override ServiceId CreateId()
		{
			return new ItemId();
		}

		/// <summary>
		/// Gets the item the change applies to. Item is null when ChangeType is equal to
		/// either ChangeType.Delete or ChangeType.ReadFlagChange. In those cases, use the
		/// ItemId property to retrieve the Id of the item that was deleted or whose IsRead
		/// property changed.
		/// </summary>
		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001B97 RID: 7063 RVA: 0x000499A8 File Offset: 0x000489A8
		public Item Item
		{
			get
			{
				return (Item)base.ServiceObject;
			}
		}

		/// <summary>
		/// Gets the IsRead property for the item that the change applies to. IsRead is
		/// only valid when ChangeType is equal to ChangeType.ReadFlagChange.
		/// </summary>
		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001B98 RID: 7064 RVA: 0x000499B5 File Offset: 0x000489B5
		// (set) Token: 0x06001B99 RID: 7065 RVA: 0x000499BD File Offset: 0x000489BD
		public bool IsRead
		{
			get
			{
				return this.isRead;
			}
			internal set
			{
				this.isRead = value;
			}
		}

		/// <summary>
		/// Gets the Id of the item the change applies to.
		/// </summary>
		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001B9A RID: 7066 RVA: 0x000499C6 File Offset: 0x000489C6
		public ItemId ItemId
		{
			get
			{
				return (ItemId)base.Id;
			}
		}

		// Token: 0x0400145D RID: 5213
		private bool isRead;
	}
}
