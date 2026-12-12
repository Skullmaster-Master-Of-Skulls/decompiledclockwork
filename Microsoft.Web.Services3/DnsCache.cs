using System;
using System.Collections.Generic;
using System.Net;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200002B RID: 43
	internal class DnsCache
	{
		// Token: 0x06000183 RID: 387 RVA: 0x0000725F File Offset: 0x0000625F
		internal static string GetHostName()
		{
			if (DnsCache._localhostName == null)
			{
				DnsCache._localhostName = Dns.GetHostName();
			}
			return DnsCache._localhostName;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00007278 File Offset: 0x00006278
		internal static IPHostEntry GetHostEntry(string hostNameOrAddress)
		{
			IPHostEntry iphostEntry = null;
			if (!DnsCache._hostEntriesByName.TryGetValue(hostNameOrAddress, out iphostEntry))
			{
				if (DnsCache._hostEntriesByName.Count >= 1024)
				{
					DnsCache._hostEntriesByName.Clear();
				}
				iphostEntry = Dns.GetHostEntry(hostNameOrAddress);
				DnsCache._hostEntriesByName[hostNameOrAddress] = iphostEntry;
			}
			return iphostEntry;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000072C8 File Offset: 0x000062C8
		internal static IPHostEntry GetHostEntry(IPAddress address)
		{
			IPHostEntry iphostEntry = null;
			if (!DnsCache._hostEntriesByAddress.TryGetValue(address, out iphostEntry))
			{
				if (DnsCache._hostEntriesByAddress.Count >= 1024)
				{
					DnsCache._hostEntriesByAddress.Clear();
				}
				iphostEntry = Dns.GetHostEntry(address);
				DnsCache._hostEntriesByAddress[address] = iphostEntry;
			}
			return iphostEntry;
		}

		// Token: 0x0400035C RID: 860
		private const int _limit = 1024;

		// Token: 0x0400035D RID: 861
		private static string _localhostName = null;

		// Token: 0x0400035E RID: 862
		private static Dictionary<string, IPHostEntry> _hostEntriesByName = new Dictionary<string, IPHostEntry>();

		// Token: 0x0400035F RID: 863
		private static Dictionary<IPAddress, IPHostEntry> _hostEntriesByAddress = new Dictionary<IPAddress, IPHostEntry>();
	}
}
