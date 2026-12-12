using System;
using System.Net;
using System.Runtime.InteropServices;

namespace Microsoft.Exchange.WebServices.Dns
{
	/// <summary>
	/// Class that defined native Win32 DNS API methods
	/// </summary>
	// Token: 0x020001D8 RID: 472
	[ComVisible(false)]
	internal static class DnsNativeMethods
	{
		/// <summary>
		/// Call Win32 DNS API DnsQuery.
		/// </summary>
		/// <param name="pszName">Host name.</param>
		/// <param name="wType">DNS Record type.</param>
		/// <param name="options">DNS Query options.</param>
		/// <param name="aipServers">Array of DNS server IP addresses.</param>
		/// <param name="ppQueryResults">Query results.</param>
		/// <param name="pReserved">Reserved argument.</param>
		/// <returns>WIN32 status code</returns>
		/// <remarks>For aipServers, DnqQuery expects either null or an array of one IPv4 address.</remarks>
		// Token: 0x0600156C RID: 5484
		[DllImport("dnsapi.dll", CharSet = CharSet.Unicode, EntryPoint = "DnsQuery_W", ExactSpelling = true, SetLastError = true)]
		private static extern int DnsQuery([In] string pszName, DnsRecordType wType, DnsNativeMethods.DnsQueryOptions options, IntPtr aipServers, ref IntPtr ppQueryResults, int pReserved);

		/// <summary>
		/// Call Win32 DNS API DnsRecordListFree.
		/// </summary>
		/// <param name="ptrRecords">DNS records pointer</param>
		/// <param name="freeType">Record List Free type</param>
		// Token: 0x0600156D RID: 5485
		[DllImport("dnsapi.dll", CharSet = CharSet.Unicode)]
		private static extern void DnsRecordListFree([In] IntPtr ptrRecords, [In] DnsNativeMethods.FreeType freeType);

		/// <summary>
		/// Allocate the DNS server list.
		/// </summary>
		/// <param name="dnsServerAddress">The DNS server address (may be null).</param>
		/// <returns>Pointer to DNS server list (may be IntPtr.Zero).</returns>
		// Token: 0x0600156E RID: 5486 RVA: 0x0003C7A8 File Offset: 0x0003B7A8
		private static IntPtr AllocDnsServerList(IPAddress dnsServerAddress)
		{
			IntPtr intPtr = IntPtr.Zero;
			if (dnsServerAddress != null)
			{
				int num = BitConverter.ToInt32(dnsServerAddress.GetAddressBytes(), 0);
				DnsNativeMethods.DnsServerList dnsServerList;
				dnsServerList.AddressCount = 1;
				dnsServerList.ServerAddress = num;
				intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(dnsServerList));
				Marshal.StructureToPtr(dnsServerList, intPtr, false);
			}
			return intPtr;
		}

		/// <summary>
		/// Wrapper method to perform DNS Query.
		/// </summary>
		/// <remarks>Makes DnsQuery a little more palatable.</remarks>
		/// <param name="domain">The domain.</param>
		/// <param name="dnsServerAddress">IPAddress of DNS server (may be null) </param>
		/// <param name="recordType">Type of DNS dnsRecord.</param>
		/// <param name="ppQueryResults">Pointer to pointer to query results.</param>
		/// <returns>Win32 status code.</returns>
		// Token: 0x0600156F RID: 5487 RVA: 0x0003C7FC File Offset: 0x0003B7FC
		internal static int DnsQuery(string domain, IPAddress dnsServerAddress, DnsRecordType recordType, ref IntPtr ppQueryResults)
		{
			IntPtr intPtr = IntPtr.Zero;
			int num;
			try
			{
				intPtr = DnsNativeMethods.AllocDnsServerList(dnsServerAddress);
				num = DnsNativeMethods.DnsQuery(domain, recordType, DnsNativeMethods.DnsQueryOptions.DNS_QUERY_STANDARD, intPtr, ref ppQueryResults, 0);
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return num;
		}

		/// <summary>
		/// Free results from DnsQuery call.
		/// </summary>
		/// <remarks>Makes DnsRecordListFree a little more palatable.</remarks>
		/// <param name="ptrRecords">Pointer to records.</param>
		// Token: 0x06001570 RID: 5488 RVA: 0x0003C83C File Offset: 0x0003B83C
		internal static void FreeDnsQueryResults(IntPtr ptrRecords)
		{
			DnsNativeMethods.DnsRecordListFree(ptrRecords, DnsNativeMethods.FreeType.RecordList);
		}

		/// <summary>
		/// The Win32 dll from which to load DNS APIs.
		/// </summary>
		/// <remarks>
		/// DNSAPI.DLL has been part of the Win32 API since Win2K. Don't need to verify that the DLL exists.
		/// </remarks>
		// Token: 0x04000CFD RID: 3325
		private const string DNSAPI = "dnsapi.dll";

		/// <summary>
		/// Win32 memory free type enumeration.
		/// </summary>
		/// <remarks>Win32 defines other values for this enum but we don't uses them.</remarks>
		// Token: 0x020001D9 RID: 473
		private enum FreeType
		{
			/// <summary>
			/// The data freed is a Resource Record list, and includes subfields of the DNS_RECORD
			/// structure. Resources freed include structures returned by the DnsQuery and DnsRecordSetCopyEx functions.
			/// </summary>
			// Token: 0x04000CFF RID: 3327
			RecordList = 1
		}

		/// <summary>
		/// DNS Query options.
		/// </summary>
		/// <remarks>Win32 defines other values for this enum but we don't uses them.</remarks>
		// Token: 0x020001DA RID: 474
		private enum DnsQueryOptions
		{
			/// <summary>
			/// Default option.
			/// </summary>
			// Token: 0x04000D01 RID: 3329
			DNS_QUERY_STANDARD
		}

		/// <summary>
		/// Represents the native format of a DNS record returned by the Win32 DNS API
		/// </summary>
		// Token: 0x020001DB RID: 475
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct DnsServerList
		{
			// Token: 0x04000D02 RID: 3330
			public int AddressCount;

			// Token: 0x04000D03 RID: 3331
			public int ServerAddress;
		}
	}
}
