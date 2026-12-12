using System;
using System.Diagnostics.CodeAnalysis;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Can be used in your class implementation to access the information from the PagerItem.Paging object.
	/// See <a href="http://docs.telerik.com/devtools/aspnet-ajax/controls/grid/functionality/paging/changing-the-default-pager/programmatic-pager-customization">Programmatic Pager Customization</a> for an example.
	/// </summary>
	// Token: 0x0200115B RID: 4443
	public class GridPagingManager
	{
		// Token: 0x0600B51E RID: 46366 RVA: 0x0027ECAA File Offset: 0x0027CEAA
		internal GridPagingManager(GridEnumerableBase enumerable)
		{
			this.enumerable = enumerable;
		}

		/// <summary>
		/// Gets or sets a value indicating whether the automatic paging feature is
		/// enabled.
		/// </summary>
		/// <value>
		/// 	<strong>true</strong> if the paging feature is enabled; otherwise,
		/// <strong>false</strong>. The default is <strong>false</strong>
		/// </value>
		// Token: 0x17003A7F RID: 14975
		// (get) Token: 0x0600B51F RID: 46367 RVA: 0x0027ECB9 File Offset: 0x0027CEB9
		public bool AllowPaging
		{
			get
			{
				return this.enumerable.SupportsPaging && this._allowPaging;
			}
		}

		// Token: 0x0600B520 RID: 46368 RVA: 0x0027ECD0 File Offset: 0x0027CED0
		internal void setAllowPaging(bool value)
		{
			this._allowPaging = value;
		}

		/// <summary>Gets or sets an integer value representing the current page index.</summary>
		/// <remarks>
		///     Note that the Paging must be enabled (<see cref="P:Telerik.Web.UI.RadGrid.AllowPaging" /> must
		///     be true) in order to use this property.
		/// </remarks>
		/// <value>zero-based int representing the index of the current page.</value>
		// Token: 0x17003A80 RID: 14976
		// (get) Token: 0x0600B521 RID: 46369 RVA: 0x0027ECD9 File Offset: 0x0027CED9
		public int CurrentPageIndex
		{
			get
			{
				return this._currentPageIndex;
			}
		}

		// Token: 0x0600B522 RID: 46370 RVA: 0x0027ECE1 File Offset: 0x0027CEE1
		internal void setCurrentPageIndex(int value)
		{
			this._currentPageIndex = ((this.PageSize == int.MaxValue) ? 0 : value);
		}

		/// <summary>
		/// 	<para>Gets the number of pages required to display the records of the data source
		///     in a Telerik RadGrid control.</para>
		/// </summary>
		/// <remarks>
		/// When the paging feature is enabled (by setting the AllowPaging property to true),
		/// use the PageCount property to determine the total number of pages required to display
		/// the records in the data source. This value is calculated by dividing the total number
		/// of records in the data source by the number of records displayed in a page (as
		/// specified by the PageSize property) and rounding up.
		/// </remarks>
		// Token: 0x17003A81 RID: 14977
		// (get) Token: 0x0600B523 RID: 46371 RVA: 0x0027ECFC File Offset: 0x0027CEFC
		[SuppressMessage("Microsoft.Usage", "CA2233:OperationsShouldNotOverflow")]
		public int PageCount
		{
			get
			{
				if (!this.enumerable.SupportsPaging)
				{
					return 1;
				}
				int dataSourceCount = this.DataSourceCount;
				if (this.IsPagingEnabled && dataSourceCount != 0)
				{
					return (int)(((long)dataSourceCount + (long)this._pageSize - 1L) / (long)this._pageSize);
				}
				return 1;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the automatic paging feature is
		/// enabled and supported.
		/// </summary>
		/// <value>
		/// 	<strong>true</strong> if the paging feature is enabled and supported; otherwise,
		/// <strong>false</strong>. The default is <strong>false</strong>
		/// </value>
		// Token: 0x17003A82 RID: 14978
		// (get) Token: 0x0600B524 RID: 46372 RVA: 0x0027ED42 File Offset: 0x0027CF42
		public bool IsPagingEnabled
		{
			get
			{
				return this.enumerable.SupportsPaging && this._allowPaging && this._pageSize != 0;
			}
		}

		/// <summary>
		/// Gets or sets an integer value indicating the number of Items that a single page
		/// in Telerik RadGrid will contain.
		/// </summary>
		/// <remarks>
		///     Note that the Paging must be enabled (<see cref="P:Telerik.Web.UI.RadGrid.AllowPaging" /> must
		///     be true) in order to use this property.
		/// </remarks>
		/// <value>
		/// integer, indicating the number of the Items that a single grid page would
		/// contain.
		/// </value>
		// Token: 0x17003A83 RID: 14979
		// (get) Token: 0x0600B525 RID: 46373 RVA: 0x0027ED69 File Offset: 0x0027CF69
		public int PageSize
		{
			get
			{
				return this._pageSize;
			}
		}

		// Token: 0x0600B526 RID: 46374 RVA: 0x0027ED71 File Offset: 0x0027CF71
		internal void setPageSize(int value)
		{
			this._pageSize = value;
		}

		/// <summary>
		/// Gets the first index in the current page.
		/// </summary>
		/// <value>The first index in the current page.</value>
		// Token: 0x17003A84 RID: 14980
		// (get) Token: 0x0600B527 RID: 46375 RVA: 0x0027ED7A File Offset: 0x0027CF7A
		public int FirstIndexInPage
		{
			get
			{
				if (!this.IsPagingEnabled)
				{
					return 0;
				}
				return this._currentPageIndex * this._pageSize;
			}
		}

		/// <summary>
		/// Gets the a value indicating if the custom pagging functionality have been enabled.
		/// </summary>
		/// <value>A value indicating if the custom pagging functionality have been enabled.</value>
		// Token: 0x17003A85 RID: 14981
		// (get) Token: 0x0600B528 RID: 46376 RVA: 0x0027ED93 File Offset: 0x0027CF93
		public bool IsCustomPagingEnabled
		{
			get
			{
				return this.IsPagingEnabled && this._allowCustomPaging;
			}
		}

		/// <summary>
		/// Gets the a value indicating if the custom pagging functionality have been enabled.
		/// </summary>
		/// <value>A value indicating if the custom pagging functionality have been enabled.</value>
		// Token: 0x17003A86 RID: 14982
		// (get) Token: 0x0600B529 RID: 46377 RVA: 0x0027EDA5 File Offset: 0x0027CFA5
		public bool AllowCustomPaging
		{
			get
			{
				return this._allowCustomPaging;
			}
		}

		// Token: 0x0600B52A RID: 46378 RVA: 0x0027EDAD File Offset: 0x0027CFAD
		internal void setAllowCustomPaging(bool value)
		{
			this._allowCustomPaging = value;
		}

		/// <summary>
		/// Gets a value indicating if the control is on the first page.
		/// </summary>
		/// <value>A value indicating if the control is on the first page.</value>
		// Token: 0x17003A87 RID: 14983
		// (get) Token: 0x0600B52B RID: 46379 RVA: 0x0027EDB6 File Offset: 0x0027CFB6
		public bool IsFirstPage
		{
			get
			{
				return !this.IsPagingEnabled || this.CurrentPageIndex == 0;
			}
		}

		/// <summary>
		/// Gets a value indicating if the control is on the last page.
		/// </summary>
		/// <value>A value indicating if the control is on the last page.</value>
		// Token: 0x17003A88 RID: 14984
		// (get) Token: 0x0600B52C RID: 46380 RVA: 0x0027EDCB File Offset: 0x0027CFCB
		public bool IsLastPage
		{
			get
			{
				return !this.IsPagingEnabled || this.CurrentPageIndex == this.PageCount - 1;
			}
		}

		/// <summary>
		/// Gets or sets a value, indicating the total number of items in the data source
		/// when custom paging is used. Thus the grid "understands" that the data source contains
		/// the specified number of records and it should fetch merely part of them at a time to
		/// execute requested operation.
		/// </summary>
		/// <value>
		/// 	<strong>int</strong>, representing the total number of items in the datasource.
		/// The default value is 0.
		/// </value>
		// Token: 0x17003A89 RID: 14985
		// (get) Token: 0x0600B52D RID: 46381 RVA: 0x0027EDE7 File Offset: 0x0027CFE7
		public int VirtualCount
		{
			get
			{
				return this._virtualCount;
			}
		}

		// Token: 0x0600B52E RID: 46382 RVA: 0x0027EDEF File Offset: 0x0027CFEF
		internal void setVirtualCount(int value)
		{
			this._virtualCount = value;
		}

		/// <summary>
		/// Gets the last index in the current page.
		/// </summary>
		/// <value>The last index in current page.</value>
		// Token: 0x17003A8A RID: 14986
		// (get) Token: 0x0600B52F RID: 46383 RVA: 0x0027EDF8 File Offset: 0x0027CFF8
		public int LastIndexInPage
		{
			get
			{
				int num;
				if (this.IsPagingEnabled)
				{
					if (!this.IsCustomPagingEnabled)
					{
						num = Math.Min(this.DataSourceCount - 1, this.FirstIndexInPage + this.PageSize - 1);
					}
					else
					{
						num = Math.Min(this.DataSourceCount - 1, this._currentPageIndex * this._pageSize + this._pageSize - 1);
					}
				}
				else
				{
					num = this.DataSourceCount - 1;
				}
				return num;
			}
		}

		/// <summary>
		/// Number of items in the data-source
		/// </summary>
		// Token: 0x17003A8B RID: 14987
		// (get) Token: 0x0600B530 RID: 46384 RVA: 0x0027EE64 File Offset: 0x0027D064
		public int DataSourceCount
		{
			get
			{
				if (this.IsCustomPagingEnabled)
				{
					return this.VirtualCount;
				}
				return this.enumerable.DataSourceCount;
			}
		}

		/// <summary>
		/// Number of items in the current page
		/// </summary>
		// Token: 0x17003A8C RID: 14988
		// (get) Token: 0x0600B531 RID: 46385 RVA: 0x0027EE80 File Offset: 0x0027D080
		public int Count
		{
			get
			{
				if (!this.IsPagingEnabled)
				{
					return this.DataSourceCount;
				}
				if (!this.IsCustomPagingEnabled && this.IsLastPage)
				{
					return this.DataSourceCount - this.FirstIndexInPage;
				}
				return this._pageSize;
			}
		}

		// Token: 0x04002FBD RID: 12221
		private GridEnumerableBase enumerable;

		// Token: 0x04002FBE RID: 12222
		private bool _allowPaging;

		// Token: 0x04002FBF RID: 12223
		private int _currentPageIndex;

		// Token: 0x04002FC0 RID: 12224
		private int _pageSize;

		// Token: 0x04002FC1 RID: 12225
		private bool _allowCustomPaging;

		// Token: 0x04002FC2 RID: 12226
		private int _virtualCount;
	}
}
