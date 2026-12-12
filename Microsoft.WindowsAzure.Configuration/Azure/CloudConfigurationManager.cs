using System;
using System.Globalization;
using Microsoft.WindowsAzure;

namespace Microsoft.Azure
{
	// Token: 0x02000003 RID: 3
	public static class CloudConfigurationManager
	{
		// Token: 0x06000007 RID: 7 RVA: 0x000020C0 File Offset: 0x000002C0
		public static string GetSetting(string name, bool outputResultsToTrace, bool throwIfNotFoundInRuntime)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentUICulture, Resources.ErrorArgumentEmptyString, new object[] { "name" }));
			}
			return CloudConfigurationManager.AppSettings.GetSetting(name, outputResultsToTrace, throwIfNotFoundInRuntime);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002114 File Offset: 0x00000314
		public static string GetSetting(string name, bool outputResultsToTrace)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentUICulture, Resources.ErrorArgumentEmptyString, new object[] { "name" }));
			}
			return CloudConfigurationManager.AppSettings.GetSetting(name, outputResultsToTrace);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002166 File Offset: 0x00000366
		public static string GetSetting(string name)
		{
			return CloudConfigurationManager.GetSetting(name, true);
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002170 File Offset: 0x00000370
		internal static AzureApplicationSettings AppSettings
		{
			get
			{
				if (CloudConfigurationManager._appSettings == null)
				{
					object @lock = CloudConfigurationManager._lock;
					lock (@lock)
					{
						if (CloudConfigurationManager._appSettings == null)
						{
							CloudConfigurationManager._appSettings = new AzureApplicationSettings();
						}
					}
				}
				return CloudConfigurationManager._appSettings;
			}
		}

		// Token: 0x04000003 RID: 3
		private static object _lock = new object();

		// Token: 0x04000004 RID: 4
		private static AzureApplicationSettings _appSettings;
	}
}
