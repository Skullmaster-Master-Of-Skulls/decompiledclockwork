using System;

namespace Hangfire.Dashboard
{
	// Token: 0x020000CB RID: 203
	public class Metric
	{
		// Token: 0x0600055F RID: 1375 RVA: 0x0000ECBC File Offset: 0x0000CEBC
		public Metric(string value)
		{
			this.Value = value;
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0000ECCC File Offset: 0x0000CECC
		public Metric(long value)
		{
			this.Value = value.ToString("N0");
			this.IntValue = value;
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x0000ECF0 File Offset: 0x0000CEF0
		public string Value { get; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x0000ECF8 File Offset: 0x0000CEF8
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x0000ED00 File Offset: 0x0000CF00
		public long IntValue { get; set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0000ED0C File Offset: 0x0000CF0C
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x0000ED14 File Offset: 0x0000CF14
		public MetricStyle Style { get; set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0000ED20 File Offset: 0x0000CF20
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x0000ED28 File Offset: 0x0000CF28
		public bool Highlighted { get; set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0000ED34 File Offset: 0x0000CF34
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x0000ED3C File Offset: 0x0000CF3C
		public string Title { get; set; }
	}
}
