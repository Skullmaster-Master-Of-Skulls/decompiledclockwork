using System;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002BB RID: 699
	internal struct IpSocketAddress
	{
		// Token: 0x060019A9 RID: 6569 RVA: 0x0007DE38 File Offset: 0x0007C038
		internal IPAddress MarshalIPAddress()
		{
			AddressFamily addressFamily = ((this.addressLength > 16) ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork);
			SocketAddress socketAddress = new SocketAddress(addressFamily, this.addressLength);
			Marshal.Copy(this.address, socketAddress.m_Buffer, 0, this.addressLength);
			return socketAddress.GetIPAddress();
		}

		// Token: 0x04001933 RID: 6451
		internal IntPtr address;

		// Token: 0x04001934 RID: 6452
		internal int addressLength;
	}
}
