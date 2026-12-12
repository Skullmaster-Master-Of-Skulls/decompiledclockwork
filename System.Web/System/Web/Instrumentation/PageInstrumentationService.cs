using System;
using System.Collections.Generic;

namespace System.Web.Instrumentation
{
	/// <summary>Provides information about page execution listeners and instrumentation.</summary>
	// Token: 0x020001B1 RID: 433
	public sealed class PageInstrumentationService
	{
		/// <summary>Gets or sets a value that indicates whether instrumentation is active for the entire application.</summary>
		/// <returns>
		///     <see langword="true" /> to indicate that instrumentation is active for the entire application; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001669 RID: 5737 RVA: 0x000473F9 File Offset: 0x000455F9
		// (set) Token: 0x0600166A RID: 5738 RVA: 0x00047400 File Offset: 0x00045600
		public static bool IsEnabled { get; set; }

		/// <summary>Gets a list of listeners that are subscribed to the page execution process.</summary>
		/// <returns>The list of listeners that are subscribed to the page execution process.</returns>
		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x0600166B RID: 5739 RVA: 0x00047408 File Offset: 0x00045608
		public IList<PageExecutionListener> ExecutionListeners
		{
			get
			{
				return this._executionListeners;
			}
		}

		// Token: 0x040016A2 RID: 5794
		private IList<PageExecutionListener> _executionListeners = new List<PageExecutionListener>();
	}
}
