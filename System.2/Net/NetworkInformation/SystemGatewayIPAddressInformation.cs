using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002AF RID: 687
	internal class SystemGatewayIPAddressInformation : GatewayIPAddressInformation
	{
		// Token: 0x0600198B RID: 6539 RVA: 0x0007DD01 File Offset: 0x0007BF01
		private SystemGatewayIPAddressInformation(IPAddress address)
		{
			this.address = address;
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x0600198C RID: 6540 RVA: 0x0007DD10 File Offset: 0x0007BF10
		public override IPAddress Address
		{
			get
			{
				return this.address;
			}
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x0007DD18 File Offset: 0x0007BF18
		internal static GatewayIPAddressInformationCollection ToGatewayIpAddressInformationCollection(IPAddressCollection addresses)
		{
			GatewayIPAddressInformationCollection gatewayIPAddressInformationCollection = new GatewayIPAddressInformationCollection();
			foreach (IPAddress ipaddress in addresses)
			{
				gatewayIPAddressInformationCollection.InternalAdd(new SystemGatewayIPAddressInformation(ipaddress));
			}
			return gatewayIPAddressInformationCollection;
		}

		// Token: 0x040018F6 RID: 6390
		private IPAddress address;
	}
}
