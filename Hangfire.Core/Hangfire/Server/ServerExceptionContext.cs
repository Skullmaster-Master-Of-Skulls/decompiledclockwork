using System;

namespace Hangfire.Server
{
	/// <summary>
	/// Provides the context for the <see cref="M:Hangfire.Server.IServerExceptionFilter.OnServerException(Hangfire.Server.ServerExceptionContext)" />
	/// method of the <see cref="T:Hangfire.Server.IServerExceptionFilter" /> interface.
	/// </summary>
	// Token: 0x02000088 RID: 136
	public class ServerExceptionContext : PerformContext
	{
		// Token: 0x0600041A RID: 1050 RVA: 0x0000A8C0 File Offset: 0x00008AC0
		public ServerExceptionContext(PerformContext context, Exception exception)
			: base(context)
		{
			this.Exception = exception;
		}

		/// <summary>
		/// Gets an exception that occurred during the performance of the job.
		/// </summary>
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000A8D0 File Offset: 0x00008AD0
		public Exception Exception { get; }

		/// <summary>
		/// Gets or sets a value that indicates that this <see cref="T:Hangfire.Server.ServerExceptionContext" />
		/// object handles an exception occurred during the performance of the job.
		/// </summary>
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0000A8D8 File Offset: 0x00008AD8
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x0000A8E0 File Offset: 0x00008AE0
		public bool ExceptionHandled { get; set; }
	}
}
