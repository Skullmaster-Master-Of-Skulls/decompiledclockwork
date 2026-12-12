using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Web;
using System.Web.Services.Configuration;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Diagnostics;
using Microsoft.Web.Services3.Mime;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000BE RID: 190
	public abstract class SoapReceiver : SoapPort, IHttpHandler
	{
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00018B94 File Offset: 0x00017B94
		internal bool IsDefaultPipeline
		{
			get
			{
				return this.defaultPipeline;
			}
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00018B9C File Offset: 0x00017B9C
		protected SoapReceiver()
			: this(null)
		{
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00018BA5 File Offset: 0x00017BA5
		protected SoapReceiver(Type targetType)
		{
			if (targetType == null)
			{
				this.InitializePipeline(base.GetType());
				return;
			}
			this.InitializePipeline(targetType);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00018BC4 File Offset: 0x00017BC4
		private void InitializePipeline(Type serverType)
		{
			Pipeline pipeline = Pipeline.TryCreateForService(serverType);
			if (pipeline == null)
			{
				this.defaultPipeline = true;
				this.SetPolicy(Policy.CreateWse2PipelinePolicy());
				return;
			}
			this.Pipeline = pipeline;
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00018BF5 File Offset: 0x00017BF5
		public void SetPolicy(Policy policy)
		{
			if (policy == null)
			{
				throw new ArgumentNullException("policy");
			}
			this.Pipeline = policy.CreateServicePipeline(new PipelineCreationContext(this.GetTargetType()));
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00018C1C File Offset: 0x00017C1C
		public void SetPolicy(string policyName)
		{
			if (policyName == null)
			{
				throw new ArgumentNullException("policyName");
			}
			if (Policies.Default.ContainsKey(policyName))
			{
				this.SetPolicy(Policies.Default[policyName]);
				return;
			}
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, "Policy '{0}' is not configured in the system", new object[] { policyName }));
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x00018C76 File Offset: 0x00017C76
		public Uri Actor
		{
			get
			{
				return this.ReceiverType.Actor;
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00018C84 File Offset: 0x00017C84
		public void DispatchMessage(SoapEnvelope message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			SoapMethodInvoker soapMethodInvoker = this.RouteRequest(message);
			if (soapMethodInvoker == null)
			{
				throw new AddressingFault(AddressingFault.ActionNotSupportedMessage, AddressingFault.ActionNotSupportedCode);
			}
			try
			{
				if (soapMethodInvoker.OneWay)
				{
					message.Context.IsOneWay = true;
					if (HttpContext.Current != null)
					{
						soapMethodInvoker.InvokeBackground(message);
					}
					else
					{
						soapMethodInvoker.Invoke(message);
					}
				}
				else
				{
					SoapEnvelope soapEnvelope = soapMethodInvoker.Invoke(message);
					ISoapOutputChannel soapOutputChannel = SoapTransport.StaticGetOutputChannel(soapEnvelope.Context.Addressing.Destination);
					soapEnvelope.Context.IsRequest = false;
					soapEnvelope.Context.IsOneWay = true;
					ResponseSoapContext.Current = soapEnvelope.Context;
					if (message.Context.Addressing.Action == null || message.Context.Addressing.Action.Value != "http://schemas.microsoft.com/wse/2003/06/RequestDescription")
					{
						if (!this.Pipeline.ProcessOutputMessage(soapEnvelope))
						{
							throw new InvalidOperationException(SR.GetString("WSE2132"));
						}
					}
					else
					{
						if (soapEnvelope.Context.Addressing.MessageID != null)
						{
							soapEnvelope.Context.Addressing.MessageID.Value.ToString();
						}
						XmlElement envelope = soapEnvelope.Envelope;
						envelope.SetAttribute(string.Format(CultureInfo.InvariantCulture, "xmlns:{0}", new object[] { "wsa" }), "http://schemas.xmlsoap.org/ws/2004/08/addressing");
						soapEnvelope.Context.Addressing.GetXml(soapEnvelope);
					}
					soapOutputChannel.Send(soapEnvelope);
				}
			}
			finally
			{
				RequestSoapContext.Current = null;
				ResponseSoapContext.Current = null;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00018E34 File Offset: 0x00017E34
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x00018E3C File Offset: 0x00017E3C
		public SoapReceiver.MessageDispatch DispatchModel
		{
			get
			{
				return this._dispatchModel;
			}
			set
			{
				this._dispatchModel = value;
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00018E45 File Offset: 0x00017E45
		internal virtual SoapReceiverType GetSoapReceiverType()
		{
			return new SoapReceiverType(base.GetType());
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00018E52 File Offset: 0x00017E52
		public virtual bool IsReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00018E58 File Offset: 0x00017E58
		protected virtual void PreProcessAspNetMessage(SoapEnvelope message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			HttpRequest request = HttpContext.Current.Request;
			SoapContext context = message.Context;
			context.SetIsInbound(true);
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00018E8C File Offset: 0x00017E8C
		public virtual void ProcessMessage(SoapEnvelope message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			Exception ex = null;
			Exception ex2 = null;
			try
			{
				message.Context.SetContentType(ContentType.Compose("text/xml", message.Encoding));
				message.Context.SetIsInbound(true);
				this.SetActor(message);
				if (message.Context.Addressing.Action == null || message.Context.Addressing.Action.Value != "http://schemas.microsoft.com/wse/2003/06/RequestDescription")
				{
					this.VerifySoapVersion(message);
					this.FilterMessage(message);
					this.ProcessMessageHeaders(message);
				}
			}
			catch (Exception ex3)
			{
				ex = ex3;
				this.Receive(message, ex);
				this.SendFault(message, ex);
			}
			if (ex == null)
			{
				try
				{
					this.DispatchMessage(message);
				}
				catch (ThreadAbortException ex4)
				{
					ex2 = ex4.ExceptionState as Exception;
					if (ex2 == null)
					{
						ex2 = ex4;
					}
				}
				catch (Exception ex5)
				{
					ex2 = ex5;
				}
				finally
				{
					if (ex2 != null && !message.Context.IsOneWay)
					{
						this.SendFault(message, ex2);
					}
				}
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00018FB8 File Offset: 0x00017FB8
		protected virtual void ProcessMessageHeaders(SoapEnvelope message)
		{
			if (message.Header != null)
			{
				foreach (object obj in message.Header)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement != null)
					{
						string actorAttribute = SoapHelper.GetActorAttribute(xmlElement);
						bool mustUnderstand = SoapHelper.GetMustUnderstand(xmlElement);
						if (mustUnderstand)
						{
							if (actorAttribute.Length == 0)
							{
								if (!this.Pipeline.IsIntermediary)
								{
									throw new SoapHeaderException(SR.GetString("WSE011", new object[] { xmlElement.LocalName }), SoapException.MustUnderstandFaultCode, this.Pipeline.Actor.ToString());
								}
							}
							else
							{
								Uri uri = new Uri(actorAttribute);
								if (message.CurrentSoap.IsActorNext(uri) || uri.Equals(this.Pipeline.Actor))
								{
									throw new SoapHeaderException(SR.GetString("WSE011", new object[] { xmlElement.LocalName }), SoapException.MustUnderstandFaultCode, this.Pipeline.Actor.ToString());
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x000190F8 File Offset: 0x000180F8
		protected virtual void ProcessAspNetNonSoapRequest(HttpContext httpContext)
		{
			try
			{
				ServiceDescription description = this.GetDescription(httpContext.Request.Url);
				if (description != null)
				{
					if (SoapHelper.IsSoap11ContentType(httpContext.Request.ContentType))
					{
						httpContext.Response.ContentType = SoapHelper.Soap11.ContentType;
					}
					else if (SoapHelper.IsSoap12ContentType(httpContext.Request.ContentType))
					{
						httpContext.Response.ContentType = SoapHelper.Soap12.ContentType;
					}
					else
					{
						httpContext.Response.ContentType = SoapHelper.Soap11.ContentType;
					}
					description.Write(httpContext.Response.OutputStream);
				}
			}
			catch (Exception ex)
			{
				httpContext.Response.Write(Utility.GetFaultString(ex));
			}
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x000191B8 File Offset: 0x000181B8
		protected virtual void ProcessAspNetSoapRequest(HttpContext httpContext)
		{
			SoapAspNetTransport soapAspNetTransport = SoapTransport.GetTransport(SoapAspNetTransport.UriScheme) as SoapAspNetTransport;
			SoapAspNetRequestChannel soapAspNetRequestChannel = soapAspNetTransport.GetInputChannel(this.Actor) as SoapAspNetRequestChannel;
			SoapEnvelope soapEnvelope = null;
			try
			{
				soapEnvelope = soapAspNetRequestChannel.Receive();
			}
			catch (MtomNotMatchedException)
			{
				if (soapAspNetRequestChannel != null && !soapAspNetRequestChannel.IsClosed)
				{
					soapAspNetRequestChannel.Close(415);
				}
			}
			catch (Exception ex)
			{
				EventLog.WriteError(string.Format(CultureInfo.InvariantCulture, "ASP.NET Message Receive Failure: {0}", new object[] { ex.ToString() }));
				if (soapAspNetRequestChannel != null && !soapAspNetRequestChannel.IsClosed)
				{
					soapAspNetRequestChannel.Close(400);
				}
			}
			if (soapEnvelope != null)
			{
				try
				{
					this.PreProcessAspNetMessage(soapEnvelope);
					try
					{
						if (this.DispatchModel == SoapReceiver.MessageDispatch.Serial)
						{
							Monitor.Enter(this);
						}
						this.ProcessMessage(soapEnvelope);
					}
					finally
					{
						if (this.DispatchModel == SoapReceiver.MessageDispatch.Serial)
						{
							Monitor.Exit(this);
						}
					}
				}
				catch (Exception)
				{
				}
				finally
				{
					if (soapAspNetRequestChannel != null && !soapAspNetRequestChannel.IsClosed)
					{
						soapAspNetRequestChannel.Close();
					}
				}
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x000192D8 File Offset: 0x000182D8
		public virtual void ProcessRequest(HttpContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			WseProtocol.DenySuspiciousMessages(context);
			if (context.Request.HttpMethod == "POST")
			{
				ContentTypeParser contentTypeParser = new ContentTypeParser(context.Request.ContentType);
				if (MtomHelper.IsXopContentType(contentTypeParser) || SoapHelper.GetAction(context) != null)
				{
					this.ProcessAspNetSoapRequest(context);
					return;
				}
			}
			else
			{
				this.ProcessAspNetNonSoapRequest(context);
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00019340 File Offset: 0x00018340
		protected override bool FilterMessage(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			SoapServerMethod soapServerMethod = this.Pipeline.ProcessInputMessage(envelope);
			if (soapServerMethod != null)
			{
				envelope.Context.MessageState.Set<SoapServerMethod>(soapServerMethod);
			}
			return soapServerMethod == null;
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00019381 File Offset: 0x00018381
		protected virtual ServiceDescription GetDescription(Uri location)
		{
			return null;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00019384 File Offset: 0x00018384
		protected virtual Type GetTargetType()
		{
			return base.GetType();
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0001938C File Offset: 0x0001838C
		protected virtual void Receive(SoapEnvelope envelope)
		{
			throw new AddressingFault(AddressingFault.ActionNotSupportedMessage, AddressingFault.ActionNotSupportedCode);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0001939D File Offset: 0x0001839D
		protected virtual void Receive(SoapEnvelope envelope, Exception filterException)
		{
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x000193A0 File Offset: 0x000183A0
		internal SoapReceiverType ReceiverType
		{
			get
			{
				if (this._receiverType == null)
				{
					SoapReceiver._receiverTypesLock.AcquireReaderLock(-1);
					try
					{
						this._receiverType = SoapReceiver._receiverTypes[this.GetTargetType()] as SoapReceiverType;
						if (this._receiverType == null)
						{
							LockCookie lockCookie = SoapReceiver._receiverTypesLock.UpgradeToWriterLock(-1);
							try
							{
								this._receiverType = this.GetSoapReceiverType();
								SoapReceiver._receiverTypes[this.GetTargetType()] = this._receiverType;
							}
							finally
							{
								SoapReceiver._receiverTypesLock.DowngradeFromWriterLock(ref lockCookie);
							}
						}
					}
					finally
					{
						SoapReceiver._receiverTypesLock.ReleaseLock();
					}
				}
				return this._receiverType;
			}
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00019450 File Offset: 0x00018450
		protected virtual void SetActor(SoapEnvelope request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (HttpContext.Current == null)
			{
				if (this.ReceiverType.Actor == null)
				{
					if (request.Context.Addressing.To != null)
					{
						this.Pipeline.Actor = request.Context.Addressing.To.Value;
						return;
					}
				}
				else
				{
					if (this.ReceiverType.IsActorValidationEnabled && request.Context.Addressing.To != null && !request.Context.Addressing.To.Value.Equals(this.ReceiverType.Actor))
					{
						throw new AddressingFault(AddressingFault.DestinationUnreachableMessage, AddressingFault.DestinationUnreachableCode, new Exception(SR.GetString("WSE817", new object[]
						{
							request.Context.Addressing.To.Value,
							this.ReceiverType.Actor
						})));
					}
					this.Pipeline.Actor = this.Actor;
				}
				return;
			}
			HttpRequest request2 = HttpContext.Current.Request;
			if (this.ReceiverType.Actor == null)
			{
				if (this.ReceiverType.IsActorValidationEnabled && request.Context.Addressing.To != null && !request.Context.Addressing.To.Value.Equals(request2.Url))
				{
					throw new AddressingFault(AddressingFault.DestinationUnreachableMessage, AddressingFault.DestinationUnreachableCode, new Exception(SR.GetString("WSE816", new object[]
					{
						request.Context.Addressing.To.Value,
						request2.Url
					})));
				}
				this.Pipeline.Actor = request2.Url;
				return;
			}
			else
			{
				if (this.ReceiverType.IsActorValidationEnabled && request.Context.Addressing.To != null && !request.Context.Addressing.To.Value.Equals(this.ReceiverType.Actor))
				{
					throw new AddressingFault(AddressingFault.DestinationUnreachableMessage, AddressingFault.DestinationUnreachableCode, new Exception(SR.GetString("WSE817", new object[]
					{
						request.Context.Addressing.To.Value,
						this.ReceiverType.Actor
					})));
				}
				this.Pipeline.Actor = this.Actor;
				return;
			}
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x000196E4 File Offset: 0x000186E4
		protected virtual SoapMethodInvoker RouteRequest(SoapEnvelope request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			SoapServerMethod soapServerMethod = request.Context.MessageState.Get<SoapServerMethod>();
			if (soapServerMethod != null)
			{
				object obj = Activator.CreateInstance(soapServerMethod.MethodInfo.DeclaringType);
				return new WebServiceMethodInvoker(obj, new WebServiceReceiverType(soapServerMethod.MethodInfo.DeclaringType), soapServerMethod);
			}
			MethodInfo method = base.GetType().GetMethod("Receive", BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[] { typeof(SoapEnvelope) }, null);
			if (method == null || method.IsStatic)
			{
				throw new AddressingFault(AddressingFault.ActionNotSupportedMessage, AddressingFault.ActionNotSupportedCode);
			}
			return new SoapServiceMethodInvoker(this, method);
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00019788 File Offset: 0x00018788
		private void SendFault(SoapEnvelope request, Exception ex)
		{
			if (request.Fault == null)
			{
				if (request.Context.Addressing.RelatesTo == null || request.Context.Addressing.RelatesTo.RelationshipType != WSAddressing.AttributeValues.Reply)
				{
					if (ex is TargetInvocationException && ex.InnerException != null)
					{
						ex = ex.InnerException;
					}
					SoapEnvelope soapEnvelope = new SoapEnvelope(ex, this.Pipeline.Actor, request.SoapVersion);
					soapEnvelope.Context.Addressing.SetFaultResponseHeaders(request.Context.Addressing);
					if (this.Pipeline.IsIntermediary)
					{
						soapEnvelope.Context.Addressing.GetXml(soapEnvelope);
					}
					soapEnvelope.Context.SessionState = request.Context.SessionState;
					soapEnvelope.Context.OperationState = request.Context.OperationState;
					soapEnvelope.Context.IsRequest = false;
					soapEnvelope.Context.IsOneWay = true;
					try
					{
						if (!this.Pipeline.ProcessOutputMessage(soapEnvelope))
						{
							throw new InvalidOperationException(SR.GetString("WSE2134"));
						}
					}
					catch (Exception ex2)
					{
						EventLog.WriteFailedFaultProcessingEntry(this.Pipeline, request.Context, ex, ex2);
						Exception ex3 = new ApplicationException(SR.GetString("WSE2133"));
						soapEnvelope = new SoapEnvelope(ex3, this.Pipeline.Actor, request.SoapVersion);
						soapEnvelope.Context.Addressing.SetFaultResponseHeaders(request.Context.Addressing);
						soapEnvelope.Context.Addressing.GetXml(soapEnvelope);
					}
					try
					{
						ISoapOutputChannel soapOutputChannel = SoapTransport.StaticGetOutputChannel(soapEnvelope.Context.Addressing.Destination);
						soapOutputChannel.Send(soapEnvelope);
						return;
					}
					catch (Exception ex4)
					{
						EventLog.WriteError(string.Format(CultureInfo.InvariantCulture, "Failure Sending a Fault: {0}", new object[] { ex4.ToString() }));
						return;
					}
				}
				EventLog.WriteError(string.Format(CultureInfo.InvariantCulture, "Failure Processing a Response: {0}", new object[] { ex.ToString() }));
				return;
			}
			EventLog.WriteError(string.Format(CultureInfo.InvariantCulture, "Failure Processing a Fault: {0}", new object[] { ex.ToString() }));
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x000199CC File Offset: 0x000189CC
		private void ThrowMismatchException(SoapProtocolVersion expected)
		{
			throw new SoapException(SR.GetString("WSE912", new object[] { expected }), SoapException.ClientFaultCode);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00019A00 File Offset: 0x00018A00
		private void VerifySoapVersion(SoapEnvelope request)
		{
			WebServiceProtocols enabledProtocols = SysWebServicesConfiguration.EnabledProtocols;
			if ((enabledProtocols & WebServiceProtocols.HttpSoap12) == WebServiceProtocols.Unknown && request.SoapVersion == SoapProtocolVersion.Soap12)
			{
				this.ThrowMismatchException(SoapProtocolVersion.Soap12);
			}
			if ((enabledProtocols & WebServiceProtocols.HttpSoap) == WebServiceProtocols.Unknown && request.SoapVersion == SoapProtocolVersion.Soap11)
			{
				this.ThrowMismatchException(SoapProtocolVersion.Soap11);
			}
		}

		// Token: 0x040004FC RID: 1276
		public const string RequestDescriptionAction = "http://schemas.microsoft.com/wse/2003/06/RequestDescription";

		// Token: 0x040004FD RID: 1277
		private static HybridDictionary _receiverTypes = new HybridDictionary();

		// Token: 0x040004FE RID: 1278
		private static ReaderWriterLock _receiverTypesLock = new ReaderWriterLock();

		// Token: 0x040004FF RID: 1279
		private SoapReceiver.MessageDispatch _dispatchModel;

		// Token: 0x04000500 RID: 1280
		private SoapReceiverType _receiverType;

		// Token: 0x04000501 RID: 1281
		private bool defaultPipeline;

		// Token: 0x020000BF RID: 191
		public enum MessageDispatch
		{
			// Token: 0x04000503 RID: 1283
			Concurrent,
			// Token: 0x04000504 RID: 1284
			Serial
		}
	}
}
