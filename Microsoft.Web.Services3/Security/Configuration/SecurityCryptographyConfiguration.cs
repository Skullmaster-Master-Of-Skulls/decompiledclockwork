using System;
using System.Configuration;
using System.Reflection;
using System.Xml;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001D8 RID: 472
	public class SecurityCryptographyConfiguration : ConfigurationElement
	{
		// Token: 0x06000E08 RID: 3592 RVA: 0x0003F754 File Offset: 0x0003E754
		public SecurityCryptographyConfiguration()
		{
			this._properties.Add(this._encryptionFormatters);
			this._properties.Add(this._keyExchangeFormatters);
			this._properties.Add(this._signatureFormatters);
			this._properties.Add(this._keyAlgorithm);
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000E09 RID: 3593 RVA: 0x0003F82A File Offset: 0x0003E82A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0003F834 File Offset: 0x0003E834
		internal static ISecurityTokenManager LoadSecurityTokenManager(string typeName, string configSection, XmlNodeList configData)
		{
			Type type = TypeHelper.GetType(typeName, false);
			if (type == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE040", new object[] { typeName, configSection }));
			}
			if (!Utility.ImplementsInterface(type, typeof(ISecurityTokenManager)))
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE041", new object[]
				{
					type.FullName,
					typeof(ISecurityTokenManager).FullName
				}));
			}
			if (configData == null)
			{
				ConstructorInfo constructorInfo = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, new Type[0], null);
				if (constructorInfo == null)
				{
					throw new ConfigurationErrorsException(SR.GetString("WSE037", new object[] { type.FullName }));
				}
				ISecurityTokenManager securityTokenManager = constructorInfo.Invoke(null) as ISecurityTokenManager;
				if (securityTokenManager.TokenType == null || securityTokenManager.TokenType.Length == 0)
				{
					throw new ConfigurationErrorsException(SR.GetString("WSE044", new object[] { type }));
				}
				return securityTokenManager;
			}
			else
			{
				ConstructorInfo constructorInfo = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, new Type[] { typeof(XmlNodeList) }, null);
				if (constructorInfo == null)
				{
					throw new ConfigurationErrorsException(SR.GetString("WSE037", new object[] { type.FullName }));
				}
				ISecurityTokenManager securityTokenManager = constructorInfo.Invoke(new object[] { configData }) as ISecurityTokenManager;
				if (securityTokenManager.TokenType == null || securityTokenManager.TokenType.Length == 0)
				{
					throw new ConfigurationErrorsException(SR.GetString("WSE044", new object[] { type }));
				}
				return securityTokenManager;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000E0B RID: 3595 RVA: 0x0003F9D8 File Offset: 0x0003E9D8
		internal EncryptionFormatterCollection EncryptionFormatters
		{
			get
			{
				return (EncryptionFormatterCollection)base[this._encryptionFormatters];
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x0003F9EB File Offset: 0x0003E9EB
		internal KeyExchangeFormatterCollection KeyExchangeFormatters
		{
			get
			{
				return (KeyExchangeFormatterCollection)base[this._keyExchangeFormatters];
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x0003F9FE File Offset: 0x0003E9FE
		internal SignatureFormatterCollection SignatureFormatters
		{
			get
			{
				return (SignatureFormatterCollection)base[this._signatureFormatters];
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x0003FA11 File Offset: 0x0003EA11
		internal KeyAlgorithmCollection KeyAlgorithms
		{
			get
			{
				return (KeyAlgorithmCollection)base[this._keyAlgorithm];
			}
		}

		// Token: 0x040008DA RID: 2266
		private ConfigurationProperty _encryptionFormatters = new ConfigurationProperty("encryptionFormatters", typeof(EncryptionFormatterCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008DB RID: 2267
		private ConfigurationProperty _keyExchangeFormatters = new ConfigurationProperty("keyExchangeFormatters", typeof(KeyExchangeFormatterCollection), new KeyExchangeFormatterCollection(), ConfigurationPropertyOptions.None);

		// Token: 0x040008DC RID: 2268
		private ConfigurationProperty _signatureFormatters = new ConfigurationProperty("signatureFormatters", typeof(SignatureFormatterCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008DD RID: 2269
		private ConfigurationProperty _keyAlgorithm = new ConfigurationProperty("keyAlgorithm", typeof(KeyAlgorithmCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008DE RID: 2270
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
