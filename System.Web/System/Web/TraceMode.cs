using System;

namespace System.Web
{
	/// <summary>Specifies in what order trace messages are emitted into the HTML output of a page.</summary>
	// Token: 0x02000104 RID: 260
	public enum TraceMode
	{
		/// <summary>Emit trace messages in the order they were processed.</summary>
		// Token: 0x040005F3 RID: 1523
		SortByTime,
		/// <summary>Emit trace messages alphabetically by category.</summary>
		// Token: 0x040005F4 RID: 1524
		SortByCategory,
		/// <summary>Specifies the default value of the <see cref="P:System.Web.TraceContext.TraceMode" /> enumeration, which is <see cref="F:System.Web.TraceMode.SortByTime" />.</summary>
		// Token: 0x040005F5 RID: 1525
		Default
	}
}
