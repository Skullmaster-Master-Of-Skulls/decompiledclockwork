using System;

namespace Microsoft.Exchange.WebServices.Dns
{
	/// <summary>
	///  DNS record types.
	/// </summary>
	// Token: 0x02000200 RID: 512
	internal enum DnsRecordType : ushort
	{
		/// <summary>
		///  RFC 1034/1035 Address Record
		/// </summary>        
		// Token: 0x04000DC3 RID: 3523
		A = 1,
		/// <summary>
		/// Canonical Name Record
		/// </summary>
		// Token: 0x04000DC4 RID: 3524
		CNAME = 5,
		/// <summary>
		/// Start of Authority Record
		/// </summary>
		// Token: 0x04000DC5 RID: 3525
		SOA,
		/// <summary>
		/// Pointer Record
		/// </summary>
		// Token: 0x04000DC6 RID: 3526
		PTR = 12,
		/// <summary>
		///  Mail Exchange Record
		/// </summary>
		// Token: 0x04000DC7 RID: 3527
		MX = 15,
		/// <summary>
		/// Text Record
		/// </summary>
		// Token: 0x04000DC8 RID: 3528
		TXT,
		/// <summary>
		///  RFC 1886 (IPv6 Address)
		/// </summary>
		// Token: 0x04000DC9 RID: 3529
		AAAA = 28,
		/// <summary>
		/// Service location - RFC 2052
		/// </summary>
		// Token: 0x04000DCA RID: 3530
		SRV = 33
	}
}
