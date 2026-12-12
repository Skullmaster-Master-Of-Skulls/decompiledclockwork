using System;
using System.ComponentModel;
using NLog.Config;

namespace NLog.Filters
{
	/// <summary>
	/// Matches when the calculated layout contains the specified substring. 
	/// This filter is deprecated in favor of <c>&lt;when /&gt;</c> which is based on <a href="conditions.html">conditions</a>.
	/// </summary>
	// Token: 0x02000061 RID: 97
	[Filter("whenContains")]
	public class WhenContainsFilter : LayoutBasedFilter
	{
		/// <summary>
		/// Gets or sets a value indicating whether to ignore case when comparing strings.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000228 RID: 552 RVA: 0x00008702 File Offset: 0x00006902
		// (set) Token: 0x06000229 RID: 553 RVA: 0x0000870A File Offset: 0x0000690A
		[DefaultValue(false)]
		public bool IgnoreCase { get; set; }

		/// <summary>
		/// Gets or sets the substring to be matched.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600022A RID: 554 RVA: 0x00008713 File Offset: 0x00006913
		// (set) Token: 0x0600022B RID: 555 RVA: 0x0000871B File Offset: 0x0000691B
		[RequiredParameter]
		public string Substring { get; set; }

		/// <summary>
		/// Checks whether log event should be logged or not.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		/// <returns>
		/// <see cref="F:NLog.Filters.FilterResult.Ignore" /> - if the log event should be ignored<br />
		/// <see cref="F:NLog.Filters.FilterResult.Neutral" /> - if the filter doesn't want to decide<br />
		/// <see cref="F:NLog.Filters.FilterResult.Log" /> - if the log event should be logged<br />
		/// .</returns>
		// Token: 0x0600022C RID: 556 RVA: 0x00008724 File Offset: 0x00006924
		protected override FilterResult Check(LogEventInfo logEvent)
		{
			StringComparison stringComparison = (this.IgnoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
			if (base.Layout.Render(logEvent).IndexOf(this.Substring, stringComparison) >= 0)
			{
				return base.Action;
			}
			return FilterResult.Neutral;
		}
	}
}
