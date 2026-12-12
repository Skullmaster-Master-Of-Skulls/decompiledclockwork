using System;
using System.Configuration;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001D0 RID: 464
	public class BinarySecurityTokenManagerCollection : ConfigurationElementCollection
	{
		// Token: 0x06000DCC RID: 3532 RVA: 0x0003E7C4 File Offset: 0x0003D7C4
		public BinarySecurityTokenManagerCollection()
		{
			this.Add(new BinarySecurityTokenManagerElement("http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3", typeof(X509SecurityTokenManager).ToString()));
			this.Add(new BinarySecurityTokenManagerElement("http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#GSS_Kerberosv5_AP_REQ", typeof(KerberosTokenManager).ToString()));
			this.Add(new BinarySecurityTokenManagerElement("http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#GSS_Kerberosv5_AP_REQ1510", typeof(KerberosTokenManager).ToString()));
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0003E834 File Offset: 0x0003D834
		public void Add(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this.BaseAdd(element);
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0003E84B File Offset: 0x0003D84B
		protected override ConfigurationElement CreateNewElement()
		{
			return new BinarySecurityTokenManagerElement();
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x0003E852 File Offset: 0x0003D852
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0003E858 File Offset: 0x0003D858
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			BinarySecurityTokenManagerElement binarySecurityTokenManagerElement = (BinarySecurityTokenManagerElement)element;
			return binarySecurityTokenManagerElement.ValueType;
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x0003E880 File Offset: 0x0003D880
		protected override void PostDeserialize()
		{
			foreach (object obj in this)
			{
				BinarySecurityTokenManagerElement binarySecurityTokenManagerElement = (BinarySecurityTokenManagerElement)obj;
				string text = binarySecurityTokenManagerElement.TokenType;
				if (text == null)
				{
					text = BinarySecurityTokenManagerCollection.GetStandardTokenType(binarySecurityTokenManagerElement.ValueType);
					if (text == null)
					{
						throw new ConfigurationErrorsException(SR.GetString("WSE023", new object[] { "binarySecurityTokenManager", "type" }));
					}
				}
				binarySecurityTokenManagerElement.LoadSecurityTokenManager(text, binarySecurityTokenManagerElement.ChildNodes);
			}
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0003E920 File Offset: 0x0003D920
		internal ISecurityTokenManager GetSecurityToken(string valueType)
		{
			if (valueType == null)
			{
				throw new ArgumentNullException("valueType");
			}
			foreach (object obj in this)
			{
				ConfigurationElement configurationElement = (ConfigurationElement)obj;
				BinarySecurityTokenManagerElement binarySecurityTokenManagerElement = (BinarySecurityTokenManagerElement)configurationElement;
				if (binarySecurityTokenManagerElement.ValueType == valueType)
				{
					return binarySecurityTokenManagerElement.Token;
				}
			}
			return null;
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x0003E9A0 File Offset: 0x0003D9A0
		internal static string GetStandardTokenType(string valueType)
		{
			if (valueType != null)
			{
				if (valueType == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3")
				{
					return typeof(X509SecurityTokenManager).ToString();
				}
				if (valueType == "http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#GSS_Kerberosv5_AP_REQ")
				{
					return typeof(KerberosTokenManager).ToString();
				}
			}
			return null;
		}
	}
}
