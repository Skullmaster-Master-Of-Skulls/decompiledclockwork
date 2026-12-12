using System;
using System.Net;

namespace Renci.SshNet.Abstractions
{
	// Token: 0x02000116 RID: 278
	internal static class DnsAbstraction
	{
		/// <summary>
		/// Returns the Internet Protocol (IP) addresses for the specified host.
		/// </summary>
		/// <param name="hostNameOrAddress">The host name or IP address to resolve</param>
		/// <returns>
		/// An array of type <see cref="T:System.Net.IPAddress" /> that holds the IP addresses for the host that
		/// is specified by the <paramref name="hostNameOrAddress" /> parameter.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="hostNameOrAddress" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error is encountered when resolving <paramref name="hostNameOrAddress" />.</exception>
		// Token: 0x06000C0F RID: 3087 RVA: 0x000271B9 File Offset: 0x000253B9
		public static IPAddress[] GetHostAddresses(string hostNameOrAddress)
		{
			return Dns.GetHostAddresses(hostNameOrAddress);
		}
	}
}
