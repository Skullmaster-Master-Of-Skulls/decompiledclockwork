using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001D5 RID: 469
	public class KeyIdentifierMappingCollection : ConfigurationElementCollection
	{
		// Token: 0x06000DE4 RID: 3556 RVA: 0x0003EDD0 File Offset: 0x0003DDD0
		public KeyIdentifierMappingCollection()
		{
			this.Add(new KeyIdentifierMappingElement("http://schemas.xmlsoap.org/ws/2005/02/sc/dk", "http://schemas.xmlsoap.org/ws/2005/02/sc/dk"));
			this.Add(new KeyIdentifierMappingElement("http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#Kerberosv5APREQSHA1", "http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#GSS_Kerberosv5_AP_REQ"));
			this.Add(new KeyIdentifierMappingElement("http://schemas.xmlsoap.org/ws/2005/02/sc/sct", "http://schemas.xmlsoap.org/ws/2005/02/sc/sct"));
			this.Add(new KeyIdentifierMappingElement("http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#UsernameToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#UsernameToken"));
			this.Add(new KeyIdentifierMappingElement("http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509SubjectKeyIdentifier", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3"));
			this.Add(new KeyIdentifierMappingElement("http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#EncryptedKeySHA1", "http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#EncryptedKey"));
			this.Add(new KeyIdentifierMappingElement("http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#ThumbprintSHA1", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3"));
			this.Add(new KeyIdentifierMappingElement("http://docs.oasis-open.org/wss/2004/xx/oasis-2004xx-wss-x509-token-profile-1.1#X509ThumbprintSHA1", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3"));
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x0003EE8B File Offset: 0x0003DE8B
		public void Add(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this.BaseAdd(element);
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x0003EEA2 File Offset: 0x0003DEA2
		protected override ConfigurationElement CreateNewElement()
		{
			return new KeyIdentifierMappingElement();
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0003EEAC File Offset: 0x0003DEAC
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			KeyIdentifierMappingElement keyIdentifierMappingElement = (KeyIdentifierMappingElement)element;
			return keyIdentifierMappingElement.ValueType;
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0003EED4 File Offset: 0x0003DED4
		internal bool Contains(string valueType)
		{
			return this.Item(valueType) != null;
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x0003EEE4 File Offset: 0x0003DEE4
		internal KeyIdentifierMappingElement Item(string valueType)
		{
			foreach (object obj in this)
			{
				KeyIdentifierMappingElement keyIdentifierMappingElement = (KeyIdentifierMappingElement)obj;
				if (keyIdentifierMappingElement.ValueType == valueType)
				{
					return keyIdentifierMappingElement;
				}
			}
			return null;
		}
	}
}
