using System;
using System.Net;
using a.d;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Provides properties which specify SMTP server settings to be used by <see cref="T:MailBee.SmtpMail.Smtp" />
	/// component for SMTP servers found through MX lookup.
	/// </summary>
	/// <remarks>
	/// <para>When <see cref="T:MailBee.SmtpMail.Smtp" /> component sends mail in direct send mode (such as when
	/// <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection is empty while <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection
	/// is not), it finds SMTP server for each recipient domain through MX
	/// lookup against DNS server. The only information returned by the DNS server is SMTP
	/// server name and usage preference (if multiple SMTP servers can accept mail for the given
	/// domain). The properties of this class allow the developer to specify some additional settings
	/// which affect how MailBee will communicate with the SMTP server which was found through MX lookup.</para>
	/// <para>To access <see cref="T:MailBee.SmtpMail.DirectSendServerConfig" /> object,
	/// use <see cref="P:MailBee.SmtpMail.Smtp.DirectSendDefaults">Smtp.DirectSendDefaults</see> property.</para>
	/// <note>SMTP servers manually added by the developer (i.e. <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" />
	/// collection) are NOT affected by any members of <see cref="T:MailBee.SmtpMail.DirectSendServerConfig" /> class.</note>
	/// </remarks>
	// Token: 0x0200013D RID: 317
	public class DirectSendServerConfig
	{
		// Token: 0x060009F2 RID: 2546 RVA: 0x0002E360 File Offset: 0x0002D360
		internal DirectSendServerConfig()
		{
			this.a = Global.DefaultTimeout;
			this.b = Global.Pipelining;
			this.c = string.Empty;
			this.d = global::a.d.b.a();
			DirectSendServerConfig.e = false;
			this.f = null;
		}

		/// <summary>
		/// Gets or sets the amount of time (in milliseconds) the component will wait for a response from the server.
		/// </summary>
		/// <value>The amount of time (in milliseconds) the component will wait for data to be received from the server
		/// before returning an error. The default value is <see cref="P:MailBee.Global.DefaultTimeout" />.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is negative.</exception>
		/// <remarks>
		/// To access <see cref="T:MailBee.SmtpMail.DirectSendServerConfig" /> object,
		/// use <see cref="P:MailBee.SmtpMail.Smtp.DirectSendDefaults">Smtp.DirectSendDefaults</see> property.
		/// </remarks>
		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x0002E3AC File Offset: 0x0002D3AC
		// (set) Token: 0x060009F4 RID: 2548 RVA: 0x0002E3B4 File Offset: 0x0002D3B4
		public int Timeout
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 0)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				this.a = value;
			}
		}

		/// <summary>
		/// Gets or sets whether to use commands pipelining if it's supported by the server.
		/// </summary>
		/// <value>A <see cref="T:System.Boolean" /> value which specifies whether to join
		/// SMTP commands in batches if the server supports <i>PIPELINING</i> extension. The default value is <see cref="P:MailBee.Global.Pipelining" />.</value>
		/// <remarks>
		/// <para>ESMTP PIPELINING extension may provide a great performance benefit if the message
		/// being sent has many recipients. If the server does not support pipelining, this value is ignored.</para>
		/// <para>To access <see cref="T:MailBee.SmtpMail.DirectSendServerConfig" /> object,
		/// use <see cref="P:MailBee.SmtpMail.Smtp.DirectSendDefaults">Smtp.DirectSendDefaults</see> property.</para>
		/// </remarks>
		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x0002E3C9 File Offset: 0x0002D3C9
		// (set) Token: 0x060009F6 RID: 2550 RVA: 0x0002E3D1 File Offset: 0x0002D3D1
		public bool Pipelining
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		/// <summary>
		/// Gets or sets the domain string to be used in the EHLO or HELO command when connecting
		/// to the server.
		/// </summary>
		/// <value>The domain to be used in the HELO or EHLO command when connecting
		/// to the server, or an empty string which tells MailBee
		/// to use the local IP address or the host name of the local computer
		/// as the domain string. The default value is an empty string.</value>
		/// <remarks>
		/// <para>Usually, this property does not need to be changed. If it's an empty string (default value),
		/// MailBee will automatically send correct HELO or EHLO command based on the local host's IPv4 address or
		/// the local host name if the IPv4 address is not available.</para>
		/// <para>To access <see cref="T:MailBee.SmtpMail.DirectSendServerConfig" /> object,
		/// use <see cref="P:MailBee.SmtpMail.Smtp.DirectSendDefaults">Smtp.DirectSendDefaults</see> property.</para>
		/// </remarks>
		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x0002E3DA File Offset: 0x0002D3DA
		// (set) Token: 0x060009F8 RID: 2552 RVA: 0x0002E3E2 File Offset: 0x0002D3E2
		public string HelloDomain
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		/// <summary>
		/// Gets or sets ESMTP options specifying which SMTP extensions
		/// must not be used when communicating with the server.
		/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.SmtpOptions" />
		/// </summary>
		/// <value>An <see cref="T:MailBee.SmtpMail.ExtendedSmtpOptions" /> value containing bitwise combination
		/// of flags specifying which SMTP extensions (except PIPELINING, which is controlled by
		/// the separate <see cref="P:MailBee.SmtpMail.DirectSendServerConfig.Pipelining" /> property) must not be used when communicating
		/// with the server. The default value is <see cref="F:MailBee.SmtpMail.ExtendedSmtpOptions.Default" />.</value>
		/// <remarks>
		/// To access <see cref="T:MailBee.SmtpMail.DirectSendServerConfig" /> object,
		/// use <see cref="P:MailBee.SmtpMail.Smtp.DirectSendDefaults">Smtp.DirectSendDefaults</see> property.
		/// </remarks>
		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060009F9 RID: 2553 RVA: 0x0002E3EB File Offset: 0x0002D3EB
		// (set) Token: 0x060009FA RID: 2554 RVA: 0x0002E3F3 File Offset: 0x0002D3F3
		public ExtendedSmtpOptions SmtpOptions
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		/// <summary>
		/// Gets or sets whether direct send will occur via SSL/TLS if this is supported by the MX server.
		/// </summary>
		/// <value>If <b>true</b>, MailBee will use <see cref="F:MailBee.Security.SslStartupMode.UseStartTlsIfSupported" /> mode when connecting to SMTP MX servers; otherwise,
		/// <see cref="F:MailBee.Security.SslStartupMode.Manual" /> (no SSL/TLS). The default value is <b>false</b>.</value>
		/// <remarks>
		/// <para>Sending SMTP traffic via SSL/TLS layer is more secure but it requires more resources and degrades sending performance.</para>
		/// <para>This property has no effect for sending via SMTP relay server (i.e. when you specified the SMTP server explicitly with <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> property).</para>
		/// <para>To access <see cref="T:MailBee.SmtpMail.DirectSendServerConfig" /> object,
		/// use <see cref="P:MailBee.SmtpMail.Smtp.DirectSendDefaults">Smtp.DirectSendDefaults</see> property.</para>
		/// </remarks>
		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x0002E3FC File Offset: 0x0002D3FC
		// (set) Token: 0x060009FC RID: 2556 RVA: 0x0002E403 File Offset: 0x0002D403
		public bool EnableStartTls
		{
			get
			{
				return DirectSendServerConfig.e;
			}
			set
			{
				DirectSendServerConfig.e = value;
			}
		}

		/// <summary>
		/// Gets or sets the local end point which will be used when connecting to SMTP MX servers.
		/// </summary>
		/// <value>A reference to the local end point to be used when connecting to SMTP MX servers, or a null reference
		/// (<b>Nothing</b> in Visual Basic) if the local end point should be assigned automatically. The default value is a null reference.</value>
		/// <remarks>
		/// <para>If the computer running MailBee has multiple IP addresses assigned (for instance, it has several network adapters installed),
		/// you can set this property to the IP address and port which should be used for outbound connections. See <see cref="M:System.Net.Sockets.Socket.Bind(System.Net.EndPoint)" />
		/// and <see cref="P:System.Net.Sockets.Socket.LocalEndPoint" /> topics for more information.</para>
		/// <para>If you're sending to an SMTP relay server rather than using "direct send" mode, the property to be set in this case is
		/// <see cref="P:MailBee.SmtpMail.SmtpServer.LocalEndPoint">SmtpServer.LocalEndPoint</see>.</para>
		/// <para>To access <see cref="T:MailBee.SmtpMail.DirectSendServerConfig" /> object,
		/// use <see cref="P:MailBee.SmtpMail.Smtp.DirectSendDefaults">Smtp.DirectSendDefaults</see> property.</para>
		/// </remarks>
		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x0002E40B File Offset: 0x0002D40B
		// (set) Token: 0x060009FE RID: 2558 RVA: 0x0002E413 File Offset: 0x0002D413
		public EndPoint LocalEndPoint
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x040007DB RID: 2011
		private int a;

		// Token: 0x040007DC RID: 2012
		private bool b;

		// Token: 0x040007DD RID: 2013
		private string c;

		// Token: 0x040007DE RID: 2014
		private ExtendedSmtpOptions d;

		// Token: 0x040007DF RID: 2015
		private static bool e;

		// Token: 0x040007E0 RID: 2016
		private EndPoint f;
	}
}
