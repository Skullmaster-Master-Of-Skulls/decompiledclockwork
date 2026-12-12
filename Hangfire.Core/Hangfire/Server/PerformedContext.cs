using System;

namespace Hangfire.Server
{
	/// <summary>
	/// Provides the context for the <see cref="M:Hangfire.Server.IServerFilter.OnPerformed(Hangfire.Server.PerformedContext)" />
	/// method of the <see cref="T:Hangfire.Server.IServerFilter" /> interface.
	/// </summary>
	// Token: 0x02000089 RID: 137
	public class PerformedContext : PerformContext
	{
		// Token: 0x0600041E RID: 1054 RVA: 0x0000A8EC File Offset: 0x00008AEC
		public PerformedContext(PerformContext context, object result, bool canceled, Exception exception)
			: base(context)
		{
			this.Result = result;
			this.Canceled = canceled;
			this.Exception = exception;
		}

		/// <summary>
		/// Gets a value that was returned by the job.
		/// </summary>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x0000A90C File Offset: 0x00008B0C
		public object Result { get; }

		/// <summary>
		/// Gets a value that indicates that this <see cref="T:Hangfire.Server.PerformedContext" />
		/// object was canceled.
		/// </summary>
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x0000A914 File Offset: 0x00008B14
		public bool Canceled { get; }

		/// <summary>
		/// Gets an exception that occurred during the performance of the job.
		/// </summary>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x0000A91C File Offset: 0x00008B1C
		public Exception Exception { get; }

		/// <summary>
		/// Gets or sets a value that indicates that this <see cref="T:Hangfire.Server.PerformedContext" />
		/// object handles an exception occurred during the performance of the job.
		/// </summary>
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0000A924 File Offset: 0x00008B24
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x0000A92C File Offset: 0x00008B2C
		public bool ExceptionHandled { get; set; }
	}
}
