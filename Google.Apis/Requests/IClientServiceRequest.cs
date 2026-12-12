using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Discovery;
using Google.Apis.Services;

namespace Google.Apis.Requests
{
	/// <summary>A client service request which supports both sync and async execution to get the stream.</summary>
	// Token: 0x02000015 RID: 21
	public interface IClientServiceRequest
	{
		/// <summary>Gets the name of the method to which this request belongs.</summary>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000CD RID: 205
		string MethodName { get; }

		/// <summary>Gets the rest path of this request.</summary>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000CE RID: 206
		string RestPath { get; }

		/// <summary>Gets the HTTP method of this request.</summary>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000CF RID: 207
		string HttpMethod { get; }

		/// <summary>Gets the parameters information for this specific request.</summary>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000D0 RID: 208
		IDictionary<string, IParameter> RequestParameters { get; }

		/// <summary>Gets the service which is related to this request.</summary>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000D1 RID: 209
		IClientService Service { get; }

		/// <summary>Creates a HTTP request message with all path and query parameters, ETag, etc.</summary>
		/// <param name="overrideGZipEnabled">
		/// If <c>null</c> use the service default GZip behavior. Otherwise indicates if GZip is enabled or disabled.
		/// </param>
		// Token: 0x060000D2 RID: 210
		HttpRequestMessage CreateRequest(bool? overrideGZipEnabled = null);

		/// <summary>Executes the request asynchronously and returns the result stream.</summary>
		// Token: 0x060000D3 RID: 211
		Task<Stream> ExecuteAsStreamAsync();

		/// <summary>Executes the request asynchronously and returns the result stream.</summary>
		/// <param name="cancellationToken">A cancellation token to cancel operation.</param>
		// Token: 0x060000D4 RID: 212
		Task<Stream> ExecuteAsStreamAsync(CancellationToken cancellationToken);

		/// <summary>Executes the request and returns the result stream.</summary>
		// Token: 0x060000D5 RID: 213
		Stream ExecuteAsStream();
	}
}
