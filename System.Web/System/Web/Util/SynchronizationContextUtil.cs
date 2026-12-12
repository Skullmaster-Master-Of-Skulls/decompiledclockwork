using System;

namespace System.Web.Util
{
	// Token: 0x020001DD RID: 477
	internal static class SynchronizationContextUtil
	{
		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x060017A1 RID: 6049 RVA: 0x0004A106 File Offset: 0x00048306
		public static SynchronizationContextMode CurrentMode
		{
			get
			{
				if (AppSettings.UseTaskFriendlySynchronizationContext)
				{
					return SynchronizationContextMode.Normal;
				}
				return SynchronizationContextMode.Legacy;
			}
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x0004A114 File Offset: 0x00048314
		private static string FormatErrorMessage(string specificErrorMessage, SynchronizationContextMode requiredMode)
		{
			string text;
			if (HttpRuntime.TargetFramework < VersionUtil.Framework45 && requiredMode == SynchronizationContextMode.Normal)
			{
				text = "SynchronizationContextUtil_UpgradeToTargetFramework45Instructions";
			}
			else if (HttpRuntime.TargetFramework >= VersionUtil.Framework45 && requiredMode == SynchronizationContextMode.Legacy)
			{
				text = "SynchronizationContextUtil_AddDowngradeAppSettingsSwitch";
			}
			else
			{
				text = "SynchronizationContextUtil_RemoveAppSettingsSwitch";
			}
			return string.Concat(new string[]
			{
				SR.GetString(specificErrorMessage),
				" ",
				SR.GetString(text),
				"\r\n",
				SR.GetString("SynchronizationContextUtil_ForMoreInformation")
			});
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x0004A19C File Offset: 0x0004839C
		public static void ValidateMode(SynchronizationContextMode currentMode, SynchronizationContextMode requiredMode, string specificErrorMessage)
		{
			if (currentMode != requiredMode)
			{
				string text = SynchronizationContextUtil.FormatErrorMessage(specificErrorMessage, requiredMode);
				throw new InvalidOperationException(text);
			}
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x0004A1BC File Offset: 0x000483BC
		public static void ValidateModeForAspCompat()
		{
			SynchronizationContextUtil.ValidateMode(SynchronizationContextUtil.CurrentMode, SynchronizationContextMode.Legacy, "SynchronizationContextUtil_AspCompatModeNotCompatible");
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x0004A1CE File Offset: 0x000483CE
		public static void ValidateModeForPageAsyncVoidMethods()
		{
			SynchronizationContextUtil.ValidateMode(SynchronizationContextUtil.CurrentMode, SynchronizationContextMode.Normal, "SynchronizationContextUtil_PageAsyncVoidMethodsNotCompatible");
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x0004A1E0 File Offset: 0x000483E0
		public static void ValidateModeForWebSockets()
		{
			SynchronizationContextUtil.ValidateMode(SynchronizationContextUtil.CurrentMode, SynchronizationContextMode.Normal, "SynchronizationContextUtil_WebSocketsNotCompatible");
		}
	}
}
