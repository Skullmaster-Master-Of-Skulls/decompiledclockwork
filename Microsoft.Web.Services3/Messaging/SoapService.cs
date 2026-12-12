using System;
using System.Reflection;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Description;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000C3 RID: 195
	public class SoapService : SoapReceiver
	{
		// Token: 0x0600063B RID: 1595 RVA: 0x0001A470 File Offset: 0x00019470
		protected override ServiceDescription GetDescription(Uri location)
		{
			string text = ((location == null) ? string.Empty : GxaUri.RemoveQuery(location).ToString());
			WsdlCreator wsdlCreator = new WsdlCreator();
			return wsdlCreator.GenerateDescription(((SoapServiceType)base.ReceiverType).ActionTable, text, SysWebServicesConfiguration.EnabledProtocols);
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0001A4BB File Offset: 0x000194BB
		internal override SoapReceiverType GetSoapReceiverType()
		{
			return new SoapServiceType(base.GetType());
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001A4C8 File Offset: 0x000194C8
		[SoapMethod("http://schemas.microsoft.com/wse/2003/06/RequestDescription")]
		public virtual SoapEnvelope RequestDescription(SoapEnvelope message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			SoapEnvelope soapEnvelope = new SoapEnvelope(message.SoapVersion);
			XmlWriter bodyWriter = soapEnvelope.GetBodyWriter();
			ServiceDescription description = this.GetDescription(message.Context.Addressing.To.Value);
			description.Write(bodyWriter);
			bodyWriter.Close();
			return soapEnvelope;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0001A520 File Offset: 0x00019520
		protected override SoapMethodInvoker RouteRequest(SoapEnvelope request)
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
			string value = request.Context.Addressing.Action.Value;
			if (value == null)
			{
				throw new SoapHeaderException(SR.GetString("WSE012", new object[] { "Action header" }), SoapException.ClientFaultCode);
			}
			MethodInfo methodInfo = ((SoapServiceType)base.ReceiverType).ActionTable[value] as MethodInfo;
			string text = ((SoapServiceType)base.ReceiverType).ResponseActionTable[value] as string;
			if (methodInfo == null || methodInfo.IsStatic)
			{
				throw new AddressingFault(AddressingFault.ActionNotSupportedMessage, AddressingFault.ActionNotSupportedCode);
			}
			return new SoapServiceMethodInvoker(this, methodInfo)
			{
				ResponseAction = text
			};
		}
	}
}
