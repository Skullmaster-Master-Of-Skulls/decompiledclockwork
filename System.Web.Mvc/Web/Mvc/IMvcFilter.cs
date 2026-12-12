using System;

namespace System.Web.Mvc
{
	/// <summary>Defines members that specify the order of filters and whether multiple filters are allowed.</summary>
	// Token: 0x0200008E RID: 142
	public interface IMvcFilter
	{
		/// <summary>When implemented in a class, gets or sets a value that indicates whether multiple filters are allowed.</summary>
		/// <returns>true if multiple filters are allowed; otherwise, false.</returns>
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000414 RID: 1044
		bool AllowMultiple { get; }

		/// <summary>When implemented in a class, gets the filter order.</summary>
		/// <returns>The filter order.</returns>
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000415 RID: 1045
		int Order { get; }
	}
}
