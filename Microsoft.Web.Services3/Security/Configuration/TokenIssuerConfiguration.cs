using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Reflection;
using System.Security.Cryptography.Xml;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001EF RID: 495
	public class TokenIssuerConfiguration : ConfigurationElement
	{
		// Token: 0x06000E69 RID: 3689 RVA: 0x00040F00 File Offset: 0x0003FF00
		public TokenIssuerConfiguration()
		{
			this._properties.Add(this._statefulSCT);
			this._properties.Add(this._ttlInSeconds);
			this._properties.Add(this._serviceToken);
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x00040FB0 File Offset: 0x0003FFB0
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x00040FB8 File Offset: 0x0003FFB8
		public bool EnableStatefulSCT
		{
			get
			{
				return ((StatefulSCTConfiguration)base[this._statefulSCT]).Enabled;
			}
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x00040FD0 File Offset: 0x0003FFD0
		private SecurityContextTokenService InstantiateSTSBehavior(Type type)
		{
			if (type != typeof(SecurityContextTokenService) && !type.IsSubclassOf(typeof(SecurityContextTokenService)))
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE039", new object[] { type.FullName }));
			}
			ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, new Type[0], null);
			if (constructor == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE037", new object[] { type.FullName }));
			}
			SecurityContextTokenService securityContextTokenService = constructor.Invoke(null) as SecurityContextTokenService;
			if (securityContextTokenService == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE038"));
			}
			return securityContextTokenService;
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x00041077 File Offset: 0x00040077
		public int TtlInSeconds
		{
			get
			{
				return ((TtlInSecondsConfigElement)base[this._ttlInSeconds]).Value;
			}
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x00041090 File Offset: 0x00040090
		public SecurityToken GetServiceToken(AppliesTo appliesTo)
		{
			string text = ((appliesTo == null) ? string.Empty : appliesTo.ToString());
			if (this._serviceTokens[text] != null)
			{
				return this._serviceTokens[text] as SecurityToken;
			}
			KeyInfo keyInfo = null;
			if (base[this._serviceToken] != null && (ServiceTokenCollection)base[this._serviceToken] != null)
			{
				ServiceTokenCollection serviceTokenCollection = base[this._serviceToken] as ServiceTokenCollection;
				foreach (object obj in serviceTokenCollection)
				{
					ConfigurationElement configurationElement = (ConfigurationElement)obj;
					ServiceTokenConfiguration serviceTokenConfiguration = configurationElement as ServiceTokenConfiguration;
					if (text == serviceTokenConfiguration.Uri)
					{
						keyInfo = serviceTokenConfiguration.KeyInfo.TokenKeyInfo;
						break;
					}
				}
			}
			if (keyInfo == null)
			{
				return null;
			}
			SecurityToken tokenFromKeyInfo = SecurityTokenManager.GetTokenFromKeyInfo(keyInfo);
			if (tokenFromKeyInfo == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE721", new object[] { text }));
			}
			this._serviceTokens[text] = tokenFromKeyInfo;
			return tokenFromKeyInfo;
		}

		// Token: 0x0400090D RID: 2317
		private ConfigurationProperty _statefulSCT = new ConfigurationProperty("statefulSecurityContextToken", typeof(StatefulSCTConfiguration), null, ConfigurationPropertyOptions.None);

		// Token: 0x0400090E RID: 2318
		private ConfigurationProperty _ttlInSeconds = new ConfigurationProperty("ttlInSeconds", typeof(TtlInSecondsConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x0400090F RID: 2319
		private ConfigurationProperty _serviceToken = new ConfigurationProperty("serviceToken", typeof(ServiceTokenCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000910 RID: 2320
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04000911 RID: 2321
		private IDictionary _serviceTokens = new HybridDictionary();
	}
}
