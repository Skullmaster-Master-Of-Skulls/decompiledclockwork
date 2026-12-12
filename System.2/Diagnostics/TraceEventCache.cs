using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;

namespace System.Diagnostics
{
	/// <summary>Provides trace event data specific to a thread and a process.</summary>
	// Token: 0x020004AC RID: 1196
	public class TraceEventCache
	{
		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06002C69 RID: 11369 RVA: 0x000C78D3 File Offset: 0x000C5AD3
		internal Guid ActivityId
		{
			get
			{
				return Trace.CorrelationManager.ActivityId;
			}
		}

		/// <summary>Gets the call stack for the current thread.</summary>
		/// <returns>A string containing stack trace information. This value can be an empty string ("").</returns>
		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06002C6A RID: 11370 RVA: 0x000C78DF File Offset: 0x000C5ADF
		public string Callstack
		{
			get
			{
				if (this.stackTrace == null)
				{
					this.stackTrace = Environment.StackTrace;
				}
				else
				{
					new EnvironmentPermission(PermissionState.Unrestricted).Demand();
				}
				return this.stackTrace;
			}
		}

		/// <summary>Gets the correlation data, contained in a stack.</summary>
		/// <returns>A <see cref="T:System.Collections.Stack" /> containing correlation data.</returns>
		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06002C6B RID: 11371 RVA: 0x000C7907 File Offset: 0x000C5B07
		public Stack LogicalOperationStack
		{
			get
			{
				return Trace.CorrelationManager.LogicalOperationStack;
			}
		}

		/// <summary>Gets the date and time at which the event trace occurred.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> structure whose value is a date and time expressed in Coordinated Universal Time (UTC).</returns>
		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06002C6C RID: 11372 RVA: 0x000C7913 File Offset: 0x000C5B13
		public DateTime DateTime
		{
			get
			{
				if (this.dateTime == DateTime.MinValue)
				{
					this.dateTime = DateTime.UtcNow;
				}
				return this.dateTime;
			}
		}

		/// <summary>Gets the unique identifier of the current process.</summary>
		/// <returns>The system-generated unique identifier of the current process.</returns>
		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06002C6D RID: 11373 RVA: 0x000C7938 File Offset: 0x000C5B38
		public int ProcessId
		{
			get
			{
				return TraceEventCache.GetProcessId();
			}
		}

		/// <summary>Gets a unique identifier for the current managed thread.</summary>
		/// <returns>A string that represents a unique integer identifier for this managed thread.</returns>
		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06002C6E RID: 11374 RVA: 0x000C7940 File Offset: 0x000C5B40
		public string ThreadId
		{
			get
			{
				return TraceEventCache.GetThreadId().ToString(CultureInfo.InvariantCulture);
			}
		}

		/// <summary>Gets the current number of ticks in the timer mechanism.</summary>
		/// <returns>The tick counter value of the underlying timer mechanism.</returns>
		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06002C6F RID: 11375 RVA: 0x000C795F File Offset: 0x000C5B5F
		public long Timestamp
		{
			get
			{
				if (this.timeStamp == -1L)
				{
					this.timeStamp = Stopwatch.GetTimestamp();
				}
				return this.timeStamp;
			}
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x000C797C File Offset: 0x000C5B7C
		private static void InitProcessInfo()
		{
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
			if (TraceEventCache.processName == null)
			{
				Process currentProcess = Process.GetCurrentProcess();
				try
				{
					TraceEventCache.processId = currentProcess.Id;
					TraceEventCache.processName = currentProcess.ProcessName;
				}
				finally
				{
					currentProcess.Dispose();
				}
			}
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x000C79D8 File Offset: 0x000C5BD8
		internal static int GetProcessId()
		{
			TraceEventCache.InitProcessInfo();
			return TraceEventCache.processId;
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x000C79E6 File Offset: 0x000C5BE6
		internal static string GetProcessName()
		{
			TraceEventCache.InitProcessInfo();
			return TraceEventCache.processName;
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x000C79F4 File Offset: 0x000C5BF4
		internal static int GetThreadId()
		{
			return Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x040026B1 RID: 9905
		private static volatile int processId;

		// Token: 0x040026B2 RID: 9906
		private static volatile string processName;

		// Token: 0x040026B3 RID: 9907
		private long timeStamp = -1L;

		// Token: 0x040026B4 RID: 9908
		private DateTime dateTime = DateTime.MinValue;

		// Token: 0x040026B5 RID: 9909
		private string stackTrace;
	}
}
