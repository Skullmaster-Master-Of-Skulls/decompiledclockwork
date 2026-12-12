using System;
using System.Reflection;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000C2 RID: 194
	public sealed class SoapServiceMethodInvoker : SoapMethodInvoker
	{
		// Token: 0x06000635 RID: 1589 RVA: 0x00019FE8 File Offset: 0x00018FE8
		public SoapServiceMethodInvoker(SoapReceiver service, MethodInfo method)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			this._service = service;
			this._method = method;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001A01C File Offset: 0x0001901C
		public override SoapEnvelope Invoke(SoapEnvelope message)
		{
			ParameterInfo[] parameters = this._method.GetParameters();
			if (parameters.Length > 1)
			{
				throw new ApplicationException(SR.GetString("WSE819", new object[] { this._method.Name }));
			}
			SoapEnvelope soapEnvelope = null;
			RequestSoapContext.Current = message.Context;
			if (!this.OneWay && this._method.ReturnType != typeof(SoapEnvelope))
			{
				soapEnvelope = new SoapEnvelope(message.SoapVersion);
				soapEnvelope.Encoding = message.Encoding;
				soapEnvelope.Context.SessionState = message.Context.SessionState;
				soapEnvelope.Context.OperationState = message.Context.OperationState;
				if (soapEnvelope.Context.Actor == SoapContext.FallbackActor)
				{
					soapEnvelope.Context.SetActor(message.Context.Actor);
				}
				soapEnvelope.Context.Addressing.SetResponseHeaders(message.Context.Addressing);
				if (this.ResponseAction != null)
				{
					soapEnvelope.Context.Addressing.Action = this.ResponseAction;
				}
				ResponseSoapContext.Current = soapEnvelope.Context;
			}
			object obj;
			if (parameters == null || parameters.Length == 0)
			{
				obj = this._method.Invoke(this._service, null);
			}
			else if (parameters[0].ParameterType == typeof(SoapEnvelope))
			{
				obj = this._method.Invoke(this._service, new object[] { message });
			}
			else if (((SoapServiceType)this._service.ReceiverType).TargetNamespace == null)
			{
				obj = this._method.Invoke(this._service, new object[] { message.GetBodyObject(parameters[0].ParameterType) });
			}
			else
			{
				obj = this._method.Invoke(this._service, new object[] { message.GetBodyObject(parameters[0].ParameterType, ((SoapServiceType)this._service.ReceiverType).TargetNamespace) });
			}
			if (!this.OneWay)
			{
				if (obj is SoapEnvelope)
				{
					soapEnvelope = obj as SoapEnvelope;
					if (message == soapEnvelope || message.Context == soapEnvelope.Context)
					{
						throw new ApplicationException(SR.GetString("WSE845"));
					}
					soapEnvelope.Context.SessionState = message.Context.SessionState;
					soapEnvelope.Context.OperationState = message.Context.OperationState;
					if (soapEnvelope.SoapVersion == SoapProtocolVersion.Default)
					{
						if (message.SoapVersion == SoapProtocolVersion.Soap12)
						{
							MessageOptimizationState messageOptimizationState = soapEnvelope.Context.OperationState.Get<MessageOptimizationState>();
							bool flag = messageOptimizationState != null && messageOptimizationState.ShouldOptimize;
							if (flag)
							{
								throw new InvalidOperationException(SR.GetString("WSE1620"));
							}
							soapEnvelope.SetSoapVersion(message.SoapVersion);
						}
					}
					else if (message.SoapVersion != SoapProtocolVersion.Default && soapEnvelope.SoapVersion != message.SoapVersion)
					{
						throw new ApplicationException(SR.GetString("WSE837", new object[] { message.SoapVersion, soapEnvelope.SoapVersion }));
					}
					soapEnvelope.Context.Addressing.SetResponseHeaders(message.Context.Addressing);
					if (soapEnvelope.Context.Addressing.Action == null && this.ResponseAction != null)
					{
						soapEnvelope.Context.Addressing.Action = this.ResponseAction;
					}
				}
				else
				{
					soapEnvelope = ResponseSoapContext.Current.Envelope;
					if (obj != null)
					{
						if (!(this._service.ReceiverType is SoapServiceType))
						{
							if (obj is ServiceDescription)
							{
								ServiceDescription serviceDescription = obj as ServiceDescription;
								XmlWriter bodyWriter = soapEnvelope.GetBodyWriter();
								serviceDescription.Write(bodyWriter);
								bodyWriter.Close();
							}
							else
							{
								soapEnvelope.SetBodyObject(obj);
							}
						}
						else if (((SoapServiceType)this._service.ReceiverType).TargetNamespace == null)
						{
							soapEnvelope.SetBodyObject(obj);
						}
						else
						{
							soapEnvelope.SetBodyObject(obj, ((SoapServiceType)this._service.ReceiverType).TargetNamespace);
						}
					}
				}
			}
			return soapEnvelope;
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0001A438 File Offset: 0x00019438
		public override bool OneWay
		{
			get
			{
				return this._method.ReturnType == typeof(void);
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0001A454 File Offset: 0x00019454
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x0001A45C File Offset: 0x0001945C
		public string ResponseAction
		{
			get
			{
				return this._responseAction;
			}
			set
			{
				this._responseAction = value;
			}
		}

		// Token: 0x0400050B RID: 1291
		private SoapReceiver _service;

		// Token: 0x0400050C RID: 1292
		private MethodInfo _method;

		// Token: 0x0400050D RID: 1293
		private string _responseAction;
	}
}
