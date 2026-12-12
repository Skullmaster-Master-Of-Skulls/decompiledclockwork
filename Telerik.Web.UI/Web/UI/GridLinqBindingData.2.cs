using System;
using System.Linq;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Generic object returned from the RadGrid.GetBindingData methods. Returns
	/// a result and the count of the returned items. Used when binding the <see cref="T:Telerik.Web.UI.RadGrid" />
	/// to a service.
	/// </summary>
	// Token: 0x020003A6 RID: 934
	public class GridLinqBindingData<T>
	{
		// Token: 0x060022F6 RID: 8950 RVA: 0x000751AF File Offset: 0x000733AF
		public GridLinqBindingData(IQueryable<T> data, int count)
		{
			this.Data = data;
			this.Count = count;
		}

		/// <summary>
		/// Gets or sets the binding data.
		/// </summary>
		/// <value>The binding data.</value>
		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x060022F7 RID: 8951 RVA: 0x000751C5 File Offset: 0x000733C5
		// (set) Token: 0x060022F8 RID: 8952 RVA: 0x000751CD File Offset: 0x000733CD
		public IQueryable<T> Data { get; set; }

		/// <summary>
		/// Gets or sets the number of items in the binding data.
		/// </summary>
		/// <value>The number of items in the binding data.</value>
		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060022F9 RID: 8953 RVA: 0x000751D6 File Offset: 0x000733D6
		// (set) Token: 0x060022FA RID: 8954 RVA: 0x000751DE File Offset: 0x000733DE
		public int Count { get; set; }
	}
}
