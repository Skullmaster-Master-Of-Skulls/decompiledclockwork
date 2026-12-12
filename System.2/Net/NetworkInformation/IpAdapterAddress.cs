using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002BC RID: 700
	internal struct IpAdapterAddress
	{
		// Token: 0x060019AA RID: 6570 RVA: 0x0007DE80 File Offset: 0x0007C080
		internal static IPAddressCollection MarshalIpAddressCollection(IntPtr ptr)
		{
			IPAddressCollection ipaddressCollection = new IPAddressCollection();
			while (ptr != IntPtr.Zero)
			{
				IpAdapterAddress ipAdapterAddress = (IpAdapterAddress)Marshal.PtrToStructure(ptr, typeof(IpAdapterAddress));
				IPAddress ipaddress = ipAdapterAddress.address.MarshalIPAddress();
				ipaddressCollection.InternalAdd(ipaddress);
				ptr = ipAdapterAddress.next;
			}
			return ipaddressCollection;
		}

		// Token: 0x060019AB RID: 6571 RVA: 0x0007DED8 File Offset: 0x0007C0D8
		internal static IPAddressInformationCollection MarshalIpAddressInformationCollection(IntPtr ptr)
		{
			IPAddressInformationCollection ipaddressInformationCollection = new IPAddressInformationCollection();
			while (ptr != IntPtr.Zero)
			{
				IpAdapterAddress ipAdapterAddress = (IpAdapterAddress)Marshal.PtrToStructure(ptr, typeof(IpAdapterAddress));
				IPAddress ipaddress = ipAdapterAddress.address.MarshalIPAddress();
				ipaddressInformationCollection.InternalAdd(new SystemIPAddressInformation(ipaddress, ipAdapterAddress.flags));
				ptr = ipAdapterAddress.next;
			}
			return ipaddressInformationCollection;
		}

		// Token: 0x04001935 RID: 6453
		internal uint length;

		// Token: 0x04001936 RID: 6454
		internal AdapterAddressFlags flags;

		// Token: 0x04001937 RID: 6455
		internal IntPtr next;

		// Token: 0x04001938 RID: 6456
		internal IpSocketAddress address;
	}
}
