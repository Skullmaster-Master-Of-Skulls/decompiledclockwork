using System;
using System.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200019F RID: 415
	internal class SecurityInputFilter : SoapInputFilter
	{
		// Token: 0x06000D26 RID: 3366 RVA: 0x0003B524 File Offset: 0x0003A524
		public override void ProcessMessage(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			if (envelope.Header == null)
			{
				return;
			}
			Security security = envelope.Context.Security;
			RequestSecurity requestSecurity = envelope.Context.OperationState.Get<RequestSecurity>();
			if (requestSecurity != null)
			{
				security.RequestSecurity = requestSecurity.Security;
			}
			else
			{
				envelope.Context.OperationState.Set<RequestSecurity>(new RequestSecurity(security));
			}
			XmlElement xmlElement = null;
			for (int i = 0; i < envelope.Header.ChildNodes.Count; i++)
			{
				XmlElement xmlElement2 = envelope.Header.ChildNodes[i] as XmlElement;
				if (xmlElement2 != null && xmlElement2.LocalName == "Security" && xmlElement2.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd" && this.CanProcessHeader(xmlElement2, envelope.Context))
				{
					if (xmlElement != null)
					{
						throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode);
					}
					xmlElement = xmlElement2;
					try
					{
						envelope.Context.Security.LoadXml(xmlElement);
						envelope.Context.Security.DidUnderstand = true;
					}
					catch (SecurityFormatException ex)
					{
						throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode, ex);
					}
				}
			}
			if (xmlElement != null)
			{
				envelope.Header.RemoveChild(xmlElement);
			}
		}
	}
}
