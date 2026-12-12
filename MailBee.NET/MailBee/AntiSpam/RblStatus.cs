using System;

namespace MailBee.AntiSpam
{
	/// <summary>
	/// Represents a status of an IP address in a DNS RBL database.
	/// </summary>
	/// <remarks>
	/// <para>Methods like <see cref="M:MailBee.AntiSpam.RblFilter.GetRblStatusesOfIPAddress(System.String,System.String[])" /> which query a number of RBLs regarding an IP address
	/// return a collection of <see cref="T:MailBee.AntiSpam.RblStatus" /> objects where each object represents a status for each RBL.</para>
	/// </remarks>
	/// <example>See example in <see cref="M:MailBee.AntiSpam.RblFilter.GetRblStatusesOfMailOriginatingIPAddress(MailBee.Mime.MailMessage,System.Int32,System.String[])" /> topic.</example>
	// Token: 0x0200012D RID: 301
	public class RblStatus
	{
		// Token: 0x060009AA RID: 2474 RVA: 0x0002D1E5 File Offset: 0x0002C1E5
		internal RblStatus(string A_0, bool A_1, string A_2)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = false;
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x0002D209 File Offset: 0x0002C209
		internal RblStatus(string A_0)
		{
			this.a = A_0;
			this.b = false;
			this.c = null;
			this.d = true;
		}

		/// <summary>
		/// Gets the DNS RBL host name.
		/// </summary>
		/// <value>The DNS RBL database host name. Cannot be a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</value>
		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x0002D22D File Offset: 0x0002C22D
		public string RblHost
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the reply from the DNS RBL with extra details regarding the reason of the IP address being blacklisted.
		/// </summary>
		/// <value>The contents of A record which is associated with the given IP address in the specified RBL, or a null reference (<b>Nothing</b> in Visual Basic) if not available.</value>
		/// <remarks>
		/// <para>This value can only be available if <see cref="P:MailBee.AntiSpam.RblStatus.IsIPAddressInRbl" /> is <b>true</b> (the IP address is blacklisted). If the IP is blacklisted, this means the corresponding A record
		/// does exist for the given IP address. This property returns the contents of this record (in the form of an IPv4 address, usually something like "127.0.0.3", etc).</para>
		/// <para>The exact meaning of these records depends on each particular RBL. Refer to your RBL documentation to find out more.
		/// For instance, return codes of the popular Spamhaus Zen RBL can be found at <a href="https://www.spamhaus.org/zen/">https://www.spamhaus.org/zen/</a>.</para>
		/// <note>The IP address string returned by this property does not denote any real IP address. It's just the requirement that A records must represent IP addresses. So treat them just like
		/// error codes.</note>
		/// </remarks>
		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x0002D235 File Offset: 0x0002C235
		public string RblReplyText
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Denotes if the IP address is blacklisted by the given DNS RBL.
		/// </summary>
		/// <value><b>true</b> if the given IP address is blacklisted, <b>false</b> if the IP address is not on the blacklist or there was an error during the DNS query.</value>
		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x0002D23D File Offset: 0x0002C23D
		public bool IsIPAddressInRbl
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Denotes if an error occurred when making the DNS query to the RBL server.
		/// </summary>
		/// <value><b>true</b> if all attempts to make a DNS query to the RBL server failed; othwerwise, <b>false</b>.</value>
		/// <remarks>
		/// <para>MailBee can make multiple attempts to request A record for the given IP address from the specified RBL (this involves <see cref="P:MailBee.DnsMX.DnsServer.UdpRetryCount" />,
		/// <see cref="P:MailBee.DnsMX.DnsServer.TryTcp" />, having multiple DNS servers in <see cref="P:MailBee.AntiSpam.RblFilter.DnsServers" /> collection). However, if all of the attempts failed, MailBee will give up
		/// and set <see cref="P:MailBee.AntiSpam.RblStatus.IsError" /> to <b>true</b>.
		/// </para>
		/// <note>In case if all RBLs failed (or only one RBL was requested), MailBee will throw an exception rather than return collection with all <see cref="T:MailBee.AntiSpam.RblStatus" /> objects
		/// in "error" state.</note>
		/// </remarks>
		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060009AF RID: 2479 RVA: 0x0002D245 File Offset: 0x0002C245
		public bool IsError
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x040007A0 RID: 1952
		private string a;

		// Token: 0x040007A1 RID: 1953
		private bool b;

		// Token: 0x040007A2 RID: 1954
		private string c;

		// Token: 0x040007A3 RID: 1955
		private bool d;
	}
}
