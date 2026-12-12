using System;
using NLog.Config;
using NLog.Layouts;

namespace NLog.Filters
{
	/// <summary>
	/// A base class for filters that are based on comparing a value to a layout.
	/// </summary>
	// Token: 0x02000060 RID: 96
	public abstract class LayoutBasedFilter : Filter
	{
		/// <summary>
		/// Gets or sets the layout to be used to filter log messages.
		/// </summary>
		/// <value>The layout.</value>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000226 RID: 550 RVA: 0x000086F1 File Offset: 0x000068F1
		// (set) Token: 0x06000227 RID: 551 RVA: 0x000086F9 File Offset: 0x000068F9
		[RequiredParameter]
		public Layout Layout { get; set; }
	}
}
