using System;
using System.Diagnostics;

namespace System.IO.Compression
{
	// Token: 0x02000419 RID: 1049
	internal class CompressionTracingSwitch : Switch
	{
		// Token: 0x06002750 RID: 10064 RVA: 0x000B558B File Offset: 0x000B378B
		internal CompressionTracingSwitch(string displayName, string description)
			: base(displayName, description)
		{
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06002751 RID: 10065 RVA: 0x000B5595 File Offset: 0x000B3795
		public static bool Verbose
		{
			get
			{
				return CompressionTracingSwitch.tracingSwitch.SwitchSetting >= 2;
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06002752 RID: 10066 RVA: 0x000B55A7 File Offset: 0x000B37A7
		public static bool Informational
		{
			get
			{
				return CompressionTracingSwitch.tracingSwitch.SwitchSetting >= 1;
			}
		}

		// Token: 0x0400214E RID: 8526
		internal static readonly CompressionTracingSwitch tracingSwitch = new CompressionTracingSwitch("CompressionSwitch", "Compression Library Tracing Switch");
	}
}
