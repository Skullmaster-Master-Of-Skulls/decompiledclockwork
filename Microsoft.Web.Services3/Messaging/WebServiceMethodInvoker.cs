using System;
using System.Reflection;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000D3 RID: 211
	internal class WebServiceMethodInvoker : SoapMethodInvoker
	{
		// Token: 0x060006BC RID: 1724 RVA: 0x0001D700 File Offset: 0x0001C700
		public WebServiceMethodInvoker(object service, SoapReceiverType receiverType, SoapServerMethod method)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			if (receiverType == null)
			{
				throw new ArgumentNullException("receiverType");
			}
			if (!(receiverType is WebServiceReceiverType))
			{
				throw new ArgumentException(SR.GetString("WSE2152"));
			}
			this._method = method;
			this._serverType = ((WebServiceReceiverType)receiverType).SoapServerType;
			this._service = service;
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0001D766 File Offset: 0x0001C766
		private static string GetEncodedNamespace(string ns, bool serviceDefaultIsEncoded)
		{
			if (serviceDefaultIsEncoded)
			{
				return ns;
			}
			if (ns.EndsWith("/", StringComparison.Ordinal))
			{
				return ns + "encodedTypes";
			}
			return ns + "/encodedTypes";
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0001D792 File Offset: 0x0001C792
		private static string GetLiteralNamespace(string ns, bool serviceDefaultIsEncoded)
		{
			if (!serviceDefaultIsEncoded)
			{
				return ns;
			}
			if (ns.EndsWith("/", StringComparison.Ordinal))
			{
				return ns + "literalTypes";
			}
			return ns + "/literalTypes";
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0001D7C0 File Offset: 0x0001C7C0
		public override SoapEnvelope Invoke(SoapEnvelope request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			RequestSoapContext.Current = request.Context;
			ResponseSoapContext.Current = null;
			if (!this._method.OneWay)
			{
				ResponseSoapContext.Current = new SoapEnvelope(request.SoapVersion).Context;
				ResponseSoapContext.Current.SessionState = request.Context.SessionState;
				ResponseSoapContext.Current.OperationState = request.Context.OperationState;
				if (ResponseSoapContext.Current.Actor == SoapContext.FallbackActor)
				{
					ResponseSoapContext.Current.SetActor(request.Context.Actor);
				}
				ResponseSoapContext.Current.Addressing.SetResponseHeaders(request.Context.Addressing);
			}
			SoapHeaderCollection soapHeaderCollection = this.ReadHeaders(request, this._method);
			object[] array = this.ReadBody(request, this._method);
			SoapHeaderHandling.SetHeaderMembers(soapHeaderCollection, this._service, this._method.InHeaderMappings, SoapHeaderDirection.In, false);
			try
			{
				this._method.MethodInfo.GetCustomAttribute(typeof(WebMethodAttribute));
				object[] array2 = this.InvokeBare(this._service, this._method.MethodInfo, array);
				if (!this._method.OneWay)
				{
					SoapContext soapContext = ResponseSoapContext.Current;
					SoapEnvelope envelope = ResponseSoapContext.Current.Envelope;
					SoapHeaderHandling.EnsureHeadersUnderstood(soapHeaderCollection);
					this.WriteHeaders(envelope, this._service, this._method);
					this.WriteBody(envelope, array2, this._method);
					return envelope;
				}
				return null;
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (!this._method.OneWay)
				{
					SoapEnvelope envelope2 = ResponseSoapContext.Current.Envelope;
					this.WriteException(envelope2, this._service, ex, this._method);
					return envelope2;
				}
			}
			return null;
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0001D9A4 File Offset: 0x0001C9A4
		private void WriteException(SoapEnvelope message, object target, Exception e, SoapServerMethod serverMethod)
		{
			if (e is TargetInvocationException)
			{
				e = e.InnerException;
			}
			bool flag = serverMethod.BindingUse == SoapBindingUse.Encoded;
			SoapHeaderCollection soapHeaderCollection = new SoapHeaderCollection();
			SoapHeaderHandling.GetHeaderMembers(soapHeaderCollection, target, serverMethod.OutHeaderMappings, SoapHeaderDirection.Fault, false);
			if (soapHeaderCollection.Count != 0)
			{
				XmlWriter headerWriter = message.GetHeaderWriter();
				SoapHeaderHandling.WriteHeaders(headerWriter, serverMethod.OutHeaderSerializer, soapHeaderCollection, serverMethod.OutHeaderMappings, SoapHeaderDirection.Fault, flag, this._serverType.ServiceNamespace, this._serverType.ServiceDefaultIsEncoded, message.CurrentSoap.NamespaceURI);
				headerWriter.Close();
				foreach (object obj in message.Envelope.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement && message.CurrentSoap.IsHeaderElement(xmlNode as XmlElement))
					{
						message.SetHeader(xmlNode as XmlElement);
					}
				}
			}
			message.CreateBody().AppendChild(message.CurrentSoap.GetFaultXml(message, e, ResponseSoapContext.Current.Actor.ToString()));
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0001DAD4 File Offset: 0x0001CAD4
		private object[] InvokeBare(object target, LogicalMethodInfo method, object[] parameters)
		{
			if (method.IsAsync)
			{
				return method.EndInvoke(target, method.BeginInvoke(target, parameters, null, null));
			}
			return method.Invoke(target, parameters);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0001DAF8 File Offset: 0x0001CAF8
		private object[] InvokeTransacted(object target, LogicalMethodInfo method, object[] parameters)
		{
			return method.Invoke(target, parameters);
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x0001DB02 File Offset: 0x0001CB02
		public override bool OneWay
		{
			get
			{
				return this._method.OneWay;
			}
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0001DB10 File Offset: 0x0001CB10
		private SoapHeaderCollection ReadHeaders(SoapEnvelope message, SoapServerMethod serverMethod)
		{
			XmlReader headerReader = message.GetHeaderReader();
			SoapHeaderCollection soapHeaderCollection = new SoapHeaderCollection();
			if (headerReader != null)
			{
				bool flag = (serverMethod.WsiClaims & WsiProfiles.BasicProfile1_1) != WsiProfiles.None && message.SoapVersion != SoapProtocolVersion.Soap12;
				string text = new SoapHeaderHandling().ReadHeaders(headerReader, serverMethod.InHeaderSerializer, soapHeaderCollection, serverMethod.InHeaderMappings, SoapHeaderDirection.In, message.CurrentSoap.NamespaceURI, (serverMethod.BindingUse == SoapBindingUse.Encoded) ? message.CurrentSoap.EncodingStyle : null, flag);
				headerReader.Close();
				if (text != null)
				{
					throw new WseSoapHeaderException(SR.GetString("WSE840", new object[] { text }), new XmlQualifiedName("MustUnderstand", message.CurrentSoap.NamespaceURI));
				}
			}
			return soapHeaderCollection;
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0001DBC8 File Offset: 0x0001CBC8
		private object[] ReadBody(SoapEnvelope message, SoapServerMethod serverMethod)
		{
			XmlReader bodyReader = message.GetBodyReader();
			object[] array = null;
			if (bodyReader != null)
			{
				if (bodyReader.IsEmptyElement)
				{
					array = new object[0];
				}
				else
				{
					bodyReader.ReadStartElement(bodyReader.LocalName, bodyReader.NamespaceURI);
					bodyReader.MoveToContent();
					array = (object[])serverMethod.ParameterSerializer.Deserialize(bodyReader, (serverMethod.BindingUse == SoapBindingUse.Encoded) ? message.CurrentSoap.EncodingStyle : null);
				}
				bodyReader.Close();
			}
			return array;
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x0001DC3C File Offset: 0x0001CC3C
		private void WriteHeaders(SoapEnvelope message, object target, SoapServerMethod serverMethod)
		{
			bool flag = serverMethod.BindingUse == SoapBindingUse.Encoded;
			SoapHeaderCollection soapHeaderCollection = new SoapHeaderCollection();
			SoapHeaderHandling.GetHeaderMembers(soapHeaderCollection, target, serverMethod.OutHeaderMappings, SoapHeaderDirection.Out, false);
			if (soapHeaderCollection.Count != 0)
			{
				XmlWriter headerWriter = message.GetHeaderWriter();
				SoapHeaderHandling.WriteHeaders(headerWriter, serverMethod.OutHeaderSerializer, soapHeaderCollection, serverMethod.OutHeaderMappings, SoapHeaderDirection.Out | SoapHeaderDirection.Fault, flag, this._serverType.ServiceNamespace, this._serverType.ServiceDefaultIsEncoded, message.CurrentSoap.NamespaceURI);
				headerWriter.Close();
				foreach (object obj in message.Envelope.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement && message.CurrentSoap.IsHeaderElement(xmlNode as XmlElement))
					{
						message.SetHeader(xmlNode as XmlElement);
					}
				}
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0001DD30 File Offset: 0x0001CD30
		private void WriteBody(SoapEnvelope message, object[] values, SoapServerMethod serverMethod)
		{
			if (serverMethod.ParameterStyle == SoapParameterStyle.Bare && (values == null || values.Length == 0))
			{
				return;
			}
			bool flag = serverMethod.BindingUse == SoapBindingUse.Encoded;
			bool flag2 = serverMethod.Rpc && message.SoapVersion == SoapProtocolVersion.Soap12;
			XmlWriter bodyWriter = message.GetBodyWriter();
			if (flag)
			{
				message.Body.SetAttribute("xmlns:soapenc", message.CurrentSoap.EncodingStyle);
				message.Body.SetAttribute("xmlns:tns", this._serverType.ServiceNamespace);
				message.Body.SetAttribute("xmlns:types", WebServiceMethodInvoker.GetEncodedNamespace(this._serverType.ServiceNamespace, this._serverType.ServiceDefaultIsEncoded));
				if (message.SoapVersion != SoapProtocolVersion.Soap12)
				{
					XmlAttribute xmlAttribute = message.CreateAttribute(SoapHelper.Soap11.Prefix, "encodingStyle", SoapHelper.Soap11.NamespaceURI);
					xmlAttribute.InnerText = SoapHelper.Soap11.EncodingStyle;
					message.Body.Attributes.Append(xmlAttribute);
				}
			}
			if (flag2)
			{
				message.Body.SetAttribute("xmlns:rpc", SoapHelper.Soap12.RpcNamespaceURI);
			}
			serverMethod.ReturnSerializer.Serialize(bodyWriter, values, null, flag ? message.CurrentSoap.EncodingStyle : null);
			bodyWriter.Close();
		}

		// Token: 0x0400055E RID: 1374
		private const string EncodingStyle = "encodingStyle";

		// Token: 0x0400055F RID: 1375
		private const string Rpc = "xmlns:rpc";

		// Token: 0x04000560 RID: 1376
		private const string Soapenc = "xmlns:soapenc";

		// Token: 0x04000561 RID: 1377
		private const string Tns = "xmlns:tns";

		// Token: 0x04000562 RID: 1378
		private const string Types = "xmlns:types";

		// Token: 0x04000563 RID: 1379
		private SoapServerMethod _method;

		// Token: 0x04000564 RID: 1380
		private SoapServerType _serverType;

		// Token: 0x04000565 RID: 1381
		private object _service;
	}
}
