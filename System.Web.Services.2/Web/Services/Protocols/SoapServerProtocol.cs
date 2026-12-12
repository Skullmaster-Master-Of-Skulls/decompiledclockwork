using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.Services.Configuration;
using System.Web.Services.Description;
using System.Web.Services.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Protocols
{
	/// <summary>The .NET Framework creates an instance of the <see cref="T:System.Web.Services.Protocols.SoapServerProtocol" /> class to process XML Web service requests.</summary>
	// Token: 0x0200011B RID: 283
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class SoapServerProtocol : ServerProtocol
	{
		/// <summary>Creates a new <see cref="T:System.Web.Services.Protocols.SoapServerProtocol" />.</summary>
		// Token: 0x06000999 RID: 2457 RVA: 0x0004247D File Offset: 0x0004067D
		protected internal SoapServerProtocol()
		{
			this.protocolsSupported = WebServicesSection.Current.EnabledProtocols;
		}

		/// <summary>Returns an <see cref="T:System.Xml.XmlTextWriter" /> initialized with the specified <see cref="T:System.Web.Services.Protocols.SoapServerMessage" /> and buffer size.</summary>
		/// <param name="message">The <see cref="T:System.Web.Services.Protocols.SoapServerMessage" /> with which to initialize the <see cref="T:System.Xml.XmlTextWriter" />.</param>
		/// <param name="bufferSize">The buffer size with which to initialize the <see cref="T:System.Xml.XmlTextWriter" />.</param>
		/// <returns>A <see cref="T:System.Xml.XmlTextWriter" /> initialized with the <see cref="T:System.Web.Services.Protocols.SoapServerMessage" /> specified by <paramref name="message" /> and the buffer size specified by <paramref name="bufferSize" />.</returns>
		// Token: 0x0600099A RID: 2458 RVA: 0x00042495 File Offset: 0x00040695
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		protected virtual XmlWriter GetWriterForMessage(SoapServerMessage message, int bufferSize)
		{
			if (bufferSize < 512)
			{
				bufferSize = 512;
			}
			return new XmlTextWriter(new StreamWriter(message.Stream, new UTF8Encoding(false), bufferSize));
		}

		/// <summary>Returns an <see cref="T:System.Xml.XmlTextReader" /> initialized with the specified <see cref="T:System.Web.Services.Protocols.SoapServerMessage" /> and buffer size.</summary>
		/// <param name="message">The <see cref="T:System.Web.Services.Protocols.SoapServerMessage" /> with which to initialize the <see cref="T:System.Xml.XmlTextReader" />.</param>
		/// <param name="bufferSize">The buffer size with which to initialize the <see cref="T:System.Xml.XmlTextReader" />.</param>
		/// <returns>A <see cref="T:System.Xml.XmlTextReader" /> initialized with the <see cref="T:System.Web.Services.Protocols.SoapServerMessage" /> specified by <paramref name="message" /> and the buffer size specified by <paramref name="bufferSize" />.</returns>
		// Token: 0x0600099B RID: 2459 RVA: 0x000424C0 File Offset: 0x000406C0
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		protected virtual XmlReader GetReaderForMessage(SoapServerMessage message, int bufferSize)
		{
			Encoding encoding = RequestResponseUtils.GetEncoding2(message.ContentType);
			if (bufferSize < 512)
			{
				bufferSize = 512;
			}
			int readTimeout = WebServicesSection.Current.SoapEnvelopeProcessing.ReadTimeout;
			long num = ((readTimeout < 0) ? 0L : ((long)readTimeout * 10000000L));
			long ticks = DateTime.UtcNow.Ticks;
			long num2 = ((long.MaxValue - num <= ticks) ? long.MaxValue : (ticks + num));
			XmlTextReader xmlTextReader;
			if (encoding != null)
			{
				if (num2 == 9223372036854775807L)
				{
					xmlTextReader = new XmlTextReader(new StreamReader(message.Stream, encoding, true, bufferSize));
				}
				else
				{
					xmlTextReader = new SoapServerProtocol.SoapEnvelopeReader(new StreamReader(message.Stream, encoding, true, bufferSize), num2);
				}
			}
			else if (num2 == 9223372036854775807L)
			{
				xmlTextReader = new XmlTextReader(message.Stream);
			}
			else
			{
				xmlTextReader = new SoapServerProtocol.SoapEnvelopeReader(message.Stream, num2);
			}
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.Normalization = true;
			xmlTextReader.XmlResolver = null;
			return xmlTextReader;
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x000425BC File Offset: 0x000407BC
		internal override bool Initialize()
		{
			this.GuessVersion();
			this.message = new SoapServerMessage(this);
			this.onewayInitException = null;
			if ((this.serverType = (SoapServerType)base.GetFromCache(typeof(SoapServerProtocol), base.Type)) == null && (this.serverType = (SoapServerType)base.GetFromCache(typeof(SoapServerProtocol), base.Type, true)) == null)
			{
				object internalSyncObject = ServerProtocol.InternalSyncObject;
				lock (internalSyncObject)
				{
					if ((this.serverType = (SoapServerType)base.GetFromCache(typeof(SoapServerProtocol), base.Type)) == null && (this.serverType = (SoapServerType)base.GetFromCache(typeof(SoapServerProtocol), base.Type, true)) == null)
					{
						bool flag2 = base.IsCacheUnderPressure(typeof(SoapServerProtocol), base.Type);
						this.serverType = new SoapServerType(base.Type, this.protocolsSupported);
						base.AddToCache(typeof(SoapServerProtocol), base.Type, this.serverType, flag2);
					}
				}
			}
			Exception ex = null;
			try
			{
				this.message.highPriConfigExtensions = SoapMessage.InitializeExtensions(this.serverType.HighPriExtensions, this.serverType.HighPriExtensionInitializers);
				this.message.highPriConfigExtensions = this.ModifyInitializedExtensions(PriorityGroup.High, this.message.highPriConfigExtensions);
				this.message.SetStream(base.Request.InputStream);
				this.message.InitExtensionStreamChain(this.message.highPriConfigExtensions);
				this.message.SetStage(SoapMessageStage.BeforeDeserialize);
				this.message.ContentType = base.Request.ContentType;
				this.message.ContentEncoding = base.Request.Headers["Content-Encoding"];
				this.message.RunExtensions(this.message.highPriConfigExtensions, false);
				ex = this.message.Exception;
			}
			catch (Exception ex2)
			{
				if (ex2 is ThreadAbortException || ex2 is StackOverflowException || ex2 is OutOfMemoryException)
				{
					throw;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Warning, this, "Initialize", ex2);
				}
				ex = ex2;
			}
			this.message.allExtensions = this.message.highPriConfigExtensions;
			this.GuessVersion();
			try
			{
				this.serverMethod = this.RouteRequest(this.message);
				if (this.serverMethod == null)
				{
					throw new SoapException(Res.GetString("UnableToHandleRequest0"), new XmlQualifiedName("Server", "http://schemas.xmlsoap.org/soap/envelope/"));
				}
			}
			catch (Exception ex3)
			{
				if (ex3 is ThreadAbortException || ex3 is StackOverflowException || ex3 is OutOfMemoryException)
				{
					throw;
				}
				if (this.helper.RequestNamespace != null)
				{
					this.SetHelper(SoapServerProtocolHelper.GetHelper(this, this.helper.RequestNamespace));
				}
				this.CheckHelperVersion();
				throw;
			}
			this.isOneWay = this.serverMethod.oneWay;
			if (ex == null)
			{
				try
				{
					SoapReflectedExtension[] array = (SoapReflectedExtension[])SoapServerProtocol.CombineExtensionsHelper(this.serverMethod.extensions, this.serverType.LowPriExtensions, typeof(SoapReflectedExtension));
					object[] array2 = (object[])SoapServerProtocol.CombineExtensionsHelper(this.serverMethod.extensionInitializers, this.serverType.LowPriExtensionInitializers, typeof(object));
					this.message.otherExtensions = SoapMessage.InitializeExtensions(array, array2);
					this.message.otherExtensions = this.ModifyInitializedExtensions(PriorityGroup.Low, this.message.otherExtensions);
					this.message.allExtensions = (SoapExtension[])SoapServerProtocol.CombineExtensionsHelper(this.message.highPriConfigExtensions, this.message.otherExtensions, typeof(SoapExtension));
				}
				catch (Exception ex4)
				{
					if (ex4 is ThreadAbortException || ex4 is StackOverflowException || ex4 is OutOfMemoryException)
					{
						throw;
					}
					if (Tracing.On)
					{
						Tracing.ExceptionCatch(TraceEventType.Warning, this, "Initialize", ex4);
					}
					ex = ex4;
				}
			}
			if (ex != null)
			{
				if (this.isOneWay)
				{
					this.onewayInitException = ex;
				}
				else
				{
					if (ex is SoapException)
					{
						throw ex;
					}
					throw SoapException.Create(this.Version, Res.GetString("WebConfigExtensionError"), new XmlQualifiedName("Server", "http://schemas.xmlsoap.org/soap/envelope/"), ex);
				}
			}
			return true;
		}

		/// <summary>Applies the specified priority and group attributes to the SOAP extensions contained in the specified array of type <see cref="T:System.Web.Services.Protocols.SoapExtension" />.</summary>
		/// <param name="group">A <see cref="T:System.Web.Services.Configuration.PriorityGroup" /> that specifies the priority and group attributes to be applied to the SOAP extensions contained in <paramref name="extensions" />.</param>
		/// <param name="extensions">An array of type <see cref="T:System.Web.Services.Protocols.SoapExtension" /> to which to apply the priority and group attributes specified by <paramref name="group" />.</param>
		/// <returns>An array of type <see cref="T:System.Web.Services.Protocols.SoapExtension" /> with the priority and group attributes specified by <paramref name="group" /> applied.</returns>
		// Token: 0x0600099D RID: 2461 RVA: 0x00036530 File Offset: 0x00034730
		protected virtual SoapExtension[] ModifyInitializedExtensions(PriorityGroup group, SoapExtension[] extensions)
		{
			return extensions;
		}

		/// <summary>Returns the <see cref="T:System.Web.Services.Protocols.SoapServerMethod" /> to which the specified <see cref="T:System.Web.Services.Protocols.SoapServerMessage" /> should be routed.</summary>
		/// <param name="message">The <see cref="T:System.Web.Services.Protocols.SoapServerMessage" /> sent to the XML Web service.</param>
		/// <returns>The <see cref="T:System.Web.Services.Protocols.SoapServerMethod" /> to which the <see cref="T:System.Web.Services.Protocols.SoapServerMessage" /> specified by <paramref name="message" /> should be routed.</returns>
		// Token: 0x0600099E RID: 2462 RVA: 0x00042A2C File Offset: 0x00040C2C
		protected virtual SoapServerMethod RouteRequest(SoapServerMessage message)
		{
			return this.helper.RouteRequest();
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00042A3C File Offset: 0x00040C3C
		private void GuessVersion()
		{
			if (this.IsSupported(WebServiceProtocols.AnyHttpSoap))
			{
				if (base.Request.Headers["SOAPAction"] == null || ContentType.MatchesBase(base.Request.ContentType, "application/soap+xml"))
				{
					this.SetHelper(new Soap12ServerProtocolHelper(this));
					return;
				}
				this.SetHelper(new Soap11ServerProtocolHelper(this));
				return;
			}
			else
			{
				if (this.IsSupported(WebServiceProtocols.HttpSoap))
				{
					this.SetHelper(new Soap11ServerProtocolHelper(this));
					return;
				}
				if (this.IsSupported(WebServiceProtocols.HttpSoap12))
				{
					this.SetHelper(new Soap12ServerProtocolHelper(this));
				}
				return;
			}
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00042AC7 File Offset: 0x00040CC7
		internal bool IsSupported(WebServiceProtocols protocol)
		{
			return (this.protocolsSupported & protocol) == protocol;
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x00042AD4 File Offset: 0x00040CD4
		internal override ServerType ServerType
		{
			get
			{
				return this.serverType;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x00042ADC File Offset: 0x00040CDC
		internal override LogicalMethodInfo MethodInfo
		{
			get
			{
				return this.serverMethod.methodInfo;
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x00042AE9 File Offset: 0x00040CE9
		internal SoapServerMethod ServerMethod
		{
			get
			{
				return this.serverMethod;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x00042AF1 File Offset: 0x00040CF1
		internal SoapServerMessage Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x00042AF9 File Offset: 0x00040CF9
		internal override bool IsOneWay
		{
			get
			{
				return this.isOneWay;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x00042B01 File Offset: 0x00040D01
		internal override Exception OnewayInitException
		{
			get
			{
				return this.onewayInitException;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x00042B09 File Offset: 0x00040D09
		internal SoapProtocolVersion Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00042B14 File Offset: 0x00040D14
		internal override void CreateServerInstance()
		{
			base.CreateServerInstance();
			this.message.SetStage(SoapMessageStage.AfterDeserialize);
			this.message.RunExtensions(this.message.allExtensions, true);
			SoapHeaderHandling.SetHeaderMembers(this.message.Headers, this.Target, this.serverMethod.inHeaderMappings, SoapHeaderDirection.In, false);
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00042B6D File Offset: 0x00040D6D
		private void SetHelper(SoapServerProtocolHelper helper)
		{
			this.helper = helper;
			this.version = helper.Version;
			base.Context.Items[WebService.SoapVersionContextSlot] = helper.Version;
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00042BA4 File Offset: 0x00040DA4
		private static Array CombineExtensionsHelper(Array array1, Array array2, Type elementType)
		{
			if (array1 == null)
			{
				return array2;
			}
			if (array2 == null)
			{
				return array1;
			}
			int num = array1.Length + array2.Length;
			if (num == 0)
			{
				return null;
			}
			Array array3;
			if (elementType == typeof(SoapReflectedExtension))
			{
				array3 = new SoapReflectedExtension[num];
			}
			else if (elementType == typeof(SoapExtension))
			{
				array3 = new SoapExtension[num];
			}
			else
			{
				if (!(elementType == typeof(object)))
				{
					throw new ArgumentException(Res.GetString("ElementTypeMustBeObjectOrSoapExtensionOrSoapReflectedException"), "elementType");
				}
				array3 = new object[num];
			}
			Array.Copy(array1, 0, array3, 0, array1.Length);
			Array.Copy(array2, 0, array3, array1.Length, array2.Length);
			return array3;
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00042C5C File Offset: 0x00040E5C
		private void CheckHelperVersion()
		{
			if (this.helper.RequestNamespace == null)
			{
				return;
			}
			if (this.helper.RequestNamespace != this.helper.EnvelopeNs)
			{
				string requestNamespace = this.helper.RequestNamespace;
				if (this.IsSupported(WebServiceProtocols.HttpSoap))
				{
					this.SetHelper(new Soap11ServerProtocolHelper(this));
				}
				else
				{
					this.SetHelper(new Soap12ServerProtocolHelper(this));
				}
				throw new SoapException(Res.GetString("WebInvalidEnvelopeNamespace", new object[]
				{
					requestNamespace,
					this.helper.EnvelopeNs
				}), SoapException.VersionMismatchFaultCode);
			}
			if (!this.IsSupported(this.helper.Protocol))
			{
				string requestNamespace2 = this.helper.RequestNamespace;
				string text = (this.IsSupported(WebServiceProtocols.HttpSoap) ? "http://schemas.xmlsoap.org/soap/envelope/" : "http://www.w3.org/2003/05/soap-envelope");
				this.SetHelper(new Soap11ServerProtocolHelper(this));
				throw new SoapException(Res.GetString("WebInvalidEnvelopeNamespace", new object[] { requestNamespace2, text }), SoapException.VersionMismatchFaultCode);
			}
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00042D54 File Offset: 0x00040F54
		internal override object[] ReadParameters()
		{
			this.message.InitExtensionStreamChain(this.message.otherExtensions);
			this.message.RunExtensions(this.message.otherExtensions, true);
			if (!ContentType.IsSoap(this.message.ContentType))
			{
				throw new SoapException(Res.GetString("WebRequestContent", new object[]
				{
					this.message.ContentType,
					this.helper.HttpContentType
				}), new XmlQualifiedName("Client", "http://schemas.xmlsoap.org/soap/envelope/"), new SoapFaultSubCode(Soap12FaultCodes.UnsupportedMediaTypeFaultCode));
			}
			XmlReader xmlReader = null;
			try
			{
				xmlReader = this.GetXmlReader();
				xmlReader.MoveToContent();
				this.SetHelper(SoapServerProtocolHelper.GetHelper(this, xmlReader.NamespaceURI));
			}
			catch (XmlException ex)
			{
				throw new SoapException(Res.GetString("WebRequestUnableToRead"), new XmlQualifiedName("Client", "http://schemas.xmlsoap.org/soap/envelope/"), ex);
			}
			this.CheckHelperVersion();
			if (this.version == SoapProtocolVersion.Soap11 && !ContentType.MatchesBase(this.message.ContentType, this.helper.HttpContentType))
			{
				throw new SoapException(Res.GetString("WebRequestContent", new object[]
				{
					this.message.ContentType,
					this.helper.HttpContentType
				}), new XmlQualifiedName("Client", "http://schemas.xmlsoap.org/soap/envelope/"), new SoapFaultSubCode(Soap12FaultCodes.UnsupportedMediaTypeFaultCode));
			}
			if (this.message.Exception != null)
			{
				throw this.message.Exception;
			}
			object[] array2;
			try
			{
				if (!xmlReader.IsStartElement("Envelope", this.helper.EnvelopeNs))
				{
					throw new InvalidOperationException(Res.GetString("WebMissingEnvelopeElement"));
				}
				if (xmlReader.IsEmptyElement)
				{
					throw new InvalidOperationException(Res.GetString("WebMissingBodyElement"));
				}
				int depth = xmlReader.Depth;
				xmlReader.ReadStartElement("Envelope", this.helper.EnvelopeNs);
				xmlReader.MoveToContent();
				bool flag = (this.serverMethod.wsiClaims & WsiProfiles.BasicProfile1_1) != WsiProfiles.None && this.version != SoapProtocolVersion.Soap12;
				string text = new SoapHeaderHandling().ReadHeaders(xmlReader, this.serverMethod.inHeaderSerializer, this.message.Headers, this.serverMethod.inHeaderMappings, SoapHeaderDirection.In, this.helper.EnvelopeNs, (this.serverMethod.use == SoapBindingUse.Encoded) ? this.helper.EncodingNs : null, flag);
				if (text != null)
				{
					throw new SoapHeaderException(Res.GetString("WebMissingHeader", new object[] { text }), new XmlQualifiedName("MustUnderstand", "http://schemas.xmlsoap.org/soap/envelope/"));
				}
				if (!xmlReader.IsStartElement("Body", this.helper.EnvelopeNs))
				{
					throw new InvalidOperationException(Res.GetString("WebMissingBodyElement"));
				}
				xmlReader.ReadStartElement("Body", this.helper.EnvelopeNs);
				xmlReader.MoveToContent();
				bool flag2 = this.serverMethod.use == SoapBindingUse.Encoded;
				TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "ReadParameters", new object[0]) : null);
				if (Tracing.On)
				{
					Tracing.Enter(Tracing.TraceId("TraceReadRequest"), traceMethod, new TraceMethod(this.serverMethod.parameterSerializer, "Deserialize", new object[]
					{
						xmlReader,
						(this.serverMethod.use == SoapBindingUse.Encoded) ? this.helper.EncodingNs : null
					}));
				}
				bool flag3 = !flag2 && (WebServicesSection.Current.SoapEnvelopeProcessing.IsStrict || Tracing.On);
				object[] array;
				if (flag3)
				{
					XmlDeserializationEvents xmlDeserializationEvents = (Tracing.On ? Tracing.GetDeserializationEvents() : RuntimeUtils.GetDeserializationEvents());
					array = (object[])this.serverMethod.parameterSerializer.Deserialize(xmlReader, null, xmlDeserializationEvents);
				}
				else
				{
					array = (object[])this.serverMethod.parameterSerializer.Deserialize(xmlReader, flag2 ? this.helper.EncodingNs : null);
				}
				if (Tracing.On)
				{
					Tracing.Exit(Tracing.TraceId("TraceReadRequest"), traceMethod);
				}
				while (depth < xmlReader.Depth && xmlReader.Read())
				{
				}
				if (xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
				this.message.SetParameterValues(array);
				array2 = array;
			}
			catch (SoapException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				if (ex2 is ThreadAbortException || ex2 is StackOverflowException || ex2 is OutOfMemoryException)
				{
					throw;
				}
				throw new SoapException(Res.GetString("WebRequestUnableToRead"), new XmlQualifiedName("Client", "http://schemas.xmlsoap.org/soap/envelope/"), ex2);
			}
			return array2;
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x000431F4 File Offset: 0x000413F4
		internal override void WriteReturns(object[] returnValues, Stream outputStream)
		{
			if (this.serverMethod.oneWay)
			{
				return;
			}
			bool flag = this.serverMethod.use == SoapBindingUse.Encoded;
			SoapHeaderHandling.EnsureHeadersUnderstood(this.message.Headers);
			this.message.Headers.Clear();
			SoapHeaderHandling.GetHeaderMembers(this.message.Headers, this.Target, this.serverMethod.outHeaderMappings, SoapHeaderDirection.Out, false);
			if (this.message.allExtensions != null)
			{
				this.message.SetExtensionStream(new SoapExtensionStream());
			}
			this.message.InitExtensionStreamChain(this.message.allExtensions);
			this.message.SetStage(SoapMessageStage.BeforeSerialize);
			this.message.ContentType = ContentType.Compose(this.helper.HttpContentType, Encoding.UTF8);
			this.message.SetParameterValues(returnValues);
			this.message.RunExtensions(this.message.allExtensions, true);
			this.message.SetStream(outputStream);
			base.Response.ContentType = this.message.ContentType;
			if (this.message.ContentEncoding != null && this.message.ContentEncoding.Length > 0)
			{
				base.Response.AppendHeader("Content-Encoding", this.message.ContentEncoding);
			}
			XmlWriter writerForMessage = this.GetWriterForMessage(this.message, 1024);
			if (writerForMessage == null)
			{
				throw new InvalidOperationException(Res.GetString("WebNullWriterForMessage"));
			}
			writerForMessage.WriteStartDocument();
			writerForMessage.WriteStartElement("soap", "Envelope", this.helper.EnvelopeNs);
			writerForMessage.WriteAttributeString("xmlns", "soap", null, this.helper.EnvelopeNs);
			if (flag)
			{
				writerForMessage.WriteAttributeString("xmlns", "soapenc", null, this.helper.EncodingNs);
				writerForMessage.WriteAttributeString("xmlns", "tns", null, this.serverType.serviceNamespace);
				writerForMessage.WriteAttributeString("xmlns", "types", null, SoapReflector.GetEncodedNamespace(this.serverType.serviceNamespace, this.serverType.serviceDefaultIsEncoded));
			}
			if (this.serverMethod.rpc && this.version == SoapProtocolVersion.Soap12)
			{
				writerForMessage.WriteAttributeString("xmlns", "rpc", null, "http://www.w3.org/2003/05/soap-rpc");
			}
			writerForMessage.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
			writerForMessage.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
			SoapHeaderHandling.WriteHeaders(writerForMessage, this.serverMethod.outHeaderSerializer, this.message.Headers, this.serverMethod.outHeaderMappings, SoapHeaderDirection.Out, flag, this.serverType.serviceNamespace, this.serverType.serviceDefaultIsEncoded, this.helper.EnvelopeNs);
			writerForMessage.WriteStartElement("Body", this.helper.EnvelopeNs);
			if (flag && this.version != SoapProtocolVersion.Soap12)
			{
				writerForMessage.WriteAttributeString("soap", "encodingStyle", null, this.helper.EncodingNs);
			}
			TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "WriteReturns", new object[0]) : null);
			if (Tracing.On)
			{
				Tracing.Enter(Tracing.TraceId("TraceWriteResponse"), traceMethod, new TraceMethod(this.serverMethod.returnSerializer, "Serialize", new object[]
				{
					writerForMessage,
					returnValues,
					null,
					flag ? this.helper.EncodingNs : null
				}));
			}
			this.serverMethod.returnSerializer.Serialize(writerForMessage, returnValues, null, flag ? this.helper.EncodingNs : null);
			if (Tracing.On)
			{
				Tracing.Exit(Tracing.TraceId("TraceWriteResponse"), traceMethod);
			}
			writerForMessage.WriteEndElement();
			writerForMessage.WriteEndElement();
			writerForMessage.Flush();
			this.message.SetStage(SoapMessageStage.AfterSerialize);
			this.message.RunExtensions(this.message.allExtensions, true);
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x000435C4 File Offset: 0x000417C4
		internal override bool WriteException(Exception e, Stream outputStream)
		{
			if (this.message == null)
			{
				return false;
			}
			this.message.Headers.Clear();
			if (this.serverMethod != null && this.Target != null)
			{
				SoapHeaderHandling.GetHeaderMembers(this.message.Headers, this.Target, this.serverMethod.outHeaderMappings, SoapHeaderDirection.Fault, false);
			}
			SoapException ex;
			if (e is SoapException)
			{
				ex = (SoapException)e;
			}
			else if (this.serverMethod != null && this.serverMethod.rpc && this.helper.Version == SoapProtocolVersion.Soap12 && e is ArgumentException)
			{
				ex = SoapException.Create(this.Version, Res.GetString("WebRequestUnableToProcess"), new XmlQualifiedName("Client", "http://schemas.xmlsoap.org/soap/envelope/"), null, null, null, new SoapFaultSubCode(Soap12FaultCodes.RpcBadArgumentsFaultCode), e);
			}
			else
			{
				ex = SoapException.Create(this.Version, Res.GetString("WebRequestUnableToProcess"), new XmlQualifiedName("Server", "http://schemas.xmlsoap.org/soap/envelope/"), e);
			}
			if (SoapException.IsVersionMismatchFaultCode(ex.Code) && this.IsSupported(WebServiceProtocols.HttpSoap12))
			{
				SoapUnknownHeader soapUnknownHeader = this.CreateUpgradeHeader();
				if (soapUnknownHeader != null)
				{
					this.Message.Headers.Add(soapUnknownHeader);
				}
			}
			base.Response.ClearHeaders();
			base.Response.Clear();
			HttpStatusCode httpStatusCode = this.helper.SetResponseErrorCode(base.Response, ex);
			bool flag = false;
			SoapExtensionStream soapExtensionStream = new SoapExtensionStream();
			if (this.message.allExtensions != null)
			{
				this.message.SetExtensionStream(soapExtensionStream);
			}
			try
			{
				this.message.InitExtensionStreamChain(this.message.allExtensions);
			}
			catch (Exception ex2)
			{
				if (ex2 is ThreadAbortException || ex2 is StackOverflowException || ex2 is OutOfMemoryException)
				{
					throw;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Warning, this, "WriteException", ex2);
				}
				flag = true;
			}
			this.message.SetStage(SoapMessageStage.BeforeSerialize);
			this.message.ContentType = ContentType.Compose(this.helper.HttpContentType, Encoding.UTF8);
			this.message.Exception = ex;
			if (!flag)
			{
				try
				{
					this.message.RunExtensions(this.message.allExtensions, false);
				}
				catch (Exception ex3)
				{
					if (ex3 is ThreadAbortException || ex3 is StackOverflowException || ex3 is OutOfMemoryException)
					{
						throw;
					}
					if (Tracing.On)
					{
						Tracing.ExceptionCatch(TraceEventType.Warning, this, "WriteException", ex3);
					}
					flag = true;
				}
			}
			this.message.SetStream(outputStream);
			base.Response.ContentType = this.message.ContentType;
			if (this.message.ContentEncoding != null && this.message.ContentEncoding.Length > 0)
			{
				base.Response.AppendHeader("Content-Encoding", this.message.ContentEncoding);
			}
			XmlWriter writerForMessage = this.GetWriterForMessage(this.message, 512);
			if (writerForMessage == null)
			{
				throw new InvalidOperationException(Res.GetString("WebNullWriterForMessage"));
			}
			this.helper.WriteFault(writerForMessage, this.message.Exception, httpStatusCode);
			if (!flag)
			{
				SoapException ex4 = null;
				try
				{
					this.message.SetStage(SoapMessageStage.AfterSerialize);
					this.message.RunExtensions(this.message.allExtensions, false);
				}
				catch (Exception ex5)
				{
					if (ex5 is ThreadAbortException || ex5 is StackOverflowException || ex5 is OutOfMemoryException)
					{
						throw;
					}
					if (Tracing.On)
					{
						Tracing.ExceptionCatch(TraceEventType.Warning, this, "WriteException", ex5);
					}
					if (!soapExtensionStream.HasWritten)
					{
						ex4 = SoapException.Create(this.Version, Res.GetString("WebExtensionError"), new XmlQualifiedName("Server", "http://schemas.xmlsoap.org/soap/envelope/"), ex5);
					}
				}
				if (ex4 != null)
				{
					base.Response.ContentType = ContentType.Compose("text/plain", Encoding.UTF8);
					StreamWriter streamWriter = new StreamWriter(outputStream, new UTF8Encoding(false));
					streamWriter.WriteLine(base.GenerateFaultString(this.message.Exception));
					streamWriter.Flush();
				}
			}
			return true;
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0002DE54 File Offset: 0x0002C054
		private bool WriteException_TryWriteFault(SoapServerMessage message, Stream outputStream, HttpStatusCode statusCode, bool disableExtensions)
		{
			return true;
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x000439C0 File Offset: 0x00041BC0
		internal SoapUnknownHeader CreateUpgradeHeader()
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement("soap12", "Upgrade", "http://www.w3.org/2003/05/soap-envelope");
			if (this.IsSupported(WebServiceProtocols.HttpSoap))
			{
				xmlElement.AppendChild(SoapServerProtocol.CreateUpgradeEnvelope(xmlDocument, "soap", "http://schemas.xmlsoap.org/soap/envelope/"));
			}
			if (this.IsSupported(WebServiceProtocols.HttpSoap12))
			{
				xmlElement.AppendChild(SoapServerProtocol.CreateUpgradeEnvelope(xmlDocument, "soap12", "http://www.w3.org/2003/05/soap-envelope"));
			}
			return new SoapUnknownHeader
			{
				Element = xmlElement
			};
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00043A38 File Offset: 0x00041C38
		private static XmlElement CreateUpgradeEnvelope(XmlDocument doc, string prefix, string envelopeNs)
		{
			XmlElement xmlElement = doc.CreateElement("soap12", "SupportedEnvelope", "http://www.w3.org/2003/05/soap-envelope");
			XmlAttribute xmlAttribute = doc.CreateAttribute("xmlns", prefix, "http://www.w3.org/2000/xmlns/");
			xmlAttribute.Value = envelopeNs;
			XmlAttribute xmlAttribute2 = doc.CreateAttribute("qname");
			xmlAttribute2.Value = prefix + ":Envelope";
			xmlElement.Attributes.Append(xmlAttribute2);
			xmlElement.Attributes.Append(xmlAttribute);
			return xmlElement;
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00043AAC File Offset: 0x00041CAC
		internal XmlReader GetXmlReader()
		{
			Encoding encoding = RequestResponseUtils.GetEncoding2(this.Message.ContentType);
			bool flag = this.serverMethod != null && (this.serverMethod.wsiClaims & WsiProfiles.BasicProfile1_1) != WsiProfiles.None && this.Version != SoapProtocolVersion.Soap12;
			if (flag && encoding != null && !(encoding is UTF8Encoding) && !(encoding is UnicodeEncoding))
			{
				throw new InvalidOperationException(Res.GetString("WebWsiContentTypeEncoding"));
			}
			XmlReader readerForMessage = this.GetReaderForMessage(this.Message, RequestResponseUtils.GetBufferSize(base.Request.ContentLength));
			if (readerForMessage == null)
			{
				throw new InvalidOperationException(Res.GetString("WebNullReaderForMessage"));
			}
			return readerForMessage;
		}

		// Token: 0x040005DD RID: 1501
		private SoapServerType serverType;

		// Token: 0x040005DE RID: 1502
		private SoapServerMethod serverMethod;

		// Token: 0x040005DF RID: 1503
		private SoapServerMessage message;

		// Token: 0x040005E0 RID: 1504
		private bool isOneWay;

		// Token: 0x040005E1 RID: 1505
		private Exception onewayInitException;

		// Token: 0x040005E2 RID: 1506
		private SoapProtocolVersion version;

		// Token: 0x040005E3 RID: 1507
		private WebServiceProtocols protocolsSupported;

		// Token: 0x040005E4 RID: 1508
		private SoapServerProtocolHelper helper;

		// Token: 0x02000155 RID: 341
		internal class SoapEnvelopeReader : XmlTextReader
		{
			// Token: 0x06000A7C RID: 2684 RVA: 0x0004610A File Offset: 0x0004430A
			internal SoapEnvelopeReader(TextReader input, long timeout)
				: base(input)
			{
				this.readerTimedout = timeout;
			}

			// Token: 0x06000A7D RID: 2685 RVA: 0x0004611A File Offset: 0x0004431A
			internal SoapEnvelopeReader(Stream input, long timeout)
				: base(input)
			{
				this.readerTimedout = timeout;
			}

			// Token: 0x06000A7E RID: 2686 RVA: 0x0004612A File Offset: 0x0004432A
			public override bool Read()
			{
				this.CheckTimeout();
				return base.Read();
			}

			// Token: 0x06000A7F RID: 2687 RVA: 0x00046138 File Offset: 0x00044338
			public override bool MoveToNextAttribute()
			{
				this.CheckTimeout();
				return base.MoveToNextAttribute();
			}

			// Token: 0x06000A80 RID: 2688 RVA: 0x00046146 File Offset: 0x00044346
			public override XmlNodeType MoveToContent()
			{
				this.CheckTimeout();
				return base.MoveToContent();
			}

			// Token: 0x06000A81 RID: 2689 RVA: 0x00046154 File Offset: 0x00044354
			private void CheckTimeout()
			{
				if (DateTime.UtcNow.Ticks > this.readerTimedout)
				{
					throw new InvalidOperationException(Res.GetString("WebTimeout"));
				}
			}

			// Token: 0x0400066F RID: 1647
			private long readerTimedout;
		}
	}
}
