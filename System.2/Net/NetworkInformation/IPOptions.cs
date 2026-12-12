using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002D4 RID: 724
	internal struct IPOptions
	{
		// Token: 0x060019AC RID: 6572 RVA: 0x0007DF38 File Offset: 0x0007C138
		internal IPOptions(PingOptions options)
		{
			this.ttl = 128;
			this.tos = 0;
			this.flags = 0;
			this.optionsSize = 0;
			this.optionsData = IntPtr.Zero;
			if (options != null)
			{
				this.ttl = (byte)options.Ttl;
				if (options.DontFragment)
				{
					this.flags = 2;
				}
			}
		}

		// Token: 0x04001A1C RID: 6684
		internal byte ttl;

		// Token: 0x04001A1D RID: 6685
		internal byte tos;

		// Token: 0x04001A1E RID: 6686
		internal byte flags;

		// Token: 0x04001A1F RID: 6687
		internal byte optionsSize;

		// Token: 0x04001A20 RID: 6688
		internal IntPtr optionsData;
	}
}
