using System;
using System.Globalization;
using System.Text;
using a;
using MailBee.DnsMX;

namespace MailBee
{
	/// <summary>
	/// Provides properties specifying default values and parameter settings which apply to instances of all MailBee classes.
	/// </summary>
	/// <remarks>
	/// <para>The most important property in this class is <see cref="P:MailBee.Global.LicenseKey" /> which unlocks MailBee.NET Objects.</para>
	/// <para>
	/// Changes of the property values of this class affect all MailBee classes
	/// in the current application domain. For instance, if <see cref="P:MailBee.Global.DnsPort" /> is set to 42,
	/// all subsequent DNS MX lookup queries will be initiated on port 42. Or, if <see cref="P:MailBee.Global.DefaultTimeout" />
	/// is set to 500, all subsequent connections will use 0.5 seconds as a timeout value
	/// (however, any connections which are already open will still use their current timeout settings).
	/// </para>
	/// <note>If you're Visual Basic developer, you need to use fully qualified name when accessing properties of this class.
	/// For instance, use <c>MailBee.Global.AutodetectPortAndSslMode</c>, not <c>Global.AutodetectPortAndSslMode</c>.
	/// This is because <c>Global</c> is a keyword in VB.</note>
	/// </remarks>
	// Token: 0x02000030 RID: 48
	public class Global
	{
		// Token: 0x06000133 RID: 307 RVA: 0x00007A61 File Offset: 0x00006A61
		private Global()
		{
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00007A69 File Offset: 0x00006A69
		internal static bool IsWindows
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Gets the list of DNS servers to use in addition to any DNS servers in the config file.
		/// </summary>
		/// <value>A collection of DNS servers which will be added to the entries found in the config file. The default value is an empty collection.</value>
		/// <remarks>
		/// <para>This property affects how <see cref="M:MailBee.DnsMX.DnsServerCollection.Autodetect" /> method and <see cref="M:MailBee.DnsMX.DnsServerCollection.Autodetect(MailBee.DnsMX.DnsAutodetectOptions)">Autodetect(DnsAutodetectOptions)</see> method
		/// with <see cref="F:MailBee.DnsMX.DnsAutodetectOptions.ConfigFiles" /> flag set work.</para>
		/// <para>When this collection is non-empty and MailBee is asked to get the DNS servers from the config file, MailBee will append entries from this collection to the entries found in the config file.
		/// This is useful for .NET Core, UWP, Xamarin where app.config is not available or you need to set the servers in runtime and it's not possible to auto-detect them. So, even if you don't have any app.config
		/// at all, you can mimic having some entries there by populating <see cref="P:MailBee.Global.DnsServers" /> collection.</para>
		/// </remarks>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00007A6C File Offset: 0x00006A6C
		public static DnsServerCollection DnsServers
		{
			get
			{
				return Global.a;
			}
		}

		/// <summary>
		/// Assigns the license key.
		/// </summary>
		/// <value>A string value which contains the license key which unlocks the component.
		/// This property is write-only.</value>
		/// <exception cref="T:MailBee.MailBeeLicenseException">The license key is invalid.</exception>
		/// <remarks>
		/// <para>You can unlock MailBee.NET Objects by setting this property to the valid
		/// permanent or trial license key or by adding <c>MailBee.Global.LicenseKey</c> key
		/// in app.config, web.config, or machine.config file. The 3rd method is to pass the license key as
		/// a parameter when calling a constructor which creates an instance of a component.</para>
		/// <para>This property is static (<b>Shared</b> in Visual Basic). If not set in the
		/// config file, this property must be set before using any static methods creating any instances of
		/// <see cref="T:MailBee.Global" /> class.</para>
		/// </remarks>
		/// <example>Setting this property and creating instances of all licensed classes.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee.AntiSpam;
		/// using MailBee.ImapMail;
		/// using MailBee.Outlook;
		/// using MailBee.Pdf;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Security;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		/// MailBee.Global.LicenseKey = "Permanent or trial license key here";
		/// BayesFilter filter = new BayesFilter();
		/// Imap imp = new Imap();
		/// MsgConvert conv_msg = new MsgConvert();
		/// PstReader reader = new PstReader(@"C:\OutlookMessageBase\Outlook.pst");
		/// HtmlToPdf conv_pdf = new HtmlToPdf();
		/// Pop3 pop = new Pop3();
		/// Smime sm = new Smime();
		/// Smtp mailer = new Smtp();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee.AntiSpam
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Outlook
		/// Imports MailBee.Pdf
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Security
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		/// MailBee.Global.LicenseKey = "Permanent or trial license key here"
		/// Dim filter As New BayesFilter
		/// Dim imp As New Imap
		/// Dim conv_msg As New MsgConvert
		/// Dim reader As New PstReader("C:\OutlookMessageBase\Outlook.pst")
		/// Dim conv_pdf As New HtmlToPdf
		/// Dim pop As New Pop3
		/// Dim sm As New Smime
		/// Dim mailer = New Smtp
		/// </code>
		/// </example>
		/// <example>Setting the license key in the config file and creating instances of all licensed classes.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee.AntiSpam;
		/// using MailBee.ImapMail;
		/// using MailBee.Outlook;
		/// using MailBee.Pdf;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Security;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		/// BayesFilter filter = new BayesFilter();
		/// Imap imp = new Imap();
		/// MsgConvert conv_msg = new MsgConvert();
		/// PstReader reader = new PstReader(@"C:\OutlookMessageBase\Outlook.pst");
		/// HtmlToPdf conv_pdf = new HtmlToPdf();
		/// Pop3 pop = new Pop3();
		/// Smime sm = new Smime();
		/// Smtp mailer = new Smtp();
		///
		/// // XML config file (app.config, web.config, or machine.config):
		///
		/// &lt;?xml version="1.0" encoding="utf-8" ?&gt;
		/// &lt;configuration&gt;
		/// &lt;appSettings&gt;
		/// &lt;add key="MailBee.Global.LicenseKey" value="Permanent or trial license key here"/&gt;
		/// &lt;/appSettings&gt;
		/// &lt;/configuration&gt;
		///
		/// // In .NET 2.0, it can be &lt;applicationSettings&gt; instead of &lt;appSettings&gt;.
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee.AntiSpam
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Outlook
		/// Imports MailBee.Pdf
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Security
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim filter As New BayesFilter
		/// Dim imp As New Imap
		/// Dim conv_msg As New MsgConvert
		/// Dim reader As New PstReader("C:\OutlookMessageBase\Outlook.pst")
		/// Dim conv_pdf As New HtmlToPdf
		/// Dim pop As New Pop3
		/// Dim sm As New Smime
		/// Dim mailer = New Smtp
		///
		/// ' XML config file (app.config, web.config, or machine.config):
		///
		/// &lt;?xml version="1.0" encoding="utf-8" ?&gt;
		/// &lt;configuration&gt;
		/// &lt;appSettings&gt;
		/// &lt;add key="MailBee.Global.LicenseKey" value="Permanent or trial license key here"/&gt;
		/// &lt;/appSettings&gt;
		/// &lt;/configuration&gt;
		///
		/// ' In .NET 2.0, it can be &lt;applicationSettings&gt; instead of &lt;appSettings&gt;.
		/// </code>
		/// </example>
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00007A73 File Offset: 0x00006A73
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00007A7F File Offset: 0x00006A7F
		public static string LicenseKey
		{
			get
			{
				return Resources.Instance.LicenseKeyIsWriteOnlyWarning;
			}
			set
			{
				Global.u = bn.a(value, typeof(Global));
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00007A98 File Offset: 0x00006A98
		internal static void a(Type A_0, string A_1)
		{
			if (Global.u == null || !bn.a(Global.u.f(), A_0))
			{
				object obj = Global.v;
				lock (obj)
				{
					Global.u = bn.a(A_1, A_0);
				}
			}
		}

		/// <summary>
		/// Gets or sets whether MailBee should override SSL mode and/or port to use when it detects well-known mail server hostname (like gmail.com)
		/// or port number (like 995).
		/// </summary>
		/// <value>If <b>true</b>, MailBee will override SSL mode and/or port to use when connecting to the mail server if it detects
		/// well-known mail server hostname or port number. If <b>false</b>, MailBee will always use the values specified by the application.
		/// The default value is <b>true</b>.</value>
		/// <remarks>This property makes it easier for the programmer to implement the logic of connecting to mail servers which require SSL connections.
		/// Currently, when it's <b>true</b>, <b>SslMode</b> of the corresponding <b>Pop3</b>, <b>Smtp</b> or <b>Imap</b> object has the default value
		/// <see cref="F:MailBee.Security.SslStartupMode.Manual" /> and the developer calls <b>Connect</b> or <b>BeginConnect</b> method, the following checks are made:
		/// <list type="bullet">
		/// <item><description>If the hostname is "pop.gmail.com", use <see cref="F:MailBee.Security.SslStartupMode.OnConnect" /> mode and port 995.</description></item>
		/// <item><description>If the hostname is "imap.gmail.com", use <see cref="F:MailBee.Security.SslStartupMode.OnConnect" /> mode and port 993.</description></item>
		/// <item><description>If the hostname is "smtp.gmail.com", use <see cref="F:MailBee.Security.SslStartupMode.UseStartTlsIfSupported" /> mode if the application specifies port 25 or 587, or <see cref="F:MailBee.Security.SslStartupMode.OnConnect" /> if the port specified is 465.</description></item>
		/// <item><description>If the hostname is "pop3.live.com", use <see cref="F:MailBee.Security.SslStartupMode.OnConnect" /> mode and port 995.</description></item>
		/// <item><description>If the hostname is "smtp.live.com", use <see cref="F:MailBee.Security.SslStartupMode.UseStartTlsIfSupported" /> mode if the application specifies port 25 or 587.</description></item>
		/// <item><description>If the hostname is "pop-mail.outlook.com" or "pop3-mail.outlook.com", use <see cref="F:MailBee.Security.SslStartupMode.OnConnect" /> mode and port 995.</description></item>
		/// <item><description>If the hostname is "imap-mail.outlook.com", use <see cref="F:MailBee.Security.SslStartupMode.OnConnect" /> mode and port 993.</description></item>
		/// <item><description>If the hostname is "smtp-mail.outlook.com", use <see cref="F:MailBee.Security.SslStartupMode.UseStartTlsIfSupported" /> mode and port 587.</description></item>
		/// <item><description>If the hostname is "imap.mail.yahoo.com", use <see cref="F:MailBee.Security.SslStartupMode.OnConnect" /> mode and port 993.</description></item>
		/// <item><description>If the hostname is "pop.mail.yahoo.com", use <see cref="F:MailBee.Security.SslStartupMode.OnConnect" /> mode and port 995.</description></item>
		/// <item><description>If the hostname is "smtp.mail.yahoo.com", use <see cref="F:MailBee.Security.SslStartupMode.OnConnect" /> mode and port 465.</description></item>
		/// <item><description>If the hostname ends with ".office365.com" or ".outlook.com" (but not "pop-mail.outlook.com", "pop3-mail.outlook.com", "imap-mail.outlook.com", "smtp-mail.outlook.com"), use <see cref="F:MailBee.Security.SslStartupMode.UseStartTlsIfSupported" /> mode and regular port (applies to SMTP, IMAP, POP3).</description></item>
		/// <item><description>If the hostname is not well-known, use <see cref="F:MailBee.Security.SslStartupMode.UseStartTlsIfSupported" /> mode if the application specifies port 587 for SMTP connection,
		/// or use <see cref="F:MailBee.Security.SslStartupMode.OnConnect" /> mode if the port is 465 for SMTP, 995 for POP3 or 993 for IMAP.</description></item>
		/// </list>
		/// If you want to manually specify port and SSL mode, set this property value to <b>false</b>. For example, this can be useful if the mail server you're connecting to
		/// runs a regular (not SSL) POP3 service on the dedicated SSL POP3 port 995 and you want to use <see cref="F:MailBee.Security.SslStartupMode.Manual" /> mode.
		/// <note>SSL mode and port overriding will not occur if the application itself changes <b>SslMode</b> from its default value <see cref="F:MailBee.Security.SslStartupMode.Manual" />.</note>
		/// <para>Note that in Visual Basic you need to use the fully qualified name when accessing this property.
		/// Use <c>MailBee.Global.AutodetectPortAndSslMode</c>, not <c>Global.AutodetectPortAndSslMode</c>.
		/// This is because <c>Global</c> is a keyword in VB.</para>
		/// </remarks>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00007AF8 File Offset: 0x00006AF8
		// (set) Token: 0x0600013A RID: 314 RVA: 0x00007AFF File Offset: 0x00006AFF
		public static bool AutodetectPortAndSslMode
		{
			get
			{
				return Global.b;
			}
			set
			{
				Global.b = value;
			}
		}

		/// <summary>
		/// Gets or sets the default timeout value (in milliseconds)
		/// of all MailBee classes which allow the developer to set timeout value.
		/// </summary>
		/// <value>An integer value which will be used as an initial value of
		/// <b>Timeout</b> property during creating instances of any MailBee class which implements <b>Timeout</b> property.
		/// The default value is 20000 (20 seconds).</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is negative.</exception>
		/// <remarks>If set to zero, the default timeout setting will be "wait indefinitely".
		/// <note><see cref="P:MailBee.Global.DefaultTimeout" /> field has no effect on UDP timeout default value (<see cref="P:MailBee.DnsMX.DnsServer.UdpTimeout" /> property).</note>
		/// </remarks>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00007B07 File Offset: 0x00006B07
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00007B0E File Offset: 0x00006B0E
		public static int DefaultTimeout
		{
			get
			{
				return Global.c;
			}
			set
			{
				if (value < 0)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				Global.c = value;
			}
		}

		/// <summary>
		/// Gets or sets the string to be used instead of the actual password data in the log when
		/// <see cref="P:MailBee.Logger.HidePasswords" /> is <b>true</b>.
		/// </summary>
		/// <value>The string to replace the actual password data in the log file or memory log.
		/// The default value is "********".</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00007B22 File Offset: 0x00006B22
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00007B29 File Offset: 0x00006B29
		public static string PrivateDataCover
		{
			get
			{
				return Global.d;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				Global.d = value;
			}
		}

		/// <summary>
		/// Gets or sets the maximum length (in bytes) of the multi-line data (request to a server or response from a server)
		/// which will be inserted into the log without truncation.
		/// </summary>
		/// <value>An integer value containing the maximum length (in bytes) of the multi-line data (request to a server or response from a server)
		/// which will be inserted into the log without truncation. The default value is 128.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is negative.</exception>
		/// <remarks>This property allows the developer to limit the maximum length of large
		/// textual data (such as client requests and server responses) to be inserted in the log.
		/// This parameter has no effect if logging is not used.
		/// <note>POP3 requests and SMTP responses are always printed into the log completely. This is because
		/// POP3 requests and SMTP responses are small, and all the information in this data
		/// is very important and should not be truncated.</note>
		/// </remarks>
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00007B3C File Offset: 0x00006B3C
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00007B43 File Offset: 0x00006B43
		public static int MaxMultiLineDataLength
		{
			get
			{
				return Global.e;
			}
			set
			{
				if (value < 0)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				Global.e = value;
			}
		}

		/// <summary>
		/// Gets or sets the port on which to communicate with DNS servers.
		/// </summary>
		/// <value>The integer value containing the port number to connect to DNS servers on. The default value is 53 (Domain Name Server port).</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> does not denote a valid port number.</exception>
		/// <remarks> In some rare cases, the developer may need to set it to 42 (Host Name Server port).</remarks>
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00007B57 File Offset: 0x00006B57
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00007B5E File Offset: 0x00006B5E
		public static int DnsPort
		{
			get
			{
				return Global.f;
			}
			set
			{
				if (value > 65535 || value < 0)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				Global.f = value;
			}
		}

		/// <summary>
		/// Gets or sets the maximum number of seriated failures of the DNS server required in order to consider
		/// the DNS server down.
		/// </summary>
		/// <value>The number of seriated failures of the DNS server which needs to be achieved in order to consider this server down.
		/// The default value is 3.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is less than 1.</exception>
		/// <remarks>
		/// <para>When making DNS MX lookup queries, it's normal that the DNS server does not
		/// respond in appropriate time frame sometimes. In this case, the query is sent second
		/// time. If the second (or <i>n-th</i>, if <see cref="P:MailBee.DnsMX.DnsServer.UdpRetryCount" /> is <i>n</i>) attempt fails too, the DNS server is put aside (set in quarantine)
		/// and another DNS server is tried (however, if no more servers available, an error occurs).
		/// The amount of time the DNS server spends in quarantine is set by <see cref="P:MailBee.Global.DnsNextAttemptInterval" /> field.
		/// Once this time is over, the DNS server is returned back to the working servers set,
		/// and can be used again. If the DNS server again did not responded to two (or <i>n</i>) queries
		/// one by one, it's set in quarantine again. When the number of settings in quarantine
		/// is going to reach <see cref="P:MailBee.Global.DnsMaxFailureCount" />, the server is considered completely down,
		/// and will not be tried any longer (or at least until the application explicitly calls
		/// <see cref="M:MailBee.DnsMX.DnsServer.Reset" /> method).</para>
		/// <para>If, however, the DNS server having non-zero number of failures does respond
		/// to any query, the failure counter is reset (i.e. only "one by one" failures are counted).
		/// Thus, temporary DNS failures are discarded while permanent or long-term downs
		/// are recognized correctly.</para>
		/// </remarks>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00007B7A File Offset: 0x00006B7A
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00007B81 File Offset: 0x00006B81
		public static int DnsMaxFailureCount
		{
			get
			{
				return Global.g;
			}
			set
			{
				if (value < 1)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				Global.g = value;
			}
		}

		/// <summary>
		/// Gets or sets the amount of time (in milliseconds) the failed DNS server spends in quarantine.
		/// </summary>
		/// <value>The length of the period (in milliseconds) the failed DNS server spends in quarantine. The default value is 1000 (1 second).</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is negative.</exception>
		/// <remarks>
		/// If the DNS server didn't responded <see cref="P:MailBee.DnsMX.DnsServer.UdpRetryCount" /> running,
		/// it's set in quarantine for <see cref="P:MailBee.Global.DnsNextAttemptInterval" /> milliseconds. During this interval,
		/// the server is not used (other servers used if any, or an error occurs if all the servers are in
		/// quarantine). If the number of quarantines reaches <see cref="P:MailBee.Global.DnsMaxFailureCount" />,
		/// the server is disabled instead of being set in quarantine (see <see cref="P:MailBee.Global.DnsMaxFailureCount" /> field
		/// for details).
		/// </remarks>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00007B95 File Offset: 0x00006B95
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00007B9C File Offset: 0x00006B9C
		public static int DnsNextAttemptInterval
		{
			get
			{
				return Global.h;
			}
			set
			{
				if (value < 0)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				Global.h = value;
			}
		}

		/// <summary>
		/// Gets or sets the default <see cref="T:System.Globalization.CultureInfo" /> to be used for string comparisons and conversions.
		/// </summary>
		/// <value>A reference to the <see cref="T:System.Globalization.CultureInfo" /> object
		/// to be used for string comparisons and conversions. The default value is <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00007BB0 File Offset: 0x00006BB0
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00007BB7 File Offset: 0x00006BB7
		public static CultureInfo DefaultCulture
		{
			get
			{
				return Global.i;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				Global.i = value;
			}
		}

		/// <summary>
		/// Gets or sets the default <see cref="T:System.Text.Encoding" /> to be used for byte-to-string and string-to-byte conversions when
		/// no encoding is specified.
		/// </summary>
		/// <value>A reference to the <see cref="T:System.Text.Encoding" /> object to be used for byte-to-string and string-to-byte conversions when
		/// no encoding is specified. The default value is <see cref="P:System.Text.Encoding.Default" />.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00007BCA File Offset: 0x00006BCA
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00007BD1 File Offset: 0x00006BD1
		public static Encoding DefaultEncoding
		{
			get
			{
				return Global.j;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				Global.j = value;
			}
		}

		/// <summary>
		/// Gets or sets the default mail server name to be used when no server name specified.
		/// </summary>
		/// <value>The string containing the default mail server name to be used when no server name specified. The default value is "localhost".</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00007BE4 File Offset: 0x00006BE4
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00007BEB File Offset: 0x00006BEB
		public static string DefaultServerName
		{
			get
			{
				return Global.k;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				Global.k = value;
			}
		}

		/// <summary>
		/// Gets or sets the default size (in bytes) of TCP buffer.
		/// </summary>
		/// <value>The default size (in bytes) of TCP buffer. The default value is 65536.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is less than 1.</exception>
		/// <remarks>
		/// <para>The developer may consider to reduce this value to make MailBee raise <b>DateReceived</b>, <b>DateSent</b>,
		/// and similar events more often.</para>
		/// <para>Increasing this property value may improve performance because MailBee will send and receive
		/// data in larger chunks.</para></remarks>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00007BFE File Offset: 0x00006BFE
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00007C05 File Offset: 0x00006C05
		public static int TcpBufSize
		{
			get
			{
				return Global.l;
			}
			set
			{
				if (value < 1)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				Global.l = value;
			}
		}

		/// <summary>
		/// Gets or sets whether pipelining (joining commands in batches) must be enabled by default.
		/// </summary>
		/// <value>If <b>true</b>, the pipelining will be enabled by default; otherwise, disabled. The default value is <b>true</b>.</value>
		/// <remarks>If this property value is <b>true</b> and pipelining was not explicitly disabled
		/// and the mail server supports pipelining, it will be used. Using pipelining greatly
		/// increases performance of communication with the mail server.
		/// <note>If <see cref="P:MailBee.Global.SafeMode" /> is <b>true</b>, <see cref="P:MailBee.Global.Pipelining" /> value will be set to <b>false</b>
		/// and the pipelining will be disabled.</note>
		/// The developer, however, may still connect to the mail server with pipelining
		/// enabled using <b>Connect</b> method overload which explicitly
		/// specifies whether pipelining should be used or not. For instance, for <see cref="T:MailBee.Pop3Mail.Pop3" /> class, such
		/// overload is <see cref="M:MailBee.Pop3Mail.Pop3.Connect(System.String,System.Int32,System.Boolean)" />.
		/// </remarks>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00007C19 File Offset: 0x00006C19
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00007C29 File Offset: 0x00006C29
		public static bool Pipelining
		{
			get
			{
				return !Global.n && Global.m;
			}
			set
			{
				Global.m = value;
			}
		}

		/// <summary>
		/// Gets or sets whether safe mode (prefer compatibility instead of performance) must be ENABLED by default.
		/// </summary>
		/// <value>If <b>true</b>, many performance extensions (including <see cref="P:MailBee.Global.Pipelining" />) will be DISABLED by default;
		/// otherwise, they will be enabled (unless they have not been explicitly disabled via their
		/// corresponding options). The default value is <b>false</b> (safe mode is off and the extensions are enabled).</value>
		/// <remarks>
		/// <para>
		/// The purpose of this property is to troubleshoot various issues with incorrect
		/// implementations of mail protocols on some servers. When <see cref="P:MailBee.Global.SafeMode" /> is enabled,
		/// MailBee downgrades its capabilities to the level which still provides all the features
		/// but with reduced performance.</para>
		/// <para>Another effect of <see cref="P:MailBee.Global.SafeMode" /> enabled is changing the order
		/// in which authentication methods are tried for availibility. By default, MailBee attempts to
		/// use secure methods and downgrades to non-secure ones only if secure methods are not available.
		/// In <see cref="P:MailBee.Global.SafeMode" />, this behavior is reversed. However, if the list of desired methods
		/// is limited to secure methods only (for instance, <see cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,MailBee.AuthenticationMethods)" />
		/// was called with <i>authMethods</i> parameter set to <see cref="F:MailBee.AuthenticationMethods.Apop" />),
		/// MailBee will NOT attempt to use non-secure methods even in safe mode.</para>
		/// <para>Setting <see cref="P:MailBee.Global.SafeMode" /> to <b>true</b> changes the defaults as follows:
		/// <list type="bullet">
		/// <item><description>Pipelining is disabled (<see cref="P:MailBee.Global.Pipelining" /> will return <b>false</b>)</description></item>
		/// <item><description><see cref="F:MailBee.AuthenticationOptions.PreferSimpleMethods" /> is enabled</description></item>
		/// <item><description>All ESMTP extensions except AUTH (SMTP authentication) are disabled (<see cref="P:MailBee.SmtpMail.SmtpServer.SmtpOptions" /> is 7)</description></item>
		/// </list>
		/// </para>
		/// <note>
		/// <see cref="P:MailBee.Global.SafeMode" /> property specifies defaults only for newly created connection settings objects.
		/// Thus, it must be set BEFORE creating instances of MailBee classes which are containers of the
		/// connection settings (i.e. <see cref="T:MailBee.SmtpMail.SmtpServer" />). The property value does not have any effect on
		/// <see cref="T:MailBee.SmtpMail.SmtpServer" /> objects already created.
		/// </note>
		/// <para>However, even if certain connection settings object was created AFTER <see cref="P:MailBee.Global.SafeMode" /> property had already
		/// been set, its effect can be overridden using such object's properties or method parameters which explicitly
		/// control the corresponding options. For instance, the developer may manually change
		/// <see cref="P:MailBee.SmtpMail.SmtpServer.SmtpOptions" /> value after it was set during construction
		/// of the object.</para>
		/// <para>Note that in Visual Basic you need to use the fully qualified name when accessing this property.
		/// Use <c>MailBee.Global.SafeMode</c>, not <c>Global.SafeMode</c>.
		/// This is because <c>Global</c> is a keyword in VB.</para>
		/// </remarks>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00007C31 File Offset: 0x00006C31
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00007C38 File Offset: 0x00006C38
		public static bool SafeMode
		{
			get
			{
				return Global.n;
			}
			set
			{
				Global.n = value;
			}
		}

		/// <summary>
		/// Gets or sets if MailBee must disable security algorithms which are not FIPS-compliant.
		/// </summary>
		/// <value>If <b>true</b>, MD5 dependent authentication methods will be disabled. If <b>false</b>, all authentication methods will be enabled.</value>
		/// The default value is <b>false</b>.
		/// <remarks>
		/// <para>This property should only be set if the target machines where MailBee is being used must conform to a FIPS 140-2 standard. Such machines
		/// have HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\Lsa\FipsAlgorithmPolicy\Enabled set to 1.</para>
		/// <para>By default, MailBee does not use weak algorithms like MD5 and RC4 (even if <see cref="P:MailBee.Global.FipsMode" /> is <b>false</b>) and uses
		/// stronger methods like SHA1 instead (this concerns S/MIME, SSL, digests of Message-ID hashes, etc). However, there are things which
		/// can only be implemented via MD5. They include <see cref="F:MailBee.AuthenticationMethods.Apop" />, <see cref="F:MailBee.AuthenticationMethods.SaslCramMD5" />, <see cref="F:MailBee.AuthenticationMethods.SaslDigestMD5" />
		/// authentication methods. When <see cref="P:MailBee.Global.FipsMode" /> is enabled, MailBee will never use these methods even if they are supported by the mail server.</para>
		/// <para><see cref="P:MailBee.Global.FipsMode" /> also affects how SHA1 and SHA256 algorithms are used with <see cref="T:MailBee.Security.DomainKeys" />. In FIPS mode, MailBee will pick FIPS-compliant
		/// implementations of these algorithms instead of their managed code counterparts (managed code versions are faster but not FIPS-compliant). If <see cref="P:MailBee.Global.FipsMode" /> is NOT enabled and
		/// the current system is FIPS-compliant, MailBee will try a non-FIPS method first. It will fail with an exception, MailBee will catch that exception and fall back to a FIPS method.
		/// Enabling <see cref="P:MailBee.Global.FipsMode" /> avoids penalty of trying the method which will fail anyway.</para>
		/// <para>SSL and S/MIME functions of MailBee are by default immune to FIPS restrictions and use FIPS-compliant methods.</para>
		/// <note>If the current system if FIPS-enabled and you didn't set <see cref="P:MailBee.Global.FipsMode" /> to <b>true</b>, you may get <see cref="T:System.InvalidOperationException" /> exceptions and related errors
		/// (mostly, with MD5-based authentication mechanisms). This is because .NET Framework will block MailBee's attempts to create instances of FIPS-noncompliant classes.</note>
		/// </remarks>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00007C40 File Offset: 0x00006C40
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00007C47 File Offset: 0x00006C47
		public static bool FipsMode
		{
			get
			{
				return Global.o;
			}
			set
			{
				Global.o = value;
			}
		}

		/// <summary>
		/// Gets or sets if MailBee should attempt to fix bad datetime values instead of throwing an exception.
		/// </summary>
		/// <value>If <b>true</b> and the string date in the message being parsed contains time with invalid values of hours, minutes or seconds,
		/// <see cref="P:MailBee.Mime.MailMessage.Date" /> property will return a valid datetime which is closest to the source invalid value.
		/// If <b>false</b> (the default value), <see cref="T:MailBee.MailBeeDateParsingException" /> will be thrown in this case or
		/// <see cref="P:MailBee.Mime.MailMessage.Date" /> property will return <see cref="F:System.DateTime.MinValue" />
		/// (depending on <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions">MailBee.Mime.MailMessage.ThrowExceptions</see> value).</value>
		/// <remarks>
		/// <para>For instance, the message has <c>Date: Fri, 30 May 2014 09:51:79 GMT</c> in its headers. <c>79</c> is incorrect value for seconds.
		/// By default, MailBee will not parse such date. You can, however, enable <see cref="P:MailBee.Global.FixBadDates" /> and MailBee will return
		/// the datetime which corresponds to <c>30 May 2014 09:51:59 GMT</c> value.</para>
		/// <para>This lets the application ignore small errors in Date values which are often the case with messages created by
		/// some low quality mail programs or spam generators.</para>
		/// <para><see cref="M:MailBee.Mime.MailMessage.SetDateFromString(System.String)">MailMessage.SetDateFromString</see> method, <see cref="P:MailBee.ImapMail.Envelope.Date">Envelope.Date</see>
		/// (and all other properties dealing with MIME Date format) are also affected by this setting.</para>
		/// <note>MailBee can fix only time part in wrong dates. Wrong days, months or years cannot be tolerated because
		/// the rounding difference will be too significant for getting satisfactory results.</note>
		/// </remarks>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00007C4F File Offset: 0x00006C4F
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00007C56 File Offset: 0x00006C56
		public static bool FixBadDates
		{
			get
			{
				return Global.p;
			}
			set
			{
				Global.p = value;
			}
		}

		/// <summary>
		/// Gets or sets the default SMTP MX server name to be used to send mail in direct send mode
		/// to the recipients whose e-mail address contains no domain part.
		/// </summary>
		/// <value>The name of SMTP server to relay mail in direct send mode when it's impossible
		/// to determine recipient's own SMTP MX server because domain is missing in e-mail address,
		/// or a null reference (<b>Nothing</b> in Visual Basic) to use local machine name as SMTP server
		/// name.</value>
		/// <remarks>
		/// <para>When this property is a null reference (default value),
		/// the local machine name will be used as the name of SMTP MX server for sending mail to e-mail addresses
		/// like <i>jdoe</i> (as opposed to <i>jdoe@domain</i>) in direct send mode.</para>
		/// <para>When sending to a relay SMTP server, all the recipients are submitted to the relay
		/// server, and <see cref="P:MailBee.Global.LocalSmtpMXServerName" /> value is not used.</para>
		/// <note>If <see cref="P:MailBee.Global.LocalSmtpMXServerName" /> is set to an empty string (<see cref="F:System.String.Empty" />)
		/// rather than to a null reference, MailBee will attempt to perform MX lookup query for
		/// an empty domain name on direct send attempt, which would result in an error.</note>
		/// </remarks>
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00007C5E File Offset: 0x00006C5E
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00007C65 File Offset: 0x00006C65
		public static string LocalSmtpMXServerName
		{
			get
			{
				return Global.q;
			}
			set
			{
				Global.q = value;
			}
		}

		/// <summary>
		/// Gets or sets whether MailBee should put plain-text and HTML part before any other text parts.
		/// </summary>
		/// <value>If <b>true</b>, MailBee will not re-arrange MIME parts when building the message from the existing message. If <b>false</b>,
		/// MailBee will put plain-text and HTML parts first. The default value is <b>true</b>.</value>
		/// <remarks>This is special use property which is only imporant when you're re-sending existing messages. It has no sense for parsing
		/// messages or sending new messages. Some mail clients require well-defined order of text parts (usually,
		/// when there are more body types than just plain-text and HTML, such as <i>text/watch-html</i>i&gt;).</remarks>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00007C6D File Offset: 0x00006C6D
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00007C74 File Offset: 0x00006C74
		public static bool PreserveMimePartOrder
		{
			get
			{
				return Global.r;
			}
			set
			{
				Global.r = value;
			}
		}

		/// <summary>
		/// Gets or sets the minimum length of a line which needs wrapping.
		/// </summary>
		/// <value>The maximum length of unwrapped line of text. The default value is 76.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is less than 76 or larger than 255.</exception>
		/// <remarks>
		/// <para>This is advanced property needed only when you're re-sending (forwarding) existing messages.</para>
		/// <para>MIME requires body lines be wrapped if they exceed 76 chars. Normally it's not an issue as MailBee automatically wraps all the lines
		/// when building the message and this does not cause any artifacts (quoted-printable encoding takes care of this).
		/// Sometimes, however, if you have an existing message with no quoted-printable or base64 encoding and with lengthy lines, you may need to increase this value
		/// if you want to keep its formatting (avoid adding extra line breaks) after re-sending.</para>
		/// <note>Having lines with more than 76 chars is MIME standards violation. When making new messages, you should
		/// avoid chaning the default value of this property unless you have a very good reason for this. Again, by default
		/// MailBee utilizes quoted-printable encoding to transparently wrap lines without any extra line breaks. You should
		/// use this property only if the mail reader of the recipient cannot deal with quoted-printable (or base64).</note>
		/// </remarks>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00007C7C File Offset: 0x00006C7C
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00007C83 File Offset: 0x00006C83
		public static int UnwrappedLineLengthLimit
		{
			get
			{
				return Global.s;
			}
			set
			{
				if (value < 76 || value > 255)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				Global.s = value;
			}
		}

		/// <summary>
		/// Gets or sets whether MailBee should try to connect to IPv4 endpoints before IPv6 endpoints when connecting to mail servers.
		/// </summary>
		/// <value>If <b>true</b> and a mail server's host name is resolved in multiple IP addresses, MailBee will try IPv4 IP addresses first. If <b>false</b>, MailBee will try
		/// IPv4 and IPv6 addresses in the same order they are returned by the OS. The defaut value is <b>true</b>.</value>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00007CA0 File Offset: 0x00006CA0
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00007CA7 File Offset: 0x00006CA7
		public static bool PreferIPv4Hosts
		{
			get
			{
				return Global.t;
			}
			set
			{
				Global.t = value;
			}
		}

		/// <summary>
		/// Gets the version of the MailBee assembly.
		/// </summary>
		/// <value>A string which contains the version of the MailBee assembly in
		/// MajorVersion.MinorVersion.Revision.Build format.</value>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00007CAF File Offset: 0x00006CAF
		public static string Version
		{
			get
			{
				return "11.2.0.590";
			}
		}

		// Token: 0x04000133 RID: 307
		private static DnsServerCollection a = new DnsServerCollection();

		// Token: 0x04000134 RID: 308
		private static bool b = true;

		// Token: 0x04000135 RID: 309
		internal static int c = 20000;

		// Token: 0x04000136 RID: 310
		private static string d = "********";

		// Token: 0x04000137 RID: 311
		private static int e = 128;

		// Token: 0x04000138 RID: 312
		private static int f = 53;

		// Token: 0x04000139 RID: 313
		private static int g = 3;

		// Token: 0x0400013A RID: 314
		private static int h = 1000;

		// Token: 0x0400013B RID: 315
		private static CultureInfo i = CultureInfo.InvariantCulture;

		// Token: 0x0400013C RID: 316
		private static Encoding j = Encoding.Default;

		// Token: 0x0400013D RID: 317
		private static string k = "localhost";

		// Token: 0x0400013E RID: 318
		private static int l = 65536;

		// Token: 0x0400013F RID: 319
		private static bool m = true;

		// Token: 0x04000140 RID: 320
		private static bool n = false;

		// Token: 0x04000141 RID: 321
		private static bool o = false;

		// Token: 0x04000142 RID: 322
		private static bool p = false;

		// Token: 0x04000143 RID: 323
		private static string q = null;

		// Token: 0x04000144 RID: 324
		private static bool r = true;

		// Token: 0x04000145 RID: 325
		private static int s = 76;

		// Token: 0x04000146 RID: 326
		private static bool t = true;

		// Token: 0x04000147 RID: 327
		internal static bm u = null;

		// Token: 0x04000148 RID: 328
		private static object v = new object();

		// Token: 0x04000149 RID: 329
		internal const string w = ".NET 4.5";

		// Token: 0x0400014A RID: 330
		internal const string x = "590";

		// Token: 0x0400014B RID: 331
		internal const string y = "11.2.0";

		// Token: 0x0400014C RID: 332
		internal const string z = "11.2.0.590";

		// Token: 0x0400014D RID: 333
		internal const string aa = "11.2.0 build 590 for .NET 4.5";
	}
}
