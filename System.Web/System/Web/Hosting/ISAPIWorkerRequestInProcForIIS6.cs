using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007CC RID: 1996
	internal class ISAPIWorkerRequestInProcForIIS6 : ISAPIWorkerRequestInProc
	{
		// Token: 0x06005FC7 RID: 24519 RVA: 0x0014A597 File Offset: 0x00148797
		internal ISAPIWorkerRequestInProcForIIS6(IntPtr ecb)
			: base(ecb)
		{
		}

		// Token: 0x06005FC8 RID: 24520 RVA: 0x0014A5A0 File Offset: 0x001487A0
		internal static void WaitForPendingAsyncIo()
		{
			while (ISAPIWorkerRequestInProcForIIS6._asyncIoCount != 0)
			{
				Thread.Sleep(250);
			}
		}

		// Token: 0x06005FC9 RID: 24521 RVA: 0x0014A5B5 File Offset: 0x001487B5
		internal override void SendEmptyResponse()
		{
			UnsafeNativeMethods.UpdateLastActivityTimeForHealthMonitor();
		}

		// Token: 0x06005FCA RID: 24522 RVA: 0x0014A5BC File Offset: 0x001487BC
		public override string GetRawUrl()
		{
			return HttpWorkerRequest.GetRawUrlHelper(this.GetUnicodeServerVariable(7));
		}

		// Token: 0x06005FCB RID: 24523 RVA: 0x0014A5D8 File Offset: 0x001487D8
		internal override void ReadRequestBasics()
		{
			if (this._ecb == IntPtr.Zero)
			{
				return;
			}
			this.GetBasicServerVariables();
			int num = this._path.Length - this._filePath.Length;
			if (num > 0)
			{
				this._pathInfo = this._path.Substring(this._filePath.Length);
				int num2 = this._pathTranslated.Length - num;
				if (num2 > 0)
				{
					this._pathTranslated = this._pathTranslated.Substring(0, num2);
				}
			}
			else
			{
				this._filePath = this._path;
				this._pathInfo = string.Empty;
			}
			this._appPath = HostingEnvironment.ApplicationVirtualPath;
			int[] array = null;
			try
			{
				array = RecyclableArrayHelper.GetIntegerArray(4);
				UnsafeNativeMethods.EcbGetBasicsContentInfo(this._ecb, array);
				this._contentType = array[0];
				this._contentTotalLength = array[1];
				this._contentAvailLength = array[2];
				this._queryStringLength = array[3];
			}
			finally
			{
				RecyclableArrayHelper.ReuseIntegerArray(array);
			}
		}

		// Token: 0x06005FCC RID: 24524 RVA: 0x0014A6D4 File Offset: 0x001488D4
		private void GetBasicServerVariables()
		{
			if (this._ecb == IntPtr.Zero)
			{
				return;
			}
			if (this._basicServerVars != null)
			{
				return;
			}
			this._basicServerVars = new string[12];
			ServerVarCharBuffer serverVarCharBuffer = new ServerVarCharBuffer();
			try
			{
				int[] array = new int[12];
				int num = 0;
				int num2 = UnsafeNativeMethods.EcbGetUnicodeServerVariables(this._ecb, serverVarCharBuffer.PinnedAddress, serverVarCharBuffer.Length, array, array.Length, 0, ref num);
				if (num > serverVarCharBuffer.Length)
				{
					serverVarCharBuffer.Resize(num);
					num2 = UnsafeNativeMethods.EcbGetUnicodeServerVariables(this._ecb, serverVarCharBuffer.PinnedAddress, serverVarCharBuffer.Length, array, array.Length, 0, ref num);
				}
				Misc.ThrowIfFailedHr(num2);
				IntPtr pinnedAddress = serverVarCharBuffer.PinnedAddress;
				for (int i = 0; i < this._basicServerVars.Length; i++)
				{
					this._basicServerVars[i] = Marshal.PtrToStringUni(pinnedAddress, array[i]);
					pinnedAddress = new IntPtr((long)pinnedAddress + 2L * (1L + (long)array[i]));
				}
				this._appPathTranslated = this._basicServerVars[2];
				this._method = this._basicServerVars[3];
				this._path = this._basicServerVars[4];
				this._pathTranslated = this._basicServerVars[5];
				this._filePath = this._basicServerVars[6];
			}
			finally
			{
				serverVarCharBuffer.Dispose();
			}
		}

		// Token: 0x06005FCD RID: 24525 RVA: 0x0014A81C File Offset: 0x00148A1C
		protected override void GetAdditionalServerVariables()
		{
			if (this._ecb == IntPtr.Zero)
			{
				return;
			}
			if (this._additionalServerVars != null)
			{
				return;
			}
			this._additionalServerVars = new string[23];
			ServerVarCharBuffer serverVarCharBuffer = new ServerVarCharBuffer();
			try
			{
				int[] array = new int[23];
				int num = 0;
				int num2 = UnsafeNativeMethods.EcbGetUnicodeServerVariables(this._ecb, serverVarCharBuffer.PinnedAddress, serverVarCharBuffer.Length, array, array.Length, 12, ref num);
				if (num > serverVarCharBuffer.Length)
				{
					serverVarCharBuffer.Resize(num);
					num2 = UnsafeNativeMethods.EcbGetUnicodeServerVariables(this._ecb, serverVarCharBuffer.PinnedAddress, serverVarCharBuffer.Length, array, array.Length, 12, ref num);
				}
				if (num2 != 0)
				{
					Marshal.ThrowExceptionForHR(num2);
				}
				IntPtr pinnedAddress = serverVarCharBuffer.PinnedAddress;
				for (int i = 0; i < this._additionalServerVars.Length; i++)
				{
					this._additionalServerVars[i] = Marshal.PtrToStringUni(pinnedAddress, array[i]);
					pinnedAddress = new IntPtr((long)pinnedAddress + 2L * (1L + (long)array[i]));
				}
			}
			finally
			{
				serverVarCharBuffer.Dispose();
			}
		}

		// Token: 0x06005FCE RID: 24526 RVA: 0x0014A924 File Offset: 0x00148B24
		protected override string GetServerVariableCore(string name)
		{
			if (StringUtil.StringStartsWith(name, "HTTP_"))
			{
				return base.GetServerVariableCore(name);
			}
			return this.GetUnicodeServerVariable("UNICODE_" + name);
		}

		// Token: 0x06005FCF RID: 24527 RVA: 0x0014A94C File Offset: 0x00148B4C
		private string GetUnicodeServerVariable(string name)
		{
			string text = null;
			ServerVarCharBuffer serverVarCharBuffer = new ServerVarCharBuffer();
			try
			{
				text = this.GetUnicodeServerVariable(name, serverVarCharBuffer);
			}
			finally
			{
				serverVarCharBuffer.Dispose();
			}
			return text;
		}

		// Token: 0x06005FD0 RID: 24528 RVA: 0x0014A984 File Offset: 0x00148B84
		private string GetUnicodeServerVariable(int nameIndex)
		{
			string text = null;
			ServerVarCharBuffer serverVarCharBuffer = new ServerVarCharBuffer();
			try
			{
				text = this.GetUnicodeServerVariable(nameIndex, serverVarCharBuffer);
			}
			finally
			{
				serverVarCharBuffer.Dispose();
			}
			return text;
		}

		// Token: 0x06005FD1 RID: 24529 RVA: 0x0014A9BC File Offset: 0x00148BBC
		private string GetUnicodeServerVariable(string name, ServerVarCharBuffer buffer)
		{
			if (this._ecb == IntPtr.Zero)
			{
				return null;
			}
			int num = UnsafeNativeMethods.EcbGetUnicodeServerVariable(this._ecb, name, buffer.PinnedAddress, buffer.Length);
			if (num < 0)
			{
				buffer.Resize(-num);
				num = UnsafeNativeMethods.EcbGetUnicodeServerVariable(this._ecb, name, buffer.PinnedAddress, buffer.Length);
			}
			if (num > 0)
			{
				return Marshal.PtrToStringUni(buffer.PinnedAddress, num);
			}
			return null;
		}

		// Token: 0x06005FD2 RID: 24530 RVA: 0x0014AA30 File Offset: 0x00148C30
		private string GetUnicodeServerVariable(int nameIndex, ServerVarCharBuffer buffer)
		{
			if (this._ecb == IntPtr.Zero)
			{
				return null;
			}
			int num = UnsafeNativeMethods.EcbGetUnicodeServerVariableByIndex(this._ecb, nameIndex, buffer.PinnedAddress, buffer.Length);
			if (num < 0)
			{
				buffer.Resize(-num);
				num = UnsafeNativeMethods.EcbGetUnicodeServerVariableByIndex(this._ecb, nameIndex, buffer.PinnedAddress, buffer.Length);
			}
			if (num > 0)
			{
				return Marshal.PtrToStringUni(buffer.PinnedAddress, num);
			}
			return null;
		}

		// Token: 0x06005FD3 RID: 24531 RVA: 0x0014AAA1 File Offset: 0x00148CA1
		internal override MemoryBytes PackageFile(string filename, long offset, long size, bool isImpersonating)
		{
			return new MemoryBytes(filename, offset, size);
		}

		// Token: 0x17001B73 RID: 7027
		// (get) Token: 0x06005FD4 RID: 24532 RVA: 0x000097B7 File Offset: 0x000079B7
		internal override bool SupportsLongTransmitFile
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06005FD5 RID: 24533 RVA: 0x0014AAAC File Offset: 0x00148CAC
		internal override void FlushCore(byte[] status, byte[] header, int keepConnected, int totalBodySize, int numBodyFragments, IntPtr[] bodyFragments, int[] bodyFragmentLengths, int doneWithSession, int finalStatus, out bool async)
		{
			async = false;
			if (this._ecb == IntPtr.Zero)
			{
				return;
			}
			if (this._headersSentFromExecuteUrl)
			{
				status = null;
				header = null;
			}
			bool flag = false;
			if (doneWithSession != 0 && !HttpRuntime.ShutdownInProgress && (this._ignoreMinAsyncSize || totalBodySize >= 2048))
			{
				if (this._requiresAsyncFlushCallback)
				{
					this._asyncFlushCompletionCallback = new ISAPIAsyncCompletionCallback(this.OnAsyncFlushCompletion);
					this._asyncFinalStatus = finalStatus;
					this._rootedThis = GCHandle.Alloc(this);
					doneWithSession = 0;
					async = true;
					Interlocked.Increment(ref ISAPIWorkerRequestInProcForIIS6._asyncIoCount);
				}
				else
				{
					this._asyncFlushCompletionCallback = null;
					doneWithSession = 0;
					async = true;
				}
			}
			else
			{
				flag = this._asyncResultBase is FlushAsyncResult;
				if (flag)
				{
					this._requiresAsyncFlushCallback = true;
					this._asyncFlushCompletionCallback = new ISAPIAsyncCompletionCallback(this.OnAsyncFlushCompletion);
					this._asyncFinalStatus = finalStatus;
					this._rootedThis = GCHandle.Alloc(this);
					async = true;
					Interlocked.Increment(ref ISAPIWorkerRequestInProcForIIS6._asyncIoCount);
				}
			}
			int num = (this._trySkipIisCustomErrors ? (finalStatus | 64) : finalStatus);
			int num2 = UnsafeNativeMethods.EcbFlushCore(this._ecb, status, header, keepConnected, totalBodySize, numBodyFragments, bodyFragments, bodyFragmentLengths, doneWithSession, num, this._cacheInKernelMode ? 1 : 0, async ? 1 : 0, this._asyncFlushCompletionCallback);
			if ((!this._requiresAsyncFlushCallback && num2 == 0) & async)
			{
				base.UnlockCachedResponseBytesOnceAfterIoComplete();
				base.CallEndOfRequestCallbackOnceAfterAllIoComplete();
				return;
			}
			if ((num2 != 0) & async)
			{
				async = false;
				if (!flag)
				{
					UnsafeNativeMethods.EcbFlushCore(this._ecb, null, null, 0, 0, 0, null, null, 1, this._asyncFinalStatus, 0, 0, null);
				}
				if (this._asyncFlushCompletionCallback != null)
				{
					this._rootedThis.Free();
					Interlocked.Decrement(ref ISAPIWorkerRequestInProcForIIS6._asyncIoCount);
				}
				if (flag)
				{
					this._asyncResultBase = null;
					this.IncrementRequestsDisconnected();
					throw new HttpException(SR.GetString("ClientDisconnected"), num2);
				}
			}
			else if (num2 != 0 && !async && doneWithSession == 0 && !this._serverSupportFunctionError)
			{
				this._serverSupportFunctionError = true;
				string text = "Server_Support_Function_Error";
				if (num2 == -2147014843 || num2 == -2147014842)
				{
					text = "Server_Support_Function_Error_Disconnect";
					this.IncrementRequestsDisconnected();
				}
				throw new HttpException(SR.GetString(text, new object[] { num2.ToString("X8", CultureInfo.InvariantCulture) }), num2);
			}
		}

		// Token: 0x06005FD6 RID: 24534 RVA: 0x0014ACDC File Offset: 0x00148EDC
		private void OnAsyncFlushCompletion(IntPtr ecb, int byteCount, int error)
		{
			try
			{
				FlushAsyncResult flushAsyncResult = this._asyncResultBase as FlushAsyncResult;
				this._rootedThis.Free();
				if (flushAsyncResult == null)
				{
					UnsafeNativeMethods.EcbFlushCore(ecb, null, null, 0, 0, 0, null, null, 1, this._asyncFinalStatus, 0, 0, null);
				}
				else
				{
					flushAsyncResult.HResult = error;
				}
				base.UnlockCachedResponseBytesOnceAfterIoComplete();
				UnsafeNativeMethods.RevertToSelf();
				if (flushAsyncResult == null)
				{
					base.CallEndOfRequestCallbackOnceAfterAllIoComplete();
				}
			}
			finally
			{
				Interlocked.Decrement(ref ISAPIWorkerRequestInProcForIIS6._asyncIoCount);
			}
		}

		// Token: 0x06005FD7 RID: 24535 RVA: 0x0014AD58 File Offset: 0x00148F58
		internal override string SetupKernelCaching(int secondsToLive, string originalCacheUrl, bool enableKernelCacheForVaryByStar)
		{
			if (this._ecb == IntPtr.Zero || this._disableKernelCache)
			{
				return null;
			}
			string unicodeServerVariable = this.GetUnicodeServerVariable(7);
			if (originalCacheUrl != null && originalCacheUrl != unicodeServerVariable)
			{
				return null;
			}
			if (string.IsNullOrEmpty(unicodeServerVariable) || (!enableKernelCacheForVaryByStar && unicodeServerVariable.IndexOf('?') != -1))
			{
				return null;
			}
			this._cacheInKernelMode = true;
			return unicodeServerVariable;
		}

		// Token: 0x06005FD8 RID: 24536 RVA: 0x0014ADB7 File Offset: 0x00148FB7
		internal override void DisableKernelCache()
		{
			this._disableKernelCache = true;
			this._cacheInKernelMode = false;
		}

		// Token: 0x17001B74 RID: 7028
		// (get) Token: 0x06005FD9 RID: 24537 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool SupportsAsyncFlush
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06005FDA RID: 24538 RVA: 0x0014ADC8 File Offset: 0x00148FC8
		public override IAsyncResult BeginFlush(AsyncCallback callback, object state)
		{
			if (this._ecb == IntPtr.Zero)
			{
				throw new InvalidOperationException();
			}
			FlushAsyncResult flushAsyncResult = new FlushAsyncResult(callback, state);
			if (Interlocked.CompareExchange<AsyncResultBase>(ref this._asyncResultBase, flushAsyncResult, null) != null)
			{
				throw new InvalidOperationException(SR.GetString("Async_operation_pending"));
			}
			if (this._asyncCompletionCallback == null)
			{
				this._asyncCompletionCallback = new AsyncCompletionCallback(this.OnAsyncCompletion);
			}
			try
			{
				flushAsyncResult.MarkCallToBeginMethodStarted();
				this.FlushResponse(false);
			}
			finally
			{
				flushAsyncResult.MarkCallToBeginMethodCompleted();
			}
			return flushAsyncResult;
		}

		// Token: 0x06005FDB RID: 24539 RVA: 0x0014AE58 File Offset: 0x00149058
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
		}

		// Token: 0x17001B75 RID: 7029
		// (get) Token: 0x06005FDC RID: 24540 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool SupportsAsyncRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06005FDD RID: 24541 RVA: 0x0014AEB4 File Offset: 0x001490B4
		internal void OnAsyncCompletion(int bytesCompleted, int hresult, IntPtr pAsyncCompletionContext)
		{
			if (this._asyncResultBase is ReadAsyncResult)
			{
				this._rootedThis.Free();
			}
			AsyncResultBase asyncResultBase = this._asyncResultBase;
			this._asyncResultBase = null;
			asyncResultBase.Complete(bytesCompleted, hresult, pAsyncCompletionContext, false);
		}

		// Token: 0x06005FDE RID: 24542 RVA: 0x0014AEF4 File Offset: 0x001490F4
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
			if (this._ecb == IntPtr.Zero)
			{
				throw new InvalidOperationException();
			}
			ReadAsyncResult readAsyncResult = new ReadAsyncResult(callback, state, buffer, offset, count, false);
			if (count == 0)
			{
				readAsyncResult.Complete(0, 0, IntPtr.Zero, true);
				return readAsyncResult;
			}
			if (Interlocked.CompareExchange<AsyncResultBase>(ref this._asyncResultBase, readAsyncResult, null) != null)
			{
				throw new InvalidOperationException(SR.GetString("Async_operation_pending"));
			}
			if (this._asyncCompletionCallback == null)
			{
				this._asyncCompletionCallback = new AsyncCompletionCallback(this.OnAsyncCompletion);
			}
			this._rootedThis = GCHandle.Alloc(this);
			int num;
			try
			{
				readAsyncResult.MarkCallToBeginMethodStarted();
				num = UnsafeNativeMethods.EcbReadClientAsync(this._ecb, count, this._asyncCompletionCallback);
			}
			finally
			{
				readAsyncResult.MarkCallToBeginMethodCompleted();
			}
			if (num < 0)
			{
				this._rootedThis.Free();
				this._asyncResultBase = null;
				this.IncrementRequestsDisconnected();
				throw new HttpException(SR.GetString("ClientDisconnected"), num);
			}
			return readAsyncResult;
		}

		// Token: 0x06005FDF RID: 24543 RVA: 0x0014B03C File Offset: 0x0014923C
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

		// Token: 0x06005FE0 RID: 24544 RVA: 0x0014B09E File Offset: 0x0014929E
		private void IncrementRequestsDisconnected()
		{
			if (!this._disconnected)
			{
				PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.REQUESTS_DISCONNECTED);
				this._disconnected = true;
			}
		}

		// Token: 0x17001B76 RID: 7030
		// (get) Token: 0x06005FE1 RID: 24545 RVA: 0x000097B7 File Offset: 0x000079B7
		internal override bool SupportsExecuteUrl
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06005FE2 RID: 24546 RVA: 0x0014B0B8 File Offset: 0x001492B8
		internal override IAsyncResult BeginExecuteUrl(string url, string method, string childHeaders, bool sendHeaders, bool addUserIndo, IntPtr token, string name, string authType, byte[] entity, AsyncCallback cb, object state)
		{
			if (this._ecb == IntPtr.Zero || this._asyncResultOfExecuteUrl != null || (sendHeaders && this.HeadersSent()))
			{
				throw new InvalidOperationException(SR.GetString("Cannot_execute_url_in_this_context"));
			}
			if (entity != null && entity.Length != 0)
			{
				int num = UnsafeNativeMethods.EcbGetExecUrlEntityInfo(entity.Length, entity, out this._entity);
				if (num != 1)
				{
					throw new HttpException(SR.GetString("Failed_to_execute_url"));
				}
			}
			HttpAsyncResult httpAsyncResult = new HttpAsyncResult(cb, state);
			this._asyncResultOfExecuteUrl = httpAsyncResult;
			this._executeUrlCompletionCallback = new ISAPIAsyncCompletionCallback(this.OnExecuteUrlCompletion);
			this._rootedThis = GCHandle.Alloc(this);
			int num2;
			try
			{
				httpAsyncResult.MarkCallToBeginMethodStarted();
				num2 = UnsafeNativeMethods.EcbExecuteUrlUnicode(this._ecb, url, method, childHeaders, sendHeaders, addUserIndo, token, name, authType, this._entity, this._executeUrlCompletionCallback);
			}
			finally
			{
				httpAsyncResult.MarkCallToBeginMethodCompleted();
			}
			if (num2 != 1)
			{
				if (this._entity != IntPtr.Zero)
				{
					UnsafeNativeMethods.EcbFreeExecUrlEntityInfo(this._entity);
				}
				this._rootedThis.Free();
				this._asyncResultOfExecuteUrl = null;
				throw new HttpException(SR.GetString("Failed_to_execute_url"));
			}
			if (sendHeaders)
			{
				this._headersSentFromExecuteUrl = true;
			}
			return httpAsyncResult;
		}

		// Token: 0x06005FE3 RID: 24547 RVA: 0x0014B1EC File Offset: 0x001493EC
		internal override void EndExecuteUrl(IAsyncResult result)
		{
			HttpAsyncResult httpAsyncResult = result as HttpAsyncResult;
			if (httpAsyncResult != null)
			{
				httpAsyncResult.End();
			}
		}

		// Token: 0x06005FE4 RID: 24548 RVA: 0x0014B20C File Offset: 0x0014940C
		private void OnExecuteUrlCompletion(IntPtr ecb, int byteCount, int error)
		{
			if (this._entity != IntPtr.Zero)
			{
				UnsafeNativeMethods.EcbFreeExecUrlEntityInfo(this._entity);
			}
			this._rootedThis.Free();
			HttpAsyncResult asyncResultOfExecuteUrl = this._asyncResultOfExecuteUrl;
			this._asyncResultOfExecuteUrl = null;
			asyncResultOfExecuteUrl.Complete(false, null, null);
		}

		// Token: 0x0400321D RID: 12829
		private static int _asyncIoCount;

		// Token: 0x0400321E RID: 12830
		private bool _disconnected;

		// Token: 0x0400321F RID: 12831
		private const int MIN_ASYNC_SIZE = 2048;

		// Token: 0x04003220 RID: 12832
		private GCHandle _rootedThis;

		// Token: 0x04003221 RID: 12833
		private ISAPIAsyncCompletionCallback _asyncFlushCompletionCallback;

		// Token: 0x04003222 RID: 12834
		private int _asyncFinalStatus;

		// Token: 0x04003223 RID: 12835
		private bool _serverSupportFunctionError;

		// Token: 0x04003224 RID: 12836
		private IntPtr _entity;

		// Token: 0x04003225 RID: 12837
		private bool _cacheInKernelMode;

		// Token: 0x04003226 RID: 12838
		private bool _disableKernelCache;

		// Token: 0x04003227 RID: 12839
		protected bool _trySkipIisCustomErrors;

		// Token: 0x04003228 RID: 12840
		private const int TRY_SKIP_IIS_CUSTOM_ERRORS = 64;

		// Token: 0x04003229 RID: 12841
		private ISAPIAsyncCompletionCallback _executeUrlCompletionCallback;

		// Token: 0x0400322A RID: 12842
		private HttpAsyncResult _asyncResultOfExecuteUrl;

		// Token: 0x0400322B RID: 12843
		private bool _headersSentFromExecuteUrl;
	}
}
