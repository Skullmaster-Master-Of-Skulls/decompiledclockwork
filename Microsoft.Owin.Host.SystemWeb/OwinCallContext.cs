using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Routing;
using System.Web.WebSockets;
using Microsoft.Owin.Host.SystemWeb.CallEnvironment;
using Microsoft.Owin.Host.SystemWeb.CallHeaders;
using Microsoft.Owin.Host.SystemWeb.CallStreams;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;
using Microsoft.Owin.Host.SystemWeb.IntegratedPipeline;
using Microsoft.Owin.Host.SystemWeb.WebSockets;

namespace Microsoft.Owin.Host.SystemWeb
{
	// Token: 0x02000024 RID: 36
	internal class OwinCallContext : AspNetDictionary.IPropertySource, IDisposable
	{
		// Token: 0x0600016E RID: 366 RVA: 0x00009F24 File Offset: 0x00008124
		public void CreateEnvironment()
		{
			if (this._httpContext.Items.Contains(HttpContextItemKeys.OwinEnvironmentKey))
			{
				this._env = this._httpContext.Items[HttpContextItemKeys.OwinEnvironmentKey] as AspNetDictionary;
				return;
			}
			this._env = new AspNetDictionary(this);
			this._env.OwinVersion = "1.0";
			this._env.RequestPathBase = this._requestPathBase;
			this._env.RequestPath = this._requestPath;
			this._env.RequestMethod = this._httpRequest.HttpMethod;
			this._env.RequestHeaders = new AspNetRequestHeaders(this._httpRequest);
			this._env.ResponseHeaders = new AspNetResponseHeaders(this._httpResponse);
			this._env.OnSendingHeaders = new Action<Action<object>, object>(this._sendingHeadersEvent.Register);
			this._env.HostTraceOutput = TraceTextWriter.Instance;
			this._env.HostAppName = this._appContext.AppName;
			this._env.DisableResponseCompression = new Action(this.DisableResponseCompression);
			this._env.ServerCapabilities = this._appContext.Capabilities;
			this._env.RequestContext = this._requestContext;
			this._env.HttpContextBase = this._httpContext;
			this._httpContext.Items[HttpContextItemKeys.OwinEnvironmentKey] = this._env;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000A095 File Offset: 0x00008295
		CancellationToken AspNetDictionary.IPropertySource.GetOnAppDisposing()
		{
			return OwinApplication.ShutdownToken;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000A09C File Offset: 0x0000829C
		IPrincipal AspNetDictionary.IPropertySource.GetServerUser()
		{
			return this._httpContext.User;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000A0A9 File Offset: 0x000082A9
		void AspNetDictionary.IPropertySource.SetServerUser(IPrincipal value)
		{
			this._httpContext.User = value;
			Thread.CurrentPrincipal = value;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000A0BD File Offset: 0x000082BD
		CancellationToken AspNetDictionary.IPropertySource.GetCallCancelled()
		{
			return this._disconnectWatcher.BindDisconnectNotification();
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000A0CA File Offset: 0x000082CA
		string AspNetDictionary.IPropertySource.GetRequestProtocol()
		{
			return this._httpRequest.ServerVariables["SERVER_PROTOCOL"];
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000A0E1 File Offset: 0x000082E1
		string AspNetDictionary.IPropertySource.GetRequestScheme()
		{
			if (!this._httpRequest.IsSecureConnection)
			{
				return Uri.UriSchemeHttp;
			}
			return Uri.UriSchemeHttps;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000A0FC File Offset: 0x000082FC
		string AspNetDictionary.IPropertySource.GetRequestQueryString()
		{
			string text = string.Empty;
			Uri url = this._httpRequest.Url;
			if (url != null)
			{
				string text2 = url.Query + url.Fragment;
				if (text2.Length > 1)
				{
					text = text2.Substring(1);
				}
			}
			return text;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000A148 File Offset: 0x00008348
		Stream AspNetDictionary.IPropertySource.GetRequestBody()
		{
			return new InputStream(this._httpRequest);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000A158 File Offset: 0x00008358
		bool AspNetDictionary.IPropertySource.TryGetDisableRequestBuffering(ref Action action)
		{
			InputStream inputStream = this.Environment.RequestBody as InputStream;
			if (inputStream != null)
			{
				action = new Action(inputStream.DisableBuffering);
				return true;
			}
			action = null;
			return false;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000A18D File Offset: 0x0000838D
		int AspNetDictionary.IPropertySource.GetResponseStatusCode()
		{
			return this._httpResponse.StatusCode;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000A19A File Offset: 0x0000839A
		void AspNetDictionary.IPropertySource.SetResponseStatusCode(int value)
		{
			this._httpResponse.StatusCode = value;
			if (value >= 400)
			{
				this._httpResponse.TrySkipIisCustomErrors = true;
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000A1BC File Offset: 0x000083BC
		string AspNetDictionary.IPropertySource.GetResponseReasonPhrase()
		{
			return this._httpResponse.StatusDescription;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000A1C9 File Offset: 0x000083C9
		void AspNetDictionary.IPropertySource.SetResponseReasonPhrase(string value)
		{
			this._httpResponse.StatusDescription = value;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000A1D7 File Offset: 0x000083D7
		Stream AspNetDictionary.IPropertySource.GetResponseBody()
		{
			return new OutputStream(this._httpResponse, this._httpResponse.OutputStream, new Action(this.OnStart), new Action(this._disconnectWatcher.OnFaulted));
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000A21A File Offset: 0x0000841A
		Action AspNetDictionary.IPropertySource.GetDisableResponseBuffering()
		{
			return delegate
			{
				this._httpResponse.BufferOutput = false;
			};
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000A228 File Offset: 0x00008428
		Func<string, long, long?, CancellationToken, Task> AspNetDictionary.IPropertySource.GetSendFileAsync()
		{
			return new Func<string, long, long?, CancellationToken, Task>(this.SendFileAsync);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000A236 File Offset: 0x00008436
		bool AspNetDictionary.IPropertySource.TryGetHostAppMode(ref string value)
		{
			if (this._httpContext.IsDebuggingEnabled)
			{
				value = "development";
				return true;
			}
			return false;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000A24F File Offset: 0x0000844F
		string AspNetDictionary.IPropertySource.GetServerRemoteIpAddress()
		{
			return this._httpRequest.ServerVariables["REMOTE_ADDR"];
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000A266 File Offset: 0x00008466
		string AspNetDictionary.IPropertySource.GetServerRemotePort()
		{
			return this._httpRequest.ServerVariables["REMOTE_PORT"];
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000A27D File Offset: 0x0000847D
		string AspNetDictionary.IPropertySource.GetServerLocalIpAddress()
		{
			return this._httpRequest.ServerVariables["LOCAL_ADDR"];
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000A294 File Offset: 0x00008494
		string AspNetDictionary.IPropertySource.GetServerLocalPort()
		{
			return this._httpRequest.ServerVariables["SERVER_PORT"];
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000A2AB File Offset: 0x000084AB
		bool AspNetDictionary.IPropertySource.GetServerIsLocal()
		{
			return this._httpRequest.IsLocal;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000A2B8 File Offset: 0x000084B8
		bool AspNetDictionary.IPropertySource.TryGetClientCert(ref X509Certificate value)
		{
			value = this.LoadClientCert();
			return value != null;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000A2CA File Offset: 0x000084CA
		bool AspNetDictionary.IPropertySource.TryGetLoadClientCert(ref Func<Task> value)
		{
			if (this._httpContext.Request.IsSecureConnection)
			{
				value = new Func<Task>(this.LoadClientCertAsync);
				return true;
			}
			return false;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000A2F0 File Offset: 0x000084F0
		string AspNetDictionary.IPropertySource.GetRequestId()
		{
			HttpWorkerRequest httpWorkerRequest = (HttpWorkerRequest)this._httpContext.GetService(typeof(HttpWorkerRequest));
			if (httpWorkerRequest != null)
			{
				return httpWorkerRequest.RequestTraceIdentifier.ToString();
			}
			return null;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000A331 File Offset: 0x00008531
		bool AspNetDictionary.IPropertySource.TryGetWebSocketAccept(ref Action<IDictionary<string, object>, Func<IDictionary<string, object>, Task>> value)
		{
			if (this._appContext.WebSocketSupport && this._httpContext.IsWebSocketRequest)
			{
				value = new Action<IDictionary<string, object>, Func<IDictionary<string, object>, Task>>(this.DoWebSocketUpgrade);
				return true;
			}
			return false;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000A360 File Offset: 0x00008560
		private void DoWebSocketUpgrade(IDictionary<string, object> acceptOptions, Func<IDictionary<string, object>, Task> webSocketFunc)
		{
			if (webSocketFunc == null)
			{
				throw new ArgumentNullException("webSocketFunc");
			}
			this._env.ResponseStatusCode = 101;
			this._webSocketFunc = webSocketFunc;
			AspNetWebSocketOptions aspNetWebSocketOptions = new AspNetWebSocketOptions();
			aspNetWebSocketOptions.SubProtocol = OwinCallContext.GetWebSocketSubProtocol(this._env, acceptOptions);
			this.OnStart();
			this._httpContext.AcceptWebSocketRequest(new Func<AspNetWebSocketContext, Task>(this.AcceptCallback), aspNetWebSocketOptions);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000A51C File Offset: 0x0000871C
		private async Task AcceptCallback(AspNetWebSocketContext webSocketContext)
		{
			OwinWebSocketWrapper wrapper = null;
			try
			{
				wrapper = new OwinWebSocketWrapper(webSocketContext);
				await this._webSocketFunc(wrapper.Environment);
				wrapper.Dispose();
			}
			catch (Exception ex)
			{
				if (wrapper != null)
				{
					wrapper.Cancel();
					wrapper.Dispose();
				}
				OwinCallContext.Trace.WriteWarning(Resources.Trace_WebSocketException, ex);
				throw;
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000A56C File Offset: 0x0000876C
		private static string GetWebSocketSubProtocol(AspNetDictionary env, IDictionary<string, object> accpetOptions)
		{
			IDictionary<string, string[]> responseHeaders = env.ResponseHeaders;
			string text = null;
			string[] array;
			if (responseHeaders.TryGetValue("Sec-WebSocket-Protocol", out array) && array.Length > 0)
			{
				text = array[0];
				responseHeaders.Remove("Sec-WebSocket-Protocol");
			}
			if (accpetOptions != null && accpetOptions.ContainsKey("websocket.SubProtocol"))
			{
				text = accpetOptions.Get("websocket.SubProtocol", null);
			}
			return text;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000A5C5 File Offset: 0x000087C5
		private void DisableResponseCompression()
		{
			if (this._compressionDisabled)
			{
				return;
			}
			this.RemoveAcceptEncoding();
			this._httpResponse.CacheControl = "no-cache";
			this._httpResponse.AddHeader("Connection", "keep-alive");
			this._compressionDisabled = true;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000A604 File Offset: 0x00008804
		private void RemoveAcceptEncoding()
		{
			try
			{
				HttpWorkerRequest httpWorkerRequest = (HttpWorkerRequest)this._httpContext.GetService(typeof(HttpWorkerRequest));
				if (HttpRuntime.UsingIntegratedPipeline && OwinCallContext.IIS7RemoveHeader.Value != null)
				{
					OwinCallContext.IIS7RemoveHeader.Value(httpWorkerRequest);
				}
				else
				{
					try
					{
						this._httpRequest.Headers.Remove("Accept-Encoding");
					}
					catch (PlatformNotSupportedException)
					{
					}
				}
			}
			catch (NotImplementedException)
			{
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000A68C File Offset: 0x0000888C
		private static OwinCallContext.RemoveHeaderDel GetRemoveHeaderDelegate()
		{
			OwinCallContext.RemoveHeaderDel removeHeaderDel;
			try
			{
				Type type = typeof(HttpContext).Assembly.GetType("System.Web.Hosting.IIS7WorkerRequest");
				MethodInfo method = type.GetMethod("SetKnownRequestHeader", BindingFlags.Instance | BindingFlags.NonPublic);
				ParameterExpression parameterExpression = Expression.Parameter(typeof(HttpWorkerRequest));
				UnaryExpression unaryExpression = Expression.Convert(parameterExpression, type);
				MethodCallExpression methodCallExpression = Expression.Call(unaryExpression, method, Expression.Constant(22), Expression.Constant(null, typeof(string)), Expression.Constant(false));
				removeHeaderDel = Expression.Lambda<OwinCallContext.RemoveHeaderDel>(methodCallExpression, new ParameterExpression[] { parameterExpression }).Compile();
			}
			catch (Exception)
			{
				removeHeaderDel = null;
			}
			return removeHeaderDel;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000A740 File Offset: 0x00008940
		internal OwinCallContext(OwinAppContext appContext, RequestContext requestContext, string requestPathBase, string requestPath, AsyncCallback cb, object extraData)
		{
			this._appContext = appContext;
			this._requestContext = requestContext;
			this._requestPathBase = requestPathBase;
			this._requestPath = requestPath;
			this.AsyncResult = new CallContextAsyncResult(this, cb, extraData);
			this._httpContext = this._requestContext.HttpContext;
			this._httpRequest = this._httpContext.Request;
			this._httpResponse = this._httpContext.Response;
			this._disconnectWatcher = new DisconnectWatcher(this._httpResponse);
			this.RegisterForOnSendingHeaders();
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000190 RID: 400 RVA: 0x0000A7E0 File Offset: 0x000089E0
		internal AspNetDictionary Environment
		{
			get
			{
				return this._env;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000191 RID: 401 RVA: 0x0000A7E8 File Offset: 0x000089E8
		// (set) Token: 0x06000192 RID: 402 RVA: 0x0000A7F0 File Offset: 0x000089F0
		internal CallContextAsyncResult AsyncResult { get; private set; }

		// Token: 0x06000193 RID: 403 RVA: 0x0000A860 File Offset: 0x00008A60
		internal void Execute()
		{
			this.CreateEnvironment();
			this._completedSynchronouslyThreadId = Thread.CurrentThread.ManagedThreadId;
			try
			{
				this._appContext.AppFunc(this._env).ContinueWith(delegate(Task appTask)
				{
					if (appTask.IsFaulted)
					{
						if (!this.TryRelayExceptionToIntegratedPipeline(false, appTask.Exception))
						{
							this.Complete(ErrorState.Capture(appTask.Exception));
							return;
						}
					}
					else if (appTask.IsCanceled)
					{
						Exception ex = new TaskCanceledException(appTask);
						if (!this.TryRelayExceptionToIntegratedPipeline(false, ex))
						{
							this.Complete(ErrorState.Capture(ex));
							return;
						}
					}
					else
					{
						this.OnEnd();
					}
				});
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				this._completedSynchronouslyThreadId = int.MinValue;
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000A8E4 File Offset: 0x00008AE4
		internal bool TryRelayExceptionToIntegratedPipeline(bool sync, Exception ex)
		{
			object obj;
			if (this.Environment.TryGetValue("integratedpipeline.Context", out obj))
			{
				IntegratedPipelineContext integratedPipelineContext = obj as IntegratedPipelineContext;
				if (integratedPipelineContext != null)
				{
					TaskCompletionSource<object> taskCompletionSource = integratedPipelineContext.TakeLastCompletionSource();
					taskCompletionSource.TrySetException(ex);
					this.AsyncResult.Complete(sync, null);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000A930 File Offset: 0x00008B30
		private X509Certificate LoadClientCert()
		{
			if (this._httpContext.Request.IsSecureConnection)
			{
				try
				{
					if (this._httpContext.Request.ClientCertificate != null && this._httpContext.Request.ClientCertificate.IsPresent)
					{
						return new X509Certificate2(this._httpContext.Request.ClientCertificate.Certificate);
					}
				}
				catch (CryptographicException ex)
				{
					OwinCallContext.Trace.WriteError(Resources.Trace_ClientCertException, ex);
				}
			}
			return null;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000A9C0 File Offset: 0x00008BC0
		private Task LoadClientCertAsync()
		{
			try
			{
				if (this._httpContext.Request.ClientCertificate != null && this._httpContext.Request.ClientCertificate.IsPresent)
				{
					this._env.ClientCert = new X509Certificate2(this._httpContext.Request.ClientCertificate.Certificate);
				}
			}
			catch (CryptographicException ex)
			{
				OwinCallContext.Trace.WriteError(Resources.Trace_ClientCertException, ex);
			}
			return Utils.CompletedTask;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000AA48 File Offset: 0x00008C48
		private Task SendFileAsync(string name, long offset, long? count, CancellationToken cancel)
		{
			if (cancel.IsCancellationRequested)
			{
				return Utils.CancelledTask;
			}
			Task task;
			try
			{
				this.OnStart();
				this._httpContext.Response.TransmitFile(name, offset, count ?? (-1L));
				task = Utils.CompletedTask;
			}
			catch (Exception ex)
			{
				task = Utils.CreateFaultedTask(ex);
			}
			return task;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000AAC0 File Offset: 0x00008CC0
		private void RegisterForOnSendingHeaders()
		{
			if (OwinCallContext.OnSendingHeadersRegister != null && OwinCallContext.PushPromiseMethod != null)
			{
				try
				{
					MethodBase onSendingHeadersRegister = OwinCallContext.OnSendingHeadersRegister;
					object httpResponse = this._httpResponse;
					object[] array = new object[1];
					array[0] = new Action<HttpContextBase>(delegate(HttpContextBase _)
					{
						this.OnStart();
					});
					onSendingHeadersRegister.Invoke(httpResponse, array);
				}
				catch (TargetInvocationException)
				{
				}
			}
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000AB2C File Offset: 0x00008D2C
		public void OnStart()
		{
			Exception ex = LazyInitializer.EnsureInitialized<Exception>(ref this._startException, ref this._startCalled, ref this._startLock, new Func<Exception>(this.StartOnce));
			if (ex != null)
			{
				throw new InvalidOperationException(string.Empty, ex);
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000AB6C File Offset: 0x00008D6C
		private Exception StartOnce()
		{
			try
			{
				this._sendingHeadersEvent.Fire();
				this._headersSent = true;
			}
			catch (Exception ex)
			{
				return ex;
			}
			return null;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000ABA8 File Offset: 0x00008DA8
		public void OnEnd()
		{
			try
			{
				this.OnStart();
			}
			catch (Exception ex)
			{
				this.Complete(ErrorState.Capture(ex));
				return;
			}
			this.Complete();
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000ABE4 File Offset: 0x00008DE4
		private void Complete()
		{
			this.AsyncResult.Complete(this._completedSynchronouslyThreadId == Thread.CurrentThread.ManagedThreadId, null);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000AC04 File Offset: 0x00008E04
		private void Complete(ErrorState errorState)
		{
			this.Complete(this._completedSynchronouslyThreadId == Thread.CurrentThread.ManagedThreadId, errorState);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000AC1F File Offset: 0x00008E1F
		internal void Complete(bool sync, ErrorState errorState)
		{
			this.AbortIfHeaderSent();
			this.AsyncResult.Complete(sync, errorState);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000AC34 File Offset: 0x00008E34
		internal void AbortIfHeaderSent()
		{
			if (OwinCallContext.CheckHeadersWritten != null)
			{
				try
				{
					bool flag = (bool)OwinCallContext.CheckHeadersWritten.Invoke(this._httpResponse, null);
					if (flag)
					{
						this._httpRequest.Abort();
					}
					return;
				}
				catch (TargetInvocationException)
				{
				}
			}
			if (this._headersSent)
			{
				this._httpRequest.Abort();
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000AC9C File Offset: 0x00008E9C
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000ACA5 File Offset: 0x00008EA5
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this._disconnectWatcher.Dispose();
			}
		}

		// Token: 0x04000098 RID: 152
		private const string IIS7WorkerRequestTypeName = "System.Web.Hosting.IIS7WorkerRequest";

		// Token: 0x04000099 RID: 153
		private const string TraceName = "Microsoft.Owin.Host.SystemWeb.OwinCallContext";

		// Token: 0x0400009A RID: 154
		private Func<IDictionary<string, object>, Task> _webSocketFunc;

		// Token: 0x0400009B RID: 155
		private static readonly Lazy<OwinCallContext.RemoveHeaderDel> IIS7RemoveHeader = new Lazy<OwinCallContext.RemoveHeaderDel>(new Func<OwinCallContext.RemoveHeaderDel>(OwinCallContext.GetRemoveHeaderDelegate));

		// Token: 0x0400009C RID: 156
		private bool _compressionDisabled;

		// Token: 0x0400009D RID: 157
		private static readonly ITrace Trace = TraceFactory.Create("Microsoft.Owin.Host.SystemWeb.OwinCallContext");

		// Token: 0x0400009E RID: 158
		private static readonly MethodInfo OnSendingHeadersRegister = typeof(HttpResponseBase).GetMethod("AddOnSendingHeaders");

		// Token: 0x0400009F RID: 159
		private static readonly PropertyInfo HeadersWrittenProperty = typeof(HttpResponseBase).GetProperty("HeadersWritten");

		// Token: 0x040000A0 RID: 160
		private static readonly MethodInfo CheckHeadersWritten = ((OwinCallContext.HeadersWrittenProperty != null) ? OwinCallContext.HeadersWrittenProperty.GetMethod : null);

		// Token: 0x040000A1 RID: 161
		private static readonly MethodInfo PushPromiseMethod = typeof(HttpResponseBase).GetMethods().FirstOrDefault<MethodInfo>((MethodInfo info) => info.Name.Equals("PushPromise"));

		// Token: 0x040000A2 RID: 162
		private readonly SendingHeadersEvent _sendingHeadersEvent = new SendingHeadersEvent();

		// Token: 0x040000A3 RID: 163
		private readonly OwinAppContext _appContext;

		// Token: 0x040000A4 RID: 164
		private readonly RequestContext _requestContext;

		// Token: 0x040000A5 RID: 165
		private readonly string _requestPathBase;

		// Token: 0x040000A6 RID: 166
		private readonly string _requestPath;

		// Token: 0x040000A7 RID: 167
		private readonly HttpContextBase _httpContext;

		// Token: 0x040000A8 RID: 168
		private readonly HttpRequestBase _httpRequest;

		// Token: 0x040000A9 RID: 169
		private readonly HttpResponseBase _httpResponse;

		// Token: 0x040000AA RID: 170
		private int _completedSynchronouslyThreadId;

		// Token: 0x040000AB RID: 171
		private AspNetDictionary _env;

		// Token: 0x040000AC RID: 172
		private DisconnectWatcher _disconnectWatcher;

		// Token: 0x040000AD RID: 173
		private Exception _startException;

		// Token: 0x040000AE RID: 174
		private bool _startCalled;

		// Token: 0x040000AF RID: 175
		private object _startLock = new object();

		// Token: 0x040000B0 RID: 176
		private bool _headersSent;

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x060001A8 RID: 424
		private delegate void RemoveHeaderDel(HttpWorkerRequest workerRequest);
	}
}
