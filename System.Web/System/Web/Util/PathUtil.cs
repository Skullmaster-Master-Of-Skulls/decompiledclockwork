using System;
using System.IO;
using System.Security.Permissions;

namespace System.Web.Util
{
	// Token: 0x020001D9 RID: 473
	internal static class PathUtil
	{
		// Token: 0x06001796 RID: 6038 RVA: 0x00049EBA File Offset: 0x000480BA
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		private static string GetSystem32Path()
		{
			return Environment.GetFolderPath(Environment.SpecialFolder.System);
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x00049EC3 File Offset: 0x000480C3
		internal static string GetSystemDllFullPath(string filename)
		{
			return Path.Combine(PathUtil._system32Path, filename);
		}

		// Token: 0x0400171D RID: 5917
		private static string _system32Path = PathUtil.GetSystem32Path();
	}
}
