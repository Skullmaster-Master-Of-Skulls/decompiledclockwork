using System;

namespace System.Web.Mvc.Filters
{
	/// <summary>Defines a filter that overrides other filters.</summary>
	// Token: 0x0200007C RID: 124
	public interface IOverrideFilter
	{
		/// <summary>Gets the type of filters to override.</summary>
		/// <returns>The filter to override.</returns>
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060003CC RID: 972
		Type FiltersToOverride { get; }
	}
}
