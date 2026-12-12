using System;
using System.ComponentModel;

namespace Telerik.Web.UI.Scheduler
{
	/// <summary>
	/// Represents the paper size used when exporting to PDF.
	/// </summary>
	// Token: 0x02000EDC RID: 3804
	public enum SchedulerPaperSize
	{
		// Token: 0x040028E2 RID: 10466
		[Description("8.5 x 11 in")]
		Letter,
		// Token: 0x040028E3 RID: 10467
		[Description("8.5 x 14 in")]
		Legal,
		// Token: 0x040028E4 RID: 10468
		[Description("7.25 x 10.5 in")]
		Executive,
		// Token: 0x040028E5 RID: 10469
		[Description("594 x 841 mm")]
		A1,
		// Token: 0x040028E6 RID: 10470
		[Description("420 x 594 mm")]
		A2,
		// Token: 0x040028E7 RID: 10471
		[Description("297 x 420 mm")]
		A3,
		// Token: 0x040028E8 RID: 10472
		[Description("210 x 297 mm")]
		A4,
		// Token: 0x040028E9 RID: 10473
		[Description("148 x 210 mm")]
		A5,
		// Token: 0x040028EA RID: 10474
		[Description("182 x 257 mm")]
		JIS_B5,
		// Token: 0x040028EB RID: 10475
		[Description("8.5 x 13 in")]
		US_Folio,
		// Token: 0x040028EC RID: 10476
		[Description("4.12 x 9.5 in")]
		No_10_Envelope,
		// Token: 0x040028ED RID: 10477
		[Description("110 x 220 mm")]
		DL_Envelope,
		// Token: 0x040028EE RID: 10478
		[Description("162 x 229 mm")]
		C5_Envelope,
		// Token: 0x040028EF RID: 10479
		[Description("114 x 162 mm")]
		C6_Envelope,
		// Token: 0x040028F0 RID: 10480
		[Description("176 x 250 mm")]
		ISO_B5,
		// Token: 0x040028F1 RID: 10481
		[Description("3.87 x 7.5 in")]
		Monarch_Envelope,
		// Token: 0x040028F2 RID: 10482
		[Description("105 x 148 mm")]
		A6,
		// Token: 0x040028F3 RID: 10483
		[Description("8.5 x 13.5 in")]
		Oficio
	}
}
