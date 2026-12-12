using System;
using System.ComponentModel;
using NLog.Conditions;
using NLog.Config;

namespace NLog.Targets
{
	/// <summary>
	/// The row-highlighting condition.
	/// </summary>
	// Token: 0x0200014F RID: 335
	[NLogConfigurationItem]
	public class ConsoleRowHighlightingRule
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.ConsoleRowHighlightingRule" /> class.
		/// </summary>
		// Token: 0x06000BF1 RID: 3057 RVA: 0x0001BE36 File Offset: 0x0001A036
		public ConsoleRowHighlightingRule()
			: this(null, ConsoleOutputColor.NoChange, ConsoleOutputColor.NoChange)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.ConsoleRowHighlightingRule" /> class.
		/// </summary>
		/// <param name="condition">The condition.</param>
		/// <param name="foregroundColor">Color of the foreground.</param>
		/// <param name="backgroundColor">Color of the background.</param>
		// Token: 0x06000BF2 RID: 3058 RVA: 0x0001BE43 File Offset: 0x0001A043
		public ConsoleRowHighlightingRule(ConditionExpression condition, ConsoleOutputColor foregroundColor, ConsoleOutputColor backgroundColor)
		{
			this.Condition = condition;
			this.ForegroundColor = foregroundColor;
			this.BackgroundColor = backgroundColor;
		}

		/// <summary>
		/// Gets the default highlighting rule. Doesn't change the color.
		/// </summary>
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x0001BE60 File Offset: 0x0001A060
		// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x0001BE67 File Offset: 0x0001A067
		public static ConsoleRowHighlightingRule Default { get; private set; } = new ConsoleRowHighlightingRule(null, ConsoleOutputColor.NoChange, ConsoleOutputColor.NoChange);

		/// <summary>
		/// Gets or sets the condition that must be met in order to set the specified foreground and background color.
		/// </summary>
		/// <docgen category="Rule Matching Options" order="10" />
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x0001BE6F File Offset: 0x0001A06F
		// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x0001BE77 File Offset: 0x0001A077
		[RequiredParameter]
		public ConditionExpression Condition { get; set; }

		/// <summary>
		/// Gets or sets the foreground color.
		/// </summary>
		/// <docgen category="Formatting Options" order="10" />
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x0001BE80 File Offset: 0x0001A080
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x0001BE88 File Offset: 0x0001A088
		[DefaultValue("NoChange")]
		public ConsoleOutputColor ForegroundColor { get; set; }

		/// <summary>
		/// Gets or sets the background color.
		/// </summary>
		/// <docgen category="Formatting Options" order="10" />
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x0001BE91 File Offset: 0x0001A091
		// (set) Token: 0x06000BFA RID: 3066 RVA: 0x0001BE99 File Offset: 0x0001A099
		[DefaultValue("NoChange")]
		public ConsoleOutputColor BackgroundColor { get; set; }

		/// <summary>
		/// Checks whether the specified log event matches the condition (if any).
		/// </summary>
		/// <param name="logEvent">
		/// Log event.
		/// </param>
		/// <returns>
		/// A value of <see langword="true" /> if the condition is not defined or 
		/// if it matches, <see langword="false" /> otherwise.
		/// </returns>
		// Token: 0x06000BFB RID: 3067 RVA: 0x0001BEA4 File Offset: 0x0001A0A4
		public bool CheckCondition(LogEventInfo logEvent)
		{
			return this.Condition == null || true.Equals(this.Condition.Evaluate(logEvent));
		}
	}
}
