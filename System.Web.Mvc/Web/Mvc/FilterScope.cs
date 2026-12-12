using System;

namespace System.Web.Mvc
{
	/// <summary>Defines values that specify the order in which ASP.NET MVC filters run within the same filter type and filter order.</summary>
	// Token: 0x020000C7 RID: 199
	public enum FilterScope
	{
		/// <summary>Specifies first.</summary>
		// Token: 0x0400016A RID: 362
		First,
		/// <summary>Specifies an order before <see cref="F:System.Web.Mvc.FilterScope.Controller" /> and after <see cref="F:System.Web.Mvc.FilterScope.First" />.</summary>
		// Token: 0x0400016B RID: 363
		Global = 10,
		/// <summary>Specifies an order before <see cref="F:System.Web.Mvc.FilterScope.Action" /> and after <see cref="F:System.Web.Mvc.FilterScope.Global" />.</summary>
		// Token: 0x0400016C RID: 364
		Controller = 20,
		/// <summary>Specifies an order before <see cref="F:System.Web.Mvc.FilterScope.Last" /> and after <see cref="F:System.Web.Mvc.FilterScope.Controller" />.</summary>
		// Token: 0x0400016D RID: 365
		Action = 30,
		/// <summary>Specifies last.</summary>
		// Token: 0x0400016E RID: 366
		Last = 100
	}
}
