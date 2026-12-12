using System;
using System.Collections.Generic;
using System.Net.Http;

namespace System.Web.Http.Routing.Constraints
{
	/// <summary>Constrains a route by several child constraints.</summary>
	// Token: 0x0200008B RID: 139
	public class CompoundRouteConstraint : IHttpRouteConstraint
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Routing.Constraints.CompoundRouteConstraint" /> class.</summary>
		/// <param name="constraints">The child constraints that must match for this constraint to match.</param>
		// Token: 0x0600037E RID: 894 RVA: 0x0000AF21 File Offset: 0x00009121
		public CompoundRouteConstraint(IList<IHttpRouteConstraint> constraints)
		{
			if (constraints == null)
			{
				throw Error.ArgumentNull("constraints");
			}
			this.Constraints = constraints;
		}

		/// <summary>Gets the child constraints that must match for this constraint to match.</summary>
		/// <returns>The child constraints that must match for this constraint to match.</returns>
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600037F RID: 895 RVA: 0x0000AF3E File Offset: 0x0000913E
		// (set) Token: 0x06000380 RID: 896 RVA: 0x0000AF46 File Offset: 0x00009146
		public IEnumerable<IHttpRouteConstraint> Constraints { get; private set; }

		/// <summary>Determines whether this instance equals a specified route.</summary>
		/// <returns>true if this instance equals a specified route; otherwise, false.</returns>
		/// <param name="request">The request.</param>
		/// <param name="route">The route to compare.</param>
		/// <param name="parameterName">The name of the parameter.</param>
		/// <param name="values">A list of parameter values.</param>
		/// <param name="routeDirection">The route direction.</param>
		// Token: 0x06000381 RID: 897 RVA: 0x0000AF50 File Offset: 0x00009150
		public bool Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection)
		{
			foreach (IHttpRouteConstraint httpRouteConstraint in this.Constraints)
			{
				if (!httpRouteConstraint.Match(request, route, parameterName, values, routeDirection))
				{
					return false;
				}
			}
			return true;
		}
	}
}
