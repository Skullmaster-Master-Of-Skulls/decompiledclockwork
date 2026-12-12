using System;
using System.Web.Mvc.Filters;

namespace System.Web.Mvc
{
	/// <summary>Represents the attributes associated with the authorization.</summary>
	// Token: 0x02000092 RID: 146
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
	public sealed class OverrideAuthorizationAttribute : FilterAttribute, IOverrideFilter
	{
		/// <summary>Gets the filters to override for this instance.</summary>
		/// <returns>The filters to override for this instance.</returns>
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x0000C271 File Offset: 0x0000A471
		public Type FiltersToOverride
		{
			get
			{
				return typeof(IAuthorizationFilter);
			}
		}
	}
}
