using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;

namespace System.Configuration
{
	/// <summary>Provides programmatic access to the <see langword="configProtectedData" /> configuration section. This class cannot be inherited.</summary>
	// Token: 0x0200007E RID: 126
	public sealed class ProtectedConfigurationSection : ConfigurationSection
	{
		// Token: 0x060004BE RID: 1214 RVA: 0x0001956C File Offset: 0x0001776C
		internal ProtectedConfigurationProvider GetProviderFromName(string providerName)
		{
			ProviderSettings providerSettings = this.Providers[providerName];
			if (providerSettings == null)
			{
				throw new Exception(SR.GetString("ProtectedConfigurationProvider_not_found", new object[] { providerName }));
			}
			return this.InstantiateProvider(providerSettings);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x000195AC File Offset: 0x000177AC
		internal ProtectedConfigurationProviderCollection GetAllProviders()
		{
			ProtectedConfigurationProviderCollection protectedConfigurationProviderCollection = new ProtectedConfigurationProviderCollection();
			foreach (object obj in this.Providers)
			{
				ProviderSettings providerSettings = (ProviderSettings)obj;
				protectedConfigurationProviderCollection.Add(this.InstantiateProvider(providerSettings));
			}
			return protectedConfigurationProviderCollection;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00019614 File Offset: 0x00017814
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private ProtectedConfigurationProvider CreateAndInitializeProviderWithAssert(Type t, ProviderSettings pn)
		{
			ProtectedConfigurationProvider protectedConfigurationProvider = (ProtectedConfigurationProvider)TypeUtil.CreateInstanceWithReflectionPermission(t);
			NameValueCollection parameters = pn.Parameters;
			NameValueCollection nameValueCollection = new NameValueCollection(parameters.Count);
			foreach (object obj in parameters)
			{
				string text = (string)obj;
				nameValueCollection[text] = parameters[text];
			}
			protectedConfigurationProvider.Initialize(pn.Name, nameValueCollection);
			return protectedConfigurationProvider;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000196A4 File Offset: 0x000178A4
		private ProtectedConfigurationProvider InstantiateProvider(ProviderSettings pn)
		{
			Type typeWithReflectionPermission = TypeUtil.GetTypeWithReflectionPermission(pn.Type, true);
			if (!typeof(ProtectedConfigurationProvider).IsAssignableFrom(typeWithReflectionPermission))
			{
				throw new Exception(SR.GetString("WrongType_of_Protected_provider"));
			}
			if (!TypeUtil.IsTypeAllowedInConfig(typeWithReflectionPermission))
			{
				throw new Exception(SR.GetString("Type_from_untrusted_assembly", new object[] { typeWithReflectionPermission.FullName }));
			}
			return this.CreateAndInitializeProviderWithAssert(typeWithReflectionPermission, pn);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00019710 File Offset: 0x00017910
		internal static string DecryptSection(string encryptedXml, ProtectedConfigurationProvider provider)
		{
			XmlDocument xmlDocument = new XmlDocument();
			ProtectedConfigurationProvider.LoadXml(xmlDocument, encryptedXml);
			XmlNode xmlNode = provider.Decrypt(xmlDocument.DocumentElement);
			return xmlNode.OuterXml;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0001973D File Offset: 0x0001793D
		internal static string FormatEncryptedSection(string encryptedXml, string sectionName, string providerName)
		{
			return string.Format(CultureInfo.InvariantCulture, "<{0} {1}=\"{2}\"> {3} </{0}>", new object[] { sectionName, "configProtectionProvider", providerName, encryptedXml });
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00019768 File Offset: 0x00017968
		internal static string EncryptSection(string clearXml, ProtectedConfigurationProvider provider)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.PreserveWhitespace = true;
			ProtectedConfigurationProvider.LoadXml(xmlDocument, clearXml);
			string name = xmlDocument.DocumentElement.Name;
			XmlNode xmlNode = provider.Encrypt(xmlDocument.DocumentElement);
			return xmlNode.OuterXml;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x000197A8 File Offset: 0x000179A8
		static ProtectedConfigurationSection()
		{
			ProtectedConfigurationSection._properties.Add(ProtectedConfigurationSection._propProviders);
			ProtectedConfigurationSection._properties.Add(ProtectedConfigurationSection._propDefaultProvider);
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00019821 File Offset: 0x00017A21
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProtectedConfigurationSection._properties;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x00019828 File Offset: 0x00017A28
		private ProtectedProviderSettings _Providers
		{
			get
			{
				return (ProtectedProviderSettings)base[ProtectedConfigurationSection._propProviders];
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ProviderSettingsCollection" /> collection of all the <see cref="T:System.Configuration.ProtectedConfigurationProvider" /> objects in all participating configuration files.</summary>
		/// <returns>A <see cref="T:System.Configuration.ProviderSettingsCollection" /> collection of all the <see cref="T:System.Configuration.ProtectedConfigurationProvider" /> objects in all participating configuration files.</returns>
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0001983A File Offset: 0x00017A3A
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return this._Providers.Providers;
			}
		}

		/// <summary>Gets or sets the name of the default <see cref="T:System.Configuration.ProtectedConfigurationProvider" /> object in the <see cref="P:System.Configuration.ProtectedConfigurationSection.Providers" /> collection property.</summary>
		/// <returns>The name of the default <see cref="T:System.Configuration.ProtectedConfigurationProvider" /> object in the <see cref="P:System.Configuration.ProtectedConfigurationSection.Providers" /> collection property.</returns>
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x00019847 File Offset: 0x00017A47
		// (set) Token: 0x060004CB RID: 1227 RVA: 0x00019859 File Offset: 0x00017A59
		[ConfigurationProperty("defaultProvider", DefaultValue = "RsaProtectedConfigurationProvider")]
		public string DefaultProvider
		{
			get
			{
				return (string)base[ProtectedConfigurationSection._propDefaultProvider];
			}
			set
			{
				base[ProtectedConfigurationSection._propDefaultProvider] = value;
			}
		}

		// Token: 0x040002CE RID: 718
		private const string EncryptedSectionTemplate = "<{0} {1}=\"{2}\"> {3} </{0}>";

		// Token: 0x040002CF RID: 719
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x040002D0 RID: 720
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProtectedProviderSettings), new ProtectedProviderSettings(), ConfigurationPropertyOptions.None);

		// Token: 0x040002D1 RID: 721
		private static readonly ConfigurationProperty _propDefaultProvider = new ConfigurationProperty("defaultProvider", typeof(string), "RsaProtectedConfigurationProvider", null, ConfigurationProperty.NonEmptyStringValidator, ConfigurationPropertyOptions.None);
	}
}
