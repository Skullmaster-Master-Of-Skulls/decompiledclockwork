using System;

namespace MailBee.DnsMX
{
	/// <summary>
	/// Lists DNS server known reply codes.
	/// </summary>
	// Token: 0x02000577 RID: 1399
	public enum DnsReplyCode
	{
		/// <summary>
		/// No error condition.
		/// </summary>
		// Token: 0x04001FD4 RID: 8148
		NoError,
		/// <summary>
		/// Format error - The name server was unable to interpret the query.
		/// </summary>
		// Token: 0x04001FD5 RID: 8149
		FormatError,
		/// <summary>
		/// Server failure - The name server was unable to process this query
		/// due to a problem with the name server.
		/// </summary>
		// Token: 0x04001FD6 RID: 8150
		ServerFailure,
		/// <summary>
		/// Name Error - Meaningful only for responses from an authoritative
		/// name server, this code signifies that the domain name referenced
		/// in the query does not exist.
		/// </summary>
		// Token: 0x04001FD7 RID: 8151
		NameError,
		/// <summary>
		/// Not Implemented - The name server does not support the requested kind of query.
		/// </summary>
		// Token: 0x04001FD8 RID: 8152
		NotImplemented,
		/// <summary>
		/// Refused - The name server refuses to perform the specified operation
		/// for policy reasons.
		/// </summary>
		// Token: 0x04001FD9 RID: 8153
		Refused
	}
}
