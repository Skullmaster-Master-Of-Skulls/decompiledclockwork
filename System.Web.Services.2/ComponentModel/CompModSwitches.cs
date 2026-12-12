using System;
using System.Diagnostics;

namespace System.ComponentModel
{
	// Token: 0x02000137 RID: 311
	internal sealed class CompModSwitches
	{
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x00045BAF File Offset: 0x00043DAF
		public static BooleanSwitch DisableRemoteDebugging
		{
			get
			{
				if (CompModSwitches.disableRemoteDebugging == null)
				{
					CompModSwitches.disableRemoteDebugging = new BooleanSwitch("Remote.Disable", "Disable remote debugging for web methods.");
				}
				return CompModSwitches.disableRemoteDebugging;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x00045BD1 File Offset: 0x00043DD1
		public static TraceSwitch DynamicDiscoverySearcher
		{
			get
			{
				if (CompModSwitches.dynamicDiscoSearcher == null)
				{
					CompModSwitches.dynamicDiscoSearcher = new TraceSwitch("DynamicDiscoverySearcher", "Enable tracing for the DynamicDiscoverySearcher class.");
				}
				return CompModSwitches.dynamicDiscoSearcher;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x00045BF3 File Offset: 0x00043DF3
		public static BooleanSwitch DynamicDiscoveryVirtualSearch
		{
			get
			{
				if (CompModSwitches.dynamicDiscoVirtualSearch == null)
				{
					CompModSwitches.dynamicDiscoVirtualSearch = new BooleanSwitch("DynamicDiscoveryVirtualSearch", "Force virtual search for DiscoveryRequestHandler class.");
				}
				return CompModSwitches.dynamicDiscoVirtualSearch;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x00045C15 File Offset: 0x00043E15
		public static TraceSwitch Remote
		{
			get
			{
				if (CompModSwitches.remote == null)
				{
					CompModSwitches.remote = new TraceSwitch("Microsoft.WFC.Remote", "Enable tracing for remote method calls.");
				}
				return CompModSwitches.remote;
			}
		}

		// Token: 0x0400061C RID: 1564
		private static BooleanSwitch dynamicDiscoVirtualSearch;

		// Token: 0x0400061D RID: 1565
		private static TraceSwitch dynamicDiscoSearcher;

		// Token: 0x0400061E RID: 1566
		private static BooleanSwitch disableRemoteDebugging;

		// Token: 0x0400061F RID: 1567
		private static TraceSwitch remote;
	}
}
