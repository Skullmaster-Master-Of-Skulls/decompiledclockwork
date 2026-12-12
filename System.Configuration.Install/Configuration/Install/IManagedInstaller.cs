using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Install
{
	/// <summary>Provides an interface for a managed installer.</summary>
	// Token: 0x0200000C RID: 12
	[Guid("1E233FE7-C16D-4512-8C3B-2E9988F08D38")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IManagedInstaller
	{
		/// <summary>Executes a managed installation.</summary>
		/// <param name="commandLine">The command line that specifies the installation.</param>
		/// <param name="hInstall">The handle to the installation.</param>
		/// <returns>The return code for installutil.exe. A successful installation returns 0. Other values indicate failure.</returns>
		// Token: 0x06000042 RID: 66
		[return: MarshalAs(UnmanagedType.I4)]
		int ManagedInstall([MarshalAs(UnmanagedType.BStr)] [In] string commandLine, [MarshalAs(UnmanagedType.I4)] [In] int hInstall);
	}
}
