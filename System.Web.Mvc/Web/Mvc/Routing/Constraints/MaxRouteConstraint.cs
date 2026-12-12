using System;
using System.Globalization;
using System.Web.Routing;

namespace System.Web.Mvc.Routing.Constraints
{
	/// <summary>Constrains a route parameter to be an integer with a maximum value.</summary>
	// Token: 0x02000022 RID: 34
	public class MaxRouteConstraint : IRouteConstraint
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.Routing.Constraints.MaxRouteConstraint" /> class.</summary>
		/// <param name="max">The maximum value.</param>
		// Token: 0x060000A6 RID: 166 RVA: 0x000041D8 File Offset: 0x000023D8
		public MaxRouteConstraint(long max)
		{
			this.Max = max;
		}

		/// <summary>Gets the maximum value of the route parameter.</summary>
		/// <returns>The maximum value of the route parameter.</returns>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x000041E7 File Offset: 0x000023E7
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x000041EF File Offset: 0x000023EF
		public long Max { get; private set; }

		/// <summary>Determines whether this instance equals a specified route.</summary>
		/// <returns>true if this instance equals a specified route; otherwise, false.</returns>
		/// <param name="httpContext">The HTTP context.</param>
		/// <param name="route">The route to compare.</param>
		/// <param name="parameterName">The name of parameter.</param>
		/// <param name="values">A list of parameter values.</param>
		/// <param name="routeDirection">The route direction.</param>
		// Token: 0x060000A9 RID: 169 RVA: 0x000041F8 File Offset: 0x000023F8
		public bool Match(HttpContextBase httpContext, Route route, string parameterName, RouteValueDictionary values, RouteDirection routeDirection)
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
			if (values.TryGetValue(parameterName, out obj) && obj != null)
			{
				long num;
				if (obj is long)
				{
					num = (long)obj;
					return num <= this.Max;
				}
				string text = Convert.ToString(obj, CultureInfo.InvariantCulture);
				if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
				{
					return num <= this.Max;
				}
			}
			return false;
		}
	}
}
