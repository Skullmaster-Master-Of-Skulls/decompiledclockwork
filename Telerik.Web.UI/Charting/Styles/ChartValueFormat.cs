using System;

namespace Telerik.Charting.Styles
{
	// Token: 0x02001763 RID: 5987
	public enum ChartValueFormat
	{
		/// <summary>
		/// Specifies that no default format string is specified. Uses CustomFormat if is .
		/// </summary>
		// Token: 0x04004332 RID: 17202
		None,
		/// <summary>
		/// Default format string is set to currency : "C". 
		/// </summary>
		// Token: 0x04004333 RID: 17203
		Currency,
		/// <summary>
		/// Default format string is set to scientific : "E".
		/// </summary>
		// Token: 0x04004334 RID: 17204
		Scientific,
		/// <summary>
		/// Default format string is set to general : "G".
		/// </summary>
		// Token: 0x04004335 RID: 17205
		General,
		/// <summary>
		/// Default format string is set to number : "N".
		/// </summary>
		// Token: 0x04004336 RID: 17206
		Number,
		/// <summary>
		/// Default format string is set to percent : "P".
		/// </summary>
		// Token: 0x04004337 RID: 17207
		Percent,
		/// <summary>
		/// Converts to short date using ShortDatePattern set in CurrentCulture. Uses CustomFormat if is set.
		/// </summary>
		// Token: 0x04004338 RID: 17208
		ShortDate,
		/// <summary>
		/// Converts to short time using ShortTimePattern set in CurrentCulture. Uses CustomFormat if is set.
		/// </summary>
		// Token: 0x04004339 RID: 17209
		ShortTime,
		/// <summary>
		/// Converts to long date using LongDatePattern set in CurrentCulture. Uses CustomFormat if is set.
		/// </summary>
		// Token: 0x0400433A RID: 17210
		LongDate,
		/// <summary>		
		/// Converts to long time using LongTimePattern set in CurrentCulture. Uses CustomFormat if is set.
		/// </summary>
		// Token: 0x0400433B RID: 17211
		LongTime
	}
}
