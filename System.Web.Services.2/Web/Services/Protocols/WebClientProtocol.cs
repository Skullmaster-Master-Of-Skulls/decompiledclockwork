using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.Services.Diagnostics;

namespace System.Web.Services.Protocols
{
	/// <summary>Specifies the base class for all XML Web service client proxies created using ASP.NET.</summary>
	// Token: 0x020000C6 RID: 198
	[ComVisible(true)]
	public abstract class WebClientProtocol : Component
	{
		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x000367C4 File Offset: 0x000349C4
		internal static object InternalSyncObject
		{
			get
			{
				if (WebClientProtocol.s_InternalSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref WebClientProtocol.s_InternalSyncObject, obj, null);
				}
				return WebClientProtocol.s_InternalSyncObject;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.WebClientProtocol" /> class.</summary>
		// Token: 0x060006DC RID: 1756 RVA: 0x000367FC File Offset: 0x000349FC
		protected WebClientProtocol()
		{
			this.timeout = 100000;
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0003682C File Offset: 0x00034A2C
		internal WebClientProtocol(WebClientProtocol protocol)
		{
			this.credentials = protocol.credentials;
			this.uri = protocol.uri;
			this.timeout = protocol.timeout;
			this.connectionGroupName = protocol.connectionGroupName;
			this.requestEncoding = protocol.requestEncoding;
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x00036896 File Offset: 0x00034A96
		internal static RequestCachePolicy BypassCache
		{
			get
			{
				if (WebClientProtocol.bypassCache == null)
				{
					WebClientProtocol.bypassCache = new RequestCachePolicy(RequestCacheLevel.BypassCache);
				}
				return WebClientProtocol.bypassCache;
			}
		}

		/// <summary>Gets or sets security credentials for XML Web service client authentication.</summary>
		/// <returns>The <see cref="T:System.Net.ICredentials" /> for the XML Web service client.</returns>
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x000368AF File Offset: 0x00034AAF
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x000368B7 File Offset: 0x00034AB7
		public ICredentials Credentials
		{
			get
			{
				return this.credentials;
			}
			set
			{
				this.credentials = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to set the <see cref="P:System.Web.Services.Protocols.WebClientProtocol.Credentials" /> property to the value of the <see cref="P:System.Net.CredentialCache.DefaultCredentials" /> property.</summary>
		/// <returns>
		///     <see langword="true" /> if the Credentials property is set to the value of the <see cref="P:System.Net.CredentialCache.DefaultCredentials" /> property; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x000368C0 File Offset: 0x00034AC0
		// (set) Token: 0x060006E2 RID: 1762 RVA: 0x000368D2 File Offset: 0x00034AD2
		public bool UseDefaultCredentials
		{
			get
			{
				return this.credentials == CredentialCache.DefaultCredentials;
			}
			set
			{
				this.credentials = (value ? CredentialCache.DefaultCredentials : null);
			}
		}

		/// <summary>Gets or sets the name of the connection group for the request.</summary>
		/// <returns>The name of the connection group. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x000368E5 File Offset: 0x00034AE5
		// (set) Token: 0x060006E4 RID: 1764 RVA: 0x000368FB File Offset: 0x00034AFB
		[DefaultValue("")]
		public string ConnectionGroupName
		{
			get
			{
				if (this.connectionGroupName != null)
				{
					return this.connectionGroupName;
				}
				return string.Empty;
			}
			set
			{
				this.connectionGroupName = value;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00036904 File Offset: 0x00034B04
		// (set) Token: 0x060006E6 RID: 1766 RVA: 0x0003690C File Offset: 0x00034B0C
		internal WebRequest PendingSyncRequest
		{
			get
			{
				return this.pendingSyncRequest;
			}
			set
			{
				this.pendingSyncRequest = value;
			}
		}

		/// <summary>Gets or sets whether pre-authentication is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> to pre-authenticate the request; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00036915 File Offset: 0x00034B15
		// (set) Token: 0x060006E8 RID: 1768 RVA: 0x0003691D File Offset: 0x00034B1D
		[DefaultValue(false)]
		[WebServicesDescription("ClientProtocolPreAuthenticate")]
		public bool PreAuthenticate
		{
			get
			{
				return this.preAuthenticate;
			}
			set
			{
				this.preAuthenticate = value;
			}
		}

		/// <summary>Gets or sets the base URL of the XML Web service the client is requesting.</summary>
		/// <returns>The base URL of the XML Web service the client is requesting. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00036926 File Offset: 0x00034B26
		// (set) Token: 0x060006EA RID: 1770 RVA: 0x00036947 File Offset: 0x00034B47
		[DefaultValue("")]
		[SettingsBindable(true)]
		[WebServicesDescription("ClientProtocolUrl")]
		public string Url
		{
			get
			{
				if (!(this.uri == null))
				{
					return this.uri.ToString();
				}
				return string.Empty;
			}
			set
			{
				this.uri = new Uri(value);
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00036955 File Offset: 0x00034B55
		internal Hashtable AsyncInvokes
		{
			get
			{
				return this.asyncInvokes;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x0003695D File Offset: 0x00034B5D
		internal object NullToken
		{
			get
			{
				return this.nullToken;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x00036965 File Offset: 0x00034B65
		// (set) Token: 0x060006EE RID: 1774 RVA: 0x0003696D File Offset: 0x00034B6D
		internal Uri Uri
		{
			get
			{
				return this.uri;
			}
			set
			{
				this.uri = value;
			}
		}

		/// <summary>The <see cref="T:System.Text.Encoding" /> used to make the client request to the XML Web service.</summary>
		/// <returns>The character encoding for the client request. The default is <see langword="null" />, which uses the default encoding for the underlying transport and protocol.</returns>
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x00036976 File Offset: 0x00034B76
		// (set) Token: 0x060006F0 RID: 1776 RVA: 0x0003697E File Offset: 0x00034B7E
		[DefaultValue(null)]
		[SettingsBindable(true)]
		[WebServicesDescription("ClientProtocolEncoding")]
		public Encoding RequestEncoding
		{
			get
			{
				return this.requestEncoding;
			}
			set
			{
				this.requestEncoding = value;
			}
		}

		/// <summary>Indicates the time an XML Web service client waits for the reply to a synchronous XML Web service request to arrive (in milliseconds).</summary>
		/// <returns>The time out, in milliseconds, for synchronous calls to the XML Web service. The default is 100000 milliseconds.</returns>
		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x00036987 File Offset: 0x00034B87
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x0003698F File Offset: 0x00034B8F
		[DefaultValue(100000)]
		[SettingsBindable(true)]
		[WebServicesDescription("ClientProtocolTimeout")]
		public int Timeout
		{
			get
			{
				return this.timeout;
			}
			set
			{
				this.timeout = ((value < -1) ? (-1) : value);
			}
		}

		/// <summary>Cancels a request to an XML Web service method.</summary>
		// Token: 0x060006F3 RID: 1779 RVA: 0x000369A0 File Offset: 0x00034BA0
		public virtual void Abort()
		{
			WebRequest webRequest = this.PendingSyncRequest;
			if (webRequest != null)
			{
				webRequest.Abort();
			}
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x000369C0 File Offset: 0x00034BC0
		internal IAsyncResult BeginSend(Uri requestUri, WebClientAsyncResult asyncResult, bool callWriteAsyncRequest)
		{
			if (WebClientProtocol.readResponseAsyncCallback == null)
			{
				object internalSyncObject = WebClientProtocol.InternalSyncObject;
				lock (internalSyncObject)
				{
					if (WebClientProtocol.readResponseAsyncCallback == null)
					{
						WebClientProtocol.getRequestStreamAsyncCallback = new AsyncCallback(WebClientProtocol.GetRequestStreamAsyncCallback);
						WebClientProtocol.getResponseAsyncCallback = new AsyncCallback(WebClientProtocol.GetResponseAsyncCallback);
						WebClientProtocol.readResponseAsyncCallback = new AsyncCallback(WebClientProtocol.ReadResponseAsyncCallback);
					}
				}
			}
			WebRequest webRequest = this.GetWebRequest(requestUri);
			asyncResult.Request = webRequest;
			this.InitializeAsyncRequest(webRequest, asyncResult.InternalAsyncState);
			if (callWriteAsyncRequest)
			{
				webRequest.BeginGetRequestStream(WebClientProtocol.getRequestStreamAsyncCallback, asyncResult);
			}
			else
			{
				webRequest.BeginGetResponse(WebClientProtocol.getResponseAsyncCallback, asyncResult);
			}
			if (!asyncResult.IsCompleted)
			{
				asyncResult.CombineCompletedSynchronously(false);
			}
			return asyncResult;
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00036A8C File Offset: 0x00034C8C
		private static void ProcessAsyncException(WebClientAsyncResult client, Exception e, string method)
		{
			if (Tracing.On)
			{
				Tracing.ExceptionCatch(TraceEventType.Error, typeof(WebClientProtocol), method, e);
			}
			WebException ex = e as WebException;
			if (ex != null && ex.Response != null)
			{
				client.Response = ex.Response;
				return;
			}
			if (client.IsCompleted)
			{
				throw new InvalidOperationException(Res.GetString("ThereWasAnErrorDuringAsyncProcessing"), e);
			}
			client.Complete(e);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00036AF4 File Offset: 0x00034CF4
		private static void GetRequestStreamAsyncCallback(IAsyncResult asyncResult)
		{
			WebClientAsyncResult webClientAsyncResult = (WebClientAsyncResult)asyncResult.AsyncState;
			webClientAsyncResult.CombineCompletedSynchronously(asyncResult.CompletedSynchronously);
			bool flag = true;
			try
			{
				Stream stream = webClientAsyncResult.Request.EndGetRequestStream(asyncResult);
				flag = false;
				try
				{
					webClientAsyncResult.ClientProtocol.AsyncBufferedSerialize(webClientAsyncResult.Request, stream, webClientAsyncResult.InternalAsyncState);
				}
				finally
				{
					stream.Close();
				}
				webClientAsyncResult.Request.BeginGetResponse(WebClientProtocol.getResponseAsyncCallback, webClientAsyncResult);
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				WebClientProtocol.ProcessAsyncException(webClientAsyncResult, ex, "GetRequestStreamAsyncCallback");
				if (flag)
				{
					WebException ex2 = ex as WebException;
					if (ex2 != null && ex2.Response != null)
					{
						webClientAsyncResult.Complete(ex);
					}
				}
			}
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00036BC4 File Offset: 0x00034DC4
		private static void GetResponseAsyncCallback(IAsyncResult asyncResult)
		{
			WebClientAsyncResult webClientAsyncResult = (WebClientAsyncResult)asyncResult.AsyncState;
			webClientAsyncResult.CombineCompletedSynchronously(asyncResult.CompletedSynchronously);
			try
			{
				webClientAsyncResult.Response = webClientAsyncResult.ClientProtocol.GetWebResponse(webClientAsyncResult.Request, asyncResult);
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				WebClientProtocol.ProcessAsyncException(webClientAsyncResult, ex, "GetResponseAsyncCallback");
				if (webClientAsyncResult.Response == null)
				{
					return;
				}
			}
			WebClientProtocol.ReadAsyncResponse(webClientAsyncResult);
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00036C4C File Offset: 0x00034E4C
		private static void ReadAsyncResponse(WebClientAsyncResult client)
		{
			if (client.Response.ContentLength == 0L)
			{
				client.Complete();
				return;
			}
			try
			{
				client.ResponseStream = client.Response.GetResponseStream();
				WebClientProtocol.ReadAsyncResponseStream(client);
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				WebClientProtocol.ProcessAsyncException(client, ex, "ReadAsyncResponse");
			}
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00036CC0 File Offset: 0x00034EC0
		private static void ReadAsyncResponseStream(WebClientAsyncResult client)
		{
			for (;;)
			{
				byte[] array = client.Buffer;
				long contentLength = client.Response.ContentLength;
				if (array == null)
				{
					array = (client.Buffer = new byte[(contentLength == -1L) ? 1024L : contentLength]);
				}
				else if (contentLength != -1L && contentLength > (long)array.Length)
				{
					array = (client.Buffer = new byte[contentLength]);
				}
				IAsyncResult asyncResult = client.ResponseStream.BeginRead(array, 0, array.Length, WebClientProtocol.readResponseAsyncCallback, client);
				if (!asyncResult.CompletedSynchronously)
				{
					break;
				}
				if (WebClientProtocol.ProcessAsyncResponseStreamResult(client, asyncResult))
				{
					return;
				}
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00036D4C File Offset: 0x00034F4C
		private static bool ProcessAsyncResponseStreamResult(WebClientAsyncResult client, IAsyncResult asyncResult)
		{
			int num = client.ResponseStream.EndRead(asyncResult);
			long contentLength = client.Response.ContentLength;
			bool flag;
			if (contentLength > 0L && (long)num == contentLength)
			{
				client.ResponseBufferedStream = new MemoryStream(client.Buffer);
				flag = true;
			}
			else if (num > 0)
			{
				if (client.ResponseBufferedStream == null)
				{
					int num2 = (int)((contentLength == -1L) ? ((long)client.Buffer.Length) : contentLength);
					client.ResponseBufferedStream = new MemoryStream(num2);
				}
				client.ResponseBufferedStream.Write(client.Buffer, 0, num);
				flag = false;
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				client.Complete();
			}
			return flag;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00036DE0 File Offset: 0x00034FE0
		private static void ReadResponseAsyncCallback(IAsyncResult asyncResult)
		{
			WebClientAsyncResult webClientAsyncResult = (WebClientAsyncResult)asyncResult.AsyncState;
			webClientAsyncResult.CombineCompletedSynchronously(asyncResult.CompletedSynchronously);
			if (asyncResult.CompletedSynchronously)
			{
				return;
			}
			try
			{
				if (!WebClientProtocol.ProcessAsyncResponseStreamResult(webClientAsyncResult, asyncResult))
				{
					WebClientProtocol.ReadAsyncResponseStream(webClientAsyncResult);
				}
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				WebClientProtocol.ProcessAsyncException(webClientAsyncResult, ex, "ReadResponseAsyncCallback");
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00036E5C File Offset: 0x0003505C
		internal void NotifyClientCallOut(WebRequest request)
		{
			if (RemoteDebugger.IsClientCallOutEnabled())
			{
				this.debugger = new RemoteDebugger();
				this.debugger.NotifyClientCallOut(request);
				return;
			}
			this.debugger = null;
		}

		/// <summary>Creates a <see cref="T:System.Net.WebRequest" /> instance for the specified <paramref name="uri" />. This protected method is called by the XML Web service client infrastructure to get a new <see cref="T:System.Net.WebRequest" /> transport object to transmit the XML Web service request.</summary>
		/// <param name="uri">The <see cref="T:System.Uri" /> to use when creating the <see cref="T:System.Net.WebRequest" />. </param>
		/// <returns>The <see cref="T:System.Net.WebRequest" /> instance.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <paramref name="uri" /> parameter is <see langword="null" />. </exception>
		// Token: 0x060006FD RID: 1789 RVA: 0x00036E84 File Offset: 0x00035084
		protected virtual WebRequest GetWebRequest(Uri uri)
		{
			if (uri == null)
			{
				throw new InvalidOperationException(Res.GetString("WebMissingPath"));
			}
			WebRequest webRequest = WebRequest.Create(uri);
			this.PendingSyncRequest = webRequest;
			webRequest.Timeout = this.timeout;
			webRequest.ConnectionGroupName = this.connectionGroupName;
			webRequest.Credentials = this.Credentials;
			webRequest.PreAuthenticate = this.PreAuthenticate;
			webRequest.CachePolicy = WebClientProtocol.BypassCache;
			return webRequest;
		}

		/// <summary>Returns a response from a synchronous request to an XML Web service method.</summary>
		/// <param name="request">The <see cref="T:System.Net.WebRequest" /> to get the response from. </param>
		/// <returns>A response from a synchronous request to an XML Web service method.</returns>
		/// <exception cref="T:System.Net.WebException">If <see cref="M:System.Web.Services.Protocols.WebClientProtocol.Abort" /> is invoked prior to calling <see cref="M:System.Web.Services.Protocols.WebClientProtocol.GetWebResponse(System.Net.WebRequest)" />. </exception>
		// Token: 0x060006FE RID: 1790 RVA: 0x00036EF4 File Offset: 0x000350F4
		protected virtual WebResponse GetWebResponse(WebRequest request)
		{
			TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "GetWebResponse", new object[0]) : null);
			WebResponse webResponse = null;
			try
			{
				if (Tracing.On)
				{
					Tracing.Enter("WebRequest.GetResponse", traceMethod, new TraceMethod(request, "GetResponse", new object[0]));
				}
				webResponse = request.GetResponse();
				if (Tracing.On)
				{
					Tracing.Exit("WebRequest.GetResponse", traceMethod);
				}
			}
			catch (WebException ex)
			{
				if (ex.Response == null)
				{
					throw ex;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Error, this, "GetWebResponse", ex);
				}
				webResponse = ex.Response;
			}
			finally
			{
				if (this.debugger != null)
				{
					this.debugger.NotifyClientCallReturn(webResponse);
				}
			}
			return webResponse;
		}

		/// <summary>Returns a response from an asynchronous request to an XML Web service method. This protected method is called by the XML Web service client infrastructure to get the response from an asynchronous XML Web service request.</summary>
		/// <param name="request">The <see cref="T:System.Net.WebRequest" /> to get the response from. </param>
		/// <param name="result">The <see cref="T:System.IAsyncResult" /> to pass to <see cref="M:System.Net.HttpWebRequest.EndGetResponse(System.IAsyncResult)" /> when the response has completed. </param>
		/// <returns>A response from an asynchronous request to an XML Web service method.</returns>
		/// <exception cref="T:System.Net.WebException">If <see cref="M:System.Web.Services.Protocols.WebClientProtocol.Abort" /> is invoked prior to calling <see cref="M:System.Web.Services.Protocols.WebClientProtocol.GetWebResponse(System.Net.WebRequest)" />. </exception>
		// Token: 0x060006FF RID: 1791 RVA: 0x00036FB8 File Offset: 0x000351B8
		protected virtual WebResponse GetWebResponse(WebRequest request, IAsyncResult result)
		{
			WebResponse webResponse = request.EndGetResponse(result);
			if (webResponse != null && this.debugger != null)
			{
				this.debugger.NotifyClientCallReturn(webResponse);
			}
			return webResponse;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0000722D File Offset: 0x0000542D
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		internal virtual void InitializeAsyncRequest(WebRequest request, object internalAsyncState)
		{
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00036FE5 File Offset: 0x000351E5
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		internal virtual void AsyncBufferedSerialize(WebRequest request, Stream requestStream, object internalAsyncState)
		{
			throw new NotSupportedException(Res.GetString("ProtocolDoesNotAsyncSerialize"));
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00036FF8 File Offset: 0x000351F8
		internal WebResponse EndSend(IAsyncResult asyncResult, ref object internalAsyncState, ref Stream responseStream)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException(Res.GetString("WebNullAsyncResultInEnd"));
			}
			WebClientAsyncResult webClientAsyncResult = (WebClientAsyncResult)asyncResult;
			if (webClientAsyncResult.EndSendCalled)
			{
				throw new InvalidOperationException(Res.GetString("CanTCallTheEndMethodOfAnAsyncCallMoreThan"));
			}
			webClientAsyncResult.EndSendCalled = true;
			WebResponse webResponse = webClientAsyncResult.WaitForResponse();
			internalAsyncState = webClientAsyncResult.InternalAsyncState;
			responseStream = webClientAsyncResult.ResponseBufferedStream;
			return webResponse;
		}

		/// <summary>Gets an instance of a client protocol handler from the cache.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the client protocol handler to be returned from the cache.</param>
		/// <returns>An instance of a client protocol handler from the cache.</returns>
		// Token: 0x06000703 RID: 1795 RVA: 0x00037056 File Offset: 0x00035256
		protected static object GetFromCache(Type type)
		{
			return WebClientProtocol.cache[type];
		}

		/// <summary>Add an instance of the client protocol handler to the cache.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the client protocol handler..</param>
		/// <param name="value">The client protocol handler to be added to the cache.</param>
		// Token: 0x06000704 RID: 1796 RVA: 0x00037063 File Offset: 0x00035263
		protected static void AddToCache(Type type, object value)
		{
			WebClientProtocol.cache.Add(type, value);
		}

		// Token: 0x040004B0 RID: 1200
		private static AsyncCallback getRequestStreamAsyncCallback;

		// Token: 0x040004B1 RID: 1201
		private static AsyncCallback getResponseAsyncCallback;

		// Token: 0x040004B2 RID: 1202
		private static volatile AsyncCallback readResponseAsyncCallback;

		// Token: 0x040004B3 RID: 1203
		private static ClientTypeCache cache = new ClientTypeCache();

		// Token: 0x040004B4 RID: 1204
		private static RequestCachePolicy bypassCache;

		// Token: 0x040004B5 RID: 1205
		private ICredentials credentials;

		// Token: 0x040004B6 RID: 1206
		private bool preAuthenticate;

		// Token: 0x040004B7 RID: 1207
		private Uri uri;

		// Token: 0x040004B8 RID: 1208
		private int timeout;

		// Token: 0x040004B9 RID: 1209
		private string connectionGroupName;

		// Token: 0x040004BA RID: 1210
		private Encoding requestEncoding;

		// Token: 0x040004BB RID: 1211
		private RemoteDebugger debugger;

		// Token: 0x040004BC RID: 1212
		private WebRequest pendingSyncRequest;

		// Token: 0x040004BD RID: 1213
		private object nullToken = new object();

		// Token: 0x040004BE RID: 1214
		private Hashtable asyncInvokes = Hashtable.Synchronized(new Hashtable());

		// Token: 0x040004BF RID: 1215
		private static object s_InternalSyncObject;
	}
}
