using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;

namespace System.Web.Http.Routing.Constraints
{
	/// <summary>Constraints a route parameter to be an integer within a given range of values.</summary>
	// Token: 0x02000098 RID: 152
	public class RangeRouteConstraint : IHttpRouteConstraint
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Routing.Constraints.RangeRouteConstraint" /> class.</summary>
		/// <param name="min">The minimum value.</param>
		/// <param name="max">The maximum value.</param>
		// Token: 0x060003A9 RID: 937 RVA: 0x0000B64F File Offset: 0x0000984F
		public RangeRouteConstraint(long min, long max)
		{
			this.Min = min;
			this.Max = max;
		}

		/// <summary>Gets the minimum value of the route parameter.</summary>
		/// <returns>The minimum value of the route parameter.</returns>
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0000B665 File Offset: 0x00009865
		// (set) Token: 0x060003AB RID: 939 RVA: 0x0000B66D File Offset: 0x0000986D
		public long Min { get; private set; }

		/// <summary>Gets the maximum value of the route parameter.</summary>
		/// <returns>The maximum value of the route parameter.</returns>
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060003AC RID: 940 RVA: 0x0000B676 File Offset: 0x00009876
		// (set) Token: 0x060003AD RID: 941 RVA: 0x0000B67E File Offset: 0x0000987E
		public long Max { get; private set; }

		/// <summary>Determines whether this instance equals a specified route.</summary>
		/// <returns>true if this instance equals a specified route; otherwise, false.</returns>
		/// <param name="request">The request.</param>
		/// <param name="route">The route to compare.</param>
		/// <param name="parameterName">The name of the parameter.</param>
		/// <param name="values">A list of parameter values.</param>
		/// <param name="routeDirection">The route direction.</param>
		// Token: 0x060003AE RID: 942 RVA: 0x0000B688 File Offset: 0x00009888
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
			if (values.TryGetValue(parameterName, out obj) && obj != null)
			{
				long num;
				if (obj is long)
				{
					num = (long)obj;
					return num >= this.Min && num <= this.Max;
				}
				string text = Convert.ToString(obj, CultureInfo.InvariantCulture);
				if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
				{
					return num >= this.Min && num <= this.Max;
				}
			}
			return false;
		}
	}
}
