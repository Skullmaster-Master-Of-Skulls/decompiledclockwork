using System;
using System.Globalization;
using System.Web.Routing;

namespace System.Web.Mvc.Routing.Constraints
{
	/// <summary>Constrains a route parameter to be a string with a maximum length.</summary>
	// Token: 0x02000023 RID: 35
	public class MinLengthRouteConstraint : IRouteConstraint
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.Routing.Constraints.MinLengthRouteConstraint" /> class.</summary>
		/// <param name="minLength">The minimum length.</param>
		// Token: 0x060000AA RID: 170 RVA: 0x00004277 File Offset: 0x00002477
		public MinLengthRouteConstraint(int minLength)
		{
			if (minLength < 0)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("minLength", minLength, 0);
			}
			this.MinLength = minLength;
		}

		/// <summary>Gets the minimum length of the route parameter.</summary>
		/// <returns>The minimum length of the route parameter.</returns>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00004297 File Offset: 0x00002497
		// (set) Token: 0x060000AC RID: 172 RVA: 0x0000429F File Offset: 0x0000249F
		public int MinLength { get; private set; }

		/// <summary>Determines whether this instance equals a specified route.</summary>
		/// <returns>true if this instance equals a specified route; otherwise, false.</returns>
		/// <param name="httpContext">The HTTP context.</param>
		/// <param name="route">The route to compare.</param>
		/// <param name="parameterName">The name of the compare.</param>
		/// <param name="values">A list of parameter values.</param>
		/// <param name="routeDirection">The route direction.</param>
		// Token: 0x060000AD RID: 173 RVA: 0x000042A8 File Offset: 0x000024A8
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
				string text = Convert.ToString(obj, CultureInfo.InvariantCulture);
				return text.Length >= this.MinLength;
			}
			return false;
		}
	}
}
