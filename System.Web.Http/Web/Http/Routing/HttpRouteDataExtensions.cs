using System;
using System.Collections.Generic;

namespace System.Web.Http.Routing
{
	/// <summary>Removes all optional parameters that do not have a value from the route data.</summary>
	// Token: 0x02000084 RID: 132
	public static class HttpRouteDataExtensions
	{
		/// <summary>Removes all optional parameters that do not have a value from the route data.</summary>
		/// <param name="routeData">The route data, to be mutated in-place.</param>
		// Token: 0x0600036F RID: 879 RVA: 0x0000AB78 File Offset: 0x00008D78
		public static void RemoveOptionalRoutingParameters(this IHttpRouteData routeData)
		{
			HttpRouteDataExtensions.RemoveOptionalRoutingParameters(routeData.Values);
			IEnumerable<IHttpRouteData> subRoutes = routeData.GetSubRoutes();
			if (subRoutes != null)
			{
				foreach (IHttpRouteData httpRouteData in subRoutes)
				{
					httpRouteData.RemoveOptionalRoutingParameters();
				}
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000ABD4 File Offset: 0x00008DD4
		private static void RemoveOptionalRoutingParameters(IDictionary<string, object> routeValueDictionary)
		{
			int count = routeValueDictionary.Count;
			int num = 0;
			string[] array = new string[count];
			foreach (KeyValuePair<string, object> keyValuePair in routeValueDictionary)
			{
				if (keyValuePair.Value == RouteParameter.Optional)
				{
					array[num] = keyValuePair.Key;
					num++;
				}
			}
			for (int i = 0; i < num; i++)
			{
				string text = array[i];
				routeValueDictionary.Remove(text);
			}
		}

		/// <summary>If a route is really a union of other routes, return the set of sub routes.</summary>
		/// <returns>Returns the set of sub routes contained within this route.</returns>
		/// <param name="routeData">A union route data.</param>
		// Token: 0x06000371 RID: 881 RVA: 0x0000AC68 File Offset: 0x00008E68
		public static IEnumerable<IHttpRouteData> GetSubRoutes(this IHttpRouteData routeData)
		{
			IHttpRouteData[] array = null;
			if (routeData.Values.TryGetValue<IHttpRouteData[]>("MS_SubRoutes", out array))
			{
				return array;
			}
			return null;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000AC90 File Offset: 0x00008E90
		internal static CandidateAction[] GetDirectRouteCandidates(this IHttpRouteData routeData)
		{
			IEnumerable<IHttpRouteData> subRoutes = routeData.GetSubRoutes();
			if (subRoutes != null)
			{
				List<CandidateAction> list = new List<CandidateAction>();
				foreach (IHttpRouteData httpRouteData in subRoutes)
				{
					CandidateAction[] directRouteCandidates = httpRouteData.Route.GetDirectRouteCandidates();
					if (directRouteCandidates != null)
					{
						list.AddRange(directRouteCandidates);
					}
				}
				return list.ToArray();
			}
			if (routeData.Route == null)
			{
				return null;
			}
			return routeData.Route.GetDirectRouteCandidates();
		}
	}
}
