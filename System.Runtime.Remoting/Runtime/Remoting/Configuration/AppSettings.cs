using System;
using System.Configuration;

namespace System.Runtime.Remoting.Configuration
{
	// Token: 0x0200006B RID: 107
	internal static class AppSettings
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600035F RID: 863 RVA: 0x0001011A File Offset: 0x0000F11A
		internal static bool AllowTransparentProxyMessage
		{
			get
			{
				AppSettings.EnsureSettingsLoaded();
				return AppSettings.allowTransparentProxyMessageValue;
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00010128 File Offset: 0x0000F128
		private static void EnsureSettingsLoaded()
		{
			if (!AppSettings.settingsInitialized)
			{
				lock (AppSettings.appSettingsLock)
				{
					if (!AppSettings.settingsInitialized)
					{
						try
						{
							AppSettingsReader appSettingsReader = new AppSettingsReader();
							object obj2 = null;
							if (AppSettings.TryGetValue(appSettingsReader, AppSettings.AllowTransparentProxyMessageKeyName, typeof(bool), out obj2))
							{
								AppSettings.allowTransparentProxyMessageValue = (bool)obj2;
							}
							else
							{
								AppSettings.allowTransparentProxyMessageValue = AppSettings.AllowTransparentProxyMessageDefaultValue;
							}
						}
						catch
						{
						}
						finally
						{
							AppSettings.settingsInitialized = true;
						}
					}
				}
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x000101CC File Offset: 0x0000F1CC
		private static bool TryGetValue(AppSettingsReader appSettingsReader, string key, Type type, out object value)
		{
			bool flag;
			try
			{
				value = appSettingsReader.GetValue(key, type);
				flag = true;
			}
			catch
			{
				value = null;
				flag = false;
			}
			return flag;
		}

		// Token: 0x04000273 RID: 627
		internal static readonly string AllowTransparentProxyMessageKeyName = "microsoft:Remoting:AllowTransparentProxyMessage";

		// Token: 0x04000274 RID: 628
		internal static readonly bool AllowTransparentProxyMessageDefaultValue = false;

		// Token: 0x04000275 RID: 629
		internal static readonly string AllowTransparentProxyMessageFwLink = "http://go.microsoft.com/fwlink/?LinkId=390633";

		// Token: 0x04000276 RID: 630
		private static bool allowTransparentProxyMessageValue = AppSettings.AllowTransparentProxyMessageDefaultValue;

		// Token: 0x04000277 RID: 631
		private static volatile bool settingsInitialized = false;

		// Token: 0x04000278 RID: 632
		private static object appSettingsLock = new object();
	}
}
