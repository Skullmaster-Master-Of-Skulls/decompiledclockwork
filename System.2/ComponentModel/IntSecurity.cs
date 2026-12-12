using System;
using System.IO;
using System.Security;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200056F RID: 1391
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	internal static class IntSecurity
	{
		// Token: 0x060033BA RID: 13242 RVA: 0x000E3844 File Offset: 0x000E1A44
		public static string UnsafeGetFullPath(string fileName)
		{
			string text = fileName;
			new FileIOPermission(PermissionState.None)
			{
				AllFiles = FileIOPermissionAccess.PathDiscovery
			}.Assert();
			try
			{
				text = Path.GetFullPath(fileName);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return text;
		}

		// Token: 0x040029A7 RID: 10663
		public static readonly CodeAccessPermission UnmanagedCode = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);

		// Token: 0x040029A8 RID: 10664
		public static readonly CodeAccessPermission FullReflection = new ReflectionPermission(PermissionState.Unrestricted);
	}
}
