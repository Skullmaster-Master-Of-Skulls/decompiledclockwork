using System;

namespace Hangfire.Common
{
	/// <summary>
	/// Defines members that specify the order of filters and 
	/// whether multiple filters are allowed.
	/// </summary>
	// Token: 0x020000F8 RID: 248
	public interface IJobFilter
	{
		/// <summary>
		/// When implemented in a class, gets or sets a value 
		/// that indicates whether multiple filters are allowed.
		/// </summary>
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600068A RID: 1674
		bool AllowMultiple { get; }

		/// <summary>
		/// When implemented in a class, gets the filter order.
		/// </summary>
		// Token: 0x1700020C RID: 524
		// (get) Token: 0x0600068B RID: 1675
		int Order { get; }
	}
}
