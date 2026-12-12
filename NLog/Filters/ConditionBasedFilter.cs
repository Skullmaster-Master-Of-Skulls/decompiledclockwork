using System;
using NLog.Conditions;
using NLog.Config;

namespace NLog.Filters
{
	/// <summary>
	/// Matches when the specified condition is met.
	/// </summary>
	/// <remarks>
	/// Conditions are expressed using a simple language 
	/// described <a href="conditions.html">here</a>.
	/// </remarks>
	// Token: 0x0200005D RID: 93
	[Filter("when")]
	public class ConditionBasedFilter : Filter
	{
		/// <summary>
		/// Gets or sets the condition expression.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600021F RID: 543 RVA: 0x00008689 File Offset: 0x00006889
		// (set) Token: 0x06000220 RID: 544 RVA: 0x00008691 File Offset: 0x00006891
		[RequiredParameter]
		public ConditionExpression Condition { get; set; }

		/// <summary>
		/// Checks whether log event should be logged or not.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		/// <returns>
		/// <see cref="F:NLog.Filters.FilterResult.Ignore" /> - if the log event should be ignored<br />
		/// <see cref="F:NLog.Filters.FilterResult.Neutral" /> - if the filter doesn't want to decide<br />
		/// <see cref="F:NLog.Filters.FilterResult.Log" /> - if the log event should be logged<br />
		/// .</returns>
		// Token: 0x06000221 RID: 545 RVA: 0x0000869C File Offset: 0x0000689C
		protected override FilterResult Check(LogEventInfo logEvent)
		{
			object obj = this.Condition.Evaluate(logEvent);
			if (ConditionBasedFilter.boxedTrue.Equals(obj))
			{
				return base.Action;
			}
			return FilterResult.Neutral;
		}

		// Token: 0x040000BC RID: 188
		private static readonly object boxedTrue = true;
	}
}
