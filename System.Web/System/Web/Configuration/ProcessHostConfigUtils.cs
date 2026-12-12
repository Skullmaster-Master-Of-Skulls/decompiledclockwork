using System;
using System.Globalization;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x02000728 RID: 1832
	internal static class ProcessHostConfigUtils
	{
		// Token: 0x0600584A RID: 22602 RVA: 0x00134BA2 File Offset: 0x00132DA2
		static ProcessHostConfigUtils()
		{
			HttpRuntime.ForceStaticInit();
		}

		// Token: 0x0600584B RID: 22603 RVA: 0x00134BB4 File Offset: 0x00132DB4
		internal static void InitStandaloneConfig()
		{
			if (!HostingEnvironment.IsUnderIISProcess && !ServerConfig.UseMetabase && ProcessHostConfigUtils.s_InitedExternalConfig == 0)
			{
				object obj = ProcessHostConfigUtils.s_InitedExternalConfigLock;
				lock (obj)
				{
					if (ProcessHostConfigUtils.s_InitedExternalConfig == 0)
					{
						try
						{
							ProcessHostConfigUtils._configWrapper = new ProcessHostConfigUtils.NativeConfigWrapper();
						}
						finally
						{
							ProcessHostConfigUtils.s_InitedExternalConfig = 1;
						}
					}
				}
			}
		}

		// Token: 0x0600584C RID: 22604 RVA: 0x00134C28 File Offset: 0x00132E28
		internal static string MapPathActual(string siteName, VirtualPath path)
		{
			string text = null;
			IntPtr zero = IntPtr.Zero;
			int num = 0;
			try
			{
				int num2 = UnsafeIISMethods.MgdMapPathDirect(IntPtr.Zero, siteName, path.VirtualPathString, out zero, out num);
				if (num2 < 0)
				{
					throw new InvalidOperationException(SR.GetString("Cannot_map_path", new object[] { path.VirtualPathString }));
				}
				text = ((zero != IntPtr.Zero) ? StringUtil.StringFromWCharPtr(zero, num) : null);
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					Marshal.FreeBSTR(zero);
				}
			}
			return text;
		}

		// Token: 0x0600584D RID: 22605 RVA: 0x00134CB8 File Offset: 0x00132EB8
		internal static string GetSiteNameFromId(uint siteId)
		{
			if (siteId == 1U && ProcessHostConfigUtils.s_defaultSiteName != null)
			{
				return ProcessHostConfigUtils.s_defaultSiteName;
			}
			IntPtr zero = IntPtr.Zero;
			int num = 0;
			string text = null;
			try
			{
				text = ((UnsafeIISMethods.MgdGetSiteNameFromId(IntPtr.Zero, siteId, out zero, out num) == 0 && zero != IntPtr.Zero) ? StringUtil.StringFromWCharPtr(zero, num) : string.Empty);
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					Marshal.FreeBSTR(zero);
				}
			}
			if (siteId == 1U)
			{
				ProcessHostConfigUtils.s_defaultSiteName = text;
			}
			return text;
		}

		// Token: 0x04002EE9 RID: 12009
		internal const uint DEFAULT_SITE_ID_UINT = 1U;

		// Token: 0x04002EEA RID: 12010
		internal const string DEFAULT_SITE_ID_STRING = "1";

		// Token: 0x04002EEB RID: 12011
		private static string s_defaultSiteName;

		// Token: 0x04002EEC RID: 12012
		private static int s_InitedExternalConfig;

		// Token: 0x04002EED RID: 12013
		private static object s_InitedExternalConfigLock = new object();

		// Token: 0x04002EEE RID: 12014
		private static ProcessHostConfigUtils.NativeConfigWrapper _configWrapper;

		// Token: 0x02000A45 RID: 2629
		private class NativeConfigWrapper : CriticalFinalizerObject
		{
			// Token: 0x06006E94 RID: 28308 RVA: 0x00189BF0 File Offset: 0x00187DF0
			internal NativeConfigWrapper()
			{
				int num = UnsafeIISMethods.MgdInitNativeConfig();
				if (num < 0)
				{
					ProcessHostConfigUtils.s_InitedExternalConfig = 0;
					throw new InvalidOperationException(SR.GetString("Cant_Init_Native_Config", new object[] { num.ToString("X8", CultureInfo.InvariantCulture) }));
				}
			}

			// Token: 0x06006E95 RID: 28309 RVA: 0x00189C40 File Offset: 0x00187E40
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			~NativeConfigWrapper()
			{
				UnsafeIISMethods.MgdTerminateNativeConfig();
			}
		}
	}
}
