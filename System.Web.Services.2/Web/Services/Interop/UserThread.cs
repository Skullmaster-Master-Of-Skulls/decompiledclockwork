using System;
using System.Runtime.InteropServices;

namespace System.Web.Services.Interop
{
	// Token: 0x02000136 RID: 310
	[StructLayout(LayoutKind.Sequential)]
	internal class UserThread
	{
		// Token: 0x06000A41 RID: 2625 RVA: 0x00045B3D File Offset: 0x00043D3D
		internal UserThread()
		{
			this.pSidBuffer = 0;
			this.dwSidLen = 0;
			this.dwTid = 0;
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00045B5C File Offset: 0x00043D5C
		public override bool Equals(object obj)
		{
			if (!(obj is UserThread))
			{
				return false;
			}
			UserThread userThread = (UserThread)obj;
			return userThread.dwTid == this.dwTid && userThread.pSidBuffer == this.pSidBuffer && userThread.dwSidLen == this.dwSidLen;
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00045BA7 File Offset: 0x00043DA7
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04000619 RID: 1561
		internal int pSidBuffer;

		// Token: 0x0400061A RID: 1562
		internal int dwSidLen;

		// Token: 0x0400061B RID: 1563
		internal int dwTid;
	}
}
