using System;
using System.Web.Configuration;
using Telerik.Web.UI.CloudUpload;

namespace Telerik.Web.UI
{
	// Token: 0x020001B6 RID: 438
	internal static class CloudProviderFactory
	{
		// Token: 0x06001016 RID: 4118 RVA: 0x0003B330 File Offset: 0x00039530
		public static ICloudStorageProvider GetProvider(string name, Type type)
		{
			ICloudStorageProvider cloudStorageProvider;
			lock (CloudProviderFactory._lock)
			{
				cloudStorageProvider = (ICloudStorageProvider)ProvidersHelper.InstantiateProvider(CloudProviderFactory._providersConfigurations.StorageProviders[name], type);
			}
			return cloudStorageProvider;
		}

		// Token: 0x04000492 RID: 1170
		private static CloudUploadConfigurationSection _providersConfigurations = (CloudUploadConfigurationSection)WebConfigurationManager.GetSection("telerik.web.ui/radCloudUpload");

		// Token: 0x04000493 RID: 1171
		private static readonly object _lock = new object();
	}
}
