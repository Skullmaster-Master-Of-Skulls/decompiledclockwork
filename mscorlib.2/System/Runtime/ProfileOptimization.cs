using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime
{
	/// <summary>Improves the startup performance of application domains in applications that require the just-in-time (JIT) compiler by performing background compilation of methods that are likely to be executed, based on profiles created during previous compilations.</summary>
	// Token: 0x020006ED RID: 1773
	public static class ProfileOptimization
	{
		// Token: 0x0600500C RID: 20492
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("QCall", CharSet = CharSet.Unicode)]
		internal static extern void InternalSetProfileRoot(string directoryPath);

		// Token: 0x0600500D RID: 20493
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("QCall", CharSet = CharSet.Unicode)]
		internal static extern void InternalStartProfile(string profile, IntPtr ptrNativeAssemblyLoadContext);

		/// <summary>Enables optimization profiling for the current application domain, and sets the folder where the optimization profile files are stored. On a single-core computer, the method is ignored.</summary>
		/// <param name="directoryPath">The full path to the folder where profile files are stored for the current application domain.</param>
		// Token: 0x0600500E RID: 20494 RVA: 0x00119BE1 File Offset: 0x00117DE1
		[SecurityCritical]
		public static void SetProfileRoot(string directoryPath)
		{
			ProfileOptimization.InternalSetProfileRoot(directoryPath);
		}

		/// <summary>Starts just-in-time (JIT) compilation of the methods that were previously recorded in the specified profile file, on a background thread. Starts the process of recording current method use, which later overwrites the specified profile file.</summary>
		/// <param name="profile">The file name of the profile to use.</param>
		// Token: 0x0600500F RID: 20495 RVA: 0x00119BE9 File Offset: 0x00117DE9
		[SecurityCritical]
		public static void StartProfile(string profile)
		{
			ProfileOptimization.InternalStartProfile(profile, IntPtr.Zero);
		}
	}
}
