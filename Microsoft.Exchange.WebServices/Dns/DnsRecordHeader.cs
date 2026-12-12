using System;
using System.Runtime.InteropServices;

namespace Microsoft.Exchange.WebServices.Dns
{
	/// <summary>
	///  Represents the native format of a DNS record returned by the Win32 DNS API
	/// </summary>
	// Token: 0x020001DD RID: 477
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct DnsRecordHeader
	{
		/// <summary>
		/// Pointer to the next DNS dnsRecord.
		/// </summary>
		// Token: 0x04000D06 RID: 3334
		internal IntPtr NextRecord;

		/// <summary>
		/// Domain name of the dnsRecord set to be updated.
		/// </summary>
		// Token: 0x04000D07 RID: 3335
		internal string Name;

		/// <summary>The type of the current dnsRecord.</summary>
		// Token: 0x04000D08 RID: 3336
		internal DnsRecordType RecordType;

		/// <summary>Length of the data, in bytes. </summary>
		// Token: 0x04000D09 RID: 3337
		internal ushort DataLength;

		/// <summary>
		/// Flags used in the structure, in the form of a bit-wise DWORD.
		/// </summary>
		// Token: 0x04000D0A RID: 3338
		internal uint Flags;

		/// <summary>
		/// Time to live, in seconds
		/// </summary>
		// Token: 0x04000D0B RID: 3339
		internal uint Ttl;

		/// <summary>
		/// Reserved for future use.
		/// </summary>
		// Token: 0x04000D0C RID: 3340
		internal uint Reserved;
	}
}
