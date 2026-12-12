using System;
using System.Runtime.Serialization;
using a;

namespace MailBee.DnsMX
{
	/// <summary>
	/// The exception that is thrown if the DNS server returned no records of A type for the given host name.
	/// </summary>
	/// <remarks>Due to distributed nature of Internet domains database, DNS servers are usually capable of
	/// immediate lookup of DNS records only for a limited subset of Internet domains. In order to lookup
	/// DNS records for domains belonging to external networks, a DNS server must be capable of DNS recursion
	/// which is a process of querying DNS server of higher level in the case when the current DNS server cannot find the
	/// requested resource in its local database. If the DNS server does not support recursion, it's
	/// practically useless since such server can serve only very restricted set of domains.</remarks>
	// Token: 0x02000574 RID: 1396
	[Serializable]
	public class MailBeeDnsLackOfRecursionException : MailBeeDnsProtocolException
	{
		// Token: 0x06002E44 RID: 11844 RVA: 0x000DE751 File Offset: 0x000DD751
		internal MailBeeDnsLackOfRecursionException(int A_0, ai A_1, string A_2)
			: base(A_0, A_1, A_2)
		{
		}

		// Token: 0x06002E45 RID: 11845 RVA: 0x000DE75C File Offset: 0x000DD75C
		protected MailBeeDnsLackOfRecursionException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
