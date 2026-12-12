using System;

namespace System.Web.Mvc
{
	/// <summary>When implemented in a derived class, provides a metadata class that contains a reference to the implementation of one or more of the filter interfaces, the filter's order, and the filter's scope.</summary>
	// Token: 0x020000CE RID: 206
	public abstract class MvcFilter : IMvcFilter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.MvcFilter" /> class.</summary>
		// Token: 0x06000556 RID: 1366 RVA: 0x0000EEA5 File Offset: 0x0000D0A5
		protected MvcFilter()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.MvcFilter" /> class and specifies the order of filters and whether multiple filters are allowed.</summary>
		/// <param name="allowMultiple">true to specify that multiple filters of the same type are allowed; otherwise, false.</param>
		/// <param name="order">The filter order.</param>
		// Token: 0x06000557 RID: 1367 RVA: 0x0000EEAD File Offset: 0x0000D0AD
		protected MvcFilter(bool allowMultiple, int order)
		{
			this.AllowMultiple = allowMultiple;
			this.Order = order;
		}

		/// <summary>Gets a value that indicates whether more than one instance of the filter attribute can be specified.</summary>
		/// <returns>true if more than one instance of the filter attribute is allowed; otherwise, false.Implements<see cref="P:System.Web.Mvc.IMvcFilter.AllowMultiple" />.</returns>
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x0000EEC3 File Offset: 0x0000D0C3
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x0000EECB File Offset: 0x0000D0CB
		public bool AllowMultiple { get; private set; }

		/// <summary>Gets a value that indicates the order in which a filter is applied.</summary>
		/// <returns>A value that indicates the order in which a filter is applied.Implements<see cref="P:System.Web.Mvc.IMvcFilter.Order" />.</returns>
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0000EED4 File Offset: 0x0000D0D4
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x0000EEDC File Offset: 0x0000D0DC
		public int Order { get; private set; }
	}
}
