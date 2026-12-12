using System;
using System.Threading.Tasks;

namespace System.Web.SessionState
{
	/// <summary>Defines the interface for managing session state modules.</summary>
	// Token: 0x02000125 RID: 293
	public interface ISessionStateModule : IHttpModule
	{
		/// <summary>Releases the session state for the specified <see cref="T:System.Web.HttpContext" />.</summary>
		/// <param name="context">The  <see cref="T:System.Web.HttpContext" /> for which to to release the session state.</param>
		// Token: 0x06001197 RID: 4503
		void ReleaseSessionState(HttpContext context);

		/// <summary>Asynchronously releases the session state for the specified <see cref="T:System.Web.HttpContext" />.</summary>
		/// <param name="context">The  <see cref="T:System.Web.HttpContext" /> for which to to release the session state.</param>
		/// <returns>A <see cref="T:System.Threading.Tasks.Task" /> for the asynchronous operation.</returns>
		// Token: 0x06001198 RID: 4504
		Task ReleaseSessionStateAsync(HttpContext context);
	}
}
