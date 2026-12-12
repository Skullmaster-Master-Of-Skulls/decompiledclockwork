using System;
using System.Globalization;
using System.Web.Routing;

namespace System.Web.Mvc.Routing.Constraints
{
	/// <summary>Constrains a route parameter to represent only <see cref="T:System.DateTime" /> values.</summary>
	// Token: 0x02000019 RID: 25
	public class DateTimeRouteConstraint : IRouteConstraint
	{
		/// <summary>Determines whether this instance equals a specified route.</summary>
		/// <returns>true if this instance equals a specified route; otherwise, false.</returns>
		/// <param name="httpContext">The HTTP context.</param>
		/// <param name="route">The route to compare.</param>
		/// <param name="parameterName">The name of the parameter.</param>
		/// <param name="values">A list of parameter values.</param>
		/// <param name="routeDirection">The route direction.</param>
		// Token: 0x0600008B RID: 139 RVA: 0x00003D34 File Offset: 0x00001F34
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
			if (!values.TryGetValue(parameterName, out obj) || obj == null)
			{
				return false;
			}
			if (obj is DateTime)
			{
				return true;
			}
			string text = Convert.ToString(obj, CultureInfo.InvariantCulture);
			DateTime dateTime;
			return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime);
		}
	}
}
