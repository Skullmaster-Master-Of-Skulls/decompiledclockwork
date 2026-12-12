using System;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services.Configuration;
using System.Web.Services.Diagnostics;
using System.Web.UI;

namespace System.Web.Services.Protocols
{
	/// <summary>Dynamically manufactures Web service handler instances, whose type or types implement the <see cref="T:System.Web.IHttpHandler" /> interface.</summary>
	// Token: 0x0200012A RID: 298
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class WebServiceHandlerFactory : IHttpHandlerFactory
	{
		/// <summary>Returns an <see cref="T:System.Web.IHttpHandler" /> instance.</summary>
		/// <param name="context">An <see cref="T:System.Web.HttpContext" /> that provides references to intrinsic server objects (For example, <see cref="P:System.Web.HttpContext.Request" />, <see cref="P:System.Web.HttpContext.Response" />, <see cref="P:System.Web.HttpContext.Session" />, and <see cref="P:System.Web.HttpContext.Server" />) used to service HTTP requests.</param>
		/// <param name="verb">The HTTP data transfer method (GET or POST) that the client uses.</param>
		/// <param name="url">The raw URL of the requested resource.</param>
		/// <param name="filePath">The file-system path of the requested resource.</param>
		/// <returns>An <see cref="T:System.Web.IHttpHandler" /> instance.</returns>
		// Token: 0x06000A04 RID: 2564 RVA: 0x00045174 File Offset: 0x00043374
		public IHttpHandler GetHandler(HttpContext context, string verb, string url, string filePath)
		{
			TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "GetHandler", new object[0]) : null);
			if (Tracing.On)
			{
				Tracing.Enter("IHttpHandlerFactory.GetHandler", traceMethod, Tracing.Details(context.Request));
			}
			new AspNetHostingPermission(AspNetHostingPermissionLevel.Minimal).Demand();
			Type compiledType = this.GetCompiledType(url, context);
			IHttpHandler httpHandler = this.CoreGetHandler(compiledType, context, context.Request, context.Response);
			if (Tracing.On)
			{
				Tracing.Exit("IHttpHandlerFactory.GetHandler", traceMethod);
			}
			return httpHandler;
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x000451FA File Offset: 0x000433FA
		[SecurityPermission(SecurityAction.Assert, Unrestricted = true)]
		private Type GetCompiledType(string url, HttpContext context)
		{
			return WebServiceParser.GetCompiledType(url, context);
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00045204 File Offset: 0x00043404
		internal IHttpHandler CoreGetHandler(Type type, HttpContext context, HttpRequest request, HttpResponse response)
		{
			TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "CoreGetHandler", new object[0]) : null);
			ServerProtocolFactory[] serverProtocolFactories = this.GetServerProtocolFactories();
			ServerProtocol serverProtocol = null;
			bool flag = false;
			for (int i = 0; i < serverProtocolFactories.Length; i++)
			{
				try
				{
					serverProtocol = serverProtocolFactories[i].Create(type, context, request, response, out flag);
					if ((serverProtocol != null && serverProtocol.GetType() != typeof(UnsupportedRequestProtocol)) || flag)
					{
						break;
					}
				}
				catch (Exception ex)
				{
					if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
					{
						throw;
					}
					throw Tracing.ExceptionThrow(traceMethod, new InvalidOperationException(Res.GetString("FailedToHandleRequest0"), ex));
				}
			}
			if (flag)
			{
				return new NopHandler();
			}
			if (serverProtocol == null)
			{
				if (request.PathInfo != null && request.PathInfo.Length != 0)
				{
					throw Tracing.ExceptionThrow(traceMethod, new InvalidOperationException(Res.GetString("WebUnrecognizedRequestFormatUrl", new object[] { request.PathInfo })));
				}
				throw Tracing.ExceptionThrow(traceMethod, new InvalidOperationException(Res.GetString("WebUnrecognizedRequestFormat")));
			}
			else
			{
				if (serverProtocol is UnsupportedRequestProtocol)
				{
					throw Tracing.ExceptionThrow(traceMethod, new HttpException(((UnsupportedRequestProtocol)serverProtocol).HttpCode, Res.GetString("WebUnrecognizedRequestFormat")));
				}
				bool isAsync = serverProtocol.MethodInfo.IsAsync;
				bool enableSession = serverProtocol.MethodAttribute.EnableSession;
				if (isAsync)
				{
					if (enableSession)
					{
						return new AsyncSessionHandler(serverProtocol);
					}
					return new AsyncSessionlessHandler(serverProtocol);
				}
				else
				{
					if (enableSession)
					{
						return new SyncSessionHandler(serverProtocol);
					}
					return new SyncSessionlessHandler(serverProtocol);
				}
			}
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x0004538C File Offset: 0x0004358C
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		private ServerProtocolFactory[] GetServerProtocolFactories()
		{
			return WebServicesSection.Current.ServerProtocolFactories;
		}

		/// <summary>Releases the <see cref="T:System.Web.IHttpHandler" /> instance.</summary>
		/// <param name="handler">The <see cref="T:System.Web.IHttpHandler" /> instance to release.</param>
		// Token: 0x06000A08 RID: 2568 RVA: 0x0000722D File Offset: 0x0000542D
		public void ReleaseHandler(IHttpHandler handler)
		{
		}
	}
}
