using System;

namespace Hangfire.Server
{
	/// <summary>
	/// Defines methods that are required for the server exception filter.
	/// </summary>
	// Token: 0x02000083 RID: 131
	public interface IServerExceptionFilter
	{
		/// <summary>
		/// Called when an exception occurred during the performance of the job.
		/// </summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x0600040B RID: 1035
		void OnServerException(ServerExceptionContext filterContext);
	}
}
