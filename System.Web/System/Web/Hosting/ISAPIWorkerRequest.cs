using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.Configuration;
using System.Web.Util;
using Microsoft.Win32.SafeHandles;

namespace System.Web.Hosting
{
	// Token: 0x020007C9 RID: 1993
	internal abstract class ISAPIWorkerRequest : HttpWorkerRequest
	{
		// Token: 0x06005F4E RID: 24398 RVA: 0x00148BFC File Offset: 0x00146DFC
		private string[] ReadBasics(int[] contentInfo)
		{
			RecyclableByteBuffer recyclableByteBuffer = new RecyclableByteBuffer();
			int i;
			for (i = this.GetBasicsCore(recyclableByteBuffer.Buffer, recyclableByteBuffer.Buffer.Length, contentInfo); i < 0; i = this.GetBasicsCore(recyclableByteBuffer.Buffer, recyclableByteBuffer.Buffer.Length, contentInfo))
			{
				recyclableByteBuffer.Resize(-i);
			}
			if (i == 0)
			{
				throw new HttpException(SR.GetString("Cannot_retrieve_request_data"));
			}
			string[] decodedTabSeparatedStrings = recyclableByteBuffer.GetDecodedTabSeparatedStrings(Encoding.Default, 6, 0);
			recyclableByteBuffer.Dispose();
			return decodedTabSeparatedStrings;
		}

		// Token: 0x06005F4F RID: 24399 RVA: 0x00148C74 File Offset: 0x00146E74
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
				int num2 = serverVariable.IndexOfAny(ISAPIWorkerRequest.s_ColonOrNL, i);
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

		// Token: 0x06005F50 RID: 24400 RVA: 0x00148E14 File Offset: 0x00147014
		private void SendHeaders()
		{
			if (!this._headersSent && this._statusSet)
			{
				this._headers.Append("\r\n");
				this.AddHeadersToCachedResponse(this._status.GetEncodedBytesBuffer(), this._headers.GetEncodedBytesBuffer(this._headerEncoding), (this._contentLengthSent || this._chunked) ? 1 : 0);
				this._headersSent = true;
			}
		}

		// Token: 0x06005F51 RID: 24401 RVA: 0x00148E80 File Offset: 0x00147080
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

		// Token: 0x06005F52 RID: 24402 RVA: 0x00148EF0 File Offset: 0x001470F0
		private void ResetCachedResponse()
		{
			this._cachedResponseStatus = null;
			this._cachedResponseHeaders = null;
			this._cachedResponseBodyLength = 0;
			this._cachedResponseBodyBytes = null;
			this._requiresAsyncFlushCallback = false;
			this._ignoreMinAsyncSize = false;
		}

		// Token: 0x06005F53 RID: 24403 RVA: 0x00148F1C File Offset: 0x0014711C
		private void AddHeadersToCachedResponse(byte[] status, byte[] header, int keepConnected)
		{
			this._cachedResponseStatus = status;
			this._cachedResponseHeaders = header;
			this._cachedResponseKeepConnected = keepConnected;
		}

		// Token: 0x06005F54 RID: 24404 RVA: 0x00148F33 File Offset: 0x00147133
		private void AddBodyToCachedResponse(MemoryBytes bytes)
		{
			if (this._cachedResponseBodyBytes == null)
			{
				this._cachedResponseBodyBytes = new ArrayList();
			}
			this._cachedResponseBodyBytes.Add(bytes);
			this._cachedResponseBodyLength += bytes.Size;
		}

		// Token: 0x06005F55 RID: 24405 RVA: 0x00148F68 File Offset: 0x00147168
		internal void UnlockCachedResponseBytesOnceAfterIoComplete()
		{
			if (Interlocked.Decrement(ref this._cachedResponseBodyBytesIoLockCount) == 0)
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
				FlushAsyncResult flushAsyncResult = this._asyncResultBase as FlushAsyncResult;
				if (flushAsyncResult != null)
				{
					this._endOfRequestCallbackLockCount--;
					this._asyncCompletionCallback(0, flushAsyncResult.HResult, IntPtr.Zero);
				}
			}
		}

		// Token: 0x06005F56 RID: 24406 RVA: 0x00149008 File Offset: 0x00147208
		private void FlushCachedResponse(bool isFinal)
		{
			if (this._ecb == IntPtr.Zero)
			{
				return;
			}
			bool flag = false;
			int num = 0;
			IntPtr[] array = null;
			int[] array2 = null;
			long num2 = 0L;
			try
			{
				if (this._cachedResponseBodyLength > 0)
				{
					num = this._cachedResponseBodyBytes.Count;
					array = RecyclableArrayHelper.GetIntPtrArray(num);
					array2 = RecyclableArrayHelper.GetIntegerArray(num);
					for (int i = 0; i < num; i++)
					{
						MemoryBytes memoryBytes = (MemoryBytes)this._cachedResponseBodyBytes[i];
						array[i] = memoryBytes.LockMemory();
						if (!isFinal || !memoryBytes.IsBufferFromUnmanagedPool)
						{
							this._requiresAsyncFlushCallback = true;
						}
						if (memoryBytes.UseTransmitFile)
						{
							array2[i] = -memoryBytes.Size;
							this._ignoreMinAsyncSize = true;
							num2 += memoryBytes.FileSize;
						}
						else
						{
							array2[i] = memoryBytes.Size;
							num2 += (long)memoryBytes.Size;
						}
					}
				}
				int num3 = (isFinal ? 1 : 0);
				int num4 = (isFinal ? ((this._cachedResponseKeepConnected != 0) ? 2 : 1) : 0);
				this._cachedResponseBodyBytesIoLockCount = 2;
				this._endOfRequestCallbackLockCount++;
				if (isFinal)
				{
					PerfCounters.DecrementCounter(AppPerfCounter.REQUESTS_EXECUTING);
				}
				int num5 = (int)num2;
				if (num5 > 0)
				{
					PerfCounters.IncrementCounterEx(AppPerfCounter.REQUEST_BYTES_OUT, num5);
				}
				try
				{
					this.FlushCore(this._cachedResponseStatus, this._cachedResponseHeaders, this._cachedResponseKeepConnected, this._cachedResponseBodyLength, num, array, array2, num3, num4, out flag);
				}
				finally
				{
					if (isFinal)
					{
						this.Close();
						this._ecb = IntPtr.Zero;
					}
				}
			}
			finally
			{
				if (!flag)
				{
					this._cachedResponseBodyBytesIoLockCount--;
					this._endOfRequestCallbackLockCount--;
				}
				this.UnlockCachedResponseBytesOnceAfterIoComplete();
				RecyclableArrayHelper.ReuseIntPtrArray(array);
				RecyclableArrayHelper.ReuseIntegerArray(array2);
			}
		}

		// Token: 0x06005F57 RID: 24407 RVA: 0x001491D4 File Offset: 0x001473D4
		internal void CallEndOfRequestCallbackOnceAfterAllIoComplete()
		{
			if (this._endOfRequestCallback != null && Interlocked.Decrement(ref this._endOfRequestCallbackLockCount) == 0)
			{
				try
				{
					this._endOfRequestCallback(this, this._endOfRequestCallbackArg);
				}
				catch
				{
				}
			}
		}

		// Token: 0x06005F58 RID: 24408 RVA: 0x00149220 File Offset: 0x00147420
		internal ISAPIWorkerRequest(IntPtr ecb)
		{
			this._ecb = ecb;
			PerfCounters.IncrementCounter(AppPerfCounter.REQUESTS_TOTAL);
		}

		// Token: 0x17001B6C RID: 7020
		// (get) Token: 0x06005F59 RID: 24409 RVA: 0x00149253 File Offset: 0x00147453
		public override Guid RequestTraceIdentifier
		{
			get
			{
				return this._traceId;
			}
		}

		// Token: 0x17001B6D RID: 7021
		// (get) Token: 0x06005F5A RID: 24410 RVA: 0x0014925B File Offset: 0x0014745B
		internal IntPtr Ecb
		{
			get
			{
				return this._ecb;
			}
		}

		// Token: 0x06005F5B RID: 24411 RVA: 0x00149264 File Offset: 0x00147464
		internal void Initialize()
		{
			this.ReadRequestBasics();
			if (this._appPathTranslated != null && this._appPathTranslated.Length > 2 && !StringUtil.StringEndsWith(this._appPathTranslated, '\\'))
			{
				this._appPathTranslated += "\\";
			}
			PerfCounters.IncrementCounterEx(AppPerfCounter.REQUEST_BYTES_IN, this._contentTotalLength);
		}

		// Token: 0x06005F5C RID: 24412 RVA: 0x001492C0 File Offset: 0x001474C0
		internal virtual void ReadRequestBasics()
		{
			int[] array = new int[4];
			string[] array2 = this.ReadBasics(array);
			if (array2 == null || array2.Length != 6)
			{
				throw new HttpException(SR.GetString("Cannot_retrieve_request_data"));
			}
			this._contentType = array[0];
			this._contentTotalLength = array[1];
			this._contentAvailLength = array[2];
			this._queryStringLength = array[3];
			this._method = array2[0];
			this._filePath = array2[1];
			this._pathInfo = array2[2];
			this._path = ((this._pathInfo.Length > 0) ? (this._filePath + this._pathInfo) : this._filePath);
			this._pathTranslated = array2[3];
			this._appPath = array2[4];
			this._appPathTranslated = array2[5];
		}

		// Token: 0x06005F5D RID: 24413 RVA: 0x0014937C File Offset: 0x0014757C
		internal static ISAPIWorkerRequest CreateWorkerRequest(IntPtr ecb, bool useOOP)
		{
			ISAPIWorkerRequest isapiworkerRequest;
			if (useOOP)
			{
				EtwTrace.TraceEnableCheck(EtwTraceConfigType.DOWNLEVEL, IntPtr.Zero);
				if (EtwTrace.IsTraceEnabled(5, 1))
				{
					EtwTrace.Trace(EtwTraceType.ETW_TYPE_APPDOMAIN_ENTER, ecb, Thread.GetDomain().FriendlyName, null, false);
				}
				isapiworkerRequest = new ISAPIWorkerRequestOutOfProc(ecb);
			}
			else
			{
				int num = UnsafeNativeMethods.EcbGetVersion(ecb) >> 16;
				if (num >= 7)
				{
					EtwTrace.TraceEnableCheck(EtwTraceConfigType.IIS7_ISAPI, ecb);
				}
				else
				{
					EtwTrace.TraceEnableCheck(EtwTraceConfigType.DOWNLEVEL, IntPtr.Zero);
				}
				if (EtwTrace.IsTraceEnabled(5, 1))
				{
					EtwTrace.Trace(EtwTraceType.ETW_TYPE_APPDOMAIN_ENTER, ecb, Thread.GetDomain().FriendlyName, null, true);
				}
				if (num >= 7)
				{
					isapiworkerRequest = new ISAPIWorkerRequestInProcForIIS7(ecb);
				}
				else if (num == 6)
				{
					isapiworkerRequest = new ISAPIWorkerRequestInProcForIIS6(ecb);
				}
				else
				{
					isapiworkerRequest = new ISAPIWorkerRequestInProc(ecb);
				}
			}
			return isapiworkerRequest;
		}

		// Token: 0x06005F5E RID: 24414 RVA: 0x0014941E File Offset: 0x0014761E
		public override string GetUriPath()
		{
			return this._path;
		}

		// Token: 0x06005F5F RID: 24415 RVA: 0x00149428 File Offset: 0x00147628
		public override string GetQueryString()
		{
			if (this._queryStringLength == 0)
			{
				return string.Empty;
			}
			int num = this._queryStringLength + 2;
			StringBuilder stringBuilder = new StringBuilder(num);
			int queryStringCore = this.GetQueryStringCore(0, stringBuilder, num);
			if (queryStringCore != 1)
			{
				throw new HttpException(SR.GetString("Cannot_get_query_string"));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06005F60 RID: 24416 RVA: 0x00149478 File Offset: 0x00147678
		public override byte[] GetQueryStringRawBytes()
		{
			if (this._queryStringLength == 0)
			{
				return null;
			}
			byte[] array = new byte[this._queryStringLength];
			int queryStringRawBytesCore = this.GetQueryStringRawBytesCore(array, this._queryStringLength);
			if (queryStringRawBytesCore != 1)
			{
				throw new HttpException(SR.GetString("Cannot_get_query_string_bytes"));
			}
			return array;
		}

		// Token: 0x06005F61 RID: 24417 RVA: 0x001494C0 File Offset: 0x001476C0
		public override string GetRawUrl()
		{
			string queryString = this.GetQueryString();
			if (!string.IsNullOrEmpty(queryString))
			{
				return this._path + "?" + queryString;
			}
			return this._path;
		}

		// Token: 0x06005F62 RID: 24418 RVA: 0x001494F4 File Offset: 0x001476F4
		public override string GetHttpVerbName()
		{
			return this._method;
		}

		// Token: 0x06005F63 RID: 24419 RVA: 0x00144E3A File Offset: 0x0014303A
		public override string GetHttpVersion()
		{
			return this.GetServerVariable("SERVER_PROTOCOL");
		}

		// Token: 0x06005F64 RID: 24420 RVA: 0x00144E47 File Offset: 0x00143047
		public override string GetRemoteAddress()
		{
			return this.GetServerVariable("REMOTE_ADDR");
		}

		// Token: 0x06005F65 RID: 24421 RVA: 0x00144E54 File Offset: 0x00143054
		public override string GetRemoteName()
		{
			return this.GetServerVariable("REMOTE_HOST");
		}

		// Token: 0x06005F66 RID: 24422 RVA: 0x00007722 File Offset: 0x00005922
		public override int GetRemotePort()
		{
			return 0;
		}

		// Token: 0x06005F67 RID: 24423 RVA: 0x00144E6E File Offset: 0x0014306E
		public override string GetLocalAddress()
		{
			return this.GetServerVariable("LOCAL_ADDR");
		}

		// Token: 0x06005F68 RID: 24424 RVA: 0x001494FC File Offset: 0x001476FC
		public override int GetLocalPort()
		{
			return int.Parse(this.GetServerVariable("SERVER_PORT"));
		}

		// Token: 0x06005F69 RID: 24425 RVA: 0x00144E95 File Offset: 0x00143095
		internal override string GetLocalPortAsString()
		{
			return this.GetServerVariable("SERVER_PORT");
		}

		// Token: 0x06005F6A RID: 24426 RVA: 0x00144E88 File Offset: 0x00143088
		public override string GetServerName()
		{
			return this.GetServerVariable("SERVER_NAME");
		}

		// Token: 0x06005F6B RID: 24427 RVA: 0x00149510 File Offset: 0x00147710
		public override bool IsSecure()
		{
			string serverVariable = this.GetServerVariable("HTTPS");
			return serverVariable != null && serverVariable.Equals("on");
		}

		// Token: 0x06005F6C RID: 24428 RVA: 0x00149539 File Offset: 0x00147739
		public override string GetFilePath()
		{
			return this._filePath;
		}

		// Token: 0x06005F6D RID: 24429 RVA: 0x00149541 File Offset: 0x00147741
		public override string GetFilePathTranslated()
		{
			return this._pathTranslated;
		}

		// Token: 0x06005F6E RID: 24430 RVA: 0x00149549 File Offset: 0x00147749
		public override string GetPathInfo()
		{
			return this._pathInfo;
		}

		// Token: 0x06005F6F RID: 24431 RVA: 0x00149551 File Offset: 0x00147751
		public override string GetAppPath()
		{
			return this._appPath;
		}

		// Token: 0x06005F70 RID: 24432 RVA: 0x00149559 File Offset: 0x00147759
		public override string GetAppPathTranslated()
		{
			return this._appPathTranslated;
		}

		// Token: 0x06005F71 RID: 24433 RVA: 0x00149561 File Offset: 0x00147761
		public override int GetPreloadedEntityBodyLength()
		{
			return this._contentAvailLength;
		}

		// Token: 0x06005F72 RID: 24434 RVA: 0x0014956C File Offset: 0x0014776C
		public override byte[] GetPreloadedEntityBody()
		{
			if (!this._preloadedContentRead)
			{
				if (this._contentAvailLength > 0)
				{
					this._preloadedContent = new byte[this._contentAvailLength];
					int preloadedPostedContentCore = this.GetPreloadedPostedContentCore(this._preloadedContent, 0, this._contentAvailLength);
					if (preloadedPostedContentCore < 0)
					{
						throw new HttpException(SR.GetString("Cannot_read_posted_data"));
					}
				}
				this._preloadedContentRead = true;
			}
			return this._preloadedContent;
		}

		// Token: 0x06005F73 RID: 24435 RVA: 0x001495D0 File Offset: 0x001477D0
		public override bool IsEntireEntityBodyIsPreloaded()
		{
			return this._contentAvailLength == this._contentTotalLength;
		}

		// Token: 0x06005F74 RID: 24436 RVA: 0x001495E0 File Offset: 0x001477E0
		public override int GetTotalEntityBodyLength()
		{
			return this._contentTotalLength;
		}

		// Token: 0x06005F75 RID: 24437 RVA: 0x001495E8 File Offset: 0x001477E8
		public override int ReadEntityBody(byte[] buffer, int size)
		{
			return this.ReadEntityBody(buffer, 0, size);
		}

		// Token: 0x06005F76 RID: 24438 RVA: 0x001495F4 File Offset: 0x001477F4
		public override int ReadEntityBody(byte[] buffer, int offset, int size)
		{
			if (offset < 0 || buffer.Length - offset < size)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			int additionalPostedContentCore = this.GetAdditionalPostedContentCore(buffer, offset, size);
			if (additionalPostedContentCore < 0)
			{
				throw new HttpException(SR.GetString("Cannot_read_posted_data"));
			}
			return additionalPostedContentCore;
		}

		// Token: 0x06005F77 RID: 24439 RVA: 0x0014503A File Offset: 0x0014323A
		public override long GetBytesRead()
		{
			throw new HttpException(SR.GetString("Not_supported"));
		}

		// Token: 0x06005F78 RID: 24440 RVA: 0x00149638 File Offset: 0x00147838
		public override string GetKnownRequestHeader(int index)
		{
			if (!this._requestHeadersAvailable)
			{
				if (index != 11)
				{
					if (index == 12 && this._contentType == 1)
					{
						return "application/x-www-form-urlencoded";
					}
				}
				else if (this._contentType != 0)
				{
					return this._contentTotalLength.ToString();
				}
				this.ReadRequestHeaders();
			}
			return this._knownRequestHeaders[index];
		}

		// Token: 0x06005F79 RID: 24441 RVA: 0x00149688 File Offset: 0x00147888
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

		// Token: 0x06005F7A RID: 24442 RVA: 0x001496D6 File Offset: 0x001478D6
		public override string[][] GetUnknownRequestHeaders()
		{
			if (!this._requestHeadersAvailable)
			{
				this.ReadRequestHeaders();
			}
			return this._unknownRequestHeaders;
		}

		// Token: 0x06005F7B RID: 24443 RVA: 0x001496EC File Offset: 0x001478EC
		public override void SendStatus(int statusCode, string statusDescription)
		{
			this._status.Append(statusCode.ToString());
			this._status.Append(" ");
			this._status.Append(statusDescription);
			this._statusSet = true;
		}

		// Token: 0x06005F7C RID: 24444 RVA: 0x00149723 File Offset: 0x00147923
		internal override void SetHeaderEncoding(Encoding encoding)
		{
			this._headerEncoding = encoding;
		}

		// Token: 0x06005F7D RID: 24445 RVA: 0x0014972C File Offset: 0x0014792C
		public override void SendKnownResponseHeader(int index, string value)
		{
			if (this._headersSent)
			{
				throw new HttpException(SR.GetString("Cannot_append_header_after_headers_sent"));
			}
			if (index == 27)
			{
				this.DisableKernelCache();
			}
			this._headers.Append(HttpWorkerRequest.GetKnownResponseHeaderName(index));
			this._headers.Append(": ");
			this._headers.Append(value);
			this._headers.Append("\r\n");
			if (index == 11)
			{
				this._contentLengthSent = true;
				return;
			}
			if (index == 6 && value != null && value.Equals("chunked"))
			{
				this._chunked = true;
			}
		}

		// Token: 0x06005F7E RID: 24446 RVA: 0x001497C4 File Offset: 0x001479C4
		public override void SendUnknownResponseHeader(string name, string value)
		{
			if (this._headersSent)
			{
				throw new HttpException(SR.GetString("Cannot_append_header_after_headers_sent"));
			}
			if (StringUtil.EqualsIgnoreCase(name, "Set-Cookie"))
			{
				this.DisableKernelCache();
			}
			this._headers.Append(name);
			this._headers.Append(": ");
			this._headers.Append(value);
			this._headers.Append("\r\n");
		}

		// Token: 0x06005F7F RID: 24447 RVA: 0x00149834 File Offset: 0x00147A34
		public override void SendCalculatedContentLength(int contentLength)
		{
			this.SendCalculatedContentLength((long)contentLength);
		}

		// Token: 0x06005F80 RID: 24448 RVA: 0x00149840 File Offset: 0x00147A40
		public override void SendCalculatedContentLength(long contentLength)
		{
			if (!this._headersSent)
			{
				this._headers.Append("Content-Length: ");
				this._headers.Append(contentLength.ToString(CultureInfo.InvariantCulture));
				this._headers.Append("\r\n");
				this._contentLengthSent = true;
			}
		}

		// Token: 0x06005F81 RID: 24449 RVA: 0x00149893 File Offset: 0x00147A93
		public override bool HeadersSent()
		{
			return this._headersSent;
		}

		// Token: 0x06005F82 RID: 24450 RVA: 0x0014989B File Offset: 0x00147A9B
		public override bool IsClientConnected()
		{
			return this.IsClientConnectedCore() != 0;
		}

		// Token: 0x06005F83 RID: 24451 RVA: 0x001498A8 File Offset: 0x00147AA8
		public override void CloseConnection()
		{
			this.CloseConnectionCore();
		}

		// Token: 0x06005F84 RID: 24452 RVA: 0x001498B1 File Offset: 0x00147AB1
		public override void SendResponseFromMemory(byte[] data, int length)
		{
			if (!this._headersSent)
			{
				this.SendHeaders();
			}
			if (length > 0)
			{
				this.AddBodyToCachedResponse(new MemoryBytes(data, length));
			}
		}

		// Token: 0x06005F85 RID: 24453 RVA: 0x001498D2 File Offset: 0x00147AD2
		public override void SendResponseFromMemory(IntPtr data, int length)
		{
			this.SendResponseFromMemory(data, length, false);
		}

		// Token: 0x06005F86 RID: 24454 RVA: 0x001498DD File Offset: 0x00147ADD
		internal override void SendResponseFromMemory(IntPtr data, int length, bool isBufferFromUnmanagedPool)
		{
			if (!this._headersSent)
			{
				this.SendHeaders();
			}
			if (length > 0)
			{
				this.AddBodyToCachedResponse(new MemoryBytes(data, length, isBufferFromUnmanagedPool ? BufferType.UnmanagedPool : BufferType.Managed));
			}
		}

		// Token: 0x06005F87 RID: 24455 RVA: 0x00149908 File Offset: 0x00147B08
		internal virtual MemoryBytes PackageFile(string filename, long offset64, long length64, bool isImpersonating)
		{
			int num = Convert.ToInt32(offset64);
			int num2 = Convert.ToInt32(length64);
			FileStream fileStream = null;
			MemoryBytes memoryBytes = null;
			try
			{
				fileStream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read);
				int num3 = (int)(fileStream.Length - (long)num);
				byte[] array = new byte[num3];
				int num4 = fileStream.Read(array, num, num3);
				memoryBytes = new MemoryBytes(array, num4);
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
			return memoryBytes;
		}

		// Token: 0x06005F88 RID: 24456 RVA: 0x0014997C File Offset: 0x00147B7C
		internal override void TransmitFile(string filename, long offset, long length, bool isImpersonating)
		{
			if (!this._headersSent)
			{
				this.SendHeaders();
			}
			if (length == 0L)
			{
				return;
			}
			this.AddBodyToCachedResponse(this.PackageFile(filename, offset, length, isImpersonating));
		}

		// Token: 0x06005F89 RID: 24457 RVA: 0x001499A4 File Offset: 0x00147BA4
		public override void SendResponseFromFile(string filename, long offset, long length)
		{
			if (!this._headersSent)
			{
				this.SendHeaders();
			}
			if (length == 0L)
			{
				return;
			}
			FileStream fileStream = null;
			try
			{
				fileStream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read);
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

		// Token: 0x06005F8A RID: 24458 RVA: 0x001499F4 File Offset: 0x00147BF4
		public override void SendResponseFromFile(IntPtr handle, long offset, long length)
		{
			if (!this._headersSent)
			{
				this.SendHeaders();
			}
			if (length == 0L)
			{
				return;
			}
			FileStream fileStream = null;
			try
			{
				fileStream = new FileStream(new SafeFileHandle(handle, false), FileAccess.Read);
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

		// Token: 0x06005F8B RID: 24459 RVA: 0x00149A48 File Offset: 0x00147C48
		public override void FlushResponse(bool finalFlush)
		{
			if (!this._headersSent)
			{
				this.SendHeaders();
			}
			this.FlushCachedResponse(finalFlush);
		}

		// Token: 0x06005F8C RID: 24460 RVA: 0x00149A60 File Offset: 0x00147C60
		public override void EndOfRequest()
		{
			this.FlushCachedResponse(true);
			if (this._headers != null)
			{
				this._headers.Dispose();
				this._headers = null;
			}
			if (this._status != null)
			{
				this._status.Dispose();
				this._status = null;
			}
			this.CallEndOfRequestCallbackOnceAfterAllIoComplete();
		}

		// Token: 0x06005F8D RID: 24461 RVA: 0x00149AAE File Offset: 0x00147CAE
		public override void SetEndOfSendNotification(HttpWorkerRequest.EndOfSendNotification callback, object extraData)
		{
			if (this._endOfRequestCallback != null)
			{
				throw new InvalidOperationException();
			}
			this._endOfRequestCallback = callback;
			this._endOfRequestCallbackArg = extraData;
			this._endOfRequestCallbackLockCount = 1;
		}

		// Token: 0x06005F8E RID: 24462 RVA: 0x00146FD8 File Offset: 0x001451D8
		public override string MapPath(string path)
		{
			return HostingEnvironment.MapPathInternal(path);
		}

		// Token: 0x17001B6E RID: 7022
		// (get) Token: 0x06005F8F RID: 24463 RVA: 0x001273B8 File Offset: 0x001255B8
		public override string MachineConfigPath
		{
			get
			{
				return HttpConfigurationSystem.MachineConfigurationFilePath;
			}
		}

		// Token: 0x17001B6F RID: 7023
		// (get) Token: 0x06005F90 RID: 24464 RVA: 0x001273BF File Offset: 0x001255BF
		public override string RootWebConfigPath
		{
			get
			{
				return HttpConfigurationSystem.RootWebConfigurationFilePath;
			}
		}

		// Token: 0x17001B70 RID: 7024
		// (get) Token: 0x06005F91 RID: 24465 RVA: 0x00146FE0 File Offset: 0x001451E0
		public override string MachineInstallDirectory
		{
			get
			{
				return HttpRuntime.AspInstallDirectory;
			}
		}

		// Token: 0x06005F92 RID: 24466 RVA: 0x00149AD3 File Offset: 0x00147CD3
		public override IntPtr GetUserToken()
		{
			return this.GetUserTokenCore();
		}

		// Token: 0x06005F93 RID: 24467 RVA: 0x00149ADB File Offset: 0x00147CDB
		public override IntPtr GetVirtualPathToken()
		{
			return this.GetVirtualPathTokenCore();
		}

		// Token: 0x06005F94 RID: 24468 RVA: 0x00149AE3 File Offset: 0x00147CE3
		public override byte[] GetClientCertificate()
		{
			if (!this._clientCertFetched)
			{
				this.FetchClientCertificate();
			}
			return this._clientCert;
		}

		// Token: 0x06005F95 RID: 24469 RVA: 0x00149AF9 File Offset: 0x00147CF9
		public override DateTime GetClientCertificateValidFrom()
		{
			if (!this._clientCertFetched)
			{
				this.FetchClientCertificate();
			}
			return this._clientCertValidFrom;
		}

		// Token: 0x06005F96 RID: 24470 RVA: 0x00149B0F File Offset: 0x00147D0F
		public override DateTime GetClientCertificateValidUntil()
		{
			if (!this._clientCertFetched)
			{
				this.FetchClientCertificate();
			}
			return this._clientCertValidUntil;
		}

		// Token: 0x06005F97 RID: 24471 RVA: 0x00149B25 File Offset: 0x00147D25
		public override byte[] GetClientCertificateBinaryIssuer()
		{
			if (!this._clientCertFetched)
			{
				this.FetchClientCertificate();
			}
			return this._clientCertBinaryIssuer;
		}

		// Token: 0x06005F98 RID: 24472 RVA: 0x00149B3B File Offset: 0x00147D3B
		public override int GetClientCertificateEncoding()
		{
			if (!this._clientCertFetched)
			{
				this.FetchClientCertificate();
			}
			return this._clientCertEncoding;
		}

		// Token: 0x06005F99 RID: 24473 RVA: 0x00149B51 File Offset: 0x00147D51
		public override byte[] GetClientCertificatePublicKey()
		{
			if (!this._clientCertFetched)
			{
				this.FetchClientCertificate();
			}
			return this._clientCertPublicKey;
		}

		// Token: 0x06005F9A RID: 24474 RVA: 0x00149B68 File Offset: 0x00147D68
		private void FetchClientCertificate()
		{
			if (this._clientCertFetched)
			{
				return;
			}
			this._clientCertFetched = true;
			byte[] array = new byte[8192];
			int[] array2 = new int[4];
			long[] array3 = new long[2];
			int num = this.GetClientCertificateCore(array, array2, array3);
			if (num < 0 && -num > 8192)
			{
				num = -num + 100;
				array = new byte[num];
				num = this.GetClientCertificateCore(array, array2, array3);
			}
			if (num > 0)
			{
				this._clientCertEncoding = array2[0];
				if (array2[1] < array.Length && array2[1] > 0)
				{
					this._clientCert = new byte[array2[1]];
					Array.Copy(array, this._clientCert, array2[1]);
					if (array2[2] + array2[1] < array.Length && array2[2] > 0)
					{
						this._clientCertBinaryIssuer = new byte[array2[2]];
						Array.Copy(array, array2[1], this._clientCertBinaryIssuer, 0, array2[2]);
					}
					if (array2[2] + array2[1] + array2[3] < array.Length && array2[3] > 0)
					{
						this._clientCertPublicKey = new byte[array2[3]];
						Array.Copy(array, array2[1] + array2[2], this._clientCertPublicKey, 0, array2[3]);
					}
				}
			}
			if (num > 0 && array3[0] != 0L)
			{
				this._clientCertValidFrom = DateTime.FromFileTime(array3[0]);
			}
			else
			{
				this._clientCertValidFrom = DateTime.Now;
			}
			if (num > 0 && array3[1] != 0L)
			{
				this._clientCertValidUntil = DateTime.FromFileTime(array3[1]);
				return;
			}
			this._clientCertValidUntil = DateTime.Now;
		}

		// Token: 0x06005F9B RID: 24475 RVA: 0x00149CC2 File Offset: 0x00147EC2
		internal void AppendLogParameter(string logParam)
		{
			this.AppendLogParameterCore(logParam);
		}

		// Token: 0x06005F9C RID: 24476 RVA: 0x00006164 File Offset: 0x00004364
		internal virtual void SendEmptyResponse()
		{
		}

		// Token: 0x06005F9D RID: 24477
		internal abstract int GetBasicsCore(byte[] buffer, int size, int[] contentInfo);

		// Token: 0x06005F9E RID: 24478
		internal abstract int GetQueryStringCore(int encode, StringBuilder buffer, int size);

		// Token: 0x06005F9F RID: 24479
		internal abstract int GetQueryStringRawBytesCore(byte[] buffer, int size);

		// Token: 0x06005FA0 RID: 24480
		internal abstract int GetPreloadedPostedContentCore(byte[] bytes, int offset, int numBytesToRead);

		// Token: 0x06005FA1 RID: 24481
		internal abstract int GetAdditionalPostedContentCore(byte[] bytes, int offset, int bufferSize);

		// Token: 0x06005FA2 RID: 24482
		internal abstract void FlushCore(byte[] status, byte[] header, int keepConnected, int totalBodySize, int numBodyFragments, IntPtr[] bodyFragments, int[] bodyFragmentLengths, int doneWithSession, int finalStatus, out bool async);

		// Token: 0x06005FA3 RID: 24483
		internal abstract int IsClientConnectedCore();

		// Token: 0x06005FA4 RID: 24484
		internal abstract int CloseConnectionCore();

		// Token: 0x06005FA5 RID: 24485
		internal abstract int MapUrlToPathCore(string url, byte[] buffer, int size);

		// Token: 0x06005FA6 RID: 24486
		internal abstract IntPtr GetUserTokenCore();

		// Token: 0x06005FA7 RID: 24487
		internal abstract IntPtr GetVirtualPathTokenCore();

		// Token: 0x06005FA8 RID: 24488
		internal abstract int AppendLogParameterCore(string logParam);

		// Token: 0x06005FA9 RID: 24489
		internal abstract int GetClientCertificateCore(byte[] buffer, int[] pInts, long[] pDates);

		// Token: 0x06005FAA RID: 24490
		internal abstract int CallISAPI(UnsafeNativeMethods.CallISAPIFunc iFunction, byte[] bufIn, byte[] bufOut);

		// Token: 0x06005FAB RID: 24491 RVA: 0x00006164 File Offset: 0x00004364
		internal virtual void Close()
		{
		}

		// Token: 0x040031BD RID: 12733
		protected IntPtr _ecb;

		// Token: 0x040031BE RID: 12734
		protected IntPtr _token;

		// Token: 0x040031BF RID: 12735
		protected Guid _traceId;

		// Token: 0x040031C0 RID: 12736
		protected AsyncResultBase _asyncResultBase;

		// Token: 0x040031C1 RID: 12737
		protected AsyncCompletionCallback _asyncCompletionCallback;

		// Token: 0x040031C2 RID: 12738
		protected string _method;

		// Token: 0x040031C3 RID: 12739
		protected string _path;

		// Token: 0x040031C4 RID: 12740
		protected string _filePath;

		// Token: 0x040031C5 RID: 12741
		protected string _pathInfo;

		// Token: 0x040031C6 RID: 12742
		protected string _pathTranslated;

		// Token: 0x040031C7 RID: 12743
		protected string _appPath;

		// Token: 0x040031C8 RID: 12744
		protected string _appPathTranslated;

		// Token: 0x040031C9 RID: 12745
		protected int _contentType;

		// Token: 0x040031CA RID: 12746
		protected int _contentTotalLength;

		// Token: 0x040031CB RID: 12747
		protected int _contentAvailLength;

		// Token: 0x040031CC RID: 12748
		protected int _queryStringLength;

		// Token: 0x040031CD RID: 12749
		protected bool _ignoreMinAsyncSize;

		// Token: 0x040031CE RID: 12750
		protected bool _requiresAsyncFlushCallback;

		// Token: 0x040031CF RID: 12751
		private bool _preloadedContentRead;

		// Token: 0x040031D0 RID: 12752
		private byte[] _preloadedContent;

		// Token: 0x040031D1 RID: 12753
		private bool _requestHeadersAvailable;

		// Token: 0x040031D2 RID: 12754
		private string[][] _unknownRequestHeaders;

		// Token: 0x040031D3 RID: 12755
		private string[] _knownRequestHeaders;

		// Token: 0x040031D4 RID: 12756
		private bool _clientCertFetched;

		// Token: 0x040031D5 RID: 12757
		private DateTime _clientCertValidFrom;

		// Token: 0x040031D6 RID: 12758
		private DateTime _clientCertValidUntil;

		// Token: 0x040031D7 RID: 12759
		private byte[] _clientCert;

		// Token: 0x040031D8 RID: 12760
		private int _clientCertEncoding;

		// Token: 0x040031D9 RID: 12761
		private byte[] _clientCertPublicKey;

		// Token: 0x040031DA RID: 12762
		private byte[] _clientCertBinaryIssuer;

		// Token: 0x040031DB RID: 12763
		private bool _headersSent;

		// Token: 0x040031DC RID: 12764
		private Encoding _headerEncoding;

		// Token: 0x040031DD RID: 12765
		private bool _contentLengthSent;

		// Token: 0x040031DE RID: 12766
		private bool _chunked;

		// Token: 0x040031DF RID: 12767
		private RecyclableCharBuffer _headers = new RecyclableCharBuffer();

		// Token: 0x040031E0 RID: 12768
		private RecyclableCharBuffer _status = new RecyclableCharBuffer();

		// Token: 0x040031E1 RID: 12769
		private bool _statusSet = true;

		// Token: 0x040031E2 RID: 12770
		private byte[] _cachedResponseStatus;

		// Token: 0x040031E3 RID: 12771
		private byte[] _cachedResponseHeaders;

		// Token: 0x040031E4 RID: 12772
		private int _cachedResponseKeepConnected;

		// Token: 0x040031E5 RID: 12773
		private int _cachedResponseBodyLength;

		// Token: 0x040031E6 RID: 12774
		private ArrayList _cachedResponseBodyBytes;

		// Token: 0x040031E7 RID: 12775
		private int _cachedResponseBodyBytesIoLockCount;

		// Token: 0x040031E8 RID: 12776
		private HttpWorkerRequest.EndOfSendNotification _endOfRequestCallback;

		// Token: 0x040031E9 RID: 12777
		private object _endOfRequestCallbackArg;

		// Token: 0x040031EA RID: 12778
		private int _endOfRequestCallbackLockCount;

		// Token: 0x040031EB RID: 12779
		private const int CONTENT_NONE = 0;

		// Token: 0x040031EC RID: 12780
		private const int CONTENT_FORM = 1;

		// Token: 0x040031ED RID: 12781
		private const int CONTENT_MULTIPART = 2;

		// Token: 0x040031EE RID: 12782
		private const int CONTENT_OTHER = 3;

		// Token: 0x040031EF RID: 12783
		private const int STATUS_SUCCESS = 1;

		// Token: 0x040031F0 RID: 12784
		private const int STATUS_SUCCESS_AND_KEEP_CONN = 2;

		// Token: 0x040031F1 RID: 12785
		private const int STATUS_PENDING = 3;

		// Token: 0x040031F2 RID: 12786
		private const int STATUS_ERROR = 4;

		// Token: 0x040031F3 RID: 12787
		private static readonly char[] s_ColonOrNL = new char[] { ':', '\n' };
	}
}
