using System;
using System.Globalization;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200018E RID: 398
	[XmlRoot(Namespace = "http://schemas.xmlsoap.org/ws/2005/02/trust", ElementName = "RequestSecurityToken")]
	public class RequestSecurityToken : SecurityTokenMessage
	{
		// Token: 0x06000C94 RID: 3220 RVA: 0x00037614 File Offset: 0x00036614
		public RequestSecurityToken(SecurityToken cancelTarget)
		{
			if (cancelTarget == null)
			{
				throw new ArgumentNullException("cancelTarget");
			}
			this._requestTypeUri = "http://schemas.xmlsoap.org/ws/2005/02/trust/Cancel";
			this._cancelTarget = cancelTarget;
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x0003763C File Offset: 0x0003663C
		public RequestSecurityToken(string tokenType)
			: this(tokenType, null)
		{
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00037646 File Offset: 0x00036646
		public RequestSecurityToken(string tokenType, AppliesTo appliesTo)
		{
			this._requestTypeUri = "http://schemas.xmlsoap.org/ws/2005/02/trust/Issue";
			base.TokenType = tokenType;
			base.AppliesTo = appliesTo;
			base.LifeTime = new LifeTime((long)WebServicesConfiguration.TokenIssuerConfiguration.TtlInSeconds);
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x0003767D File Offset: 0x0003667D
		public RequestSecurityToken(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x0003768C File Offset: 0x0003668C
		public SecurityToken CancelTarget
		{
			get
			{
				return this._cancelTarget;
			}
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x00037694 File Offset: 0x00036694
		private void CheckValid()
		{
			if (this._requestTypeUri == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new Exception(SR.GetString("WSE718")));
			}
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x000376C0 File Offset: 0x000366C0
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wst", "RequestSecurityToken", "http://schemas.xmlsoap.org/ws/2005/02/trust");
			if (base.TokenType != null && base.TokenType.Length > 0)
			{
				XmlElement xmlElement2 = document.CreateElement("wst", "TokenType", "http://schemas.xmlsoap.org/ws/2005/02/trust");
				xmlElement2.InnerText = Convert.ToString(base.TokenType, CultureInfo.InvariantCulture);
				xmlElement.AppendChild(xmlElement2);
			}
			XmlElement xmlElement3 = document.CreateElement("wst", "RequestType", "http://schemas.xmlsoap.org/ws/2005/02/trust");
			xmlElement3.InnerText = this._requestTypeUri;
			xmlElement.AppendChild(xmlElement3);
			if (base.Entropy != null)
			{
				xmlElement.AppendChild(base.Entropy.GetXml(document));
			}
			if (base.AppliesTo != null)
			{
				xmlElement.AppendChild(base.AppliesTo.GetXml(document));
			}
			if (base.LifeTime != null)
			{
				xmlElement.AppendChild(base.LifeTime.GetXml(document));
			}
			if (base.Context != null)
			{
				xmlElement.SetAttribute("Context", "http://schemas.xmlsoap.org/ws/2005/02/trust", base.Context.ToString());
			}
			if (this._cancelTarget != null)
			{
				SecurityTokenReference tokenReference = Utility.GetTokenReference(document, this._cancelTarget);
				if (tokenReference == null)
				{
					throw new InvalidOperationException("The token doesn't contain an unattached reference");
				}
				XmlElement xmlElement4 = document.CreateElement("wst", "CancelTarget", "http://schemas.xmlsoap.org/ws/2005/02/trust");
				xmlElement4.AppendChild(tokenReference.GetXml(document));
				xmlElement.AppendChild(xmlElement4);
			}
			this.GetXmlAttributes(document, xmlElement);
			this.GetXmlElements(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00037844 File Offset: 0x00036844
		private SecurityToken DeserializeToken(XmlElement tokenElement)
		{
			SecurityToken securityToken = null;
			if (tokenElement.LocalName == "SecurityTokenReference" && tokenElement.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")
			{
				SecurityTokenReference securityTokenReference = new SecurityTokenReference(tokenElement);
				if (securityTokenReference != null)
				{
					SoapEnvelope soapEnvelope = tokenElement.OwnerDocument as SoapEnvelope;
					if (soapEnvelope != null)
					{
						securityToken = securityTokenReference.Resolve(soapEnvelope.Context);
					}
					else
					{
						securityToken = securityTokenReference.Resolve();
					}
				}
			}
			if (securityToken == null)
			{
				securityToken = SecurityTokenManager.GetTokenFromXml(tokenElement);
			}
			return securityToken;
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x000378B4 File Offset: 0x000368B4
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "RequestSecurityToken" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2005/02/trust")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "RequestSecurityToken", element.LocalName, element.NamespaceURI }));
			}
			base.TokenType = null;
			base.AppliesTo = null;
			this._requestTypeUri = null;
			base.Entropy = null;
			base.Context = null;
			base.LifeTime = null;
			this._cancelTarget = null;
			try
			{
				base.AnyAttributes.Clear();
				for (int i = 0; i < element.Attributes.Count; i++)
				{
					if (element.Attributes[i].LocalName == "Context" && element.Attributes[i].NamespaceURI == "http://schemas.xmlsoap.org/ws/2005/02/trust")
					{
						if (base.Context != null)
						{
							throw new FormatException(SR.GetString("WSE702"));
						}
						base.Context = new Uri(element.Attributes[i].InnerText);
					}
					else
					{
						base.AnyAttributes.Add(element.Attributes[i]);
					}
				}
				base.AnyElements.Clear();
				if (element.HasChildNodes)
				{
					foreach (object obj in element.ChildNodes)
					{
						XmlNode xmlNode = (XmlNode)obj;
						XmlElement xmlElement = xmlNode as XmlElement;
						if (xmlElement != null)
						{
							string namespaceURI;
							if ((namespaceURI = xmlElement.NamespaceURI) != null)
							{
								if (namespaceURI == "http://schemas.xmlsoap.org/ws/2005/02/trust")
								{
									string localName;
									if ((localName = xmlElement.LocalName) != null)
									{
										if (!(localName == "TokenType"))
										{
											if (!(localName == "RequestType"))
											{
												if (!(localName == "Entropy"))
												{
													if (!(localName == "Lifetime"))
													{
														if (localName == "CancelTarget")
														{
															if (this.CancelTarget != null)
															{
																throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityToken", "CancelTarget" }));
															}
															if (xmlElement.ChildNodes.Count != 1)
															{
																throw new FormatException(SR.GetString("WSE703"));
															}
															XmlElement xmlElement2 = xmlElement.ChildNodes[0] as XmlElement;
															if (xmlElement2 != null)
															{
																this._cancelTarget = this.DeserializeToken(xmlElement2);
															}
															if (this._cancelTarget == null)
															{
																base.AnyElements.Add(xmlElement);
																continue;
															}
															continue;
														}
													}
													else
													{
														if (base.LifeTime != null)
														{
															throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityToken", "Lifetime" }));
														}
														base.LifeTime = new LifeTime(xmlElement);
														continue;
													}
												}
												else
												{
													if (base.Entropy != null)
													{
														throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityToken", "Entropy" }));
													}
													base.Entropy = new Entropy(xmlElement);
													continue;
												}
											}
											else
											{
												if (this._requestTypeUri != null && this._requestTypeUri.Length > 0)
												{
													throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityToken", "RequestType" }));
												}
												this._requestTypeUri = Utility.GetNodeText(xmlElement, true);
												continue;
											}
										}
										else
										{
											if (base.TokenType != null && base.TokenType.Length > 0)
											{
												throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityToken", "TokenType" }));
											}
											base.TokenType = Utility.GetNodeText(xmlElement, true);
											continue;
										}
									}
									base.AnyElements.Add(xmlElement);
									continue;
								}
								if (namespaceURI == "http://schemas.xmlsoap.org/ws/2004/09/policy")
								{
									string localName2;
									if ((localName2 = xmlElement.LocalName) == null || !(localName2 == "AppliesTo"))
									{
										base.AnyElements.Add(xmlElement);
										continue;
									}
									if (base.AppliesTo != null)
									{
										throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityToken", "AppliesTo" }));
									}
									base.AppliesTo = new AppliesTo(xmlElement);
									continue;
								}
							}
							base.AnyElements.Add(xmlElement);
						}
					}
				}
			}
			catch (SoapException)
			{
				throw;
			}
			catch (Exception ex)
			{
				throw new TrustFormatException(SR.GetString("WSE717"), ex);
			}
			this.CheckValid();
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x00037DC0 File Offset: 0x00036DC0
		// (set) Token: 0x06000C9E RID: 3230 RVA: 0x00037DC8 File Offset: 0x00036DC8
		public virtual string RequestTypeUri
		{
			get
			{
				return this._requestTypeUri;
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					throw new ArgumentNullException("RequestTypeUri");
				}
				this._requestTypeUri = value;
			}
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x00037DE8 File Offset: 0x00036DE8
		private XmlElement SerializeToken(SecurityToken token, XmlDocument document)
		{
			SoapEnvelope soapEnvelope = document as SoapEnvelope;
			XmlElement xmlElement;
			if (soapEnvelope != null && soapEnvelope.Context.Security.Tokens.Contains(token))
			{
				SecurityTokenReference securityTokenReference = new SecurityTokenReference(token);
				xmlElement = securityTokenReference.GetXml(document);
			}
			else
			{
				xmlElement = token.GetXml(document);
			}
			return xmlElement;
		}

		// Token: 0x0400079F RID: 1951
		private string _requestTypeUri;

		// Token: 0x040007A0 RID: 1952
		private SecurityToken _cancelTarget;
	}
}
