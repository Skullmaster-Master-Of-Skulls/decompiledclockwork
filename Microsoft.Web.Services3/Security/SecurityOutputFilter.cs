using System;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001A0 RID: 416
	internal class SecurityOutputFilter : SoapOutputFilter
	{
		// Token: 0x06000D28 RID: 3368 RVA: 0x0003B67C File Offset: 0x0003A67C
		public override void ProcessMessage(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			Security security = envelope.Context.Security;
			foreach (object obj in security.Elements)
			{
				ISecurityElement securityElement = (ISecurityElement)obj;
				if (securityElement is MessageSignature)
				{
					MessageSignature messageSignature = securityElement as MessageSignature;
					SecurityToken signingToken = messageSignature.SigningToken;
					if (signingToken != null)
					{
						SecurityTokenManager.Cache(signingToken);
					}
				}
			}
			RequestSecurity requestSecurity = envelope.Context.OperationState.Get<RequestSecurity>();
			if (requestSecurity != null)
			{
				security.RequestSecurity = requestSecurity.Security;
			}
			else
			{
				envelope.Context.OperationState.Set<RequestSecurity>(new RequestSecurity(security));
			}
			this.ProcessHeader(security, envelope);
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x0003B754 File Offset: 0x0003A754
		private void ProcessHeader(Security security, SoapEnvelope envelope)
		{
			if (!envelope.Context.IsIntermediary || security.Tokens.Count > 0 || security.Elements.Count > 0)
			{
				base.AddEnvelopeNamespaceDeclaration(envelope, "wsse", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
				base.AddEnvelopeNamespaceDeclaration(envelope, "wsu", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
				if (security.Tokens.Count == 0 && security.Elements.Count == 0)
				{
					security.MustUnderstand = false;
				}
				security.SerializeXml(envelope);
			}
		}
	}
}
