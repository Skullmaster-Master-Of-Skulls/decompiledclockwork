using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;

namespace System.Web.Http.Routing.Constraints
{
	/// <summary>Constrains a route parameter to represent only Boolean values.</summary>
	// Token: 0x0200008A RID: 138
	public class BoolRouteConstraint : IHttpRouteConstraint
	{
		/// <summary>Determines whether this instance equals a specified route.</summary>
		/// <returns>true if this instance equals a specified route; otherwise, false.</returns>
		/// <param name="request">The request.</param>
		/// <param name="route">The route to compare.</param>
		/// <param name="parameterName">The name of the parameter.</param>
		/// <param name="values">A list of parameter values.</param>
		/// <param name="routeDirection">The route direction.</param>
		// Token: 0x0600037C RID: 892 RVA: 0x0000AEC0 File Offset: 0x000090C0
		public bool Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection)
		{
			if (parameterName == null)
			{
				throw Error.ArgumentNull("parameterName");
			}
			if (values == null)
			{
				throw Error.ArgumentNull("values");
			}
			object obj;
			if (!values.TryGetValue(parameterName, out obj) || obj == null)
			{
				return false;
			}
			if (obj is bool)
			{
				return true;
			}
			string text = Convert.ToString(obj, CultureInfo.InvariantCulture);
			bool flag;
			return bool.TryParse(text, out flag);
		}
	}
}
