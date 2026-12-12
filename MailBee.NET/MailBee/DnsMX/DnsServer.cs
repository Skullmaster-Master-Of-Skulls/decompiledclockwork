using System;
using System.Net;
using a;

namespace MailBee.DnsMX
{
	/// <summary>
	/// Represents a DNS server to be queried about domain names of the Internet hosts.
	/// </summary>
	/// <remarks>
	/// <para>MailBee uses instances of this class in order to lookup MX records of the
	/// Internet hosts. For example, <see cref="T:MailBee.SmtpMail.Smtp" /> component can perform MX
	/// lookup queries in direct-send scenarios (sending e-mails without SMTP relay server).</para>
	/// <para>You can also perform DNS MX, TXT and PTR/rDNS queries expilicitly. See <see cref="T:MailBee.SmtpMail.Smtp" /> methods like
	/// <see cref="M:MailBee.SmtpMail.Smtp.GetMXHosts(System.String)" />, <see cref="M:MailBee.SmtpMail.Smtp.GetPtrData(System.String)" /> and <see cref="M:MailBee.SmtpMail.Smtp.GetTxtData(System.String)" /> for details.</para>
	/// <para><see cref="T:MailBee.AntiSpam.RblFilter" /> class uses DNS servers to query RBL databases.</para>
	/// </remarks>
	// Token: 0x02000578 RID: 1400
	[Serializable]
	public class DnsServer : ax
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.DnsMX.DnsServer" /> class with "127.0.0.1" (localhost) IP address,
		/// and assigns the top priority to this instance.
		/// </summary>
		/// <remarks>This constructor should not be used unless the DNS server is running on the same machine.</remarks>
		// Token: 0x06002E4E RID: 11854 RVA: 0x000DE814 File Offset: 0x000DD814
		public DnsServer()
			: this("127.0.0.1")
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.DnsMX.DnsServer" /> class with the given IP address string,
		/// and assigns the top priority to this instance.
		/// <seealso cref="T:MailBee.SortableByPriorityCollection" />
		/// </summary>
		/// <param name="host">IP address of the DNS server.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="host" /> is not a valid IP address string.</exception>
		/// <remarks>You can find more information on the server priority in
		/// <see cref="T:MailBee.SortableByPriorityCollection" /> class documentation.</remarks>
		// Token: 0x06002E4F RID: 11855 RVA: 0x000DE821 File Offset: 0x000DD821
		public DnsServer(string host)
			: this(host, 0)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.DnsMX.DnsServer" /> class with the given IP address string
		/// and priority value.
		/// <seealso cref="T:MailBee.SortableByPriorityCollection" />
		/// </summary>
		/// <param name="host">IP address of the DNS server.</param>
		/// <param name="priority">A preference of the DNS server. Lower values are preferred.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="host" /> is not a valid IP address string.</exception>
		/// <remarks>You can find more information on the server priority in
		/// <see cref="T:MailBee.SortableByPriorityCollection" /> class documentation.</remarks>
		// Token: 0x06002E50 RID: 11856 RVA: 0x000DE82C File Offset: 0x000DD82C
		public DnsServer(string host, int priority)
		{
			this.Host = host;
			this.m_failureCount = 0;
			this.m_putAside = false;
			this.m_priority = priority;
			this.m_udpRetryCount = 2;
			this.m_tryTcp = true;
			this.m_udpTimeout = 5000;
			this.m_tcpTimeout = 5000;
		}

		/// <summary>
		/// Gets or sets an IP address of the DNS server as string.
		/// </summary>
		/// <value>IP address of the DNS server.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><see cref="P:MailBee.DnsMX.DnsServer.Host" /> is not a valid IP address string.</exception>
		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06002E51 RID: 11857 RVA: 0x000DE87F File Offset: 0x000DD87F
		// (set) Token: 0x06002E52 RID: 11858 RVA: 0x000DE88C File Offset: 0x000DD88C
		public string Host
		{
			get
			{
				return this.m_ip.ToString();
			}
			set
			{
				try
				{
					this.m_ip = IPAddress.Parse(value);
				}
				catch (Exception)
				{
					throw new MailBeeInvalidArgumentException(20);
				}
			}
		}

		/// <summary>
		/// Gets an IP address of the DNS server as <see cref="T:System.Net.IPAddress" />.
		/// </summary>
		/// <value>IP address of the DNS server.</value>
		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06002E53 RID: 11859 RVA: 0x000DE8C0 File Offset: 0x000DD8C0
		public IPAddress IP
		{
			get
			{
				return this.m_ip;
			}
		}

		/// <summary>
		/// Gets the number of repeated failures of the DNS server.
		/// </summary>
		/// <value>The number of repeated failures of the DNS server. The default value is 0.</value>
		/// <remarks>You can find more information on how MailBee handles DNS server failures in
		/// <see cref="P:MailBee.Global.DnsMaxFailureCount" /> property documentation.</remarks>
		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06002E54 RID: 11860 RVA: 0x000DE8C8 File Offset: 0x000DD8C8
		public int FailureCount
		{
			get
			{
				return this.m_failureCount;
			}
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x000DE8D0 File Offset: 0x000DD8D0
		internal bool b()
		{
			return this.m_failureCount >= Global.DnsMaxFailureCount;
		}

		// Token: 0x06002E56 RID: 11862 RVA: 0x000DE8E2 File Offset: 0x000DD8E2
		internal bool c()
		{
			if (!this.m_putAside)
			{
				return false;
			}
			if (DateTime.Now < this.m_lastFailure.AddMilliseconds((double)Global.DnsNextAttemptInterval))
			{
				return true;
			}
			this.m_putAside = false;
			return true;
		}

		/// <summary>
		/// Resets failure count to 0.
		/// </summary>
		/// <remarks>MailBee calls method each time the DNS server properly responds.
		/// If, however, the DNS server was banned by MailBee due to multiple repeated failures,
		/// the developer may call this method to force MailBee to use the DNS server again.</remarks>
		// Token: 0x06002E57 RID: 11863 RVA: 0x000DE915 File Offset: 0x000DD915
		public void Reset()
		{
			this.m_failureCount = 0;
		}

		// Token: 0x06002E58 RID: 11864 RVA: 0x000DE920 File Offset: 0x000DD920
		internal void a()
		{
			lock (this)
			{
				if (this.m_putAside)
				{
					return;
				}
				this.m_failureCount++;
				if (this.m_failureCount < Global.DnsMaxFailureCount)
				{
					this.m_putAside = true;
				}
			}
			this.m_lastFailure = DateTime.Now;
		}

		/// <summary>
		/// Gets or sets a value of the preference of the DNS server. Lower values are preferred.
		/// <seealso cref="T:MailBee.SortableByPriorityCollection" />
		/// </summary>
		/// <value>An integer value in the range 0 to 999 indicating the preference of the DNS server.</value>
		/// <remarks>You can find more information on the server priority in
		/// <see cref="T:MailBee.SortableByPriorityCollection" /> class documentation.</remarks>
		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06002E59 RID: 11865 RVA: 0x000DE98C File Offset: 0x000DD98C
		// (set) Token: 0x06002E5A RID: 11866 RVA: 0x000DE994 File Offset: 0x000DD994
		public int Priority
		{
			get
			{
				return this.m_priority;
			}
			set
			{
				this.m_priority = value;
			}
		}

		/// <summary>
		/// Gets or sets a value of the maximum number of times to attempt to connect
		/// to the DNS server using the UDP protocol.
		/// </summary>
		/// <value>An integer value in the range 0 to 10 indicating the maximum number
		/// of times to attempt to connect to the DNS server using the UDP protocol.
		/// The default value is 2.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><see cref="P:MailBee.DnsMX.DnsServer.UdpRetryCount" />
		/// is less than 0 or greater than 10.</exception>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">An attempt to set this property to 0 when the current state of <see cref="T:MailBee.DnsMX.DnsServer" /> object denotes that
		/// DNS TCP queries are disabled (<see cref="P:MailBee.DnsMX.DnsServer.TryTcp" /> is <b>false</b>).</exception>
		/// <remarks>In case if UDP retry count exceeded, MailBee will also make yet another attempt via TCP (unless <see cref="P:MailBee.DnsMX.DnsServer.TryTcp" /> is <b>false</b>).</remarks>
		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06002E5B RID: 11867 RVA: 0x000DE99D File Offset: 0x000DD99D
		// (set) Token: 0x06002E5C RID: 11868 RVA: 0x000DE9A5 File Offset: 0x000DD9A5
		public int UdpRetryCount
		{
			get
			{
				return this.m_udpRetryCount;
			}
			set
			{
				if (value < 0 || value > 10)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				if (!this.m_tryTcp && value == 0)
				{
					throw new MailBeeInvalidStateException(20);
				}
				this.m_udpRetryCount = value;
			}
		}

		/// <summary>
		/// Gets or sets the amount of time (in milliseconds) the system will wait for UDP message to be sent or received
		/// before the operation times out.
		/// </summary>
		/// <value>The amount of time (in milliseconds) the system will wait for UDP message to be sent or received
		/// before the operation times out. The default value is 5000 (5 seconds).</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><see cref="P:MailBee.DnsMX.DnsServer.UdpTimeout" />
		/// is negative.</exception>
		/// <remarks> If you set the property with a value between 1 and 499, .NET Framework will internally use the value of 500.
		/// There is no way to have UDP timeout value less than 500 milliseconds.</remarks>
		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06002E5D RID: 11869 RVA: 0x000DE9D2 File Offset: 0x000DD9D2
		// (set) Token: 0x06002E5E RID: 11870 RVA: 0x000DE9DA File Offset: 0x000DD9DA
		public int UdpTimeout
		{
			get
			{
				return this.m_udpTimeout;
			}
			set
			{
				if (value < 0)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				this.m_udpTimeout = value;
			}
		}

		/// <summary>
		/// Gets or sets the amount of time (in milliseconds) the system will wait for TCP message to be sent or received
		/// before the operation times out.
		/// </summary>
		/// <value>The amount of time (in milliseconds) the system will wait for TCP message to be sent or received
		/// before the operation times out. The default value is 5000 (5 seconds).</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><see cref="P:MailBee.DnsMX.DnsServer.UdpTimeout" />
		/// is negative.</exception>
		/// <remarks> If you set the property with a value between 1 and 499, .NET Framework will internally use the value of 500.
		/// There is no way to have UDP timeout value less than 500 milliseconds.</remarks>
		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06002E5F RID: 11871 RVA: 0x000DE9EF File Offset: 0x000DD9EF
		// (set) Token: 0x06002E60 RID: 11872 RVA: 0x000DE9F7 File Offset: 0x000DD9F7
		public int TcpTimeout
		{
			get
			{
				return this.m_tcpTimeout;
			}
			set
			{
				if (value < 0)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				this.m_udpTimeout = value;
			}
		}

		/// <summary>
		/// Gets or sets if MailBee can make DNS queries via TCP.
		/// </summary>
		/// <value>If <b>true</b>, MailBee will also make DNS TCP query in case if DNS UDP query returned no data or if there was no UDP query at all;
		/// if <b>false</b>, only DNS UDP queries are allowed. The default is <b>true</b>.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">An attempt to set this property to <b>false</b> when the current state of <see cref="T:MailBee.DnsMX.DnsServer" /> object denotes that
		/// DNS UDP queries are disabled (<see cref="P:MailBee.DnsMX.DnsServer.UdpRetryCount" /> is 0).</exception>
		/// <remarks>
		/// <para>UDP always precedes TCP. TCP can only be tried if UDP fails or if UDP was disabled at all.</para>
		/// <para>For making DNS MX queries, leave this value <b>true</b> (some DNS servers like Google's 8.8.8.8 provide meaningful replies in TCP only). The same applies to DKIM/DomainKeys checks.</para>
		/// <para>For making DNS RBL queries (actually, DNS A requests), it's better to disable <see cref="P:MailBee.DnsMX.DnsServer.TryTcp" /> for performance sake. The nature of DNS RBL query
		/// is that if no requested A record is found, it simply means the respective IP address is not in the blacklist, it's not an error of any kind. Therefore retrying
		/// with TCP would be waste of resources.</para>
		/// <para>If DNS UDP queries are disabled (<see cref="P:MailBee.DnsMX.DnsServer.UdpRetryCount" /> is zero), this property must remain <b>true</b> (otherwise, neither TCP not UDP would be available for making a DNS query).</para>
		/// </remarks>
		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06002E61 RID: 11873 RVA: 0x000DEA0C File Offset: 0x000DDA0C
		// (set) Token: 0x06002E62 RID: 11874 RVA: 0x000DEA14 File Offset: 0x000DDA14
		public bool TryTcp
		{
			get
			{
				return this.m_tryTcp;
			}
			set
			{
				if (!value && this.m_udpRetryCount < 1)
				{
					throw new MailBeeInvalidStateException(20);
				}
				this.m_tryTcp = value;
			}
		}

		// Token: 0x04001FDA RID: 8154
		private IPAddress m_ip;

		// Token: 0x04001FDB RID: 8155
		private int m_failureCount;

		// Token: 0x04001FDC RID: 8156
		private int m_priority;

		// Token: 0x04001FDD RID: 8157
		private int m_udpRetryCount;

		// Token: 0x04001FDE RID: 8158
		private int m_udpTimeout;

		// Token: 0x04001FDF RID: 8159
		private int m_tcpTimeout;

		// Token: 0x04001FE0 RID: 8160
		private bool m_tryTcp;

		// Token: 0x04001FE1 RID: 8161
		private DateTime m_lastFailure;

		// Token: 0x04001FE2 RID: 8162
		private bool m_putAside;
	}
}
