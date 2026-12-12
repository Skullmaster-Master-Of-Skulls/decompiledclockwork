using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http
{
	/// <summary>Defines a command that asynchronously creates an <see cref="T:System.Net.Http.HttpResponseMessage" />.</summary>
	// Token: 0x02000027 RID: 39
	public interface IHttpActionResult
	{
		/// <summary>Creates an <see cref="T:System.Net.Http.HttpResponseMessage" /> asynchronously.</summary>
		/// <returns>A task that, when completed, contains the <see cref="T:System.Net.Http.HttpResponseMessage" />.</returns>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		// Token: 0x060000FD RID: 253
		Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken);
	}
}
