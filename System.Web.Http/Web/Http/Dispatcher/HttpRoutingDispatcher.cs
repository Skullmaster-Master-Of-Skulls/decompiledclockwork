using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Hosting;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http.Dispatcher
{
	/// <summary> This class is the default endpoint message handler which examines the <see cref="T:System.Web.Http.Routing.IHttpRoute" /> of the matched route, and chooses which message handler to call. If <see cref="P:System.Web.Http.Routing.IHttpRoute.Handler" /> is null, then it delegates to <see cref="T:System.Web.Http.Dispatcher.HttpControllerDispatcher" />. </summary>
	// Token: 0x020000B4 RID: 180
	public class HttpRoutingDispatcher : HttpMessageHandler
	{
		/// <summary> Initializes a new instance of the <see cref="T:System.Web.Http.Dispatcher.HttpRoutingDispatcher" /> class, using the provided <see cref="T:System.Web.Http.HttpConfiguration" /> and <see cref="T:System.Web.Http.Dispatcher.HttpControllerDispatcher" /> as the default handler. </summary>
		/// <param name="configuration">The server configuration.</param>
		// Token: 0x0600040F RID: 1039 RVA: 0x0000CAEE File Offset: 0x0000ACEE
		public HttpRoutingDispatcher(HttpConfiguration configuration)
			: this(configuration, new HttpControllerDispatcher(configuration))
		{
		}

		/// <summary> Initializes a new instance of the <see cref="T:System.Web.Http.Dispatcher.HttpRoutingDispatcher" /> class, using the provided <see cref="T:System.Web.Http.HttpConfiguration" /> and <see cref="T:System.Net.Http.HttpMessageHandler" />. </summary>
		/// <param name="configuration">The server configuration.</param>
		/// <param name="defaultHandler">The default handler to use when the <see cref="T:System.Web.Http.Routing.IHttpRoute" /> has no <see cref="P:System.Web.Http.Routing.IHttpRoute.Handler" />.</param>
		// Token: 0x06000410 RID: 1040 RVA: 0x0000CAFD File Offset: 0x0000ACFD
		public HttpRoutingDispatcher(HttpConfiguration configuration, HttpMessageHandler defaultHandler)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			if (defaultHandler == null)
			{
				throw Error.ArgumentNull("defaultHandler");
			}
			this._configuration = configuration;
			this._defaultInvoker = new HttpMessageInvoker(defaultHandler);
		}

		/// <summary>Sends an HTTP request as an asynchronous operation.</summary>
		/// <returns>The task object representing the asynchronous operation.</returns>
		/// <param name="request">The HTTP request message to send.</param>
		/// <param name="cancellationToken">The cancellation token to cancel operation.</param>
		// Token: 0x06000411 RID: 1041 RVA: 0x0000CB34 File Offset: 0x0000AD34
		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			IHttpRouteData httpRouteData = request.GetRouteData();
			if (httpRouteData == null)
			{
				httpRouteData = this._configuration.Routes.GetRouteData(request);
				if (httpRouteData != null)
				{
					request.SetRouteData(httpRouteData);
				}
			}
			if (httpRouteData == null || (httpRouteData.Route != null && httpRouteData.Route.Handler is StopRoutingHandler))
			{
				request.Properties.Add(HttpPropertyKeys.NoRouteMatched, true);
				return Task.FromResult<HttpResponseMessage>(request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, new object[] { request.RequestUri }), SRResources.NoRouteData));
			}
			httpRouteData.RemoveOptionalRoutingParameters();
			HttpMessageInvoker httpMessageInvoker = ((httpRouteData.Route == null || httpRouteData.Route.Handler == null) ? this._defaultInvoker : new HttpMessageInvoker(httpRouteData.Route.Handler, false));
			return httpMessageInvoker.SendAsync(request, cancellationToken);
		}

		// Token: 0x0400012E RID: 302
		private readonly HttpConfiguration _configuration;

		// Token: 0x0400012F RID: 303
		private readonly HttpMessageInvoker _defaultInvoker;
	}
}
