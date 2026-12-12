using System;
using System.Reflection;
using System.Web;
using System.Web.Services.Configuration;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000D4 RID: 212
	public class WebServiceReceiver : SoapReceiver
	{
		// Token: 0x060006C8 RID: 1736 RVA: 0x0001DE69 File Offset: 0x0001CE69
		public WebServiceReceiver(object target)
			: this(WebServiceReceiver.GetTargetType(target))
		{
			this._target = target;
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0001DE7E File Offset: 0x0001CE7E
		private static Type GetTargetType(object target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return target.GetType();
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0001DE94 File Offset: 0x0001CE94
		public WebServiceReceiver(Type type)
			: base(type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this._type = type;
			this._versionsSupported = SysWebServicesConfiguration.EnabledProtocols;
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0001DEC8 File Offset: 0x0001CEC8
		protected override ServiceDescription GetDescription(Uri location)
		{
			ServiceDescriptionReflector serviceDescriptionReflector = new ServiceDescriptionReflector();
			serviceDescriptionReflector.Reflect(this._type, location.AbsoluteUri);
			ServiceDescription serviceDescription = serviceDescriptionReflector.ServiceDescriptions[0];
			foreach (object obj in serviceDescription.Bindings)
			{
				Binding binding = (Binding)obj;
				foreach (object obj2 in binding.Extensions)
				{
					ServiceDescriptionFormatExtension serviceDescriptionFormatExtension = (ServiceDescriptionFormatExtension)obj2;
					if (serviceDescriptionFormatExtension is SoapBinding)
					{
						SoapBinding soapBinding = serviceDescriptionFormatExtension as SoapBinding;
						soapBinding.Transport = Utility.GetTransportUri(location);
					}
				}
			}
			foreach (object obj3 in serviceDescriptionReflector.Schemas)
			{
				XmlSchema xmlSchema = (XmlSchema)obj3;
				if (XmlSchemas.IsDataSet(xmlSchema) && !serviceDescription.Types.Schemas.Contains(xmlSchema))
				{
					serviceDescription.Types.Schemas.Add(xmlSchema);
				}
			}
			return serviceDescription;
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0001E028 File Offset: 0x0001D028
		protected XmlQualifiedName GetRequestElement(SoapEnvelope request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			XmlQualifiedName xmlQualifiedName;
			if (request.Body.ChildNodes.Count == 0)
			{
				xmlQualifiedName = XmlQualifiedName.Empty;
			}
			else
			{
				xmlQualifiedName = new XmlQualifiedName(request.Body.ChildNodes[0].LocalName, request.Body.ChildNodes[0].NamespaceURI);
			}
			return xmlQualifiedName;
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0001E090 File Offset: 0x0001D090
		protected virtual object GetServerInstance()
		{
			if (this._target != null)
			{
				return this._target;
			}
			return Activator.CreateInstance(base.ReceiverType.ReceiverType);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0001E0B1 File Offset: 0x0001D0B1
		internal override SoapReceiverType GetSoapReceiverType()
		{
			return new WebServiceReceiverType(this._type);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0001E0BE File Offset: 0x0001D0BE
		protected override Type GetTargetType()
		{
			return this._type;
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0001E0C6 File Offset: 0x0001D0C6
		private bool IsSupported(WebServiceProtocols protocol)
		{
			return (this._versionsSupported & protocol) == protocol;
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0001E0D3 File Offset: 0x0001D0D3
		protected override void ProcessMessageHeaders(SoapEnvelope message)
		{
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0001E0D5 File Offset: 0x0001D0D5
		protected ServiceDescription RequestDescription()
		{
			return this.GetDescription(RequestSoapContext.Current.Addressing.To.Value);
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0001E0F4 File Offset: 0x0001D0F4
		protected override SoapMethodInvoker RouteRequest(SoapEnvelope request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (request.Context.Addressing.Action.Value == "http://schemas.microsoft.com/wse/2003/06/RequestDescription")
			{
				MethodInfo method = base.GetType().GetMethod("RequestDescription", BindingFlags.Instance | BindingFlags.NonPublic);
				return new SoapServiceMethodInvoker(this, method);
			}
			SoapServerMethod soapServerMethod = request.Context.MessageState.Get<SoapServerMethod>();
			if (soapServerMethod != null)
			{
				object obj = Activator.CreateInstance(soapServerMethod.MethodInfo.DeclaringType);
				return new WebServiceMethodInvoker(obj, new WebServiceReceiverType(soapServerMethod.MethodInfo.DeclaringType), soapServerMethod);
			}
			SoapServerMethod soapServerMethod2;
			if (request.CurrentSoap.SoapVersion == SoapProtocolVersion.Soap11)
			{
				soapServerMethod2 = this.RouteSoap11Request(request);
			}
			else
			{
				soapServerMethod2 = this.RouteSoap12Request(request);
			}
			if (soapServerMethod2 == null)
			{
				throw new AddressingFault(AddressingFault.ActionNotSupportedMessage, AddressingFault.ActionNotSupportedCode);
			}
			return new WebServiceMethodInvoker(this.GetServerInstance(), base.ReceiverType, soapServerMethod2);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0001E1D4 File Offset: 0x0001D1D4
		protected virtual SoapServerMethod RouteSoap11Request(SoapEnvelope request)
		{
			string text = request.Context.Addressing.Action.Value;
			if (text == null)
			{
				return null;
			}
			object obj;
			if (this.ServerType.ServiceRoutingOnSoapAction)
			{
				if (text.StartsWith("\"", StringComparison.Ordinal) && text.EndsWith("\"", StringComparison.Ordinal))
				{
					text = text.Substring(1, text.Length - 2);
				}
				obj = HttpUtility.UrlDecode(text);
			}
			else
			{
				obj = this.GetRequestElement(request);
			}
			return this.ServerType.GetMethod(obj);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0001E254 File Offset: 0x0001D254
		protected virtual SoapServerMethod RouteSoap12Request(SoapEnvelope request)
		{
			string text = request.Context.Addressing.Action.Value;
			if (text == null)
			{
				return null;
			}
			if (text.StartsWith("\"", StringComparison.Ordinal) && text.EndsWith("\"", StringComparison.Ordinal))
			{
				text = text.Substring(1, text.Length - 2);
			}
			object obj = HttpUtility.UrlDecode(text);
			return this.ServerType.GetMethod(obj);
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x0001E2BB File Offset: 0x0001D2BB
		private SoapServerType ServerType
		{
			get
			{
				return ((WebServiceReceiverType)base.ReceiverType).SoapServerType;
			}
		}

		// Token: 0x04000566 RID: 1382
		private object _target;

		// Token: 0x04000567 RID: 1383
		private Type _type;

		// Token: 0x04000568 RID: 1384
		private WebServiceProtocols _versionsSupported = WebServiceProtocols.AnyHttpSoap;
	}
}
