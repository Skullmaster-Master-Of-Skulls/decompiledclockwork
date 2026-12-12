using System;
using System.Configuration;
using System.Xml;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001E2 RID: 482
	public class SecurityTokenManagerCollection : ConfigurationElementCollection
	{
		// Token: 0x06000E35 RID: 3637 RVA: 0x0004025C File Offset: 0x0003F25C
		public SecurityTokenManagerCollection()
		{
			this.Add(new SecurityTokenManagerElement("EncryptedKey", "http://www.w3.org/2001/04/xmlenc#", typeof(EncryptedKeyTokenManager).ToString()));
			this.Add(new SecurityTokenManagerElement("DerivedKeyToken", "http://schemas.xmlsoap.org/ws/2005/02/sc", typeof(DerivedKeyTokenManager).ToString()));
			this.Add(new SecurityTokenManagerElement("SecurityContextToken", "http://schemas.xmlsoap.org/ws/2005/02/sc", typeof(SecurityContextTokenManager).ToString()));
			this.Add(new SecurityTokenManagerElement("UsernameToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd", typeof(UsernameTokenManager).ToString()));
			this.Add(new SecurityTokenManagerElement("IssuedToken", "http://schemas.microsoft.com/wse/2005/01/IssuedToken", typeof(IssuedTokenManager).ToString()));
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x00040323 File Offset: 0x0003F323
		public void Add(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this.BaseAdd(element);
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x0004033A File Offset: 0x0003F33A
		protected override ConfigurationElement CreateNewElement()
		{
			return new SecurityTokenManagerElement();
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x00040344 File Offset: 0x0003F344
		protected override void PostDeserialize()
		{
			foreach (object obj in this)
			{
				SecurityTokenManagerElement securityTokenManagerElement = (SecurityTokenManagerElement)obj;
				string text = securityTokenManagerElement.TokenType;
				if (text == null)
				{
					text = SecurityTokenManagerCollection.GetStandardTokenType(securityTokenManagerElement.QName);
					if (text == null)
					{
						throw new ConfigurationErrorsException(SR.GetString("WSE023", new object[] { "securityTokenManager", "type" }));
					}
				}
				securityTokenManagerElement.LoadSecurityTokenManager(text, securityTokenManagerElement.ChildNodes);
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x000403E4 File Offset: 0x0003F3E4
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x000403E8 File Offset: 0x0003F3E8
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			SecurityTokenManagerElement securityTokenManagerElement = (SecurityTokenManagerElement)element;
			return securityTokenManagerElement.LocalName;
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x00040410 File Offset: 0x0003F410
		internal ISecurityTokenManager GetSecurityToken(string qname)
		{
			if (qname == null)
			{
				throw new ArgumentNullException("qname");
			}
			foreach (object obj in this)
			{
				ConfigurationElement configurationElement = (ConfigurationElement)obj;
				SecurityTokenManagerElement securityTokenManagerElement = (SecurityTokenManagerElement)configurationElement;
				if (securityTokenManagerElement.QName == qname)
				{
					return securityTokenManagerElement.Token;
				}
			}
			return null;
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x00040490 File Offset: 0x0003F490
		internal ISecurityTokenManager IssuedTokenManagerInstance
		{
			get
			{
				if (this._issuedTokenManager == null)
				{
					this._issuedTokenManager = ((SecurityTokenManagerElement)base.BaseGet("IssuedToken")).Token;
				}
				return this._issuedTokenManager;
			}
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x000404BC File Offset: 0x0003F4BC
		internal static string GetStandardTokenType(string qname)
		{
			if (qname == new XmlQualifiedName("DerivedKeyToken", "http://schemas.xmlsoap.org/ws/2005/02/sc").ToString())
			{
				return typeof(DerivedKeyTokenManager).ToString();
			}
			if (qname == new XmlQualifiedName("SecurityContextToken", "http://schemas.xmlsoap.org/ws/2005/02/sc").ToString())
			{
				return typeof(SecurityContextTokenManager).ToString();
			}
			if (qname == new XmlQualifiedName("UsernameToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd").ToString())
			{
				return typeof(UsernameTokenManager).ToString();
			}
			return null;
		}

		// Token: 0x040008EA RID: 2282
		private ISecurityTokenManager _issuedTokenManager;
	}
}
