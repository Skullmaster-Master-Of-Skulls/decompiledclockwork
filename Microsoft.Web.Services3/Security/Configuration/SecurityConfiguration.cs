using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Microsoft.Web.Services3.Security.Tokens;
using Microsoft.Web.Services3.Security.X509;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001D7 RID: 471
	public class SecurityConfiguration : ConfigurationElement
	{
		// Token: 0x06000DEF RID: 3567 RVA: 0x0003F0A8 File Offset: 0x0003E0A8
		public SecurityConfiguration()
		{
			this._properties.Add(this._limits);
			this._properties.Add(this._defaultTtlInSeconds);
			this._properties.Add(this._timeToleranceInSeconds);
			this._properties.Add(this._cryptography);
			this._properties.Add(this._x509);
			this._properties.Add(this._binarySecurityTokenManagers);
			this._properties.Add(this._xmlSecurityTokenManagers);
			this._properties.Add(this._keyIdentifierMappings);
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x0003F22E File Offset: 0x0003E22E
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0003F238 File Offset: 0x0003E238
		protected override void PostDeserialize()
		{
			foreach (object obj in this.BinarySecurityTokenManagers)
			{
				BinarySecurityTokenManagerElement binarySecurityTokenManagerElement = (BinarySecurityTokenManagerElement)obj;
				this.CheckDefaultKeyAlgorithm(binarySecurityTokenManagerElement.Token);
				this.CheckDefaultSessionKeyAlgorithm(binarySecurityTokenManagerElement.Token);
			}
			foreach (object obj2 in this.XmlSecurityTokenMangers)
			{
				SecurityTokenManagerElement securityTokenManagerElement = (SecurityTokenManagerElement)obj2;
				this.CheckDefaultKeyAlgorithm(securityTokenManagerElement.Token);
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x0003F2F8 File Offset: 0x0003E2F8
		public X509RevocationMode RevocationMode
		{
			get
			{
				return ((X509Configuration)base[this._x509]).RevocationMode;
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x0003F310 File Offset: 0x0003E310
		public VerificationMode VerificationMode
		{
			get
			{
				return ((X509Configuration)base[this._x509]).VerificationMode;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x0003F328 File Offset: 0x0003E328
		public bool AllowTestRoot
		{
			get
			{
				return ((X509Configuration)base[this._x509]).AllowTestRoot;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x0003F340 File Offset: 0x0003E340
		public int DefaultTtlInSeconds
		{
			get
			{
				return ((DefaultTtlConfigElement)base[this._defaultTtlInSeconds]).Value;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x0003F358 File Offset: 0x0003E358
		public TimeSpan TimeToleranceInSeconds
		{
			get
			{
				return TimeSpan.FromSeconds((double)((TimeToleranceConfigElement)base[this._timeToleranceInSeconds]).Value);
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0003F376 File Offset: 0x0003E376
		public int MaxTokens
		{
			get
			{
				return ((SecurityLimitsConfiguration)base[this._limits]).MaxTokens;
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x0003F38E File Offset: 0x0003E38E
		public int MaxSignedItems
		{
			get
			{
				return ((SecurityLimitsConfiguration)base[this._limits]).MaxSignedItems;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x0003F3A6 File Offset: 0x0003E3A6
		public int MaxEncryptedItems
		{
			get
			{
				return ((SecurityLimitsConfiguration)base[this._limits]).MaxEncryptedItems;
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x0003F3BE File Offset: 0x0003E3BE
		public StoreLocation StoreLocation
		{
			get
			{
				return ((X509Configuration)base[this._x509]).StoreLocation;
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x0003F3D6 File Offset: 0x0003E3D6
		public X509CertificateSkiMode SkiMode
		{
			get
			{
				return ((X509Configuration)base[this._x509]).SkiMode;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x0003F3EE File Offset: 0x0003E3EE
		public bool VerifyTrust
		{
			get
			{
				return ((X509Configuration)base[this._x509]).VerifyTrust;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x0003F406 File Offset: 0x0003E406
		internal BinarySecurityTokenManagerCollection BinarySecurityTokenManagers
		{
			get
			{
				return (BinarySecurityTokenManagerCollection)base[this._binarySecurityTokenManagers];
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x0003F419 File Offset: 0x0003E419
		internal SecurityTokenManagerCollection XmlSecurityTokenMangers
		{
			get
			{
				return (SecurityTokenManagerCollection)base[this._xmlSecurityTokenManagers];
			}
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x0003F42C File Offset: 0x0003E42C
		internal ISecurityTokenManager GetSecurityTokenManagerByQualifiedName(XmlQualifiedName qname)
		{
			ISecurityTokenManager securityToken = ((SecurityTokenManagerCollection)base[this._xmlSecurityTokenManagers]).GetSecurityToken(qname.ToString());
			if (securityToken != null)
			{
				return securityToken;
			}
			return ((SecurityTokenManagerCollection)base[this._xmlSecurityTokenManagers]).IssuedTokenManagerInstance;
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x0003F474 File Offset: 0x0003E474
		internal ISecurityTokenManager GetSecurityTokenManagerByTokenType(string tokenType)
		{
			ISecurityTokenManager securityTokenManager = this.SecurityTokenManagers[tokenType] as ISecurityTokenManager;
			if (securityTokenManager != null)
			{
				return securityTokenManager;
			}
			return ((SecurityTokenManagerCollection)base[this._xmlSecurityTokenManagers]).IssuedTokenManagerInstance;
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x0003F4B0 File Offset: 0x0003E4B0
		internal ISecurityTokenManager GetSecurityTokenManagerByValueType(string valueType)
		{
			ISecurityTokenManager securityToken = ((BinarySecurityTokenManagerCollection)base[this._binarySecurityTokenManagers]).GetSecurityToken(valueType);
			if (securityToken != null)
			{
				return securityToken;
			}
			return ((SecurityTokenManagerCollection)base[this._xmlSecurityTokenManagers]).IssuedTokenManagerInstance;
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x0003F4F0 File Offset: 0x0003E4F0
		internal string GetTokenTypeFromKeyIdentifierValueType(string valueType)
		{
			if (valueType == null)
			{
				throw new ArgumentNullException("valueType");
			}
			KeyIdentifierMappingElement keyIdentifierMappingElement = ((KeyIdentifierMappingCollection)base[this._keyIdentifierMappings]).Item(valueType);
			if (keyIdentifierMappingElement == null)
			{
				return valueType;
			}
			return keyIdentifierMappingElement.TokenType;
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x0003F530 File Offset: 0x0003E530
		internal IDictionary SecurityTokenManagers
		{
			get
			{
				if (this._securityTokenManagers == null)
				{
					lock (this)
					{
						if (this._securityTokenManagers == null)
						{
							this._securityTokenManagers = this.InitializeSecurityTokenManagers();
						}
					}
				}
				return this._securityTokenManagers;
			}
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0003F580 File Offset: 0x0003E580
		private IDictionary InitializeSecurityTokenManagers()
		{
			HybridDictionary hybridDictionary = new HybridDictionary();
			if (this.BinarySecurityTokenManagers != null)
			{
				foreach (object obj in this.BinarySecurityTokenManagers)
				{
					BinarySecurityTokenManagerElement binarySecurityTokenManagerElement = (BinarySecurityTokenManagerElement)obj;
					hybridDictionary[binarySecurityTokenManagerElement.ValueType] = binarySecurityTokenManagerElement.Token;
				}
			}
			if (this.XmlSecurityTokenMangers != null)
			{
				foreach (object obj2 in this.XmlSecurityTokenMangers)
				{
					SecurityTokenManagerElement securityTokenManagerElement = (SecurityTokenManagerElement)obj2;
					hybridDictionary[securityTokenManagerElement.Token.TokenType] = securityTokenManagerElement.Token;
				}
			}
			return hybridDictionary;
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0003F660 File Offset: 0x0003E660
		private void CheckDefaultKeyAlgorithm(ISecurityTokenManager stm)
		{
			string text = null;
			try
			{
				text = stm.DefaultKeyAlgorithm;
			}
			catch (Exception)
			{
			}
			if (text != null && text.Length > 0 && !this.Cryptography.KeyAlgorithms.Contains(text))
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE027", new object[] { text }));
			}
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0003F6C8 File Offset: 0x0003E6C8
		private void CheckDefaultSessionKeyAlgorithm(ISecurityTokenManager stm)
		{
			string text = null;
			try
			{
				if (stm is X509SecurityTokenManager)
				{
					X509SecurityTokenManager x509SecurityTokenManager = stm as X509SecurityTokenManager;
					text = x509SecurityTokenManager.DefaultSessionKeyAlgorithm;
				}
			}
			catch (Exception)
			{
			}
			if (text != null && text.Length > 0 && !this.Cryptography.KeyAlgorithms.Contains(text))
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE027", new object[] { text }));
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000E07 RID: 3591 RVA: 0x0003F740 File Offset: 0x0003E740
		internal SecurityCryptographyConfiguration Cryptography
		{
			get
			{
				return (SecurityCryptographyConfiguration)base[this._cryptography];
			}
		}

		// Token: 0x040008D0 RID: 2256
		private ConfigurationProperty _limits = new ConfigurationProperty("limits", typeof(SecurityLimitsConfiguration), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008D1 RID: 2257
		private ConfigurationProperty _defaultTtlInSeconds = new ConfigurationProperty("defaultTtlInSeconds", typeof(DefaultTtlConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008D2 RID: 2258
		private ConfigurationProperty _timeToleranceInSeconds = new ConfigurationProperty("timeToleranceInSeconds", typeof(TimeToleranceConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008D3 RID: 2259
		private ConfigurationProperty _cryptography = new ConfigurationProperty("cryptography", typeof(SecurityCryptographyConfiguration), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008D4 RID: 2260
		private ConfigurationProperty _x509 = new ConfigurationProperty("x509", typeof(X509Configuration), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008D5 RID: 2261
		private ConfigurationProperty _binarySecurityTokenManagers = new ConfigurationProperty("binarySecurityTokenManager", typeof(BinarySecurityTokenManagerCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008D6 RID: 2262
		private ConfigurationProperty _xmlSecurityTokenManagers = new ConfigurationProperty("securityTokenManager", typeof(SecurityTokenManagerCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008D7 RID: 2263
		private ConfigurationProperty _keyIdentifierMappings = new ConfigurationProperty("keyIdentifierMapping", typeof(KeyIdentifierMappingCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008D8 RID: 2264
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x040008D9 RID: 2265
		private IDictionary _securityTokenManagers;
	}
}
