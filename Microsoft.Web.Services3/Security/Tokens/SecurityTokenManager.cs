using System;
using System.Collections;
using System.Configuration;
using System.Security.Cryptography.Xml;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000226 RID: 550
	public abstract class SecurityTokenManager : ISecurityTokenManager
	{
		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x000457C9 File Offset: 0x000447C9
		// (set) Token: 0x06000FE4 RID: 4068 RVA: 0x000457D1 File Offset: 0x000447D1
		public virtual string DefaultKeyAlgorithm
		{
			get
			{
				return this._defaultKeyAlgorithm;
			}
			set
			{
				KeyAlgorithm.VerifyValidAlgorithm(value);
				this._defaultKeyAlgorithm = value;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000FE5 RID: 4069
		public abstract string TokenType { get; }

		// Token: 0x06000FE6 RID: 4070 RVA: 0x000457E0 File Offset: 0x000447E0
		public virtual void CacheSecurityToken(SecurityToken token)
		{
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x000457E2 File Offset: 0x000447E2
		public virtual void RemoveSecurityTokenFromCache(SecurityToken token)
		{
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x000457E4 File Offset: 0x000447E4
		public virtual SecurityToken LoadTokenFromKeyInfo(KeyInfo keyInfo)
		{
			return null;
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x000457E7 File Offset: 0x000447E7
		public virtual SecurityToken LoadTokenFromXml(XmlElement element)
		{
			return null;
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x000457EA File Offset: 0x000447EA
		public virtual void VerifyToken(SecurityToken token)
		{
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x000457EC File Offset: 0x000447EC
		protected SecurityTokenManager()
		{
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x000457FF File Offset: 0x000447FF
		protected SecurityTokenManager(XmlNodeList configData)
		{
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x00045814 File Offset: 0x00044814
		public static void Cache(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			ISecurityTokenManager securityTokenManagerByTokenType = SecurityTokenManager.GetSecurityTokenManagerByTokenType(token.TokenType);
			securityTokenManagerByTokenType.CacheSecurityToken(token);
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x00045844 File Offset: 0x00044844
		public static void RemoveFromCache(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			ISecurityTokenManager securityTokenManagerByTokenType = SecurityTokenManager.GetSecurityTokenManagerByTokenType(token.TokenType);
			securityTokenManagerByTokenType.RemoveSecurityTokenFromCache(token);
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x00045874 File Offset: 0x00044874
		public static KeyAlgorithm CreateTokenKeyAlgorithm(string tokenType, Type algorithmType)
		{
			if (tokenType == null || tokenType.Length == 0)
			{
				throw new ArgumentNullException("tokenType");
			}
			ISecurityTokenManager securityTokenManagerByTokenType = SecurityTokenManager.GetSecurityTokenManagerByTokenType(tokenType);
			if (securityTokenManagerByTokenType == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE571", new object[] { tokenType }));
			}
			KeyAlgorithm keyAlgorithm = KeyAlgorithm.Create(securityTokenManagerByTokenType.DefaultKeyAlgorithm);
			if (algorithmType != null && !algorithmType.IsInstanceOfType(keyAlgorithm))
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE036", new object[] { securityTokenManagerByTokenType.DefaultKeyAlgorithm, algorithmType.Name }));
			}
			return keyAlgorithm;
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x00045900 File Offset: 0x00044900
		public static ISecurityTokenManager GetSecurityTokenManagerByTokenType(string tokenType)
		{
			ISecurityTokenManager securityTokenManagerByTokenType = WebServicesConfiguration.SecurityConfiguration.GetSecurityTokenManagerByTokenType(tokenType);
			if (securityTokenManagerByTokenType == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE571", new object[] { tokenType }));
			}
			return securityTokenManagerByTokenType;
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x0004593C File Offset: 0x0004493C
		public static ISecurityTokenManager GetSecurityTokenManagerByValueType(string valueType)
		{
			ISecurityTokenManager securityTokenManagerByValueType = WebServicesConfiguration.SecurityConfiguration.GetSecurityTokenManagerByValueType(valueType);
			if (securityTokenManagerByValueType == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE570", new object[] { valueType }));
			}
			return securityTokenManagerByValueType;
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x00045975 File Offset: 0x00044975
		public static SecurityToken GetTokenFromKeyInfo(KeyInfo keyInfo)
		{
			return SecurityTokenManager.GetTokenFromKeyInfo(keyInfo, null);
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x00045980 File Offset: 0x00044980
		public static SecurityToken GetTokenFromKeyInfo(KeyInfo keyInfo, SoapContext soapContext)
		{
			if (keyInfo == null)
			{
				throw new ArgumentNullException("keyInfo");
			}
			if (soapContext == null)
			{
				soapContext = SoapContext.Current;
			}
			SecurityToken securityToken = null;
			foreach (object obj in keyInfo)
			{
				KeyInfoClause keyInfoClause = (KeyInfoClause)obj;
				SecurityTokenReference securityTokenReference = keyInfoClause as SecurityTokenReference;
				if (securityTokenReference != null)
				{
					if (securityTokenReference.Embedded != null)
					{
						return securityTokenReference.Embedded.Token;
					}
					if (securityTokenReference.RelativeReference != null && securityTokenReference.RelativeReference.Length > 0)
					{
						if (soapContext != null)
						{
							securityToken = soapContext.Security.Tokens[securityTokenReference.RelativeReference];
						}
						return securityToken;
					}
					if (securityTokenReference.AbsoluteReference != null && securityTokenReference.AbsoluteReference.Length > 0)
					{
						if (soapContext != null)
						{
							securityToken = soapContext.Security.Tokens[securityTokenReference.Reference];
							if (securityToken != null)
							{
								return securityToken;
							}
							UnattachedTokens unattachedTokens = soapContext.MessageState.Get<UnattachedTokens>();
							if (unattachedTokens != null)
							{
								securityToken = unattachedTokens.Tokens[securityTokenReference];
								if (securityToken != null)
								{
									return securityToken;
								}
							}
						}
						if (securityTokenReference.ValueType != null && securityTokenReference.ValueType.Length > 0)
						{
							ISecurityTokenManager securityTokenManagerByTokenType = WebServicesConfiguration.SecurityConfiguration.GetSecurityTokenManagerByTokenType(securityTokenReference.ValueType);
							if (securityTokenManagerByTokenType != null)
							{
								securityToken = securityTokenManagerByTokenType.LoadTokenFromKeyInfo(keyInfo);
								return securityToken;
							}
						}
					}
					else if (securityTokenReference.KeyIdentifier != null)
					{
						if (soapContext != null)
						{
							UnattachedTokens unattachedTokens2 = soapContext.MessageState.Get<UnattachedTokens>();
							if (unattachedTokens2 != null)
							{
								securityToken = unattachedTokens2.Tokens[securityTokenReference];
								if (securityToken != null)
								{
									return securityToken;
								}
							}
						}
						if (securityTokenReference.KeyIdentifier.ValueType != null)
						{
							string tokenType = securityTokenReference.KeyIdentifier.TokenType;
							if (tokenType != null && tokenType.Length != 0)
							{
								ISecurityTokenManager securityTokenManagerByTokenType2 = WebServicesConfiguration.SecurityConfiguration.GetSecurityTokenManagerByTokenType(tokenType);
								if (securityTokenManagerByTokenType2 != null)
								{
									securityToken = securityTokenManagerByTokenType2.LoadTokenFromKeyInfo(keyInfo);
								}
							}
							return securityToken;
						}
					}
					else if (securityTokenReference.AnyElements.Count > 0 && soapContext != null)
					{
						UnattachedTokens unattachedTokens3 = soapContext.MessageState.Get<UnattachedTokens>();
						if (unattachedTokens3 != null)
						{
							securityToken = unattachedTokens3.Tokens[securityTokenReference];
							if (securityToken != null)
							{
								return securityToken;
							}
						}
					}
				}
			}
			if (securityToken == null)
			{
				ICollection values = WebServicesConfiguration.SecurityConfiguration.SecurityTokenManagers.Values;
				if (values != null)
				{
					foreach (object obj2 in values)
					{
						ISecurityTokenManager securityTokenManager = (ISecurityTokenManager)obj2;
						securityToken = securityTokenManager.LoadTokenFromKeyInfo(keyInfo);
						if (securityToken != null)
						{
							break;
						}
					}
				}
			}
			if (securityToken != null && !securityToken.IsCurrent)
			{
				throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode, new Exception(SR.GetString("WSE511", new object[] { securityToken.Id })));
			}
			return securityToken;
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x00045C88 File Offset: 0x00044C88
		public static SecurityToken GetTokenFromXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			SecurityToken securityToken;
			if (element.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd" && element.LocalName == "BinarySecurityToken")
			{
				securityToken = SecurityTokenManager.LoadBinarySecurityToken(element);
			}
			else
			{
				securityToken = SecurityTokenManager.LoadXmlSecurityToken(element);
			}
			return securityToken;
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x00045CDC File Offset: 0x00044CDC
		private static SecurityToken LoadBinarySecurityToken(XmlElement element)
		{
			ISecurityTokenManager securityTokenManager = null;
			string attribute = element.GetAttribute("ValueType");
			SecurityToken securityToken = null;
			if (attribute.Length != 0)
			{
				securityTokenManager = SecurityTokenManager.GetSecurityTokenManagerByValueType(attribute);
				if (securityTokenManager == null)
				{
					throw new ConfigurationErrorsException(SR.GetString("WSE534", new object[] { attribute }));
				}
				try
				{
					securityToken = securityTokenManager.LoadTokenFromXml(element);
					if (securityToken == null)
					{
						throw new InvalidOperationException("Failed to load a binary security token with the following valueType: " + attribute);
					}
				}
				catch (SecurityFormatException ex)
				{
					throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode, ex);
				}
				catch (SoapException)
				{
					throw;
				}
				catch (Exception ex2)
				{
					throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode, ex2);
				}
				try
				{
					securityTokenManager.VerifyToken(securityToken);
					return securityToken;
				}
				catch (SoapException)
				{
					throw;
				}
				catch (Exception ex3)
				{
					throw new SecurityFault("The security token could not be authenticated or authorized", SecurityFault.FailedAuthenticationCode, ex3);
				}
			}
			throw new SecurityFormatException(SR.GetString("WSE531"));
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x00045DE8 File Offset: 0x00044DE8
		private static SecurityToken LoadXmlSecurityToken(XmlElement element)
		{
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(element.LocalName, element.NamespaceURI);
			SecurityToken securityToken = null;
			ISecurityTokenManager securityTokenManagerByQualifiedName = WebServicesConfiguration.SecurityConfiguration.GetSecurityTokenManagerByQualifiedName(xmlQualifiedName);
			if (securityTokenManagerByQualifiedName == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE535", new object[] { xmlQualifiedName.ToString() }));
			}
			try
			{
				securityToken = securityTokenManagerByQualifiedName.LoadTokenFromXml(element);
				if (securityToken == null)
				{
					throw new InvalidOperationException("Failed to load an xml security token with the following qname: " + xmlQualifiedName.ToString());
				}
			}
			catch (SecurityFormatException ex)
			{
				throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode, ex);
			}
			catch (SoapException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode, ex2);
			}
			try
			{
				securityTokenManagerByQualifiedName.VerifyToken(securityToken);
			}
			catch (SoapException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				throw new SecurityFault("The security token could not be authenticated or authorized", SecurityFault.FailedAuthenticationCode, ex3);
			}
			return securityToken;
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x00045EEC File Offset: 0x00044EEC
		public static void VerifySecurityToken(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			ISecurityTokenManager securityTokenManagerByTokenType = WebServicesConfiguration.SecurityConfiguration.GetSecurityTokenManagerByTokenType(token.TokenType);
			if (securityTokenManagerByTokenType != null)
			{
				securityTokenManagerByTokenType.VerifyToken(token);
			}
		}

		// Token: 0x04000954 RID: 2388
		private string _defaultKeyAlgorithm = "AES256";
	}
}
