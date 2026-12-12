using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a strongly typed item attachment.
	/// </summary>
	/// <typeparam name="TItem">Item type.</typeparam>
	// Token: 0x02000065 RID: 101
	public sealed class ItemAttachment<TItem> : ItemAttachment where TItem : Item
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ItemAttachment`1" /> class.
		/// </summary>
		/// <param name="owner">The owner of the attachment.</param>
		// Token: 0x060004AC RID: 1196 RVA: 0x00011407 File Offset: 0x00010407
		internal ItemAttachment(Item owner)
			: base(owner)
		{
		}

		/// <summary>
		/// Gets the item associated with the attachment.
		/// </summary>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x00011410 File Offset: 0x00010410
		// (set) Token: 0x060004AE RID: 1198 RVA: 0x0001141D File Offset: 0x0001041D
		public new TItem Item
		{
			get
			{
				return (TItem)((object)base.Item);
			}
			internal set
			{
				base.Item = value;
			}
		}
	}
}
