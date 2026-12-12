using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography
{
	// Token: 0x0200045B RID: 1115
	internal sealed class SafeCryptMsgHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x0600296C RID: 10604 RVA: 0x000BC399 File Offset: 0x000BA599
		private SafeCryptMsgHandle()
			: base(true)
		{
		}

		// Token: 0x0600296D RID: 10605 RVA: 0x000BC3A2 File Offset: 0x000BA5A2
		internal SafeCryptMsgHandle(IntPtr handle)
			: base(true)
		{
			base.SetHandle(handle);
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x0600296E RID: 10606 RVA: 0x000BC3B4 File Offset: 0x000BA5B4
		internal static SafeCryptMsgHandle InvalidHandle
		{
			get
			{
				SafeCryptMsgHandle safeCryptMsgHandle = new SafeCryptMsgHandle(IntPtr.Zero);
				GC.SuppressFinalize(safeCryptMsgHandle);
				return safeCryptMsgHandle;
			}
		}

		// Token: 0x0600296F RID: 10607
		[SuppressUnmanagedCodeSecurity]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("crypt32.dll", SetLastError = true)]
		private static extern bool CryptMsgClose(IntPtr handle);

		// Token: 0x06002970 RID: 10608 RVA: 0x000BC3D3 File Offset: 0x000BA5D3
		protected override bool ReleaseHandle()
		{
			return SafeCryptMsgHandle.CryptMsgClose(this.handle);
		}
	}
}
