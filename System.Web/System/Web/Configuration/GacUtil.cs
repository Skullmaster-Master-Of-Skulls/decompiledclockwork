using System;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x020006E5 RID: 1765
	internal sealed class GacUtil : IGac
	{
		// Token: 0x060054D8 RID: 21720 RVA: 0x00128624 File Offset: 0x00126824
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public void GacInstall(string assemblyPath)
		{
			IAssemblyCache assemblyCache = null;
			int num = NativeMethods.CreateAssemblyCache(out assemblyCache, 0U);
			if (num == 0)
			{
				num = assemblyCache.InstallAssembly(0U, assemblyPath, IntPtr.Zero);
			}
			if (num != 0)
			{
				throw new Exception(SR.GetString("Failed_gac_install"));
			}
		}

		// Token: 0x060054D9 RID: 21721 RVA: 0x00128660 File Offset: 0x00126860
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public bool GacUnInstall(string assemblyName)
		{
			IAssemblyCache assemblyCache = null;
			uint num = 0U;
			int num2 = NativeMethods.CreateAssemblyCache(out assemblyCache, 0U);
			if (num2 == 0)
			{
				num2 = assemblyCache.UninstallAssembly(0U, assemblyName, IntPtr.Zero, out num);
				if (num == 3U)
				{
					return false;
				}
			}
			if (num2 != 0)
			{
				throw new Exception(SR.GetString("Failed_gac_uninstall"));
			}
			return true;
		}
	}
}
