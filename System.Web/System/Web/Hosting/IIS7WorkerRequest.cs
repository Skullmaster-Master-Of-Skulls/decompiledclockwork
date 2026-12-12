using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web.Configuration;
using System.Web.Management;
using System.Web.Security;
using System.Web.Util;
using System.Web.WebSockets;
using Microsoft.Win32.SafeHandles;

namespace System.Web.Hosting
{
	// Token: 0x020007B0 RID: 1968
	internal sealed class IIS7WorkerRequest : HttpWorkerRequest
	{
		// Token: 0x06005DAE RID: 23982 RVA: 0x0014494C File Offset: 0x00142B4C
		internal IIS7WorkerRequest(IntPtr requestContext, bool etwProviderEnabled)
		{
			PerfCounters.IncrementCounter(AppPerfCounter.REQUESTS_TOTAL);
			if (IntPtr.Zero == requestContext)
			{
				throw new ArgumentNullException("requestContext");
			}
			this._context = requestContext;
			this._traceEnabled = etwProviderEnabled;
			if (this._traceEnabled)
			{
				EtwTrace.TraceEnableCheck(EtwTraceConfigType.IIS7_INTEGRATED, requestContext);
				UnsafeIISMethods.MgdGetRequestTraceGuid(this._context, out this._traceId);
				if (EtwTrace.IsTraceEnabled(5, 1))
				{
					EtwTrace.Trace(EtwTraceType.ETW_TYPE_APPDOMAIN_ENTER, this, Thread.GetDomain().FriendlyName);
				}
			}
		}

		// Token: 0x17001B54 RID: 6996
		// (get) Token: 0x06005DAF RID: 23983 RVA: 0x001449DD File Offset: 0x00142BDD
		internal IntPtr RequestContext
		{
			get
			{
				if (this._context == IntPtr.Zero)
				{
					return IntPtr.Zero;
				}
				return this._context;
			}
		}

		// Token: 0x06005DB0 RID: 23984 RVA: 0x00144A00 File Offset: 0x00142C00
		internal unsafe void ReadRequestBasics()
		{
			IntPtr intPtr;
			int num2;
			IntPtr intPtr2;
			int num3;
			IntPtr intPtr3;
			IntPtr intPtr4;
			int num = UnsafeIISMethods.MgdGetRequestBasics(this._context, out this._contentType, out this._contentTotalLength, out intPtr, out num2, out intPtr2, out num3, out intPtr3, out intPtr4);
			Misc.ThrowIfFailedHr(num);
			this._cacheUrl = ((num3 <= 0) ? null : StringUtil.StringFromWCharPtr(intPtr2, num3));
			this._pathTranslated = ((num2 <= 0) ? string.Empty : StringUtil.StringFromWCharPtr(intPtr, num2));
			if (intPtr3 != IntPtr.Zero)
			{
				this._httpVerb = new string((sbyte*)(void*)intPtr3);
			}
			this._pCookedUrl = intPtr4;
			this._path = this.GetUriPathInternal(true, false);
			this._filePath = this.GetUriPathInternal(false, false);
			int num4 = this._path.Length - this._filePath.Length;
			if (num4 > 0)
			{
				this._pathInfo = this._path.Substring(this._filePath.Length);
				int num5 = this._pathTranslated.Length - num4;
				if (num5 > 0)
				{
					this._pathTranslated = this._pathTranslated.Substring(0, num5);
				}
			}
			else
			{
				this._filePath = this._path;
				this._pathInfo = string.Empty;
			}
			this._queryString = this.GetQueryString();
		}

		// Token: 0x06005DB1 RID: 23985 RVA: 0x00144B34 File Offset: 0x00142D34
		internal static IIS7WorkerRequest CreateWorkerRequest(IntPtr requestContext, bool etwProviderEnabled)
		{
			IIS7WorkerRequest iis7WorkerRequest = new IIS7WorkerRequest(requestContext, etwProviderEnabled);
			if (iis7WorkerRequest != null)
			{
				iis7WorkerRequest.Initialize();
			}
			return iis7WorkerRequest;
		}

		// Token: 0x06005DB2 RID: 23986 RVA: 0x00144B54 File Offset: 0x00142D54
		internal void InitAppVars()
		{
			IntPtr intPtr;
			int num2;
			IntPtr intPtr2;
			int num3;
			int num = UnsafeIISMethods.MgdGetApplicationInfo(this._context, out intPtr, out num2, out intPtr2, out num3);
			if (num < 0)
			{
				throw new HttpException(SR.GetString("Cannot_retrieve_request_data"));
			}
			this._appPath = StringUtil.StringFromWCharPtr(intPtr, num2);
			this._appPathTranslated = StringUtil.StringFromWCharPtr(intPtr2, num3);
			if (this._appPathTranslated != null && this._appPathTranslated.Length > 2 && !StringUtil.StringEndsWith(this._appPathTranslated, '\\'))
			{
				this._appPathTranslated += "\\";
			}
		}

		// Token: 0x06005DB3 RID: 23987 RVA: 0x00144BE0 File Offset: 0x00142DE0
		internal void Initialize()
		{
			this.ReadRequestBasics();
			this.InitAppVars();
		}

		// Token: 0x06005DB4 RID: 23988 RVA: 0x00144BF0 File Offset: 0x00142DF0
		internal void Dispose()
		{
			object disposeLockObj = this._disposeLockObj;
			IntPtr context;
			CancellationTokenHelper clientDisconnectTokenHelper;
			lock (disposeLockObj)
			{
				context = this._context;
				this._context = IntPtr.Zero;
				this._pCookedUrl = IntPtr.Zero;
				clientDisconnectTokenHelper = this._clientDisconnectTokenHelper;
			}
			if (clientDisconnectTokenHelper != null)
			{
				if (context != IntPtr.Zero)
				{
					bool flag2;
					int num = UnsafeIISMethods.MgdConfigureAsyncDisconnectNotification(context, false, out flag2);
				}
				clientDisconnectTokenHelper.Dispose();
			}
			if (this._channelBindingToken != null && !this._channelBindingToken.IsInvalid)
			{
				this._channelBindingToken.Dispose();
			}
		}

		// Token: 0x06005DB5 RID: 23989 RVA: 0x00144C90 File Offset: 0x00142E90
		internal override void RaiseTraceEvent(IntegratedTraceType traceType, string eventData)
		{
			if (this._traceEnabled && this._context != IntPtr.Zero)
			{
				int num = ((traceType < IntegratedTraceType.DiagCritical) ? 4 : 2);
				if (EtwTrace.IsTraceEnabled(EtwTrace.InferVerbosity(traceType), num))
				{
					string text = (string.IsNullOrEmpty(eventData) ? string.Empty : eventData);
					UnsafeIISMethods.MgdEmitSimpleTrace(this._context, (int)traceType, text);
				}
			}
		}

		// Token: 0x06005DB6 RID: 23990 RVA: 0x00144CF0 File Offset: 0x00142EF0
		internal override void RaiseTraceEvent(WebBaseEvent webEvent)
		{
			if (this._traceEnabled && this._context != IntPtr.Zero && EtwTrace.IsTraceEnabled(webEvent.InferEtwTraceVerbosity(), 1))
			{
				int num;
				int num2;
				string[] array;
				int[] array2;
				string[] array3;
				webEvent.DeconstructWebEvent(out num, out num2, out array, out array2, out array3);
				UnsafeIISMethods.MgdEmitWebEventTrace(this._context, num, num2, array, array2, array3);
			}
		}

		// Token: 0x06005DB7 RID: 23991 RVA: 0x00144D48 File Offset: 0x00142F48
		internal string GetUriPathInternal(bool includePathInfo, bool useParentContext)
		{
			string text = string.Empty;
			IntPtr intPtr;
			int num2;
			int num = UnsafeIISMethods.MgdGetUriPath(this._context, out intPtr, out num2, includePathInfo, useParentContext);
			if (num < 0)
			{
				throw new HttpException(SR.GetString("Cannot_retrieve_request_data"));
			}
			if (num2 > 0)
			{
				text = StringUtil.StringFromWCharPtr(intPtr, num2);
			}
			return text;
		}

		// Token: 0x06005DB8 RID: 23992 RVA: 0x00144D8E File Offset: 0x00142F8E
		public override string GetUriPath()
		{
			return this._path;
		}

		// Token: 0x06005DB9 RID: 23993 RVA: 0x00144D98 File Offset: 0x00142F98
		private unsafe IntPtr GetQueryStringPtr(out int length)
		{
			HTTP_COOKED_URL* cookedUrl = this.GetCookedUrl();
			if (cookedUrl->pQueryString != null)
			{
				int num = (int)(cookedUrl->QueryStringLength / 2);
				if (num > 1)
				{
					length = num - 1;
					return (IntPtr)((void*)(cookedUrl->pQueryString + 1));
				}
			}
			length = 0;
			return IntPtr.Zero;
		}

		// Token: 0x06005DBA RID: 23994 RVA: 0x00144DE0 File Offset: 0x00142FE0
		public override string GetQueryString()
		{
			int num;
			IntPtr queryStringPtr = this.GetQueryStringPtr(out num);
			if (queryStringPtr == IntPtr.Zero)
			{
				return string.Empty;
			}
			return StringUtil.StringFromWCharPtr(queryStringPtr, num);
		}

		// Token: 0x06005DBB RID: 23995 RVA: 0x00144E10 File Offset: 0x00143010
		internal string GetCacheUrl()
		{
			return this._cacheUrl;
		}

		// Token: 0x06005DBC RID: 23996 RVA: 0x00144E18 File Offset: 0x00143018
		public override string GetRawUrl()
		{
			return HttpWorkerRequest.GetRawUrlHelper(this._cacheUrl);
		}

		// Token: 0x06005DBD RID: 23997 RVA: 0x00144E32 File Offset: 0x00143032
		public override string GetHttpVerbName()
		{
			return this._httpVerb;
		}

		// Token: 0x06005DBE RID: 23998 RVA: 0x00144E3A File Offset: 0x0014303A
		public override string GetHttpVersion()
		{
			return this.GetServerVariable("SERVER_PROTOCOL");
		}

		// Token: 0x06005DBF RID: 23999 RVA: 0x00144E47 File Offset: 0x00143047
		public override string GetRemoteAddress()
		{
			return this.GetServerVariable("REMOTE_ADDR");
		}

		// Token: 0x06005DC0 RID: 24000 RVA: 0x00144E54 File Offset: 0x00143054
		public override string GetRemoteName()
		{
			return this.GetServerVariable("REMOTE_HOST");
		}

		// Token: 0x06005DC1 RID: 24001 RVA: 0x00144E61 File Offset: 0x00143061
		public override int GetRemotePort()
		{
			return UnsafeIISMethods.MgdGetRemotePort(this._context);
		}

		// Token: 0x06005DC2 RID: 24002 RVA: 0x00144E6E File Offset: 0x0014306E
		public override string GetLocalAddress()
		{
			return this.GetServerVariable("LOCAL_ADDR");
		}

		// Token: 0x06005DC3 RID: 24003 RVA: 0x00144E7B File Offset: 0x0014307B
		public override int GetLocalPort()
		{
			return UnsafeIISMethods.MgdGetLocalPort(this._context);
		}

		// Token: 0x06005DC4 RID: 24004 RVA: 0x00144E88 File Offset: 0x00143088
		public override string GetServerName()
		{
			return this.GetServerVariable("SERVER_NAME");
		}

		// Token: 0x06005DC5 RID: 24005 RVA: 0x00144E95 File Offset: 0x00143095
		internal override string GetLocalPortAsString()
		{
			return this.GetServerVariable("SERVER_PORT");
		}

		// Token: 0x06005DC6 RID: 24006 RVA: 0x00144EA4 File Offset: 0x001430A4
		public override bool IsSecure()
		{
			string serverVariable = this.GetServerVariable("HTTPS");
			return serverVariable != null && serverVariable.Equals("on");
		}

		// Token: 0x06005DC7 RID: 24007 RVA: 0x00144ECD File Offset: 0x001430CD
		public override string GetFilePath()
		{
			return this._filePath;
		}

		// Token: 0x06005DC8 RID: 24008 RVA: 0x00144ED5 File Offset: 0x001430D5
		public override string GetFilePathTranslated()
		{
			return this._pathTranslated;
		}

		// Token: 0x06005DC9 RID: 24009 RVA: 0x00144EDD File Offset: 0x001430DD
		public override string GetPathInfo()
		{
			return this._pathInfo;
		}

		// Token: 0x06005DCA RID: 24010 RVA: 0x00144EE5 File Offset: 0x001430E5
		public override string GetAppPath()
		{
			return this._appPath;
		}

		// Token: 0x06005DCB RID: 24011 RVA: 0x00144EED File Offset: 0x001430ED
		public override string GetAppPathTranslated()
		{
			return this._appPathTranslated;
		}

		// Token: 0x06005DCC RID: 24012 RVA: 0x00144EF8 File Offset: 0x001430F8
		public override int GetPreloadedEntityBodyLength()
		{
			if (!this._preloadedLengthRead)
			{
				int num = 0;
				int num2 = UnsafeIISMethods.MgdGetPreloadedSize(this._context, out num);
				Misc.ThrowIfFailedHr(num2);
				this._preloadedLength = num;
				this._preloadedLengthRead = true;
			}
			return this._preloadedLength;
		}

		// Token: 0x06005DCD RID: 24013 RVA: 0x00144F38 File Offset: 0x00143138
		public override byte[] GetPreloadedEntityBody()
		{
			if (!this._preloadedContentRead)
			{
				int preloadedEntityBodyLength = this.GetPreloadedEntityBodyLength();
				if (preloadedEntityBodyLength > 0)
				{
					byte[] array = new byte[preloadedEntityBodyLength];
					this.GetPreloadedContentInternal(array, 0, preloadedEntityBodyLength);
					this._preloadedContent = array;
				}
				this._preloadedContentRead = true;
			}
			return this._preloadedContent;
		}

		// Token: 0x06005DCE RID: 24014 RVA: 0x00144F7D File Offset: 0x0014317D
		public override bool IsEntireEntityBodyIsPreloaded()
		{
			return this.GetTotalEntityBodyLength() == this.GetPreloadedEntityBodyLength();
		}

		// Token: 0x06005DCF RID: 24015 RVA: 0x00144F8D File Offset: 0x0014318D
		public override int GetTotalEntityBodyLength()
		{
			return this._contentTotalLength;
		}

		// Token: 0x06005DD0 RID: 24016 RVA: 0x00144F98 File Offset: 0x00143198
		private int ReadEntityCoreSync(byte[] buffer, int offset, int size)
		{
			bool flag = false;
			int num = 0;
			int num2 = 0;
			try
			{
				base.IsInReadEntitySync = true;
				IntPtr intPtr;
				num2 = UnsafeIISMethods.MgdReadEntityBody(this._context, buffer, offset, size, flag, out num, out intPtr);
			}
			finally
			{
				base.IsInReadEntitySync = false;
			}
			if (num2 < 0)
			{
				this.RaiseCommunicationError(num2, false);
			}
			if (num > 0)
			{
				PerfCounters.IncrementCounterEx(AppPerfCounter.REQUEST_BYTES_IN, num);
			}
			return num;
		}

		// Token: 0x06005DD1 RID: 24017 RVA: 0x00144FFC File Offset: 0x001431FC
		public override int ReadEntityBody(byte[] buffer, int size)
		{
			if (size > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("size");
			}
			return this.ReadEntityCoreSync(buffer, 0, size);
		}

		// Token: 0x06005DD2 RID: 24018 RVA: 0x00145018 File Offset: 0x00143218
		public override int ReadEntityBody(byte[] buffer, int offset, int size)
		{
			if (offset < 0 || buffer.Length - offset < size)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			return this.ReadEntityCoreSync(buffer, offset, size);
		}

		// Token: 0x06005DD3 RID: 24019 RVA: 0x0014503A File Offset: 0x0014323A
		public override long GetBytesRead()
		{
			throw new HttpException(SR.GetString("Not_supported"));
		}

		// Token: 0x17001B55 RID: 6997
		// (get) Token: 0x06005DD4 RID: 24020 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool SupportsAsyncFlush
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06005DD5 RID: 24021 RVA: 0x0014504C File Offset: 0x0014324C
		public override IAsyncResult BeginFlush(AsyncCallback callback, object state)
		{
			if (this._context == IntPtr.Zero)
			{
				throw new InvalidOperationException();
			}
			FlushAsyncResult flushAsyncResult = new FlushAsyncResult(callback, state);
			if (Interlocked.CompareExchange<AsyncResultBase>(ref this._asyncResultBase, flushAsyncResult, null) != null)
			{
				throw new InvalidOperationException(SR.GetString("Async_operation_pending"));
			}
			bool flag = true;
			bool flag2;
			int num = UnsafeIISMethods.MgdExplicitFlush(this._context, flag, out flag2);
			if (num < 0)
			{
				this._asyncResultBase = null;
				this.IncrementRequestsDisconnected();
				throw new HttpException(SR.GetString("ClientDisconnected"), num);
			}
			if (flag2)
			{
				this._asyncResultBase = null;
				flushAsyncResult.Complete(0, 0, IntPtr.Zero, true);
				return flushAsyncResult;
			}
			return flushAsyncResult;
		}

		// Token: 0x06005DD6 RID: 24022 RVA: 0x001450E8 File Offset: 0x001432E8
		public override void EndFlush(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			FlushAsyncResult flushAsyncResult = asyncResult as FlushAsyncResult;
			if (flushAsyncResult == null)
			{
				throw new ArgumentException(null, "asyncResult");
			}
			flushAsyncResult.ReleaseWaitHandleWhenSignaled();
			if (flushAsyncResult.HResult < 0)
			{
				this.IncrementRequestsDisconnected();
				throw new HttpException(SR.GetString("ClientDisconnected"), flushAsyncResult.HResult);
			}
			this._headersSent = true;
		}

		// Token: 0x17001B56 RID: 6998
		// (get) Token: 0x06005DD7 RID: 24023 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool SupportsAsyncRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06005DD8 RID: 24024 RVA: 0x0014514C File Offset: 0x0014334C
		internal void OnAsyncCompletion(int bytesCompleted, int hresult, IntPtr pAsyncCompletionContext)
		{
			AsyncResultBase asyncResultBase = this._asyncResultBase;
			this._asyncResultBase = null;
			asyncResultBase.Complete(bytesCompleted, hresult, pAsyncCompletionContext, false);
		}

		// Token: 0x06005DD9 RID: 24025 RVA: 0x00145174 File Offset: 0x00143374
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (buffer.Length - offset < count)
			{
				throw new ArgumentException(SR.GetString("InvalidOffsetOrCount", new object[] { "offset", "count" }));
			}
			ReadAsyncResult readAsyncResult = new ReadAsyncResult(callback, state, buffer, offset, count, true);
			if (count == 0)
			{
				readAsyncResult.Complete(0, 0, IntPtr.Zero, true);
				return readAsyncResult;
			}
			if (Interlocked.CompareExchange<AsyncResultBase>(ref this._asyncResultBase, readAsyncResult, null) != null)
			{
				throw new InvalidOperationException(SR.GetString("Async_operation_pending"));
			}
			bool flag = true;
			int num = 0;
			IntPtr intPtr;
			int num2 = UnsafeIISMethods.MgdReadEntityBody(this._context, null, 0, count, flag, out num, out intPtr);
			if (num2 < 0)
			{
				this._asyncResultBase = null;
				this.IncrementRequestsDisconnected();
				throw new HttpException(SR.GetString("ClientDisconnected"), num2);
			}
			if (intPtr != IntPtr.Zero)
			{
				this._asyncResultBase = null;
				readAsyncResult.Complete(num, 0, intPtr, true);
				return readAsyncResult;
			}
			return readAsyncResult;
		}

		// Token: 0x06005DDA RID: 24026 RVA: 0x0014527C File Offset: 0x0014347C
		public override int EndRead(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			ReadAsyncResult readAsyncResult = asyncResult as ReadAsyncResult;
			if (readAsyncResult == null)
			{
				throw new ArgumentException(null, "asyncResult");
			}
			readAsyncResult.ReleaseWaitHandleWhenSignaled();
			if (readAsyncResult.HResult < 0)
			{
				this.IncrementRequestsDisconnected();
				throw new HttpException(SR.GetString("ClientDisconnected"), readAsyncResult.HResult);
			}
			return readAsyncResult.BytesRead;
		}

		// Token: 0x06005DDB RID: 24027 RVA: 0x001452DE File Offset: 0x001434DE
		private void IncrementRequestsDisconnected()
		{
			if (!this._disconnected)
			{
				PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.REQUESTS_DISCONNECTED);
				this._disconnected = true;
			}
		}

		// Token: 0x06005DDC RID: 24028 RVA: 0x001452F8 File Offset: 0x001434F8
		internal Guid GetRequestCorrelationId()
		{
			IntPtr intPtr;
			ushort num2;
			bool flag;
			int num = UnsafeIISMethods.MgdGetCorrelationIdHeader(this._context, out intPtr, out num2, out flag);
			Marshal.ThrowExceptionForHR(num);
			try
			{
				if (intPtr != IntPtr.Zero && num2 > 0)
				{
					string text = StringUtil.StringFromCharPtr(intPtr, (int)num2);
					if (!flag)
					{
						Guid guid;
						Guid.TryParseExact(text, "D", out guid);
						return guid;
					}
					byte[] array = Convert.FromBase64String(text);
					if (array != null && array.Length == 16)
					{
						return new Guid(array);
					}
				}
			}
			catch
			{
			}
			return default(Guid);
		}

		// Token: 0x06005DDD RID: 24029 RVA: 0x00145394 File Offset: 0x00143594
		public override string GetKnownRequestHeader(int index)
		{
			if (!this._requestHeadersAvailable)
			{
				if (index <= 12)
				{
					if (index != 11)
					{
						if (index == 12)
						{
							if (this._contentType == 1)
							{
								return "application/x-www-form-urlencoded";
							}
						}
					}
					else if (this._contentType != 0)
					{
						return this._contentTotalLength.ToString(CultureInfo.InvariantCulture);
					}
				}
				else
				{
					if (index == 25)
					{
						return this.GetCookieHeaderInternal();
					}
					if (index == 39)
					{
						return this.GetUserAgentInternal();
					}
				}
				this.ReadRequestHeaders();
			}
			return this._knownRequestHeaders[index];
		}

		// Token: 0x06005DDE RID: 24030 RVA: 0x0014540C File Offset: 0x0014360C
		public override string GetUnknownRequestHeader(string name)
		{
			if (!this._requestHeadersAvailable)
			{
				this.ReadRequestHeaders();
			}
			int num = this._unknownRequestHeaders.Length;
			for (int i = 0; i < num; i++)
			{
				if (StringUtil.EqualsIgnoreCase(name, this._unknownRequestHeaders[i][0]))
				{
					return this._unknownRequestHeaders[i][1];
				}
			}
			return null;
		}

		// Token: 0x06005DDF RID: 24031 RVA: 0x0014545A File Offset: 0x0014365A
		public override string[][] GetUnknownRequestHeaders()
		{
			if (!this._requestHeadersAvailable)
			{
				this.ReadRequestHeaders();
			}
			return this._unknownRequestHeaders;
		}

		// Token: 0x06005DE0 RID: 24032 RVA: 0x00145470 File Offset: 0x00143670
		public override string GetServerVariable(string name)
		{
			if (StringUtil.StringStartsWith(name, "HTTP_"))
			{
				return this.GetServerVariableInternalAnsi(name);
			}
			return this.GetServerVariableInternal(name);
		}

		// Token: 0x06005DE1 RID: 24033 RVA: 0x00145490 File Offset: 0x00143690
		internal override void SendStatus(int statusCode, int subStatusCode, string statusDescription)
		{
			if (statusDescription == null)
			{
				statusDescription = string.Empty;
			}
			int num = UnsafeIISMethods.MgdSetStatusW(this._context, statusCode, subStatusCode, statusDescription, null, this._trySkipIisCustomErrors);
			this._trySkipIisCustomErrors = false;
			Misc.ThrowIfFailedHr(num);
		}

		// Token: 0x06005DE2 RID: 24034 RVA: 0x001454CA File Offset: 0x001436CA
		public override void SendStatus(int statusCode, string statusDescription)
		{
			this.SendStatus(statusCode, 0, statusDescription);
		}

		// Token: 0x06005DE3 RID: 24035 RVA: 0x001454D5 File Offset: 0x001436D5
		internal override void SetHeaderEncoding(Encoding encoding)
		{
			this._headerEncoding = encoding;
		}

		// Token: 0x06005DE4 RID: 24036 RVA: 0x001454DE File Offset: 0x001436DE
		public override void SendKnownResponseHeader(int index, string value)
		{
			if (index < 0 || index >= 30)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.SetKnownResponseHeader(index, value, false);
		}

		// Token: 0x06005DE5 RID: 24037 RVA: 0x001454FD File Offset: 0x001436FD
		public override void SendUnknownResponseHeader(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.SetUnknownResponseHeader(name, value, false);
		}

		// Token: 0x06005DE6 RID: 24038 RVA: 0x00145516 File Offset: 0x00143716
		public override void SendCalculatedContentLength(int contentLength)
		{
			this.SendKnownResponseHeader(11, contentLength.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x06005DE7 RID: 24039 RVA: 0x0014552C File Offset: 0x0014372C
		public override bool HeadersSent()
		{
			return this._headersSent;
		}

		// Token: 0x06005DE8 RID: 24040 RVA: 0x00145534 File Offset: 0x00143734
		public override bool IsClientConnected()
		{
			return !this._connectionClosed && UnsafeIISMethods.MgdIsClientConnected(this._context);
		}

		// Token: 0x06005DE9 RID: 24041 RVA: 0x0014554C File Offset: 0x0014374C
		internal bool TryGetClientDisconnectedCancellationToken(out CancellationToken cancellationToken)
		{
			if (HttpRuntime.IISVersion < IIS7WorkerRequest.IIS_VERSION_75)
			{
				cancellationToken = CancellationToken.None;
				return false;
			}
			if (this._clientDisconnectTokenHelper == null)
			{
				object disposeLockObj = this._disposeLockObj;
				lock (disposeLockObj)
				{
					if (this._clientDisconnectTokenHelper == null)
					{
						if (this._context == IntPtr.Zero)
						{
							this._clientDisconnectTokenHelper = CancellationTokenHelper.StaticDisposed;
						}
						else
						{
							bool isClientConnected;
							int num = UnsafeIISMethods.MgdConfigureAsyncDisconnectNotification(this._context, true, out isClientConnected);
							Marshal.ThrowExceptionForHR(num);
							LazyInitializer.EnsureInitialized<CancellationTokenHelper>(ref this._clientDisconnectTokenHelper, () => new CancellationTokenHelper(!isClientConnected));
						}
					}
				}
			}
			cancellationToken = this._clientDisconnectTokenHelper.Token;
			return true;
		}

		// Token: 0x06005DEA RID: 24042 RVA: 0x0014561C File Offset: 0x0014381C
		internal void NotifyOfAsyncDisconnect()
		{
			CancellationTokenHelper cancellationTokenHelper = LazyInitializer.EnsureInitialized<CancellationTokenHelper>(ref this._clientDisconnectTokenHelper, () => new CancellationTokenHelper(true));
			cancellationTokenHelper.Cancel();
		}

		// Token: 0x06005DEB RID: 24043 RVA: 0x0014565A File Offset: 0x0014385A
		internal bool IsHandlerExecutionDenied()
		{
			return UnsafeIISMethods.MgdIsHandlerExecutionDenied(this._context);
		}

		// Token: 0x06005DEC RID: 24044 RVA: 0x00145668 File Offset: 0x00143868
		internal void AbortConnection()
		{
			object disposeLockObj = this._disposeLockObj;
			lock (disposeLockObj)
			{
				if (this._context != IntPtr.Zero)
				{
					UnsafeIISMethods.MgdAbortConnection(this._context);
					this._connectionClosed = true;
				}
			}
		}

		// Token: 0x06005DED RID: 24045 RVA: 0x001456C8 File Offset: 0x001438C8
		public override void CloseConnection()
		{
			UnsafeIISMethods.MgdCloseConnection(this._context);
			this._connectionClosed = true;
		}

		// Token: 0x06005DEE RID: 24046 RVA: 0x001456DC File Offset: 0x001438DC
		public override IntPtr GetUserToken()
		{
			IntPtr zero = IntPtr.Zero;
			int num = UnsafeIISMethods.MgdGetUserToken(this._context, out zero);
			Misc.ThrowIfFailedHr(num);
			return zero;
		}

		// Token: 0x06005DEF RID: 24047 RVA: 0x00145704 File Offset: 0x00143904
		public override IntPtr GetVirtualPathToken()
		{
			IntPtr zero = IntPtr.Zero;
			int num = UnsafeIISMethods.MgdGetVirtualToken(this._context, out zero);
			Misc.ThrowIfFailedHr(num);
			return zero;
		}

		// Token: 0x06005DF0 RID: 24048 RVA: 0x0014572C File Offset: 0x0014392C
		public override void SendResponseFromMemory(byte[] data, int length)
		{
			if (this._connectionClosed)
			{
				return;
			}
			if (length > 0)
			{
				this.AddBodyToCachedResponse(new MemoryBytes(data, length));
			}
		}

		// Token: 0x06005DF1 RID: 24049 RVA: 0x00145748 File Offset: 0x00143948
		public override void SendResponseFromMemory(IntPtr data, int length)
		{
			if (this._connectionClosed)
			{
				return;
			}
			this.SendResponseFromMemory(data, length, false);
		}

		// Token: 0x06005DF2 RID: 24050 RVA: 0x0014575C File Offset: 0x0014395C
		internal override void SendResponseFromMemory(IntPtr data, int length, bool isBufferFromUnmanagedPool)
		{
			if (length > 0)
			{
				this.AddBodyToCachedResponse(new MemoryBytes(data, length, isBufferFromUnmanagedPool ? BufferType.UnmanagedPool : BufferType.Managed));
			}
		}

		// Token: 0x06005DF3 RID: 24051 RVA: 0x00145776 File Offset: 0x00143976
		internal void SendResponseFromIISAllocatedRequestMemory(IntPtr data, int length)
		{
			if (data != IntPtr.Zero && length >= 0)
			{
				this.AddBodyToCachedResponse(new MemoryBytes(data, length, BufferType.IISAllocatedRequestMemory));
			}
		}

		// Token: 0x06005DF4 RID: 24052 RVA: 0x00145797 File Offset: 0x00143997
		internal override void TransmitFile(string filename, long offset, long length, bool isImpersonating)
		{
			if (this._connectionClosed)
			{
				return;
			}
			if (length > 0L)
			{
				this.AddBodyToCachedResponse(new MemoryBytes(filename, offset, length));
			}
		}

		// Token: 0x17001B57 RID: 6999
		// (get) Token: 0x06005DF5 RID: 24053 RVA: 0x000097B7 File Offset: 0x000079B7
		internal override bool SupportsLongTransmitFile
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06005DF6 RID: 24054 RVA: 0x001457B8 File Offset: 0x001439B8
		private void SendResponseFromFileStream(FileStream f, long offset, long length)
		{
			long length2 = f.Length;
			if (length == -1L)
			{
				length = length2 - offset;
			}
			if (offset < 0L || length > length2 - offset)
			{
				throw new HttpException(SR.GetString("Invalid_range"));
			}
			if (length > 0L)
			{
				if (offset > 0L)
				{
					f.Seek(offset, SeekOrigin.Begin);
				}
				byte[] array = new byte[(int)length];
				int num = f.Read(array, 0, (int)length);
				if (num > 0)
				{
					this.AddBodyToCachedResponse(new MemoryBytes(array, num));
				}
			}
		}

		// Token: 0x06005DF7 RID: 24055 RVA: 0x00145828 File Offset: 0x00143A28
		public override void SendResponseFromFile(string name, long offset, long length)
		{
			if (this._connectionClosed)
			{
				return;
			}
			if (length == 0L)
			{
				return;
			}
			FileStream fileStream = null;
			try
			{
				fileStream = new FileStream(name, FileMode.Open, FileAccess.Read, FileShare.Read);
				this.SendResponseFromFileStream(fileStream, offset, length);
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
		}

		// Token: 0x06005DF8 RID: 24056 RVA: 0x00145874 File Offset: 0x00143A74
		public override void SendResponseFromFile(IntPtr handle, long offset, long length)
		{
			if (this._connectionClosed)
			{
				return;
			}
			if (length == 0L)
			{
				return;
			}
			FileStream fileStream = null;
			try
			{
				fileStream = new FileStream(new SafeFileHandle(handle, false), FileAccess.Read, 0, false);
				this.SendResponseFromFileStream(fileStream, offset, length);
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
		}

		// Token: 0x06005DF9 RID: 24057 RVA: 0x001458C8 File Offset: 0x00143AC8
		public override void FlushResponse(bool finalFlush)
		{
			if (this._connectionClosed)
			{
				return;
			}
			this.FlushCachedResponse(finalFlush);
		}

		// Token: 0x06005DFA RID: 24058 RVA: 0x00006164 File Offset: 0x00004364
		public override void EndOfRequest()
		{
		}

		// Token: 0x17001B58 RID: 7000
		// (get) Token: 0x06005DFB RID: 24059 RVA: 0x001458DA File Offset: 0x00143ADA
		public override Guid RequestTraceIdentifier
		{
			get
			{
				return this._traceId;
			}
		}

		// Token: 0x06005DFC RID: 24060 RVA: 0x001458E4 File Offset: 0x00143AE4
		internal void PushPromise(string virtualPath, string queryString, string method, NameValueCollection headers)
		{
			string[] array = null;
			string[] array2 = null;
			int num = 0;
			if (headers != null && headers.Count > 0)
			{
				num = headers.Count;
				array = headers.AllKeys;
				array2 = new string[num];
				for (int i = 0; i < num; i++)
				{
					array2[i] = headers.Get(i);
				}
			}
			int num2 = UnsafeIISMethods.MgdPushPromise(this._context, virtualPath, queryString, method, num, array, array2);
			if (num2 == -2147467263)
			{
				throw new PlatformNotSupportedException();
			}
			Misc.ThrowIfFailedHr(num2);
		}

		// Token: 0x06005DFD RID: 24061 RVA: 0x0014595F File Offset: 0x00143B5F
		internal unsafe HTTP_COOKED_URL* GetCookedUrl()
		{
			return (HTTP_COOKED_URL*)(void*)this._pCookedUrl;
		}

		// Token: 0x06005DFE RID: 24062 RVA: 0x0014596C File Offset: 0x00143B6C
		private string GetServerVariableInternalAnsi(string name)
		{
			IntPtr intPtr;
			int num2;
			int num = UnsafeIISMethods.MgdGetServerVariableA(this._context, name, out intPtr, out num2);
			Misc.ThrowIfFailedHr(num);
			if (intPtr != IntPtr.Zero)
			{
				return StringUtil.StringFromCharPtr(intPtr, num2);
			}
			return null;
		}

		// Token: 0x06005DFF RID: 24063 RVA: 0x001459A8 File Offset: 0x00143BA8
		private string GetServerVariableInternal(string name)
		{
			IntPtr intPtr;
			int num2;
			int num = UnsafeIISMethods.MgdGetServerVariableW(this._context, name, out intPtr, out num2);
			Misc.ThrowIfFailedHr(num);
			if (intPtr != IntPtr.Zero)
			{
				return StringUtil.StringFromWCharPtr(intPtr, num2);
			}
			return null;
		}

		// Token: 0x06005E00 RID: 24064 RVA: 0x001459E4 File Offset: 0x00143BE4
		internal string GetCurrentModuleName()
		{
			string text = null;
			IntPtr intPtr;
			int num2;
			int num = UnsafeIISMethods.MgdGetCurrentModuleName(this._context, out intPtr, out num2);
			Misc.ThrowIfFailedHr(num);
			if (num2 > 0)
			{
				text = StringUtil.StringFromWCharPtr(intPtr, num2);
			}
			return text;
		}

		// Token: 0x06005E01 RID: 24065 RVA: 0x00145A18 File Offset: 0x00143C18
		private string GetUserAgentInternal()
		{
			IntPtr intPtr;
			int num2;
			int num = UnsafeIISMethods.MgdGetUserAgent(this._context, out intPtr, out num2);
			Misc.ThrowIfFailedHr(num);
			if (intPtr != IntPtr.Zero)
			{
				return StringUtil.StringFromCharPtr(intPtr, num2);
			}
			return null;
		}

		// Token: 0x06005E02 RID: 24066 RVA: 0x00145A54 File Offset: 0x00143C54
		private string GetCookieHeaderInternal()
		{
			IntPtr intPtr;
			int num2;
			int num = UnsafeIISMethods.MgdGetCookieHeader(this._context, out intPtr, out num2);
			Misc.ThrowIfFailedHr(num);
			if (intPtr != IntPtr.Zero)
			{
				return StringUtil.StringFromCharPtr(intPtr, num2);
			}
			return null;
		}

		// Token: 0x06005E03 RID: 24067 RVA: 0x00145A90 File Offset: 0x00143C90
		private void ReadRequestHeaders()
		{
			if (this._requestHeadersAvailable)
			{
				return;
			}
			this._knownRequestHeaders = new string[40];
			ArrayList arrayList = new ArrayList();
			string serverVariable = this.GetServerVariable("ALL_RAW");
			int num = ((serverVariable != null) ? serverVariable.Length : 0);
			int i = 0;
			while (i < num)
			{
				int num2 = serverVariable.IndexOfAny(IIS7WorkerRequest.s_ColonOrNL, i);
				if (num2 < 0)
				{
					break;
				}
				if (serverVariable[num2] == '\n')
				{
					i = num2 + 1;
				}
				else if (num2 == i)
				{
					i++;
				}
				else
				{
					string text = serverVariable.Substring(i, num2 - i).Trim();
					int num3 = serverVariable.IndexOf('\n', num2 + 1);
					if (num3 < 0)
					{
						num3 = num;
					}
					while (num3 < num - 1 && serverVariable[num3 + 1] == ' ')
					{
						num3 = serverVariable.IndexOf('\n', num3 + 1);
						if (num3 < 0)
						{
							num3 = num;
						}
					}
					string text2 = serverVariable.Substring(num2 + 1, num3 - num2 - 1).Trim();
					int knownRequestHeaderIndex = HttpWorkerRequest.GetKnownRequestHeaderIndex(text);
					if (knownRequestHeaderIndex >= 0)
					{
						this._knownRequestHeaders[knownRequestHeaderIndex] = text2;
					}
					else
					{
						arrayList.Add(text);
						arrayList.Add(text2);
					}
					i = num3 + 1;
				}
			}
			int num4 = arrayList.Count / 2;
			this._unknownRequestHeaders = new string[num4][];
			int num5 = 0;
			for (i = 0; i < num4; i++)
			{
				this._unknownRequestHeaders[i] = new string[2];
				this._unknownRequestHeaders[i][0] = (string)arrayList[num5++];
				this._unknownRequestHeaders[i][1] = (string)arrayList[num5++];
			}
			this._requestHeadersAvailable = true;
		}

		// Token: 0x06005E04 RID: 24068 RVA: 0x00145C2D File Offset: 0x00143E2D
		private void AddBodyToCachedResponse(MemoryBytes bytes)
		{
			if (this._cachedResponseBodyBytes == null)
			{
				this._cachedResponseBodyBytes = new ArrayList();
			}
			this._cachedResponseBodyBytes.Add(bytes);
			this._cachedResponseBodyLength += bytes.Size;
		}

		// Token: 0x06005E05 RID: 24069 RVA: 0x00145C64 File Offset: 0x00143E64
		private void FlushCachedResponse(bool isFinal)
		{
			if (this._connectionClosed)
			{
				return;
			}
			if (this._context == IntPtr.Zero)
			{
				return;
			}
			int num = 0;
			IntPtr[] array = null;
			int[] array2 = null;
			long num2 = 0L;
			int[] array3 = null;
			try
			{
				if (this._cachedResponseBodyLength > 0)
				{
					num = this._cachedResponseBodyBytes.Count;
					array = this.AllocatorProvider.IntPtrBufferAllocator.GetBuffer(num);
					array2 = this.AllocatorProvider.IntBufferAllocator.GetBuffer(num);
					array3 = this.AllocatorProvider.IntBufferAllocator.GetBuffer(num);
					for (int i = 0; i < num; i++)
					{
						MemoryBytes memoryBytes = (MemoryBytes)this._cachedResponseBodyBytes[i];
						array[i] = memoryBytes.LockMemory();
						array3[i] = (int)memoryBytes.BufferType;
						array2[i] = memoryBytes.Size;
						if (memoryBytes.UseTransmitFile)
						{
							num2 += memoryBytes.FileSize;
						}
						else
						{
							num2 += (long)memoryBytes.Size;
						}
					}
				}
				int num3 = (int)num2;
				if (num3 > 0)
				{
					PerfCounters.IncrementCounterEx(AppPerfCounter.REQUEST_BYTES_OUT, num3);
				}
				this.FlushCore(true, num, array, array2, array3);
			}
			finally
			{
				this.UnlockCachedResponseBytes();
				this.AllocatorProvider.IntPtrBufferAllocator.ReuseBuffer(array);
				this.AllocatorProvider.IntBufferAllocator.ReuseBuffer(array2);
				this.AllocatorProvider.IntBufferAllocator.ReuseBuffer(array3);
			}
		}

		// Token: 0x06005E06 RID: 24070 RVA: 0x00145DBC File Offset: 0x00143FBC
		private void FlushCore(bool keepConnected, int numBodyFragments, IntPtr[] bodyFragments, int[] bodyFragmentLengths, int[] bodyFragmentTypes)
		{
			if (this._connectionClosed)
			{
				return;
			}
			if (this._context == IntPtr.Zero)
			{
				return;
			}
			int num = UnsafeIISMethods.MgdFlushCore(this._context, keepConnected, numBodyFragments, bodyFragments, bodyFragmentLengths, bodyFragmentTypes);
			if (num < 0)
			{
				this.RaiseCommunicationError(num, false);
			}
		}

		// Token: 0x06005E07 RID: 24071 RVA: 0x00145E04 File Offset: 0x00144004
		internal void UnlockCachedResponseBytes()
		{
			if (this._cachedResponseBodyBytes != null)
			{
				int count = this._cachedResponseBodyBytes.Count;
				for (int i = 0; i < count; i++)
				{
					try
					{
						((MemoryBytes)this._cachedResponseBodyBytes[i]).UnlockMemory();
					}
					catch
					{
					}
				}
			}
			this.ResetCachedResponse();
		}

		// Token: 0x06005E08 RID: 24072 RVA: 0x00145E64 File Offset: 0x00144064
		private void ResetCachedResponse()
		{
			this._cachedResponseBodyLength = 0;
			this._cachedResponseBodyBytes = null;
		}

		// Token: 0x06005E09 RID: 24073 RVA: 0x00145E74 File Offset: 0x00144074
		private int GetPreloadedContentInternal(byte[] buffer, int offset, int length)
		{
			if (offset >= buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (length + offset > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			int num = 0;
			int num2 = UnsafeIISMethods.MgdGetPreloadedContent(this._context, buffer, offset, length, out num);
			Misc.ThrowIfFailedHr(num2);
			if (num > 0)
			{
				PerfCounters.IncrementCounterEx(AppPerfCounter.REQUEST_BYTES_IN, num);
			}
			return num;
		}

		// Token: 0x06005E0A RID: 24074 RVA: 0x00145ECC File Offset: 0x001440CC
		internal override string SetupKernelCaching(int secondsToLive, string originalCacheUrl, bool enableKernelCacheForVaryByStar)
		{
			string cacheUrl = this._cacheUrl;
			if (originalCacheUrl != null && originalCacheUrl != cacheUrl)
			{
				return null;
			}
			if (string.IsNullOrEmpty(cacheUrl) || (!enableKernelCacheForVaryByStar && cacheUrl.IndexOf('?') != -1))
			{
				return null;
			}
			int num = UnsafeIISMethods.MgdSetKernelCachePolicy(this._context, secondsToLive);
			if (num < 0)
			{
				return null;
			}
			return cacheUrl;
		}

		// Token: 0x06005E0B RID: 24075 RVA: 0x00145F1A File Offset: 0x0014411A
		internal override void DisableKernelCache()
		{
			UnsafeIISMethods.MgdDisableKernelCache(this._context);
		}

		// Token: 0x06005E0C RID: 24076 RVA: 0x00145F27 File Offset: 0x00144127
		internal override void DisableUserCache()
		{
			UnsafeIISMethods.MgdDisableUserCache(this._context);
		}

		// Token: 0x06005E0D RID: 24077 RVA: 0x00145F34 File Offset: 0x00144134
		private void DisableIISCache()
		{
			this.DisableKernelCache();
			this.DisableUserCache();
		}

		// Token: 0x17001B59 RID: 7001
		// (get) Token: 0x06005E0E RID: 24078 RVA: 0x00145F42 File Offset: 0x00144142
		// (set) Token: 0x06005E0F RID: 24079 RVA: 0x00145F4A File Offset: 0x0014414A
		internal override bool TrySkipIisCustomErrors
		{
			get
			{
				return this._trySkipIisCustomErrors;
			}
			set
			{
				this._trySkipIisCustomErrors = value;
			}
		}

		// Token: 0x06005E10 RID: 24080 RVA: 0x00145F54 File Offset: 0x00144154
		internal string ReMapHandlerAndGetHandlerTypeString(HttpContext httpContext, string path, out bool handlerExists)
		{
			string text = null;
			IntPtr intPtr;
			int num2;
			int num = UnsafeIISMethods.MgdReMapHandler(this._context, path, out intPtr, out num2, out handlerExists);
			Misc.ThrowIfFailedHr(num);
			if (num2 > 0)
			{
				text = StringUtil.StringFromWCharPtr(intPtr, num2);
			}
			if (handlerExists)
			{
				this.ReadRequestBasics();
				httpContext.ConfigurationPath = null;
				try
				{
					this._rewriteNotifyDisabled = true;
					httpContext.Request.InternalRewritePath(VirtualPath.CreateAllowNull(this._filePath), VirtualPath.CreateAllowNull(this._pathInfo), this._queryString, this._rebaseClientPath);
				}
				finally
				{
					this._rewriteNotifyDisabled = false;
				}
			}
			return text;
		}

		// Token: 0x06005E11 RID: 24081 RVA: 0x00145FE8 File Offset: 0x001441E8
		internal string MapHandlerAndGetHandlerTypeString(string method, string path, bool convertNativeStaticFileModule, bool ignoreWildcardMappings)
		{
			string text = null;
			IntPtr intPtr;
			int num2;
			int num = UnsafeIISMethods.MgdMapHandler(this._context, method, path, out intPtr, out num2, convertNativeStaticFileModule, ignoreWildcardMappings);
			Misc.ThrowIfFailedHr(num);
			if (num2 > 0)
			{
				text = StringUtil.StringFromWCharPtr(intPtr, num2);
			}
			return text;
		}

		// Token: 0x06005E12 RID: 24082 RVA: 0x00146020 File Offset: 0x00144220
		internal string GetManagedHandlerType()
		{
			string text = null;
			IntPtr intPtr;
			int num2;
			int num = UnsafeIISMethods.MgdGetHandlerTypeString(this._context, out intPtr, out num2);
			Misc.ThrowIfFailedHr(num);
			if (num2 > 0)
			{
				text = StringUtil.StringFromWCharPtr(intPtr, num2);
			}
			return text;
		}

		// Token: 0x06005E13 RID: 24083 RVA: 0x00146054 File Offset: 0x00144254
		internal void SetRemapHandler(string handlerType, string handlerName)
		{
			int num = UnsafeIISMethods.MgdSetRemapHandler(this._context, handlerName, handlerType);
			Misc.ThrowIfFailedHr(num);
		}

		// Token: 0x06005E14 RID: 24084 RVA: 0x00146078 File Offset: 0x00144278
		internal void SetScriptMapForRemapHandler()
		{
			int num = UnsafeIISMethods.MgdSetScriptMapForRemapHandler(this._context);
			Misc.ThrowIfFailedHr(num);
		}

		// Token: 0x06005E15 RID: 24085 RVA: 0x00146098 File Offset: 0x00144298
		internal void RewriteNotifyPipeline(string newPath, string newQueryString, bool rebaseClientPath)
		{
			if (this._rewriteNotifyDisabled)
			{
				return;
			}
			if (IntPtr.Zero != this._context)
			{
				string text = newPath;
				if (newQueryString != null)
				{
					text = newPath + "?" + newQueryString;
				}
				UnsafeIISMethods.MgdRewriteUrl(this._context, text, newQueryString != null);
				this._rebaseClientPath = rebaseClientPath;
			}
		}

		// Token: 0x06005E16 RID: 24086 RVA: 0x001460EA File Offset: 0x001442EA
		internal void DisableNotifications(RequestNotification notifications, RequestNotification postNotifications)
		{
			UnsafeIISMethods.MgdDisableNotifications(this._context, notifications, postNotifications);
		}

		// Token: 0x06005E17 RID: 24087 RVA: 0x001460F9 File Offset: 0x001442F9
		internal void SuppressSendResponseNotifications()
		{
			UnsafeIISMethods.MgdSuppressSendResponseNotifications(this._context);
		}

		// Token: 0x06005E18 RID: 24088 RVA: 0x00146106 File Offset: 0x00144306
		internal void PushResponseToNative()
		{
			this.FlushCachedResponse(false);
		}

		// Token: 0x06005E19 RID: 24089 RVA: 0x0014610F File Offset: 0x0014430F
		internal void ClearResponse(bool clearEntity, bool clearHeaders)
		{
			UnsafeIISMethods.MgdClearResponse(this._context, clearEntity, clearHeaders);
		}

		// Token: 0x06005E1A RID: 24090 RVA: 0x00146120 File Offset: 0x00144320
		private void GetStatusChanges(HttpContext ctx)
		{
			string text = null;
			ushort num2;
			ushort num3;
			IntPtr intPtr;
			ushort num4;
			int num = UnsafeIISMethods.MgdGetStatusChanges(this._context, out num2, out num3, out intPtr, out num4);
			Misc.ThrowIfFailedHr(num);
			if (intPtr != IntPtr.Zero)
			{
				text = StringUtil.StringFromCharPtr(intPtr, (int)num4);
			}
			this._trySkipIisCustomErrors = false;
			ctx.Response.SynchronizeStatus((int)num2, (int)num3, text);
		}

		// Token: 0x06005E1B RID: 24091 RVA: 0x00146178 File Offset: 0x00144378
		internal IntPtr AllocateRequestMemory(int size)
		{
			if (size > 0)
			{
				return UnsafeIISMethods.MgdAllocateRequestMemory(this._context, size);
			}
			return IntPtr.Zero;
		}

		// Token: 0x06005E1C RID: 24092 RVA: 0x00146190 File Offset: 0x00144390
		internal ArrayList GetBufferedResponseChunks(bool disableRecycling, ArrayList substElements, ref bool hasSubstBlocks)
		{
			int num = 32;
			IntPtr[] array = this.AllocatorProvider.IntPtrBufferAllocator.GetBuffer(num);
			int[] array2 = this.AllocatorProvider.IntBufferAllocator.GetBuffer(num);
			int[] array3 = this.AllocatorProvider.IntBufferAllocator.GetBuffer(num);
			int num2 = UnsafeIISMethods.MgdGetResponseChunks(this._context, ref num, array, array2, array3);
			if (num2 < 0)
			{
				if (num2 == -2147024774)
				{
					this.AllocatorProvider.IntPtrBufferAllocator.ReuseBuffer(array);
					this.AllocatorProvider.IntBufferAllocator.ReuseBuffer(array2);
					this.AllocatorProvider.IntBufferAllocator.ReuseBuffer(array3);
					array = this.AllocatorProvider.IntPtrBufferAllocator.GetBuffer(num);
					array2 = this.AllocatorProvider.IntBufferAllocator.GetBuffer(num);
					array3 = this.AllocatorProvider.IntBufferAllocator.GetBuffer(num);
					num2 = UnsafeIISMethods.MgdGetResponseChunks(this._context, ref num, array, array2, array3);
				}
				if (num2 == -2147024883)
				{
					throw new InvalidOperationException(SR.GetString("Invalid_http_data_chunk"));
				}
				Misc.ThrowIfFailedHr(num2);
			}
			ArrayList arrayList = new ArrayList();
			HttpResponseUnmanagedBufferElement httpResponseUnmanagedBufferElement = null;
			HttpSubstBlockResponseElement[] array4 = null;
			if (substElements != null)
			{
				array4 = (HttpSubstBlockResponseElement[])substElements.ToArray(typeof(HttpSubstBlockResponseElement));
			}
			for (int i = 0; i < num; i++)
			{
				if (array3[i] == 0)
				{
					if (array4 != null)
					{
						int num3 = -1;
						for (int j = 0; j < array4.Length; j++)
						{
							if (array4[j].PointerEquals(array[i]))
							{
								num3 = j;
								break;
							}
						}
						if (num3 != -1)
						{
							if (httpResponseUnmanagedBufferElement != null)
							{
								arrayList.Add(httpResponseUnmanagedBufferElement);
								httpResponseUnmanagedBufferElement = null;
							}
							arrayList.Add(array4[num3]);
							hasSubstBlocks = true;
							goto IL_02F2;
						}
					}
					if (httpResponseUnmanagedBufferElement == null)
					{
						httpResponseUnmanagedBufferElement = new HttpResponseUnmanagedBufferElement();
						if (disableRecycling)
						{
							httpResponseUnmanagedBufferElement.DisableRecycling();
						}
					}
					int num4 = array2[i];
					if (num4 <= httpResponseUnmanagedBufferElement.FreeBytes)
					{
						httpResponseUnmanagedBufferElement.Append(array[i], 0, num4);
					}
					else
					{
						int num5 = 0;
						do
						{
							int num6 = httpResponseUnmanagedBufferElement.Append(array[i], num5, num4);
							num4 -= num6;
							num5 += num6;
							if (httpResponseUnmanagedBufferElement.FreeBytes == 0)
							{
								arrayList.Add(httpResponseUnmanagedBufferElement);
								httpResponseUnmanagedBufferElement = new HttpResponseUnmanagedBufferElement();
								if (disableRecycling)
								{
									httpResponseUnmanagedBufferElement.DisableRecycling();
								}
							}
						}
						while (num4 > 0);
					}
					if (httpResponseUnmanagedBufferElement.FreeBytes == 0)
					{
						arrayList.Add(httpResponseUnmanagedBufferElement);
						httpResponseUnmanagedBufferElement = null;
					}
				}
				else if (array3[i] == 1)
				{
					long num7 = 0L;
					long num8 = 0L;
					num2 = UnsafeIISMethods.MgdGetFileChunkInfo(this._context, i, out num7, out num8);
					Misc.ThrowIfFailedHr(num2);
					while (num8 > 0L && num7 >= 0L)
					{
						if (httpResponseUnmanagedBufferElement == null || httpResponseUnmanagedBufferElement.FreeBytes == 0)
						{
							if (httpResponseUnmanagedBufferElement != null)
							{
								arrayList.Add(httpResponseUnmanagedBufferElement);
							}
							httpResponseUnmanagedBufferElement = new HttpResponseUnmanagedBufferElement();
							if (disableRecycling)
							{
								httpResponseUnmanagedBufferElement.DisableRecycling();
							}
						}
						int num9 = httpResponseUnmanagedBufferElement.FreeBytes;
						if ((long)httpResponseUnmanagedBufferElement.FreeBytes > num8)
						{
							num9 = (int)num8;
						}
						num2 = UnsafeIISMethods.MgdReadChunkHandle(this._context, array[i], num7, ref num9, httpResponseUnmanagedBufferElement.FreeLocation);
						Misc.ThrowIfFailedHr(num2);
						httpResponseUnmanagedBufferElement.AdjustSize(num9);
						num8 -= (long)num9;
						num7 += (long)num9;
					}
				}
				IL_02F2:;
			}
			if (httpResponseUnmanagedBufferElement != null)
			{
				arrayList.Add(httpResponseUnmanagedBufferElement);
			}
			this.AllocatorProvider.IntPtrBufferAllocator.ReuseBuffer(array);
			this.AllocatorProvider.IntBufferAllocator.ReuseBuffer(array2);
			this.AllocatorProvider.IntBufferAllocator.ReuseBuffer(array3);
			return arrayList;
		}

		// Token: 0x06005E1D RID: 24093 RVA: 0x001464E0 File Offset: 0x001446E0
		internal bool IsResponseBuffered()
		{
			int num = 0;
			int num2 = UnsafeIISMethods.MgdGetResponseChunks(this._context, ref num, null, null, null);
			if (num2 != -2147024774)
			{
				Misc.ThrowIfFailedHr(num2);
			}
			return num > 0;
		}

		// Token: 0x06005E1E RID: 24094 RVA: 0x00146514 File Offset: 0x00144714
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		internal void SetPrincipal(IPrincipal user)
		{
			string text = null;
			string text2 = null;
			IntPtr intPtr = IntPtr.Zero;
			if (user != null)
			{
				if (user.Identity != null)
				{
					text = user.Identity.Name;
					text2 = user.Identity.AuthenticationType;
					WindowsIdentity windowsIdentity = user.Identity as WindowsIdentity;
					if (windowsIdentity != null)
					{
						intPtr = windowsIdentity.Token;
					}
					else if (AppSettings.AllowAnonymousImpersonation)
					{
						UnsafeIISMethods.MgdGetAnonymousUserToken(this._context, out intPtr);
					}
				}
				if (text == null)
				{
					text = string.Empty;
				}
				if (text2 == null)
				{
					text2 = string.Empty;
				}
				if (!IIS7WorkerRequest.IsValidUsername(text))
				{
					throw new ArgumentException();
				}
			}
			int num = UnsafeIISMethods.MgdSetRequestPrincipal(this._context, text, text2, intPtr);
			Misc.ThrowIfFailedHr(num);
		}

		// Token: 0x06005E1F RID: 24095 RVA: 0x001465B3 File Offset: 0x001447B3
		private static bool IsValidUsername(string username)
		{
			return AppSettings.AllowRelaxedHttpUserName || username.IndexOf('\0') == -1;
		}

		// Token: 0x06005E20 RID: 24096 RVA: 0x001465C8 File Offset: 0x001447C8
		internal void ResponseFilterInstalled()
		{
			UnsafeIISMethods.MgdSetResponseFilter(this._context);
		}

		// Token: 0x06005E21 RID: 24097 RVA: 0x001465D8 File Offset: 0x001447D8
		private void RaiseCommunicationError(int result, bool throwOnDisconnect)
		{
			if (UnsafeIISMethods.MgdIsClientConnected(this._context))
			{
				throw new HttpException(SR.GetString("Server_Support_Function_Error", new object[] { result.ToString("X8", CultureInfo.InvariantCulture) }), Marshal.GetExceptionForHR(result));
			}
			this.IncrementRequestsDisconnected();
			if (throwOnDisconnect)
			{
				throw new HttpException(SR.GetString("Server_Support_Function_Error_Disconnect", new object[] { result.ToString("X8", CultureInfo.InvariantCulture) }), result);
			}
		}

		// Token: 0x06005E22 RID: 24098 RVA: 0x00146658 File Offset: 0x00144858
		internal void ExplicitFlush()
		{
			bool flag = false;
			bool flag2;
			int num = UnsafeIISMethods.MgdExplicitFlush(this._context, flag, out flag2);
			if (num < 0)
			{
				this.RaiseCommunicationError(num, true);
			}
			this._headersSent = true;
		}

		// Token: 0x06005E23 RID: 24099 RVA: 0x0014668C File Offset: 0x0014488C
		internal void SetServerVariable(string name, string value)
		{
			int num = UnsafeIISMethods.MgdSetServerVariableW(this._context, name, value);
			Misc.ThrowIfFailedHr(num);
		}

		// Token: 0x06005E24 RID: 24100 RVA: 0x001466B0 File Offset: 0x001448B0
		internal void SetRequestHeader(string name, string value, bool replace)
		{
			int knownRequestHeaderIndex = HttpWorkerRequest.GetKnownRequestHeaderIndex(name);
			if (knownRequestHeaderIndex >= 0)
			{
				this.SetKnownRequestHeader(knownRequestHeaderIndex, value, replace);
				return;
			}
			this.SetUnknownRequestHeader(name, value, replace);
		}

		// Token: 0x06005E25 RID: 24101 RVA: 0x001466DC File Offset: 0x001448DC
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.High)]
		private void SetKnownRequestHeader(int index, string value, bool replace)
		{
			if (index == 39)
			{
				index = 40;
			}
			byte[] array;
			int nullTerminatedByteArray = StringUtil.GetNullTerminatedByteArray(this._headerEncoding, value, out array);
			int num = UnsafeIISMethods.MgdSetKnownHeader(this._context, true, replace, (ushort)index, array, (ushort)nullTerminatedByteArray);
			Misc.ThrowIfFailedHr(num);
		}

		// Token: 0x06005E26 RID: 24102 RVA: 0x0014671C File Offset: 0x0014491C
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.High)]
		private void SetUnknownRequestHeader(string name, string value, bool replace)
		{
			byte[] array;
			int nullTerminatedByteArray = StringUtil.GetNullTerminatedByteArray(this._headerEncoding, value, out array);
			byte[] array2;
			StringUtil.GetNullTerminatedByteArray(this._headerEncoding, name, out array2);
			int num = UnsafeIISMethods.MgdSetUnknownHeader(this._context, true, replace, array2, array, (ushort)nullTerminatedByteArray);
			Misc.ThrowIfFailedHr(num);
		}

		// Token: 0x06005E27 RID: 24103 RVA: 0x00146760 File Offset: 0x00144960
		internal void SetResponseHeader(string name, string value, bool replace)
		{
			int knownResponseHeaderIndex = HttpWorkerRequest.GetKnownResponseHeaderIndex(name);
			if (knownResponseHeaderIndex >= 0)
			{
				this.SetKnownResponseHeader(knownResponseHeaderIndex, value, replace);
				return;
			}
			this.SetUnknownResponseHeader(name, value, replace);
		}

		// Token: 0x06005E28 RID: 24104 RVA: 0x0014678C File Offset: 0x0014498C
		private void SetKnownResponseHeader(int index, string value, bool replace)
		{
			if (index == 29 || index == 27 || index == 26)
			{
				this.SetUnknownResponseHeader(HttpWorkerRequest.GetKnownResponseHeaderName(index), value, replace);
				return;
			}
			byte[] array;
			int nullTerminatedByteArray = StringUtil.GetNullTerminatedByteArray(this._headerEncoding, value, out array);
			int num = UnsafeIISMethods.MgdSetKnownHeader(this._context, false, replace, (ushort)index, array, (ushort)nullTerminatedByteArray);
			Misc.ThrowIfFailedHr(num);
		}

		// Token: 0x06005E29 RID: 24105 RVA: 0x001467E0 File Offset: 0x001449E0
		private void SetUnknownResponseHeader(string name, string value, bool replace)
		{
			if (StringUtil.EqualsIgnoreCase(name, "Set-Cookie"))
			{
				this.DisableIISCache();
			}
			byte[] array;
			int nullTerminatedByteArray = StringUtil.GetNullTerminatedByteArray(this._headerEncoding, value, out array);
			byte[] array2;
			StringUtil.GetNullTerminatedByteArray(this._headerEncoding, name, out array2);
			int num = UnsafeIISMethods.MgdSetUnknownHeader(this._context, false, replace, array2, array, (ushort)nullTerminatedByteArray);
			Misc.ThrowIfFailedHr(num);
		}

		// Token: 0x06005E2A RID: 24106 RVA: 0x00146838 File Offset: 0x00144A38
		private unsafe void GetServerVarChanges(HttpContext ctx)
		{
			int num2;
			IntPtr intPtr;
			IntPtr intPtr2;
			int num3;
			IntPtr intPtr3;
			int num = UnsafeIISMethods.MgdGetServerVarChanges(this._context, out num2, out intPtr, out intPtr2, out num3, out intPtr3);
			Misc.ThrowIfFailedHr(num);
			if (num3 != 0)
			{
				int* ptr = (int*)intPtr3.ToPointer();
				IntPtr* ptr2 = (IntPtr*)intPtr.ToPointer();
				IntPtr* ptr3 = (IntPtr*)intPtr2.ToPointer();
				for (int i = 0; i < num3; i++)
				{
					int num4 = ptr[i];
					IntPtr intPtr4 = ptr2[(IntPtr)num4 * (IntPtr)sizeof(IntPtr) / (IntPtr)sizeof(IntPtr)];
					IntPtr intPtr5 = ptr3[(IntPtr)num4 * (IntPtr)sizeof(IntPtr) / (IntPtr)sizeof(IntPtr)];
					string text = StringUtil.StringFromCharPtr(intPtr4, UnsafeNativeMethods.lstrlenA(intPtr4));
					string text2 = null;
					if (intPtr5 != IntPtr.Zero)
					{
						text2 = StringUtil.StringFromWCharPtr(intPtr5, UnsafeNativeMethods.lstrlenW(intPtr5));
					}
					ctx.Request.SynchronizeServerVariable(text, text2);
				}
			}
		}

		// Token: 0x06005E2B RID: 24107 RVA: 0x00146900 File Offset: 0x00144B00
		private unsafe void GetHeaderChanges(HttpContext ctx, bool forRequest)
		{
			int num = (forRequest ? 41 : 30);
			int num2 = -1;
			IntPtr intPtr;
			int num4;
			IntPtr intPtr2;
			IntPtr intPtr3;
			IntPtr intPtr4;
			int num5;
			IntPtr intPtr5;
			int num3 = UnsafeIISMethods.MgdGetHeaderChanges(this._context, forRequest, out intPtr, out num4, out intPtr2, out intPtr3, out intPtr4, out num5, out intPtr5);
			Misc.ThrowIfFailedHr(num3);
			int* ptr = (int*)intPtr4.ToPointer();
			IntPtr* ptr2 = (IntPtr*)intPtr.ToPointer();
			int i = 0;
			while (i < num + 1)
			{
				int num6 = ptr[i];
				if (num6 < 0)
				{
					break;
				}
				string text;
				if (forRequest)
				{
					if (num6 > 40)
					{
						throw new NotSupportedException();
					}
					if (num6 < 39)
					{
						text = HttpWorkerRequest.GetKnownRequestHeaderName(num6);
						goto IL_00B7;
					}
					if (num6 == 39)
					{
						text = "Translate";
						goto IL_00B7;
					}
					text = HttpWorkerRequest.GetKnownRequestHeaderName(39);
					goto IL_00B7;
				}
				else
				{
					if (num6 >= 30)
					{
						throw new NotSupportedException();
					}
					if (num6 != 26)
					{
						text = HttpWorkerRequest.GetKnownResponseHeaderName(num6);
						num2 = num6;
						goto IL_00B7;
					}
				}
				IL_010D:
				i++;
				continue;
				IL_00B7:
				IntPtr intPtr6 = ptr2[(IntPtr)num6 * (IntPtr)sizeof(IntPtr) / (IntPtr)sizeof(IntPtr)];
				string text2 = null;
				if (intPtr6 != IntPtr.Zero)
				{
					text2 = StringUtil.StringFromCharPtr(intPtr6, UnsafeNativeMethods.lstrlenA(intPtr6));
				}
				if (forRequest)
				{
					ctx.Request.SynchronizeHeader(text, text2);
					goto IL_010D;
				}
				ctx.Response.SynchronizeHeader(num2, text, text2);
				goto IL_010D;
			}
			if (num5 != 0)
			{
				int* ptr3 = (int*)intPtr5.ToPointer();
				IntPtr* ptr4 = (IntPtr*)intPtr2.ToPointer();
				IntPtr* ptr5 = (IntPtr*)intPtr3.ToPointer();
				for (int j = 0; j < num5; j++)
				{
					int num7 = ptr3[j];
					IntPtr intPtr7 = ptr4[(IntPtr)num7 * (IntPtr)sizeof(IntPtr) / (IntPtr)sizeof(IntPtr)];
					IntPtr intPtr8 = ((num7 < num4) ? ptr5[(IntPtr)num7 * (IntPtr)sizeof(IntPtr) / (IntPtr)sizeof(IntPtr)] : IntPtr.Zero);
					string text3 = StringUtil.StringFromCharPtr(intPtr7, UnsafeNativeMethods.lstrlenA(intPtr7));
					string text4 = null;
					if (intPtr8 != IntPtr.Zero)
					{
						text4 = StringUtil.StringFromCharPtr(intPtr8, UnsafeNativeMethods.lstrlenA(intPtr8));
					}
					if (forRequest)
					{
						ctx.Request.SynchronizeHeader(text3, text4);
					}
					else
					{
						int num8 = -1;
						if (StringUtil.EqualsIgnoreCase(text3, "Set-Cookie"))
						{
							num8 = 27;
						}
						ctx.Response.SynchronizeHeader(num8, text3, text4);
					}
				}
			}
		}

		// Token: 0x06005E2C RID: 24108 RVA: 0x00146B08 File Offset: 0x00144D08
		private IPrincipal GetUserPrincipal()
		{
			int num = 0;
			int num2 = 0;
			IntPtr intPtr;
			IntPtr intPtr2;
			IntPtr intPtr3;
			IntPtr intPtr4;
			int num3 = UnsafeIISMethods.MgdGetPrincipal(this._context, AppDomain.CurrentDomain.Id, out intPtr, out intPtr2, ref num, out intPtr3, ref num2, out intPtr4);
			Misc.ThrowIfFailedHr(num3);
			if (intPtr4 != IntPtr.Zero)
			{
				try
				{
					return (IPrincipal)GCUtil.UnrootObject(intPtr4);
				}
				catch (Exception ex)
				{
					throw new HttpException(SR.GetString("Failed_to_execute_child_request"), ex);
				}
			}
			string text = string.Empty;
			if (intPtr3 != IntPtr.Zero && num2 > 0)
			{
				text = StringUtil.StringFromWCharPtr(intPtr3, num2);
			}
			string text2 = string.Empty;
			if (intPtr2 != IntPtr.Zero && num > 0)
			{
				text2 = StringUtil.StringFromWCharPtr(intPtr2, num);
			}
			IPrincipal principal;
			if (string.IsNullOrEmpty(text))
			{
				if (WindowsAuthenticationModule.IsEnabled)
				{
					principal = WindowsAuthenticationModule.AnonymousPrincipal;
				}
				else
				{
					principal = null;
				}
			}
			else if (intPtr != IntPtr.Zero)
			{
				IIdentity identity = new WindowsIdentity(intPtr, text2, WindowsAccountType.Normal, true);
				principal = new WindowsPrincipal((WindowsIdentity)identity);
			}
			else
			{
				IIdentity identity = new GenericIdentity(text, text2);
				principal = new IIS7UserPrincipal(this, identity);
			}
			return principal;
		}

		// Token: 0x06005E2D RID: 24109 RVA: 0x00146C34 File Offset: 0x00144E34
		internal bool IsUserInRole(string role)
		{
			bool flag = false;
			int num = UnsafeIISMethods.MgdIsInRole(this._context, role, out flag);
			Misc.ThrowIfFailedHr(num);
			return flag;
		}

		// Token: 0x17001B5A RID: 7002
		// (get) Token: 0x06005E2E RID: 24110 RVA: 0x00146C5C File Offset: 0x00144E5C
		private static bool IsAuthenticationEnabled
		{
			get
			{
				if (!IIS7WorkerRequest.s_AuthenticationChecked)
				{
					bool flag = AuthenticationConfig.Mode > AuthenticationMode.None;
					IIS7WorkerRequest.s_AuthenticationEnabled = flag;
					IIS7WorkerRequest.s_AuthenticationChecked = true;
				}
				return IIS7WorkerRequest.s_AuthenticationEnabled;
			}
		}

		// Token: 0x06005E2F RID: 24111 RVA: 0x00146C90 File Offset: 0x00144E90
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		internal void SynchronizeVariables(HttpContext context)
		{
			if (context.IsChangeInServerVars)
			{
				this.GetServerVarChanges(context);
			}
			if (context.IsChangeInRequestHeaders)
			{
				this.GetHeaderChanges(context, true);
			}
			if (context.IsChangeInResponseHeaders)
			{
				this.GetHeaderChanges(context, false);
			}
			if (context.IsChangeInResponseStatus)
			{
				this.GetStatusChanges(context);
			}
			if (context.IsChangeInUserPrincipal && IIS7WorkerRequest.IsAuthenticationEnabled)
			{
				context.SetPrincipalNoDemand(this.GetUserPrincipal(), false);
			}
			if (context.AreResponseHeadersSent)
			{
				context.Response.HeadersWritten = true;
			}
		}

		// Token: 0x17001B5B RID: 7003
		// (get) Token: 0x06005E30 RID: 24112 RVA: 0x00007722 File Offset: 0x00005922
		internal override bool SupportsExecuteUrl
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06005E31 RID: 24113 RVA: 0x00146D0C File Offset: 0x00144F0C
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		internal void ScheduleExecuteUrl(string url, string queryString, string method, bool preserveForm, byte[] entity, NameValueCollection headers, bool preserveUser)
		{
			string[] array = null;
			string[] array2 = null;
			int num = 0;
			if (headers != null && headers.Count > 0)
			{
				num = headers.Count;
				array = new string[num];
				array2 = new string[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = headers.GetKey(i);
					array2[i] = headers.Get(i);
				}
			}
			bool flag = !string.IsNullOrEmpty(queryString);
			if (flag)
			{
				url = url + "?" + queryString;
			}
			int num2 = UnsafeIISMethods.MgdExecuteUrl(this._context, url, flag, preserveForm, entity, (uint)((entity == null) ? 0 : entity.Length), method, num, array, array2, preserveUser);
			if (num2 == -2147024846)
			{
				throw new InvalidOperationException(SR.GetString("TransferRequest_cannot_be_invoked_more_than_once"));
			}
			Misc.ThrowIfFailedHr(num2);
		}

		// Token: 0x06005E32 RID: 24114 RVA: 0x00146DCC File Offset: 0x00144FCC
		public unsafe override byte[] GetQueryStringRawBytes()
		{
			int num;
			IntPtr queryStringPtr = this.GetQueryStringPtr(out num);
			if (num == 0)
			{
				return null;
			}
			byte[] array = new byte[num];
			char* ptr = (char*)(void*)queryStringPtr;
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (byte)ptr[i];
			}
			return array;
		}

		// Token: 0x06005E33 RID: 24115 RVA: 0x00146E15 File Offset: 0x00145015
		public override byte[] GetClientCertificate()
		{
			if (!this._clientCertFetched)
			{
				this.FetchClientCertificate();
			}
			return this._clientCert;
		}

		// Token: 0x06005E34 RID: 24116 RVA: 0x00146E2B File Offset: 0x0014502B
		public override DateTime GetClientCertificateValidFrom()
		{
			if (!this._clientCertFetched)
			{
				this.FetchClientCertificate();
			}
			return this._clientCertValidFrom;
		}

		// Token: 0x06005E35 RID: 24117 RVA: 0x00146E41 File Offset: 0x00145041
		public override DateTime GetClientCertificateValidUntil()
		{
			if (!this._clientCertFetched)
			{
				this.FetchClientCertificate();
			}
			return this._clientCertValidUntil;
		}

		// Token: 0x06005E36 RID: 24118 RVA: 0x00146E57 File Offset: 0x00145057
		public override byte[] GetClientCertificateBinaryIssuer()
		{
			if (!this._clientCertFetched)
			{
				this.FetchClientCertificate();
			}
			return this._clientCertBinaryIssuer;
		}

		// Token: 0x06005E37 RID: 24119 RVA: 0x00146E6D File Offset: 0x0014506D
		public override int GetClientCertificateEncoding()
		{
			if (!this._clientCertFetched)
			{
				this.FetchClientCertificate();
			}
			return this._clientCertEncoding;
		}

		// Token: 0x06005E38 RID: 24120 RVA: 0x00146E83 File Offset: 0x00145083
		public override byte[] GetClientCertificatePublicKey()
		{
			if (!this._clientCertFetched)
			{
				this.FetchClientCertificate();
			}
			return this._clientCertPublicKey;
		}

		// Token: 0x06005E39 RID: 24121 RVA: 0x00146E9C File Offset: 0x0014509C
		private void FetchClientCertificate()
		{
			if (this._clientCertFetched)
			{
				return;
			}
			this._clientCertFetched = true;
			IntPtr intPtr;
			int num2;
			IntPtr intPtr2;
			int num3;
			IntPtr intPtr3;
			int num4;
			uint num5;
			long num6;
			long num7;
			int num = UnsafeIISMethods.MgdGetClientCertificate(this._context, out intPtr, out num2, out intPtr2, out num3, out intPtr3, out num4, out num5, out num6, out num7);
			Misc.ThrowIfFailedHr(num);
			this._clientCertEncoding = (int)num5;
			if (num2 > 0)
			{
				this._clientCert = new byte[num2];
				Misc.CopyMemory(intPtr, 0, this._clientCert, 0, num2);
			}
			if (num3 > 0)
			{
				this._clientCertBinaryIssuer = new byte[num3];
				Misc.CopyMemory(intPtr2, 0, this._clientCertBinaryIssuer, 0, num3);
			}
			if (num4 > 0)
			{
				this._clientCertPublicKey = new byte[num4];
				Misc.CopyMemory(intPtr3, 0, this._clientCertPublicKey, 0, num4);
			}
			this._clientCertValidFrom = ((num6 != 0L) ? DateTime.FromFileTime(num6) : DateTime.Now);
			this._clientCertValidUntil = ((num7 != 0L) ? DateTime.FromFileTime(num7) : DateTime.Now);
		}

		// Token: 0x06005E3A RID: 24122 RVA: 0x00146F78 File Offset: 0x00145178
		internal ITlsTokenBindingInfo GetTlsTokenBindingInfo()
		{
			TlsTokenBindingHandle tlsTokenBindingHandle = new TlsTokenBindingHandle(this._context);
			if (tlsTokenBindingHandle.IsInvalid)
			{
				return null;
			}
			byte[] providedToken;
			byte[] referredToken;
			using (tlsTokenBindingHandle)
			{
				providedToken = tlsTokenBindingHandle.GetProvidedToken();
				referredToken = tlsTokenBindingHandle.GetReferredToken();
			}
			if (providedToken != null || referredToken != null)
			{
				return new TlsTokenBindingInfo(providedToken, referredToken);
			}
			return null;
		}

		// Token: 0x06005E3B RID: 24123 RVA: 0x00146FD8 File Offset: 0x001451D8
		public override string MapPath(string path)
		{
			return HostingEnvironment.MapPathInternal(path);
		}

		// Token: 0x17001B5C RID: 7004
		// (get) Token: 0x06005E3C RID: 24124 RVA: 0x001273B8 File Offset: 0x001255B8
		public override string MachineConfigPath
		{
			get
			{
				return HttpConfigurationSystem.MachineConfigurationFilePath;
			}
		}

		// Token: 0x17001B5D RID: 7005
		// (get) Token: 0x06005E3D RID: 24125 RVA: 0x001273BF File Offset: 0x001255BF
		public override string RootWebConfigPath
		{
			get
			{
				return HttpConfigurationSystem.RootWebConfigurationFilePath;
			}
		}

		// Token: 0x17001B5E RID: 7006
		// (get) Token: 0x06005E3E RID: 24126 RVA: 0x00146FE0 File Offset: 0x001451E0
		public override string MachineInstallDirectory
		{
			get
			{
				return HttpRuntime.AspInstallDirectory;
			}
		}

		// Token: 0x17001B5F RID: 7007
		// (get) Token: 0x06005E3F RID: 24127 RVA: 0x00146FE8 File Offset: 0x001451E8
		internal ChannelBinding HttpChannelBindingToken
		{
			get
			{
				if (this._channelBindingToken == null)
				{
					IntPtr zero = IntPtr.Zero;
					int num = 0;
					int num2 = UnsafeIISMethods.MgdGetChannelBindingToken(this._context, out zero, out num);
					if (num2 == -2147467263)
					{
						throw new PlatformNotSupportedException();
					}
					Misc.ThrowIfFailedHr(num2);
					this._channelBindingToken = new HttpChannelBindingToken(zero, num);
				}
				return this._channelBindingToken;
			}
		}

		// Token: 0x06005E40 RID: 24128 RVA: 0x00147040 File Offset: 0x00145240
		internal void InsertEntityBody(byte[] buffer, int offset, int count)
		{
			int num = UnsafeIISMethods.MgdInsertEntityBody(this._context, buffer, offset, count);
			Misc.ThrowIfFailedHr(num);
		}

		// Token: 0x06005E41 RID: 24129 RVA: 0x00147062 File Offset: 0x00145262
		internal bool IsWebSocketModuleActive()
		{
			return this.GetServerVariableInternal("WEBSOCKET_VERSION") != null;
		}

		// Token: 0x06005E42 RID: 24130 RVA: 0x00147072 File Offset: 0x00145272
		internal bool IsWebSocketRequest()
		{
			return string.Equals(this.GetServerVariableInternal("IIS_WEBSOCK"), "websockets", StringComparison.Ordinal);
		}

		// Token: 0x06005E43 RID: 24131 RVA: 0x0014708C File Offset: 0x0014528C
		internal void AcceptWebSocket()
		{
			int num = UnsafeIISMethods.MgdAcceptWebSocket(this._context);
			Misc.ThrowIfFailedHr(num);
		}

		// Token: 0x06005E44 RID: 24132 RVA: 0x001470AC File Offset: 0x001452AC
		internal UnmanagedWebSocketContext GetWebSocketContext()
		{
			IntPtr intPtr;
			int num = UnsafeIISMethods.MgdGetWebSocketContext(this._context, out intPtr);
			if (num < 0 || intPtr == IntPtr.Zero)
			{
				return null;
			}
			return new UnmanagedWebSocketContext(intPtr);
		}

		// Token: 0x06005E45 RID: 24133 RVA: 0x001470E0 File Offset: 0x001452E0
		internal bool GetIsChildRequest()
		{
			bool flag;
			int num = UnsafeIISMethods.MgdGetIsChildContext(this._context, out flag);
			Misc.ThrowIfFailedHr(num);
			return flag;
		}

		// Token: 0x17001B60 RID: 7008
		// (get) Token: 0x06005E46 RID: 24134 RVA: 0x00147104 File Offset: 0x00145304
		// (set) Token: 0x06005E47 RID: 24135 RVA: 0x00147176 File Offset: 0x00145376
		internal IAllocatorProvider AllocatorProvider
		{
			private get
			{
				if (this._allocator == null)
				{
					if (IIS7WorkerRequest.s_DefaultAllocator == null)
					{
						IBufferAllocator bufferAllocator = new IntegerArrayAllocator(128, 64);
						IBufferAllocator bufferAllocator2 = new IntPtrArrayAllocator(128, 64);
						Interlocked.CompareExchange<IAllocatorProvider>(ref IIS7WorkerRequest.s_DefaultAllocator, new AllocatorProvider
						{
							IntBufferAllocator = new BufferAllocatorWrapper<int>(bufferAllocator),
							IntPtrBufferAllocator = new BufferAllocatorWrapper<IntPtr>(bufferAllocator2)
						}, null);
					}
					this._allocator = IIS7WorkerRequest.s_DefaultAllocator;
				}
				return this._allocator;
			}
			set
			{
				this._allocator = value;
			}
		}

		// Token: 0x04003131 RID: 12593
		private const int IisHeaderTranslate = 39;

		// Token: 0x04003132 RID: 12594
		private const string IisHeaderTranslateName = "Translate";

		// Token: 0x04003133 RID: 12595
		private const int IisHeaderUserAgent = 40;

		// Token: 0x04003134 RID: 12596
		private const int IisRequestHeaderMaximum = 41;

		// Token: 0x04003135 RID: 12597
		private static readonly Version IIS_VERSION_70 = new Version(7, 0);

		// Token: 0x04003136 RID: 12598
		private static readonly Version IIS_VERSION_75 = new Version(7, 5);

		// Token: 0x04003137 RID: 12599
		private static readonly Version IIS_VERSION_80 = new Version(8, 0);

		// Token: 0x04003138 RID: 12600
		private IntPtr _context;

		// Token: 0x04003139 RID: 12601
		private IntPtr _pCookedUrl;

		// Token: 0x0400313A RID: 12602
		private Encoding _headerEncoding = Encoding.UTF8;

		// Token: 0x0400313B RID: 12603
		private AsyncResultBase _asyncResultBase;

		// Token: 0x0400313C RID: 12604
		private int _contentType;

		// Token: 0x0400313D RID: 12605
		private int _contentTotalLength;

		// Token: 0x0400313E RID: 12606
		private string _appPath;

		// Token: 0x0400313F RID: 12607
		private string _appPathTranslated;

		// Token: 0x04003140 RID: 12608
		private string _path;

		// Token: 0x04003141 RID: 12609
		private string _queryString;

		// Token: 0x04003142 RID: 12610
		private string _filePath;

		// Token: 0x04003143 RID: 12611
		private string _pathInfo;

		// Token: 0x04003144 RID: 12612
		private string _pathTranslated;

		// Token: 0x04003145 RID: 12613
		private string _httpVerb;

		// Token: 0x04003146 RID: 12614
		private bool _rewriteNotifyDisabled;

		// Token: 0x04003147 RID: 12615
		private bool _rebaseClientPath;

		// Token: 0x04003148 RID: 12616
		private bool _requestHeadersAvailable;

		// Token: 0x04003149 RID: 12617
		private string[][] _unknownRequestHeaders;

		// Token: 0x0400314A RID: 12618
		private string[] _knownRequestHeaders;

		// Token: 0x0400314B RID: 12619
		private int _cachedResponseBodyLength;

		// Token: 0x0400314C RID: 12620
		private ArrayList _cachedResponseBodyBytes;

		// Token: 0x0400314D RID: 12621
		private bool _preloadedLengthRead;

		// Token: 0x0400314E RID: 12622
		private int _preloadedLength;

		// Token: 0x0400314F RID: 12623
		private bool _preloadedContentRead;

		// Token: 0x04003150 RID: 12624
		private byte[] _preloadedContent;

		// Token: 0x04003151 RID: 12625
		private string _cacheUrl;

		// Token: 0x04003152 RID: 12626
		private const int CONTENT_NONE = 0;

		// Token: 0x04003153 RID: 12627
		private const int CONTENT_FORM = 1;

		// Token: 0x04003154 RID: 12628
		private const int CONTENT_MULTIPART = 2;

		// Token: 0x04003155 RID: 12629
		private const int CONTENT_OTHER = 3;

		// Token: 0x04003156 RID: 12630
		private const int MIN_ASYNC_SIZE = 2048;

		// Token: 0x04003157 RID: 12631
		private static volatile bool s_AuthenticationChecked;

		// Token: 0x04003158 RID: 12632
		private static bool s_AuthenticationEnabled;

		// Token: 0x04003159 RID: 12633
		private static readonly char[] s_ColonOrNL = new char[] { ':', '\n' };

		// Token: 0x0400315A RID: 12634
		private Guid _traceId;

		// Token: 0x0400315B RID: 12635
		private bool _traceEnabled;

		// Token: 0x0400315C RID: 12636
		private bool _connectionClosed;

		// Token: 0x0400315D RID: 12637
		private bool _disconnected;

		// Token: 0x0400315E RID: 12638
		private bool _headersSent;

		// Token: 0x0400315F RID: 12639
		private bool _trySkipIisCustomErrors;

		// Token: 0x04003160 RID: 12640
		private bool _clientCertFetched;

		// Token: 0x04003161 RID: 12641
		private DateTime _clientCertValidFrom;

		// Token: 0x04003162 RID: 12642
		private DateTime _clientCertValidUntil;

		// Token: 0x04003163 RID: 12643
		private byte[] _clientCert;

		// Token: 0x04003164 RID: 12644
		private int _clientCertEncoding;

		// Token: 0x04003165 RID: 12645
		private byte[] _clientCertPublicKey;

		// Token: 0x04003166 RID: 12646
		private byte[] _clientCertBinaryIssuer;

		// Token: 0x04003167 RID: 12647
		private ChannelBinding _channelBindingToken;

		// Token: 0x04003168 RID: 12648
		private readonly object _disposeLockObj = new object();

		// Token: 0x04003169 RID: 12649
		private CancellationTokenHelper _clientDisconnectTokenHelper;

		// Token: 0x0400316A RID: 12650
		private static IAllocatorProvider s_DefaultAllocator;

		// Token: 0x0400316B RID: 12651
		private IAllocatorProvider _allocator;
	}
}
