using System;
using System.Runtime.InteropServices;

namespace System.Web.Hosting
{
	/// <summary>Provides ways to check on the state of a process.</summary>
	// Token: 0x020007DA RID: 2010
	[Guid("9d98b251-453e-44f6-9cec-8b5aed970129")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IProcessHostIdleAndHealthCheck
	{
		/// <summary>Gets the state of the application domain.</summary>
		/// <returns>
		///     <see langword="true" /> if the application domain is idle; otherwise, <see langword="false" />.</returns>
		// Token: 0x06006033 RID: 24627
		[return: MarshalAs(UnmanagedType.Bool)]
		bool IsIdle();

		/// <summary>Pings a process.</summary>
		/// <param name="callback">The callback to handle the ping response.</param>
		// Token: 0x06006034 RID: 24628
		void Ping(IProcessPingCallback callback);
	}
}
