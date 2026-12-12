using System;

namespace System.Web.Http.Tracing
{
	/// <summary>Specifies an enumeration of tracing categories.</summary>
	// Token: 0x02000156 RID: 342
	public static class TraceCategories
	{
		/// <summary>An action category.</summary>
		// Token: 0x0400026E RID: 622
		public static readonly string ActionCategory = "System.Web.Http.Action";

		/// <summary>The controllers category.</summary>
		// Token: 0x0400026F RID: 623
		public static readonly string ControllersCategory = "System.Web.Http.Controllers";

		/// <summary>The filters category.</summary>
		// Token: 0x04000270 RID: 624
		public static readonly string FiltersCategory = "System.Web.Http.Filters";

		/// <summary>The formatting category.</summary>
		// Token: 0x04000271 RID: 625
		public static readonly string FormattingCategory = "System.Net.Http.Formatting";

		/// <summary>The message handlers category.</summary>
		// Token: 0x04000272 RID: 626
		public static readonly string MessageHandlersCategory = "System.Web.Http.MessageHandlers";

		/// <summary>The model binding category.</summary>
		// Token: 0x04000273 RID: 627
		public static readonly string ModelBindingCategory = "System.Web.Http.ModelBinding";

		/// <summary>The request category.</summary>
		// Token: 0x04000274 RID: 628
		public static readonly string RequestCategory = "System.Web.Http.Request";

		/// <summary>The routing category.</summary>
		// Token: 0x04000275 RID: 629
		public static readonly string RoutingCategory = "System.Web.Http.Routing";
	}
}
