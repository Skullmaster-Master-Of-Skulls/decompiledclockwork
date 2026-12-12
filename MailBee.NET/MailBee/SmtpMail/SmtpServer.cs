using System;
using System.Net;
using a;
using a.d;
using MailBee.Proxy;
using MailBee.Security;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents an SMTP relay server to which the mail messages will be sent.
	/// </summary>
	/// <remarks>
	/// <para>This class is used to specify an SMTP relay server the mail messages should
	/// be submitted to. Another type of SMTP server is SMTP MX server which is a server
	/// which accepts mail for a particular domain. When the mail message is submitted to
	/// SMTP relay server, the relay server performs the following operations:
	/// <list type="bullet">
	/// <item><description>The message is received from the client</description></item>
	/// <item><description>For each recipient e-mail address, the domain part is extracted,
	/// and duplicates are removed (example: for <i>user1@domain1.com, user2@domain1.com, user1@domain2.com, user3@domain1.com</i>),
	/// the list of unique domains is <i>domain1.com, domain2.com</i>)</description></item>
	/// <item><description>For each of the unique domains, DNS MX lookup query is sent to the DNS server</description></item>
	/// <item><description>For each domain, the DNS server returns the list of SMTP MX servers
	/// which accept mail for this domain</description></item>
	/// <item><description>The relay server then relays the mail message to SMTP MX server of each domain</description></item>
	/// </list>
	/// In other words, SMTP relay server dispatches the mail message received from the client,
	/// to the SMTP MX servers of the target recipients.</para>
	/// <para>To specify SMTP relay server in your application, call <c>mailer.SmtpServers.Add</c> method (assuming
	/// <c>mailer</c> is an instance of <see cref="T:MailBee.SmtpMail.Smtp" /> class).</para>
	/// <note>When MailBee is used in direct send mode (by performing DNS MX lookup
	/// against DNS servers in <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection), MailBee itself acts
	/// as SMTP relay server, and dispatches the mail message to the MX servers of recipients domains.</note>
	/// </remarks>
	/// <example>Another example of specifying SMTP relay server in the application is available at
	/// <see cref="P:MailBee.SmtpMail.SmtpServer.SslMode" /> topic.</example>
	// Token: 0x02000170 RID: 368
	[Serializable]
	public class SmtpServer : ax
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.SmtpMail.SmtpServer" /> class.
		/// </summary>
		// Token: 0x06000C50 RID: 3152 RVA: 0x00031B8C File Offset: 0x00030B8C
		public SmtpServer()
		{
			this.m_server = new global::a.d.d();
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.SmtpMail.SmtpServer" /> class with the given host name or IP address string,
		/// and assigns the top priority to this instance.
		/// <seealso cref="T:MailBee.SortableByPriorityCollection" />
		/// </summary>
		/// <param name="name">The host name or IP address of the SMTP relay server.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="name" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>You can find more information on the server priority in
		/// <see cref="T:MailBee.SortableByPriorityCollection" /> class documentation.</remarks>
		// Token: 0x06000C51 RID: 3153 RVA: 0x00031B9F File Offset: 0x00030B9F
		public SmtpServer(string name)
		{
			this.m_server = new global::a.d.d(name);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.SmtpMail.SmtpServer" /> class with the given host name
		/// or IP address string, enables ESMTP authentication and assigns the top priority to this instance.
		/// <seealso cref="T:MailBee.SortableByPriorityCollection" />
		/// </summary>
		/// <param name="name">The host name or IP address of the SMTP relay server.</param>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The user account password on the server.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="name" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>This constructor automatically sets <see cref="P:MailBee.SmtpMail.SmtpServer.AuthMethods" /> property
		/// value to <see cref="F:MailBee.AuthenticationMethods.Auto" />.</remarks>
		// Token: 0x06000C52 RID: 3154 RVA: 0x00031BB3 File Offset: 0x00030BB3
		public SmtpServer(string name, string accountName, string password)
		{
			this.m_server = new global::a.d.d(name, accountName, password, AuthenticationMethods.Auto);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.SmtpMail.SmtpServer" /> class with the given host name
		/// or IP address string, enables ESMTP authentication using the specified methods, and assigns the top priority to this instance.
		/// <seealso cref="T:MailBee.SortableByPriorityCollection" />
		/// </summary>
		/// <param name="name">The host name or IP address of the SMTP relay server.</param>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The user account password on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when authenticating the user on the server.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="name" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x06000C53 RID: 3155 RVA: 0x00031BCE File Offset: 0x00030BCE
		public SmtpServer(string name, string accountName, string password, AuthenticationMethods authMethods)
		{
			this.m_server = new global::a.d.d(name, accountName, password, authMethods);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.SmtpMail.SmtpServer" /> class with
		/// the given host name (or IP address string) and port number,
		/// and assigns the specified priority to this instance.
		/// <seealso cref="T:MailBee.SortableByPriorityCollection" />
		/// </summary>
		/// <param name="name">The host name or IP address of the SMTP relay server.</param>
		/// <param name="port">The port on which to communicate with the SMTP relay server. The standard SMTP port is 25.</param>
		/// <param name="priority">A preference of the SMTP relay server. Lower values are preferred.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="name" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or <paramref name="port" /> is an invalid port number.</exception>
		/// <remarks>You can find more information on the server priority in
		/// <see cref="T:MailBee.SortableByPriorityCollection" /> class documentation.</remarks>
		// Token: 0x06000C54 RID: 3156 RVA: 0x00031BE6 File Offset: 0x00030BE6
		public SmtpServer(string name, int port, int priority)
		{
			this.m_server = new global::a.d.d(name, port, priority);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.SmtpMail.SmtpServer" /> class with the given
		/// parameter values.
		/// </summary>
		/// <param name="name">The host name or IP address of the SMTP relay server.</param>
		/// <param name="port">The port on which to communicate with the SMTP relay server. The standard SMTP port is 25.</param>
		/// <param name="priority">A preference of the SMTP relay server. Lower values are preferred.</param>
		/// <param name="timeout">The amount of time (in milliseconds) the component will wait for data to be received from the server
		/// before returning an error, or zero to wait indefinitely.</param>
		/// <param name="pipelining">Specifies whether to use commands pipelining (ESMTP PIPELINING) if it's supported by the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when authenticating the user on the server.</param>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The user account password on the server.</param>
		/// <param name="allowRefusedRecipients">Specifies whether refused recipients should be allowed when submitting a mail message to the server.</param>
		/// <param name="helloDomain">The string to be supplied as an argument of HELO/EHLO commands, or a null reference (<b>Nothing</b> in Visual Basic)
		/// to let MailBee autodetect the correct value (see <see cref="M:MailBee.SmtpMail.Smtp.Hello" /> for details).</param>
		/// <param name="smtpOptions">A set of flags which can be used to disable certain extended SMTP capabilities.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="name" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or <paramref name="port" /> is an invalid port number or <paramref name="timeout" /> is negative.</exception>
		// Token: 0x06000C55 RID: 3157 RVA: 0x00031BFC File Offset: 0x00030BFC
		public SmtpServer(string name, int port, int priority, int timeout, bool pipelining, AuthenticationMethods authMethods, string accountName, string password, bool allowRefusedRecipients, string helloDomain, ExtendedSmtpOptions smtpOptions)
		{
			this.m_server = new global::a.d.d(name, port, priority, timeout, pipelining, authMethods, accountName, password, allowRefusedRecipients, helloDomain, smtpOptions);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.SmtpMail.SmtpServer" /> class with the given
		/// parameter values.
		/// </summary>
		/// <param name="name">The host name or IP address of the SMTP relay server.</param>
		/// <param name="port">The port on which to communicate with the SMTP relay server. The standard SMTP port is 25.</param>
		/// <param name="priority">A preference of the SMTP relay server. Lower values are preferred.</param>
		/// <param name="timeout">The amount of time (in milliseconds) the component will wait for data to be received from the server
		/// before returning an error, or zero to wait indefinitely.</param>
		/// <param name="pipelining">Specifies whether to use commands pipelining (ESMTP PIPELINING) if it's supported by the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when authenticating the user on the server.</param>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The user account password on the server.</param>
		/// <param name="allowRefusedRecipients">Specifies whether refused recipients should be allowed when submitting a mail message to the server.</param>
		/// <param name="helloDomain">The string to be supplied as an argument of HELO/EHLO commands, or a null reference (<b>Nothing</b> in Visual Basic)
		/// to let MailBee autodetect the correct value (see <see cref="M:MailBee.SmtpMail.Smtp.Hello" /> for details).</param>
		/// <param name="smtpOptions">A set of flags which can be used to disable certain extended SMTP capabilities.</param>
		/// <param name="maxConnectionCount">The maximum number of simultaneous connections to this SMTP server in multi-thread sending mode, or -1 if unlimited.</param>
		/// <param name="maxSendPerSessionCount">The maximum number of e-mail messages which can be sent within a single connection with the server, or -1 if unlimited.</param>
		/// <param name="pauseInterval">The amount of time in milliseconds MailBee must wait prior to connecting to the server after last disconnection from this server, or zero if instant reconnecting allowed.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="name" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic), or any of <paramref name="port" />, <paramref name="timeout" />, <paramref name="maxSendPerSessionCount" />, <paramref name="maxConnectionCount" />, or <paramref name="pauseInterval" /> parameters is an invalid value.</exception>
		// Token: 0x06000C56 RID: 3158 RVA: 0x00031C30 File Offset: 0x00030C30
		public SmtpServer(string name, int port, int priority, int timeout, bool pipelining, AuthenticationMethods authMethods, string accountName, string password, bool allowRefusedRecipients, string helloDomain, ExtendedSmtpOptions smtpOptions, int maxConnectionCount, int maxSendPerSessionCount, int pauseInterval)
		{
			this.m_server = new global::a.d.d(name, port, priority, timeout, pipelining, authMethods, accountName, password, allowRefusedRecipients, helloDomain, smtpOptions, maxConnectionCount, maxSendPerSessionCount, pauseInterval, null);
		}

		/// <summary>
		/// Gets or sets the host name or IP address string of the SMTP relay server.
		/// </summary>
		/// <value>The host name or IP address string of the SMTP relay server. The default value is
		/// <see cref="P:MailBee.Global.DefaultServerName" />.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x00031C68 File Offset: 0x00030C68
		// (set) Token: 0x06000C58 RID: 3160 RVA: 0x00031C75 File Offset: 0x00030C75
		public string Name
		{
			get
			{
				return this.m_server.v();
			}
			set
			{
				this.m_server.e(value);
			}
		}

		/// <summary>
		/// Gets or sets the port number on which to communicate with the SMTP relay server.
		/// </summary>
		/// <value>The port number on which to communicate with the SMTP relay server. The default value is
		/// 25.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" />
		/// is an invalid port number.</exception>
		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x00031C83 File Offset: 0x00030C83
		// (set) Token: 0x06000C5A RID: 3162 RVA: 0x00031C90 File Offset: 0x00030C90
		public int Port
		{
			get
			{
				return this.m_server.w();
			}
			set
			{
				this.m_server.g(value);
			}
		}

		/// <summary>
		/// Gets or sets the amount of time (in milliseconds) the <see cref="T:MailBee.SmtpMail.Smtp" /> component will wait for a response from this server.
		/// </summary>
		/// <value>The amount of time (in milliseconds) the <see cref="T:MailBee.SmtpMail.Smtp" /> component will wait for data to be received from this server
		/// before returning an error, or zero to wait indefinitely. The default value is <see cref="P:MailBee.Global.DefaultTimeout" />.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is negative.</exception>
		/// <remarks>By default, MS Exchange 2010 can delay its reply to the e-mail message data submitted with DATA or BDAT LAST command
		/// for up to 30 seconds (actual delay values can reach 33 seconds). Due to this, MailBee increases the timeout value to 35000 milliseconds
		/// (35 seconds) after submitting e-mail data to the server even if the <see cref="P:MailBee.SmtpMail.SmtpServer.Timeout" /> value is lower. Once
		/// the operation completes (or throws an exception), it's reverted back to the <see cref="P:MailBee.SmtpMail.SmtpServer.Timeout" /> value. Of course,
		/// if you explicitly set <see cref="P:MailBee.SmtpMail.SmtpServer.Timeout" /> to a value greater than 35000 milliseconds, no timeout correction for DATA/BDAT operation
		/// will be made.</remarks>
		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x00031C9E File Offset: 0x00030C9E
		// (set) Token: 0x06000C5C RID: 3164 RVA: 0x00031CAB File Offset: 0x00030CAB
		public int Timeout
		{
			get
			{
				return this.m_server.ab();
			}
			set
			{
				this.m_server.f(value);
				this.m_server.e(value);
			}
		}

		/// <summary>
		/// Gets or sets whether to use commands pipelining if it's supported by the server.
		/// </summary>
		/// <value>A boolean value specifying whether to use commands pipelining (ESMTP PIPELINING)
		/// if it's supported by the server. The default value is <see cref="P:MailBee.Global.Pipelining" />.</value>
		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x00031CC5 File Offset: 0x00030CC5
		// (set) Token: 0x06000C5E RID: 3166 RVA: 0x00031CD2 File Offset: 0x00030CD2
		public bool Pipelining
		{
			get
			{
				return this.m_server.u();
			}
			set
			{
				this.m_server.d(value);
			}
		}

		/// <summary>
		/// Gets or sets a set of authentication methods which can be used when authenticating the user on the server.
		/// </summary>
		/// <value>An <see cref="T:MailBee.AuthenticationMethods" /> value containing bitwise combination
		/// of flags specifying which SASL authentication methods can be used when authenticating the user on the server. The default value is
		/// <see cref="F:MailBee.AuthenticationMethods.None" /> (ESMTP authentication is not used, so that
		/// <see cref="P:MailBee.SmtpMail.SmtpServer.AccountName" /> and <see cref="P:MailBee.SmtpMail.SmtpServer.Password" /> values are ignored).</value>
		/// <remarks>
		/// <para>This property specifies a set of the methods MailBee can choose from during
		/// performing ESMTP authentication (starting from the most secure method to less secure). MailBee, however, will not try methods which are not
		/// supported by the server even if they are listed in <see cref="P:MailBee.SmtpMail.SmtpServer.AuthMethods" /> value.
		/// In particular, only SASL methods can be tried, since ESMTP authentication does not support
		/// any non-SASL methods.</para>
		/// <para>Sometimes, the mail server may support certain SASL method even if it's not listed
		/// in the server capabilities. To force MailBee try even those methods which seem
		/// to be unsupported by the server, set <see cref="F:MailBee.AuthenticationOptions.TryUnsupportedMethods" />
		/// flag in <see cref="P:MailBee.SmtpMail.SmtpServer.AuthOptions" /> property value.</para>
		/// <para>For example of using OAuth 2.0, see <see cref="M:MailBee.OAuth2.GetXOAuthKeyStatic(System.String,System.String)" /> topic.</para>
		/// </remarks>
		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x00031CE0 File Offset: 0x00030CE0
		// (set) Token: 0x06000C60 RID: 3168 RVA: 0x00031CED File Offset: 0x00030CED
		public AuthenticationMethods AuthMethods
		{
			get
			{
				return this.m_server.x();
			}
			set
			{
				this.m_server.a(value);
			}
		}

		/// <summary>
		/// Gets or sets the options which alter ESMTP authentication process.
		/// </summary>
		/// <value>An <see cref="T:MailBee.AuthenticationOptions" /> value containing bitwise combination
		/// of flags affecting MailBee's default behavior during ESMTP authentication on the server. The default value is
		/// <see cref="F:MailBee.AuthenticationMethods.None" /> (unless <see cref="P:MailBee.Global.SafeMode" /> is <b>true</b>).</value>
		/// <remarks>
		/// If <see cref="P:MailBee.Global.SafeMode" /> was <b>true</b> to the moment of creating this <see cref="T:MailBee.SmtpMail.SmtpServer" />
		/// object, <see cref="P:MailBee.SmtpMail.SmtpServer.AuthOptions" /> will be set to 4 (<see cref="F:MailBee.AuthenticationOptions.PreferSimpleMethods" />).
		/// </remarks>
		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000C61 RID: 3169 RVA: 0x00031CFB File Offset: 0x00030CFB
		// (set) Token: 0x06000C62 RID: 3170 RVA: 0x00031D08 File Offset: 0x00030D08
		public AuthenticationOptions AuthOptions
		{
			get
			{
				return this.m_server.ae();
			}
			set
			{
				this.m_server.a(value);
			}
		}

		/// <summary>
		/// Gets or sets a reference to the instance of a class implementing custom SASL authentication
		/// mechanism.
		/// </summary>
		/// <value>A reference to the instance of a class implementing custom SASL authentication
		/// mechanism, or a null reference (<b>Nothing</b> in Visual Basic) if no user-defined SASL method
		/// was supplied. The default value is a null reference.</value>
		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000C63 RID: 3171 RVA: 0x00031D16 File Offset: 0x00030D16
		// (set) Token: 0x06000C64 RID: 3172 RVA: 0x00031D23 File Offset: 0x00030D23
		public SaslMethod AuthUserDefined
		{
			get
			{
				return this.m_server.r();
			}
			set
			{
				this.m_server.a(value);
			}
		}

		/// <summary>
		/// Gets or sets the target name (Service Principal Name, SPN) of the SMTP relay server.
		/// </summary>
		/// <value>The target name (SPN) of the SMTP relay server. The default value is a null reference (<b>Nothing</b> in Visual Basic), which means the SPN must be auto-detected.</value>
		/// <remarks>
		/// <para>This value is only used during GSSAPI authentication (Kerberos or NTLM). If it's a null reference, MailBee will construct it
		/// as <c>"SMTP" + "/" + ServerName</c>. Or, if it's set to a non-empty string, its value will be used as-is.
		/// If it's an empty string, GSSAPI authentication will perform as NTLM (not as Kerberos).</para>
		/// <para>You may need to set this property if you want to authenticate with Kerberos and your SMTP server has SPN different from
		/// <c>"SMTP" + "/" + ServerName</c>. For instance, IIS SMTP may use <c>"SmtpSvc" + "/" + ServerName</c>.</para>
		/// </remarks>
		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x00031D31 File Offset: 0x00030D31
		// (set) Token: 0x06000C66 RID: 3174 RVA: 0x00031D3E File Offset: 0x00030D3E
		public string TargetName
		{
			get
			{
				return this.m_server.ad();
			}
			set
			{
				this.m_server.b(value);
			}
		}

		/// <summary>
		/// Gets or sets the user domain name on the SMTP relay server.
		/// </summary>
		/// <value>The user domain name on the SMTP relay server. The default value is a null reference (<b>Nothing</b> in Visual Basic) which means "use the current domain".</value>
		/// <remarks>This value is only used with MS-specific authentication methods like NTLM or GSSAPI.
		/// <note>If you specify this property to an empty string (not to a null reference),
		/// it will assume the user does not belong to any domain.</note>
		/// </remarks>
		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x00031D4C File Offset: 0x00030D4C
		// (set) Token: 0x06000C68 RID: 3176 RVA: 0x00031D59 File Offset: 0x00030D59
		public string AccountDomain
		{
			get
			{
				return this.m_server.z();
			}
			set
			{
				this.m_server.f(value);
			}
		}

		/// <summary>
		/// Gets or sets the user account name on the SMTP relay server.
		/// </summary>
		/// <value>The user account name on the SMTP relay server. The default value is an empty string.</value>
		/// <remarks>If you're using NTLM or GSSAPI authentication, missing <see cref="P:MailBee.SmtpMail.SmtpServer.AccountName" /> will tell
		/// MailBee to authenticate as the current Windows user (Integrated Windows Authentication).</remarks>
		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x00031D67 File Offset: 0x00030D67
		// (set) Token: 0x06000C6A RID: 3178 RVA: 0x00031D74 File Offset: 0x00030D74
		public string AccountName
		{
			get
			{
				return this.m_server.q();
			}
			set
			{
				this.m_server.c(value);
			}
		}

		/// <summary>
		/// Gets or sets the user account password on the SMTP relay server.
		/// </summary>
		/// <value>The user account password on the SMTP relay server. The default value is an empty string.</value>
		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x00031D82 File Offset: 0x00030D82
		// (set) Token: 0x06000C6C RID: 3180 RVA: 0x00031D8F File Offset: 0x00030D8F
		public string Password
		{
			get
			{
				return this.m_server.aa();
			}
			set
			{
				this.m_server.d(value);
			}
		}

		/// <summary>
		/// Gets or sets how the component should establish TLS/SSL connection with the mail server.
		/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.SslMode" />
		/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.SslProtocol" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.StartTls" />
		/// </summary>
		/// <value>One of <see cref="T:MailBee.Security.SslStartupMode" /> values specifying if and how
		/// the component should establish TLS/SSL connection with the mail server. The default value is
		/// <see cref="F:MailBee.Security.SslStartupMode.Manual" /> which means the connection won't be established
		/// in TLS/SSL mode unless the developer manually calls <see cref="M:MailBee.SmtpMail.Smtp.StartTls" /> method.</value>
		/// <remarks>
		/// <note>Not all mail servers support TLS/SSL functionality. Also, some servers support only TLS or only SSL
		/// (see <see cref="P:MailBee.SmtpMail.SmtpServer.SslProtocol" /> topic for details).</note>
		/// </remarks>
		/// <example>This sample submits a mail message to the SMTP server through the secure TLS/SSL connection.
		/// The connection is made to the regular SMTP port 25, and STARTTLS command is sent to switch the connection into
		/// TLS/SSL mode.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class).
		/// Smtp mailer = new Smtp();
		/// SmtpServer server = new SmtpServer("mail.domain.com", "jdoe", "secret");
		/// server.SslMode = SslStartupMode.UseStartTls;
		/// mailer.SmtpServers.Add(server);
		/// mailer.From.Email = "jdoe@domain.com";
		/// mailer.To.Add("kathy@company.com");
		/// mailer.Subject = "Report";
		/// mailer.BodyPlainText = "The report contents";
		/// mailer.Send();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim mailer As New Smtp
		/// Dim server As SmtpServer = New SmtpServer("mail.domain.com", "jdoe", "secret")
		/// server.SslMode = SslStartupMode.UseStartTls
		/// mailer.SmtpServers.Add(server)
		/// mailer.From.Email = "jdoe@domain.com"
		/// mailer.To.Add("kathy@company.com")
		/// mailer.Subject = "Report"
		/// mailer.BodyPlainText = "The report contents"
		/// mailer.Send()
		/// </code>
		/// </example>
		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x00031D9D File Offset: 0x00030D9D
		// (set) Token: 0x06000C6E RID: 3182 RVA: 0x00031DAA File Offset: 0x00030DAA
		public SslStartupMode SslMode
		{
			get
			{
				return this.m_server.ac();
			}
			set
			{
				this.m_server.a(value);
			}
		}

		/// <summary>
		/// Gets or sets the security protocol to be used for performing TLS/SSL negotiation and data encryption.
		/// </summary>
		/// <value>One of <see cref="T:MailBee.Security.SecurityProtocol" /> values specifying the security protocol to be used for performing TLS/SSL negotiation and data encryption.
		/// The default value is <see cref="F:MailBee.Security.SecurityProtocol.Auto" />.</value>
		/// <remarks>
		/// The default value allows MailBee to select the best (the mosy secure) protocol supported by
		/// the mail server. However, if the mail server does not support automatic protocol negotiation,
		/// it will likely close the connection (<see cref="T:MailBee.MailBeeSocketResetException" /> will be thrown). In this case,
		/// the application should set this property to non-<see cref="F:MailBee.Security.SecurityProtocol.Auto" /> value (such as
		/// <see cref="F:MailBee.Security.SecurityProtocol.Tls1" />).
		/// <note>In case of UWP platform, MailBee always uses <see cref="F:MailBee.Security.SecurityProtocol.TlsAuto" /> setting.</note>
		/// </remarks>
		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x00031DB8 File Offset: 0x00030DB8
		// (set) Token: 0x06000C70 RID: 3184 RVA: 0x00031DC5 File Offset: 0x00030DC5
		public SecurityProtocol SslProtocol
		{
			get
			{
				return this.m_server.af();
			}
			set
			{
				this.m_server.a(value);
			}
		}

		/// <summary>
		/// Provides access to the client and server SSL certificate settings.
		/// <seealso cref="T:MailBee.Security.Certificate" />
		/// <seealso cref="T:MailBee.Security.CertificateStore" />
		/// </summary>
		/// <value>A reference to the client and server SSL certificate settings.</value>
		/// <remarks>
		/// <para>The following code should be used to access the server certificate (assuming <c>server</c> is
		/// an <see cref="T:MailBee.SmtpMail.SmtpServer" /> class instance currently used by <see cref="T:MailBee.SmtpMail.Smtp" /> component as an SMTP server
		/// definition): <c>server.SslCertificates.Server</c>. To set the client
		/// certificate, the developer should assign <c>server.SslCertificates.Client</c> property.</para>
		/// <note>To use SSL certificates, your license key must include Security license.
		/// See <see cref="T:MailBee.Security.Powerup" /> class for details.</note>
		/// </remarks>
		/// <example>
		/// This console sample establishes secure connection with the mail server using the private certificate
		/// of the client and then displays various information about the server certificate. The client certificate
		/// is taken from a file (MailBee can also read certificates from the registry, see <see cref="T:MailBee.Security.CertificateStore" /> class description for
		/// details).
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Security;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		/// 		SmtpServer server = new SmtpServer("mail.domain.com");
		/// 		server.SslMode = SslStartupMode.UseStartTls;
		/// 		server.SslCertificates.Client = new Certificate(@"C:\my.pfx", CertFileType.Pfx, "secret");
		/// 		mailer.SmtpServers.Add(server);
		/// 		mailer.Connect();
		/// 		mailer.Hello();
		/// 		Console.WriteLine("The server certificate info");
		/// 		Console.WriteLine("===========================");
		/// 		Console.WriteLine("Issued by:	" + server.SslCertificates.Server.IssuedBy);
		/// 		Console.WriteLine("Issued to:	" + server.SslCertificates.Server.IssuedTo);
		/// 		Console.WriteLine("Valid from:	" + server.SslCertificates.Server.ValidFromDate);
		/// 		Console.WriteLine("Valid to:	" + server.SslCertificates.Server.ValidToDate);
		/// 		mailer.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Security
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim mailer As Smtp = New Smtp
		/// 		Dim server As SmtpServer = New SmtpServer("mail.domain.com")
		/// 		server.SslMode = SslStartupMode.UseStartTls
		/// 		server.SslCertificates.Client = New Certificate("C:\my.pfx", CertFileType.Pfx, "secret")
		/// 		mailer.SmtpServers.Add(server)
		/// 		mailer.Connect()
		/// 		mailer.Hello()
		/// 		Console.WriteLine("The server certificate info")
		/// 		Console.WriteLine("===========================")
		/// 		Console.WriteLine("Issued by:	" &amp; server.SslCertificates.Server.IssuedBy)
		/// 		Console.WriteLine("Issued to:	" &amp; server.SslCertificates.Server.IssuedTo)
		/// 		Console.WriteLine("Valid from:	" &amp; server.SslCertificates.Server.ValidFromDate)
		/// 		Console.WriteLine("Valid to:	" &amp; server.SslCertificates.Server.ValidToDate)
		/// 		mailer.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x00031DD3 File Offset: 0x00030DD3
		public ClientServerCertificates SslCertificates
		{
			get
			{
				return this.m_server.p();
			}
		}

		/// <summary>
		/// Provides access to the settings which allow MailBee to connect to a mail server via a proxy server.
		/// </summary>
		/// <value>A reference to the proxy server settings.</value>
		/// <remarks>
		/// By default, proxy server is not used. The developer can change this to make MailBee use SOCKS4, SOCKS5, or HTTP proxy server.
		/// This is useful when a firewall prohibits direct connections with a mail server but permits connections via a proxy.
		/// </remarks>
		/// <example>
		/// This console sample establishes connection with the mail server via an HTTP proxy server which requires clients to authenticate themselves.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Proxy;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		/// 		SmtpServer server = new SmtpServer("mail.domain.com");
		/// 		server.Proxy.Name = "proxy.server.com";
		/// 		server.Proxy.Protocol = ProxyProtocol.Http;
		/// 		server.Proxy.Port = 808;
		/// 		server.Proxy.AccountName = "jdoe";
		/// 		server.Proxy.Password = "secret";
		/// 		mailer.SmtpServers.Add(server);
		/// 		mailer.Connect();
		/// 		Console.WriteLine("Connected via a proxy server");
		/// 		mailer.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Proxy
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim mailer As Smtp = New Smtp
		/// 		Dim server As SmtpServer = New SmtpServer("mail.domain.com")
		/// 		server.Proxy.Name = "proxy.server.com"
		/// 		server.Proxy.Protocol = ProxyProtocol.Http
		/// 		server.Proxy.Port = 808
		/// 		server.Proxy.AccountName = "jdoe"
		/// 		server.Proxy.Password = "secret"
		/// 		mailer.SmtpServers.Add(server)
		/// 		mailer.Connect()
		/// 		Console.WriteLine("Connected via a proxy server")
		/// 		mailer.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x00031DE0 File Offset: 0x00030DE0
		public ProxyServer Proxy
		{
			get
			{
				return this.m_server.y();
			}
		}

		/// <summary>
		/// Gets or sets the usage preference of this SMTP relay server as compared to
		/// preferences of other servers in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> and <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" />
		/// collections.
		/// </summary>
		/// <value>An integer value in the range 0 to 999 (lower values are preferred,
		/// i.e. 0 is the highest priority while 999 is the lowest priority), specifying
		/// the order in which <see cref="T:MailBee.SmtpMail.Smtp" /> component will connect to the servers if
		/// more than one server is specified in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> and <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" />
		/// collection.</value>
		/// <remarks>Priority can be used to split the available servers into groups (for instance,
		/// define primary servers and backup servers) and combine different methods of sending
		/// mail (for instance, if top priority SMTP relay server in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" />
		/// collection has higher priority than top priority DNS server in <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" />
		/// collection, MailBee will attempt to send to relay servers first, and use direct send
		/// if sending to relay servers failed).</remarks>
		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x00031DED File Offset: 0x00030DED
		// (set) Token: 0x06000C74 RID: 3188 RVA: 0x00031DFA File Offset: 0x00030DFA
		public int Priority
		{
			get
			{
				return this.m_server.j();
			}
			set
			{
				this.m_server.d(value);
			}
		}

		/// <summary>
		/// Gets or sets whether refused recipients should be allowed when submitting a mail message to the server.
		/// </summary>
		/// <value>A boolean value specifying whether refused recipients should be allowed
		/// when submitting a mail message to the server. The default value is <b>true</b>.</value>
		/// <remarks>
		/// <para>If this property is <b>true</b>, MailBee will send the message if at least one
		/// recipient has been accepted by the server. The developer can subscribe to
		/// <see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" /> warning event to keep track of occurrences of this event
		/// in order to receive notification when certain recipient gets refused. Or, the developer
		/// can just call <see cref="M:MailBee.SmtpMail.Smtp.GetRefusedRecipients" /> method after sending the message
		/// to get the list of refused recipients.</para>
		/// <para>The developer can also subscribe to <see cref="E:MailBee.SmtpMail.Smtp.MessageRecipientSubmitted" /> event and control
		/// whether to allow or disallow failed recipients for every recipient separately.</para>
		/// </remarks>
		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x00031E08 File Offset: 0x00030E08
		// (set) Token: 0x06000C76 RID: 3190 RVA: 0x00031E15 File Offset: 0x00030E15
		public bool AllowRefusedRecipients
		{
			get
			{
				return this.m_server.d();
			}
			set
			{
				this.m_server.c(value);
			}
		}

		/// <summary>
		/// Gets or sets the string to be supplied as an argument of HELO/EHLO commands, or a null reference (<b>Nothing</b> in Visual Basic)
		/// to let MailBee autodetect the correct value (see <see cref="M:MailBee.SmtpMail.Smtp.Hello" /> for details).
		/// </summary>
		/// <value>The string to be supplied as an argument of HELO/EHLO commands, or a null reference (<b>Nothing</b> in Visual Basic)
		/// to let MailBee autodetect the correct value (see <see cref="M:MailBee.SmtpMail.Smtp.Hello" /> for details). The default value is a null reference.</value>
		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x00031E23 File Offset: 0x00030E23
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x00031E30 File Offset: 0x00030E30
		public string HelloDomain
		{
			get
			{
				return this.m_server.h();
			}
			set
			{
				this.m_server.a(value);
			}
		}

		/// <summary>
		/// Gets or sets whether the <see cref="T:MailBee.SmtpMail.Smtp" /> component should ignore ESMTP or POP-before-SMTP authentication error (if any)
		/// and still attempt to send the message.
		/// </summary>
		/// <value>The boolean value specifying whether the <see cref="T:MailBee.SmtpMail.Smtp" /> component should ignore ESMTP or POP-before-SMTP authentication error (if any)
		/// and still attempt to send the message. The default value is <b>false</b>.</value>
		/// <remarks>Since ESMTP and POP-before-SMTP authentication is not always necessary in order
		/// to send the message, the component can be told to try to send the message even if
		/// the authentication fails. Usually, SMTP relay servers allow unauthenticated users
		/// to send mail to local recipients only (i.e. to <i>user@localdomain.com</i> but not to
		/// <i>user@remotedomain.com</i>, provided that the SMTP relay server is somewhat like
		/// <i>mail.localdomain.com</i>).</remarks>
		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x00031E3E File Offset: 0x00030E3E
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x00031E4B File Offset: 0x00030E4B
		public bool IgnoreLoginFailure
		{
			get
			{
				return this.m_server.l();
			}
			set
			{
				this.m_server.a(value);
			}
		}

		/// <summary>
		/// Gets or sets the options which can be used to disable certain extended SMTP capabilities.
		/// </summary>
		/// <value>An <see cref="T:MailBee.SmtpMail.ExtendedSmtpOptions" /> value containing bitwise combination
		/// of flags which disable certain extended SMTP capabilities. The default value is
		/// <see cref="F:MailBee.SmtpMail.ExtendedSmtpOptions.Default" /> (unless <see cref="P:MailBee.Global.SafeMode" /> is <b>true</b>).</value>
		/// <remarks>
		/// <para>If this property value is set to <see cref="F:MailBee.SmtpMail.ExtendedSmtpOptions.ClassicSmtpMode" />,
		/// no ESMTP extensions will be used (including PIPELINING and AUTH).</para>
		/// <para>If <see cref="P:MailBee.Global.SafeMode" /> was <b>true</b> to the moment of creating this <see cref="T:MailBee.SmtpMail.SmtpServer" />
		/// object, <see cref="P:MailBee.SmtpMail.SmtpServer.SmtpOptions" /> will be set to 7.</para>
		/// </remarks>
		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x00031E59 File Offset: 0x00030E59
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x00031E66 File Offset: 0x00030E66
		public ExtendedSmtpOptions SmtpOptions
		{
			get
			{
				return this.m_server.b();
			}
			set
			{
				this.m_server.a(value);
			}
		}

		/// <summary>
		/// Gets or sets whether the <see cref="T:MailBee.SmtpMail.Smtp" /> component should perform POP-before-SMTP
		/// authentication prior to connecting to the SMTP server.
		/// </summary>
		/// <value>A boolean value specifying whether the <see cref="T:MailBee.SmtpMail.Smtp" /> component should perform POP-before-SMTP
		/// authentication prior to connecting to the SMTP server. The default value is <b>false</b>.</value>
		/// <remarks>
		/// <para>POP-before-SMTP authentication is used by some older mail systems which do not support
		/// ESMTP authentication to authenticate users. In this scenario, <see cref="T:MailBee.SmtpMail.Smtp" /> component
		/// connects to the POP3 server first, authenticates the user, disconnects from the POP3 server, and immediately
		/// reconnects to the SMTP server.</para>
		/// <para>Automatic POP-before-SMTP authentication (which is performed when this property is <b>true</b>)
		/// requires the POP3 server run on the same host as the SMTP server (e.g. both servers are <i>mail.domain.com</i>).
		/// If it's not so (e.g. <i>pop.domain.com</i> for POP3 and <i>smtp.domain.com</i> for SMTP),
		/// <see cref="M:MailBee.SmtpMail.Smtp.AuthPopBeforeSmtp(System.String,System.Int32,System.String,System.String)" /> method can be called prior to connecting to the SMTP server instead
		/// of setting <see cref="P:MailBee.SmtpMail.SmtpServer.AuthPopBeforeSmtp" /> to <b>true</b>.</para>
		/// <note>After POP-before-SMTP authentication was performed and the connection with the server was established,
		/// there is no need to call <see cref="M:MailBee.SmtpMail.Smtp.Login" /> method. <see cref="M:MailBee.SmtpMail.Smtp.Login" /> method performs ESMTP
		/// authentication only.</note>
		/// </remarks>
		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x00031E74 File Offset: 0x00030E74
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x00031E81 File Offset: 0x00030E81
		public bool AuthPopBeforeSmtp
		{
			get
			{
				return this.m_server.c();
			}
			set
			{
				this.m_server.b(value);
			}
		}

		/// <summary>
		/// Gets or sets the maximum number of simultaneous connections to this SMTP server in multi-thread sending mode.
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" />
		/// </summary>
		/// <value>Non-zero integer specifying the maximum allowed number of simultaneous connections to this server in multi-thread sending mode.
		/// The default value is -1 (number of connections is unlimited).</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><i>value</i> is zero.</exception>
		/// <remarks>
		/// In multi-thread mode (<see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> &gt; 1) the <see cref="T:MailBee.SmtpMail.Smtp" /> component can establish
		/// multiple connections to the same SMTP server. However, if <see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> is fairly high and the server
		/// resticts the number of simultaneous connections from the same IP address to a certain value, it will start rejecting connection attempts
		/// if the current connection count exceeds the allowed limit. In this case, <see cref="P:MailBee.SmtpMail.SmtpServer.MaxConnectionCount" /> property value must be
		/// set to any positive value which does not exceed the corresponding setting on the SMTP server.
		/// </remarks>
		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x00031E8F File Offset: 0x00030E8F
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x00031E9C File Offset: 0x00030E9C
		public int MaxConnectionCount
		{
			get
			{
				return this.m_server.f();
			}
			set
			{
				this.m_server.b(value);
			}
		}

		/// <summary>
		/// Gets or sets the maximum number of e-mail messages which can be sent within a single connection with the server.
		/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.PauseInterval" />
		/// </summary>
		/// <value>Non-zero integer specifying the maximum number of e-mail messages which can be successfully submitted to the SMTP relay server within a single session.
		/// The default value is -1 (number of submissions per session is unlimited).</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><i>value</i> is zero.</exception>
		/// <remarks>
		/// To prevent abuse or spam, many mail servers limit the maximum number of e-mail messages accepted from a client
		/// during a single SMTP session. The developer can use <see cref="P:MailBee.SmtpMail.SmtpServer.MaxSendPerSessionCount" /> property to restrict the number of
		/// e-mail submissions from MailBee to the SMTP relay server within a single session. When this number is exceeded, MailBee will disconnect from
		/// the server and either use another server (if <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection contains other servers
		/// with the same or higher priority) or wait for <see cref="P:MailBee.SmtpMail.SmtpServer.PauseInterval" /> milliseconds and then attempt to connect to the server again to
		/// send another portion of the messages.
		/// </remarks>
		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x00031EAA File Offset: 0x00030EAA
		// (set) Token: 0x06000C82 RID: 3202 RVA: 0x00031EB7 File Offset: 0x00030EB7
		public int MaxSendPerSessionCount
		{
			get
			{
				return this.m_server.i();
			}
			set
			{
				this.m_server.a(value);
			}
		}

		/// <summary>
		/// Gets or sets the amount of time MailBee must wait prior to connecting to the server after last disconnection from this server.
		/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.MaxSendPerSessionCount" />
		/// </summary>
		/// <value>Non-negative integer specifying the mimimum amount of time (in milliseconds) between disconnection from the server and subsequent connection attempt to the same server.
		/// The default value is 0 (no waiting required).</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><i>value</i> is negative.</exception>
		/// <remarks>
		/// To prevent abuse or spam, many mail servers limit the maximum number of connection attempts per minute (or per hour, day, etc) from a single client IP address.
		/// The number of e-mail submissions to the server within a single session may also be restricted (see <see cref="P:MailBee.SmtpMail.SmtpServer.MaxSendPerSessionCount" /> property).
		/// The developer can use <see cref="P:MailBee.SmtpMail.SmtpServer.PauseInterval" /> property to force MailBee to make connections with the server less frequently.
		/// For instance, if the server accepts not more than 20 connections per minute from a single IP address, the developer should set <see cref="P:MailBee.SmtpMail.SmtpServer.PauseInterval" /> value to at least 3000
		/// (3000 * 20 = 60000 milliseconds = 1 minute).
		/// </remarks>
		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x00031EC5 File Offset: 0x00030EC5
		// (set) Token: 0x06000C84 RID: 3204 RVA: 0x00031ED2 File Offset: 0x00030ED2
		public int PauseInterval
		{
			get
			{
				return this.m_server.k();
			}
			set
			{
				this.m_server.c(value);
			}
		}

		/// <summary>
		/// Gets or sets the local end point which will be used when connecting to the SMTP server.
		/// </summary>
		/// <value>A reference to the local end point to be used when connecting to the SMTP server, or a null reference
		/// (<b>Nothing</b> in Visual Basic) if the local end point should be assigned automatically. The default value is a null reference.</value>
		/// <remarks>
		/// <para>If the computer running MailBee has multiple IP addresses assigned (for instance, it has several network adapters installed),
		/// you can set this property to the IP address and port which should be used for outbound connections. See <see cref="M:System.Net.Sockets.Socket.Bind(System.Net.EndPoint)" />
		/// and <see cref="P:System.Net.Sockets.Socket.LocalEndPoint" /> topics for more information.</para>
		/// <para>If you're sending in "direct send" mode (not using SMTP relay server), the property to be set in this case is
		/// <see cref="P:MailBee.SmtpMail.DirectSendServerConfig.LocalEndPoint">Smtp.DirectSendDefaults.LocalEndPoint</see>.</para>
		/// </remarks>
		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x00031EE0 File Offset: 0x00030EE0
		// (set) Token: 0x06000C86 RID: 3206 RVA: 0x00031EED File Offset: 0x00030EED
		public EndPoint LocalEndPoint
		{
			get
			{
				return this.m_server.s();
			}
			set
			{
				this.m_server.a(value);
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x00031EFB File Offset: 0x00030EFB
		internal global::a.d.d Server
		{
			get
			{
				return this.m_server;
			}
		}

		// Token: 0x040008A8 RID: 2216
		private global::a.d.d m_server;
	}
}
