using System;

namespace System.Web.Mvc.Routing
{
	/// <summary>Provides information for building a System.Web.Routing.Route.</summary>
	// Token: 0x0200007E RID: 126
	public interface IRouteInfoProvider
	{
		/// <summary>Gets the route template describing the URI pattern to match against.</summary>
		/// <returns>The route template describing the URI pattern to match against.</returns>
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060003CD RID: 973
		string Name { get; }

		/// <summary>Gets the name of the route to generate.</summary>
		/// <returns>The name of the route to generate.</returns>
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060003CE RID: 974
		string Template { get; }
	}
}
