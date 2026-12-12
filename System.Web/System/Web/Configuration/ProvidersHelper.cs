using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Configuration.Provider;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	/// <summary>Provides methods for creating provider instances, either singly or in a batch.</summary>
	// Token: 0x0200073E RID: 1854
	public static class ProvidersHelper
	{
		/// <summary>Initializes and returns a single provider of the given type using the supplied settings.</summary>
		/// <param name="providerSettings">The settings to be passed to the provider upon initialization.</param>
		/// <param name="providerType">The <see cref="T:System.Type" /> of the provider to be initialized.</param>
		/// <returns>A new provider of the given type using the supplied settings.</returns>
		/// <exception cref="T:System.ArgumentException">The provider type defined in configuration was <see langword="null" /> or an empty string ("").- or -The provider type defined in configuration is not compatible with the type used by the feature that is attempting to create a new instance of the provider.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The provider threw an exception while it was being initialized.- or -An error occurred while attempting to resolve a <see cref="T:System.Type" /> instance for the provider specified in <paramref name="providerSettings" />.</exception>
		// Token: 0x06005956 RID: 22870 RVA: 0x00137584 File Offset: 0x00135784
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Low)]
		public static ProviderBase InstantiateProvider(ProviderSettings providerSettings, Type providerType)
		{
			ProviderBase providerBase = null;
			try
			{
				string text = ((providerSettings.Type == null) ? null : providerSettings.Type.Trim());
				if (string.IsNullOrEmpty(text))
				{
					throw new ArgumentException(SR.GetString("Provider_no_type_name"));
				}
				Type type = ConfigUtil.GetType(text, "type", providerSettings, true, true);
				if (!providerType.IsAssignableFrom(type))
				{
					throw new ArgumentException(SR.GetString("Provider_must_implement_type", new object[] { providerType.ToString() }));
				}
				providerBase = (ProviderBase)HttpRuntime.CreatePublicInstanceByWebObjectActivator(type);
				NameValueCollection parameters = providerSettings.Parameters;
				NameValueCollection nameValueCollection = new NameValueCollection(parameters.Count, StringComparer.Ordinal);
				foreach (object obj in parameters)
				{
					string text2 = (string)obj;
					nameValueCollection[text2] = parameters[text2];
				}
				providerBase.Initialize(providerSettings.Name, nameValueCollection);
				TelemetryLogger.LogProvider(type);
			}
			catch (Exception ex)
			{
				if (ex is ConfigurationException)
				{
					throw;
				}
				throw new ConfigurationErrorsException(ex.Message, ex, providerSettings.ElementInformation.Properties["type"].Source, providerSettings.ElementInformation.Properties["type"].LineNumber);
			}
			return providerBase;
		}

		// Token: 0x06005957 RID: 22871 RVA: 0x001376EC File Offset: 0x001358EC
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Low)]
		internal static ProviderBase InstantiateProvider(NameValueCollection providerSettings, Type providerType)
		{
			ProviderBase providerBase = null;
			try
			{
				string andRemoveStringValue = ProvidersHelper.GetAndRemoveStringValue(providerSettings, "name");
				string andRemoveStringValue2 = ProvidersHelper.GetAndRemoveStringValue(providerSettings, "type");
				if (string.IsNullOrEmpty(andRemoveStringValue2))
				{
					throw new ArgumentException(SR.GetString("Provider_no_type_name"));
				}
				Type type = ConfigUtil.GetType(andRemoveStringValue2, "type", null, null, true, true);
				if (!providerType.IsAssignableFrom(type))
				{
					throw new ArgumentException(SR.GetString("Provider_must_implement_type", new object[] { providerType.ToString() }));
				}
				providerBase = (ProviderBase)HttpRuntime.CreatePublicInstanceByWebObjectActivator(type);
				NameValueCollection nameValueCollection = new NameValueCollection(providerSettings.Count, StringComparer.Ordinal);
				foreach (object obj in providerSettings)
				{
					string text = (string)obj;
					nameValueCollection[text] = providerSettings[text];
				}
				providerBase.Initialize(andRemoveStringValue, nameValueCollection);
				TelemetryLogger.LogProvider(type);
			}
			catch (Exception ex)
			{
				if (ex is ConfigurationException)
				{
					throw;
				}
				throw new ConfigurationErrorsException(ex.Message, ex);
			}
			return providerBase;
		}

		/// <summary>Initializes a collection of providers of the given type using the supplied settings.</summary>
		/// <param name="configProviders">A collection of settings to be passed to the provider upon initialization.</param>
		/// <param name="providers">The collection used to contain the initialized providers after the method returns.</param>
		/// <param name="providerType">The <see cref="T:System.Type" /> of the providers to be initialized.</param>
		// Token: 0x06005958 RID: 22872 RVA: 0x00137814 File Offset: 0x00135A14
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Low)]
		public static void InstantiateProviders(ProviderSettingsCollection configProviders, ProviderCollection providers, Type providerType)
		{
			foreach (object obj in configProviders)
			{
				ProviderSettings providerSettings = (ProviderSettings)obj;
				providers.Add(ProvidersHelper.InstantiateProvider(providerSettings, providerType));
			}
		}

		// Token: 0x06005959 RID: 22873 RVA: 0x00137870 File Offset: 0x00135A70
		private static string GetAndRemoveStringValue(NameValueCollection collection, string key)
		{
			string text = collection[key];
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Trim();
			}
			collection.Remove(key);
			return text;
		}
	}
}
