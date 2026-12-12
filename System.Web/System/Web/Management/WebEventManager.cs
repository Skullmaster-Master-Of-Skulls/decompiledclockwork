using System;
using System.Collections;
using System.Security.Permissions;
using System.Web.Configuration;

namespace System.Web.Management
{
	/// <summary>Provides functionality for managing Web events in an application. This class cannot be inherited.</summary>
	// Token: 0x020001A1 RID: 417
	public static class WebEventManager
	{
		/// <summary>Flushes the event buffer for the specified provider.</summary>
		/// <param name="providerName">The name of the provider.</param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="providerName" /> does not match any of the existing providers.</exception>
		// Token: 0x060015F7 RID: 5623 RVA: 0x00043AA8 File Offset: 0x00041CA8
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static void Flush(string providerName)
		{
			HealthMonitoringSectionHelper.ProviderInstances providerInstances = HealthMonitoringManager.ProviderInstances;
			if (providerInstances == null)
			{
				return;
			}
			if (!providerInstances.ContainsKey(providerName))
			{
				throw new ArgumentException(SR.GetString("Health_mon_provider_not_found", new object[] { providerName }));
			}
			using (new ApplicationImpersonationContext())
			{
				providerInstances[providerName].Flush();
			}
		}

		/// <summary>Flushes the event buffer for all providers that are in the <see langword="healthMonitoring" /> section.</summary>
		// Token: 0x060015F8 RID: 5624 RVA: 0x00043B10 File Offset: 0x00041D10
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static void Flush()
		{
			HealthMonitoringSectionHelper.ProviderInstances providerInstances = HealthMonitoringManager.ProviderInstances;
			if (providerInstances == null)
			{
				return;
			}
			using (new ApplicationImpersonationContext())
			{
				foreach (object obj in providerInstances)
				{
					WebEventProvider webEventProvider = (WebEventProvider)((DictionaryEntry)obj).Value;
					webEventProvider.Flush();
				}
			}
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x00043B9C File Offset: 0x00041D9C
		internal static void Shutdown()
		{
			HealthMonitoringSectionHelper.ProviderInstances providerInstances = HealthMonitoringManager.ProviderInstances;
			if (providerInstances == null)
			{
				return;
			}
			foreach (object obj in providerInstances)
			{
				WebEventProvider webEventProvider = (WebEventProvider)((DictionaryEntry)obj).Value;
				webEventProvider.Shutdown();
			}
		}
	}
}
