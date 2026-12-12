using System;

namespace System.Web.Management
{
	/// <summary>Defines those health-monitoring events raised at a periodic interval.</summary>
	// Token: 0x0200018D RID: 397
	public class WebHeartbeatEvent : WebManagementEvent
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebHeartbeatEvent" /> class with the given message and event code.</summary>
		/// <param name="message">The description of the event.</param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		// Token: 0x06001561 RID: 5473 RVA: 0x00041EFC File Offset: 0x000400FC
		protected internal WebHeartbeatEvent(string message, int eventCode)
			: base(message, null, eventCode)
		{
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x00041F07 File Offset: 0x00040107
		internal WebHeartbeatEvent()
		{
		}

		/// <summary>Provides key information about the running process.</summary>
		/// <returns>The <see cref="T:System.Web.Management.WebProcessStatistics" /> for the running process.</returns>
		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001563 RID: 5475 RVA: 0x00041F0F File Offset: 0x0004010F
		public WebProcessStatistics ProcessStatistics
		{
			get
			{
				return WebHeartbeatEvent.s_procStats;
			}
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x00041F18 File Offset: 0x00040118
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_process_statistics"));
			formatter.IndentationLevel++;
			WebHeartbeatEvent.s_procStats.FormatToString(formatter);
			formatter.IndentationLevel--;
		}

		// Token: 0x0400163E RID: 5694
		private static WebProcessStatistics s_procStats = new WebProcessStatistics();
	}
}
