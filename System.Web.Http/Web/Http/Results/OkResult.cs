using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Results
{
	/// <summary>Represents an action result that returns an empty HttpStatusCode.OK response.</summary>
	// Token: 0x0200005C RID: 92
	public class OkResult : IHttpActionResult
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Results.NotFoundResult" /> class.</summary>
		/// <param name="request">The request message which led to this result.</param>
		// Token: 0x0600029D RID: 669 RVA: 0x00009452 File Offset: 0x00007652
		public OkResult(HttpRequestMessage request)
			: this(new StatusCodeResult.DirectDependencyProvider(request))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Results.NotFoundResult" /> class.</summary>
		/// <param name="controller">The controller from which to obtain the dependencies needed for execution.</param>
		// Token: 0x0600029E RID: 670 RVA: 0x00009460 File Offset: 0x00007660
		public OkResult(ApiController controller)
			: this(new StatusCodeResult.ApiControllerDependencyProvider(controller))
		{
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000946E File Offset: 0x0000766E
		private OkResult(StatusCodeResult.IDependencyProvider dependencies)
		{
			this._dependencies = dependencies;
		}

		/// <summary>Gets a HTTP request message for the results.</summary>
		/// <returns>A HTTP request message for the results.</returns>
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000947D File Offset: 0x0000767D
		public HttpRequestMessage Request
		{
			get
			{
				return this._dependencies.Request;
			}
		}

		/// <summary>Executes asynchronously.</summary>
		/// <returns>Returns the task.</returns>
		/// <param name="cancellationToken">The cancellation token.</param>
		// Token: 0x060002A1 RID: 673 RVA: 0x0000948A File Offset: 0x0000768A
		public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
		{
			return Task.FromResult<HttpResponseMessage>(StatusCodeResult.Execute(HttpStatusCode.OK, this._dependencies.Request));
		}

		// Token: 0x040000BD RID: 189
		private readonly StatusCodeResult.IDependencyProvider _dependencies;
	}
}
