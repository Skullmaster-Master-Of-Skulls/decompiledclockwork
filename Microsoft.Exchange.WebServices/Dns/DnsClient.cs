using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using Microsoft.Exchange.WebServices.Data;

namespace Microsoft.Exchange.WebServices.Dns
{
	/// <summary>
	/// DNS Query client.
	/// </summary>
	// Token: 0x020001D7 RID: 471
	internal class DnsClient
	{
		/// <summary>
		/// Perform DNS Query.
		/// </summary>
		/// <typeparam name="T">DnsRecord type.</typeparam>
		/// <param name="domain">The domain.</param>
		/// <param name="dnsServerAddress">IPAddress of DNS server to use (may be null).</param>
		/// <returns>The DNS record list (never null but may be empty).</returns>
		// Token: 0x06001568 RID: 5480 RVA: 0x0003C668 File Offset: 0x0003B668
		internal static List<T> DnsQuery<T>(string domain, IPAddress dnsServerAddress) where T : DnsRecord, new()
		{
			List<T> list = new List<T>();
			DnsRecordType dnsRecordType = DnsClient.typeToDnsTypeMap.Member[typeof(T)];
			IntPtr zero = IntPtr.Zero;
			try
			{
				int num = DnsNativeMethods.DnsQuery(domain, dnsServerAddress, dnsRecordType, ref zero);
				if (num != 0)
				{
					throw new DnsException(num);
				}
				IntPtr intPtr = zero;
				while (!intPtr.Equals(IntPtr.Zero))
				{
					DnsRecordHeader dnsRecordHeader = (DnsRecordHeader)Marshal.PtrToStructure(intPtr, typeof(DnsRecordHeader));
					T t = new T();
					if (dnsRecordHeader.RecordType == t.RecordType)
					{
						t.Load(dnsRecordHeader, intPtr);
						list.Add(t);
					}
					intPtr = dnsRecordHeader.NextRecord;
				}
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					DnsNativeMethods.FreeDnsQueryResults(zero);
				}
			}
			return list;
		}

		/// <summary>
		/// Win32 successful operation.</summary>
		// Token: 0x04000CFA RID: 3322
		private const int Win32Success = 0;

		/// <summary>
		/// Map type of DnsRecord to DnsRecordType.
		/// </summary>
		// Token: 0x04000CFB RID: 3323
		private static LazyMember<Dictionary<Type, DnsRecordType>> typeToDnsTypeMap = new LazyMember<Dictionary<Type, DnsRecordType>>(() => new Dictionary<Type, DnsRecordType> { 
		{
			typeof(DnsSrvRecord),
			DnsRecordType.SRV
		} });
	}
}
