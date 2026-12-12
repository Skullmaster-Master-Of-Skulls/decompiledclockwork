using System;
using System.Runtime.InteropServices;

namespace System.Net.Mail
{
	// Token: 0x02000261 RID: 609
	[StructLayout(LayoutKind.Sequential)]
	internal class _METADATA_HANDLE_INFO
	{
		// Token: 0x060016ED RID: 5869 RVA: 0x0007606E File Offset: 0x0007426E
		private _METADATA_HANDLE_INFO()
		{
			this.dwMDPermissions = 0;
			this.dwMDSystemChangeNumber = 0;
		}

		// Token: 0x0400177E RID: 6014
		internal int dwMDPermissions;

		// Token: 0x0400177F RID: 6015
		internal int dwMDSystemChangeNumber;
	}
}
