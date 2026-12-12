using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;

namespace System.Web.Http.Routing.Constraints
{
	/// <summary>Constrains a route parameter to represent only 32-bit floating-point values.</summary>
	// Token: 0x0200008F RID: 143
	public class FloatRouteConstraint : IHttpRouteConstraint
	{
		// Token: 0x06000388 RID: 904 RVA: 0x0000B0E8 File Offset: 0x000092E8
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
			if (obj is float)
			{
				return true;
			}
			string text = Convert.ToString(obj, CultureInfo.InvariantCulture);
			float num;
			return float.TryParse(text, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out num);
		}
	}
}
