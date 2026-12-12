using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using a;
using a.d;
using MailBee.AddressCheck;
using MailBee.DnsMX;
using MailBee.Mime;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Provides properties and methods for sending messages using the SMTP protocol.
	/// </summary>
	/// <remarks>You can perform the following operations using this class:
	/// <list type="bullet">
	/// <item><description>Send messages to an SMTP server</description></item>
	/// <item><description>Perform mail merge over database to easily create and send bulk mail</description></item>
	/// <item><description>Send messages in direct send mode (using MX lookup) when no SMTP relay server is available</description></item>
	/// <item><description>Specify multiple SMTP and DNS servers for increased reliability and speed of sending very large volumes of messages</description></item>
	/// <item><description>Authenticate on an SMTP server using a number of methods (including secure authentication methods, <see cref="T:MailBee.OAuth2" />, and POP-before-SMTP)</description></item>
	/// <item><description>Take advantage of ESMTP pipelining which dramatically speeds up sending messages to multiple recipients</description></item>
	/// <item><description>Take advantage of ESMTP chunking which significantly speeds up sending large messages</description></item>
	/// <item><description>Track message delivery using ESMTP Delivery Status Notifications</description></item>
	/// <item><description>Send messages with a single line of code (using static methods)</description></item>
	/// <item><description>Submit messages directly to MailBee.NET Queue or IIS SMTP pickup service</description></item>
	/// <item><description>Send messages through TLS/SSL secure connection</description></item>
	/// <item><description>Establish connection via a proxy server (SOCKS4, SOCKS5, and HTTP proxy are supported)</description></item>
	/// <item><description>Perform DNS MX, TXT, and reverse DNS queries</description></item>
	/// </list>
	/// Also, <see cref="T:MailBee.Security.DomainKeys" /> object uses <see cref="T:MailBee.SmtpMail.Smtp" /> object to perform DNS TXT queries for
	/// verification of DomainKeys signatures of e-mails.
	/// <note>Database-related functionality (such as mail merge over database) is not available in .NET Core and UWP.</note>
	/// </remarks>
	/// <example>This sample sends plain-text message to the SMTP server. We also disable ESMTP CHUNKING here (it improves sending performance
	/// but some servers support it incorrectly, so you may try both methods, with CHUNKING on and off). 
	/// <code lang="C#">
	/// // To use the code below, import MailBee namespaces at the top of your code.
	/// using MailBee;
	/// using MailBee.SmtpMail;
	///
	/// // The actual code (put it into a method of your class).
	///
	/// Smtp mailer = new Smtp();
	///
	/// // Set the message fields.
	/// mailer.From.AsString = "John Doe &lt;jdoe@domain1.com&gt;";
	/// mailer.To.AsString = "Bill Smith &lt;b.smith@domain2.com&gt;";
	/// mailer.Subject = "Weekly newsletter";
	/// mailer.BodyPlainText = "This is the newsletter contents";
	///
	/// // Specify the server to use. If your server does not require authentication, 
	/// // just remove last 2 parameters.
	/// mailer.SmtpServers.Add("smtp.domain1.com", "jdoe", "secret");
	///
	/// // Disable ESMTP CHUNKING even if the server claims CHUNKING is supported
	/// // (often helps with MS Exchange servers).
	/// mailer.SmtpServers[0].SmtpOptions = ExtendedSmtpOptions.NoChunking;
	///
	/// // Send the message.
	/// mailer.Send();
	///
	/// Console.WriteLine("The message was successfully submitted to the server.");
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespaces at the top of your code.
	/// Imports MailBee
	/// Imports MailBee.SmtpMail
	///
	/// ' The actual code (put it into a method of your class).
	///
	/// Dim mailer As New Smtp
	///
	/// ' Set the message fields.
	/// mailer.From.AsString = "John Doe &lt;jdoe@domain1.com&gt;"
	/// mailer.To.AsString = "Bill Smith &lt;b.smith@domain2.com&gt;"
	/// mailer.Subject = "Weekly newsletter"
	/// mailer.BodyPlainText = "This is the newsletter contents"
	///
	/// ' Specify the server to use. If your server does not require authentication, 
	/// ' just remove last 2 parameters.
	/// mailer.SmtpServers.Add("smtp.domain1.com", "jdoe", "secret")
	///
	/// ' Disable ESMTP CHUNKING even if the server claims CHUNKING is supported
	/// ' (often helps with MS Exchange servers).
	/// mailer.SmtpServers(0).SmtpOptions = ExtendedSmtpOptions.NoChunking
	///
	/// ' Send the message.
	/// mailer.Send()
	///
	/// Console.WriteLine("The message was successfully submitted to the server.")
	/// </code>
	/// </example>
	// Token: 0x02000140 RID: 320
	public class Smtp : IComponent
	{
		/// <summary>
		/// Creates an instance of <see cref="T:MailBee.SmtpMail.Smtp" /> class.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET SMTP not licensed.</exception>
		/// <remarks>This overload requires the license key be already set (such as with <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property,
		/// app.config, web.config, or in Windows registry).</remarks>
		/// <overloads>Creates an instance of <see cref="T:MailBee.SmtpMail.Smtp" /> class.</overloads>
		// Token: 0x06000A4D RID: 2637 RVA: 0x0002F334 File Offset: 0x0002E334
		public Smtp()
			: this(null)
		{
		}

		/// <summary>
		/// Creates and unlocks an instance of <see cref="T:MailBee.SmtpMail.Smtp" /> class.
		/// </summary>
		/// <param name="licenseKey">The license key. Can be a null reference (<b>Nothing</b> in Visual Basic) in case
		/// if the product is already unlocked (the license key was specified in app.config, web.config, Windows registry, or
		/// in <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property).</param>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET SMTP not licensed and the supplied license key is invalid.</exception>
		// Token: 0x06000A4E RID: 2638 RVA: 0x0002F33D File Offset: 0x0002E33D
		public Smtp(string licenseKey)
			: this(licenseKey, false)
		{
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0002F348 File Offset: 0x0002E348
		internal Smtp(string A_0, bool A_1)
		{
			this.ad = new global::a.d.n(this, null, null);
			if (!A_1)
			{
				Smtp.a(A_0);
			}
			this.b = null;
			this.ae = false;
			this.a = null;
			this.c = null;
			this.d = null;
			this.e = null;
			this.f = null;
			this.g = null;
			this.h = null;
			this.i = null;
			this.j = null;
			this.k = null;
			this.l = null;
			this.m = null;
			this.n = null;
			this.o = null;
			this.p = null;
			this.q = null;
			this.r = null;
			this.s = null;
			this.t = null;
			this.u = null;
			this.v = null;
			this.w = null;
			this.x = null;
			this.z = null;
			this.aa = null;
			this.ab = null;
			this.ac = null;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.AddAttachment(System.String)" />.
		/// </summary>
		/// <param name="filename">The full path and filename of the file to be attached.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A50 RID: 2640 RVA: 0x0002F43D File Offset: 0x0002E43D
		public Task<bool> AddAttachmentAsync(string filename)
		{
			return this.ad.p().Attachments.AddAsync(filename);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.Connect" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A51 RID: 2641 RVA: 0x0002F455 File Offset: 0x0002E455
		public Task<bool> ConnectAsync()
		{
			return this.ad.v();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.Disconnect" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A52 RID: 2642 RVA: 0x0002F462 File Offset: 0x0002E462
		public Task<bool> DisconnectAsync()
		{
			return this.ad.my();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.Hello" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A53 RID: 2643 RVA: 0x0002F46F File Offset: 0x0002E46F
		public Task<bool> HelloAsync()
		{
			return this.ad.x();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.Login" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds, ESMTP authentication was disabled, or
		/// <see cref="P:MailBee.SmtpMail.SmtpServer.IgnoreLoginFailure" /> is <b>true</b>; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A54 RID: 2644 RVA: 0x0002F47C File Offset: 0x0002E47C
		public Task<bool> LoginAsync()
		{
			return this.ad.i();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.AuthPopBeforeSmtp(System.String,System.Int32,System.String,System.String)" />.
		/// </summary>
		/// <param name="pop3ServerName">The host name or IP address of the POP3 server.</param>
		/// <param name="pop3ServerPort">The port on which POP3 service is running.</param>
		/// <param name="pop3AccountName">The user account name on the POP3 server.</param>
		/// <param name="pop3Password">The user account password on the POP3 server.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A55 RID: 2645 RVA: 0x0002F489 File Offset: 0x0002E489
		public Task<bool> AuthPopBeforeSmtpAsync(string pop3ServerName, int pop3ServerPort, string pop3AccountName, string pop3Password)
		{
			return this.ad.c(pop3ServerName, pop3ServerPort, pop3AccountName, pop3Password);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.StartTls" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if TLS/SSL negotiation succeeded and the connection is now secured with TLS/SSL layer; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A56 RID: 2646 RVA: 0x0002F49B File Offset: 0x0002E49B
		public Task<bool> StartTlsAsync()
		{
			return this.ad.m0();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.Noop" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A57 RID: 2647 RVA: 0x0002F4A8 File Offset: 0x0002E4A8
		public Task<bool> NoopAsync()
		{
			return this.ad.mz();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.ExecuteCustomCommand(System.String)" />.
		/// </summary>
		/// <param name="commandString">User-defined command text (including line terminator).</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the command was executed successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A58 RID: 2648 RVA: 0x0002F4B5 File Offset: 0x0002E4B5
		public Task<bool> ExecuteCustomCommandAsync(string commandString)
		{
			return this.ad.j(commandString);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.GetMXHosts(System.String)" />.
		/// </summary>
		/// <param name="domain">The domain to get the list of MX hosts for.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is the array of string names of hosts willing to accept mail for the given domain,
		/// or <see cref="P:MailBee.Global.LocalSmtpMXServerName" /> if <paramref name="domain" /> is an empty string,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if an error occurred.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="domain" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A59 RID: 2649 RVA: 0x0002F4C3 File Offset: 0x0002E4C3
		public Task<string[]> GetMXHostsAsync(string domain)
		{
			return this.ad.i(domain);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.GetPtrData(System.String)" />.
		/// </summary>
		/// <param name="ipString">The IP address string.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is the array of strings taken from DNS PTR data for the specified IP address,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if an error occurred or no PTR record found for the given domain.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="ipString" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A5A RID: 2650 RVA: 0x0002F4D1 File Offset: 0x0002E4D1
		public Task<string[]> GetPtrDataAsync(string ipString)
		{
			return this.ad.m(ipString);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.GetTxtData(System.String)" />.
		/// </summary>
		/// <param name="domain">The domain to get the list of MX hosts for.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is the array of strings taken from DNS TXT data of the specified domain,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if an error occurred or no TXT record found for the given domain.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="domain" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A5B RID: 2651 RVA: 0x0002F4DF File Offset: 0x0002E4DF
		public Task<string[]> GetTxtDataAsync(string domain)
		{
			return this.ad.k(domain);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.RelayFromEmlFile(System.String,System.String,MailBee.Mime.EmailAddressCollection)" />.
		/// </summary>
		/// <param name="filename">The path to the file containing the message source in .EML (RFC2822) format.</param>
		/// <param name="senderEmail">The e-mail address of the sender.</param>
		/// <param name="recipients">The list of the message recipients.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b>if the relay operation succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A5C RID: 2652 RVA: 0x0002F4ED File Offset: 0x0002E4ED
		public Task<bool> RelayFromEmlFileAsync(string filename, string senderEmail, EmailAddressCollection recipients)
		{
			return this.ad.d(filename, senderEmail, recipients);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.RelayFromEmlFile(System.String,System.String,System.String)" />.
		/// </summary>
		/// <param name="filename">The path to the file containing the message source in .EML (RFC2822) format.</param>
		/// <param name="senderEmail">The e-mail address of the sender.</param>
		/// <param name="recipientEmails">The comma-delimited list of the message recipients.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the relay operation succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A5D RID: 2653 RVA: 0x0002F4FD File Offset: 0x0002E4FD
		public Task<bool> RelayFromEmlFileAsync(string filename, string senderEmail, string recipientEmails)
		{
			return this.ad.d(filename, senderEmail, EmailAddressCollection.a(recipientEmails, null));
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.Send(System.String,MailBee.Mime.EmailAddressCollection)" />.
		/// </summary>
		/// <param name="senderEmail">The e-mail address of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address is taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property.</param>
		/// <param name="recipients">The list of the message recipients. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A5E RID: 2654 RVA: 0x0002F513 File Offset: 0x0002E513
		public Task<bool> SendAsync(string senderEmail, EmailAddressCollection recipients)
		{
			return this.ad.c(senderEmail, recipients);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.Send(System.String,System.String)" />.
		/// </summary>
		/// <param name="senderEmail">The e-mail address of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address is taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property.</param>
		/// <param name="recipientEmails">The comma-separted list of the recipients e-mail addresses. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A5F RID: 2655 RVA: 0x0002F522 File Offset: 0x0002E522
		public Task<bool> SendAsync(string senderEmail, string recipientEmails)
		{
			return this.ad.c(senderEmail, (recipientEmails == null) ? null : EmailAddressCollection.a(recipientEmails, null));
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.Send" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A60 RID: 2656 RVA: 0x0002F53D File Offset: 0x0002E53D
		public Task<bool> SendAsync()
		{
			return this.ad.ak();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the entire queue of the pending jobs had been processed; <b>false</b> if the operation was stopped due to an error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A61 RID: 2657 RVA: 0x0002F54A File Offset: 0x0002E54A
		public Task<bool> SendJobsAsync()
		{
			return this.ad.ab();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />.
		/// </summary>
		/// <param name="senderEmailPattern">The e-mail address template of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address template will be taken from <see cref="P:MailBee.SmtpMail.Smtp.From" /> property.
		/// </param>
		/// <param name="recipientsPattern">The pattern of the message recipients. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists.</param>
		/// <param name="mergeTable">The data source for mail merge.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the entire mail merge has been processed; <b>false</b> if the operation was stopped due to an error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A62 RID: 2658 RVA: 0x0002F557 File Offset: 0x0002E557
		public Task<bool> SendMailMergeAsync(string senderEmailPattern, EmailAddressCollection recipientsPattern, DataTable mergeTable)
		{
			this.ad.a(null, senderEmailPattern, recipientsPattern, mergeTable, null);
			return this.ad.ab();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.IDataReader)" />.
		/// </summary>
		/// <param name="senderEmailPattern">The e-mail address template of the sender. If it's a null reference 
		/// (<b>Nothing</b> in Visual Basic), the e-mail address template will be taken from <see cref="P:MailBee.SmtpMail.Smtp.From" /> property. 
		/// </param>
		/// <param name="recipientsPattern">The pattern of the message recipients. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists.</param>
		/// <param name="mergeDataReader">The data source for mail merge.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the entire mail merge has been processed; <b>false</b> if the operation was stopped due to an error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A63 RID: 2659 RVA: 0x0002F574 File Offset: 0x0002E574
		public Task<bool> SendMailMergeAsync(string senderEmailPattern, EmailAddressCollection recipientsPattern, IDataReader mergeDataReader)
		{
			this.ad.a(null, senderEmailPattern, recipientsPattern, null, mergeDataReader);
			return this.ad.ab();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.SubmitToPickupFolder(System.String,System.Boolean)" />.
		/// </summary>
		/// <param name="pickupFolderName">The full physical path to MailBee.NET Queue or IIS SMTP pickup folder (such as "C:\Inetpub\mailroot\Pickup").</param>
		/// <param name="doubleFirstDotAtLine">You must set it to <b>true</b> when submitting to IIS SMTP pickup folder and to <b>false</b> when using MailBee.NET Queue.
		/// SMTP protocol requires the client to double the dot character (make ".." from ".") when it appears at the beginning of a line. However, unlike MailBee.NET Queue,
		/// IIS SMTP service is not capable of performing this conversion, and <paramref name="doubleFirstDotAtLine" /> parameter workarounds this (when <b>true</b>, MailBee itself will double dots when required).</param>
		/// <returns>A task that represents the asynchronous operation.
		/// On success, the value of <i>TResult</i> parameter is the filename (without folder path) of the file saved in the pickup folder; otherwise, a null reference
		/// (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A64 RID: 2660 RVA: 0x0002F591 File Offset: 0x0002E591
		public Task<string> SubmitToPickupFolderAsync(string pickupFolderName, bool doubleFirstDotAtLine)
		{
			return this.SubmitToPickupFolderAsync(pickupFolderName, null, null, null, doubleFirstDotAtLine);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.SubmitToPickupFolder(System.String,System.String,System.String,System.String,System.Boolean)" />.
		/// </summary>
		/// <param name="pickupFolderName">The full physical path to MailBee.NET Queue or IIS SMTP pickup folder (such as "C:\Inetpub\mailroot\Pickup").</param>
		/// <param name="filename">The filename (without folder path) of the file to be saved, or a null reference (<b>Nothing</b> in Visual Basic).
		/// If latter, MailBee will automatically generate a unique filename.</param>
		/// <param name="senderEmail">The e-mail address of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address is taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property.</param>
		/// <param name="recipientEmails">The comma-separted list of the recipients e-mail addresses. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists.</param>
		/// <param name="doubleFirstDotAtLine">You must set it to <b>true</b> when submitting to IIS SMTP pickup folder and to <b>false</b> when using MailBee.NET Queue.
		/// SMTP protocol requires the client to double the dot character (make ".." from ".") when it appears at the beginning of a line. However, unlike MailBee.NET Queue,
		/// IIS SMTP service is not capable of performing this conversion, and <paramref name="doubleFirstDotAtLine" /> parameter workarounds this (when <b>true</b>, MailBee itself will double dots when required).</param>
		/// <returns>A task that represents the asynchronous operation.
		/// On success, the value of <i>TResult</i> parameter is the filename (without folder path) of the file saved in the pickup folder; otherwise, a null reference
		/// (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A65 RID: 2661 RVA: 0x0002F59E File Offset: 0x0002E59E
		public Task<string> SubmitToPickupFolderAsync(string pickupFolderName, string filename, string senderEmail, string recipientEmails, bool doubleFirstDotAtLine)
		{
			return this.SubmitToPickupFolderAsync(pickupFolderName, filename, senderEmail, (recipientEmails == null) ? null : EmailAddressCollection.a(recipientEmails, null), doubleFirstDotAtLine);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.SubmitToPickupFolder(System.String,System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Boolean)" />.
		/// </summary>
		/// <param name="pickupFolderName">The full physical path to MailBee.NET Queue or IIS SMTP pickup folder (such as "C:\Inetpub\mailroot\Pickup").</param>
		/// <param name="filename">The filename (without folder path) of the file to be saved, or a null reference (<b>Nothing</b> in Visual Basic).
		/// If latter, MailBee will automatically generate a unique filename.</param>
		/// <param name="senderEmail">The e-mail address of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address is taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property.</param>
		/// <param name="recipients">The list of the message recipients. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists.</param>
		/// <param name="doubleFirstDotAtLine">You must set it to <b>true</b> when submitting to IIS SMTP pickup folder and to <b>false</b> when using MailBee.NET Queue.
		/// SMTP protocol requires the client to double the dot character (make ".." from ".") when it appears at the beginning of a line. However, unlike MailBee.NET Queue,
		/// IIS SMTP service is not capable of performing this conversion, and <paramref name="doubleFirstDotAtLine" /> parameter workarounds this (when <b>true</b>, MailBee itself will double dots when required).</param>
		/// <returns>A task that represents the asynchronous operation.
		/// On success, the value of <i>TResult</i> parameter is the filename (without folder path) of the file saved in the pickup folder; otherwise, a null reference
		/// (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A66 RID: 2662 RVA: 0x0002F5BA File Offset: 0x0002E5BA
		public Task<string> SubmitToPickupFolderAsync(string pickupFolderName, string filename, string senderEmail, EmailAddressCollection recipients, bool doubleFirstDotAtLine)
		{
			return this.ad.b(pickupFolderName, filename, senderEmail, recipients, doubleFirstDotAtLine);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" />.
		/// </summary>
		/// <param name="pickupFolderName">The full physical path to MailBee.NET Queue or IIS SMTP pickup folder (such as "C:\Inetpub\mailroot\Pickup").</param>
		/// <param name="doubleFirstDotAtLine">You must set it to <b>true</b> when submitting to IIS SMTP pickup folder and to <b>false</b> when using MailBee.NET Queue.
		/// SMTP protocol requires the client to double the dot character (make ".." from ".") when it appears at the beginning of a line. However, unlike MailBee.NET Queue,
		/// IIS SMTP service is not capable of performing this conversion, and <paramref name="doubleFirstDotAtLine" /> parameter workarounds this (when <b>true</b>, MailBee itself will double dots when required).</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b>, if the entire queue of pending jobs has been processed and saved; <b>false</b>, if the operation was stopped due to an error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000A67 RID: 2663 RVA: 0x0002F5CE File Offset: 0x0002E5CE
		public Task<bool> SubmitJobsToPickupFolderAsync(string pickupFolderName, bool doubleFirstDotAtLine)
		{
			return this.ad.b(pickupFolderName, doubleFirstDotAtLine);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.SmtpMail.Smtp.TestSend(MailBee.SmtpMail.SendFailureThreshold)" />.
		/// </summary>
		/// <param name="failureThreshold">Specifies whether the method should succeed if
		/// all recipients succeed, or at least one recipient succeeds (even if other recipients fail).</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <see cref="F:MailBee.SmtpMail.TestSendResult.OK" /> if the sender and any or all (depends on <paramref name="failureThreshold" />
		/// value) recipients have been accepted by for delivery; otherwise, one of <see cref="T:MailBee.SmtpMail.TestSendResult" />
		/// values specifying the error details.</returns>
		// Token: 0x06000A68 RID: 2664 RVA: 0x0002F5DD File Offset: 0x0002E5DD
		public Task<TestSendResult> TestSendAsync(SendFailureThreshold failureThreshold)
		{
			return this.ad.a(failureThreshold);
		}

		/// <summary>
		/// Assigns the license key.
		/// </summary>
		/// <value>A string value which contains the license key which unlocks the component.
		/// This property is write-only.</value>
		/// <exception cref="T:MailBee.MailBeeLicenseException">The license key is invalid.</exception>
		/// <remarks>
		/// This property is obsolete. Use <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> instead.
		/// </remarks>
		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x0002F5EB File Offset: 0x0002E5EB
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x0002F5F7 File Offset: 0x0002E5F7
		[Obsolete("This property is obsolete. Use MailBee.Global.LicenseKey instead.")]
		public static string LicenseKey
		{
			get
			{
				return Resources.Instance.LicenseKeyIsWriteOnlyWarning;
			}
			set
			{
				Global.u = bn.a(value, typeof(Smtp));
			}
		}

		/// <summary>
		/// Gets the number of days left to the date of the trial license key expiration.
		/// </summary>
		/// <value>An integer value which contains the number of days left to the date of
		/// the trial license key expiration, or -1 if the permanent license key is used.</value>
		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x0002F60E File Offset: 0x0002E60E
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
		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x0002F61A File Offset: 0x0002E61A
		// (set) Token: 0x06000A6D RID: 2669 RVA: 0x0002F62C File Offset: 0x0002E62C
		public ISynchronizeInvoke SynchronizingObject
		{
			get
			{
				return this.ad.bp().d();
			}
			set
			{
				this.ad.bp().a(value);
			}
		}

		/// <summary>
		/// Gets the version of the MailBee assembly.
		/// </summary>
		/// <value>A string which contains the version of the MailBee assembly in
		/// MajorVersion.MinorVersion.Revision.Build format.</value>
		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x0002F63F File Offset: 0x0002E63F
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
		/// <remarks>Usually, the developer does not need to call this method. It's recommended
		/// to call <see cref="M:MailBee.SmtpMail.Smtp.Disconnect" /> method to close the connections and free the resources.</remarks>
		// Token: 0x06000A6F RID: 2671 RVA: 0x0002F646 File Offset: 0x0002E646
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
		/// call <see cref="M:MailBee.SmtpMail.Smtp.Dispose" /> method of the base class.</remarks>
		// Token: 0x06000A70 RID: 2672 RVA: 0x0002F64F File Offset: 0x0002E64F
		protected virtual void Dispose(bool disposing)
		{
			if (!this.ae)
			{
				if (disposing)
				{
					this.ad.bo();
					if (this.a != null)
					{
						this.a(this, EventArgs.Empty);
					}
				}
				this.ae = true;
			}
		}

		/// <summary>
		/// Occurs after the component was disposed.
		/// </summary>
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000A71 RID: 2673 RVA: 0x0002F688 File Offset: 0x0002E688
		// (remove) Token: 0x06000A72 RID: 2674 RVA: 0x0002F6C0 File Offset: 0x0002E6C0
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
		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x0002F6F5 File Offset: 0x0002E6F5
		// (set) Token: 0x06000A74 RID: 2676 RVA: 0x0002F6FD File Offset: 0x0002E6FD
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

		// Token: 0x06000A75 RID: 2677 RVA: 0x0002F706 File Offset: 0x0002E706
		internal bool aa()
		{
			return this.c != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000A76 RID: 2678 RVA: 0x0002F711 File Offset: 0x0002E711
		protected internal void OnErrorOccurred(ErrorEventArgs args)
		{
			this.ad.bp().a(this.c, this, args);
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0002F72B File Offset: 0x0002E72B
		internal bool g()
		{
			return this.d != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.LogNewEntry" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.LogNewEntry" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000A78 RID: 2680 RVA: 0x0002F736 File Offset: 0x0002E736
		protected internal void OnLogNewEntry(LogNewEntryEventArgs args)
		{
			this.ad.bp().a(this.d, this, args);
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
		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x0002F750 File Offset: 0x0002E750
		public bool IsBusy
		{
			get
			{
				return this.ad.bc();
			}
		}

		/// <summary>
		/// Forces MailBee to cancel all pending operations and close all opened connections
		/// as soon as possible.
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.IsAborted" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.ResetState" />
		/// </summary>
		/// <remarks>
		/// <para>A method which was in progress when <see cref="M:MailBee.SmtpMail.Smtp.Abort" /> method has been called
		/// will throw <see cref="T:MailBee.MailBeeUserAbortException" />
		/// (unless <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is not <b>false</b>).
		/// If the component was not doing any work at the moment (<see cref="P:MailBee.SmtpMail.Smtp.IsBusy" /> was <b>false</b>),
		/// the connection is aborted but no exception is thrown.</para>
		/// <para>This method tries to abort the current network operation immediately, which works for all cases except of
		/// resolving a domain name into IP address. Due to .NET framework limitations, this operation cannot be aborted.
		/// Thus, sometimes you may experience a several seconds delay between calling this method and getting <see cref="T:MailBee.MailBeeUserAbortException" />
		/// (the time needed for DNS resolve to complete).</para>
		/// <note>No events will be raised after this method has been called.</note>
		/// To restore the component from the aborted state, the developer can use <see cref="M:MailBee.SmtpMail.Smtp.ResetState" />
		/// method.
		/// </remarks>
		// Token: 0x06000A7A RID: 2682 RVA: 0x0002F75D File Offset: 0x0002E75D
		public void Abort()
		{
			this.ad.bd();
		}

		/// <summary>
		/// Waits until the currently running (if any) asynchronous method is finished.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException"><see cref="P:MailBee.SmtpMail.Smtp.RaiseEventsViaMessageLoop" /> is <b>true</b></exception>
		/// <remarks>
		/// <note>.NET 4.5+ apps should use XXXAsync methods which can be awaited. The current method is suitable for BeginXXX/EndXXX methods only which
		/// are now deprecated.</note>
		/// This method should only be used in WinForms applications in the scenarios when the application message loop
		/// is blocked and events raised by asynchronous methods get no chance to be processed.
		/// <note type="caution"><see cref="P:MailBee.SmtpMail.Smtp.RaiseEventsViaMessageLoop" /> property
		/// must be set to <b>false</b> prior to using this method. This is required in order
		/// to switch event marshalling mechanism from sending events to the application message loop
		/// to the internal thread-independent event processor.</note>
		/// <para>Usually, when the developer uses asynchronous methods which might raise events,
		/// it's not possible to use methods like <see cref="M:System.Threading.WaitHandle.WaitOne(System.Int32,System.Boolean)" />,
		/// since they would block the message loop and thus prevent events (which are raised
		/// on the message loop thread) from getting processed. <see cref="M:MailBee.SmtpMail.Smtp.Wait" /> method provides an alternative
		/// approach which addresses the problem.</para>
		/// <para>Another alternative (in WinForms application) to using <see cref="M:MailBee.SmtpMail.Smtp.Wait" /> method
		/// is to never block the application message loop and use callback functions instead of
		/// waiting for asynchronous method completion.</para>
		/// <note>In many cases, it's easier not to use events at all but derive a new class from
		/// <see cref="T:MailBee.SmtpMail.Smtp" /> class and override corresponding <i>OnEventName</i> method in order
		/// to get the developer-supplied code executed. See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method
		/// documentation for more information.</note>
		/// </remarks>
		// Token: 0x06000A7B RID: 2683 RVA: 0x0002F76A File Offset: 0x0002E76A
		[Obsolete("This method is obsolete in .NET 4.5+.")]
		public void Wait()
		{
			this.ad.bg();
		}

		/// <summary>
		/// Waits the completion of the currently running (if any) asynchronous method
		/// for the specified amount of time.
		/// </summary>
		/// <param name="timeoutInterval">The amount of time (in milliseconds) the method will wait
		/// completion of the currently running asynchronous method before returning <b>false</b>.</param>
		/// <returns><b>true</b> if the asynchronous method has finished execution during the specified
		/// amount of time, <b>false</b> if it's still running.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException"><see cref="P:MailBee.SmtpMail.Smtp.RaiseEventsViaMessageLoop" /> is <b>true</b></exception>
		/// <remarks>
		/// <note>.NET 4.5+ apps should use XXXAsync methods which can be awaited. The current method is suitable for BeginXXX/EndXXX methods only which
		/// are now deprecated.</note>
		/// This method should only be used in WinForms applications in the scenarios when the application message loop
		/// is blocked and events raised by asynchronous methods get no chance to be processed.
		/// <note type="caution"><see cref="P:MailBee.SmtpMail.Smtp.RaiseEventsViaMessageLoop" /> property
		/// must be set to <b>false</b> prior to using this method. This is required in order
		/// to switch event marshalling mechanism from sending events to the application message loop
		/// to the internal thread-independent event processor.</note>
		/// Usually, when the developer wants to use asynchronous methods which might raise events
		/// in a WinForm application,
		/// it's not possible to use methods like <see cref="M:System.Threading.WaitHandle.WaitOne(System.Int32,System.Boolean)" />,
		/// since they would block the message loop and thus prevent events (which are raised
		/// on the message loop thread) from getting processed. <see cref="M:MailBee.SmtpMail.Smtp.Wait" /> method provides an alternative
		/// approach which addresses the problem.
		/// <note>The developer can also use this method with <paramref name="timeoutInterval" /> set to 0 in
		/// order to process currently pending MailBee events. This is useful if some lengthy work
		/// is performed on the message loop thread, and the developer wants to periodically
		/// let MailBee events get processed and then continue the lengthy work without waiting
		/// for the completion of the asynchronous method. See <see cref="M:MailBee.SmtpMail.Smtp.BeginConnect(System.AsyncCallback,System.Object)" /> method
		/// for examples.</note>
		/// Another alternative (in WinForms application) to using <see cref="M:MailBee.SmtpMail.Smtp.Wait" /> method
		/// is to never block the application message loop and use callback functions instead of
		/// waiting for asynchronous method completion.
		/// <note>In many cases, it's easier not to use events at all but derive a new class from
		/// <see cref="T:MailBee.SmtpMail.Smtp" /> class and override corresponding <i>OnEventName</i> method in order
		/// to get the developer-supplied code executed. See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method
		/// documentation for more information.</note> 
		/// </remarks>
		// Token: 0x06000A7C RID: 2684 RVA: 0x0002F777 File Offset: 0x0002E777
		[Obsolete("This method is obsolete in .NET 4.5+.")]
		public bool Wait(int timeoutInterval)
		{
			return this.ad.g(timeoutInterval);
		}

		/// <summary>
		/// Indicates whether <see cref="M:MailBee.SmtpMail.Smtp.Abort" /> method has been called for the component.
		/// </summary>
		/// <value><b>true</b> if <see cref="M:MailBee.SmtpMail.Smtp.Abort" /> method has already been called;
		/// otherwise, <b>false</b>. The default value is <b>false</b>.</value>
		/// <remarks>
		/// <para>In aborted state, the component does not raise any events, and most methods, if called,
		/// will immediately return an error or throw an exception.</para>
		/// <para><see cref="M:MailBee.SmtpMail.Smtp.ResetState" /> method can be used to restore the component
		/// back to operational state.</para>
		/// </remarks>
		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x0002F785 File Offset: 0x0002E785
		public bool IsAborted
		{
			get
			{
				return this.ad.bf();
			}
		}

		/// <summary>
		/// Returns a textual description of the last error.
		/// </summary>
		/// <returns>A string value containing a textual description of the last error.</returns>
		/// <remarks>Error descriptions can be localized or edited by deriving from <see cref="T:MailBee.Resources" />
		/// class.</remarks>
		// Token: 0x06000A7E RID: 2686 RVA: 0x0002F792 File Offset: 0x0002E792
		public string GetErrorDescription()
		{
			return this.ad.l1();
		}

		/// <summary>
		/// Gets a numeric code of the last error.
		/// </summary>
		/// <value>An integer value containing a numeric code of the last error. The default value is 0.</value>
		/// <remarks>The error code is one of constants defined in <see cref="T:MailBee.ErrorCodes" /> class.</remarks>
		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x0002F79F File Offset: 0x0002E79F
		public int LastResult
		{
			get
			{
				return this.ad.l2();
			}
		}

		/// <summary>
		/// Gets the object used for logging MailBee activities into a file or memory buffer.
		/// </summary>
		/// <value>A reference to the object used for logging MailBee activities into a file or memory buffer.</value>
		/// <remarks>This property is never a null reference (<b>Nothing</b> in Visual Basic)
		/// even if logging is not used.</remarks>
		/// <example>This sample sets file logging on and sets the filename of the log file.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		/// mailer.Log.Enabled = true;
		/// mailer.Log.Filename = @"C:\Temp\log.txt";
		/// mailer.SmtpServers.Add("smtp.domain.com");
		/// mailer.Connect();
		/// mailer.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer = New Smtp
		/// mailer.Log.Enabled = True
		/// mailer.Log.Filename = "C:\Temp\log.txt"
		/// mailer.SmtpServers.Add("smtp.domain.com")
		/// mailer.Connect()
		/// mailer.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x0002F7AC File Offset: 0x0002E7AC
		public Logger Log
		{
			get
			{
				return this.ad.bi();
			}
		}

		/// <summary>
		/// Gets or sets whether the component will raise any events. 
		/// </summary>
		/// <value>A bool value indicating whether the component will raise any events.
		/// The default value is <b>true</b>.</value>
		/// <remarks>If this propery is <b>false</b>, <i>OnEventName</i> methods will also not be called.</remarks>
		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x0002F7B9 File Offset: 0x0002E7B9
		// (set) Token: 0x06000A82 RID: 2690 RVA: 0x0002F7C6 File Offset: 0x0002E7C6
		public bool RaiseEvents
		{
			get
			{
				return this.ad.bq();
			}
			set
			{
				this.ad.k(value);
			}
		}

		/// <summary>
		/// Gets or sets whether the events will be raised on the message loop of the application
		/// or not.
		/// </summary>
		/// <value>A bool value indicating whether the events will be raised on the message loop
		/// of the application or not. The default value is <b>true</b>.</value>
		/// <remarks>This property is only meaningful in WinForms applications where events and
		/// asynchronous methods are used, and the developer needs to block the message loop for some reason
		/// (usually, to wait for completion of an asynchronous method). In this case, you should set
		/// this property to <b>false</b> and use <see cref="M:MailBee.SmtpMail.Smtp.Wait" /> method to wait until
		/// asynchronous MailBee method is finished. See <see cref="M:MailBee.SmtpMail.Smtp.Wait" /> method for more information.
		/// <para>The above also applies to synchronous methods if they are called on worker (non-UI) threads.
		/// If, however, the application does not use asynchronous methods of MailBee (and never calls its
		/// synchronous methods on non-UI threads), it should NOT attempt to set <see cref="P:MailBee.SmtpMail.Smtp.RaiseEventsViaMessageLoop" />
		/// to <b>false</b> or use <see cref="M:MailBee.SmtpMail.Smtp.Wait" /> method.</para>
		/// <note>If you develop non-WinForms application (such as web or console application),
		/// you do not need to set this property or use <see cref="M:MailBee.SmtpMail.Smtp.Wait" /> method regardless
		/// if the application uses worker threads or not.</note>
		/// Another alternative (in WinForms application) to using <see cref="M:MailBee.SmtpMail.Smtp.Wait" /> method
		/// is to never block the application message loop and use callback functions instead of
		/// waiting for asynchronous method completion.
		/// <note>In many cases, it's easier not to use events at all but derive a new class from
		/// <see cref="T:MailBee.SmtpMail.Smtp" /> class and override corresponding <i>OnEventName</i> method in order
		/// to get the developer-supplied code executed. See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method
		/// documentation for more information.</note> 
		/// </remarks>
		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000A83 RID: 2691 RVA: 0x0002F7D4 File Offset: 0x0002E7D4
		// (set) Token: 0x06000A84 RID: 2692 RVA: 0x0002F7E1 File Offset: 0x0002E7E1
		public bool RaiseEventsViaMessageLoop
		{
			get
			{
				return this.ad.bb();
			}
			set
			{
				this.ad.j(value);
			}
		}

		/// <summary>
		/// Gets or sets the encoding used to convert a string into a bytes stream
		/// which is then sent to the server.
		/// </summary>
		/// <value>A reference to the encoding object used to convert a string into a bytes stream
		/// which is then sent to the server. The default value is <see cref="P:MailBee.Global.DefaultEncoding" />.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><i>value</i> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x0002F7EF File Offset: 0x0002E7EF
		// (set) Token: 0x06000A86 RID: 2694 RVA: 0x0002F7FC File Offset: 0x0002E7FC
		public Encoding RequestEncoding
		{
			get
			{
				return this.ad.bk();
			}
			set
			{
				this.ad.lt(value);
			}
		}

		/// <summary>
		/// Gets or sets the encoding used to convert a byte data received from the server into a string.
		/// </summary>
		/// <value>A reference to the encoding object used to convert a byte data received from the server
		/// into a string. The default value is <see cref="P:MailBee.Global.DefaultEncoding" />.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><i>value</i> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x0002F80A File Offset: 0x0002E80A
		// (set) Token: 0x06000A88 RID: 2696 RVA: 0x0002F817 File Offset: 0x0002E817
		public Encoding ResponseEncoding
		{
			get
			{
				return this.ad.bm();
			}
			set
			{
				this.ad.lu(value);
			}
		}

		/// <summary>
		/// Gets or sets whether the component will throw exceptions on errors.
		/// </summary>
		/// <value>A bool value indicating whether the component will throw exceptions
		/// on errors. The default value is <b>true</b>.</value>
		/// <remarks>When exceptions are disabled and an error occurs, the component methods return <b>false</b>
		/// (or a null reference (<b>Nothing</b> in Visual Basic) if the method normally returns
		/// an object). You can use <see cref="P:MailBee.SmtpMail.Smtp.LastResult" />,
		/// <see cref="M:MailBee.SmtpMail.Smtp.GetErrorDescription" />, <see cref="M:MailBee.SmtpMail.Smtp.GetServerResponse" />,
		/// <see cref="M:MailBee.SmtpMail.Smtp.GetSocketError" /> members to get more information about the error.
		/// <note>Even if this property is set to <b>false</b>, the exceptions which occur
		/// due to errors in MailBee usage will still be thrown. Typical examples of such
		/// errors are: passing invalid arguments to methods, calling methods or settings
		/// properties in illegal state (for instance, an attempt to start an asynchronous
		/// method while another asynchronous method is not yet finished), etc. Such exceptions
		/// indicate programming errors in the application being developed, and thus cannot be
		/// supressed.</note>
		/// <para>
		/// <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> property does not control whether to throw exceptions which occur due to
		/// logging errors (such as "log file cannot be written to", etc). To control whether logging
		/// exceptions should be thrown, the developer can use <see cref="P:MailBee.Logger.DisableOnException">Log.DisableOnException</see>
		/// property.
		/// </para>
		/// </remarks>
		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x0002F825 File Offset: 0x0002E825
		// (set) Token: 0x06000A8A RID: 2698 RVA: 0x0002F832 File Offset: 0x0002E832
		public bool ThrowExceptions
		{
			get
			{
				return this.ad.be();
			}
			set
			{
				this.ad.ls(value);
			}
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x0002F840 File Offset: 0x0002E840
		internal bool a()
		{
			return this.e != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.DataReceived" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.DataReceived" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000A8C RID: 2700 RVA: 0x0002F84B File Offset: 0x0002E84B
		protected internal void OnDataReceived(DataTransferEventArgs args)
		{
			this.ad.bp().a(this.e, this, args);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x0002F865 File Offset: 0x0002E865
		internal bool b()
		{
			return this.f != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.DataSent" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.DataSent" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000A8E RID: 2702 RVA: 0x0002F870 File Offset: 0x0002E870
		protected internal void OnDataSent(DataTransferEventArgs args)
		{
			this.ad.bp().a(this.f, this, args);
		}

		/// <summary>
		/// Returns the underlying <see cref="T:System.Net.Sockets.Socket" /> MailBee uses for the
		/// current SMTP connection.
		/// </summary>
		/// <returns>A reference to the underlying <see cref="T:System.Net.Sockets.Socket" /> MailBee uses for the
		/// current network connection, or a null reference if there is no active connection.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There are multiple or non-SMTP connections being opened
		/// at the moment (<see cref="P:MailBee.SmtpMail.Smtp.IsSmtpContext" /> is <b>false</b>).</exception>
		/// <remarks>In case of UWP edition, this method returns <b>StreamSocket</b> instead.</remarks>
		// Token: 0x06000A8F RID: 2703 RVA: 0x0002F88A File Offset: 0x0002E88A
		public Socket GetSocket()
		{
			return this.ad.lv();
		}

		/// <summary>
		/// Returns the underlying <see cref="T:System.IO.Stream" /> MailBee uses for the
		/// current network connection.
		/// </summary>
		/// <returns>A reference to the underlying <see cref="T:System.IO.Stream" /> MailBee uses for the
		/// current network connection, or a null reference (<b>Nothing</b> in Visual Basic) if there is no active
		/// connection.</returns>
		/// <remarks>Typically this will be an instance of a class inherited from <see cref="T:System.Net.Sockets.NetworkStream" /> or <see cref="T:System.Net.Security.SslStream" />.</remarks>
		// Token: 0x06000A90 RID: 2704 RVA: 0x0002F897 File Offset: 0x0002E897
		public Stream GetStream()
		{
			return this.ad.ba();
		}

		/// <summary>
		/// Returns a Win32 error code of the last socket-related error.
		/// </summary>
		/// <returns>An integer value containing the last socket-related error code, or 0 if there is no error.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There are multiple or non-SMTP connections being opened
		/// at the moment (<see cref="P:MailBee.SmtpMail.Smtp.IsSmtpContext" /> is <b>false</b>).</exception>
		/// <remarks>
		/// This error code is obtained from <see cref="P:System.ComponentModel.Win32Exception.NativeErrorCode" />.
		/// </remarks>
		// Token: 0x06000A91 RID: 2705 RVA: 0x0002F8A4 File Offset: 0x0002E8A4
		public int GetSocketError()
		{
			return this.ad.lw();
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x0002F8B1 File Offset: 0x0002E8B1
		internal bool o()
		{
			return this.g != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataReceived" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.LowLevelDataReceived" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000A93 RID: 2707 RVA: 0x0002F8BC File Offset: 0x0002E8BC
		protected internal void OnLowLevelDataReceived(DataTransferEventArgs args)
		{
			this.ad.bp().a(this.g, this, args);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x0002F8D6 File Offset: 0x0002E8D6
		internal bool y()
		{
			return this.h != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataSent" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.LowLevelDataSent" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000A95 RID: 2709 RVA: 0x0002F8E1 File Offset: 0x0002E8E1
		protected internal void OnLowLevelDataSent(DataTransferEventArgs args)
		{
			this.ad.bp().a(this.h, this, args);
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0002F8FB File Offset: 0x0002E8FB
		internal bool i()
		{
			return this.i != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.HostResolved" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.HostResolved" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000A97 RID: 2711 RVA: 0x0002F906 File Offset: 0x0002E906
		protected internal void OnHostResolved(HostResolvedEventArgs args)
		{
			this.ad.bp().a(this.i, this, args);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x0002F920 File Offset: 0x0002E920
		internal bool h()
		{
			return this.j != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.SocketCreating" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.SocketCreating" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000A99 RID: 2713 RVA: 0x0002F92B File Offset: 0x0002E92B
		protected internal void OnSocketCreating(SocketCreatingEventArgs args)
		{
			this.ad.bp().a(this.j, this, args);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x0002F945 File Offset: 0x0002E945
		internal bool x()
		{
			return this.k != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.SocketConnected" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.SocketConnected" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000A9B RID: 2715 RVA: 0x0002F950 File Offset: 0x0002E950
		protected internal void OnSocketConnected(SocketConnectedEventArgs args)
		{
			this.ad.bp().a(this.k, this, args);
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x0002F96A File Offset: 0x0002E96A
		internal bool p()
		{
			return this.l != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.Connected" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.Connected" />
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.RaiseEventsViaMessageLoop" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>
		/// <para>When <see cref="P:MailBee.SmtpMail.Smtp.RaiseEventsViaMessageLoop" /> is <b>true</b> (i.e. default value),
		/// MailBee uses this method to raise <see cref="E:MailBee.SmtpMail.Smtp.Connected" /> event. In WinForms application,
		/// the event will be raised on the message loop thread. In other applications (such as
		/// web or console applications), threading is not a concern, and the current thread
		/// MailBee is running on will be used.</para>
		/// <para>You can override this method in a derived class to force MailBee execute your own code
		/// instead of raising <see cref="E:MailBee.SmtpMail.Smtp.Connected" /> event. This may help to avoid threading issues
		/// in WinForms applications (because events may not be raised if the message loop thread
		/// is blocked for some reason, while calling overridden methods does not depend on the message
		/// loop thread state).</para>
		/// <para>Another solution of this problem is setting <see cref="P:MailBee.SmtpMail.Smtp.RaiseEventsViaMessageLoop" /> to <b>false</b>
		/// and using <see cref="M:MailBee.SmtpMail.Smtp.Wait" /> method to block the message loop thread if needed. This way, you do not need
		/// to derive any descendant class from <see cref="T:MailBee.SmtpMail.Smtp" /> class.</para>
		/// </remarks>
		// Token: 0x06000A9D RID: 2717 RVA: 0x0002F975 File Offset: 0x0002E975
		protected internal void OnConnected(ConnectedEventArgs args)
		{
			this.ad.bp().a(this.l, this, args);
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x0002F98F File Offset: 0x0002E98F
		internal bool d()
		{
			return this.m != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.Disconnected" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.Disconnected" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000A9F RID: 2719 RVA: 0x0002F99A File Offset: 0x0002E99A
		protected internal void OnDisconnected(DisconnectedEventArgs args)
		{
			this.ad.bp().a(this.m, this, args);
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x0002F9B4 File Offset: 0x0002E9B4
		internal bool s()
		{
			return this.n != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.TlsStarted" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.TlsStarted" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000AA1 RID: 2721 RVA: 0x0002F9BF File Offset: 0x0002E9BF
		protected internal void OnTlsStarted(TlsStartedEventArgs args)
		{
			this.ad.bp().a(this.n, this, args);
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x0002F9D9 File Offset: 0x0002E9D9
		internal bool u()
		{
			return this.o != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.LoggedIn" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.LoggedIn" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000AA3 RID: 2723 RVA: 0x0002F9E4 File Offset: 0x0002E9E4
		protected internal void OnLoggedIn(LoggedInEventArgs args)
		{
			this.ad.bp().a(this.o, this, args);
		}

		/// <summary>
		/// Disconnects from the SMTP server and releases any used resources.
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000AA4 RID: 2724 RVA: 0x0002F9FE File Offset: 0x0002E9FE
		public bool Disconnect()
		{
			return this.ad.lo(true);
		}

		/// <summary>
		/// Begins an asynchronous request for a disconnection from the server.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.Disconnect" />
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous disconnection.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.SmtpMail.Smtp.Disconnect" />.</remarks>
		// Token: 0x06000AA5 RID: 2725 RVA: 0x0002FA0C File Offset: 0x0002EA0C
		[Obsolete("This method is obsolete in .NET 4.5+. Use DisconnectAsync instead.")]
		public IAsyncResult BeginDisconnect(AsyncCallback callback, object state)
		{
			return this.ad.lp(callback, state);
		}

		/// <summary>
		/// Ends a pending asynchronous disconnection request.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.BeginDisconnect(System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000AA6 RID: 2726 RVA: 0x0002FA1B File Offset: 0x0002EA1B
		public bool EndDisconnect()
		{
			return this.ad.az();
		}

		/// <summary>
		/// Sends a NOOP command to the server.
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This method is useful for keeping the connection alive when there is no real activity.</remarks>
		// Token: 0x06000AA7 RID: 2727 RVA: 0x0002FA28 File Offset: 0x0002EA28
		public bool Noop()
		{
			return this.ad.lq(true);
		}

		/// <summary>
		/// Resets the internal state of the component.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This method will close any opened connections, and will remove <see cref="P:MailBee.SmtpMail.Smtp.IsAborted" />
		/// status if <see cref="M:MailBee.SmtpMail.Smtp.Abort" /> method was previously called. Typically, the developer may use this
		/// method to reuse the component after it went into aborted state due to <see cref="M:MailBee.SmtpMail.Smtp.Abort" /> method call.</remarks>
		// Token: 0x06000AA8 RID: 2728 RVA: 0x0002FA36 File Offset: 0x0002EA36
		public void ResetState()
		{
			this.ad.cb();
		}

		/// <summary>
		/// Returns a reference to the key-value list of the server capabilities.
		/// </summary>
		/// <returns>The key-value list of the server capabilities, or a null reference
		/// (<b>Nothing</b> in Visual Basic) if the capabilities list is not available.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There are multiple or non-SMTP connections being opened
		/// at the moment (<see cref="P:MailBee.SmtpMail.Smtp.IsSmtpContext" /> is <b>false</b>).</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// In order to use this method, the connection with the SMTP server must already
		/// be established, and <see cref="M:MailBee.SmtpMail.Smtp.Hello" /> method already called.
		/// <note>If the server does not support EHLO command (i.e. the server is not ESMTP enabled),
		/// the capabilities list will not be available.</note>
		/// <para>In the returned <see cref="T:System.Collections.Specialized.StringDictionary" />,
		/// each key is a capability name (always lowercase). Its value is either empty string
		/// (if the capability has no parameters) or space-delimited list of the parameters.</para>
		/// </remarks>
		/// <example>This sample displays the list of all capabilities supported by the server.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		/// mailer.SmtpServers.Add("mail.domain.com");
		/// mailer.Connect();
		/// mailer.Hello();
		/// System.Collections.Specialized.StringDictionary caps = mailer.GetExtensions();
		/// if (caps == null)
		/// {
		/// 	Console.WriteLine("The given SMTP server does not support any ESMTP extensions");
		/// }
		/// else
		/// {
		/// 	foreach (string cap in caps.Keys)
		/// 	{
		/// 		string val = caps[cap];
		/// 		if (val != string.Empty)
		/// 		{
		/// 			// Print capability name and parameters.
		/// 			Console.WriteLine(cap + " " + val);
		/// 		}
		/// 		else
		/// 		{
		/// 			// For parameterless capabilities, print capability name only.
		/// 			Console.WriteLine(cap);
		/// 		}
		/// 	}
		/// }
		/// mailer.Disconnect();
		///
		/// // The output (the actual content will be different for a particular mail server)
		/// dsn
		/// size
		/// auth LOGIN PLAIN
		/// ehlo
		/// auth=login
		/// starttls
		/// help
		/// pipelining
		///
		/// In the output above, only "auth" capability has parameters.
		/// Note: auth=login is a single name, while "auth LOGIN PLAIN" denotes auth
		/// capability having two parameters (LOGIN and PLAIN).
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		///
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim mailer = New Smtp
		/// mailer.SmtpServers.Add("mail.domain.com")
		/// mailer.Connect()
		/// mailer.Hello()
		/// Dim caps As System.Collections.Specialized.StringDictionary = mailer.GetExtensions()
		/// If caps Is Nothing Then
		/// 	Console.WriteLine("The given SMTP server does not support any ESMTP extensions")
		/// Else
		/// 	For Each cap As String In caps.Keys
		/// 		Dim val As String = caps(cap)
		/// 		If (val &lt;&gt; String.Empty) Then
		/// 			' Print capability name and parameters.
		/// 			Console.WriteLine(cap + " " + val)
		/// 		Else
		/// 			' For parameterless capabilities, print capability name only.
		/// 			Console.WriteLine(cap)
		/// 		End If
		/// 	Next
		/// End If
		/// mailer.Disconnect()
		///
		/// ' The output (the actual content will be different for a particular mail server)
		/// dsn
		/// size
		/// auth LOGIN PLAIN
		/// ehlo
		/// auth=login
		/// starttls
		/// help
		/// pipelining
		///
		/// In the output above, only "auth" capability has parameters.
		/// Note: auth=login is a single name, while "auth LOGIN PLAIN" denotes auth
		/// capability having two parameters (LOGIN and PLAIN).
		/// </code>
		/// </example>
		// Token: 0x06000AA9 RID: 2729 RVA: 0x0002FA43 File Offset: 0x0002EA43
		public StringDictionary GetExtensions()
		{
			return this.ad.ke();
		}

		/// <summary>
		/// Returns the name or parameters of the specified ESMTP capability.
		/// </summary>
		/// <param name="name">The name of the capability. This name is case-insensitive, e.g. <i>pipelining</i> and <i>PIPELINING</i> mean the same.</param>
		/// <returns>If the specified capability is parameterless, the return value is the name
		/// of the capability itself. If the capability has parameters, the return value
		/// is a string which contains the parameters list as returned by the server.
		/// If the server does not support ESMTP (see <see cref="M:MailBee.SmtpMail.Smtp.GetExtensions" /> for
		/// more information) or the given capability is not supported, the return value is a
		/// null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There are multiple or non-SMTP connections being opened
		/// at the moment (<see cref="P:MailBee.SmtpMail.Smtp.IsSmtpContext" /> is <b>false</b>).</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>In order to use this method, the connection with the SMTP server must already
		/// be established, and <see cref="M:MailBee.SmtpMail.Smtp.Hello" /> method already called.
		/// <note>If the server does not support EHLO command (i.e. the server is not ESMTP enabled),
		/// the capabilities will not be available.</note>
		/// </remarks>
		/// <example>This sample displays whether the server supports ESMTP pipelining.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		/// mailer.SmtpServers.Add("mail.domain.com");
		/// mailer.Connect();
		/// mailer.Hello();
		/// string ext = mailer.GetExtension("pipelining");
		/// if (ext == null)
		/// {
		/// 	Console.WriteLine("The given server does not support ESMTP pipelining");
		/// }
		/// else
		/// {
		/// 	Console.WriteLine("ESMTP Pipelining is supported");
		/// }
		/// mailer.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer = New Smtp
		/// mailer.SmtpServers.Add("mail.domain.com")
		/// mailer.Connect()
		/// mailer.Hello()
		/// Dim ext As String = mailer.GetExtension("pipelining")
		/// If ext Is Nothing Then
		/// 	Console.WriteLine("The given server does not support ESMTP pipelining")
		/// Else
		/// 	Console.WriteLine("ESMTP Pipelining is supported")
		/// End If
		/// mailer.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000AAA RID: 2730 RVA: 0x0002FA50 File Offset: 0x0002EA50
		public string GetExtension(string name)
		{
			return this.ad.kf(name);
		}

		/// <summary>
		/// Returns the parameters of the specified ESMTP capability, or an empty string
		/// if the capability has no parameters.
		/// </summary>
		/// <param name="name">The name of the capability. This name is case-insensitive, e.g. <i>pipelining</i> and <i>PIPELINING</i> mean the same.</param>
		/// <returns>If the specified capability is parameterless, the return value is
		/// <see cref="F:System.String.Empty" />. If the capability has parameters, the return value
		/// is a string which contains the parameters list as returned by the server.
		/// If the server does not support ESMTP (see <see cref="M:MailBee.SmtpMail.Smtp.GetExtensions" /> for
		/// more information) or the given capability is not supported, the return value is a
		/// null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There are multiple or non-SMTP connections being opened
		/// at the moment (<see cref="P:MailBee.SmtpMail.Smtp.IsSmtpContext" /> is <b>false</b>).</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>In order to use this method, the connection with the SMTP server must already
		/// be established, and <see cref="M:MailBee.SmtpMail.Smtp.Hello" /> method already called.</para>
		/// <para>This method can be used to retrieve additional information about the given
		/// capability. However, if you wish to get the list of SASL authentication methods
		/// supported by the server, you may also use <see cref="M:MailBee.SmtpMail.Smtp.GetSupportedAuthMethods" /> method
		/// for this.</para></remarks>
		// Token: 0x06000AAB RID: 2731 RVA: 0x0002FA5E File Offset: 0x0002EA5E
		public string GetExtensionValue(string name)
		{
			return this.ad.kg(name);
		}

		/// <summary>
		/// Returns the last response from the server.
		/// </summary>
		/// <returns>A string value which contains the last response from the server, or a null
		/// reference (<b>Nothing</b> in Visual Basic) if not connected to the server.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There are multiple or non-SMTP connections being opened
		/// at the moment (<see cref="P:MailBee.SmtpMail.Smtp.IsSmtpContext" /> is <b>false</b>).</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000AAC RID: 2732 RVA: 0x0002FA6C File Offset: 0x0002EA6C
		public string GetServerResponse()
		{
			return this.ad.l0();
		}

		/// <summary>
		/// Returns a set of flags indicating which authentication methods are supported by the server.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.GetExtensions" />
		/// </summary>
		/// <returns>A set of flags indicating which authentication methods are supported by the server,
		/// or <see cref="F:MailBee.AuthenticationMethods.None" /> if <see cref="M:MailBee.SmtpMail.Smtp.Hello" /> method has not yet been
		/// called or if the server does not support EHLO command (i.e. the server is not ESMTP enabled).</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There are multiple or non-SMTP connections being opened
		/// at the moment (<see cref="P:MailBee.SmtpMail.Smtp.IsSmtpContext" /> is <b>false</b>).</exception>
		/// <example>This sample lists all authentication methods supported by the SMTP server.
		/// SMTP servers do not support non-SASL methods, thus only SASL methods are checked.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		/// mailer.SmtpServers.Add("mail.domain.com");
		/// mailer.Connect();
		/// mailer.Hello();
		///
		/// AuthenticationMethods methods = mailer.GetSupportedAuthMethods();
		/// if ( (methods &amp; AuthenticationMethods.SaslLogin) &gt; 0)
		/// {
		/// 	Console.WriteLine("SASL LOGIN");
		/// }
		/// if ( (methods &amp; AuthenticationMethods.SaslPlain) &gt; 0)
		/// {
		/// 	Console.WriteLine("SASL PLAIN");
		/// }
		/// if ( (methods &amp; AuthenticationMethods.SaslCramMD5) &gt; 0)
		/// {
		/// 	Console.WriteLine("SASL CRAM-MD5 (secure)");
		/// }
		///
		/// mailer.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer = New Smtp
		/// mailer.SmtpServers.Add("mail.domain.com")
		/// mailer.Connect()
		/// mailer.Hello()
		///
		/// Dim methods As AuthenticationMethods = mailer.GetSupportedAuthMethods()
		/// If ((methods And AuthenticationMethods.SaslLogin) &gt; 0) Then
		/// 	Console.WriteLine("SASL LOGIN")
		/// End If
		/// If ((methods And AuthenticationMethods.SaslPlain) &gt; 0) Then
		/// 	Console.WriteLine("SASL PLAIN")
		/// End If
		/// If ((methods And AuthenticationMethods.SaslCramMD5) &gt; 0) Then
		/// 	Console.WriteLine("SASL CRAM-MD5 (secure)")
		/// End If
		///
		/// mailer.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000AAD RID: 2733 RVA: 0x0002FA79 File Offset: 0x0002EA79
		public AuthenticationMethods GetSupportedAuthMethods()
		{
			return this.ad.kh();
		}

		/// <summary>
		/// Indicates whether the component is connected to the server.
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.IsSmtpContext" />
		/// </summary>
		/// <value><b>true</b> if the component is connected to the server; otherwise, <b>false</b>.</value>
		/// <remarks>
		/// <para>This property only reflects the state of client side of the connection. If the server forcibly
		/// closed the connection on its side, the application won't know about this until it makes an attempt
		/// to send or receive data.</para>
		/// <para>In other words, it reflectes the state of the connection at the time when the last data
		/// to the moment was received.</para>
		/// <para>To check if you're still connected to the server from its point of view, issue a command to the server, such as
		/// <see cref="M:MailBee.SmtpMail.Smtp.Noop" />. If the method throws an exception, this means the server has closed the connection. If no exception occurred,
		/// the connection is still up.</para>
		/// <note>In multi-thread mode (<see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> is NOT 1), many 
		/// threads may be executed simultaneously. While the connection may be opened on one thread, it may be
		/// already closed or not yet been established on another thread. Due to this, <see cref="P:MailBee.SmtpMail.Smtp.IsConnected" />
		/// property is not applicable in multi-thread mode (it returns <b>false</b>).</note>
		/// </remarks>
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000AAE RID: 2734 RVA: 0x0002FA86 File Offset: 0x0002EA86
		public bool IsConnected
		{
			get
			{
				return this.ad.lx();
			}
		}

		/// <summary>
		/// Indicates whether the current connection (if any) is secured with TLS/SSL layer.
		/// </summary>
		/// <value><b>true</b> if the current connection is TLS/SSL; <b>false</b> if the connection is not secure.</value>
		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x0002FA93 File Offset: 0x0002EA93
		public bool IsSslConnection
		{
			get
			{
				return this.ad.ly();
			}
		}

		/// <summary>
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.IsSmtpContext" />
		/// Indicates whether the component has already successfully authenticated on the server
		/// and logged in the user account.
		/// </summary>
		/// <value><b>true</b> if already authenticated the user on the server (<see cref="M:MailBee.SmtpMail.Smtp.Login" />
		/// method has already been called and ESMTP SASL authentication successfully completed);
		/// otherwise, <b>false</b>.</value>
		/// <remarks>In multi-thread mode (<see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> is NOT 1), many 
		/// threads may be executed simultaneously. While the authentication may already be completed on one thread,
		/// another thread may be just connecting to the server, etc. Due to this, <see cref="P:MailBee.SmtpMail.Smtp.IsLoggedIn" />
		/// property is not applicable in multi-thread mode (it returns <b>false</b>).</remarks>
		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x0002FAA0 File Offset: 0x0002EAA0
		public bool IsLoggedIn
		{
			get
			{
				return this.ad.lz();
			}
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0002FAAD File Offset: 0x0002EAAD
		internal bool q()
		{
			return this.p != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.SendingMessage" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.SendingMessage" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000AB2 RID: 2738 RVA: 0x0002FAB8 File Offset: 0x0002EAB8
		protected internal void OnSendingMessage(SmtpSendingMessageEventArgs args)
		{
			this.ad.bp().a(this.p, this, args);
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0002FAD2 File Offset: 0x0002EAD2
		internal bool n()
		{
			return this.q != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.MessageSenderSubmitted" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.MessageSenderSubmitted" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000AB4 RID: 2740 RVA: 0x0002FADD File Offset: 0x0002EADD
		protected internal void OnMessageSenderSubmitted(SmtpMessageSenderSubmittedEventArgs args)
		{
			this.ad.bp().a(this.q, this, args);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0002FAF7 File Offset: 0x0002EAF7
		internal bool e()
		{
			return this.r != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.MessageRecipientSubmitted" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.MessageRecipientSubmitted" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000AB6 RID: 2742 RVA: 0x0002FB02 File Offset: 0x0002EB02
		protected internal void OnMessageRecipientSubmitted(SmtpMessageRecipientSubmittedEventArgs args)
		{
			this.ad.bp().a(this.r, this, args);
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0002FB1C File Offset: 0x0002EB1C
		internal bool f()
		{
			return this.s != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.MessageDataChunkSent" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.MessageDataChunkSent" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000AB8 RID: 2744 RVA: 0x0002FB27 File Offset: 0x0002EB27
		protected internal void OnMessageDataChunkSent(SmtpMessageDataChunkSentEventArgs args)
		{
			this.ad.bp().a(this.s, this, args);
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x0002FB41 File Offset: 0x0002EB41
		internal bool k()
		{
			return this.t != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.MessageSubmittedToServer" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.MessageSubmittedToServer" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000ABA RID: 2746 RVA: 0x0002FB4C File Offset: 0x0002EB4C
		protected internal void OnMessageSubmittedToServer(SmtpMessageSubmittedToServerEventArgs args)
		{
			this.ad.bp().a(this.t, this, args);
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x0002FB66 File Offset: 0x0002EB66
		internal bool r()
		{
			return this.u != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.MessageSent" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000ABC RID: 2748 RVA: 0x0002FB71 File Offset: 0x0002EB71
		protected internal void OnMessageSent(SmtpMessageSentEventArgs args)
		{
			this.ad.bp().a(this.u, this, args);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0002FB8B File Offset: 0x0002EB8B
		internal bool v()
		{
			return this.v != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000ABE RID: 2750 RVA: 0x0002FB96 File Offset: 0x0002EB96
		protected internal void OnMessageNotSent(SmtpMessageNotSentEventArgs args)
		{
			this.ad.bp().a(this.v, this, args);
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0002FBB0 File Offset: 0x0002EBB0
		internal bool c()
		{
			return this.w != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.TransientErrorOccurred" /> event.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000AC0 RID: 2752 RVA: 0x0002FBBB File Offset: 0x0002EBBB
		protected internal void OnTransientErrorOccurred(SmtpTransientErrorOccurredEventArgs args)
		{
			this.ad.bp().a(this.w, this, args);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0002FBD5 File Offset: 0x0002EBD5
		internal bool w()
		{
			return this.x != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.MergingMessage" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.MergingMessage" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000AC2 RID: 2754 RVA: 0x0002FBE0 File Offset: 0x0002EBE0
		protected internal void OnMergingMessage(SmtpMergingMessageEventArgs args)
		{
			this.ad.bp().a(this.x, this, args);
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0002FBFA File Offset: 0x0002EBFA
		internal bool j()
		{
			return this.z != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.SubmittingMessageToPickupFolder" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.SubmittingMessageToPickupFolder" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000AC4 RID: 2756 RVA: 0x0002FC05 File Offset: 0x0002EC05
		protected internal void OnSubmittingMessageToPickupFolder(SmtpSubmittingMessageToPickupFolderEventArgs args)
		{
			this.ad.bp().a(this.z, this, args);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0002FC1F File Offset: 0x0002EC1F
		internal bool m()
		{
			return this.aa != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.MessageSubmittedToPickupFolder" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.MessageSubmittedToPickupFolder" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000AC6 RID: 2758 RVA: 0x0002FC2A File Offset: 0x0002EC2A
		protected internal void OnMessageSubmittedToPickupFolder(SmtpMessageSubmittedToPickupFolderEventArgs args)
		{
			this.ad.bp().a(this.aa, this, args);
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0002FC44 File Offset: 0x0002EC44
		internal bool l()
		{
			return this.y != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.FinishingJob" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.FinishingJob" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000AC8 RID: 2760 RVA: 0x0002FC4F File Offset: 0x0002EC4F
		protected internal void OnFinishingJob(SmtpFinishingJobEventArgs args)
		{
			this.ad.bp().a(this.y, this, args);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0002FC69 File Offset: 0x0002EC69
		internal bool t()
		{
			return this.ab != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.MessageMXLookupDone" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.MessageMXLookupDone" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000ACA RID: 2762 RVA: 0x0002FC74 File Offset: 0x0002EC74
		protected internal void OnMessageMXLookupDone(SmtpMessageMXLookupDoneEventArgs args)
		{
			this.ad.bp().a(this.ab, this, args);
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0002FC8E File Offset: 0x0002EC8E
		internal bool z()
		{
			return this.ac != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.SmtpMail.Smtp.MessageDirectSendDone" /> event.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.MessageDirectSendDone" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000ACC RID: 2764 RVA: 0x0002FC99 File Offset: 0x0002EC99
		protected internal void OnMessageDirectSendDone(SmtpMessageDirectSendDoneEventArgs args)
		{
			this.ad.bp().a(this.ac, this, args);
		}

		/// <summary>
		/// Indicates whether the component is currently operating in a single thread mode,
		/// and the current connection (if any) is an SMTP connection.
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.IsConnected" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.ResetState" />
		/// </summary>
		/// <value><b>true</b> if the current state of the component allows execution of any methods
		/// which are valid in a single SMTP connection mode only.</value>
		/// <remarks>
		/// <para>The <see cref="T:MailBee.SmtpMail.Smtp" /> component can operate in multi-thread mode, and
		/// is capable of establishing non-SMTP connections (while performing DNS MX lookup or
		/// POP-before-SMTP authentication). However, many <see cref="T:MailBee.SmtpMail.Smtp" /> class methods make
		/// sense only when a single SMTP connection is used at the moment. In this case, <see cref="P:MailBee.SmtpMail.Smtp.IsSmtpContext" />
		/// property can be used to make sure a call of such a method is possible.</para>
		/// <para>If multi-threading, DNS MX lookup and POP-before-SMTP authentication are not used,
		/// this property will always return <b>true</b>. By default, multi-threading is not used
		/// (<see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> is 1), and automatic POP-before-SMTP authentication is off
		/// (<see cref="P:MailBee.SmtpMail.SmtpServer.AuthPopBeforeSmtp" /> is <b>false</b>).</para>
		/// <para>DNS MX lookup can be performed in direct send mode, when the message is
		/// being sent using mail send method like <see cref="M:MailBee.SmtpMail.Smtp.Send" /> or <see cref="M:MailBee.SmtpMail.Smtp.RelayFromEmlFile(System.String,System.String,MailBee.Mime.EmailAddressCollection)" />
		/// without prior <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method call (and no SMTP servers were available
		/// in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collections, or they had lower priority than
		/// the servers in <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection). If the connection was established
		/// by calling <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method, DNS MX lookup will never be used.</para>
		/// <para>The following are examples of methods which can only be used only if <see cref="P:MailBee.SmtpMail.Smtp.IsSmtpContext" /> is <b>true</b>:
		/// <list type="bullet">
		/// <item><description><see cref="M:MailBee.SmtpMail.Smtp.Disconnect" /></description></item>
		/// <item><description><see cref="M:MailBee.SmtpMail.Smtp.ExecuteCustomCommand(System.String)" /></description></item>
		/// <item><description><see cref="M:MailBee.SmtpMail.Smtp.GetCurrentSmtpServerIndex" /></description></item>
		/// <item><description><see cref="M:MailBee.SmtpMail.Smtp.GetExtensions" /></description></item>
		/// <item><description><see cref="M:MailBee.SmtpMail.Smtp.GetMaxMessageSize" /></description></item>
		/// <item><description><see cref="M:MailBee.SmtpMail.Smtp.GetServerResponseCode" /></description></item>
		/// <item><description><see cref="M:MailBee.SmtpMail.Smtp.GetSocket" /></description></item>
		/// <item><description><see cref="M:MailBee.SmtpMail.Smtp.GetSocketError" /></description></item>
		/// <item><description><see cref="M:MailBee.SmtpMail.Smtp.GetSupportedAuthMethods" /></description></item>
		/// <item><description><see cref="M:MailBee.SmtpMail.Smtp.Noop" /></description></item>
		/// </list>
		/// </para>
		/// <para>If the component was used in multiple-connections mode (for instance, the message
		/// was sent using MX lookup), the developer can revert it back to default mode using
		/// <see cref="M:MailBee.SmtpMail.Smtp.ResetState" /> method.</para></remarks>
		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x0002FCB3 File Offset: 0x0002ECB3
		public bool IsSmtpContext
		{
			get
			{
				return this.ad.am();
			}
		}

		/// <summary>
		/// Authenticates the user on a mail server using POP-before-SMTP authentication.
		/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.AuthPopBeforeSmtp" />
		/// </summary>
		/// <param name="pop3ServerName">The host name or IP address of the POP3 server.</param>
		/// <param name="pop3ServerPort">The port on which POP3 service is running.</param>
		/// <param name="pop3AccountName">The user account name on the POP3 server.</param>
		/// <param name="pop3Password">The user account password on the POP3 server.</param>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This method can be used to authenticate the user on the SMTP server if
		/// the SMTP server itself does not support ESMTP authentication, but can use results
		/// of POP3 authentication performed against a POP3 server which shares the users accounts
		/// database with the given SMTP server (usually, this POP3 server is running on the
		/// same host where the SMTP server is running).
		/// <note>The developer can also enable automatic use of POP-before-SMTP authentication
		/// when connecting to the SMTP server by setting <see cref="P:MailBee.SmtpMail.SmtpServer.AuthPopBeforeSmtp" /> property value
		/// to <b>true</b>. However, use of <see cref="M:MailBee.SmtpMail.Smtp.AuthPopBeforeSmtp(System.String,System.Int32,System.String,System.String)" /> method is more flexible,
		/// since <see cref="M:MailBee.SmtpMail.Smtp.AuthPopBeforeSmtp(System.String,System.Int32,System.String,System.String)" /> method can also be used in scenarios when
		/// the POP3 server name/account name/password is different from the corresponding
		/// parameters of the companion SMTP server.</note>
		/// </remarks>
		/// <example>This samples performs POP-before-SMTP authentication on <i>pop.domain.com</i>
		/// host prior to connecting to the SMTP server at <i>smtp.domain.com</i>.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		/// mailer.SmtpServers.Add("smtp.domain.com");
		///
		/// mailer.AuthPopBeforeSmtp("pop.domain.com", 110, "jdoe", "secret");
		///
		/// mailer.Connect();
		/// mailer.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer = New Smtp
		/// mailer.SmtpServers.Add("smtp.domain.com")
		///
		/// mailer.AuthPopBeforeSmtp("pop.domain.com", 110, "jdoe", "secret")
		///
		/// mailer.Connect()
		/// mailer.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000ACE RID: 2766 RVA: 0x0002FCC0 File Offset: 0x0002ECC0
		public bool AuthPopBeforeSmtp(string pop3ServerName, int pop3ServerPort, string pop3AccountName, string pop3Password)
		{
			return this.ad.a(true, pop3ServerName, pop3ServerPort, pop3AccountName, pop3Password);
		}

		/// <summary>
		/// Begins an asynchronous request for a POP-before-SMTP authentication on a mail server.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.AuthPopBeforeSmtp(System.String,System.Int32,System.String,System.String)" />
		/// </summary>
		/// <param name="pop3ServerName">The host name or IP address of the POP3 server.</param>
		/// <param name="pop3ServerPort">The port on which POP3 service is running.</param>
		/// <param name="pop3AccountName">The user account name on the POP3 server.</param>
		/// <param name="pop3Password">The user account password on the POP3 server.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous POP-before-SMTP authentication.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.SmtpMail.Smtp.AuthPopBeforeSmtp(System.String,System.Int32,System.String,System.String)" />.</remarks>
		/// <example>This WinForms sample demonstrates how to perform POP-before-SMTP authentication asynchronously.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // Put the code below inside your class.
		///
		/// // The actual code.
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	Smtp mailer = new Smtp();
		///
		/// 	// Let MailBee process events.
		/// 	mailer.RaiseEventsViaMessageLoop = false;
		///
		/// 	mailer.SmtpServers.Add("mail.domain.com");
		///
		/// 	// Initiate an asynchronous POP-before-SMTP authentication attempt.
		/// 	mailer.BeginAuthPopBeforeSmtp("mail.domain.com", 110, "jdoe", "secret", null, null);
		///
		/// 	// Simulate some lengthy work here...
		/// 	for (int i = 0; i &lt; 100; i++)
		/// 	{
		/// 		// Make a portion of the work.
		/// 		System.Threading.Thread.Sleep(10);
		///
		/// 		// Process events which were raised during execution of the work above.
		/// 		mailer.Wait(0);
		/// 	}
		///
		/// 	// End the POP-before-SMTP operation. If it's in progress at the moment 
		/// 	// this method starts, it will wait until it's done first.
		/// 	mailer.EndAuthPopBeforeSmtp();
		///
		/// 	// Connect to SMTP server and say Hello.
		/// 	mailer.Connect();
		/// 	mailer.Hello();
		///
		/// 	// Can send mail here or do whatever needed.
		/// 	// ...
		///
		/// 	// Close the connection.
		/// 	mailer.Disconnect();
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' Put the code below inside your class.
		///
		/// ' The actual code.
		/// Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	Dim mailer = New Smtp
		///
		/// 	' Let MailBee process events.
		/// 	mailer.RaiseEventsViaMessageLoop = False
		///
		/// 	mailer.SmtpServers.Add("mail.domain.com")
		///
		/// 	' Initiate an asynchronous POP-before-SMTP authentication attempt.
		/// 	mailer.BeginAuthPopBeforeSmtp("mail.domain.com", 110, "jdoe", "secret", Nothing, Nothing)
		///
		/// 	' Simulate some lengthy work here...
		/// 	For i As Integer = 1 To 100
		/// 		' Make a portion of the work.
		/// 		System.Threading.Thread.Sleep(10)
		///
		/// 		' Process events which were raised during execution of the work above.
		/// 		mailer.Wait(0)
		/// 	Next
		///
		/// 	' End the POP-before-SMTP operation. If it's in progress at the moment 
		/// 	' this method starts, it will wait until it's done first.
		/// 	mailer.EndAuthPopBeforeSmtp()
		///
		/// 	' Connect to SMTP server and say Hello.
		/// 	mailer.Connect()
		/// 	mailer.Hello()
		///
		/// 	' Can send mail here or do whatever needed.
		/// 	' ...
		///
		/// 	' Close the connection.
		/// 	mailer.Disconnect()
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06000ACF RID: 2767 RVA: 0x0002FCD3 File Offset: 0x0002ECD3
		[Obsolete("This method is obsolete in .NET 4.5+. Use AuthPopBeforeSmtpAsync instead.")]
		public IAsyncResult BeginAuthPopBeforeSmtp(string pop3ServerName, int pop3ServerPort, string pop3AccountName, string pop3Password, AsyncCallback callback, object state)
		{
			return this.ad.a(pop3ServerName, pop3ServerPort, pop3AccountName, pop3Password, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for POP-before-SMTP authentication on a mail server.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.BeginAuthPopBeforeSmtp(System.String,System.Int32,System.String,System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000AD0 RID: 2768 RVA: 0x0002FCE9 File Offset: 0x0002ECE9
		public bool EndAuthPopBeforeSmtp()
		{
			return this.ad.at();
		}

		/// <summary>
		/// Connects to an SMTP server.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.Hello" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>If <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection contains only one <see cref="T:MailBee.SmtpMail.SmtpServer" />
		/// instance, the component will attempt to connect to the server denoted by this <see cref="T:MailBee.SmtpMail.SmtpServer" />
		/// instance only.</para>
		/// <para>If <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection contains multiple <see cref="T:MailBee.SmtpMail.SmtpServer" />
		/// instances, the component will first attempt to connect to the first instance
		/// (<c>SmtpServers[0]</c>), then, if it fails, to the second, etc. Since <see cref="T:MailBee.SmtpMail.SmtpServer" />
		/// objects are sorted accordingly their priority values (<see cref="P:MailBee.SmtpMail.SmtpServer.Priority" />,
		/// high-priority servers will be tried first. This gives the developer ability to
		/// implement reliable mail sending mechanism with support of backup servers which should
		/// be used when primary servers fail.</para>
		/// <para>If the connection has already been made in the past, and that connection failed
		/// for the first server in the collection (<c>SmtpServers[0]</c>) but then succeeded for the second server (<c>SmtpServers[1]</c>)
		/// so that the current position in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection advanced by 1,
		/// the component will now try to connect to the second server first. Thus, the
		/// component remembers which server in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection is up and running,
		/// so that subsequent connection attempts could try this server first. If now this server fails, the next
		/// server in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection is tried, etc. If the last server in the collection
		/// fails too, the component starts back from the beginning of the collection and tries the servers
		/// which have not yet been tried during the last connection attempt. Then, if they all failed too
		/// and the component reaches the same server it already tried during the current connection
		/// attempt (in our example, it's the second server in the collection), the component will
		/// report an error.</para>
		/// <para>The developer can use <see cref="M:MailBee.SmtpMail.Smtp.GetCurrentSmtpServerIndex" /> method to learn
		/// the position (in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection) of the server to which the component
		/// tried to connect last time (regardless whether that connection attempt succeeded or not).</para>
		/// <note>By default, MailBee can autodetect if the mail server you're connecting to requires SSL connection (this works for
		/// well-known mail services like gmail.com or live.com). To disable SSL mode and port autodetection,
		/// set <see cref="P:MailBee.Global.AutodetectPortAndSslMode" /> to <b>false</b>.</note>
		/// </remarks>
		/// <example>This sample attempts to connect to the primary SMTP server, but will automatically
		/// switch to the backup server if the primary server is down. If the connection is established,
		/// the name of the server the component connected to is printed into console.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// // Add high-piority (0) main server and lower-priority (1) backup server.
		/// mailer.SmtpServers.Add("main.server.com", 25, 0);
		/// mailer.SmtpServers.Add("backup.server.com", 25, 1);
		///
		/// // Attempt to connect.
		/// mailer.Connect();
		///
		/// // Display the host name of the server the connected was established with.
		/// Console.WriteLine(mailer.SmtpServers[mailer.GetCurrentSmtpServerIndex()].Name);
		///
		/// mailer.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer = New Smtp
		///
		/// ' Add high-piority (0) main server and lower-priority (1) backup server.
		/// mailer.SmtpServers.Add("main.server.com", 25, 0)
		/// mailer.SmtpServers.Add("backup.server.com", 25, 1)
		///
		/// ' Attempt to connect.
		/// mailer.Connect()
		///
		/// ' Display the host name of the server the connected was established with.
		/// Console.WriteLine(mailer.SmtpServers(mailer.GetCurrentSmtpServerIndex()).Name)
		///
		/// mailer.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000AD1 RID: 2769 RVA: 0x0002FCF6 File Offset: 0x0002ECF6
		public bool Connect()
		{
			return this.ad.a(true);
		}

		/// <summary>
		/// Begins an asynchronous request for connecting to an SMTP server.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.Connect" />
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous POP-before-SMTP authentication.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.SmtpMail.Smtp.Connect" />.</remarks>
		/// <example>This console sample connects to the SMTP server asynchronously and handles
		/// <see cref="E:MailBee.SmtpMail.Smtp.Connected" /> event. No callback function is used.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// "Connected" event handler.
		/// 	private static void OnConnected(object sender, ConnectedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Successfully connected to the server.");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		mailer.SmtpServers.Add("smtp.somehost.com");
		///
		/// 		// Subscribe to the Connected event.
		/// 		mailer.Connected += new ConnectedEventHandler(OnConnected);
		///
		/// 		// Initiate an asynchronous connection.
		/// 		mailer.BeginConnect(null, null);
		///
		/// 		// Simulate some lengthy work here. At the same time, 
		/// 		// the connection with the server is established on another thread.
		/// 		System.Threading.Thread.Sleep(3000);
		///
		/// 		// End the connection request.
		/// 		mailer.EndConnect();
		///
		/// 		mailer.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' "Connected" event handler.
		/// 	Private Shared Sub OnConnected(ByVal sender As Object, ByVal e As ConnectedEventArgs)
		/// 		Console.WriteLine("Successfully connected to the server.")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		mailer.SmtpServers.Add("smtp.somehost.com")
		///
		/// 		' Subscribe to the Connected event.
		/// 		AddHandler mailer.Connected, AddressOf OnConnected
		///
		/// 		' Initiate an asynchronous connection.
		/// 		mailer.BeginConnect(Nothing, Nothing)
		///
		/// 		' Simulate some lengthy work here. At the same time,
		/// 		' the connection with the server is established on another thread.
		/// 		System.Threading.Thread.Sleep(3000)
		///
		/// 		' End the connection request.
		/// 		mailer.EndConnect()
		///
		/// 		mailer.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000AD2 RID: 2770 RVA: 0x0002FD04 File Offset: 0x0002ED04
		[Obsolete("This method is obsolete in .NET 4.5+. Use ConnectAsync instead.")]
		public IAsyncResult BeginConnect(AsyncCallback callback, object state)
		{
			return this.ad.a(callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for connecting to the SMTP server.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.BeginConnect(System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000AD3 RID: 2771 RVA: 0x0002FD13 File Offset: 0x0002ED13
		public bool EndConnect()
		{
			return this.ad.u();
		}

		/// <summary>
		/// Sends initial greeting to the SMTP server.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.GetExtensions" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>Sends EHLO or HELO command to the server. This command must be issued immediately
		/// after the connection was established.</para>
		/// <para>EHLO/HELO command has a parameter which should the domain name of the host which
		/// will send mail. By default, MailBee uses either the IPv4 address of the current machine or the local host name if IPv4 address
		/// is not available. Usually, this behavior does not need to be changed. However, if the application
		/// logic requires the default behavior to be overridden, the developer can force any arbitrary string
		/// to be used as a parameter of HELO/EHLO command by setting <see cref="P:MailBee.SmtpMail.SmtpServer.HelloDomain" />
		/// property of the server which is already in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection, or
		/// by using <see cref="M:MailBee.SmtpMail.SmtpServerCollection.Add(MailBee.SmtpMail.SmtpServer)" /> method to add new server into the collection.
		/// </para>
		/// <para>By default, the component sends EHLO command, which is an extended version of HELO
		/// command. An ESMTP-enabled server returns the list of server capabilities in reply
		/// to EHLO command. However, if the server does not support any ESMTP extensions,
		/// it will return an error. In this case, the component will try HELO command. However,
		/// the list of the server capabilities will not be available, and <see cref="M:MailBee.SmtpMail.Smtp.GetExtensions" />
		/// will return a null reference (<b>Nothing</b> in Visual Basic).</para>
		/// <para>If the application knows the server it uses does not support ESMTP, it can disable EHLO
		/// (so that HELO will be used) by setting <see cref="P:MailBee.SmtpMail.SmtpServer.SmtpOptions" /> to
		/// <see cref="F:MailBee.SmtpMail.ExtendedSmtpOptions.ClassicSmtpMode" />.</para>
		/// </remarks>
		/// <example>This sample connects to the SMTP server, sends greeting, and prints the response
		/// received form the server into console.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		/// mailer.SmtpServers.Add("smtp.domain.com");
		/// mailer.Connect();
		/// mailer.Hello();
		/// Console.WriteLine(mailer.GetServerResponse());
		/// mailer.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		/// mailer.SmtpServers.Add("smtp.domain.com")
		/// mailer.Connect()
		/// mailer.Hello()
		/// Console.WriteLine(mailer.GetServerResponse())
		/// mailer.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000AD4 RID: 2772 RVA: 0x0002FD20 File Offset: 0x0002ED20
		public bool Hello()
		{
			return this.ad.f(true);
		}

		/// <summary>
		/// Begins an asynchronous request for sending initial greeting to the SMTP server.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.Hello" />
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous greeting.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.SmtpMail.Smtp.Hello" />.</remarks>
		/// <example>This console sample connects to the SMTP server, sends greeting asynchronously, and handles
		/// <see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" /> event to trap the warning telling that EHLO is not supported,
		/// and HELO will be tried (this warning event will be raised only if the server
		/// is not ESMTP enabled). No callback function is used.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// ErrorOccurred event handler.
		/// 	private static void OnErrorOccurred(object sender, ErrorEventArgs e)
		/// 	{
		/// 		if (e.Reason is MailBeeSmtpOptionalCommandNotSupportedException)
		/// 		{
		/// 			Console.WriteLine(e.Reason.Message); // EHLO not supported.
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		mailer.SmtpServers.Add("mail.domain.com");
		///
		/// 		mailer.Connect();
		///
		/// 		// Subscribe to the ErrorOccurred event. We subcribe only for the time 
		/// 		// of Hello() method execution to make sure the trapped warnings do not 
		/// 		// relate to execution of any other methods.
		/// 		mailer.ErrorOccurred += new ErrorEventHandler(OnErrorOccurred);
		///
		/// 		// Initiate an asynchronous greeting.
		/// 		mailer.BeginHello(null, null);
		///
		/// 		// Simulate some lengthy work here. At the same time, 
		/// 		// the greeting is performed on another thread.
		/// 		System.Threading.Thread.Sleep(1000);
		///
		/// 		// End the connection request.
		/// 		mailer.EndHello();
		///
		/// 		mailer.ErrorOccurred -= new ErrorEventHandler(OnErrorOccurred);
		///
		/// 		mailer.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' ErrorOccurred event handler.
		/// 	Private Shared Sub OnErrorOccurred(ByVal sender As Object, ByVal e As ErrorEventArgs)
		/// 		If (TypeOf e.Reason Is MailBeeSmtpOptionalCommandNotSupportedException) Then
		/// 			Console.WriteLine(e.Reason.Message)' EHLO not supported.
		/// 		End If
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		mailer.SmtpServers.Add("mail.domain.com")
		///
		/// 		mailer.Connect()
		///
		/// 		' Subscribe to the ErrorOccurred event. We subcribe only for the time 
		/// 		' of Hello() method execution to make sure the trapped warnings do not 
		/// 		' relate to execution of any other methods.
		/// 		AddHandler mailer.ErrorOccurred, AddressOf OnErrorOccurred
		///
		/// 		' Initiate an asynchronous greeting.
		/// 		mailer.BeginHello(Nothing, Nothing)
		///
		/// 		' Simulate some lengthy work here. At the same time, 
		/// 		' the greeting is performed on another thread.
		/// 		System.Threading.Thread.Sleep(1000)
		///
		/// 		' End the connection request.
		/// 		mailer.EndHello()
		///
		/// 		RemoveHandler mailer.ErrorOccurred, AddressOf OnErrorOccurred
		///
		/// 		mailer.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000AD5 RID: 2773 RVA: 0x0002FD2E File Offset: 0x0002ED2E
		[Obsolete("This method is obsolete in .NET 4.5+. Use HelloAsync instead.")]
		public IAsyncResult BeginHello(AsyncCallback callback, object state)
		{
			return this.ad.b(callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for sending a greeting to the SMTP server.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.BeginHello(System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000AD6 RID: 2774 RVA: 0x0002FD3D File Offset: 0x0002ED3D
		public bool EndHello()
		{
			return this.ad.aj();
		}

		/// <summary>
		/// Requests the mail server to start TLS/SSL negotiation and protect the connection with
		/// security layer.
		/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.SslMode" />
		/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.SslProtocol" />
		/// </summary>
		/// <returns><b>true</b> if TLS/SSL negotiation succeeded and the connection is now secured with TLS/SSL layer; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>
		/// The developer must call <see cref="M:MailBee.SmtpMail.Smtp.Hello" /> method prior to calling <see cref="M:MailBee.SmtpMail.Smtp.StartTls" />. Also,
		/// <see cref="M:MailBee.SmtpMail.Smtp.Hello" /> method must be called again after <see cref="M:MailBee.SmtpMail.Smtp.StartTls" /> since
		/// TLS/SSL negotiation resets the connection.
		/// </para>
		/// <para>
		/// As alternative to calling <see cref="M:MailBee.SmtpMail.Smtp.StartTls" /> method, the developer can ask MailBee to start
		/// TLS/SSL negotiation automatically by setting <see cref="P:MailBee.SmtpMail.SmtpServer.SslMode" /> property value to <see cref="F:MailBee.Security.SslStartupMode.OnConnect" />
		/// or <see cref="F:MailBee.Security.SslStartupMode.UseStartTls" />.
		/// </para>
		/// <para><see cref="P:MailBee.Global.AutodetectPortAndSslMode" /> property may cause MailBee to automatically enable TLS/SSL for some well-known hosts or ports
		/// even if <see cref="P:MailBee.SmtpMail.SmtpServer.SslMode" /> property of the current connection (specified by <see cref="T:MailBee.SmtpMail.SmtpServer" /> object) has its default value.</para>
		/// <note>Not all mail servers support TLS/SSL functionality.  Also, some servers support only newest TLS versions
		/// (see <see cref="P:MailBee.SmtpMail.SmtpServer.SslProtocol" /> topic for details).</note>
		/// </remarks>
		/// <example>
		/// This sample attempts to establish TLS/SSL connection with the SMTP server, logs in an account on this server and sends a mail message
		/// on success.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		/// mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret");
		/// mailer.Connect();
		/// mailer.Hello();
		/// if (!mailer.IsSslConnection)
		/// {
		/// 	mailer.StartTls();
		/// 	mailer.Hello();
		/// }
		/// mailer.Login();
		/// mailer.From.Email = "jdoe@domain.com";
		/// mailer.To.Add("kathy@company.com");
		/// mailer.Subject = "Report";
		/// mailer.BodyPlainText = "The report contents";
		/// mailer.Send();
		/// mailer.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		/// mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret")
		/// mailer.Connect()
		/// mailer.Hello()
		/// If Not imp.IsSslConnection Then
		/// 	mailer.StartTls()
		/// 	mailer.Hello()
		/// End If
		/// mailer.Login()
		/// mailer.From.Email = "jdoe@domain.com"
		/// mailer.To.Add("kathy@company.com")
		/// mailer.Subject = "Report"
		/// mailer.BodyPlainText = "The report contents"
		/// mailer.Send()
		/// mailer.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000AD7 RID: 2775 RVA: 0x0002FD4A File Offset: 0x0002ED4A
		public bool StartTls()
		{
			return this.ad.lr(true);
		}

		/// <summary>
		/// Begins an asynchronous request to start TLS/SSL negotiation with the server.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.StartTls" />
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous TLS/SSL negotiation.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.SmtpMail.Smtp.StartTls" />.</remarks>
		/// <example>
		/// Asynchronous TLS/SSL negotiation with the SMTP server in WinForms application. This sample
		/// also handles <see cref="E:MailBee.SmtpMail.Smtp.TlsStarted" /> event. <see cref="M:MailBee.SmtpMail.Smtp.Wait" /> method is used to wait
		/// for the asynchronous method completion, since .NET's standard
		/// <see cref="M:System.Threading.WaitHandle.WaitOne(System.Int32,System.Boolean)" /> cannot process events.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // Put the code below inside your class.
		///
		/// // TlsStarted event handler.
		/// private void OnTlsStarted(object sender, TlsStartedEventArgs e)
		/// {
		/// 	MessageBox.Show("TLS/SSL negotiation complete. Secure connection is ready.");
		/// }
		///
		/// // The actual code.
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	Smtp mailer = new Smtp();
		///
		/// 	// Let MailBee process events.
		/// 	mailer.RaiseEventsViaMessageLoop = false;
		///
		/// 	mailer.SmtpServers.Add("smtp.domain.com");
		///
		/// 	mailer.TlsStarted += new TlsStartedEventHandler(OnTlsStarted);
		///
		/// 	mailer.Connect();
		/// 	mailer.Hello();
		///
		/// 	// Initiate an asynchronous TLS/SSL negotiation.
		/// 	mailer.BeginStartTls(null, null);
		///
		/// 	// Simulate some lengthy work here...
		/// 	for (int i = 0; i &lt; 100; i++)
		/// 	{
		/// 		// Make a portion of the work.
		/// 		System.Threading.Thread.Sleep(10);
		///
		/// 		// Process events which were raised during execution of the work above.
		/// 		mailer.Wait(0);
		/// 	}
		///
		/// 	// If the connection was not established during execution of the lengthy 
		/// 	// work, wait until it's established.
		/// 	mailer.Wait();
		///
		/// 	// End the connection request.
		/// 	mailer.EndStartTls();
		///
		/// 	// The connection is now under TLS/SSL layer!
		///
		/// 	mailer.Hello();
		///
		/// 	// Disconnect from the server.
		/// 	mailer.Disconnect();
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' Put the code below inside your class.
		///
		/// ' TlsStarted event handler.
		/// Private Sub OnTlsStarted(ByVal sender As Object, ByVal e As TlsStartedEventArgs)
		/// 	MsgBox("TLS/SSL negotiation complete. Secure connection is ready.")
		/// End Sub
		///
		/// ' The actual code.
		/// Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	Dim mailer As New Smtp
		///
		/// 	' Let MailBee process events.
		/// 	mailer.RaiseEventsViaMessageLoop = False
		///
		/// 	mailer.SmtpServers.Add("smtp.domain.com")
		///
		/// 	AddHandler mailer.TlsStarted, AddressOf OnTlsStarted
		///
		/// 	mailer.Connect()
		/// 	mailer.Hello()
		///
		/// 	' Initiate an asynchronous TLS/SSL negotiation.
		/// 	mailer.BeginStartTls(Nothing, Nothing)
		///
		/// 	' Simulate some lengthy work here...
		/// 	Dim i As Integer
		/// 	For i = 1 To 100
		/// 		' Make a portion of the work.
		/// 		System.Threading.Thread.Sleep(10)
		///
		/// 		' Process events which were raised during execution of the work above.
		/// 		mailer.Wait(0)
		/// 	Next
		///
		/// 	' If the connection was not established during execution of the lengthy 
		/// 	' work, wait until it's established.
		/// 	mailer.Wait()
		///
		/// 	' End the connection request.
		/// 	mailer.EndStartTls()
		///
		/// 	' The connection is now under TLS/SSL layer!
		///
		/// 	mailer.Hello()
		///
		/// 	' Disconnect from the server.
		/// 	mailer.Disconnect()
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06000AD8 RID: 2776 RVA: 0x0002FD58 File Offset: 0x0002ED58
		[Obsolete("This method is obsolete in .NET 4.5+. Use StartTlsAsync instead.")]
		public IAsyncResult BeginStartTls(AsyncCallback callback, object state)
		{
			return this.ad.e(callback, state);
		}

		/// <summary>
		/// Ends a pending asynchronous TLS/SSL negotiation request.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.BeginStartTls(System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000AD9 RID: 2777 RVA: 0x0002FD67 File Offset: 0x0002ED67
		public bool EndStartTls()
		{
			return this.ad.a8();
		}

		/// <summary>
		/// Authenticates the user on the SMTP server if ESMTP authentication is enabled.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.AuthPopBeforeSmtp(System.String,System.Int32,System.String,System.String)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds, ESMTP authentication was disabled, or
		/// <see cref="P:MailBee.SmtpMail.SmtpServer.IgnoreLoginFailure" /> is <b>true</b>; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>By default, this method does nothing because authentication is optional in SMTP/ESMTP.</para>
		/// <para>If ESMTP auhtentication is enabled (<see cref="P:MailBee.SmtpMail.SmtpServer.AuthMethods" /> is not
		/// <see cref="F:MailBee.AuthenticationMethods.None" />), this method will attempt to authenticate
		/// on the SMTP server using the best (most secure) authentication method specified
		/// in <see cref="P:MailBee.SmtpMail.SmtpServer.AuthMethods" /> value and supported by the server.</para>
		/// <para>If the login attempt fails, it might still be possible to send mail (with
		/// some restrictions, such as sending to local recipients only). Due to this,
		/// MailBee makes it possible to ignore authentication errors if <see cref="P:MailBee.SmtpMail.SmtpServer.IgnoreLoginFailure" />
		/// is set to <b>true</b>. <see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" /> warning event, however, will still be issued
		/// to let the application know about the problem.</para>
		/// <note>Another alternative to <see cref="M:MailBee.SmtpMail.Smtp.Login" /> method is using POP-before-SMTP
		/// authentication. It can be used if the mail server does not support ESMTP authentication,
		/// but still requires users to authnticate themselves in order to send mail. See
		/// <see cref="M:MailBee.SmtpMail.Smtp.AuthPopBeforeSmtp(System.String,System.Int32,System.String,System.String)" /> method documentation for more information.</note>
		/// <para>For examples on using OAuth 2.0 authentication (XOAUTH2 in Gmail), see <see cref="T:MailBee.OAuth2" /> topic.</para>
		/// </remarks>
		/// <example>This sample connects to the SMTP server, sends greeting, and attempts to
		/// authenticate the user on the server. If the login fails, no exception is thrown
		/// (<see cref="P:MailBee.SmtpMail.SmtpServer.IgnoreLoginFailure" /> is set to <b>true</b>) but the application
		/// still gets notification about the login failure through handling <see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" /> event).
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// ErrorOccurred event handler.
		/// 	private static void OnErrorOccurred(object sender, ErrorEventArgs e)
		/// 	{
		/// 		if (e.Reason is IMailBeeLoginException)
		/// 		{
		/// 			Console.WriteLine(e.Reason.Message); // Login error.
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Specify SMTP server and authentication settings.
		/// 		// This constructor also sets server.AuthMethods = AuthenticationMethods.Auto
		/// 		SmtpServer server = new SmtpServer("smtp.somedomain.com", "jdoe", "badpassword");
		/// 		server.IgnoreLoginFailure = true;
		/// 		mailer.SmtpServers.Add(server);
		///
		/// 		// Subscribe to the ErrorOccurred event.
		/// 		mailer.ErrorOccurred += new ErrorEventHandler(OnErrorOccurred);
		///
		/// 		mailer.Connect();
		/// 		mailer.Hello();
		///
		/// 		// Authenticate the user "jdoe".
		/// 		mailer.Login();
		///
		/// 		mailer.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' ErrorOccurred event handler.
		/// 	Private Shared Sub OnErrorOccurred(ByVal sender As Object, ByVal e As ErrorEventArgs)
		/// 		If (TypeOf e.Reason Is IMailBeeLoginException) Then
		/// 			Console.WriteLine(e.Reason.Message) ' Login error.
		/// 		End If
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main()
		/// 		Dim mailer As New Smtp
		///
		/// 		' Specify SMTP server and authentication settings.
		/// 		' This constructor also sets server.AuthMethods = AuthenticationMethods.Auto
		/// 		Dim server As New SmtpServer("smtp.somedomain.com", "jdoe", "badpassword")
		/// 		server.IgnoreLoginFailure = True
		/// 		mailer.SmtpServers.Add(server)
		///
		/// 		' Subscribe to the ErrorOccurred event.
		/// 		AddHandler mailer.ErrorOccurred, AddressOf OnErrorOccurred
		///
		/// 		mailer.Connect()
		/// 		mailer.Hello()
		///
		/// 		' Authenticate the user "jdoe".
		/// 		mailer.Login()
		///
		/// 		mailer.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000ADA RID: 2778 RVA: 0x0002FD74 File Offset: 0x0002ED74
		public bool Login()
		{
			return this.ad.c(true);
		}

		/// <summary>
		/// Begins an asynchronous request for authenticating the user on the SMTP server.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.Login" />
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous authentication.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.SmtpMail.Smtp.Login" />.</remarks>
		/// <example>This WinForms sample demonstrates using asynchronous authentication in conjunction
		/// with a callback function.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // Put the code below inside your class.
		///
		/// // Login callback function.
		/// private void LoginCallback(IAsyncResult result)
		/// {
		/// 	Smtp mailer = (Smtp)result.AsyncState;
		///
		/// 	mailer.EndLogin();
		/// 	MessageBox.Show("Authentication succeeded");
		///
		/// 	// Close the connection.
		/// 	mailer.Disconnect();
		/// }
		///
		/// // The actual code.
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	Smtp mailer = new Smtp();
		///
		/// 	mailer.SmtpServers.Add("smtp.somehost.com", "jdoe", "secret");
		///
		/// 	// Connect to SMTP server and say Hello.
		/// 	mailer.Connect();
		/// 	mailer.Hello();
		///
		/// 	// Initiate an asynchronous authentication attempt.
		/// 	mailer.BeginLogin(new AsyncCallback(LoginCallback), mailer);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' Put the code below inside your class.
		///
		/// ' Login callback function.
		/// Private Sub LoginCallback(ByVal result As IAsyncResult)
		/// 	Dim mailer As Smtp = result.AsyncState
		///
		/// 	mailer.EndLogin()
		/// 	MsgBox("Authentication succeeded")
		///
		/// 	' Close the connection.
		/// 	mailer.Disconnect()
		/// End Sub
		///
		/// ' The actual code.
		/// Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	Dim mailer As New Smtp
		///
		/// 	mailer.SmtpServers.Add("smtp.somehost.com", "jdoe", "secret")
		///
		/// 	' Connect to SMTP server and say Hello.
		/// 	mailer.Connect()
		/// 	mailer.Hello()
		///
		/// 	' Initiate an asynchronous authentication attempt.
		/// 	mailer.BeginLogin(New AsyncCallback(AddressOf LoginCallback), mailer)
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06000ADB RID: 2779 RVA: 0x0002FD82 File Offset: 0x0002ED82
		[Obsolete("This method is obsolete in .NET 4.5+. Use LoginAsync instead.")]
		public IAsyncResult BeginLogin(AsyncCallback callback, object state)
		{
			return this.ad.c(callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for authenticating the user on the SMTP server.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.BeginLogin(System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000ADC RID: 2780 RVA: 0x0002FD91 File Offset: 0x0002ED91
		public bool EndLogin()
		{
			return this.ad.ac();
		}

		/// <summary>
		/// Sends user-defined command to the server and receives the server response to this command.
		/// </summary>
		/// <param name="commandString">User-defined command text (including line terminator).</param>
		/// <returns><b>true</b> if the command was executed successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>The developer can use <see cref="M:MailBee.SmtpMail.Smtp.GetServerResponse" /> method to obtain the response
		/// data returned by the server.</remarks>
		/// <example>This sample connects to the SMTP server, issues HELP command, and displays
		/// the server response to this command. If HELP command is not supported by the server,
		/// MailBee will throw <see cref="T:MailBee.SmtpMail.MailBeeSmtpNegativeResponseException" />. It's caught in
		/// the sample code, and the proper error message is displayed.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		/// mailer.SmtpServers.Add("smtp.host.com");
		/// mailer.Connect();
		/// try
		/// {
		/// 	// Send HELP command.
		/// 	mailer.ExecuteCustomCommand("HELP\r\n");
		/// 	Console.WriteLine(mailer.GetServerResponse());
		/// }
		/// catch (MailBeeSmtpNegativeResponseException e)
		/// {
		/// 	// The given SMTP server does not support HELP command.
		/// 	Console.WriteLine(e.Message);
		/// 	Console.WriteLine("Server response is: " + mailer.GetServerResponse());
		/// }
		/// mailer.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		/// mailer.SmtpServers.Add("smtp.host.com")
		/// mailer.Connect()
		/// Try
		/// 	' Send HELP command.
		/// 	mailer.ExecuteCustomCommand("HELP\r\n")
		/// 	Console.WriteLine(mailer.GetServerResponse())
		/// Catch e As MailBeeSmtpNegativeResponseException
		/// 	' The given SMTP server does not support HELP command.
		/// 	Console.WriteLine(e.Message)
		/// 	Console.WriteLine("Server response is: " &amp; mailer.GetServerResponse())
		/// End Try
		/// mailer.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000ADD RID: 2781 RVA: 0x0002FD9E File Offset: 0x0002ED9E
		public bool ExecuteCustomCommand(string commandString)
		{
			return this.ad.c(true, commandString);
		}

		/// <summary>
		/// Begins an asynchronous request for sending the specified user-defined command to the server and getting the response.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.ExecuteCustomCommand(System.String)" />
		/// </summary>
		/// <param name="commandString">User-defined command text (including line terminator).</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous user-defined command execution.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.SmtpMail.Smtp.ExecuteCustomCommand(System.String)" />.</remarks>
		/// <example>This WinForms samples verifies e-mail address syntax by sending VRFY command to the SMTP server
		/// (the SMTP server must support VRFY command). The sample gets notified of VRFY command completion
		/// by using a callback function.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // Put the code below inside your class.
		///
		/// // ExecuteCustomCommand callback function.
		/// private void ExecuteCustomCommandCallback(IAsyncResult result)
		/// {
		/// 	Smtp mailer = (Smtp)result.AsyncState;
		///
		/// 	try
		/// 	{
		/// 		// If this method does not throw exception, VRFY command 
		/// 		// is supported, and the e-mail address validation passed.
		/// 		// It's up to the server to decide whether to validate just 
		/// 		// syntax or check if such e-mail address really exists.
		/// 		mailer.EndExecuteCustomCommand();
		/// 		MessageBox.Show("The e-mail address is correct");
		/// 	}
		/// 	catch (MailBeeSmtpNegativeResponseException e)
		/// 	{
		/// 		MessageBox.Show(e.ResponseString);
		/// 	}
		///
		/// 	// Close the connection.
		/// 	mailer.Disconnect();
		/// }
		///
		/// // The actual code.
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	Smtp mailer = new Smtp();
		///
		/// 	mailer.SmtpServers.Add("mail.host.com");
		///
		/// 	// Connect to SMTP server and say Hello.
		/// 	mailer.Connect();
		/// 	mailer.Hello();
		///
		/// 	// Initiate an asynchronous e-mail address verification attempt.
		/// 	mailer.BeginExecuteCustomCommand("VRFY user@domain.com\r\n",
		/// 		new AsyncCallback(ExecuteCustomCommandCallback), mailer);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' Put the code below inside your class.
		///
		/// ' ExecuteCustomCommand callback function.
		/// Private Sub ExecuteCustomCommandCallback(ByVal result As IAsyncResult)
		/// 	Dim mailer As Smtp = result.AsyncState
		///
		/// 	Try
		/// 		' If this method does not throw exception, VRFY command 
		/// 		' is supported, and the e-mail address validation passed.
		/// 		' It's up to the server to decide whether to validate just 
		/// 		' syntax or check if such e-mail address really exists.
		/// 		mailer.EndExecuteCustomCommand()
		/// 		MsgBox("The e-mail address is correct")
		/// 	Catch e As MailBeeSmtpNegativeResponseException
		/// 		MsgBox.Show(e.ResponseString)
		/// 	End Try
		///
		/// 	' Close the connection.
		/// 	mailer.Disconnect()
		/// End Sub
		///
		/// ' The actual code.
		/// Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	Dim mailer As New Smtp
		///
		/// 	mailer.SmtpServers.Add("mail.host.com")
		///
		/// 	' Connect to SMTP server and say Hello.
		/// 	mailer.Connect()
		/// 	mailer.Hello()
		///
		/// 	' Initiate an asynchronous e-mail address verification attempt.
		/// 	mailer.BeginExecuteCustomCommand("VRFY user@domain.com\r\n", _
		/// 		New AsyncCallback(AddressOf ExecuteCustomCommandCallback), mailer)
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06000ADE RID: 2782 RVA: 0x0002FDAD File Offset: 0x0002EDAD
		[Obsolete("This method is obsolete in .NET 4.5+. Use ExecuteCustomCommandAsync instead.")]
		public IAsyncResult BeginExecuteCustomCommand(string commandString, AsyncCallback callback, object state)
		{
			return this.ad.a(commandString, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for sending user-defined command to the server.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.BeginExecuteCustomCommand(System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000ADF RID: 2783 RVA: 0x0002FDBD File Offset: 0x0002EDBD
		public bool EndExecuteCustomCommand()
		{
			return this.ad.ap();
		}

		/// <summary>
		/// Gets the object to be used for synchronized access to the jobs collections.
		/// </summary>
		/// <value>A reference to the object to be used for synchronized access to <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" />, and <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collections.</value>
		/// <remarks>
		/// <para>Synchronization of the access to the jobs collections is required if the jobs
		/// are currently being processed and the application wishes to modify or enumerate any of the jobs collections on another thread
		/// using corresponding methods of <see cref="T:MailBee.SmtpMail.SendMailJobCollection" /> class. Synchronization is NOT
		/// required in single-thread mode (<see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> is 1 and no asynchronous methods used) or if the component has already finished processing jobs
		/// (<see cref="P:MailBee.SmtpMail.Smtp.IsBusy" /> is <b>false</b>). Synchronization, however, may be required even if <see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> is 1 but
		/// the application uses worker threads or runs jobs in asynchronous mode (with <see cref="M:MailBee.SmtpMail.Smtp.BeginSendJobs(System.AsyncCallback,System.Object)" /> method).</para>
		/// <note><see cref="T:MailBee.SmtpMail.Smtp" /> class methods which can modify jobs collections
		/// (<see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection)" />, <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" />, <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" />, etc) take care of synchronization
		/// automatically. The developer may need to use <see cref="P:MailBee.SmtpMail.Smtp.JobsSyncRoot" /> only when accessing
		/// job collections directly.</note>
		/// </remarks>
		/// <example>This code snippet enumerates <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collection in a thread-safe way.
		/// This makes it possible to safely call this code even if <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collection is modified
		/// by working threads of MailBee at the same moment. It's assumed <c>mailer</c> is an <see cref="T:MailBee.SmtpMail.Smtp" /> instance.
		/// <code lang="C#">
		/// lock (mailer.JobsSyncRoot)
		/// {
		/// 	foreach (SendMailJob job in mailer.JobsFailed)
		/// 	{
		/// 		Console.WriteLine(job.Tag);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// SyncLock mailer.JobsSyncRoot
		/// 	For Each job As SendMailJob In mailer.JobsFailed
		/// 		Console.WriteLine(job.Tag)
		/// 	Next
		/// End SyncLock
		/// </code>
		/// </example>
		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x0002FDCA File Offset: 0x0002EDCA
		public object JobsSyncRoot
		{
			get
			{
				return this.ad.q();
			}
		}

		/// <summary>
		/// Gets the list of send-mail (sending a single message or mail-merge) tasks ready for processing.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SendJobs" />
		/// </summary>
		/// <value>The list of single-message or mail-merge jobs ready for processing.</value>
		/// <remarks>
		/// <para><see cref="P:MailBee.SmtpMail.Smtp.JobsPending" /> queue consists of items which are either jobs to process a single or multiple e-mails.</para>
		/// <para>A single e-mail job can either be a task to process a completed e-mail
		/// supplied by the application or an index in a data table row and an e-mail template with
		/// which to merge this data row.</para>
		/// <para>A multiple e-mails job is a task to perform mail merge over multiple data table rows
		/// with an e-mail template. Such job will be split into multiple smaller jobs (one per data row)
		/// during processing.</para>
		/// <para>Once <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" /> queue has been populated (with <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection)" /> method and its overloads),
		/// the developer can start processing jobs. To send the resulting e-mails out,
		/// call <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> method. To make the resulting e-mails be submitted
		/// to MailBee.NET Queue or IIS SMTP pickup folder, use <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> method.</para>
		/// <para>Once jobs processing has been started, jobs which involve processing a single e-mail (single-message jobs) are taken from <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" />
		/// one by one and moved into <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> collection. If the particular job involves processing multiple e-mails (multi-job),
		/// MailBee "extracts" a new job from the multi-job and places the newly created job into
		/// <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> collection. The multi-job remains in <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" /> collection but the data
		/// row index assigned to the newly created job is removed from the internal pending data rows list of the multi-job.
		/// This process repeats itself until only a single data row index is left in the multi-job, and this makes it a single-message job.
		/// Finally, it will be moved into <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> collection just like any other simple job.</para>
		/// <para>Once processing of a job is finished, it's moved from <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> into <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> or
		/// <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collections. Mail merge jobs which were split into simple jobs during processing are NOT assembled
		///  back into a single object. This allows the developer to analyze the mailing process results on per e-mail level.</para>
		/// <para>If some jobs failed during the processing and ended up in <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collection,
		/// they can be added back to <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" /> queue using <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> method.</para>
		/// </remarks>
		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x0002FDD7 File Offset: 0x0002EDD7
		public SendMailJobCollection JobsPending
		{
			get
			{
				return this.ad.ah();
			}
		}

		/// <summary>
		/// Gets the list of e-mail tasks being processed right now.
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.JobsPending" />
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.JobsFailed" />
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" />
		/// </summary>
		/// <value>The list of jobs currently being processed.</value>
		/// <remarks>
		/// <para>Jobs processing starts when the application calls such methods as <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" />,
		/// <see cref="M:MailBee.SmtpMail.Smtp.BeginSendJobs(System.AsyncCallback,System.Object)" />, <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />, or <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" />.</para>
		/// <para>Jobs are processed in the following order:
		/// <list type="bullet">
		/// <item><description>Jobs are taken one by one from <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" /> and placed into <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> collection (for mail-merge jobs,
		/// see details in <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" /> topic)</description></item>
		/// <item><description>During processing, jobs stay in <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /></description></item>
		/// <item><description>When a particular job has finished processing, it gets to <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> if processed
		/// successfully or into <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> if the e-mail message associated with this job was not sent (or not submitted to the pickup folder
		/// in the case of <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> method)
		/// </description></item>
		/// </list></para>
		/// <para>By default, multi-thread mode is off (<see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> is 1), so that only 1 job
		/// is processed per moment and number of items in <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> never exceeds 1.</para>
		/// <note>The application can monitor <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> collection only while any method which processes jobs is running.
		/// Once job processing finishes, <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> will always be empty.
		/// To monitor <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> and other job collections directly during job processing
		/// (i.e. not waiting until job processing completes), subscribe to <see cref="T:MailBee.SmtpMail.Smtp" /> class events, or
		/// start jobs processing with <see cref="M:MailBee.SmtpMail.Smtp.BeginSendJobs(System.AsyncCallback,System.Object)" /> method, or both. To synchronize access to these
		/// collections in multi-thread environment, use <see cref="P:MailBee.SmtpMail.Smtp.JobsSyncRoot" /> property.
		/// </note>
		/// </remarks>
		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x0002FDE4 File Offset: 0x0002EDE4
		public SendMailJobCollection JobsRunning
		{
			get
			{
				return this.ad.ax();
			}
		}

		/// <summary>
		/// Gets the list of e-mail tasks failed during processing.
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.JobsPending" />
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" />
		/// </summary>
		/// <value>The list of jobs failed during processing.</value>
		/// <remarks>
		/// <para>During jobs processing, the developer can examine this collection to early detect problems
		/// with sending e-mails (or submitting them into the pickup folder). Or, the developer can also examine
		/// this collection after the processing has been finished, to check the results of the mailing.</para>
		/// <para>To put failed jobs back into the task list for processing, the developer can use
		/// <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> method.</para>
		/// </remarks>
		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x0002FDF1 File Offset: 0x0002EDF1
		public SendMailJobCollection JobsFailed
		{
			get
			{
				return this.ad.ar();
			}
		}

		/// <summary>
		/// Gets the list of successfully processed e-mail tasks.
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.JobsPending" />
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.JobsFailed" />
		/// </summary>
		/// <value>The list of the jobs that were processed without any errors.</value>
		/// <remarks>
		/// The developer can use this property to determine which e-mails have been successfully sent or submitted to the pickup folder.
		/// </remarks>
		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x0002FDFE File Offset: 0x0002EDFE
		public SendMailJobCollection JobsSuccessful
		{
			get
			{
				return this.ad.s();
			}
		}

		/// <summary>
		/// Gets or sets the maximum number of threads MailBee may create during send mail
		/// operations.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />
		/// </summary>
		/// <value>An integer value specifying the maximum number of threads MailBee may create
		/// during send mail operations, or -1 which specifies the number of threads is not limited.
		/// The default value is 1 (i.e. multi-threading is off).</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><i>value</i> is zero.</exception>
		/// <remarks>Multi-threading may greatly increase performance of send bulk mail (mail merge) and
		/// direct send operations (sending directly to recipients' SMTP servers through MX lookup). For instance, if the message
		/// is addressed to 5 recipients on the different domains (and therefore 5 SMTP connections
		/// must be made), the component can submit the message to all 5 SMTP servers simultaneously.
		/// <note type="caution">Some methods and properties of <see cref="T:MailBee.SmtpMail.Smtp" /> component cannot be used in multi-thread mode.
		/// For instance, if there are 3 simultaneous SMTP connections opened, it's not possible to
		/// determine for which SMTP connection <see cref="M:MailBee.SmtpMail.Smtp.GetServerResponse" /> method should
		/// return the response. In multi-thread mode, the developer should use <see cref="T:MailBee.SmtpMail.Smtp" />
		/// class events in order to track progress of operations. In multi-thread mode, <see cref="P:MailBee.SmtpMail.Smtp.IsSmtpContext" />
		/// always returns <b>false</b>.</note>
		/// <para>The maximum number of threads MailBee can utilize is 60. Threads are taken from
		/// <see cref="T:System.Threading.ThreadPool" />. In .NET Core and UWP, Tasks are used instead.</para>
		/// <note>If logging SMTP session into a file is enabled (<see cref="P:MailBee.Logger.Enabled" />
		/// property of <see cref="P:MailBee.SmtpMail.Smtp.Log" /> object is <b>true</b>), it's recommended to
		/// include context information into the log when multi-thread mode is used. The
		/// developer can use <see cref="F:MailBee.LogFormatOptions.AddContextInfo" /> flag for this purpose. The sample code
		/// in the bottom of this page demonstrates how this option can be used.
		/// If context information was not added, the log file would be more difficult to read and analyze.</note>
		/// </remarks>
		/// <example>
		/// <para>This sample sends message using MX lookup (no SMTP relay server is used),
		/// spawning as many threads as required (<see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> is -1). The message contains the following recipients:
		/// <i>user1@domain-a.com, user2@domain-a.com, user1@domain-b.com, user1@domain-c.com</i>.
		/// Thus, the message must be sent to SMTP servers of 3 domains: <i>domain-a.com, domain-b.com, domain-c.com</i>
		/// Since the maximum number of threads is not limited, the component will create 3 threads
		/// in this case.</para>
		/// <para>The <see cref="E:MailBee.SmtpMail.Smtp.MessageSubmittedToServer" /> event is used to track submission
		/// of the message to each of 3 domains. If the message is successfully delivered to SMTP
		/// servers of all 3 domains, this event will occur 3 times total.</para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// MessageSubmittedToServer event handler.
		/// 	private static void OnMessageSubmittedToServer(
		/// 		object sender, SmtpMessageSubmittedToServerEventArgs e)
		/// 	{
		/// 		// Show all recipients which were accepted by SMTP server. This event 
		/// 		// is raised for every recipient domain which accepted at least one 
		/// 		// recipient. As for the current sample, this event will occur 3 times 
		/// 		// if each domain's SMTP server accepted at least one recipient.
		/// 		foreach (EmailAddress address in e.AcceptedRecipients)
		/// 		{
		/// 			Console.WriteLine("Message sent to " + address.Email);
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Enable logging of send mail session into a file.
		/// 		// Context information will be added into the log as well.
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// Get DNS servers for MX lookup from the config file 
		/// 		// or operating system settings.
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Set sender.
		/// 		mailer.From.AsString = "John Doe &lt;jdoe@domain.com&gt;";
		///
		/// 		// Set recipients (we specify multiple recipient domains 
		/// 		// to demonstrate effect of multi-threading).
		/// 		mailer.To.AsString = "C.J. Smith &lt;user1@domain-a.com&gt;, " +
		/// 			"\"Kathy Long\" &lt;user2@domain-a.com&gt;, " +
		/// 			"Bob &lt;user1@domain-b.com&gt;, user1@domain-c.com";
		///
		/// 		// Set message body and subject.
		/// 		mailer.Subject = "Annual report";
		/// 		mailer.BodyHtmlText = "&lt;html&gt;That's it.&lt;/html&gt;";
		///
		/// 		// Allow MailBee to create as many threads as required 
		/// 		// to send mail to all recipient domains simultaneously.
		/// 		mailer.MaxThreadCount = -1;
		///
		/// 		// Subscribe to the MessageSubmittedToServer event.
		/// 		mailer.MessageSubmittedToServer +=
		/// 			new SmtpMessageSubmittedToServerEventHandler(OnMessageSubmittedToServer);
		///
		/// 		// Send it!
		/// 		mailer.Send();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	' MessageSubmittedToServer event handler.
		/// 	Private Shared Sub OnMessageSubmittedToServer( _
		/// 		ByVal sender As Object, ByVal e As SmtpMessageSubmittedToServerEventArgs)
		/// 		' Show all recipients which were accepted by SMTP server. This event 
		/// 		' is raised for every recipient domain which accepted at least one 
		/// 		' recipient. As for the current sample, this event will occur 3 times 
		/// 		' if each domain's SMTP server accepted at least one recipient.
		/// 		For Each address As EmailAddress In e.AcceptedRecipients
		/// 			Console.WriteLine("Message sent to " &amp; address.Email)
		/// 		Next
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main()
		/// 		Dim mailer As New Smtp
		///
		/// 		' Enable logging of send mail session into a file.
		/// 		' Context information will be added into the log as well.
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' Get DNS servers for MX lookup from the config file 
		/// 		' or operating system settings.
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Set sender.
		/// 		mailer.From.AsString = "John Doe &lt;jdoe@domain.com&gt;"
		///
		/// 		' Set recipients (we specify multiple recipient domains 
		/// 		' to demonstrate effect of multi-threading).
		/// 		mailer.To.AsString = "C.J. Smith &lt;user1@domain-a.com&gt;, " &amp; _
		/// 			" ""Kathy Long"" &lt;user2@domain-a.com&gt;, " &amp; _
		/// 			"Bob &lt;user1@domain-b.com&gt;, user1@domain-c.com"
		///
		/// 		' Set message body and subject.
		/// 		mailer.Subject = "Annual report"
		/// 		mailer.BodyHtmlText = "&lt;html&gt;That's it.&lt;/html&gt;"
		///
		/// 		' Allow MailBee to create as many threads as required 
		/// 		' to send mail to all recipient domains simultaneously.
		/// 		mailer.MaxThreadCount = -1
		///
		/// 		' Subscribe to the MessageSubmittedToServer event.
		/// 		AddHandler mailer.MessageSubmittedToServer, AddressOf OnMessageSubmittedToServer
		///
		/// 		' Send it!
		/// 		mailer.Send()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x0002FE0B File Offset: 0x0002EE0B
		// (set) Token: 0x06000AE6 RID: 2790 RVA: 0x0002FE18 File Offset: 0x0002EE18
		public int MaxThreadCount
		{
			get
			{
				return this.ad.m();
			}
			set
			{
				this.ad.a(value);
			}
		}

		/// <summary>
		/// Gets or sets if (and how) the component should perform 8bit-to-7bit conversion of the message
		/// data if the given SMTP server does not support transmission of 8bit data but the message
		/// does contain such data.
		/// </summary>
		/// <value>A <see cref="T:MailBee.SmtpMail.Smtp8bitDataConversion" /> specifying how the component should perform
		/// 8bit-to-7bit conversion of the message data if the given SMTP server does not support
		/// transmitting 8bit data but the message does contain such data. The default value
		/// is <see cref="F:MailBee.SmtpMail.Smtp8bitDataConversion.DoNothing" /> (no 8bit-to-7bit conversion will be
		/// made).</value>
		/// <remarks>
		/// Nowadays, most SMTP servers do not expose problems with 8bit-to-7bit conversions, and there is
		/// no practical need to change the default value of this property.
		/// </remarks>
		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x0002FE26 File Offset: 0x0002EE26
		// (set) Token: 0x06000AE8 RID: 2792 RVA: 0x0002FE33 File Offset: 0x0002EE33
		public Smtp8bitDataConversion Conversion8BitTo7bit
		{
			get
			{
				return this.ad.ae();
			}
			set
			{
				this.ad.a(value);
			}
		}

		/// <summary>
		/// Provides access to properties which control when and how ESMTP Delivery Status Notification
		/// messages will be sent to the message sender.
		/// </summary>
		/// <value>The <see cref="T:MailBee.SmtpMail.DeliveryNotificationOptions" /> object containing properties
		/// and methods which allow the developer to specify ESMTP Delivery Status Notification (DSN)
		/// settings.</value>
		/// <remarks>DSN is a better alternative to <see cref="P:MailBee.Mime.MailMessage.ConfirmReceipt">MailMessage.ConfirmReceipt</see>
		/// since most mail servers support ESMTP DSN extension rather than Return-Receipt-To message header (which is set by
		/// <see cref="P:MailBee.Mime.MailMessage.ConfirmReceipt">MailMessage.ConfirmReceipt</see> property).</remarks>
		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x0002FE41 File Offset: 0x0002EE41
		public DeliveryNotificationOptions DeliveryNotification
		{
			get
			{
				return this.ad.o();
			}
		}

		/// <summary>
		/// Provides access to the default SMTP server settings to be used when connecting to
		/// SMTP servers discovered by MailBee via DNS MX lookup.
		/// </summary>
		/// <value>The <see cref="T:MailBee.SmtpMail.DirectSendServerConfig" /> object containing
		/// the default SMTP server settings to be used when connecting to
		/// SMTP servers discovered via DNS MX lookup (in direct send mode).</value>
		/// <remarks>This property allows the developer to specify SMTP settings for SMTP servers
		/// which are discovered by MailBee via DNS MX lookup in direct send mode (they are also called
		/// <i>SMTP MX</i> servers, as opposed to <i>SMTP relay</i> servers which reside in
		/// <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection).</remarks>
		/// <example>The statement below demonstrates now to increase SMTP connection
		/// timeout value. This is useful if some SMTP MX servers discovered during DNS MX lookup are
		/// so slow that they do not always respond during the default timeout interval (20 seconds).
		/// In this code, the timeout value is set to 60 seconds. It's assumed <c>mailer</c>
		/// is an instance of <see cref="T:MailBee.SmtpMail.Smtp" /> class.
		/// <code lang="C#">
		/// mailer.DirectSendDefaults.Timeout = 60000;
		/// </code>
		/// <code lang="VB">
		/// mailer.DirectSendDefaults.Timeout = 60000
		/// </code>
		/// </example>
		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000AEA RID: 2794 RVA: 0x0002FE4E File Offset: 0x0002EE4E
		public DirectSendServerConfig DirectSendDefaults
		{
			get
			{
				return this.ad.aa();
			}
		}

		/// <summary>
		/// Gets or sets the mail message which will be sent by the component on <see cref="M:MailBee.SmtpMail.Smtp.Send" />
		/// method call.
		/// </summary>
		/// <value>The <see cref="T:MailBee.Mime.MailMessage" /> object representing the mail message
		/// which will be sent by the component on <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method call.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><i>value</i> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>The developer can also use <see cref="P:MailBee.SmtpMail.Smtp.Message" /> property to access those methods
		/// and properties of the message to be sent which are not available in <see cref="T:MailBee.SmtpMail.Smtp" />
		/// class itself. For instance, <see cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" /> method
		/// is not available in <see cref="T:MailBee.SmtpMail.Smtp" /> class, and must be called as
		/// <c>Smtp.Message.LoadBodyText(parameters)</c>.</para>
		/// <para>Some most often used members of <see cref="T:MailBee.Mime.MailMessage" /> object are
		/// available through <see cref="T:MailBee.SmtpMail.Smtp" /> class members. For instance, the following
		/// notations are equivalent: <c>Smtp.Message.BodyHtmlText</c> and <c>Smtp.BodyHtmlText</c>.</para>
		/// </remarks>
		/// <example>This sample composes the message by downloading the message body from a web page,
		/// and sends the message to a relay SMTP server (direct send mode is not used).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// // Specify SMTP server to use. If your server does not require authentication, 
		/// // just remove last 2 parameters.
		/// mailer.SmtpServers.Add("smtp.domain.com", "jdoe", "secret");
		///
		/// // Compose the message.
		/// mailer.From.AsString = "John Doe &lt;jdoe@domain.com&gt;";
		/// mailer.To.AsString = "Support Team &lt;support@afterlogic.com&gt;";
		/// mailer.Subject = "Error on your homepage";
		///
		/// mailer.Message.LoadBodyText("http://www.afterlogic.com", MessageBodyType.Html);
		///
		/// // Send it.
		/// mailer.Send();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		///
		/// ' Specify SMTP server to use. If your server does not require authentication, 
		/// ' just remove last 2 parameters.
		/// mailer.SmtpServers.Add("smtp.domain.com", "jdoe", "secret")
		///
		/// ' Compose the message.
		/// mailer.From.AsString = "John Doe &lt;jdoe@domain.com&gt;"
		/// mailer.To.AsString = "Support Team &lt;support@afterlogic.com&gt;"
		/// mailer.Subject = "Error on your homepage"
		///
		/// mailer.Message.LoadBodyText("http://www.afterlogic.com", MessageBodyType.Html)
		///
		/// ' Send it.
		/// mailer.Send()
		/// </code>
		/// </example>
		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x0002FE5B File Offset: 0x0002EE5B
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x0002FE68 File Offset: 0x0002EE68
		public MailMessage Message
		{
			get
			{
				return this.ad.p();
			}
			set
			{
				this.ad.a(value);
			}
		}

		/// <summary>
		/// Returns the list of the recipients accepted by the SMTP server.
		/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.AllowRefusedRecipients" />
		/// </summary>
		/// <returns>In "send to relay SMTP server" mode, returns the list of all recipients
		/// accepted by the SMTP server; in direct send mode (performing DNS MX lookup and sending to SMTP MX servers),
		/// returns the list of all recipients who received the message.</returns>
		/// <remarks>This method is useful when refused recipients are allowed
		/// (<see cref="P:MailBee.SmtpMail.SmtpServer.AllowRefusedRecipients" /> is <b>true</b> or direct send mode is
		/// used).
		/// <note>Sucessful submitting the recipient to the server does not mean the server
		/// will really deliver the message to the recipient. It just means the server agreed to
		/// deliver the message, but it may fail to do so.</note>
		/// </remarks>
		// Token: 0x06000AED RID: 2797 RVA: 0x0002FE76 File Offset: 0x0002EE76
		public EmailAddressCollection GetAcceptedRecipients()
		{
			return this.ad.k();
		}

		/// <summary>
		/// Returns the list of the recipients rejected by the SMTP server.
		/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.AllowRefusedRecipients" />
		/// </summary>
		/// <returns>In "send to relay SMTP server" mode, returns the list of the recipients
		/// rejected by the SMTP server; in direct send mode (performing DNS MX lookup and sending to SMTP MX servers),
		/// returns the list of all recipients who did not receive the message.</returns>
		/// <remarks>If refused recipients were not allowed in send to relay SMTP server mode (<see cref="P:MailBee.SmtpMail.SmtpServer.AllowRefusedRecipients" /> is <b>false</b>),
		/// the component will throw an exception after the refused recipient was encountered. It means
		/// the recipients which reside in the recipients list beyond the position of the refused
		/// recipient will not appear in <see cref="M:MailBee.SmtpMail.Smtp.GetAcceptedRecipients" /> and
		/// <see cref="M:MailBee.SmtpMail.Smtp.GetRefusedRecipients" /> collections.</remarks>
		// Token: 0x06000AEE RID: 2798 RVA: 0x0002FE83 File Offset: 0x0002EE83
		public EmailAddressCollection GetRefusedRecipients()
		{
			return this.ad.w();
		}

		/// <summary>
		/// Returns an integer value containing the status code of the last SMTP operation.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.GetServerResponse" />
		/// </summary>
		/// <returns>3-digit integer value (such as <i>220</i>) containing the SMTP
		/// status code taken from the last received response from the server.</returns>
		/// <remarks>The developer can use this value for advanced use of <see cref="T:MailBee.SmtpMail.Smtp" />
		/// component (such as sophisticated error handling).</remarks>
		// Token: 0x06000AEF RID: 2799 RVA: 0x0002FE90 File Offset: 0x0002EE90
		public int GetServerResponseCode()
		{
			return this.ad.au();
		}

		/// <summary>
		/// Returns the maximum length of the message (in bytes) which is allowed by
		/// the SMTP server in order to accept the message from the client.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.GetExtensions" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.GetExtensionValue(System.String)" />
		/// </summary>
		/// <returns>If the server restricts the maximum message size and supports ESMTP SIZE extension,
		/// the return value is the maximum length of the message (in bytes) which is allowed by
		/// the SMTP server in order to accept the message from the client; otherwise, the return value is 0.</returns>
		/// <remarks>This property value is obtained from the server capabilities list
		/// which is received from the server during initial greeting (<see cref="M:MailBee.SmtpMail.Smtp.Hello" /> method).
		/// Thus, the application must be already connected to the server and <see cref="M:MailBee.SmtpMail.Smtp.Hello" />
		/// method already called in order to use <see cref="M:MailBee.SmtpMail.Smtp.GetMaxMessageSize" /> method. Even then,
		/// this method will still return zero if ESMTP SIZE extension is not supported by the server.</remarks>
		// Token: 0x06000AF0 RID: 2800 RVA: 0x0002FE9D File Offset: 0x0002EE9D
		public int GetMaxMessageSize()
		{
			return this.ad.t();
		}

		/// <summary>
		/// Gets the <see cref="T:MailBee.DnsMX.DnsServerCollection" /> object containing the list of DNS servers
		/// to be used for DNS MX lookup.
		/// <seealso cref="T:MailBee.DnsMX.DnsServer" />
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.SmtpServers" />
		/// </summary>
		/// <value>The <see cref="T:MailBee.DnsMX.DnsServerCollection" /> object containing the list of DNS servers
		/// to be used for DNS MX lookup in direct send mode (without dedicated SMTP relay server).</value>
		/// <remarks>
		/// <para>MailBee can auto-detect which DNS servers are available in the system. The developer
		/// can use <see cref="M:MailBee.DnsMX.DnsServerCollection.Autodetect" /> method to retrieve
		/// DNS settings from OS or from the config file.</para>
		/// <para>If <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection is non-empty and <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" />
		/// collection is empty, <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method will send messages in direct send mode.
		/// For each unique domain in the list of the message recipients domains (e.g.
		/// <i>host1, host2, host3</i> if the recipients are <i>joe@host3, kate@host1, bill@host2, tanya@host3, rob@host2</i>),
		/// the component makes a query to the DNS server to get the name of the SMTP server
		/// which accepts mail for the corresponding domain (for instance, <i>mx.host1, smtp.host2, mx-5.large-isp</i>
		/// for <i>host1, host2, host3</i>), and then sends mail directly to these servers.
		/// If more than one SMTP server accepts mail for the given domain, the highest-priority
		/// server will be tried first. If it fails, other servers will be tried accordingly their
		/// priorities.</para>
		/// <para>If multiple DNS servers specified, MailBee will distribute load between the available
		/// DNS servers to improve performance. However, if some servers have lower <see cref="P:MailBee.DnsMX.DnsServer.Priority" />
		/// than others, they will not be tried unless primary servers fail. This allows developers
		/// to implement high-performance and reliable send mail systems.</para>
		/// <para>If both <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> and <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collections are non-empty,
		/// MailBee compares priorities of the highest-priority DNS server and the highest-priority SMTP relay server.
		/// If top prority SMTP server has the same or higher priority than top priority DNS server,
		/// MailBee will try to send mail using SMTP relay server first. If it fails, DNS MX lookup
		/// (direct send) will be used. Thus, it's possible to easily combine both "direct send"
		/// and "send to relay SMTP server" methods to improve reliability of send mail operation
		/// even further.</para>
		/// <note>Higher priority value is actually lower integer value. I.e. 0 is top priority while
		/// 999 is the lowest priority.</note>
		/// <note type="caution">Direct send is often used by spammers. Thus, many mail services do not accept
		/// mail submissions from unknown hosts. It's recommended to perform direct sending from the domain
		/// which has at least one MX record assigned. In this case, the hosts with which the application
		/// is communicating will be able to verify the sender domain and accept the message submission request.</note>
		/// </remarks>
		/// <example>
		/// <para>This sample adds two primary and one backup DNS server into <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" />
		/// collection. The mail is then sent to 3 recipients.</para>
		/// <para>If the primary DNS servers are fine, they both will be used to discover
		/// SMTP servers accepting mail for the recipients domains. If primary servers fail
		/// for some reason, the backup server will be tried as well. SMTP relay server is not used.</para>
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// // Add primary servers (top priority). In this sample, they are in 
		/// // the same LAN or intranet where the computer running MailBee is located.
		/// mailer.DnsServers.Add("192.168.0.1", 0);
		/// mailer.DnsServers.Add("192.168.0.2", 0);
		///
		/// // Add backup server (low priority). The server from another sub-network 
		/// // (such as company ISP's DNS server) is used. Thus, even if LAN servers 
		/// // fail, DNS MX lookup will still work.
		/// mailer.DnsServers.Add("11.22.33.44", 10);
		///
		/// // Compose the message.
		/// mailer.From.AsString = "user@host.com";
		/// mailer.To.AsString = "abc@company.com, 123@anothercompany.com, xyz@website.com";
		/// mailer.Subject = "Test message";
		/// mailer.BodyPlainText = "The message text";
		///
		/// // Send it.
		/// mailer.Send();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		///
		/// ' Add primary servers (top priority). In this sample, they are in 
		/// ' the same LAN or intranet where the computer running MailBee is located.
		/// mailer.DnsServers.Add("192.168.0.1", 0)
		/// mailer.DnsServers.Add("192.168.0.2", 0)
		///
		/// ' Add backup server (low priority). The server from another sub-network 
		/// ' (such as company ISP's DNS server) is used. Thus, even if LAN servers 
		/// ' fail, DNS MX lookup will still work.
		/// mailer.DnsServers.Add("11.22.33.44", 10)
		///
		/// ' Compose the message.
		/// mailer.From.AsString = "user@host.com"
		/// mailer.To.AsString = "abc@company.com, 123@anothercompany.com, xyz@website.com"
		/// mailer.Subject = "Test message"
		/// mailer.BodyPlainText = "The message text"
		///
		/// ' Send it.
		/// mailer.Send()
		/// </code>
		/// </example>
		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x0002FEAA File Offset: 0x0002EEAA
		public DnsServerCollection DnsServers
		{
			get
			{
				return this.ad.aq();
			}
		}

		/// <summary>
		/// Gets the <see cref="T:MailBee.SmtpMail.SmtpServerCollection" /> object containing the list of SMTP relay servers
		/// to be used for sending mail.
		/// <seealso cref="T:MailBee.SmtpMail.SmtpServer" />
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.DnsServers" />
		/// </summary>
		/// <value>The <see cref="T:MailBee.SmtpMail.SmtpServerCollection" /> object containing the list of SMTP servers
		/// to be used for sending mail.</value>
		/// <remarks>
		/// <para>In order to send mail to an SMTP server, the developer must add it
		/// to <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection first.</para>
		/// <para><see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection can contain multiple servers, which allows the
		/// developer to implement reliable send mail solution. In this case, <see cref="T:MailBee.SmtpMail.SmtpServer" />
		/// having the highest priority (i.e. the lowest <see cref="P:MailBee.SmtpMail.SmtpServer.Priority" /> value)
		/// will be tried first. If it fails, other servers will be tried accordingly their priority values.</para>
		/// <para><see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection can be used in cooperation with <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" />
		/// collection. Depending which collection's top priority server has higher priority than
		/// another collection's top priority server, MailBee will either try to send to relay SMTP servers
		/// first and use direct send (through DNS MX lookup) if SMTP relay failed, or try to
		/// send in direct mode first, and use SMTP relay as a backup. This approach can be used
		/// if the application is mission-critical, and failures are not allowed.</para>
		/// </remarks>
		/// <example>This sample sends a mail message to an SMTP relay server. SMTP authentication
		/// is enabled, but <see cref="P:MailBee.SmtpMail.SmtpServer.IgnoreLoginFailure" /> is set to <b>true</b>
		/// to force MailBee to try to send even if authentication fails.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// // Specify SMTP server to use, and enable SMTP authentication.
		/// mailer.SmtpServers.Add("smtp.company.com", "john.doe@company.com", "secret");
		///
		/// // Tune some settings of the server just added.
		/// mailer.SmtpServers[0].IgnoreLoginFailure = true;
		///
		/// // Compose the message.
		/// mailer.Message.From.DisplayName = "John Doe";
		/// mailer.Message.From.Email = "john.doe@company.com";
		/// mailer.Message.To.Add("Bill Smith", "bill@i-am-bill-smith.com");
		/// mailer.Subject = "Your order";
		/// mailer.BodyPlainText = "Purchased item description";
		///
		/// // Send it.
		/// mailer.Send();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		///
		/// ' Specify SMTP server to use, and enable SMTP authentication.
		/// mailer.SmtpServers.Add("smtp.company.com", "john.doe@company.com", "secret")
		///
		/// ' Tune some settings of the server just added.
		/// mailer.SmtpServers(0).IgnoreLoginFailure = True
		///
		/// ' Compose the message.
		/// mailer.Message.From.DisplayName = "John Doe"
		/// mailer.Message.From.Email = "john.doe@company.com"
		/// mailer.Message.To.Add("Bill Smith", "bill@i-am-bill-smith.com")
		/// mailer.Subject = "Your order"
		/// mailer.BodyPlainText = "Purchased item description"
		///
		/// ' Send it.
		/// mailer.Send()
		/// </code>
		/// </example>
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x0002FEB7 File Offset: 0x0002EEB7
		public SmtpServerCollection SmtpServers
		{
			get
			{
				return this.ad.av();
			}
		}

		/// <summary>
		/// Returns <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection's index of the server to which
		/// the component is connected or will connect on the next connection attempt.
		/// </summary>
		/// <returns>If already connected to the SMTP relay server, the return value is the index
		/// of this server in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection; if not currently connected to
		/// the server, the return value is the index of the server to which the component will
		/// connect on the next connection attempt. The default value is 0.</returns>
		/// <remarks>This property is useful when <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection contains
		/// more than one SMTP relay server, and the application needs to know which one is used now or
		/// will be used when the time to connect to an SMTP server comes. If <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" />
		/// collection contains one or zero elements, this method will return 0.</remarks>
		// Token: 0x06000AF3 RID: 2803 RVA: 0x0002FEC4 File Offset: 0x0002EEC4
		public int GetCurrentSmtpServerIndex()
		{
			return this.ad.ag();
		}

		/// <summary>
		/// Resets all properties of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object to defaults. Delivery Status
		/// Notification settings (<see cref="P:MailBee.SmtpMail.Smtp.DeliveryNotification" /> object) are also reset.
		/// </summary>
		/// <remarks>This method can be used if multiple messages are sent using the same instance
		/// of <see cref="T:MailBee.SmtpMail.Smtp" /> component, and the developer needs to clear the message properties
		/// prior to composing next message in a series.</remarks>
		// Token: 0x06000AF4 RID: 2804 RVA: 0x0002FED1 File Offset: 0x0002EED1
		public void ResetMessage()
		{
			this.ad.al();
		}

		/// <summary>
		/// Relays (sends without any modifications) the mail message previously saved as an .EML file,
		/// to the specified recipients.
		/// </summary>
		/// <param name="filename">The path to the file containing the message source in .EML (RFC2822) format.</param>
		/// <param name="senderEmail">The e-mail address of the sender.</param>
		/// <param name="recipients">The list of the message recipients.</param>
		/// <returns><b>true</b> if relay succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method reads the message raw data from a file and then sends the message
		/// intact. Sender and recipients specified in the message itself (such as From: and To: fields)
		/// are ignored.</para>
		/// <para>To save a message into an .EML file, <see cref="M:MailBee.Mime.MailMessage.SaveMessage(System.String)" /> method of
		/// <see cref="T:MailBee.Mime.MailMessage" /> object can be used.</para>
		/// <note>If <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method was not called prior to <see cref="M:MailBee.SmtpMail.Smtp.RelayFromEmlFile(System.String,System.String,MailBee.Mime.EmailAddressCollection)" />,
		/// MailBee will call it automatically, or send the message in direct send mode (through DNS MX lookup)
		/// if no SMTP relay server is specified in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection or its <see cref="P:MailBee.SmtpMail.SmtpServer.Priority" />
		/// is lower than top priority of DNS servers available in <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection.
		/// </note>
		/// </remarks>
		/// <example>This sample relays the mail message from .EML file to the recipients, using
		/// the following configuration (which targets high reliability of send mail operation):
		/// <list type="number">
		/// <item><description>Attempt to send to SMTP relay server at <i>smtp1.domain.com</i> first</description></item>
		/// <item><description>If this fails, try to send to backup SMTP relay server at <i>smtp2.domain.com</i></description></item>
		/// <item><description>If this fails too, try direct send mode. To discover SMTP servers
		/// accepting mails for recipients domains (i.e. to perform DNS MX lookup),
		/// use DNS servers specified by the operating system</description></item>
		/// <item><description>If the DNS servers reported by OS are not available or down,
		/// use backup DNS server at <i>10.20.30.40</i></description></item>
		/// </list>
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// mailer.SmtpServers.Add("smtp1.domain.com", 25, 0);	// top priority.
		/// mailer.SmtpServers.Add("smtp2.domain.com", 25, 1);	// low priority.
		///
		/// // Auto-detect DNS servers from OS settings or config file.
		/// mailer.DnsServers.Autodetect();
		///
		/// // Add backup DNS server of low priority (priority of DNS servers 
		/// // registered in OS is usually in the range 0 to 10).
		/// mailer.DnsServers.Add("10.20.30.40", 100);
		///
		/// // Send the message from the file.
		/// mailer.RelayFromEmlFile(@"C:\Temp\message.eml", "from@domain.com",
		/// 	new EmailAddressCollection("to@company.com"));
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		///
		/// mailer.SmtpServers.Add("smtp1.domain.com", 25, 0)	' top priority.
		/// mailer.SmtpServers.Add("smtp2.domain.com", 25, 1)	' low priority.
		///
		/// ' Auto-detect DNS servers from OS settings or config file.
		/// mailer.DnsServers.Autodetect()
		///
		/// ' Add backup DNS server of low priority (priority of DNS servers 
		/// ' registered in OS is usually in the range 0 to 10).
		/// mailer.DnsServers.Add("10.20.30.40", 100)
		///
		/// ' Send the message from the file.
		/// mailer.RelayFromEmlFile("C:\Temp\message.eml", "from@domain.com", _
		/// 	New EmailAddressCollection("to@company.com"))
		/// </code>
		/// </example>
		// Token: 0x06000AF5 RID: 2805 RVA: 0x0002FEDE File Offset: 0x0002EEDE
		public bool RelayFromEmlFile(string filename, string senderEmail, EmailAddressCollection recipients)
		{
			return this.ad.a(true, filename, senderEmail, recipients);
		}

		/// <summary>
		/// Relays (sends without any modifications) the mail message previously saved as an .EML file,
		/// to the specified recipients.
		/// </summary>
		/// <param name="filename">The path to the file containing the message source in .EML (RFC2822) format.</param>
		/// <param name="senderEmail">The e-mail address of the sender.</param>
		/// <param name="recipientEmails">The comma-delimited list of the message recipients.</param>
		/// <returns><b>true</b> if relay succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method reads the message raw data from a file and then sends the message
		/// intact. Sender and recipients specified in the message itself (such as From: and To: fields)
		/// are ignored.</para>
		/// <para>To save a message into an .EML file, <see cref="M:MailBee.Mime.MailMessage.SaveMessage(System.String)" /> method of
		/// <see cref="T:MailBee.Mime.MailMessage" /> object can be used.</para>
		/// <note>If <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method was not called prior to <see cref="M:MailBee.SmtpMail.Smtp.RelayFromEmlFile(System.String,System.String,MailBee.Mime.EmailAddressCollection)" />,
		/// MailBee will call it automatically, or send the message in direct send mode (through DNS MX lookup)
		/// if no SMTP relay server is specified in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection or its <see cref="P:MailBee.SmtpMail.SmtpServer.Priority" />
		/// is lower than top priority of DNS servers available in <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection.
		/// </note>
		/// </remarks>
		/// <example>This sample relays the mail message from .EML file to 3 recipients by submitting
		/// the message to the SMTP relay server.
		/// <see cref="E:MailBee.SmtpMail.Smtp.MessageRecipientSubmitted" /> event is used to report which recipients have
		/// been accepted or refused. 
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// MessageRecipientSubmitted event handler.
		/// 	private static void OnMessageRecipientSubmitted(object sender,
		/// 		SmtpMessageRecipientSubmittedEventArgs e)
		/// 	{
		/// 		if (e.Result)
		/// 		{
		/// 			Console.WriteLine(e.RecipientEmail + " accepted by the server");
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine(e.RecipientEmail + " rejected by the server");
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Specify SMTP server to use, and enable SMTP authentication.
		/// 		SmtpServer server = new SmtpServer("smtp-relay.host.com", "jdoe", "secret");
		/// 		mailer.SmtpServers.Add(server);
		///
		/// 		// Subscribe to the MessageRecipientSubmitted event.
		/// 		mailer.MessageRecipientSubmitted +=
		/// 			new SmtpMessageRecipientSubmittedEventHandler(OnMessageRecipientSubmitted);
		///
		/// 		// Send the message from the file to 3 recipients.
		/// 		mailer.RelayFromEmlFile(@"C:\Temp\message.eml", "jdoe@host.com",
		/// 			"client@company.com, b.smith@domain1.com, j.smith@domain2.com");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	' MessageRecipientSubmitted event handler.
		/// 	Private Shared Sub OnMessageRecipientSubmitted(ByVal sender As Object, _
		/// 		ByVal e As SmtpMessageRecipientSubmittedEventArgs)
		/// 		If (e.Result) Then
		/// 			Console.WriteLine(e.RecipientEmail + " accepted by the server")
		/// 		Else
		/// 			Console.WriteLine(e.RecipientEmail + " rejected by the server")
		/// 		End If
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Specify SMTP server to use, and enable SMTP authentication.
		/// 		Dim server As New SmtpServer("smtp-relay.host.com", "jdoe", "secret")
		/// 		mailer.SmtpServers.Add(server)
		///
		/// 		' Subscribe to the MessageRecipientSubmitted event.
		/// 		AddHandler mailer.MessageRecipientSubmitted, AddressOf OnMessageRecipientSubmitted
		///
		/// 		' Send the message from the file to 3 recipients.
		/// 		mailer.RelayFromEmlFile("C:\Temp\message.eml", "jdoe@host.com", _
		/// 			"client@company.com, b.smith@domain1.com, j.smith@domain2.com")
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000AF6 RID: 2806 RVA: 0x0002FEEF File Offset: 0x0002EEEF
		public bool RelayFromEmlFile(string filename, string senderEmail, string recipientEmails)
		{
			return this.ad.a(true, filename, senderEmail, EmailAddressCollection.a(recipientEmails, null));
		}

		/// <summary>
		/// Begins an asynchronous request for relaying a mail message to recipients.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.RelayFromEmlFile(System.String,System.String,MailBee.Mime.EmailAddressCollection)" /> 
		/// </summary>
		/// <param name="filename">The path to the file containing the message source in .EML (RFC2822) format.</param>
		/// <param name="senderEmail">The e-mail address of the sender.</param>
		/// <param name="recipients">The list of the message recipients.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous relaying the message.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.SmtpMail.Smtp.RelayFromEmlFile(System.String,System.String,MailBee.Mime.EmailAddressCollection)" />.</remarks>
		/// <example>This console sample demonstrates asynchronous relaying the mail message using direct send
		/// approach (via DNS MX lookup). No callback function is used.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Get the list of DNS servers from OS settings or the config file.
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Initiate an asynchronous relay.
		/// 		mailer.BeginRelayFromEmlFile(@"C:\Temp\message.eml", "kathy@company.com",
		/// 			new EmailAddressCollection("mike@domain1.com, bob@domain2.com"), null, null);
		///
		/// 		// Simulate some lengthy work here. At the same time, 
		/// 		// the message is being sent to recipients domains on another thread.
		/// 		System.Threading.Thread.Sleep(3000);
		///
		/// 		// End the relay request. If send mail operation is still in progress, 
		/// 		// the method will wait until it's finished.
		/// 		mailer.EndRelayFromEmlFile();
		///
		/// 		// Print the outcome.
		/// 		Console.WriteLine("Successfully sent to: " + mailer.GetAcceptedRecipients().ToString());
		/// 		Console.WriteLine("Not sent to: " + mailer.GetRefusedRecipients().ToString());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Get the list of DNS servers from OS settings or the config file.
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Initiate an asynchronous relay.
		/// 		mailer.BeginRelayFromEmlFile("C:\Temp\message.eml", "kathy@company.com", _
		/// 			New EmailAddressCollection("mike@domain1.com, bob@domain2.com"), Nothing, Nothing)
		///
		/// 		' Simulate some lengthy work here. At the same time, 
		/// 		' the message is being sent to recipients domains on another thread.
		/// 		System.Threading.Thread.Sleep(3000)
		///
		/// 		' End the relay request. If send mail operation is still in progress, 
		/// 		' the method will wait until it's finished.
		/// 		mailer.EndRelayFromEmlFile()
		///
		/// 		' Print the outcome.
		/// 		Console.WriteLine("Successfully sent to: " &amp; mailer.GetAcceptedRecipients().ToString())
		/// 		Console.WriteLine("Not sent to: " &amp; mailer.GetRefusedRecipients().ToString())
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000AF7 RID: 2807 RVA: 0x0002FF06 File Offset: 0x0002EF06
		[Obsolete("This method is obsolete in .NET 4.5+. Use RelayFromEmlFileAsync instead.")]
		public IAsyncResult BeginRelayFromEmlFile(string filename, string senderEmail, EmailAddressCollection recipients, AsyncCallback callback, object state)
		{
			return this.ad.a(filename, senderEmail, recipients, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for relaying the message to the recipients.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.BeginRelayFromEmlFile(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000AF8 RID: 2808 RVA: 0x0002FF1A File Offset: 0x0002EF1A
		public bool EndRelayFromEmlFile()
		{
			return this.ad.ay();
		}

		/// <summary>
		/// Sends the mail message to the recipients specified in the message.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.Connect" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:System.PlatformNotSupportedException">In .NET Core, multi-threaded sending is supported with async methods only. Use <see cref="M:MailBee.SmtpMail.Smtp.SendAsync" /> instead.</exception>
		/// <remarks>
		/// <para><see cref="M:MailBee.SmtpMail.Smtp.QuickSend(MailBee.Mime.MailMessage)" /> method can be used to send a mail message with a single line of code.</para>
		/// <para><see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> or <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> methods perform sending of large volumes of e-mails including mail merge over database.</para>
		/// <para><see cref="P:MailBee.SmtpMail.Smtp.Message" /> property represents the mail message to be sent.</para>
		/// <para><see cref="P:MailBee.SmtpMail.Smtp.Log" /> object can be used to enable logging SMTP session into a file or memory buffer.</para>
		/// <para>Delivery status notifications can be enabled and configured by setting
		/// <see cref="P:MailBee.SmtpMail.Smtp.DeliveryNotification" /> properties.</para>
		/// <para><see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,MailBee.ImapMail.SystemMessageFlags)" /> method
		/// can be used to upload the sent message into IMAP4 folder such as "Sent items".</para>
		/// <para>To sign the outgoing e-mail with DomainKeys/DKIM signature, call <c>mailer.Message.DomainKeysSign</c> prior to calling <see cref="M:MailBee.SmtpMail.Smtp.Send" />
		/// (it's assumed <c>mailer</c> is <see cref="T:MailBee.SmtpMail.Smtp" /> instance).</para>
		/// <para>The operation progress can be monitored through subscribing to <see cref="T:MailBee.SmtpMail.Smtp" /> class
		/// events or by deriving a new class from <see cref="T:MailBee.SmtpMail.Smtp" /> and overriding <i>OnEventName</i>
		/// methods.</para>
		/// <para>If <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method was previously called and the connection with the
		/// SMTP relay server was established, <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method will send the message to this
		/// server.</para>
		/// <para>If <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method was not called, <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method will automatically
		/// connect to the server specified in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection, send the message,
		/// and then disconnect.</para>
		/// <para>If <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection contains more than one server, <see cref="M:MailBee.SmtpMail.Smtp.Connect" />
		/// method will try to send the message to the top priority server (see <see cref="P:MailBee.SmtpMail.SmtpServer.Priority" />).
		/// If it fails, other servers will be tried accordingly their priority values.</para>
		/// <para>If <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection is empty or the priority of the most preferred SMTP relay server
		/// in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection is less than than the priority of the most preferred DNS server
		/// in <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection, the message will be sent in direct send mode.
		/// In this mode, MailBee performs DNS MX lookup for all recipients domains to discover which hosts
		/// accept mail for these domains (such hosts are called <i>SMTP MX</i> servers), and then sends
		/// the message directly to these servers. In other words, MailBee itself
		/// will act as a relay SMTP server. However, it's recommended sending host have assigned DNS MX or A record.
		/// Systems which actively send mail but don't have any DNS records assigned are typically used by spammers, thus many
		/// SMTP MX servers will not accept mail from such host and may even blacklist its IP address.</para>
		/// <para>If both <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> and <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collections are
		/// non-empty, the collection having higher priority server will be tried first (if top priority servers of both
		/// collections have the same priority, <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> is preferred).
		/// If sending to some or all recipients fails due to failure of
		/// some servers, another collection will be used to send the message to the failed recipients. Thus,
		/// sending to both SMTP relay servers and servers discovered via DNS MX lookup can be
		/// performed in a single <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method call, providing high level of reliability of
		/// send mail operation.</para>
		/// <note>SMTP and DNS server priority values are zero-based.
		/// 0 is the highest priority while 999 is the lowest priority.</note>
		/// <para>In direct send mode, it's possible to send the message to all SMTP MX servers simultaneously.
		/// This may greatly improve performance when sending to multiple recipients. The developer
		/// can enable multi-threading by setting <see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> property value
		/// to -1 (unlimited number of thread) or to the maximum number of threads the application is allowed to use.</para>
		/// </remarks>
		/// <example>
		/// <para>
		/// This sample sends an HTML mail to several recipients. The mail is submitted to a
		/// single SMTP relay server.</para>
		/// <para>For this sample, setting license key in the config file (such as app.config)
		/// is not required since the license key is set directly in the code. However, in real code,
		/// it's recommended to set the license key in the config file.</para>
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// MailBee.Global.LicenseKey = "Trial or permanent key";
		/// Smtp mailer = new Smtp();
		///
		/// // Specify SMTP server and enable authentication. Remove last 2 parameters if SMTP 
		/// // authentication is not required in order to send mail through your SMTP server.
		/// mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret");
		///
		/// // Uncomment next line if ESMTP CHUNKING causes problems with your server (usually, with MS Exchange).
		/// // mailer.SmtpServers[0].SmtpOptions = ExtendedSmtpOptions.NoChunking;
		///
		/// // Set sender.
		/// mailer.From.DisplayName = "John Doe";
		/// mailer.From.Email = "jdoe@domain.com";
		///
		/// // Demonstrate various methods to specify recipients.
		/// mailer.To.AsString = "no-display-name@website.com, \"Bill Smith, Jr.\" &lt;bill.smith@company.com&gt;";
		/// mailer.To.AddFromString("Kathy Smith &lt;k.smith@domain.com&gt;");
		/// mailer.To.AddFromString("email@address.com");
		/// mailer.To.Add("Mike Jackson, Sales Manager", "mike@company.com", "Sales Department");
		///
		/// mailer.Subject = "Report";
		/// mailer.BodyHtmlText = "&lt;html&gt;This is the report.&lt;/html&gt;";
		///
		/// Console.WriteLine("Will send to: " + mailer.Message.GetAllRecipients());
		///
		/// mailer.Send();
		///
		/// Console.WriteLine("Sent to: " + mailer.GetAcceptedRecipients());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// MailBee.Global.LicenseKey = "Trial or permanent key"
		/// Dim mailer As New Smtp
		///
		/// ' Specify SMTP server and enable authentication. Remove last 2 parameters if SMTP 
		/// ' authentication is not required in order to send mail through your SMTP server.
		/// mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret")
		///
		/// ' Uncomment next line if ESMTP CHUNKING causes problems with your server (usually, with MS Exchange).
		/// ' mailer.SmtpServers(0).SmtpOptions = ExtendedSmtpOptions.NoChunking
		///
		/// ' Set sender.
		/// mailer.From.DisplayName = "John Doe"
		/// mailer.From.Email = "jdoe@domain.com"
		///
		/// ' Demonstrate various methods to specify recipients.
		/// mailer.To.AsString = "no-display-name@website.com, ""Bill Smith, Jr."" &lt;bill.smith@company.com&gt;"
		/// mailer.To.AddFromString("Kathy Smith &lt;k.smith@domain.com&gt;")
		/// mailer.To.AddFromString("email@address.com")
		/// mailer.To.Add("Mike Jackson, Sales Manager", "mike@company.com", "Sales Department")
		///
		/// mailer.Subject = "Report"
		/// mailer.BodyHtmlText = "&lt;html&gt;This is the report.&lt;/html&gt;"
		///
		/// Console.WriteLine("Will send to: " &amp; mailer.Message.GetAllRecipients().ToString())
		///
		/// mailer.Send()
		///
		/// Console.WriteLine("Sent to: " &amp; mailer.GetAcceptedRecipients().ToString())
		/// </code>
		/// </example>
		/// <example><hr></hr>This sample sends a mail message with attachment, HTML and plain-text body parts to
		/// the SMTP server. If sending to the SMTP server fails (server is down), direct send to
		/// SMTP MX servers of the recipients domains is automatically performed. DNS servers are auto-detected
		/// from operating system settings. Logging SMTP session into a file is enabled.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// // Enable logging SMTP session into a file.
		/// mailer.Log.Enabled = true;
		/// mailer.Log.Filename = @"C:\Temp\log.txt";
		/// mailer.Log.Clear();
		///
		/// // Specify SMTP server to use, and enable SMTP authentication. Remove 
		/// // last 2 parameters if authentication is not required by your server.
		/// // If your server requires authentication and expects e-mail address to 
		/// // be specified as login name, use "jdoe@domain.com" instead of "jdoe".
		/// mailer.SmtpServers.Add("smtp.domain.com", "jdoe", "secret");
		///
		/// // Get the list of DNS servers from OS settings or the config file.
		/// mailer.DnsServers.Autodetect();
		///
		/// // Set sender.
		/// mailer.From.DisplayName = "John Doe";
		/// mailer.From.Email = "jdoe@domain.com";
		///
		/// // Set To and CC recipients.
		/// mailer.To.Add("Sales Department", "sales@company.com");
		/// mailer.Cc.Add("Conversation archive", "collect@domain.com");
		///
		/// // Set subject.
		/// mailer.Subject = "My order";
		///
		/// // Set that message is high priority. Because Importance property 
		/// // has no Smtp.Importance shortcut, use fully qualified form. The 
		/// // same applies to Priority property.
		/// mailer.Message.Importance = MailPriority.Highest;
		/// mailer.Message.Priority = MailPriority.Highest;
		///
		/// // Set plain-text and HTML versions of the body.
		/// mailer.BodyPlainText = "Hi!\r\n\r\nAny news on my order status?\r\n" +
		/// 	"Order info attached.\r\n\r\nThanks, J.D.";
		/// mailer.BodyHtmlText = "&lt;html&gt;Hi!&lt;p&gt;Any news on my order status?&lt;br&gt;" +
		/// 	"Order info attached.&lt;/p&gt;Thanks, &lt;i&gt;J.D.&lt;/i&gt;&lt;/html&gt;";
		///
		/// // Attach a file.
		/// mailer.AddAttachment(@"C:\My Documents\order.doc");
		///
		/// // Send the message!
		/// mailer.Send();
		///
		/// // Print the outcome.
		/// Console.WriteLine("Successfully sent to: " + mailer.GetAcceptedRecipients().ToString());
		/// Console.WriteLine("Not sent to: " + mailer.GetRefusedRecipients().ToString());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		///
		/// ' Enable logging SMTP session into a file.
		/// mailer.Log.Enabled = True
		/// mailer.Log.Filename = "C:\Temp\log.txt"
		/// mailer.Log.Clear()
		///
		/// ' Specify SMTP server to use, and enable SMTP authentication. Remove 
		/// ' last 2 parameters if authentication is not required by your server.
		/// ' If your server requires authentication and expects e-mail address to 
		/// ' be specified as login name, use "jdoe@domain.com" instead of "jdoe".
		/// mailer.SmtpServers.Add("smtp.domain.com", "jdoe", "secret")
		///
		/// ' Get the list of DNS servers from OS settings or the config file.
		/// mailer.DnsServers.Autodetect()
		///
		/// ' Set sender.
		/// mailer.From.DisplayName = "John Doe"
		/// mailer.From.Email = "jdoe@domain.com"
		///
		/// ' Set To and CC recipients.
		/// mailer.To.Add("Sales Department", "sales@company.com")
		/// mailer.Cc.Add("Conversation archive", "collect@domain.com")
		///
		/// ' Set subject.
		/// mailer.Subject = "My order"
		///
		/// ' Set that message is high priority. Because Importance property 
		/// ' has no Smtp.Importance shortcut, use fully qualified form. The 
		/// ' same applies to Priority property.
		/// mailer.Message.Importance = MailPriority.Highest
		/// mailer.Message.Priority = MailPriority.Highest
		///
		/// ' Set plain-text and HTML versions of the body.
		/// mailer.BodyPlainText = "Hi!\r\n\r\nAny news on my order status?\r\n" &amp; _
		/// 	"Order info attached.\r\n\r\nThanks, J.D."
		/// mailer.BodyHtmlText = "&lt;html&gt;Hi!&lt;p&gt;Any news on my order status?&lt;br&gt;" &amp; _
		/// 	"Order info attached.&lt;/p&gt;Thanks, &lt;i&gt;J.D.&lt;/i&gt;&lt;/html&gt;"
		///
		/// ' Attach a file.
		/// mailer.AddAttachment("C:\My Documents\order.doc")
		///
		/// ' Send the message!
		/// mailer.Send()
		///
		/// ' Print the outcome.
		/// Console.WriteLine("Successfully sent to: " + mailer.GetAcceptedRecipients().ToString())
		/// Console.WriteLine("Not sent to: " + mailer.GetRefusedRecipients().ToString())
		/// </code>
		/// </example>
		/// <example><hr></hr>
		/// <para>This sample sends multiple messages using mail merge. Messages are submitted to
		/// the primary SMTP server. If it fails, backup SMTP server is used. <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" />
		/// event is used to track submission of each message. Each message is sent to a single
		/// recipient. If MailBee throws an exception telling that sending a message failed because the server rejected it
		/// (but not because both servers are down), this exception is caught, and mailing continues.</para>
		/// <para>To use this sample, you need to create "C:\sample.mdb" database, and put "mailing_list"
		/// table into this database. "mailing_list" table should look like the following:
		/// <list type="table">
		/// <listheader><term>ID</term><term>Email</term><term>Name</term><term>Filename</term></listheader>
		/// <item><description>1</description><description>jdoe@hisdomain.com</description><description>John Doe</description><description>order_234.doc</description></item>
		/// <item><description>2</description><description>k.smith@herdomain.com</description><description>Katy Smith</description><description>order_345.doc</description></item>
		/// <item><description>3</description><description>techsupport@ourdomain.com</description><description>TechSupport</description><description>order_555.doc</description></item>
		/// </list>
		/// It's assumed "C:\Docs" folder contains the following files: order_234.doc, order_345.doc, order_555.doc.
		/// </para>
		/// <code lang="C#">
		/// using System;
		/// using System.Data;
		/// using System.Data.OleDb;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// MessageSent event handler.
		/// 	private static void OnMessageSent(
		/// 		object sender, SmtpMessageSentEventArgs e)
		/// 	{
		/// 		// Show all recipients to which the message was successfully sent.
		/// 		// However, since we send each message to a single recipient, the 
		/// 		// code below will execute only once per message.
		/// 		foreach (EmailAddress address in e.SuccessfulRecipients)
		/// 		{
		/// 			Console.WriteLine("Message sent to " + address.Email);
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Enable logging of send mail session into a file.
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// Add primary server (SMTP AUTH is not used).
		/// 		// Default priority is 0 (top priority).
		/// 		mailer.SmtpServers.Add("smtp.domain.com");
		///
		/// 		// Add backup server (SMTP AUTH is used). Assume ISP's SMTP relay 
		/// 		// server should be used if company's internal server fails.
		/// 		SmtpServer backupServer = new SmtpServer("mail.isp.com", "jdoe", "secret");
		/// 		backupServer.Priority = 1;
		/// 		mailer.SmtpServers.Add(backupServer);
		///
		/// 		// Create a message which will be used as a source for mail merge.
		/// 		// In this message, we define merge patterns. After applying merge,
		/// 		// new message having patterns replaced with actual values will be 
		/// 		// constructed and placed into msg.Merge.MergedMessage property.
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		// Set sender (the same value for all messages).
		/// 		msg.From.AsString = @"""John Doe, Sales Manager"" &lt;jdoe@company.com&gt;";
		///
		/// 		// Set recipient pattern.
		/// 		msg.To.AsString = @"""!#DISPLAY_NAME#!"" &lt;!#EMAIL_ADDRESS#!&gt;";
		///
		/// 		// Subject is the same for all messages.
		/// 		msg.Subject = "Order details";
		///
		/// 		// Set body pattern.
		/// 		msg.BodyPlainText = @"Dear !#DISPLAY_NAME#!,
		/// Please find your order details in the attached document.
		///
		/// Thanks,
		/// John Doe, Sales Manager";
		///
		/// 		// Set attachment pattern (assume all documents reside in C:\Docs folder).
		/// 		msg.Merge.AddAttachmentPattern(@"C:\Docs\!#ORDER#!");
		///
		/// 		// Subscribe to the MessageSent event.
		/// 		mailer.MessageSent += new SmtpMessageSentEventHandler(OnMessageSent);
		///
		/// 		// Specify connection string (assume .mdb file resides in C:\ folder).
		/// 		string connParams = @"Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\sample.mdb;";
		///
		/// 		// Prepare DataTable for mail merge.
		/// 		OleDbConnection conn = new OleDbConnection(connParams);
		/// 		OleDbCommand command = new OleDbCommand("SELECT * FROM mailing_list", conn);
		/// 		OleDbDataAdapter adapter = new OleDbDataAdapter();
		/// 		DataTable table = new DataTable();
		/// 		adapter.SelectCommand = command;
		/// 		adapter.Fill(table);
		///
		/// 		// Connect to the SMTP server.
		/// 		mailer.Connect();
		/// 		for (int i = 0; i &lt; table.Rows.Count; i++)
		/// 		{
		/// 			try
		/// 			{
		/// 				// Start mail merge iteration and replace patterns with actual values.
		/// 				msg.Merge.Replace(@"!#DISPLAY_NAME#!", table.Rows[i]["Name"].ToString());
		/// 				msg.Merge.Replace(@"!#EMAIL_ADDRESS#!", table.Rows[i]["Email"].ToString());
		/// 				msg.Merge.Replace(@"!#ORDER#!", table.Rows[i]["Filename"].ToString());
		///
		/// 				// Specify that mailer should send the mail message 
		/// 				// which is the result of mail merge.
		/// 				mailer.Message = msg.Merge.MergedMessage;
		///
		/// 				// Send it!
		/// 				mailer.Send();
		///
		/// 				// Report the result.
		/// 				Console.WriteLine("The message has been set to " +
		/// 					table.Rows[i]["Email"].ToString());
		/// 			}
		/// 			catch (MailBeeException e)
		/// 			{
		/// 				if (e is IMailBeeSmtpSendException)
		/// 				{
		/// 					Console.WriteLine("Message has not been sent to " +
		/// 						table.Rows[i]["Email"].ToString() + ", error is: " + e.Message);
		/// 				}
		/// 				else
		/// 				{
		/// 					throw;
		/// 				}
		/// 			}
		/// 			finally
		/// 			{
		/// 				// Clear merged message and prepare for the next mail merge iteration.
		/// 				msg.Merge.Reset();
		/// 			}
		/// 		}
		///
		/// 		// Finish.
		/// 		mailer.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Data
		/// Imports System.Data.OleDb
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	' MessageSent event handler
		/// 	Private Shared Sub OnMessageSent( _
		/// 		ByVal sender As Object, ByVal e As SmtpMessageSentEventArgs)
		/// 		' Show all recipients to which the message was successfully sent.
		/// 		' However, since we send each message to a single recipient, the 
		/// 		' code below will execute only once per message.
		/// 		For Each address As EmailAddress In e.SuccessfulRecipients
		/// 			Console.WriteLine("Message sent to " &amp; address.Email)
		/// 		Next
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main()
		/// 		Dim mailer As New Smtp
		///
		/// 		' Enable logging of send mail session into a file.
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' Add primary server (SMTP AUTH is not used).
		/// 		' Default priority is 0 (top priority).
		/// 		mailer.SmtpServers.Add("smtp.domain.com")
		///
		/// 		' Add backup server (SMTP AUTH is used). Assume ISP's SMTP relay 
		/// 		' server should be used if company's internal server fails.
		/// 		Dim backupServer As New SmtpServer("mail.isp.com", "jdoe", "secret")
		/// 		backupServer.Priority = 1
		/// 		mailer.SmtpServers.Add(backupServer)
		///
		/// 		' Create a message which will be used as a source for mail merge.
		/// 		' In this message, we define merge patterns. After applying merge,
		/// 		' new message having patterns replaced with actual values will be 
		/// 		' constructed and placed into msg.Merge.MergedMessage property.
		/// 		Dim msg As New MailMessage
		///
		/// 		' Set sender (the same value for all messages).
		/// 		msg.From.AsString = """John Doe, Sales Manager"" &lt;jdoe@company.com&gt;"
		///
		/// 		' Set recipient pattern.
		/// 		msg.To.AsString = """!#DISPLAY_NAME#!"" &lt;!#EMAIL_ADDRESS#!&gt;"
		///
		/// 		' Subject is the same for all messages.
		/// 		msg.Subject = "Order details"
		///
		/// 		' Set body pattern.
		/// 		msg.BodyPlainText = "Dear !#DISPLAY_NAME#!," &amp; VbCrLf &amp; _
		///             				"Please find your order details in the attached document." &amp; VbCrLf &amp; _
		///             				VbCrLf &amp; _
		///             				"Thanks," &amp; VbCrLf &amp; _
		///             				"John Doe, Sales Manager"
		///
		/// 		' Set attachment pattern (assume all documents reside in C:\Docs folder).
		/// 		msg.Merge.AddAttachmentPattern("C:\Docs\!#ORDER#!")
		///
		/// 		' Subscribe to the MessageSent event.
		/// 		AddHandler mailer.MessageSent, AddressOf OnMessageSent
		///
		/// 		' Specify connection string (assume .mdb file resides in C:\ folder).
		/// 		Dim connParams As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\sample.mdb;"
		///
		/// 		' Prepare DataTable for mail merge.
		/// 		Dim conn As New OleDbConnection(connParams)
		/// 		Dim command As New OleDbCommand("SELECT * FROM mailing_list", conn)
		/// 		Dim adapter As New OleDbDataAdapter
		/// 		Dim table As New DataTable
		/// 		adapter.SelectCommand = command
		/// 		adapter.Fill(table)
		///
		/// 		' Connect to the SMTP server.
		/// 		mailer.Connect()
		/// 		For i As Integer = 1 To table.Rows.Count - 1
		/// 			Try
		/// 				' Start mail merge iteration and replace patterns with actual values.
		/// 				msg.Merge.Replace("!#DISPLAY_NAME#!", table.Rows(i)("Name").ToString())
		/// 				msg.Merge.Replace("!#EMAIL_ADDRESS#!", table.Rows(i)("Email").ToString())
		/// 				msg.Merge.Replace("!#ORDER#!", table.Rows(i)("Filename").ToString())
		///
		/// 				' Specify that mailer should send the mail message 
		/// 				' which is the result of mail merge.
		/// 				mailer.Message = msg.Merge.MergedMessage
		///
		/// 				' Send it!
		/// 				mailer.Send()
		///
		/// 				' Report the result.
		/// 				Console.WriteLine("The message has been set to " &amp; _
		/// 					table.Rows(i)("Email").ToString())
		/// 			Catch e As MailBeeException
		/// 				If (TypeOf e Is IMailBeeSmtpSendException) Then
		/// 					Console.WriteLine("Message has not been sent to " &amp; _
		/// 						table.Rows(i)("Email").ToString() &amp; ", error is: " &amp; e.Message)
		/// 				Else
		/// 					Throw
		/// 				End If
		/// 			Finally
		/// 				' Clear merged message and prepare for the next mail merge iteration.
		/// 				msg.Merge.Reset()
		/// 			End Try
		/// 		Next
		///
		/// 		' Finish.
		/// 		mailer.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000AF9 RID: 2809 RVA: 0x0002FF27 File Offset: 0x0002EF27
		public bool Send()
		{
			return this.ad.d(true);
		}

		/// <summary>
		/// Sends the mail message to the specified recipients.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.RelayFromEmlFile(System.String,System.String,MailBee.Mime.EmailAddressCollection)" />
		/// </summary>
		/// <param name="senderEmail">The e-mail address of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address is taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property. If it's an empty string, no sender will be specified (MailBee will issue "MAIL FROM: &lt;&gt;" command to the server).</param>
		/// <param name="recipients">The list of the message recipients. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists.</param>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:System.PlatformNotSupportedException">In .NET Core, multi-threaded sending is supported with async methods only. Use <see cref="M:MailBee.SmtpMail.Smtp.SendAsync(System.String,MailBee.Mime.EmailAddressCollection)" /> instead.</exception>
		/// <remarks>
		/// <para><see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> or <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> methods perform sending of large volumes of e-mails including mail merge over database.</para>
		/// <para>To specify international e-mail addresses (IDN domains), call <see cref="M:MailBee.Mime.EmailAddress.EscapeIdnDomain(System.String)" /> for <paramref name="senderEmail" /> string and
		/// <see cref="M:MailBee.Mime.EmailAddressCollection.ToIdnAddress" /> for <paramref name="recipients" /> collection to convert e-mail addresses from human-readable into SMTP-safe format.</para>
		/// <para><see cref="P:MailBee.SmtpMail.Smtp.Message" /> property represents the mail message to be sent.</para>
		/// <para><see cref="P:MailBee.SmtpMail.Smtp.Log" /> object can be used to enable logging SMTP session into a file or memory buffer.</para>
		/// <para>Delivery status notifications can be enabled and configured by setting
		/// <see cref="P:MailBee.SmtpMail.Smtp.DeliveryNotification" /> properties.</para>
		/// <para><see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,MailBee.ImapMail.SystemMessageFlags)" /> method
		/// can be used to upload the sent message into IMAP4 folder such as "Sent items".</para>
		/// <para>The operation progress can be monitored through subscribing to <see cref="T:MailBee.SmtpMail.Smtp" /> class
		/// events or by deriving a new class from <see cref="T:MailBee.SmtpMail.Smtp" /> and overriding <i>OnEventName</i>
		/// methods.</para>
		/// <para>If <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method was previously called and the connection with the
		/// SMTP relay server was established, <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method will send the message to this
		/// server.</para>
		/// <para>If <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method was not called, <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method will automatically
		/// connect to the server specified in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection, send the message,
		/// and then disconnect.</para>
		/// <para>If <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection contains more than one server, <see cref="M:MailBee.SmtpMail.Smtp.Connect" />
		/// method will try to send the message to the top priority server (see <see cref="P:MailBee.SmtpMail.SmtpServer.Priority" />).
		/// If it fails, other servers will be tried accordingly their priority values.</para>
		/// <para>If <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection is empty or the priority of the most preferred SMTP relay server
		/// in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection is less than than the priority of the most preferred DNS server
		/// in <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection, the message will be sent in direct send mode.
		/// In this mode, MailBee performs DNS MX lookup for all recipients domains to discover which hosts
		/// accept mail for these domains (such hosts are called <i>SMTP MX</i> servers), and then sends
		/// the message directly to these servers. In other words, MailBee itself
		/// will act as a relay SMTP server. However, it's recommended sending host have assigned DNS MX or A record.
		/// Systems which actively send mail but don't have any DNS records assigned are typically used by spammers, thus many
		/// SMTP MX servers will not accept mail from such host and may even blacklist its IP address.</para>
		/// <para>If both <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> and <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collections are
		/// non-empty, the collection having higher priority server will be tried first (if top priority servers of both
		/// collections have the same priority, <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> is preferred).
		/// If sending to some or all recipients fails due to failure of
		/// some servers, another collection will be used to send the message to the failed recipients. Thus,
		/// sending to both SMTP relay servers and servers discovered via DNS MX lookup can be
		/// performed in a single <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method call, providing high level of reliability of
		/// send mail operation.</para>
		/// <note>SMTP and DNS server priority values are zero-based.
		/// 0 is the highest priority while 999 is the lowest priority.</note>
		/// <para>In direct send mode, it's possible to send the message to all SMTP MX servers simultaneously.
		/// This may greatly improve performance when sending to multiple recipients. The developer
		/// can enable multi-threading by setting <see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> property value
		/// to -1 (unlimited number of thread) or to the maximum number of threads the application is allowed to use.</para>
		/// </remarks>
		/// <example>This sample gets a message from the POP3 server and then sends it
		/// to other recipients. From: and To: fields in the original messages are not altered.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		/// Pop3 pop = new Pop3();
		///
		/// // Download first message from POP3 inbox.
		/// pop.Connect("pop.domain.com");
		/// pop.Login("jdoe", "secret");
		/// mailer.Message = pop.DownloadEntireMessage(1);
		/// pop.Disconnect();
		///
		/// // Specify SMTP server to use, and enable SMTP authentication. Remove 
		/// // last 2 parameters if authentication is not required by your server.
		/// // If your server requires authentication and expects e-mail address to 
		/// // be specified as login name, use "jdoe@domain.com" instead of "jdoe".
		/// mailer.SmtpServers.Add("smtp.domain.com", "jdoe", "secret");
		///
		/// // Uncomment next line if ESMTP CHUNKING causes problems with your server (usually, with MS Exchange).
		/// // mailer.SmtpServers[0].SmtpOptions = ExtendedSmtpOptions.NoChunking;
		///
		/// // Specify some recipients to relay the message to.
		/// EmailAddressCollection recipients = new EmailAddressCollection();
		/// recipients.Add("user1@domain1.com");
		/// recipients.Add("user2@domain2.com");
		/// recipients.Add("user3@domain3.com");
		///
		/// // Note: some servers do not allow sending from address different 
		/// // from From: address specified in the message. In this case, adding 
		/// // Resent-From: custom header often helps. However, the message will 
		/// // be altered in this case. Uncomment the next line to add Resent-From: 
		/// // header to the message.
		///
		/// // mailer.Message.Headers["Resent-From"] = mailer.Message.From.Email; 
		///
		/// // Relay the message.
		/// mailer.Send("jdoe@domain.com", recipients);
		///
		/// Console.WriteLine("Sent to: " + mailer.GetAcceptedRecipients().ToString());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		/// Dim pop As New Pop3
		///
		/// ' Download first message from POP3 inbox.
		/// pop.Connect("pop.domain.com")
		/// pop.Login("jdoe", "secret")
		/// mailer.Message = pop.DownloadEntireMessage(1)
		/// pop.Disconnect()
		///
		/// ' Specify SMTP server to use, and enable SMTP authentication. Remove 
		/// ' last 2 parameters if authentication is not required by your server.
		/// ' If your server requires authentication and expects e-mail address to 
		/// ' be specified as login name, use "jdoe@domain.com" instead of "jdoe".
		/// mailer.SmtpServers.Add("smtp.domain.com", "jdoe", "secret")
		///
		/// ' Uncomment next line if ESMTP CHUNKING causes problems with your server (usually, with MS Exchange).
		/// ' mailer.SmtpServers(0).SmtpOptions = ExtendedSmtpOptions.NoChunking
		///
		/// ' Specify some recipients to relay the message to 
		/// Dim recipients As New EmailAddressCollection
		/// recipients.Add("user1@domain1.com")
		/// recipients.Add("user2@domain2.com")
		/// recipients.Add("user3@domain3.com")
		///
		/// ' Note: some servers do not allow sending from address different 
		/// ' from From: address specified in the message. In this case, adding 
		/// ' Resent-From: custom header often helps. However, the message will 
		/// ' be altered in this case. Uncomment the next line to add Resent-From: 
		/// ' header to the message.
		///
		/// ' mailer.Message.Headers("Resent-From") = mailer.Message.From.Email 
		///
		/// ' Relay the message.
		/// mailer.Send("jdoe@domain.com", recipients)
		///
		/// Console.WriteLine("Sent to: " &amp; mailer.GetAcceptedRecipients().ToString())
		/// </code>
		/// </example>
		// Token: 0x06000AFA RID: 2810 RVA: 0x0002FF35 File Offset: 0x0002EF35
		public bool Send(string senderEmail, EmailAddressCollection recipients)
		{
			return this.ad.a(true, senderEmail, recipients);
		}

		/// <summary>
		/// Sends the mail message to the specified recipients e-mail addresses.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.RelayFromEmlFile(System.String,System.String,MailBee.Mime.EmailAddressCollection)" />
		/// </summary>
		/// <param name="senderEmail">The e-mail address of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address is taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property.</param>
		/// <param name="recipientEmails">The comma-separted list of the recipients e-mail addresses. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists.</param>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:System.PlatformNotSupportedException">In .NET Core, multi-threaded sending is supported with async methods only. Use <see cref="M:MailBee.SmtpMail.Smtp.SendAsync(System.String,System.String)" /> instead.</exception>
		/// <remarks>
		/// <para><see cref="M:MailBee.SmtpMail.Smtp.QuickSend(MailBee.Mime.MailMessage)" /> method can be used to send a mail message with a single line of code.</para>
		/// <para><see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> or <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> methods perform sending of large volumes of e-mails including mail merge over database.</para>
		/// <para>To specify international e-mail addresses (IDN domains), call <see cref="M:MailBee.Mime.EmailAddress.EscapeIdnDomain(System.String)" /> for <paramref name="senderEmail" /> string and
		/// for each individual value in <paramref name="recipientEmails" /> to convert e-mail addresses from human-readable into SMTP-safe format.</para>
		/// <para><see cref="P:MailBee.SmtpMail.Smtp.Message" /> property represents the mail message to be sent.</para>
		/// <para><see cref="P:MailBee.SmtpMail.Smtp.Log" /> object can be used to enable logging SMTP session into a file or memory buffer.</para>
		/// <para>Delivery status notifications can be enabled and configured by setting
		/// <see cref="P:MailBee.SmtpMail.Smtp.DeliveryNotification" /> properties.</para>
		/// <para><see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,MailBee.ImapMail.SystemMessageFlags)" /> method
		/// can be used to upload the sent message into IMAP4 folder such as "Sent items".</para>
		/// <para>The operation progress can be monitored through subscribing to <see cref="T:MailBee.SmtpMail.Smtp" /> class
		/// events or by deriving a new class from <see cref="T:MailBee.SmtpMail.Smtp" /> and overriding <i>OnEventName</i>
		/// methods.</para>
		/// <para>If <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method was previously called and the connection with the
		/// SMTP relay server was established, <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method will send the message to this
		/// server.</para>
		/// <para>If <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method was not called, <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method will automatically
		/// connect to the server specified in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection, send the message,
		/// and then disconnect.</para>
		/// <para>If <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection contains more than one server, <see cref="M:MailBee.SmtpMail.Smtp.Connect" />
		/// method will try to send the message to the top priority server (see <see cref="P:MailBee.SmtpMail.SmtpServer.Priority" />).
		/// If it fails, other servers will be tried accordingly their priority values.</para>
		/// <para>If <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection is empty or the priority of the most preferred SMTP relay server
		/// in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection is less than than the priority of the most preferred DNS server
		/// in <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection, the message will be sent in direct send mode.
		/// In this mode, MailBee performs DNS MX lookup for all recipients domains to discover which hosts
		/// accept mail for these domains (such hosts are called <i>SMTP MX</i> servers), and then sends
		/// the message directly to these servers. In other words, MailBee itself
		/// will act as a relay SMTP server. However, it's recommended sending host have assigned DNS MX or A record.
		/// Systems which actively send mail but don't have any DNS records assigned are typically used by spammers, thus many
		/// SMTP MX servers will not accept mail from such host and may even blacklist its IP address.</para>
		/// <para>If both <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> and <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collections are
		/// non-empty, the collection having higher priority server will be tried first (if top priority servers of both
		/// collections have the same priority, <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> is preferred).
		/// If sending to some or all recipients fails due to failure of
		/// some servers, another collection will be used to send the message to the failed recipients. Thus,
		/// sending to both SMTP relay servers and servers discovered via DNS MX lookup can be
		/// performed in a single <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method call, providing high level of reliability of
		/// send mail operation.</para>
		/// <note>SMTP and DNS server priority values are zero-based.
		/// 0 is the highest priority while 999 is the lowest priority.</note>
		/// <para>In direct send mode, it's possible to send the message to all SMTP MX servers simultaneously.
		/// This may greatly improve performance when sending to multiple recipients. The developer
		/// can enable multi-threading by setting <see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> property value
		/// to -1 (unlimited number of thread) or to the maximum number of threads the application is allowed to use.</para>
		/// </remarks>
		/// <example>This sample sends a message from address different from From: address specified
		/// in the message. This is useful when bounced messages should be processed and the developer
		/// wants to redirect bounced messages to another address. In this sample, From: is
		/// jdoe@domain.com while real sender's address (which will appear in Return-Path header value and
		/// where bounces will arrive to) is bounce@domain.com. 
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// // Specify SMTP server to use, and enable SMTP authentication. Remove 
		/// // last 2 parameters if authentication is not required by your server. 
		/// // If your server requires authentication and expects e-mail address to 
		/// // be specified as login name, use "bounce@domain.com" instead of "bounce".
		/// mailer.SmtpServers.Add("smtp.domain.com", "bounce", "password");
		///
		/// // Uncomment next line if ESMTP CHUNKING causes problems with your server (usually, with MS Exchange).
		/// // mailer.SmtpServers[0].SmtpOptions = ExtendedSmtpOptions.NoChunking;
		///
		/// // Specify From: field.
		/// mailer.From.AsString = "John Doe &lt;jdoe@domain.com&gt;";
		///
		/// // Set recipients
		/// mailer.To.AsString = "Bill Smith &lt;bill@company.com&gt;;, kathy@anothercompany.com";
		///
		/// mailer.Subject = "Report";
		/// mailer.BodyPlainText = "This is the report.";
		///
		/// // Send from bounce@domain.com rather than jdoe@domain.com.
		/// // bounce@domain.com will appear in Return-Path header.
		/// // We set recipientEmails=null to send to addresses specified in the message.
		/// mailer.Send("bounce@domain.com", (string)null);
		///
		/// Console.WriteLine("Sent to: " + mailer.GetAcceptedRecipients().ToString());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		///
		/// ' Specify SMTP server to use, and enable SMTP authentication. Remove 
		/// ' last 2 parameters if authentication is not required by your server. 
		/// ' If your server requires authentication and expects e-mail address to 
		/// ' be specified as login name, use "bounce@domain.com" instead of "bounce".
		/// mailer.SmtpServers.Add("smtp.domain.com", "bounce", "password")
		///
		/// ' Uncomment next line if ESMTP CHUNKING causes problems with your server (usually, with MS Exchange).
		/// ' mailer.SmtpServers(0).SmtpOptions = ExtendedSmtpOptions.NoChunking
		///
		/// ' Specify From: field
		/// mailer.From.AsString = "John Doe &lt;jdoe@domain.com&gt;"
		///
		/// ' Set recipients.
		/// mailer.To.AsString = "Bill Smith &lt;bill@company.com&gt;;, kathy@anothercompany.com"
		///
		/// mailer.Subject = "Report"
		/// mailer.BodyPlainText = "This is the report."
		///
		/// ' Send from bounce@domain.com rather than jdoe@domain.com.
		/// ' bounce@domain.com will appear in Return-Path header.
		/// ' We set recipientEmails=null to send to addresses specified in the message.
		/// mailer.Send("bounce@domain.com", CStr(Nothing))
		///
		/// Console.WriteLine("Sent to: " &amp; mailer.GetAcceptedRecipients().ToString())
		/// </code>
		/// </example>
		// Token: 0x06000AFB RID: 2811 RVA: 0x0002FF45 File Offset: 0x0002EF45
		public bool Send(string senderEmail, string recipientEmails)
		{
			return this.ad.a(true, senderEmail, (recipientEmails == null) ? null : EmailAddressCollection.a(recipientEmails, null));
		}

		/// <summary>
		/// Begins an asynchronous request for sending a mail message to recipients.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.Send" /> 
		/// </summary>
		/// <param name="senderEmail">The e-mail address of the sender.</param>
		/// <param name="recipients">The list of the message recipients.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous sending the message.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.SmtpMail.Smtp.Send" />.</remarks>
		/// <example>This WinForms sample sends a mail message asynchronously. The callback function
		/// is used to receive notification on asynchronous method completion. Events are
		/// used to track send mail progress.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.DnsMX;
		/// using MailBee.Mime;
		///
		/// // Put the code below inside your class.
		///
		/// // MessageSubmittedToServer event handler.
		/// private void OnMessageSubmittedToServer(object sender,
		/// 	SmtpMessageSubmittedToServerEventArgs e)
		/// {
		/// 	// If no recipients received the message, this event won't be raised.
		/// 	// It's safe to assume AcceptedRecipients collection is not empty.
		/// 	string domain = e.AcceptedRecipients[0].GetDomain();
		/// 	MessageBox.Show("Message was sent to recipients at " + domain + " domain");
		/// }
		///
		/// // MessageRecipientSubmitted event handler.
		/// private void OnMessageRecipientSubmitted(object sender,
		/// 	SmtpMessageRecipientSubmittedEventArgs e)
		/// {
		/// 	// If a particular recipient was refused, let the user know.
		/// 	if (!e.Result)
		/// 	{
		/// 		MessageBox.Show("For e-mail address " + e.RecipientEmail +
		/// 			", server responded: " + e.ServerStatusMessage);
		/// 	}
		/// }
		///
		/// // Send callback function.
		/// private void SendCallback(IAsyncResult result)
		/// {
		/// 	Smtp mailer = (Smtp)result.AsyncState;
		/// 	mailer.EndSend();
		/// 	MessageBox.Show("The e-mail was sent to: " +
		/// 		mailer.GetAcceptedRecipients().ToString());
		/// }
		///
		/// // The actual code.
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	Smtp mailer = new Smtp();
		///
		/// 	// Enable logging SMTP session into a file.
		/// 	mailer.Log.Enabled = true;
		/// 	mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 	mailer.Log.Clear();
		/// 	mailer.Log.Format = LogFormatOptions.AddContextInfo;
		///
		/// 	// Get the list of DNS servers for MX lookup from OS settings 
		/// 	// (app.config/web.config/machine.config files are ignored).
		/// 	mailer.DnsServers.Autodetect(
		/// 		DnsAutodetectOptions.Registry | DnsAutodetectOptions.Wmi);
		///
		/// 	// Subscribe to events.
		/// 	mailer.MessageSubmittedToServer +=
		/// 		new SmtpMessageSubmittedToServerEventHandler(OnMessageSubmittedToServer);
		/// 	mailer.MessageRecipientSubmitted +=
		/// 		new SmtpMessageRecipientSubmittedEventHandler(OnMessageRecipientSubmitted);
		///
		/// 	mailer.From.Email = "jdoe@domain.com";
		/// 	mailer.Subject = "Important details";
		///
		/// 	// Demonstrate different methods of adding To, CC, and BCC recipients. 
		/// 	mailer.To.AsString = "kathy@domain.com, \"Bill Smith, Jr.\" &lt;b.smith@company.com&gt;";
		/// 	mailer.Cc.Add("Peter", "peter@domain.com");
		/// 	mailer.Cc.Add("john@domain.com");
		/// 	mailer.Bcc.AsString = "echelon@secret.com";
		///
		/// 	// Specify HTML body.
		/// 	mailer.BodyHtmlText = "&lt;html&gt;Here are the details.&lt;/html&gt;";
		///
		/// 	// Create plain-text version.
		/// 	mailer.Message.MakePlainBodyFromHtmlBody();
		///
		/// 	// Initiate an asynchronous send mail attempt.
		/// 	mailer.BeginSend(null, null, new AsyncCallback(SendCallback), mailer);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.DnsMX
		/// Imports MailBee.Mime
		///
		/// ' Put the code below inside your class.
		///
		/// ' MessageSubmittedToServer event handler.
		/// Private Sub OnMessageSubmittedToServer(ByVal sender As Object, _
		/// 	ByVal e As SmtpMessageSubmittedToServerEventArgs)
		/// 	' If no recipients received the message, this event won't be raised.
		/// 	' It's safe to assume AcceptedRecipients collection is not empty.
		/// 	Dim domain As String = e.AcceptedRecipients(0).GetDomain()
		/// 	MsgBox("Message was sent to recipients at " &amp; domain &amp; " domain")
		/// End Sub
		///
		/// ' MessageRecipientSubmitted event handler.
		/// Private Sub OnMessageRecipientSubmitted(ByVal sender As Object, _
		/// 	ByVal e As SmtpMessageRecipientSubmittedEventArgs)
		/// 	' If a particular recipient was refused, let the user know.
		/// 	If (Not e.Result) Then
		/// 		MsgBox("For e-mail address " &amp; e.RecipientEmail &amp; _
		/// 			", server responded: " &amp; e.ServerStatusMessage)
		/// 	End If
		/// End Sub
		///
		/// ' Send callback function.
		/// Private Sub SendCallback(ByVal result As IAsyncResult)
		/// 	Dim mailer As Smtp = result.AsyncState
		/// 	mailer.EndSend()
		/// 	MsgBox("The e-mail was sent to: " &amp; _
		/// 		mailer.GetAcceptedRecipients().ToString())
		/// End Sub
		///
		/// ' The actual code.
		/// Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	Dim mailer As New Smtp
		///
		/// 	' Enable logging SMTP session into a file.
		/// 	mailer.Log.Enabled = True
		/// 	mailer.Log.Filename = "C:\Temp\log.txt"
		/// 	mailer.Log.Clear()
		/// 	mailer.Log.Format = LogFormatOptions.AddContextInfo
		///
		/// 	' Get the list of DNS servers for MX lookup from OS settings 
		/// 	' (app.config/web.config/machine.config files are ignored).
		/// 	mailer.DnsServers.Autodetect( _
		/// 	DnsAutodetectOptions.Registry Or DnsAutodetectOptions.Wmi)
		///
		/// 	' Subscribe to events.
		/// 	AddHandler mailer.MessageSubmittedToServer, AddressOf OnMessageSubmittedToServer
		/// 	AddHandler mailer.MessageRecipientSubmitted, AddressOf OnMessageRecipientSubmitted
		///
		/// 	mailer.From.Email = "jdoe@domain.com"
		/// 	mailer.Subject = "Important details"
		///
		/// 	' Demonstrate different methods of adding To, CC, and BCC recipients. 
		/// 	mailer.To.AsString = "kathy@domain.com, ""Bill Smith, Jr."" &lt;b.smith@company.com&gt;"
		/// 	mailer.Cc.Add("Peter", "peter@domain.com")
		/// 	mailer.Cc.Add("john@domain.com")
		/// 	mailer.Bcc.AsString = "echelon@secret.com"
		///
		/// 	' Specify HTML body.
		/// 	mailer.BodyHtmlText = "&lt;html&gt;Here are the details.&lt;/html&gt;"
		///
		/// 	' Create plain-text version.
		/// 	mailer.Message.MakePlainBodyFromHtmlBody()
		///
		/// 	' Initiate an asynchronous send mail attempt.
		/// 	mailer.BeginSend(Nothing, Nothing, New AsyncCallback(AddressOf SendCallback), mailer)
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06000AFC RID: 2812 RVA: 0x0002FF61 File Offset: 0x0002EF61
		[Obsolete("This method is obsolete in .NET 4.5+. Use SendAsync instead.")]
		public IAsyncResult BeginSend(string senderEmail, EmailAddressCollection recipients, AsyncCallback callback, object state)
		{
			return this.ad.a(senderEmail, recipients, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for sending the message to the recipients.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.BeginSend(System.String,MailBee.Mime.EmailAddressCollection,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000AFD RID: 2813 RVA: 0x0002FF73 File Offset: 0x0002EF73
		public bool EndSend()
		{
			return this.ad.aw();
		}

		/// <summary>
		/// Retrieves the list of hosts willing to accept mail for the given domain.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.GetTxtData(System.String)" />
		/// </summary>
		/// <param name="domain">The domain to get the list of MX hosts for.</param>
		/// <returns>The array of string names of hosts willing to accept mail for the given domain,
		/// or <see cref="P:MailBee.Global.LocalSmtpMXServerName" /> if <paramref name="domain" /> is an empty string,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if an error occurred.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="domain" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This method makes DNS MX query to the servers listed in <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection regarding
		/// <paramref name="domain" />. The method will return the domain name itself if
		/// the DNS query reports the given domain contains A record only (i.e. the given domain is
		/// willing to accept mail for itself). MX records are returned accordingly their priorities (higher priority listed first).
		/// </remarks>
		/// <example>
		/// This sample retrieves the list of DNS MX server names accepting mail for "hotmail.com" domain.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		/// 		mailer.DnsServers.Autodetect();
		/// 		string[] hosts = mailer.GetMXHosts("hotmail.com");
		/// 		foreach (string host in hosts)
		/// 		{
		/// 			Console.WriteLine(host);
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim mailer As Smtp = New Smtp
		/// 		mailer.DnsServers.Autodetect()
		/// 		Dim hosts() As String = mailer.GetMXHosts("hotmail.com")
		/// 		Dim host As String
		/// 		For Each host In hosts
		/// 			Console.WriteLine(host)
		/// 		Next
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000AFE RID: 2814 RVA: 0x0002FF80 File Offset: 0x0002EF80
		public string[] GetMXHosts(string domain)
		{
			return this.ad.d(true, domain);
		}

		/// <summary>
		/// Retrieves the list of TXT strings of DNS data of the specified domain.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.GetMXHosts(System.String)" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.GetPtrData(System.String)" />
		/// </summary>
		/// <param name="domain">The domain to get the list of MX hosts for.</param>
		/// <returns>The array of strings taken from DNS TXT data of the specified domain,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if an error occurred or no TXT record found for the given domain.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="domain" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method makes DNS TXT query to the servers listed in <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection regarding
		/// <paramref name="domain" />. The method supports multiple strings per TXT record and multiple TXT records per domain.
		/// If multiple TXT records are returned, their arrays of strings are concatenated into single array.</para>
		/// <para>TXT records contain important DNS information used by various antispam techniques like SPF and DomainKeys (DKIM).</para></remarks>
		/// <example>
		/// This sample retrieves TXT information for "gmail.com" domain.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		/// 		mailer.DnsServers.Autodetect();
		/// 		string[] strings = mailer.GetTxtData("gmail.com");
		/// 		foreach (string str in strings)
		/// 		{
		/// 			Console.WriteLine(str);
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim mailer As Smtp = New Smtp
		/// 		mailer.DnsServers.Autodetect()
		/// 		Dim strings() As String = mailer.GetTxtData("gmail.com")
		/// 		Dim str As String
		/// 		For Each str In strings
		/// 			Console.WriteLine(str)
		/// 		Next
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000AFF RID: 2815 RVA: 0x0002FF8F File Offset: 0x0002EF8F
		public string[] GetTxtData(string domain)
		{
			return this.ad.b(true, domain);
		}

		/// <summary>
		/// Retrieves the list of domain names for the specified IP address.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.GetMXHosts(System.String)" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.GetTxtData(System.String)" />
		/// </summary>
		/// <param name="ipString">The IP address string.</param>
		/// <returns>The array of strings taken from DNS PTR data for the specified IP address,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if an error occurred or no PTR record found for the given domain.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="ipString" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method makes DNS PTR query (reverse DNS query) to the servers listed in <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection regarding
		/// <paramref name="ipString" /> address.</para>
		/// <para>Popular anti-spam check is making reverse DNS query for the IP address from which
		/// the mail message was sent. Then, the retured domain name is compared with the domain name
		/// from "From:" or "Return-Path:" address to make sure it was really sent from that domain.</para>
		/// <note>If the IP address has multiple domain names associated with it, PTR record will usually
		/// return only the domain name taken from A record. Other domain names are aliases (CNAMEs). They
		/// will not be returned as their information is not contained in PTR records.</note>
		/// </remarks>
		/// <example>
		/// This sample retrieves domain names associated with an IP address. Make sure to specify real IP address
		/// prior to running this sample.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		/// 		mailer.DnsServers.Autodetect();
		/// 		string[] domains = mailer.GetPtrData("123.123.123.123");
		/// 		foreach (string domain in domains)
		/// 		{
		/// 			Console.WriteLine(domain);
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim mailer As Smtp = New Smtp
		/// 		mailer.DnsServers.Autodetect()
		/// 		Dim domains() As String = mailer.GetPtrData("123.123.123.123")
		/// 		Dim domain As String
		/// 		For Each domain In domains
		/// 			Console.WriteLine(domain)
		/// 		Next
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B00 RID: 2816 RVA: 0x0002FF9E File Offset: 0x0002EF9E
		public string[] GetPtrData(string ipString)
		{
			return this.ad.a(true, ipString);
		}

		/// <overloads>Puts an e-mail message or a mail merge job onto waiting list for subsequent processing in bulk mode.</overloads>
		/// <summary>
		/// Puts an e-mail message onto waiting list for subsequent processing in bulk mode.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SendJobs" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" />
		/// </summary>
		/// <param name="tag">Any string the developer wants to assign to <see cref="P:MailBee.SmtpMail.SendMailJob.Tag" /> property of <see cref="T:MailBee.SmtpMail.SendMailJob" />
		/// object created by this method. The developer can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <param name="senderEmail">The e-mail address of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address is taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property.</param>
		/// <param name="recipients">The list of the message recipients. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists.</param>
		/// <remarks>
		/// <para>This method can be used to send out large volumes of messages (in conjunction with <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> method).
		/// The given overload composes a single e-mail message from the current values of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> and <see cref="P:MailBee.SmtpMail.Smtp.DeliveryNotification" /> objects
		/// and then adds it as a job waiting for processing into <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" /> queue. Then,
		/// once <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> method has been called, MailBee starts processing all the jobs
		/// in this queue and sending out all the accompanied e-mails.</para>
		/// <para>Alternatively, if <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> has been called instead of <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" />,
		/// the pending e-mails will be saved as .EML files in MailBee.NET Queue or IIS pickup folder.</para>
		/// <para>To destroy finished jobs instead of placing them in <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> or <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collections,
		/// subscribe to <see cref="E:MailBee.SmtpMail.Smtp.FinishingJob" /> event and set <see cref="P:MailBee.SmtpMail.SmtpFinishingJobEventArgs.KeepIt" /> to <b>false</b>.
		/// This is useful if you're sending a lot of e-mails and do not want to waste memory with e-mails which have already been processed.</para>
		/// <para>Or, you can set <see cref="P:MailBee.SmtpMail.SmtpFinishingJobEventArgs.KeepIt" /> to <b>false</b> for failed messages only (so that you could try them
		/// again later with <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> method. <see cref="E:MailBee.SmtpMail.Smtp.FinishingJob" /> event provides this information so that you can
		/// selectively decide whether you'll need the particular failed or successful message later or not.</para>
		/// <para>Another <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> overload can be used
		/// to enqueue a mail merge job of processing a bulk of similar messages based on a common template and a data table.</para>
		/// <note>You don't need to re-create or reset <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object (which actually contains the message to be added to the job list)
		/// after each call when you're preparing multiple messages. MailBee actually puts a copy of that <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object into the job list.
		/// Thus, you're a free to modify its properties again and it won't affect the copy which is already in the job list.</note>
		/// </remarks>
		/// <example>
		/// This sample adds two e-mails into the jobs queue and then sends them in a batch.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Because SendJobs does not throw exceptions during sending of
		/// 		// individual messages, logging is very useful for debugging.
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Clear();
		///
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret");
		///
		/// 		// Compose the message #1.
		/// 		mailer.From.AsString = "John Doe &lt;jdoe@domain.com&gt;";
		/// 		mailer.To.AsString = "sales@company1.com, Bob &lt;bob@company2.com&gt;";
		/// 		mailer.Subject = "This is subject";
		/// 		mailer.BodyPlainText = "This is body text";
		///
		/// 		// Put the message #1 into the queue. The message will actually be
		/// 		// sent from bounce@domain.com while jdoe@domain.com will appear
		/// 		// in "From:" header of the message.
		/// 		mailer.AddJob(null, "bounce@domain.com", null);
		///
		/// 		// Compose the message #2.
		/// 		mailer.From.AsString = "John Doe &lt;jdoe@domain.com&gt;";
		/// 		mailer.To.AsString = "peter@company.com";
		/// 		mailer.Subject = "This is another subject";
		/// 		mailer.BodyPlainText = "This is another body text";
		///
		/// 		// Put the message #2 into the queue.
		/// 		mailer.AddJob(null, null, null);
		///
		/// 		// Send out the bulk of 2 messages.
		/// 		mailer.SendJobs();
		///
		/// 		// Print the outcome.
		/// 		Console.WriteLine(mailer.JobsSuccessful.Count + " message(s) succeeded");
		/// 		Console.WriteLine(mailer.JobsFailed.Count + " message(s) failed");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim mailer As Smtp = New Smtp
		///
		/// 		' Because SendJobs does not throw exceptions during sending of
		/// 		' individual messages, logging is very useful for debugging.
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Clear()
		///
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret")
		///
		/// 		' Compose the message #1.
		/// 		mailer.From.AsString = "John Doe &lt;jdoe@domain.com&gt;"
		/// 		mailer.To.AsString = "sales@company1.com, Bob &lt;bob@company2.com&gt;"
		/// 		mailer.Subject = "This is subject"
		/// 		mailer.BodyPlainText = "This is body text"
		///
		/// 		' Put the message #1 into the queue. The message will actually be
		/// 		' sent from bounce@domain.com while jdoe@domain.com will appear
		/// 		' in "From:" header of the message.
		/// 		mailer.AddJob(Nothing, "bounce@domain.com", Nothing)
		///
		/// 		' Compose the message #2.
		/// 		mailer.From.AsString = "John Doe &lt;jdoe@domain.com&gt;"
		/// 		mailer.To.AsString = "peter@company.com"
		/// 		mailer.Subject = "This is another subject"
		/// 		mailer.BodyPlainText = "This is another body text"
		///
		/// 		' Put the message #2 into the queue.
		/// 		mailer.AddJob(Nothing, Nothing, Nothing)
		///
		/// 		' Send out the bulk of 2 messages.
		/// 		mailer.SendJobs()
		///
		/// 		' Print the outcome.
		/// 		Console.WriteLine(mailer.JobsSuccessful.Count &amp; " message(s) succeeded")
		/// 		Console.WriteLine(mailer.JobsFailed.Count &amp; " message(s) failed")
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B01 RID: 2817 RVA: 0x0002FFAD File Offset: 0x0002EFAD
		public void AddJob(string tag, string senderEmail, EmailAddressCollection recipients)
		{
			this.ad.c(tag, senderEmail, recipients);
		}

		/// <summary>
		/// Puts the specified e-mail message onto waiting list for subsequent processing in bulk mode. 
		/// </summary>
		/// <param name="tag">Any string the developer wants to assign to <see cref="P:MailBee.SmtpMail.SendMailJob.Tag" /> property of <see cref="T:MailBee.SmtpMail.SendMailJob" />
		/// object created by this method. The developer can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <param name="msg">A reference to the mail message to be sent.</param>
		/// <param name="senderEmail">The e-mail address of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address is taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property.</param>
		/// <param name="recipients">The list of the message recipients. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists.</param>
		/// <remarks>This method is similar to <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection)">AddJob(string, string, EmailAddressCollection)</see> overload but it
		/// takes the mail message to be scheduled from <paramref name="msg" /> parameter rather than from <see cref="P:MailBee.SmtpMail.Smtp.Message" /> property.</remarks>
		/// <note>The effect of this method cannot be achieved by assigning an external <see cref="T:MailBee.Mime.MailMessage" /> object to <see cref="P:MailBee.SmtpMail.Smtp.Message" /> property
		/// and then calling <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection)">AddJob(string, string, EmailAddressCollection)</see> overload. That overload
		/// internally clones <see cref="T:MailBee.Mime.MailMessage" /> object in <see cref="P:MailBee.SmtpMail.Smtp.Message" /> property when adding it into the job list,
		/// and although this approach would work, it could result in performance degradation and excessive memory usage.</note>
		/// <example>
		/// The version of <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection)">AddJob(string, string, EmailAddressCollection)</see> sample which explicitly creates a <see cref="T:MailBee.Mime.MailMessage" /> instance
		/// to add jobs from. This has no practical meaning in this sample but shows how this can be done if for some reason your app already has
		/// <see cref="T:MailBee.Mime.MailMessage" /> objects to be sent and you don't want to set up a message directly through <c>mailer.Message</c> properties.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Because SendJobs does not throw exceptions during sending of
		/// 		// individual messages, logging is very useful for debugging.
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Clear();
		///
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret");
		///
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		// Compose the message #1.
		/// 		msg.From.AsString = "John Doe &lt;jdoe@domain.com&gt;";
		/// 		msg.To.AsString = "sales@company1.com, Bob &lt;bob@company2.com&gt;";
		/// 		msg.Subject = "This is subject";
		/// 		msg.BodyPlainText = "This is body text";
		///
		/// 		// Put the message #1 into the queue. The message will actually be
		/// 		// sent from bounce@domain.com while jdoe@domain.com will appear
		/// 		// in "From:" header of the message.
		/// 		mailer.AddJob(null, msg, "bounce@domain.com", null);
		///
		/// 		// Note that we do re-recreate a MailMessage object. This overload of AddJob actually places
		/// 		// msg itself into the job list, not its copy. For AddJob(string, string, EmailAddressCollection)
		/// 		// overload, that would be different (it makes a snapshot of what's currently in mailer.Message
		/// 		// and puts a copy of mailer.Message object into the job list, not mailer.Message object itself).
		/// 		msg = new MailMessage();
		///
		/// 		// Compose the message #2.
		/// 		msg.From.AsString = "John Doe &lt;jdoe@domain.com&gt;";
		/// 		msg.To.AsString = "peter@company.com";
		/// 		msg.Subject = "This is another subject";
		/// 		msg.BodyPlainText = "This is another body text";
		///
		/// 		// Put the message #2 into the queue.
		/// 		mailer.AddJob(null, msg, null, null);
		///
		/// 		// Send out the bulk of 2 messages.
		/// 		mailer.SendJobs();
		///
		/// 		// Print the outcome.
		/// 		Console.WriteLine(mailer.JobsSuccessful.Count + " message(s) succeeded");
		/// 		Console.WriteLine(mailer.JobsFailed.Count + " message(s) failed");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp()
		///
		/// 		' Because SendJobs does not throw exceptions during sending of
		/// 		' individual messages, logging is very useful for debugging.
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Clear()
		///
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret")
		///
		/// 		Dim msg As New MailMessage()
		///
		/// 		' Compose the message #1.
		/// 		msg.From.AsString = "John Doe &lt;jdoe@domain.com&gt;"
		/// 		msg.To.AsString = "sales@company1.com, Bob &lt;bob@company2.com&gt;"
		/// 		msg.Subject = "This is subject"
		/// 		msg.BodyPlainText = "This is body text"
		///
		/// 		' Put the message #1 into the queue. The message will actually be
		/// 		' sent from bounce@domain.com while jdoe@domain.com will appear
		/// 		' in "From:" header of the message.
		/// 		mailer.AddJob(Nothing, msg, "bounce@domain.com", Nothing)
		///
		/// 		' Note that we do re-recreate a MailMessage object. This overload of AddJob actually places
		/// 		' msg itself into the job list, not its copy. For AddJob(string, string, EmailAddressCollection)
		/// 		' overload, that would be different (it makes a snapshot of what's currently in mailer.Message
		/// 		' and puts a copy of mailer.Message object into the job list, not mailer.Message object itself).
		/// 		msg = New MailMessage()
		///
		/// 		' Compose the message #2.
		/// 		msg.From.AsString = "John Doe &lt;jdoe@domain.com&gt;"
		/// 		msg.[To].AsString = "peter@company.com"
		/// 		msg.Subject = "This is another subject"
		/// 		msg.BodyPlainText = "This is another body text"
		///
		/// 		' Put the message #2 into the queue.
		/// 		mailer.AddJob(Nothing, msg, Nothing, Nothing)
		///
		/// 		' Send out the bulk of 2 messages.
		/// 		mailer.SendJobs()
		///
		/// 		' Print the outcome.
		/// 		Console.WriteLine(mailer.JobsSuccessful.Count &amp; " message(s) succeeded")
		/// 		Console.WriteLine(mailer.JobsFailed.Count &amp; " message(s) failed")
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B02 RID: 2818 RVA: 0x0002FFBD File Offset: 0x0002EFBD
		public void AddJob(string tag, MailMessage msg, string senderEmail, EmailAddressCollection recipients)
		{
			this.ad.a(tag, msg, senderEmail, recipients);
		}

		/// <summary>
		/// Puts the e-mail message stored in an .EML file onto waiting list for subsequent processing in bulk mode. 
		/// </summary>
		/// <param name="tag">Any string the developer wants to assign to <see cref="P:MailBee.SmtpMail.SendMailJob.Tag" /> property of <see cref="T:MailBee.SmtpMail.SendMailJob" />
		/// object created by this method. The developer can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <param name="msgFilename">The filename of the .EML file containing the e-mail message to be sent.</param>
		/// <param name="preferXSenderXReceiver">Denotes if "X-Sender" and "X-Receiver" message headers have priority over any other method
		/// of specifying sender and recipients for this message. Has no effect if "X-Sender" and "X-Receiver" headers are not set in the message file.</param>
		/// <param name="senderEmail">The e-mail address of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address is taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property. Ignored if <paramref name="preferXSenderXReceiver" /> is <b>true</b> and the message includes "X-Sender" header.</param>
		/// <param name="recipients">The list of the message recipients. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists. Ignored if <paramref name="preferXSenderXReceiver" /> is <b>true</b> and the message includes at least one "X-Receiver" header.</param>
		/// <remarks>
		/// <para>This method is useful if you want to implement some kind of background mail queue. E-mails themselves can be created
		/// using other tools or with <see cref="M:MailBee.SmtpMail.Smtp.SubmitToPickupFolder(System.String,System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Boolean)" /> method. <see cref="M:MailBee.SmtpMail.Smtp.SubmitToPickupFolder(System.String,System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Boolean)" /> method can create
		/// .EML files with "X-Sender" and "X-Receiver" headers so that it's possible to implement scenarios when an e-mail needs to be sent
		/// from/to addresses different from its From/To/CC/BCC.</para>
		/// <note>This overload is different from <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,MailBee.Mime.MailMessage,System.String,MailBee.Mime.EmailAddressCollection)" /> (it accepts
		/// <see cref="T:MailBee.Mime.MailMessage" /> as a parameter) in the way it uses memory. The current overload (which takes just a filename of the e-mail message) does NOT internally call
		/// <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" /> to get the message in memory from the file and put it onto the waiting queue as a job. Instead, it loads the message
		/// into memory only when the job actually gets processed. Thus, if you added 100 e-mails as <see cref="T:MailBee.Mime.MailMessage" /> objects, all 100 will consume memory before
		/// they start to get sent. However, if you added 100 e-mails as files, the job list will contain just 100 filenames, not actual messages. The messages will be loaded
		/// and processed one-by-one and memory usage will be substantially lower. Of course, if you're using multi-threaded processing jobs, multiple messages will be
		/// processed simultaneously (and thus occupy more memory) but you'll still have significant memory usage benefit if number of threads
		/// is less than the number of messages in the queue.</note>
		/// <para>The note above does not apply to mail merge over database jobs. In that case, each e-mail is generated on the fly when it gets sent (not when the mail merge job
		/// is created). E-mails generated with mail merge over database
		/// do not occupy more memory than required in order to send out a single e-mail (or several e-mails in case of multi-threading).</para>
		/// </remarks>
		/// <example>
		/// <para>This sample implements a very simple e-mail queue dispatcher which drops a couple of e-mail files in a folder first,
		/// and then sends out all e-mail files in a folder. E-mails are save to and then taken from "C:\Queue\Pickup" folder. For successful e-mails,
		/// .EML file is then removed, for failed e-mails - moved to "C:\Queue\Bad" folder.</para>
		/// <note>For a more advanced sample which can be used as a production level queue dispatcher,
		/// download <b>MailBee.NET Queue</b> from AfterLogic web site.</note>
		/// <code lang="C#">
		/// using System;
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// Reports readiness to start sending an e-mail.
		/// 	static void mailer_SendingMessage(object sender, SmtpSendingMessageEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the e-mail which is about to be sent.
		/// 		Console.WriteLine(e.MailMessage.Filename + " WILL BE SENT");
		/// 	}
		///
		/// 	// Reports successful attempt of sending e-mail.
		/// 	static void mailer_MessageSent(object sender, SmtpMessageSentEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the successful e-mail.
		/// 		Console.WriteLine(e.MailMessage.Filename + " SUCCEEDED");
		/// 		File.Delete(e.MailMessage.Filename);
		/// 	}
		///
		/// 	// Reports failed attempt of sending e-mail.
		/// 	static void mailer_MessageNotSent(object sender, SmtpMessageNotSentEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the failed e-mail.
		/// 		Console.WriteLine(e.MailMessage.Filename + " FAILED");
		/// 		File.Move(e.MailMessage.Filename, Path.Combine(BadFolder, Path.GetFileName(e.MailMessage.Filename)));
		/// 	}
		///
		/// 	const string PickupFolder = @"C:\Queue\Pickup";
		/// 	const string BadFolder = @"C:\Queue\Bad";
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// For demo purposes, submit a couple of e-mails so that we would have something to send out.
		/// 		// Show diffenent cases. First message is a bit advanced, it has different From and "real From"
		/// 		// (which is usually used to send bounces to a special address). Second one is simpler.
		/// 		mailer.Message.From.AsString = "John Doe &lt;jdoe@domain.com&gt;";
		/// 		mailer.Message.To.AsString = "Alice &lt;alice@server.com&gt;";
		/// 		mailer.Message.Subject = "Subject #1";
		/// 		mailer.Message.BodyPlainText = "Text #1";
		/// 		mailer.SubmitToPickupFolder(PickupFolder, null, "bounce@domain.com", (string)null, false);
		///
		/// 		mailer.Message.From.AsString = "John Doe &lt;jdoe@domain.com&gt;";
		/// 		mailer.Message.To.AsString = "Bob &lt;bob@domain.com&gt;, Bill Smith &lt;bill@company.com&gt;";
		/// 		mailer.Message.Subject = "Subject #2";
		/// 		mailer.Message.BodyPlainText = "Text #2";
		/// 		mailer.SubmitToPickupFolder(PickupFolder, false);
		///
		/// 		// Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		// and increase performance. Note that not all SMTP servers support many incoming connections
		/// 		// from a single IP address (each worker thread may create its own connection).
		///
		/// 		// mailer.MaxThreadCount = -1;
		///
		/// 		// Subscribe to events to track send bulk mail progress.
		/// 		mailer.SendingMessage += new SmtpSendingMessageEventHandler(mailer_SendingMessage);
		/// 		mailer.MessageSent += new SmtpMessageSentEventHandler(mailer_MessageSent);
		/// 		mailer.MessageNotSent += new SmtpMessageNotSentEventHandler(mailer_MessageNotSent);
		///
		/// 		// Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe@domain.com", "secret");
		///
		/// 		// Note that by default if a message is intended to multiple recipients
		/// 		// (message #2 in this sample) and at least one of them succeeds, the entire
		/// 		// message succeeds. To change this behavior, uncomment the line below.
		///
		/// 		// mailer.SmtpServers[0].AllowRefusedRecipients = false;
		///
		/// 		// Uncomment next line if ESMTP CHUNKING causes problems with your server (usually, with MS Exchange).
		/// 		// mailer.SmtpServers[0].SmtpOptions = ExtendedSmtpOptions.NoChunking;
		///
		/// 		DirectoryInfo dirInfo = new DirectoryInfo(PickupFolder);
		/// 		FileInfo[] fileInfos = dirInfo.GetFiles("*.eml");
		/// 		foreach (FileInfo info in fileInfos)
		/// 		{
		/// 			// Remember the filename but don't actually load the message file at the moment.
		/// 			// If the message file overrides sender and recipients in From/To/CC/BCC by having X-Sender or
		/// 			// X-Receiver in the headers, honor this by setting preferXSenderXReceiver to true.
		/// 			mailer.AddJob(null, info.FullName, true, null, null);
		/// 		}
		///
		/// 		// Dispatch the queue.
		/// 		mailer.SendJobs();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Reports readiness to start sending an e-mail.
		/// 	Private Shared Sub mailer_SendingMessage(ByVal sender As Object, ByVal e As SmtpSendingMessageEventArgs)
		/// 		' Display e-mail address of the e-mail which is about to be sent.
		/// 		Console.WriteLine(Convert.ToString(e.MailMessage.Filename) &amp; " WILL BE SENT")
		/// 	End Sub
		///
		/// 	' Reports successful attempt of sending e-mail.
		/// 	Private Shared Sub mailer_MessageSent(ByVal sender As Object, ByVal e As SmtpMessageSentEventArgs)
		/// 		' Display e-mail address of the successful e-mail.
		/// 		Console.WriteLine(Convert.ToString(e.MailMessage.Filename) &amp; " SUCCEEDED")
		/// 		File.Delete(e.MailMessage.Filename)
		/// 	End Sub
		///
		/// 	' Reports failed attempt of sending e-mail.
		/// 	Private Shared Sub mailer_MessageNotSent(ByVal sender As Object, ByVal e As SmtpMessageNotSentEventArgs)
		/// 		' Display e-mail address of the failed e-mail.
		/// 		Console.WriteLine(Convert.ToString(e.MailMessage.Filename) &amp; " FAILED")
		/// 		File.Move(e.MailMessage.Filename, Path.Combine(BadFolder, Path.GetFileName(e.MailMessage.Filename)))
		/// 	End Sub
		///
		/// 	Const PickupFolder As String = "C:\Queue\Pickup"
		/// 	Const BadFolder As String = "C:\Queue\Bad"
		///
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp()
		///
		/// 		' Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' For demo purposes, submit a couple of e-mails so that we would have something to send out.
		/// 		' Show diffenent cases. First message is a bit advanced, it has different From and "real From"
		/// 		' (which is usually used to send bounces to a special address). Second one is simpler.
		/// 		mailer.Message.From.AsString = "John Doe &lt;jdoe@domain.com&gt;"
		/// 		mailer.Message.[To].AsString = "Alice &lt;alice@server.com&gt;"
		/// 		mailer.Message.Subject = "Subject #1"
		/// 		mailer.Message.BodyPlainText = "Text #1"
		/// 		mailer.SubmitToPickupFolder(PickupFolder, Nothing, "bounce@domain.com", _
		/// 		 DirectCast(Nothing, String), False)
		///
		/// 		mailer.Message.From.AsString = "John Doe &lt;jdoe@domain.com&gt;"
		/// 		mailer.Message.[To].AsString = "Bob &lt;bob@domain.com&gt;, Bill Smith &lt;bill@company.com&gt;"
		/// 		mailer.Message.Subject = "Subject #2"
		/// 		mailer.Message.BodyPlainText = "Text #2"
		/// 		mailer.SubmitToPickupFolder(PickupFolder, False)
		///
		/// 		' Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		' and increase performance. Note that not all SMTP servers support many incoming connections
		/// 		' from a single IP address (each worker thread may create its own connection).
		///
		/// 		' mailer.MaxThreadCount = -1;
		///
		/// 		' Subscribe to events to track send bulk mail progress.
		/// 		AddHandler mailer.SendingMessage, New SmtpSendingMessageEventHandler(AddressOf mailer_SendingMessage)
		/// 		AddHandler mailer.MessageSent, New SmtpMessageSentEventHandler(AddressOf mailer_MessageSent)
		/// 		AddHandler mailer.MessageNotSent, New SmtpMessageNotSentEventHandler(AddressOf mailer_MessageNotSent)
		///
		/// 		' Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe@domain.com", "secret")
		///
		/// 		' Note that by default if a message is intended to multiple recipients
		/// 		' (message #2 in this sample) and at least one of them succeeds, the entire
		/// 		' message succeeds. To change this behavior, uncomment the line below.
		///
		/// 		' mailer.SmtpServers(0).AllowRefusedRecipients = false
		///
		/// 		' Uncomment next line if ESMTP CHUNKING causes problems with your server (usually, with MS Exchange).
		/// 		' mailer.SmtpServers(0).SmtpOptions = ExtendedSmtpOptions.NoChunking
		///
		/// 		Dim dirInfo As New DirectoryInfo(PickupFolder)
		/// 		Dim fileInfos As FileInfo() = dirInfo.GetFiles("*.eml")
		/// 		For Each info As FileInfo In fileInfos
		/// 			' Remember the filename but don't actually load the message file at the moment.
		/// 			' If the message file overrides sender and recipients in From/To/CC/BCC by having X-Sender or
		/// 			' X-Receiver in the headers, honor this by setting preferXSenderXReceiver to true.
		/// 			mailer.AddJob(Nothing, info.FullName, True, Nothing, Nothing)
		/// 		Next
		///
		/// 		' Dispatch the queue.
		/// 		mailer.SendJobs()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B03 RID: 2819 RVA: 0x0002FFCF File Offset: 0x0002EFCF
		public void AddJob(string tag, string msgFilename, bool preferXSenderXReceiver, string senderEmail, EmailAddressCollection recipients)
		{
			this.ad.a(tag, msgFilename, preferXSenderXReceiver, senderEmail, recipients);
		}

		/// <summary>
		/// Puts a "mail merge over database" job onto waiting list for subsequent processing in bulk mode.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />
		/// </summary>
		/// <param name="tag">Any string the developer wants to assign to <see cref="P:MailBee.SmtpMail.SendMailJob.Tag" /> property of <see cref="T:MailBee.SmtpMail.SendMailJob" />
		/// object created by this method. The developer can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <param name="senderEmailPattern">The e-mail address template of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address template will be taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property.</param>
		/// <param name="recipientsPattern">The e-mail address template of the recipients list. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list will be constructed via merge of <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> patterns with actual values from the data source.
		/// </param>
		/// <param name="mergeTable">The data source for mail merge.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="mergeTable" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>This method allows the application to schedule mail merge over database for subsequent processing with
		/// <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" />, <see cref="M:MailBee.SmtpMail.Smtp.BeginSendJobs(System.AsyncCallback,System.Object)" />, or <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> method.</para>
		/// <note>To perform mail merge immediately rather than schedule it, use <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> method.</note>
		/// <note>This method is not available in .NET Core and UWP editions.</note>
		/// <para>The mail merge requirements:
		/// <list type="bullet">
		/// <item><description>The template of e-mail to be merged with <paramref name="mergeTable" /> data
		/// must be specified in <see cref="P:MailBee.SmtpMail.Smtp.Message" /> property. Normally, <see cref="P:MailBee.SmtpMail.Smtp.Message" />
		/// property specifies the e-mail message to be sent out by <see cref="T:MailBee.SmtpMail.Smtp" /> object.
		/// In the case of mail merge, this e-mail message is considered as a template where
		/// <i>##Column_Name##</i> patterns will be replaced with the actual data from database
		/// table rows during the mail merge process.</description></item>
		/// <item><description><see cref="P:MailBee.SmtpMail.DeliveryNotificationOptions.TrackingID">Smtp.DeliveryNotification.TrackingID</see>
		/// may also contain a pattern if desired. Thus, it's possible to automatically assign unique tracking ID
		/// to the each message sent during mail merge and then receive this ID with bounced messages.</description></item>
		/// <item><description><paramref name="mergeTable" /> must be the data source containing all the data rows for which e-mails should be generated and sent; typically, this
		/// data source is a result of SQL query.</description></item>
		/// <item><description>Names of columns of <paramref name="mergeTable" /> must match pattern names
		/// in the e-mail template. For instance, if there is <c>Email</c> column in the data table and
		/// the developer wishes to make values from this column appear in resulting e-mails,
		/// then the e-mail template must contain <i>##Email##</i> string in the places where the e-mail
		/// address needs to be placed. Patterns are case-sensitive! For instance, if data table column name is <c>Email</c>,
		/// only <i>##Email##</i> pattern will be replaced with the column value. <i>##email##</i> and <i>##EMAIL##</i> patterns
		/// will be left intact.</description></item>
		/// <item><description><paramref name="senderEmailPattern" /> can be left null. However,
		/// if resulting e-mails should actually be sent from another e-mail address (for instance,
		/// resulting e-mails have <i>newsletter@domain.com</i> in "From:" field while
		/// you wish to send them from <i>"bounces@domain.com"</i>), then it's required
		/// to specify <paramref name="senderEmailPattern" />. It can contain a pattern
		/// (e.g. <c>##Something##</c>) or refer to the actual value (e.g. <c>from@company.com</c>).</description></item>
		/// <item><description><paramref name="recipientsPattern" /> have the same meaning
		/// for specifying the actual recipients as <paramref name="senderEmailPattern" /> -
		/// for the actual sender. For instance, to set the pattern which will take the
		/// 1st recipient's e-mail address from <c>Email</c> field of the data table while
		/// the 2nd recipient's email address is hard-coded, pass the following as
		/// <paramref name="recipientsPattern" /> value:
		/// <c>new EmailAddressCollection("##Email##, archive-copy@company.com")</c>.</description></item>
		/// <item><description>Setting <paramref name="tag" /> to non-empty value helps to distinguish the current mail merge
		/// from other jobs if there are any. This is useful if the application submits and processes multiple jobs and
		/// the developer wants to track processing of each job separately. Jobs tags also appear in the log if logging is enabled.</description></item>
		/// </list>
		/// </para>
		/// <para>Calling this overload is equivalent to calling <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable,System.Object,System.Boolean,System.Boolean)" />
		/// with <i>mergeRowIndices</i> set to null, <i>keepProducedJobs</i> set to <b>true</b>, and <i>keepMergedData</i> set to <b>false</b>.</para>
		/// </remarks>
		/// <example>
		/// This console sample sends out 2 newsletters based on the same database table and different e-mail templates.
		/// Both newsletters are sent out from the same sender to the same recipients.
		/// The first newsletter is more complex and may contain attachments. The second newsletter is simpler.
		/// <code lang="C#">
		/// using System;
		/// using System.Data;
		/// using System.Data.OleDb;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// Occurs when an e-mail message is ready to be sent.
		/// 	static void mailer_SendingMessage(object sender, SmtpSendingMessageEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the e-mail to be sent.
		/// 		Console.WriteLine(e.MergeTable.Rows[e.MergeRowIndex]["Email"] + " of '" + e.Tag + "'");
		///
		/// 		// You can also subscribe to events like MergingMessage, MessageSent, MessageNotSent
		/// 		// to keep the detailed track of mail merge progress.
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		// and increase performance. Note that not all SMTP servers support this.
		///
		/// 		// mailer.MaxThreadCount = -1;
		///
		/// 		// Subscribe to event to track send bulk mail progress.
		/// 		mailer.SendingMessage += new SmtpSendingMessageEventHandler(mailer_SendingMessage);
		///
		/// 		// Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret");
		///
		/// 		// Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;";
		/// 		mailer.Message.To.AsString = "##Name## &lt;##Email##&gt;";
		/// 		mailer.Message.Subject = "Our newsletter";
		///
		/// 		// Setup DSN template for mail merge. In particular, this can be useful
		/// 		// to track bounced messages which may come back from some addresses after
		/// 		// sending bulk mail out. If the SMTP server does not support DSN, this
		/// 		// setting will be ignored.
		/// 		mailer.DeliveryNotification.TrackingID = "##ID##-N";
		///
		/// 		// Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;";
		///
		/// 		// Setup template for adding file attachments upon the specified path.
		/// 		// In this sample, the path to attachment files will be constructed as
		/// 		// "C:\" + DatabaseRecordField("Doc_path").
		/// 		mailer.Message.Merge.AddAttachmentPattern(@"C:\##Doc_path##");
		///
		/// 		// Make outgoing e-mails UTF-8 to allow content in any language.
		/// 		mailer.Message.Charset = "UTF-8";
		///
		/// 		// Tell MailBee to generate alternative plain-text version
		/// 		// of each e-mail automatically.
		/// 		mailer.Message.Builder.HtmlToPlainMode = HtmlToPlainAutoConvert.IfHtml;
		///
		/// 		// Specify database connection string (it may be different in your case).
		/// 		string connParams = @"Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;";
		///
		/// 		DataTable table = new DataTable();
		///
		/// 		// Connect to the database and populate mail merge job to-do list with
		/// 		// the data from "mailing_list" table.
		/// 		using (OleDbConnection conn = new OleDbConnection(connParams))
		/// 		{
		/// 			// Open the connection and get the data.
		/// 			OleDbCommand command = new OleDbCommand("SELECT * FROM mailing_list", conn);
		/// 			conn.Open();
		/// 			OleDbDataAdapter adapter = new OleDbDataAdapter();
		/// 			adapter.SelectCommand = command;
		/// 			adapter.Fill(table);
		///
		/// 			// Create a job which is the following task for MailBee: perform mail merge
		/// 			// of a newsletter template with data rows of the specified data table and
		/// 			// send out each resulting e-mail to its intended recipients.
		/// 			mailer.AddJob("Newsletter #1", null, null, table);
		///
		/// 			// Change template parameters for another newsletter.
		/// 			mailer.Message.Subject = "Newsletter update";
		///
		/// 			// Setup DSN template for mail merge. In particular, this can be useful
		/// 			// to track bounced messages which may come back from some addresses after
		/// 			// sending bulk mail out. If the SMTP server does not support DSN, this
		/// 			// setting will be ignored.
		/// 			mailer.DeliveryNotification.TrackingID = "##ID##-NU";
		///
		/// 			// Setup HTML body template.
		/// 			mailer.Message.BodyHtmlText = "&lt;html&gt;Please disregard the newsletter you just received.&lt;/html&gt;";
		///
		/// 			// If we do not want attachments in second newsletter, remove the pattern.
		/// 			mailer.Message.Merge.ClearAttachmentPatterns();
		///
		/// 			// Create a job of sending another newsletter to the same recipients.
		/// 			mailer.AddJob("Newsletter #2", null, null, table);
		/// 		}
		///
		/// 		// Run the jobs. The actual mail merge takes place here.
		/// 		mailer.SendJobs();
		/// 		Console.WriteLine();
		///
		/// 		// Report results (row indices in the data table) to the console.
		/// 		if (mailer.JobsFailed.Count == 0)
		/// 		{
		/// 			Console.WriteLine("Both newsletters have been sent out without any errors.");
		/// 		}
		/// 		else
		/// 		{
		/// 			if (mailer.JobsSuccessful.Count == 0)
		/// 			{
		/// 				Console.WriteLine("All newsletter e-mails failed to be sent.");
		/// 			}
		/// 			else
		/// 			{
		/// 				Console.WriteLine("Not all newsletter e-mails have been sent.");
		/// 				Console.WriteLine();
		///
		/// 				Console.WriteLine("Successful rows (Our newsletter): ");
		/// 				Console.WriteLine(mailer.JobsSuccessful.GetIndicesAsString(table, "Newsletter #1"));
		/// 				Console.WriteLine();
		///
		/// 				Console.WriteLine("Failed rows (Our newsletter): ");
		/// 				Console.WriteLine(mailer.JobsFailed.GetIndicesAsString(table, "Newsletter #1"));
		/// 				Console.WriteLine();
		///
		/// 				Console.WriteLine("Successful rows (Newsletter update): ");
		/// 				Console.WriteLine(mailer.JobsSuccessful.GetIndicesAsString(table, "Newsletter #2"));
		/// 				Console.WriteLine();
		///
		/// 				Console.WriteLine("Failed rows (Newsletter update): ");
		/// 				Console.WriteLine(mailer.JobsFailed.GetIndicesAsString(table, "Newsletter #2"));
		/// 			}
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Data
		/// Imports System.Data.OleDb
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Occurs when an e-mail message is ready to be sent.
		/// 	Shared Sub mailer_SendingMessage(ByVal sender As Object, ByVal e As SmtpSendingMessageEventArgs)
		/// 		' Display e-mail address of the e-mail to be sent.
		/// 		Console.WriteLine(e.MergeTable.Rows(e.MergeRowIndex)("Email") &amp; " of '" &amp; e.Tag &amp; "'")
		///
		/// 		' You can also subscribe to events like MergingMessage, MessageSent, MessageNotSent
		/// 		' to keep the detailed track of mail merge progress.
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim mailer As Smtp = New Smtp
		///
		/// 		' Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		' and increase performance. Note that not all SMTP servers support this.
		///
		/// 		' mailer.MaxThreadCount = -1;
		///
		/// 		' Subscribe to event to track send bulk mail progress.
		/// 		AddHandler mailer.SendingMessage, AddressOf mailer_SendingMessage
		///
		/// 		' Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret")
		///
		/// 		' Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;"
		/// 		mailer.Message.To.AsString = "##Name## &lt;##Email##&gt;"
		/// 		mailer.Message.Subject = "Our newsletter"
		///
		/// 		' Setup DSN template for mail merge. In particular, this can be useful
		/// 		' to track bounced messages which may come back from some addresses after
		/// 		' sending bulk mail out. If the SMTP server does not support DSN, this
		/// 		' setting will be ignored.
		/// 		mailer.DeliveryNotification.TrackingID = "##ID##-N"
		///
		/// 		' Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;"
		///
		/// 		' Setup template for adding file attachments upon the specified path.
		/// 		' In this sample, the path to attachment files will be constructed as
		/// 		' "C:\" + DatabaseRecordField("Doc_path").
		/// 		mailer.Message.Merge.AddAttachmentPattern("C:\##Doc_path##")
		///
		/// 		' Make outgoing e-mails UTF-8 to allow content in any language.
		/// 		mailer.Message.Charset = "UTF-8"
		///
		/// 		' Tell MailBee to generate alternative plain-text version
		/// 		' of each e-mail automatically.
		/// 		mailer.Message.Builder.HtmlToPlainMode = HtmlToPlainAutoConvert.IfHtml
		///
		/// 		' Specify database connection string (it may be different in your case).
		/// 		Dim connParams As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;"
		///
		/// 		Dim table As DataTable = New DataTable
		///
		/// 		' Connect to the database and populate mail merge job to-do list with
		/// 		' the data from "mailing_list" table.
		/// 		Dim conn As OleDbConnection
		/// 		Try
		/// 			conn = New OleDbConnection(connParams)
		/// 			' Open the connection and get the data.
		/// 			Dim command As OleDbCommand = New OleDbCommand("SELECT * FROM mailing_list", conn)
		/// 			conn.Open()
		/// 			Dim adapter As OleDbDataAdapter = New OleDbDataAdapter
		/// 			adapter.SelectCommand = command
		/// 			adapter.Fill(table)
		///
		/// 			' Create a job which is the following task for MailBee: perform mail merge
		/// 			' of a newsletter template with data rows of the specified data table and
		/// 			' send out each resulting e-mail to its intended recipients.
		/// 			mailer.AddJob("Newsletter #1", Nothing, Nothing, table)
		///
		/// 			' Change template parameters for another newsletter.
		/// 			mailer.Message.Subject = "Newsletter update"
		///
		/// 			' Setup DSN template for mail merge. In particular, this can be useful
		/// 			' to track bounced messages which may come back from some addresses after
		/// 			' sending bulk mail out. If the SMTP server does not support DSN, this
		/// 			' setting will be ignored.
		/// 			mailer.DeliveryNotification.TrackingID = "##ID##-NU"
		///
		/// 			' Setup HTML body template.
		/// 			mailer.Message.BodyHtmlText = "&lt;html&gt;Please disregard the newsletter you just received.&lt;/html&gt;"
		///
		/// 			' If we do not want attachments in second newsletter, remove the pattern.
		/// 			mailer.Message.Merge.ClearAttachmentPatterns()
		///
		/// 			' Create a job of sending another newsletter to the same recipients.
		/// 			mailer.AddJob("Newsletter #2", Nothing, Nothing, table)
		///
		/// 		Finally
		/// 			If Not conn Is Nothing Then
		/// 				conn.Close()
		/// 			End If
		/// 		End Try
		///
		/// 		' Run the jobs. The actual mail merge takes place here.
		/// 		mailer.SendJobs()
		/// 		Console.WriteLine()
		///
		/// 		' Report results (row indices in the data table) to the console.
		/// 		If mailer.JobsFailed.Count = 0 Then
		/// 			Console.WriteLine("Both newsletters have been sent out without any errors.")
		/// 		Else
		/// 			If mailer.JobsSuccessful.Count = 0 Then
		/// 				Console.WriteLine("All newsletter e-mails failed to be sent.")
		/// 			Else
		/// 				Console.WriteLine("Not all newsletter e-mails have been sent.")
		/// 				Console.WriteLine()
		///
		/// 				Console.WriteLine("Successful rows (Our newsletter): ")
		/// 				Console.WriteLine(mailer.JobsSuccessful.GetIndicesAsString(table, "Newsletter #1"))
		/// 				Console.WriteLine()
		///
		/// 				Console.WriteLine("Failed rows (Our newsletter): ")
		/// 				Console.WriteLine(mailer.JobsFailed.GetIndicesAsString(table, "Newsletter #1"))
		/// 				Console.WriteLine()
		///
		/// 				Console.WriteLine("Successful rows (Newsletter update): ")
		/// 				Console.WriteLine(mailer.JobsSuccessful.GetIndicesAsString(table, "Newsletter #2"))
		/// 				Console.WriteLine()
		///
		/// 				Console.WriteLine("Failed rows (Newsletter update): ")
		/// 				Console.WriteLine(mailer.JobsFailed.GetIndicesAsString(table, "Newsletter #2"))
		/// 			End If
		/// 		End If
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B04 RID: 2820 RVA: 0x0002FFE3 File Offset: 0x0002EFE3
		public void AddJob(string tag, string senderEmailPattern, EmailAddressCollection recipientsPattern, DataTable mergeTable)
		{
			this.ad.a(tag, senderEmailPattern, recipientsPattern, mergeTable, null);
		}

		/// <summary>
		/// Puts a "mail merge over database" job onto waiting list for subsequent processing in bulk mode.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />
		/// </summary>
		/// <param name="tag">Any string the developer wants to assign to <see cref="P:MailBee.SmtpMail.SendMailJob.Tag" /> property of <see cref="T:MailBee.SmtpMail.SendMailJob" />
		/// object created by this method. The developer can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <param name="senderEmailPattern">The e-mail address template of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address template will be taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property.</param>
		/// <param name="recipientsPattern">The e-mail address template of the recipients list. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list will be constructed via merge of <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> patterns with actual values from the data source.
		/// </param>
		/// <param name="mergeDataReader">The data source for mail merge, such as <see cref="T:System.Data.SqlClient.SqlDataReader" />.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="mergeDataReader" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>This overload is similar to <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />.
		/// <note>This method is not available in .NET Core and UWP editions.</note>
		/// </remarks>
		/// <example>
		/// <code lang="C#">
		/// using System;
		/// using System.Data;
		/// using System.Data.SqlClient;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// Reports successful attempt of sending e-mail.
		/// 	static void mailer_MessageSent(object sender, SmtpMessageSentEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the successful e-mail.
		/// 		// We assume field #0 is ID, field #1 is Email, etc.
		/// 		string email = e.MergeDataReaderRowValues[1].ToString();
		/// 		Console.WriteLine(string.Format("{0} SUCCEEDED", email));
		/// 	}
		///
		/// 	// Reports failed attempt of sending e-mail.
		/// 	static void mailer_MessageNotSent(object sender, SmtpMessageNotSentEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the failed e-mail.
		/// 		// We assume field #0 is ID, field #1 is Email, etc.
		/// 		string email = e.MergeDataReaderRowValues[1].ToString();
		/// 		Console.WriteLine(string.Format("{0} FAILED", email));
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// By the way, you can pass the license key directly in the constructor.
		/// 		Smtp mailer = new Smtp("MN100-0123456789ABCDEF-0123");
		///
		/// 		// Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// Uncomment the line below to use unlimited number of worker threads (up to 60) and increase performance.
		/// 		// Note that not all SMTP servers will support so many incoming connections (each thread creates its own).
		///
		/// 		// mailer.MaxThreadCount = -1;
		///
		/// 		// Subscribe to events to track send bulk mail progress.
		/// 		mailer.MessageSent += new SmtpMessageSentEventHandler(mailer_MessageSent);
		/// 		mailer.MessageNotSent += new SmtpMessageNotSentEventHandler(mailer_MessageNotSent);
		///
		/// 		// Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe@domain.com", "secret");
		///
		/// 		// Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;";
		/// 		mailer.Message.To.AsString = "##Name## &lt;##Email##&gt;";
		/// 		mailer.Message.Subject = "Our Oct/2013 newsletter";
		///
		/// 		// Setup DSN template for mail merge. In particular, this can be useful
		/// 		// to track bounced messages which may come back from some addresses after
		/// 		// sending bulk mail out. If the SMTP server does not support DSN, this
		/// 		// setting will be ignored.
		/// 		mailer.DeliveryNotification.TrackingID = "Oct2013_##ID##";
		///
		/// 		// Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "##HTML_body##";
		///
		/// 		// For a change, setup plain-text body template. In other samples, we set HTML body only
		/// 		// and let MailBee create plain-text version.
		/// 		mailer.Message.BodyPlainText = "##Plain_body##";
		///
		/// 		// Make outgoing e-mails UTF-8 to allow content in any language.
		/// 		mailer.Message.Charset = "UTF-8";
		///
		/// 		// The app will take care of plain-text version. MailBee shouldn't do it.
		/// 		mailer.Message.Builder.HtmlToPlainMode = HtmlToPlainAutoConvert.Never;
		///
		/// 		// Specify database connection string (it may be different in your case).
		/// 		string connParams = @"server=(local)\SQLEXPRESS;Initial Catalog=afterlogic;Integrated Security=True";
		///
		/// 		using (SqlConnection conn = new SqlConnection(connParams))
		/// 		{
		/// 			conn.Open();
		/// 			using (SqlCommand command = conn.CreateCommand())
		/// 			{
		/// 				// The 'newsletter' table or query must have these fields:
		/// 				// #0: ID (int)
		/// 				// #1: Email (nvarchar)
		/// 				// #2: Name (nvarchar)
		/// 				// #3: Plain_body (nvarchar)
		/// 				// #4; HTML_body (nvarchar)
		/// 				// Table row example: 15, "jdoe@domain.com", "John", "Some text", "&lt;html&gt;Some&amp;nbsp;text&lt;/html&gt;".
		/// 				command.CommandText = "SELECT * FROM newsletter";
		///
		/// 				// Populate mail merge job to-do list with from the specified table.
		/// 				using (SqlDataReader reader = command.ExecuteReader())
		/// 				{
		/// 					// Submit the job to MailBee.
		/// 					mailer.AddJob(null, null, null, reader);
		///
		/// 					// Run the job. The actual mail merge takes place here.
		/// 					mailer.SendJobs();
		///
		/// 					Console.WriteLine();
		///
		/// 					// Report results (row indices in the data table) to the console.
		/// 					if (mailer.JobsFailed.Count == 0)
		/// 					{
		/// 						Console.WriteLine(
		/// 							"All of the rows of the table have been processed and sent as e-mails.");
		/// 					}
		/// 					else
		/// 					{
		/// 						if (mailer.JobsSuccessful.Count == 0)
		/// 						{
		/// 							Console.WriteLine(
		/// 								"None of the rows of the table has been processed and sent as e-mail.");
		/// 						}
		/// 						else
		/// 						{
		/// 							Console.WriteLine(
		/// 								"Not all rows of the table have been processed and sent as e-mails.");
		/// 							Console.WriteLine();
		///
		/// 							Console.WriteLine("Successful rows count: " +
		/// 								mailer.JobsSuccessful.Count.ToString());
		/// 							Console.WriteLine();
		///
		/// 							Console.WriteLine("Failed rows count: " +
		/// 								mailer.JobsFailed.Count.ToString());
		/// 						}
		/// 						Console.WriteLine();
		///
		/// 						mailer.JobsSuccessful.Clear();
		/// 						mailer.JobsFailed.Clear();
		/// 					}
		/// 				}
		/// 			}
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.Data
		/// Imports System.Data.SqlClient
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Reports successful attempt of sending e-mail.
		/// 	Private Shared Sub mailer_MessageSent(sender As Object, e As SmtpMessageSentEventArgs)
		/// 		' Display e-mail address of the successful e-mail.
		/// 		' We assume field #0 is ID, field #1 is Email, etc.
		/// 		Dim email As String = e.MergeDataReaderRowValues(1).ToString()
		/// 		Console.WriteLine(String.Format("{0} SUCCEEDED", email))
		/// 	End Sub
		///
		/// 	' Reports failed attempt of sending e-mail.
		/// 	Private Shared Sub mailer_MessageNotSent(sender As Object, e As SmtpMessageNotSentEventArgs)
		/// 		' Display e-mail address of the failed e-mail.
		/// 		' We assume field #0 is ID, field #1 is Email, etc.
		/// 		Dim email As String = e.MergeDataReaderRowValues(1).ToString()
		/// 		Console.WriteLine(String.Format("{0} FAILED", email))
		/// 	End Sub
		///
		/// 	Shared Sub Main(args As String())
		/// 		' By the way, you can pass the license key directly in the constructor.
		/// 		Dim mailer As New Smtp("MN100-0123456789ABCDEF-0123")
		///
		/// 		' Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' Uncomment the line below to use unlimited number of worker threads (up to 60) and increase performance.
		/// 		' Note that not all SMTP servers will support so many incoming connections (each thread creates its own).
		///
		/// 		' mailer.MaxThreadCount = -1;
		///
		/// 		' Subscribe to events to track send bulk mail progress.
		/// 		mailer.MessageSent += New SmtpMessageSentEventHandler(AddressOf mailer_MessageSent)
		/// 		mailer.MessageNotSent += New SmtpMessageNotSentEventHandler(AddressOf mailer_MessageNotSent)
		///
		/// 		' Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe@domain.com", "secret")
		///
		/// 		' Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;"
		/// 		mailer.Message.[To].AsString = "##Name## &lt;##Email##&gt;"
		/// 		mailer.Message.Subject = "Our Oct/2013 newsletter"
		///
		/// 		' Setup DSN template for mail merge. In particular, this can be useful
		/// 		' to track bounced messages which may come back from some addresses after
		/// 		' sending bulk mail out. If the SMTP server does not support DSN, this
		/// 		' setting will be ignored.
		/// 		mailer.DeliveryNotification.TrackingID = "Oct2013_##ID##"
		///
		/// 		' Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "##HTML_body##"
		///
		/// 		' For a change, setup plain-text body template. In other samples, we set HTML body only
		/// 		' and let MailBee create plain-text version.
		/// 		mailer.Message.BodyPlainText = "##Plain_body##"
		///
		/// 		' Make outgoing e-mails UTF-8 to allow content in any language.
		/// 		mailer.Message.Charset = "UTF-8"
		///
		/// 		' The app will take care of plain-text version. MailBee shouldn't do it.
		/// 		mailer.Message.Builder.HtmlToPlainMode = HtmlToPlainAutoConvert.Never
		///
		/// 		' Specify database connection string (it may be different in your case).
		/// 		Dim connParams As String = "server=(local)\SQLEXPRESS;Initial Catalog=afterlogic;Integrated Security=True"
		///
		/// 		Using conn As New SqlConnection(connParams)
		/// 			conn.Open()
		/// 			Using command As SqlCommand = conn.CreateCommand()
		/// 				' The 'newsletter' table or query must have these fields:
		/// 				' #0: ID (int)
		/// 				' #1: Email (nvarchar)
		/// 				' #2: Name (nvarchar)
		/// 				' #3: Plain_body (nvarchar)
		/// 				' #4; HTML_body (nvarchar)
		/// 				' Table row example: 15, "jdoe@domain.com", "John", "Some text", "&lt;html&gt;Some&amp;nbsp;text&lt;/html&gt;".
		/// 				command.CommandText = "SELECT * FROM newsletter"
		///
		/// 				' Populate mail merge job to-do list with from the specified table.
		/// 				Using reader As SqlDataReader = command.ExecuteReader()
		/// 					' Submit the job to MailBee.
		/// 					mailer.AddJob(Nothing, Nothing, Nothing, reader)
		///
		/// 					' Run the job. The actual mail merge takes place here.
		/// 					mailer.SendJobs()
		///
		/// 					Console.WriteLine()
		///
		/// 					' Report results (row indices in the data table) to the console.
		/// 					If mailer.JobsFailed.Count = 0 Then
		/// 						Console.WriteLine("All of the rows of the table have been processed and sent as e-mails.")
		/// 					Else
		/// 						If mailer.JobsSuccessful.Count = 0 Then
		/// 							Console.WriteLine("None of the rows of the table has been processed and sent as e-mail.")
		/// 						Else
		/// 							Console.WriteLine("Not all rows of the table have been processed and sent as e-mails.")
		/// 							Console.WriteLine()
		///
		/// 							Console.WriteLine("Successful rows count: " &amp; mailer.JobsSuccessful.Count.ToString())
		/// 							Console.WriteLine()
		///
		/// 							Console.WriteLine("Failed rows count: " &amp; mailer.JobsFailed.Count.ToString())
		/// 						End If
		/// 						Console.WriteLine()
		///
		/// 						mailer.JobsSuccessful.Clear()
		/// 						mailer.JobsFailed.Clear()
		/// 					End If
		/// 				End Using
		/// 			End Using
		/// 		End Using
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B05 RID: 2821 RVA: 0x0002FFF6 File Offset: 0x0002EFF6
		public void AddJob(string tag, string senderEmailPattern, EmailAddressCollection recipientsPattern, IDataReader mergeDataReader)
		{
			this.ad.a(tag, senderEmailPattern, recipientsPattern, null, mergeDataReader);
		}

		/// <summary>
		/// Puts a "mail merge over database" job onto waiting list for subsequent processing in bulk mode.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />
		/// </summary>
		/// <param name="tag">Any string the developer wants to assign to <see cref="P:MailBee.SmtpMail.SendMailJob.Tag" /> property of <see cref="T:MailBee.SmtpMail.SendMailJob" />
		/// object created by this method. The developer can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <param name="senderEmailPattern">The e-mail address template of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address template will be taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property.</param>
		/// <param name="recipientsPattern">The e-mail address template of the recipients list. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list will be constructed via merge of <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> patterns with actual values from the data source.
		/// </param>
		/// <param name="mergeTable">The data source for mail merge.</param>
		/// <param name="mergeRowIndices">The comma-separated list or integer array of indices of rows of <paramref name="mergeTable" /> to be processed,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the entire <paramref name="mergeTable" /> should be processed.</param>
		/// <param name="keepProducedJobs">Indicates whether MailBee should create separate <see cref="T:MailBee.SmtpMail.SendMailJob" /> object
		/// for every e-mail message produced during mail merge. If <b>true</b>, <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> and <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collections
		/// will end up with the same number of jobs as the number of e-mail messages generated; otherwise, only <see cref="T:MailBee.SmtpMail.SendMailJob" /> object
		/// originally added by this method will end up in <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> or <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collections.
		/// </param>
		/// <param name="keepMergedData">Indicates whether MailBee should retain merged messages after they have been processed.
		/// If <b>true</b>, MailBee will not clear <b>MergedXXX</b> properties of <see cref="T:MailBee.SmtpMail.SendMailJob" /> object after the e-mail
		/// message associated with this object has been processed; otherwise, MailBee will clear memory occupied by the merged message so that
		/// <b>MergedXXX</b> properties start returning null once the message has been processed.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="mergeTable" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or <paramref name="mergeRowIndices" /> is invalid value (for instance, neither string nor array of integers).</exception>
		/// <remarks>
		/// <para>This method allows the application to schedule mail merge over database for subsequent processing with
		/// <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" />, <see cref="M:MailBee.SmtpMail.Smtp.BeginSendJobs(System.AsyncCallback,System.Object)" />, or <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> method.</para>
		/// <note>To perform mail merge immediately rather than schedule it, use <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> method.</note>
		/// <note>This method is not available in .NET Core and UWP editions.</note>
		/// <para>The mail merge requirements:
		/// <list type="bullet">
		/// <item><description>The template of e-mail to be merged with <paramref name="mergeTable" /> data
		/// must be specified in <see cref="P:MailBee.SmtpMail.Smtp.Message" /> property. Normally, <see cref="P:MailBee.SmtpMail.Smtp.Message" />
		/// property specifies the e-mail message to be sent out by <see cref="T:MailBee.SmtpMail.Smtp" /> object.
		/// In the case of mail merge, this e-mail message is considered as a template where
		/// <i>##Column_Name##</i> patterns will be replaced with the actual data from database
		/// table rows during the mail merge process.</description></item>
		/// <item><description><see cref="P:MailBee.SmtpMail.DeliveryNotificationOptions.TrackingID">Smtp.DeliveryNotification.TrackingID</see>
		/// may also contain a pattern if desired. Thus, it's possible to automatically assign unique tracking ID
		/// to the each message sent during mail merge and then receive this ID with bounced messages.</description></item>
		/// <item><description><paramref name="mergeTable" /> must be the data source containing all the data rows for which e-mails should be generated and sent; typically, this
		/// data source is a result of SQL query.</description></item>
		/// <item><description>Names of columns of <paramref name="mergeTable" /> must match pattern names
		/// in the e-mail template. For instance, if there is <c>Email</c> column in the data table and
		/// the developer wishes to make values from this column appear in resulting e-mails,
		/// then the e-mail template must contain <i>##Email##</i> string in the places where the e-mail
		/// address needs to be placed. Patterns are case-sensitive! For instance, if data table column name is <c>Email</c>,
		/// only <i>##Email##</i> pattern will be replaced with the column value. <i>##email##</i> and <i>##EMAIL##</i> patterns
		/// will be left intact.</description></item>
		/// <item><description><paramref name="senderEmailPattern" /> can be left null. However,
		/// if resulting e-mails should actually be sent from another e-mail address (for instance,
		/// resulting e-mails have <i>newsletter@domain.com</i> in "From:" field while
		/// you wish to send them from <i>"bounces@domain.com"</i>), then it's required
		/// to specify <paramref name="senderEmailPattern" />. It can contain a pattern
		/// (e.g. <c>##Something##</c>) or refer to the actual value (e.g. <c>from@company.com</c>).</description></item>
		/// <item><description><paramref name="recipientsPattern" /> have the same meaning
		/// for specifying the actual recipients as <paramref name="senderEmailPattern" /> -
		/// for the actual sender. For instance, to set the pattern which will take the
		/// 1st recipient's e-mail address from <c>Email</c> field of the data table while
		/// the 2nd recipient's email address is hard-coded, pass the following as
		/// <paramref name="recipientsPattern" /> value:
		/// <c>new EmailAddressCollection("##Email##, archive-copy@company.com")</c>.</description></item>
		/// <item><description>Setting <paramref name="tag" /> to non-empty value helps to distinguish the current mail merge
		/// from other jobs if there are any. This is useful if the application submits and processes multiple jobs and
		/// the developer wants to track processing of each job separately. Jobs tags also appear in the log if logging is enabled.</description></item>
		/// </list>
		/// </para>
		/// <para><paramref name="mergeRowIndices" /> parameter can be used to specify which rows of
		/// <paramref name="mergeTable" /> should be processed. For instance, consider the following scenario:
		/// the application initially performed the mail merge with not 100% positive results
		/// (some e-mails failed to be sent), and it's desired to run it again to try to re-send
		/// initially failed e-mails. This can be done with <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> method but this
		/// requires calling <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> in the same application instance that was used
		/// to run the initial mail merge. If the initial instance of the application shuts down after
		/// performing mail merge, the application should save failed data row indices in a persistent storage
		/// (database, file, etc) on exit, and then load these data row indices back when another instance
		/// of the application starts. See the example below for details.</para>
		/// <para><paramref name="keepProducedJobs" /> parameter controls what to do with <see cref="T:MailBee.SmtpMail.SendMailJob" />
		/// objects created during mail merge process. When a mail merge job is submitted to <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" />
		/// collection, this job represents the entire mail merge task. Once processing of this job starts,
		/// MailBee "bites" a single data row index from this job and creates new <see cref="T:MailBee.SmtpMail.SendMailJob" />
		/// object for the e-mail template and this data row. The original mail merge job is moved into
		/// <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> (and then into <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> or <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" />)
		/// only when a single data row remains in it. Thus, MailBee splits large mail merge job into
		/// many smaller jobs (each processes a single data row) during processing. This allows the developer
		/// to easily monitor the status of each e-mail produced by mail merge process and otherwise manage
		/// mail merge processing on per e-mail level. However, if the application does not need this,
		/// it may set <paramref name="keepProducedJobs" /> to <b>false</b> to automatically remove
		/// <see cref="T:MailBee.SmtpMail.SendMailJob" /> objects created during processing mail merge when they are no longer needed.
		/// This way, only the original <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> object will be put in <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> or
		/// <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collections once the mail merge has been finished. This object will refer to
		/// the last data row and the last e-mail message generated during mail merge process.</para>
		/// <para>As you can see, when <paramref name="keepProducedJobs" /> is <b>false</b>, the last sub-job matches
		/// so that overall number of items in all collections like <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" />, <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" />,
		/// and <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> won't change, the items will just be moved among these collections.</para>
		/// <para>You can also manually control whether to keep jobs after processing with <see cref="E:MailBee.SmtpMail.Smtp.FinishingJob" /> event.
		/// For instance, you can make MailBee remove even those jobs which haven't been created by mail merge process (so that total
		/// number of all items in all jobs collections upon completion will be zero). This can be useful for the optimization of memory use.</para>
		/// <para><paramref name="keepMergedData" /> parameter can be set to <b>true</b> to tell MailBee not to clear
		/// memory occupied by e-mails generated during mail merge. However, this may cause out-of-memory
		/// issues if the size of each generated e-mail message or their number was large.</para>
		/// <para>Still, if's safe to set <paramref name="keepMergedData" /> to <b>true</b> if <paramref name="keepProducedJobs" /> is <b>false</b>.
		/// In this case, only a single <see cref="T:MailBee.SmtpMail.SendMailJob" /> object will be added to <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" />
		/// or <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collections so that only a single merged e-mail message will reside in memory.</para>
		/// <para>If, for some reason, you need to retain all the e-mails sent (or not sent) during mail merge, the best approach is
		/// to subscribe to <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> and <see cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" /> events and perform
		/// what you need in the event handlers. Even if <paramref name="keepMergedData" /> is <b>false</b>,
		/// MailBee won't clear memory occupied by generated e-mails until <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> and
		/// <see cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" /> have been raised.</para>
		/// <para>The above is true for <paramref name="keepProducedJobs" /> parameter as well. E-mails generated
		/// during mail merge won't be discarded until MailBee has raised <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> and <see cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" />
		/// (or any other events which occur before <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> or <see cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" />).</para>
		/// <para>If the application hasn't subscribed to any of these events (and <paramref name="keepProducedJobs" />
		/// or <paramref name="keepMergedData" /> is <b>false</b>), MailBee will dispose objects which are no longer
		/// necessary when appropriate.</para>
		/// </remarks>
		/// <example>
		/// <para>This console sample performs mail merge in two runs. On the second run, all the data rows which failed to be sent
		/// out as e-mail messages on the first run are tried again. The application may complete in a single run if all the data rows
		/// have been successfully sent as e-mails within the first run.</para>
		/// <para>This sample does NOT use <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> method to put failed jobs back into the pending queue.
		/// Instead, it demonstrates the approach which would allow the application to terminate after the first run
		/// and then retry mail merge of failed data rows later in a separate run of the application.
		/// In this sample both runs actually occur within a single application instance but
		/// the application structure is ready for making every run occur within separate instances.
		/// The sample shows how to get the list of failed data rows into a string
		/// and then load it from a string. In a real application, this string will be saved in a file or database
		/// before the application terminates first time, and then loaded back from this file or database
		/// when the application starts again next time.</para>
		/// <code lang="C#">
		/// using System;
		/// using System.Data;
		/// using System.Data.OleDb;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// Reports successful attempt of sending e-mail.
		/// 	static void mailer_MessageSent(object sender, SmtpMessageSentEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the successful e-mail.
		/// 		Console.WriteLine(e.MergeTable.Rows[e.MergeRowIndex]["Email"] + " of '" + e.Tag + "' job SUCCEEDED");
		/// 	}
		///
		/// 	// Reports failed attempt of sending e-mail.
		/// 	static void mailer_MessageNotSent(object sender, SmtpMessageNotSentEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the failed e-mail.
		/// 		Console.WriteLine(e.MergeTable.Rows[e.MergeRowIndex]["Email"] + " of '" + e.Tag + "' job FAILED");
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		// and increase performance. Note that not all SMTP servers support this.
		///
		/// 		// mailer.MaxThreadCount = -1;
		///
		/// 		// Subscribe to events to track send bulk mail progress.
		/// 		mailer.MessageSent += new SmtpMessageSentEventHandler(mailer_MessageSent);
		/// 		mailer.MessageNotSent += new SmtpMessageNotSentEventHandler(mailer_MessageNotSent);
		///
		/// 		// Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret");
		///
		/// 		// Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;";
		/// 		mailer.Message.To.AsString = "##Name## &lt;##Email##&gt;";
		/// 		mailer.Message.Subject = "Our Jan/2007 newsletter";
		///
		/// 		// Setup DSN template for mail merge. In particular, this can be useful
		/// 		// to track bounced messages which may come back from some addresses after
		/// 		// sending bulk mail out. If the SMTP server does not support DSN, this
		/// 		// setting will be ignored.
		/// 		mailer.DeliveryNotification.TrackingID = "Jan2007_##ID##";
		///
		/// 		// Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;";
		///
		/// 		// Setup template for adding file attachments upon the specified path.
		/// 		// In this sample, the path to attachment files will be constructed as
		/// 		// "C:\" + DatabaseRecordField("Doc_path").
		/// 		mailer.Message.Merge.AddAttachmentPattern(@"C:\##Doc_path##");
		///
		/// 		// Make outgoing e-mails UTF-8 to allow content in any language.
		/// 		mailer.Message.Charset = "UTF-8";
		///
		/// 		// Tell MailBee to generate alternative plain-text version
		/// 		// of each e-mail automatically.
		/// 		mailer.Message.Builder.HtmlToPlainMode = HtmlToPlainAutoConvert.IfHtml;
		///
		/// 		// Specify database connection string (it may be different in your case).
		/// 		string connParams = @"Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;";
		///
		/// 		// Indices of the data rows which failed during the first run.
		/// 		// If null, all indices will be processed.
		/// 		string failedIndices = null;
		///
		/// 		DataTable table = null;
		///
		/// 		// Make two runs of mail merge. If e-mails created from some data rows fail,
		/// 		// we'll attempt to resend them on the second run.
		/// 		for (int i = 0; i &lt; 2; i++)
		/// 		{
		/// 			// Connect to the database and populate mail merge job to-do list with
		/// 			// the data from "mailing_list" table.
		/// 			using (OleDbConnection conn = new OleDbConnection(connParams))
		/// 			{
		/// 				// Open the connection and get the data.
		/// 				OleDbCommand command = new OleDbCommand("SELECT * FROM mailing_list", conn);
		/// 				conn.Open();
		/// 				OleDbDataAdapter adapter = new OleDbDataAdapter();
		/// 				table = new DataTable();
		/// 				adapter.SelectCommand = command;
		/// 				adapter.Fill(table);
		///
		/// 				// Create a job which is the following task for MailBee: perform mail merge over
		/// 				// the specified data table and send out each resulting e-mail to
		/// 				// the recipients which appear in the resulting messages. "bounce@domain.com"
		/// 				// address will be used as Return-Path (i.e. sender e-mail address).
		/// 				mailer.AddJob("My", "bounce@domain.com", null, table, failedIndices, true, false);
		/// 			}
		///
		/// 			// Run the job. The actual mail merge takes place here.
		/// 			mailer.SendJobs();
		/// 			Console.WriteLine();
		///
		/// 			// Report results (row indices in the data table) to the console.
		/// 			if (mailer.JobsFailed.Count == 0)
		/// 			{
		/// 				Console.WriteLine("All of the rows of the table have been processed and sent as e-mails.");
		/// 				break;
		/// 			}
		/// 			else
		/// 			{
		/// 				if (mailer.JobsSuccessful.Count == 0)
		/// 				{
		/// 					Console.WriteLine("None of the rows of the table has been processed and sent as e-mail.");
		/// 				}
		/// 				else
		/// 				{
		/// 					Console.WriteLine("Not all rows of the table have been processed and sent as e-mails.");
		/// 					Console.WriteLine();
		///
		/// 					Console.WriteLine("Successful rows: ");
		/// 					Console.WriteLine(mailer.JobsSuccessful.GetIndicesAsString(table, "My"));
		/// 					Console.WriteLine();
		///
		/// 					Console.WriteLine("Failed rows: ");
		/// 					Console.WriteLine(mailer.JobsFailed.GetIndicesAsString(table, "My"));
		/// 				}
		/// 				Console.WriteLine();
		///
		/// 				// Remember failed data rows and clean-up the collections of the results.
		/// 				// Actually, we could simply call mailer.RetryFailedJobs instead. We're using
		/// 				// 'failedIndices = mailer.JobsFailed.GetIndicesAsString' to demonstrate
		/// 				// how this could be done if the application terminates after the first run and
		/// 				// then starts again for the second run (which retries processing the failed
		/// 				// data rows). In this case, we need to somehow pass the list of failed data rows
		/// 				// between two instances of the application. To accomplish this, failedIndices can
		/// 				// be written into a file in the end of the first run of the app and then read from
		/// 				// the file in the beginning of the second run.
		/// 				failedIndices = mailer.JobsFailed.GetIndicesAsString(table, "My");
		/// 				mailer.JobsSuccessful.Clear();
		/// 				mailer.JobsFailed.Clear();
		/// 			}
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Data
		/// Imports System.Data.OleDb
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Reports successful attempt of sending e-mail.
		/// 	Shared Sub mailer_MessageSent(ByVal sender As Object, ByVal e As SmtpMessageSentEventArgs)
		/// 		' Display e-mail address of the successful e-mail.
		/// 		Console.WriteLine(e.MergeTable.Rows(e.MergeRowIndex)("Email") &amp; " of '" &amp; e.Tag &amp; "' job SUCCEEDED")
		/// 	End Sub
		///
		/// 	' Reports failed attempt of sending e-mail.
		/// 	Shared Sub mailer_MessageNotSent(ByVal sender As Object, ByVal e As SmtpMessageNotSentEventArgs)
		/// 		' Display e-mail address of the failed e-mail.
		/// 		Console.WriteLine(e.MergeTable.Rows(e.MergeRowIndex)("Email") &amp; " of '" &amp; e.Tag &amp; "' job FAILED")
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim mailer As Smtp = New Smtp
		///
		/// 		' Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		' and increase performance. Note that not all SMTP servers support this.
		///
		/// 		' mailer.MaxThreadCount = -1;
		///
		/// 		' Subscribe to events to track send bulk mail progress.
		/// 		AddHandler mailer.MessageSent, AddressOf mailer_MessageSent
		/// 		AddHandler mailer.MessageNotSent, AddressOf mailer_MessageNotSent
		///
		/// 		' Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret")
		///
		/// 		' Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;"
		/// 		mailer.Message.To.AsString = "##Name## &lt;##Email##&gt;"
		/// 		mailer.Message.Subject = "Our Jan/2007 newsletter"
		///
		/// 		' Setup DSN template for mail merge. In particular, this can be useful
		/// 		' to track bounced messages which may come back from some addresses after
		/// 		' sending bulk mail out. If the SMTP server does not support DSN, this
		/// 		' setting will be ignored.
		/// 		mailer.DeliveryNotification.TrackingID = "Jan2007_##ID##"
		///
		/// 		' Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;"
		///
		/// 		' Setup template for adding file attachments upon the specified path.
		/// 		' In this sample, the path to attachment files will be constructed as
		/// 		' "C:\" + DatabaseRecordField("Doc_path").
		/// 		mailer.Message.Merge.AddAttachmentPattern("C:\##Doc_path##")
		///
		/// 		' Make outgoing e-mails UTF-8 to allow content in any language.
		/// 		mailer.Message.Charset = "UTF-8"
		///
		/// 		' Tell MailBee to generate alternative plain-text version
		/// 		' of each e-mail automatically.
		/// 		mailer.Message.Builder.HtmlToPlainMode = HtmlToPlainAutoConvert.IfHtml
		///
		/// 		' Specify database connection string (it may be different in your case).
		/// 		Dim connParams As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;"
		///
		/// 		' Indices of the data rows which failed during the first run.
		/// 		' If null, all indices will be processed.
		/// 		Dim failedIndices As String = Nothing
		///
		/// 		Dim table As DataTable = Nothing
		///
		/// 		' Make two runs of mail merge. If e-mails created from some data rows fail,
		/// 		' we'll attempt to resend them on the second run.
		/// 		Dim i As Integer
		/// 		For i = 0 To 1
		/// 			' Connect to the database and populate mail merge job to-do list with
		/// 			' the data from "mailing_list" table.
		/// 			Dim conn As OleDbConnection
		/// 			Try
		/// 				conn = New OleDbConnection(connParams)
		///
		/// 				' Open the connection and get the data.
		/// 				Dim command As OleDbCommand = New OleDbCommand("SELECT * FROM mailing_list", conn)
		/// 				conn.Open()
		/// 				Dim adapter As OleDbDataAdapter = New OleDbDataAdapter
		/// 				table = New DataTable
		/// 				adapter.SelectCommand = command
		/// 				adapter.Fill(table)
		///
		/// 				' Create a job which is the following task for MailBee: perform mail merge over
		/// 				' the specified data table and send out each resulting e-mail to
		/// 				' the recipients which appear in the resulting messages. "bounce@domain.com"
		/// 				' address will be used as Return-Path (i.e. sender e-mail address).
		/// 				mailer.AddJob("My", "bounce@domain.com", Nothing, table, failedIndices, True, False)
		/// 			Finally
		/// 				If Not conn Is Nothing Then
		/// 					conn.Close()
		/// 				End If
		/// 			End Try
		///
		/// 			' Run the job. The actual mail merge takes place here.
		/// 			mailer.SendJobs()
		/// 			Console.WriteLine()
		///
		/// 			' Report results (row indices in the data table) to the console.
		/// 			If mailer.JobsFailed.Count = 0 Then
		/// 				Console.WriteLine("All of the rows of the table have been processed and sent as e-mails.")
		/// 				Exit For
		/// 			Else
		/// 				If mailer.JobsSuccessful.Count = 0 Then
		/// 					Console.WriteLine("None of the rows of the table has been processed and sent as e-mail.")
		/// 				Else
		/// 					Console.WriteLine("Not all rows of the table have been processed and sent as e-mails.")
		/// 					Console.WriteLine()
		///
		/// 					Console.WriteLine("Successful rows: ")
		/// 					Console.WriteLine(mailer.JobsSuccessful.GetIndicesAsString(table, "My"))
		/// 					Console.WriteLine()
		///
		/// 					Console.WriteLine("Failed rows: ")
		/// 					Console.WriteLine(mailer.JobsFailed.GetIndicesAsString(table, "My"))
		/// 				End If
		/// 				Console.WriteLine()
		///
		/// 				' Remember failed data rows and clean-up the collections of the results.
		/// 				' Actually, we could simply call mailer.RetryFailedJobs instead. We're using
		/// 				' 'failedIndices = mailer.JobsFailed.GetIndicesAsString' to demonstrate
		/// 				' how this could be done if the application terminates after the first run and
		/// 				' then starts again for the second run (which retries processing the failed
		/// 				' data rows). In this case, we need to somehow pass the list of failed data rows
		/// 				' between two instances of the application. To accomplish this, failedIndices can
		/// 				' be written into a file in the end of the first run of the app and then read from
		/// 				' the file in the beginning of the second run.
		/// 				failedIndices = mailer.JobsFailed.GetIndicesAsString(table, "My")
		/// 				mailer.JobsSuccessful.Clear()
		/// 				mailer.JobsFailed.Clear()
		/// 			End If
		/// 		Next
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B06 RID: 2822 RVA: 0x0003000C File Offset: 0x0002F00C
		public void AddJob(string tag, string senderEmailPattern, EmailAddressCollection recipientsPattern, DataTable mergeTable, object mergeRowIndices, bool keepProducedJobs, bool keepMergedData)
		{
			this.ad.a(tag, senderEmailPattern, recipientsPattern, mergeTable, mergeRowIndices, null, true, true, true, AddressValidationLevel.OK, null, -1, null, keepProducedJobs, keepMergedData);
		}

		/// <summary>
		/// Puts a "mail merge over data reader" job onto waiting list for subsequent processing in bulk mode.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />
		/// </summary>
		/// <param name="tag">Any string the developer wants to assign to <see cref="P:MailBee.SmtpMail.SendMailJob.Tag" /> property of <see cref="T:MailBee.SmtpMail.SendMailJob" />
		/// object created by this method. The developer can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <param name="senderEmailPattern">The e-mail address template of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address template will be taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property.</param>
		/// <param name="recipientsPattern">The e-mail address template of the recipients list. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list will be constructed via merge of <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> patterns with actual values from the data source.
		/// </param>
		/// <param name="mergeDataReader">The data source for mail merge.</param>
		/// <param name="keepProducedJobs">Indicates whether MailBee should create separate <see cref="T:MailBee.SmtpMail.SendMailJob" /> object
		/// for every e-mail message produced during mail merge. If <b>true</b>, <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> and <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collections
		/// will end up with the same number of jobs as the number of e-mail messages generated; otherwise, only <see cref="T:MailBee.SmtpMail.SendMailJob" /> object
		/// originally added by this method will end up in <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> or <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collections.
		/// </param>
		/// <param name="keepMergedData">Indicates whether MailBee should retain merged messages after they have been processed.
		/// If <b>true</b>, MailBee will not clear <b>MergedXXX</b> properties of <see cref="T:MailBee.SmtpMail.SendMailJob" /> object after the e-mail
		/// message associated with this object has been processed; otherwise, MailBee will clear memory occupied by the merged message so that
		/// <b>MergedXXX</b> properties start returning null once the message has been processed.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="mergeDataReader" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>This method is <see cref="T:System.Data.IDataReader" /> version of <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable,System.Object,System.Boolean,System.Boolean)" /> overload (which uses <see cref="T:System.Data.DataTable" />).</para>
		/// <para>The specifics of <see cref="T:System.Data.IDataReader" /> version is that there is no row indices to pass (the entire data reader is processed) because data readers don't have an index of a data row, they are not tables at all but rather
		/// sequential readers which can just move forward. Also, in multi-threaded scenario it's not possible to access the current row of the data reader in event handlers.
		/// See the sample code below on how to process only certain indices when dealing with <see cref="T:System.Data.IDataReader" /> and how to overcome its multi-threading limitations.</para>
		/// <note>This method is not available in .NET Core and UWP editions.</note>
		/// </remarks>
		/// <example>
		/// <para>This console sample is similar to the sample in <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable,System.Object,System.Boolean,System.Boolean)" /> overload topic mentioned above,
		/// with specifics of using <see cref="T:System.Data.IDataReader" /> in multi-threaded case. Also, the sample uses MS SQL Server database (<see cref="T:System.Data.SqlClient.SqlDataReader" />) rather than MS Access.</para>
		/// <code lang="C#">
		/// using System;
		/// using System.Data;
		/// using System.Data.SqlClient;
		/// using System.Collections;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	static ArrayList failedIds = new ArrayList();
		/// 	static int i = 0;
		///
		/// 	// We use it to check if the data row with certain ID must be processed or not.
		/// 	static void mailer_MergingMessage(object sender, SmtpMergingMessageEventArgs e)
		/// 	{
		/// 		// If this is 2nd run (retrying failed indices) and the index is not in failed list, skip it.
		/// 		int rowID = (int)e.MergeDataReaderRowValues[0];
		/// 		if (i &gt; 0 &amp;&amp; failedIds.IndexOf(rowID) &lt; 0)
		/// 		{
		/// 			e.MergeIt = false;
		/// 		}
		/// 	}
		///
		/// 	// Reports successful attempt of sending e-mail.
		/// 	static void mailer_MessageSent(object sender, SmtpMessageSentEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the successful e-mail.
		/// 		// Demonstrate getting column by name.
		/// 		string email = e.MergeDataReaderRowValues[Array.IndexOf(e.MergeDataReaderColumnNames, "Email")].ToString();
		/// 		Console.WriteLine(string.Format("{0} of '{1}' job SUCCEEDED", email, e.Tag));
		/// 	}
		///
		/// 	// Reports failed attempt of sending e-mail.
		/// 	static void mailer_MessageNotSent(object sender, SmtpMessageNotSentEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the failed e-mail.
		/// 		// Demonstrate getting column by index (we assume field #0 is ID, field #1 is Email, etc).
		/// 		string email = e.MergeDataReaderRowValues[1].ToString();
		/// 		Console.WriteLine(string.Format("{0} of '{1}' job FAILED", email, e.Tag));
		///
		/// 		// On the first run, remember failed id so that we'd be able to retry them on second run.
		/// 		if (i == 0)
		/// 		{
		/// 			failedIds.Add(e.MergeDataReaderRowValues[0]);
		/// 		}
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// Uncomment the line below to use unlimited number of worker threads (up to 60) and increase performance.
		/// 		// Note that not all SMTP servers will support so many incoming connections (each thread creates its own).
		///
		/// 		// mailer.MaxThreadCount = -1;
		///
		/// 		// Subscribe to the event which lets us implement retrying failed indices on 2nd run.
		/// 		mailer.MergingMessage += new SmtpMergingMessageEventHandler(mailer_MergingMessage);
		///
		/// 		// Subscribe to events to track send bulk mail progress.
		/// 		mailer.MessageSent += new SmtpMessageSentEventHandler(mailer_MessageSent);
		/// 		mailer.MessageNotSent += new SmtpMessageNotSentEventHandler(mailer_MessageNotSent);
		///
		/// 		// Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe@domain.com", "secret");
		///
		/// 		// Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;";
		/// 		mailer.Message.To.AsString = "##Name## &lt;##Email##&gt;";
		/// 		mailer.Message.Subject = "Our Oct/2013 newsletter";
		///
		/// 		// Setup DSN template for mail merge. In particular, this can be useful
		/// 		// to track bounced messages which may come back from some addresses after
		/// 		// sending bulk mail out. If the SMTP server does not support DSN, this
		/// 		// setting will be ignored.
		/// 		mailer.DeliveryNotification.TrackingID = "Oct2013_##ID##";
		///
		/// 		// Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;";
		///
		/// 		// Setup template for adding file attachments upon the specified path.
		/// 		// In this sample, the path to attachment files will be constructed as
		/// 		// "C:\Temp\" + DatabaseRecordField("Doc_path").
		/// 		mailer.Message.Merge.AddAttachmentPattern(@"C:\Temp\##Doc_path##");
		///
		/// 		// Make outgoing e-mails UTF-8 to allow content in any language.
		/// 		mailer.Message.Charset = "UTF-8";
		///
		/// 		// Tell MailBee to generate alternative plain-text version
		/// 		// of each e-mail automatically.
		/// 		mailer.Message.Builder.HtmlToPlainMode = HtmlToPlainAutoConvert.IfHtml;
		///
		/// 		// Specify database connection string (it may be different in your case).
		/// 		string connParams = @"server=(local)\SQLEXPRESS;Initial Catalog=afterlogic;Integrated Security=True";
		///
		/// 		// Connect to the database.
		/// 		SqlDataReader reader = null;
		/// 		SqlConnection conn = new SqlConnection(connParams);
		/// 		conn.Open();
		/// 		SqlCommand command = conn.CreateCommand();
		///
		/// 		// The 'mailing_list' table must have these fields:
		/// 		// #0: ID (int)
		/// 		// #1: Email (nvarchar)
		/// 		// #2: Name (nvarchar)
		/// 		// #3: Body (nvarchar)
		/// 		// #4; Doc_path (nvarchar). Can be null if attachment not required. Files are taken from C:\Temp.
		/// 		// Table row example: 196, "jdoe@domain.com", "John", "Some text", "file.dat".
		/// 		command.CommandText = "SELECT * FROM mailing_list";
		///
		/// 		// Make two runs of mail merge. If e-mails created from some data rows fail,
		/// 		// we'll attempt to resend them on the second run.
		/// 		for (i = 0; i &lt; 2; i++)
		/// 		{
		/// 			// Populate mail merge job to-do list with from the specified table.
		/// 			reader = command.ExecuteReader();
		///
		/// 			// Create a job which is the following task for MailBee: perform mail merge over
		/// 			// the specified data table and send out each resulting e-mail to
		/// 			// the recipients which appear in the resulting messages. "bounce@domain.com"
		/// 			// address will be used as Return-Path (i.e. sender e-mail address).
		/// 			//
		/// 			// keepProducedJobs is true to let us check mailer.JobsSuccessful.Count and
		/// 			// mailer.JobsFailed.Count at the end of the loop. In real apps, you can count successful
		/// 			// and failed sendings by incrementing variables in mailer_MessageSent or mailer_MessageNotSent
		/// 			// event handlers (this will save memory as produced jobs won't increase memory usage over time).
		/// 			// Just be sure to synchronize access to that counter variables (such as with lock or VB's SyncLock
		/// 			// statement if you're using multi-threading), unless you're in WinForms application which processes
		/// 			// events sequentially so that two event handlers could never execute simultaneously.
		/// 			mailer.AddJob("My", "bounce@domain.com", null, reader, true, false);
		///
		/// 			// Run the job. The actual mail merge takes place here.
		/// 			mailer.SendJobs();
		///
		/// 			reader.Close();
		/// 			reader = null;
		///
		/// 			Console.WriteLine();
		///
		/// 			// Report results (row indices in the data table) to the console.
		/// 			if (mailer.JobsFailed.Count == 0)
		/// 			{
		/// 				Console.WriteLine("All of the rows of the table have been processed and sent as e-mails.");
		/// 				break;
		/// 			}
		/// 			else
		/// 			{
		/// 				if (mailer.JobsSuccessful.Count == 0)
		/// 				{
		/// 					Console.WriteLine("None of the rows of the table has been processed and sent as e-mail.");
		/// 				}
		/// 				else
		/// 				{
		/// 					Console.WriteLine("Not all rows of the table have been processed and sent as e-mails.");
		/// 					Console.WriteLine();
		///
		/// 					Console.WriteLine("Successful rows count: " + mailer.JobsSuccessful.Count.ToString());
		/// 					Console.WriteLine();
		///
		/// 					Console.WriteLine("Failed rows count: " + mailer.JobsFailed.Count.ToString());
		/// 				}
		/// 				Console.WriteLine();
		///
		/// 				mailer.JobsSuccessful.Clear();
		/// 				mailer.JobsFailed.Clear();
		/// 			}
		/// 		}
		///
		/// 		// In real apps, the statements below should be in 'finally' section to make sure
		/// 		// they execute even in case of exception.
		/// 		command.Dispose();
		/// 		conn.Close();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.Data
		/// Imports System.Data.SqlClient
		/// Imports System.Collections
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	Shared failedIds As New ArrayList()
		/// 	Shared i As Integer = 0
		///
		/// 	' We use it to check if the data row with certain ID must be processed or not.
		/// 	Private Shared Sub mailer_MergingMessage(sender As Object, e As SmtpMergingMessageEventArgs)
		/// 		' If this is 2nd run (retrying failed indices) and the index is not in failed list, skip it.
		/// 		Dim rowID As Integer = CInt(e.MergeDataReaderRowValues(0))
		/// 		If i &gt; 0 AndAlso failedIds.IndexOf(rowID) &lt; 0 Then
		/// 			e.MergeIt = False
		/// 		End If
		/// 	End Sub
		///
		/// 	' Reports successful attempt of sending e-mail.
		/// 	Private Shared Sub mailer_MessageSent(sender As Object, e As SmtpMessageSentEventArgs)
		/// 		' Display e-mail address of the successful e-mail.
		/// 		' Demonstrate getting column by name.
		/// 		Dim email As String = e.MergeDataReaderRowValues( _
		/// 			Array.IndexOf(e.MergeDataReaderColumnNames, "Email")).ToString()
		/// 		Console.WriteLine(String.Format("{0} of '{1}' job SUCCEEDED", email, e.Tag))
		/// 	End Sub
		///
		/// 	' Reports failed attempt of sending e-mail.
		/// 	Private Shared Sub mailer_MessageNotSent(sender As Object, e As SmtpMessageNotSentEventArgs)
		/// 		' Display e-mail address of the failed e-mail.
		/// 		' Demonstrate getting column by index (we assume field #0 is ID, field #1 is Email, etc).
		/// 		Dim email As String = e.MergeDataReaderRowValues(1).ToString()
		/// 		Console.WriteLine(String.Format("{0} of '{1}' job FAILED", email, e.Tag))
		///
		/// 		' On the first run, remember failed id so that we'd be able to retry them on second run.
		/// 		If i = 0 Then
		/// 			failedIds.Add(e.MergeDataReaderRowValues(0))
		/// 		End If
		/// 	End Sub
		///
		/// 	Shared Sub Main(args As String())
		/// 		Dim mailer As New Smtp()
		///
		/// 		' Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' Uncomment the line below to use unlimited number of worker threads (up to 60) and increase performance.
		/// 		' Note that not all SMTP servers will support so many incoming connections (each thread creates its own).
		///
		/// 		' mailer.MaxThreadCount = -1;
		///
		/// 		' Subscribe to the event which lets us implement retrying failed indices on 2nd run.
		/// 		AddHandler mailer.MergingMessage, New SmtpMergingMessageEventHandler(AddressOf mailer_MergingMessage)
		///
		/// 		' Subscribe to events to track send bulk mail progress.
		/// 		AddHandler mailer.MessageSent, New SmtpMessageSentEventHandler(AddressOf mailer_MessageSent)
		/// 		AddHandler mailer.MessageNotSent, New SmtpMessageNotSentEventHandler(AddressOf mailer_MessageNotSent)
		///
		/// 		' Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe@domain.com", "secret")
		///
		/// 		' Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;"
		/// 		mailer.Message.[To].AsString = "##Name## &lt;##Email##&gt;"
		/// 		mailer.Message.Subject = "Our Oct/2013 newsletter"
		///
		/// 		' Setup DSN template for mail merge. In particular, this can be useful
		/// 		' to track bounced messages which may come back from some addresses after
		/// 		' sending bulk mail out. If the SMTP server does not support DSN, this
		/// 		' setting will be ignored.
		/// 		mailer.DeliveryNotification.TrackingID = "Oct2013_##ID##"
		///
		/// 		' Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;"
		///
		/// 		' Setup template for adding file attachments upon the specified path.
		/// 		' In this sample, the path to attachment files will be constructed as
		/// 		' "C:\Temp\" + DatabaseRecordField("Doc_path").
		/// 		mailer.Message.Merge.AddAttachmentPattern("C:\Temp\##Doc_path##")
		///
		/// 		' Make outgoing e-mails UTF-8 to allow content in any language.
		/// 		mailer.Message.Charset = "UTF-8"
		///
		/// 		' Tell MailBee to generate alternative plain-text version
		/// 		' of each e-mail automatically.
		/// 		mailer.Message.Builder.HtmlToPlainMode = HtmlToPlainAutoConvert.IfHtml
		///
		/// 		' Specify database connection string (it may be different in your case).
		/// 		Dim connParams As String = "server=(local)\SQLEXPRESS;Initial Catalog=afterlogic;Integrated Security=True"
		///
		/// 		' Connect to the database.
		/// 		Dim reader As SqlDataReader = Nothing
		/// 		Dim conn As New SqlConnection(connParams)
		/// 		conn.Open()
		/// 		Dim command As SqlCommand = conn.CreateCommand()
		///
		/// 		' The 'mailing_list' table must have these fields:
		/// 		' #0: ID (int)
		/// 		' #1: Email (nvarchar)
		/// 		' #2: Name (nvarchar)
		/// 		' #3: Body (nvarchar)
		/// 		' #4; Doc_path (nvarchar). Can be null if attachment not required. Files are taken from C:\Temp.
		/// 		' Table row example: 196, "jdoe@domain.com", "John", "Some text", "file.dat".
		/// 		command.CommandText = "SELECT * FROM mailing_list"
		///
		/// 		' Make two runs of mail merge. If e-mails created from some data rows fail,
		/// 		' we'll attempt to resend them on the second run.
		/// 		For i = 0 To 1
		/// 			' Populate mail merge job to-do list with from the specified table.
		/// 			reader = command.ExecuteReader()
		///
		/// 			' Create a job which is the following task for MailBee: perform mail merge over
		/// 			' the specified data table and send out each resulting e-mail to
		/// 			' the recipients which appear in the resulting messages. "bounce@domain.com"
		/// 			' address will be used as Return-Path (i.e. sender e-mail address).
		/// 			'
		/// 			' keepProducedJobs is true to let us check mailer.JobsSuccessful.Count and
		/// 			' mailer.JobsFailed.Count at the end of the loop. In real apps, you can count successful
		/// 			' and failed sendings by incrementing variables in mailer_MessageSent or mailer_MessageNotSent
		/// 			' event handlers (this will save memory as produced jobs won't increase memory usage over time).
		/// 			' Just be sure to synchronize access to that counter variables (such as with lock or VB's SyncLock
		/// 			' statement if you're using multi-threading), unless you're in WinForms application which processes
		/// 			' events sequentially so that two event handlers could never execute simultaneously.
		/// 			mailer.AddJob("My", "bounce@domain.com", Nothing, reader, True, False)
		///
		/// 			' Run the job. The actual mail merge takes place here.
		/// 			mailer.SendJobs()
		///
		/// 			reader.Close()
		/// 			reader = Nothing
		///
		/// 			Console.WriteLine()
		///
		/// 			' Report results (row indices in the data table) to the console.
		/// 			If mailer.JobsFailed.Count = 0 Then
		/// 				Console.WriteLine("All of the rows of the table have been processed and sent as e-mails.")
		/// 				Exit For
		/// 			Else
		/// 				If mailer.JobsSuccessful.Count = 0 Then
		/// 					Console.WriteLine("None of the rows of the table has been processed and sent as e-mail.")
		/// 				Else
		/// 					Console.WriteLine("Not all rows of the table have been processed and sent as e-mails.")
		/// 					Console.WriteLine()
		///
		/// 					Console.WriteLine("Successful rows count: " &amp; mailer.JobsSuccessful.Count.ToString())
		/// 					Console.WriteLine()
		///
		/// 					Console.WriteLine("Failed rows count: " &amp; mailer.JobsFailed.Count.ToString())
		/// 				End If
		/// 				Console.WriteLine()
		///
		/// 				mailer.JobsSuccessful.Clear()
		/// 				mailer.JobsFailed.Clear()
		/// 			End If
		/// 		Next
		/// 		' In real apps, the statements below should be in 'finally' section to make sure
		/// 		' they execute even in case of exception.
		/// 		command.Dispose()
		/// 		conn.Close()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B07 RID: 2823 RVA: 0x00030038 File Offset: 0x0002F038
		public void AddJob(string tag, string senderEmailPattern, EmailAddressCollection recipientsPattern, IDataReader mergeDataReader, bool keepProducedJobs, bool keepMergedData)
		{
			this.ad.a(tag, senderEmailPattern, recipientsPattern, null, null, mergeDataReader, true, true, true, AddressValidationLevel.OK, null, -1, null, keepProducedJobs, keepMergedData);
		}

		/// <summary>
		/// Puts all failed send-mail jobs back into the queue.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SendJobs" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" />
		/// </summary>
		/// <remarks>
		/// <para>This method can be used to retry processing of all failed jobs (EXCEPT when you're using <see cref="T:System.Data.IDataReader" /> data source,
		/// see below why). For instance, there had been some kind
		/// of network failure during processing jobs and certain e-mails failed to be sent. Then, however, the network problem was fixed.
		/// In this case, the developer can issue <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> to put failed jobs back into the pending queue.
		/// Then, any method which processes jobs (such as <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" />) can be called to resume processing.</para>
		/// <para><see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> method takes all the jobs from <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collection and puts
		/// them back to <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" />.</para>
		/// <note>This method is thread-safe. The developer may safely call it even if some jobs are already being
		/// actively processed in the current moment. This may be useful in the case if it's needed to retry failed
		/// jobs not waiting for completion of processing the remaining jobs. For instance, if <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> method
		/// was still running when <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> was called, it will then process the newly added failed jobs as well as
		/// the remaining pending jobs.
		/// <para>If you want to move only specific jobs (not all failed jobs) from <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> into <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" />,
		/// use methods of <see cref="T:MailBee.SmtpMail.SendMailJobCollection" /> class (all job collections, including <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> and <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" />,
		/// are <see cref="T:MailBee.SmtpMail.SendMailJobCollection" /> instances).</para>
		/// </note>
		/// <para>This method cannot be used for mail merge job over <see cref="T:System.Data.IDataReader" /> because in general case you can't arbitrarily access
		/// <see cref="T:System.Data.IDataReader" />. Once processing of <see cref="T:System.Data.IDataReader" /> has been done, you'll usually need to recreate it.
		/// If MailBee tried to access certain rows again (to retry failed indices), it would cause database error due to forward-only nature of most data reader
		/// implementations. When using <see cref="T:System.Data.IDataReader" /> as input, you should manually manage failed ids
		/// (see <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.IDataReader,System.Boolean,System.Boolean)" /> for example).</para>
		/// </remarks>
		/// <example>This console sample performs mail merge in two runs. On the second run, all the data rows which failed to be sent
		/// out as e-mail messages on the first run are tried again. The application may complete in a single run if all the data rows
		/// have been successfully sent as e-mails within the first run.
		/// <note>In the case if the application terminates after the first run and wishes to retry mail merge of
		/// failed data rows later in a separate run of the application, it needs to somehow save
		/// the list of data rows which failed on the first run (e.g. save this list in a file or database) and then pass this list to the second instance of the
		/// application (which is executed later). See <see cref="M:MailBee.SmtpMail.SendMailJobCollection.GetIndicesAsString(System.Data.DataTable,System.String)" /> topic for details.</note>
		/// <code lang="C#">
		/// using System;
		/// using System.Data;
		/// using System.Data.OleDb;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// Reports successful attempt of sending e-mail.
		/// 	static void mailer_MessageSent(object sender, SmtpMessageSentEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the successful e-mail.
		/// 		Console.WriteLine(e.MergeTable.Rows[e.MergeRowIndex]["Email"] + " SUCCEEDED");
		/// 	}
		///
		/// 	// Reports failed attempt of sending e-mail.
		/// 	static void mailer_MessageNotSent(object sender, SmtpMessageNotSentEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the failed e-mail.
		/// 		Console.WriteLine(e.MergeTable.Rows[e.MergeRowIndex]["Email"] + " FAILED");
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		// and increase performance. Note that not all SMTP servers support this.
		///
		/// 		// mailer.MaxThreadCount = -1;
		///
		/// 		// Subscribe to events to track send bulk mail progress.
		/// 		mailer.MessageSent += new SmtpMessageSentEventHandler(mailer_MessageSent);
		/// 		mailer.MessageNotSent += new SmtpMessageNotSentEventHandler(mailer_MessageNotSent);
		///
		/// 		// Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret");
		///
		/// 		// Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;";
		/// 		mailer.Message.To.AsString = "##Email##";
		/// 		mailer.Message.Subject = "Our Jan/2007 newsletter";
		///
		/// 		// Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;";
		///
		/// 		// Specify database connection string (it may be different in your case).
		/// 		string connParams = @"Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;";
		///
		/// 		// Make two runs of mail merge. If e-mails created from some data rows fail,
		/// 		// we'll attempt to resend them on the second run.
		/// 		for (int i = 0; i &lt; 2; i++)
		/// 		{
		/// 			// Initial run.
		/// 			if (i == 0)
		/// 			{
		/// 				// Connect to the database and populate mail merge job to-do list with
		/// 				// the data from "mailing_list" table.
		/// 				using (OleDbConnection conn = new OleDbConnection(connParams))
		/// 				{
		/// 					// Open the connection and get the data.
		/// 					OleDbCommand command = new OleDbCommand("SELECT * FROM mailing_list", conn);
		/// 					conn.Open();
		/// 					OleDbDataAdapter adapter = new OleDbDataAdapter();
		/// 					DataTable table = new DataTable();
		/// 					adapter.SelectCommand = command;
		/// 					adapter.Fill(table);
		///
		/// 					// Create a job which is the following task for MailBee: perform mail merge over
		/// 					// the specified data table and then send out each resulting e-mail to
		/// 					// the recipients which appear in the resulting messages. "bounce@domain.com"
		/// 					// address will be used as Return-Path (i.e. sender e-mail address).
		/// 					mailer.AddJob(null, "bounce@domain.com", null, table);
		/// 				}
		/// 			}
		///
		/// 			// Run the job. The actual mail merge takes place here.
		/// 			mailer.SendJobs();
		/// 			Console.WriteLine();
		///
		/// 			// Report results (row indices in the data table) to the console.
		/// 			if (mailer.JobsFailed.Count == 0)
		/// 			{
		/// 				Console.WriteLine("All of the rows of the table have been processed and sent as e-mails.");
		/// 				break;
		/// 			}
		/// 			else
		/// 			{
		/// 				if (mailer.JobsSuccessful.Count == 0)
		/// 				{
		/// 					Console.WriteLine("None of the rows of the table has been processed and sent as e-mail.");
		/// 				}
		/// 				else
		/// 				{
		/// 					Console.WriteLine("Not all rows of the table have been processed and sent as e-mails.");
		/// 					Console.WriteLine();
		///
		/// 					Console.WriteLine("Successful rows: ");
		/// 					Console.WriteLine(mailer.JobsSuccessful.GetIndicesAsString(null, null));
		/// 					Console.WriteLine();
		///
		/// 					Console.WriteLine("Failed rows: ");
		/// 					Console.WriteLine(mailer.JobsFailed.GetIndicesAsString(null, null));
		/// 				}
		/// 				Console.WriteLine();
		///
		/// 				// Put failed data rows from mailer.JobsFailed back into the pending queue (mailer.JobsPending).
		/// 				mailer.RetryFailedJobs();
		///
		/// 				// Clear the list of successful rows because we already displayed all successful
		/// 				// results of the first run. Next time, we want to display only those successful
		/// 				// results which had been achieved on the second run only.
		/// 				mailer.JobsSuccessful.Clear();
		/// 			}
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Data
		/// Imports System.Data.OleDb
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Reports successful attempt of sending e-mail.
		/// 	Shared Sub mailer_MessageSent(ByVal sender As Object, ByVal e As SmtpMessageSentEventArgs)
		/// 		' Display e-mail address of the successful e-mail.
		/// 		Console.WriteLine(e.MergeTable.Rows(e.MergeRowIndex)("Email") &amp; " SUCCEEDED")
		/// 	End Sub
		///
		/// 	' Reports failed attempt of sending e-mail.
		/// 	Shared Sub mailer_MessageNotSent(ByVal sender As Object, ByVal e As SmtpMessageNotSentEventArgs)
		/// 		' Display e-mail address of the failed e-mail.
		/// 		Console.WriteLine(e.MergeTable.Rows(e.MergeRowIndex)("Email") &amp; " FAILED")
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim mailer As Smtp = New Smtp
		///
		/// 		' Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		' and increase performance. Note that not all SMTP servers support this.
		///
		/// 		' mailer.MaxThreadCount = -1;
		///
		/// 		' Subscribe to events to track send bulk mail progress.
		/// 		AddHandler mailer.MessageSent, AddressOf mailer_MessageSent
		/// 		AddHandler mailer.MessageNotSent, AddressOf mailer_MessageNotSent
		///
		/// 		' Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret")
		///
		/// 		' Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;"
		/// 		mailer.Message.To.AsString = "##Email##"
		/// 		mailer.Message.Subject = "Our Jan/2007 newsletter"
		///
		/// 		' Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;"
		///
		/// 		' Specify database connection string (it may be different in your case).
		/// 		Dim connParams As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;"
		///
		/// 		' Make two runs of mail merge. If e-mails created from some data rows fail,
		/// 		' we'll attempt to resend them on the second run.
		/// 		Dim i As Integer
		/// 		For i = 0 To 1
		/// 			' Initial run.
		/// 			If i = 0 Then
		/// 				' Connect to the database and populate mail merge job to-do list with
		/// 				' the data from "mailing_list" table.
		/// 				Dim conn As OleDbConnection
		/// 				Try
		/// 					conn = New OleDbConnection(connParams)
		///
		/// 					' Open the connection and get the data.
		/// 					Dim command As OleDbCommand = New OleDbCommand("SELECT * FROM mailing_list", conn)
		/// 					conn.Open()
		/// 					Dim adapter As OleDbDataAdapter = New OleDbDataAdapter
		/// 					Dim table As DataTable = New DataTable
		/// 					adapter.SelectCommand = command
		/// 					adapter.Fill(table)
		///
		/// 					' Create a job which is the following task for MailBee: perform mail merge over
		/// 					' the specified data table and then send out each resulting e-mail to
		/// 					' the recipients which appear in the resulting messages. "bounce@domain.com"
		/// 					' address will be used as Return-Path (i.e. sender e-mail address).
		/// 					mailer.AddJob(Nothing, "bounce@domain.com", Nothing, table)
		/// 				Finally
		/// 					If Not conn Is Nothing Then
		/// 						conn.Close()
		/// 					End If
		/// 				End Try
		/// 			End If
		///
		/// 			' Run the job. The actual mail merge takes place here.
		/// 			mailer.SendJobs()
		/// 			Console.WriteLine()
		///
		/// 			' Report results (row indices in the data table) to the console.
		/// 			If mailer.JobsFailed.Count = 0 Then
		/// 				Console.WriteLine("All of the rows of the table have been processed and sent as e-mails.")
		/// 				Exit For
		/// 			Else
		/// 				If mailer.JobsSuccessful.Count = 0 Then
		/// 					Console.WriteLine("None of the rows of the table has been processed and sent as e-mail.")
		/// 				Else
		/// 					Console.WriteLine("Not all rows of the table have been processed and sent as e-mails.")
		/// 					Console.WriteLine()
		///
		/// 					Console.WriteLine("Successful rows: ")
		/// 					Console.WriteLine(mailer.JobsSuccessful.GetIndicesAsString(Nothing, Nothing))
		/// 					Console.WriteLine()
		///
		/// 					Console.WriteLine("Failed rows: ")
		/// 					Console.WriteLine(mailer.JobsFailed.GetIndicesAsString(Nothing, Nothing))
		/// 				End If
		/// 				Console.WriteLine()
		///
		/// 				' Put failed data rows from mailer.JobsFailed back into the pending queue (mailer.JobsPending).
		/// 				mailer.RetryFailedJobs()
		///
		/// 				' Clear the list of successful rows because we already displayed all successful
		/// 				' results of the first run. Next time, we want to display only those successful
		/// 				' results which had been achieved on the second run only.
		/// 				mailer.JobsSuccessful.Clear()
		/// 			End If
		/// 		Next
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B08 RID: 2824 RVA: 0x00030062 File Offset: 0x0002F062
		public void RetryFailedJobs()
		{
			this.ad.af();
		}

		/// <summary>
		/// Sends out all e-mails in the pending jobs queue (including e-mails generated via mail merge).
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.StopJobsOnError" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" />
		/// </summary>
		/// <returns><b>true</b> if the entire queue of the pending jobs had been processed; <b>false</b> if the operation was stopped due to an error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method takes <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" /> collection as an input and processes all the jobs in it.
		/// For jobs consisting of sending a single e-mail message, this e-mail gets sent. For mail merge jobs,
		/// mail merge is performed so that the original mail merge job is split into smaller jobs (for mail merge of N data rows, N jobs generated)
		/// and the resulting e-mail messages are sent.</para>
		/// <para>To place mail merge job into the queue, use <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)">AddJob(string, string, EmailAddressCollection, DataTable)</see> or
		/// <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.IDataReader)">AddJob(string, string, EmailAddressCollection, IDataReader)</see> overloads.
		/// To queue sending of a single e-mail message, use <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection)" /> overload.</para>
		/// <para>To sign each outgoing e-mail with DomainKeys/DKIM signature, subscribe to <see cref="E:MailBee.SmtpMail.Smtp.SendingMessage" /> event and call <c>e.MailMessage.DomainKeysSign</c> in the event handler
		/// (assuming <c>e</c> is <see cref="T:MailBee.SmtpMail.SmtpSendingMessageEventArgs" /> parameter of the event handler).</para>
		/// <para>While <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> method is running, it takes the jobs one by one from <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" /> collection into <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" />.
		/// Once certain job completes successfully, it's moved into <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" />. If, however, it failed, it's moved into <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" />.
		/// For more information on how jobs are processed, see <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable,System.Object,System.Boolean,System.Boolean)" /> overload and <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />
		/// method topics.</para>
		/// <para><see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> method can be used to put failed jobs back into the pending queue (except of the jobs created from <see cref="T:System.Data.IDataReader" />).
		/// This can be used to try to re-send failed messages again.</para>
		/// <para>By default, jobs are processed in a single-thread mode. The developer may
		/// achieve better performance enabling multi-thread mode (see <see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> property for details).</para>
		/// <para><see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> must be set BEFORE <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> gets called.</para>
		/// <para>If large amount of e-mails is sent to an SMTP relay server, it might be efficient to tune some properties of
		/// <see cref="T:MailBee.SmtpMail.SmtpServer" /> object representing this server in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection. For instance, tuning <see cref="P:MailBee.SmtpMail.SmtpServer.MaxConnectionCount" />,
		/// <see cref="P:MailBee.SmtpMail.SmtpServer.MaxSendPerSessionCount" />, and <see cref="P:MailBee.SmtpMail.SmtpServer.PauseInterval" /> property values can improve sending performance or overcome issues
		/// caused by various restictions implied by the SMTP server (such as limitation of maximum number of e-mails per second from a single IP address).</para>
		/// <para>If you need to submit e-mails directly to the pickup folder for subsequent delivery with MailBee.NET Queue or IIS SMTP service,
		/// use <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> method instead.</para>
		/// <note><see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> will never stop on failures and always succeed if <see cref="P:MailBee.SmtpMail.Smtp.StopJobsOnError" /> is <b>false</b>.</note>
		/// </remarks>
		/// <example>This sample processes 2 jobs ("mail merge" job and "single e-mail" job) and reports the results to the console.
		/// <code lang="C#">
		/// using System;
		/// using System.Data;
		/// using System.Data.OleDb;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// Reports successful attempt of sending mail merge e-mail.
		/// 	static void mailer_MessageSent(object sender, SmtpMessageSentEventArgs e)
		/// 	{
		/// 		// Ignore notification e-mail (it's not mail merge).
		/// 		if (e.MergeTable != null)
		/// 		{
		/// 			// Display e-mail address of the successful e-mail.
		/// 			Console.WriteLine(e.MergeTable.Rows[e.MergeRowIndex]["Email"] + " SUCCEEDED");
		/// 		}
		/// 	}
		///
		/// 	// Reports failed attempt of sending mail merge e-mail.
		/// 	static void mailer_MessageNotSent(object sender, SmtpMessageNotSentEventArgs e)
		/// 	{
		/// 		// Ignore notification e-mail (it's not mail merge).
		/// 		if (e.MergeTable != null)
		/// 		{
		/// 			// Display e-mail address of the failed e-mail.
		/// 			Console.WriteLine(e.MergeTable.Rows[e.MergeRowIndex]["Email"] + " FAILED");
		/// 		}
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		// and increase performance. Note that not all SMTP servers support this.
		///
		/// 		// mailer.MaxThreadCount = -1;
		///
		/// 		// Subscribe to events to track send bulk mail progress.
		/// 		mailer.MessageSent += new SmtpMessageSentEventHandler(mailer_MessageSent);
		/// 		mailer.MessageNotSent += new SmtpMessageNotSentEventHandler(mailer_MessageNotSent);
		///
		/// 		// Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret");
		///
		/// 		// Uncomment next line if ESMTP CHUNKING causes problems with your server (usually, with MS Exchange).
		/// 		// mailer.SmtpServers[0].SmtpOptions = ExtendedSmtpOptions.NoChunking;
		///
		/// 		// Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;";
		/// 		mailer.Message.To.AsString = "##Email##";
		/// 		mailer.Message.Subject = "Our Jan/2007 newsletter";
		///
		/// 		// Setup plain-text body template.
		/// 		mailer.Message.BodyPlainText = "##Body##";
		///
		/// 		// Specify database connection string (it may be different in your case).
		/// 		string connParams = @"Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;";
		///
		/// 		// Connect to the database and populate mail merge job to-do list with
		/// 		// the data from "mailing_list" table.
		/// 		using (OleDbConnection conn = new OleDbConnection(connParams))
		/// 		{
		/// 			// Open the connection and get the data.
		/// 			OleDbCommand command = new OleDbCommand("SELECT * FROM mailing_list", conn);
		/// 			conn.Open();
		/// 			OleDbDataAdapter adapter = new OleDbDataAdapter();
		/// 			DataTable table = new DataTable();
		/// 			adapter.SelectCommand = command;
		/// 			adapter.Fill(table);
		///
		/// 			// Create a job which is the following task for MailBee: perform mail merge over
		/// 			// the specified data table and then send out each resulting e-mail to
		/// 			// the recipients which appear in the resulting messages. "bounce@domain.com"
		/// 			// address will be used as Return-Path (i.e. sender e-mail address).
		/// 			mailer.AddJob("1", "bounce@domain.com", null, table);
		/// 		}
		///
		/// 		// Create a job which is a task of sending a notification e-mail to the originator
		/// 		// of the newsletter regarding completion of bulk mailing.
		/// 		mailer.Message.To.AsString = "John Doe &lt;john.doe@domain.com&gt;";
		/// 		mailer.Message.Subject = "Status: Our Jan/2007 newsletter";
		/// 		mailer.Message.BodyPlainText = "Newsletter sent out";
		/// 		mailer.AddJob("2", null, null);
		///
		/// 		// Run both jobs. The actual mail merge (job #1) and
		/// 		// sending a single e-mail (job #2) takes place here.
		/// 		mailer.SendJobs();
		/// 		Console.WriteLine();
		///
		/// 		// Report results to the console.
		/// 		if (mailer.JobsFailed.Count == 0)
		/// 		{
		/// 			Console.WriteLine("All e-mails have been sent.");
		/// 		}
		/// 		else
		/// 		{
		/// 			if (mailer.JobsSuccessful.Count == 0)
		/// 			{
		/// 				Console.WriteLine("No e-mails have been sent.");
		/// 			}
		/// 			else
		/// 			{
		/// 				Console.WriteLine("Some e-mails have not been sent.");
		/// 				Console.WriteLine();
		///
		/// 				// Report mail merge results (job #1).
		/// 				Console.WriteLine("Successful mail merge data rows: ");
		/// 				Console.WriteLine(mailer.JobsSuccessful.GetIndicesAsString(null, "1"));
		/// 				Console.WriteLine();
		/// 				Console.WriteLine("Failed mail merge data rows: ");
		/// 				Console.WriteLine(mailer.JobsFailed.GetIndicesAsString(null, "1"));
		/// 				Console.WriteLine();
		///
		/// 				// Report notification e-mail results (job #2).
		/// 				if (mailer.JobsFailed.GetIndicesAsString(null, "2") == string.Empty)
		/// 				{
		/// 					Console.WriteLine("Notification e-mail has been sent.");
		/// 				}
		/// 				else
		/// 				{
		/// 					Console.WriteLine("Notification e-mail has not been sent.");
		/// 				}
		/// 			}
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Data
		/// Imports System.Data.OleDb
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Reports successful attempt of sending mail merge e-mail.
		/// 	Shared Sub mailer_MessageSent(ByVal sender As Object, ByVal e As SmtpMessageSentEventArgs)
		/// 		' Ignore notification e-mail (it's not mail merge).
		/// 		If Not e.MergeTable Is Nothing Then
		/// 			' Display e-mail address of the successful e-mail.
		/// 			Console.WriteLine(e.MergeTable.Rows(e.MergeRowIndex)("Email") &amp; " SUCCEEDED")
		/// 		End If
		/// 	End Sub
		///
		/// 	' Reports failed attempt of sending mail merge e-mail.
		/// 	Shared Sub mailer_MessageNotSent(ByVal sender As Object, ByVal e As SmtpMessageNotSentEventArgs)
		/// 		' Ignore notification e-mail (it's not mail merge).
		/// 		If Not e.MergeTable Is Nothing Then
		/// 			' Display e-mail address of the failed e-mail.
		/// 			Console.WriteLine(e.MergeTable.Rows(e.MergeRowIndex)("Email") &amp; " FAILED")
		/// 		End If
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim mailer As Smtp = New Smtp
		///
		/// 		' Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		' and increase performance. Note that not all SMTP servers support this.
		///
		/// 		' mailer.MaxThreadCount = -1;
		///
		/// 		' Subscribe to events to track send bulk mail progress.
		/// 		AddHandler mailer.MessageSent, AddressOf mailer_MessageSent
		/// 		AddHandler mailer.MessageNotSent, AddressOf mailer_MessageNotSent
		///
		/// 		' Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret")
		///
		/// 		' Uncomment next line if ESMTP CHUNKING causes problems with your server (usually, with MS Exchange).
		/// 		' mailer.SmtpServers(0).SmtpOptions = ExtendedSmtpOptions.NoChunking
		///
		/// 		' Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;"
		/// 		mailer.Message.To.AsString = "##Email##"
		/// 		mailer.Message.Subject = "Our Jan/2007 newsletter"
		///
		/// 		' Setup plain-text body template.
		/// 		mailer.Message.BodyPlainText = "##Body##"
		///
		/// 		' Specify database connection string (it may be different in your case).
		/// 		Dim connParams As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;"
		///
		/// 		' Connect to the database and populate mail merge job to-do list with
		/// 		' the data from "mailing_list" table.
		/// 		Dim conn As OleDbConnection
		/// 		Try
		/// 			conn = New OleDbConnection(connParams)
		///
		/// 			' Open the connection and get the data.
		/// 			Dim command As OleDbCommand = New OleDbCommand("SELECT * FROM mailing_list", conn)
		/// 			conn.Open()
		/// 			Dim adapter As OleDbDataAdapter = New OleDbDataAdapter
		/// 			Dim table As DataTable = New DataTable
		/// 			adapter.SelectCommand = command
		/// 			adapter.Fill(table)
		///
		/// 			' Create a job which is the following task for MailBee: perform mail merge over
		/// 			' the specified data table and then send out each resulting e-mail to
		/// 			' the recipients which appear in the resulting messages. "bounce@domain.com"
		/// 			' address will be used as Return-Path (i.e. sender e-mail address).
		/// 			mailer.AddJob("1", "bounce@domain.com", Nothing, table)
		/// 		Finally
		/// 			If Not conn Is Nothing Then
		/// 				conn.Close()
		/// 			End If
		/// 		End Try
		///
		/// 		' Create a job which is a task of sending a notification e-mail to the originator
		/// 		' of the newsletter regarding completion of bulk mailing.
		/// 		mailer.Message.To.AsString = "John Doe &lt;john.doe@domain.com&gt;"
		/// 		mailer.Message.Subject = "Status: Our Jan/2007 newsletter"
		/// 		mailer.Message.BodyPlainText = "Newsletter sent out"
		/// 		mailer.AddJob("2", Nothing, Nothing)
		///
		/// 		' Run both jobs. The actual mail merge (job #1) and
		/// 		' sending a single e-mail (job #2) takes place here.
		/// 		mailer.SendJobs()
		/// 		Console.WriteLine()
		///
		/// 		' Report results to the console.
		/// 		If mailer.JobsFailed.Count = 0 Then
		/// 			Console.WriteLine("All e-mails have been sent.")
		/// 		Else
		/// 			If mailer.JobsSuccessful.Count = 0 Then
		/// 				Console.WriteLine("No e-mails have been sent.")
		/// 			Else
		/// 				Console.WriteLine("Some e-mails have not been sent.")
		/// 				Console.WriteLine()
		///
		/// 				' Report mail merge results (job #1).
		/// 				Console.WriteLine("Successful mail merge data rows: ")
		/// 				Console.WriteLine(mailer.JobsSuccessful.GetIndicesAsString(Nothing, "1"))
		/// 				Console.WriteLine()
		/// 				Console.WriteLine("Failed mail merge data rows: ")
		/// 				Console.WriteLine(mailer.JobsFailed.GetIndicesAsString(Nothing, "1"))
		/// 				Console.WriteLine()
		///
		/// 				' Report notification e-mail results (job #2).
		/// 				If mailer.JobsFailed.GetIndicesAsString(Nothing, "2") = String.Empty Then
		/// 					Console.WriteLine("Notification e-mail has been sent.")
		/// 				Else
		/// 					Console.WriteLine("Notification e-mail has not been sent.")
		/// 				End If
		/// 			End If
		/// 		End If
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B09 RID: 2825 RVA: 0x0003006F File Offset: 0x0002F06F
		public bool SendJobs()
		{
			return this.ad.y();
		}

		/// <summary>
		/// Begins an asynchronous request to process the pending jobs and send out the resulting e-mails.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SendJobs" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references asynchronous sending e-mails accordingly the assigned pending jobs.</returns>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> method.
		/// </remarks>
		/// <example>
		/// This console sample performs mail merge asynchronously. The sample gets notified of mail merge completion by using a callback function.
		/// <code lang="C#">
		/// using System;
		/// using System.Data;
		/// using System.Data.OleDb;
		/// using System.Threading;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	private static bool finished = false;
		///
		/// 	// SendJobs callback function.
		/// 	private static void SendJobsCallback(IAsyncResult result)
		/// 	{
		/// 		Smtp mailer = (Smtp)result.AsyncState;
		///
		/// 		mailer.EndSendJobs();
		///
		/// 		// Report results (row indices in the data table) to the console.
		/// 		if (mailer.JobsFailed.Count == 0)
		/// 		{
		/// 			Console.WriteLine("Newsletter has been sent out without any errors.");
		/// 		}
		/// 		else
		/// 		{
		/// 			if (mailer.JobsSuccessful.Count == 0)
		/// 			{
		/// 				Console.WriteLine("All newsletter e-mails failed to be sent.");
		/// 			}
		/// 			else if (mailer.JobsFailed.Count &gt; 0)
		/// 			{
		/// 				Console.WriteLine("Not all newsletter e-mails have been sent.");
		/// 				Console.WriteLine();
		///
		/// 				// Obtain a reference to the DataTable used for mail merge.
		/// 				DataTable table = mailer.JobsFailed[0].MergeTable;
		///
		/// 				Console.WriteLine("Successful rows: ");
		/// 				Console.WriteLine(mailer.JobsSuccessful.GetIndicesAsString(table, null));
		/// 				Console.WriteLine();
		///
		/// 				Console.WriteLine("Failed rows: ");
		/// 				Console.WriteLine(mailer.JobsFailed.GetIndicesAsString(table, null));
		/// 			}
		/// 			else
		/// 			{
		/// 				Console.WriteLine("There was nothing to send.");
		/// 			}
		/// 		}
		///
		/// 		Console.WriteLine();
		///
		/// 		finished = true;
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		// and increase performance. Note that not all SMTP servers support this.
		///
		/// 		// mailer.MaxThreadCount = -1;
		///
		/// 		// Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret");
		///
		/// 		// Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;";
		/// 		mailer.Message.To.AsString = "##Name## &lt;##Email##&gt;";
		/// 		mailer.Message.Subject = "Our newsletter";
		///
		/// 		// Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;";
		///
		/// 		// Specify database connection string (it may be different in your case).
		/// 		string connParams = @"Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;";
		///
		/// 		// Connect to the database and populate mail merge job to-do list with
		/// 		// the data from "mailing_list" table.
		/// 		using (OleDbConnection conn = new OleDbConnection(connParams))
		/// 		{
		/// 			// Open the connection and get the data.
		/// 			OleDbCommand command = new OleDbCommand("SELECT * FROM mailing_list", conn);
		/// 			conn.Open();
		/// 			DataTable table = new DataTable();
		/// 			OleDbDataAdapter adapter = new OleDbDataAdapter();
		/// 			adapter.SelectCommand = command;
		/// 			adapter.Fill(table);
		///
		/// 			// Create a job which is the following task for MailBee: perform mail merge
		/// 			// of a newsletter template with data rows of the specified data table and
		/// 			// send out each resulting e-mail to its intended recipients.
		/// 			mailer.AddJob(null, null, null, table);
		/// 		}
		///
		/// 		// Start processing jobs. The actual mail merge takes place here.
		/// 		mailer.BeginSendJobs(new AsyncCallback(SendJobsCallback), mailer);
		///
		/// 		// Can do anything else while the mail merge takes place in the background.
		/// 		while (!finished)
		/// 		{
		/// 			Thread.Sleep(1000);
		/// 		}
		///
		/// 		Console.WriteLine("Processing jobs done.");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Data
		/// Imports System.Data.OleDb
		/// Imports System.Threading
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	Private Shared finished As Boolean = False
		///
		/// 	' SendJobs callback function.
		/// 	Private Shared Sub SendJobsCallback(ByVal result As IAsyncResult)
		/// 		Dim mailer As Smtp = CType(result.AsyncState, Smtp)
		///
		/// 		mailer.EndSendJobs()
		///
		/// 		' Report results (row indices in the data table) to the console.
		/// 		If mailer.JobsFailed.Count = 0 Then
		/// 			Console.WriteLine("Newsletter has been sent out without any errors.")
		/// 		Else
		/// 			If mailer.JobsSuccessful.Count = 0 Then
		/// 				Console.WriteLine("All newsletter e-mails failed to be sent.")
		/// 			ElseIf mailer.JobsFailed.Count &gt; 0 Then
		/// 				Console.WriteLine("Not all newsletter e-mails have been sent.")
		/// 				Console.WriteLine()
		///
		/// 				' Obtain a reference to the DataTable used for mail merge.
		/// 				Dim table As DataTable = mailer.JobsFailed(0).MergeTable
		///
		/// 				Console.WriteLine("Successful rows: ")
		/// 				Console.WriteLine(mailer.JobsSuccessful.GetIndicesAsString(table, Nothing))
		/// 				Console.WriteLine()
		///
		/// 				Console.WriteLine("Failed rows: ")
		/// 				Console.WriteLine(mailer.JobsFailed.GetIndicesAsString(table, Nothing))
		/// 			Else
		/// 				Console.WriteLine("There was nothing to send.")
		/// 			End If
		/// 		End If
		///
		/// 		Console.WriteLine()
		///
		/// 		finished = True
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim mailer As Smtp = New Smtp
		///
		/// 		' Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		' and increase performance. Note that not all SMTP servers support this.
		///
		/// 		' mailer.MaxThreadCount = -1;
		///
		/// 		' Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret")
		///
		/// 		' Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;"
		/// 		mailer.Message.To.AsString = "##Name## &lt;##Email##&gt;"
		/// 		mailer.Message.Subject = "Our newsletter"
		///
		/// 		' Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;"
		///
		/// 		' Specify database connection string (it may be different in your case).
		/// 		Dim connParams As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;"
		///
		/// 		' Connect to the database and populate mail merge job to-do list with
		/// 		' the data from "mailing_list" table.
		/// 		Dim conn As OleDbConnection
		/// 		Try
		/// 			conn = New OleDbConnection(connParams)
		///
		/// 			' Open the connection and get the data.
		/// 			Dim command As OleDbCommand = New OleDbCommand("SELECT * FROM mailing_list", conn)
		/// 			conn.Open()
		/// 			Dim table As DataTable = New DataTable
		/// 			Dim adapter As OleDbDataAdapter = New OleDbDataAdapter
		/// 			adapter.SelectCommand = command
		/// 			adapter.Fill(table)
		///
		/// 			' Create a job which is the following task for MailBee: perform mail merge
		/// 			' of a newsletter template with data rows of the specified data table and
		/// 			' send out each resulting e-mail to its intended recipients.
		/// 			mailer.AddJob(Nothing, Nothing, Nothing, table)
		/// 		Finally
		/// 			If Not conn Is Nothing Then
		/// 				conn.Close()
		/// 			End If
		/// 		End Try
		///
		/// 		' Start processing jobs. The actual mail merge takes place here.
		/// 		mailer.BeginSendJobs(New AsyncCallback(AddressOf SendJobsCallback), mailer)
		///
		/// 		' Can do anything else while the mail merge takes place in the background.
		/// 		While Not finished
		/// 			Thread.Sleep(1000)
		/// 		End While
		///
		/// 		Console.WriteLine("Processing jobs done.")
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B0A RID: 2826 RVA: 0x0003007C File Offset: 0x0002F07C
		[Obsolete("This method is obsolete in .NET 4.5+. Use SendJobsAsync instead.")]
		public IAsyncResult BeginSendJobs(AsyncCallback callback, object state)
		{
			return this.ad.d(callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for processing the pending jobs and
		/// sending out the resulting e-mails.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.BeginSendJobs(System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		// Token: 0x06000B0B RID: 2827 RVA: 0x0003008B File Offset: 0x0002F08B
		public bool EndSendJobs()
		{
			return this.ad.@as();
		}

		/// <summary>
		/// Notifies MailBee to stop processing jobs, completing sending out of all messages currently being processed.
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.StopJobsOnError" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.Abort" />
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">The operation currently in progress is
		/// not processing jobs so it cannot be stopped with this method.</exception>
		/// <remarks>
		/// <para>This method can be used to suspend jobs processing, if desired. Once <see cref="M:MailBee.SmtpMail.Smtp.StopJobs" /> method
		/// is called and sending of all e-mail messages currently being processed is completed,
		/// the sending operation stops.</para>
		/// <para>This method can stop submitting e-mails to the pickup folder (initiated with <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> method)
		/// as well as sending e-mails out.</para>
		/// <para>Because this method does not stop jobs processing immediately but simply tells MailBee to
		/// do not process new e-mails, it may take some time to complete processing e-mails currently being
		/// sent. Thus, the component will still be busy (<see cref="P:MailBee.SmtpMail.Smtp.IsBusy" /> is <b>true</b>) after this method
		/// completes. To stop processing jobs immediately, the developer should rather use <see cref="M:MailBee.SmtpMail.Smtp.Abort" /> method.</para>
		/// <para>To resume the stopped process, the developer should call the same method that was originally
		/// called to start the processing (for instance, <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> or <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> method).</para>
		/// <para>If you want to make jobs processing stop automatically whenever an error occurs (i.e. any e-mail could not be sent),
		/// set <see cref="P:MailBee.SmtpMail.Smtp.StopJobsOnError" /> property to <b>true</b> before starting processing jobs.</para>
		/// <note>It's not possible to use <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> method to resume the stopped mail-merge process.
		/// To resume the mail-merge processing initiated with <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> method, use <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> method.</note>
		/// </remarks>
		/// <example>
		/// This console sample sends mail merge out, stopping the entire process if number of consecutive failures to send an e-mail
		/// exceeds 10. This allows the application to skip random errors of sending e-mails to specific e-mail addresses but stop
		/// processing in the case if the error becomes permanent. It's assumed that it's unusual to get 10 bad e-mail addresses one-by-one
		/// and such situation should be treated as possible failure of the mail server itself.
		/// <note>If the application is made multi-threaded (<see cref="P:MailBee.SmtpMail.Smtp.MaxThreadCount" /> is not 1), multiple threads
		/// will access <c>failureCount</c> variable simultaneously. Thus, to keep <c>failureCount</c> value accurate,
		/// the application must synchronize access to it. However, exact value of <c>failureCount</c> is not important in our case
		/// (even if synchronization issues made it evaluate to, let's say, 9 or 12 instead of 10) since we only need it to determine
		/// if it's big or not. It's no big difference if the application stopped after 9 or after 10 (or 12) consecutive failures.</note>
		/// <code lang="C#">
		/// using System;
		/// using System.Data;
		/// using System.Data.OleDb;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// Number of continuous failures (a series of failures occurring one-by-one).
		/// 	static int failureCount	= 0;
		///
		/// 	// If any e-mail succeeded, reset the counter.
		/// 	static void mailer_MessageSent(object sender, SmtpMessageSentEventArgs e)
		/// 	{
		/// 		failureCount = 0;
		/// 		Console.WriteLine("Message sent.");
		/// 	}
		///
		/// 	// Increment the counter.
		/// 	static void mailer_MessageNotSent(object sender, SmtpMessageNotSentEventArgs e)
		/// 	{
		/// 		failureCount++;
		/// 		Console.WriteLine("Message not sent.");
		///
		/// 		if (failureCount &gt; 10)
		/// 		{
		/// 			// Tolerate no longer than 10 failures one-by-one.
		/// 			((Smtp)sender).StopJobs();
		/// 			Console.WriteLine("Too many messages not sent.");
		/// 		}
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		// and increase performance. Note that not all SMTP servers support this.
		///
		/// 		// mailer.MaxThreadCount = -1;
		///
		/// 		// Subscribe to events to track send bulk mail progress.
		/// 		mailer.MessageSent += new SmtpMessageSentEventHandler(mailer_MessageSent);
		/// 		mailer.MessageNotSent += new SmtpMessageNotSentEventHandler(mailer_MessageNotSent);
		///
		/// 		// Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret");
		///
		/// 		// Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;";
		/// 		mailer.Message.To.AsString = "##Name## &lt;##Email##&gt;";
		/// 		mailer.Message.Subject = "Our Jan/2007 newsletter";
		///
		/// 		// Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;";
		///
		/// 		// Specify database connection string (it may be different in your case).
		/// 		string connParams = @"Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;";
		///
		/// 		DataTable table = new DataTable();
		///
		/// 		// Connect to the database and populate mail merge job to-do list with
		/// 		// the data from "mailing_list" table.
		/// 		using (OleDbConnection conn = new OleDbConnection(connParams))
		/// 		{
		/// 			// Open the connection and get the data.
		/// 			OleDbCommand command = new OleDbCommand("SELECT * FROM mailing_list", conn);
		/// 			conn.Open();
		/// 			OleDbDataAdapter adapter = new OleDbDataAdapter();
		/// 			adapter.SelectCommand = command;
		/// 			adapter.Fill(table);
		/// 		}
		///
		/// 		// Run mail merge.
		/// 		mailer.SendMailMerge(null, null, table);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Data
		/// Imports System.Data.OleDb
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Number of continuous failures (a series of failures occurring one-by-one).
		/// 	Shared failureCount As Integer = 0
		///
		/// 	' If any e-mail succeeded, reset the counter.
		/// 	Shared Sub mailer_MessageSent(ByVal sender As Object, ByVal e As SmtpMessageSentEventArgs)
		/// 		failureCount = 0
		/// 		Console.WriteLine("Message sent.")
		/// 	End Sub
		///
		/// 	' Increment the counter.
		/// 	Shared Sub mailer_MessageNotSent(ByVal sender As Object, ByVal e As SmtpMessageNotSentEventArgs)
		/// 		failureCount = failureCount + 1
		/// 		Console.WriteLine("Message not sent.")
		///
		/// 		If failureCount &gt; 10 Then
		/// 			' Tolerate no longer than 10 failures one-by-one.
		/// 			CType(sender, Smtp).StopJobs()
		/// 			Console.WriteLine("Too many messages not sent.")
		/// 		End If
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim mailer As Smtp = New Smtp
		///
		/// 		' Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		' and increase performance. Note that not all SMTP servers support this.
		///
		/// 		' mailer.MaxThreadCount = -1;
		///
		/// 		' Subscribe to events to track send bulk mail progress.
		/// 		AddHandler mailer.MessageSent, AddressOf mailer_MessageSent
		/// 		AddHandler mailer.MessageNotSent, AddressOf mailer_MessageNotSent
		///
		/// 		' Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret")
		///
		/// 		' Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;"
		/// 		mailer.Message.To.AsString = "##Name## &lt;##Email##&gt;"
		/// 		mailer.Message.Subject = "Our Jan/2007 newsletter"
		///
		/// 		' Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;"
		///
		/// 		' Specify database connection string (it may be different in your case).
		/// 		Dim connParams As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;"
		///
		/// 		Dim table As DataTable = New DataTable
		///
		/// 		' Connect to the database and populate mail merge job to-do list with
		/// 		' the data from "mailing_list" table.
		/// 		Dim conn As OleDbConnection
		/// 		Try
		/// 			conn = New OleDbConnection(connParams)
		///
		/// 			' Open the connection and get the data.
		/// 			Dim command As OleDbCommand = New OleDbCommand("SELECT * FROM mailing_list", conn)
		/// 			conn.Open()
		/// 			Dim adapter As OleDbDataAdapter = New OleDbDataAdapter
		/// 			adapter.SelectCommand = command
		/// 			adapter.Fill(table)
		/// 		Finally
		/// 			If Not conn Is Nothing Then
		/// 				conn.Close()
		/// 			End If
		/// 		End Try
		///
		/// 		' Run mail merge.
		/// 		mailer.SendMailMerge(Nothing, Nothing, table)
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B0C RID: 2828 RVA: 0x00030098 File Offset: 0x0002F098
		public void StopJobs()
		{
			this.ad.r();
		}

		/// <overloads>Creates a series of e-mails based on an e-mail message template and a data source
		/// and sends these e-mails out.</overloads>
		/// <summary>
		/// Creates a series of e-mails based on an e-mail message template and a data table
		/// and sends these e-mails out.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" />
		/// </summary>
		/// <param name="senderEmailPattern">The e-mail address template of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address template will be taken from <see cref="P:MailBee.SmtpMail.Smtp.From" /> property.
		/// </param>
		/// <param name="recipientsPattern">The pattern of the message recipients. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists.</param>
		/// <param name="mergeTable">The data source for mail merge.</param>
		/// <returns><b>true</b> if the entire mail merge has been processed; <b>false</b> if the operation was stopped due to an error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>Use this method to prepare the mail merge task (job) and immediately process it.
		/// <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> method simply calls <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />
		/// and then <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" />.</para>
		/// <note>Mail merge over database is not supported in .NET Core and UWP editions yet. This method in not available these.</note>
		/// <para>If <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" /> queue already contained some jobs to the moment of <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> call, these jobs will be processed too.</para>
		/// <para>To sign each outgoing e-mail with DomainKeys/DKIM signature, subscribe to <see cref="E:MailBee.SmtpMail.Smtp.SendingMessage" /> event and call <c>e.MailMessage.DomainKeysSign</c> in the event handler
		/// (assuming <c>e</c> is <see cref="T:MailBee.SmtpMail.SmtpSendingMessageEventArgs" /> parameter of the event handler).</para>
		/// <para>By default, <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> method won't stop if any e-mail message in the mail merge series failed to be sent. Thus, the method always succeeds.
		/// The developer can use <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> and <see cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" /> events to keep track of successful and failed e-mails while <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />
		/// method is in progress, or examine <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> and <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collections after <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> completes.</para>
		/// <para>However, it's possible to make <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> method fail if any of the e-mails in the series fail to be sent. To achieve this, set
		/// <see cref="P:MailBee.SmtpMail.Smtp.StopJobsOnError" /> to <b>true</b> prior to calling <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />.</para>
		/// <para>If any e-mails within the mail merge job failed to be sent,
		/// the developer can use <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> method to put all failed send-mail jobs back
		/// from <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> into <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" /> and then call <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" />
		/// to try sending them out again. Note that <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> will work for this overload which uses <see cref="T:System.Data.DataTable" /> as input but won't work for
		/// <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.IDataReader)">SendMailMerge(string, EmailAddressCollection, IDataReader)</see> version.</para>
		/// <para>Re-sending failed e-mails can be repeated multiple times, and it's allowed to use
		/// different sending methods each time. For instance, the developer can change SMTP relay server, try
		/// direct sending via DNS MX lookup, or even save e-mails as files for later delivery using <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> method.
		/// </para>
		/// <para>In the case if the application shuts down after performing mail merge (so there is no way
		/// to call <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> next time when the application starts since all the data has been lost),
		/// the application should save information regarding failed e-mails in a persistent storage such as database.
		/// For mail merge, there is no need to save the entire e-mails because the only thing which differs e-mails from each
		/// other is an index of a row in the data table which was used to create an e-mail from the template.
		/// Thus, it's enough to save data row indices only and then load them next time (provided that the template
		/// and the data table will be the same). See <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable,System.Object,System.Boolean,System.Boolean)" />
		/// topic for the code sample.
		/// </para>
		/// </remarks>
		/// <example>This console sample sends out a newsletter. Events are used to keep track of the mailing.
		/// E-mails are sent from "Return-Path" address different from "From:" address.
		/// This makes it easier to process bounced messages because each bounced message
		/// (produced for mail merge messages which could not be delivered) is sent to "Return-Path" address
		/// rather than "From:" address. Thus, each bounced message will have ID of the failed mail merge row
		/// in its "From:" field (and this "From:" will be taken from "Return-Path" of the originating e-mails).
		/// <code lang="C#">
		/// using System;
		/// using System.Data;
		/// using System.Data.OleDb;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// Reports readiness to start sending an e-mail.
		/// 	static void mailer_SendingMessage(object sender, SmtpSendingMessageEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the e-mail to be sent.
		/// 		Console.WriteLine(e.MergeTable.Rows[e.MergeRowIndex]["Email"] + " IS BEING SENT");
		/// 	}
		///
		/// 	// Reports successful attempt of sending mail merge e-mail.
		/// 	static void mailer_MessageSent(object sender, SmtpMessageSentEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the successful e-mail.
		/// 		Console.WriteLine(e.MergeTable.Rows[e.MergeRowIndex]["Email"] + " SUCCEEDED");
		/// 	}
		///
		/// 	// Reports failed attempt of sending mail merge e-mail.
		/// 	static void mailer_MessageNotSent(object sender, SmtpMessageNotSentEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the failed e-mail.
		/// 		Console.WriteLine(e.MergeTable.Rows[e.MergeRowIndex]["Email"] + " FAILED");
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		// and increase performance. Note that not all SMTP servers support this.
		///
		/// 		// mailer.MaxThreadCount = -1;
		///
		/// 		// Subscribe to events to track send bulk mail progress.
		/// 		mailer.SendingMessage += new SmtpSendingMessageEventHandler(mailer_SendingMessage);
		/// 		mailer.MessageSent += new SmtpMessageSentEventHandler(mailer_MessageSent);
		/// 		mailer.MessageNotSent += new SmtpMessageNotSentEventHandler(mailer_MessageNotSent);
		///
		/// 		// Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret");
		///
		/// 		// Uncomment next line if ESMTP CHUNKING causes problems with your server (usually, with MS Exchange).
		/// 		// mailer.SmtpServers[0].SmtpOptions = ExtendedSmtpOptions.NoChunking;
		///
		/// 		// Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;";
		/// 		mailer.Message.To.AsString = "##Email##";
		/// 		mailer.Message.Subject = "Our Jan/2007 newsletter";
		///
		/// 		// Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;";
		///
		/// 		// Specify database connection string (it may be different in your case).
		/// 		string connParams = @"Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;";
		///
		/// 		DataTable table = new DataTable();
		///
		/// 		// Connect to the database and populate mail merge job to-do list with
		/// 		// the data from "mailing_list" table.
		/// 		using (OleDbConnection conn = new OleDbConnection(connParams))
		/// 		{
		/// 			// Open the connection and get the data.
		/// 			OleDbCommand command = new OleDbCommand("SELECT * FROM mailing_list", conn);
		/// 			conn.Open();
		/// 			OleDbDataAdapter adapter = new OleDbDataAdapter();
		/// 			adapter.SelectCommand = command;
		/// 			adapter.Fill(table);
		/// 		}
		///
		/// 		// Create and run a job which is the following task for MailBee: perform mail merge
		/// 		// over the specified data table and then send out each resulting e-mail to
		/// 		// the recipients which appear in the resulting messages.
		/// 		// "bounce_Jan2007_&lt;ID&gt;@domain.com" (where &lt;ID&gt; is mailing_list.ID)
		/// 		// address will be used as Return-Path (i.e. sender e-mail address).
		/// 		// If there is a wildcard mailbox "bounce_Jan2007_*@domain.com", possible bounces
		/// 		// will arrive to this mailbox and have "From:" like "bounce_Jan2007_1@domain.com",
		/// 		// "bounce_Jan2007_4908@domain.com", etc and the application can then poll this
		/// 		// wildcard mailbox to unsubscribe records #1 and #4908 from database.
		/// 		mailer.SendMailMerge("bounce_Jan2007_##ID##@domain.com", null, table);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Data
		/// Imports System.Data.OleDb
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Reports readiness to start sending an e-mail.
		/// 	Shared Sub mailer_SendingMessage(ByVal sender As Object, ByVal e As SmtpSendingMessageEventArgs)
		/// 		' Display e-mail address of the e-mail to be sent.
		/// 		Console.WriteLine(e.MergeTable.Rows(e.MergeRowIndex)("Email") &amp; " IS BEING SENT")
		/// 	End Sub
		///
		/// 	' Reports successful attempt of sending mail merge e-mail.
		/// 	Shared Sub mailer_MessageSent(ByVal sender As Object, ByVal e As SmtpMessageSentEventArgs)
		/// 		' Display e-mail address of the successful e-mail.
		/// 		Console.WriteLine(e.MergeTable.Rows(e.MergeRowIndex)("Email") &amp; " SUCCEEDED")
		/// 	End Sub
		///
		/// 	' Reports failed attempt of sending mail merge e-mail.
		/// 	Shared Sub mailer_MessageNotSent(ByVal sender As Object, ByVal e As SmtpMessageNotSentEventArgs)
		/// 		' Display e-mail address of the failed e-mail.
		/// 		Console.WriteLine(e.MergeTable.Rows(e.MergeRowIndex)("Email") &amp; " FAILED")
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim mailer As Smtp = New Smtp
		///
		/// 		' Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		' and increase performance. Note that not all SMTP servers support this.
		///
		/// 		' mailer.MaxThreadCount = -1;
		///
		/// 		' Subscribe to events to track send bulk mail progress.
		/// 		AddHandler mailer.SendingMessage, AddressOf mailer_SendingMessage
		/// 		AddHandler mailer.MessageSent, AddressOf mailer_MessageSent
		/// 		AddHandler mailer.MessageNotSent, AddressOf mailer_MessageNotSent
		///
		/// 		' Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret")
		///
		/// 		' Uncomment next line if ESMTP CHUNKING causes problems with your server (usually, with MS Exchange).
		/// 		' mailer.SmtpServers(0).SmtpOptions = ExtendedSmtpOptions.NoChunking
		///
		/// 		' Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;"
		/// 		mailer.Message.To.AsString = "##Email##"
		/// 		mailer.Message.Subject = "Our Jan/2007 newsletter"
		///
		/// 		' Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;"
		///
		/// 		' Specify database connection string (it may be different in your case).
		/// 		Dim connParams As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;"
		///
		/// 		Dim table As DataTable = New DataTable
		///
		/// 		' Connect to the database and populate mail merge job to-do list with
		/// 		' the data from "mailing_list" table.
		/// 		Dim conn As OleDbConnection
		/// 		Try
		/// 			conn = New OleDbConnection(connParams)
		/// 			' Open the connection and get the data.
		/// 			Dim command As OleDbCommand = New OleDbCommand("SELECT * FROM mailing_list", conn)
		/// 			conn.Open()
		/// 			Dim adapter As OleDbDataAdapter = New OleDbDataAdapter
		/// 			adapter.SelectCommand = command
		/// 			adapter.Fill(table)
		/// 		Finally
		/// 			If Not conn Is Nothing Then
		/// 				conn.Close()
		/// 			End If
		/// 		End Try
		///
		/// 		' Create and run a job which is the following task for MailBee: perform mail merge
		/// 		' over the specified data table and then send out each resulting e-mail to
		/// 		' the recipients which appear in the resulting messages.
		/// 		' "bounce_Jan2007_&lt;ID&gt;@domain.com" (where &lt;ID&gt; is mailing_list.ID)
		/// 		' address will be used as Return-Path (i.e. sender e-mail address).
		/// 		' If there is a wildcard mailbox "bounce_Jan2007_*@domain.com", possible bounces
		/// 		' will arrive to this mailbox and have "From:" like "bounce_Jan2007_1@domain.com",
		/// 		' "bounce_Jan2007_4908@domain.com", etc and the application can then poll this
		/// 		' wildcard mailbox to unsubscribe records #1 and #4908 from database.
		/// 		mailer.SendMailMerge("bounce_Jan2007_##ID##@domain.com", Nothing, table)
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B0D RID: 2829 RVA: 0x000300A5 File Offset: 0x0002F0A5
		public bool SendMailMerge(string senderEmailPattern, EmailAddressCollection recipientsPattern, DataTable mergeTable)
		{
			this.ad.a(null, senderEmailPattern, recipientsPattern, mergeTable, null);
			return this.ad.y();
		}

		/// <summary>
		/// Creates a series of e-mails based on an e-mail message template and a data reader
		/// and sends these e-mails out.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.IDataReader)" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" />
		/// </summary>
		/// <param name="senderEmailPattern">The e-mail address template of the sender. If it's a null reference 
		/// (<b>Nothing</b> in Visual Basic), the e-mail address template will be taken from <see cref="P:MailBee.SmtpMail.Smtp.From" /> property. 
		/// </param>
		/// <param name="recipientsPattern">The pattern of the message recipients. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists.</param>
		/// <param name="mergeDataReader">The data source for mail merge.</param>
		/// <returns><b>true</b> if the entire mail merge has been processed; <b>false</b> if the operation was stopped due to an error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method is a version of <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)">SendMailMerge(string, EmailAddressCollection, DataTable)</see> overload which accepts
		/// <see cref="T:System.Data.IDataReader" /> rather than <see cref="T:System.Data.DataTable" /> as input. This may be handy for dealing with large recordsets which would not fit in memory in case of <see cref="T:System.Data.DataTable" />.</para>
		/// <para>However, such readers like <see cref="T:System.Data.SqlClient.SqlDataReader" /> can represent forward-only cursors which cannot be accessed on arbitrary basis. This imposes some limitations
		/// on using this overload, for instance, you cannot use <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> to process the data reader another time because the reader does not remember the rows which have already been read before and needs
		/// to be re-created for that.</para>
		/// <para>Multi-threaded usage of forward-only data readers is also limited but MailBee has some means to overcome this. The code sample in this topic shows how to access data from a data reader in event handlers in case
		/// if many threads are reading from the reader and the app cannot rely on the current row position.</para>
		/// <note>Mail merge over database is not supported in .NET Core and UWP editions yet. This method is not available there.</note>
		/// </remarks>
		/// <example>This console sample is a version of the same sample in <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)">SendMailMerge(string, EmailAddressCollection, DataTable)</see> overload but uses
		/// <see cref="T:System.Data.SqlClient.SqlDataReader" /> (and MS SQL Server database) as input.
		/// <code lang="C#">
		/// using System;
		/// using System.Data;
		/// using System.Data.SqlClient;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// Reports readiness to start sending an e-mail.
		/// 	static void mailer_SendingMessage(object sender, SmtpSendingMessageEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the e-mail to be sent.
		/// 		Console.WriteLine(e.MergeDataReaderRowValues[1].ToString() + " IS BEING SENT");
		/// 	}
		///
		/// 	// Reports successful attempt of sending mail merge e-mail.
		/// 	static void mailer_MessageSent(object sender, SmtpMessageSentEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the successful e-mail.
		/// 		Console.WriteLine(e.MergeDataReaderRowValues[1].ToString() + " SUCCEEDED");
		/// 	}
		///
		/// 	// Reports failed attempt of sending mail merge e-mail.
		/// 	static void mailer_MessageNotSent(object sender, SmtpMessageNotSentEventArgs e)
		/// 	{
		/// 		// Display e-mail address of the failed e-mail.
		/// 		Console.WriteLine(e.MergeDataReaderRowValues[1].ToString() + " FAILED");
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		// and increase performance. Note that not all SMTP servers support this.
		///
		/// 		// mailer.MaxThreadCount = -1;
		///
		/// 		// Subscribe to events to track send bulk mail progress.
		/// 		mailer.SendingMessage += new SmtpSendingMessageEventHandler(mailer_SendingMessage);
		/// 		mailer.MessageSent += new SmtpMessageSentEventHandler(mailer_MessageSent);
		/// 		mailer.MessageNotSent += new SmtpMessageNotSentEventHandler(mailer_MessageNotSent);
		///
		/// 		// Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe@domain.com", "secret");
		///
		/// 		// Uncomment next line if ESMTP CHUNKING causes problems with your server (usually, with MS Exchange).
		/// 		// mailer.SmtpServers[0].SmtpOptions = ExtendedSmtpOptions.NoChunking;
		///
		/// 		// Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;";
		/// 		mailer.Message.To.AsString = "##Email##";
		/// 		mailer.Message.Subject = "Our Jan/2007 newsletter";
		///
		/// 		// Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;";
		///
		/// 		// Specify database connection string (it may be different in your case).
		/// 		string connParams = @"server=(local)\SQLEXPRESS;Initial Catalog=afterlogic;Integrated Security=True";
		///
		/// 		using (SqlConnection conn = new SqlConnection(connParams))
		/// 		{
		/// 			conn.Open();
		/// 			using (SqlCommand command = conn.CreateCommand())
		/// 			{
		/// 				// The 'mailing_list' table or query must have these fields:
		/// 				// #0: ID (int)
		/// 				// #1: Email (nvarchar)
		/// 				// #2: Name (nvarchar)
		/// 				// #3: Body (nvarchar)
		/// 				// Table row example: 175, "jdoe@domain.com", "John", "Some text".
		/// 				command.CommandText = "SELECT * FROM mailing_list";
		///
		/// 				// Populate mail merge job to-do list with from the specified table.
		/// 				using (SqlDataReader reader = command.ExecuteReader())
		/// 				{
		///
		/// 					// Create and run a job which is the following task for MailBee: perform mail merge
		/// 					// over the specified data table and then send out each resulting e-mail to
		/// 					// the recipients which appear in the resulting messages.
		/// 					// "bounce_Jan2007_&lt;ID&gt;@domain.com" (where &lt;ID&gt; is mailing_list.ID)
		/// 					// address will be used as Return-Path (i.e. sender e-mail address).
		/// 					// If there is a wildcard mailbox "bounce_Jan2007_*@domain.com", possible bounces
		/// 					// will arrive to this mailbox and have "From:" like "bounce_Jan2007_1@domain.com",
		/// 					// "bounce_Jan2007_4908@domain.com", etc and the application can then poll this
		/// 					// wildcard mailbox to unsubscribe records #1 and #4908 from database.
		/// 					mailer.SendMailMerge("bounce_Jan2007_##ID##@domain.com", null, reader);
		/// 				}
		/// 			}
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.Data
		/// Imports System.Data.SqlClient
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Reports readiness to start sending an e-mail.
		/// 	Private Shared Sub mailer_SendingMessage(ByVal sender As Object, ByVal e As SmtpSendingMessageEventArgs)
		/// 		' Display e-mail address of the e-mail to be sent.
		/// 		Console.WriteLine(e.MergeDataReaderRowValues(1).ToString() &amp; " IS BEING SENT")
		/// 	End Sub
		///
		/// 	' Reports successful attempt of sending mail merge e-mail.
		/// 	Private Shared Sub mailer_MessageSent(ByVal sender As Object, ByVal e As SmtpMessageSentEventArgs)
		/// 		' Display e-mail address of the successful e-mail.
		/// 		Console.WriteLine(e.MergeDataReaderRowValues(1).ToString() &amp; " SUCCEEDED")
		/// 	End Sub
		///
		/// 	' Reports failed attempt of sending mail merge e-mail.
		/// 	Private Shared Sub mailer_MessageNotSent(ByVal sender As Object, ByVal e As SmtpMessageNotSentEventArgs)
		/// 		' Display e-mail address of the failed e-mail.
		/// 		Console.WriteLine(e.MergeDataReaderRowValues(1).ToString() &amp; " FAILED")
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp()
		///
		/// 		' Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' Uncomment the line below to use unlimited number of worker threads (up to 60)
		/// 		' and increase performance. Note that not all SMTP servers support this.
		///
		/// 		' mailer.MaxThreadCount = -1;
		///
		/// 		' Subscribe to events to track send bulk mail progress.
		/// 		AddHandler mailer.SendingMessage, New SmtpSendingMessageEventHandler(AddressOf mailer_SendingMessage)
		/// 		AddHandler mailer.MessageSent, New SmtpMessageSentEventHandler(AddressOf mailer_MessageSent)
		/// 		AddHandler mailer.MessageNotSent, New SmtpMessageNotSentEventHandler(AddressOf mailer_MessageNotSent)
		///
		/// 		' Setup SMTP server parameters.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe@domain.com", "secret")
		///
		/// 		' Uncomment next line if ESMTP CHUNKING causes problems with your server (usually, with MS Exchange).
		/// 		' mailer.SmtpServers(0).SmtpOptions = ExtendedSmtpOptions.NoChunking
		///
		/// 		' Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;"
		/// 		mailer.Message.To.AsString = "##Email##"
		/// 		mailer.Message.Subject = "Our Jan/2007 newsletter"
		///
		/// 		' Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;"
		///
		/// 		' Specify database connection string (it may be different in your case).
		/// 		Dim connParams As String = "server=(local)\SQLEXPRESS;Initial Catalog=afterlogic;Integrated Security=True"
		///
		/// 		Using conn As New SqlConnection(connParams)
		/// 			conn.Open()
		/// 			Using command As SqlCommand = conn.CreateCommand()
		/// 				' The 'mailing_list' table or query must have these fields:
		/// 				' #0: ID (int)
		/// 				' #1: Email (nvarchar)
		/// 				' #2: Name (nvarchar)
		/// 				' #3: Body (nvarchar)
		/// 				' Table row example: 175, "jdoe@domain.com", "John", "Some text".
		/// 				command.CommandText = "SELECT * FROM mailing_list"
		///
		/// 				' Populate mail merge job to-do list with from the specified table.
		/// 				Using reader As SqlDataReader = command.ExecuteReader()
		///
		/// 					' Create and run a job which is the following task for MailBee: perform mail merge
		/// 					' over the specified data table and then send out each resulting e-mail to
		/// 					' the recipients which appear in the resulting messages.
		/// 					' "bounce_Jan2007_&lt;ID&gt;@domain.com" (where &lt;ID&gt; is mailing_list.ID)
		/// 					' address will be used as Return-Path (i.e. sender e-mail address).
		/// 					' If there is a wildcard mailbox "bounce_Jan2007_*@domain.com", possible bounces
		/// 					' will arrive to this mailbox and have "From:" like "bounce_Jan2007_1@domain.com",
		/// 					' "bounce_Jan2007_4908@domain.com", etc and the application can then poll this
		/// 					' wildcard mailbox to unsubscribe records #1 and #4908 from database.
		/// 					mailer.SendMailMerge("bounce_Jan2007_##ID##@domain.com", Nothing, reader)
		/// 				End Using
		/// 			End Using
		/// 		End Using
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B0E RID: 2830 RVA: 0x000300C2 File Offset: 0x0002F0C2
		public bool SendMailMerge(string senderEmailPattern, EmailAddressCollection recipientsPattern, IDataReader mergeDataReader)
		{
			this.ad.a(null, senderEmailPattern, recipientsPattern, null, mergeDataReader);
			return this.ad.y();
		}

		/// <summary>
		/// Gets or sets if processing of the jobs must be stopped if an error occurs.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.StopJobs" />
		/// </summary>
		/// <value><b>true</b> if processing of the jobs (sending e-mails or submitting them to the pickup folder)
		/// must be stopped whenever an error which prevents an e-mail from being sent or submitted to the pickup folder occurs; <b>false</b>
		/// if processing of the jobs must continue regardless of any errors. The default value is <b>false</b>.</value>
		/// <remarks>
		/// <para>This property allows the developer to control whether jobs processing should be stopped if an error occurs,
		/// or this error will be skipped and the jobs processing will be continued.
		/// </para>
		/// <para><see cref="P:MailBee.SmtpMail.Smtp.StopJobsOnError" /> mode must be set BEFORE calling a method which would start to process jobs
		/// (such as <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> or <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" />).
		/// </para>
		/// <note>If <see cref="P:MailBee.SmtpMail.Smtp.StopJobsOnError" /> is <b>true</b>, failure to send even a single e-mail will stop the entire process.
		/// The particular e-mail which could not be sent (or submitted to the pickup folder) will be returned to the pending queue.
		/// It's possible to resume the stopped process by calling <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> method
		/// (or <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> in the case of submitting to the pickup folder).</note>
		/// <para>In practice, most applications set <see cref="P:MailBee.SmtpMail.Smtp.StopJobsOnError" /> to <b>false</b> when
		/// sending e-mails because it's usually normal that some messages (e.g. 5 from 10000) could not be sent. However,
		/// when submitting e-mails to the pickup folder rather than sending them, the applications usually
		/// set <see cref="P:MailBee.SmtpMail.Smtp.StopJobsOnError" /> to <b>true</b>. This is because submitting to the pickup folder
		/// is much more reliable operation than sending out. Usually, if an error occurs during submitting to
		/// the pickup folder, this means the disk is full. It's required to free some space before the application
		/// can continue.</para>
		/// <para>The developer can also leave <see cref="P:MailBee.SmtpMail.Smtp.StopJobsOnError" /> set to <b>false</b> and stop processing jobs manually
		/// using <see cref="M:MailBee.SmtpMail.Smtp.StopJobs" /> method. For instance, the developer can use <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> and <see cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" />
		/// event to keep track of successful and failed messages and call <see cref="M:MailBee.SmtpMail.Smtp.StopJobs" /> if
		/// number of messages failed one after another exceeded certain threshold. Thus, the application will tolerate
		/// random failures but stop sending process completely if failures become systematic.</para>
		///             </remarks>
		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000B0F RID: 2831 RVA: 0x000300DF File Offset: 0x0002F0DF
		// (set) Token: 0x06000B10 RID: 2832 RVA: 0x000300EC File Offset: 0x0002F0EC
		public bool StopJobsOnError
		{
			get
			{
				return this.ad.ad();
			}
			set
			{
				this.ad.b(value);
			}
		}

		/// <summary>
		/// Saves the mail message as a file in the pickup folder of MailBee.NET Queue or IIS SMTP service.
		/// </summary>
		/// <param name="pickupFolderName">The full physical path to MailBee.NET Queue or IIS SMTP pickup folder (such as "C:\Inetpub\mailroot\Pickup").</param>
		/// <param name="filename">The filename (without folder path) of the file to be saved, or a null reference (<b>Nothing</b> in Visual Basic).
		/// If latter, MailBee will automatically generate a unique filename.</param>
		/// <param name="senderEmail">The e-mail address of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address is taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property.</param>
		/// <param name="recipients">The list of the message recipients. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists.</param>
		/// <param name="doubleFirstDotAtLine">You must set it to <b>true</b> when submitting to IIS SMTP pickup folder and to <b>false</b> when using MailBee.NET Queue.
		/// SMTP protocol requires the client to double the dot character (make ".." from ".") when it appears at the beginning of a line. However, unlike MailBee.NET Queue,
		/// IIS SMTP service is not capable of performing this conversion, and <paramref name="doubleFirstDotAtLine" /> parameter workarounds this (when <b>true</b>, MailBee itself will double dots when required).</param>
		/// <returns>On success, the filename (without folder path) of the file saved in the pickup folder; otherwise, a null reference
		/// (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method can be used to submit messages directly to MailBee.NET Queue or IIS SMTP service bypassing SMTP protocol.
		/// This greatly improves performance of sending large volumes of e-mails when MailBee.NET Queue or IIS SMTP server is installed on the same machine
		/// or in the same LAN as the computer running MailBee. This method neither creates nor requires network connection.</para>
		/// <para>To specify international e-mail addresses (IDN domains), call <see cref="M:MailBee.Mime.EmailAddress.EscapeIdnDomain(System.String)" /> for <paramref name="senderEmail" /> string and
		/// <see cref="M:MailBee.Mime.EmailAddressCollection.ToIdnAddress" /> for <paramref name="recipients" /> collection to convert e-mail addresses from human-readable into SMTP-safe format.</para>
		/// <para>Consider setting <c>mailer.Message.Builder.SetDateOnSend</c> to <b>false</b> when submitting to the pickup folder (<c>mailer</c> is <see cref="T:MailBee.SmtpMail.Smtp" /> instance).
		/// See <see cref="P:MailBee.Mime.MessageBuilderConfig.SetDateOnSend" /> for details.</para>
		/// <note>This method can return a null reference also if <see cref="E:MailBee.SmtpMail.Smtp.SubmittingMessageToPickupFolder" /> even handler set
		/// <see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.SubmitIt" /> to <b>false</b>.</note></remarks>
		/// <example>
		/// This sample submits a mail message to IIS SMTP server by placing it in the pickup folder.
		/// The message file will be saved as "C:\Inetpub\mailroot\Pickup\001.eml".
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		/// mailer.From.Email = "jdoe@domain.com";
		/// mailer.To.Add("kathy@company.com");
		/// mailer.Subject = "Report";
		/// mailer.BodyPlainText = "The report contents";
		/// mailer.SubmitToPickupFolder(@"C:\Inetpub\mailroot\Pickup", "001.eml", "bounce@domain.com",
		/// 	(EmailAddressCollection)null, true);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		/// mailer.From.Email = "jdoe@domain.com"
		/// mailer.To.Add("kathy@company.com")
		/// mailer.Subject = "Report"
		/// mailer.BodyPlainText = "The report contents"
		/// mailer.SubmitToPickupFolder("C:\Inetpub\mailroot\Pickup", "001.eml", "bounce@domain.com", _
		/// 	CType(Nothing, EmailAddressCollection), True)
		/// </code>
		/// </example>
		// Token: 0x06000B11 RID: 2833 RVA: 0x000300FA File Offset: 0x0002F0FA
		public string SubmitToPickupFolder(string pickupFolderName, string filename, string senderEmail, EmailAddressCollection recipients, bool doubleFirstDotAtLine)
		{
			return this.ad.c(pickupFolderName, filename, senderEmail, recipients, doubleFirstDotAtLine);
		}

		/// <summary>
		/// Saves the mail message as a file in the pickup folder of MailBee.NET Queue or IIS SMTP service.
		/// </summary>
		/// <param name="pickupFolderName">The full physical path to MailBee.NET Queue or IIS SMTP pickup folder (such as "C:\Inetpub\mailroot\Pickup").</param>
		/// <param name="filename">The filename (without folder path) of the file to be saved, or a null reference (<b>Nothing</b> in Visual Basic).
		/// If latter, MailBee will automatically generate a unique filename.</param>
		/// <param name="senderEmail">The e-mail address of the sender. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the e-mail address is taken from <see cref="P:MailBee.SmtpMail.Smtp.From" />
		/// property.</param>
		/// <param name="recipientEmails">The comma-separted list of the recipients e-mail addresses. If it's a null reference
		/// (<b>Nothing</b> in Visual Basic), the recipients list is combined from <see cref="P:MailBee.SmtpMail.Smtp.To" />,
		/// <see cref="P:MailBee.SmtpMail.Smtp.Cc" />, and <see cref="P:MailBee.SmtpMail.Smtp.Bcc" /> lists.</param>
		/// <param name="doubleFirstDotAtLine">You must set it to <b>true</b> when submitting to IIS SMTP pickup folder and to <b>false</b> when using MailBee.NET Queue.
		/// SMTP protocol requires the client to double the dot character (make ".." from ".") when it appears at the beginning of a line. However, unlike MailBee.NET Queue,
		/// IIS SMTP service is not capable of performing this conversion, and <paramref name="doubleFirstDotAtLine" /> parameter workarounds this (when <b>true</b>, MailBee itself will double dots when required).</param>
		/// <returns>On success, the filename (without folder path) of the file saved in the pickup folder; otherwise, a null reference
		/// (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method can be used to submit messages directly to MailBee.NET Queue or IIS SMTP service bypassing SMTP protocol.
		/// This greatly improves performance of sending large volumes of e-mails when MailBee.NET Queue or IIS SMTP server is installed on the same machine
		/// or in the same LAN as the computer running MailBee. This method neither creates nor requires network connection.</para>
		/// <para>To specify international e-mail addresses (IDN domains), call <see cref="M:MailBee.Mime.EmailAddress.EscapeIdnDomain(System.String)" /> for <paramref name="senderEmail" /> string and
		/// for each individual value in <paramref name="recipientEmails" /> to convert e-mail addresses from human-readable into SMTP-safe format.</para>
		/// <para>Consider setting <c>mailer.Message.Builder.SetDateOnSend</c> to <b>false</b> when submitting to the pickup folder (<c>mailer</c> is <see cref="T:MailBee.SmtpMail.Smtp" /> instance).
		/// See <see cref="P:MailBee.Mime.MessageBuilderConfig.SetDateOnSend" /> for details.</para>
		/// <note>This method can return a null reference also if <see cref="E:MailBee.SmtpMail.Smtp.SubmittingMessageToPickupFolder" /> even handler set
		/// <see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.SubmitIt" /> to <b>false</b>.</note></remarks>
		/// <example>
		/// This sample submits a mail message to IIS SMTP server by placing it in the pickup folder.
		/// The message file will be saved as "C:\Inetpub\mailroot\Pickup\001.eml". In the message itself, no recipients
		/// specified, but the message will still be sent to "alex@company.com" and "jane@domain.com".
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		/// mailer.From.Email = "jdoe@domain.com";
		/// mailer.To.Add("kathy@company.com");
		/// mailer.Subject = "Report";
		/// mailer.BodyPlainText = "The report contents";
		/// mailer.SubmitToPickupFolder(@"C:\Inetpub\mailroot\Pickup", "001.eml", null,
		/// 	"alex@company.com,jane@domain.com", true);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim mailer As New Smtp
		/// mailer.From.Email = "jdoe@domain.com"
		/// mailer.To.Add("kathy@company.com")
		/// mailer.Subject = "Report"
		/// mailer.BodyPlainText = "The report contents"
		/// mailer.SubmitToPickupFolder("C:\Inetpub\mailroot\Pickup", "001.eml", Nothing, _
		/// 	"alex@company.com,jane@domain.com", True)
		/// </code>
		/// </example>
		// Token: 0x06000B12 RID: 2834 RVA: 0x0003010E File Offset: 0x0002F10E
		public string SubmitToPickupFolder(string pickupFolderName, string filename, string senderEmail, string recipientEmails, bool doubleFirstDotAtLine)
		{
			return this.SubmitToPickupFolder(pickupFolderName, filename, senderEmail, (recipientEmails == null) ? null : EmailAddressCollection.a(recipientEmails, null), doubleFirstDotAtLine);
		}

		/// <summary>
		/// Saves the mail message as a file in the pickup folder of MailBee.NET Queue or IIS SMTP service.
		/// </summary>
		/// <param name="pickupFolderName">The full physical path to MailBee.NET Queue or IIS SMTP pickup folder (such as "C:\Inetpub\mailroot\Pickup").</param>
		/// <param name="doubleFirstDotAtLine">You must set it to <b>true</b> when submitting to IIS SMTP pickup folder and to <b>false</b> when using MailBee.NET Queue.
		/// SMTP protocol requires the client to double the dot character (make ".." from ".") when it appears at the beginning of a line. However, unlike MailBee.NET Queue,
		/// IIS SMTP service is not capable of performing this conversion, and <paramref name="doubleFirstDotAtLine" /> parameter workarounds this (when <b>true</b>, MailBee itself will double dots when required).</param>
		/// <returns>On success, the filename (without folder path) of the file saved in the pickup folder; otherwise, a null reference
		/// (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method can be used to submit messages directly to MailBee.NET Queue or IIS SMTP service bypassing SMTP protocol.
		/// This greatly improves performance of sending large volumes of e-mails when MailBee.NET Queue or IIS SMTP server is installed on the same machine
		/// or in the same LAN as the computer running MailBee. This method neither creates nor requires network connection.</para>
		/// <para>Consider setting <c>mailer.Message.Builder.SetDateOnSend</c> to <b>false</b> when submitting to the pickup folder (<c>mailer</c> is <see cref="T:MailBee.SmtpMail.Smtp" /> instance).
		/// See <see cref="P:MailBee.Mime.MessageBuilderConfig.SetDateOnSend" /> for details.</para>
		/// <note>This method can return a null reference also if <see cref="E:MailBee.SmtpMail.Smtp.SubmittingMessageToPickupFolder" /> even handler set
		/// <see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.SubmitIt" /> to <b>false</b>.</note></remarks>
		/// <example>
		/// This sample submits a mail message to IIS SMTP server by placing it in the pickup folder,
		/// and displays the full path to the stored .EML file.
		/// <note>Usually, the stored message file is immediately picked up by IIS SMTP service
		/// and thus gets deleted from the pickup folder. That's normal behavior indicating IIS SMTP service is running. The same is true
		/// for MailBee.NET Queue.</note>
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		/// mailer.From.Email = "jdoe@domain.com";
		/// mailer.To.Add("kathy@company.com");
		/// mailer.Subject = "Report";
		/// mailer.BodyPlainText = "The report contents";
		/// string pickupFolderPath = @"C:\Inetpub\mailroot\Pickup";
		/// string filename = mailer.SubmitToPickupFolder(pickupFolderPath, true);
		/// Console.WriteLine("Saved into: " + pickupFolderPath + @"\" + filename);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		/// mailer.From.Email = "jdoe@domain.com"
		/// mailer.To.Add("kathy@company.com")
		/// mailer.Subject = "Report"
		/// mailer.BodyPlainText = "The report contents"
		/// Dim pickupFolderPath As String = "C:\Inetpub\mailroot\Pickup"
		/// Dim filename As String = mailer.SubmitToPickupFolder(pickupFolderPath, True)
		/// Console.WriteLine("Saved into: " &amp; pickupFolderPath &amp; "\" &amp; filename)
		/// </code>
		/// </example>
		// Token: 0x06000B13 RID: 2835 RVA: 0x0003012A File Offset: 0x0002F12A
		public string SubmitToPickupFolder(string pickupFolderName, bool doubleFirstDotAtLine)
		{
			return this.SubmitToPickupFolder(pickupFolderName, null, null, null, doubleFirstDotAtLine);
		}

		/// <summary>
		/// Saves all e-mails in the pending jobs queue (including e-mails generated via mail merge)
		/// as files in the pickup folder of MailBee.NET Queue or IIS SMTP service.
		/// </summary>
		/// <param name="pickupFolderName">The full physical path to MailBee.NET Queue or IIS SMTP pickup folder (such as "C:\Inetpub\mailroot\Pickup").</param>
		/// <param name="doubleFirstDotAtLine">You must set it to <b>true</b> when submitting to IIS SMTP pickup folder and to <b>false</b> when using MailBee.NET Queue.
		/// SMTP protocol requires the client to double the dot character (make ".." from ".") when it appears at the beginning of a line. However, unlike MailBee.NET Queue,
		/// IIS SMTP service is not capable of performing this conversion, and <paramref name="doubleFirstDotAtLine" /> parameter workarounds this (when <b>true</b>, MailBee itself will double dots when required).</param>
		/// <returns><b>true</b>, if the entire queue of pending jobs has been processed and saved; <b>false</b>, if the operation was stopped due to an error.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method can be used to submit jobs directly to MailBee.NET Queue or IIS SMTP service bypassing SMTP protocol. This greatly improves performance of sending large
		/// volumes of jobs when MailBee.NET Queue or IIS SMTP server is installed on the same machine or in the same LAN as the computer running MailBee. This method neither creates nor requires network connection.</para>
		/// <para>Consider setting <c>mailer.Message.Builder.SetDateOnSend</c> to <b>false</b> when submitting to the pickup folder (<c>mailer</c> is <see cref="T:MailBee.SmtpMail.Smtp" /> instance).
		/// See <see cref="P:MailBee.Mime.MessageBuilderConfig.SetDateOnSend" /> for details.</para>
		/// <note>Although this method saves messages into files rather than sends them out, most methods and properties affecting <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> method execution
		/// (such as <see cref="M:MailBee.SmtpMail.Smtp.StopJobs" /> or <see cref="P:MailBee.SmtpMail.Smtp.StopJobsOnError" />) apply to <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> method as well.
		/// The same applies to processing of job queues (such as <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" />).</note>
		/// In the case if messages are saved to pickup folder rather than being sent out, it's recommended to set <see cref="P:MailBee.SmtpMail.Smtp.StopJobsOnError" /> to true.
		/// This is because if any error occurs during saving files (for instance, disk is full), most probably this error will repeat for all subsequent messages
		/// and it doesn't make sense to continue processing.
		/// </remarks>
		/// <example>
		/// This console sample performs mail merge via submitting resulting messages into IIS SMTP pickup folder.
		/// Events are used to track progress of the operation.
		/// <code lang="C#">
		/// using System;
		/// using System.Data;
		/// using System.Data.OleDb;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	static void mailer_MergingMessage(object sender, SmtpMergingMessageEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Will create an e-mail from data row #" + e.MergeRowIndex);
		/// 	}
		///
		/// 	static void mailer_SubmittingMessageToPickupFolder(object sender,
		/// 		SmtpSubmittingMessageToPickupFolderEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Will queue an e-mail from data row #" + e.MergeRowIndex);
		/// 	}
		///
		/// 	static void mailer_MessageSubmittedToPickupFolder(object sender,
		/// 		SmtpMessageSubmittedToPickupFolderEventArgs e)
		/// 	{
		/// 		Console.WriteLine("The e-mail from data row #" + e.MergeRowIndex +
		/// 			" saved as " + e.Filename);
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// Subscribe to 3 events to track send bulk mail progress.
		/// 		mailer.MergingMessage += new SmtpMergingMessageEventHandler(mailer_MergingMessage);
		/// 		mailer.SubmittingMessageToPickupFolder +=
		/// 			new SmtpSubmittingMessageToPickupFolderEventHandler(
		/// 			mailer_SubmittingMessageToPickupFolder
		/// 			);
		/// 		mailer.MessageSubmittedToPickupFolder +=
		/// 			new SmtpMessageSubmittedToPickupFolderEventHandler(
		/// 			mailer_MessageSubmittedToPickupFolder
		/// 			);
		///
		/// 		// Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;";
		/// 		mailer.Message.To.AsString = "##Name## &lt;##Email##&gt;";
		/// 		mailer.Message.Subject = "Our Jan/2007 newsletter";
		///
		/// 		// Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;";
		///
		/// 		// Specify database connection string (it may be different in your case).
		/// 		string connParams = @"Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;";
		///
		/// 		// Connect to the database and populate mail merge job to-do list with
		/// 		// the data from "mailing_list" table.
		/// 		using (OleDbConnection conn = new OleDbConnection(connParams))
		/// 		{
		/// 			// Open the connection and get the data.
		/// 			OleDbCommand command = new OleDbCommand("SELECT * FROM mailing_list", conn);
		/// 			conn.Open();
		/// 			OleDbDataAdapter adapter = new OleDbDataAdapter();
		/// 			DataTable table = new DataTable();
		/// 			adapter.SelectCommand = command;
		/// 			adapter.Fill(table);
		///
		/// 			mailer.AddJob(null, null, null, table);
		/// 		}
		///
		/// 		// Run mail merge.
		/// 		mailer.SubmitJobsToPickupFolder(@"C:\Inetpub\mailroot\Pickup", true);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Data
		/// Imports System.Data.OleDb
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	Shared Sub mailer_MergingMessage(ByVal sender As Object, ByVal e As SmtpMergingMessageEventArgs)
		/// 		Console.WriteLine("Will create an e-mail from data row #" &amp; e.MergeRowIndex)
		/// 	End Sub
		///
		/// 	Shared Sub mailer_SubmittingMessageToPickupFolder(ByVal sender As Object, _
		/// 			ByVal e As SmtpSubmittingMessageToPickupFolderEventArgs)
		/// 		Console.WriteLine("Will queue an e-mail from data row #" &amp; e.MergeRowIndex)
		/// 	End Sub
		///
		/// 	Shared Sub mailer_MessageSubmittedToPickupFolder(ByVal sender As Object, _
		/// 			 ByVal e As SmtpMessageSubmittedToPickupFolderEventArgs)
		/// 		Console.WriteLine("The e-mail from data row #" &amp; e.MergeRowIndex &amp; " saved as " &amp; e.Filename)
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim mailer As Smtp = New Smtp
		///
		/// 		' Logging into a file is useful for troubleshooting.
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' Subscribe to 3 events to track send bulk mail progress.
		/// 		AddHandler mailer.MergingMessage, AddressOf mailer_MergingMessage
		/// 		AddHandler mailer.SubmittingMessageToPickupFolder, AddressOf mailer_SubmittingMessageToPickupFolder
		/// 		AddHandler mailer.MessageSubmittedToPickupFolder, AddressOf mailer_MessageSubmittedToPickupFolder
		///
		/// 		' Setup e-mail message header template for mail merge.
		/// 		mailer.Message.From.AsString = "John Doe &lt;john.doe@domain.com&gt;"
		/// 		mailer.Message.To.AsString = "##Name## &lt;##Email##&gt;"
		/// 		mailer.Message.Subject = "Our Jan/2007 newsletter"
		///
		/// 		' Setup HTML body template.
		/// 		mailer.Message.BodyHtmlText = "&lt;html&gt;##Body##&lt;/html&gt;"
		///
		/// 		' Specify database connection string (it may be different in your case).
		/// 		Dim connParams As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\Temp\newsletter.mdb;"
		///
		/// 		' Connect to the database and populate mail merge job to-do list with
		/// 		' the data from "mailing_list" table.
		/// 		Dim conn As OleDbConnection
		/// 		Try
		/// 			conn = New OleDbConnection(connParams)
		///
		/// 			' Open the connection and get the data.
		/// 			Dim command As OleDbCommand = New OleDbCommand("SELECT * FROM mailing_list", conn)
		/// 			conn.Open()
		/// 			Dim adapter As OleDbDataAdapter = New OleDbDataAdapter
		/// 			Dim table As DataTable = New DataTable
		/// 			adapter.SelectCommand = command
		/// 			adapter.Fill(table)
		///
		/// 			mailer.AddJob(Nothing, Nothing, Nothing, table)
		/// 		Finally
		/// 			If Not conn Is Nothing Then
		/// 				conn.Close()
		/// 			End If
		///
		/// 		End Try
		///
		/// 		' Run mail merge.
		/// 		mailer.SubmitJobsToPickupFolder("C:\Inetpub\mailroot\Pickup", True)
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B14 RID: 2836 RVA: 0x00030137 File Offset: 0x0002F137
		public bool SubmitJobsToPickupFolder(string pickupFolderName, bool doubleFirstDotAtLine)
		{
			return this.ad.a(pickupFolderName, doubleFirstDotAtLine);
		}

		/// <summary>
		/// Tests sending a mail message to the recipients without actual submitting of the message
		/// data.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.ValidateEmailAddressSyntax(System.String)" />
		/// </summary>
		/// <param name="failureThreshold">Specifies whether the method should succeed if
		/// all recipients succeed, or at least one recipient succeeds (even if other recipients fail).</param>
		/// <returns><see cref="F:MailBee.SmtpMail.TestSendResult.OK" /> if the sender and any or all (depends on <paramref name="failureThreshold" />
		/// value) recipients have been accepted by for delivery; otherwise, one of <see cref="T:MailBee.SmtpMail.TestSendResult" />
		/// values specifying the error details.</returns>
		/// <remarks>
		/// <para>This method performs the actual attempt to connect to a mail server in order to check if the address exists.
		/// If you first need to check if the e-mail address string itself if of the correct format, use <see cref="M:MailBee.SmtpMail.Smtp.ValidateEmailAddressSyntax(System.String)" /> static method.
		/// </para>
		/// <para>If you need to test bulk of e-mail addresses, consider using <see cref="T:MailBee.AddressCheck.EmailAddressValidator" /> component.</para>
		/// <para>When <paramref name="failureThreshold" /> is <see cref="F:MailBee.SmtpMail.SendFailureThreshold.Default" />,
		/// failed recipients are always allowed in direct send mode, and can be either disabled or enabled
		/// when submitting to SMTP relay server (depending on <see cref="P:MailBee.SmtpMail.SmtpServer.AllowRefusedRecipients" />
		/// property value). Other values of <paramref name="failureThreshold" /> parameter allow the
		/// developer to override the default behavior for both direct send and SMTP relay send modes.</para>
		/// <para>This method can be used prior to actual <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method call
		/// in order to make sure the sender and all recipients will be accepted during send mail operation.
		/// If any/all recipients fail, the method returns corresponding <see cref="T:MailBee.SmtpMail.TestSendResult" />
		/// value. <see cref="T:MailBee.MailBeeException" /> is not thrown. <see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" /> event is still raised,
		/// so the developer can obtain additional information about the error by handling this event.</para>
		/// <para><see cref="M:MailBee.SmtpMail.Smtp.TestSend(MailBee.SmtpMail.SendFailureThreshold)" /> method is especially useful in direct send scenarios (discovering
		/// SMTP MX servers via DNS MX lookup rather than using predefined SMTP relay server).
		/// When no SMTP relay server is used, it's not possible to send to all recipients without fail, and cancel
		/// sending if at least one recipient fails (so that the message would be sent either to
		/// all recipients or to nobody). This is because the message may be sent to many SMTP MX servers
		/// in direct send mode, and if it was already sent to the first server and fails for the second
		/// one, it's not possible to tell the first server to rollback and cancel the recent mail
		/// submission. This is different from sending to SMTP relay server, where entire send mail
		/// operation is a single transaction. If it's cancelled, no recipients previously submitted
		/// will receive the message. When sending to an SMTP relay server, the developer can use
		/// <see cref="P:MailBee.SmtpMail.SmtpServer.AllowRefusedRecipients" /> property to control whether the component
		/// should return an error if at least one recipient fails.</para>
		/// <note>The mail message submission may still fail on <see cref="M:MailBee.SmtpMail.Smtp.Send" /> operation even if
		/// all recipients and the sender are valid. This typically occurs when the server
		/// accepts the sender and the recipients but rejects the message data (for instance,
		/// the message is too large, or the server decides the message contains spam or virus).
		/// Also, the server might be down at the moment when <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method gets called even if it was
		/// fine during <see cref="M:MailBee.SmtpMail.Smtp.TestSend(MailBee.SmtpMail.SendFailureThreshold)" /> method call.</note>
		/// </remarks>
		/// <example>This sample sends a mail message in direct send mode (no SMTP relay server
		/// is used). To make sure all recipients will receive the message, <see cref="M:MailBee.SmtpMail.Smtp.TestSend(MailBee.SmtpMail.SendFailureThreshold)" />
		/// is called first. Extensive error checking is performed in <see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" />
		/// event handler to learn why the error occurred.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.DnsMX;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// ErrorOccurred event handler.
		/// 	private static void OnErrorOccurred(object sender, ErrorEventArgs e)
		/// 	{
		/// 		if (e.Reason is MailBeeSmtpRefusedRecipientException)
		/// 		{
		/// 			MailBeeSmtpRefusedRecipientException ex =
		/// 				e.Reason as MailBeeSmtpRefusedRecipientException;
		/// 			Console.WriteLine(ex.RefusedRecipientEmail + " was refused by the server");
		/// 		}
		/// 		else if (e.Reason is MailBeeDnsNameErrorException)
		/// 		{
		/// 			MailBeeDnsNameErrorException ex = e.Reason as MailBeeDnsNameErrorException;
		/// 			Console.WriteLine(ex.HostName + " is unknown host");
		/// 		}
		/// 		else if (e.Reason is MailBeeDnsProtocolNegativeResponseException)
		/// 		{
		/// 			MailBeeDnsProtocolNegativeResponseException ex =
		/// 				e.Reason as MailBeeDnsProtocolNegativeResponseException;
		/// 			Console.WriteLine("DNS server returned error for " + ex.HostName);
		/// 		}
		/// 		else if (e.Reason is MailBeeConnectionException)
		/// 		{
		/// 			MailBeeConnectionException ex = e.Reason as MailBeeConnectionException;
		/// 			if (ex.Protocol == TopLevelProtocolType.Smtp)
		/// 			{
		/// 				Console.WriteLine("Connection problem with " +
		/// 					ex.RemoteHostName + " SMTP MX server ");
		/// 			}
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine(e.Reason.Message);
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Get DNS servers list from OS settings or config file 
		/// 		// (like app.config).
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		mailer.From.AsString = "John Doe &lt;jdoe@domain.com&gt;";
		///
		/// 		// Specify recipients.
		/// 		mailer.To.AsString = "no-display-name@website.com, \"Bill Smith, Jr.\" &amp;lt;bill.smith@company.com&amp;gt;";
		/// 		mailer.To.AddFromString("Kathy Smith &amp;lt;k.smith@domain.com&amp;gt;");
		/// 		mailer.To.AddFromString("email@address.com");
		/// 		mailer.To.Add("Mike Jackson, Sales Manager", "mj@company.com", "Sales Department");
		///
		/// 		mailer.Subject = "Newsletter";
		/// 		mailer.BodyPlainText = "This is our weekly newsletter.";
		///
		/// 		// Subscribe to the ErrorOccurred event.
		/// 		mailer.ErrorOccurred += new ErrorEventHandler(OnErrorOccurred);
		///
		/// 		// Make sure all the recipients are ok.
		/// 		if (mailer.TestSend(SendFailureThreshold.AllRecipientsFailed) != TestSendResult.OK)
		/// 		{
		/// 			Console.WriteLine("No recipients can receive the message.");
		/// 		}
		/// 		else if (mailer.GetRefusedRecipients().Count &gt; 0)
		/// 		{
		/// 			Console.WriteLine("The following recipients failed: " +
		/// 				mailer.GetRefusedRecipients().ToString());
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("All recipients are ok. Will send the message now.");
		/// 			mailer.Send();
		/// 			Console.WriteLine("Sent to: " + mailer.GetAcceptedRecipients().ToString());
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.DnsMX
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	' ErrorOccurred event handler.
		/// 	Private Shared Sub OnErrorOccurred(ByVal sender As Object, ByVal e As ErrorEventArgs)
		/// 		If (TypeOf e.Reason Is MailBeeSmtpRefusedRecipientException) Then
		/// 			Dim ex As MailBeeSmtpRefusedRecipientException = e.Reason
		/// 			Console.WriteLine(ex.RefusedRecipientEmail &amp; " was refused by the server")
		/// 		ElseIf (TypeOf e.Reason Is MailBeeDnsNameErrorException) Then
		/// 			Dim ex As MailBeeDnsNameErrorException = e.Reason
		/// 			Console.WriteLine(ex.HostName &amp; " is unknown host")
		/// 		ElseIf (TypeOf e.Reason Is MailBeeDnsProtocolNegativeResponseException) Then
		/// 			Dim ex As MailBeeDnsProtocolNegativeResponseException = e.Reason
		/// 			Console.WriteLine("DNS server returned error for " + ex.HostName)
		/// 		ElseIf (TypeOf e.Reason Is MailBeeConnectionException) Then
		/// 			Dim ex As MailBeeConnectionException = e.Reason
		/// 			If (ex.Protocol = TopLevelProtocolType.Smtp) Then
		/// 				Console.WriteLine("Connection problem with " &amp; _
		/// 					ex.RemoteHostName &amp; " SMTP MX server ")
		/// 			End If
		/// 		Else
		/// 			Console.WriteLine(e.Reason.Message)
		/// 		End If
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Get DNS servers list from OS settings or config file 
		/// 		' (like app.config).
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		mailer.From.AsString = "John Doe &lt;jdoe@domain.com&gt;"
		///
		/// 		' Specify recipients.
		/// 		mailer.To.AsString = "no-display-name@website.com, ""Bill Smith, Jr."" &lt;bill.smith@company.com&gt;"
		/// 		mailer.To.AddFromString("Kathy Smith &lt;k.smith@domain.com&gt;")
		/// 		mailer.To.AddFromString("email@address.com")
		/// 		mailer.To.Add("Mike Jackson, Sales Manager", "mj@company.com", "Sales Department")
		///
		/// 		mailer.Subject = "Newsletter"
		/// 		mailer.BodyPlainText = "This is our weekly newsletter."
		///
		/// 		' Subscribe to the ErrorOccurred event.
		/// 		AddHandler mailer.ErrorOccurred, AddressOf OnErrorOccurred
		///
		/// 		' Make sure all the recipients are ok.
		/// 		If (mailer.TestSend(SendFailureThreshold.AllRecipientsFailed) &lt;&gt; TestSendResult.OK) Then
		/// 			Console.WriteLine("No recipients can receive the message.")
		/// 		ElseIf (mailer.GetRefusedRecipients().Count &gt; 0) Then
		/// 			Console.WriteLine("The following recipients failed: " &amp; _
		/// 				mailer.GetRefusedRecipients().ToString())
		/// 		Else
		/// 			Console.WriteLine("All recipients are ok. Will send the message now.")
		/// 			mailer.Send()
		/// 			Console.WriteLine("Sent to: " &amp; mailer.GetAcceptedRecipients().ToString())
		/// 		End If
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000B15 RID: 2837 RVA: 0x00030146 File Offset: 0x0002F146
		public TestSendResult TestSend(SendFailureThreshold failureThreshold)
		{
			return this.ad.a(true, failureThreshold);
		}

		/// <summary>
		/// Verifies if the specified string is a correctly formatted e-mail address.
		/// </summary>
		/// <param name="email">The e-mail address string.</param>
		/// <returns><b>true</b> if the syntax of the specified string is correct; otherwise, <b>false</b>.</returns>
		/// <remarks>This method only checks the syntax of the e-mail address. It does NOT make any network connections and thus
		/// does NOT actually check if this address exists and you can send e-mails there.
		/// If you need further checks, you can use <see cref="M:MailBee.SmtpMail.Smtp.TestSend(MailBee.SmtpMail.SendFailureThreshold)" /> method.
		/// To test bulk of e-mail addresses, consider using <see cref="T:MailBee.AddressCheck.EmailAddressValidator" /> component.
		/// <note>As this method is static, you do not need to create an instance of <see cref="T:MailBee.SmtpMail.Smtp" /> object in order to use it.</note>
		/// </remarks>
		/// <example>
		/// This example returns <i>Correct syntax</i> as <i>_mike.o'neil_loves_underscores@sub-domain.travel</i> address is complex but still has valid syntax.
		/// <code lang="C#">
		/// using MailBee.SmtpMail;
		///
		/// if (Smtp.ValidateEmailAddressSyntax("_mike.o'neil_loves_underscores@sub-domain.travel"))
		/// {
		/// 	Console.WriteLine("Correct syntax");
		/// }
		/// else
		/// {
		/// 	Console.WriteLine("Wrong syntax");
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee.SmtpMail
		///
		/// If Smtp.ValidateEmailAddressSyntax("_mike.o'neil_loves_underscores@sub-domain.travel") Then
		/// 	Console.WriteLine("Correct syntax")
		/// Else 
		/// 	Console.WriteLine("Wrong syntax")
		/// End If
		/// </code>
		/// </example>
		// Token: 0x06000B16 RID: 2838 RVA: 0x00030155 File Offset: 0x0002F155
		public static bool ValidateEmailAddressSyntax(string email)
		{
			if (email == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			return Regex.IsMatch(email, "^(([\\w]+['\\.\\-+])+[\\w]+|([\\w]+))@((([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])){1}|([a-zA-Z0-9]+[\\w-]*\\.)+[a-zA-Z]{2,9})$");
		}

		/// <summary>
		/// Gets or sets <see cref="T:MailBee.Mime.EmailAddress" /> object specifying the message sender.
		/// </summary>
		/// <value>The <see cref="T:MailBee.Mime.EmailAddress" /> object representing From: field of the message.</value>
		/// <remarks>This property is equivalent to <see cref="P:MailBee.Mime.MailMessage.From" /> property of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object.</remarks>
		/// <example>Setting the message sender using different methods.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// // Method 1: Setting Display Name and E-mail separately.
		/// mailer.From.DisplayName = "John Doe, Sales Manager";
		/// mailer.From.Email = "jdoe@domain.com";
		///
		/// // Method 2: Setting From field as string.
		/// mailer.From.AsString = "\"John Doe, Sales Manager\" &lt;jdoe@domain.com&gt;";
		///
		/// // Method 3: Setting From field as EmailAddress.
		/// mailer.From = new EmailAddress("John Doe, Sales Manager", "jdoe@domain.com");
		///
		/// // Method 4: Setting From field using Headers collection.
		/// mailer.Message.Headers["From"] = "\"John Doe, Sales Manager\" &lt;jdoe@domain.com&gt;";
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		///
		/// ' Method 1: Setting Display Name and E-mail separately.
		/// mailer.From.DisplayName = "John Doe, Sales Manager"
		/// mailer.From.Email = "jdoe@domain.com"
		///
		/// ' Method 2: Setting From field as string.
		/// mailer.From.AsString = """John Doe, Sales Manager"" &lt;jdoe@domain.com&gt;"
		///
		/// ' Method 3: Setting From field as EmailAddress.
		/// mailer.From = New EmailAddress("John Doe, Sales Manager", "jdoe@domain.com")
		///
		/// ' Method 4: Setting From field using Headers collection.
		/// mailer.Message.Headers("From") = """John Doe, Sales Manager"" &lt;jdoe@domain.com&gt;"
		/// </code>
		/// </example>
		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000B17 RID: 2839 RVA: 0x0003016D File Offset: 0x0002F16D
		// (set) Token: 0x06000B18 RID: 2840 RVA: 0x0003017F File Offset: 0x0002F17F
		public EmailAddress From
		{
			get
			{
				return this.ad.p().From;
			}
			set
			{
				this.ad.p().From = value;
			}
		}

		/// <summary>
		/// Gets or sets <see cref="T:MailBee.Mime.EmailAddressCollection" /> object specifying To: recipients of the message.
		/// </summary>
		/// <value>The <see cref="T:MailBee.Mime.EmailAddressCollection" /> object representing To: field of the message.</value>
		/// <remarks>This property is equivalent to <see cref="P:MailBee.Mime.MailMessage.To" /> property of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object.</remarks>
		/// <example>Setting To: recipients using different methods.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// Smtp mailer = new Smtp();
		///
		/// mailer.To.Add("email@address.com");
		/// mailer.To.Add("John Doe, Sales Manager", "jdoe@domain.com");
		/// mailer.To.Add(new EmailAddress("user@host.com"));
		/// mailer.To.AsString += "Bill Smith &lt;bsmith@company.com&gt;, kathy@mail.com, \"John Long, Jr.\" &lt;jl@domain.com&gt;";
		///
		/// Console.WriteLine(mailer.To.ToString());
		///
		/// // The output.
		/// email@address.com, "John Doe, Sales Manager" &lt;jdoe@domain.com&gt;, user@host.com, "Bill Smith" &lt;bsmith@company.com&gt;, kathy@mail.com, "John Long, Jr." &lt;jl@domain.com&gt;
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim mailer As New Smtp
		///
		/// mailer.To.Add("email@address.com")
		/// mailer.To.Add("John Doe, Sales Manager", "jdoe@domain.com")
		/// mailer.To.Add(New EmailAddress("user@host.com"))
		/// mailer.To.AsString += "Bill Smith &lt;bsmith@company.com&gt;, kathy@mail.com, ""John Long, Jr."" &lt;jl@domain.com&gt;"
		///
		/// Console.WriteLine(mailer.To.ToString())
		///
		/// ' The output.
		/// email@address.com, "John Doe, Sales Manager" &lt;jdoe@domain.com&gt;, user@host.com, "Bill Smith" &lt;bsmith@company.com&gt;, kathy@mail.com, "John Long, Jr." &lt;jl@domain.com&gt;
		/// </code>
		/// </example>
		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x00030192 File Offset: 0x0002F192
		// (set) Token: 0x06000B1A RID: 2842 RVA: 0x000301A4 File Offset: 0x0002F1A4
		public EmailAddressCollection To
		{
			get
			{
				return this.ad.p().To;
			}
			set
			{
				this.ad.p().To = value;
			}
		}

		/// <summary>
		/// Gets or sets <see cref="T:MailBee.Mime.EmailAddressCollection" /> object specifying CC: recipients of the message.
		/// </summary>
		/// <value>The <see cref="T:MailBee.Mime.EmailAddressCollection" /> object representing CC: field (carbon recipients) of the message.</value>
		/// <remarks>This property is equivalent to <see cref="P:MailBee.Mime.MailMessage.Cc" /> property of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object.</remarks>
		/// <example>Setting CC: recipients using different methods.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// mailer.Cc.AsString = "Bill Smith &lt;bsmith@company.com&gt;, kathy@mail.com, \"John Long, Jr.\" &lt;jl@domain.com&gt;";
		/// mailer.Cc.Add("email@address.com");
		/// mailer.Cc.Add("John Doe, Sales Manager", "jdoe@domain.com");
		/// mailer.Cc.Add(new EmailAddress("user@host.com"));
		///
		/// Console.WriteLine(mailer.Cc.ToString());
		///
		/// // The output.
		/// "Bill Smith" &lt;bsmith@company.com&gt;, kathy@mail.com, "John Long, Jr." &lt;jl@domain.com&gt;, email@address.com, "John Doe, Sales Manager" &lt;jdoe@domain.com&gt;, user@host.com
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		///
		/// mailer.Cc.AsString = "Bill Smith &lt;bsmith@company.com&gt;, kathy@mail.com, ""John Long, Jr."" &lt;jl@domain.com&gt;"
		/// mailer.Cc.Add("email@address.com")
		/// mailer.Cc.Add("John Doe, Sales Manager", "jdoe@domain.com")
		/// mailer.Cc.Add(New EmailAddress("user@host.com"))
		///
		/// Console.WriteLine(mailer.Cc.ToString())
		///
		/// ' The output.
		/// "Bill Smith" &lt;bsmith@company.com&gt;, kathy@mail.com, "John Long, Jr." &lt;jl@domain.com&gt;, email@address.com, "John Doe, Sales Manager" &lt;jdoe@domain.com&gt;, user@host.com
		/// </code>
		/// </example>
		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x000301B7 File Offset: 0x0002F1B7
		// (set) Token: 0x06000B1C RID: 2844 RVA: 0x000301C9 File Offset: 0x0002F1C9
		public EmailAddressCollection Cc
		{
			get
			{
				return this.ad.p().Cc;
			}
			set
			{
				this.ad.p().Cc = value;
			}
		}

		/// <summary>
		/// Gets or sets <see cref="T:MailBee.Mime.EmailAddressCollection" /> object specifying BCC: recipients of the message.
		/// </summary>
		/// <value>The <see cref="T:MailBee.Mime.EmailAddressCollection" /> object representing BCC: field (blind-carbon recipients) of the message.</value>
		/// <remarks>
		/// This property is equivalent to <see cref="P:MailBee.Mime.MailMessage.Bcc" /> property of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object.
		/// <note>By default, BCC header is not included into the message being sent. BCC
		/// recipients still receive the message, but other recipients have no way of knowing this.
		/// If required, the developer can suppress removing BCC header on mail send operation by setting
		/// <see cref="P:MailBee.Mime.MessageBuilderConfig.RemoveBccOnSend">Mime.MailMessage.Builder.RemoveBccOnSend</see> property to <b>false</b>.</note>
		/// </remarks>
		/// <example>Setting BCC: recipients using different methods. Since BCC recipients
		/// do not appear in the message header, it makes no sense to include recipients display names into BCC
		/// (unless <see cref="P:MailBee.Mime.MessageBuilderConfig.RemoveBccOnSend" /> is <b>false</b>).
		/// If display name is included in BCC e-mail address, it's just ignored.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		///
		/// Smtp mailer = new Smtp();
		///
		/// mailer.Bcc.AsString = "&lt;bsmith@company.com&gt;, kathy@mail.com";
		/// mailer.Bcc.Add("email@address.com");
		/// mailer.Bcc.Add(new EmailAddress("user@host.com"));
		///
		/// Console.WriteLine(mailer.Bcc.ToString());
		///
		/// // The output.
		/// &lt;bsmith@company.com&gt;, kathy@mail.com, email@address.com, user@host.com
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		///
		/// Dim mailer As New Smtp
		///
		/// mailer.Bcc.AsString = "&lt;bsmith@company.com&gt;, kathy@mail.com"
		/// mailer.Bcc.Add("email@address.com")
		/// mailer.Bcc.Add(New EmailAddress("user@host.com"))
		///
		/// Console.WriteLine(mailer.Bcc.ToString())
		///
		/// ' The output.
		/// &lt;bsmith@company.com&gt;, kathy@mail.com, email@address.com, user@host.com
		/// </code>
		/// </example>
		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x000301DC File Offset: 0x0002F1DC
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x000301EE File Offset: 0x0002F1EE
		public EmailAddressCollection Bcc
		{
			get
			{
				return this.ad.p().Bcc;
			}
			set
			{
				this.ad.p().Bcc = value;
			}
		}

		/// <summary>
		/// Gets or sets <see cref="T:MailBee.Mime.EmailAddressCollection" /> object specifying e-mail addresses
		/// to which the replies to this message should be sent.
		/// </summary>
		/// <value>The <see cref="T:MailBee.Mime.EmailAddressCollection" /> object representing Reply-To: field of the message.</value>
		/// <remarks>
		/// <para>This property is equivalent to <see cref="P:MailBee.Mime.MailMessage.ReplyTo" /> property of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object.</para>
		/// <para>If this property is not set, most mail programs will send replies to From: address.</para></remarks>
		/// <example>Specifying 2 e-mail addresses in Reply-To field.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// mailer.ReplyTo.AsString = "Bill Smith &lt;bsmith@company.com&gt;";
		/// mailer.ReplyTo.Add("John Doe, Sales Manager", "jdoe@domain.com");
		///
		/// Console.WriteLine(mailer.ReplyTo.ToString());
		///
		/// // The output.
		/// "Bill Smith" &lt;bsmith@company.com&gt;, "John Doe, Sales Manager" &lt;jdoe@domain.com&gt;
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		///
		/// mailer.ReplyTo.AsString = "Bill Smith &lt;bsmith@company.com&gt;"
		/// mailer.ReplyTo.Add("John Doe, Sales Manager", "jdoe@domain.com")
		///
		/// Console.WriteLine(mailer.ReplyTo.ToString())
		///
		/// ' The output.
		/// "Bill Smith" &lt;bsmith@company.com&gt;, "John Doe, Sales Manager" &lt;jdoe@domain.com&gt;
		/// </code>
		/// </example>
		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x00030201 File Offset: 0x0002F201
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x00030213 File Offset: 0x0002F213
		public EmailAddressCollection ReplyTo
		{
			get
			{
				return this.ad.p().ReplyTo;
			}
			set
			{
				this.ad.p().ReplyTo = value;
			}
		}

		/// <summary>
		/// Gets or sets the subject of the message.
		/// </summary>
		/// <value>The string containing the subject of the message.</value>
		/// <remarks>This property is equivalent to <see cref="P:MailBee.Mime.MailMessage.Subject" /> property of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object.</remarks>
		/// <example>Specifying message subject in normal way and in encoded form (useful
		/// if the subject string contains non-English characters and you don't want to use the default UTF-8 encoding for some reason).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// // "Hello" in English.
		/// mailer.Subject = "Hello";
		///
		/// // "Hello" in Simplified Chinese (gb2312 charset).
		/// mailer.Subject = MailMessage.GetEncodedHeaderValue("Subject", "你好",
		/// 	System.Text.Encoding.GetEncoding("gb2312"), HeaderEncodingOptions.Base64);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		///
		/// ' "Hello" in English.
		/// mailer.Subject = "Hello"
		///
		/// ' "Hello" in Simplified Chinese (gb2312 charset).
		/// mailer.Subject = MailMessage.GetEncodedHeaderValue("Subject", "你好", _
		/// 	System.Text.Encoding.GetEncoding("gb2312"), HeaderEncodingOptions.Base64)
		/// </code>
		/// </example>
		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x00030226 File Offset: 0x0002F226
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x00030238 File Offset: 0x0002F238
		public string Subject
		{
			get
			{
				return this.ad.p().Subject;
			}
			set
			{
				this.ad.p().Subject = value;
			}
		}

		/// <summary>
		/// Gets or sets charset of the message.
		/// </summary>
		/// <value>The name of the character set the message is composed with. The default value
		/// is an empty string.</value>
		/// <remarks>
		/// <para>This property is equivalent to <see cref="P:MailBee.Mime.MailMessage.Charset" /> property of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object.</para>
		/// <para>If no charset is specified in the message, mail reader program of the
		/// message recipient will use the default system charset to display the message.</para>
		/// <note>Some mail servers add charset setting to the message if it has no charset
		/// specified. This may cause the message to be displayed incorrectly. To avoid this,
		/// always specify <see cref="P:MailBee.SmtpMail.Smtp.Charset" /> property if the message contains non-US characters.</note>
		/// </remarks>
		/// <example>Setting Windows-1251 charset for the message composed in Russian.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// // Indicate the message uses Cyrillic charset.
		/// mailer.Charset = "windows-1251";
		///
		/// // "The message subject" in Russian (note that using MailMessage.GetEncodedHeaderValue 
		/// // is not necessary, since charset is set for entire message in Charset property).
		/// // MailMessage.GetEncodedHeaderValue is required when charset of the message 
		/// // differs from charset of the header value.
		/// mailer.Subject = "Тема сообщения";
		///
		/// // "The message body" in Russian.
		/// mailer.BodyPlainText = "Тело сообщения";
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		///
		/// ' Indicate the message uses Cyrillic charset.
		/// mailer.Charset = "windows-1251"
		///
		/// ' "The message subject" in Russian (note that using MailMessage.GetEncodedHeaderValue 
		/// ' is not necessary, since charset is set for entire message in Charset property).
		/// ' MailMessage.GetEncodedHeaderValue is required when charset of the message 
		/// ' differs from charset of the header value.
		/// mailer.Subject = "Тема сообщения"
		///
		/// ' "The message body" in Russian.
		/// mailer.BodyPlainText = "Тело сообщения"
		/// </code>
		/// </example>
		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x0003024B File Offset: 0x0002F24B
		// (set) Token: 0x06000B24 RID: 2852 RVA: 0x0003025D File Offset: 0x0002F25D
		public string Charset
		{
			get
			{
				return this.ad.p().Charset;
			}
			set
			{
				this.ad.p().Charset = value;
			}
		}

		/// <summary>
		/// Gets or sets plain-text version of the message body.
		/// </summary>
		/// <value>A string containing the message body as plain-text.</value>
		/// <remarks>
		/// <para>This property is equivalent to <see cref="P:MailBee.Mime.MailMessage.BodyPlainText" /> property of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object.</para>
		/// <para>The developer can get plain-text version of the message body
		/// from the HTML version by either calling
		/// <see cref="M:MailBee.Mime.MailMessage.MakePlainBodyFromHtmlBody" /> of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object
		/// or by setting <see cref="P:MailBee.Mime.MessageBuilderConfig.HtmlToPlainMode" /> property of
		/// <see cref="P:MailBee.Mime.MailMessage.Builder" /> object
		/// to <see cref="F:MailBee.Mime.HtmlToPlainAutoConvert.IfHtml" /> value.</para>
		/// <para>By default, the message body is encoded using
		/// <see cref="F:MailBee.Mime.MailTransferEncoding.QuotedPrintable" /> content transfer encoding.
		/// If required, the developer can change this using <see cref="P:MailBee.Mime.MailMessage.MailTransferEncodingPlain" />
		/// property of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object.</para>
		/// </remarks>
		/// <example>Specifying plain-text body of the message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// // Specify plain-text body using multi-line string constant.
		/// mailer.BodyPlainText = @"Multi-line body text
		/// Some more text here
		///
		/// Signature";
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		///
		/// ' Specify plain-text body using multi-line string constant.
		/// mailer.BodyPlainText = "Multi-line body text" &amp; vbCrLf &amp; _
		/// 	"Some more text here" &amp; vbCrLf &amp; vbCrLf &amp; _
		/// 	"Signature"
		/// </code>
		/// </example>
		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x00030270 File Offset: 0x0002F270
		// (set) Token: 0x06000B26 RID: 2854 RVA: 0x00030282 File Offset: 0x0002F282
		public string BodyPlainText
		{
			get
			{
				return this.ad.p().BodyPlainText;
			}
			set
			{
				this.ad.p().BodyPlainText = value;
			}
		}

		/// <summary>
		/// Gets or sets HTML version of the message body.
		/// </summary>
		/// <value>A string containing the message body as HTML.</value>
		/// <remarks>
		/// <para>This property is equivalent to <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" /> property of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object.</para>
		/// <para>The developer can import HTML content (and, optionally, linked images, style-sheets, etc)
		/// from an HTML file or a web page using <see cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" />
		/// method of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object.</para>
		/// </remarks>
		/// <example>Specifying HTML body of the message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// // Specify HTML body using multi-line string constant.
		/// mailer.BodyHtmlText = @"&lt;html&gt;
		/// &lt;head&gt;&lt;title&gt;Page title&lt;/title&gt;&lt;/head&gt;
		/// &lt;body&gt;The text of the message. The next word is in &lt;b&gt;bold&lt;/b&gt;.&lt;/body&gt;;
		/// &lt;/html&gt;";
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		///
		/// ' Specify HTML body using multi-line string constant.
		/// mailer.BodyHtmlText = "&lt;html&gt;" &amp; vbCrLf &amp; _
		/// 	"&lt;head&gt;&lt;title&gt;Page title&lt;/title&gt;&lt;/head&gt;" &amp; vbCrLf &amp; _
		/// 	"&lt;body&gt;The text of the message. The next word is in &lt;b&gt;bold&lt;/b&gt;.&lt;/body&gt;" &amp; vbCrLf &amp; _
		/// 	"&lt;/html&gt;"
		/// </code>
		/// </example>
		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x00030295 File Offset: 0x0002F295
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x000302A7 File Offset: 0x0002F2A7
		public string BodyHtmlText
		{
			get
			{
				return this.ad.p().BodyHtmlText;
			}
			set
			{
				this.ad.p().BodyHtmlText = value;
			}
		}

		/// <summary>
		/// Reads the specified file from disk and adds it as attachment to the message.
		/// </summary>
		/// <param name="filename">The full path and filename of the file to be attached.</param>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.SmtpMail.Smtp.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para><b>Smtp.AddAttachment</b> method is equivalent to <b>Smtp.Message.Attachments.Add</b> method
		/// (see <see cref="M:MailBee.Mime.AttachmentCollection.Add(System.String)" />).</para>
		/// <para>The developer can use overloads of <see cref="M:MailBee.Mime.AttachmentCollection.Add(MailBee.Mime.Attachment)" /> method
		/// to add attachments in an advanced way (memory or stream attachments, attachments of a specific
		/// type, etc).</para>
		/// <note>If you send multiple messages reusing the same <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object, be sure
		/// to clear <see cref="P:MailBee.Mime.MailMessage.Attachments" /> collection of <see cref="P:MailBee.SmtpMail.Smtp.Message" /> object by calling <see cref="M:MailBee.Mime.AttachmentCollection.Clear" /> method
		/// after each send. Otherwise, the attachments added to the collection during send operation
		/// will still remain in the collection when new attachments are added for the next send operation.</note>
		/// </remarks>
		/// <example>Adding an attachment to the message using <b>Smtp.AddAttachment</b> and <b>Smtp.Message.Attachments.Add</b> methods.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smtp mailer = new Smtp();
		///
		/// // Add attachment under real name.
		/// mailer.AddAttachment(@"C:\My Documents\Report.xls");
		///
		/// // Add B4DVIS9H.TMP file as "Annual report.doc".
		/// mailer.Message.Attachments.Add(@"C:\DataFiles\B4DVIS9H.TMP", "Annual report.doc");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim mailer As New Smtp
		///
		/// ' Add attachment under real name.
		/// mailer.AddAttachment("C:\My Documents\Report.xls")
		///
		/// ' Add B4DVIS9H.TMP file as "Annual report.doc".
		/// mailer.Message.Attachments.Add("C:\DataFiles\B4DVIS9H.TMP", "Annual report.doc")
		/// </code>
		/// </example>
		// Token: 0x06000B29 RID: 2857 RVA: 0x000302BA File Offset: 0x0002F2BA
		public bool AddAttachment(string filename)
		{
			return this.ad.p().Attachments.Add(filename);
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x000302D2 File Offset: 0x0002F2D2
		private static void a(string A_0)
		{
			Global.a(typeof(Smtp), A_0);
		}

		/// <summary>
		/// Sends a mail message, in a single line of code.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.Send" />
		/// </summary>
		/// <param name="message">The <see cref="T:MailBee.Mime.MailMessage" /> object representing the mail
		/// message to be sent.</param>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred.</exception>
		/// <remarks>
		/// <para>This method allows the developer to send a mail message without needing
		/// to create an instance of <see cref="T:MailBee.SmtpMail.Smtp" /> component.</para>
		/// <para>The message will be sent in direct send mode. MailBee will discover SMTP
		/// servers of recipients domains via DNS MX lookup, and then send the message directly
		/// to these SMTP MX servers. No dedicated SMTP relay server is used.</para>
		/// <para>DNS servers for MX lookup are taken either from the config file (such as
		/// app.config, web.config, or machine.config) or from operating system settings if the
		/// config file contains no DNS server definitions. See <see cref="M:MailBee.DnsMX.DnsServerCollection.Autodetect" />
		/// method for more information.</para>
		/// <note>Although this method is static, it still requires valid license key be assigned
		/// to the <see cref="T:MailBee.SmtpMail.Smtp" /> class. The developer can set the key either in the config file
		/// or in the code (by setting <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property value).</note>
		/// <para>This method is not async, it's recommended (and in case of UWP platform it's mandatory) to use sync methods like <see cref="M:MailBee.SmtpMail.Smtp.SendAsync(System.String,MailBee.Mime.EmailAddressCollection)" />.</para>
		/// </remarks>
		/// <example>This sample creates a simple plain-text mail message and then sends it.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Prepare the message.
		/// MailMessage msg = new MailMessage();
		/// msg.From.AsString = "John Doe &lt;jdoe@domain.com&gt;";
		/// msg.To.AsString = "Kathy Smith &lt;kathy.smith@company.com&gt;";
		/// msg.Subject = "Meeting request";
		/// msg.BodyPlainText = "Hi Kathy,\r\nCan we meet tomorrow?\r\nRegards, John";
		///
		/// // Send it.
		/// Smtp.QuickSend(msg);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Prepare the message.
		/// Dim msg As New MailMessage
		/// msg.From.AsString = "John Doe &lt;jdoe@domain.com&gt;"
		/// msg.To.AsString = "Kathy Smith &lt;kathy.smith@company.com&gt;"
		/// msg.Subject = "Meeting request"
		/// msg.BodyPlainText = "Hi Kathy,\r\nCan we meet tomorrow?\r\nRegards, John"
		///
		/// ' Send it.
		/// Smtp.QuickSend(msg)
		/// </code>
		/// </example>
		// Token: 0x06000B2B RID: 2859 RVA: 0x000302E4 File Offset: 0x0002F2E4
		public static void QuickSend(MailMessage message)
		{
			Smtp.a(null);
			ae ae = new ae();
			global::a.d.f f = new global::a.d.f(null, null, new Logger(null), 0);
			f.a(new DirectSendServerConfig());
			f.a(new DnsServerCollection());
			f.a(new SmtpServerCollection());
			if (!f.d().Autodetect())
			{
				throw new MailBeeSystemSettingsException(214);
			}
			EmailAddressCollection allRecipients = message.GetAllRecipients();
			string text = null;
			EmailAddressCollection emailAddressCollection = global::a.d.a.a(message, ref text);
			f.a(message, message.From.Email, allRecipients, null, Smtp8bitDataConversion.DoNothing, true, true, true, SendFailureThreshold.Default, -1, ae, false, null, null, null);
			if (emailAddressCollection != null)
			{
				message.Bcc = emailAddressCollection;
			}
		}

		/// <summary>
		/// Sends a mail message, in a single line of code.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.Send" />
		/// </summary>
		/// <param name="from">The string containing the sender e-mail address.</param>
		/// <param name="to">The comma-separated list of the message recipients.</param>
		/// <param name="subject">The subject of the message.</param>
		/// <param name="plainTextBody">The plain-text version of the message body, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if the message should not contain the plain-text body.</param>
		/// <param name="htmlBody">The HTML version of the message body, or a null reference (<b>Nothing</b> in visual Basic)
		/// if the message should not contain the HTML body.</param>
		/// <param name="charset">The charset the message is composed in, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if the message should not contain any charset setting.</param>
		/// <param name="attachmentFilename">The full path and filename of the file to be attached
		/// to the message, or a null reference (<b>Nothing</b> in Visual Basic) if no attachment is required.</param>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred.</exception>
		/// <remarks>
		/// <para>This method allows the developer to send a mail message without needing
		/// to create an instances of <see cref="T:MailBee.SmtpMail.Smtp" /> component and <see cref="T:MailBee.Mime.MailMessage" /> class.</para>
		/// <para>The message will be sent in direct send mode. MailBee will discover SMTP
		/// servers of recipients domains via DNS MX lookup, and then send the message directly
		/// to these SMTP MX servers. No dedicated SMTP relay server is used.</para>
		/// <para>DNS servers for MX lookup are taken either from the config file (such as
		/// app.config, web.config, or machine.config) or from operating system settings if the
		/// config file contains no DNS server definitions. See <see cref="M:MailBee.DnsMX.DnsServerCollection.Autodetect" />
		/// method for more information.</para>
		/// <note>Although this method is static, it still requires valid license key be assigned
		/// to the <see cref="T:MailBee.SmtpMail.Smtp" /> class. The developer can set the key either in the config file
		/// or in the code (by setting <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property value).</note>
		/// <para>This method is not async, it's recommended (and in case of UWP platform it's mandatory) to use sync methods like <see cref="M:MailBee.SmtpMail.Smtp.SendAsync(System.String,MailBee.Mime.EmailAddressCollection)" />.</para>
		/// </remarks>
		/// <example>This sample composes and sends an HTML mail message with an attachment in a
		/// single line of code.
		/// <code lang="C#">
		/// MailBee.SmtpMail.Smtp.QuickSend("John Doe &lt;jdoe@domain.com&gt;",
		/// 	"Kathy Smith &lt;kathy.smith@company.com&gt;", "The requested document", null,
		/// 	"&lt;html&gt;Please find the report in the attached document&lt;/html&gt;", null,
		/// 	@"C:\My Documents\report.doc");
		/// </code>
		/// <code lang="VB">
		/// MailBee.SmtpMail.Smtp.QuickSend("John Doe &lt;jdoe@domain.com&gt;", _
		/// 	"Kathy Smith &lt;kathy.smith@company.com&gt;", "The requested document", Nothing, _
		/// 	"&lt;html&gt;Please find the report in the attached document&lt;/html&gt;", Nothing, _
		/// 	"C:\My Documents\report.doc")
		/// </code>
		/// </example>
		// Token: 0x06000B2C RID: 2860 RVA: 0x00030380 File Offset: 0x0002F380
		public static void QuickSend(string from, string to, string subject, string plainTextBody, string htmlBody, string charset, string attachmentFilename)
		{
			MailMessage mailMessage = new MailMessage();
			mailMessage.From.AsString = from;
			mailMessage.To.AsString = to;
			mailMessage.Subject = subject;
			if (plainTextBody != null)
			{
				mailMessage.BodyParts.Plain.Text = plainTextBody;
			}
			if (htmlBody != null)
			{
				mailMessage.BodyParts.Html.Text = htmlBody;
			}
			if (charset != null)
			{
				mailMessage.Charset = charset;
			}
			if (attachmentFilename != null)
			{
				mailMessage.Attachments.Add(attachmentFilename);
			}
			Smtp.QuickSend(mailMessage);
		}

		/// <summary>
		/// Sends a mail message, in a single line of code.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.Send" />
		/// </summary>
		/// <param name="from">The string containing the sender e-mail address.</param>
		/// <param name="to">The comma-separated list of the message recipients.</param>
		/// <param name="subject">The subject of the message.</param>
		/// <param name="body">The message body as plain-text.</param>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred.</exception>
		/// <remarks>
		/// <para>This method allows the developer to send a mail message without needing
		/// to create an instances of <see cref="T:MailBee.SmtpMail.Smtp" /> component and <see cref="T:MailBee.Mime.MailMessage" /> class.</para>
		/// <para>The message will be sent in direct send mode. MailBee will discover SMTP
		/// servers of recipients domains via DNS MX lookup, and then send the message directly
		/// to these SMTP MX servers. No dedicated SMTP relay server is used.</para>
		/// <para>DNS servers for MX lookup are taken either from the config file (such as
		/// app.config, web.config, or machine.config) or from operating system settings if the
		/// config file contains no DNS server definitions. See <see cref="M:MailBee.DnsMX.DnsServerCollection.Autodetect" />
		/// method for more information.</para>
		/// <note>Although this method is static, it still requires valid license key be assigned
		/// to the <see cref="T:MailBee.SmtpMail.Smtp" /> class. The developer can set the key either in the config file
		/// or in the code (by setting <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property value).</note>
		/// <para>This method is not async, it's recommended (and in case of UWP platform it's mandatory) to use sync methods like <see cref="M:MailBee.SmtpMail.Smtp.SendAsync(System.String,MailBee.Mime.EmailAddressCollection)" />.</para>
		/// </remarks>
		/// <example>This sample composes and sends a plain-text message in a single line of code.
		/// <code lang="C#">
		/// MailBee.SmtpMail.Smtp.QuickSend("joe@me.com", "bill@you.com", "Hello", "Simple message");
		/// </code>
		/// <code lang="VB">
		/// MailBee.SmtpMail.Smtp.QuickSend("joe@me.com", "bill@you.com", "Hello", "Simple message")
		/// </code>
		/// </example>
		// Token: 0x06000B2D RID: 2861 RVA: 0x00030400 File Offset: 0x0002F400
		public static void QuickSend(string from, string to, string subject, string body)
		{
			Smtp.QuickSend(from, to, subject, body, null, null, null);
		}

		/// <summary>
		/// Occurs when the <see cref="T:MailBee.MailBeeException" /> is thrown.
		/// </summary>
		/// <remarks>
		/// <para>When MailBee encounters any error, it throws the <see cref="T:MailBee.MailBeeException" />.
		/// However, MailBee can trap this exception if the error was not critical. For instance,
		/// if connecting to certain SMTP server fails but another server is available in reserve,
		/// the <see cref="T:MailBee.MailBeeException" /> will be thrown and then trapped by MailBee itself,
		/// but no exception will be thrown to the application code. Such errors are called <i>warnings</i>.</para>
		/// <para><see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" /> event allows the developer to track both warnings and critical
		/// errors because it's raised for a particular exception even if MailBee will trap this
		/// exception and do not pass it to the application code.</para>
		/// </remarks>
		/// <example>This sample logs all the warnings and critical errors issued during the SMTP session into the console.
		/// In this sample, the connection attempt is made twice (high priority and low priority
		/// servers are used). Connection to high-priority SMTP server fails (the server name is invalid)
		/// so <see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" /> event is raised, but no exception is thrown to the application
		/// code. Then, MailBee attempts to connect to the backup server. If this attempt fails too,
		/// <see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" /> event is raised again (now <see cref="P:MailBee.ErrorEventArgs.IsFinalError" />
		/// will be <b>true</b> to indicate the error is not a warning), and the exception is thrown to
		/// the application code.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// ErrorOccurred event handler.
		/// 	private static void OnErrorOccurred(object sender, ErrorEventArgs e)
		/// 	{
		/// 		// Check whether the error is critical or not.
		/// 		if (e.IsFinalError)
		/// 		{
		/// 			// Display corresponding MailBeeException.Message.
		/// 			// After OnErrorOccurred handler finishes, MailBee will 
		/// 			// throw the same exception to the application code.
		/// 			Console.WriteLine("CRITICAL ERROR: " + e.Reason.Message);
		/// 		}
		/// 		else
		/// 		{
		/// 			// Display corresponding MailBeeException.Message.
		/// 			// After OnErrorOccurred handler finishes, MailBee will 
		/// 			// try another methods to accomplish the current task.
		/// 			Console.WriteLine("WARNING: " + e.Reason.Message);
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Specify top priority server with invalid name.
		/// 		mailer.SmtpServers.Add("invalid-host");
		///
		/// 		// Specify backup server with valid name.
		/// 		mailer.SmtpServers.Add("smtp.domain.com", 25, 1);
		///
		/// 		// Subscribe to the ErrorOccurred event.
		/// 		mailer.ErrorOccurred += new ErrorEventHandler(OnErrorOccurred);
		///
		/// 		// Connect to the servers.
		/// 		mailer.Connect();
		///
		/// 		Console.WriteLine("Connected to " +
		/// 			mailer.SmtpServers[mailer.GetCurrentSmtpServerIndex()].Name);
		///
		/// 		// Close the connection.
		/// 		mailer.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' ErrorOccurred event handler.
		/// 	Private Shared Sub OnErrorOccurred(ByVal sender As Object, ByVal e As ErrorEventArgs)
		/// 		' Check whether the error is critical or not.
		/// 		If e.IsFinalError Then
		/// 			' Display corresponding MailBeeException.Message.
		/// 			' After OnErrorOccurred handler finishes, MailBee will 
		/// 			' throw the same exception to the application code.
		/// 			Console.WriteLine("CRITICAL ERROR: " &amp; e.Reason.Message)
		/// 		Else
		/// 			' Display corresponding MailBeeException.Message.
		/// 			' After OnErrorOccurred handler finishes, MailBee will 
		/// 			' try another methods to accomplish the current task.
		/// 			Console.WriteLine("WARNING: " &amp; e.Reason.Message)
		/// 		End If
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Specify top priority server with invalid name.
		/// 		mailer.SmtpServers.Add("invalid-host")
		///
		/// 		' Specify backup server with valid name.
		/// 		mailer.SmtpServers.Add("smtp.domain.com", 25, 1)
		///
		/// 		' Subscribe to the ErrorOccurred event.
		/// 		AddHandler mailer.ErrorOccurred, AddressOf OnErrorOccurred
		///
		/// 		' Connect to the servers.
		/// 		mailer.Connect()
		///
		/// 		Console.WriteLine("Connected to " &amp; _
		/// 			mailer.SmtpServers(mailer.GetCurrentSmtpServerIndex()).Name)
		///
		/// 		' Close the connection.
		/// 		mailer.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000B2E RID: 2862 RVA: 0x00030410 File Offset: 0x0002F410
		// (remove) Token: 0x06000B2F RID: 2863 RVA: 0x00030448 File Offset: 0x0002F448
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
		/// if <see cref="P:MailBee.SmtpMail.Smtp.Log">Smtp.Log</see>.<see cref="P:MailBee.Logger.MemoryLog" /> is <b>true</b>).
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
		/// even in the <see cref="E:MailBee.SmtpMail.Smtp.LogNewEntry" /> event handler itself. This does not cause endless recursion which
		/// would otherwise occur if <see cref="M:MailBee.Logger.WriteLine(System.String)" /> method called in
		/// <see cref="E:MailBee.SmtpMail.Smtp.LogNewEntry" /> event handler raised this event again.</note>
		/// </remarks>
		/// <example>This sample enables logging the SMTP session into a file, and logs only
		/// those entries which indicate any data traffic between the client (MailBee) and the server.
		/// Other entries are discarded, and user-defined log entry is added instead.
		/// The sample is written for a console application.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// LogNewEntry event handler.
		/// 	private static void OnLogNewEntry(object sender, LogNewEntryEventArgs e)
		/// 	{
		/// 		if ( !(e.NewEntry.MessageType == LogMessageType.Recv ||
		/// 			e.NewEntry.MessageType == LogMessageType.Send) )
		/// 		{
		/// 			// Do not add this entry if it does not indicate any data transfer,
		/// 			// and put our own message instead.
		/// 			e.NewEntry.AddThisEntry = false;
		/// 			((Smtp)sender).Log.WriteLine("UNWANTED MESSAGE REMOVED");
		///
		/// 			// Note: we could produce similar results just by writing new values 
		/// 			// into MessageText and MessageComment properties of the original entry.
		/// 			// The code above uses Log.WriteLine method just to show how to add new 
		/// 			// entries in the event handler itself. You may comment 2 code lines above 
		/// 			// and uncomment 2 code lines below to use the alternate approach.
		/// 			//
		/// 			// e.NewEntry.MessageText = "UNWANTED MESSAGE REMOVED";
		/// 			// e.NewEntry.MessageComment = string.Empty;
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		mailer.SmtpServers.Add("smtp.domain.com");
		///
		/// 		// Enable logging the SMTP session into a file.
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		mailer.Log.Clear();
		///
		/// 		// Subscribe to the LogNewEntry event.
		/// 		mailer.LogNewEntry += new LogNewEntryEventHandler(OnLogNewEntry);
		///
		/// 		// Do something which would produce some network traffic.
		/// 		mailer.Connect();
		/// 		mailer.Hello();
		/// 		mailer.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' LogNewEntry event handler
		/// 	Private Shared Sub OnLogNewEntry(ByVal sender As Object, ByVal e As LogNewEntryEventArgs)
		/// 		' Check whether the error is critical or not.
		/// 		If e.NewEntry.MessageType &lt;&gt; LogMessageType.Recv And e.NewEntry.MessageType &lt;&gt; LogMessageType.Send Then
		/// 			' Do not add this entry if it does not indicate any data transfer,
		/// 			' and put our own message instead.
		/// 			e.NewEntry.AddThisEntry = False
		/// 			sender.Log.WriteLine("UNWANTED MESSAGE REMOVED")
		///
		/// 			' Note: we could produce similar results just by writing new values 
		/// 			' into MessageText and MessageComment properties of the original entry.
		/// 			' The code above uses Log.WriteLine method just to show how to add new 
		/// 			' entries in the event handler itself. You may comment 2 code lines above 
		/// 			' and uncomment 2 code lines below to use the alternate approach.
		/// 			'
		/// 			' e.NewEntry.MessageText = "UNWANTED MESSAGE REMOVED"
		/// 			' e.NewEntry.MessageComment = String.Empty
		/// 		End If
		/// 	End Sub
		///
		/// 	' The actual code
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		mailer.SmtpServers.Add("smtp.domain.com")
		///
		/// 		' Enable logging the SMTP session into a file.
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Format = LogFormatOptions.AddContextInfo
		/// 		mailer.Log.Clear()
		///
		/// 		' Subscribe to the LogNewEntry event.
		/// 		AddHandler mailer.LogNewEntry, AddressOf OnLogNewEntry
		///
		/// 		' Do something which would produce some network traffic.
		/// 		mailer.Connect()
		/// 		mailer.Hello()
		/// 		mailer.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000B30 RID: 2864 RVA: 0x00030480 File Offset: 0x0002F480
		// (remove) Token: 0x06000B31 RID: 2865 RVA: 0x000304B8 File Offset: 0x0002F4B8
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
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.LowLevelDataReceived" />
		/// </summary>
		/// <remarks>
		/// <para>Usually, this event is raised when the component receives a response from an SMTP server.
		/// If direct send mode is used, DNS responses containing MX lookup results will also be returned.
		/// If POP-before-SMTP authentication is used, POP3 responses will be returned as well.
		/// The developer can use <see cref="P:MailBee.DataTransferEventArgs.Protocol" /> property to determine
		/// the protocol of the received response data.</para>
		/// <para>Unlike <see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataReceived" /> event, occurrence of this event
		/// indicates receiving of already decrypted data. For instance, if the transmission channel
		/// is SSL-encrypted, <see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataReceived" /> event indicates receiving
		/// of encrypted data, while <see cref="E:MailBee.SmtpMail.Smtp.DataReceived" /> will be raised later
		/// (after decrypting the data). If the transmission channel is not encrypted or otherwise
		/// scrambled, <see cref="E:MailBee.SmtpMail.Smtp.DataReceived" /> and <see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataReceived" /> are equivalent.</para>
		/// <note>This event is also raised when zero-length data is received from the server.
		/// When a server sends zero-length data portion, it means the connection was closed.</note>
		/// </remarks>
		/// <example>This sample prints all the data received from the server during SMTP session
		/// into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// DataReceived event handler.
		/// 	private static void OnDataReceived(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		// Ignore DNS traffic.
		/// 		if (e.Protocol == TopLevelProtocolType.Smtp)
		/// 		{
		/// 			Console.WriteLine("[" + System.Text.Encoding.Default.GetString(e.Data) + "]");
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Subscribe to the DataReceived event.
		/// 		mailer.DataReceived += new DataTransferEventHandler(OnDataReceived);
		///
		/// 		// Produce some DNS and SMTP traffic by performing direct send of empty message.
		/// 		mailer.Send("sender@domain.com", "recipient@domain.com");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' DataReceived event handler.
		/// 	Private Shared Sub OnDataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		' Ignore DNS traffic.
		/// 		If e.Protocol = TopLevelProtocolType.Smtp Then
		/// 			Console.WriteLine("[" &amp; System.Text.Encoding.Default.GetString(e.Data) &amp; "]")
		/// 		End If
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Subscribe to the DataReceived event.
		/// 		AddHandler mailer.DataReceived, AddressOf OnDataReceived
		///
		/// 		' Produce some DNS and SMTP traffic by performing direct send of empty message.
		/// 		mailer.Send("sender@domain.com", "recipient@domain.com")
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000B32 RID: 2866 RVA: 0x000304F0 File Offset: 0x0002F4F0
		// (remove) Token: 0x06000B33 RID: 2867 RVA: 0x00030528 File Offset: 0x0002F528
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
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.MessageDataChunkSent" />
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.LowLevelDataSent" />
		/// </summary>
		/// <remarks>
		/// <para>Usually, this event is raised when the component sends a request to an SMTP server.
		/// If direct send mode or POP-before-SMTP authentication is used, sending DNS queries or requests to a POP3 server
		/// will also cause this event to occur. The developer can use <see cref="P:MailBee.DataTransferEventArgs.Protocol" />
		/// property to determine the protocol of the data just sent.</para>
		/// <para>Unlike <see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataSent" /> event, occurrence of this event
		/// indicates sending unencrypted data only. For instance, if the transmission channel
		/// is SSL-encrypted, <see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataSent" /> event indicates sending
		/// of any portion of encrypted data, while <see cref="E:MailBee.SmtpMail.Smtp.DataSent" /> will be raised later
		/// to indicate the entire request (which was previously sent as one or several encrypted
		/// data chunks) has been sent. If the transmission channel is not encrypted or otherwise
		/// scrambled, <see cref="E:MailBee.SmtpMail.Smtp.DataSent" /> and <see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataSent" /> are equivalent.</para>
		/// <para>Unlike <see cref="E:MailBee.SmtpMail.Smtp.MessageDataChunkSent" /> event, <see cref="E:MailBee.SmtpMail.Smtp.DataSent" />
		/// will be raised when any data is sent, while <see cref="E:MailBee.SmtpMail.Smtp.MessageDataChunkSent" />
		/// event is raised only when message header or entire message data is sent.</para>
		/// </remarks>
		/// <example>This sample prints all the data sent to the server during SMTP session
		/// into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// DataSent event handler.
		/// 	private static void OnDataSent(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		// Ignore POP3 traffic.
		/// 		if (e.Protocol == TopLevelProtocolType.Smtp)
		/// 		{
		/// 			Console.WriteLine("[" + System.Text.Encoding.Default.GetString(e.Data) + "]");
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Specify SMTP server and enable POP-before-SMTP authentication.
		/// 		SmtpServer server = new SmtpServer("mail.domain.com");
		/// 		server.AuthPopBeforeSmtp = true;
		/// 		server.AccountName = "jdoe";
		/// 		server.Password = "secret";
		/// 		mailer.SmtpServers.Add(server);
		///
		/// 		// Subscribe to the DataSent event.
		/// 		mailer.DataSent += new DataTransferEventHandler(OnDataSent);
		///
		/// 		// Produce some POP3 and SMTP traffic by connecting in POP-before-SMTP mode.
		/// 		mailer.Connect();
		/// 		mailer.Hello();
		/// 		mailer.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' DataSent event handler.
		/// 	Private Shared Sub OnDataSent(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		' Ignore POP3 traffic.
		/// 		If e.Protocol = TopLevelProtocolType.Smtp Then
		/// 			Console.WriteLine("[" &amp; System.Text.Encoding.Default.GetString(e.Data) &amp; "]")
		/// 		End If
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Specify SMTP server and enable POP-before-SMTP authentication.
		/// 		Dim server As New SmtpServer
		/// 		server = New SmtpServer("mail.domain.com")
		/// 		server.AuthPopBeforeSmtp = True
		/// 		server.AccountName = "jdoe"
		/// 		server.Password = "secret"
		/// 		mailer.SmtpServers.Add(server)
		///
		/// 		' Subscribe to the DataSent event.
		/// 		AddHandler mailer.DataSent, AddressOf OnDataSent
		///
		/// 		' Produce some POP3 and SMTP traffic by connecting in POP-before-SMTP mode.
		/// 		mailer.Connect()
		/// 		mailer.Hello()
		/// 		mailer.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000B34 RID: 2868 RVA: 0x00030560 File Offset: 0x0002F560
		// (remove) Token: 0x06000B35 RID: 2869 RVA: 0x00030598 File Offset: 0x0002F598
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

		/// <summary>
		/// Occurs when data is received from the connected socket.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.DataReceived" />
		/// </summary>
		/// <remarks>
		/// <para>If the transmission channel is encrypted, this event will be raised
		/// when any encrypted chunk of data is received. Thus, this event can be used to
		/// record the data which is actually received from the network.</para>
		/// <para>The typical use of this property is to calculate the network traffic
		/// produced during the SMTP session (including POP3/DNS data if any). SSL encryption increases the length of the
		/// transmitted data blocks, thus it's more accurate to calculate traffic by counting
		/// the length of data actually transmitted over the network.</para>
		/// <para>If the transmission channel is not encrypted or otherwise scrambled, this property
		/// is equivalent to <see cref="E:MailBee.SmtpMail.Smtp.DataReceived" />.</para>
		/// </remarks>
		/// <example>This sample calculates all incoming traffic from the network during sending
		/// the message in direct send mode. DNS MX lookup traffic and SMTP traffic are calculated separately,
		/// and the results are printed into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// Total bytes received counters.
		/// 	private static int _totalBytesSmtp = 0;
		/// 	private static int _totalBytesDns = 0;
		///
		/// 	// LowLevelDataReceived event handler.
		/// 	private static void OnLowLevelDataReceived(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		if (e.Protocol == TopLevelProtocolType.Smtp)
		/// 		{
		/// 			// Increment SMTP traffic counter.
		/// 			_totalBytesSmtp += e.Data.Length;
		/// 		}
		/// 		else if (e.Protocol == TopLevelProtocolType.Dns)
		/// 		{
		/// 			// Increment DNS traffic counter.
		/// 			_totalBytesDns += e.Data.Length;
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Subscribe to the LowLevelDataReceived event.
		/// 		mailer.LowLevelDataReceived += new DataTransferEventHandler(OnLowLevelDataReceived);
		///
		/// 		// Produce some DNS and SMTP traffic by performing direct send of empty message.
		/// 		mailer.Send("sender@domain.com", "user1@domain1.com, user2@domain2.com");
		///
		/// 		// Print the total number of bytes received from the network.
		/// 		Console.WriteLine(_totalBytesSmtp + " bytes received in all SMTP sessions");
		/// 		Console.WriteLine(_totalBytesDns + " bytes received in all DNS responses");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Total bytes received counters.
		/// 	Private Shared _totalBytesSmtp = 0
		/// 	Private Shared _totalBytesDns = 0
		///
		/// 	' LowLevelDataReceived event handler.
		/// 	Private Shared Sub OnLowLevelDataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		If e.Protocol = TopLevelProtocolType.Smtp Then
		/// 			' Increment SMTP traffic counter
		/// 			_totalBytesSmtp += e.Data.Length
		/// 		ElseIf e.Protocol = TopLevelProtocolType.Dns Then
		/// 			' Increment DNS traffic counter.
		/// 			_totalBytesDns += e.Data.Length
		/// 		End If
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Subscribe to the LowLevelDataReceived event.
		/// 		AddHandler mailer.LowLevelDataReceived, AddressOf OnLowLevelDataReceived
		///
		/// 		' Produce some DNS and SMTP traffic by performing direct send of empty message.
		/// 		mailer.Send("sender@domain.com", "user1@domain1.com, user2@domain2.com")
		///
		/// 		' Print the total number of bytes received from the network.
		/// 		Console.WriteLine(_totalBytesSmtp + " bytes received in all SMTP sessions")
		/// 		Console.WriteLine(_totalBytesDns + " bytes received in all DNS responses")
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000B36 RID: 2870 RVA: 0x000305D0 File Offset: 0x0002F5D0
		// (remove) Token: 0x06000B37 RID: 2871 RVA: 0x00030608 File Offset: 0x0002F608
		public event DataTransferEventHandler LowLevelDataReceived
		{
			[CompilerGenerated]
			add
			{
				DataTransferEventHandler dataTransferEventHandler = this.g;
				DataTransferEventHandler dataTransferEventHandler2;
				do
				{
					dataTransferEventHandler2 = dataTransferEventHandler;
					DataTransferEventHandler dataTransferEventHandler3 = (DataTransferEventHandler)Delegate.Combine(dataTransferEventHandler2, value);
					dataTransferEventHandler = Interlocked.CompareExchange<DataTransferEventHandler>(ref this.g, dataTransferEventHandler3, dataTransferEventHandler2);
				}
				while (dataTransferEventHandler != dataTransferEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				DataTransferEventHandler dataTransferEventHandler = this.g;
				DataTransferEventHandler dataTransferEventHandler2;
				do
				{
					dataTransferEventHandler2 = dataTransferEventHandler;
					DataTransferEventHandler dataTransferEventHandler3 = (DataTransferEventHandler)Delegate.Remove(dataTransferEventHandler2, value);
					dataTransferEventHandler = Interlocked.CompareExchange<DataTransferEventHandler>(ref this.g, dataTransferEventHandler3, dataTransferEventHandler2);
				}
				while (dataTransferEventHandler != dataTransferEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when data is sent to the connected socket.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.DataSent" />
		/// </summary>
		/// <remarks>
		/// <para>If the transmission channel is encrypted, this event will be raised
		/// each time an encrypted chunk of data is successfully sent. Thus, this event
		/// can be used to record the data which is actually sent to the network.</para>
		/// <para>The typical use of this event is to calculate the network traffic
		/// produced during the SMTP session. SSL encryption increases the length of the
		/// transmitted data blocks, thus it's more accurate to calculate traffic by counting
		/// the length of data actually transmitted over the network.</para>
		/// <para>If the transmission channel is not encrypted or otherwise scrambled, this property
		/// is equivalent to <see cref="E:MailBee.SmtpMail.Smtp.DataSent" />.</para>
		/// </remarks>
		/// <example>This sample calculates all outgoing traffic to the network during sending
		/// the message in direct send mode. DNS MX lookup traffic and SMTP traffic are calculated separately,
		/// and the results are printed into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// Total bytes sent counters.
		/// 	private static int _totalBytesSmtp = 0;
		/// 	private static int _totalBytesDns = 0;
		///
		/// 	// LowLevelDataSent event handler.
		/// 	private static void OnLowLevelDataSent(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		if (e.Protocol == TopLevelProtocolType.Smtp)
		/// 		{
		/// 			// Increment SMTP traffic counter.
		/// 			_totalBytesSmtp += e.Data.Length;
		/// 		}
		/// 		else if (e.Protocol == TopLevelProtocolType.Dns)
		/// 		{
		/// 			// Increment DNS traffic counter.
		/// 			_totalBytesDns += e.Data.Length;
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Subscribe to the LowLevelDataSent event.
		/// 		mailer.LowLevelDataSent += new DataTransferEventHandler(OnLowLevelDataSent);
		///
		/// 		// Produce some DNS and SMTP traffic by performing direct send of empty message.
		/// 		mailer.Send("sender@domain.com", "user1@domain1.com, user2@domain2.com");
		///
		/// 		// Print the total number of bytes sent to the network.
		/// 		Console.WriteLine(_totalBytesSmtp + " bytes sent in all SMTP sessions");
		/// 		Console.WriteLine(_totalBytesDns + " bytes sent in all DNS queries");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Total bytes sent counters.
		/// 	Private Shared _totalBytesSmtp = 0
		/// 	Private Shared _totalBytesDns = 0
		///
		/// 	' LowLevelDataReceived event handler.
		/// 	Private Shared Sub OnLowLevelDataSent(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		If e.Protocol = TopLevelProtocolType.Smtp Then
		/// 			' Increment SMTP traffic counter.
		/// 			_totalBytesSmtp += e.Data.Length
		/// 		ElseIf e.Protocol = TopLevelProtocolType.Dns Then
		/// 			' Increment DNS traffic counter.
		/// 			_totalBytesDns += e.Data.Length
		/// 		End If
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Subscribe to the LowLevelDataSent event.
		/// 		AddHandler mailer.LowLevelDataSent, AddressOf OnLowLevelDataSent
		///
		/// 		' Produce some DNS and SMTP traffic by performing direct send of empty message.
		/// 		mailer.Send("sender@domain.com", "user1@domain1.com, user2@domain2.com")
		///
		/// 		' Print the total number of bytes sent to the network.
		/// 		Console.WriteLine(_totalBytesSmtp &amp; " bytes sent in all SMTP sessions")
		/// 		Console.WriteLine(_totalBytesDns &amp; " bytes sent in all DNS queries")
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000B38 RID: 2872 RVA: 0x00030640 File Offset: 0x0002F640
		// (remove) Token: 0x06000B39 RID: 2873 RVA: 0x00030678 File Offset: 0x0002F678
		public event DataTransferEventHandler LowLevelDataSent
		{
			[CompilerGenerated]
			add
			{
				DataTransferEventHandler dataTransferEventHandler = this.h;
				DataTransferEventHandler dataTransferEventHandler2;
				do
				{
					dataTransferEventHandler2 = dataTransferEventHandler;
					DataTransferEventHandler dataTransferEventHandler3 = (DataTransferEventHandler)Delegate.Combine(dataTransferEventHandler2, value);
					dataTransferEventHandler = Interlocked.CompareExchange<DataTransferEventHandler>(ref this.h, dataTransferEventHandler3, dataTransferEventHandler2);
				}
				while (dataTransferEventHandler != dataTransferEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				DataTransferEventHandler dataTransferEventHandler = this.h;
				DataTransferEventHandler dataTransferEventHandler2;
				do
				{
					dataTransferEventHandler2 = dataTransferEventHandler;
					DataTransferEventHandler dataTransferEventHandler3 = (DataTransferEventHandler)Delegate.Remove(dataTransferEventHandler2, value);
					dataTransferEventHandler = Interlocked.CompareExchange<DataTransferEventHandler>(ref this.h, dataTransferEventHandler3, dataTransferEventHandler2);
				}
				while (dataTransferEventHandler != dataTransferEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the SMTP server name is successully resolved into IP address(es).
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.SocketConnected" />
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.Connected" />
		/// </summary>
		/// <remarks>
		/// <para>If the SMTP server name was already specified as an IP address, this event is still raised.</para>
		/// <para>When the POP3 server name is resolved into IP address (if POP-before-SMTP authentication is used),
		/// this event is raised as well.</para>
		/// <note>No checking if performed on whether the resolved IP address points to the live host.</note>
		/// </remarks>
		/// <example>This sample connects to the SMTP server host and prints all the IP addresses
		/// of this host into console. Most hosts, however, have only one IP address assigned.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// HostResolved event handler.
		/// 	private static void OnHostResolved(object sender, HostResolvedEventArgs e)
		/// 	{
		/// 		foreach (System.Net.IPAddress ip in e.RemoteHost.AddressList)
		/// 		{
		/// 			Console.WriteLine(ip.ToString());
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		/// 		mailer.SmtpServers.Add("smtp.domain.com");
		///
		/// 		// Subscribe to the HostResolved event.
		/// 		mailer.HostResolved += new HostResolvedEventHandler(OnHostResolved);
		///
		/// 		mailer.Connect();
		/// 		mailer.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' HostResolved event handler.
		/// 	Private Shared Sub OnHostResolved(ByVal sender As Object, ByVal e As HostResolvedEventArgs)
		/// 		For Each ip As System.Net.IPAddress In e.RemoteHost.AddressList
		/// 			Console.WriteLine(ip.ToString())
		/// 		Next
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		/// 		mailer.SmtpServers.Add("smtp.domain.com")
		///
		/// 		' Subscribe to the HostResolved event.
		/// 		AddHandler mailer.HostResolved, AddressOf OnHostResolved
		///
		/// 		mailer.Connect()
		/// 		mailer.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000B3A RID: 2874 RVA: 0x000306B0 File Offset: 0x0002F6B0
		// (remove) Token: 0x06000B3B RID: 2875 RVA: 0x000306E8 File Offset: 0x0002F6E8
		public event HostResolvedEventHandler HostResolved
		{
			[CompilerGenerated]
			add
			{
				HostResolvedEventHandler hostResolvedEventHandler = this.i;
				HostResolvedEventHandler hostResolvedEventHandler2;
				do
				{
					hostResolvedEventHandler2 = hostResolvedEventHandler;
					HostResolvedEventHandler hostResolvedEventHandler3 = (HostResolvedEventHandler)Delegate.Combine(hostResolvedEventHandler2, value);
					hostResolvedEventHandler = Interlocked.CompareExchange<HostResolvedEventHandler>(ref this.i, hostResolvedEventHandler3, hostResolvedEventHandler2);
				}
				while (hostResolvedEventHandler != hostResolvedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				HostResolvedEventHandler hostResolvedEventHandler = this.i;
				HostResolvedEventHandler hostResolvedEventHandler2;
				do
				{
					hostResolvedEventHandler2 = hostResolvedEventHandler;
					HostResolvedEventHandler hostResolvedEventHandler3 = (HostResolvedEventHandler)Delegate.Remove(hostResolvedEventHandler2, value);
					hostResolvedEventHandler = Interlocked.CompareExchange<HostResolvedEventHandler>(ref this.i, hostResolvedEventHandler3, hostResolvedEventHandler2);
				}
				while (hostResolvedEventHandler != hostResolvedEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when MailBee needs a new socket object for establishing a connection with the SMTP server.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.Connected" />
		/// </summary>
		/// <remarks>
		/// <para>This event is raised just before MailBee will start making the connection (i.e. before <see cref="E:MailBee.SmtpMail.Smtp.SocketConnected" /> event).
		/// This lets you specify your own socket object in case if you need some special socket settings.
		/// If you need this, set <see cref="P:MailBee.SocketCreatingEventArgs.NewSocket" /> property to the socket object needed in your event handler.</para>
		/// <para>This event fires for mail server connections only. Connections with DNS servers (such as DNS MX lookup during direct send) don't trigger this event.</para>
		/// <note>It's possible that this event will fire multiple times in case if the host has multple endpoints assigned. For instance, if the first endpoint was IPv6,
		/// the connection could not be made but second endpoint (IPv4) would succeed. On each call of this event handler, your code must supply a new, fresh socket object (otherwise MailBee
		/// will create its own). By default, however, MailBee tries IPv4 addresses first (see <see cref="P:MailBee.Global.PreferIPv4Hosts" />) so this situation is unlikely to happen.
		/// Another case would be if you have multiple SMTP servers in <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection, the first server failed and fail-over server is tried.
		/// Mass-mailing, direct-send and POP-before-SMTP auth scenarios can also cause multiple connections to SMTP servers occur (in case of POP-before-SMTP, to POP3 server as well).
		/// This results in firing this event multiple times as well.</note>
		/// </remarks>
		/// <example>
		/// <para><see cref="E:MailBee.ImapMail.Imap.SocketCreating">Imap.SocketCreating</see> topic contains a code snippet which shows the idea how to use this event
		/// in UWP apps to implement support of self-signed certificates.</para>
		/// <para>The code snippet below shows how to assign a local end point for an SMTP connection in classic .NET apps (for instance, for direct send).
		/// Although you can specify local IP address by setting <c>mailer.DirectSendDefaults.LocalEndPoint</c> (<c>mailer</c> is <see cref="T:MailBee.SmtpMail.Smtp" /> instance), you may
		/// want to set different local IPs for individual sends during the same mass mailing operation.</para>
		/// <code lang="C#">
		/// using System;
		/// using System.Net;
		/// using System.Net.Sockets;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	static void mailer_SocketCreating(object sender, SocketCreatingEventArgs e)
		/// 	{
		/// 		e.NewSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
		/// 		// In real app, you can select a particular IP address from a pool of your local IP addresses on random or round-robin basis.
		/// 		e.NewSocket.Bind(new IPEndPoint(IPAddress.Parse("192.168.0.1"), 0));
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Subscribe to the SocketCreating event.
		/// 		mailer.SocketCreating += new SocketCreatingEventHandler(mailer_SocketCreating);
		///
		/// 		...
		/// 		// Here you'll add multiple email jobs with .AddJobs method.
		/// 		...
		///
		/// 		mailer.SendJobs();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Net
		/// Imports System.Net.Sockets
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	Private Shared Sub mailer_SocketCreating(sender As Object, e As SocketCreatingEventArgs)
		/// 		e.NewSocket = New Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
		/// 		' In real app, you can select a particular IP address from a pool of your local IP addresses on random or round-robin basis.
		/// 		e.NewSocket.Bind(New IPEndPoint(IPAddress.Parse("192.168.0.1"), 0))
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Subscribe to the SocketCreating event.
		/// 		AddHandler mailer.SocketCreating , AddressOf SocketCreating
		///
		/// 		...
		/// 		' Here you'll add multiple email jobs with .AddJobs method.
		/// 		...
		///
		/// 		mailer.SendJobs()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000B3C RID: 2876 RVA: 0x00030720 File Offset: 0x0002F720
		// (remove) Token: 0x06000B3D RID: 2877 RVA: 0x00030758 File Offset: 0x0002F758
		public event SocketCreatingEventHandler SocketCreating
		{
			[CompilerGenerated]
			add
			{
				SocketCreatingEventHandler socketCreatingEventHandler = this.j;
				SocketCreatingEventHandler socketCreatingEventHandler2;
				do
				{
					socketCreatingEventHandler2 = socketCreatingEventHandler;
					SocketCreatingEventHandler socketCreatingEventHandler3 = (SocketCreatingEventHandler)Delegate.Combine(socketCreatingEventHandler2, value);
					socketCreatingEventHandler = Interlocked.CompareExchange<SocketCreatingEventHandler>(ref this.j, socketCreatingEventHandler3, socketCreatingEventHandler2);
				}
				while (socketCreatingEventHandler != socketCreatingEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SocketCreatingEventHandler socketCreatingEventHandler = this.j;
				SocketCreatingEventHandler socketCreatingEventHandler2;
				do
				{
					socketCreatingEventHandler2 = socketCreatingEventHandler;
					SocketCreatingEventHandler socketCreatingEventHandler3 = (SocketCreatingEventHandler)Delegate.Remove(socketCreatingEventHandler2, value);
					socketCreatingEventHandler = Interlocked.CompareExchange<SocketCreatingEventHandler>(ref this.j, socketCreatingEventHandler3, socketCreatingEventHandler2);
				}
				while (socketCreatingEventHandler != socketCreatingEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the SMTP server accepts the connection attempt and opens the transmission
		/// channel between the remote host (SMTP server) and the client (MailBee).
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.Connected" />
		/// </summary>
		/// <remarks>
		/// <para>This event is raised immediately after <see cref="T:System.Net.Sockets.Socket" />
		/// successfully connected to the SMTP server host. After the socket itself has been connected
		/// and this event raised, the client needs to receive some data from the server in order to
		/// complete the procedure of establishing connection with the SMTP server. If the connection
		/// must be SSL-encrypted, a few additional round-trips to the server required in order
		/// to completely establish the connection. Then, once the connection is fully initialized and
		/// ready for sending SMTP commands to the server, <see cref="E:MailBee.SmtpMail.Smtp.Connected" /> event is raised.</para>
		/// <para>If POP-before-SMTP authentication is used and MailBee successfully connects to the POP3
		/// server host, this event is raised as well. The developer can examine
		/// <see cref="P:MailBee.SocketConnectedEventArgs.Protocol" /> property value to determine whether the connection
		/// was made to POP3 or SMTP server.</para>
		/// </remarks>
		/// <example>This sample demonstrates the order in which events are raised during
		/// <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method call (POP-before-SMTP authentication is enabled, so certain
		/// events first occur for POP3 connection and then for SMTP connection).
		/// The events used in this sample occur in the following order:
		/// <list type="number">
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.HostResolved" /> (POP3 server host resolved)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.SocketCreating" /> (MailBee is about to create a socket for connecting to POP3 server)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.SocketConnected" /> (POP3 server accepted connection)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataReceived" /> (greeting from POP3 server)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.DataReceived" /> (greeting from POP3 server)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.Connected" /> (connected to POP3 server)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataSent" /> (send user account name to POP3 server)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.DataSent" /></description> (send user account name to POP3 server)</item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataReceived" /> (POP3 server response to user account name)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.DataReceived" /> (POP3 server response to user account name)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataSent" /> (send user account password to POP3 server)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.DataSent" /> (send user account password to POP3 server)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataReceived" /> (POP3 greeting to authenticated user)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.DataReceived" /> (POP3 greeting to authenticated user)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataSent" /> (send QUIT to logout from POP3 server)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.DataSent" /> (send QUIT to logout from POP3 server)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataReceived" /> (POP3 bye message)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.DataReceived" /> (empty string indicating the connection is closed)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataReceived" /> (empty string indicating the connection is closed)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.DataReceived" /> (POP3 bye message)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.Disconnected" /> (disconnected from POP3 server)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.HostResolved" /> (SMTP server host resolved)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.SocketCreating" /> (MailBee is about to create a socket for connecting to SMTP server)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.SocketConnected" /> (SMTP server accepted connection)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.LowLevelDataReceived" /> (greeting from SMTP server)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.DataReceived" /> (greeting from SMTP server)</description></item>
		/// <item><description><see cref="E:MailBee.SmtpMail.Smtp.Connected" /> (connected to SMTP server)</description></item>
		/// </list>
		/// <para>
		/// Once <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method finishes, all event handlers are removed in the code, thus
		/// <see cref="M:MailBee.SmtpMail.Smtp.Disconnect" /> method does not generate any events.
		/// </para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// Replaces CRLF with \r\n in the end of each sent/received string.
		/// 	// Used to improve readability of the console output.
		/// 	private static string EscapeCrLf(string s)
		/// 	{
		/// 		return s.Replace("\r\n", @"\r\n");
		/// 	}
		///
		/// 	// HostResolved event handler (called twice - for POP3 and SMTP). However,
		/// 	// since server name is the same for both SMTP and POP3 servers, the IP 
		/// 	// address will be the same for both.
		/// 	private static void OnHostResolved(object sender, HostResolvedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("The host name " + e.RemoteHost.HostName +
		/// 			" was resolved into IP address(es).");
		/// 	}
		///
		/// 	// SocketConnected event handler (called twice - for POP3 and SMTP).
		/// 	private static void OnSocketConnected(object sender, SocketConnectedEventArgs e)
		/// 	{
		/// 		string serverType = (e.Protocol == TopLevelProtocolType.Smtp) ? "SMTP" : "POP3";
		/// 		Console.WriteLine("The " + serverType + " server at " +
		/// 			e.RemoteEndPoint.Address.ToString() + " accepted the connection.");
		/// 	}
		///
		/// 	// LowLevelDataSent event handler.
		/// 	private static void OnLowLevelDataSent(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		// Since SSL connection is not used, OnDataReceived and OnLowLevelDataReceived 
		/// 		// routines will produce the same output. This sample handles both events just 
		/// 		// to demonstrate that LowLevelDataSent event is raised before the 
		/// 		// corresponding DataSent event.
		/// 		// But in SSL case, DataSent and LowLevelDataSent event data would be 
		/// 		// completely different, and some LowLevelDataSent events (such as ones 
		/// 		// occurred during the SSL handshake) would not be followed by DataSent 
		/// 		// events at all, because the data sent or received during the SSL handshake 
		/// 		// does not relate to SMTP protocol and cannot be decoded into textual form.
		/// 		Console.WriteLine("Low level data sent: [" +
		/// 			EscapeCrLf(System.Text.Encoding.Default.GetString(e.Data)) + "]");
		/// 	}
		///
		/// 	// DataSent event handler.
		/// 	private static void OnDataSent(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Data sent: [" +
		/// 			EscapeCrLf(System.Text.Encoding.Default.GetString(e.Data)) + "]");
		/// 	}
		///
		/// 	// LowLevelDataReceived event handler.
		/// 	private static void OnLowLevelDataReceived(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		// All considerations for LowLevelDataSent event (see above).
		/// 		// also apply to LowLevelDataReceived event.
		/// 		Console.WriteLine("Low level data received: [" +
		/// 			EscapeCrLf(System.Text.Encoding.Default.GetString(e.Data)) + "]");
		/// 	}
		///
		/// 	// DataReceived event handler.
		/// 	private static void OnDataReceived(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Data received: [" +
		/// 			EscapeCrLf(System.Text.Encoding.Default.GetString(e.Data)) + "]");
		/// 	}
		///
		/// 	// Connected event handler (called twice - for POP3 and SMTP).
		/// 	private static void OnConnected(object sender, ConnectedEventArgs e)
		/// 	{
		/// 		string serverType = (e.Protocol == TopLevelProtocolType.Smtp) ? "SMTP" : "POP3";
		/// 		Console.WriteLine("Successfully connected to the " + serverType + " server.");
		/// 	}
		///
		/// 	// Disconnected event handler (called once - for POP3).
		/// 	private static void OnDisconnected(object sender, DisconnectedEventArgs e)
		/// 	{
		/// 		string serverType = (e.Protocol == TopLevelProtocolType.Smtp) ? "SMTP" : "POP3";
		/// 		Console.WriteLine("Successfully disconnected from the " + serverType + " server.");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Specify SMTP server and enable POP-before-SMTP authentication.
		/// 		SmtpServer server = new SmtpServer("mail.company.com");
		/// 		server.AuthPopBeforeSmtp = true;
		/// 		server.AccountName = "jdoe@company.com"; // or jdoe (depends on mail server).
		/// 		server.Password = "secret";
		/// 		mailer.SmtpServers.Add(server);
		///
		/// 		// Subscribe to the events.
		/// 		mailer.HostResolved += new HostResolvedEventHandler(OnHostResolved);
		/// 		mailer.SocketConnected += new SocketConnectedEventHandler(OnSocketConnected);
		/// 		mailer.LowLevelDataReceived += new DataTransferEventHandler(OnLowLevelDataReceived);
		/// 		mailer.DataReceived += new DataTransferEventHandler(OnDataReceived);
		/// 		mailer.LowLevelDataSent += new DataTransferEventHandler(OnLowLevelDataSent);
		/// 		mailer.DataSent += new DataTransferEventHandler(OnDataSent);
		/// 		mailer.Connected += new ConnectedEventHandler(OnConnected);
		/// 		mailer.Disconnected += new DisconnectedEventHandler(OnDisconnected);
		///
		/// 		// Connect to the server and make the events get raised.
		/// 		// Actually, it will connect to POP3 server first, authenticate, disconnect,
		/// 		// and immediately connect to SMTP server.
		/// 		mailer.Connect();
		///
		/// 		// Unsubscribe from the events.
		/// 		mailer.HostResolved -= new HostResolvedEventHandler(OnHostResolved);
		/// 		mailer.SocketConnected -= new SocketConnectedEventHandler(OnSocketConnected);
		/// 		mailer.LowLevelDataReceived -= new DataTransferEventHandler(OnLowLevelDataReceived);
		/// 		mailer.DataReceived -= new DataTransferEventHandler(OnDataReceived);
		/// 		mailer.LowLevelDataSent -= new DataTransferEventHandler(OnLowLevelDataSent);
		/// 		mailer.DataSent -= new DataTransferEventHandler(OnDataSent);
		/// 		mailer.Connected -= new ConnectedEventHandler(OnConnected);
		/// 		mailer.Disconnected -= new DisconnectedEventHandler(OnDisconnected);
		///
		/// 		mailer.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		///             		Private Shared Function EscapeCrLf(ByVal s As String)
		/// 		Return s.Replace(vbCrLf, "\r\n")
		///             		End Function
		///
		///             		' HostResolved event handler (called twice - for POP3 and SMTP). However,
		///             		' since server name is the same for both SMTP and POP3 servers, the IP 
		///             		' address will be the same for both.
		///             		Private Shared Sub OnHostResolved(ByVal sender As Object, ByVal e As HostResolvedEventArgs)
		/// 		Console.WriteLine("The host name " &amp; e.RemoteHost.HostName &amp; _
		/// 			" was resolved into IP address(es).")
		///             		End Sub
		///
		///             		' SocketConnected event handler (called twice - for POP3 and SMTP).
		///             		Private Shared Sub OnSocketConnected(ByVal sender As Object, ByVal e As SocketConnectedEventArgs)
		/// 		Dim serverType As String
		/// 		If e.Protocol = TopLevelProtocolType.Smtp Then
		/// 			serverType = "SMTP"
		/// 		Else
		/// 			serverType = "POP3"
		/// 		End If
		/// 		Console.WriteLine("The " &amp; serverType &amp; " server at " &amp; _
		/// 			e.RemoteEndPoint.Address.ToString() &amp; " accepted the connection.")
		///             		End Sub
		///
		///             		' LowLevelDataSent event handler.
		///             		Private Shared Sub OnLowLevelDataSent(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		' Since SSL connection is not used, OnDataReceived and OnLowLevelDataReceived 
		/// 		' routines will produce the same output. This sample handles both events just 
		/// 		' to demonstrate that LowLevelDataSent event is raised before the 
		/// 		' corresponding DataSent event.
		/// 		' But in SSL case, DataSent and LowLevelDataSent event data would be 
		/// 		' completely different, and some LowLevelDataSent events (such as ones 
		/// 		' occurred during the SSL handshake) would not be followed by DataSent 
		/// 		' events at all, because the data sent or received during the SSL handshake 
		/// 		' does not relate to SMTP protocol and cannot be decoded into textual form.
		/// 		Console.WriteLine("Low level data sent: [" &amp; _
		/// 			EscapeCrLf(System.Text.Encoding.Default.GetString(e.Data)) &amp; "]")
		///             		End Sub
		///
		///             		' DataSent event handler.
		///             		Private Shared Sub OnDataSent(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		Console.WriteLine("Data sent: [" &amp; _
		/// 			EscapeCrLf(System.Text.Encoding.Default.GetString(e.Data)) &amp; "]")
		///             		End Sub
		///
		///             		' LowLevelDataReceived event handler.
		///             		Private Shared Sub OnLowLevelDataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		' All considerations for LowLevelDataSent event (see above).
		/// 		' also apply to LowLevelDataReceived event.
		/// 		Console.WriteLine("Low level data received: [" &amp; _
		/// 			EscapeCrLf(System.Text.Encoding.Default.GetString(e.Data)) &amp; "]")
		///             		End Sub
		///
		///             		' DataReceived event handler.
		///             		Private Shared Sub OnDataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		Console.WriteLine("Data received: [" &amp; _
		/// 			EscapeCrLf(System.Text.Encoding.Default.GetString(e.Data)) &amp; "]")
		///             		End Sub
		///
		///             		' Connected event handler (called twice - for POP3 and SMTP).
		///             		Private Shared Sub OnConnected(ByVal sender As Object, ByVal e As ConnectedEventArgs)
		/// 		Dim serverType As String
		/// 		If e.Protocol = TopLevelProtocolType.Smtp Then
		/// 			servertype = "SMTP"
		/// 		Else
		/// 			servertype = "POP3"
		/// 		End If
		/// 		Console.WriteLine("Successfully connected to the " &amp; servertype &amp; " server.")
		///             		End Sub
		///
		///             		' Disconnected event handler (called once - for POP3).
		///             		Private Shared Sub OnDisconnected(ByVal sender As Object, ByVal e As DisconnectedEventArgs)
		/// 		Dim serverType As String
		/// 		If e.Protocol = TopLevelProtocolType.Smtp Then
		/// 			servertype = "SMTP"
		/// 		Else
		/// 			servertype = "POP3"
		/// 		End If
		/// 			Console.WriteLine("Successfully disconnected from the " &amp; servertype &amp; " server.")
		///             		End Sub
		///
		///             		' The actual code.
		///             		Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		/// 		Dim server As New SmtpServer("mail.company.com")
		///
		/// 		' Specify SMTP server and enable POP-before-SMTP authentication.
		/// 		server.AuthPopBeforeSmtp = True
		/// 		server.AccountName = "jdoe@company.com" ' or jdoe (depends on mail server)
		/// 		server.Password = "secret"
		/// 		mailer.SmtpServers.Add(server)
		///
		/// 		' Subscribe to the events.
		/// 		AddHandler mailer.HostResolved, AddressOf OnHostResolved
		/// 		AddHandler mailer.SocketConnected, AddressOf OnSocketConnected
		/// 		AddHandler mailer.LowLevelDataReceived, AddressOf OnLowLevelDataReceived
		/// 		AddHandler mailer.DataReceived, AddressOf OnDataReceived
		/// 		AddHandler mailer.LowLevelDataSent, AddressOf OnLowLevelDataSent
		/// 		AddHandler mailer.DataSent, AddressOf OnDataSent
		/// 		AddHandler mailer.Connected, AddressOf OnConnected
		/// 		AddHandler mailer.Disconnected, AddressOf OnDisconnected
		///
		/// 		' Connect to the server and make the events get raised.
		/// 		' Actually, it will connect to POP3 server first, authenticate, disconnect,
		/// 		' and immediately connect to SMTP server.
		/// 		mailer.Connect()
		///
		/// 		' Unsubscribe from the events.
		/// 		RemoveHandler mailer.HostResolved, AddressOf OnHostResolved
		/// 		RemoveHandler mailer.SocketConnected, AddressOf OnSocketConnected
		/// 		RemoveHandler mailer.LowLevelDataReceived, AddressOf OnLowLevelDataReceived
		/// 		RemoveHandler mailer.DataReceived, AddressOf OnDataReceived
		/// 		RemoveHandler mailer.LowLevelDataSent, AddressOf OnLowLevelDataSent
		/// 		RemoveHandler mailer.DataSent, AddressOf OnDataSent
		/// 		RemoveHandler mailer.Connected, AddressOf OnConnected
		/// 		RemoveHandler mailer.Disconnected, AddressOf OnDisconnected
		///
		/// 		mailer.Disconnect()
		///             		End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000B3E RID: 2878 RVA: 0x00030790 File Offset: 0x0002F790
		// (remove) Token: 0x06000B3F RID: 2879 RVA: 0x000307C8 File Offset: 0x0002F7C8
		public event SocketConnectedEventHandler SocketConnected
		{
			[CompilerGenerated]
			add
			{
				SocketConnectedEventHandler socketConnectedEventHandler = this.k;
				SocketConnectedEventHandler socketConnectedEventHandler2;
				do
				{
					socketConnectedEventHandler2 = socketConnectedEventHandler;
					SocketConnectedEventHandler socketConnectedEventHandler3 = (SocketConnectedEventHandler)Delegate.Combine(socketConnectedEventHandler2, value);
					socketConnectedEventHandler = Interlocked.CompareExchange<SocketConnectedEventHandler>(ref this.k, socketConnectedEventHandler3, socketConnectedEventHandler2);
				}
				while (socketConnectedEventHandler != socketConnectedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SocketConnectedEventHandler socketConnectedEventHandler = this.k;
				SocketConnectedEventHandler socketConnectedEventHandler2;
				do
				{
					socketConnectedEventHandler2 = socketConnectedEventHandler;
					SocketConnectedEventHandler socketConnectedEventHandler3 = (SocketConnectedEventHandler)Delegate.Remove(socketConnectedEventHandler2, value);
					socketConnectedEventHandler = Interlocked.CompareExchange<SocketConnectedEventHandler>(ref this.k, socketConnectedEventHandler3, socketConnectedEventHandler2);
				}
				while (socketConnectedEventHandler != socketConnectedEventHandler2);
			}
		}

		/// <summary>
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.SocketConnected" />
		/// Occurs when the connection with the server is successfully established.
		/// </summary>
		/// <remarks>This event indicates successful completion of the connection procedure, while
		/// <see cref="E:MailBee.SmtpMail.Smtp.SocketConnected" /> event (occurs before <see cref="E:MailBee.SmtpMail.Smtp.Connected" />) indicates
		/// the connection request from MailBee was accepted by the server, and the SMTP
		/// connection procedure will now begin.
		/// <para>If POP-before-SMTP authentication is used and MailBee successfully connects to the POP3
		/// server, this event is raised as well. The developer can examine
		/// <see cref="P:MailBee.ConnectedEventArgs.Protocol" /> property value to determine whether the connection
		/// was made to POP3 or SMTP server.</para>
		/// </remarks>
		/// <example>This sample uses <see cref="E:MailBee.SmtpMail.Smtp.Connected" /> event to report
		/// the successful connection status into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// Connected event handler.
		/// 	private static void OnConnected(object sender, ConnectedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Successfully connected to the server.");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		/// 		mailer.SmtpServers.Add("smtp.domain.com");
		///
		/// 		// Subscribe to the Connected event.
		/// 		mailer.Connected += new ConnectedEventHandler(OnConnected);
		///
		/// 		mailer.Connect();
		/// 		mailer.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Connected event handler.
		/// 	Private Shared Sub OnConnected(ByVal sender As Object, ByVal e As ConnectedEventArgs)
		/// 		Console.WriteLine("Successfully connected to the server.")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		mailer.SmtpServers.Add("smtp.domain.com")
		///
		/// 		' Subscribe to the Connected event.
		/// 		AddHandler mailer.Connected, AddressOf OnConnected
		///
		/// 		mailer.Connect()
		/// 		mailer.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000B40 RID: 2880 RVA: 0x00030800 File Offset: 0x0002F800
		// (remove) Token: 0x06000B41 RID: 2881 RVA: 0x00030838 File Offset: 0x0002F838
		public event ConnectedEventHandler Connected
		{
			[CompilerGenerated]
			add
			{
				ConnectedEventHandler connectedEventHandler = this.l;
				ConnectedEventHandler connectedEventHandler2;
				do
				{
					connectedEventHandler2 = connectedEventHandler;
					ConnectedEventHandler connectedEventHandler3 = (ConnectedEventHandler)Delegate.Combine(connectedEventHandler2, value);
					connectedEventHandler = Interlocked.CompareExchange<ConnectedEventHandler>(ref this.l, connectedEventHandler3, connectedEventHandler2);
				}
				while (connectedEventHandler != connectedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				ConnectedEventHandler connectedEventHandler = this.l;
				ConnectedEventHandler connectedEventHandler2;
				do
				{
					connectedEventHandler2 = connectedEventHandler;
					ConnectedEventHandler connectedEventHandler3 = (ConnectedEventHandler)Delegate.Remove(connectedEventHandler2, value);
					connectedEventHandler = Interlocked.CompareExchange<ConnectedEventHandler>(ref this.l, connectedEventHandler3, connectedEventHandler2);
				}
				while (connectedEventHandler != connectedEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the connection with the server gets closed.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.Disconnect" />
		/// </summary>
		/// <remarks>
		/// <para>This event is raised in all the cases when the connection gets closed, including
		/// normal shutdown and failures.</para>
		/// <para>If POP-before-SMTP authentication is used and MailBee successfully disconnects from the POP3
		/// server, this event is raised as well. The developer can examine
		/// <see cref="P:MailBee.DisconnectedEventArgs.Protocol" /> property value to determine whether POP3
		/// or SMTP connection was closed.</para>
		/// <note>If <see cref="M:MailBee.SmtpMail.Smtp.Abort" /> method is called, the connection is immediately
		/// closed, but no events (including <see cref="E:MailBee.SmtpMail.Smtp.Disconnected" />) are raised any longer.</note>
		/// </remarks>
		/// <example>This sample demonstrates that <see cref="E:MailBee.SmtpMail.Smtp.Disconnected" /> event raises even
		/// on failures (when <see cref="T:MailBee.MailBeeException" /> is thrown). The sample connects to the
		/// SMTP server and then sends invalid data to the server. The server does not
		/// respond and the network operation times out.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// Disconnected event handler.
		/// 	private static void OnDisconnected(object sender, DisconnectedEventArgs e)
		/// 	{
		/// 		if (e.IsNormalShutdown)
		/// 		{
		/// 			// QUIT command was sent to SMTP server.
		/// 			Console.WriteLine("Normally disconnected from the server.");
		/// 		}
		/// 		else
		/// 		{
		/// 			// Rough disconnect (due to failure).
		/// 			Console.WriteLine("The connection was terminated.");
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Specify SMTP server name and timeout value.
		/// 		SmtpServer server = new SmtpServer("smtp.company.com");
		///
		/// 		// We do not want to wait for MailBeeException too long.
		/// 		// Set 5 seconds as timeout value.
		/// 		// We cannot set it too small because otherwise even Connect() method 
		/// 		// would not have a time to connect to the server. Unlike POP3, it's 
		/// 		// not possible change timeout setting after the connection has already 
		/// 		// been established.
		/// 		server.Timeout = 5000;
		///
		/// 		mailer.SmtpServers.Add(server);
		///
		/// 		// Subscribe to Disconnected event.
		/// 		mailer.Disconnected += new DisconnectedEventHandler(OnDisconnected);
		///
		/// 		// Connect to the server first.
		/// 		mailer.Connect();
		///
		/// 		// Simulate connection error by sending a request to which the SMTP 
		/// 		// server will never respond (due to a lack of "\r\n" in the request data) so 
		/// 		// that timeout will occur.
		/// 		// This will cause MailBee to terminate the connection and raise 
		/// 		// Disconnected event, and then throw MailBeeException (exceptions are 
		/// 		// enabled by default).
		/// 		mailer.ExecuteCustomCommand("NONSENSE");
		///
		/// 		// This line will probably never execute (unless the server 
		/// 		// suddenly responds to NONSENSE sequence of bytes) 
		/// 		mailer.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Connected event handler.
		/// 	Private Shared Sub OnDisconnected(ByVal sender As Object, ByVal e As DisconnectedEventArgs)
		/// 		If e.IsNormalShutdown Then
		/// 			' QUIT command was sent to SMTP server.
		/// 			Console.WriteLine("Normally disconnected from the server.")
		/// 		Else
		/// 			' Rough disconnect (due to failure).
		/// 			Console.WriteLine("The connection was terminated.")
		/// 		End If
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Specify SMTP server name and timeout value.
		/// 		Dim server As New SmtpServer("smtp.company.com")
		///
		/// 		' We do not want to wait for MailBeeException too long.
		/// 		' Set 5 seconds as timeout value.
		/// 		' We cannot set it too small because otherwise even Connect() method 
		/// 		' would not have a time to connect to the server. Unlike POP3, it's 
		/// 		' not possible change timeout setting after the connection has already 
		/// 		' been established.
		/// 		server.Timeout = 5000
		///
		/// 		mailer.SmtpServers.Add(server)
		///
		/// 		' Subscribe to the Disconnected event.
		/// 		AddHandler mailer.Disconnected, AddressOf OnDisconnected
		///
		/// 		' Connect to the server first.
		/// 		mailer.Connect()
		///
		/// 		' Simulate connection error by sending a request to which the SMTP 
		/// 		' server will never respond (due to a lack of "\r\n" in the request data) so 
		/// 		' that timeout will occur.
		/// 		' This will cause MailBee to terminate the connection and raise 
		/// 		' Disconnected event, and then throw MailBeeException (exceptions are 
		/// 		' enabled by default).
		/// 		mailer.ExecuteCustomCommand("NONSENSE")
		///
		/// 		' This line will probably never execute (unless the server 
		/// 		' suddenly responds to NONSENSE sequence of bytes) 
		/// 		mailer.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000B42 RID: 2882 RVA: 0x00030870 File Offset: 0x0002F870
		// (remove) Token: 0x06000B43 RID: 2883 RVA: 0x000308A8 File Offset: 0x0002F8A8
		public event DisconnectedEventHandler Disconnected
		{
			[CompilerGenerated]
			add
			{
				DisconnectedEventHandler disconnectedEventHandler = this.m;
				DisconnectedEventHandler disconnectedEventHandler2;
				do
				{
					disconnectedEventHandler2 = disconnectedEventHandler;
					DisconnectedEventHandler disconnectedEventHandler3 = (DisconnectedEventHandler)Delegate.Combine(disconnectedEventHandler2, value);
					disconnectedEventHandler = Interlocked.CompareExchange<DisconnectedEventHandler>(ref this.m, disconnectedEventHandler3, disconnectedEventHandler2);
				}
				while (disconnectedEventHandler != disconnectedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				DisconnectedEventHandler disconnectedEventHandler = this.m;
				DisconnectedEventHandler disconnectedEventHandler2;
				do
				{
					disconnectedEventHandler2 = disconnectedEventHandler;
					DisconnectedEventHandler disconnectedEventHandler3 = (DisconnectedEventHandler)Delegate.Remove(disconnectedEventHandler2, value);
					disconnectedEventHandler = Interlocked.CompareExchange<DisconnectedEventHandler>(ref this.m, disconnectedEventHandler3, disconnectedEventHandler2);
				}
				while (disconnectedEventHandler != disconnectedEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the connection with the server becomes secure.
		/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.SslMode" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.StartTls" />
		/// </summary>
		/// <remarks>This event is raised when TLS/SSL negotiation completes and TLS session successfully
		/// starts. Usually, this happens as a result of successful completion of <see cref="M:MailBee.SmtpMail.Smtp.StartTls" />
		/// method or if automatic TLS/SSL negotiation was requested via setting <see cref="P:MailBee.SmtpMail.SmtpServer.SslMode" /> property
		/// of the active <see cref="T:MailBee.SmtpMail.SmtpServer" /> object to non-<see cref="F:MailBee.Security.SslStartupMode.Manual" /> value.
		/// </remarks>
		/// <example>This console sample demonstrates that <see cref="E:MailBee.SmtpMail.Smtp.TlsStarted" /> event is raised during executing <see cref="M:MailBee.SmtpMail.Smtp.Hello" /> method
		/// when <see cref="P:MailBee.SmtpMail.SmtpServer.SslMode" /> property of the active <see cref="T:MailBee.SmtpMail.SmtpServer" /> object is set to
		/// <see cref="F:MailBee.Security.SslStartupMode.UseStartTls" /> value.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Security;
		///
		/// class Sample
		/// {
		/// 	// TlsStarted event handler.
		/// 	private static void OnTlsStarted(object sender, TlsStartedEventArgs e)
		/// 	{
		/// 		// This will happen during Hello method execution.
		/// 		Console.WriteLine("TLS/SSL session started.");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Subscribe to TlsStarted event.
		/// 		mailer.TlsStarted += new TlsStartedEventHandler(OnTlsStarted);
		///
		/// 		// Notify MailBee it should start TLS/SSL session when appropriate.
		/// 		// The connection is made to the regular port so that STLS command
		/// 		// will be used to start TLS/SSL session.
		/// 		SmtpServer server = new SmtpServer("smtp.company.com");
		/// 		server.SslMode = SslStartupMode.UseStartTls;
		/// 		mailer.SmtpServers.Add(server);
		///
		/// 		mailer.Connect();
		///
		/// 		Console.WriteLine("Connected to the server. Will send greeting now...");
		///
		/// 		// TLS/SSL negotiation will take place here. Thus, any subseqeunt commands
		/// 		// such as sending user credentials or mail message submission will take
		/// 		// place under secure TLS/SSL layer.
		/// 		// Note: EHLO command will be sent twice: first, before TLS/SSL negotiation;
		/// 		// second, after. This is because capability list presented by EHLO response
		/// 		// can change after TLS negotiation.
		/// 		mailer.Hello();
		///
		/// 		Console.WriteLine("Hello completed successfully.");
		///
		/// 		// Can send mail, perform login or whatever here.
		///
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
		/// Public Class Sample
		/// 	' TlsStarted event handler.
		/// 	Private Shared Sub OnTlsStarted(ByVal sender As Object, ByVal e As TlsStartedEventArgs)
		/// 		' This will happen during Hello method execution.
		/// 		Console.WriteLine("TLS/SSL session started.")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Subscribe to TlsStarted event.
		/// 		AddHandler mailer.TlsStarted, AddressOf OnTlsStarted
		///
		/// 		' Notify MailBee it should start TLS/SSL session when appropriate.
		/// 		' The connection is made to the regular port so that STLS command
		/// 		' will be used to start TLS/SSL session.
		/// 		Dim server As SmtpServer = New SmtpServer("smtp.company.com")
		/// 		server.SslMode = SslStartupMode.UseStartTls
		/// 		mailer.SmtpServers.Add(server)
		///
		/// 		mailer.Connect()
		///
		/// 		Console.WriteLine("Connected to the server. Will send greeting now...")
		///
		/// 		' TLS/SSL negotiation will take place here. Thus, any subseqeunt commands
		/// 		' such as sending user credentials or mail message submission will take
		/// 		' place under secure TLS/SSL layer.
		/// 		' Note: EHLO command will be sent twice: first, before TLS/SSL negotiation;
		/// 		' second, after. This is because capability list presented by EHLO response
		/// 		' can change after TLS negotiation.
		/// 		mailer.Hello()
		///
		/// 		Console.WriteLine("Hello completed successfully.")
		///
		/// 		' Can send mail, perform login or whatever here.
		///
		/// 		mailer.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000B44 RID: 2884 RVA: 0x000308E0 File Offset: 0x0002F8E0
		// (remove) Token: 0x06000B45 RID: 2885 RVA: 0x00030918 File Offset: 0x0002F918
		public event TlsStartedEventHandler TlsStarted
		{
			[CompilerGenerated]
			add
			{
				TlsStartedEventHandler tlsStartedEventHandler = this.n;
				TlsStartedEventHandler tlsStartedEventHandler2;
				do
				{
					tlsStartedEventHandler2 = tlsStartedEventHandler;
					TlsStartedEventHandler tlsStartedEventHandler3 = (TlsStartedEventHandler)Delegate.Combine(tlsStartedEventHandler2, value);
					tlsStartedEventHandler = Interlocked.CompareExchange<TlsStartedEventHandler>(ref this.n, tlsStartedEventHandler3, tlsStartedEventHandler2);
				}
				while (tlsStartedEventHandler != tlsStartedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				TlsStartedEventHandler tlsStartedEventHandler = this.n;
				TlsStartedEventHandler tlsStartedEventHandler2;
				do
				{
					tlsStartedEventHandler2 = tlsStartedEventHandler;
					TlsStartedEventHandler tlsStartedEventHandler3 = (TlsStartedEventHandler)Delegate.Remove(tlsStartedEventHandler2, value);
					tlsStartedEventHandler = Interlocked.CompareExchange<TlsStartedEventHandler>(ref this.n, tlsStartedEventHandler3, tlsStartedEventHandler2);
				}
				while (tlsStartedEventHandler != tlsStartedEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the component successfully authenticates the user on the SMTP server and logs
		/// in the user account.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.Login" />
		/// </summary>
		/// <remarks>This event is raised only as a result of ESMTP authentication (performed by
		/// <see cref="M:MailBee.SmtpMail.Smtp.Login" /> method). Successful completion of POP-before-SMTP authentication
		/// does not cause this event to be raised.</remarks>
		/// <example>This sample connects to the SMTP server, and then authenticates the user on the server.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// LoggedIn event handler.
		/// 	private static void OnLoggedIn(object sender, LoggedInEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Successfully authenticated on the SMTP server");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Specify SMTP server and enable ESMTP authentication.
		/// 		// Note, depending on your SMTP server settings, either jdoe or jdoe@domain.com 
		/// 		// should be used as user account name.
		/// 		mailer.SmtpServers.Add("smtp.domain.com", "jdoe@domain.com", "secret");
		///
		/// 		// Subscribe to the LoggedIn event.
		/// 		mailer.LoggedIn += new LoggedInEventHandler(OnLoggedIn);
		///
		/// 		mailer.Connect();
		/// 		mailer.Hello();
		/// 		mailer.Login();
		/// 		mailer.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Connected event handler.
		/// 	Private Shared Sub OnLoggedIn(ByVal sender As Object, ByVal e As LoggedInEventArgs)
		/// 		Console.WriteLine("Successfully authenticated on the SMTP server")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Specify SMTP server and enable ESMTP authentication.
		/// 		' Note, depending on your SMTP server settings, either jdoe or jdoe@domain.com 
		/// 		' should be used as user account name.
		/// 		mailer.SmtpServers.Add("smtp.domain.com", "jdoe@domain.com", "secret")
		///
		/// 		' Subscribe to the LoggedIn event.
		/// 		AddHandler mailer.LoggedIn, AddressOf OnLoggedIn
		///
		/// 		mailer.Connect()
		/// 		mailer.Hello()
		/// 		mailer.Login()
		/// 		mailer.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000B46 RID: 2886 RVA: 0x00030950 File Offset: 0x0002F950
		// (remove) Token: 0x06000B47 RID: 2887 RVA: 0x00030988 File Offset: 0x0002F988
		public event LoggedInEventHandler LoggedIn
		{
			[CompilerGenerated]
			add
			{
				LoggedInEventHandler loggedInEventHandler = this.o;
				LoggedInEventHandler loggedInEventHandler2;
				do
				{
					loggedInEventHandler2 = loggedInEventHandler;
					LoggedInEventHandler loggedInEventHandler3 = (LoggedInEventHandler)Delegate.Combine(loggedInEventHandler2, value);
					loggedInEventHandler = Interlocked.CompareExchange<LoggedInEventHandler>(ref this.o, loggedInEventHandler3, loggedInEventHandler2);
				}
				while (loggedInEventHandler != loggedInEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				LoggedInEventHandler loggedInEventHandler = this.o;
				LoggedInEventHandler loggedInEventHandler2;
				do
				{
					loggedInEventHandler2 = loggedInEventHandler;
					LoggedInEventHandler loggedInEventHandler3 = (LoggedInEventHandler)Delegate.Remove(loggedInEventHandler2, value);
					loggedInEventHandler = Interlocked.CompareExchange<LoggedInEventHandler>(ref this.o, loggedInEventHandler3, loggedInEventHandler2);
				}
				while (loggedInEventHandler != loggedInEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the message is about to be sent.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The developer can typically use this event for the following purposes:
		/// <list type="bullet">
		/// <item><description>Control whether particular messages should be skipped (not sent).
		/// This can be useful when performing mail merge tasks. To make the message be skipped,
		/// set <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.SendIt" /> to false.</description></item>
		/// <item><description>Fine-tune messages before they get sent.
		/// This is also useful in mail merge tasks if the developer wants to perform some actions
		/// on the messages which had already been merged. You can change properties of the mail message itself
		/// (returned by <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MailMessage" /> property), change
		/// <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.ActualSenderEmail" /> or
		/// <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.ActualRecipients" />.</description></item>
		/// <item><description>Change Delivery Status Notification (DSN) settings of the message.
		/// It's easier to specify a template for DSN Tracking-ID via setting <c>mailer.DeliveryNotification.TrackingID</c> value
		/// (where <c>mailer</c> is <see cref="T:MailBee.SmtpMail.Smtp" /> instance) prior to calling <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> or <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" />.
		/// However, other DSN values (<see cref="P:MailBee.SmtpMail.DeliveryNotificationOptions.NotifyCondition" /> and <see cref="P:MailBee.SmtpMail.DeliveryNotificationOptions.ReturnPortion" />)
		/// can be set for every e-mail separately only in <see cref="E:MailBee.SmtpMail.Smtp.SendingMessage" /> event handler.
		/// This is because other DSN values are not strings and search-and-replace is not possible for them. However, most applications use the same
		/// <see cref="P:MailBee.SmtpMail.DeliveryNotificationOptions.NotifyCondition" /> and <see cref="P:MailBee.SmtpMail.DeliveryNotificationOptions.ReturnPortion" /> values for all
		/// e-mail messages within a mail merge job.</description></item>
		/// </list>
		/// </para>
		/// <note>If you changed the message sender or recipients via modification of
		/// the e-mail message itself (<see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MailMessage" /> property),
		/// you should also update <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.ActualSenderEmail" /> or
		/// <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.ActualRecipients" /> as well (for instance,
		/// set them to a null reference (<b>Nothing</b> in Visual Basic) to tell MailBee to grab these values from
		/// <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MailMessage" /> property.
		/// Alternatively, if you only changed <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.ActualSenderEmail" /> or
		/// <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.ActualRecipients" />, the corresponding message headers
		/// won't be changed (the message will be sent from or to addresses different from those specified in the message
		/// headers).
		/// </note>
		/// </remarks>
		/// <example>The example is available at <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> topic.</example>
		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06000B48 RID: 2888 RVA: 0x000309C0 File Offset: 0x0002F9C0
		// (remove) Token: 0x06000B49 RID: 2889 RVA: 0x000309F8 File Offset: 0x0002F9F8
		public event SmtpSendingMessageEventHandler SendingMessage
		{
			[CompilerGenerated]
			add
			{
				SmtpSendingMessageEventHandler smtpSendingMessageEventHandler = this.p;
				SmtpSendingMessageEventHandler smtpSendingMessageEventHandler2;
				do
				{
					smtpSendingMessageEventHandler2 = smtpSendingMessageEventHandler;
					SmtpSendingMessageEventHandler smtpSendingMessageEventHandler3 = (SmtpSendingMessageEventHandler)Delegate.Combine(smtpSendingMessageEventHandler2, value);
					smtpSendingMessageEventHandler = Interlocked.CompareExchange<SmtpSendingMessageEventHandler>(ref this.p, smtpSendingMessageEventHandler3, smtpSendingMessageEventHandler2);
				}
				while (smtpSendingMessageEventHandler != smtpSendingMessageEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SmtpSendingMessageEventHandler smtpSendingMessageEventHandler = this.p;
				SmtpSendingMessageEventHandler smtpSendingMessageEventHandler2;
				do
				{
					smtpSendingMessageEventHandler2 = smtpSendingMessageEventHandler;
					SmtpSendingMessageEventHandler smtpSendingMessageEventHandler3 = (SmtpSendingMessageEventHandler)Delegate.Remove(smtpSendingMessageEventHandler2, value);
					smtpSendingMessageEventHandler = Interlocked.CompareExchange<SmtpSendingMessageEventHandler>(ref this.p, smtpSendingMessageEventHandler3, smtpSendingMessageEventHandler2);
				}
				while (smtpSendingMessageEventHandler != smtpSendingMessageEventHandler2);
			}
		}

		/// <summary>
		/// Occurs after the sender of the mail message was successfully submitted to the SMTP server.
		/// </summary>
		/// <remarks>If the message is being sent to multiple SMTP servers (such as to SMTP MX servers in direct mode),
		/// this event will be raised multiple times (once per each individual SMTP connection).</remarks>
		/// <example>This sample sends a message in direct send mode to 3 recipients on 2 domains.
		/// <see cref="E:MailBee.SmtpMail.Smtp.MessageSenderSubmitted" /> event is raised 2 times (for each domain).
		/// <note>In some cases, it may be raised more than 2 times. If certain domain has more than one
		/// SMTP MX server assigned, and sending to high-priority MX server failed after the message
		/// sender has already been submitted, then backup MX servers are tried (so that the message sender
		/// is submitted again, and so does <see cref="E:MailBee.SmtpMail.Smtp.MessageSenderSubmitted" /> event).</note>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// MessageSenderSubmitted event handler.
		/// 	private static void OnMessageSenderSubmitted(object sender,
		/// 		SmtpMessageSenderSubmittedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("SMTP server accepted " + e.SenderEmail + " address");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Subscribe to the MessageSenderSubmitted event.
		/// 		mailer.MessageSenderSubmitted +=
		/// 			new SmtpMessageSenderSubmittedEventHandler(OnMessageSenderSubmitted);
		///
		/// 		// Send a message to 3 recipients on 2 domains.
		/// 		mailer.To.AsString = "user1@domain1.com, user2@domain1.com, user2@domain2.com";
		/// 		mailer.From.Email = "sender@domain.com";
		/// 		mailer.Subject = "Test message";
		/// 		mailer.Send();
		///
		/// 		Console.WriteLine("Message sent to: " + mailer.GetAcceptedRecipients().ToString());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Connected event handler.
		/// 	Private Shared Sub OnMessageSenderSubmitted(ByVal sender As Object, ByVal e As SmtpMessageSenderSubmittedEventArgs)
		/// 		Console.WriteLine("SMTP server accepted " &amp; e.SenderEmail &amp; " address")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Subscribe to the MessageSenderSubmitted event.
		/// 		AddHandler mailer.MessageSenderSubmitted, AddressOf OnMessageSenderSubmitted
		///
		/// 		' Send a message to 3 recipients on 2 domains.
		/// 		mailer.To.AsString = "user1@domain1.com, user2@domain1.com, user2@domain2.com"
		/// 		mailer.From.Email = "sender@domain.com"
		/// 		mailer.Subject = "Test message"
		/// 		mailer.Send()
		///
		/// 		Console.WriteLine("Message sent to: " &amp; mailer.GetAcceptedRecipients().ToString())
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000B4A RID: 2890 RVA: 0x00030A30 File Offset: 0x0002FA30
		// (remove) Token: 0x06000B4B RID: 2891 RVA: 0x00030A68 File Offset: 0x0002FA68
		public event SmtpMessageSenderSubmittedEventHandler MessageSenderSubmitted
		{
			[CompilerGenerated]
			add
			{
				SmtpMessageSenderSubmittedEventHandler smtpMessageSenderSubmittedEventHandler = this.q;
				SmtpMessageSenderSubmittedEventHandler smtpMessageSenderSubmittedEventHandler2;
				do
				{
					smtpMessageSenderSubmittedEventHandler2 = smtpMessageSenderSubmittedEventHandler;
					SmtpMessageSenderSubmittedEventHandler smtpMessageSenderSubmittedEventHandler3 = (SmtpMessageSenderSubmittedEventHandler)Delegate.Combine(smtpMessageSenderSubmittedEventHandler2, value);
					smtpMessageSenderSubmittedEventHandler = Interlocked.CompareExchange<SmtpMessageSenderSubmittedEventHandler>(ref this.q, smtpMessageSenderSubmittedEventHandler3, smtpMessageSenderSubmittedEventHandler2);
				}
				while (smtpMessageSenderSubmittedEventHandler != smtpMessageSenderSubmittedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SmtpMessageSenderSubmittedEventHandler smtpMessageSenderSubmittedEventHandler = this.q;
				SmtpMessageSenderSubmittedEventHandler smtpMessageSenderSubmittedEventHandler2;
				do
				{
					smtpMessageSenderSubmittedEventHandler2 = smtpMessageSenderSubmittedEventHandler;
					SmtpMessageSenderSubmittedEventHandler smtpMessageSenderSubmittedEventHandler3 = (SmtpMessageSenderSubmittedEventHandler)Delegate.Remove(smtpMessageSenderSubmittedEventHandler2, value);
					smtpMessageSenderSubmittedEventHandler = Interlocked.CompareExchange<SmtpMessageSenderSubmittedEventHandler>(ref this.q, smtpMessageSenderSubmittedEventHandler3, smtpMessageSenderSubmittedEventHandler2);
				}
				while (smtpMessageSenderSubmittedEventHandler != smtpMessageSenderSubmittedEventHandler2);
			}
		}

		/// <summary>
		/// Occurs each time the next recipient in the mail message recipients list is
		/// accepted or refused by the SMTP server.
		/// </summary>
		/// <remarks>If the message contains multiple recipients, this event is raised for each recipient.
		/// The developer can use <see cref="P:MailBee.SmtpMail.SmtpMessageRecipientSubmittedEventArgs.Result" />
		/// property to detremine whether the recipient was accepted or refused.
		/// <note>If refused recipients are not allowed (<see cref="P:MailBee.SmtpMail.SmtpServer.AllowRefusedRecipients" /> is <b>false</b>),
		/// the component will cancel the SMTP session after raising <see cref="E:MailBee.SmtpMail.Smtp.MessageRecipientSubmitted" /> event.</note>
		/// </remarks>
		/// <example>This sample sends a message in direct send mode to 3 recipients on 2 domains.
		/// <see cref="E:MailBee.SmtpMail.Smtp.MessageSenderSubmitted" /> event is raised 3 times (for each recipient).
		/// <note>In some cases, it may be raised more than 2 times. If certain domain has more than one
		/// SMTP MX server assigned, and sending to high-priority MX server failed after the message
		/// recipient has already been submitted, then backup MX servers are tried (so that the message recipient
		/// is submitted again, and so does <see cref="E:MailBee.SmtpMail.Smtp.MessageRecipientSubmitted" /> event).</note>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// MessageRecipientSubmitted event handler.
		/// 	private static void OnMessageRecipientSubmitted(object sender,
		/// 		SmtpMessageRecipientSubmittedEventArgs e)
		/// 	{
		/// 		if (e.Result)
		/// 		{
		/// 			Console.WriteLine("SMTP server accepted " + e.RecipientEmail + " address");
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("SMTP server refused " + e.RecipientEmail + " address");
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Subscribe to the MessageRecipientSubmitted event.
		/// 		mailer.MessageRecipientSubmitted +=
		/// 			new SmtpMessageRecipientSubmittedEventHandler(OnMessageRecipientSubmitted);
		///
		/// 		// Send a message to 3 recipients on 2 domains.
		/// 		mailer.To.AsString = "user1@domain1.com, user2@domain1.com, user2@domain2.com";
		/// 		mailer.From.Email = "sender@domain.com";
		/// 		mailer.Subject = "Test message";
		/// 		mailer.Send();
		///
		/// 		Console.WriteLine("Message sent to: " + mailer.GetAcceptedRecipients().ToString());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' Connected event handler.
		/// 	Private Shared Sub OnMessageRecipientSubmitted(ByVal sender As Object, ByVal e As SmtpMessageRecipientSubmittedEventArgs)
		/// 		If e.Result Then
		/// 			Console.WriteLine("SMTP server accepted " &amp; e.RecipientEmail &amp; " address")
		/// 		Else
		/// 			Console.WriteLine("SMTP server refused " &amp; e.RecipientEmail &amp; " address")
		/// 		End If
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Subscribe to the MessageRecipientSubmitted event.
		/// 		AddHandler mailer.MessageRecipientSubmitted, AddressOf OnMessageRecipientSubmitted
		///
		/// 		' Send a message to 3 recipients on 2 domains.
		/// 		mailer.To.AsString = "user1@domain1.com, user2@domain1.com, user2@domain2.com"
		/// 		mailer.From.Email = "sender@domain.com"
		/// 		mailer.Subject = "Test message"
		/// 		mailer.Send()
		///
		/// 		Console.WriteLine("Message sent to: " &amp; mailer.GetAcceptedRecipients().ToString())
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000B4C RID: 2892 RVA: 0x00030AA0 File Offset: 0x0002FAA0
		// (remove) Token: 0x06000B4D RID: 2893 RVA: 0x00030AD8 File Offset: 0x0002FAD8
		public event SmtpMessageRecipientSubmittedEventHandler MessageRecipientSubmitted
		{
			[CompilerGenerated]
			add
			{
				SmtpMessageRecipientSubmittedEventHandler smtpMessageRecipientSubmittedEventHandler = this.r;
				SmtpMessageRecipientSubmittedEventHandler smtpMessageRecipientSubmittedEventHandler2;
				do
				{
					smtpMessageRecipientSubmittedEventHandler2 = smtpMessageRecipientSubmittedEventHandler;
					SmtpMessageRecipientSubmittedEventHandler smtpMessageRecipientSubmittedEventHandler3 = (SmtpMessageRecipientSubmittedEventHandler)Delegate.Combine(smtpMessageRecipientSubmittedEventHandler2, value);
					smtpMessageRecipientSubmittedEventHandler = Interlocked.CompareExchange<SmtpMessageRecipientSubmittedEventHandler>(ref this.r, smtpMessageRecipientSubmittedEventHandler3, smtpMessageRecipientSubmittedEventHandler2);
				}
				while (smtpMessageRecipientSubmittedEventHandler != smtpMessageRecipientSubmittedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SmtpMessageRecipientSubmittedEventHandler smtpMessageRecipientSubmittedEventHandler = this.r;
				SmtpMessageRecipientSubmittedEventHandler smtpMessageRecipientSubmittedEventHandler2;
				do
				{
					smtpMessageRecipientSubmittedEventHandler2 = smtpMessageRecipientSubmittedEventHandler;
					SmtpMessageRecipientSubmittedEventHandler smtpMessageRecipientSubmittedEventHandler3 = (SmtpMessageRecipientSubmittedEventHandler)Delegate.Remove(smtpMessageRecipientSubmittedEventHandler2, value);
					smtpMessageRecipientSubmittedEventHandler = Interlocked.CompareExchange<SmtpMessageRecipientSubmittedEventHandler>(ref this.r, smtpMessageRecipientSubmittedEventHandler3, smtpMessageRecipientSubmittedEventHandler2);
				}
				while (smtpMessageRecipientSubmittedEventHandler != smtpMessageRecipientSubmittedEventHandler2);
			}
		}

		/// <summary>
		/// Occurs on progress of sending message source data to the SMTP server.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.DataSent" />
		/// </summary>
		/// <remarks>
		/// <para>This event is a special case of <see cref="E:MailBee.SmtpMail.Smtp.DataSent" /> event. While
		/// <see cref="E:MailBee.SmtpMail.Smtp.DataSent" /> event occurs when any data is sent,
		/// <see cref="E:MailBee.SmtpMail.Smtp.MessageDataChunkSent" /> event indicates when message data is being sent.
		/// In other words, <see cref="E:MailBee.SmtpMail.Smtp.MessageDataChunkSent" /> event is a filtered version
		/// of more general <see cref="E:MailBee.SmtpMail.Smtp.DataSent" /> event.</para>
		/// <para>When both <see cref="E:MailBee.SmtpMail.Smtp.DataSent" /> and <see cref="E:MailBee.SmtpMail.Smtp.MessageDataChunkSent" />
		/// events are used, <see cref="E:MailBee.SmtpMail.Smtp.DataSent" /> is raised first.</para>
		/// </remarks>
		/// <example>This sample submits a mail message to the SMTP server.
		/// Both <see cref="E:MailBee.SmtpMail.Smtp.DataSent" /> and
		/// <see cref="E:MailBee.SmtpMail.Smtp.MessageDataChunkSent" /> events are handled, and the corresponding
		/// messages are printed into console when each of these events is raised. This sample
		/// demonstrates that <see cref="E:MailBee.SmtpMail.Smtp.DataSent" /> is raised more often than
		/// <see cref="E:MailBee.SmtpMail.Smtp.MessageDataChunkSent" />.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// DataSent event handler.
		/// 	private static void OnDataSent(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		Console.WriteLine(e.Data.Length + " bytes sent");
		/// 	}
		///
		/// 	// MessageDataChunkSent event handler.
		/// 	private static void OnMessageDataChunkSent(object sender,
		/// 		SmtpMessageDataChunkSentEventArgs e)
		/// 	{
		/// 		Console.WriteLine(e.BytesJustSent + " bytes of the message " +
		/// 			e.MailMessage.MessageID + " sent");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Specify SMTP server and enable ESMTP authentication.
		/// 		// Note, depending on your SMTP server settings, either 
		/// 		// "jdoe" or "jdoe@domain.com" should be used as user account name.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret");
		///
		/// 		// Subscribe to events.
		/// 		mailer.DataSent += new DataTransferEventHandler(OnDataSent);
		/// 		mailer.MessageDataChunkSent +=
		/// 			new SmtpMessageDataChunkSentEventHandler(OnMessageDataChunkSent);
		///
		/// 		// Send a message (attach a big file to make the message be sent 
		/// 		// in multiple data chunks).
		/// 		mailer.To.AsString = "recipient1@domain1.com, recipient2@domain2.com";
		/// 		mailer.From.Email = "sender@domain.com";
		/// 		mailer.Subject = "Test message";
		/// 		mailer.BodyPlainText = "The message with attachment";
		/// 		mailer.AddAttachment(@"C:\bigfile.mdb");
		/// 		mailer.Send();
		///
		/// 		Console.WriteLine("Message sent to: " +
		/// 			mailer.GetAcceptedRecipients().ToString());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' DataSent event handler.
		/// 	Private Shared Sub OnDataSent(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		Console.WriteLine(e.Data.Length &amp; " bytes sent")
		/// 	End Sub
		///
		/// 	Private Shared Sub OnMessageDataChunkSent(ByVal sender As Object, _
		/// 		ByVal e As SmtpMessageDataChunkSentEventArgs)
		/// 		Console.WriteLine(e.BytesJustSent &amp; " bytes of the message " &amp; _
		/// 			e.MailMessage.MessageID &amp; " sent")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Specify SMTP server and enable ESMTP authentication.
		/// 		' Note, depending on your SMTP server settings, either 
		/// 		' "jdoe" or "jdoe@domain.com" should be used as user account name.
		/// 		mailer.SmtpServers.Add("mail.domain.com", "jdoe", "secret")
		///
		/// 		' Subscribe to events.
		/// 		AddHandler mailer.DataSent, AddressOf OnDataSent
		/// 		AddHandler mailer.MessageDataChunkSent, AddressOf OnMessageDataChunkSent
		///
		/// 		' Send a message (attach a big file to make the message be sent 
		/// 		' in multiple data chunks).
		/// 		mailer.To.AsString = "recipient1@domain1.com, recipient2@domain2.com"
		/// 		mailer.From.Email = "sender@domain.com"
		/// 		mailer.Subject = "Test message"
		/// 		mailer.BodyPlainText = "The message with attachment"
		/// 		mailer.AddAttachment("C:\bigfile.mdb")
		/// 		mailer.Send()
		///
		/// 		Console.WriteLine("Message sent to: " &amp; _
		/// 			mailer.GetAcceptedRecipients().ToString())
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000B4E RID: 2894 RVA: 0x00030B10 File Offset: 0x0002FB10
		// (remove) Token: 0x06000B4F RID: 2895 RVA: 0x00030B48 File Offset: 0x0002FB48
		public event SmtpMessageDataChunkSentEventHandler MessageDataChunkSent
		{
			[CompilerGenerated]
			add
			{
				SmtpMessageDataChunkSentEventHandler smtpMessageDataChunkSentEventHandler = this.s;
				SmtpMessageDataChunkSentEventHandler smtpMessageDataChunkSentEventHandler2;
				do
				{
					smtpMessageDataChunkSentEventHandler2 = smtpMessageDataChunkSentEventHandler;
					SmtpMessageDataChunkSentEventHandler smtpMessageDataChunkSentEventHandler3 = (SmtpMessageDataChunkSentEventHandler)Delegate.Combine(smtpMessageDataChunkSentEventHandler2, value);
					smtpMessageDataChunkSentEventHandler = Interlocked.CompareExchange<SmtpMessageDataChunkSentEventHandler>(ref this.s, smtpMessageDataChunkSentEventHandler3, smtpMessageDataChunkSentEventHandler2);
				}
				while (smtpMessageDataChunkSentEventHandler != smtpMessageDataChunkSentEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SmtpMessageDataChunkSentEventHandler smtpMessageDataChunkSentEventHandler = this.s;
				SmtpMessageDataChunkSentEventHandler smtpMessageDataChunkSentEventHandler2;
				do
				{
					smtpMessageDataChunkSentEventHandler2 = smtpMessageDataChunkSentEventHandler;
					SmtpMessageDataChunkSentEventHandler smtpMessageDataChunkSentEventHandler3 = (SmtpMessageDataChunkSentEventHandler)Delegate.Remove(smtpMessageDataChunkSentEventHandler2, value);
					smtpMessageDataChunkSentEventHandler = Interlocked.CompareExchange<SmtpMessageDataChunkSentEventHandler>(ref this.s, smtpMessageDataChunkSentEventHandler3, smtpMessageDataChunkSentEventHandler2);
				}
				while (smtpMessageDataChunkSentEventHandler != smtpMessageDataChunkSentEventHandler2);
			}
		}

		/// <summary>
		/// Occurs each time the message is successfully submitted to the SMTP server.
		/// </summary>
		/// <remarks>If the message is sent to multiple SMTP servers (common case in direct
		/// send mode where the message is submitted to SMTP MX server of each recipient domain separately),
		/// this event is raised for each SMTP server the message was successfully submitted to.
		/// </remarks>
		/// <example>This sample sends a message in direct send mode to 3 recipients on 2 domains.
		/// <see cref="E:MailBee.SmtpMail.Smtp.MessageSubmittedToServer" /> event is raised 2 times (for each domain).
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// MessageSubmittedToServer event handler.
		/// 	private static void OnMessageSubmittedToServer(object sender,
		/// 		SmtpMessageSubmittedToServerEventArgs e)
		/// 	{
		/// 		Console.WriteLine(e.AcceptedRecipients.ToString() + " accepted");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Subscribe to the MessageRecipientSubmitted event.
		/// 		mailer.MessageSubmittedToServer +=
		/// 			new SmtpMessageSubmittedToServerEventHandler(OnMessageSubmittedToServer);
		///
		/// 		// Send a message to 3 recipients on 2 domains.
		/// 		mailer.To.AsString = "user1@domain1.com, user2@domain1.com, user2@domain2.com";
		/// 		mailer.From.Email = "sender@domain.com";
		/// 		mailer.Subject = "Test message";
		/// 		mailer.Send();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' MessageSubmittedToServer event handler.
		/// 	Private Shared Sub OnMessageSubmittedToServer(ByVal sender As Object, _
		/// 		ByVal e As SmtpMessageSubmittedToServerEventArgs)
		/// 		Console.WriteLine(e.AcceptedRecipients.ToString() &amp; " accepted")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Subscribe to the MessageRecipientSubmitted event.
		/// 		AddHandler mailer.MessageSubmittedToServer, AddressOf OnMessageSubmittedToServer
		///
		/// 		' Send a message to 3 recipients on 2 domains.
		/// 		mailer.To.AsString = "user1@domain1.com, user2@domain1.com, user2@domain2.com"
		/// 		mailer.From.Email = "sender@domain.com"
		/// 		mailer.Subject = "Test message"
		/// 		mailer.Send()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06000B50 RID: 2896 RVA: 0x00030B80 File Offset: 0x0002FB80
		// (remove) Token: 0x06000B51 RID: 2897 RVA: 0x00030BB8 File Offset: 0x0002FBB8
		public event SmtpMessageSubmittedToServerEventHandler MessageSubmittedToServer
		{
			[CompilerGenerated]
			add
			{
				SmtpMessageSubmittedToServerEventHandler smtpMessageSubmittedToServerEventHandler = this.t;
				SmtpMessageSubmittedToServerEventHandler smtpMessageSubmittedToServerEventHandler2;
				do
				{
					smtpMessageSubmittedToServerEventHandler2 = smtpMessageSubmittedToServerEventHandler;
					SmtpMessageSubmittedToServerEventHandler smtpMessageSubmittedToServerEventHandler3 = (SmtpMessageSubmittedToServerEventHandler)Delegate.Combine(smtpMessageSubmittedToServerEventHandler2, value);
					smtpMessageSubmittedToServerEventHandler = Interlocked.CompareExchange<SmtpMessageSubmittedToServerEventHandler>(ref this.t, smtpMessageSubmittedToServerEventHandler3, smtpMessageSubmittedToServerEventHandler2);
				}
				while (smtpMessageSubmittedToServerEventHandler != smtpMessageSubmittedToServerEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SmtpMessageSubmittedToServerEventHandler smtpMessageSubmittedToServerEventHandler = this.t;
				SmtpMessageSubmittedToServerEventHandler smtpMessageSubmittedToServerEventHandler2;
				do
				{
					smtpMessageSubmittedToServerEventHandler2 = smtpMessageSubmittedToServerEventHandler;
					SmtpMessageSubmittedToServerEventHandler smtpMessageSubmittedToServerEventHandler3 = (SmtpMessageSubmittedToServerEventHandler)Delegate.Remove(smtpMessageSubmittedToServerEventHandler2, value);
					smtpMessageSubmittedToServerEventHandler = Interlocked.CompareExchange<SmtpMessageSubmittedToServerEventHandler>(ref this.t, smtpMessageSubmittedToServerEventHandler3, smtpMessageSubmittedToServerEventHandler2);
				}
				while (smtpMessageSubmittedToServerEventHandler != smtpMessageSubmittedToServerEventHandler2);
			}
		}

		/// <summary>
		/// Occurs after the message was successfully sent.
		/// </summary>
		/// <remarks>If the message is sent to multiple SMTP servers (common case in direct
		/// send mode where the message is submitted to SMTP MX server of each recipient domain separately),
		/// this event is raised after the message was submitted to all SMTP servers.
		/// </remarks>
		/// <example>This sample sends a message in direct send mode to 3 recipients on 2 domains.
		/// <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> event is raised 1 time.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// MessageSent event handler.
		/// 	private static void OnMessageSent(object sender, SmtpMessageSentEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Sent to: " + e.SuccessfulRecipients.ToString());
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Subscribe to the MessageSent event.
		/// 		mailer.MessageSent += new SmtpMessageSentEventHandler(OnMessageSent);
		///
		/// 		// Send a message to 3 recipients on 2 domains.
		/// 		mailer.To.AsString = "user1@domain1.com, user2@domain1.com, user2@domain2.com";
		/// 		mailer.From.Email = "sender@domain.com";
		/// 		mailer.Subject = "Test message";
		/// 		mailer.Send();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' DataSent event handler.
		/// 	Private Shared Sub OnMessageSent(ByVal sender As Object, ByVal e As SmtpMessageSentEventArgs)
		/// 		Console.WriteLine("Sent to: " &amp; e.SuccessfulRecipients.ToString())
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Subscribe to the MessageSent event.
		/// 		AddHandler mailer.MessageSent, AddressOf OnMessageSent
		///
		/// 		' Send a message to 3 recipients on 2 domains.
		/// 		mailer.To.AsString = "user1@domain1.com, user2@domain1.com, user2@domain2.com"
		/// 		mailer.From.Email = "sender@domain.com"
		/// 		mailer.Subject = "Test message"
		/// 		mailer.Send()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06000B52 RID: 2898 RVA: 0x00030BF0 File Offset: 0x0002FBF0
		// (remove) Token: 0x06000B53 RID: 2899 RVA: 0x00030C28 File Offset: 0x0002FC28
		public event SmtpMessageSentEventHandler MessageSent
		{
			[CompilerGenerated]
			add
			{
				SmtpMessageSentEventHandler smtpMessageSentEventHandler = this.u;
				SmtpMessageSentEventHandler smtpMessageSentEventHandler2;
				do
				{
					smtpMessageSentEventHandler2 = smtpMessageSentEventHandler;
					SmtpMessageSentEventHandler smtpMessageSentEventHandler3 = (SmtpMessageSentEventHandler)Delegate.Combine(smtpMessageSentEventHandler2, value);
					smtpMessageSentEventHandler = Interlocked.CompareExchange<SmtpMessageSentEventHandler>(ref this.u, smtpMessageSentEventHandler3, smtpMessageSentEventHandler2);
				}
				while (smtpMessageSentEventHandler != smtpMessageSentEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SmtpMessageSentEventHandler smtpMessageSentEventHandler = this.u;
				SmtpMessageSentEventHandler smtpMessageSentEventHandler2;
				do
				{
					smtpMessageSentEventHandler2 = smtpMessageSentEventHandler;
					SmtpMessageSentEventHandler smtpMessageSentEventHandler3 = (SmtpMessageSentEventHandler)Delegate.Remove(smtpMessageSentEventHandler2, value);
					smtpMessageSentEventHandler = Interlocked.CompareExchange<SmtpMessageSentEventHandler>(ref this.u, smtpMessageSentEventHandler3, smtpMessageSentEventHandler2);
				}
				while (smtpMessageSentEventHandler != smtpMessageSentEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the message was not sent due to an error.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.MessageSent" />
		/// </summary>
		/// <remarks>
		/// <para>This event is a counterpart of <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> event.</para>
		/// <para><see cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" /> event occurs only when there was an attempt to send a message and this attempt failed.
		/// Such attempt could be complex, such as sending to a primary and a backup mail servers. If, however, MailBee was unable
		/// to send the e-mail to the primary server but managed to send it to the backup one (or send it using alternative method, such as
		/// direct send), <see cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" /> will not be raised.</para>
		/// <para><see cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" /> may occur only for e-mail messages which have already been created. If the error
		/// occurred before the message was even built, this event will not occur. The same applies to the events which are raised
		/// when a message is about to be sent (or submitted to the pickup folder).</para>
		/// <para>For instance, if <see cref="M:MailBee.SmtpMail.Smtp.SendJobs" /> or <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> method is running and
		/// mail merge of a data row with the mail template failed for some reason,
		/// <see cref="E:MailBee.SmtpMail.Smtp.SendingMessage" /> and <see cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" /> events will not occur.</para>
		/// <para>If you have mail merge functionality in your application and need to subscribe to an event
		/// which occurs before performing mail merge of a data row with the template, use <see cref="E:MailBee.SmtpMail.Smtp.MergingMessage" /> event.</para>
		/// </remarks>
		/// <example>The example is available at <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" /> topic.</example>
		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06000B54 RID: 2900 RVA: 0x00030C60 File Offset: 0x0002FC60
		// (remove) Token: 0x06000B55 RID: 2901 RVA: 0x00030C98 File Offset: 0x0002FC98
		public event SmtpMessageNotSentEventHandler MessageNotSent
		{
			[CompilerGenerated]
			add
			{
				SmtpMessageNotSentEventHandler smtpMessageNotSentEventHandler = this.v;
				SmtpMessageNotSentEventHandler smtpMessageNotSentEventHandler2;
				do
				{
					smtpMessageNotSentEventHandler2 = smtpMessageNotSentEventHandler;
					SmtpMessageNotSentEventHandler smtpMessageNotSentEventHandler3 = (SmtpMessageNotSentEventHandler)Delegate.Combine(smtpMessageNotSentEventHandler2, value);
					smtpMessageNotSentEventHandler = Interlocked.CompareExchange<SmtpMessageNotSentEventHandler>(ref this.v, smtpMessageNotSentEventHandler3, smtpMessageNotSentEventHandler2);
				}
				while (smtpMessageNotSentEventHandler != smtpMessageNotSentEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SmtpMessageNotSentEventHandler smtpMessageNotSentEventHandler = this.v;
				SmtpMessageNotSentEventHandler smtpMessageNotSentEventHandler2;
				do
				{
					smtpMessageNotSentEventHandler2 = smtpMessageNotSentEventHandler;
					SmtpMessageNotSentEventHandler smtpMessageNotSentEventHandler3 = (SmtpMessageNotSentEventHandler)Delegate.Remove(smtpMessageNotSentEventHandler2, value);
					smtpMessageNotSentEventHandler = Interlocked.CompareExchange<SmtpMessageNotSentEventHandler>(ref this.v, smtpMessageNotSentEventHandler3, smtpMessageNotSentEventHandler2);
				}
				while (smtpMessageNotSentEventHandler != smtpMessageNotSentEventHandler2);
			}
		}

		/// <summary>
		/// Occurs on a transient SMTP error which can be ignored because at least one fail-over SMTP server hasn't been tried yet.
		/// </summary>
		/// <remarks>
		/// <para>This event may not occur if only a single SMTP server is available for sending to the domain for which sending has failed.</para>
		/// <para>This event lets the application decide what to do when the current SMTP server reports that it cannot deliver your message to the given e-mail address. You can either let MailBee
		/// try another server or stop trying the current message. This choice is helpful because the library itself cannot determine if sending should be stopped. Two kinds of transient errors exists:
		/// <list type="bullet">
		/// <item><description>Temporary errors which can be fixed if another server is tried (e.g. the current server is experiencing temporary failure).</description></item>
		/// <item><description>Temporary errors which occur by purpose (such as "try again later" grey-listing). You need to try again later, simply trying another server won't help.</description></item>
		/// </list>
		/// </para>
		/// <para>Unfortunately, there is no distinction between SMTP codes for these errors. Thus, the app or even the user will have to make choice based on their preferences
		/// (or you can examine the human-readable response from the server although this is not reliable). If you subscribe to this event, you can control this behavior. If you don't subscribe,
		/// MailBee will retry if there is at least one more SMTP relay server left (in case if you're sending via SMTP relay servers) and won't retry in case of direct send.</para>
		/// <para>This default behavior is a general recommendation: you should retry in case of relay SMTP servers (<see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" />) and don't retry if you're using direct send (MX lookup)
		/// so that <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> is empty. SMTP servers obtained via MX lookup often use greylisting so in most cases retrying with another MX will make your IP address getting banned.
		/// If, however, your situation is different, you can use this event to adjust the default behavior.</para>
		/// </remarks>
		/// <example>This sample sends enables retries of SMTP MX servers (if there are multiple available for the given recipient's e-mail domain) in case of direct sends.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// TransientErrorOccurred event handler.
		/// 	private static void OnTransientErrorOccurred(object sender,
		/// 		SmtpTransientErrorOccurredEventArgs e)
		/// 	{
		/// 		Console.WriteLine("SMTP error code: " + e.Reason.ErrorCode);
		/// 		Console.WriteLine("Server response: " + e.Reason.ResponseString);
		/// 		e.Continue = true; // Enable SMTP MX retries.
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Logging is cool for debugging.
		/// 		mailer.Log.Enabled = true;
		/// 		mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 		mailer.Log.Clear();
		///
		/// 		// Get DNS servers from the system.
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Subscribe to the event.
		/// 		mailer.TransientErrorOccurred +=
		/// 			new SmtpTransientErrorOccurredEventHandler(OnTransientErrorOccurred);
		///
		/// 		// Prepare and send the message
		/// 		mailer.To.AsString = "john@theirdomain.com";
		/// 		mailer.From.Email = "alice@yourdomain.com";
		/// 		mailer.Subject = "Test message";
		/// 		mailer.Send();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' TransientErrorOccurred event handler.
		/// 	Private Shared Sub OnTransientErrorOccurred(ByVal sender As Object, ByVal e As SmtpTransientErrorOccurredEventArgs)
		/// 		Console.WriteLine("SMTP error code: " &amp; e.Reason.ErrorCode)
		/// 		Console.WriteLine("Server response: " &amp; e.Reason.ResponseString)
		/// 		e.Continue = True	' Enable SMTP MX retries.
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp()
		///
		/// 		' Logging is cool for debugging.
		/// 		mailer.Log.Enabled = True
		/// 		mailer.Log.Filename = "C:\Temp\log.txt"
		/// 		mailer.Log.Clear()
		///
		/// 		' Get DNS servers from the system.
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Subscribe to the event.
		/// 		AddHandler mailer.TransientErrorOccurred, AddressOf OnTransientErrorOccurred
		///
		/// 		' Prepare and send the message
		/// 		mailer.To.AsString = "john@theirdomain.com"
		/// 		mailer.From.Email = "alice@yourdomain.com"
		/// 		mailer.Subject = "Test message"
		/// 		mailer.Send()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06000B56 RID: 2902 RVA: 0x00030CD0 File Offset: 0x0002FCD0
		// (remove) Token: 0x06000B57 RID: 2903 RVA: 0x00030D08 File Offset: 0x0002FD08
		public event SmtpTransientErrorOccurredEventHandler TransientErrorOccurred
		{
			[CompilerGenerated]
			add
			{
				SmtpTransientErrorOccurredEventHandler smtpTransientErrorOccurredEventHandler = this.w;
				SmtpTransientErrorOccurredEventHandler smtpTransientErrorOccurredEventHandler2;
				do
				{
					smtpTransientErrorOccurredEventHandler2 = smtpTransientErrorOccurredEventHandler;
					SmtpTransientErrorOccurredEventHandler smtpTransientErrorOccurredEventHandler3 = (SmtpTransientErrorOccurredEventHandler)Delegate.Combine(smtpTransientErrorOccurredEventHandler2, value);
					smtpTransientErrorOccurredEventHandler = Interlocked.CompareExchange<SmtpTransientErrorOccurredEventHandler>(ref this.w, smtpTransientErrorOccurredEventHandler3, smtpTransientErrorOccurredEventHandler2);
				}
				while (smtpTransientErrorOccurredEventHandler != smtpTransientErrorOccurredEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SmtpTransientErrorOccurredEventHandler smtpTransientErrorOccurredEventHandler = this.w;
				SmtpTransientErrorOccurredEventHandler smtpTransientErrorOccurredEventHandler2;
				do
				{
					smtpTransientErrorOccurredEventHandler2 = smtpTransientErrorOccurredEventHandler;
					SmtpTransientErrorOccurredEventHandler smtpTransientErrorOccurredEventHandler3 = (SmtpTransientErrorOccurredEventHandler)Delegate.Remove(smtpTransientErrorOccurredEventHandler2, value);
					smtpTransientErrorOccurredEventHandler = Interlocked.CompareExchange<SmtpTransientErrorOccurredEventHandler>(ref this.w, smtpTransientErrorOccurredEventHandler3, smtpTransientErrorOccurredEventHandler2);
				}
				while (smtpTransientErrorOccurredEventHandler != smtpTransientErrorOccurredEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the component is about to merge the e-mail template with a single data table row.
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.SendingMessage" />
		/// <seealso cref="E:MailBee.SmtpMail.Smtp.SubmittingMessageToPickupFolder" />
		/// </summary>
		/// <remarks>
		/// <para>This event precedes any other <see cref="T:MailBee.SmtpMail.Smtp" /> events which occur for every e-mail message
		/// being sent. <see cref="E:MailBee.SmtpMail.Smtp.MergingMessage" />, however, is not raised for the e-mails which were
		/// supplied by the application rather than generated during mail merge.</para>
		/// <para>For mail merge jobs, this event allows the developer to control whether to proceed mail merge of a 
		/// particular data row with the template and send the resulting e-mail or skip this data row and continue.</para>
		/// <para>If you need to perform some post-processing of mail messages which have already been merged
		/// (i.e. an event which occurs AFTER mail merge of a data row with the template), use
		/// <see cref="E:MailBee.SmtpMail.Smtp.SendingMessage" /> event (if you're sending e-mails out) or <see cref="E:MailBee.SmtpMail.Smtp.SubmittingMessageToPickupFolder" />
		/// event (if you're submitting them to the pickup folder).</para>
		/// </remarks>
		/// <example>The example is available at <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> topic.</example>
		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06000B58 RID: 2904 RVA: 0x00030D40 File Offset: 0x0002FD40
		// (remove) Token: 0x06000B59 RID: 2905 RVA: 0x00030D78 File Offset: 0x0002FD78
		public event SmtpMergingMessageEventHandler MergingMessage
		{
			[CompilerGenerated]
			add
			{
				SmtpMergingMessageEventHandler smtpMergingMessageEventHandler = this.x;
				SmtpMergingMessageEventHandler smtpMergingMessageEventHandler2;
				do
				{
					smtpMergingMessageEventHandler2 = smtpMergingMessageEventHandler;
					SmtpMergingMessageEventHandler smtpMergingMessageEventHandler3 = (SmtpMergingMessageEventHandler)Delegate.Combine(smtpMergingMessageEventHandler2, value);
					smtpMergingMessageEventHandler = Interlocked.CompareExchange<SmtpMergingMessageEventHandler>(ref this.x, smtpMergingMessageEventHandler3, smtpMergingMessageEventHandler2);
				}
				while (smtpMergingMessageEventHandler != smtpMergingMessageEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SmtpMergingMessageEventHandler smtpMergingMessageEventHandler = this.x;
				SmtpMergingMessageEventHandler smtpMergingMessageEventHandler2;
				do
				{
					smtpMergingMessageEventHandler2 = smtpMergingMessageEventHandler;
					SmtpMergingMessageEventHandler smtpMergingMessageEventHandler3 = (SmtpMergingMessageEventHandler)Delegate.Remove(smtpMergingMessageEventHandler2, value);
					smtpMergingMessageEventHandler = Interlocked.CompareExchange<SmtpMergingMessageEventHandler>(ref this.x, smtpMergingMessageEventHandler3, smtpMergingMessageEventHandler2);
				}
				while (smtpMergingMessageEventHandler != smtpMergingMessageEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the component is about to finish a job of sending an individual e-mail message or a mail merge series.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This event takes place after the job was finished and MailBee needs to know what to do with the finished job next.
		/// Usually, you have two choices: to keep the finished job in <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> or <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" />
		/// collection where you can examine the results of bulk mail operation after it completes, or you can opt to destroy
		/// the job in case if you send many messages and need to keep memory usage small.</para>
		/// <para>Unlike events like <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" />, this event occurs in all cases: when the message
		/// was sent, not sent, or submitted to the pickup folder.</para>
		/// </remarks>
		// Token: 0x14000024 RID: 36
		// (add) Token: 0x06000B5A RID: 2906 RVA: 0x00030DB0 File Offset: 0x0002FDB0
		// (remove) Token: 0x06000B5B RID: 2907 RVA: 0x00030DE8 File Offset: 0x0002FDE8
		public event SmtpFinishingJobEventHandler FinishingJob
		{
			[CompilerGenerated]
			add
			{
				SmtpFinishingJobEventHandler smtpFinishingJobEventHandler = this.y;
				SmtpFinishingJobEventHandler smtpFinishingJobEventHandler2;
				do
				{
					smtpFinishingJobEventHandler2 = smtpFinishingJobEventHandler;
					SmtpFinishingJobEventHandler smtpFinishingJobEventHandler3 = (SmtpFinishingJobEventHandler)Delegate.Combine(smtpFinishingJobEventHandler2, value);
					smtpFinishingJobEventHandler = Interlocked.CompareExchange<SmtpFinishingJobEventHandler>(ref this.y, smtpFinishingJobEventHandler3, smtpFinishingJobEventHandler2);
				}
				while (smtpFinishingJobEventHandler != smtpFinishingJobEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SmtpFinishingJobEventHandler smtpFinishingJobEventHandler = this.y;
				SmtpFinishingJobEventHandler smtpFinishingJobEventHandler2;
				do
				{
					smtpFinishingJobEventHandler2 = smtpFinishingJobEventHandler;
					SmtpFinishingJobEventHandler smtpFinishingJobEventHandler3 = (SmtpFinishingJobEventHandler)Delegate.Remove(smtpFinishingJobEventHandler2, value);
					smtpFinishingJobEventHandler = Interlocked.CompareExchange<SmtpFinishingJobEventHandler>(ref this.y, smtpFinishingJobEventHandler3, smtpFinishingJobEventHandler2);
				}
				while (smtpFinishingJobEventHandler != smtpFinishingJobEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the message is about to be saved into MailBee.NET Queue or IIS SMTP pickup folder.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The developer can typically use this event for the following purposes:
		/// <list type="bullet">
		/// <item><description>Control whether particular messages should be skipped (not saved to the pickup folder).
		/// This can be useful when performing mail merge tasks. To make the message be skipped,
		/// set <see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.SubmitIt" /> to false.</description></item>
		/// <item><description>Fine-tune messages before they get saved to the pickup folder.
		/// This is also useful in mail merge tasks if the developer wants to perform some actions
		/// on the messages which had already been merged. You can change properties of the mail message itself
		/// (returned by <see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.MailMessage" /> property), change
		/// <see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.ActualSenderEmail" /> or
		/// <see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.ActualRecipients" />.</description></item>
		/// <item><description>Change the pickup folder name or specify your own filename of the message file to be saved.
		/// This is useful if there is more than one pickup folder. Set
		/// <see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.Filename" /> or
		/// <see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.PickupFolderName" /> properties for this.</description></item>
		/// </list>
		/// </para>
		/// <note>If you changed the message sender or recipients via modification of
		/// the e-mail message itself (<see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.MailMessage" /> property),
		/// you should also update <see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.ActualSenderEmail" /> or
		/// <see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.ActualRecipients" /> as well (for instance,
		/// set them to a null reference (<b>Nothing</b> in Visual Basic) to tell MailBee to grab these values from
		/// <see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.MailMessage" /> property.
		/// Alternatively, if you only changed <see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.ActualSenderEmail" /> or
		/// <see cref="P:MailBee.SmtpMail.SmtpSubmittingMessageToPickupFolderEventArgs.ActualRecipients" />, the corresponding message headers
		/// won't be changed (the message will be sent from or to addresses different from those specified in the message
		/// headers).
		/// </note>
		/// </remarks>
		/// <example>The example is available at <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> topic.</example>
		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06000B5C RID: 2908 RVA: 0x00030E20 File Offset: 0x0002FE20
		// (remove) Token: 0x06000B5D RID: 2909 RVA: 0x00030E58 File Offset: 0x0002FE58
		public event SmtpSubmittingMessageToPickupFolderEventHandler SubmittingMessageToPickupFolder
		{
			[CompilerGenerated]
			add
			{
				SmtpSubmittingMessageToPickupFolderEventHandler smtpSubmittingMessageToPickupFolderEventHandler = this.z;
				SmtpSubmittingMessageToPickupFolderEventHandler smtpSubmittingMessageToPickupFolderEventHandler2;
				do
				{
					smtpSubmittingMessageToPickupFolderEventHandler2 = smtpSubmittingMessageToPickupFolderEventHandler;
					SmtpSubmittingMessageToPickupFolderEventHandler smtpSubmittingMessageToPickupFolderEventHandler3 = (SmtpSubmittingMessageToPickupFolderEventHandler)Delegate.Combine(smtpSubmittingMessageToPickupFolderEventHandler2, value);
					smtpSubmittingMessageToPickupFolderEventHandler = Interlocked.CompareExchange<SmtpSubmittingMessageToPickupFolderEventHandler>(ref this.z, smtpSubmittingMessageToPickupFolderEventHandler3, smtpSubmittingMessageToPickupFolderEventHandler2);
				}
				while (smtpSubmittingMessageToPickupFolderEventHandler != smtpSubmittingMessageToPickupFolderEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SmtpSubmittingMessageToPickupFolderEventHandler smtpSubmittingMessageToPickupFolderEventHandler = this.z;
				SmtpSubmittingMessageToPickupFolderEventHandler smtpSubmittingMessageToPickupFolderEventHandler2;
				do
				{
					smtpSubmittingMessageToPickupFolderEventHandler2 = smtpSubmittingMessageToPickupFolderEventHandler;
					SmtpSubmittingMessageToPickupFolderEventHandler smtpSubmittingMessageToPickupFolderEventHandler3 = (SmtpSubmittingMessageToPickupFolderEventHandler)Delegate.Remove(smtpSubmittingMessageToPickupFolderEventHandler2, value);
					smtpSubmittingMessageToPickupFolderEventHandler = Interlocked.CompareExchange<SmtpSubmittingMessageToPickupFolderEventHandler>(ref this.z, smtpSubmittingMessageToPickupFolderEventHandler3, smtpSubmittingMessageToPickupFolderEventHandler2);
				}
				while (smtpSubmittingMessageToPickupFolderEventHandler != smtpSubmittingMessageToPickupFolderEventHandler2);
			}
		}

		/// <summary>
		/// Occurs after the current message was saved to MailBee.NET Queue or IIS SMTP pickup folder.
		/// </summary>
		/// <remarks>
		/// This event can help to keep track of submitting multiple e-mails to the pickup folder (initiated with <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> method),
		/// and find out which filename has been assigned to each e-mail's .EML file when it was saved to disk.
		/// </remarks>
		/// <example>The example is available at <see cref="M:MailBee.SmtpMail.Smtp.SubmitJobsToPickupFolder(System.String,System.Boolean)" /> topic.</example>
		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06000B5E RID: 2910 RVA: 0x00030E90 File Offset: 0x0002FE90
		// (remove) Token: 0x06000B5F RID: 2911 RVA: 0x00030EC8 File Offset: 0x0002FEC8
		public event SmtpMessageSubmittedToPickupFolderEventHandler MessageSubmittedToPickupFolder
		{
			[CompilerGenerated]
			add
			{
				SmtpMessageSubmittedToPickupFolderEventHandler smtpMessageSubmittedToPickupFolderEventHandler = this.aa;
				SmtpMessageSubmittedToPickupFolderEventHandler smtpMessageSubmittedToPickupFolderEventHandler2;
				do
				{
					smtpMessageSubmittedToPickupFolderEventHandler2 = smtpMessageSubmittedToPickupFolderEventHandler;
					SmtpMessageSubmittedToPickupFolderEventHandler smtpMessageSubmittedToPickupFolderEventHandler3 = (SmtpMessageSubmittedToPickupFolderEventHandler)Delegate.Combine(smtpMessageSubmittedToPickupFolderEventHandler2, value);
					smtpMessageSubmittedToPickupFolderEventHandler = Interlocked.CompareExchange<SmtpMessageSubmittedToPickupFolderEventHandler>(ref this.aa, smtpMessageSubmittedToPickupFolderEventHandler3, smtpMessageSubmittedToPickupFolderEventHandler2);
				}
				while (smtpMessageSubmittedToPickupFolderEventHandler != smtpMessageSubmittedToPickupFolderEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SmtpMessageSubmittedToPickupFolderEventHandler smtpMessageSubmittedToPickupFolderEventHandler = this.aa;
				SmtpMessageSubmittedToPickupFolderEventHandler smtpMessageSubmittedToPickupFolderEventHandler2;
				do
				{
					smtpMessageSubmittedToPickupFolderEventHandler2 = smtpMessageSubmittedToPickupFolderEventHandler;
					SmtpMessageSubmittedToPickupFolderEventHandler smtpMessageSubmittedToPickupFolderEventHandler3 = (SmtpMessageSubmittedToPickupFolderEventHandler)Delegate.Remove(smtpMessageSubmittedToPickupFolderEventHandler2, value);
					smtpMessageSubmittedToPickupFolderEventHandler = Interlocked.CompareExchange<SmtpMessageSubmittedToPickupFolderEventHandler>(ref this.aa, smtpMessageSubmittedToPickupFolderEventHandler3, smtpMessageSubmittedToPickupFolderEventHandler2);
				}
				while (smtpMessageSubmittedToPickupFolderEventHandler != smtpMessageSubmittedToPickupFolderEventHandler2);
			}
		}

		/// <summary>
		/// Occurs in direct send mode after the component finished DNS MX lookup
		/// of SMTP MX servers of recipients domains.
		/// </summary>
		/// <remarks>If the message is sent without SMTP relay server directly to MX servers
		/// of recipient domains, the component must first discover these servers by
		/// performing MX lookup queries to DNS servers. Once this process is finished, the
		/// component raises <see cref="E:MailBee.SmtpMail.Smtp.MessageMXLookupDone" /> and starts submitting the mail
		/// message to the discovered MX servers.
		/// </remarks>
		/// <example>This sample sends a message in direct send mode to 3 recipients on 2 domains.
		/// <see cref="E:MailBee.SmtpMail.Smtp.MessageMXLookupDone" /> event is raised 1 time.
		/// <code lang="C#">
		/// using System;
		/// using System.Collections;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// MessageMXLookupDone event handler.
		/// 	private static void OnMessageMXLookupDone(object sender,
		/// 		SmtpMessageMXLookupDoneEventArgs e)
		/// 	{
		/// 		// Create and display comma-separated list of domains for which 
		/// 		// SMTP MX servers have been found.
		/// 		string domains = string.Join(", ",
		/// 			(string[])ArrayList.Adapter(e.SuccessfulDomains).ToArray(typeof(string)));
		///
		/// 		Console.WriteLine("Will send to MX servers of the following domains: " + domains);
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Subscribe to the MessageMXLookupDone event.
		/// 		mailer.MessageMXLookupDone +=
		/// 			new SmtpMessageMXLookupDoneEventHandler(OnMessageMXLookupDone);
		///
		/// 		// Send a message to 3 recipients on 2 domains.
		/// 		mailer.To.AsString = "user1@domain1.com, user2@domain1.com, user2@domain2.com";
		/// 		mailer.From.Email = "sender@domain.com";
		/// 		mailer.Subject = "Test message";
		/// 		mailer.Send();
		///
		/// 		Console.WriteLine("Sent to: " + mailer.GetAcceptedRecipients().ToString());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Collections
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' MessageMXLookupDone event handler.
		/// 	Private Shared Sub OnMessageMXLookupDone(ByVal sender As Object, _
		/// 		ByVal e As SmtpMessageMXLookupDoneEventArgs)
		/// 		' Create and display comma-separated list of domains for which 
		/// 		' SMTP MX servers have been found.
		/// 		Dim domains As String
		/// 		domains = String.Join(", ", ArrayList.Adapter(e.SuccessfulDomains).ToArray())
		///
		/// 		Console.WriteLine("Will send to MX servers of the following domains: " &amp; domains)
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Subscribe to the MessageMXLookupDone event.
		/// 		AddHandler mailer.MessageMXLookupDone, AddressOf OnMessageMXLookupDone
		///
		/// 		' Send a message to 3 recipients on 2 domains.
		/// 		mailer.To.AsString = "user1@domain1.com, user2@domain1.com, user2@domain2.com"
		/// 		mailer.From.Email = "sender@domain.com"
		/// 		mailer.Subject = "Test message"
		/// 		mailer.Send()
		///
		/// 		Console.WriteLine("Sent to: " &amp; mailer.GetAcceptedRecipients().ToString())
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06000B60 RID: 2912 RVA: 0x00030F00 File Offset: 0x0002FF00
		// (remove) Token: 0x06000B61 RID: 2913 RVA: 0x00030F38 File Offset: 0x0002FF38
		public event SmtpMessageMXLookupDoneEventHandler MessageMXLookupDone
		{
			[CompilerGenerated]
			add
			{
				SmtpMessageMXLookupDoneEventHandler smtpMessageMXLookupDoneEventHandler = this.ab;
				SmtpMessageMXLookupDoneEventHandler smtpMessageMXLookupDoneEventHandler2;
				do
				{
					smtpMessageMXLookupDoneEventHandler2 = smtpMessageMXLookupDoneEventHandler;
					SmtpMessageMXLookupDoneEventHandler smtpMessageMXLookupDoneEventHandler3 = (SmtpMessageMXLookupDoneEventHandler)Delegate.Combine(smtpMessageMXLookupDoneEventHandler2, value);
					smtpMessageMXLookupDoneEventHandler = Interlocked.CompareExchange<SmtpMessageMXLookupDoneEventHandler>(ref this.ab, smtpMessageMXLookupDoneEventHandler3, smtpMessageMXLookupDoneEventHandler2);
				}
				while (smtpMessageMXLookupDoneEventHandler != smtpMessageMXLookupDoneEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SmtpMessageMXLookupDoneEventHandler smtpMessageMXLookupDoneEventHandler = this.ab;
				SmtpMessageMXLookupDoneEventHandler smtpMessageMXLookupDoneEventHandler2;
				do
				{
					smtpMessageMXLookupDoneEventHandler2 = smtpMessageMXLookupDoneEventHandler;
					SmtpMessageMXLookupDoneEventHandler smtpMessageMXLookupDoneEventHandler3 = (SmtpMessageMXLookupDoneEventHandler)Delegate.Remove(smtpMessageMXLookupDoneEventHandler2, value);
					smtpMessageMXLookupDoneEventHandler = Interlocked.CompareExchange<SmtpMessageMXLookupDoneEventHandler>(ref this.ab, smtpMessageMXLookupDoneEventHandler3, smtpMessageMXLookupDoneEventHandler2);
				}
				while (smtpMessageMXLookupDoneEventHandler != smtpMessageMXLookupDoneEventHandler2);
			}
		}

		/// <summary>
		/// Occurs in direct send mode when the component finished submitting the mail message
		/// to all SMTP MX servers of recipients domains.
		/// </summary>
		/// <remarks>In direct send mode, <see cref="E:MailBee.SmtpMail.Smtp.MessageDirectSendDone" /> event is immediately
		/// followed by <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> event. However, if some recipients of the message
		/// failed and <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection contains low priority SMTP relay servers
		/// (with priority value lower than top priority DNS server in <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" />
		/// collection), the component will attempt to send the message to the failed recipients
		/// using these low priority SMTP relay servers. In this case, <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> event
		/// is raised noticeably later than <see cref="E:MailBee.SmtpMail.Smtp.MessageDirectSendDone" /> event (after the message
		/// was also sent to the backup SMTP relay servers).
		/// </remarks>
		/// <example>This sample sends a message in direct send mode to 3 recipients on 2 domains.
		/// <see cref="E:MailBee.SmtpMail.Smtp.MessageDirectSendDone" /> event is raised 1 time. However, a backup
		/// SMTP relay server is then used in order to send to the recipients failed during direct
		/// send. <see cref="E:MailBee.SmtpMail.Smtp.MessageDirectSendDone" /> and <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> events
		/// are raised 1 time.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	// MessageDirectSendDone event handler.
		/// 	private static void OnMessageDirectSendDone(object sender,
		/// 		SmtpMessageDirectSendDoneEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Sent using direct send to: " +
		/// 			e.SuccessfulRecipients.ToString());
		/// 	}
		///
		/// 	// MessageSent event handler.
		/// 	private static void OnMessageSent(object sender,
		/// 		SmtpMessageSentEventArgs e)
		/// 	{
		/// 		Console.WriteLine("In the long run, sent to: " +
		/// 			e.SuccessfulRecipients.ToString());
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Specify backup SMTP server and enable ESMTP authentication.
		/// 		// Note, depending on your SMTP server settings, either 
		/// 		// "jdoe" or "jdoe@domain.com" should be used as user account name.
		/// 		SmtpServer server = new SmtpServer("mail.isp.com", "jdoe", "secret");
		/// 		server.Priority = 100; // low priority
		/// 		mailer.SmtpServers.Add(server);
		///
		/// 		// Subscribe to events.
		/// 		mailer.MessageDirectSendDone +=
		/// 			new SmtpMessageDirectSendDoneEventHandler(OnMessageDirectSendDone);
		/// 		mailer.MessageSent += new SmtpMessageSentEventHandler(OnMessageSent);
		///
		/// 		// Send a message to 3 recipients on 2 domains. Let's assume we send 
		/// 		// from a domain which has no its own MX record, and domain1.com checks 
		/// 		// this and rejects our message to user1@domain1.com. In this case, 
		/// 		// the message will be delivered to user1@domain1.com using ISP's mail 
		/// 		// server (we assume ISP's mail server has MX record assigned).
		/// 		mailer.To.AsString = "user1@domain1.com, user2@domain1.com, user2@domain2.com";
		/// 		mailer.From.Email = "sender@domain.com";
		/// 		mailer.Subject = "Test message";
		/// 		mailer.Send();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	' MessageDirectSendDone event handler.
		/// 	Private Shared Sub OnMessageDirectSendDone(ByVal sender As Object, ByVal e As SmtpMessageDirectSendDoneEventArgs)
		/// 		Console.WriteLine("Sent using direct send to: " &amp; _
		/// 			e.SuccessfulRecipients.ToString())
		/// 	End Sub
		///
		/// 	' MessageSent event handler.
		/// 	Private Shared Sub OnMessageSent(ByVal sender As Object, ByVal e As SmtpMessageSentEventArgs)
		/// 		Console.WriteLine("In the long run, sent to: " &amp; _
		/// 			e.SuccessfulRecipients.ToString())
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim mailer As New Smtp
		///
		/// 		' Get DNS servers from config file/OS settings.
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Specify backup SMTP server and enable ESMTP authentication.
		/// 		' Note, depending on your SMTP server settings, either 
		/// 		' "jdoe" or "jdoe@domain.com" should be used as user account name.
		/// 		Dim server As New SmtpServer("mail.isp.com", "jdoe", "secret")
		/// 		server.Priority = 100 ' low priority
		/// 		mailer.SmtpServers.Add(server)
		///
		/// 		' Subscribe to events.
		/// 		AddHandler mailer.MessageDirectSendDone, AddressOf OnMessageDirectSendDone
		/// 		AddHandler mailer.MessageSent, AddressOf OnMessageSent
		///
		/// 		' Send a message to 3 recipients on 2 domains. Let's assume we send 
		/// 		' from a domain which has no its own MX record, and domain1.com checks 
		/// 		' this and rejects our message to user1@domain1.com. In this case, 
		/// 		' the message will be delivered to user1@domain1.com using ISP's mail 
		/// 		' server (we assume ISP's mail server has MX record assigned).
		/// 		mailer.To.AsString = "user1@domain1.com, user2@domain1.com, user2@domain2.com"
		/// 		mailer.From.Email = "sender@domain.com"
		/// 		mailer.Subject = "Test message"
		/// 		mailer.Send()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06000B62 RID: 2914 RVA: 0x00030F70 File Offset: 0x0002FF70
		// (remove) Token: 0x06000B63 RID: 2915 RVA: 0x00030FA8 File Offset: 0x0002FFA8
		public event SmtpMessageDirectSendDoneEventHandler MessageDirectSendDone
		{
			[CompilerGenerated]
			add
			{
				SmtpMessageDirectSendDoneEventHandler smtpMessageDirectSendDoneEventHandler = this.ac;
				SmtpMessageDirectSendDoneEventHandler smtpMessageDirectSendDoneEventHandler2;
				do
				{
					smtpMessageDirectSendDoneEventHandler2 = smtpMessageDirectSendDoneEventHandler;
					SmtpMessageDirectSendDoneEventHandler smtpMessageDirectSendDoneEventHandler3 = (SmtpMessageDirectSendDoneEventHandler)Delegate.Combine(smtpMessageDirectSendDoneEventHandler2, value);
					smtpMessageDirectSendDoneEventHandler = Interlocked.CompareExchange<SmtpMessageDirectSendDoneEventHandler>(ref this.ac, smtpMessageDirectSendDoneEventHandler3, smtpMessageDirectSendDoneEventHandler2);
				}
				while (smtpMessageDirectSendDoneEventHandler != smtpMessageDirectSendDoneEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SmtpMessageDirectSendDoneEventHandler smtpMessageDirectSendDoneEventHandler = this.ac;
				SmtpMessageDirectSendDoneEventHandler smtpMessageDirectSendDoneEventHandler2;
				do
				{
					smtpMessageDirectSendDoneEventHandler2 = smtpMessageDirectSendDoneEventHandler;
					SmtpMessageDirectSendDoneEventHandler smtpMessageDirectSendDoneEventHandler3 = (SmtpMessageDirectSendDoneEventHandler)Delegate.Remove(smtpMessageDirectSendDoneEventHandler2, value);
					smtpMessageDirectSendDoneEventHandler = Interlocked.CompareExchange<SmtpMessageDirectSendDoneEventHandler>(ref this.ac, smtpMessageDirectSendDoneEventHandler3, smtpMessageDirectSendDoneEventHandler2);
				}
				while (smtpMessageDirectSendDoneEventHandler != smtpMessageDirectSendDoneEventHandler2);
			}
		}

		// Token: 0x04000809 RID: 2057
		[CompilerGenerated]
		private EventHandler a;

		// Token: 0x0400080A RID: 2058
		private ISite b;

		// Token: 0x0400080B RID: 2059
		[CompilerGenerated]
		private ErrorEventHandler c;

		// Token: 0x0400080C RID: 2060
		[CompilerGenerated]
		private LogNewEntryEventHandler d;

		// Token: 0x0400080D RID: 2061
		[CompilerGenerated]
		private DataTransferEventHandler e;

		// Token: 0x0400080E RID: 2062
		[CompilerGenerated]
		private DataTransferEventHandler f;

		// Token: 0x0400080F RID: 2063
		[CompilerGenerated]
		private DataTransferEventHandler g;

		// Token: 0x04000810 RID: 2064
		[CompilerGenerated]
		private DataTransferEventHandler h;

		// Token: 0x04000811 RID: 2065
		[CompilerGenerated]
		private HostResolvedEventHandler i;

		// Token: 0x04000812 RID: 2066
		[CompilerGenerated]
		private SocketCreatingEventHandler j;

		// Token: 0x04000813 RID: 2067
		[CompilerGenerated]
		private SocketConnectedEventHandler k;

		// Token: 0x04000814 RID: 2068
		[CompilerGenerated]
		private ConnectedEventHandler l;

		// Token: 0x04000815 RID: 2069
		[CompilerGenerated]
		private DisconnectedEventHandler m;

		// Token: 0x04000816 RID: 2070
		[CompilerGenerated]
		private TlsStartedEventHandler n;

		// Token: 0x04000817 RID: 2071
		[CompilerGenerated]
		private LoggedInEventHandler o;

		// Token: 0x04000818 RID: 2072
		[CompilerGenerated]
		private SmtpSendingMessageEventHandler p;

		// Token: 0x04000819 RID: 2073
		[CompilerGenerated]
		private SmtpMessageSenderSubmittedEventHandler q;

		// Token: 0x0400081A RID: 2074
		[CompilerGenerated]
		private SmtpMessageRecipientSubmittedEventHandler r;

		// Token: 0x0400081B RID: 2075
		[CompilerGenerated]
		private SmtpMessageDataChunkSentEventHandler s;

		// Token: 0x0400081C RID: 2076
		[CompilerGenerated]
		private SmtpMessageSubmittedToServerEventHandler t;

		// Token: 0x0400081D RID: 2077
		[CompilerGenerated]
		private SmtpMessageSentEventHandler u;

		// Token: 0x0400081E RID: 2078
		[CompilerGenerated]
		private SmtpMessageNotSentEventHandler v;

		// Token: 0x0400081F RID: 2079
		[CompilerGenerated]
		private SmtpTransientErrorOccurredEventHandler w;

		// Token: 0x04000820 RID: 2080
		[CompilerGenerated]
		private SmtpMergingMessageEventHandler x;

		// Token: 0x04000821 RID: 2081
		[CompilerGenerated]
		private SmtpFinishingJobEventHandler y;

		// Token: 0x04000822 RID: 2082
		[CompilerGenerated]
		private SmtpSubmittingMessageToPickupFolderEventHandler z;

		// Token: 0x04000823 RID: 2083
		[CompilerGenerated]
		private SmtpMessageSubmittedToPickupFolderEventHandler aa;

		// Token: 0x04000824 RID: 2084
		[CompilerGenerated]
		private SmtpMessageMXLookupDoneEventHandler ab;

		// Token: 0x04000825 RID: 2085
		[CompilerGenerated]
		private SmtpMessageDirectSendDoneEventHandler ac;

		// Token: 0x04000826 RID: 2086
		private global::a.d.n ad;

		// Token: 0x04000827 RID: 2087
		private bool ae;
	}
}
