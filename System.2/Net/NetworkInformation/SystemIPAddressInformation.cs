using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002F5 RID: 757
	internal class SystemIPAddressInformation : IPAddressInformation
	{
		// Token: 0x06001A93 RID: 6803 RVA: 0x000801B3 File Offset: 0x0007E3B3
		internal SystemIPAddressInformation(IPAddress address, AdapterAddressFlags flags)
		{
			this.address = address;
			this.transient = (flags & AdapterAddressFlags.Transient) > (AdapterAddressFlags)0;
			this.dnsEligible = (flags & AdapterAddressFlags.DnsEligible) > (AdapterAddressFlags)0;
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06001A94 RID: 6804 RVA: 0x000801E1 File Offset: 0x0007E3E1
		public override IPAddress Address
		{
			get
			{
				return this.address;
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001A95 RID: 6805 RVA: 0x000801E9 File Offset: 0x0007E3E9
		public override bool IsTransient
		{
			get
			{
				return this.transient;
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001A96 RID: 6806 RVA: 0x000801F1 File Offset: 0x0007E3F1
		public override bool IsDnsEligible
		{
			get
			{
				return this.dnsEligible;
			}
		}

		// Token: 0x04001A94 RID: 6804
		private IPAddress address;

		// Token: 0x04001A95 RID: 6805
		internal bool transient;

		// Token: 0x04001A96 RID: 6806
		internal bool dnsEligible = true;
	}
}
