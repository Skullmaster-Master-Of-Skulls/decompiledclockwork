using System;
using a.g;

namespace MailBee.DnsMX
{
	/// <summary>
	/// Provides properties and methods which allow the developer to control whether and how
	/// MailBee will cache DNS MX (and some other) records when performing DNS MX lookup and TXT queries.
	/// <seealso cref="P:MailBee.SmtpMail.Smtp.DnsServers" />
	/// </summary>
	/// <remarks>
	/// <para>By default, DNS MX caching is enabled which may greatly increase performance of
	/// "direct send" operations which involve sending large amounts of e-mails directly to end
	/// recipients mail servers (without using SMTP relay server).</para>
	/// <para>MailBee also maintains TXT and PTR records cache. TXT records are used for DomainKeys sender verification (a sort of antispam technology).
	/// Checking PTR records (reverse DNS) of the IP address from which the e-mail came
	/// (extracted from <c>MailMessage.TimeStamps[0].From</c>) is another method of sender verification.</para>
	/// <note>DNS cache maintained by <see cref="T:MailBee.DnsMX.DnsCache" /> class is shared by all instances of
	/// <see cref="T:MailBee.SmtpMail.Smtp" /> objects within the application domain.</note>
	/// </remarks>
	// Token: 0x0200056E RID: 1390
	public class DnsCache
	{
		// Token: 0x06002E25 RID: 11813 RVA: 0x000DE51A File Offset: 0x000DD51A
		private DnsCache()
		{
		}

		/// <summary>
		/// Gets or sets the interval which specifies for how long DNS records in the cache remain actual.
		/// </summary>
		/// <value>Positive integer value which specifies the amount time (in minutes) to allow
		/// DNS records remain in the cache. The default value is 90 minutes.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><i>value</i> is negative or zero.</exception>
		/// <remarks>
		/// <para>By default, a DNS record in the cache considered be valid for 90 minutes since
		/// the moment it was added to the cache. Increasing <see cref="P:MailBee.DnsMX.DnsCache.Timeout" /> value may improve performance
		/// in the case if DNS records of recipient domains change rarely.</para>
		/// <para>In the case if all DNS records become invalid (for instance, after reconfiguration of the network)
		/// and the cache is no longer valid, the developer may manually initialize it by either running the application
		/// again or calling <see cref="M:MailBee.DnsMX.DnsCache.Clear" /> method to clear the DNS cache of the existing instance of the application.</para>
		/// </remarks>
		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06002E26 RID: 11814 RVA: 0x000DE522 File Offset: 0x000DD522
		// (set) Token: 0x06002E27 RID: 11815 RVA: 0x000DE529 File Offset: 0x000DD529
		public static int Timeout
		{
			get
			{
				return DnsCache.a;
			}
			set
			{
				if (value < 1)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				DnsCache.a = value;
			}
		}

		/// <summary>
		/// Gets or sets whether DNS records caching should be used.
		/// </summary>
		/// <value><b>true</b> if DNS records caching is enabled; otherwise, <b>false</b>. The default value is <b>true</b>.</value>
		/// <remarks>Under normal circumstances, disabling DNS caching is not recommended due to significant performance impact.
		/// However, this may help in troubleshooting.</remarks>
		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06002E28 RID: 11816 RVA: 0x000DE53D File Offset: 0x000DD53D
		// (set) Token: 0x06002E29 RID: 11817 RVA: 0x000DE544 File Offset: 0x000DD544
		public static bool Enabled
		{
			get
			{
				return DnsCache.b;
			}
			set
			{
				DnsCache.b = value;
			}
		}

		/// <summary>
		/// Removes all existing entries from the DNS cache.
		/// </summary>
		/// <remarks>This method is thread-safe.</remarks>
		// Token: 0x06002E2A RID: 11818 RVA: 0x000DE54C File Offset: 0x000DD54C
		public static void Clear()
		{
			object obj = DnsCache.c.a();
			lock (obj)
			{
				DnsCache.c.Clear();
			}
			obj = DnsCache.d.a();
			lock (obj)
			{
				DnsCache.d.Clear();
			}
			obj = DnsCache.e.a();
			lock (obj)
			{
				DnsCache.e.Clear();
			}
		}

		/// <summary>
		/// Gets the number of DNS records already in the cache.
		/// </summary>
		/// <value>An integer value specifying the number of DNS MX, TXT and PTR records already in the cache.
		/// The value is zero if the cache is empty.</value>
		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06002E2B RID: 11819 RVA: 0x000DE604 File Offset: 0x000DD604
		public static int Count
		{
			get
			{
				return DnsCache.c.Count + DnsCache.d.Count + DnsCache.e.Count;
			}
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x000DE626 File Offset: 0x000DD626
		internal static j a(h A_0)
		{
			if (A_0 == h.l)
			{
				return DnsCache.e;
			}
			if (A_0 != h.p)
			{
				return DnsCache.c;
			}
			return DnsCache.d;
		}

		/// <summary>
		/// Gets or sets the maximum number of seriated failures of the SMTP MX server required in order to consider
		/// the SMTP MX server down.
		/// </summary>
		/// <value>The number of seriated failures of the SMTP MX server which needs to be achieved in order to consider this server down.
		/// The default value is 1.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is less than 1.</exception>
		/// <remarks>
		/// <para>When making connections to SMTP MX servers, it may happen that the connection with the server
		/// cannot be temporarily established. However, the server may revert back to function shortly (on the next
		/// connection attempt or after certain time interval elapses).</para>
		/// <note>This property does not set the number of attempts to connect to the server prior to returning
		/// an error. It only sets whether MailBee should cache the information about bad status of the given
		/// SMTP MX server for subsequent sending of other e-mail messages if any. In other words,
		/// this property makes sense only if the application sends multiple messages, not just one.
		/// Also, this property will not have any effect if DNS MX caching is disabled (<see cref="P:MailBee.DnsMX.DnsCache.Enabled" /> is <b>false</b>).</note>
		/// <para>If the given SMTP MX server reached <see cref="P:MailBee.DnsMX.DnsCache.SmtpMXMaxFailureCount" /> number of seriated
		/// failures, MailBee won't try to connect to it until <see cref="P:MailBee.DnsMX.DnsCache.SmtpMXNextAttemptInterval" /> elapses.</para>
		/// </remarks>
		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06002E2D RID: 11821 RVA: 0x000DE645 File Offset: 0x000DD645
		// (set) Token: 0x06002E2E RID: 11822 RVA: 0x000DE64C File Offset: 0x000DD64C
		public static int SmtpMXMaxFailureCount
		{
			get
			{
				return DnsCache.f;
			}
			set
			{
				if (value < 1)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				DnsCache.f = value;
			}
		}

		/// <summary>
		/// Gets or sets the amount of time (in milliseconds) the failed SMTP MX server spends in quarantine.
		/// </summary>
		/// <value>The length of the period (in milliseconds) the failed SMTP MX server spends in quarantine. The default value is 1000 (1 second).</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is negative.</exception>
		/// <remarks>
		/// If the SMTP MX server could not be contacted <see cref="P:MailBee.DnsMX.DnsCache.SmtpMXMaxFailureCount" /> times,
		/// it's set in quarantine for <see cref="P:MailBee.DnsMX.DnsCache.SmtpMXNextAttemptInterval" /> milliseconds. During this interval,
		/// the server is not used (other servers used if any, or an error occurs if all the servers are in
		/// quarantine). When <see cref="P:MailBee.DnsMX.DnsCache.SmtpMXNextAttemptInterval" /> elapses, MailBee may try this server again. If it fails again, it's been
		/// put in quarantine again (this time, <see cref="P:MailBee.DnsMX.DnsCache.SmtpMXMaxFailureCount" /> will have no effect since the server is already known
		/// as dead).
		/// <note>This property will have no effect if DNS MX caching is disabled (<see cref="P:MailBee.DnsMX.DnsCache.Enabled" /> is <b>false</b>).</note>
		/// </remarks>
		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06002E2F RID: 11823 RVA: 0x000DE660 File Offset: 0x000DD660
		// (set) Token: 0x06002E30 RID: 11824 RVA: 0x000DE667 File Offset: 0x000DD667
		public static int SmtpMXNextAttemptInterval
		{
			get
			{
				return DnsCache.g;
			}
			set
			{
				if (value < 0)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				DnsCache.g = value;
			}
		}

		// Token: 0x04001FC4 RID: 8132
		private static int a = 90;

		// Token: 0x04001FC5 RID: 8133
		private static bool b = true;

		// Token: 0x04001FC6 RID: 8134
		private static j c = new j();

		// Token: 0x04001FC7 RID: 8135
		private static j d = new j();

		// Token: 0x04001FC8 RID: 8136
		private static j e = new j();

		// Token: 0x04001FC9 RID: 8137
		private static int f = 1;

		// Token: 0x04001FCA RID: 8138
		private static int g = 1000;
	}
}
