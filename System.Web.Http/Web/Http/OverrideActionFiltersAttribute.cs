using System;
using System.Web.Http.Filters;

namespace System.Web.Http
{
	/// <summary>Represents a filter attribute that overrides action filters defined at a higher level.</summary>
	// Token: 0x02000075 RID: 117
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
	public sealed class OverrideActionFiltersAttribute : Attribute, IOverrideFilter, IFilter
	{
		/// <summary>Gets a value indicating whether the action filter allows multiple attribute.</summary>
		/// <returns>true if the action filter allows multiple attribute; otherwise, false.</returns>
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600031C RID: 796 RVA: 0x0000A050 File Offset: 0x00008250
		public bool AllowMultiple
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the type of filters to override.</summary>
		/// <returns>The type of filters to override.</returns>
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0000A053 File Offset: 0x00008253
		public Type FiltersToOverride
		{
			get
			{
				return typeof(IActionFilter);
			}
		}
	}
}
