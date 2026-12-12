using System;

namespace Spire.Xls
{
	/// <summary>
	/// Specifies existing built-in styles for Excel 2007.
	/// </summary>
	// Token: 0x020000F1 RID: 241
	public enum BuiltInStyles
	{
		/// <summary>
		/// Indicates Normal style.
		/// </summary>
		// Token: 0x0400097D RID: 2429
		Normal,
		/// <summary>
		/// Indicates Comma style.
		/// </summary>
		// Token: 0x0400097E RID: 2430
		Comma = 3,
		/// <summary>
		/// Indicates Currency style.
		/// </summary>
		// Token: 0x0400097F RID: 2431
		Currency,
		/// <summary>
		/// Indicates Percent style.
		/// </summary>
		// Token: 0x04000980 RID: 2432
		Percent,
		/// <summary>
		/// Indicates Comma[0] style.
		/// </summary>
		// Token: 0x04000981 RID: 2433
		Comma0,
		/// <summary>
		/// Indicates Currency[0] style.
		/// </summary>
		// Token: 0x04000982 RID: 2434
		Currency0,
		/// <summary>
		/// Indicates Note style.
		/// </summary>
		// Token: 0x04000983 RID: 2435
		Note = 10,
		/// <summary>
		/// Indicates Warning Text style.
		/// </summary>
		// Token: 0x04000984 RID: 2436
		WarningText,
		/// <summary>
		/// Indicates Title style.
		/// </summary>
		// Token: 0x04000985 RID: 2437
		Title = 15,
		/// <summary>
		/// Indicates Heading 1 style.
		/// </summary>
		// Token: 0x04000986 RID: 2438
		Heading1,
		/// <summary>
		/// Indicates Heading 2 style.
		/// </summary>
		// Token: 0x04000987 RID: 2439
		Heading2,
		/// <summary>
		/// Indicates Heading 3 style.
		/// </summary>
		// Token: 0x04000988 RID: 2440
		Heading3,
		/// <summary>
		/// Indicates Heading 4 style.
		/// </summary>
		// Token: 0x04000989 RID: 2441
		Heading4,
		/// <summary>
		/// Indicates Input style.
		/// </summary>
		// Token: 0x0400098A RID: 2442
		Input,
		/// <summary>
		/// Indicates Output style.
		/// </summary>
		// Token: 0x0400098B RID: 2443
		Output,
		/// <summary>
		/// Indicates Calculation style.
		/// </summary>
		// Token: 0x0400098C RID: 2444
		Calculation,
		/// <summary>
		/// Indicates Check Cell style.
		/// </summary>
		// Token: 0x0400098D RID: 2445
		CheckCell,
		/// <summary>
		/// Indicates Linked Cell style.
		/// </summary>
		// Token: 0x0400098E RID: 2446
		LinkedCell,
		/// <summary>
		/// Indicates Total style.
		/// </summary>
		// Token: 0x0400098F RID: 2447
		Total,
		/// <summary>
		/// Indicates Good style.
		/// </summary>
		// Token: 0x04000990 RID: 2448
		Good,
		/// <summary>
		/// Indicates Bad style.
		/// </summary>
		// Token: 0x04000991 RID: 2449
		Bad,
		/// <summary>
		/// Indicates Neutral style.
		/// </summary>
		// Token: 0x04000992 RID: 2450
		Neutral,
		/// <summary>
		/// Indicates Accent1 style.
		/// </summary>
		// Token: 0x04000993 RID: 2451
		Accent1,
		/// <summary>
		/// Indicates 20% - Accent1 style.
		/// </summary>
		// Token: 0x04000994 RID: 2452
		Accent1_20,
		/// <summary>
		/// Indicates 40% - Accent1 style.
		/// </summary>
		// Token: 0x04000995 RID: 2453
		Accent1_40,
		/// <summary>
		/// Indicates 60% - Accent1 style.
		/// </summary>
		// Token: 0x04000996 RID: 2454
		Accent1_60,
		/// <summary>
		/// Indicates Accent2 style.
		/// </summary>
		// Token: 0x04000997 RID: 2455
		Accent2,
		/// <summary>
		/// Indicates 20% - Accent2 style.
		/// </summary>
		// Token: 0x04000998 RID: 2456
		Accent2_20,
		/// <summary>
		/// Indicates 40% - Accent2 style.
		/// </summary>
		// Token: 0x04000999 RID: 2457
		Accent2_40,
		/// <summary>
		/// Indicates 60% - Accent2 style.
		/// </summary>
		// Token: 0x0400099A RID: 2458
		Accent2_60,
		/// <summary>
		/// Indicates Accent3 style.
		/// </summary>
		// Token: 0x0400099B RID: 2459
		Accent3,
		/// <summary>
		/// Indicates 20% - Accent3 style.
		/// </summary>
		// Token: 0x0400099C RID: 2460
		Accent3_20,
		/// <summary>
		/// Indicates 40% - Accent3 style.
		/// </summary>
		// Token: 0x0400099D RID: 2461
		Accent3_40,
		/// <summary>
		/// Indicates 60% - Accent3 style.
		/// </summary>
		// Token: 0x0400099E RID: 2462
		Accent3_60,
		/// <summary>
		/// Indicates Accent4 style.
		/// </summary>
		// Token: 0x0400099F RID: 2463
		Accent4,
		/// <summary>
		/// Indicates 20% - Accent4 style.
		/// </summary>
		// Token: 0x040009A0 RID: 2464
		Accent4_20,
		/// <summary>
		/// Indicates 40% - Accent4 style.
		/// </summary>
		// Token: 0x040009A1 RID: 2465
		Accent4_40,
		/// <summary>
		/// Indicates 60% - Accent4 style.
		/// </summary>
		// Token: 0x040009A2 RID: 2466
		Accent4_60,
		/// <summary>
		/// Indicates Accent5 style.
		/// </summary>
		// Token: 0x040009A3 RID: 2467
		Accent5,
		/// <summary>
		/// Indicates 20% - Accent5 style.
		/// </summary>
		// Token: 0x040009A4 RID: 2468
		Accent5_20,
		/// <summary>
		/// Indicates 40% - Accent5 style.
		/// </summary>
		// Token: 0x040009A5 RID: 2469
		Accent5_40,
		/// <summary>
		/// Indicates 60% - Accent5 style.
		/// </summary>
		// Token: 0x040009A6 RID: 2470
		Accent5_60,
		/// <summary>
		/// Indicates Accent6 style.
		/// </summary>
		// Token: 0x040009A7 RID: 2471
		Accent6,
		/// <summary>
		/// Indicates 20% - Accent6 style.
		/// </summary>
		// Token: 0x040009A8 RID: 2472
		Accent6_20,
		/// <summary>
		/// Indicates 40% - Accent6 style.
		/// </summary>
		// Token: 0x040009A9 RID: 2473
		Accent6_40,
		/// <summary>
		/// Indicates 60% - Accent6 style.
		/// </summary>
		// Token: 0x040009AA RID: 2474
		Accent6_60,
		/// <summary>
		/// Indicates Explanatory Text style.
		/// </summary>
		// Token: 0x040009AB RID: 2475
		ExplanatoryText
	}
}
