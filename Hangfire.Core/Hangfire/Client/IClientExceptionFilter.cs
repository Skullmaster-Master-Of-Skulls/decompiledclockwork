using System;

namespace Hangfire.Client
{
	/// <summary>
	/// Defines methods that are required for the client exception filter.
	/// </summary>
	// Token: 0x02000113 RID: 275
	public interface IClientExceptionFilter
	{
		/// <summary>
		/// Called when an exception occurred during the creation of the job.
		/// </summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000713 RID: 1811
		void OnClientException(ClientExceptionContext filterContext);
	}
}
