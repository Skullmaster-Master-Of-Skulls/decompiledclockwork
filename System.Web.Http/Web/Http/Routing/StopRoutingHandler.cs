using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Routing
{
	/// <summary>Represents a handler that specifies routing should not handle requests for a route template. When a route provides this class as a handler, requests matching against the route will be ignored.</summary>
	// Token: 0x0200009E RID: 158
	public sealed class StopRoutingHandler : HttpMessageHandler
	{
		// Token: 0x060003CF RID: 975 RVA: 0x0000BFB4 File Offset: 0x0000A1B4
		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			throw new NotSupportedException();
		}
	}
}
