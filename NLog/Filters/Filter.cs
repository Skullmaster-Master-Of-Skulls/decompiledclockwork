using System;
using NLog.Config;

namespace NLog.Filters
{
	/// <summary>
	/// An abstract filter class. Provides a way to eliminate log messages
	/// based on properties other than logger name and log level.
	/// </summary>
	// Token: 0x0200005C RID: 92
	[NLogConfigurationItem]
	public abstract class Filter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Filters.Filter" /> class.
		/// </summary>
		// Token: 0x0600021A RID: 538 RVA: 0x00008660 File Offset: 0x00006860
		protected Filter()
		{
			this.Action = FilterResult.Neutral;
		}

		/// <summary>
		/// Gets or sets the action to be taken when filter matches.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000866F File Offset: 0x0000686F
		// (set) Token: 0x0600021C RID: 540 RVA: 0x00008677 File Offset: 0x00006877
		[RequiredParameter]
		public FilterResult Action { get; set; }

		/// <summary>
		/// Gets the result of evaluating filter against given log event.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <returns>Filter result.</returns>
		// Token: 0x0600021D RID: 541 RVA: 0x00008680 File Offset: 0x00006880
		internal FilterResult GetFilterResult(LogEventInfo logEvent)
		{
			return this.Check(logEvent);
		}

		/// <summary>
		/// Checks whether log event should be logged or not.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		/// <returns>
		/// <see cref="F:NLog.Filters.FilterResult.Ignore" /> - if the log event should be ignored<br />
		/// <see cref="F:NLog.Filters.FilterResult.Neutral" /> - if the filter doesn't want to decide<br />
		/// <see cref="F:NLog.Filters.FilterResult.Log" /> - if the log event should be logged<br />
		/// .</returns>
		// Token: 0x0600021E RID: 542
		protected abstract FilterResult Check(LogEventInfo logEvent);
	}
}
