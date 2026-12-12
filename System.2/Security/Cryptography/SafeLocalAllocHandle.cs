using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography
{
	// Token: 0x02000457 RID: 1111
	internal sealed class SafeLocalAllocHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06002958 RID: 10584 RVA: 0x000BC271 File Offset: 0x000BA471
		private SafeLocalAllocHandle()
			: base(true)
		{
		}

		// Token: 0x06002959 RID: 10585 RVA: 0x000BC27A File Offset: 0x000BA47A
		internal SafeLocalAllocHandle(IntPtr handle)
			: base(true)
		{
			base.SetHandle(handle);
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x0600295A RID: 10586 RVA: 0x000BC28C File Offset: 0x000BA48C
		internal static SafeLocalAllocHandle InvalidHandle
		{
			get
			{
				SafeLocalAllocHandle safeLocalAllocHandle = new SafeLocalAllocHandle(IntPtr.Zero);
				GC.SuppressFinalize(safeLocalAllocHandle);
				return safeLocalAllocHandle;
			}
		}

		// Token: 0x0600295B RID: 10587
		[SuppressUnmanagedCodeSecurity]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern IntPtr LocalFree(IntPtr handle);

		// Token: 0x0600295C RID: 10588 RVA: 0x000BC2AB File Offset: 0x000BA4AB
		protected override bool ReleaseHandle()
		{
			return SafeLocalAllocHandle.LocalFree(this.handle) == IntPtr.Zero;
		}
	}
}
