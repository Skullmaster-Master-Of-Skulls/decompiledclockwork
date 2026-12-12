using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020001F9 RID: 505
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct SSPIHandle
	{
		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06001316 RID: 4886 RVA: 0x000645A9 File Offset: 0x000627A9
		public bool IsZero
		{
			get
			{
				return this.HandleHi == IntPtr.Zero && this.HandleLo == IntPtr.Zero;
			}
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x000645CF File Offset: 0x000627CF
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		internal void SetToInvalid()
		{
			this.HandleHi = IntPtr.Zero;
			this.HandleLo = IntPtr.Zero;
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x000645E7 File Offset: 0x000627E7
		public override string ToString()
		{
			return this.HandleHi.ToString("x") + ":" + this.HandleLo.ToString("x");
		}

		// Token: 0x04001537 RID: 5431
		private IntPtr HandleHi;

		// Token: 0x04001538 RID: 5432
		private IntPtr HandleLo;
	}
}
