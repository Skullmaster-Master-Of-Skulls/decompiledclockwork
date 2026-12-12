using System;

namespace Telerik.Web.UI.PivotGrid.Core.Engine
{
	/// <summary>
	/// A pivot grouping status.
	/// </summary>
	// Token: 0x02000D46 RID: 3398
	internal enum PivotEngineStatus
	{
		/// <summary>
		/// The pivot grouping has successfully completed grouping.
		/// </summary>
		// Token: 0x040022CE RID: 8910
		Completed,
		/// <summary>
		/// The pivot grouping has failed.
		/// </summary>
		// Token: 0x040022CF RID: 8911
		Faulted,
		/// <summary>
		/// The pivot result is working.
		/// </summary>
		// Token: 0x040022D0 RID: 8912
		InProgress
	}
}
