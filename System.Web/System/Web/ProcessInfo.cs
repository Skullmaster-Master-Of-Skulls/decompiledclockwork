using System;

namespace System.Web
{
	/// <summary>Provides information on processes currently executing.</summary>
	// Token: 0x020000EA RID: 234
	public class ProcessInfo
	{
		/// <summary>Gets the time at which the process started.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> that indicates the time at which the process started.</returns>
		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x00028CAC File Offset: 0x00026EAC
		public DateTime StartTime
		{
			get
			{
				return this._StartTime;
			}
		}

		/// <summary>Gets the length of time the process has been running.</summary>
		/// <returns>A <see cref="T:System.TimeSpan" /> that indicates the time elapsed since the process started.</returns>
		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x00028CB4 File Offset: 0x00026EB4
		public TimeSpan Age
		{
			get
			{
				return this._Age;
			}
		}

		/// <summary>Gets the ID number assigned to the process.</summary>
		/// <returns>The process ID number assigned by Windows.</returns>
		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x00028CBC File Offset: 0x00026EBC
		public int ProcessID
		{
			get
			{
				return this._ProcessID;
			}
		}

		/// <summary>Gets the number of start requests for the process.</summary>
		/// <returns>The number of requests executed by the process.</returns>
		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x00028CC4 File Offset: 0x00026EC4
		public int RequestCount
		{
			get
			{
				return this._RequestCount;
			}
		}

		/// <summary>Gets the current status of the process.</summary>
		/// <returns>One of the <see cref="T:System.Web.ProcessStatus" /> values that indicates the current status of the process.</returns>
		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x00028CCC File Offset: 0x00026ECC
		public ProcessStatus Status
		{
			get
			{
				return this._Status;
			}
		}

		/// <summary>Gets a value that indicates why the process shut down.</summary>
		/// <returns>On of the <see cref="T:System.Web.ProcessShutdownReason" /> values.</returns>
		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x00028CD4 File Offset: 0x00026ED4
		public ProcessShutdownReason ShutdownReason
		{
			get
			{
				return this._ShutdownReason;
			}
		}

		/// <summary>Gets the maximum amount of memory the process has used.</summary>
		/// <returns>The maximum memory used, in kilobytes (KB).</returns>
		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x00028CDC File Offset: 0x00026EDC
		public int PeakMemoryUsed
		{
			get
			{
				return this._PeakMemoryUsed;
			}
		}

		/// <summary>Sets internal information indicating the status of the process.</summary>
		/// <param name="startTime">A <see cref="T:System.DateTime" /> that indicates the time at which the process started. </param>
		/// <param name="age">A <see cref="T:System.TimeSpan" /> that indicates the time elapsed since the process started. </param>
		/// <param name="processID">The ID number assigned to the process. </param>
		/// <param name="requestCount">The number of start requests for the process. </param>
		/// <param name="status">One of the <see cref="T:System.Web.ProcessStatus" /> values that indicates the time elapsed since the process started. </param>
		/// <param name="shutdownReason">One of the <see cref="T:System.Web.ProcessShutdownReason" /> values. </param>
		/// <param name="peakMemoryUsed">The maximum memory used, in kilobytes (KB). </param>
		// Token: 0x06000E62 RID: 3682 RVA: 0x00028CE4 File Offset: 0x00026EE4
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

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ProcessInfo" /> class and sets internal information indicating the status of the process.</summary>
		/// <param name="startTime">A <see cref="T:System.DateTime" /> that indicates the time at which the process started. </param>
		/// <param name="age">The <see cref="T:System.TimeSpan" /> that indicates the time elapsed since the process started. </param>
		/// <param name="processID">The ID number assigned to the process. </param>
		/// <param name="requestCount">The number of start requests for the process. </param>
		/// <param name="status">One of the <see cref="T:System.Web.ProcessStatus" /> values that indicates the current status of the process. </param>
		/// <param name="shutdownReason">One of the <see cref="T:System.Web.ProcessShutdownReason" /> values. </param>
		/// <param name="peakMemoryUsed">The maximum memory used, in kilobytes (KB). </param>
		// Token: 0x06000E63 RID: 3683 RVA: 0x00028D1B File Offset: 0x00026F1B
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

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ProcessInfo" /> class.</summary>
		// Token: 0x06000E64 RID: 3684 RVA: 0x000030B5 File Offset: 0x000012B5
		public ProcessInfo()
		{
		}

		// Token: 0x0400056F RID: 1391
		private DateTime _StartTime;

		// Token: 0x04000570 RID: 1392
		private TimeSpan _Age;

		// Token: 0x04000571 RID: 1393
		private int _ProcessID;

		// Token: 0x04000572 RID: 1394
		private int _RequestCount;

		// Token: 0x04000573 RID: 1395
		private ProcessStatus _Status;

		// Token: 0x04000574 RID: 1396
		private ProcessShutdownReason _ShutdownReason;

		// Token: 0x04000575 RID: 1397
		private int _PeakMemoryUsed;
	}
}
