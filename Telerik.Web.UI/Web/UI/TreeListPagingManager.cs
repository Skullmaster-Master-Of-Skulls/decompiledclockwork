using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents a helper type exposing information about paging in <see cref="T:Telerik.Web.UI.RadTreeList" />.
	/// </summary>
	// Token: 0x02001275 RID: 4725
	public class TreeListPagingManager
	{
		// Token: 0x0600C4E7 RID: 50407 RVA: 0x002C02C0 File Offset: 0x002BE4C0
		public TreeListPagingManager(TreeListEnumerableBase enumerableBase)
		{
			this._enumerable = enumerableBase;
		}

		/// <summary>
		/// Gets an integer value which indicates the total number of items in the resolved datasource of the control.
		/// </summary>
		// Token: 0x17003F7E RID: 16254
		// (get) Token: 0x0600C4E8 RID: 50408 RVA: 0x002C02CF File Offset: 0x002BE4CF
		public int DataSourceCount
		{
			get
			{
				return this._enumerable.DataSourceCount;
			}
		}

		/// <summary>
		/// Gets an integer value which indicates the number of items in the current page.
		/// </summary>
		// Token: 0x17003F7F RID: 16255
		// (get) Token: 0x0600C4E9 RID: 50409 RVA: 0x002C02DC File Offset: 0x002BE4DC
		public int Count
		{
			get
			{
				return this._enumerable.Count;
			}
		}

		/// <summary>
		/// Gets an integer value which indicates the current page index of the RadTreeList control.
		/// </summary>
		// Token: 0x17003F80 RID: 16256
		// (get) Token: 0x0600C4EA RID: 50410 RVA: 0x002C02E9 File Offset: 0x002BE4E9
		// (set) Token: 0x0600C4EB RID: 50411 RVA: 0x002C02F1 File Offset: 0x002BE4F1
		public int CurrentPageIndex { get; internal set; }

		/// <summary>
		/// Gets an integer value which indicates the page size of the RadTreeList control.
		/// </summary>
		// Token: 0x17003F81 RID: 16257
		// (get) Token: 0x0600C4EC RID: 50412 RVA: 0x002C02FA File Offset: 0x002BE4FA
		// (set) Token: 0x0600C4ED RID: 50413 RVA: 0x002C0302 File Offset: 0x002BE502
		public int PageSize { get; internal set; }

		/// <summary>
		/// Gets a boolean value which indicates whether paging is allowed in the RadTreeList control.
		/// </summary>
		// Token: 0x17003F82 RID: 16258
		// (get) Token: 0x0600C4EE RID: 50414 RVA: 0x002C030B File Offset: 0x002BE50B
		// (set) Token: 0x0600C4EF RID: 50415 RVA: 0x002C0313 File Offset: 0x002BE513
		public bool AllowPaging { get; internal set; }

		/// <summary>
		/// Gets an integer value indicating the index of the current page's first item in the resolved datasource.
		/// </summary>
		// Token: 0x17003F83 RID: 16259
		// (get) Token: 0x0600C4F0 RID: 50416 RVA: 0x002C031C File Offset: 0x002BE51C
		public int FirstIndexInPage
		{
			get
			{
				if (!this.IsPagingEnabled)
				{
					return 0;
				}
				return this.CurrentPageIndex * this.PageSize;
			}
		}

		/// <summary>
		/// Gets a boolean value indicating whether the RadTreeList control is currently displaying its first page of items.
		/// </summary>
		// Token: 0x17003F84 RID: 16260
		// (get) Token: 0x0600C4F1 RID: 50417 RVA: 0x002C0335 File Offset: 0x002BE535
		public bool IsFirstPage
		{
			get
			{
				return !this.IsPagingEnabled || this.CurrentPageIndex == 0;
			}
		}

		/// <summary>
		/// Gets a boolean value indicating whether the RadTreeList control is currently displaying its last page.
		/// </summary>
		// Token: 0x17003F85 RID: 16261
		// (get) Token: 0x0600C4F2 RID: 50418 RVA: 0x002C034A File Offset: 0x002BE54A
		public bool IsLastPage
		{
			get
			{
				return !this.IsPagingEnabled || this.CurrentPageIndex == this.PageCount - 1;
			}
		}

		/// <summary>
		/// Gets an integer value indicating the index of the current page's last item in the resolved datasource.
		/// </summary>
		// Token: 0x17003F86 RID: 16262
		// (get) Token: 0x0600C4F3 RID: 50419 RVA: 0x002C0366 File Offset: 0x002BE566
		public int LastIndexInPage
		{
			get
			{
				if (this.IsPagingEnabled)
				{
					return Math.Min(this.DataSourceCount - 1, this.FirstIndexInPage + this.PageSize - 1);
				}
				return this.DataSourceCount - 1;
			}
		}

		/// <summary>
		/// Gets an integer value indicating the number of pages in the current RadTreeList instance.
		/// </summary>
		// Token: 0x17003F87 RID: 16263
		// (get) Token: 0x0600C4F4 RID: 50420 RVA: 0x002C0398 File Offset: 0x002BE598
		public int PageCount
		{
			get
			{
				if (!this._enumerable.SupportsPaging)
				{
					return 1;
				}
				int dataSourceCount = this.DataSourceCount;
				if (this.IsPagingEnabled && dataSourceCount != 0)
				{
					return (dataSourceCount + this.PageSize - 1) / this.PageSize;
				}
				return 1;
			}
		}

		/// <summary>
		/// Gets a boolean value indicating whether paging is enabled in the current RadTreeList instance.
		/// </summary>
		// Token: 0x17003F88 RID: 16264
		// (get) Token: 0x0600C4F5 RID: 50421 RVA: 0x002C03D9 File Offset: 0x002BE5D9
		public bool IsPagingEnabled
		{
			get
			{
				return this._enumerable.SupportsPaging && this.AllowPaging && this.PageSize != 0;
			}
		}

		// Token: 0x04003416 RID: 13334
		private readonly TreeListEnumerableBase _enumerable;
	}
}
