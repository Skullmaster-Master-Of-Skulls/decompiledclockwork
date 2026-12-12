using System;
using System.Collections.Generic;
using System.Web.Routing;

namespace System.Web.Mvc.Routing
{
	/// <summary>Defines a builder that creates direct routes to actions (attribute routes).</summary>
	// Token: 0x02000007 RID: 7
	public interface IDirectRouteBuilder
	{
		/// <summary>Gets or sets the route name.</summary>
		/// <returns>The route name, or null if no name supplied.</returns>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000020 RID: 32
		// (set) Token: 0x06000021 RID: 33
		string Name { get; set; }

		/// <summary>Gets or sets the route template.</summary>
		/// <returns>The route template.</returns>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000022 RID: 34
		// (set) Token: 0x06000023 RID: 35
		string Template { get; set; }

		/// <summary>Gets or sets the route defaults.</summary>
		/// <returns>The route defaults.</returns>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000024 RID: 36
		// (set) Token: 0x06000025 RID: 37
		RouteValueDictionary Defaults { get; set; }

		/// <summary>Gets or sets the route constraints.</summary>
		/// <returns>The route constraints.</returns>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000026 RID: 38
		// (set) Token: 0x06000027 RID: 39
		RouteValueDictionary Constraints { get; set; }

		/// <summary>Gets or sets the route data tokens.</summary>
		/// <returns>The route data tokens.</returns>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000028 RID: 40
		// (set) Token: 0x06000029 RID: 41
		RouteValueDictionary DataTokens { get; set; }

		/// <summary>Gets or sets the route order.</summary>
		/// <returns>The route order.</returns>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002A RID: 42
		// (set) Token: 0x0600002B RID: 43
		int Order { get; set; }

		/// <summary>Gets or sets the route precedence.</summary>
		/// <returns>The route precedence.</returns>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600002C RID: 44
		// (set) Token: 0x0600002D RID: 45
		decimal Precedence { get; set; }

		/// <summary>Gets the action descriptors to which to create a route.</summary>
		/// <returns>The action descriptors to which to create a route.</returns>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002E RID: 46
		IReadOnlyCollection<ActionDescriptor> Actions { get; }

		/// <summary>Gets a value indicating whether the route is configured at the action or controller level.</summary>
		/// <returns>true when the route is configured at the action level; otherwise, false if the route is configured at the controller level.</returns>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002F RID: 47
		bool TargetIsAction { get; }

		/// <summary>Creates a route entry based on the current property values.</summary>
		/// <returns>The route entry created.</returns>
		// Token: 0x06000030 RID: 48
		RouteEntry Build();
	}
}
