using System;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Security.Cryptography;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001A9 RID: 425
	internal class STSUtility
	{
		// Token: 0x06000DA6 RID: 3494 RVA: 0x0003DBE7 File Offset: 0x0003CBE7
		private STSUtility()
		{
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x0003DBF0 File Offset: 0x0003CBF0
		public static void EnforceUsernameTokenConfidentiality(SoapContext context, SecurityToken encryptingToken)
		{
			foreach (object obj in context.Security.Tokens)
			{
				SecurityToken securityToken = (SecurityToken)obj;
				if (securityToken is UsernameToken)
				{
					UsernameToken usernameToken = securityToken as UsernameToken;
					string text = "#" + usernameToken.Id;
					bool flag = false;
					foreach (object obj2 in context.Security.Elements)
					{
						ISecurityElement securityElement = (ISecurityElement)obj2;
						if (securityElement is EncryptedData)
						{
							EncryptedData encryptedData = securityElement as EncryptedData;
							if (encryptedData.Reference == text)
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						if (encryptingToken == null)
						{
							throw new TrustFault("The request is invalid or malformed", TrustFault.InvalidRequestCode, new Exception(SR.GetString("WSE1301")));
						}
						if (encryptingToken is UsernameToken)
						{
							throw new TrustFault("The request is invalid or malformed", TrustFault.InvalidRequestCode, new Exception(SR.GetString("WSE1300")));
						}
						EncryptedData encryptedData2 = new EncryptedData(encryptingToken, text);
						encryptedData2.Type = "http://www.w3.org/2001/04/xmlenc#Element";
						context.Security.Elements.Add(encryptedData2);
					}
				}
			}
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x0003DD78 File Offset: 0x0003CD78
		internal static IssuedToken RetrieveIssuedToken(RequestSecurityToken request, RequestSecurityTokenResponse response)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (response == null)
			{
				throw new ArgumentNullException("response");
			}
			IssuedToken issuedToken = response.RequestedSecurityToken.SecurityToken as IssuedToken;
			if (issuedToken == null)
			{
				throw new TrustFault("The specified request failed", TrustFault.RequestFailedCode, new Exception("Response does not contain a IssuedToken"));
			}
			if (response.Entropy != null)
			{
				SymmetricKeyAlgorithm symmetricKeyAlgorithm = SecurityTokenManager.CreateTokenKeyAlgorithm("http://schemas.xmlsoap.org/ws/2005/02/sc/sct", typeof(SymmetricKeyAlgorithm)) as SymmetricKeyAlgorithm;
				int num = symmetricKeyAlgorithm.KeySize >> 3;
				issuedToken.KeyBytes = new PSHA1(request.Entropy.KeyBytes, response.Entropy.KeyBytes).GetKeyBytes(0, num);
			}
			else if (response.RequestedProofToken == null && request.Entropy != null)
			{
				issuedToken.KeyBytes = request.Entropy.KeyBytes;
			}
			SecurityTokenManager.Cache(issuedToken);
			return issuedToken;
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0003DE4C File Offset: 0x0003CE4C
		public static void VerifyUsernameTokenConfidentiality(SoapContext context)
		{
			foreach (object obj in context.Security.Tokens)
			{
				SecurityToken securityToken = (SecurityToken)obj;
				UsernameToken usernameToken = securityToken as UsernameToken;
				if (usernameToken != null)
				{
					bool flag = false;
					foreach (object obj2 in context.Security.Elements)
					{
						ISecurityElement securityElement = (ISecurityElement)obj2;
						if (securityElement is EncryptedData)
						{
							EncryptedData encryptedData = securityElement as EncryptedData;
							XmlElement targetElement = encryptedData.TargetElement;
							if (targetElement.LocalName == "UsernameToken" && targetElement.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")
							{
								string attribute = targetElement.GetAttribute("Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
								if (attribute == usernameToken.Id)
								{
									flag = true;
									break;
								}
							}
						}
					}
					if (!flag)
					{
						throw new TrustFault("The request is invalid or malformed", TrustFault.InvalidRequestCode, new Exception(SR.GetString("WSE1301")));
					}
				}
			}
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0003DF94 File Offset: 0x0003CF94
		public static bool CoverImportantParts(SoapEnvelope envelope, Security security, MessageSignature signature)
		{
			SignatureOptions signatureOptions = SignatureOptions.IncludeSoapBody;
			AddressingHeaders addressing = envelope.Context.Addressing;
			if (security.Timestamp == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new Exception("The request message must contain a Timestamp"));
			}
			signatureOptions |= SignatureOptions.IncludeTimestamp;
			if (addressing.Action != null && addressing.Action.TargetElement != null)
			{
				signatureOptions |= SignatureOptions.IncludeAction;
			}
			if (addressing.To != null && addressing.To.TargetElement != null)
			{
				signatureOptions |= SignatureOptions.IncludeTo;
			}
			if (addressing.FaultTo != null && addressing.FaultTo.TargetElement != null)
			{
				signatureOptions |= SignatureOptions.IncludeFaultTo;
			}
			if (addressing.From != null && addressing.From.TargetElement != null)
			{
				signatureOptions |= SignatureOptions.IncludeFrom;
			}
			if (addressing.MessageID != null && addressing.MessageID.TargetElement != null)
			{
				signatureOptions |= SignatureOptions.IncludeMessageId;
			}
			if (addressing.RelatesTo != null && addressing.RelatesTo.TargetElement != null)
			{
				signatureOptions |= SignatureOptions.IncludeRelatesTo;
			}
			if (addressing.ReplyTo != null && addressing.ReplyTo.TargetElement != null)
			{
				signatureOptions |= SignatureOptions.IncludeReplyTo;
			}
			return (signature.SignatureOptions & signatureOptions) == signatureOptions;
		}
	}
}
