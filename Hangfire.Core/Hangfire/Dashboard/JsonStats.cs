using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace Hangfire.Dashboard
{
	// Token: 0x020000C5 RID: 197
	internal class JsonStats : IDashboardDispatcher
	{
		// Token: 0x06000527 RID: 1319 RVA: 0x0000E53C File Offset: 0x0000C73C
		public async Task Dispatch(DashboardContext context)
		{
			JsonStats.<>c__DisplayClass0_0 CS$<>8__locals1 = new JsonStats.<>c__DisplayClass0_0();
			JsonStats.<>c__DisplayClass0_0 CS$<>8__locals2 = CS$<>8__locals1;
			IList<string> requestedMetrics = CS$<>8__locals2.requestedMetrics;
			CS$<>8__locals2.requestedMetrics = await context.Request.GetFormValuesAsync("metrics[]");
			CS$<>8__locals2 = null;
			JsonStats.StubPage stubPage = new JsonStats.StubPage();
			stubPage.Assign(context);
			IEnumerable<DashboardMetric> enumerable = from x in DashboardMetrics.GetMetrics()
				where CS$<>8__locals1.requestedMetrics.Contains(x.Name)
				select x;
			Dictionary<string, Metric> dictionary = new Dictionary<string, Metric>();
			foreach (DashboardMetric dashboardMetric in enumerable)
			{
				Metric metric = dashboardMetric.Func(stubPage);
				dictionary.Add(dashboardMetric.Name, metric);
			}
			string text = JsonConvert.SerializeObject(dictionary, new JsonSerializerSettings
			{
				ContractResolver = new CamelCasePropertyNamesContractResolver(),
				Converters = new JsonConverter[]
				{
					new StringEnumConverter
					{
						CamelCaseText = true
					}
				}
			});
			context.Response.ContentType = "application/json";
			await context.Response.WriteAsync(text);
		}

		// Token: 0x020001BE RID: 446
		private class StubPage : RazorPage
		{
			// Token: 0x06000C06 RID: 3078 RVA: 0x00024D8C File Offset: 0x00022F8C
			public override void Execute()
			{
			}
		}
	}
}
