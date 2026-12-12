using System;
using System.Runtime.InteropServices;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x0200072A RID: 1834
	internal sealed class ProcessHostServerConfig : IServerConfig, IServerConfig2
	{
		// Token: 0x0600585F RID: 22623 RVA: 0x0013528C File Offset: 0x0013348C
		internal static IServerConfig GetInstance()
		{
			if (ProcessHostServerConfig.s_instance == null)
			{
				object obj = ProcessHostServerConfig.s_initLock;
				lock (obj)
				{
					if (ProcessHostServerConfig.s_instance == null)
					{
						ProcessHostServerConfig.s_instance = new ProcessHostServerConfig();
					}
				}
			}
			return ProcessHostServerConfig.s_instance;
		}

		// Token: 0x06005860 RID: 22624 RVA: 0x001352E4 File Offset: 0x001334E4
		static ProcessHostServerConfig()
		{
			HttpRuntime.ForceStaticInit();
		}

		// Token: 0x06005861 RID: 22625 RVA: 0x001352F8 File Offset: 0x001334F8
		private ProcessHostServerConfig()
		{
			if (HostingEnvironment.SupportFunctions == null)
			{
				ProcessHostConfigUtils.InitStandaloneConfig();
			}
			else
			{
				IProcessHostSupportFunctions supportFunctions = HostingEnvironment.SupportFunctions;
				if (supportFunctions != null)
				{
					IntPtr nativeConfigurationSystem = supportFunctions.GetNativeConfigurationSystem();
					if (IntPtr.Zero != nativeConfigurationSystem)
					{
						UnsafeIISMethods.MgdSetNativeConfiguration(nativeConfigurationSystem);
					}
				}
			}
			this._siteNameForCurrentApplication = HostingEnvironment.SiteNameNoDemand;
			if (this._siteNameForCurrentApplication == null)
			{
				this._siteNameForCurrentApplication = ProcessHostConfigUtils.GetSiteNameFromId(1U);
			}
		}

		// Token: 0x06005862 RID: 22626 RVA: 0x0013535C File Offset: 0x0013355C
		string IServerConfig.GetSiteNameFromSiteID(string siteID)
		{
			uint num;
			if (!uint.TryParse(siteID, out num))
			{
				return string.Empty;
			}
			return ProcessHostConfigUtils.GetSiteNameFromId(num);
		}

		// Token: 0x06005863 RID: 22627 RVA: 0x00135380 File Offset: 0x00133580
		string IServerConfig.MapPath(IApplicationHost appHost, VirtualPath path)
		{
			string text = ((appHost == null) ? this._siteNameForCurrentApplication : appHost.GetSiteName());
			string text2 = ProcessHostConfigUtils.MapPathActual(text, path);
			if (FileUtil.IsSuspiciousPhysicalPath(text2))
			{
				throw new InvalidOperationException(SR.GetString("Cannot_map_path", new object[] { path.VirtualPathString }));
			}
			return text2;
		}

		// Token: 0x06005864 RID: 22628 RVA: 0x001353D0 File Offset: 0x001335D0
		string[] IServerConfig.GetVirtualSubdirs(VirtualPath path, bool inApp)
		{
			if (!inApp)
			{
				throw new NotSupportedException();
			}
			string virtualPathString = path.VirtualPathString;
			string[] array = null;
			int num = 0;
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			int num2 = 0;
			try
			{
				int num3 = 0;
				int num4 = UnsafeIISMethods.MgdGetAppCollection(IntPtr.Zero, this._siteNameForCurrentApplication, virtualPathString, out intPtr2, out num2, out intPtr, out num3);
				if (num4 < 0 || intPtr2 == IntPtr.Zero)
				{
					throw new InvalidOperationException(SR.GetString("Cant_Enumerate_NativeDirs", new object[] { num4 }));
				}
				string text = StringUtil.StringFromWCharPtr(intPtr2, num2);
				Marshal.FreeBSTR(intPtr2);
				intPtr2 = IntPtr.Zero;
				num2 = 0;
				array = new string[num3];
				int num5 = virtualPathString.Length;
				if (virtualPathString[num5 - 1] == '/')
				{
					num5--;
				}
				int length = text.Length;
				string text2 = ((num5 > length) ? virtualPathString.Substring(length, num5 - length) : string.Empty);
				uint num6 = 0U;
				while ((ulong)num6 < (ulong)((long)num3))
				{
					num4 = UnsafeIISMethods.MgdGetNextVPath(intPtr, num6, out intPtr2, out num2);
					if (num4 < 0 || intPtr2 == IntPtr.Zero)
					{
						throw new InvalidOperationException(SR.GetString("Cant_Enumerate_NativeDirs", new object[] { num4 }));
					}
					string text3 = ((num2 > 1) ? StringUtil.StringFromWCharPtr(intPtr2, num2) : null);
					Marshal.FreeBSTR(intPtr2);
					intPtr2 = IntPtr.Zero;
					num2 = 0;
					if (text3 != null && text3.Length > text2.Length)
					{
						if (text2.Length == 0)
						{
							if (text3.IndexOf('/', 1) == -1)
							{
								array[num++] = text3.Substring(1);
							}
						}
						else if (StringUtil.EqualsIgnoreCase(text2, 0, text3, 0, text2.Length))
						{
							int num7 = text3.IndexOf('/', 1 + text2.Length);
							if (num7 > -1)
							{
								array[num++] = text3.Substring(text2.Length + 1, num7 - text2.Length);
							}
							else
							{
								array[num++] = text3.Substring(text2.Length + 1);
							}
						}
					}
					num6 += 1U;
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.Release(intPtr);
					intPtr = IntPtr.Zero;
				}
				if (intPtr2 != IntPtr.Zero)
				{
					Marshal.FreeBSTR(intPtr2);
					intPtr2 = IntPtr.Zero;
				}
			}
			string[] array2 = null;
			if (num > 0)
			{
				array2 = new string[num];
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = array[i];
				}
			}
			return array2;
		}

		// Token: 0x06005865 RID: 22629 RVA: 0x00135660 File Offset: 0x00133860
		bool IServerConfig2.IsWithinApp(string virtualPath)
		{
			return UnsafeIISMethods.MgdIsWithinApp(IntPtr.Zero, this._siteNameForCurrentApplication, HttpRuntime.AppDomainAppVirtualPathString, virtualPath);
		}

		// Token: 0x06005866 RID: 22630 RVA: 0x00135678 File Offset: 0x00133878
		bool IServerConfig.GetUncUser(IApplicationHost appHost, VirtualPath path, out string username, out string password)
		{
			bool flag = false;
			username = null;
			password = null;
			IntPtr zero = IntPtr.Zero;
			int num = 0;
			IntPtr zero2 = IntPtr.Zero;
			int num2 = 0;
			try
			{
				if (UnsafeIISMethods.MgdGetVrPathCreds(IntPtr.Zero, appHost.GetSiteName(), path.VirtualPathString, out zero, out num, out zero2, out num2) == 0)
				{
					username = ((num > 0) ? StringUtil.StringFromWCharPtr(zero, num) : null);
					password = ((num2 > 0) ? StringUtil.StringFromWCharPtr(zero2, num2) : null);
					flag = !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password);
				}
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					Marshal.FreeBSTR(zero);
				}
				if (zero2 != IntPtr.Zero)
				{
					Marshal.FreeBSTR(zero2);
				}
			}
			return flag;
		}

		// Token: 0x06005867 RID: 22631 RVA: 0x00135738 File Offset: 0x00133938
		long IServerConfig.GetW3WPMemoryLimitInKB()
		{
			long num = 0L;
			int num2 = UnsafeIISMethods.MgdGetMemoryLimitKB(out num);
			if (num2 < 0)
			{
				return 0L;
			}
			return num;
		}

		// Token: 0x04002EF1 RID: 12017
		private static object s_initLock = new object();

		// Token: 0x04002EF2 RID: 12018
		private static ProcessHostServerConfig s_instance;

		// Token: 0x04002EF3 RID: 12019
		private string _siteNameForCurrentApplication;
	}
}
