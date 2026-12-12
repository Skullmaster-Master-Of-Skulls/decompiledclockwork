using System;
using System.Globalization;
using System.Web.Routing;

namespace System.Web.ModelBinding
{
	/// <summary>Represents a value provider for route data.</summary>
	// Token: 0x02000684 RID: 1668
	public sealed class RouteDataValueProvider : DictionaryValueProvider<object>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.RouteDataValueProvider" /> class.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		// Token: 0x060050EA RID: 20714 RVA: 0x00116D73 File Offset: 0x00114F73
		public RouteDataValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
			: base(RouteDataValueProvider.GetRouteValues(modelBindingExecutionContext), CultureInfo.InvariantCulture)
		{
		}

		// Token: 0x060050EB RID: 20715 RVA: 0x00116D88 File Offset: 0x00114F88
		private static RouteValueDictionary GetRouteValues(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			RouteData service = modelBindingExecutionContext.GetService<RouteData>();
			if (service != null)
			{
				return service.Values;
			}
			return new RouteValueDictionary();
		}
	}
}
