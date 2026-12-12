using System;

namespace Hangfire.Client
{
	/// <summary>
	/// Provides the context for the <see cref="M:Hangfire.Client.IClientExceptionFilter.OnClientException(Hangfire.Client.ClientExceptionContext)" />
	/// method of the <see cref="T:Hangfire.Client.IClientExceptionFilter" /> interface.
	/// </summary>
	// Token: 0x02000112 RID: 274
	public class ClientExceptionContext : CreateContext
	{
		// Token: 0x0600070F RID: 1807 RVA: 0x000177B8 File Offset: 0x000159B8
		public ClientExceptionContext(CreateContext createContext, Exception exception)
			: base(createContext)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			this.Exception = exception;
		}

		/// <summary>
		/// Gets an exception that occurred during the creation of the job.
		/// </summary>
		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x000177DC File Offset: 0x000159DC
		public Exception Exception { get; }

		/// <summary>
		/// Gets or sets a value that indicates that this <see cref="T:Hangfire.Client.ClientExceptionContext" />
		/// object handles an exception occurred during the creation of the job.
		/// </summary>
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x000177E4 File Offset: 0x000159E4
		// (set) Token: 0x06000712 RID: 1810 RVA: 0x000177EC File Offset: 0x000159EC
		public bool ExceptionHandled { get; set; }
	}
}
