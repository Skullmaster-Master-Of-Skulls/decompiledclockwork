using System;
using System.ComponentModel;
using NLog.Config;

namespace NLog.Filters
{
	/// <summary>
	/// Matches when the calculated layout is NOT equal to the specified substring.
	/// This filter is deprecated in favor of <c>&lt;when /&gt;</c> which is based on <a href="conditions.html">conditions</a>.
	/// </summary>
	// Token: 0x02000064 RID: 100
	[Filter("whenNotEqual")]
	public class WhenNotEqualFilter : LayoutBasedFilter
	{
		/// <summary>
		/// Gets or sets a string to compare the layout to.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600023B RID: 571 RVA: 0x00008843 File Offset: 0x00006A43
		// (set) Token: 0x0600023C RID: 572 RVA: 0x0000884B File Offset: 0x00006A4B
		[RequiredParameter]
		public string CompareTo { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to ignore case when comparing strings.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600023D RID: 573 RVA: 0x00008854 File Offset: 0x00006A54
		// (set) Token: 0x0600023E RID: 574 RVA: 0x0000885C File Offset: 0x00006A5C
		[DefaultValue(false)]
		public bool IgnoreCase { get; set; }

		/// <summary>
		/// Checks whether log event should be logged or not.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		/// <returns>
		/// <see cref="F:NLog.Filters.FilterResult.Ignore" /> - if the log event should be ignored<br />
		/// <see cref="F:NLog.Filters.FilterResult.Neutral" /> - if the filter doesn't want to decide<br />
		/// <see cref="F:NLog.Filters.FilterResult.Log" /> - if the log event should be logged<br />
		/// .</returns>
		// Token: 0x0600023F RID: 575 RVA: 0x00008868 File Offset: 0x00006A68
		protected override FilterResult Check(LogEventInfo logEvent)
		{
			StringComparison stringComparison = (this.IgnoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
			if (!base.Layout.Render(logEvent).Equals(this.CompareTo, stringComparison))
			{
				return base.Action;
			}
			return FilterResult.Neutral;
		}
	}
}
