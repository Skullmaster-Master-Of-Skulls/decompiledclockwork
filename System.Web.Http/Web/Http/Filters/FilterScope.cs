using System;

namespace System.Web.Http.Filters
{
	/// <summary>Defines values that specify the order in which filters run within the same filter type and filter order.</summary>
	// Token: 0x020000F8 RID: 248
	public enum FilterScope
	{
		/// <summary>Specifies an action before Controller.</summary>
		// Token: 0x040001B5 RID: 437
		Global,
		/// <summary>Specifies an order before Action and after Global.</summary>
		// Token: 0x040001B6 RID: 438
		Controller = 10,
		/// <summary>Specifies an order after Controller. </summary>
		// Token: 0x040001B7 RID: 439
		Action = 20
	}
}
