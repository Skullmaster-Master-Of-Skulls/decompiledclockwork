using System;
using Microsoft.Practices.ServiceLocation.Properties;

namespace Microsoft.Practices.ServiceLocation
{
	/// <summary>
	/// This class provides the ambient container for this application. If your
	/// framework defines such an ambient container, use ServiceLocator.Current
	/// to get it.
	/// </summary>
	// Token: 0x02000004 RID: 4
	public static class ServiceLocator
	{
		/// <summary>
		/// The current ambient container.
		/// </summary>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000020EB File Offset: 0x000002EB
		public static IServiceLocator Current
		{
			get
			{
				if (!ServiceLocator.IsLocationProviderSet)
				{
					throw new InvalidOperationException(Resources.ServiceLocationProviderNotSetMessage);
				}
				return ServiceLocator.currentProvider();
			}
		}

		/// <summary>
		/// Set the delegate that is used to retrieve the current container.
		/// </summary>
		/// <param name="newProvider">Delegate that, when called, will return
		/// the current ambient container.</param>
		// Token: 0x0600000B RID: 11 RVA: 0x00002109 File Offset: 0x00000309
		public static void SetLocatorProvider(ServiceLocatorProvider newProvider)
		{
			ServiceLocator.currentProvider = newProvider;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002111 File Offset: 0x00000311
		public static bool IsLocationProviderSet
		{
			get
			{
				return ServiceLocator.currentProvider != null;
			}
		}

		// Token: 0x04000001 RID: 1
		private static ServiceLocatorProvider currentProvider;
	}
}
