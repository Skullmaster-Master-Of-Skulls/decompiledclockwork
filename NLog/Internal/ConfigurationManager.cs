using System;
using System.Collections.Specialized;
using System.Configuration;

namespace NLog.Internal
{
	/// <summary>
	/// Internal configuration manager used to read .NET configuration files.
	/// Just a wrapper around the BCL ConfigurationManager, but used to enable
	/// unit testing.
	/// </summary>
	// Token: 0x02000079 RID: 121
	public class ConfigurationManager : IConfigurationManager
	{
		/// <summary>
		/// Gets the wrapper around ConfigurationManager.AppSettings.
		/// </summary>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00009195 File Offset: 0x00007395
		public NameValueCollection AppSettings
		{
			get
			{
				return ConfigurationManager.AppSettings;
			}
		}
	}
}
