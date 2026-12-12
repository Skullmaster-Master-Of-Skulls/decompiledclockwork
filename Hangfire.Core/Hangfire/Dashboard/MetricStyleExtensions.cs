using System;

namespace Hangfire.Dashboard
{
	// Token: 0x020000CD RID: 205
	internal static class MetricStyleExtensions
	{
		// Token: 0x0600056A RID: 1386 RVA: 0x0000ED48 File Offset: 0x0000CF48
		public static string ToClassName(this MetricStyle style)
		{
			switch (style)
			{
			case MetricStyle.Default:
				return "metric-default";
			case MetricStyle.Info:
				return "metric-info";
			case MetricStyle.Success:
				return "metric-success";
			case MetricStyle.Warning:
				return "metric-warning";
			case MetricStyle.Danger:
				return "metric-danger";
			default:
				return "metric-null";
			}
		}
	}
}
