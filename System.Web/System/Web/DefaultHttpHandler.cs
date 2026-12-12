using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web.Util;

namespace System.Web
{
	/// <summary>Represents the properties and methods of a default HTTP handler.</summary>
	// Token: 0x02000056 RID: 86
	public class DefaultHttpHandler : IHttpAsyncHandler, IHttpHandler
	{
		/// <summary>Gets the context that is associated with the current <see cref="T:System.Web.DefaultHttpHandler" /> object.</summary>
		/// <returns>An <see cref="T:System.Web.HttpContext" /> object that contains the current context.</returns>
		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x00007F06 File Offset: 0x00006106
		protected HttpContext Context
		{
			get
			{
				return this._context;
			}
		}

		/// <summary>Gets a collection of request headers and request values to transfer along with the request.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.NameValueCollection" /> containing request headers and values.</returns>
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x00007F0E File Offset: 0x0000610E
		protected NameValueCollection ExecuteUrlHeaders
		{
			get
			{
				if (this._executeUrlHeaders == null && this._context != null)
				{
					this._executeUrlHeaders = new NameValueCollection(this._context.Request.Headers);
				}
				return this._executeUrlHeaders;
			}
		}

		/// <summary>Called when preconditions prevent the <see cref="T:System.Web.DefaultHttpHandler" /> object from processing a request.</summary>
		// Token: 0x060005D7 RID: 1495 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void OnExecuteUrlPreconditionFailure()
		{
		}

		/// <summary>Overrides the target URL for the current request.</summary>
		/// <returns>The overridden URL to use in the request; or <see langword="null" /> if an overridden URL is not provided.</returns>
		// Token: 0x060005D8 RID: 1496 RVA: 0x0000298D File Offset: 0x00000B8D
		public virtual string OverrideExecuteUrlPath()
		{
			return null;
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00007F41 File Offset: 0x00006141
		internal static bool IsClassicAspRequest(string filePath)
		{
			return StringUtil.StringEndsWithIgnoreCase(filePath, ".asp");
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00007F4E File Offset: 0x0000614E
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		private static string MapPathWithAssert(HttpContext context, string virtualPath)
		{
			return context.Request.MapPath(virtualPath);
		}

		/// <summary>Initiates an asynchronous call to the HTTP handler.</summary>
		/// <param name="context">An object that provides references to intrinsic server objects that are used to service HTTP requests.</param>
		/// <param name="callback">The method to call when the asynchronous method call is complete. If <paramref name="callback" /> is <see langword="null" />, the delegate is not called.</param>
		/// <param name="state">Any state data that is needed to process the request.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that contains information about the status of the process.</returns>
		/// <exception cref="T:System.Web.HttpException">The preconditions for processing a request fail and either the requested file has the suffix .asp or the request was sent through POST.</exception>
		// Token: 0x060005DB RID: 1499 RVA: 0x00007F5C File Offset: 0x0000615C
		public virtual IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback callback, object state)
		{
			if (HttpRuntime.UseIntegratedPipeline)
			{
				throw new PlatformNotSupportedException(SR.GetString("Method_Not_Supported_By_Iis_Integrated_Mode", new object[] { "DefaultHttpHandler.BeginProcessRequest" }));
			}
			this._context = context;
			HttpResponse response = this._context.Response;
			if (response.CanExecuteUrlForEntireResponse)
			{
				string text = this.OverrideExecuteUrlPath();
				if (text != null && !HttpRuntime.IsFullTrust && !base.GetType().Assembly.GlobalAssemblyCache)
				{
					HttpRuntime.CheckFilePermission(DefaultHttpHandler.MapPathWithAssert(context, text));
				}
				return response.BeginExecuteUrlForEntireResponse(text, this._executeUrlHeaders, callback, state);
			}
			this.OnExecuteUrlPreconditionFailure();
			this._context = null;
			HttpRequest request = context.Request;
			if (request.HttpVerb == HttpVerb.POST)
			{
				throw new HttpException(405, SR.GetString("Method_not_allowed", new object[] { request.HttpMethod, request.Path }));
			}
			if (DefaultHttpHandler.IsClassicAspRequest(request.FilePath))
			{
				throw new HttpException(403, SR.GetString("Path_forbidden", new object[] { request.Path }));
			}
			StaticFileHandler.ProcessRequestInternal(context, this.OverrideExecuteUrlPath());
			return new HttpAsyncResult(callback, state, true, null, null);
		}

		/// <summary>Provides an end method for an asynchronous process.</summary>
		/// <param name="result">An object that contains information about the status of the process.</param>
		// Token: 0x060005DC RID: 1500 RVA: 0x0000807C File Offset: 0x0000627C
		public virtual void EndProcessRequest(IAsyncResult result)
		{
			if (this._context != null)
			{
				HttpResponse response = this._context.Response;
				this._context = null;
				response.EndExecuteUrlForEntireResponse(result);
			}
		}

		/// <summary>Enables a <see cref="T:System.Web.DefaultHttpHandler" /> object to process of HTTP Web requests.</summary>
		/// <param name="context">An object that provides references to intrinsic server objects used to service HTTP requests.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.DefaultHttpHandler.ProcessRequest(System.Web.HttpContext)" /> is called synchronously.</exception>
		// Token: 0x060005DD RID: 1501 RVA: 0x000080AB File Offset: 0x000062AB
		public virtual void ProcessRequest(HttpContext context)
		{
			throw new InvalidOperationException(SR.GetString("Cannot_call_defaulthttphandler_sync"));
		}

		/// <summary>Gets a Boolean value indicating that another request can use the current instance of the <see cref="T:System.Web.DefaultHttpHandler" /> class.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.DefaultHttpHandler" /> is reusable; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000162 RID: 354
		private HttpContext _context;

		// Token: 0x04000163 RID: 355
		private NameValueCollection _executeUrlHeaders;
	}
}
