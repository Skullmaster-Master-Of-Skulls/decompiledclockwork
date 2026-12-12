using System;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Requests
{
	/// <summary>
	/// A client service request which inherits from <see cref="T:Google.Apis.Requests.IClientServiceRequest" /> and represents a specific 
	/// service request with the given response type. It supports both sync and async execution to get the response.
	/// </summary>
	// Token: 0x02000016 RID: 22
	public interface IClientServiceRequest<TResponse> : IClientServiceRequest
	{
		/// <summary>Executes the request asynchronously and returns the result object.</summary>
		// Token: 0x060000D6 RID: 214
		Task<TResponse> ExecuteAsync();

		/// <summary>Executes the request asynchronously and returns the result object.</summary>
		/// <param name="cancellationToken">A cancellation token to cancel operation.</param>
		// Token: 0x060000D7 RID: 215
		Task<TResponse> ExecuteAsync(CancellationToken cancellationToken);

		/// <summary>Executes the request and returns the result object.</summary>
		// Token: 0x060000D8 RID: 216
		TResponse Execute();
	}
}
