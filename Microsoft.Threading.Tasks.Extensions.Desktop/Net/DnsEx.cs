using System;
using System.Threading.Tasks;

namespace System.Net
{
	/// <summary>Provides asynchronous wrappers for the <see cref="T:System.Net.Dns" /> class.</summary>
	// Token: 0x02000004 RID: 4
	public static class DnsEx
	{
		/// <summary>Asynchronously returns the Internet Protocol (IP) addresses for the specified host.</summary>
		/// <param name="hostNameOrAddress">The host name or IP address to resolve.</param>
		/// <returns>An array of type System.Net.IPAddress that holds the IP addresses for the host specified.</returns>
		// Token: 0x0600004F RID: 79 RVA: 0x00003A2C File Offset: 0x00001C2C
		public static Task<IPAddress[]> GetHostAddressesAsync(string hostNameOrAddress)
		{
			return Task<IPAddress[]>.Factory.FromAsync<string>(new Func<string, AsyncCallback, object, IAsyncResult>(Dns.BeginGetHostAddresses), new Func<IAsyncResult, IPAddress[]>(Dns.EndGetHostAddresses), hostNameOrAddress, null);
		}

		/// <summary>Asynchronously resolves an IP address to an System.Net.IPHostEntry instance.</summary>
		/// <param name="address">The IP address to resolve.</param>
		/// <returns>An System.Net.IPHostEntry instance that contains address information about the host.</returns>
		// Token: 0x06000050 RID: 80 RVA: 0x00003A52 File Offset: 0x00001C52
		public static Task<IPHostEntry> GetHostEntryAsync(IPAddress address)
		{
			return Task<IPHostEntry>.Factory.FromAsync<IPAddress>(new Func<IPAddress, AsyncCallback, object, IAsyncResult>(Dns.BeginGetHostEntry), new Func<IAsyncResult, IPHostEntry>(Dns.EndGetHostEntry), address, null);
		}

		/// <summary>Asynchronously resolves an IP address to an System.Net.IPHostEntry instance.</summary>
		/// <param name="hostNameOrAddress">The host name or IP address to resolve.</param>
		/// <returns>An System.Net.IPHostEntry instance that contains address information about the host.</returns>
		// Token: 0x06000051 RID: 81 RVA: 0x00003A78 File Offset: 0x00001C78
		public static Task<IPHostEntry> GetHostEntryAsync(string hostNameOrAddress)
		{
			return Task<IPHostEntry>.Factory.FromAsync<string>(new Func<string, AsyncCallback, object, IAsyncResult>(Dns.BeginGetHostEntry), new Func<IAsyncResult, IPHostEntry>(Dns.EndGetHostEntry), hostNameOrAddress, null);
		}
	}
}
