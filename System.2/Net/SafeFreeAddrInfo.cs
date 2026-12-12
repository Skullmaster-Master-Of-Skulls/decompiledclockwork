using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001E7 RID: 487
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeFreeAddrInfo : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012D4 RID: 4820 RVA: 0x00063D3C File Offset: 0x00061F3C
		private SafeFreeAddrInfo()
			: base(true)
		{
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x00063D45 File Offset: 0x00061F45
		internal static int GetAddrInfo(string nodename, string servicename, ref AddressInfo hints, out SafeFreeAddrInfo outAddrInfo)
		{
			return UnsafeNclNativeMethods.SafeNetHandlesXPOrLater.GetAddrInfoW(nodename, servicename, ref hints, out outAddrInfo);
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x00063D50 File Offset: 0x00061F50
		protected override bool ReleaseHandle()
		{
			UnsafeNclNativeMethods.SafeNetHandlesXPOrLater.freeaddrinfo(this.handle);
			return true;
		}

		// Token: 0x0400151A RID: 5402
		private const string WS2_32 = "ws2_32.dll";
	}
}
