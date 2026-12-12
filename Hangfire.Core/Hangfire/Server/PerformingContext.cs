using System;

namespace Hangfire.Server
{
	/// <summary>
	/// Provides the context for the <see cref="M:Hangfire.Server.IServerFilter.OnPerforming(Hangfire.Server.PerformingContext)" />
	/// method of the <see cref="T:Hangfire.Server.IServerFilter" /> interface.
	/// </summary>
	// Token: 0x0200008A RID: 138
	public class PerformingContext : PerformContext
	{
		// Token: 0x06000424 RID: 1060 RVA: 0x0000A938 File Offset: 0x00008B38
		public PerformingContext(PerformContext context)
			: base(context)
		{
		}

		/// <summary>
		/// Gets or sets a value that indicates that this <see cref="T:Hangfire.Server.PerformingContext" />
		/// object was canceled.
		/// </summary>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0000A944 File Offset: 0x00008B44
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x0000A94C File Offset: 0x00008B4C
		public bool Canceled { get; set; }
	}
}
