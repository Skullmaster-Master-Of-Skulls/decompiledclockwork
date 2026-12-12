using System;
using System.Security.Permissions;

namespace System.Web
{
	// Token: 0x020000BF RID: 191
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ProcessInfo
	{
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x0002800C File Offset: 0x0002700C
		public DateTime StartTime
		{
			get
			{
				return this._StartTime;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x00028014 File Offset: 0x00027014
		public TimeSpan Age
		{
			get
			{
				return this._Age;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x0002801C File Offset: 0x0002701C
		public int ProcessID
		{
			get
			{
				return this._ProcessID;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x00028024 File Offset: 0x00027024
		public int RequestCount
		{
			get
			{
				return this._RequestCount;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x0002802C File Offset: 0x0002702C
		public ProcessStatus Status
		{
			get
			{
				return this._Status;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x00028034 File Offset: 0x00027034
		public ProcessShutdownReason ShutdownReason
		{
			get
			{
				return this._ShutdownReason;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x0002803C File Offset: 0x0002703C
		public int PeakMemoryUsed
		{
			get
			{
				return this._PeakMemoryUsed;
			}
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x00028044 File Offset: 0x00027044
		public void SetAll(DateTime startTime, TimeSpan age, int processID, int requestCount, ProcessStatus status, ProcessShutdownReason shutdownReason, int peakMemoryUsed)
		{
			this._StartTime = startTime;
			this._Age = age;
			this._ProcessID = processID;
			this._RequestCount = requestCount;
			this._Status = status;
			this._ShutdownReason = shutdownReason;
			this._PeakMemoryUsed = peakMemoryUsed;
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0002807B File Offset: 0x0002707B
		public ProcessInfo(DateTime startTime, TimeSpan age, int processID, int requestCount, ProcessStatus status, ProcessShutdownReason shutdownReason, int peakMemoryUsed)
		{
			this._StartTime = startTime;
			this._Age = age;
			this._ProcessID = processID;
			this._RequestCount = requestCount;
			this._Status = status;
			this._ShutdownReason = shutdownReason;
			this._PeakMemoryUsed = peakMemoryUsed;
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x000280B8 File Offset: 0x000270B8
		public ProcessInfo()
		{
		}

		// Token: 0x040011F9 RID: 4601
		private DateTime _StartTime;

		// Token: 0x040011FA RID: 4602
		private TimeSpan _Age;

		// Token: 0x040011FB RID: 4603
		private int _ProcessID;

		// Token: 0x040011FC RID: 4604
		private int _RequestCount;

		// Token: 0x040011FD RID: 4605
		private ProcessStatus _Status;

		// Token: 0x040011FE RID: 4606
		private ProcessShutdownReason _ShutdownReason;

		// Token: 0x040011FF RID: 4607
		private int _PeakMemoryUsed;
	}
}
