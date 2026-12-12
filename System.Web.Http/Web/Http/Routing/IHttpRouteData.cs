using System;
using System.Collections.Generic;

namespace System.Web.Http.Routing
{
	/// <summary>Provides information about a route.</summary>
	// Token: 0x02000081 RID: 129
	public interface IHttpRouteData
	{
		/// <summary>Gets the object that represents the route.</summary>
		/// <returns>The object that represents the route.</returns>
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000360 RID: 864
		IHttpRoute Route { get; }

		/// <summary>Gets a collection of URL parameter values and default values for the route.</summary>
		/// <returns>The values that are parsed from the URL and from default values.</returns>
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000361 RID: 865
		IDictionary<string, object> Values { get; }
	}
}
