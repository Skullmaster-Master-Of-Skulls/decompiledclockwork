using System;
using System.Globalization;
using System.Threading;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000832 RID: 2098
	internal static class CompilationLock
	{
		// Token: 0x0600640B RID: 25611 RVA: 0x0015EC8C File Offset: 0x0015CE8C
		internal static void GetLock(ref bool gotLock)
		{
			try
			{
			}
			finally
			{
				Monitor.Enter(BuildManager.TheBuildManager);
				CompilationLock._mutex.WaitOne();
				gotLock = true;
			}
		}

		// Token: 0x0600640C RID: 25612 RVA: 0x0015ECC4 File Offset: 0x0015CEC4
		internal static void ReleaseLock()
		{
			CompilationLock._mutex.ReleaseMutex();
			Monitor.Exit(BuildManager.TheBuildManager);
		}

		// Token: 0x040033D1 RID: 13265
		private static CompilationMutex _mutex = new CompilationMutex("CL" + StringUtil.GetNonRandomizedHashCode("CompilationLock" + HttpRuntime.AppDomainAppId.ToLower(CultureInfo.InvariantCulture), false).ToString("x", CultureInfo.InvariantCulture), "CompilationLock for " + HttpRuntime.AppDomainAppVirtualPath);
	}
}
