using System;
using System.Runtime.InteropServices;

namespace Microsoft.Azure
{
	// Token: 0x02000005 RID: 5
	internal static class NativeMethods
	{
		// Token: 0x06000015 RID: 21
		[DllImport("fusion.dll")]
		private static extern int CreateAssemblyCache(out NativeMethods.IAssemblyCache ppAsmCache, int reserved);

		// Token: 0x06000016 RID: 22 RVA: 0x00002568 File Offset: 0x00000768
		public static string GetAssemblyPath(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			NativeMethods.AssemblyInfo assemblyInfo = default(NativeMethods.AssemblyInfo);
			assemblyInfo.cchBuffer = 1024;
			assemblyInfo.currentAssemblyPath = new string('\0', assemblyInfo.cchBuffer);
			NativeMethods.IAssemblyCache assemblyCache;
			if (NativeMethods.CreateAssemblyCache(out assemblyCache, 0) >= 0 && assemblyCache.QueryAssemblyInfo(0, name, ref assemblyInfo) < 0)
			{
				return null;
			}
			return assemblyInfo.currentAssemblyPath;
		}

		// Token: 0x0400000C RID: 12
		private const int AssemblyPathMax = 1024;

		// Token: 0x02000007 RID: 7
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("e707dcde-d1cd-11d2-bab9-00c04f8eceae")]
		[ComImport]
		private interface IAssemblyCache
		{
			// Token: 0x0600001C RID: 28
			void Reserved0();

			// Token: 0x0600001D RID: 29
			[PreserveSig]
			int QueryAssemblyInfo(int flags, [MarshalAs(UnmanagedType.LPWStr)] string assemblyName, ref NativeMethods.AssemblyInfo assemblyInfo);
		}

		// Token: 0x02000008 RID: 8
		private struct AssemblyInfo
		{
			// Token: 0x04000011 RID: 17
			public int cbAssemblyInfo;

			// Token: 0x04000012 RID: 18
			public int assemblyFlags;

			// Token: 0x04000013 RID: 19
			public long assemblySizeInKB;

			// Token: 0x04000014 RID: 20
			[MarshalAs(UnmanagedType.LPWStr)]
			public string currentAssemblyPath;

			// Token: 0x04000015 RID: 21
			public int cchBuffer;
		}
	}
}
