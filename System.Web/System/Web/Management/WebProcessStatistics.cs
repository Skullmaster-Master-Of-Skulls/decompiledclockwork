using System;
using System.Diagnostics;
using System.Globalization;
using System.Web.Hosting;

namespace System.Web.Management
{
	/// <summary>Provides information for assessing the health of a running process.</summary>
	// Token: 0x0200019C RID: 412
	public class WebProcessStatistics
	{
		// Token: 0x060015CD RID: 5581 RVA: 0x000431AC File Offset: 0x000413AC
		static WebProcessStatistics()
		{
			try
			{
				WebProcessStatistics.s_startTime = Process.GetCurrentProcess().StartTime;
			}
			catch
			{
				WebProcessStatistics.s_getCurrentProcFailed = true;
			}
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x00043214 File Offset: 0x00041414
		private void Update()
		{
			DateTime now = DateTime.Now;
			if (now - WebProcessStatistics.s_lastUpdated < WebProcessStatistics.TS_ONE_SECOND)
			{
				return;
			}
			object obj = WebProcessStatistics.s_lockObject;
			lock (obj)
			{
				if (!(now - WebProcessStatistics.s_lastUpdated < WebProcessStatistics.TS_ONE_SECOND))
				{
					if (!WebProcessStatistics.s_getCurrentProcFailed)
					{
						Process currentProcess = Process.GetCurrentProcess();
						WebProcessStatistics.s_threadCount = currentProcess.Threads.Count;
						WebProcessStatistics.s_workingSet = currentProcess.WorkingSet64;
						WebProcessStatistics.s_peakWorkingSet = currentProcess.PeakWorkingSet64;
					}
					WebProcessStatistics.s_managedHeapSize = GC.GetTotalMemory(false);
					WebProcessStatistics.s_appdomainCount = HostingEnvironment.AppDomainsCount;
					WebProcessStatistics.s_requestsExecuting = PerfCounters.GetGlobalCounter(GlobalPerfCounter.REQUESTS_CURRENT);
					WebProcessStatistics.s_requestsQueued = PerfCounters.GetGlobalCounter(GlobalPerfCounter.REQUESTS_QUEUED);
					WebProcessStatistics.s_requestsRejected = PerfCounters.GetGlobalCounter(GlobalPerfCounter.REQUESTS_REJECTED);
					WebProcessStatistics.s_lastUpdated = now;
				}
			}
		}

		/// <summary>Gets the time when the process started.</summary>
		/// <returns>The <see cref="T:System.DateTime" /> when the process started.</returns>
		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060015CF RID: 5583 RVA: 0x000432F4 File Offset: 0x000414F4
		public DateTime ProcessStartTime
		{
			get
			{
				this.Update();
				return WebProcessStatistics.s_startTime;
			}
		}

		/// <summary>Gets the total count of the process threads.</summary>
		/// <returns>The total count of the process threads.</returns>
		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x060015D0 RID: 5584 RVA: 0x00043301 File Offset: 0x00041501
		public int ThreadCount
		{
			get
			{
				this.Update();
				return WebProcessStatistics.s_threadCount;
			}
		}

		/// <summary>Gets the working set for the process.</summary>
		/// <returns>The working set for the process.</returns>
		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x060015D1 RID: 5585 RVA: 0x0004330E File Offset: 0x0004150E
		public long WorkingSet
		{
			get
			{
				this.Update();
				return WebProcessStatistics.s_workingSet;
			}
		}

		/// <summary>Gets the peak working set for the lifetime of the process to date.</summary>
		/// <returns>The peak working set of the process.</returns>
		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x060015D2 RID: 5586 RVA: 0x0004331B File Offset: 0x0004151B
		public long PeakWorkingSet
		{
			get
			{
				this.Update();
				return WebProcessStatistics.s_peakWorkingSet;
			}
		}

		/// <summary>Gets the size of the managed heap.</summary>
		/// <returns>The size of the managed heap.</returns>
		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x060015D3 RID: 5587 RVA: 0x00043328 File Offset: 0x00041528
		public long ManagedHeapSize
		{
			get
			{
				this.Update();
				return WebProcessStatistics.s_managedHeapSize;
			}
		}

		/// <summary>Gets the number of application domains in the process.</summary>
		/// <returns>The number of application domains.</returns>
		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x060015D4 RID: 5588 RVA: 0x00043335 File Offset: 0x00041535
		public int AppDomainCount
		{
			get
			{
				this.Update();
				return WebProcessStatistics.s_appdomainCount;
			}
		}

		/// <summary>Gets the number of requests currently executing.</summary>
		/// <returns>The number of requests that the process is currently executing.</returns>
		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x060015D5 RID: 5589 RVA: 0x00043342 File Offset: 0x00041542
		public int RequestsExecuting
		{
			get
			{
				this.Update();
				return WebProcessStatistics.s_requestsExecuting;
			}
		}

		/// <summary>Gets the number of requests waiting to be processed.</summary>
		/// <returns>The number of requests waiting to be processed.</returns>
		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x060015D6 RID: 5590 RVA: 0x0004334F File Offset: 0x0004154F
		public int RequestsQueued
		{
			get
			{
				this.Update();
				return WebProcessStatistics.s_requestsQueued;
			}
		}

		/// <summary>Gets the number of rejected requests.</summary>
		/// <returns>The number of rejected requests.</returns>
		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x060015D7 RID: 5591 RVA: 0x0004335C File Offset: 0x0004155C
		public int RequestsRejected
		{
			get
			{
				this.Update();
				return WebProcessStatistics.s_requestsRejected;
			}
		}

		/// <summary>Formats the process statistics.</summary>
		/// <param name="formatter">The <see cref="T:System.Web.Management.WebEventFormatter" /> that contains the tab and indentation settings used to format the Web health event information.</param>
		// Token: 0x060015D8 RID: 5592 RVA: 0x0004336C File Offset: 0x0004156C
		public virtual void FormatToString(WebEventFormatter formatter)
		{
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_process_start_time", this.ProcessStartTime.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_thread_count", this.ThreadCount.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_working_set", this.WorkingSet.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_peak_working_set", this.PeakWorkingSet.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_managed_heap_size", this.ManagedHeapSize.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_application_domain_count", this.AppDomainCount.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_requests_executing", this.RequestsExecuting.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_request_queued", this.RequestsQueued.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_request_rejected", this.RequestsRejected.ToString(CultureInfo.InstalledUICulture)));
		}

		// Token: 0x04001656 RID: 5718
		private static DateTime s_startTime = DateTime.MinValue;

		// Token: 0x04001657 RID: 5719
		private static DateTime s_lastUpdated = DateTime.MinValue;

		// Token: 0x04001658 RID: 5720
		private static int s_threadCount;

		// Token: 0x04001659 RID: 5721
		private static long s_workingSet;

		// Token: 0x0400165A RID: 5722
		private static long s_peakWorkingSet;

		// Token: 0x0400165B RID: 5723
		private static long s_managedHeapSize;

		// Token: 0x0400165C RID: 5724
		private static int s_appdomainCount;

		// Token: 0x0400165D RID: 5725
		private static int s_requestsExecuting;

		// Token: 0x0400165E RID: 5726
		private static int s_requestsQueued;

		// Token: 0x0400165F RID: 5727
		private static int s_requestsRejected;

		// Token: 0x04001660 RID: 5728
		private static bool s_getCurrentProcFailed = false;

		// Token: 0x04001661 RID: 5729
		private static object s_lockObject = new object();

		// Token: 0x04001662 RID: 5730
		private static TimeSpan TS_ONE_SECOND = new TimeSpan(0, 0, 1);
	}
}
