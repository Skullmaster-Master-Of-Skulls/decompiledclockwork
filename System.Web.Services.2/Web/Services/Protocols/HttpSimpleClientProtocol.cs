using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web.Services.Diagnostics;

namespace System.Web.Services.Protocols
{
	/// <summary>Represents the base class for communicating with an XML Web service using the simple HTTP-GET and HTTP-POST protocols bindings.</summary>
	// Token: 0x020000D6 RID: 214
	[ComVisible(true)]
	public abstract class HttpSimpleClientProtocol : HttpWebClientProtocol
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.HttpSimpleClientProtocol" /> class.</summary>
		// Token: 0x06000767 RID: 1895 RVA: 0x00038A24 File Offset: 0x00036C24
		protected HttpSimpleClientProtocol()
		{
			Type type = base.GetType();
			this.clientType = (HttpClientType)WebClientProtocol.GetFromCache(type);
			if (this.clientType == null)
			{
				object internalSyncObject = WebClientProtocol.InternalSyncObject;
				lock (internalSyncObject)
				{
					this.clientType = (HttpClientType)WebClientProtocol.GetFromCache(type);
					if (this.clientType == null)
					{
						this.clientType = new HttpClientType(type);
						WebClientProtocol.AddToCache(type, this.clientType);
					}
				}
			}
		}

		/// <summary>Invokes an XML Web service method using HTTP.</summary>
		/// <param name="methodName">The name of the XML Web service method in the derived class that is invoking the <see cref="M:System.Web.Services.Protocols.HttpSimpleClientProtocol.Invoke(System.String,System.String,System.Object[])" /> method. </param>
		/// <param name="requestUrl">The URL of the XML Web service method that the client is requesting. </param>
		/// <param name="parameters">An array of objects containing the parameters to pass to the remote XML Web service. The order of the values in the array corresponds to the order of the parameters in the calling method of the derived class. </param>
		/// <returns>An array of objects containing the return value and any by-reference or <paramref name="out" /> parameters of the derived class method.</returns>
		/// <exception cref="T:System.Exception">The request reached the server computer, but was not processed successfully. </exception>
		// Token: 0x06000768 RID: 1896 RVA: 0x00038AB4 File Offset: 0x00036CB4
		protected object Invoke(string methodName, string requestUrl, object[] parameters)
		{
			HttpClientMethod clientMethod = this.GetClientMethod(methodName);
			MimeParameterWriter parameterWriter = this.GetParameterWriter(clientMethod);
			Uri uri = new Uri(requestUrl);
			if (parameterWriter != null)
			{
				parameterWriter.RequestEncoding = base.RequestEncoding;
				requestUrl = parameterWriter.GetRequestUrl(uri.AbsoluteUri, parameters);
				uri = new Uri(requestUrl, true);
			}
			WebRequest webRequest = null;
			object obj;
			try
			{
				webRequest = this.GetWebRequest(uri);
				base.NotifyClientCallOut(webRequest);
				base.PendingSyncRequest = webRequest;
				if (parameterWriter != null)
				{
					parameterWriter.InitializeRequest(webRequest, parameters);
					if (parameterWriter.UsesWriteRequest)
					{
						if (parameters.Length == 0)
						{
							webRequest.ContentLength = 0L;
						}
						else
						{
							Stream stream = null;
							try
							{
								stream = webRequest.GetRequestStream();
								parameterWriter.WriteRequest(stream, parameters);
							}
							finally
							{
								if (stream != null)
								{
									stream.Close();
								}
							}
						}
					}
				}
				WebResponse webResponse = this.GetWebResponse(webRequest);
				Stream stream2 = null;
				if (webResponse.ContentLength != 0L)
				{
					stream2 = webResponse.GetResponseStream();
				}
				obj = this.ReadResponse(clientMethod, webResponse, stream2);
			}
			finally
			{
				if (webRequest == base.PendingSyncRequest)
				{
					base.PendingSyncRequest = null;
				}
			}
			return obj;
		}

		/// <summary>Starts an asynchronous invocation of a method of an XML Web service.</summary>
		/// <param name="methodName">The name of the XML Web service method. </param>
		/// <param name="requestUrl">The URL to use when creating the <see cref="T:System.Net.WebRequest" />. </param>
		/// <param name="parameters">An array of objects containing the parameters to pass to the XML Web service method. The order of the values in the array corresponds to the order of the parameters in the calling method of the derived class. </param>
		/// <param name="callback">The delegate to call when the asynchronous method call is complete. If <paramref name="callback" /> is <see langword="null" />, the delegate is not called. </param>
		/// <param name="asyncState">The additional information supplied by a client. </param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that can be passed to the <see cref="M:System.Web.Services.Protocols.HttpSimpleClientProtocol.EndInvoke(System.IAsyncResult)" /> method to obtain the return values from the XML Web service method.</returns>
		/// <exception cref="T:System.Exception">The request reached the server computer, but was not processed successfully. </exception>
		// Token: 0x06000769 RID: 1897 RVA: 0x00038BBC File Offset: 0x00036DBC
		protected IAsyncResult BeginInvoke(string methodName, string requestUrl, object[] parameters, AsyncCallback callback, object asyncState)
		{
			HttpClientMethod clientMethod = this.GetClientMethod(methodName);
			MimeParameterWriter parameterWriter = this.GetParameterWriter(clientMethod);
			Uri uri = new Uri(requestUrl);
			if (parameterWriter != null)
			{
				parameterWriter.RequestEncoding = base.RequestEncoding;
				requestUrl = parameterWriter.GetRequestUrl(uri.AbsoluteUri, parameters);
				uri = new Uri(requestUrl, true);
			}
			HttpSimpleClientProtocol.InvokeAsyncState invokeAsyncState = new HttpSimpleClientProtocol.InvokeAsyncState(clientMethod, parameterWriter, parameters);
			WebClientAsyncResult webClientAsyncResult = new WebClientAsyncResult(this, invokeAsyncState, null, callback, asyncState);
			return base.BeginSend(uri, webClientAsyncResult, parameterWriter.UsesWriteRequest);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00038C2C File Offset: 0x00036E2C
		internal override void InitializeAsyncRequest(WebRequest request, object internalAsyncState)
		{
			HttpSimpleClientProtocol.InvokeAsyncState invokeAsyncState = (HttpSimpleClientProtocol.InvokeAsyncState)internalAsyncState;
			if (invokeAsyncState.ParamWriter.UsesWriteRequest && invokeAsyncState.Parameters.Length == 0)
			{
				request.ContentLength = 0L;
			}
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00038C60 File Offset: 0x00036E60
		internal override void AsyncBufferedSerialize(WebRequest request, Stream requestStream, object internalAsyncState)
		{
			HttpSimpleClientProtocol.InvokeAsyncState invokeAsyncState = (HttpSimpleClientProtocol.InvokeAsyncState)internalAsyncState;
			if (invokeAsyncState.ParamWriter != null)
			{
				invokeAsyncState.ParamWriter.InitializeRequest(request, invokeAsyncState.Parameters);
				if (invokeAsyncState.ParamWriter.UsesWriteRequest && invokeAsyncState.Parameters.Length != 0)
				{
					invokeAsyncState.ParamWriter.WriteRequest(requestStream, invokeAsyncState.Parameters);
				}
			}
		}

		/// <summary>Completes asynchronous invocation of an XML Web service method using HTTP.</summary>
		/// <param name="asyncResult">The <see cref="T:System.IAsyncResult" /> returned from the <see cref="M:System.Web.Services.Protocols.HttpSimpleClientProtocol.BeginInvoke(System.String,System.String,System.Object[],System.AsyncCallback,System.Object)" /> method. </param>
		/// <returns>An array of objects containing the return value and any by reference or <paramref name="out" /> parameters for the XML Web service method.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="asyncResult" /> is not the return value from the <see cref="M:System.Web.Services.Protocols.HttpSimpleClientProtocol.BeginInvoke(System.String,System.String,System.Object[],System.AsyncCallback,System.Object)" /> method. </exception>
		// Token: 0x0600076C RID: 1900 RVA: 0x00038CB8 File Offset: 0x00036EB8
		protected object EndInvoke(IAsyncResult asyncResult)
		{
			object obj = null;
			Stream stream = null;
			WebResponse webResponse = base.EndSend(asyncResult, ref obj, ref stream);
			HttpSimpleClientProtocol.InvokeAsyncState invokeAsyncState = (HttpSimpleClientProtocol.InvokeAsyncState)obj;
			return this.ReadResponse(invokeAsyncState.Method, webResponse, stream);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00038CEC File Offset: 0x00036EEC
		private void InvokeAsyncCallback(IAsyncResult result)
		{
			object obj = null;
			Exception ex = null;
			WebClientAsyncResult webClientAsyncResult = (WebClientAsyncResult)result;
			if (webClientAsyncResult.Request != null)
			{
				try
				{
					object obj2 = null;
					Stream stream = null;
					WebResponse webResponse = base.EndSend(webClientAsyncResult, ref obj2, ref stream);
					HttpSimpleClientProtocol.InvokeAsyncState invokeAsyncState = (HttpSimpleClientProtocol.InvokeAsyncState)obj2;
					obj = this.ReadResponse(invokeAsyncState.Method, webResponse, stream);
				}
				catch (Exception ex2)
				{
					if (ex2 is ThreadAbortException || ex2 is StackOverflowException || ex2 is OutOfMemoryException)
					{
						throw;
					}
					ex = ex2;
					if (Tracing.On)
					{
						Tracing.ExceptionCatch(TraceEventType.Error, this, "InvokeAsyncCallback", ex2);
					}
				}
			}
			AsyncOperation asyncOperation = (AsyncOperation)result.AsyncState;
			UserToken userToken = (UserToken)asyncOperation.UserSuppliedState;
			base.OperationCompleted(userToken.UserState, new object[] { obj }, ex, false);
		}

		/// <summary>Invokes the specified method asynchronously.</summary>
		/// <param name="methodName">The name of the method to invoke.</param>
		/// <param name="requestUrl">The request URL of the invoked web service.</param>
		/// <param name="parameters">The parameters to pass to the method.</param>
		/// <param name="callback">The delegate called when the method invocation has completed.</param>
		// Token: 0x0600076E RID: 1902 RVA: 0x00038DBC File Offset: 0x00036FBC
		protected void InvokeAsync(string methodName, string requestUrl, object[] parameters, SendOrPostCallback callback)
		{
			this.InvokeAsync(methodName, requestUrl, parameters, callback, null);
		}

		/// <summary>Invokes the specified method asynchronously while maintaining an associated state.</summary>
		/// <param name="methodName">The name of the method to invoke.</param>
		/// <param name="requestUrl">The request URL of the invoked web service.</param>
		/// <param name="parameters">The parameters to pass to the method.</param>
		/// <param name="callback">The delegate called when the method invocation has completed.</param>
		/// <param name="userState">An object containing associated state information that is passed to the <paramref name="callback" /> delegate when the method has completed.</param>
		// Token: 0x0600076F RID: 1903 RVA: 0x00038DCC File Offset: 0x00036FCC
		protected void InvokeAsync(string methodName, string requestUrl, object[] parameters, SendOrPostCallback callback, object userState)
		{
			if (userState == null)
			{
				userState = base.NullToken;
			}
			AsyncOperation asyncOperation = AsyncOperationManager.CreateOperation(new UserToken(callback, userState));
			WebClientAsyncResult webClientAsyncResult = new WebClientAsyncResult(this, null, null, new AsyncCallback(this.InvokeAsyncCallback), asyncOperation);
			try
			{
				base.AsyncInvokes.Add(userState, webClientAsyncResult);
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Error, this, "InvokeAsync", ex);
				}
				Exception ex2 = new ArgumentException(Res.GetString("AsyncDuplicateUserState"), ex);
				InvokeCompletedEventArgs e = new InvokeCompletedEventArgs(new object[1], ex2, false, userState);
				asyncOperation.PostOperationCompleted(callback, e);
				return;
			}
			try
			{
				HttpClientMethod clientMethod = this.GetClientMethod(methodName);
				MimeParameterWriter parameterWriter = this.GetParameterWriter(clientMethod);
				Uri uri = new Uri(requestUrl);
				if (parameterWriter != null)
				{
					parameterWriter.RequestEncoding = base.RequestEncoding;
					requestUrl = parameterWriter.GetRequestUrl(uri.AbsoluteUri, parameters);
					uri = new Uri(requestUrl, true);
				}
				webClientAsyncResult.InternalAsyncState = new HttpSimpleClientProtocol.InvokeAsyncState(clientMethod, parameterWriter, parameters);
				base.BeginSend(uri, webClientAsyncResult, parameterWriter.UsesWriteRequest);
			}
			catch (Exception ex3)
			{
				if (ex3 is ThreadAbortException || ex3 is StackOverflowException || ex3 is OutOfMemoryException)
				{
					throw;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Error, this, "InvokeAsync", ex3);
				}
				base.OperationCompleted(userState, new object[1], ex3, false);
			}
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00038F4C File Offset: 0x0003714C
		private MimeParameterWriter GetParameterWriter(HttpClientMethod method)
		{
			if (method.writerType == null)
			{
				return null;
			}
			return (MimeParameterWriter)MimeFormatter.CreateInstance(method.writerType, method.writerInitializer);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00038F74 File Offset: 0x00037174
		private HttpClientMethod GetClientMethod(string methodName)
		{
			HttpClientMethod method = this.clientType.GetMethod(methodName);
			if (method == null)
			{
				throw new ArgumentException(Res.GetString("WebInvalidMethodName", new object[] { methodName }), "methodName");
			}
			return method;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00038FB4 File Offset: 0x000371B4
		private object ReadResponse(HttpClientMethod method, WebResponse response, Stream responseStream)
		{
			HttpWebResponse httpWebResponse = response as HttpWebResponse;
			if (httpWebResponse != null && httpWebResponse.StatusCode >= HttpStatusCode.MultipleChoices)
			{
				throw new WebException(RequestResponseUtils.CreateResponseExceptionString(httpWebResponse, responseStream), null, WebExceptionStatus.ProtocolError, httpWebResponse);
			}
			if (method.readerType == null)
			{
				return null;
			}
			if (responseStream != null)
			{
				MimeReturnReader mimeReturnReader = (MimeReturnReader)MimeFormatter.CreateInstance(method.readerType, method.readerInitializer);
				return mimeReturnReader.Read(response, responseStream);
			}
			return null;
		}

		// Token: 0x040004F2 RID: 1266
		private HttpClientType clientType;

		// Token: 0x0200014D RID: 333
		private class InvokeAsyncState
		{
			// Token: 0x06000A6E RID: 2670 RVA: 0x00045ED3 File Offset: 0x000440D3
			internal InvokeAsyncState(HttpClientMethod method, MimeParameterWriter paramWriter, object[] parameters)
			{
				this.Method = method;
				this.ParamWriter = paramWriter;
				this.Parameters = parameters;
			}

			// Token: 0x0400065D RID: 1629
			internal object[] Parameters;

			// Token: 0x0400065E RID: 1630
			internal MimeParameterWriter ParamWriter;

			// Token: 0x0400065F RID: 1631
			internal HttpClientMethod Method;
		}
	}
}
