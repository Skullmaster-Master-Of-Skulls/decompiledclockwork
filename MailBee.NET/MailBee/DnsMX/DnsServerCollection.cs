using System;
using System.Security;
using a.g;

namespace MailBee.DnsMX
{
	/// <summary>
	/// Represents a sorted collection of <see cref="T:MailBee.DnsMX.DnsServer" /> objects.
	/// </summary>
	/// <remarks>When <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection is populated
	/// with at least one DNS server of higher priority than the top priority SMTP server in
	/// <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection (or if SMTP collection is empty),
	/// <see cref="T:MailBee.SmtpMail.Smtp" /> component will by default send e-mails in direct send mode
	/// (via MX lookup).</remarks>
	// Token: 0x02000579 RID: 1401
	[Serializable]
	public class DnsServerCollection : SortableByPriorityCollection
	{
		/// <summary>
		/// Gets or sets the element at the specified index.
		/// </summary>
		/// <param name="index">The zero-based index of the entry to get or set.</param>
		/// <value>The element at the specified index.</value>
		// Token: 0x170005C1 RID: 1473
		public DnsServer this[int index]
		{
			get
			{
				return (DnsServer)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>
		/// Adds a <see cref="T:MailBee.DnsMX.DnsServer" /> to the collection and sorts the collection
		/// according to the elements priorities.
		/// </summary>
		/// <param name="server">A <see cref="T:MailBee.DnsMX.DnsServer" /> to be added to the collection.
		/// The value cannot be a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <remarks>It's recommended to add elements from higher priority to lower priority.
		/// Thus, the elements will stay in the same order as they were added.</remarks>
		// Token: 0x06002E65 RID: 11877 RVA: 0x000DEA53 File Offset: 0x000DDA53
		public void Add(DnsServer server)
		{
			base.List.Add(server);
			base.SortByPriority();
		}

		/// <summary>
		/// Adds a top (0) priority DNS server under the specified IP address to the collection
		/// and sorts the collection according to the elements priorities.
		/// </summary>
		/// <param name="host">IP address of the DNS server to be added to the collection.
		/// The value cannot be a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>A reference to <see cref="T:MailBee.DnsMX.DnsServer" /> object which was created
		/// based on the given parameter values and then added to the collection.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="host" /> is not a valid IP address string.</exception>
		// Token: 0x06002E66 RID: 11878 RVA: 0x000DEA68 File Offset: 0x000DDA68
		public DnsServer Add(string host)
		{
			DnsServer dnsServer = new DnsServer(host);
			base.List.Add(dnsServer);
			base.SortByPriority();
			return dnsServer;
		}

		/// <summary>
		/// Adds a DNS server under the specified IP address and with a particular priority to the collection
		/// and sorts the collection according to the elements priorities.
		/// </summary>
		/// <param name="host">IP address of the DNS server to be added to the collection.
		/// The value cannot be a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <param name="priority">A preference of the DNS server. Lower values are preferred.</param>
		/// <returns>A reference to <see cref="T:MailBee.DnsMX.DnsServer" /> object which was created
		/// based on the given parameter values and then added to the collection.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="host" /> is not a valid IP address string.</exception>
		/// <remarks>It's recommended to add elements from higher priority to lower priority.
		/// Thus, the elements will stay in the same order as they were added.</remarks>
		// Token: 0x06002E67 RID: 11879 RVA: 0x000DEA90 File Offset: 0x000DDA90
		public DnsServer Add(string host, int priority)
		{
			DnsServer dnsServer = new DnsServer(host, priority);
			base.List.Add(dnsServer);
			base.SortByPriority();
			return dnsServer;
		}

		/// <summary>
		/// Removes the specified <see cref="T:MailBee.DnsMX.DnsServer" /> object from the collection.
		/// </summary>
		/// <param name="server">A reference to the <see cref="T:MailBee.DnsMX.DnsServer" /> object to be removed.</param>
		// Token: 0x06002E68 RID: 11880 RVA: 0x000DEAB9 File Offset: 0x000DDAB9
		public void Remove(DnsServer server)
		{
			base.List.Remove(server);
		}

		/// <summary>
		/// Clears and then populates the collection with <see cref="T:MailBee.DnsMX.DnsServer" /> objects by
		/// looking up the following sources:
		/// <list type="number">
		/// <item><description>"MailBee.DnsMX.DnsServerCollection" key in the config file (and/or <see cref="P:MailBee.Global.DnsServers" /> if it's not empty).</description></item>
		/// <item><description>Network interface.</description></item>
		/// <item><description>Windows registry.</description></item>
		/// <item><description>WMI database.</description></item>
		/// </list>
		/// This overload will skip DNS servers with IPv6 addresses and won't add root 8.8.8.8 and 8.8.4.4 servers. See <see cref="M:MailBee.DnsMX.DnsServerCollection.Autodetect(MailBee.DnsMX.DnsAutodetectOptions)" /> overload for more options.
		/// <seealso cref="T:MailBee.DnsMX.DnsAutodetectOptions" />
		/// </summary>
		/// <remarks>
		/// <para>
		/// Once at least one DNS server definition is found, these definitions are added to the collection
		/// as <see cref="T:MailBee.DnsMX.DnsServer" /> objects, and the method returns.</para>
		/// <para>You can find more information and code samples on MailBee DNS server autodetection
		/// mechanism in <see cref="T:MailBee.DnsMX.DnsAutodetectOptions" /> enumeration documentation.</para>
		/// <note>Network interface and WMI database search requires Full trust for MailBee assembly. If the current security setting is
		/// lower than Full trust, Network interface and WMI database search won't find any DNS server definitions.</note>
		/// </remarks>
		/// <returns><b>true</b> if at least one DNS server was found; otherwise, <b>false</b>.</returns>
		// Token: 0x06002E69 RID: 11881 RVA: 0x000DEAC7 File Offset: 0x000DDAC7
		public bool Autodetect()
		{
			return this.Autodetect(DnsAutodetectOptions.ConfigFiles | DnsAutodetectOptions.NetInterface | DnsAutodetectOptions.Registry | DnsAutodetectOptions.Wmi);
		}

		/// <summary>
		/// Clears and then populates the collection with <see cref="T:MailBee.DnsMX.DnsServer" /> objects by
		/// looking up the specified sources.
		/// <seealso cref="T:MailBee.DnsMX.DnsAutodetectOptions" />
		/// </summary>
		/// <param name="options">The sources to look DNS server definitons for.</param>
		/// <remarks>
		/// Once at least one DNS server definition is found, these definitions are added to the collection
		/// as <see cref="T:MailBee.DnsMX.DnsServer" /> objects, and the method returns.
		/// <note>WMI database search requires Full trust for MailBee assembly. If the current security setting is
		/// lower than Full trust, WMI database search won't find any DNS server definitions.</note>
		/// </remarks>
		/// <returns><b>true</b> if at least one DNS server was found; otherwise, <b>false</b>.</returns>
		// Token: 0x06002E6A RID: 11882 RVA: 0x000DEAD4 File Offset: 0x000DDAD4
		public bool Autodetect(DnsAutodetectOptions options)
		{
			int num = 0;
			bool flag = (options & DnsAutodetectOptions.AllowIPv6Servers) == DnsAutodetectOptions.None;
			base.Clear();
			if ((options & DnsAutodetectOptions.ConfigFiles) > DnsAutodetectOptions.None)
			{
				num = e.d(this, flag);
				if (Global.DnsServers.Count > 0)
				{
					foreach (object obj in Global.DnsServers)
					{
						DnsServer dnsServer = (DnsServer)obj;
						this.Add(dnsServer);
						num++;
					}
				}
			}
			if (num == 0 && (options & DnsAutodetectOptions.NetInterface) > DnsAutodetectOptions.None)
			{
				try
				{
					num = e.a(this, flag);
				}
				catch (SecurityException)
				{
				}
			}
			if (num == 0 && (options & DnsAutodetectOptions.Wmi) > DnsAutodetectOptions.None)
			{
				try
				{
					num = e.b(this, flag);
				}
				catch (SecurityException)
				{
				}
			}
			if (num == 0 && (options & DnsAutodetectOptions.Registry) > DnsAutodetectOptions.None)
			{
				num = e.c(this, flag);
			}
			if (num == 0 && (options & DnsAutodetectOptions.RootServers) > DnsAutodetectOptions.None)
			{
				num = e.a(this);
			}
			return num > 0;
		}
	}
}
