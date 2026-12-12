using System;
using System.Configuration;
using System.Globalization;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000227 RID: 551
	public class DerivedKeyTokenManager : SecurityTokenManager
	{
		// Token: 0x06000FF8 RID: 4088 RVA: 0x00045F22 File Offset: 0x00044F22
		public DerivedKeyTokenManager()
		{
			this._generationLimit = 64;
			this._offsetLimit = 1024;
			this._signatureKeyLength = 192;
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x00045F60 File Offset: 0x00044F60
		public DerivedKeyTokenManager(XmlNodeList configData)
		{
			if (configData != null)
			{
				foreach (object obj in configData)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						string localName;
						if ((localName = xmlElement.LocalName) != null)
						{
							if (!(localName == "signatureKeyLength"))
							{
								if (!(localName == "keyAlgorithm"))
								{
									if (!(localName == "generationLimit"))
									{
										if (localName == "offsetLimit")
										{
											if (this._offsetLimit != -1)
											{
												throw new ConfigurationErrorsException(SR.GetString("WSE001", new object[]
												{
													xmlElement.ParentNode.LocalName,
													xmlElement.LocalName
												}), xmlElement);
											}
											string attribute = xmlElement.GetAttribute("value");
											if (attribute == null || attribute.Length == 0)
											{
												throw new ConfigurationErrorsException(SR.GetString(SR.GetString("WSE022", new object[] { xmlElement.LocalName, "value" }), new object[] { xmlElement }));
											}
											this._offsetLimit = Convert.ToInt32(attribute, CultureInfo.CurrentCulture);
											if (this._offsetLimit <= 0)
											{
												throw new ConfigurationErrorsException(SR.GetString("WSE033", new object[] { xmlElement.LocalName, this._offsetLimit }), xmlElement);
											}
										}
									}
									else
									{
										if (this._generationLimit != -1)
										{
											throw new ConfigurationErrorsException(SR.GetString("WSE001", new object[]
											{
												xmlElement.ParentNode.LocalName,
												xmlElement.LocalName
											}), xmlElement);
										}
										string attribute2 = xmlElement.GetAttribute("value");
										if (attribute2 == null || attribute2.Length == 0)
										{
											throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[] { xmlElement.LocalName, "value" }), xmlElement);
										}
										this._generationLimit = Convert.ToInt32(attribute2, CultureInfo.CurrentCulture);
										if (this._generationLimit <= 0)
										{
											throw new ConfigurationErrorsException(SR.GetString("WSE033", new object[] { xmlElement.LocalName, this._generationLimit }), xmlElement);
										}
									}
								}
								else
								{
									string attribute3 = xmlElement.GetAttribute("name");
									if (attribute3 == null || attribute3.Length == 0)
									{
										throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[] { xmlElement.LocalName, "name" }), xmlElement);
									}
									this.DefaultKeyAlgorithm = xmlElement.GetAttribute("name");
								}
							}
							else
							{
								string attribute4 = xmlElement.GetAttribute("value");
								if (attribute4 != null)
								{
									this._signatureKeyLength = Convert.ToInt32(attribute4, CultureInfo.CurrentCulture);
									if (this._signatureKeyLength <= 0 || this._signatureKeyLength % 8 != 0)
									{
										throw new ConfigurationErrorsException(SR.GetString("WSE017", new object[] { xmlElement.LocalName, "value" }), xmlElement);
									}
								}
							}
						}
					}
				}
			}
			if (this._generationLimit == -1)
			{
				this._generationLimit = 64;
			}
			if (this._offsetLimit == -1)
			{
				this._offsetLimit = 1024;
			}
			if (this._signatureKeyLength == -1)
			{
				this._signatureKeyLength = 192;
			}
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x00046308 File Offset: 0x00045308
		public override void CacheSecurityToken(SecurityToken token)
		{
			DerivedKeyToken derivedKeyToken = token as DerivedKeyToken;
			if (derivedKeyToken != null)
			{
				SecurityTokenManager.Cache(derivedKeyToken.Root);
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x0004632A File Offset: 0x0004532A
		public virtual int GenerationLimit
		{
			get
			{
				return this._generationLimit;
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000FFC RID: 4092 RVA: 0x00046332 File Offset: 0x00045332
		public virtual int OffsetLimit
		{
			get
			{
				return this._offsetLimit;
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000FFD RID: 4093 RVA: 0x0004633A File Offset: 0x0004533A
		public int SignatureKeyLength
		{
			get
			{
				return this._signatureKeyLength;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x00046342 File Offset: 0x00045342
		public override string TokenType
		{
			get
			{
				return "http://schemas.xmlsoap.org/ws/2005/02/sc/dk";
			}
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x00046349 File Offset: 0x00045349
		public override SecurityToken LoadTokenFromXml(XmlElement element)
		{
			SoapContext soapContext = SoapContext.Current;
			return new DerivedKeyToken(element);
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x00046358 File Offset: 0x00045358
		public override SecurityToken LoadTokenFromKeyInfo(KeyInfo keyInfo)
		{
			if (keyInfo == null)
			{
				throw new ArgumentNullException("keyInfo");
			}
			if (SoapContext.Current == null)
			{
				return null;
			}
			DerivedKeyToken derivedKeyToken = null;
			foreach (object obj in keyInfo)
			{
				KeyInfoClause keyInfoClause = (KeyInfoClause)obj;
				if (keyInfoClause is SecurityTokenReference)
				{
					SecurityTokenReference securityTokenReference = keyInfoClause as SecurityTokenReference;
					if (securityTokenReference.Reference != null)
					{
						string reference = securityTokenReference.Reference;
						foreach (object obj2 in SoapContext.Current.Security.Tokens)
						{
							SecurityToken securityToken = (SecurityToken)obj2;
							if (securityToken is DerivedKeyToken && ((DerivedKeyToken)securityToken).Properties != null && ((DerivedKeyToken)securityToken).Properties.Name == reference)
							{
								derivedKeyToken = securityToken as DerivedKeyToken;
							}
						}
					}
				}
				if (derivedKeyToken != null)
				{
					break;
				}
			}
			return derivedKeyToken;
		}

		// Token: 0x04000955 RID: 2389
		public const int DefaultGenerationLimit = 64;

		// Token: 0x04000956 RID: 2390
		public const int DefaultOffsetLimit = 1024;

		// Token: 0x04000957 RID: 2391
		public const int DefaultSignatureKeyLength = 192;

		// Token: 0x04000958 RID: 2392
		private int _generationLimit = -1;

		// Token: 0x04000959 RID: 2393
		private int _offsetLimit = -1;

		// Token: 0x0400095A RID: 2394
		private int _signatureKeyLength = -1;
	}
}
