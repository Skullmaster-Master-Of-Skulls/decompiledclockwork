using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using a.d;
using MailBee.DnsMX;
using MailBee.Mime;

namespace MailBee.AntiSpam
{
	/// <summary>
	/// Provides methods to filter spam by checking e-mails and IP addresses against DNS RBL databases.
	/// </summary>
	/// <remarks>
	/// <para>The methods of this class make DNS queries to RBL servers to check if a particular address is in blacklists. Multiple RBLs can be checked simultaneously, greatly improving performance.</para>
	/// <para>If you don't know the IP address but have a mail message you want to check, you can also pass a <see cref="T:MailBee.Mime.MailMessage" /> and MailBee will extract the originating IP address from
	/// Received headers.</para>
	/// <para>Unlike <see cref="T:MailBee.AntiSpam.BayesFilter" /> class, this class doesn't require you to train the filter first, it's always ready for immediate use.</para>
	/// <para>Popular RBLs you can use (although you're free to change or extend this list in any way):
	/// <list type="bullet">
	/// <item><description>zen.spamhaus.org</description></item>
	/// <item><description>bl.spamcop.net</description></item>
	/// <item><description>cbl.abuseat.org</description></item>
	/// </list>
	/// </para>
	/// <note>RBLs are third-party resources, they can block DNS requests from your machine for any reason (for instance, if you make too many queries daily or hourly).
	/// Moreover, some RBLs like Barracuda won't let you use them until you create an account in their system. It's recommended to keep volume of DNS queries as low as possible. For instance,
	/// you should disable DNS TCP and leave only DNS UDP. Also, MailBee by default caches earlier received results of checking IP addresses in <see cref="T:MailBee.DnsMX.DnsCache" /> so it won't make
	/// another request if the given IP address has already been checked during the current session of your program.</note>
	/// <note>When passing DNS RBL host name, be sure to make no typos. The nature of DNS is that if you make a typo in RBL name, it will have an effect like there is no IP address in the given RBL
	/// but no error may occur. This is because there is no actual connection with any server occurs, RBL is purely DNS thing. Errors usually occur only if for some queries your DNS server time out
	/// for some reason.</note>
	/// <para>You can combine using RBLs with Bayesian filter (<see cref="T:MailBee.AntiSpam.BayesFilter" /> class) or DKIM checks (e.g. <see cref="M:MailBee.Mime.MailMessage.DomainKeysVerify" />).
	/// It's also possible to check reverse DNS (PTR), MX records, SPF. Check "Filter spam with DNS queries (MX, SPF, DKIM, reverse DNS)" tutorial in Developer's Guide for more.</para>
	/// </remarks>
	/// <example>
	/// <para>This sample checks an e-mail against popular RBLs (the e-mail is loaded from a file but could also be received from a mail server, the only requirement is that the message must have Received header
	/// from which MailBee will determine the IP address the message originated from).</para>
	/// <para>The sample also fine-tunes DNS checking routine for better performance (at cost of lower accuracy). You can remove "For performance sake" section to return to default DNS settings.</para>
	/// <para>This is multi-threaded (and faster) version of the sample from <see cref="M:MailBee.AntiSpam.RblFilter.#ctor" /> topic.</para>
	/// <code lang="C#">
	/// using System;
	/// using MailBee;
	/// using MailBee.Mime;
	/// using MailBee.DnsMX;
	/// using MailBee.AntiSpam;
	///
	/// class Sample
	/// {
	/// 	static void Main(string[] args)
	/// 	{
	/// 		RblFilter rbl = new RblFilter();
	///
	/// 		// Logging is helpful for debugging.
	/// 		rbl.Log.Enabled = true;
	/// 		rbl.Log.Filename = @"C:\Temp\log.txt";
	/// 		rbl.Log.Format = LogFormatOptions.AddContextInfo; // Context info is useful in multi-threaded mode.
	/// 		rbl.Log.Clear();
	///
	/// 		// RBL check needs DNS servers.
	/// 		rbl.DnsServers.Autodetect();
	///
	/// 		// For performance sake, avoid making redundant TCP queries. UDP is enough with RBL.
	/// 		// Also, the default 5000ms timeout can be too long.
	/// 		foreach (DnsServer dns in rbl.DnsServers)
	/// 		{
	/// 			dns.TryTcp = false;
	/// 			dns.UdpTimeout = 500;
	///
	/// 			// Or you can leave UdpRetryCount=2 (default), it will end up in increased times to check against dead/slow RBLs
	/// 			// but the results will be more accurate.
	/// 			dns.UdpRetryCount = 1;
	/// 		}
	///
	/// 		// Multi-threaded mode. This sample will run faster than single-threaded version.
	/// 		rbl.MaxThreadCount = -1;
	///
	/// 		// Grab some mail message to check. In production, you can get it from IMAP server or elsewhere.
	/// 		MailMessage msg = new MailMessage();
	/// 		msg.LoadMessage(@"C:\Temp\msg.eml");
	///
	/// 		// Ask some popular RBLs about this message.
	/// 		RblStatusCollection statuses = rbl.GetRblStatusesOfMailOriginatingIPAddress(msg, 0,
	/// 			new string[] { "zen.spamhaus.org", "bl.spamcop.net", "cbl.abuseat.org" });
	/// 		if (statuses == null)
	/// 		{
	/// 			Console.WriteLine("Can't extract originating IP address from the e-mail");
	/// 		}
	/// 		else
	/// 		{
	/// 			Console.WriteLine("Is in RBLs: " + statuses.IsInRbls.ToString());
	/// 			foreach (RblStatus status in statuses)
	/// 			{
	/// 				Console.WriteLine(string.Format("RBL: {0}, IP found: {1}, RBL check resulted in error: {2}, RBL reply: {3}",
	/// 					status.RblHost, status.IsIPAddressInRbl, status.IsError, status.RblReplyText));
	/// 			}
	/// 		}
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// Imports MailBee
	/// Imports MailBee.Mime
	/// Imports MailBee.DnsMX
	/// Imports MailBee.AntiSpam
	///
	/// Class Sample
	/// 	Shared Sub Main(ByVal args As String())
	/// 		Dim rbl As New RblFilter()
	///
	/// 		' Logging is helpful for debugging.
	/// 		rbl.Log.Enabled = True
	/// 		rbl.Log.Filename = "C:\Temp\log.txt"
	/// 		rbl.Log.Format = LogFormatOptions.AddContextInfo ' Context info is useful in multi-threaded mode.
	/// 		rbl.Log.Clear()
	///
	/// 		' RBL check needs DNS servers.
	/// 		rbl.DnsServers.Autodetect()
	///
	/// 		' For performance sake, avoid making redundant TCP queries. UDP is enough with RBL.
	/// 		' Also, the default 5000ms timeout can be too long.
	/// 		For Each dns As DnsServer In rbl.DnsServers
	/// 			dns.TryTcp = False
	/// 			dns.UdpTimeout = 500
	///
	/// 			' Or you can leave UdpRetryCount=2 (default), it will end up in increased times to check against dead/slow RBLs
	/// 			' but the results will be more accurate.
	/// 			dns.UdpRetryCount = 1
	/// 		Next
	///
	/// 		' Multi-threaded mode. This sample will run faster than single-threaded version.
	/// 		rbl.MaxThreadCount = -1
	///
	/// 		' Grab some mail message to check. In production, you can get it from IMAP server or elsewhere.
	/// 		Dim msg As New MailMessage()
	/// 		msg.LoadMessage("C:\Temp\msg.eml")
	///
	/// 		' Ask some popular RBLs about this message.
	/// 		Dim statuses As RblStatusCollection = rbl.GetRblStatusesOfMailOriginatingIPAddress(msg, 0, _
	/// 		 New String() {"zen.spamhaus.org", "bl.spamcop.net", "cbl.abuseat.org"})
	/// 		If statuses Is Nothing Then
	/// 			Console.WriteLine("Can't extract originating IP address from the e-mail")
	/// 		Else
	/// 			Console.WriteLine("Is in RBLs: " &amp; statuses.IsInRbls.ToString())
	/// 			For Each status As RblStatus In statuses
	/// 				Console.WriteLine(String.Format("RBL: {0}, IP found: {1}, RBL check resulted in error: {2}, RBL reply: {3}", _
	/// 				 status.RblHost, status.IsIPAddressInRbl, status.IsError, status.RblReplyText))
	/// 			Next
	/// 		End If
	///
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	// Token: 0x0200012C RID: 300
	public class RblFilter : IComponent
	{
		/// <summary>
		/// Creates an instance of <see cref="T:MailBee.AntiSpam.RblFilter" /> class.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET AntiSpam not licensed.</exception>
		/// <remarks>This overload requires the license key be already set (such as with <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property,
		/// app.config, web.config, or in Windows registry).</remarks>
		/// <overloads>Creates an instance of <see cref="T:MailBee.AntiSpam.RblFilter" /> class.</overloads>
		/// <example>
		/// <para>This sample checks an e-mail against popular RBLs (the e-mail is loaded from a file but could also be received from a mail server, the only requirement is that the message must have Received header
		/// from which MailBee will determine the IP address the message originated from).</para>
		/// <para>The sample also fine-tunes DNS checking routine for better performance (at cost of lower accuracy). You can remove "For performance sake" section to return to default DNS settings.</para>
		/// <para>This is single-threaded version of the sample from <see cref="T:MailBee.AntiSpam.RblFilter" /> topic. It will take longer to execute but easier to debug because execution order is simple
		/// and determined.</para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.DnsMX;
		/// using MailBee.AntiSpam;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		RblFilter rbl = new RblFilter();
		///
		/// 		// Logging is helpful for debugging.
		/// 		rbl.Log.Enabled = true;
		/// 		rbl.Log.Filename = @"C:\Temp\log.txt";
		/// 		rbl.Log.Clear();
		///
		/// 		// RBL check needs DNS servers.
		/// 		rbl.DnsServers.Autodetect();
		///
		/// 		// For performance sake, avoid making redundant TCP queries. UDP is enough with RBL.
		/// 		// Also, the default 5000ms timeout can be too long.
		/// 		foreach (DnsServer dns in rbl.DnsServers)
		/// 		{
		/// 			dns.TryTcp = false;
		/// 			dns.UdpTimeout = 500;
		///
		/// 			// Or you can leave UdpRetryCount=2 (default), it will end up in increased times to check against dead/slow RBLs
		/// 			// but the results will be more accurate.
		/// 			dns.UdpRetryCount = 1;
		/// 		}
		///
		/// 		// Grab some mail message to check. In production, you can get it from IMAP server or elsewhere.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Temp\msg.eml");
		///
		/// 		// Ask some popular RBLs about this message.
		/// 		RblStatusCollection statuses = rbl.GetRblStatusesOfMailOriginatingIPAddress(msg, 0,
		/// 			new string[] { "zen.spamhaus.org", "bl.spamcop.net", "cbl.abuseat.org" });
		/// 		if (statuses == null)
		/// 		{
		/// 			Console.WriteLine("Can't extract originating IP address from the e-mail");
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("Is in RBLs: " + statuses.IsInRbls.ToString());
		/// 			foreach (RblStatus status in statuses)
		/// 			{
		/// 				Console.WriteLine(string.Format("RBL: {0}, IP found: {1}, RBL check resulted in error: {2}, RBL reply: {3}",
		/// 					status.RblHost, status.IsIPAddressInRbl, status.IsError, status.RblReplyText));
		/// 			}
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.DnsMX
		/// Imports MailBee.AntiSpam
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim rbl As New RblFilter()
		///
		/// 		' Logging is helpful for debugging.
		/// 		rbl.Log.Enabled = True
		/// 		rbl.Log.Filename = "C:\Temp\log.txt"
		/// 		rbl.Log.Clear()
		///
		/// 		' RBL check needs DNS servers.
		/// 		rbl.DnsServers.Autodetect()
		///
		/// 		' For performance sake, avoid making redundant TCP queries. UDP is enough with RBL.
		/// 		' Also, the default 5000ms timeout can be too long.
		/// 		For Each dns As DnsServer In rbl.DnsServers
		/// 			dns.TryTcp = False
		/// 			dns.UdpTimeout = 500
		///
		/// 			' Or you can leave UdpRetryCount=2 (default), it will end up in increased times to check against dead/slow RBLs
		/// 			' but the results will be more accurate.
		/// 			dns.UdpRetryCount = 1
		/// 		Next
		///
		/// 		' Grab some mail message to check. In production, you can get it from IMAP server or elsewhere.
		/// 		Dim msg As New MailMessage()
		/// 		msg.LoadMessage("C:\Temp\msg.eml")
		///
		/// 		' Ask some popular RBLs about this message.
		/// 		Dim statuses As RblStatusCollection = rbl.GetRblStatusesOfMailOriginatingIPAddress(msg, 0, _
		/// 		 New String() {"zen.spamhaus.org", "bl.spamcop.net", "cbl.abuseat.org"})
		/// 		If statuses Is Nothing Then
		/// 			Console.WriteLine("Can't extract originating IP address from the e-mail")
		/// 		Else
		/// 			Console.WriteLine("Is in RBLs: " &amp; statuses.IsInRbls.ToString())
		/// 			For Each status As RblStatus In statuses
		/// 				Console.WriteLine(String.Format("RBL: {0}, IP found: {1}, RBL check resulted in error: {2}, RBL reply: {3}", _
		/// 				 status.RblHost, status.IsIPAddressInRbl, status.IsError, status.RblReplyText))
		/// 			Next
		/// 		End If
		///
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x0600097B RID: 2427 RVA: 0x0002CC52 File Offset: 0x0002BC52
		public RblFilter()
			: this(null)
		{
		}

		/// <summary>
		/// Creates and unlocks an instance of <see cref="T:MailBee.AntiSpam.RblFilter" /> class.
		/// </summary>
		/// <param name="licenseKey">The license key. Can be a null reference (<b>Nothing</b> in Visual Basic) in case
		/// if the product is already unlocked (the license key was specified in app.config, web.config, Windows registry, or
		/// in <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property).</param>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET AntiSpam not licensed and the supplied license key is invalid.</exception>
		// Token: 0x0600097C RID: 2428 RVA: 0x0002CC5B File Offset: 0x0002BC5B
		public RblFilter(string licenseKey)
		{
			RblFilter.a(licenseKey);
			this.g = new n(null, null, this);
		}

		/// <summary>
		/// Gets the number of days left to the date of the trial license key expiration.
		/// </summary>
		/// <value>An integer value which contains the number of days left to the date of
		/// the trial license key expiration, or -1 if the permanent license key is used.</value>
		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600097D RID: 2429 RVA: 0x0002CC77 File Offset: 0x0002BC77
		public int TrialDaysLeft
		{
			get
			{
				return Global.u.b();
			}
		}

		/// <summary>
		/// Gets or sets the object used to marshal the calls of the event handlers.
		/// </summary>
		/// <value>A reference to the object on whose thread the events should be raised.
		/// The default value is a null reference (<b>Nothing</b> in Visual Basic) which tells
		/// MailBee to determine the appropriate marshalling object automatically.</value>
		/// <remarks>Usually, you do not need to set this property because MailBee can
		/// automatically marshal events to proper threads.</remarks>
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x0002CC83 File Offset: 0x0002BC83
		// (set) Token: 0x0600097F RID: 2431 RVA: 0x0002CC95 File Offset: 0x0002BC95
		public ISynchronizeInvoke SynchronizingObject
		{
			get
			{
				return this.g.bp().d();
			}
			set
			{
				this.g.bp().a(value);
			}
		}

		/// <summary>
		/// Gets the version of the MailBee assembly.
		/// </summary>
		/// <value>A string which contains the version of the MailBee assembly in
		/// MajorVersion.MinorVersion.Revision.Build format.</value>
		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x0002CCA8 File Offset: 0x0002BCA8
		public string Version
		{
			get
			{
				return Global.Version;
			}
		}

		/// <summary>
		/// Closes opened network connections (if any) and releases any used system resources.
		/// </summary>
		/// <remarks>Usually, the developer does not need to call this method as the object can free its resources automatically.</remarks>
		// Token: 0x06000981 RID: 2433 RVA: 0x0002CCAF File Offset: 0x0002BCAF
		public void Dispose()
		{
			this.Dispose(true);
		}

		/// <summary>
		/// When overridden in a derived class, must release unmananged and optionally managed
		/// resources used by the component.
		/// </summary>
		/// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
		/// <b>false</b> to release only unmanaged resources.</param>
		/// <remarks>If the derived class does not use any additional resources, this method
		/// does not need to be overridden. If, however, it's overridden, the developer must also
		/// call <see cref="M:MailBee.AntiSpam.RblFilter.Dispose" /> method of the base class.</remarks>
		// Token: 0x06000982 RID: 2434 RVA: 0x0002CCB8 File Offset: 0x0002BCB8
		protected virtual void Dispose(bool disposing)
		{
			if (!this.h)
			{
				if (disposing)
				{
					this.g.bo();
					if (this.a != null)
					{
						this.a(this, EventArgs.Empty);
					}
				}
				this.h = true;
			}
		}

		/// <summary>
		/// Occurs after the component was disposed.
		/// </summary>
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000983 RID: 2435 RVA: 0x0002CCF0 File Offset: 0x0002BCF0
		// (remove) Token: 0x06000984 RID: 2436 RVA: 0x0002CD28 File Offset: 0x0002BD28
		public event EventHandler Disposed
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = this.a;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler eventHandler3 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.a, eventHandler3, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = this.a;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler eventHandler3 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.a, eventHandler3, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
		}

		/// <summary>
		/// Gets or sets the object to be used as a site for the component.
		/// </summary>
		/// <value>A reference to the object to be used as a site for the component.
		/// The default value is a null reference (<b>Nothing</b> in Visual Basic).</value>
		/// <remarks>The developer does not need to set this property. It's used by RAD
		/// tools such as form designers.</remarks>
		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x0002CD5D File Offset: 0x0002BD5D
		// (set) Token: 0x06000986 RID: 2438 RVA: 0x0002CD65 File Offset: 0x0002BD65
		public virtual ISite Site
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
		/// Indicates whether the component is performing a lengthy operation.
		/// </summary>
		/// <value>A bool value indicating whether the component is busy because it's doing
		/// some work.</value>
		/// <remarks>When the component is busy, it's not possible to start another lengthy operation.
		/// For instance, if the component connects to the server or transfers data over the network,
		/// no other network operation can be started at this time. Any attempt to do
		/// so will result in <see cref="T:MailBee.MailBeeInvalidStateException" />.</remarks>
		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x0002CD6E File Offset: 0x0002BD6E
		public bool IsBusy
		{
			get
			{
				return this.g.bc();
			}
		}

		/// <summary>
		/// Forces MailBee to cancel all pending operations and close all opened connections
		/// as soon as possible.
		/// <seealso cref="P:MailBee.AntiSpam.RblFilter.IsAborted" />
		/// </summary>
		/// <remarks>
		/// <para>A method which was in progress when <see cref="M:MailBee.AntiSpam.RblFilter.Abort" /> method has been called
		/// will throw <see cref="T:MailBee.MailBeeUserAbortException" />.</para>
		/// <note>No events will be raised after this method has been called.</note>
		/// </remarks>
		// Token: 0x06000988 RID: 2440 RVA: 0x0002CD7B File Offset: 0x0002BD7B
		public void Abort()
		{
			this.g.bd();
		}

		/// <summary>
		/// Indicates whether <see cref="M:MailBee.AntiSpam.RblFilter.Abort" /> method has been called for the component.
		/// </summary>
		/// <value><b>true</b> if <see cref="M:MailBee.AntiSpam.RblFilter.Abort" /> method has already been called;
		/// otherwise, <b>false</b>. The default value is <b>false</b>.</value>
		/// <remarks>
		/// <para>In aborted state, the component does not raise any events, and most methods, if called,
		/// will immediately return an error or throw an exception.</para>
		/// </remarks>
		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x0002CD88 File Offset: 0x0002BD88
		public bool IsAborted
		{
			get
			{
				return this.g.bf();
			}
		}

		/// <summary>
		/// Gets the object used for logging MailBee activities into a file or memory buffer.
		/// </summary>
		/// <value>A reference to the object used for logging MailBee activities into a file or memory buffer.</value>
		/// <remarks>
		/// <para>This property is never a null reference (<b>Nothing</b> in Visual Basic)
		/// even if logging is not used.</para>
		/// <note>In log files, IP addresses being checked appear in reversed form. E.g. if you check "11.22.33.44" against "rbl.org" RBL,
		/// the entry in the log file will look like "44.33.22.11.rbl.org". This is how RBL checking works.</note>
		/// </remarks>
		/// <example>This sample sets file logging on and sets the filename of the log file. It also configures the format
		/// of the log file to include the threading info. It's helpful in multi-threaded mode.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.AntiSpam;
		///
		/// // The actual code (put it into a method of your class)
		/// RblFilter rbl = new RblFilter();
		/// rbl.Log.Enabled = true;
		/// rbl.Log.Filename = @"C:\Temp\log.txt";
		/// rbl.Log.Format = LogFormatOptions.AddContextInfo;
		/// rbl.Log.Clear();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.AntiSpam
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim rbl As New RblFilter()
		/// rbl.Log.Enabled = True
		/// rbl.Log.Filename = "C:\Temp\log.txt"
		/// rbl.Log.Format = LogFormatOptions.AddContextInfo
		/// rbl.Log.Clear()
		/// </code>
		/// </example>
		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x0002CD95 File Offset: 0x0002BD95
		public Logger Log
		{
			get
			{
				return this.g.bi();
			}
		}

		/// <summary>
		/// Gets or sets whether the component will raise any events.
		/// </summary>
		/// <value>A bool value indicating whether the component will raise any events.
		/// The default value is <b>true</b>.</value>
		/// <remarks>If this property is <b>false</b>, <i>OnEventName</i> methods will also not be called.</remarks>
		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x0002CDA2 File Offset: 0x0002BDA2
		// (set) Token: 0x0600098C RID: 2444 RVA: 0x0002CDAF File Offset: 0x0002BDAF
		public bool RaiseEvents
		{
			get
			{
				return this.g.bq();
			}
			set
			{
				this.g.k(value);
			}
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x0002CDBD File Offset: 0x0002BDBD
		internal bool b()
		{
			return this.c != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.AntiSpam.RblFilter.ErrorOccurred" /> event.
		/// <seealso cref="E:MailBee.AntiSpam.RblFilter.ErrorOccurred" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x0600098E RID: 2446 RVA: 0x0002CDC8 File Offset: 0x0002BDC8
		protected internal void OnErrorOccurred(ErrorEventArgs args)
		{
			this.g.bp().a(this.c, this, args);
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0002CDE2 File Offset: 0x0002BDE2
		internal bool c()
		{
			return this.d != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.AntiSpam.RblFilter.LogNewEntry" /> event.
		/// <seealso cref="E:MailBee.AntiSpam.RblFilter.LogNewEntry" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000990 RID: 2448 RVA: 0x0002CDED File Offset: 0x0002BDED
		protected internal void OnLogNewEntry(LogNewEntryEventArgs args)
		{
			this.g.bp().a(this.d, this, args);
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0002CE07 File Offset: 0x0002BE07
		internal bool a()
		{
			return this.e != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.AntiSpam.RblFilter.DataReceived" /> event.
		/// <seealso cref="E:MailBee.AntiSpam.RblFilter.DataReceived" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000992 RID: 2450 RVA: 0x0002CE12 File Offset: 0x0002BE12
		protected internal void OnDataReceived(DataTransferEventArgs args)
		{
			this.g.bp().a(this.e, this, args);
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0002CE2C File Offset: 0x0002BE2C
		internal bool d()
		{
			return this.f != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.AntiSpam.RblFilter.DataSent" /> event.
		/// <seealso cref="E:MailBee.AntiSpam.RblFilter.DataSent" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000994 RID: 2452 RVA: 0x0002CE37 File Offset: 0x0002BE37
		protected internal void OnDataSent(DataTransferEventArgs args)
		{
			this.g.bp().a(this.f, this, args);
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0002CE51 File Offset: 0x0002BE51
		private static void a(string A_0)
		{
			Global.a(typeof(BayesFilter), A_0);
		}

		/// <summary>
		/// Resets the internal state of the component.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">The component is busy. If you need to abort the currently performed operation, call <see cref="M:MailBee.AntiSpam.RblFilter.Abort" /> instead.</exception>
		/// <remarks>This method will close any opened connections, and will remove <see cref="P:MailBee.AntiSpam.RblFilter.IsAborted" />
		/// status if <see cref="M:MailBee.AntiSpam.RblFilter.Abort" /> method was previously called. Typically, the developer may use this
		/// method to reuse the component after it went into aborted state due to <see cref="M:MailBee.AntiSpam.RblFilter.Abort" /> method call.</remarks>
		// Token: 0x06000996 RID: 2454 RVA: 0x0002CE63 File Offset: 0x0002BE63
		public void ResetState()
		{
			this.g.cb();
		}

		/// <summary>
		/// Gets or sets the maximum number of threads MailBee may create during RBL verification of IP addresses.
		/// operations.
		/// </summary>
		/// <value>An integer value specifying the maximum number of threads MailBee may create
		/// during e-mail address verification operations, or -1 which specifies the number of threads is not limited.
		/// The default value is 1 (i.e. multi-threading is off).</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><i>value</i> is zero.</exception>
		/// <remarks>Multi-threading greatly increases performance of validating IP addresses against multiple RBLs. The maximum thread
		/// count MailBee can utilize is 60 (although it's unlikely that you'll use so many RBLs).
		/// </remarks>
		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x0002CE70 File Offset: 0x0002BE70
		// (set) Token: 0x06000998 RID: 2456 RVA: 0x0002CE7D File Offset: 0x0002BE7D
		public int MaxThreadCount
		{
			get
			{
				return this.g.m();
			}
			set
			{
				this.g.a(value);
			}
		}

		/// <summary>
		/// Gets the <see cref="T:MailBee.DnsMX.DnsServerCollection" /> object containing the list of DNS servers
		/// to be used for DNS RBL lookup.
		/// <seealso cref="T:MailBee.DnsMX.DnsServer" />
		/// </summary>
		/// <value>The <see cref="T:MailBee.DnsMX.DnsServerCollection" /> object containing the list of DNS servers
		/// to be used for DNS RBL lookup.</value>
		/// <remarks>
		/// <para>MailBee can auto-detect which DNS servers are available in the system. The developer
		/// can use <see cref="M:MailBee.DnsMX.DnsServerCollection.Autodetect" /> method to retrieve
		/// DNS settings from OS or from the config file.</para>
		/// <para>If multiple DNS servers specified, MailBee will distribute load between the available
		/// DNS servers to improve performance (provided that multiple RBLs are requested). However, if some servers have lower <see cref="P:MailBee.DnsMX.DnsServer.Priority" />
		/// than others, they will not be tried unless primary servers fail.</para>
		/// </remarks>
		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x0002CE8B File Offset: 0x0002BE8B
		public DnsServerCollection DnsServers
		{
			get
			{
				return this.g.aq();
			}
		}

		/// <summary>
		/// Checks if the given IP address is listed in the specified DNS RBL.
		/// </summary>
		/// <param name="ipString">The IPv4 address to check, as "11.22.33.44" string.</param>
		/// <param name="rblHost">The DNS RBL host name.</param>
		/// <returns><b>true</b> if this IP address is black-listed; othwerwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="ipString" /> or <paramref name="rblHost" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string, or
		/// <paramref name="ipString" /> does not denote a valid IPv4 address.</exception>
		/// <exception cref="T:MailBee.MailBeeException">Another error occurred (e.g. timeout from DNS server).</exception>
		/// <remarks>
		/// <para>To check against multiple RBLs at once, use <see cref="M:MailBee.AntiSpam.RblFilter.GetRblStatusesOfIPAddress(System.String,System.String[])" /> method (it can utilize multi-threading).</para>
		/// <para>To fine-tune tradeoff between performance and accuracy, you can use different number of DNS servers (more servers tried - less performance but more accuracy),
		/// increase timeouts or retry count (the same effect), add option to try DNS via TCP, not just UDP (some DNS servers don't deliver meaningful replies via TCP although it's not common
		/// for DNS RBL servers).</para>
		/// <note>Be sure to specify the correct name for the RBL host. If you make a typo, it will have effect of RBL returning "not blacklisted" status for any IP address. No error will occur.</note>
		/// </remarks>
		/// <example>
		/// <para>This sample checks an IP address against "zen.spamhaus.org" RBL. The most interesting line of code is the last one.</para>
		/// <para>The sample also fine-tunes DNS checking routine for better performance (at cost of lower accuracy). You can remove "For performance sake" section to return to default DNS settings.</para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.DnsMX;
		/// using MailBee.AntiSpam;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		RblFilter rbl = new RblFilter();
		///
		/// 		// Logging is helpful for debugging.
		/// 		rbl.Log.Enabled = true;
		/// 		rbl.Log.Filename = @"C:\Temp\log.txt";
		/// 		rbl.Log.Clear();
		///
		/// 		// RBL check needs DNS servers.
		/// 		rbl.DnsServers.Autodetect();
		///
		/// 		// For performance sake, avoid making redundant TCP queries. UDP is enough with RBL.
		/// 		// Also, the default 5000ms timeout can be too long.
		/// 		foreach (DnsServer dns in rbl.DnsServers)
		/// 		{
		/// 			dns.TryTcp = false;
		/// 			dns.UdpTimeout = 500;
		///
		/// 			// Or you can leave UdpRetryCount=2 (default), it will end up in increased times to check against dead/slow RBLs
		/// 			// but the results will be more accurate.
		/// 			dns.UdpRetryCount = 1;
		/// 		}
		///
		/// 		Console.WriteLine("Is in RBL: " + rbl.IsIPAddressInRbl("11.22.33.44", "zen.spamhaus.org").ToString());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.DnsMX
		/// Imports MailBee.AntiSpam
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim rbl As New RblFilter()
		///
		/// 		' Logging is helpful for debugging.
		/// 		rbl.Log.Enabled = True
		/// 		rbl.Log.Filename = "C:\Temp\log.txt"
		/// 		rbl.Log.Clear()
		///
		/// 		' RBL check needs DNS servers.
		/// 		rbl.DnsServers.Autodetect()
		///
		/// 		' For performance sake, avoid making redundant TCP queries. UDP is enough with RBL.
		/// 		' Also, the default 5000ms timeout can be too long.
		/// 		For Each dns As DnsServer In rbl.DnsServers
		/// 			dns.TryTcp = False
		/// 			dns.UdpTimeout = 500
		///
		/// 			' Or you can leave UdpRetryCount=2 (default), it will end up in increased times to check against dead/slow RBLs
		/// 			' but the results will be more accurate.
		/// 			dns.UdpRetryCount = 1
		/// 		Next
		///
		/// 		Console.WriteLine("Is in RBL: " &amp; rbl.IsIPAddressInRbl("11.22.33.44", "zen.spamhaus.org").ToString())
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x0600099A RID: 2458 RVA: 0x0002CE98 File Offset: 0x0002BE98
		public bool IsIPAddressInRbl(string ipString, string rblHost)
		{
			return this.g.a(true, ipString, rblHost);
		}

		/// <summary>
		/// Checks if the IP address the e-mail was received from is present in DNS RBL database.
		/// </summary>
		/// <param name="msg">A mail message with at least one Received header which contains the IP address the message came from.</param>
		/// <param name="receivedIndex">The zero-based index of Received header to examine. Usually, zero (denotes the most recent header).</param>
		/// <param name="rblHost">The RBL host name.</param>
		/// <returns><b>true</b> if the originating IP address is black-listed; othwerwise, <b>false</b>. <b>false</b> is also returned if no matching IPv4 address was found in the specified Received header.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="msg" /> is a null reference (<b>Nothing</b> in Visual Basic), or
		/// <paramref name="rblHost" /> is a null reference or an empty string, or <paramref name="receivedIndex" /> is negative or does not denote a valid index
		/// in <paramref name="msg" />'s <see cref="P:MailBee.Mime.MailMessage.TimeStamps" /> collection.</exception>
		/// <exception cref="T:MailBee.MailBeeException">Another error occurred (e.g. timeout from DNS server).</exception>
		/// <remarks>
		/// <para>This method extracts the originating IP address from Received header and then uses <see cref="M:MailBee.AntiSpam.RblFilter.IsIPAddressInRbl(System.String,System.String)" /> method to check if this IP address
		/// is black-listed in the specified RBL.</para>
		/// <para>Usually, the most recent Received header must be examined (<paramref name="receivedIndex" /> must be zero). However, in case if mail flow in your network is more complex
		/// (e.g. all mail is forwarded through some gateway), you may need to analyze not the most recent Received but next to it. In this case, <paramref name="receivedIndex" /> must be 1.</para>
		/// <para>The header may look like <c>Received: from [19.43.20.143] (helo=zebra.domain.com) by mx.afterlogic.com with esmtp (Exim 4.85) id 1ctx6r-119Hei-S8 for support@afterlogic.com; Fri, 31 Mar 2017 07:01:03 -0700</c>.</para>
		/// <para>In the above, <c>19.43.20.143</c> denotes the originating IP address.</para>
		/// <para>To check against multiple RBLs or to get more details about the reason of black-listing of the IP address in question, use <see cref="M:MailBee.AntiSpam.RblFilter.GetRblStatusesOfMailOriginatingIPAddress(MailBee.Mime.MailMessage,System.Int32,System.String[])" /> method.</para>
		/// </remarks>
		/// <example>
		/// This example loads an e-mail from a file (you can also get it from a mail server) and checks if it's present in "zen.spamhaus.org" RBL blacklist. Default DNS performance settings are used.
		/// It's assumed the message has at least one Received header which contains the IP address the message originated from.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.DnsMX;
		/// using MailBee.AntiSpam;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		RblFilter rbl = new RblFilter();
		///
		/// 		// Logging is helpful for debugging.
		/// 		rbl.Log.Enabled = true;
		/// 		rbl.Log.Filename = @"C:\Temp\log.txt";
		/// 		rbl.Log.Clear();
		///
		/// 		// RBL check needs DNS servers.
		/// 		rbl.DnsServers.Autodetect();
		///
		/// 		// Grab some mail message to check. In production, you can get it from IMAP server or elsewhere.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Temp\msg.eml");
		///
		/// 		Console.WriteLine("Is in RBL: " + rbl.IsMailOriginatingIPAddressInRbl(msg, 0, "zen.spamhaus.org").ToString());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.DnsMX
		/// Imports MailBee.AntiSpam
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim rbl As New RblFilter()
		///
		/// 		' Logging is helpful for debugging.
		/// 		rbl.Log.Enabled = True
		/// 		rbl.Log.Filename = "C:\Temp\log.txt"
		/// 		rbl.Log.Clear()
		///
		/// 		' RBL check needs DNS servers.
		/// 		rbl.DnsServers.Autodetect()
		///
		/// 		' Grab some mail message to check. In production, you can get it from IMAP server or elsewhere.
		/// 		Dim msg As New MailMessage()
		/// 		msg.LoadMessage("C:\Temp\msg.eml")
		///
		/// 		Console.WriteLine("Is in RBL: " &amp; rbl.IsMailOriginatingIPAddressInRbl(msg, 0, "zen.spamhaus.org").ToString())
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x0600099B RID: 2459 RVA: 0x0002CEA8 File Offset: 0x0002BEA8
		public bool IsMailOriginatingIPAddressInRbl(MailMessage msg, int receivedIndex, string rblHost)
		{
			if (msg == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (receivedIndex < 0 || receivedIndex >= msg.TimeStamps.Count)
			{
				throw new MailBeeInvalidArgumentException(23);
			}
			string ip = msg.TimeStamps[receivedIndex].IP;
			return !(ip == string.Empty) && this.g.a(true, ip, rblHost);
		}

		/// <summary>
		/// Gets the statuses of the given IPv4 address in the specified RBLs.
		/// </summary>
		/// <param name="ipString">The IPv4 address to check, as "11.22.33.44" string.</param>
		/// <param name="rblHosts">The array of DNS RBLs' host names.</param>
		/// <returns>The collection of statuses of the given IPv4 address in the specified RBLs.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="ipString" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string or does not denote a valid IPv4 address
		/// or <paramref name="rblHosts" /> is a null reference or contains at least one value which is a null reference or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeException">Another error occurred (e.g. timeout from DNS server) for all RBLs in the list.</exception>
		/// <remarks>
		/// <para>This method supports multi-threading to check multiple RBLs at once. To enable multi-threading, set <see cref="P:MailBee.AntiSpam.RblFilter.MaxThreadCount" /> to -1.</para>
		/// <para>For each RBL, its own status is set. Unlike <see cref="T:System.Boolean" />-returning methods like <see cref="M:MailBee.AntiSpam.RblFilter.IsIPAddressInRbl(System.String,System.String)" />, this method provides more extensive info for an IP address.
		/// In particular, <see cref="P:MailBee.AntiSpam.RblStatus.RblReplyText" /> property of each <see cref="T:MailBee.AntiSpam.RblStatus" /> object in the resulting collection may contain the exact reason of the IP addresses being blacklisted.
		/// You need to refer to the documentation of the corresponding RBL to find out how to treat the return codes.</para>
		/// <para>For instance, return codes of the popular Spamhaus Zen RBL can be found at <a href="https://www.spamhaus.org/zen/">https://www.spamhaus.org/zen/</a>.</para>
		/// <note>This method won't throw an exception if only certain RBLs in the list failed to be checked. If at least one DNS query succeeded, the method will return normally.
		/// For RBLs which failed, <see cref="P:MailBee.AntiSpam.RblStatus.IsError" /> will be <b>true</b>. To monitor errors during this method's execution, subscribe to <see cref="E:MailBee.AntiSpam.RblFilter.ErrorOccurred" /> event.</note>
		/// </remarks>
		/// <example>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.DnsMX;
		/// using MailBee.AntiSpam;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		RblFilter rbl = new RblFilter();
		///
		/// 		// Logging is helpful for debugging.
		/// 		rbl.Log.Enabled = true;
		/// 		rbl.Log.Filename = @"C:\Temp\log.txt";
		/// 		rbl.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		rbl.Log.Clear();
		///
		/// 		// RBL check needs DNS servers.
		/// 		rbl.DnsServers.Autodetect();
		///
		/// 		// For performance sake, avoid making redundant queries. UDP is enough with RBL.
		/// 		// Also, the default 5000ms timeout can be too long.
		/// 		foreach (DnsServer dns in rbl.DnsServers)
		/// 		{
		/// 			dns.TryTcp = false;
		/// 			dns.UdpTimeout = 500;
		///
		/// 			// Or you can leave UdpRetryCount=2 (default), it will end up in increased times to check against dead/slow RBLs
		/// 			// but the results will be more accurate.
		/// 			dns.UdpRetryCount = 1;
		/// 		}
		///
		/// 		// Multi-threading lets us check all RBLs at once.
		/// 		rbl.MaxThreadCount = -1;
		///
		/// 		// Ask some popular RBLs about some IP address.
		/// 		RblStatusCollection statuses = rbl.GetRblStatusesOfIPAddress("11.22.33.44",
		/// 			new string[] { "zen.spamhaus.org", "bl.spamcop.net", "cbl.abuseat.org" });
		/// 		if (statuses == null)
		/// 		{
		/// 			Console.WriteLine("Can't extract originating IP address from the e-mail");
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("Is in RBLs: " + statuses.IsInRbls.ToString());
		/// 			foreach (RblStatus status in statuses)
		/// 			{
		/// 				Console.WriteLine(string.Format("RBL: {0}, IP found: {1}, RBL check resulted in error: {2}, RBL reply: {3}",
		/// 					status.RblHost, status.IsIPAddressInRbl, status.IsError, status.RblReplyText));
		/// 			}
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.DnsMX
		/// Imports MailBee.AntiSpam
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim rbl As New RblFilter()
		///
		/// 		' Logging is helpful for debugging.
		/// 		rbl.Log.Enabled = True
		/// 		rbl.Log.Filename = "C:\Temp\log.txt"
		/// 		rbl.Log.Format = LogFormatOptions.AddContextInfo
		/// 		rbl.Log.Clear()
		///
		/// 		' RBL check needs DNS servers.
		/// 		rbl.DnsServers.Autodetect()
		///
		/// 		' For performance sake, avoid making redundant queries. UDP is enough with RBL.
		/// 		' Also, the default 5000ms timeout can be too long.
		/// 		For Each dns As DnsServer In rbl.DnsServers
		/// 			dns.TryTcp = False
		/// 			dns.UdpTimeout = 500
		///
		/// 			' Or you can leave UdpRetryCount=2 (default), it will end up in increased times to check against dead/slow RBLs
		/// 			' but the results will be more accurate.
		/// 			dns.UdpRetryCount = 1
		/// 		Next
		///
		/// 		' Multi-threading lets us check all RBLs at once.
		/// 		rbl.MaxThreadCount = -1
		///
		/// 		' Ask some popular RBLs about some IP address.
		/// 		Dim statuses As RblStatusCollection = rbl.GetRblStatusesOfIPAddress("11.22.33.44", _
		/// 		 New String() {"zen.spamhaus.org", "bl.spamcop.net", "cbl.abuseat.org"})
		/// 		If statuses Is Nothing Then
		/// 			Console.WriteLine("Can't extract originating IP address from the e-mail")
		/// 		Else
		/// 			Console.WriteLine("Is in RBLs: " &amp; statuses.IsInRbls.ToString())
		/// 			For Each status As RblStatus In statuses
		/// 				Console.WriteLine(String.Format("RBL: {0}, IP found: {1}, RBL check resulted in error: {2}, RBL reply: {3}", _
		/// 				 status.RblHost, status.IsIPAddressInRbl, status.IsError, status.RblReplyText))
		/// 			Next
		/// 		End If
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x0600099C RID: 2460 RVA: 0x0002CF09 File Offset: 0x0002BF09
		public RblStatusCollection GetRblStatusesOfIPAddress(string ipString, string[] rblHosts)
		{
			return this.g.b(true, ipString, rblHosts);
		}

		/// <summary>
		/// Gets the statuses of the IP address the given e-mail originated from, in the specified DNS RBL databases.
		/// </summary>
		/// <param name="msg">A mail message with at least one Received header which contains the IP address the message came from.</param>
		/// <param name="receivedIndex">The zero-based index of Received header to examine. Usually, zero (denotes the most recent header).</param>
		/// <param name="rblHosts">The RBLs' host names.</param>
		/// <returns>The collection of statuses of the e-mail originating IPv4 address in the specified RBLs, or a null reference (<b>Nothing</b> in Visual Basic) if no matching IPv4 address was found in the specified Received header.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="msg" /> is a null reference (<b>Nothing</b> in Visual Basic), or
		/// <paramref name="rblHosts" /> is a null reference or contains at least one value which is a null reference or an empty string, or <paramref name="receivedIndex" /> is negative or does not denote a valid index
		/// in <paramref name="msg" />'s <see cref="P:MailBee.Mime.MailMessage.TimeStamps" /> collection.</exception>
		/// <exception cref="T:MailBee.MailBeeException">Another error occurred (e.g. timeout from DNS server) for all RBLs in the list.</exception>
		/// <remarks>
		/// <para>This method extracts the originating IPv4 address from Received header and then uses <see cref="M:MailBee.AntiSpam.RblFilter.GetRblStatusesOfIPAddress(System.String,System.String[])" /> method to get the statuses of this IP address
		/// in the specified RBLs.</para>
		/// <para>Usually, the most recent Received header must be examined (<paramref name="receivedIndex" /> must be zero). However, in case if mail flow in your network is more complex
		/// (e.g. all mail is forwarded through some gateway), you may need to analyze not the most recent Received but next to it. In this case, <paramref name="receivedIndex" /> must be 1.</para>
		/// <para>The header may look like <c>Received: from [19.43.20.143] (helo=zebra.domain.com) by mx.afterlogic.com with esmtp (Exim 4.85) id 1ctx6r-119Hei-S8 for support@afterlogic.com; Fri, 31 Mar 2017 07:01:03 -0700</c>.</para>
		/// <para>In the above, <c>19.43.20.143</c> denotes the originating IP address.</para>
		/// <para>This method supports multi-threading to check multiple RBLs at once. To enable multi-threading, set <see cref="P:MailBee.AntiSpam.RblFilter.MaxThreadCount" /> to -1.</para>
		/// <para>For each RBL, its own status is set. Unlike <see cref="T:System.Boolean" />-returning methods like <see cref="M:MailBee.AntiSpam.RblFilter.IsMailOriginatingIPAddressInRbl(MailBee.Mime.MailMessage,System.Int32,System.String)" />, this method provides more extensive info for an IP address.
		/// In particular, <see cref="P:MailBee.AntiSpam.RblStatus.RblReplyText" /> property of each <see cref="T:MailBee.AntiSpam.RblStatus" /> object in the resulting collection may contain the exact reason of the IP addresses being blacklisted.
		/// You need to refer to the documentation of the corresponding RBL to find out how to treat the return codes.</para>
		/// <para>For instance, return codes of the popular Spamhaus Zen RBL can be found at <a href="https://www.spamhaus.org/zen/">https://www.spamhaus.org/zen/</a>.</para>
		/// <note>This method won't throw an exception if only certain RBLs in the list failed to be checked. If at least one DNS query succeeded, the method will return normally.
		/// For RBLs which failed, <see cref="P:MailBee.AntiSpam.RblStatus.IsError" /> will be <b>true</b>. To monitor errors during this method's execution, subscribe to <see cref="E:MailBee.AntiSpam.RblFilter.ErrorOccurred" /> event.</note>
		/// </remarks>
		/// <example>See multi-threaded sample in <see cref="T:MailBee.AntiSpam.RblFilter" /> topic, single-threaded sample - in <see cref="M:MailBee.AntiSpam.RblFilter.#ctor" /> topic.</example>
		// Token: 0x0600099D RID: 2461 RVA: 0x0002CF1C File Offset: 0x0002BF1C
		public RblStatusCollection GetRblStatusesOfMailOriginatingIPAddress(MailMessage msg, int receivedIndex, string[] rblHosts)
		{
			if (msg == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (receivedIndex < 0 || receivedIndex >= msg.TimeStamps.Count)
			{
				throw new MailBeeInvalidArgumentException(23);
			}
			string ip = msg.TimeStamps[receivedIndex].IP;
			if (ip == string.Empty)
			{
				return null;
			}
			return this.g.b(true, ip, rblHosts);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.AntiSpam.RblFilter.IsIPAddressInRbl(System.String,System.String)" />.
		/// </summary>
		/// <param name="ipString">The IPv4 address to check, as "11.22.33.44" string.</param>
		/// <param name="rblHost">The DNS RBL host name.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if this IP address is black-listed; othwerwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="ipString" /> or <paramref name="rblHost" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string, or
		/// <paramref name="ipString" /> does not denote a valid IPv4 address.</exception>
		/// <exception cref="T:MailBee.MailBeeException">Another error occurred (e.g. timeout from DNS server).</exception>
		// Token: 0x0600099E RID: 2462 RVA: 0x0002CF7D File Offset: 0x0002BF7D
		public Task<bool> IsIPAddressInRblAsync(string ipString, string rblHost)
		{
			return this.g.b(true, ipString, rblHost);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.AntiSpam.RblFilter.IsMailOriginatingIPAddressInRbl(MailBee.Mime.MailMessage,System.Int32,System.String)" />.
		/// </summary>
		/// <param name="msg">A mail message with at least one Received header which contains the IP address the message came from.</param>
		/// <param name="receivedIndex">The zero-based index of Received header to examine. Usually, zero (denotes the most recent header).</param>
		/// <param name="rblHost">The RBL host name.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the originating IP address is black-listed; othwerwise, <b>false</b>.
		/// <b>false</b> is also set if no matching IPv4 address was found in the specified Received header.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="msg" /> is a null reference (<b>Nothing</b> in Visual Basic), or
		/// <paramref name="rblHost" /> is a null reference or an empty string, or <paramref name="receivedIndex" /> is negative or does not denote a valid index
		/// in <paramref name="msg" />'s <see cref="P:MailBee.Mime.MailMessage.TimeStamps" /> collection.</exception>
		/// <exception cref="T:MailBee.MailBeeException">Another error occurred (e.g. timeout from DNS server).</exception>
		// Token: 0x0600099F RID: 2463 RVA: 0x0002CF90 File Offset: 0x0002BF90
		public Task<bool> IsMailOriginatingIPAddressInRblAsync(MailMessage msg, int receivedIndex, string rblHost)
		{
			string ip = msg.TimeStamps[receivedIndex].IP;
			if (ip == string.Empty)
			{
				return Task.FromResult<bool>(false);
			}
			return this.g.b(true, ip, rblHost);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.AntiSpam.RblFilter.GetRblStatusesOfIPAddress(System.String,System.String[])" />.
		/// </summary>
		/// <param name="ipString">The IPv4 address to check, as "11.22.33.44" string.</param>
		/// <param name="rblHosts">The array of DNS RBLs' host names.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is a reference to the collection of statuses of the given IPv4 address in the specified RBLs.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="ipString" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string or does not denote a valid IPv4 address
		/// or <paramref name="rblHosts" /> is a null reference or contains at least one value which is a null reference or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeException">Another error occurred (e.g. timeout from DNS server) for all RBLs in the list.</exception>
		// Token: 0x060009A0 RID: 2464 RVA: 0x0002CFD1 File Offset: 0x0002BFD1
		public Task<RblStatusCollection> GetRblStatusesOfIPAddressAsync(string ipString, string[] rblHosts)
		{
			return this.g.a(true, ipString, rblHosts);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.AntiSpam.RblFilter.GetRblStatusesOfMailOriginatingIPAddress(MailBee.Mime.MailMessage,System.Int32,System.String[])" />.
		/// </summary>
		/// <param name="msg">A mail message with at least one Received header which contains the IP address the message came from.</param>
		/// <param name="receivedIndex">The zero-based index of Received header to examine. Usually, zero (denotes the most recent header).</param>
		/// <param name="rblHosts">The RBLs' host names.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is a reference to the collection of statuses of the e-mail originating IPv4 address in the specified RBLs,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no matching IPv4 address was found in the specified Received header.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="msg" /> is a null reference (<b>Nothing</b> in Visual Basic), or
		/// <paramref name="rblHosts" /> is a null reference or contains at least one value which is a null reference or an empty string, or <paramref name="receivedIndex" /> is negative or does not denote a valid index
		/// in <paramref name="msg" />'s <see cref="P:MailBee.Mime.MailMessage.TimeStamps" /> collection.</exception>
		/// <exception cref="T:MailBee.MailBeeException">Another error occurred (e.g. timeout from DNS server) for all RBLs in the list.</exception>
		// Token: 0x060009A1 RID: 2465 RVA: 0x0002CFE4 File Offset: 0x0002BFE4
		public Task<RblStatusCollection> GetRblStatusesOfMailOriginatingIPAddressAsync(MailMessage msg, int receivedIndex, string[] rblHosts)
		{
			string ip = msg.TimeStamps[receivedIndex].IP;
			if (ip == string.Empty)
			{
				return Task.FromResult<RblStatusCollection>(null);
			}
			return this.g.a(true, ip, rblHosts);
		}

		/// <summary>
		/// Occurs when <see cref="T:MailBee.MailBeeException" /> is thrown internally.
		/// </summary>
		/// <remarks>
		/// <para>When MailBee encounters any error, it throws the <see cref="T:MailBee.MailBeeException" />.
		/// However, in most cases MailBee itself traps this exception. For instance,
		/// if connecting to a certain SMTP server or making DNS MX lookup fails for a certain domain,
		/// <see cref="T:MailBee.MailBeeException" /> is thrown and then trapped by MailBee itself,
		/// but no exception will be thrown to the application code. Instead, MailBee understands that the given e-mail address is invalid,
		/// and continues. Such errors are called <i>warnings</i>.</para>
		/// <para><see cref="E:MailBee.AntiSpam.RblFilter.ErrorOccurred" /> event allows the developer to track both warnings and critical
		/// errors because it's raised for a particular exception even if MailBee will trap this
		/// exception and do not pass it to the application code.</para>
		/// <para>Note that not any occurrence of this event indicates that some e-mail address was considered invalid.
		/// For instance, if test SMTP connection to a primary SMTP MX server of some e-mail domain failed, this will raise
		/// <see cref="E:MailBee.AntiSpam.RblFilter.ErrorOccurred" /> event. But if this domain has secondary SMTP MX, MailBee will then try it too, and it
		/// the connection succeeds, the e-mail address will be considered OK.</para>
		/// <para>Thus, <see cref="E:MailBee.AntiSpam.RblFilter.ErrorOccurred" /> event is mainly intended for informational and debugging purposes.</para>
		/// </remarks>
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060009A2 RID: 2466 RVA: 0x0002D028 File Offset: 0x0002C028
		// (remove) Token: 0x060009A3 RID: 2467 RVA: 0x0002D060 File Offset: 0x0002C060
		public event ErrorEventHandler ErrorOccurred
		{
			[CompilerGenerated]
			add
			{
				ErrorEventHandler errorEventHandler = this.c;
				ErrorEventHandler errorEventHandler2;
				do
				{
					errorEventHandler2 = errorEventHandler;
					ErrorEventHandler errorEventHandler3 = (ErrorEventHandler)Delegate.Combine(errorEventHandler2, value);
					errorEventHandler = Interlocked.CompareExchange<ErrorEventHandler>(ref this.c, errorEventHandler3, errorEventHandler2);
				}
				while (errorEventHandler != errorEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				ErrorEventHandler errorEventHandler = this.c;
				ErrorEventHandler errorEventHandler2;
				do
				{
					errorEventHandler2 = errorEventHandler;
					ErrorEventHandler errorEventHandler3 = (ErrorEventHandler)Delegate.Remove(errorEventHandler2, value);
					errorEventHandler = Interlocked.CompareExchange<ErrorEventHandler>(ref this.c, errorEventHandler3, errorEventHandler2);
				}
				while (errorEventHandler != errorEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when an entry is written into the log file (or into the memory buffer
		/// if <see cref="P:MailBee.AntiSpam.RblFilter.Log">RblFilter.Log</see>.<see cref="P:MailBee.Logger.MemoryLog" /> is <b>true</b>).
		/// </summary>
		/// <remarks>
		/// <para>This event is raised only if logging is turned on (<see cref="P:MailBee.Logger.Enabled" /> is <b>true</b>).</para>
		/// <para>MailBee raises this event BEFORE adding the entry into the the log. Since many
		/// properties of <see cref="P:MailBee.LogNewEntryEventArgs.NewEntry" /> object are editable, the
		/// developer can change the data MailBee will put into the log or even cancel logging the current
		/// entry at all. This may be useful the developer wishes to log only those entires
		/// which meet certain criteria.</para>
		/// <note>Entries added by the developer (through <see cref="M:MailBee.Logger.WriteLine(System.String)" />
		/// method call) do not cause this event to be raised. Thus, it's safe to add user-defined log entries
		/// even in the <see cref="E:MailBee.AntiSpam.RblFilter.LogNewEntry" /> event handler itself. This does not cause endless recursion which
		/// would otherwise occur if <see cref="M:MailBee.Logger.WriteLine(System.String)" /> method called in
		/// <see cref="E:MailBee.AntiSpam.RblFilter.LogNewEntry" /> event handler raised this event again.</note>
		/// </remarks>
		/// <example><see cref="E:MailBee.SmtpMail.Smtp.LogNewEntry" /> sample shows how to use this event for
		/// <see cref="T:MailBee.SmtpMail.Smtp" /> object. For <see cref="T:MailBee.AntiSpam.RblFilter" />, usage pattern is the same.</example>
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060009A4 RID: 2468 RVA: 0x0002D098 File Offset: 0x0002C098
		// (remove) Token: 0x060009A5 RID: 2469 RVA: 0x0002D0D0 File Offset: 0x0002C0D0
		public event LogNewEntryEventHandler LogNewEntry
		{
			[CompilerGenerated]
			add
			{
				LogNewEntryEventHandler logNewEntryEventHandler = this.d;
				LogNewEntryEventHandler logNewEntryEventHandler2;
				do
				{
					logNewEntryEventHandler2 = logNewEntryEventHandler;
					LogNewEntryEventHandler logNewEntryEventHandler3 = (LogNewEntryEventHandler)Delegate.Combine(logNewEntryEventHandler2, value);
					logNewEntryEventHandler = Interlocked.CompareExchange<LogNewEntryEventHandler>(ref this.d, logNewEntryEventHandler3, logNewEntryEventHandler2);
				}
				while (logNewEntryEventHandler != logNewEntryEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				LogNewEntryEventHandler logNewEntryEventHandler = this.d;
				LogNewEntryEventHandler logNewEntryEventHandler2;
				do
				{
					logNewEntryEventHandler2 = logNewEntryEventHandler;
					LogNewEntryEventHandler logNewEntryEventHandler3 = (LogNewEntryEventHandler)Delegate.Remove(logNewEntryEventHandler2, value);
					logNewEntryEventHandler = Interlocked.CompareExchange<LogNewEntryEventHandler>(ref this.d, logNewEntryEventHandler3, logNewEntryEventHandler2);
				}
				while (logNewEntryEventHandler != logNewEntryEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when data is received from the network.
		/// </summary>
		/// <remarks>
		/// <para>This event is raised when the component receives a response a DNS server. The developer can use <see cref="P:MailBee.DataTransferEventArgs.Protocol" />
		/// property to determine the protocol of the data just sent.</para>
		/// <note>This event is also raised when zero-length data is received from the server (for DNS TCP queries only).
		/// When a server sends zero-length data portion, it means the connection was closed.</note>
		/// </remarks>
		/// <example><see cref="E:MailBee.SmtpMail.Smtp.DataReceived" /> sample shows how to use this event for
		/// <see cref="T:MailBee.SmtpMail.Smtp" /> object. For <see cref="T:MailBee.AntiSpam.RblFilter" />, usage pattern is the same.</example>
		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060009A6 RID: 2470 RVA: 0x0002D108 File Offset: 0x0002C108
		// (remove) Token: 0x060009A7 RID: 2471 RVA: 0x0002D140 File Offset: 0x0002C140
		public event DataTransferEventHandler DataReceived
		{
			[CompilerGenerated]
			add
			{
				DataTransferEventHandler dataTransferEventHandler = this.e;
				DataTransferEventHandler dataTransferEventHandler2;
				do
				{
					dataTransferEventHandler2 = dataTransferEventHandler;
					DataTransferEventHandler dataTransferEventHandler3 = (DataTransferEventHandler)Delegate.Combine(dataTransferEventHandler2, value);
					dataTransferEventHandler = Interlocked.CompareExchange<DataTransferEventHandler>(ref this.e, dataTransferEventHandler3, dataTransferEventHandler2);
				}
				while (dataTransferEventHandler != dataTransferEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				DataTransferEventHandler dataTransferEventHandler = this.e;
				DataTransferEventHandler dataTransferEventHandler2;
				do
				{
					dataTransferEventHandler2 = dataTransferEventHandler;
					DataTransferEventHandler dataTransferEventHandler3 = (DataTransferEventHandler)Delegate.Remove(dataTransferEventHandler2, value);
					dataTransferEventHandler = Interlocked.CompareExchange<DataTransferEventHandler>(ref this.e, dataTransferEventHandler3, dataTransferEventHandler2);
				}
				while (dataTransferEventHandler != dataTransferEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when data is sent to the network.
		/// </summary>
		/// <remarks>
		/// This event is raised when the component sends a request to a DNS server.
		/// </remarks>
		/// <example><see cref="E:MailBee.SmtpMail.Smtp.DataSent" /> sample shows how to use this event for
		/// <see cref="T:MailBee.SmtpMail.Smtp" /> object. For <see cref="T:MailBee.AntiSpam.RblFilter" />, usage pattern is the same.</example>
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060009A8 RID: 2472 RVA: 0x0002D178 File Offset: 0x0002C178
		// (remove) Token: 0x060009A9 RID: 2473 RVA: 0x0002D1B0 File Offset: 0x0002C1B0
		public event DataTransferEventHandler DataSent
		{
			[CompilerGenerated]
			add
			{
				DataTransferEventHandler dataTransferEventHandler = this.f;
				DataTransferEventHandler dataTransferEventHandler2;
				do
				{
					dataTransferEventHandler2 = dataTransferEventHandler;
					DataTransferEventHandler dataTransferEventHandler3 = (DataTransferEventHandler)Delegate.Combine(dataTransferEventHandler2, value);
					dataTransferEventHandler = Interlocked.CompareExchange<DataTransferEventHandler>(ref this.f, dataTransferEventHandler3, dataTransferEventHandler2);
				}
				while (dataTransferEventHandler != dataTransferEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				DataTransferEventHandler dataTransferEventHandler = this.f;
				DataTransferEventHandler dataTransferEventHandler2;
				do
				{
					dataTransferEventHandler2 = dataTransferEventHandler;
					DataTransferEventHandler dataTransferEventHandler3 = (DataTransferEventHandler)Delegate.Remove(dataTransferEventHandler2, value);
					dataTransferEventHandler = Interlocked.CompareExchange<DataTransferEventHandler>(ref this.f, dataTransferEventHandler3, dataTransferEventHandler2);
				}
				while (dataTransferEventHandler != dataTransferEventHandler2);
			}
		}

		// Token: 0x04000798 RID: 1944
		[CompilerGenerated]
		private EventHandler a;

		// Token: 0x04000799 RID: 1945
		private ISite b;

		// Token: 0x0400079A RID: 1946
		[CompilerGenerated]
		private ErrorEventHandler c;

		// Token: 0x0400079B RID: 1947
		[CompilerGenerated]
		private LogNewEntryEventHandler d;

		// Token: 0x0400079C RID: 1948
		[CompilerGenerated]
		private DataTransferEventHandler e;

		// Token: 0x0400079D RID: 1949
		[CompilerGenerated]
		private DataTransferEventHandler f;

		// Token: 0x0400079E RID: 1950
		private n g;

		// Token: 0x0400079F RID: 1951
		private bool h;
	}
}
