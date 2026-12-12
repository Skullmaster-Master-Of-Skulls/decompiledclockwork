using System;
using System.Globalization;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200018F RID: 399
	[XmlRoot(Namespace = "http://schemas.xmlsoap.org/ws/2005/02/trust", ElementName = "RequestSecurityTokenResponse")]
	public class RequestSecurityTokenResponse : SecurityTokenMessage
	{
		// Token: 0x06000CA0 RID: 3232 RVA: 0x00037E33 File Offset: 0x00036E33
		public RequestSecurityTokenResponse()
		{
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x00037E42 File Offset: 0x00036E42
		public RequestSecurityTokenResponse(SecurityToken token)
			: this(token, null)
		{
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x00037E4C File Offset: 0x00036E4C
		public RequestSecurityTokenResponse(SecurityToken token, string address)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			base.TokenType = token.TokenType;
			if (address != null && address.Length > 0)
			{
				base.AppliesTo = new AppliesTo(new Uri(address));
			}
			this._requestedSecurityToken = new RequestedSecurityToken(token);
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00037EA9 File Offset: 0x00036EA9
		public RequestSecurityTokenResponse(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00037EC0 File Offset: 0x00036EC0
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wst", "RequestSecurityTokenResponse", "http://schemas.xmlsoap.org/ws/2005/02/trust");
			if (base.TokenType != null && base.TokenType.Length > 0)
			{
				XmlElement xmlElement2 = document.CreateElement("wst", "TokenType", "http://schemas.xmlsoap.org/ws/2005/02/trust");
				xmlElement2.InnerText = Convert.ToString(base.TokenType, CultureInfo.InvariantCulture);
				xmlElement.AppendChild(xmlElement2);
			}
			if (base.AppliesTo != null)
			{
				xmlElement.AppendChild(base.AppliesTo.GetXml(document));
			}
			if (this._keyType != null && this._keyType.Length > 0)
			{
				XmlElement xmlElement3 = document.CreateElement("wst", "KeyType", "http://schemas.xmlsoap.org/ws/2005/02/trust");
				xmlElement3.InnerText = Convert.ToString(this._keyType, CultureInfo.InvariantCulture);
				xmlElement.AppendChild(xmlElement3);
			}
			if (this._keySize != -1)
			{
				XmlElement xmlElement4 = document.CreateElement("wst", "KeySize", "http://schemas.xmlsoap.org/ws/2005/02/trust");
				xmlElement4.InnerText = this._keySize.ToString(CultureInfo.InvariantCulture);
				xmlElement.AppendChild(xmlElement4);
			}
			if (this._requestedSecurityToken != null)
			{
				xmlElement.AppendChild(this._requestedSecurityToken.GetXml(document));
			}
			if (this._attachedReference != null)
			{
				XmlElement xmlElement5 = document.CreateElement("wst", "RequestedAttachedReference", "http://schemas.xmlsoap.org/ws/2005/02/trust");
				xmlElement5.AppendChild(this._attachedReference.GetXml(document));
				xmlElement.AppendChild(xmlElement5);
			}
			if (this._unattachedReference != null)
			{
				XmlElement xmlElement6 = document.CreateElement("wst", "RequestedUnattachedReference", "http://schemas.xmlsoap.org/ws/2005/02/trust");
				xmlElement6.AppendChild(this._unattachedReference.GetXml(document));
				xmlElement.AppendChild(xmlElement6);
			}
			if (this._requestedProofToken != null)
			{
				xmlElement.AppendChild(this._requestedProofToken.GetXml(document));
			}
			if (base.Entropy != null)
			{
				xmlElement.AppendChild(base.Entropy.GetXml(document));
			}
			if (base.LifeTime != null)
			{
				xmlElement.AppendChild(base.LifeTime.GetXml(document));
			}
			if (base.Context != null)
			{
				xmlElement.SetAttribute("Context", "http://schemas.xmlsoap.org/ws/2005/02/trust", base.Context.ToString());
			}
			if (this.RequestedTokenCancelled)
			{
				xmlElement.AppendChild(document.CreateElement("wst", "RequestedTokenCancelled", "http://schemas.xmlsoap.org/ws/2005/02/trust"));
			}
			this.GetXmlAttributes(document, xmlElement);
			this.GetXmlElements(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x00038120 File Offset: 0x00037120
		// (set) Token: 0x06000CA6 RID: 3238 RVA: 0x00038128 File Offset: 0x00037128
		public string KeyType
		{
			get
			{
				return this._keyType;
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					throw new ArgumentNullException("KeyType");
				}
				this._keyType = value;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x00038147 File Offset: 0x00037147
		// (set) Token: 0x06000CA8 RID: 3240 RVA: 0x0003814F File Offset: 0x0003714F
		public int KeySize
		{
			get
			{
				return this._keySize;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("KeySize");
				}
				this._keySize = value;
			}
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00038168 File Offset: 0x00037168
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "RequestSecurityTokenResponse" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2005/02/trust")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "RequestSecurityTokenResponse", element.LocalName, element.NamespaceURI }), "element");
			}
			this._keySize = -1;
			this._keyType = null;
			this._requestedSecurityToken = null;
			this._attachedReference = null;
			this._unattachedReference = null;
			this._requestedProofToken = null;
			base.TokenType = null;
			base.Entropy = null;
			base.Context = null;
			base.LifeTime = null;
			this._requestedTokenCancelled = false;
			try
			{
				base.AnyAttributes.Clear();
				for (int i = 0; i < element.Attributes.Count; i++)
				{
					if (element.Attributes[i].LocalName == "Context" && element.Attributes[i].NamespaceURI == "http://schemas.xmlsoap.org/ws/2005/02/trust")
					{
						if (base.Context != null)
						{
							throw new FormatException(SR.GetString("WSE701"));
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
					for (int j = 0; j < element.ChildNodes.Count; j++)
					{
						XmlElement xmlElement = element.ChildNodes[j] as XmlElement;
						if (xmlElement != null)
						{
							string namespaceURI;
							if ((namespaceURI = xmlElement.NamespaceURI) != null)
							{
								if (namespaceURI == "http://schemas.xmlsoap.org/ws/2005/02/trust")
								{
									string localName;
									switch (localName = xmlElement.LocalName)
									{
									case "TokenType":
										if (base.TokenType != null && base.TokenType.Length > 0)
										{
											throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityTokenResponse", "TokenType" }));
										}
										base.TokenType = Utility.GetNodeText(xmlElement, true);
										goto IL_0652;
									case "KeyType":
										if (this._keyType != null)
										{
											throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityTokenResponse", "KeyType" }));
										}
										this._keyType = Utility.GetNodeText(xmlElement, true);
										goto IL_0652;
									case "KeySize":
										if (this._keySize != -1)
										{
											throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityTokenResponse", "KeySize" }));
										}
										this._keySize = Convert.ToInt32(Utility.GetNodeText(xmlElement, true), CultureInfo.InvariantCulture);
										goto IL_0652;
									case "RequestedSecurityToken":
										if (this._requestedSecurityToken != null)
										{
											throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityTokenResponse", "RequestedSecurityToken" }));
										}
										this._requestedSecurityToken = new RequestedSecurityToken(xmlElement);
										goto IL_0652;
									case "RequestedProofToken":
										if (this._requestedProofToken != null)
										{
											throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityTokenResponse", "RequestedProofToken" }));
										}
										this._requestedProofToken = new RequestedProofToken(xmlElement);
										goto IL_0652;
									case "Entropy":
										if (base.Entropy != null)
										{
											throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityTokenResponse", "Entropy" }));
										}
										base.Entropy = new Entropy(xmlElement);
										goto IL_0652;
									case "Lifetime":
										if (base.LifeTime != null)
										{
											throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityTokenResponse", "Lifetime" }));
										}
										base.LifeTime = new LifeTime(xmlElement);
										goto IL_0652;
									case "RequestedAttachedReference":
										if (this.RequestedAttachedReference != null)
										{
											throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityTokenResponse", "RequestedAttachedReference" }));
										}
										if (xmlElement.ChildNodes.Count > 0)
										{
											this.RequestedAttachedReference = new SecurityTokenReference(xmlElement.ChildNodes[0] as XmlElement);
											goto IL_0652;
										}
										goto IL_0652;
									case "RequestedUnattachedReference":
										if (this.RequestedUnattachedReference != null)
										{
											throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityTokenResponse", "RequestedUnattachedReference" }));
										}
										if (xmlElement.ChildNodes.Count > 0)
										{
											this.RequestedUnattachedReference = new SecurityTokenReference(xmlElement.ChildNodes[0] as XmlElement);
											goto IL_0652;
										}
										goto IL_0652;
									case "RequestedTokenCancelled":
										if (this.RequestedTokenCancelled)
										{
											throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityTokenResponse", "RequestedTokenCancelled" }));
										}
										this.RequestedTokenCancelled = true;
										goto IL_0652;
									}
									base.AnyElements.Add(xmlElement);
									goto IL_0652;
								}
								if (namespaceURI == "http://schemas.xmlsoap.org/ws/2004/09/policy")
								{
									string localName2;
									if ((localName2 = xmlElement.LocalName) == null || !(localName2 == "AppliesTo"))
									{
										base.AnyElements.Add(xmlElement);
										goto IL_0652;
									}
									if (base.AppliesTo != null)
									{
										throw new TrustFormatException(SR.GetString("WSE001", new object[] { "RequestSecurityTokenResponse", "AppliesTo" }));
									}
									base.AppliesTo = new AppliesTo(xmlElement);
									goto IL_0652;
								}
							}
							base.AnyElements.Add(xmlElement);
						}
						IL_0652:;
					}
				}
			}
			catch (SoapException)
			{
				throw;
			}
			catch (Exception ex)
			{
				throw new TrustFormatException(SR.GetString("WSE719"), ex);
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x00038828 File Offset: 0x00037828
		// (set) Token: 0x06000CAB RID: 3243 RVA: 0x00038830 File Offset: 0x00037830
		public SecurityTokenReference RequestedAttachedReference
		{
			get
			{
				return this._attachedReference;
			}
			set
			{
				this._attachedReference = value;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x00038839 File Offset: 0x00037839
		// (set) Token: 0x06000CAD RID: 3245 RVA: 0x00038841 File Offset: 0x00037841
		public RequestedSecurityToken RequestedSecurityToken
		{
			get
			{
				return this._requestedSecurityToken;
			}
			set
			{
				this._requestedSecurityToken = value;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000CAE RID: 3246 RVA: 0x0003884A File Offset: 0x0003784A
		// (set) Token: 0x06000CAF RID: 3247 RVA: 0x00038852 File Offset: 0x00037852
		public RequestedProofToken RequestedProofToken
		{
			get
			{
				return this._requestedProofToken;
			}
			set
			{
				this._requestedProofToken = value;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x0003885B File Offset: 0x0003785B
		// (set) Token: 0x06000CB1 RID: 3249 RVA: 0x00038863 File Offset: 0x00037863
		public SecurityTokenReference RequestedUnattachedReference
		{
			get
			{
				return this._unattachedReference;
			}
			set
			{
				this._unattachedReference = value;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x0003886C File Offset: 0x0003786C
		// (set) Token: 0x06000CB3 RID: 3251 RVA: 0x00038874 File Offset: 0x00037874
		public bool RequestedTokenCancelled
		{
			get
			{
				return this._requestedTokenCancelled;
			}
			set
			{
				this._requestedTokenCancelled = value;
			}
		}

		// Token: 0x040007A1 RID: 1953
		private int _keySize = -1;

		// Token: 0x040007A2 RID: 1954
		private string _keyType;

		// Token: 0x040007A3 RID: 1955
		private RequestedSecurityToken _requestedSecurityToken;

		// Token: 0x040007A4 RID: 1956
		private RequestedProofToken _requestedProofToken;

		// Token: 0x040007A5 RID: 1957
		private SecurityTokenReference _attachedReference;

		// Token: 0x040007A6 RID: 1958
		private SecurityTokenReference _unattachedReference;

		// Token: 0x040007A7 RID: 1959
		private bool _requestedTokenCancelled;
	}
}
