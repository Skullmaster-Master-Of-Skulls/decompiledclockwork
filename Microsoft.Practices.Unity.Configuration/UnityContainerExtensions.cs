using System;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// Extensions to <see cref="T:Microsoft.Practices.Unity.IUnityContainer" /> to simplify
	/// loading configuration into a container.
	/// </summary>
	// Token: 0x02000041 RID: 65
	public static class UnityContainerExtensions
	{
		/// <summary>
		/// Apply configuration from the given section and named container
		/// into the given container.
		/// </summary>
		/// <param name="container">Unity container to configure.</param>
		/// <param name="section">Configuration section with config information.</param>
		/// <param name="containerName">Named container.</param>
		/// <returns><paramref name="container" />.</returns>
		// Token: 0x06000219 RID: 537 RVA: 0x000074D1 File Offset: 0x000056D1
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public static IUnityContainer LoadConfiguration(this IUnityContainer container, UnityConfigurationSection section, string containerName)
		{
			Guard.ArgumentNotNull(container, "container");
			Guard.ArgumentNotNull(section, "section");
			section.Configure(container, containerName);
			return container;
		}

		/// <summary>
		/// Apply configuration from the default section (named "unity" pulled out of
		/// ConfigurationManager) and the named container.
		/// </summary>
		/// <param name="container">Unity container to configure.</param>
		/// <param name="containerName">Named container element in configuration.</param>
		/// <returns><paramref name="container" />.</returns>
		// Token: 0x0600021A RID: 538 RVA: 0x000074F4 File Offset: 0x000056F4
		public static IUnityContainer LoadConfiguration(this IUnityContainer container, string containerName)
		{
			Guard.ArgumentNotNull(container, "container");
			UnityConfigurationSection unityConfigurationSection = (UnityConfigurationSection)ConfigurationManager.GetSection("unity");
			return container.LoadConfiguration(unityConfigurationSection, containerName);
		}

		/// <summary>
		/// Apply configuration from the default section and unnamed container element.
		/// </summary>
		/// <param name="container">Container to configure.</param>
		/// <returns><paramref name="container" />.</returns>
		// Token: 0x0600021B RID: 539 RVA: 0x00007524 File Offset: 0x00005724
		public static IUnityContainer LoadConfiguration(this IUnityContainer container)
		{
			Guard.ArgumentNotNull(container, "container");
			UnityConfigurationSection unityConfigurationSection = (UnityConfigurationSection)ConfigurationManager.GetSection("unity");
			return container.LoadConfiguration(unityConfigurationSection, string.Empty);
		}

		/// <summary>
		/// Apply configuration from the default container in the given section.
		/// </summary>
		/// <param name="container">Unity container to configure.</param>
		/// <param name="section">Configuration section.</param>
		/// <returns><paramref name="container" />.</returns>
		// Token: 0x0600021C RID: 540 RVA: 0x00007558 File Offset: 0x00005758
		public static IUnityContainer LoadConfiguration(this IUnityContainer container, UnityConfigurationSection section)
		{
			Guard.ArgumentNotNull(container, "container");
			Guard.ArgumentNotNull(section, "section");
			return container.LoadConfiguration(section, string.Empty);
		}
	}
}
