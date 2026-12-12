using System;
using System.Globalization;

namespace System.Web.Mvc
{
	/// <summary>Represents a value provider for route data that is contained in an object that implements the <see cref="T:System.Collections.Generic.IDictionary`2" /> interface.</summary>
	// Token: 0x02000117 RID: 279
	public sealed class RouteDataValueProvider : DictionaryValueProvider<object>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.RouteDataValueProvider" /> class.</summary>
		/// <param name="controllerContext">An object that contain information about the HTTP request.</param>
		// Token: 0x0600075E RID: 1886 RVA: 0x00013D1F File Offset: 0x00011F1F
		public RouteDataValueProvider(ControllerContext controllerContext)
			: base(controllerContext.RouteData.Values, CultureInfo.InvariantCulture)
		{
		}
	}
}
