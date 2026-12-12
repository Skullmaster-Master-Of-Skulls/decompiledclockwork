using System;
using System.Web;
using System.Web.Routing;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb
{
	/// <summary>
	/// Processes requests from System.Web as OWIN requests.
	/// </summary>
	// Token: 0x0200002D RID: 45
	public sealed class OwinHttpHandler : IHttpAsyncHandler, IHttpHandler
	{
		/// <summary>
		/// Processes requests using the default OWIN application.
		/// </summary>
		// Token: 0x060001FC RID: 508 RVA: 0x0000B914 File Offset: 0x00009B14
		public OwinHttpHandler()
			: this(Utils.NormalizePath(HttpRuntime.AppDomainAppVirtualPath), OwinApplication.Accessor)
		{
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000B93C File Offset: 0x00009B3C
		internal OwinHttpHandler(string pathBase, OwinAppContext app)
			: this(pathBase, () => app)
		{
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000B970 File Offset: 0x00009B70
		internal OwinHttpHandler(string pathBase, Func<OwinAppContext> appAccessor)
		{
			this._pathBase = pathBase;
			this._appAccessor = appAccessor;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000B986 File Offset: 0x00009B86
		internal OwinHttpHandler(string pathBase, Func<OwinAppContext> appAccessor, RequestContext context, string path)
			: this(pathBase, appAccessor)
		{
			this._requestContext = context;
			this._requestPath = path;
		}

		/// <summary>
		/// Gets a value indicating whether another request can use the System.Web.IHttpHandler instance.
		/// </summary>
		/// <returns>
		/// true.
		/// </returns>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000B99F File Offset: 0x00009B9F
		public bool IsReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000B9A2 File Offset: 0x00009BA2
		void IHttpHandler.ProcessRequest(HttpContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000B9A9 File Offset: 0x00009BA9
		IAsyncResult IHttpAsyncHandler.BeginProcessRequest(HttpContext context, AsyncCallback cb, object extraData)
		{
			return this.BeginProcessRequest(new HttpContextWrapper(context), cb, extraData);
		}

		/// <summary>
		/// Initiates an asynchronous call to the HTTP handler.
		/// </summary>
		/// <param name="httpContext">
		/// An System.Web.HttpContextBase object that provides references to intrinsic server
		/// objects (for example, Request, Response, Session, and Server) used to service
		/// HTTP requests.
		/// </param>
		/// <param name="callback">
		/// The System.AsyncCallback to call when the asynchronous method call is complete.
		/// If callback is null, the delegate is not called.
		/// </param>
		/// <param name="extraData">
		/// Any extra data needed to process the request.
		/// </param>
		/// <returns>
		/// An System.IAsyncResult that contains information about the status of the process.
		/// </returns>
		// Token: 0x06000203 RID: 515 RVA: 0x0000B9BC File Offset: 0x00009BBC
		public IAsyncResult BeginProcessRequest(HttpContextBase httpContext, AsyncCallback callback, object extraData)
		{
			if (httpContext == null)
			{
				throw new ArgumentNullException("httpContext");
			}
			IAsyncResult asyncResult;
			try
			{
				OwinAppContext owinAppContext = this._appAccessor();
				RequestContext requestContext = this._requestContext ?? new RequestContext(httpContext, new RouteData());
				string pathBase = this._pathBase;
				string text = this._requestPath ?? (httpContext.Request.AppRelativeCurrentExecutionFilePath.Substring(1) + httpContext.Request.PathInfo);
				OwinCallContext owinCallContext = owinAppContext.CreateCallContext(requestContext, pathBase, text, callback, extraData);
				try
				{
					owinCallContext.Execute();
				}
				catch (Exception ex)
				{
					if (!owinCallContext.TryRelayExceptionToIntegratedPipeline(true, ex))
					{
						owinCallContext.Complete(true, ErrorState.Capture(ex));
					}
				}
				asyncResult = owinCallContext.AsyncResult;
			}
			catch (Exception ex2)
			{
				CallContextAsyncResult callContextAsyncResult = new CallContextAsyncResult(null, callback, extraData);
				callContextAsyncResult.Complete(true, ErrorState.Capture(ex2));
				asyncResult = callContextAsyncResult;
			}
			return asyncResult;
		}

		/// <summary>
		/// Provides an asynchronous process End method when the process ends.
		/// </summary>
		/// <param name="result">
		/// An System.IAsyncResult that contains information about the status of the process.
		/// </param>
		// Token: 0x06000204 RID: 516 RVA: 0x0000BAAC File Offset: 0x00009CAC
		public void EndProcessRequest(IAsyncResult result)
		{
			CallContextAsyncResult.End(result);
		}

		// Token: 0x040000CE RID: 206
		private readonly string _pathBase;

		// Token: 0x040000CF RID: 207
		private readonly Func<OwinAppContext> _appAccessor;

		// Token: 0x040000D0 RID: 208
		private readonly RequestContext _requestContext;

		// Token: 0x040000D1 RID: 209
		private readonly string _requestPath;
	}
}
