using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Web;
using System.Web.Services;
using System.Web.Services.Configuration;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Diagnostics;
using Microsoft.Web.Services3.Messaging;
using Microsoft.Web.Services3.Messaging.Configuration;
using Microsoft.Web.Services3.Mime;
using Microsoft.Web.Services3.Utilities;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200005F RID: 95
	internal class WseProtocol : SoapServerProtocol
	{
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000379 RID: 889 RVA: 0x0000D991 File Offset: 0x0000C991
		protected override object Target
		{
			get
			{
				if (this._targetRedirect != null)
				{
					return this._targetRedirect;
				}
				return base.Target;
			}
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0000D9A8 File Offset: 0x0000C9A8
		internal WseProtocol()
		{
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0000D9BC File Offset: 0x0000C9BC
		private static bool CheckMtomContentType(SoapServerMessage message)
		{
			MtomReceiveMode mtomReceiveMode = WebServicesConfiguration.MessagingConfiguration.MtomReceiveMode;
			bool flag = MtomHelper.IsXopContentType(message.ContentType);
			if (mtomReceiveMode == MtomReceiveMode.Never && flag)
			{
				HttpContext.Current.Response.StatusCode = 415;
				HttpContext.Current.Response.OutputStream.Flush();
				HttpContext.Current.Response.End();
			}
			if (mtomReceiveMode == MtomReceiveMode.Always && !flag)
			{
				HttpContext.Current.Response.StatusCode = 415;
				HttpContext.Current.Response.OutputStream.Flush();
				HttpContext.Current.Response.End();
			}
			return flag;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000DA60 File Offset: 0x0000CA60
		private SoapEnvelope CreateGenericFault(SoapEnvelope outputEnvelope, Exception ex, Exception faultFilteringException)
		{
			if (this._requestEnvelope != null && faultFilteringException != null)
			{
				EventLog.WriteFailedFaultProcessingEntry(this._pipeline, this._requestEnvelope.Context, ex, faultFilteringException);
			}
			Exception ex2;
			if (faultFilteringException != null)
			{
				ex2 = new ApplicationException(SR.GetString("WSE841"), ex);
			}
			else if (this._pipeline == null)
			{
				ex2 = new ApplicationException(SR.GetString("WSE842"), ex);
			}
			else
			{
				ex2 = new ApplicationException(SR.GetString("WSE843"), ex);
			}
			outputEnvelope = WseProtocol.CreateResponseFault(ex2, this._requestEnvelope);
			outputEnvelope.Context.Addressing.GetXml(outputEnvelope);
			return outputEnvelope;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0000DAF4 File Offset: 0x0000CAF4
		private void CreateProtocolPipeline()
		{
			lock (WseProtocol.pipelines)
			{
				if (WseProtocol.pipelines.TryGetValue(HttpContext.Current.Request.Url, out this._pipeline))
				{
					this._soapActorAttribute = WseProtocol.soapActorAttributes[HttpContext.Current.Request.Url];
				}
				else
				{
					SoapServerType soapServerType = (SoapServerType)typeof(SoapServerProtocol).InvokeMember("ServerType", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetProperty, null, this, null, CultureInfo.InvariantCulture);
					Type type = (Type)typeof(SoapServerType).InvokeMember("Type", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetProperty, null, soapServerType, null, CultureInfo.InvariantCulture);
					this._pipeline = Pipeline.TryCreateForService(type);
					if (this._pipeline == null)
					{
						this._pipeline = Policy.CreateWse2PipelinePolicy().CreateServicePipeline(new PipelineCreationContext(type));
					}
					WseProtocol.pipelines[HttpContext.Current.Request.Url] = this._pipeline;
					this._soapActorAttribute = null;
					object[] customAttributes = type.GetCustomAttributes(typeof(SoapActorAttribute), false);
					int num = 0;
					if (num < customAttributes.Length)
					{
						Attribute attribute = (Attribute)customAttributes[num];
						this._soapActorAttribute = (SoapActorAttribute)attribute;
					}
					WseProtocol.soapActorAttributes[HttpContext.Current.Request.Url] = this._soapActorAttribute;
				}
			}
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0000DC70 File Offset: 0x0000CC70
		private SoapContext CreateRequestSoapContext(SoapEnvelope requestEnvelope)
		{
			SoapContext context = requestEnvelope.Context;
			context.SessionState = this.GetOrCreateSessionStateFromHttpContext();
			context.OperationState = this._operationState;
			context.SetContentType(ContentType.Compose(requestEnvelope.CurrentSoap.ContentType, requestEnvelope.Encoding));
			context.SetIsInbound(true);
			AspNetHelper.SetDefaultAddressingProperties(context, HttpContext.Current);
			return context;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0000DCCC File Offset: 0x0000CCCC
		private SoapEnvelope CreateRequestSoapEnvelope(SoapServerMessage message)
		{
			SoapEnvelope soapEnvelope = new SoapEnvelope(SoapProtocolVersion.Default, null, true);
			bool flag = WseProtocol.CheckMtomContentType(message);
			string text;
			if (flag)
			{
				text = soapEnvelope.LoadFromXopPackage(message.ContentType, message.Stream);
				message.ContentType = text;
			}
			else
			{
				text = message.ContentType;
				soapEnvelope.Load(message.Stream);
			}
			soapEnvelope.SetEncoding(text, true);
			return soapEnvelope;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000DD28 File Offset: 0x0000CD28
		private static SoapEnvelope CreateResponseFault(Exception ex, SoapEnvelope request)
		{
			HttpContext.Current.Response.StatusCode = 500;
			SoapEnvelope soapEnvelope;
			if (request != null)
			{
				soapEnvelope = new SoapEnvelope(ex, request.Context.Actor, request.SoapVersion);
				HttpContext.Current.Response.ContentType = request.Context.ContentType;
				soapEnvelope.Context.Addressing.SetFaultResponseHeaders(request.Context.Addressing);
				soapEnvelope.Context.Security.RequestSecurity = request.Context.Security;
			}
			else
			{
				HttpRequest request2 = HttpContext.Current.Request;
				soapEnvelope = new SoapEnvelope(ex, request2.Url);
				HttpContext.Current.Response.ContentType = request2.ContentType;
				soapEnvelope.Context.Addressing.SetFaultResponseHeaders(null);
			}
			soapEnvelope.SetEncoding(HttpContext.Current.Response.ContentType, false);
			soapEnvelope.Context.IsRequest = false;
			soapEnvelope.Context.IsOneWay = true;
			return soapEnvelope;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000DE28 File Offset: 0x0000CE28
		internal static void DenySuspiciousMessages(HttpContext httpContext)
		{
			HttpRequest request = httpContext.Request;
			HttpResponse response = httpContext.Response;
			if (request.Url.IsLoopback && !(request.UserHostName == "localhost") && !(request.UserHostAddress == "127.0.0.1") && request.UserHostAddress != null && request.UserHostAddress.Length > 0 && !new UriBuilder
			{
				Host = request.UserHostAddress
			}.Uri.IsLoopback)
			{
				response.StatusCode = 400;
				response.End();
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000DEC0 File Offset: 0x0000CEC0
		private void EstablishResponseAddressingHeaders(AddressingHeaders addressingHeaders)
		{
			if (HttpContext.Current != null && HttpContext.Current.Response.StatusCode == 500)
			{
				if (this._requestEnvelope == null || this._requestEnvelope.Context == null)
				{
					addressingHeaders.Destination = WSAddressing.AnonymousRole;
					return;
				}
				addressingHeaders.SetFaultResponseHeaders(this._requestEnvelope.Context.Addressing);
				return;
			}
			else
			{
				if (this._requestEnvelope == null || this._requestEnvelope.Context == null)
				{
					addressingHeaders.Destination = WSAddressing.AnonymousRole;
					return;
				}
				addressingHeaders.SetResponseHeaders(this._requestEnvelope.Context.Addressing);
				return;
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0000DF64 File Offset: 0x0000CF64
		private SoapServerMethod FilterRequest(SoapEnvelope requestEnvelope)
		{
			SoapContext soapContext = this.CreateRequestSoapContext(requestEnvelope);
			if (soapContext.Addressing.To != null)
			{
				Uri uri;
				if (this._soapActorAttribute != null)
				{
					uri = this._soapActorAttribute.Actor;
				}
				else
				{
					uri = HttpContext.Current.Request.Url;
				}
				if (uri != null && !soapContext.Addressing.To.Value.Equals(uri))
				{
					throw new AddressingFault(AddressingFault.DestinationUnreachableMessage, AddressingFault.DestinationUnreachableCode, new Exception(SR.GetString("WSE846", new object[]
					{
						soapContext.Addressing.To.Value,
						uri
					})));
				}
			}
			this._pipeline.Actor = AspNetHelper.GetActor(soapContext, HttpContext.Current);
			SoapServerMethod soapServerMethod;
			try
			{
				soapServerMethod = this._pipeline.ProcessInputMessage(requestEnvelope);
			}
			finally
			{
				RequestSoapContext.Current = soapContext;
				SoapContext soapContext2 = new SoapContext();
				soapContext2.SessionState = soapContext.SessionState;
				soapContext2.OperationState = soapContext.OperationState;
				soapContext2.MessageState = new StateManager();
				soapContext2.SetContentType(soapContext.ContentType);
				ResponseSoapContext.Current = soapContext2;
			}
			return soapServerMethod;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000E090 File Offset: 0x0000D090
		private StateManager GetOrCreateSessionStateFromHttpContext()
		{
			StateManager stateManager = null;
			if (HttpContext.Current.Session != null)
			{
				stateManager = HttpContext.Current.Session["WseProtocolPerSessionState"] as StateManager;
			}
			if (stateManager == null)
			{
				stateManager = new StateManager();
				if (HttpContext.Current.Session != null)
				{
					HttpContext.Current.Session["WseProtocolPerSessionState"] = stateManager;
				}
			}
			return stateManager;
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000E0F0 File Offset: 0x0000D0F0
		private SoapEnvelope GetFilteredResponseEnvelope(SoapEnvelope outputEnvelope)
		{
			try
			{
				this._responseEnvelope.PostLoad(false);
				SoapContext context = this._responseEnvelope.Context;
				AddressingHeaders addressing = context.Addressing;
				this.EstablishResponseAddressingHeaders(addressing);
				context.IsRequest = false;
				context.IsOneWay = true;
				if (this._responseEnvelope.Fault != null)
				{
					this._faultException = this._responseEnvelope.Fault;
				}
				if (!this._pipeline.ProcessOutputMessage(this._responseEnvelope))
				{
					throw new InvalidOperationException(SR.GetString("WSE2118"));
				}
				this._responseEnvelope.SetEncoding(context.ContentType, false);
				outputEnvelope = this._responseEnvelope;
			}
			catch (Exception ex)
			{
				if (this._faultException == null)
				{
					this.SetFault(ex);
					throw;
				}
				outputEnvelope = this.CreateGenericFault(outputEnvelope, this._faultException, ex);
			}
			return outputEnvelope;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000E1C8 File Offset: 0x0000D1C8
		private XmlWriter GetFilteredWriterForResponse(SoapServerMessage message)
		{
			SoapContext soapContext = ResponseSoapContext.Current;
			this._responseEnvelope = new SoapEnvelope(SoapProtocolVersion.Default, soapContext, true);
			XmlWriter documentWriter = this._responseEnvelope.GetDocumentWriter();
			XmlWrappingWriter xmlWrappingWriter = new XmlWrappingWriter(documentWriter, true, true);
			xmlWrappingWriter.OnClosed += this.ProcessResponseEnvelope;
			this._responseMessage = message;
			return xmlWrappingWriter;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000E218 File Offset: 0x0000D218
		protected override XmlReader GetReaderForMessage(SoapServerMessage message, int bufferSize)
		{
			XmlReader documentReader;
			try
			{
				SoapEnvelope requestEnvelopeFromMessage = this.GetRequestEnvelopeFromMessage(message);
				documentReader = requestEnvelopeFromMessage.GetDocumentReader();
			}
			catch (Exception ex)
			{
				this.SetFault(ex);
				throw;
			}
			return documentReader;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000E254 File Offset: 0x0000D254
		private SoapEnvelope GetRequestEnvelopeFromMessage(SoapServerMessage message)
		{
			if (this._requestEnvelope != null)
			{
				return this._requestEnvelope;
			}
			RequestSoapContext.Current = null;
			ResponseSoapContext.Current = null;
			AspNetHelper.DenySuspiciousMessages(HttpContext.Current);
			try
			{
				this._requestEnvelope = this.CreateRequestSoapEnvelope(message);
			}
			catch (Exception ex)
			{
				WseProtocol.HandleLoadingException(ex);
			}
			return this._requestEnvelope;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0000E2B4 File Offset: 0x0000D2B4
		protected override XmlWriter GetWriterForMessage(SoapServerMessage message, int bufferSize)
		{
			XmlWriter filteredWriterForResponse;
			try
			{
				if (ResponseSoapContext.Current == null)
				{
					SoapContext soapContext = new SoapContext();
					soapContext.SessionState = this.GetOrCreateSessionStateFromHttpContext();
					soapContext.OperationState = this._operationState;
					soapContext.MessageState = new StateManager();
					soapContext.Addressing.Action = "http://schemas.xmlsoap.org/ws/2004/08/addressing/fault";
					soapContext.SetContentType(message.ContentType);
					ResponseSoapContext.Current = soapContext;
				}
				if (this._requestEnvelope != null)
				{
					this._requestEnvelope.CompleteLoadFromXopPackage(false);
					if (this._requestEnvelope.MimePartProvider is MimeReaderMimePartProvider)
					{
						MimeReaderMimePartProvider mimeReaderMimePartProvider = this._requestEnvelope.MimePartProvider as MimeReaderMimePartProvider;
						if (mimeReaderMimePartProvider.CachedException != null)
						{
							throw mimeReaderMimePartProvider.CachedException;
						}
					}
				}
				filteredWriterForResponse = this.GetFilteredWriterForResponse(message);
			}
			catch (Exception ex)
			{
				this.SetFault(ex);
				throw;
			}
			finally
			{
				RequestSoapContext.Current = null;
				ResponseSoapContext.Current = null;
			}
			return filteredWriterForResponse;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000E3A0 File Offset: 0x0000D3A0
		private static void HandleLoadingException(Exception loadingException)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "HTTP/ASMX Message Receive Failure: {0}", new object[] { loadingException.ToString() });
			EventLog.WriteError(text);
			HttpResponse response = HttpContext.Current.Response;
			response.StatusCode = 400;
			response.Buffer = false;
			response.OutputStream.Flush();
			response.End();
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000E404 File Offset: 0x0000D404
		protected override SoapExtension[] ModifyInitializedExtensions(PriorityGroup group, SoapExtension[] extensions)
		{
			SoapExtension[] array2;
			try
			{
				SoapExtension[] array = base.ModifyInitializedExtensions(group, extensions);
				if (WebServicesConfiguration.MessagingConfiguration.MtomReceiveMode == MtomReceiveMode.Never)
				{
					array2 = array;
				}
				else
				{
					if (group == PriorityGroup.Low)
					{
						List<SoapExtension> list;
						if (extensions == null)
						{
							list = new List<SoapExtension>(1);
						}
						else
						{
							list = new List<SoapExtension>(extensions);
						}
						list.Add(new WseProtocolExtension(this));
						array = list.ToArray();
					}
					array2 = array;
				}
			}
			catch (Exception ex)
			{
				this.SetFault(ex);
				throw;
			}
			return array2;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000E478 File Offset: 0x0000D478
		public void ProcessBeforeDeserializeStage(SoapServerMessage message)
		{
			this.GetRequestEnvelopeFromMessage(message);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000E484 File Offset: 0x0000D484
		private void ProcessResponseEnvelope(object sender, EventArgs e)
		{
			SoapEnvelope soapEnvelope = null;
			if (this._pipeline == null)
			{
				if (this._faultException == null)
				{
					HttpContext.Current.Response.StatusCode = 500;
					HttpContext.Current.Response.OutputStream.Flush();
					HttpContext.Current.Response.End();
					return;
				}
				soapEnvelope = this.CreateGenericFault(soapEnvelope, this._faultException, null);
			}
			else
			{
				soapEnvelope = this.GetFilteredResponseEnvelope(soapEnvelope);
			}
			this.WriteEnvelopeToStream(soapEnvelope, this._responseMessage);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000E501 File Offset: 0x0000D501
		[WebMethod]
		public void RouteOnBodyRequestConfigurationExceptionWorkAroundStub()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000E508 File Offset: 0x0000D508
		protected override SoapServerMethod RouteRequest(SoapServerMessage message)
		{
			SoapServerMethod soapServerMethod;
			try
			{
				if (this._faultException != null)
				{
					MethodInfo method = base.GetType().GetMethod("RouteOnBodyRequestConfigurationExceptionWorkAroundStub");
					this._targetRedirect = this;
					soapServerMethod = new SoapServerMethod(base.GetType(), new LogicalMethodInfo(method));
				}
				else
				{
					this.CreateProtocolPipeline();
					SoapEnvelope requestEnvelopeFromMessage = this.GetRequestEnvelopeFromMessage(message);
					SoapServerMethod soapServerMethod2 = this.FilterRequest(requestEnvelopeFromMessage);
					if (soapServerMethod2 != null)
					{
						this._targetRedirect = Activator.CreateInstance(soapServerMethod2.MethodInfo.DeclaringType);
						soapServerMethod = soapServerMethod2;
					}
					else
					{
						soapServerMethod = base.RouteRequest(message);
					}
				}
			}
			catch (Exception ex)
			{
				this.SetFault(ex);
				throw;
			}
			return soapServerMethod;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000E5A8 File Offset: 0x0000D5A8
		private void SetFault(Exception faultException)
		{
			this._faultException = faultException;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000E5B4 File Offset: 0x0000D5B4
		private void WriteEnvelopeToStream(SoapEnvelope envelope, SoapServerMessage message)
		{
			SoapContext context = envelope.Context;
			if (MtomHelper.IsXopContentType(HttpContext.Current.Request.ContentType))
			{
				string text = MtomHelper.CreateBoundary();
				string contentIdForPart = MtomHelper.GetContentIdForPart(0);
				string text2 = MtomHelper.CreateMtomContentType(text, contentIdForPart, context.ContentType);
				message.ContentType = text2;
				HttpContext.Current.Response.ContentType = text2;
				envelope.SaveToXopPackage(message.Stream, context.ContentType, text, contentIdForPart);
				return;
			}
			message.ContentType = context.ContentType;
			envelope.Save(message.Stream);
		}

		// Token: 0x040003F1 RID: 1009
		private Pipeline _pipeline;

		// Token: 0x040003F2 RID: 1010
		private SoapActorAttribute _soapActorAttribute;

		// Token: 0x040003F3 RID: 1011
		private StateManager _operationState = new StateManager();

		// Token: 0x040003F4 RID: 1012
		private SoapEnvelope _requestEnvelope;

		// Token: 0x040003F5 RID: 1013
		private SoapEnvelope _responseEnvelope;

		// Token: 0x040003F6 RID: 1014
		private SoapServerMessage _responseMessage;

		// Token: 0x040003F7 RID: 1015
		private Exception _faultException;

		// Token: 0x040003F8 RID: 1016
		private object _targetRedirect;

		// Token: 0x040003F9 RID: 1017
		private static Dictionary<Uri, Pipeline> pipelines = new Dictionary<Uri, Pipeline>();

		// Token: 0x040003FA RID: 1018
		private static Dictionary<Uri, SoapActorAttribute> soapActorAttributes = new Dictionary<Uri, SoapActorAttribute>();
	}
}
