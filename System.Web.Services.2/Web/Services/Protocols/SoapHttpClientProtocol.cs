using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.Services.Configuration;
using System.Web.Services.Description;
using System.Web.Services.Diagnostics;
using System.Web.Services.Discovery;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Protocols
{
	/// <summary>Specifies the class client that proxies derive from when using SOAP.</summary>
	// Token: 0x020000FD RID: 253
	[ComVisible(true)]
	public class SoapHttpClientProtocol : HttpWebClientProtocol
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapHttpClientProtocol" /> class.</summary>
		// Token: 0x0600087A RID: 2170 RVA: 0x0003DA98 File Offset: 0x0003BC98
		public SoapHttpClientProtocol()
		{
			Type type = base.GetType();
			this.clientType = (SoapClientType)WebClientProtocol.GetFromCache(type);
			if (this.clientType == null)
			{
				object internalSyncObject = WebClientProtocol.InternalSyncObject;
				lock (internalSyncObject)
				{
					this.clientType = (SoapClientType)WebClientProtocol.GetFromCache(type);
					if (this.clientType == null)
					{
						this.clientType = new SoapClientType(type);
						WebClientProtocol.AddToCache(type, this.clientType);
					}
				}
			}
		}

		/// <summary>Dynamically binds to an XML Web service described in the discovery document at <see cref="P:System.Web.Services.Protocols.WebClientProtocol.Url" />.</summary>
		/// <exception cref="T:System.Exception">The binding defined in the proxy class could not be found in the discovery document at <see cref="P:System.Web.Services.Protocols.WebClientProtocol.Url" />. </exception>
		/// <exception cref="T:System.Exception">The proxy class does not have a binding defined. </exception>
		// Token: 0x0600087B RID: 2171 RVA: 0x0003DB28 File Offset: 0x0003BD28
		public void Discover()
		{
			if (this.clientType.Binding == null)
			{
				throw new InvalidOperationException(Res.GetString("DiscoveryIsNotPossibleBecauseTypeIsMissing1", new object[] { base.GetType().FullName }));
			}
			DiscoveryClientProtocol discoveryClientProtocol = new DiscoveryClientProtocol(this);
			DiscoveryDocument discoveryDocument = discoveryClientProtocol.Discover(base.Url);
			foreach (object obj in discoveryDocument.References)
			{
				global::System.Web.Services.Discovery.SoapBinding soapBinding = obj as global::System.Web.Services.Discovery.SoapBinding;
				if (soapBinding != null && this.clientType.Binding.Name == soapBinding.Binding.Name && this.clientType.Binding.Namespace == soapBinding.Binding.Namespace)
				{
					base.Url = soapBinding.Address;
					return;
				}
			}
			throw new InvalidOperationException(Res.GetString("TheBindingNamedFromNamespaceWasNotFoundIn3", new object[]
			{
				this.clientType.Binding.Name,
				this.clientType.Binding.Namespace,
				base.Url
			}));
		}

		/// <summary>Creates a <see cref="T:System.Net.WebRequest" /> for the specified <paramref name="uri" />.</summary>
		/// <param name="uri">The <see cref="T:System.Uri" /> to use when creating the <see cref="T:System.Net.WebRequest" />. </param>
		/// <returns>The <see cref="T:System.Net.WebRequest" /> for the specified URI.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <paramref name="uri" /> parameter is <see langword="null" />. </exception>
		// Token: 0x0600087C RID: 2172 RVA: 0x0003DC64 File Offset: 0x0003BE64
		protected override WebRequest GetWebRequest(Uri uri)
		{
			return base.GetWebRequest(uri);
		}

		/// <summary>Gets or sets the version of the SOAP protocol used to make the SOAP request to the XML Web service.</summary>
		/// <returns>One of the <see cref="T:System.Web.Services.Protocols.SoapProtocolVersion" /> values. The default is <see cref="F:System.Web.Services.Protocols.SoapProtocolVersion.Soap11" />.</returns>
		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x0003DC7A File Offset: 0x0003BE7A
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x0003DC82 File Offset: 0x0003BE82
		[DefaultValue(SoapProtocolVersion.Default)]
		[WebServicesDescription("ClientProtocolSoapVersion")]
		[ComVisible(false)]
		public SoapProtocolVersion SoapVersion
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = value;
			}
		}

		/// <summary>Returns a <see cref="T:System.Xml.XmlWriter" /> initialized with the <see cref="P:System.Web.Services.Protocols.SoapMessage.Stream" /> property of the <see cref="T:System.Web.Services.Protocols.SoapClientMessage" /> parameter.</summary>
		/// <param name="message">A <see cref="T:System.Web.Services.Protocols.SoapClientMessage" /> that provides the <see cref="P:System.Web.Services.Protocols.SoapMessage.Stream" /> to initialize the <see cref="T:System.Xml.XmlWriter" />.</param>
		/// <param name="bufferSize">The initial buffer size of the <see cref="T:System.IO.StreamWriter" /> used by the <see cref="T:System.Xml.XmlWriter" />.</param>
		/// <returns>A <see cref="T:System.Xml.XmlWriter" /> initialized with the <see cref="P:System.Web.Services.Protocols.SoapMessage.Stream" /> property of the <paramref name="message" /> parameter.</returns>
		// Token: 0x0600087F RID: 2175 RVA: 0x0003DC8C File Offset: 0x0003BE8C
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		protected virtual XmlWriter GetWriterForMessage(SoapClientMessage message, int bufferSize)
		{
			if (bufferSize < 512)
			{
				bufferSize = 512;
			}
			return new XmlTextWriter(new StreamWriter(message.Stream, (base.RequestEncoding != null) ? base.RequestEncoding : new UTF8Encoding(false), bufferSize));
		}

		/// <summary>Returns an <see cref="T:System.Xml.XmlReader" /> initialized with the <see cref="P:System.Web.Services.Protocols.SoapMessage.Stream" /> property of the <see cref="T:System.Web.Services.Protocols.SoapClientMessage" /> parameter.</summary>
		/// <param name="message">A <see cref="T:System.Web.Services.Protocols.SoapClientMessage" /> that provides the <see cref="P:System.Web.Services.Protocols.SoapMessage.Stream" /> to initialize the <see cref="T:System.Xml.XmlReader" />.</param>
		/// <param name="bufferSize">The initial buffer size of the <see cref="T:System.IO.StreamReader" /> used by the <see cref="T:System.Xml.XmlReader" />.</param>
		/// <returns>A <see cref="T:System.Xml.XmlReader" /> initialized with the <see cref="P:System.Web.Services.Protocols.SoapMessage.Stream" /> property of the <paramref name="message" /> parameter.</returns>
		// Token: 0x06000880 RID: 2176 RVA: 0x0003DCD4 File Offset: 0x0003BED4
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		protected virtual XmlReader GetReaderForMessage(SoapClientMessage message, int bufferSize)
		{
			Encoding encoding = ((message.SoapVersion == SoapProtocolVersion.Soap12) ? RequestResponseUtils.GetEncoding2(message.ContentType) : RequestResponseUtils.GetEncoding(message.ContentType));
			if (bufferSize < 512)
			{
				bufferSize = 512;
			}
			XmlTextReader xmlTextReader;
			if (encoding != null)
			{
				xmlTextReader = new XmlTextReader(new StreamReader(message.Stream, encoding, true, bufferSize));
			}
			else
			{
				xmlTextReader = new XmlTextReader(message.Stream);
			}
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.Normalization = true;
			xmlTextReader.XmlResolver = null;
			return xmlTextReader;
		}

		/// <summary>Invokes an XML Web service method synchronously using SOAP.</summary>
		/// <param name="methodName">The name of the XML Web service method. </param>
		/// <param name="parameters">An array of objects that contains the parameters to pass to the XML Web service. The order of the values in the array corresponds to the order of the parameters in the calling method of the derived class. </param>
		/// <returns>An array of objects that contains the return value and any <see langword="reference" /> or <see langword="out" /> parameters of the derived class method.</returns>
		/// <exception cref="T:System.Web.Services.Protocols.SoapException">The request reached the server computer, but was not processed successfully. </exception>
		/// <exception cref="T:System.InvalidOperationException">The request was not valid for the object's current state.</exception>
		/// <exception cref="T:System.Net.WebException">An error occurred while accessing the network.</exception>
		// Token: 0x06000881 RID: 2177 RVA: 0x0003DD50 File Offset: 0x0003BF50
		protected object[] Invoke(string methodName, object[] parameters)
		{
			WebRequest webRequest = null;
			object[] array;
			try
			{
				webRequest = this.GetWebRequest(base.Uri);
				base.NotifyClientCallOut(webRequest);
				base.PendingSyncRequest = webRequest;
				SoapClientMessage soapClientMessage = this.BeforeSerialize(webRequest, methodName, parameters);
				Stream requestStream = webRequest.GetRequestStream();
				try
				{
					soapClientMessage.SetStream(requestStream);
					this.Serialize(soapClientMessage);
				}
				finally
				{
					requestStream.Close();
				}
				WebResponse webResponse = this.GetWebResponse(webRequest);
				Stream stream = null;
				try
				{
					stream = webResponse.GetResponseStream();
					array = this.ReadResponse(soapClientMessage, webResponse, stream, false);
				}
				catch (XmlException ex)
				{
					throw new InvalidOperationException(Res.GetString("WebResponseBadXml"), ex);
				}
				finally
				{
					if (stream != null)
					{
						stream.Close();
					}
				}
			}
			finally
			{
				if (webRequest == base.PendingSyncRequest)
				{
					base.PendingSyncRequest = null;
				}
			}
			return array;
		}

		/// <summary>Starts an asynchronous invocation of an XML Web service method using SOAP.</summary>
		/// <param name="methodName">The name of the XML Web service method in the derived class that is invoking the <see cref="M:System.Web.Services.Protocols.SoapHttpClientProtocol.BeginInvoke(System.String,System.Object[],System.AsyncCallback,System.Object)" /> method. </param>
		/// <param name="parameters">An array of objects containing the parameters to pass to the XML Web service. The order of the values in the array correspond to the order of the parameters in the calling method of the derived class. </param>
		/// <param name="callback">The delegate to call when the asynchronous invoke is complete. If <paramref name="callback" /> is <see langword="null" />, the delegate is not called. </param>
		/// <param name="asyncState">Extra information supplied by the caller. </param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that is passed to the <see cref="M:System.Web.Services.Protocols.SoapHttpClientProtocol.EndInvoke(System.IAsyncResult)" /> method to obtain the return values from the remote method call.</returns>
		/// <exception cref="T:System.Web.Services.Protocols.SoapException">The request reached the server computer, but was not processed successfully. </exception>
		/// <exception cref="T:System.InvalidOperationException">The request was not valid for the object's current state.</exception>
		/// <exception cref="T:System.Net.WebException">An error occurred while accessing the network.</exception>
		// Token: 0x06000882 RID: 2178 RVA: 0x0003DE30 File Offset: 0x0003C030
		protected IAsyncResult BeginInvoke(string methodName, object[] parameters, AsyncCallback callback, object asyncState)
		{
			SoapHttpClientProtocol.InvokeAsyncState invokeAsyncState = new SoapHttpClientProtocol.InvokeAsyncState(methodName, parameters);
			WebClientAsyncResult webClientAsyncResult = new WebClientAsyncResult(this, invokeAsyncState, null, callback, asyncState);
			return base.BeginSend(base.Uri, webClientAsyncResult, true);
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0003DE60 File Offset: 0x0003C060
		internal override void InitializeAsyncRequest(WebRequest request, object internalAsyncState)
		{
			SoapHttpClientProtocol.InvokeAsyncState invokeAsyncState = (SoapHttpClientProtocol.InvokeAsyncState)internalAsyncState;
			invokeAsyncState.Message = this.BeforeSerialize(request, invokeAsyncState.MethodName, invokeAsyncState.Parameters);
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0003DE90 File Offset: 0x0003C090
		internal override void AsyncBufferedSerialize(WebRequest request, Stream requestStream, object internalAsyncState)
		{
			SoapHttpClientProtocol.InvokeAsyncState invokeAsyncState = (SoapHttpClientProtocol.InvokeAsyncState)internalAsyncState;
			SoapClientMessage message = invokeAsyncState.Message;
			message.SetStream(requestStream);
			this.Serialize(invokeAsyncState.Message);
		}

		/// <summary>Ends an asynchronous invocation of an XML Web service method using SOAP.</summary>
		/// <param name="asyncResult">The <see cref="T:System.IAsyncResult" /> returned from the <see cref="M:System.Web.Services.Protocols.SoapHttpClientProtocol.BeginInvoke(System.String,System.Object[],System.AsyncCallback,System.Object)" /> method. </param>
		/// <returns>An array of objects that contains the return value and any by-reference or <see langword="out" /> parameters of the derived class method.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="asyncResult" /> is not the return value from the <see cref="M:System.Web.Services.Protocols.SoapHttpClientProtocol.BeginInvoke(System.String,System.Object[],System.AsyncCallback,System.Object)" /> method. </exception>
		/// <exception cref="T:System.Web.Services.Protocols.SoapException">The request reached the server computer, but was not processed successfully. </exception>
		/// <exception cref="T:System.InvalidOperationException">The request was not valid for the object's current state.</exception>
		/// <exception cref="T:System.Net.WebException">An error occurred while accessing the network.</exception>
		// Token: 0x06000885 RID: 2181 RVA: 0x0003DEC0 File Offset: 0x0003C0C0
		protected object[] EndInvoke(IAsyncResult asyncResult)
		{
			object obj = null;
			Stream stream = null;
			object[] array;
			try
			{
				WebResponse webResponse = base.EndSend(asyncResult, ref obj, ref stream);
				SoapHttpClientProtocol.InvokeAsyncState invokeAsyncState = (SoapHttpClientProtocol.InvokeAsyncState)obj;
				array = this.ReadResponse(invokeAsyncState.Message, webResponse, stream, true);
			}
			catch (XmlException ex)
			{
				throw new InvalidOperationException(Res.GetString("WebResponseBadXml"), ex);
			}
			finally
			{
				if (stream != null)
				{
					stream.Close();
				}
			}
			return array;
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0003DF34 File Offset: 0x0003C134
		private void InvokeAsyncCallback(IAsyncResult result)
		{
			object[] array = null;
			Exception ex = null;
			WebClientAsyncResult webClientAsyncResult = (WebClientAsyncResult)result;
			if (webClientAsyncResult.Request != null)
			{
				object obj = null;
				Stream stream = null;
				try
				{
					WebResponse webResponse = base.EndSend(webClientAsyncResult, ref obj, ref stream);
					SoapHttpClientProtocol.InvokeAsyncState invokeAsyncState = (SoapHttpClientProtocol.InvokeAsyncState)obj;
					array = this.ReadResponse(invokeAsyncState.Message, webResponse, stream, true);
				}
				catch (XmlException ex2)
				{
					if (Tracing.On)
					{
						Tracing.ExceptionCatch(TraceEventType.Warning, this, "InvokeAsyncCallback", ex2);
					}
					ex = new InvalidOperationException(Res.GetString("WebResponseBadXml"), ex2);
				}
				catch (Exception ex3)
				{
					if (ex3 is ThreadAbortException || ex3 is StackOverflowException || ex3 is OutOfMemoryException)
					{
						throw;
					}
					if (Tracing.On)
					{
						Tracing.ExceptionCatch(TraceEventType.Warning, this, "InvokeAsyncCallback", ex3);
					}
					ex = ex3;
				}
				finally
				{
					if (stream != null)
					{
						stream.Close();
					}
				}
			}
			AsyncOperation asyncOperation = (AsyncOperation)result.AsyncState;
			UserToken userToken = (UserToken)asyncOperation.UserSuppliedState;
			base.OperationCompleted(userToken.UserState, array, ex, false);
		}

		/// <summary>Invokes the specified method asynchronously.</summary>
		/// <param name="methodName">The name of the method to invoke.</param>
		/// <param name="parameters">The parameters to pass to the method.</param>
		/// <param name="callback">The delegate called when the method invocation has completed.</param>
		// Token: 0x06000887 RID: 2183 RVA: 0x0003E04C File Offset: 0x0003C24C
		protected void InvokeAsync(string methodName, object[] parameters, SendOrPostCallback callback)
		{
			this.InvokeAsync(methodName, parameters, callback, null);
		}

		/// <summary>Invokes the specified method asynchronously.</summary>
		/// <param name="methodName">The name of the method to invoke.</param>
		/// <param name="parameters">The parameters to pass to the method.</param>
		/// <param name="callback">The delegate called when the method invocation has completed.</param>
		/// <param name="userState">An object used to pass state information into the <paramref name="callback" /> delegate.</param>
		// Token: 0x06000888 RID: 2184 RVA: 0x0003E058 File Offset: 0x0003C258
		protected void InvokeAsync(string methodName, object[] parameters, SendOrPostCallback callback, object userState)
		{
			if (userState == null)
			{
				userState = base.NullToken;
			}
			SoapHttpClientProtocol.InvokeAsyncState invokeAsyncState = new SoapHttpClientProtocol.InvokeAsyncState(methodName, parameters);
			AsyncOperation asyncOperation = AsyncOperationManager.CreateOperation(new UserToken(callback, userState));
			WebClientAsyncResult webClientAsyncResult = new WebClientAsyncResult(this, invokeAsyncState, null, new AsyncCallback(this.InvokeAsyncCallback), asyncOperation);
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
					Tracing.ExceptionCatch(TraceEventType.Warning, this, "InvokeAsync", ex);
				}
				Exception ex2 = new ArgumentException(Res.GetString("AsyncDuplicateUserState"), ex);
				InvokeCompletedEventArgs e = new InvokeCompletedEventArgs(new object[1], ex2, false, userState);
				asyncOperation.PostOperationCompleted(callback, e);
				return;
			}
			try
			{
				base.BeginSend(base.Uri, webClientAsyncResult, true);
			}
			catch (Exception ex3)
			{
				if (ex3 is ThreadAbortException || ex3 is StackOverflowException || ex3 is OutOfMemoryException)
				{
					throw;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Warning, this, "InvokeAsync", ex3);
				}
				base.OperationCompleted(userState, new object[1], ex3, false);
			}
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0003E184 File Offset: 0x0003C384
		private static Array CombineExtensionsHelper(Array array1, Array array2, Array array3, Type elementType)
		{
			int num = array1.Length + array2.Length + array3.Length;
			if (num == 0)
			{
				return null;
			}
			Array array4;
			if (elementType == typeof(SoapReflectedExtension))
			{
				array4 = new SoapReflectedExtension[num];
			}
			else
			{
				if (!(elementType == typeof(object)))
				{
					throw new ArgumentException(Res.GetString("ElementTypeMustBeObjectOrSoapReflectedException"), "elementType");
				}
				array4 = new object[num];
			}
			int num2 = 0;
			Array.Copy(array1, 0, array4, num2, array1.Length);
			num2 += array1.Length;
			Array.Copy(array2, 0, array4, num2, array2.Length);
			num2 += array2.Length;
			Array.Copy(array3, 0, array4, num2, array3.Length);
			return array4;
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x0003E23A File Offset: 0x0003C43A
		private string EnvelopeNs
		{
			get
			{
				if (this.version != SoapProtocolVersion.Soap12)
				{
					return "http://schemas.xmlsoap.org/soap/envelope/";
				}
				return "http://www.w3.org/2003/05/soap-envelope";
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x0003E250 File Offset: 0x0003C450
		private string EncodingNs
		{
			get
			{
				if (this.version != SoapProtocolVersion.Soap12)
				{
					return "http://schemas.xmlsoap.org/soap/encoding/";
				}
				return "http://www.w3.org/2003/05/soap-encoding";
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x0003E266 File Offset: 0x0003C466
		private string HttpContentType
		{
			get
			{
				if (this.version != SoapProtocolVersion.Soap12)
				{
					return "text/xml";
				}
				return "application/soap+xml";
			}
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0003E27C File Offset: 0x0003C47C
		private SoapClientMessage BeforeSerialize(WebRequest request, string methodName, object[] parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			SoapClientMethod method = this.clientType.GetMethod(methodName);
			if (method == null)
			{
				throw new ArgumentException(Res.GetString("WebInvalidMethodName", new object[] { methodName }));
			}
			SoapReflectedExtension[] array = (SoapReflectedExtension[])SoapHttpClientProtocol.CombineExtensionsHelper(this.clientType.HighPriExtensions, method.extensions, this.clientType.LowPriExtensions, typeof(SoapReflectedExtension));
			object[] array2 = (object[])SoapHttpClientProtocol.CombineExtensionsHelper(this.clientType.HighPriExtensionInitializers, method.extensionInitializers, this.clientType.LowPriExtensionInitializers, typeof(object));
			SoapExtension[] array3 = SoapMessage.InitializeExtensions(array, array2);
			SoapClientMessage soapClientMessage = new SoapClientMessage(this, method, base.Url);
			soapClientMessage.initializedExtensions = array3;
			if (array3 != null)
			{
				soapClientMessage.SetExtensionStream(new SoapExtensionStream());
			}
			soapClientMessage.InitExtensionStreamChain(soapClientMessage.initializedExtensions);
			string text = UrlEncoder.EscapeString(method.action, Encoding.UTF8);
			soapClientMessage.SetStage(SoapMessageStage.BeforeSerialize);
			if (this.version == SoapProtocolVersion.Soap12)
			{
				soapClientMessage.ContentType = ContentType.Compose("application/soap+xml", (base.RequestEncoding != null) ? base.RequestEncoding : Encoding.UTF8, text);
			}
			else
			{
				soapClientMessage.ContentType = ContentType.Compose("text/xml", (base.RequestEncoding != null) ? base.RequestEncoding : Encoding.UTF8);
			}
			soapClientMessage.SetParameterValues(parameters);
			SoapHeaderHandling.GetHeaderMembers(soapClientMessage.Headers, this, method.inHeaderMappings, SoapHeaderDirection.In, true);
			soapClientMessage.RunExtensions(soapClientMessage.initializedExtensions, true);
			request.ContentType = soapClientMessage.ContentType;
			if (soapClientMessage.ContentEncoding != null && soapClientMessage.ContentEncoding.Length > 0)
			{
				request.Headers["Content-Encoding"] = soapClientMessage.ContentEncoding;
			}
			request.Method = "POST";
			if (this.version != SoapProtocolVersion.Soap12 && request.Headers["SOAPAction"] == null)
			{
				StringBuilder stringBuilder = new StringBuilder(text.Length + 2);
				stringBuilder.Append('"');
				stringBuilder.Append(text);
				stringBuilder.Append('"');
				request.Headers.Add("SOAPAction", stringBuilder.ToString());
			}
			return soapClientMessage;
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0003E4A8 File Offset: 0x0003C6A8
		private void Serialize(SoapClientMessage message)
		{
			Stream stream = message.Stream;
			SoapClientMethod method = message.Method;
			bool flag = method.use == SoapBindingUse.Encoded;
			string envelopeNs = this.EnvelopeNs;
			string encodingNs = this.EncodingNs;
			XmlWriter writerForMessage = this.GetWriterForMessage(message, 1024);
			if (writerForMessage == null)
			{
				throw new InvalidOperationException(Res.GetString("WebNullWriterForMessage"));
			}
			writerForMessage.WriteStartDocument();
			writerForMessage.WriteStartElement("soap", "Envelope", envelopeNs);
			writerForMessage.WriteAttributeString("xmlns", "soap", null, envelopeNs);
			if (flag)
			{
				writerForMessage.WriteAttributeString("xmlns", "soapenc", null, encodingNs);
				writerForMessage.WriteAttributeString("xmlns", "tns", null, this.clientType.serviceNamespace);
				writerForMessage.WriteAttributeString("xmlns", "types", null, SoapReflector.GetEncodedNamespace(this.clientType.serviceNamespace, this.clientType.serviceDefaultIsEncoded));
			}
			writerForMessage.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
			writerForMessage.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
			SoapHeaderHandling.WriteHeaders(writerForMessage, method.inHeaderSerializer, message.Headers, method.inHeaderMappings, SoapHeaderDirection.In, flag, this.clientType.serviceNamespace, this.clientType.serviceDefaultIsEncoded, envelopeNs);
			writerForMessage.WriteStartElement("Body", envelopeNs);
			if (flag && this.version != SoapProtocolVersion.Soap12)
			{
				writerForMessage.WriteAttributeString("soap", "encodingStyle", null, encodingNs);
			}
			object[] parameterValues = message.GetParameterValues();
			TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "Serialize", new object[0]) : null);
			if (Tracing.On)
			{
				Tracing.Enter(Tracing.TraceId("TraceWriteRequest"), traceMethod, new TraceMethod(method.parameterSerializer, "Serialize", new object[]
				{
					writerForMessage,
					parameterValues,
					null,
					flag ? encodingNs : null
				}));
			}
			method.parameterSerializer.Serialize(writerForMessage, parameterValues, null, flag ? encodingNs : null);
			if (Tracing.On)
			{
				Tracing.Exit(Tracing.TraceId("TraceWriteRequest"), traceMethod);
			}
			writerForMessage.WriteEndElement();
			writerForMessage.WriteEndElement();
			writerForMessage.Flush();
			message.SetStage(SoapMessageStage.AfterSerialize);
			message.RunExtensions(message.initializedExtensions, true);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0003E6DC File Offset: 0x0003C8DC
		private object[] ReadResponse(SoapClientMessage message, WebResponse response, Stream responseStream, bool asyncCall)
		{
			SoapClientMethod method = message.Method;
			HttpWebResponse httpWebResponse = response as HttpWebResponse;
			int num = (int)((httpWebResponse != null) ? httpWebResponse.StatusCode : ((HttpStatusCode)(-1)));
			if (num >= 300 && num != 500 && num != 400)
			{
				throw new WebException(RequestResponseUtils.CreateResponseExceptionString(httpWebResponse, responseStream), null, WebExceptionStatus.ProtocolError, httpWebResponse);
			}
			message.Headers.Clear();
			message.SetStream(responseStream);
			message.InitExtensionStreamChain(message.initializedExtensions);
			message.SetStage(SoapMessageStage.BeforeDeserialize);
			message.ContentType = response.ContentType;
			message.ContentEncoding = response.Headers["Content-Encoding"];
			message.RunExtensions(message.initializedExtensions, false);
			if (method.oneWay && (httpWebResponse == null || httpWebResponse.StatusCode != HttpStatusCode.InternalServerError))
			{
				return new object[0];
			}
			bool flag = ContentType.IsSoap(message.ContentType);
			if (!flag || (flag && httpWebResponse != null && httpWebResponse.ContentLength == 0L))
			{
				if (num == 400)
				{
					throw new WebException(RequestResponseUtils.CreateResponseExceptionString(httpWebResponse, responseStream), null, WebExceptionStatus.ProtocolError, httpWebResponse);
				}
				throw new InvalidOperationException(Res.GetString("WebResponseContent", new object[] { message.ContentType, this.HttpContentType }) + Environment.NewLine + RequestResponseUtils.CreateResponseExceptionString(response, responseStream));
			}
			else
			{
				if (message.Exception != null)
				{
					throw message.Exception;
				}
				int num2;
				if (asyncCall || httpWebResponse == null)
				{
					num2 = 512;
				}
				else
				{
					num2 = RequestResponseUtils.GetBufferSize((int)httpWebResponse.ContentLength);
				}
				XmlReader readerForMessage = this.GetReaderForMessage(message, num2);
				if (readerForMessage == null)
				{
					throw new InvalidOperationException(Res.GetString("WebNullReaderForMessage"));
				}
				readerForMessage.MoveToContent();
				int depth = readerForMessage.Depth;
				string encodingNs = this.EncodingNs;
				string namespaceURI = readerForMessage.NamespaceURI;
				if (namespaceURI == null || namespaceURI.Length == 0)
				{
					readerForMessage.ReadStartElement("Envelope");
				}
				else if (readerForMessage.NamespaceURI == "http://schemas.xmlsoap.org/soap/envelope/")
				{
					readerForMessage.ReadStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
				}
				else
				{
					if (!(readerForMessage.NamespaceURI == "http://www.w3.org/2003/05/soap-envelope"))
					{
						throw new SoapException(Res.GetString("WebInvalidEnvelopeNamespace", new object[] { namespaceURI, this.EnvelopeNs }), SoapException.VersionMismatchFaultCode);
					}
					readerForMessage.ReadStartElement("Envelope", "http://www.w3.org/2003/05/soap-envelope");
				}
				readerForMessage.MoveToContent();
				SoapHeaderHandling soapHeaderHandling = new SoapHeaderHandling();
				soapHeaderHandling.ReadHeaders(readerForMessage, method.outHeaderSerializer, message.Headers, method.outHeaderMappings, SoapHeaderDirection.Out | SoapHeaderDirection.Fault, namespaceURI, (method.use == SoapBindingUse.Encoded) ? encodingNs : null, false);
				readerForMessage.MoveToContent();
				readerForMessage.ReadStartElement("Body", namespaceURI);
				readerForMessage.MoveToContent();
				if (readerForMessage.IsStartElement("Fault", namespaceURI))
				{
					message.Exception = this.ReadSoapException(readerForMessage);
				}
				else if (method.oneWay)
				{
					readerForMessage.Skip();
					message.SetParameterValues(new object[0]);
				}
				else
				{
					TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "ReadResponse", new object[0]) : null);
					bool flag2 = method.use == SoapBindingUse.Encoded;
					if (Tracing.On)
					{
						Tracing.Enter(Tracing.TraceId("TraceReadResponse"), traceMethod, new TraceMethod(method.returnSerializer, "Deserialize", new object[]
						{
							readerForMessage,
							flag2 ? encodingNs : null
						}));
					}
					bool flag3 = !flag2 && (WebServicesSection.Current.SoapEnvelopeProcessing.IsStrict || Tracing.On);
					if (flag3)
					{
						XmlDeserializationEvents xmlDeserializationEvents = (Tracing.On ? Tracing.GetDeserializationEvents() : RuntimeUtils.GetDeserializationEvents());
						message.SetParameterValues((object[])method.returnSerializer.Deserialize(readerForMessage, null, xmlDeserializationEvents));
					}
					else
					{
						message.SetParameterValues((object[])method.returnSerializer.Deserialize(readerForMessage, flag2 ? encodingNs : null));
					}
					if (Tracing.On)
					{
						Tracing.Exit(Tracing.TraceId("TraceReadResponse"), traceMethod);
					}
				}
				while (depth < readerForMessage.Depth && readerForMessage.Read())
				{
				}
				if (readerForMessage.NodeType == XmlNodeType.EndElement)
				{
					readerForMessage.Read();
				}
				message.SetStage(SoapMessageStage.AfterDeserialize);
				message.RunExtensions(message.initializedExtensions, false);
				SoapHeaderHandling.SetHeaderMembers(message.Headers, this, method.outHeaderMappings, SoapHeaderDirection.Out | SoapHeaderDirection.Fault, true);
				if (message.Exception != null)
				{
					throw message.Exception;
				}
				return message.GetParameterValues();
			}
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0003EB08 File Offset: 0x0003CD08
		private SoapException ReadSoapException(XmlReader reader)
		{
			XmlQualifiedName xmlQualifiedName = XmlQualifiedName.Empty;
			string text = null;
			string text2 = null;
			string text3 = null;
			XmlNode xmlNode = null;
			SoapFaultSubCode soapFaultSubCode = null;
			string text4 = null;
			bool flag = reader.NamespaceURI == "http://www.w3.org/2003/05/soap-envelope";
			if (reader.IsEmptyElement)
			{
				reader.Skip();
			}
			else
			{
				reader.ReadStartElement();
				reader.MoveToContent();
				int depth = reader.Depth;
				while (reader.NodeType != XmlNodeType.EndElement && reader.NodeType != XmlNodeType.None)
				{
					if (reader.NamespaceURI == "http://schemas.xmlsoap.org/soap/envelope/" || reader.NamespaceURI == "http://www.w3.org/2003/05/soap-envelope" || reader.NamespaceURI == null || reader.NamespaceURI.Length == 0)
					{
						if (reader.LocalName == "faultcode" || reader.LocalName == "Code")
						{
							if (flag)
							{
								xmlQualifiedName = this.ReadSoap12FaultCode(reader, out soapFaultSubCode);
							}
							else
							{
								xmlQualifiedName = this.ReadFaultCode(reader);
							}
						}
						else if (reader.LocalName == "faultstring")
						{
							text4 = reader.GetAttribute("lang", "http://www.w3.org/XML/1998/namespace");
							reader.MoveToElement();
							text = reader.ReadElementString();
						}
						else if (reader.LocalName == "Reason")
						{
							if (reader.IsEmptyElement)
							{
								reader.Skip();
							}
							else
							{
								reader.ReadStartElement();
								reader.MoveToContent();
								while (reader.NodeType != XmlNodeType.EndElement)
								{
									if (reader.NodeType == XmlNodeType.None)
									{
										break;
									}
									if (reader.LocalName == "Text" && reader.NamespaceURI == "http://www.w3.org/2003/05/soap-envelope")
									{
										text = reader.ReadElementString();
									}
									else
									{
										reader.Skip();
									}
									reader.MoveToContent();
								}
								while (reader.NodeType == XmlNodeType.Whitespace)
								{
									reader.Skip();
								}
								if (reader.NodeType == XmlNodeType.None)
								{
									reader.Skip();
								}
								else
								{
									reader.ReadEndElement();
								}
							}
						}
						else if (reader.LocalName == "faultactor" || reader.LocalName == "Node")
						{
							text2 = reader.ReadElementString();
						}
						else if (reader.LocalName == "detail" || reader.LocalName == "Detail")
						{
							xmlNode = new XmlDocument().ReadNode(reader);
						}
						else if (reader.LocalName == "Role")
						{
							text3 = reader.ReadElementString();
						}
						else
						{
							reader.Skip();
						}
					}
					else
					{
						reader.Skip();
					}
					reader.MoveToContent();
				}
				while (reader.Read() && depth < reader.Depth)
				{
				}
				if (reader.NodeType == XmlNodeType.EndElement)
				{
					reader.Read();
				}
			}
			if (xmlNode != null || flag)
			{
				return new SoapException(text, xmlQualifiedName, text2, text3, text4, xmlNode, soapFaultSubCode, null);
			}
			return new SoapHeaderException(text, xmlQualifiedName, text2, text3, text4, soapFaultSubCode, null);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0003EDC4 File Offset: 0x0003CFC4
		private XmlQualifiedName ReadSoap12FaultCode(XmlReader reader, out SoapFaultSubCode subcode)
		{
			SoapFaultSubCode soapFaultSubCode = this.ReadSoap12FaultCodesRecursive(reader, 0);
			if (soapFaultSubCode == null)
			{
				subcode = null;
				return null;
			}
			subcode = soapFaultSubCode.SubCode;
			return soapFaultSubCode.Code;
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0003EDF0 File Offset: 0x0003CFF0
		private SoapFaultSubCode ReadSoap12FaultCodesRecursive(XmlReader reader, int depth)
		{
			if (depth > 100)
			{
				return null;
			}
			if (reader.IsEmptyElement)
			{
				reader.Skip();
				return null;
			}
			XmlQualifiedName xmlQualifiedName = null;
			SoapFaultSubCode soapFaultSubCode = null;
			int depth2 = reader.Depth;
			reader.ReadStartElement();
			reader.MoveToContent();
			while (reader.NodeType != XmlNodeType.EndElement && reader.NodeType != XmlNodeType.None)
			{
				if (reader.NamespaceURI == "http://www.w3.org/2003/05/soap-envelope" || reader.NamespaceURI == null || reader.NamespaceURI.Length == 0)
				{
					if (reader.LocalName == "Value")
					{
						xmlQualifiedName = this.ReadFaultCode(reader);
					}
					else if (reader.LocalName == "Subcode")
					{
						soapFaultSubCode = this.ReadSoap12FaultCodesRecursive(reader, depth + 1);
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					reader.Skip();
				}
				reader.MoveToContent();
			}
			while (depth2 < reader.Depth && reader.Read())
			{
			}
			if (reader.NodeType == XmlNodeType.EndElement)
			{
				reader.Read();
			}
			return new SoapFaultSubCode(xmlQualifiedName, soapFaultSubCode);
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0003EEE4 File Offset: 0x0003D0E4
		private XmlQualifiedName ReadFaultCode(XmlReader reader)
		{
			if (reader.IsEmptyElement)
			{
				reader.Skip();
				return null;
			}
			reader.ReadStartElement();
			string text = reader.ReadString();
			int num = text.IndexOf(":", StringComparison.Ordinal);
			string text2 = reader.NamespaceURI;
			if (num >= 0)
			{
				string text3 = text.Substring(0, num);
				text2 = reader.LookupNamespace(text3);
				if (text2 == null)
				{
					throw new InvalidOperationException(Res.GetString("WebQNamePrefixUndefined", new object[] { text3 }));
				}
			}
			reader.ReadEndElement();
			return new XmlQualifiedName(text.Substring(num + 1), text2);
		}

		// Token: 0x04000559 RID: 1369
		private SoapClientType clientType;

		// Token: 0x0400055A RID: 1370
		private SoapProtocolVersion version;

		// Token: 0x02000152 RID: 338
		private class InvokeAsyncState
		{
			// Token: 0x06000A79 RID: 2681 RVA: 0x000460F4 File Offset: 0x000442F4
			public InvokeAsyncState(string methodName, object[] parameters)
			{
				this.MethodName = methodName;
				this.Parameters = parameters;
			}

			// Token: 0x04000663 RID: 1635
			public string MethodName;

			// Token: 0x04000664 RID: 1636
			public object[] Parameters;

			// Token: 0x04000665 RID: 1637
			public SoapClientMessage Message;
		}
	}
}
