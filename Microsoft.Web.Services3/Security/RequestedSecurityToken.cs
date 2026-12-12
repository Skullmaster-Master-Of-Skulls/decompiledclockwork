using System;
using System.Xml;
using Microsoft.Web.Services3.Security.Tokens;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200018B RID: 395
	public class RequestedSecurityToken : IXmlElement
	{
		// Token: 0x06000C7B RID: 3195 RVA: 0x00037379 File Offset: 0x00036379
		public static implicit operator RequestedSecurityToken(SecurityToken token)
		{
			return new RequestedSecurityToken(token);
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00037381 File Offset: 0x00036381
		public static implicit operator SecurityToken(RequestedSecurityToken requestedSecurityToken)
		{
			if (requestedSecurityToken == null)
			{
				return null;
			}
			return requestedSecurityToken.SecurityToken;
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x0003738E File Offset: 0x0003638E
		public RequestedSecurityToken()
		{
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00037396 File Offset: 0x00036396
		public RequestedSecurityToken(SecurityToken securityToken)
		{
			this._securityToken = securityToken;
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x000373A5 File Offset: 0x000363A5
		public RequestedSecurityToken(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x000373B4 File Offset: 0x000363B4
		private void CheckValid()
		{
			if (this._securityToken == null)
			{
				throw new SecurityFormatException(SR.GetString("WSE715"));
			}
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x000373D0 File Offset: 0x000363D0
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wst", "RequestedSecurityToken", "http://schemas.xmlsoap.org/ws/2005/02/trust");
			if (this._securityToken != null)
			{
				XmlElement xmlElement2;
				if (this._signingToken != null)
				{
					xmlElement2 = document.ImportNode(this._securityToken.GetSignedTokenXml(this._signingToken), true) as XmlElement;
				}
				else
				{
					xmlElement2 = this._securityToken.GetXml(document);
				}
				xmlElement.AppendChild(xmlElement2);
			}
			return xmlElement;
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x0003744C File Offset: 0x0003644C
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "RequestedSecurityToken" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2005/02/trust")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "RequestedSecurityToken", element.LocalName, element.NamespaceURI }));
			}
			if (element.ChildNodes.Count != 1)
			{
				throw new ArgumentException(SR.GetString("WSE2254"));
			}
			if (element.HasChildNodes)
			{
				foreach (object obj in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement != null)
					{
						string localName;
						if ((localName = xmlElement.LocalName) != null && localName == "SecurityTokenReference")
						{
							throw new SecurityFormatException(SR.GetString("WSE716"));
						}
						this._securityToken = SecurityTokenManager.GetTokenFromXml(xmlElement);
					}
				}
			}
			this.CheckValid();
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x00037570 File Offset: 0x00036570
		// (set) Token: 0x06000C84 RID: 3204 RVA: 0x00037578 File Offset: 0x00036578
		public SecurityToken SecurityToken
		{
			get
			{
				return this._securityToken;
			}
			set
			{
				this._securityToken = value;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x00037581 File Offset: 0x00036581
		// (set) Token: 0x06000C86 RID: 3206 RVA: 0x00037589 File Offset: 0x00036589
		public SecurityToken SigningToken
		{
			get
			{
				return this._signingToken;
			}
			set
			{
				this._signingToken = value;
			}
		}

		// Token: 0x04000797 RID: 1943
		private SecurityToken _securityToken;

		// Token: 0x04000798 RID: 1944
		private SecurityToken _signingToken;
	}
}
