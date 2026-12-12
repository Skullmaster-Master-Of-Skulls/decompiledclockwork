using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using a;
using a.f;
using MailBee.Mime;
using MailBee.Proxy;
using MailBee.Security;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Provides properties and methods for connecting to an IMAP4 server, downloading, searching, and
	/// managing folders and e-mail messages in a user account.
	/// </summary>
	/// <remarks>You can perform the following operations using this class:
	/// <list type="bullet">
	/// <item><description>Download entire messages with body and attachments</description></item>
	/// <item><description>Download message headers (and optionally, the part of message bodies)</description></item>
	/// <item><description>Download message envelopes or any parts or attributes of messages</description></item>
	/// <item><description>Download and manage IMAP4 folders, detect special folders like Drafts or Trash</description></item>
	/// <item><description>Delete messages from the server, examine and set message flags</description></item>
	/// <item><description>Send user-defined commands to the IMAP4 server</description></item>
	/// <item><description>Login to a user account using a number of authentication methods (including secure methods and <see cref="T:MailBee.OAuth2" />)</description></item>
	/// <item><description>Process multiple messages in a batch</description></item>
	/// <item><description>Search messages</description></item>
	/// <item><description>Upload, copy, and move messages between folders</description></item>
	/// <item><description>Collect folder and accounts statistics like number of messages and total size of all messages</description></item>
	/// <item><description>Download entire messages or message headers with a single line of code (using static methods)</description></item>
	/// <item><description>Take advantage of many IMAP4 extensions (QUOTA, IDLE, SORT, UIDPLUS, MOVE, CHILDREN, XLIST, SPECIAL-USE, LITERAL+, and Gmail-specific)</description></item>
	/// <item><description>Work with IMAP4 namespaces (e.g. Public folders)</description></item>
	/// <item><description>Establish secure connection with TLS/SSL enabled IMAP4 server</description></item>
	/// <item><description>Establish connection via a proxy server (SOCKS4, SOCKS5, and HTTP proxy are supported)</description></item>
	/// </list>
	/// </remarks>
	/// <example>This sample connects to an IMAP4 server, logs in using the most secure method
	/// supported by this server, downloads envelopes for the last 10 messages in the inbox, and prints From:, To:, and
	/// Subject: field values for every message into Console, newer messages first.
	/// <code lang="C#">
	/// using System;
	/// using MailBee;
	/// using MailBee.ImapMail;
	///
	/// class Sample
	/// {
	/// 	static void Main(string[] args)
	/// 	{
	/// 		Imap imp = new Imap();
	///
	/// 		// Connect to the server, login and select inbox.
	/// 		imp.Connect("mail.somecompany.com");
	/// 		imp.Login("jdoe@somecompany.com", "secret");
	/// 		imp.SelectFolder("INBOX");
	///
	/// 		string range;
	///
	/// 		// Does the inbox contain at least 10 mails?
	/// 		if (imp.MessageCount &gt;= 10)
	/// 		{
	/// 			// We'll get last 10 mails.
	/// 			range = (imp.MessageCount - 9).ToString() + ":" + "*";
	/// 		}
	/// 		else
	/// 		{
	/// 			// We'll get all mails.
	/// 			range = Imap.AllMessages;
	/// 		}
	///
	/// 		// Get envelopes for the specified messages.
	/// 		EnvelopeCollection envelopes = imp.DownloadEnvelopes(range, false);
	///
	/// 		// Make newer messages be displayed first.
	/// 		envelopes.Reverse();
	///
	/// 		foreach (Envelope env in envelopes)
	/// 		{
	/// 			Console.WriteLine("Message #" + env.MessageNumber);
	/// 			Console.WriteLine("From: " + env.From.ToString());
	/// 			Console.WriteLine("To: " + env.To.ToString());
	/// 			Console.WriteLine("Subject: " + env.Subject);
	/// 			Console.WriteLine();
	/// 		}
	///
	/// 		// Disconnect from the server.
	/// 		imp.Disconnect();
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// Imports System
	/// Imports MailBee
	/// Imports MailBee.ImapMail
	///
	/// Module Sample
	/// 	Sub Main(ByVal args As String())
	/// 		Dim imp As New Imap
	///
	/// 		' Connect to the server, login and select inbox.
	/// 		imp.Connect("mail.somecompany.com")
	/// 		imp.Login("jdoe@somecompany.com", "secret")
	/// 		imp.SelectFolder("INBOX")
	///
	/// 		Dim range As String
	///
	/// 		' Does the inbox contain at least 10 mails?
	/// 		If imp.MessageCount &gt;= 10 Then
	/// 			' We'll get last 10 mails.
	/// 			range = (imp.MessageCount - 9).ToString() &amp; ":" &amp; "*"
	/// 		Else
	/// 			' We'll get all mails.
	/// 			range = Imap.AllMessages
	/// 		End If
	///
	/// 		' Get envelopes for the specified messages.
	/// 		Dim envelopes As EnvelopeCollection = imp.DownloadEnvelopes(range, False)
	///
	/// 		' Make newer messages be displayed first.
	/// 		envelopes.Reverse()
	///
	/// 		For Each env As Envelope In envelopes
	/// 			Console.WriteLine("Message #" &amp; env.MessageNumber)
	/// 			Console.WriteLine("From: " &amp; env.From.ToString())
	/// 			Console.WriteLine("To: " &amp; env.To.ToString())
	/// 			Console.WriteLine("Subject: " &amp; env.Subject)
	/// 			Console.WriteLine()
	/// 		Next
	///
	/// 		' Disconnect from the server.
	/// 		imp.Disconnect()
	/// 	End Sub
	/// End Module
	/// </code>
	/// </example>
	// Token: 0x02000179 RID: 377
	public class Imap : IComponent
	{
		/// <summary>
		/// Creates an instance of <see cref="T:MailBee.ImapMail.Imap" /> class.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET IMAP not licensed.</exception>
		/// <remarks>This overload requires the license key be already set (such as with <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property,
		/// app.config, web.config, or in Windows registry).</remarks>
		/// <overloads>Creates an instance of <see cref="T:MailBee.ImapMail.Imap" /> class.</overloads>
		// Token: 0x06000CEC RID: 3308 RVA: 0x0003337C File Offset: 0x0003237C
		public Imap()
			: this(null)
		{
		}

		/// <summary>
		/// Creates and unlocks an instance of <see cref="T:MailBee.ImapMail.Imap" /> class.
		/// </summary>
		/// <param name="licenseKey">The license key. Can be a null reference (<b>Nothing</b> in Visual Basic) in case
		/// if the product is already unlocked (the license key was specified in app.config, web.config, Windows registry, or
		/// in <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property).</param>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET IMAP not licensed and the supplied license key is invalid.</exception>
		// Token: 0x06000CED RID: 3309 RVA: 0x00033388 File Offset: 0x00032388
		public Imap(string licenseKey)
		{
			this.v = new global::a.f.o(this);
			this.a = false;
			Imap.a(licenseKey);
			this.c = null;
			this.w = false;
			this.b = null;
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
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Disconnect" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CEE RID: 3310 RVA: 0x00033447 File Offset: 0x00032447
		public Task<bool> DisconnectAsync()
		{
			return this.v.my();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Noop" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CEF RID: 3311 RVA: 0x00033454 File Offset: 0x00032454
		public Task<bool> NoopAsync()
		{
			return this.v.mz();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Connect(System.String)" />.
		/// </summary>
		/// <param name="serverName">The name or IP address of the IMAP4 server.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CF0 RID: 3312 RVA: 0x00033461 File Offset: 0x00032461
		public Task<bool> ConnectAsync(string serverName)
		{
			return this.v.t(serverName);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Connect(System.String,System.Int32)" />.
		/// </summary>
		/// <param name="serverName">The name or IP address of the IMAP4 server.</param>
		/// <param name="port">The port on which to communicate with the server. The standard IMAP4 port is 143. For TLS/SSL connections, dedicated port is 993
		/// (however, TLS/SSL connections via regular port are possible too, see <see cref="P:MailBee.ImapMail.Imap.SslMode" /> and <see cref="M:MailBee.ImapMail.Imap.StartTls" /> topics).</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CF1 RID: 3313 RVA: 0x0003346F File Offset: 0x0003246F
		public Task<bool> ConnectAsync(string serverName, int port)
		{
			return this.v.a(serverName, port);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Connect(System.String,System.Int32,System.Net.Sockets.Socket,System.Net.EndPoint)" />.
		/// </summary>
		/// <param name="serverName">The name or IP address of the IMAP4 server.</param>
		/// <param name="port">The port on which to communicate with the server. The standard IMAP4 port is 143. For TLS/SSL connections, dedicated port is 993
		/// (however, TLS/SSL connections via regular port are possible too, see <see cref="P:MailBee.ImapMail.Imap.SslMode" /> and <see cref="M:MailBee.ImapMail.Imap.StartTls" /> topics).</param>
		/// <param name="socketToUse">Usually, a null reference (<b>Nothing</b> in Visual Basic). You can supply your own socket
		/// object here if you wish MailBee to use this object instead of creating a new one (typically,
		/// to fine-tune the WinSock subsystem when you need to deal with thousands of connections). This approach is now obsolete. Subscribe to <see cref="E:MailBee.ImapMail.Imap.SocketCreating" /> event instead.</param>
		/// <param name="localEndPoint">Usually, a null reference. Set it if you need to bind the connection to a certain local IP address/port
		/// to fine-tune the performance under heavy loads. If you supply your own socket object (via <paramref name="socketToUse" /> argument),
		/// make sure you EITHER bind the local end point to this socket object in your own code (and pass a null reference as <paramref name="localEndPoint" /> value) OR
		/// simply pass the local end point as <paramref name="localEndPoint" /> value (not calling <c>socket.Bind</c> in your own code). Also, you can use
		/// no local end point at all. Just make sure you're not binding twice: directly in your code and via passing the local end point to this method.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CF2 RID: 3314 RVA: 0x0003347E File Offset: 0x0003247E
		public Task<bool> ConnectAsync(string serverName, int port, Socket socketToUse, EndPoint localEndPoint)
		{
			return this.v.a(serverName, port, Global.Pipelining, socketToUse, localEndPoint);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.StartTls" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CF3 RID: 3315 RVA: 0x00033495 File Offset: 0x00032495
		public Task<bool> StartTlsAsync()
		{
			return this.v.m0();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" />.
		/// </summary>
		/// <param name="targetName">The Service Principal Name (SPN) of the IMAP4 server. Only used with GSSAPI authentication method.
		/// If an empty string, NTLM method will be used for GSSAPI. If a null reference (<b>Nothing</b> in Visual Basic),
		/// MailBee will autodetect SPN as "IMAP/<i>serverName</i>" and use Kerberos for GSSAPI. If set to a non-empty string, MailBee will also select Kerberos for GSSAPI and use this value as SPN.</param>
		/// <param name="domain">The user account domain on the server. Only used with NTLM and GSSAPI authentication methods. You can leave it a null reference to use the current domain.</param>
		/// <param name="accountName">The user account name on the server (can be empty for NTLM and GSSAPI).</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when logging in a mailbox.</param>
		/// <param name="authOptions">Specifies the options which affect login process.</param>
		/// <param name="authUserDefined">A reference to the instance of user defined authentication method,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if user defined authentication is not used.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CF4 RID: 3316 RVA: 0x000334A2 File Offset: 0x000324A2
		public Task<bool> LoginAsync(string targetName, string domain, string accountName, string password, AuthenticationMethods authMethods, AuthenticationOptions authOptions, SaslMethod authUserDefined)
		{
			return this.v.a(targetName, domain, accountName, password, authMethods, authOptions, authUserDefined);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Login(System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" />.
		/// </summary>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when logging in a mailbox.</param>
		/// <param name="authOptions">Specifies the options which affect login process.</param>
		/// <param name="authUserDefined">A reference to the instance of user defined authentication method,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if user defined authentication is not used.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CF5 RID: 3317 RVA: 0x000334BA File Offset: 0x000324BA
		public Task<bool> LoginAsync(string accountName, string password, AuthenticationMethods authMethods, AuthenticationOptions authOptions, SaslMethod authUserDefined)
		{
			return this.v.a(accountName, password, authMethods, authOptions, authUserDefined);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Login(System.String,System.String,MailBee.AuthenticationMethods)" />.
		/// </summary>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when logging in a mailbox.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CF6 RID: 3318 RVA: 0x000334CE File Offset: 0x000324CE
		public Task<bool> LoginAsync(string accountName, string password, AuthenticationMethods authMethods)
		{
			return this.v.a(accountName, password, authMethods);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Login(System.String,System.String)" />.
		/// </summary>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CF7 RID: 3319 RVA: 0x000334DE File Offset: 0x000324DE
		public Task<bool> LoginAsync(string accountName, string password)
		{
			return this.v.g(accountName, password);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.ExecuteCustomCommand(System.String,System.String)" />.
		/// </summary>
		/// <param name="command">User-defined command text (without line terminator).</param>
		/// <param name="commandID">The ID (tag in IMAP4 terms) which will be prepended to the command text,
		/// or an empty string to let MailBee autogenerate the ID value,
		/// or a null reference (<b>Nothing</b> in Visual Basic) to send command without ID.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CF8 RID: 3320 RVA: 0x000334ED File Offset: 0x000324ED
		public Task<bool> ExecuteCustomCommandAsync(string command, string commandID)
		{
			return this.v.e(command, commandID);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.CreateFolder(System.String)" />.
		/// </summary>
		/// <param name="folderName">The full name of the folder to be created.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CF9 RID: 3321 RVA: 0x000334FC File Offset: 0x000324FC
		public Task<bool> CreateFolderAsync(string folderName)
		{
			return this.v.p(folderName);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.DeleteFolder(System.String)" />.
		/// </summary>
		/// <param name="folderName">The full name of the folder to be deleted.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CFA RID: 3322 RVA: 0x0003350A File Offset: 0x0003250A
		public Task<bool> DeleteFolderAsync(string folderName)
		{
			return this.v.m(folderName);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.RenameFolder(System.String,System.String)" />.
		/// </summary>
		/// <param name="oldName">The full name of the folder to be renamed.</param>
		/// <param name="newName">The new full name of the folder.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CFB RID: 3323 RVA: 0x00033518 File Offset: 0x00032518
		public Task<bool> RenameFolderAsync(string oldName, string newName)
		{
			return this.v.f(oldName, newName);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.SubscribeFolder(System.String)" />.
		/// </summary>
		/// <param name="folderName">The full name of the folder to be subscribed.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CFC RID: 3324 RVA: 0x00033527 File Offset: 0x00032527
		public Task<bool> SubscribeFolderAsync(string folderName)
		{
			return this.v.q(folderName);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.UnsubscribeFolder(System.String)" />.
		/// </summary>
		/// <param name="folderName">The full name of the folder to be unsubscribed.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CFD RID: 3325 RVA: 0x00033535 File Offset: 0x00032535
		public Task<bool> UnsubscribeFolderAsync(string folderName)
		{
			return this.v.o(folderName);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.ExamineFolder(System.String)" />.
		/// </summary>
		/// <param name="folderName">The full name of the folder to be selected.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CFE RID: 3326 RVA: 0x00033543 File Offset: 0x00032543
		public Task<bool> ExamineFolderAsync(string folderName)
		{
			return this.v.h(folderName, true);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" />.
		/// </summary>
		/// <param name="folderName">The full name of the folder to be selected.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000CFF RID: 3327 RVA: 0x00033552 File Offset: 0x00032552
		public Task<bool> SelectFolderAsync(string folderName)
		{
			return this.v.h(folderName, false);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Close(System.Boolean)" />.
		/// </summary>
		/// <param name="expungeDeleted">If <b>true</b>, the messages marked as deleted will be permanently removed from the folder.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D00 RID: 3328 RVA: 0x00033561 File Offset: 0x00032561
		public Task<bool> CloseAsync(bool expungeDeleted)
		{
			return this.v.g(expungeDeleted);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Close" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D01 RID: 3329 RVA: 0x0003356F File Offset: 0x0003256F
		public Task<bool> CloseAsync()
		{
			return this.v.g(true);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Expunge(System.String,System.Boolean)" />.
		/// </summary>
		/// <param name="uidSet">The comma-separated list of UIDs of the messages to be deleted, or a null reference
		/// (<b>Nothing</b> in Visual Basic) if all messages marked as deleted should be removed.</param>
		/// <param name="forceUidExpunge">If <b>true</b> and <paramref name="uidSet" /> is not a null reference, allows
		/// MailBee to use UID EXPUNGE command only to expunge the messages. If <b>false</b>, MailBee is allowed to
		/// simulate UID EXPUNGE using standard commands if UID EXPUNGE is not supported by the server.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D02 RID: 3330 RVA: 0x0003357D File Offset: 0x0003257D
		public Task<bool> ExpungeAsync(string uidSet, bool forceUidExpunge)
		{
			return this.v.i(uidSet, forceUidExpunge);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Expunge" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D03 RID: 3331 RVA: 0x0003358C File Offset: 0x0003258C
		public Task<bool> ExpungeAsync()
		{
			return this.ExpungeAsync(null, false);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.GetFolderStatus(System.String)" />.
		/// </summary>
		/// <param name="folderName">The full name of the folder for which to get the status information.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <see cref="T:MailBee.ImapMail.FolderStatus" /> object if the status information was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D04 RID: 3332 RVA: 0x00033596 File Offset: 0x00032596
		public Task<FolderStatus> GetFolderStatusAsync(string folderName)
		{
			return this.v.r(folderName);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.GetFolderQuota(System.String)" />.
		/// </summary>
		/// <param name="folderName">The full name of the folder for which to get the quota.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <see cref="T:MailBee.ImapMail.FolderQuota" /> object if the quota information was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D05 RID: 3333 RVA: 0x000335A4 File Offset: 0x000325A4
		public Task<FolderQuota> GetFolderQuotaAsync(string folderName)
		{
			return this.v.n(folderName);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.GetAccountQuota" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <see cref="T:MailBee.ImapMail.FolderQuota" /> object if the quota information was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D06 RID: 3334 RVA: 0x000335B2 File Offset: 0x000325B2
		public Task<FolderQuota> GetAccountQuotaAsync()
		{
			return this.GetFolderQuotaAsync(string.Empty);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean,System.String,System.String)" />.
		/// </summary>
		/// <param name="subscribedOnly">If <b>true</b>, only subscribed folders will be downloaded; otherwise, all the folders.</param>
		/// <param name="parentFolderName">The full name of the folder which subfolders must be downloaded, or a null reference (<b>Nothing</b> in Visual Basic) to download all the folders.</param>
		/// <param name="pattern">The exact or wildcard name (relative to <paramref name="parentFolderName" />) of the folder or folders to be downloaded, or a null reference (<b>Nothing</b> in Visual Basic) to download all the folders.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <see cref="T:MailBee.ImapMail.FolderCollection" /> object if the folder list was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D07 RID: 3335 RVA: 0x000335BF File Offset: 0x000325BF
		public Task<FolderCollection> DownloadFoldersAsync(bool subscribedOnly, string parentFolderName, string pattern)
		{
			return this.v.d(subscribedOnly, parentFolderName, pattern);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean)" />.
		/// </summary>
		/// <param name="subscribedOnly">If <b>true</b>, only subscribed folders will be downloaded; otherwise, all the folders.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <see cref="T:MailBee.ImapMail.FolderCollection" /> object if the folder list was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D08 RID: 3336 RVA: 0x000335CF File Offset: 0x000325CF
		public Task<FolderCollection> DownloadFoldersAsync(bool subscribedOnly)
		{
			return this.DownloadFoldersAsync(subscribedOnly, null, null);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.DownloadFolders" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <see cref="T:MailBee.ImapMail.FolderCollection" /> object if the folder list was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D09 RID: 3337 RVA: 0x000335DA File Offset: 0x000325DA
		public Task<FolderCollection> DownloadFoldersAsync()
		{
			return this.DownloadFoldersAsync(false);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />.
		/// </summary>
		/// <param name="returnUids">If <b>true</b>, search results will be returned as <see cref="T:MailBee.ImapMail.UidCollection" />; otherwise, as
		/// <see cref="T:MailBee.ImapMail.MessageNumberCollection" />.</param>
		/// <param name="searchCondition">Search expression in IMAP4 language, or a null reference (<b>Nothing</b> in Visual Basic) to make
		/// the method return all messages in the folder.</param>
		/// <param name="charset">Charset used in <paramref name="searchCondition" />, or a null reference to use US-ASCII setting.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <see cref="T:MailBee.ImapMail.UidCollection" /> or <see cref="T:MailBee.ImapMail.MessageNumberCollection" /> object if the command succeeded; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <example>
		/// This WinForms example gets UIDs of all unseen messages in the inbox. The sample requires <i>button1</i> control on the form and <i>MailBee.ImapMail</i> namespace imported.
		/// <code lang="C#">
		/// public partial class Form1 : Form
		/// {
		/// 	public Form1()
		/// 	{
		/// 		InitializeComponent();
		/// 	}
		///
		/// 	private async void button1_Click(object sender, EventArgs e)
		/// 	{
		/// 		Imap imp = new Imap();
		/// 		await imp.ConnectAsync("mail.afterlogic.com");
		/// 		await imp.LoginAsync("test@afterlogic.com", "secret");
		/// 		await imp.SelectFolderAsync("Inbox");
		/// 		UidCollection uids = (UidCollection) await imp.SearchAsync(true, "unseen", null);
		/// 		await imp.DisconnectAsync();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Public Class Form1
		/// 	Private Async Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
		/// 		Dim imp As New Imap
		/// 		Await imp.ConnectAsync("mail.afterlogic.com")
		/// 		Await imp.LoginAsync("test@afterlogic.com", "secret")
		/// 		Await imp.SelectFolderAsync("Inbox")
		/// 		Dim uids As UidCollection = CType(Await imp.SearchAsync(True, "unseen", Nothing), UidCollection)
		/// 		Await imp.DisconnectAsync()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000D0A RID: 3338 RVA: 0x000335E3 File Offset: 0x000325E3
		public Task<MessageIndexCollection> SearchAsync(bool returnUids, string searchCondition, string charset)
		{
			return this.v.c(returnUids, searchCondition, charset, null);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Search" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <see cref="T:MailBee.ImapMail.UidCollection" /> object if the command succeeded; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D0B RID: 3339 RVA: 0x000335F4 File Offset: 0x000325F4
		public Task<UidCollection> SearchAsync()
		{
			Imap.a a;
			a.c = this;
			a.b = AsyncTaskMethodBuilder<UidCollection>.Create();
			a.a = -1;
			AsyncTaskMethodBuilder<UidCollection> asyncTaskMethodBuilder = a.b;
			asyncTaskMethodBuilder.Start<Imap.a>(ref a);
			return a.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.SortedSearch(System.Boolean,System.String,System.String,System.String)" />.
		/// </summary>
		/// <param name="returnUids">If <b>true</b>, search results will be returned as <see cref="T:MailBee.ImapMail.UidCollection" />; otherwise, as
		/// <see cref="T:MailBee.ImapMail.MessageNumberCollection" />.</param>
		/// <param name="searchCondition">Search expression in IMAP4 language, or a null reference (<b>Nothing</b> in Visual Basic) to make
		/// the method return all messages in the folder.</param>
		/// <param name="charset">Charset used in <paramref name="searchCondition" />, or a null reference to use US-ASCII setting.</param>
		/// <param name="orderBy">Sorting order expression in IMAP4 language, or a null reference (<b>Nothing</b> in Visual Basic) to make
		/// the method downgrade to the regular <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <see cref="T:MailBee.ImapMail.UidCollection" /> or <see cref="T:MailBee.ImapMail.MessageNumberCollection" /> object if the command succeeded; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D0C RID: 3340 RVA: 0x00033639 File Offset: 0x00032639
		public Task<MessageIndexCollection> SortedSearchAsync(bool returnUids, string searchCondition, string charset, string orderBy)
		{
			return this.v.c(returnUids, searchCondition, charset, orderBy);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="parts">Specifies which message elements or attributes to download.</param>
		/// <param name="bodyPreviewSize">If <paramref name="parts" /> includes <see cref="F:MailBee.ImapMail.EnvelopeParts.MessagePreview" /> flag, specifies
		/// the length of the message body section (in bytes) to be downloaded in addition to the message header section; if 0, only the message header
		/// is downloaded; if -1 or -2, the entire message is downloaded. -1 is the only option which also sets Seen flag marking the message as read.</param>
		/// <param name="extraHeaders">The array of names of message headers to be downloaded, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if additional headers are not needed.</param>
		/// <param name="extraItems">The array of additional FETCH request items to download, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if additional FETCH items are not needed.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <see cref="T:MailBee.ImapMail.EnvelopeCollection" /> object if message envelopes were downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D0D RID: 3341 RVA: 0x0003364B File Offset: 0x0003264B
		public Task<EnvelopeCollection> DownloadEnvelopesAsync(string messageIndexSet, bool indexIsUid, EnvelopeParts parts, int bodyPreviewSize, string[] extraHeaders, string[] extraItems)
		{
			return this.v.c(messageIndexSet, indexIsUid, parts, bodyPreviewSize, extraHeaders, extraItems);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32)" />.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="parts">Specifies which message elements or attributes to download.</param>
		/// <param name="bodyPreviewSize">If <paramref name="parts" /> includes <see cref="F:MailBee.ImapMail.EnvelopeParts.MessagePreview" /> flag, specifies
		/// the length of the message body section (in bytes) to be downloaded in addition to the message header section; if 0, only the message header
		/// is downloaded; if -1 or -2, the entire message is downloaded. -1 is the only option which also sets Seen flag marking the message as read.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <see cref="T:MailBee.ImapMail.EnvelopeCollection" /> object if message envelopes were downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D0E RID: 3342 RVA: 0x00033661 File Offset: 0x00032661
		public Task<EnvelopeCollection> DownloadEnvelopesAsync(string messageIndexSet, bool indexIsUid, EnvelopeParts parts, int bodyPreviewSize)
		{
			return this.DownloadEnvelopesAsync(messageIndexSet, indexIsUid, parts, bodyPreviewSize, null, null);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean)" />.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <see cref="T:MailBee.ImapMail.EnvelopeCollection" /> object if message envelopes were downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D0F RID: 3343 RVA: 0x00033670 File Offset: 0x00032670
		public Task<EnvelopeCollection> DownloadEnvelopesAsync(string messageIndexSet, bool indexIsUid)
		{
			return this.DownloadEnvelopesAsync(messageIndexSet, indexIsUid, EnvelopeParts.MailBeeEnvelope, 0);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessage(System.Int64,System.Boolean)" />.
		/// </summary>
		/// <param name="messageIndex">The ordinal position or UID of the message in the currently selected folder
		/// (for ordinal message numbers, can be negative, i.e. -1 denotes the last e-mail in the folder).</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndex" /> is treated as UID; otherwise, as ordinal message number.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// On success, the value of <i>TResult</i> parameter is a <see cref="T:MailBee.Mime.MailMessage" /> object containing the entire message, including
		/// the message header, all the body parts and attachments; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D10 RID: 3344 RVA: 0x0003367D File Offset: 0x0003267D
		public Task<MailMessage> DownloadEntireMessageAsync(long messageIndex, bool indexIsUid)
		{
			return this.v.c(messageIndex, indexIsUid, this.SetSeenForEntireMessages ? (-1) : (-2));
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopesEx(System.Int64[],System.Boolean,MailBee.ImapMail.EnvelopeParts[],System.Int32[],System.String[][],System.String[][])" />.
		/// </summary>
		/// <param name="messageIndices">The array of UIDs or message numbers of the messages to be fetched.</param>
		/// <param name="indicesAreUids">If <b>true</b>, <paramref name="messageIndices" /> holds UIDs; otherwise, ordinal message numbers.</param>
		/// <param name="parts">For every message to be fetched, denotes its <see cref="T:MailBee.ImapMail.EnvelopeParts" /> to be requested. If a null reference (<b>Nothing</b> in Visual Basic), MailBee will use <see cref="F:MailBee.ImapMail.EnvelopeParts.Uid" /> for all messages.</param>
		/// <param name="bodyPreviewSizes">For every message to be fetched, denotes how many bytes of the raw body part to download in addition to the raw header part. If a null reference, MailBee will use 0 for all messages.</param>
		/// <param name="extraHeaders">For every message to be fetched, denotes its extra MIME headers to be requested. If a null reference MailBee will not request any additional headers for any messages.</param>
		/// <param name="extraItems">For every message to be fetched, denotes its extra items to be requested. If a null reference MailBee will not request any additional items for any messages.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <see cref="T:MailBee.ImapMail.EnvelopeCollection" /> object if message envelopes were downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D11 RID: 3345 RVA: 0x00033699 File Offset: 0x00032699
		public Task<EnvelopeCollection> DownloadEnvelopesExAsync(long[] messageIndices, bool indicesAreUids, EnvelopeParts[] parts, int[] bodyPreviewSizes, string[][] extraHeaders, string[][] extraItems)
		{
			return this.v.c(messageIndices, indicesAreUids, parts, bodyPreviewSizes, extraHeaders, extraItems);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessages(System.String,System.Boolean)" />.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <returns>On success, the value of <i>TResult</i> parameter is a <see cref="T:MailBee.Mime.MailMessageCollection" /> containing the downloaded messages;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D12 RID: 3346 RVA: 0x000336AF File Offset: 0x000326AF
		public Task<MailMessageCollection> DownloadEntireMessagesAsync(string messageIndexSet, bool indexIsUid)
		{
			return this.v.c(messageIndexSet, indexIsUid, this.SetSeenForEntireMessages ? (-1) : (-2));
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.DownloadMessageHeaders(System.String,System.Boolean)" />.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// On success, the value of <i>TResult</i> parameter is a <see cref="T:MailBee.Mime.MailMessageCollection" /> containing the downloaded messages;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D13 RID: 3347 RVA: 0x000336CB File Offset: 0x000326CB
		public Task<MailMessageCollection> DownloadMessageHeadersAsync(string messageIndexSet, bool indexIsUid)
		{
			return this.v.c(messageIndexSet, indexIsUid, 0);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.GetFolderSize" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// On success, the value of <i>TResult</i> parameter is the total size occupied by all messages in this folder; otherwise, -1.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D14 RID: 3348 RVA: 0x000336DB File Offset: 0x000326DB
		public Task<long> GetFolderSizeAsync()
		{
			return this.v.q();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.GetNamespaces" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is
		/// <see cref="T:MailBee.ImapMail.ImapNamespaceCollectionSet" /> object if the namespaces information was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D15 RID: 3349 RVA: 0x000336E8 File Offset: 0x000326E8
		public Task<ImapNamespaceCollectionSet> GetNamespacesAsync()
		{
			return this.v.t();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" />.
		/// </summary>
		/// <param name="msg">A reference to the <see cref="T:MailBee.Mime.MailMessage" /> object representing the message to be uploaded.</param>
		/// <param name="folderName">The full name of the folder to upload the message to.</param>
		/// <param name="flags">The string containing the message flags (in IMAP4 format) to be assigned to the message, or a null reference (<b>Nothing</b> in Visual Basic) to
		/// set default flags at the discretion of the server.</param>
		/// <param name="dateTimeString">The string containing datetime (in IMAP4 format) to be assigned to the INTERNALDATE attribute of the message
		/// (the date of receiving the message by the server), or a null reference to let the server assign its current datetime value.</param>
		/// <param name="batchMode">If <b>true</b> and LITERAL+ extension is supported by the server, the message will be
		/// uploaded in a single network operation; otherwise, in two operations.</param>
		/// <param name="result">A reference to the <see cref="T:MailBee.ImapMail.UidPlusResult" /> object to be filled with the outcome
		/// of the upload operation reported by UIDPLUS enabled server (the outcome includes the UID assigned to the uploaded message and the UIDVALIDITY of the folder the message was uploaded to),
		/// or a null reference if the application does not need this information.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D16 RID: 3350 RVA: 0x000336F5 File Offset: 0x000326F5
		public Task<bool> UploadMessageAsync(MailMessage msg, string folderName, string flags, string dateTimeString, bool batchMode, UidPlusResult result)
		{
			return this.v.c(msg, folderName, flags, dateTimeString, batchMode, result);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String)" />.
		/// </summary>
		/// <param name="msg">A reference to the <see cref="T:MailBee.Mime.MailMessage" /> object representing the message to be uploaded.</param>
		/// <param name="folderName">The full name of the folder to upload the message to.</param>
		/// <param name="flags">The string containing the message flags (in IMAP4 format) to be assigned to the message, or a null reference (<b>Nothing</b> in Visual Basic) to
		/// set default flags at the discretion of the server.</param>
		/// <param name="dateTimeString">The string containing datetime (in IMAP4 format) to be assigned to the INTERNALDATE attribute of the message
		/// (the date of receiving the message by the server), or a null reference to let the server assign its current datetime value.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D17 RID: 3351 RVA: 0x0003370B File Offset: 0x0003270B
		public Task<bool> UploadMessageAsync(MailMessage msg, string folderName, string flags, string dateTimeString)
		{
			return this.UploadMessageAsync(msg, folderName, flags, dateTimeString, true, null);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.DateTime)" />.
		/// </summary>
		/// <param name="msg">A reference to the <see cref="T:MailBee.Mime.MailMessage" /> object representing the message to be uploaded.</param>
		/// <param name="folderName">The full name of the folder to upload the message to.</param>
		/// <param name="flags">The string containing the message flags (in IMAP4 format) to be assigned to the message, or a null reference (<b>Nothing</b> in Visual Basic) to
		/// set default flags at the discretion of the server.</param>
		/// <param name="dt">The datetime to be assigned to the INTERNALDATE attribute of the message
		/// (the date of receiving the message by the server). If <see cref="F:System.DateTime.MinValue" />, the server will assign this date itself.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D18 RID: 3352 RVA: 0x0003371A File Offset: 0x0003271A
		public Task<bool> UploadMessageAsync(MailMessage msg, string folderName, string flags, DateTime dt)
		{
			return this.UploadMessageAsync(msg, folderName, flags, (dt == DateTime.MinValue) ? null : ImapUtils.GetImapDateTimeString(dt));
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,MailBee.ImapMail.SystemMessageFlags)" />.
		/// </summary>
		/// <param name="msg">A reference to the <see cref="T:MailBee.Mime.MailMessage" /> object representing the message to be uploaded.</param>
		/// <param name="folderName">The full name of the folder to upload the message to.</param>
		/// <param name="systemFlags">A set of flags to be assigned to the message.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D19 RID: 3353 RVA: 0x0003373D File Offset: 0x0003273D
		public Task<bool> UploadMessageAsync(MailMessage msg, string folderName, SystemMessageFlags systemFlags)
		{
			return this.UploadMessageAsync(msg, folderName, MessageFlagSet.SystemFlagsToString(systemFlags), DateTime.Now);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String)" />.
		/// </summary>
		/// <param name="msg">A reference to the <see cref="T:MailBee.Mime.MailMessage" /> object representing the message to be uploaded.</param>
		/// <param name="folderName">The full name of the folder to upload the message to.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D1A RID: 3354 RVA: 0x00033752 File Offset: 0x00032752
		public Task<bool> UploadMessageAsync(MailMessage msg, string folderName)
		{
			return this.UploadMessageAsync(msg, folderName, null, DateTime.Now);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.DeleteMessages(System.String,System.Boolean)" />.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D1B RID: 3355 RVA: 0x00033762 File Offset: 0x00032762
		public Task<bool> DeleteMessagesAsync(string messageIndexSet, bool indexIsUid)
		{
			return this.v.g(messageIndexSet, indexIsUid);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.SetMessageFlags(System.String,System.Boolean,System.String,MailBee.ImapMail.MessageFlagAction,System.Boolean)" />.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="flags">The string containing IMAP4 flags to be set or reset.</param>
		/// <param name="action">The action to perform with the specified flags (set, reset, etc).</param>
		/// <param name="silentMode">If <b>true</b>, the server will NOT respond with the new values of flags of the affected messages;
		/// otherwise, the server will produce a series of untagged FETCH responses containing the updated flag lists of affected messages.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D1C RID: 3356 RVA: 0x00033771 File Offset: 0x00032771
		public Task<bool> SetMessageFlagsAsync(string messageIndexSet, bool indexIsUid, string flags, MessageFlagAction action, bool silentMode)
		{
			return this.v.c(messageIndexSet, indexIsUid, flags, action, silentMode);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.SetMessageFlags(System.String,System.Boolean,MailBee.ImapMail.SystemMessageFlags,MailBee.ImapMail.MessageFlagAction)" />.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="systemFlags">A set of flags to be set or reset.</param>
		/// <param name="action">The action to perform with the specified flags (set, reset, etc).</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D1D RID: 3357 RVA: 0x00033785 File Offset: 0x00032785
		public Task<bool> SetMessageFlagsAsync(string messageIndexSet, bool indexIsUid, SystemMessageFlags systemFlags, MessageFlagAction action)
		{
			return this.SetMessageFlagsAsync(messageIndexSet, indexIsUid, global::a.f.b.a(systemFlags), action, true);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.CopyMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" />.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="targetFolderName">The full name of the destination folder.</param>
		/// <param name="result">A reference to the <see cref="T:MailBee.ImapMail.UidPlusResult" /> object to be filled with the outcome
		/// of the copy operation reported by UIDPLUS enabled server (the outcome includes the UIDs
		/// of the source messages being copied, the UIDs assigned to the copied messages in
		/// the destination folder, and the UIDVALIDITY of the destination folder),
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the application does not need this information.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D1E RID: 3358 RVA: 0x00033798 File Offset: 0x00032798
		public Task<bool> CopyMessagesAsync(string messageIndexSet, bool indexIsUid, string targetFolderName, UidPlusResult result)
		{
			return this.v.f(messageIndexSet, indexIsUid, targetFolderName, result);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.CopyMessages(System.String,System.Boolean,System.String)" />.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="targetFolderName">The full name of the destination folder.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D1F RID: 3359 RVA: 0x000337AA File Offset: 0x000327AA
		public Task<bool> CopyMessagesAsync(string messageIndexSet, bool indexIsUid, string targetFolderName)
		{
			return this.CopyMessagesAsync(messageIndexSet, indexIsUid, targetFolderName, null);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.MoveMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" />.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="targetFolderName">The full name of the destination folder.</param>
		/// <param name="result">A reference to the <see cref="T:MailBee.ImapMail.UidPlusResult" /> object to be filled with the outcome
		/// of the move operation reported by UIDPLUS enabled server (the outcome includes the UIDs
		/// of the source messages being moved, the UIDs assigned to the moved messages in
		/// the destination folder, and the UIDVALIDITY of the destination folder),
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the application does not need this information.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D20 RID: 3360 RVA: 0x000337B6 File Offset: 0x000327B6
		public Task<bool> MoveMessagesAsync(string messageIndexSet, bool indexIsUid, string targetFolderName, UidPlusResult result)
		{
			return this.v.e(messageIndexSet, indexIsUid, targetFolderName, result);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.MoveMessages(System.String,System.Boolean,System.String)" />.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="targetFolderName">The full name of the destination folder.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D21 RID: 3361 RVA: 0x000337C8 File Offset: 0x000327C8
		public Task<bool> MoveMessagesAsync(string messageIndexSet, bool indexIsUid, string targetFolderName)
		{
			return this.MoveMessagesAsync(messageIndexSet, indexIsUid, targetFolderName, null);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.ImapMail.Imap.Idle" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>You can find an advanced sample at <a href="http://www.afterlogic.com/files/IdleAsyncSample.zip">http://www.afterlogic.com/files/IdleAsyncSample.zip</a>.</remarks>
		// Token: 0x06000D22 RID: 3362 RVA: 0x000337D4 File Offset: 0x000327D4
		public Task<bool> IdleAsync()
		{
			return this.v.aj();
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
		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000D23 RID: 3363 RVA: 0x000337E1 File Offset: 0x000327E1
		// (set) Token: 0x06000D24 RID: 3364 RVA: 0x000337ED File Offset: 0x000327ED
		[Obsolete("This property is obsolete. Use MailBee.Global.LicenseKey instead.")]
		public static string LicenseKey
		{
			get
			{
				return Resources.Instance.LicenseKeyIsWriteOnlyWarning;
			}
			set
			{
				Global.u = bn.a(value, typeof(Imap));
			}
		}

		/// <summary>
		/// Gets the number of days left to the date of the trial license key expiration.
		/// </summary>
		/// <value>An integer value indicating the number of days left to the date of
		/// the trial license key expiration, or -1 if the permanent license key is used.</value>
		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x00033804 File Offset: 0x00032804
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
		/// MailBee to determine the appropriate marshaling object automatically.</value>
		/// <remarks>Usually, you do not need to set this property because MailBee can
		/// automatically marshal events to proper threads.</remarks>
		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x00033810 File Offset: 0x00032810
		// (set) Token: 0x06000D27 RID: 3367 RVA: 0x00033822 File Offset: 0x00032822
		public ISynchronizeInvoke SynchronizingObject
		{
			get
			{
				return this.v.bp().d();
			}
			set
			{
				this.v.bp().a(value);
			}
		}

		/// <summary>
		/// Gets the version of the MailBee assembly.
		/// </summary>
		/// <value>A string which contains the version of the MailBee assembly in
		/// MajorVersion.MinorVersion.Revision.Build format.</value>
		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00033835 File Offset: 0x00032835
		public string Version
		{
			get
			{
				return Global.Version;
			}
		}

		/// <summary>
		/// Closes all opened network connections (if any) and releases any used system resources.
		/// </summary>
		/// <remarks>Usually, the developer does not need to call this method. It's recommended
		/// to call <see cref="M:MailBee.ImapMail.Imap.Disconnect" /> method to close the connections and free the resources.</remarks>
		// Token: 0x06000D29 RID: 3369 RVA: 0x0003383C File Offset: 0x0003283C
		public void Dispose()
		{
			this.Dispose(true);
		}

		/// <summary>
		/// When overridden in a derived class, must release unmanaged and optionally managed
		/// resources used by the component.
		/// </summary>
		/// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
		/// <b>false</b> to release only unmanaged resources.</param>
		/// <remarks>If the derived class does not use any additional resources, this method
		/// does not need to be overridden. If, however, it's overridden, the developer must also
		/// call <see cref="M:MailBee.ImapMail.Imap.Dispose" /> method of the base class.</remarks>
		// Token: 0x06000D2A RID: 3370 RVA: 0x00033845 File Offset: 0x00032845
		protected virtual void Dispose(bool disposing)
		{
			if (!this.w)
			{
				if (disposing)
				{
					this.v.bo();
					if (this.b != null)
					{
						this.b(this, EventArgs.Empty);
					}
				}
				this.w = true;
			}
		}

		/// <summary>
		/// Occurs after the component was disposed.
		/// </summary>
		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06000D2B RID: 3371 RVA: 0x00033880 File Offset: 0x00032880
		// (remove) Token: 0x06000D2C RID: 3372 RVA: 0x000338B8 File Offset: 0x000328B8
		public event EventHandler Disposed
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = this.b;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler eventHandler3 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.b, eventHandler3, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = this.b;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler eventHandler3 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.b, eventHandler3, eventHandler2);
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
		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x000338ED File Offset: 0x000328ED
		// (set) Token: 0x06000D2E RID: 3374 RVA: 0x000338F5 File Offset: 0x000328F5
		public virtual ISite Site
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

		// Token: 0x06000D2F RID: 3375 RVA: 0x000338FE File Offset: 0x000328FE
		internal bool o()
		{
			return this.d != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.ErrorOccurred" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.ErrorOccurred" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D30 RID: 3376 RVA: 0x00033909 File Offset: 0x00032909
		protected internal void OnErrorOccurred(ErrorEventArgs args)
		{
			this.v.bp().a(this.d, this, args);
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x00033923 File Offset: 0x00032923
		internal bool r()
		{
			return this.e != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.LogNewEntry" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.LogNewEntry" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D32 RID: 3378 RVA: 0x0003392E File Offset: 0x0003292E
		protected internal void OnLogNewEntry(LogNewEntryEventArgs args)
		{
			this.v.bp().a(this.e, this, args);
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
		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x00033948 File Offset: 0x00032948
		public bool IsBusy
		{
			get
			{
				return this.v.bc();
			}
		}

		/// <summary>
		/// Forces MailBee to cancel all pending operations and close all opened connections
		/// as soon as possible.
		/// <seealso cref="P:MailBee.ImapMail.Imap.IsAborted" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.ResetState" />
		/// </summary>
		/// <remarks>
		/// <para>A method which was in progress when <see cref="M:MailBee.ImapMail.Imap.Abort" /> method has been called
		/// will throw <see cref="T:MailBee.MailBeeUserAbortException" />
		/// (unless <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is not <b>false</b>).
		/// If the component was not doing any work at the moment (<see cref="P:MailBee.ImapMail.Imap.IsBusy" /> was <b>false</b>),
		/// the connection is aborted but no exception is thrown.</para>
		/// <para>This method tries to abort the current network operation immediately, which works for all cases except of
		/// resolving a domain name into IP address. Due to .NET framework limitations, this operation cannot be aborted.
		/// Thus, sometimes you may experience a several seconds delay between calling this method and getting <see cref="T:MailBee.MailBeeUserAbortException" />
		/// (the time needed for DNS resolve to complete).</para>
		/// <note>No events will be raised after this method has been called.</note>
		/// To restore the component from the aborted state, the developer can use <see cref="M:MailBee.ImapMail.Imap.ResetState" />
		/// method.
		/// </remarks>
		// Token: 0x06000D34 RID: 3380 RVA: 0x00033955 File Offset: 0x00032955
		public void Abort()
		{
			this.v.bd();
		}

		/// <summary>
		/// Waits until the currently running (if any) asynchronous method is finished.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException"><see cref="P:MailBee.ImapMail.Imap.RaiseEventsViaMessageLoop" /> is <b>true</b></exception>
		/// <remarks>This method should only be used in WinForms applications in the scenarios when the application message loop
		/// is blocked and events raised by asynchronous methods get no chance to be processed.
		/// <note type="caution"><see cref="P:MailBee.ImapMail.Imap.RaiseEventsViaMessageLoop" /> property
		/// must be set to <b>false</b> prior to using this method. This is required in order
		/// to switch event marshaling mechanism from sending events to the application message loop
		/// to the internal thread-independent event processor.</note>
		/// <para>Usually, when the developer uses asynchronous methods which might raise events,
		/// it's not possible to use methods like <see cref="M:System.Threading.WaitHandle.WaitOne(System.Int32,System.Boolean)" />,
		/// since they would block the message loop and thus prevent events (which are raised
		/// on the message loop thread) from getting processed. <see cref="M:MailBee.ImapMail.Imap.Wait" /> method provides an alternative
		/// approach which addresses the problem.</para>
		/// <para>Another alternative (in WinForms application) to using <see cref="M:MailBee.ImapMail.Imap.Wait" /> method
		/// is to never block the application message loop. See <see cref="M:MailBee.ImapMail.Imap.BeginExecuteCustomCommand(System.String,System.String,System.AsyncCallback,System.Object)" />
		/// method for the code example.</para>
		/// <note>In many cases, it's easier not to use events at all but derive a new class from
		/// <see cref="T:MailBee.ImapMail.Imap" /> class and override corresponding <i>OnEventName</i> method in order
		/// to get the developer-supplied code executed. See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method
		/// documentation for more information.</note>
		/// </remarks>
		// Token: 0x06000D35 RID: 3381 RVA: 0x00033962 File Offset: 0x00032962
		[Obsolete("This method is obsolete in .NET 4.5+.")]
		public void Wait()
		{
			this.v.bg();
		}

		/// <summary>
		/// Waits the completion of the currently running (if any) asynchronous method
		/// for the specified amount of time.
		/// </summary>
		/// <param name="timeoutInterval">The amount of time (in milliseconds) the method will wait
		/// completion of the currently running asynchronous method before returning <b>false</b>.</param>
		/// <returns><b>true</b> if the asynchronous method has finished execution during the specified
		/// amount of time, <b>false</b> if it's still running.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException"><see cref="P:MailBee.ImapMail.Imap.RaiseEventsViaMessageLoop" /> is <b>true</b></exception>
		/// <remarks>
		/// <note>.NET 4.5+ apps should use XXXAsync methods which can be awaited. The current method is suitable for BeginXXX/EndXXX methods only which
		/// are now deprecated.</note>
		/// This method should only be used in WinForms applications in the scenarios when the application message loop
		/// is blocked and events raised by asynchronous methods get no chance to be processed.
		/// <note type="caution"><see cref="P:MailBee.ImapMail.Imap.RaiseEventsViaMessageLoop" /> property
		/// must be set to <b>false</b> prior to using this method. This is required in order
		/// to switch event marshaling mechanism from sending events to the application message loop
		/// to the internal thread-independent event processor.</note>
		/// Usually, when the developer wants to use asynchronous methods which might raise events
		/// in a WinForm application,
		/// it's not possible to use methods like <see cref="M:System.Threading.WaitHandle.WaitOne(System.Int32,System.Boolean)" />,
		/// since they would block the message loop and thus prevent events (which are raised
		/// on the message loop thread) from getting processed. <see cref="M:MailBee.ImapMail.Imap.Wait" /> method provides an alternative
		/// approach which addresses the problem.
		/// <note>The developer can also use this method with <paramref name="timeoutInterval" /> set to 0 in
		/// order to process currently pending MailBee events. This is useful if some lengthy work
		/// is performed on the message loop thread, and the developer wants to periodically
		/// let MailBee events get processed and then continue the lengthy work without waiting
		/// for the completion of the asynchronous method. See <see cref="M:MailBee.ImapMail.Imap.BeginConnect(System.String,System.Int32,System.Net.Sockets.Socket,System.Net.EndPoint,System.AsyncCallback,System.Object)" /> method
		/// for examples.</note>
		/// Another alternative (in WinForms application) to using <see cref="M:MailBee.ImapMail.Imap.Wait" /> method
		/// is to never block the application message loop. See <see cref="M:MailBee.ImapMail.Imap.BeginExecuteCustomCommand(System.String,System.String,System.AsyncCallback,System.Object)" />
		/// method for the code example.
		/// <note>In many cases, it's easier not to use events at all but derive a new class from
		/// <see cref="T:MailBee.ImapMail.Imap" /> class and override corresponding <i>OnEventName</i> method in order
		/// to get the developer-supplied code executed. See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method
		/// documentation for more information.</note> 
		/// </remarks>
		// Token: 0x06000D36 RID: 3382 RVA: 0x0003396F File Offset: 0x0003296F
		[Obsolete("This method is obsolete in .NET 4.5+.")]
		public bool Wait(int timeoutInterval)
		{
			return this.v.g(timeoutInterval);
		}

		/// <summary>
		/// Indicates whether <see cref="M:MailBee.ImapMail.Imap.Abort" /> method has been called for the component.
		/// </summary>
		/// <value><b>true</b> if <see cref="M:MailBee.ImapMail.Imap.Abort" /> method has already been called;
		/// otherwise, <b>false</b>. The default value is <b>false</b>.</value>
		/// <remarks>
		/// <para>In aborted state, the component does not raise any events, and most methods, if called,
		/// will immediately return an error or throw an exception.</para>
		/// <para><see cref="M:MailBee.ImapMail.Imap.ResetState" /> method can be used to restore the component
		/// back to operational state.</para>
		/// </remarks>
		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x0003397D File Offset: 0x0003297D
		public bool IsAborted
		{
			get
			{
				return this.v.bf();
			}
		}

		/// <summary>
		/// Returns a textual description of the last occurred error.
		/// </summary>
		/// <returns>A string value containing a textual description of the last occurred error.</returns>
		/// <remarks>Error descriptions can be localized or edited by deriving from <see cref="T:MailBee.Resources" />
		/// class.</remarks>
		// Token: 0x06000D38 RID: 3384 RVA: 0x0003398A File Offset: 0x0003298A
		public string GetErrorDescription()
		{
			return this.v.l1();
		}

		/// <summary>
		/// Gets a numeric code of the last error.
		/// </summary>
		/// <value>An integer value containing a numeric code of the last error. The default value is 0.</value>
		/// <remarks>The error code is one of constants defined in <see cref="T:MailBee.ErrorCodes" /> class.</remarks>
		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x00033997 File Offset: 0x00032997
		public int LastResult
		{
			get
			{
				return this.v.l2();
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
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		/// imp.Log.Enabled = true;
		/// imp.Log.Filename = @"C:\Temp\log.txt";
		/// imp.Connect("mail.domain.com");
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap
		/// imp.Log.Enabled = True
		/// imp.Log.Filename = "C:\Temp\log.txt"
		/// imp.Connect("mail.domain.com")
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000D3A RID: 3386 RVA: 0x000339A4 File Offset: 0x000329A4
		public Logger Log
		{
			get
			{
				return this.v.bi();
			}
		}

		/// <summary>
		/// Gets or sets whether the component will raise any events. 
		/// </summary>
		/// <value>A bool value indicating whether the component will raise any events.
		/// The default value is <b>true</b>.</value>
		/// <remarks>If this property is <b>false</b>, <i>OnEventName</i> methods will also not be called.</remarks>
		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x000339B1 File Offset: 0x000329B1
		// (set) Token: 0x06000D3C RID: 3388 RVA: 0x000339BE File Offset: 0x000329BE
		public bool RaiseEvents
		{
			get
			{
				return this.v.bq();
			}
			set
			{
				this.v.k(value);
			}
		}

		/// <summary>
		/// Gets or sets whether the events will be raised on the message loop of the application
		/// or not.
		/// </summary>
		/// <value>A bool value indicating whether the events will be raised on the message loop
		/// of the application or not. The default value is <b>true</b>.</value>
		/// <remarks>
		/// <para>This property is only meaningful in WinForms applications where events and
		/// asynchronous methods are used, and the developer needs to block the message loop for some reason
		/// (usually, to wait for completion of an asynchronous method).</para>
		/// <para>In this case, you should set this property to <b>false</b> and use <see cref="M:MailBee.ImapMail.Imap.Wait" /> method
		/// to wait until asynchronous MailBee method is finished. See <see cref="M:MailBee.ImapMail.Imap.Wait" /> method for more information.</para>
		/// <para>The above also applies to synchronous methods if they are called on worker (non-UI) threads.
		/// If, however, the application does not use asynchronous methods of MailBee (and never calls its
		/// synchronous methods on non-UI threads), it should NOT attempt to set <see cref="P:MailBee.ImapMail.Imap.RaiseEventsViaMessageLoop" />
		/// to <b>false</b> or use <see cref="M:MailBee.ImapMail.Imap.Wait" /> method.</para>
		/// <note>If you develop non-WinForms application (such as web or console application),
		/// you do not need to set this property or use <see cref="M:MailBee.ImapMail.Imap.Wait" /> method regardless
		/// if the application uses worker threads or not.</note>
		/// Another alternative (in WinForms application) to using <see cref="M:MailBee.ImapMail.Imap.Wait" /> method
		/// is to never block the application message loop. See <see cref="M:MailBee.ImapMail.Imap.BeginExecuteCustomCommand(System.String,System.String,System.AsyncCallback,System.Object)" />
		/// method for the code example.</remarks>
		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x000339CC File Offset: 0x000329CC
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x000339D9 File Offset: 0x000329D9
		public bool RaiseEventsViaMessageLoop
		{
			get
			{
				return this.v.bb();
			}
			set
			{
				this.v.j(value);
			}
		}

		/// <summary>
		/// Gets or sets the encoding used to convert a string into a bytes stream
		/// which is then sent to the mail server.
		/// </summary>
		/// <value>A reference to the encoding object used to convert a string into a bytes stream
		/// which is then sent to the mail server. The default value is <see cref="P:MailBee.Global.DefaultEncoding" />.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><i>value</i> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x000339E7 File Offset: 0x000329E7
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x000339F4 File Offset: 0x000329F4
		public Encoding RequestEncoding
		{
			get
			{
				return this.v.bk();
			}
			set
			{
				this.v.lt(value);
			}
		}

		/// <summary>
		/// Gets or sets the encoding used to convert a byte data received from the mail server into a string.
		/// </summary>
		/// <value>A reference to the encoding object used to convert a byte data received from the mail server
		/// into a string. The default value is <see cref="P:MailBee.Global.DefaultEncoding" />.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><i>value</i> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x00033A02 File Offset: 0x00032A02
		// (set) Token: 0x06000D42 RID: 3394 RVA: 0x00033A0F File Offset: 0x00032A0F
		public Encoding ResponseEncoding
		{
			get
			{
				return this.v.bm();
			}
			set
			{
				this.v.lu(value);
			}
		}

		/// <summary>
		/// Gets or sets whether the component will throw exceptions on errors.
		/// </summary>
		/// <value>A bool value indicating whether the component will throw exceptions
		/// on errors. The default value is <b>true</b>.</value>
		/// <remarks>When exceptions are disabled and an error occurs, the component methods return <b>false</b>
		/// (or a null reference (<b>Nothing</b> in Visual Basic) if the method normally returns
		/// an object). You can use <see cref="P:MailBee.ImapMail.Imap.LastResult" />,
		/// <see cref="M:MailBee.ImapMail.Imap.GetErrorDescription" />, <see cref="M:MailBee.ImapMail.Imap.GetServerResponse" />,
		/// <see cref="M:MailBee.ImapMail.Imap.GetSocketError" /> members to get more information about the error.
		/// <note>Even if this property is set to <b>false</b>, the exceptions which occur
		/// due to errors in MailBee usage will still be thrown. Typical examples of such
		/// errors are: passing invalid arguments to methods, calling methods or settings
		/// properties in illegal state (for instance, an attempt to start an asynchronous
		/// method while another asynchronous method is not yet finished), etc. Such exceptions
		/// indicate programming errors in the application being developed, and thus cannot be
		/// suppressed.</note>
		/// <para>
		/// <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> property does not control whether to throw exceptions which occur due to
		/// logging errors (such as "log file cannot be written to", etc). To control whether logging
		/// exceptions should be thrown, the developer can use <see cref="P:MailBee.Logger.DisableOnException">Log.DisableOnException</see>
		/// property.
		/// </para>
		/// </remarks>
		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x00033A1D File Offset: 0x00032A1D
		// (set) Token: 0x06000D44 RID: 3396 RVA: 0x00033A2A File Offset: 0x00032A2A
		public bool ThrowExceptions
		{
			get
			{
				return this.v.be();
			}
			set
			{
				this.v.ls(value);
			}
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x00033A38 File Offset: 0x00032A38
		internal bool a()
		{
			return this.f != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.DataReceived" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.DataReceived" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D46 RID: 3398 RVA: 0x00033A43 File Offset: 0x00032A43
		protected internal void OnDataReceived(DataTransferEventArgs args)
		{
			this.v.bp().a(this.f, this, args);
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x00033A5D File Offset: 0x00032A5D
		internal bool f()
		{
			return this.g != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.DataSent" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.DataSent" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D48 RID: 3400 RVA: 0x00033A68 File Offset: 0x00032A68
		protected internal void OnDataSent(DataTransferEventArgs args)
		{
			this.v.bp().a(this.g, this, args);
		}

		/// <summary>
		/// Returns the underlying <see cref="T:System.Net.Sockets.Socket" /> MailBee uses for the
		/// current network connection.
		/// </summary>
		/// <returns>A reference to the underlying <see cref="T:System.Net.Sockets.Socket" /> MailBee uses for the
		/// current network connection, or a null reference (<b>Nothing</b> in Visual Basic) if there is no active
		/// connection.</returns>
		/// <remarks>In case of UWP edition, this method returns <b>StreamSocket</b> instead.</remarks>
		// Token: 0x06000D49 RID: 3401 RVA: 0x00033A82 File Offset: 0x00032A82
		public Socket GetSocket()
		{
			return this.v.lv();
		}

		/// <summary>
		/// Returns the underlying <see cref="T:System.IO.Stream" /> MailBee uses for the
		/// current network connection.
		/// </summary>
		/// <returns>A reference to the underlying <see cref="T:System.IO.Stream" /> MailBee uses for the
		/// current network connection, or a null reference (<b>Nothing</b> in Visual Basic) if there is no active
		/// connection.</returns>
		/// <remarks>Typically this will be an instance of a class inherited from <see cref="T:System.Net.Sockets.NetworkStream" /> or <see cref="T:System.Net.Security.SslStream" />.</remarks>
		// Token: 0x06000D4A RID: 3402 RVA: 0x00033A8F File Offset: 0x00032A8F
		public Stream GetStream()
		{
			return this.v.ba();
		}

		/// <summary>
		/// Returns a Win32 error code of the last socket-related error.
		/// </summary>
		/// <returns>An integer value containing the last socket-related error code, or 0 if there is no error.</returns>
		/// <remarks>This error code is obtained from <see cref="P:System.ComponentModel.Win32Exception.NativeErrorCode" />.</remarks>
		// Token: 0x06000D4B RID: 3403 RVA: 0x00033A9C File Offset: 0x00032A9C
		public int GetSocketError()
		{
			return this.v.lw();
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x00033AA9 File Offset: 0x00032AA9
		internal bool h()
		{
			return this.h != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.LowLevelDataReceived" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.LowLevelDataReceived" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D4D RID: 3405 RVA: 0x00033AB4 File Offset: 0x00032AB4
		protected internal void OnLowLevelDataReceived(DataTransferEventArgs args)
		{
			this.v.bp().a(this.h, this, args);
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x00033ACE File Offset: 0x00032ACE
		internal bool c()
		{
			return this.i != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.LowLevelDataSent" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.LowLevelDataSent" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D4F RID: 3407 RVA: 0x00033AD9 File Offset: 0x00032AD9
		protected internal void OnLowLevelDataSent(DataTransferEventArgs args)
		{
			this.v.bp().a(this.i, this, args);
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x00033AF3 File Offset: 0x00032AF3
		internal bool e()
		{
			return this.j != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.HostResolved" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.HostResolved" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D51 RID: 3409 RVA: 0x00033AFE File Offset: 0x00032AFE
		protected internal void OnHostResolved(HostResolvedEventArgs args)
		{
			this.v.bp().a(this.j, this, args);
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x00033B18 File Offset: 0x00032B18
		internal bool m()
		{
			return this.k != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.SocketCreating" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.SocketCreating" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnSocketCreating(MailBee.SocketCreatingEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D53 RID: 3411 RVA: 0x00033B23 File Offset: 0x00032B23
		protected internal void OnSocketCreating(SocketCreatingEventArgs args)
		{
			this.v.bp().a(this.k, this, args);
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x00033B3D File Offset: 0x00032B3D
		internal bool j()
		{
			return this.l != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.SocketConnected" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.SocketConnected" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D55 RID: 3413 RVA: 0x00033B48 File Offset: 0x00032B48
		protected internal void OnSocketConnected(SocketConnectedEventArgs args)
		{
			this.v.bp().a(this.l, this, args);
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x00033B62 File Offset: 0x00032B62
		internal bool d()
		{
			return this.m != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.Connected" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.Connected" />
		/// <seealso cref="P:MailBee.ImapMail.Imap.RaiseEventsViaMessageLoop" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>
		/// <para>When <see cref="P:MailBee.ImapMail.Imap.RaiseEventsViaMessageLoop" /> is <b>true</b> (i.e. default value),
		/// MailBee uses this method to raise <see cref="E:MailBee.ImapMail.Imap.Connected" /> event. In WinForms application,
		/// the event will be raised on the message loop thread. In other applications (such as
		/// web or console applications), threading is not a concern, and the current thread
		/// MailBee is running on will be used.</para>
		/// <para>You can override this method in a derived class to force MailBee execute your own code
		/// instead of raising <see cref="E:MailBee.ImapMail.Imap.Connected" /> event. This may help to avoid threading issues
		/// in WinForms applications (because events may not be raised if the message loop thread
		/// is blocked for some reason, while calling overridden methods does not depend on the message
		/// loop thread state).</para>
		/// <para>Another solution of this problem is setting <see cref="P:MailBee.ImapMail.Imap.RaiseEventsViaMessageLoop" /> to <b>false</b>
		/// and using <see cref="M:MailBee.ImapMail.Imap.Wait" /> method to block the message loop thread if needed. This way, you do not need
		/// to derive any descendant class from <see cref="T:MailBee.ImapMail.Imap" /> class.</para>
		/// </remarks>
		// Token: 0x06000D57 RID: 3415 RVA: 0x00033B6D File Offset: 0x00032B6D
		protected internal void OnConnected(ConnectedEventArgs args)
		{
			this.v.bp().a(this.m, this, args);
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x00033B87 File Offset: 0x00032B87
		internal bool k()
		{
			return this.n != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.Disconnected" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.Disconnected" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D59 RID: 3417 RVA: 0x00033B92 File Offset: 0x00032B92
		protected internal void OnDisconnected(DisconnectedEventArgs args)
		{
			this.v.bp().a(this.n, this, args);
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x00033BAC File Offset: 0x00032BAC
		internal bool n()
		{
			return this.o != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.TlsStarted" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.TlsStarted" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D5B RID: 3419 RVA: 0x00033BB7 File Offset: 0x00032BB7
		protected internal void OnTlsStarted(TlsStartedEventArgs args)
		{
			this.v.bp().a(this.o, this, args);
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x00033BD1 File Offset: 0x00032BD1
		internal bool g()
		{
			return this.p != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.LoggedIn" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.LoggedIn" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D5D RID: 3421 RVA: 0x00033BDC File Offset: 0x00032BDC
		protected internal void OnLoggedIn(LoggedInEventArgs args)
		{
			this.v.bp().a(this.p, this, args);
		}

		/// <summary>
		/// Disconnects from the IMAP4 server and releases any used resources.
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>Unlike POP3, where all the messages marked as deleted are expunged when
		/// <see cref="M:MailBee.ImapMail.Imap.Disconnect" /> method is called, the IMAP4 protocol requires the client
		/// to explicitly expunge messages marked as deleted using <see cref="M:MailBee.ImapMail.Imap.Close(System.Boolean)" /> or <see cref="M:MailBee.ImapMail.Imap.Expunge(System.String,System.Boolean)" />
		/// method call.</remarks>
		/// <example>This sample connects to the IMAP4 server and then disconnects.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		/// imp.Connect("mail.domain.com");
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap
		/// imp.Connect("mail.domain.com")
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D5E RID: 3422 RVA: 0x00033BF6 File Offset: 0x00032BF6
		public bool Disconnect()
		{
			return this.v.lo(true);
		}

		/// <summary>
		/// Begins an asynchronous request for a disconnection from the mail server.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Disconnect" />
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous disconnection.</returns>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.Disconnect" />.</remarks>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		// Token: 0x06000D5F RID: 3423 RVA: 0x00033C04 File Offset: 0x00032C04
		[Obsolete("This method is obsolete in .NET 4.5+. Use DisconnectAsync instead.")]
		public IAsyncResult BeginDisconnect(AsyncCallback callback, object state)
		{
			return this.v.lp(callback, state);
		}

		/// <summary>
		/// Ends a pending asynchronous disconnection request.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginDisconnect(System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D60 RID: 3424 RVA: 0x00033C13 File Offset: 0x00032C13
		public bool EndDisconnect()
		{
			return this.v.az();
		}

		/// <summary>
		/// Sends a <i>NOOP</i> command to the mail server.
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method is useful for keeping the connection alive when there is no real activity.</para>
		/// <para>To issue <i>NOOP</i> asynchronously, see the sample code in <see cref="M:MailBee.ImapMail.Imap.BeginExecuteCustomCommand(System.String,System.String,System.AsyncCallback,System.Object)" /> topic.</para>
		/// </remarks>
		// Token: 0x06000D61 RID: 3425 RVA: 0x00033C20 File Offset: 0x00032C20
		public bool Noop()
		{
			return this.v.lq(true);
		}

		/// <summary>
		/// Resets the internal state of the component.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// This method will close the connection if it's open, and will remove <see cref="P:MailBee.ImapMail.Imap.IsAborted" />
		/// status if <see cref="M:MailBee.ImapMail.Imap.Abort" /> method was previously called. Typically, the developer may use this
		/// method to reuse the component after it went into aborted state due to <see cref="M:MailBee.ImapMail.Imap.Abort" /> method call.
		/// </remarks>
		// Token: 0x06000D62 RID: 3426 RVA: 0x00033C2E File Offset: 0x00032C2E
		public void ResetState()
		{
			this.v.cb();
		}

		/// <summary>
		/// Returns a reference to the key-value list of the mail server capabilities.
		/// </summary>
		/// <returns>The key-value list of the mail server capabilities, or a null reference
		/// (<b>Nothing</b> in Visual Basic) if the capabilities list is not available.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>You should already be connected to the IMAP4 server in order to use this method.</para>
		/// <para>In the returned <see cref="T:System.Collections.Specialized.StringDictionary" />,
		/// each key is a capability name (always lowercase) and its value is an empty string
		/// (because IMAP4's capabilities have no parameters).</para>
		/// </remarks>
		/// <example>This sample displays the list of all capabilities supported by the mail server.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		/// imp.Connect("mail.domain.com");
		/// System.Collections.Specialized.StringDictionary caps = imp.GetExtensions();
		/// if (caps == null)
		/// {
		/// 	Console.WriteLine("The given server does not support any IMAP4 extensions");
		/// }
		/// else
		/// {
		/// 	foreach (string cap in caps.Keys)
		/// 	{
		/// 		Console.WriteLine(cap);
		/// 	}
		/// }
		/// imp.Disconnect();
		///
		/// // The output (the actual content will be different for a particular mail server).
		/// auth=plain
		/// multiappend
		/// imap4
		/// auth=login
		/// literal+
		/// auth=digest-md5
		/// imap4rev1
		/// auth=ntlm
		/// quota
		/// uidplus
		/// starttls
		/// auth=cram-md5
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap
		/// imp.Connect("mail.domain.com")
		/// Dim caps As System.Collections.Specialized.StringDictionary = imp.GetExtensions()
		/// If caps Is Nothing Then
		/// 	Console.WriteLine("The given server does not support any IMAP4 extensions")
		/// Else
		/// 	For Each cap As String In caps.Keys
		/// 		Console.WriteLine(cap)
		/// 	Next
		/// End If
		///
		/// imp.Disconnect()
		///
		/// ' The output (the actual content will be different for a particular mail server).
		/// auth=plain
		/// multiappend
		/// imap4
		/// auth=login
		/// literal+
		/// auth=digest-md5
		/// imap4rev1
		/// auth=ntlm
		/// quota
		/// uidplus
		/// starttls
		/// auth=cram-md5
		/// </code>
		/// </example>
		// Token: 0x06000D63 RID: 3427 RVA: 0x00033C3B File Offset: 0x00032C3B
		public StringDictionary GetExtensions()
		{
			return this.v.ke();
		}

		/// <summary>
		/// Returns the name of the specified IMAP4 capability if it's supported by the mail server.
		/// </summary>
		/// <param name="name">The name of the capability. This name is case-insensitive, e.g. <i>uidplus</i> and <i>UIDPLUS</i> mean the same.</param>
		/// <returns>If the specified capability is supported, the return value is the lowercased name
		/// of the capability. If the given capability is not supported, the return value is a
		/// null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>You should already be connected to the IMAP4 server in order to use this method.</remarks>
		/// <example>This sample displays whether the server supports UIDPLUS capability.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		/// imp.Connect("mail.domain.com");
		/// string ext = imp.GetExtension("UIDPLUS");
		/// if (ext == null)
		/// {
		/// 	Console.WriteLine("The given IMAP4 server does not support UIDPLUS");
		/// }
		/// else
		/// {
		/// 	Console.WriteLine("UIDPLUS is supported");
		/// }
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap
		/// imp.Connect("mail.domain.com")
		/// Dim ext As String = imp.GetExtension("UIDPLUS")
		/// If ext Is Nothing Then
		/// 	Console.WriteLine("The given IMAP4 server does not support UIDPLUS")
		/// Else
		/// 	Console.WriteLine("UIDPLUS is supported")
		/// End If
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D64 RID: 3428 RVA: 0x00033C48 File Offset: 0x00032C48
		public string GetExtension(string name)
		{
			return this.v.kf(name);
		}

		/// <summary>
		/// Returns the last response from the server.
		/// </summary>
		/// <returns>A string value which contains the last response from the server, or a null
		/// reference (<b>Nothing</b> in Visual Basic) if not connected to the server.</returns>
		// Token: 0x06000D65 RID: 3429 RVA: 0x00033C56 File Offset: 0x00032C56
		public string GetServerResponse()
		{
			return this.v.l0();
		}

		/// <summary>
		/// Returns the specified individual responses from the last group of responses received from the server.
		/// </summary>
		/// <param name="responseName">The name (case-insensitive) of the individual responses to be returned, or a null reference
		/// (<b>Nothing</b> in Visual Basic) if all available responses should be returned.</param>
		/// <returns>Array of strings containing the responses with the given name, or an empty array if not connected to the server.</returns>
		/// <remarks>
		/// <para>The IMAP4 server may return multiple responses to a single request from the client. While
		/// <see cref="M:MailBee.ImapMail.Imap.GetServerResponse" /> method returns the very last response, <see cref="M:MailBee.ImapMail.Imap.GetServerResponses(System.String)" />
		/// method can be used to obtain any of the responses returned as the result of
		/// the last executed command.</para>
		/// <para>The typical names of IMAP4 responses are: OK, BAD, FETCH, SEARCH, LIST, etc.
		/// This method can return both tagged and untagged responses.
		/// See the IMAP4 protocol specification (RFC3501) for more information regarding IMAP4 responses.
		/// </para>
		/// <note>Some items in the returned array can be a null reference (<b>Nothing</b> in Visual Basic)
		/// if their corresponding responses were considered large (a downloaded e-mail or envelope) and removed from memory
		/// to avoid wasting resources. This is applicable only to FETCH responses containing message envelope data. Unilateral
		/// FETCH responses won't be removed.</note>
		/// </remarks>
		// Token: 0x06000D66 RID: 3430 RVA: 0x00033C63 File Offset: 0x00032C63
		public string[] GetServerResponses(string responseName)
		{
			return this.v.s(responseName);
		}

		/// <summary>
		/// Returns a set of flags indicating which authentication methods are supported by the server.
		/// <seealso cref="M:MailBee.ImapMail.Imap.GetExtensions" />
		/// </summary>
		/// <returns>A set of flags indicating which authentication methods are supported by the server.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>If the IMAP4 server advertises LOGINDISABLED capability, regular authentication
		/// may not be supported by the server. However, this often indicates the client should call
		/// <see cref="M:MailBee.ImapMail.Imap.StartTls" /> method to establish TLS/SSL secure connection. After that,
		/// regular authentication option will become available.</remarks>
		/// <example>This sample indicates whether NTLM authentication (also known as Secure Password Authentication - SPA) is supported by the server.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		/// imp.Connect("mail.domain.com");
		/// AuthenticationMethods authMethods = imp.GetSupportedAuthMethods();
		///
		/// if ((authMethods &amp; AuthenticationMethods.SaslNtlm) &gt; 0)
		/// {
		/// 	Console.WriteLine("NTLM secure authentication (SPA) is supported");
		/// }
		/// else
		/// {
		/// 	Console.WriteLine("The IMAP4 server does not support NTLM (SPA)");
		/// }
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap
		/// imp.Connect("mail.domain.com")
		/// Dim authMethods As AuthenticationMethods = imp.GetSupportedAuthMethods()
		///
		/// If ((authMethods And AuthenticationMethods.SaslNtlm) &gt; 0) Then
		/// 	Console.WriteLine("NTLM secure authentication (SPA) is supported")
		/// Else
		/// 	Console.WriteLine("The IMAP4 server does not support NTLM (SPA)")
		/// End If
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D67 RID: 3431 RVA: 0x00033C71 File Offset: 0x00032C71
		public AuthenticationMethods GetSupportedAuthMethods()
		{
			return this.v.kh();
		}

		/// <summary>
		/// Gets or sets how the component should establish TLS/SSL connection with the mail server.
		/// <seealso cref="P:MailBee.ImapMail.Imap.SslProtocol" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.StartTls" />
		/// </summary>
		/// <value>One of <see cref="T:MailBee.Security.SslStartupMode" /> values specifying if and how
		/// the component should establish TLS/SSL connection with the mail server. The default value is
		/// <see cref="F:MailBee.Security.SslStartupMode.Manual" /> which means the connection won't be established
		/// in TLS/SSL mode unless the developer manually calls <see cref="M:MailBee.ImapMail.Imap.StartTls" /> method.</value>
		/// <remarks>
		/// <para><see cref="P:MailBee.Global.AutodetectPortAndSslMode" /> property may cause MailBee to automatically enable TLS/SSL for some well-known hosts or ports
		/// even if <see cref="P:MailBee.ImapMail.Imap.SslMode" /> property has its default value.</para>
		/// <note>Not all mail servers support TLS/SSL functionality. Also, some servers support only newest TLS versions
		/// (see <see cref="P:MailBee.ImapMail.Imap.SslProtocol" /> topic for details).</note>
		/// </remarks>
		/// <example>This sample connects to the mail server on dedicated IMAP4 SSL port 993, logs in the mail account
		/// and displays the list of all folders in this account.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		/// imp.SslMode = SslStartupMode.OnConnect;
		/// imp.Connect("mail.domain.com", 993);
		/// imp.Login("jdoe", "secret");
		/// FolderCollection folders = imp.DownloadFolders();
		/// foreach (Folder imapFolder in folders)
		/// {
		/// 	Console.WriteLine(imapFolder.Name);
		/// }
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap
		/// imp.SslMode = SslStartupMode.OnConnect
		/// imp.Connect("mail.domain.com", 993)
		/// imp.Login("jdoe", "secret")
		/// Dim folders As FolderCollection = imp.DownloadFolders()
		/// For Each imapFolder As Folder In folders
		/// 	Console.WriteLine(imapFolder.Name)
		/// Next
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000D68 RID: 3432 RVA: 0x00033C7E File Offset: 0x00032C7E
		// (set) Token: 0x06000D69 RID: 3433 RVA: 0x00033C8B File Offset: 0x00032C8B
		public SslStartupMode SslMode
		{
			get
			{
				return this.v.aq();
			}
			set
			{
				this.v.a(value);
			}
		}

		/// <summary>
		/// Gets or sets the security protocol to be used for performing TLS/SSL negotiation and data encryption.
		/// </summary>
		/// <value>One of <see cref="T:MailBee.Security.SecurityProtocol" /> values specifying the security protocol to be used for performing TLS/SSL negotiation and data encryption.
		/// The default value is <see cref="F:MailBee.Security.SecurityProtocol.Auto" />.</value>
		/// <remarks>
		/// The default value allows MailBee to select the best (the most secure) protocol supported by
		/// the mail server. However, if the mail server does not support automatic protocol negotiation,
		/// it will likely close the connection (<see cref="T:MailBee.MailBeeSocketResetException" /> will be thrown). In this case,
		/// the application should set this property to non-<see cref="F:MailBee.Security.SecurityProtocol.Auto" /> value (such as
		/// <see cref="F:MailBee.Security.SecurityProtocol.Tls1" />).
		/// <note>In case of UWP platform, MailBee always uses <see cref="F:MailBee.Security.SecurityProtocol.TlsAuto" /> setting.</note>
		/// </remarks>
		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x00033C99 File Offset: 0x00032C99
		// (set) Token: 0x06000D6B RID: 3435 RVA: 0x00033CA6 File Offset: 0x00032CA6
		public SecurityProtocol SslProtocol
		{
			get
			{
				return this.v.@as();
			}
			set
			{
				this.v.a(value);
			}
		}

		/// <summary>
		/// Provides access to the client and server SSL certificate settings.
		/// <seealso cref="T:MailBee.Security.Certificate" />
		/// <seealso cref="T:MailBee.Security.CertificateStore" />
		/// </summary>
		/// <value>A reference to the client and server SSL certificate settings.</value>
		/// <remarks>
		/// <para>The following code should be used to access the server certificate (assuming <c>imp</c> is
		/// an <see cref="T:MailBee.ImapMail.Imap" /> component instance): <c>imp.SslCertificates.Server</c>. To set the client
		/// certificate, the developer should assign <c>imp.SslCertificates.Client</c> property.</para>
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
		/// using MailBee.ImapMail;
		/// using MailBee.Security;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		/// 		imp.SslMode = SslStartupMode.OnConnect;
		/// 		imp.SslCertificates.Client = new Certificate(@"C:\my.pfx", CertFileType.Pfx, "secret");
		/// 		imp.Connect("mail.domain.com", 993);
		/// 		Console.WriteLine("The server certificate info");
		/// 		Console.WriteLine("===========================");
		/// 		Console.WriteLine("Issued by:	" + imp.SslCertificates.Server.IssuedBy);
		/// 		Console.WriteLine("Issued to:	" + imp.SslCertificates.Server.IssuedTo);
		/// 		Console.WriteLine("Valid from:	" + imp.SslCertificates.Server.ValidFromDate);
		/// 		Console.WriteLine("Valid to:	" + imp.SslCertificates.Server.ValidToDate);
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Security
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim imp As Imap = New Imap
		/// 		imp.SslMode = SslStartupMode.OnConnect
		/// 		imp.SslCertificates.Client = New Certificate("C:\my.pfx", CertFileType.Pfx, "secret")
		/// 		imp.Connect("mail.domain.com", 993)
		/// 		Console.WriteLine("The server certificate info")
		/// 		Console.WriteLine("===========================")
		/// 		Console.WriteLine("Issued by:	" &amp; imp.SslCertificates.Server.IssuedBy)
		/// 		Console.WriteLine("Issued to:	" &amp; imp.SslCertificates.Server.IssuedTo)
		/// 		Console.WriteLine("Valid from:	" &amp; imp.SslCertificates.Server.ValidFromDate)
		/// 		Console.WriteLine("Valid to:	" &amp; imp.SslCertificates.Server.ValidToDate)
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x00033CB4 File Offset: 0x00032CB4
		public ClientServerCertificates SslCertificates
		{
			get
			{
				return this.v.at();
			}
		}

		/// <summary>
		/// Provides access to the settings which allow MailBee to connect to a mail server via a proxy server.
		/// <seealso cref="T:MailBee.Proxy.ProxyServer" />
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
		/// using MailBee.ImapMail;
		/// using MailBee.Proxy;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		/// 		imp.Proxy.Name = "proxy.server.com";
		/// 		imp.Proxy.Protocol = ProxyProtocol.Http;
		/// 		imp.Proxy.Port = 808;
		/// 		imp.Proxy.AccountName = "jdoe";
		/// 		imp.Proxy.Password = "secret";
		/// 		imp.Connect("mail.company.com");
		/// 		Console.WriteLine("Connected via a proxy server");
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Proxy
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim imp As Imap = New Imap
		/// 		imp.Proxy.Name = "proxy.server.com"
		/// 		imp.Proxy.Protocol = ProxyProtocol.Http
		/// 		imp.Proxy.Port = 808
		/// 		imp.Proxy.AccountName = "jdoe"
		/// 		imp.Proxy.Password = "secret"
		/// 		imp.Connect("mail.company.com")
		/// 		Console.WriteLine("Connected via a proxy server")
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x00033CC1 File Offset: 0x00032CC1
		public ProxyServer Proxy
		{
			get
			{
				return this.v.ap();
			}
		}

		/// <summary>
		/// Indicates whether the component is connected to the server.
		/// </summary>
		/// <value><b>true</b> if the component is connected to the server; otherwise, <b>false</b>.</value>
		/// <remarks>
		/// <para>This property only reflects the state of client side of the connection. If the server forcibly
		/// closed the connection on its side, the application won't know about this until it makes an attempt
		/// to send or receive data.</para>
		/// <para>In other words, it reflectes the state of the connection at the time when the last data
		/// to the moment was received.</para>
		/// <para>To check if you're still connected to the server from its point of view, issue a command to the server, such as
		/// <see cref="M:MailBee.ImapMail.Imap.Noop" />. If the method throws an exception, this means the server has closed the connection. If no exception occurred,
		/// the connection is still up.</para>
		/// </remarks>
		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x00033CCE File Offset: 0x00032CCE
		public bool IsConnected
		{
			get
			{
				return this.v.lx();
			}
		}

		/// <summary>
		/// Indicates whether the current connection (if any) is secured with TLS/SSL layer.
		/// </summary>
		/// <value><b>true</b> if the current connection is TLS/SSL; <b>false</b> if the connection is not secure.</value>
		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x00033CDB File Offset: 0x00032CDB
		public bool IsSslConnection
		{
			get
			{
				return this.v.ly();
			}
		}

		/// <summary>
		/// Indicates whether the component has already successfully authenticated on the server
		/// and logged in the user account.
		/// </summary>
		/// <value><b>true</b> if already logged in the user account on the server; otherwise, <b>false</b>.</value>
		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x00033CE8 File Offset: 0x00032CE8
		public bool IsLoggedIn
		{
			get
			{
				return this.v.lz();
			}
		}

		/// <overloads>Connects to an IMAP4 server.</overloads>
		/// <summary>
		/// Connects to an IMAP4 server.
		/// </summary>
		/// <param name="serverName">The name or IP address of the IMAP4 server.</param>
		/// <param name="port">The port on which to communicate with the server. The standard IMAP4 port is 143. For TLS/SSL connections, dedicated port is 993
		/// (however, TLS/SSL connections via regular port are possible too, see <see cref="P:MailBee.ImapMail.Imap.SslMode" /> and <see cref="M:MailBee.ImapMail.Imap.StartTls" /> topics).</param>
		/// <param name="socketToUse">Usually, a null reference (<b>Nothing</b> in Visual Basic). You can supply your own socket
		/// object here if you wish MailBee to use this object instead of creating a new one (typically,
		/// to fine-tune the WinSock subsystem when you need to deal with thousands of connections).</param>
		/// <param name="localEndPoint">Usually, a null reference. Set it if you need to bind the connection to a certain local IP address/port
		/// to fine-tune the performance under heavy loads. If you supply your own socket object (via <paramref name="socketToUse" /> argument),
		/// make sure you EITHER bind the local end point to this socket object in your own code (and pass a null reference as <paramref name="localEndPoint" /> value) OR
		/// simply pass the local end point as <paramref name="localEndPoint" /> value (not calling <c>socket.Bind</c> in your own code). Also, you can use
		/// no local end point at all. Just make sure you're not binding twice: directly in your code and via passing the local end point to this method.</param>
		/// <returns><b>true</b> if a connection attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// By default, MailBee can autodetect if the mail server you're connecting to requires SSL connection (this works for
		/// well-known mail services like gmail.com or live.com). Thus, this method can actually connect to the mail server on port 993 if you
		/// specified "imap.gmail.com" as <paramref name="serverName" />. To disable SSL mode and port autodetection,
		/// set <see cref="P:MailBee.Global.AutodetectPortAndSslMode" /> to <b>false</b>.
		/// </remarks>
		/// <example>This sample connects to the IMAP4 server using the specified local end point. This is useful if have multiple
		/// network adapters and wish to bind a particular connection to the specific adapter (you must know the IP address of this adapter).
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System.Net;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		/// imp.Connect("mail.domain.com", 143, null, new IPEndPoint(IPAddress.Parse("192.168.0.123"), 3000));
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System.Net
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap
		/// imp.Connect("mail.domain.com", 143, Nothing, New IPEndPoint(IPAddress.Parse("192.168.0.123"), 3000))
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D71 RID: 3441 RVA: 0x00033CF5 File Offset: 0x00032CF5
		public bool Connect(string serverName, int port, Socket socketToUse, EndPoint localEndPoint)
		{
			return this.v.a(true, serverName, port, Global.Pipelining, socketToUse, localEndPoint);
		}

		/// <summary>
		/// Connects to an IMAP4 server.
		/// </summary>
		/// <param name="serverName">The name or IP address of the IMAP4 server.</param>
		/// <param name="port">The port on which to communicate with the server. The standard IMAP4 port is 143. For TLS/SSL connections, dedicated port is 993
		/// (however, TLS/SSL connections via regular port are possible too, see <see cref="P:MailBee.ImapMail.Imap.SslMode" /> and <see cref="M:MailBee.ImapMail.Imap.StartTls" /> topics).</param>
		/// <returns><b>true</b> if a connection attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// By default, MailBee can autodetect if the mail server you're connecting to requires SSL connection (this works for
		/// well-known mail services like gmail.com or live.com). Thus, this method can actually connect to the mail server on port 993 if you
		/// specified "imap.gmail.com" as <paramref name="serverName" />. To disable SSL mode and port autodetection,
		/// set <see cref="P:MailBee.Global.AutodetectPortAndSslMode" /> to <b>false</b>.
		/// </remarks>
		/// <example>This sample connects to the IMAP4 server, logs in the account and selects "Inbox" folder, then downloads the last message entirely,
		/// and displays filenames of all attachments.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		/// imp.Connect("mail.domain.com", 143);
		/// imp.Login("jdoe", "secret");
		/// imp.SelectFolder("Inbox");
		/// MailMessage msg = imp.DownloadEntireMessage(imp.MessageCount, false);
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	Console.WriteLine(attach.Filename);
		/// }
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap
		/// imp.Connect("mail.domain.com", 143)
		/// imp.Login("jdoe", "secret")
		/// imp.SelectFolder("Inbox")
		/// Dim msg As MailMessage = imp.DownloadEntireMessage(imp.MessageCount, False)
		/// For Each attach As Attachment In msg.Attachments
		/// 	Console.WriteLine(attach.Filename)
		/// Next
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D72 RID: 3442 RVA: 0x00033D0D File Offset: 0x00032D0D
		public bool Connect(string serverName, int port)
		{
			return this.v.a(true, serverName, port);
		}

		/// <summary>
		/// Connects to an IMAP4 server on the standard IMAP4 port (143).
		/// </summary>
		/// <param name="serverName">The name or IP address of the IMAP4 server.</param>
		/// <returns><b>true</b> if a connection attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// By default, MailBee can autodetect if the mail server you're connecting to requires SSL connection (this works for
		/// well-known mail services like gmail.com or live.com). Thus, this method can actually connect to the mail server on port 993 if you
		/// specified "imap.gmail.com" as <paramref name="serverName" />. To disable SSL mode and port autodetection,
		/// set <see cref="P:MailBee.Global.AutodetectPortAndSslMode" /> to <b>false</b>.
		/// </remarks>
		/// <example>This sample connects to the IMAP4 server, logs in the account, selects "Inbox" folder, downloads the last message entirely,
		/// and displays its body text. If the message is HTML formatted, plain-text version is displayed.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		/// imp.Connect("mail.domain.com");
		/// imp.Login("jdoe", "secret");
		/// imp.SelectFolder("Inbox");
		/// MailMessage msg = imp.DownloadEntireMessage(imp.MessageCount, false);
		/// msg.Parser.HtmlToPlainMode = HtmlToPlainAutoConvert.IfNoPlain;
		/// Console.WriteLine(msg.BodyPlainText);
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap
		/// imp.Connect("mail.domain.com")
		/// imp.Login("jdoe", "secret")
		/// imp.SelectFolder("Inbox")
		/// Dim msg As MailMessage = imp.DownloadEntireMessage(imp.MessageCount, False)
		/// msg.Parser.HtmlToPlainMode = HtmlToPlainAutoConvert.IfNoPlain
		/// Console.WriteLine(msg.BodyPlainText)
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D73 RID: 3443 RVA: 0x00033D1D File Offset: 0x00032D1D
		public bool Connect(string serverName)
		{
			return this.v.g(true, serverName);
		}

		/// <summary>
		/// Begins an asynchronous request for a connecting to an IMAP4 server.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Connect(System.String,System.Int32,System.Net.Sockets.Socket,System.Net.EndPoint)" />
		/// <seealso cref="P:MailBee.ImapMail.Imap.RaiseEventsViaMessageLoop" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.Wait" />
		/// </summary>
		/// <param name="serverName">The name or IP address of the IMAP4 server.</param>
		/// <param name="port">The port on which to communicate with the server. The standard IMAP4 port is 143.</param>
		/// <param name="socketToUse">Usually, a null reference (<b>Nothing</b> in Visual Basic). You can supply your own socket
		/// object here if you wish MailBee to use this object instead of creating a new one (typically,
		/// to fine-tune the WinSock subsystem when you need to deal with thousands of connections).</param>
		/// <param name="localEndPoint">Usually, a null reference. Set it if you need to bind the connection to a certain local IP address/port
		/// to fine-tune the performance under heavy loads. If you supply your own socket object (via <paramref name="socketToUse" /> argument),
		/// make sure you EITHER bind the local end point to this socket object in your own code (and pass a null reference as <paramref name="localEndPoint" /> value) OR
		/// simply pass the local end point as <paramref name="localEndPoint" /> value (not calling <c>socket.Bind</c> in your own code). Also, you can use
		/// no local end point at all. Just make sure you're not binding twice: directly in your code and via passing the local end point to this method.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous connection.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>
		/// <para>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.Connect(System.String,System.Int32,System.Net.Sockets.Socket,System.Net.EndPoint)" />.</para>
		/// <para>A reference to the <paramref name="state" /> object will be available in the events raised
		/// by this method through the <see cref="P:MailBee.CommonEventArgs.State" /> property value. This is also valid
		/// for the rest of asynchronous methods in MailBee.</para>
		/// </remarks>
		/// <example>Asynchronous connecting to an IMAP4 server in WinForms application. This sample
		/// also handles <see cref="E:MailBee.ImapMail.Imap.Connected" /> event. <see cref="M:MailBee.ImapMail.Imap.Wait" /> method is used to wait
		/// for the asynchronous method completion, since .NET's standard
		/// <see cref="M:System.Threading.WaitHandle.WaitOne(System.Int32,System.Boolean)" /> cannot process events.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // Put the code below inside your class.
		///
		/// // "Connected" event handler.
		/// private void OnConnected(object sender, ConnectedEventArgs e)
		/// {
		/// 	Console.WriteLine("Connected to the server");
		/// }
		///
		/// // The actual code.
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	Imap imp = new Imap();
		///
		/// 	// Let MailBee process events.
		/// 	imp.RaiseEventsViaMessageLoop = false;
		///
		/// 	imp.Connected += new ConnectedEventHandler(OnConnected);
		///
		/// 	// Initiate an asynchronous connection.
		/// 	imp.BeginConnect("imap.somehost.com", 143, null, null, null, null);
		///
		/// 	// Simulate some lengthy work here...
		/// 	for (int i = 0; i &lt; 100; i++)
		/// 	{
		/// 		// Make a portion of the work.
		/// 		System.Threading.Thread.Sleep(10);
		///
		/// 		// Process events which were raised during execution of the work above.
		/// 		imp.Wait(0);
		/// 	}
		///
		/// 	// If the connection was not established during execution of the lengthy 
		/// 	// work, wait until it's established.
		/// 	imp.Wait();
		///
		/// 	// End the connection request.
		/// 	imp.EndConnect();
		///
		/// 	// Connected to the server!
		///
		/// 	// Disconnect from the server.
		/// 	imp.Disconnect();
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' Put the code below inside your class.
		///
		/// ' "Connected" event handler.
		/// Private Sub OnConnected(ByVal sender As System.Object, ByVal e As ConnectedEventArgs)
		/// 	Console.WriteLine("Connected to the server")
		/// End Sub
		///
		/// ' The actual code.
		/// Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As ConnectedEventArgs)
		/// 	Dim imp As New Imap
		///
		/// 	' Let MailBee process events.
		/// 	imp.RaiseEventsViaMessageLoop = False
		///
		/// 	AddHandler imp.Connected, AddressOf OnConnected
		/// 	' Initiate an asynchronous connection.
		/// 	imp.BeginConnect("imap.somehost.com", 143, Nothing, Nothing, Nothing, Nothing)
		///
		/// 	' Simulate some lengthy work here...
		/// 	For i As Integer = 1 To 100
		/// 		'Make a portion of the work.
		/// 		System.Threading.Thread.Sleep(10)
		///
		/// 		'Process events which were raised during execution of the work above.
		/// 		imp.Wait(0)
		/// 	Next
		/// 	' If the connection was not established during execution of the lengthy 
		/// 	' work, wait until it's established.
		/// 	imp.Wait()
		///
		/// 	' End the connection request.
		/// 	imp.EndConnect()
		///
		/// 	' Connected to the server!
		///
		/// 	' Disconnect from the server.
		/// 	imp.Disconnect()
		/// End Sub
		/// </code>
		/// </example>
		/// <example>Asynchronous connecting to an IMAP4 server in non-WinForms application.
		/// Applications which do not have message loop (such as console or web applications)
		/// can raise events on any thread and do not require any special events processing.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// "Connected" event handler.
		/// 	private static void OnConnected(object sender, ConnectedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Connected to the server");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		imp.Connected += new ConnectedEventHandler(OnConnected);
		///
		/// 		// Initiate an asynchronous connection.
		/// 		imp.BeginConnect("imap.somehost.com", 143, null, null, null, null);
		///
		/// 		// Simulate some lengthy work here...
		/// 		System.Threading.Thread.Sleep(1000);
		///
		/// 		// If the connection was not established during execution of the lengthy work,
		/// 		// wait until it's established, and end the connection request.
		/// 		imp.EndConnect();
		///
		/// 		// Connected to the server!
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Public Class Sample
		/// 	' "Connected" event handler.
		/// 	Public Shared Sub OnConnected(ByVal sender As System.Object, ByVal e As ConnectedEventArgs)
		/// 		Console.WriteLine("Connected to the server")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		/// 		AddHandler imp.Connected, AddressOf OnConnected
		///
		/// 		' Initiate an asynchronous connection.
		/// 		imp.BeginConnect("imap.somehost.com", 143, Nothing, Nothing, Nothing, Nothing)
		///
		/// 		' Simulate some lengthy work here...
		/// 		System.Threading.Thread.Sleep(1000)
		///
		/// 		' If the connection was not established during execution of the lengthy work,
		/// 		' wait until it's established, and end the connection request.
		/// 		imp.EndConnect()
		///
		/// 		' Connected to the server!
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000D74 RID: 3444 RVA: 0x00033D2C File Offset: 0x00032D2C
		[Obsolete("This method is obsolete in .NET 4.5+. Use ConnectAsync instead.")]
		public IAsyncResult BeginConnect(string serverName, int port, Socket socketToUse, EndPoint localEndPoint, AsyncCallback callback, object state)
		{
			return this.v.a(serverName, port, true, socketToUse, localEndPoint, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous connection request.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginConnect(System.String,System.Int32,System.Net.Sockets.Socket,System.Net.EndPoint,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D75 RID: 3445 RVA: 0x00033D43 File Offset: 0x00032D43
		public bool EndConnect()
		{
			return this.v.ar();
		}

		/// <summary>
		/// Requests the mail server to start TLS/SSL negotiation and protect the connection with
		/// security layer.
		/// <seealso cref="P:MailBee.ImapMail.Imap.SslMode" />
		/// <seealso cref="P:MailBee.ImapMail.Imap.SslProtocol" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginStartTls(System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if TLS/SSL negotiation succeeded and the connection is now secured with TLS/SSL layer; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// As alternative to calling <see cref="M:MailBee.ImapMail.Imap.StartTls" /> method, the developer can ask MailBee to start
		/// TLS/SSL negotiation automatically by setting <see cref="P:MailBee.ImapMail.Imap.SslMode" /> property value to <see cref="F:MailBee.Security.SslStartupMode.OnConnect" />
		/// or <see cref="F:MailBee.Security.SslStartupMode.UseStartTls" />.
		/// <note>Not all mail servers support TLS/SSL functionality.</note>
		/// </remarks>
		/// <example>
		/// This sample attempts to establish TLS/SSL connection with the IMAP4 server and displays the number
		/// of messages in the inbox on success.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		/// imp.Connect("mail.domain.com");
		/// if (!imp.IsSslConnection)
		/// {
		/// 	imp.StartTls();
		/// }
		/// imp.Login("jdoe", "secret");
		/// imp.SelectFolder("Inbox");
		/// Console.WriteLine(imp.MessageCount);
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap
		/// imp.Connect("mail.domain.com")
		/// If Not imp.IsSslConnection Then
		/// 	imp.StartTls()
		/// End If
		/// imp.Login("jdoe", "secret")
		/// imp.SelectFolder("Inbox")
		/// Console.WriteLine(imp.MessageCount)
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D76 RID: 3446 RVA: 0x00033D50 File Offset: 0x00032D50
		public bool StartTls()
		{
			return this.v.lr(true);
		}

		/// <summary>
		/// Begins an asynchronous request to start TLS/SSL negotiation with the server.
		/// <seealso cref="M:MailBee.ImapMail.Imap.StartTls" />
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous TLS/SSL negotiation.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.StartTls" />.</remarks>
		/// <example>
		/// Asynchronous TLS/SSL negotiation with the IMAP4 server in WinForms application. This sample
		/// also handles <see cref="E:MailBee.ImapMail.Imap.TlsStarted" /> event. <see cref="M:MailBee.ImapMail.Imap.Wait" /> method is used to wait
		/// for the asynchronous method completion, since .NET's standard
		/// <see cref="M:System.Threading.WaitHandle.WaitOne(System.Int32,System.Boolean)" /> cannot process events.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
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
		/// 	Imap imp = new Imap();
		///
		/// 	// Let MailBee process events.
		/// 	imp.RaiseEventsViaMessageLoop = false;
		///
		/// 	imp.TlsStarted += new TlsStartedEventHandler(OnTlsStarted);
		///
		/// 	imp.Connect("mail.company.com");
		///
		/// 	// Initiate an asynchronous TLS/SSL negotiation.
		/// 	imp.BeginStartTls(null, null);
		///
		/// 	// Simulate some lengthy work here...
		/// 	for (int i = 0; i &lt; 100; i++)
		/// 	{
		/// 		// Make a portion of the work.
		/// 		System.Threading.Thread.Sleep(10);
		///
		/// 		// Process events which were raised during execution of the work above.
		/// 		imp.Wait(0);
		/// 	}
		///
		/// 	// If the connection was not established during execution of the lengthy 
		/// 	// work, wait until it's established.
		/// 	imp.Wait();
		///
		/// 	// End the connection request.
		/// 	imp.EndStartTls();
		///
		/// 	// The connection is now under TLS/SSL layer!
		///
		/// 	// Disconnect from the server.
		/// 	imp.Disconnect();
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' TlsStarted event handler.
		/// Public Shared Sub OnTlsStarted(ByVal sender As Object, ByVal e As TlsStartedEventArgs)
		/// 	MsgBox("TLS/SSL negotiation complete. Secure connection is ready.")
		/// End Sub
		///
		/// ' The actual code.
		/// Public Shared Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	Dim imp As New Imap
		///
		/// 	' Let MailBee process events.
		/// 	imp.RaiseEventsViaMessageLoop = False
		///
		/// 	AddHandler imp.TlsStarted, AddressOf OnTlsStarted
		///
		/// 	imp.Connect("mail.company.com")
		///
		/// 	' Initiate an asynchronous TLS/SSL negotiation.
		/// 	imp.BeginStartTls(Nothing, Nothing)
		///
		/// 	' Simulate some lengthy work here...
		/// 	For i As Integer = 1 To 100
		/// 		' Make a portion of the work.
		/// 		System.Threading.Thread.Sleep(10)
		///
		/// 		' Process events which were raised during execution of the work above.
		/// 		imp.Wait(0)
		/// 	Next
		///
		/// 	' If the connection was not established during execution of the lengthy 
		/// 	' work, wait until it's established.
		/// 	imp.Wait()
		///
		/// 	' End the connection request.
		/// 	imp.EndStartTls()
		///
		/// 	' The connection is now under TLS/SSL layer!
		///
		/// 	' Disconnect from the server.
		/// 	imp.Disconnect()
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06000D77 RID: 3447 RVA: 0x00033D5E File Offset: 0x00032D5E
		[Obsolete("This method is obsolete in .NET 4.5+. Use StartTlsAsync instead.")]
		public IAsyncResult BeginStartTls(AsyncCallback callback, object state)
		{
			return this.v.e(callback, state);
		}

		/// <summary>
		/// Ends a pending asynchronous TLS/SSL negotiation request.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginStartTls(System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D78 RID: 3448 RVA: 0x00033D6D File Offset: 0x00032D6D
		public bool EndStartTls()
		{
			return this.v.a8();
		}

		/// <summary>
		/// Logs in a mail account on the IMAP4 server.
		/// <seealso cref="T:MailBee.SaslMethod" />
		/// </summary>
		/// <param name="targetName">The Service Principal Name (SPN) of the IMAP4 server. Only used with GSSAPI authentication method.
		/// If an empty string, NTLM method will be used for GSSAPI. If a null reference (<b>Nothing</b> in Visual Basic),
		/// MailBee will autodetect SPN as "IMAP/<i>serverName</i>" and use Kerberos for GSSAPI. If set to a non-empty string, MailBee will also select Kerberos for GSSAPI and use this value as SPN.</param>
		/// <param name="domain">The user account domain on the server. Only used with NTLM and GSSAPI authentication methods. You can leave it a null reference to use the current domain.</param>
		/// <param name="accountName">The user account name on the server (can be empty for NTLM and GSSAPI).</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when logging in a mailbox.</param>
		/// <param name="authOptions">Specifies the options which affect login process.</param>
		/// <param name="authUserDefined">A reference to the instance of user defined authentication method,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if user defined authentication is not used.</param>
		/// <returns><b>true</b> if a login attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// Use this overload if you need to authenticate with NTLM and GSSAPI (usually, against MS Exchange or MS IIS) and need to explicitly specify user domain
		/// or custom SPN. For other cases, you can use simpler overloads.
		/// </remarks>
		/// <example>This sample connects to an IMAP4 server and attempts to log in a user account
		/// using SASL GSSAPI method in Integrated Windows Authentication mode and NTLM is selected as the underlying implementation
		/// because <paramref name="targetName" /> is an empty string.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		/// imp.Connect("mail.domain.com");
		/// imp.Login("", null, null, null, AuthenticationMethods.SaslGssApi, AuthenticationOptions.TryUnsupportedMethods, null);
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap
		/// imp.Connect("mail.domain.com")
		/// imp.Login("", Nothing, Nothing, Nothing, AuthenticationMethods.SaslGssApi, AuthenticationOptions.TryUnsupportedMethods, Nothing)
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D79 RID: 3449 RVA: 0x00033D7C File Offset: 0x00032D7C
		public bool Login(string targetName, string domain, string accountName, string password, AuthenticationMethods authMethods, AuthenticationOptions authOptions, SaslMethod authUserDefined)
		{
			return this.v.a(true, targetName, domain, accountName, password, authMethods, authOptions, authUserDefined);
		}

		/// <summary>
		/// Logs in a mail account on the IMAP4 server.
		/// <seealso cref="T:MailBee.SaslMethod" />
		/// </summary>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when logging in a mailbox.</param>
		/// <param name="authOptions">Specifies the options which affect login process.</param>
		/// <param name="authUserDefined">A reference to the instance of user defined authentication method,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if user defined authentication is not used.</param>
		/// <returns><b>true</b> if a login attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>By default, MailBee won't even try to use authentication methods which are not
		/// listed by the server in its capabilities. This behavior can be changed by setting
		/// <see cref="F:MailBee.AuthenticationOptions.TryUnsupportedMethods" /> bit in <paramref name="authOptions" />.
		/// If, during the authentication attempt, the server reports that the method is unsupported,
		/// MailBee will try the next method in <paramref name="authMethods" /> until the compatible
		/// method is found or no more methods left. This behavior can be changed by setting
		/// <see cref="F:MailBee.AuthenticationOptions.UseSingleMethodOnly" /> bit in <paramref name="authOptions" />.</para>
		/// <para>Authentication methods are tried from more secure to less secure. If <paramref name="authMethods" />
		/// is set to <see cref="F:MailBee.AuthenticationMethods.Auto" /> and <paramref name="authOptions" /> is
		/// <see cref="F:MailBee.AuthenticationOptions.None" />, MailBee will try to use the most secure method
		/// supported by the server but will downgrade to less secure methods (to the simplest
		/// "LOGIN account password" authentication in the worst case) if better methods are not available.
		/// However, if the IMAP4 server prohibits using LOGIN command (LOGINDISABLED extension is enabled),
		/// regular authentication option won't be available.</para>
		/// <para>To use OAuth 2.0 authentication (XOAUTH2 in Gmail), see the example in <see cref="T:MailBee.OAuth2" /> topic.</para>
		/// </remarks>
		/// <example>This sample connects to an IMAP4 server and attempts to log in a user account
		/// using SASL NTLM method in Integrated Windows Authentication mode (passing credentials of the currently logged Windows user) even if
		/// NTLM is not listed in the server capabilities (the server may still support NTLM while not advertising this).
		/// Use of other authentication methods is not allowed by this sample (they do not support obtaining
		/// the current Windows user's credentials and thus will raise exception is empty credentials are supplied by the caller).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		/// imp.Connect("mail.domain.com");
		/// imp.Login(null, null, AuthenticationMethods.SaslNtlm, AuthenticationOptions.TryUnsupportedMethods, null);
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap
		/// imp.Connect("mail.domain.com")
		/// imp.Login(Nothing, Nothing, AuthenticationMethods.SaslNtlm, AuthenticationOptions.TryUnsupportedMethods, Nothing)
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D7A RID: 3450 RVA: 0x00033DA0 File Offset: 0x00032DA0
		public bool Login(string accountName, string password, AuthenticationMethods authMethods, AuthenticationOptions authOptions, SaslMethod authUserDefined)
		{
			return this.v.a(true, accountName, password, authMethods, authOptions, authUserDefined);
		}

		/// <summary>
		/// Logs in a mail account on the IMAP4 server.
		/// </summary>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when logging in a mailbox.</param>
		/// <returns><b>true</b> if a login attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>
		/// Authentication methods are tried from more secure to less secure. If <paramref name="authMethods" />
		/// is set to <see cref="F:MailBee.AuthenticationMethods.Auto" />, MailBee will try to use the most secure method
		/// supported by the server but will downgrade to less secure methods (to the simplest
		/// "LOGIN account password" authentication in the worst case) if better methods are not available.</para>
		/// <para>To use OAuth 2.0 authentication (XOAUTH2 in Gmail), see the example in <see cref="T:MailBee.OAuth2" /> topic.</para>
		/// </remarks>
		/// <example>This sample connects to an IMAP4 server and logs in a user account
		/// using secure authentication methods only. Use of insecure methods is not allowed.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		/// imp.Connect("mail.domain.com");
		/// imp.Login("jdoe@domain.com", "secret", AuthenticationMethods.SaslCramMD5 | AuthenticationMethods.SaslNtlm);
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap
		/// imp.Connect("mail.domain.com")
		/// imp.Login("jdoe@domain.com", "secret", AuthenticationMethods.SaslCramMD5 Or AuthenticationMethods.SaslNtlm)
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D7B RID: 3451 RVA: 0x00033DB5 File Offset: 0x00032DB5
		public bool Login(string accountName, string password, AuthenticationMethods authMethods)
		{
			return this.v.a(true, accountName, password, authMethods);
		}

		/// <summary>
		/// Logs in a mail account on the IMAP4 server.
		/// </summary>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <returns><b>true</b> if a login attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method will try to authenticate using the best (the most secure) authentication method
		/// supported by the server, but will downgrade to less secure methods (to the simplest
		/// "LOGIN account password" authentication in the worst case) if better methods are not available.</para>
		/// <para>You can also force using a particular authentication method with <see cref="M:MailBee.ImapMail.Imap.Login(System.String,System.String,MailBee.AuthenticationMethods)" /> overload passing a method
		/// like <see cref="F:MailBee.AuthenticationMethods.Regular" />.</para>
		/// <note>If <see cref="P:MailBee.Global.SafeMode" /> is <b>true</b>, MailBee will use the simplest "LOGIN account password" authentication
		/// by default (<see cref="F:MailBee.AuthenticationMethods.Regular" /> option). This can often help to troubleshoot login problems
		/// (some mail servers implement secure authentication methods incorrectly).</note>
		/// To use OAuth 2.0 authentication (XOAUTH2 in Gmail), see the example in <see cref="T:MailBee.OAuth2" /> topic.
		/// </remarks>
		/// <example>This sample connects to an IMAP4 server, logs in a user account, selects Inbox folder, and displays
		/// the total number of messages in this folder.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		/// imp.Connect("mail.domain.com");
		/// imp.Login("jdoe", "secret");
		/// imp.SelectFolder("INBOX");
		/// Console.WriteLine(imp.MessageCount + " message(s) in inbox");
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap
		/// imp.Connect("mail.domain.com")
		/// imp.Login("jdoe", "secret")
		/// imp.SelectFolder("INBOX")
		/// Console.WriteLine(imp.MessageCount &amp; " message(s) in inbox")
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D7C RID: 3452 RVA: 0x00033DC6 File Offset: 0x00032DC6
		public bool Login(string accountName, string password)
		{
			return this.v.f(true, accountName, password);
		}

		/// <summary>
		/// Begins an asynchronous request for a logging in an account on an IMAP4 server.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginConnect(System.String,System.Int32,System.Net.Sockets.Socket,System.Net.EndPoint,System.AsyncCallback,System.Object)" />
		/// <seealso cref="T:MailBee.SaslMethod" />
		/// </summary>
		/// <param name="targetName">The Service Principal Name of the server. Used only with GSSAPI/Kerberos authentication. You can leave it a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</param>
		/// <param name="domain">The user account domain on the server. Used only with NTLM and GSSAPI authentication. You can leave it a null reference to use the current domain.</param>
		/// <param name="accountName">The user account name on the server. You can leave it a null reference when using NTLM or GSSAPI and wish to authenticate as the current Windows user.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when logging in a mailbox.</param>
		/// <param name="authOptions">Specifies the options which affect login process.</param>
		/// <param name="authUserDefined">A reference to the instance of user defined authentication method,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if user defined authentication is not used.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous login process.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" />.</remarks>
		/// <example>This sample demonstrates asynchronous logging in an account and use of a callback function
		/// in a console application.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	// A callback function.
		/// 	private static void LoginCallback(IAsyncResult result)
		/// 	{
		/// 		Imap imp = (Imap)result.AsyncState;
		/// 		imp.EndLogin();
		/// 		imp.SelectFolder("INBOX");
		/// 		Console.WriteLine("Message #" + imp.Unseen + " is first unseen");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		imp.Connect("imap.somehost.com");
		///
		/// 		// Initiate an asynchronous login attempt.
		/// 		IAsyncResult ar = imp.BeginLogin(null, null, "jdoe", "secret",
		/// 			AuthenticationMethods.Auto, AuthenticationOptions.None,
		/// 			null, new AsyncCallback(LoginCallback), imp);
		///
		/// 		// Simulate some lengthy work here. At the same time,
		/// 		// login is executed on another thread.
		/// 		System.Threading.Thread.Sleep(3000);
		///
		/// 		// If the login attempt is still in progress, then wait until it's finished.
		/// 		while (imp.IsBusy) ar.AsyncWaitHandle.WaitOne();
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Class Sample
		/// 	' A callback function.
		/// 	Private Shared Sub LoginCallback(ByVal result As IAsyncResult)
		/// 		Dim imp As New Imap
		/// 		imp = result.AsyncState
		/// 		imp.EndLogin()
		/// 		imp.SelectFolder("INBOX")
		/// 		Console.WriteLine("Message #" &amp; imp.Unseen &amp; " is first unseen")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		imp.Connect("imap.somehost.com")
		///
		/// 		' Initiate an asynchronous login attempt.
		/// 		Dim ar = imp.BeginLogin(Nothing, Nothing, "jdoe", "secret", _
		/// 			AuthenticationMethods.Auto, AuthenticationOptions.None, _
		/// 			Nothing, New AsyncCallback(AddressOf LoginCallback), imp)
		///
		/// 		' Simulate some lengthy work here. At the same time 
		/// 		' login is executed on another thread.
		/// 		System.Threading.Thread.Sleep(3000)
		///
		/// 		' If the login attempt is still in progress, then wait until it's finished.
		/// 		While imp.IsBusy
		/// 			ar.AsyncWaitHandle.WaitOne()
		/// 		End While
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000D7D RID: 3453 RVA: 0x00033DD8 File Offset: 0x00032DD8
		[Obsolete("This method is obsolete in .NET 4.5+. Use LoginAsync instead.")]
		public IAsyncResult BeginLogin(string targetName, string domain, string accountName, string password, AuthenticationMethods authMethods, AuthenticationOptions authOptions, SaslMethod authUserDefined, AsyncCallback callback, object state)
		{
			return this.v.a(targetName, domain, accountName, password, authMethods, authOptions, authUserDefined, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous login request.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginLogin(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D7E RID: 3454 RVA: 0x00033DFF File Offset: 0x00032DFF
		public bool EndLogin()
		{
			return this.v.au();
		}

		/// <summary>
		/// Gets or sets the amount of time (in milliseconds) the component will wait for a response from the server.
		/// </summary>
		/// <value>The amount of time (in milliseconds) the component will wait for data to be received from the server
		/// before returning an error, or zero to wait indefinitely. The default value is <see cref="P:MailBee.Global.DefaultTimeout" />.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><see cref="P:MailBee.ImapMail.Imap.Timeout" /> is negative.</exception>
		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x00033E0C File Offset: 0x00032E0C
		// (set) Token: 0x06000D80 RID: 3456 RVA: 0x00033E19 File Offset: 0x00032E19
		public int Timeout
		{
			get
			{
				return this.v.ao();
			}
			set
			{
				this.v.f(value);
			}
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x00033E27 File Offset: 0x00032E27
		internal bool q()
		{
			return this.q != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.EnvelopeDownloaded" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.EnvelopeDownloaded" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D82 RID: 3458 RVA: 0x00033E32 File Offset: 0x00032E32
		protected internal void OnEnvelopeDownloaded(ImapEnvelopeDownloadedEventArgs args)
		{
			this.v.bp().a(this.q, this, args);
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x00033E4C File Offset: 0x00032E4C
		internal bool p()
		{
			return this.r != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.EnvelopeDataChunkReceived" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.EnvelopeDataChunkReceived" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D84 RID: 3460 RVA: 0x00033E57 File Offset: 0x00032E57
		protected internal void OnEnvelopeDataChunkReceived(ImapEnvelopeDataChunkReceivedEventArgs args)
		{
			this.v.bp().a(this.r, this, args);
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x00033E71 File Offset: 0x00032E71
		internal bool b()
		{
			return this.s != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.ServerStatus" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.ServerStatus" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D86 RID: 3462 RVA: 0x00033E7C File Offset: 0x00032E7C
		protected internal void OnServerStatus(ImapServerStatusEventArgs args)
		{
			this.v.bp().a(this.s, this, args);
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x00033E96 File Offset: 0x00032E96
		internal bool l()
		{
			return this.t != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.MessageStatus" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.MessageStatus" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D88 RID: 3464 RVA: 0x00033EA1 File Offset: 0x00032EA1
		protected internal void OnMessageStatus(ImapMessageStatusEventArgs args)
		{
			this.v.bp().a(this.t, this, args);
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x00033EBB File Offset: 0x00032EBB
		internal bool i()
		{
			return this.u != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.ImapMail.Imap.Idling" /> event.
		/// <seealso cref="E:MailBee.ImapMail.Imap.ServerStatus" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000D8A RID: 3466 RVA: 0x00033EC6 File Offset: 0x00032EC6
		protected internal void OnIdling(ImapIdlingEventArgs args)
		{
			this.v.bp().a(this.u, this, args);
		}

		/// <summary>
		/// Sends user-defined command to the server and receives the server response to this command.
		/// </summary>
		/// <param name="command">User-defined command text (without line terminator).</param>
		/// <param name="commandID">The ID (tag in IMAP4 terms) which will be prepended to the command text,
		/// or an empty string to let MailBee autogenerate the ID value,
		/// or a null reference (<b>Nothing</b> in Visual Basic) to send command without ID.</param>
		/// <returns><b>true</b> if the command was executed successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To use this method, the developer should have some knowledge of the IMAP4 protocol.</para>
		/// <para>If <paramref name="commandID" /> is non-empty string and not a null reference, MailBee will send the following request
		/// to the server (in C# terms): <c>commandID + " " + command + "\r\n"</c>.</para>
		/// <para>If <paramref name="commandID" /> is "" (<see cref="F:System.String.Empty" />), the entire request would be
		/// <c>"MBNxxxxxxxx" + " " + command + "\r\n"</c> where "xxxxxxxx" is an ordinal number of
		/// the issued command since the moment of establishing connection with the server.</para>
		/// <para>If <paramref name="commandID" /> is a null reference, the entire request would be
		/// <c>command + "\r\n"</c> (untagged request, also called "command continuation request").</para>
		/// <para>To analyze results of user-defined commands, the developer can use <see cref="M:MailBee.ImapMail.Imap.GetServerResponse" />
		/// and <see cref="M:MailBee.ImapMail.Imap.GetServerResponses(System.String)" /> methods.</para>
		/// <para>To check if the server supports the particular extension/capability, the developer can use <see cref="M:MailBee.ImapMail.Imap.GetExtension(System.String)" /> method
		/// passing the name of the capability.</para>
		/// </remarks>
		/// <example>This sample connects to the IMAP4 server, logs in the mail account, and sends
		/// IDLE and DONE commands (the server must support IDLE extension).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class)
		/// Imap imp = new Imap();
		/// imp.Connect("imap.company.com");
		/// imp.Login("jdoe", "secret");
		/// imp.ExecuteCustomCommand("IDLE", string.Empty);
		/// imp.ExecuteCustomCommand("DONE", null);
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim imp As New Imap
		/// imp.Connect("imap.company.com")
		/// imp.Login("jdoe", "secret")
		/// imp.ExecuteCustomCommand("IDLE", String.Empty)
		/// imp.ExecuteCustomCommand("DONE", Nothing)
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D8B RID: 3467 RVA: 0x00033EE0 File Offset: 0x00032EE0
		public bool ExecuteCustomCommand(string command, string commandID)
		{
			return this.v.e(true, command, commandID);
		}

		/// <summary>
		/// Begins an asynchronous request for sending the specified user-defined command to the server and getting the response.
		/// <seealso cref="M:MailBee.ImapMail.Imap.ExecuteCustomCommand(System.String,System.String)" />
		/// </summary>
		/// <param name="command">User-defined command text (without line terminator).</param>
		/// <param name="commandID">The ID (tag in IMAP4 terms) which will be prepended to the command text,
		/// or an empty string to let MailBee autogenerate the ID value,
		/// or a null reference (<b>Nothing</b> in Visual Basic) to send command without ID.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous user-defined command execution.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.ExecuteCustomCommand(System.String,System.String)" />.</remarks>
		/// <example>
		/// <para>This console sample shows how manage folders (create, delete, rename, subscribe, unsubscribe), expunge deleted messages, and issue NOOP asynchronously.</para>
		/// <para><see cref="M:MailBee.ImapMail.Imap.BeginExecuteCustomCommand(System.String,System.String,System.AsyncCallback,System.Object)" /> topic also includes the second WinForms sample of sending NOOP command asynchronously (see below).</para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Console.WriteLine("Input a new folder name to manage");
		/// 		string folderName = Console.ReadLine();
		///
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("imap.domain.com");
		/// 		imp.Login("jdoe@domain.com", "secret");
		///
		/// 		// Issue NOOP
		/// 		imp.BeginExecuteCustomCommand("NOOP", string.Empty, null, null);
		/// 		imp.EndExecuteCustomCommand();
		///
		/// 		// Create a new folder
		/// 		imp.BeginExecuteCustomCommand(
		/// 			"CREATE " + ImapUtils.ToUtf7QuotedString(folderName),
		/// 			string.Empty, null, null);
		/// 		imp.EndExecuteCustomCommand();
		///
		/// 		// Select the created folder (to demonstrate asynchronous Expunge).
		/// 		imp.BeginSelectFolder(folderName, false, null, null);
		/// 		imp.EndSelectFolder();
		///
		/// 		// Expunge deleted messages from this folder. This will actually do
		/// 		// nothing since the folder is empty but it shows the idea.
		/// 		imp.BeginExecuteCustomCommand("EXPUNGE", string.Empty, null, null);
		/// 		imp.EndExecuteCustomCommand();
		///
		/// 		// Deselect the folder (we could also call BeginClose(true, ...)
		/// 		// to close the folder and expunge the deleted messages instead of
		/// 		// sending EXPUNGE and calling BeginClose(false, ...).
		/// 		imp.BeginClose(false, null, null);
		/// 		imp.EndClose();
		///
		/// 		// Subscribe the created folder
		/// 		imp.BeginExecuteCustomCommand(
		/// 			"SUBSCRIBE " + ImapUtils.ToUtf7QuotedString(folderName),
		/// 			string.Empty, null, null);
		/// 		imp.EndExecuteCustomCommand();
		///
		/// 		// Unsubscribe the created folder
		/// 		imp.BeginExecuteCustomCommand(
		/// 			"UNSUBSCRIBE " + ImapUtils.ToUtf7QuotedString(folderName),
		/// 			string.Empty, null, null);
		/// 		imp.EndExecuteCustomCommand();
		///
		/// 		// Rename the created folder into "MyFolder".
		/// 		imp.BeginExecuteCustomCommand(
		/// 			"RENAME " + ImapUtils.ToUtf7QuotedString(folderName) + " " +
		/// 			ImapUtils.ToQuotedString("MyFolder"), string.Empty, null, null);
		/// 		imp.EndExecuteCustomCommand();
		///
		/// 		// Delete the created folder
		/// 		imp.BeginExecuteCustomCommand(
		/// 			"DELETE " + ImapUtils.ToQuotedString("MyFolder"), string.Empty,
		/// 			null, null);
		/// 		imp.EndExecuteCustomCommand();
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Console.WriteLine("Input a new folder name to manage")
		/// 		Dim folderName As String = Console.ReadLine()
		///
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("imap.domain.com")
		/// 		imp.Login("jdoe@domain.com", "secret")
		///
		/// 		' Issue NOOP
		/// 		imp.BeginExecuteCustomCommand("NOOP", String.Empty, Nothing, Nothing)
		/// 		imp.EndExecuteCustomCommand()
		///
		/// 		' Create a new folder
		/// 		imp.BeginExecuteCustomCommand( _
		/// 			"CREATE " &amp; ImapUtils.ToUtf7QuotedString(folderName), _
		/// 			String.Empty, Nothing, Nothing)
		/// 		imp.EndExecuteCustomCommand()
		///
		/// 		' Select the created folder (to demonstrate asynchronous Expunge).
		/// 		imp.BeginSelectFolder(folderName, False, Nothing, Nothing)
		/// 		imp.EndSelectFolder()
		///
		/// 		' Expunge deleted messages from this folder. This will actually do
		/// 		' nothing since the folder is empty but it shows the idea.
		/// 		imp.BeginExecuteCustomCommand("EXPUNGE", String.Empty, Nothing, Nothing)
		/// 		imp.EndExecuteCustomCommand()
		///
		/// 		' Deselect the folder (we could also call BeginClose(true, ...)
		/// 		' to close the folder and expunge the deleted messages instead of
		/// 		' sending EXPUNGE and calling BeginClose(false, ...).
		/// 		imp.BeginClose(False, Nothing, Nothing)
		/// 		imp.EndClose()
		///
		/// 		' Subscribe the created folder
		/// 		imp.BeginExecuteCustomCommand( _
		/// 			"SUBSCRIBE " &amp; ImapUtils.ToUtf7QuotedString(folderName), _
		/// 			String.Empty, Nothing, Nothing)
		/// 		imp.EndExecuteCustomCommand()
		///
		/// 		' Unsubscribe the created folder
		/// 		imp.BeginExecuteCustomCommand( _
		/// 			"UNSUBSCRIBE " &amp; ImapUtils.ToUtf7QuotedString(folderName), _
		/// 			String.Empty, Nothing, Nothing)
		/// 		imp.EndExecuteCustomCommand()
		///
		/// 		' Rename the created folder into "MyFolder".
		/// 		imp.BeginExecuteCustomCommand( _
		/// 			"RENAME " &amp; ImapUtils.ToUtf7QuotedString(folderName) &amp; " " &amp; _
		/// 			ImapUtils.ToQuotedString("MyFolder"), String.Empty, Nothing, Nothing)
		/// 		imp.EndExecuteCustomCommand()
		///
		/// 		' Delete the created folder
		/// 		imp.BeginExecuteCustomCommand( _
		/// 			"DELETE " &amp; ImapUtils.ToQuotedString("MyFolder"), String.Empty, _
		/// 			Nothing, Nothing)
		/// 		imp.EndExecuteCustomCommand()
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		/// <example>This WinForms sample shows how to send NOOP command asynchronously to keep the connection with the server alive for a long period of time.
		/// The same approach can be used to execute any IMAP4 command asynchronously.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // Put the code below inside your class.
		///
		/// System.Timers.Timer t = null;
		/// Imap imp = null;
		///
		/// // A callback function. Since it's called on Imap worker thread,
		/// // WinForms timer cannot be used here because it can only be used
		/// // on message loop thread.
		/// private void ExecuteCustomCommandCallback(IAsyncResult result)
		/// {
		/// 	Imap imp = (Imap)result.AsyncState;
		/// 	imp.EndExecuteCustomCommand();
		/// 	imp.Log.WriteLine("NOOP done");
		/// 	t.Start();
		/// }
		///
		/// // System.Timers.Timer.Elapsed event handler.
		/// private void OnElapsed(object sender, System.Timers.ElapsedEventArgs e)
		/// {
		/// 	t.Stop();
		///
		/// 	// Execute NOOP command in Imap worker thread.
		/// 	imp.BeginExecuteCustomCommand("NOOP", string.Empty,
		/// 		new AsyncCallback(ExecuteCustomCommandCallback), imp);
		/// }
		///
		/// // The actual code.
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	imp = new Imap();
		///
		/// 	// Enable logging to monitor background activity.
		/// 	imp.Log.Filename = @"C:\Temp\log.txt";
		/// 	imp.Log.Enabled = true;
		/// 	imp.Log.Clear();
		///
		/// 	// Connect to the server, login and select inbox.
		/// 	imp.Connect("imap.domain.com");
		/// 	imp.Login("jdoe", "secret");
		/// 	imp.SelectFolder("Inbox");
		///
		/// 	// Initialize timer to raise Elapsed event every 10 seconds.
		/// 	t = new System.Timers.Timer();
		/// 	t.Elapsed += new System.Timers.ElapsedEventHandler(OnElapsed);
		/// 	t.Interval = 10000;
		/// 	t.Start();
		/// }
		///
		/// // Shutdown Imap component on form closing.
		/// private void Form1_Closing(object sender,
		/// 	System.ComponentModel.CancelEventArgs e)
		/// {
		/// 	t.Stop();
		/// 	if (imp.IsBusy)
		/// 	{
		/// 		imp.EndExecuteCustomCommand();
		/// 	}
		/// 	// Disconnect from the server.
		/// 	imp.Disconnect();
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' Put the code below inside your class.
		///
		/// Dim t As System.Timers.Timer = Nothing
		/// Dim imp As Imap = Nothing
		///
		/// ' A callback function. Since it's called on Imap worker thread,
		/// ' WinForms timer cannot be used here because it can only be used
		/// ' on message loop thread.
		/// Private Sub ExecuteCustomCommandCallback(ByVal result As IAsyncResult)
		/// 	Dim imp As Imap = CType(result.AsyncState, Imap)
		/// 	imp.EndExecuteCustomCommand()
		/// 	imp.Log.WriteLine("NOOP done")
		/// 	t.Start()
		/// End Sub
		///
		/// ' System.Timers.Timer.Elapsed event handler.
		/// Private Sub OnElapsed(ByVal sender As Object, ByVal e As System.Timers.ElapsedEventArgs)
		/// 	t.Stop()
		///
		/// 	' Execute NOOP command in Imap worker thread.
		/// 	imp.BeginExecuteCustomCommand("NOOP", String.Empty, _
		/// 		New AsyncCallback(AddressOf ExecuteCustomCommandCallback), imp)
		/// End Sub
		///
		/// ' The actual code.
		/// Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	imp = New Imap
		///
		/// 	' Enable logging to monitor background activity.
		/// 	imp.Log.Filename = "C:\Temp\log.txt"
		/// 	imp.Log.Enabled = True
		/// 	imp.Log.Clear()
		///
		/// 	' Connect to the server, login and select inbox.
		/// 	imp.Connect("imap.domain.com")
		/// 	imp.Login("jdoe", "secret")
		/// 	imp.SelectFolder("Inbox")
		///
		/// 	' Initialize timer to raise Elapsed event every 10 seconds.
		/// 	t = New System.Timers.Timer
		/// 	AddHandler t.Elapsed, AddressOf OnElapsed
		/// 	t.Interval = 10000
		/// 	t.Start()
		/// End Sub
		///
		/// ' Shutdown Imap component on form closing.
		/// Private Sub Form1_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs)
		/// 	t.Stop()
		/// 	If imp.IsBusy Then
		/// 		imp.EndExecuteCustomCommand()
		/// 	End If
		/// 	' Disconnect from the server.
		/// 	imp.Disconnect()
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06000D8C RID: 3468 RVA: 0x00033EF0 File Offset: 0x00032EF0
		[Obsolete("This method is obsolete in .NET 4.5+. Use ExecuteCustomCommanAsync instead.")]
		public IAsyncResult BeginExecuteCustomCommand(string command, string commandID, AsyncCallback callback, object state)
		{
			return this.v.a(command, commandID, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for sending user-defined command to the server.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginExecuteCustomCommand(System.String,System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D8D RID: 3469 RVA: 0x00033F02 File Offset: 0x00032F02
		public bool EndExecuteCustomCommand()
		{
			return this.v.p();
		}

		/// <summary>
		/// Creates a new folder (mailbox in IMAP4 terms) in the IMAP4 account.
		/// </summary>
		/// <param name="folderName">The full name of the folder to be created.</param>
		/// <returns><b>true</b> if the folder was created successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>The developer should specify the full name of the folder (including all parent folders' names
		/// if the new folder should be a subfolder of another existing folder). For instance, <c>imap.CreateFolder("Orders")</c>
		/// call will create "Orders" folder, not "Inbox/Orders" even if "Inbox" folder is currently selected.</para>
		/// <para>This method automatically creates parent folders if required. For instance, if <paramref name="folderName" /> is "Archive/April/29"
		/// and there is no "Archive" folder in the account, this method will create "Archive", "Archive/April", and "Archive/April/29" folders.</para>
		/// <note>Although the most popular delimiter char for separating folder levels is "/", some
		/// IMAP4 servers may use "\", ".", etc, or even do not support folder hierarchy at all (flat names).
		/// The developer can obtain the folder delimiter char adopted by the current server using <see cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean,System.String,System.String)" />
		/// method.</note>
		/// <note>Depending on the mail server implementation, folder names other than "Inbox"
		/// may be case-sensitive ("Drafts", "DRAFTS", and "drafts" may designate different folder names).</note>
		/// <para>MailBee fully supports international folder names encoded with UTF-7 Modified encoding.</para>
		/// <para>To create a folder asynchronously, see the sample code in <see cref="M:MailBee.ImapMail.Imap.BeginExecuteCustomCommand(System.String,System.String,System.AsyncCallback,System.Object)" /> topic.</para>
		/// </remarks>
		/// <example>This sample connects to the IMAP4 server, logs in the mail account, and creates
		/// Orders subfolder in Inbox. If the server does not support subfolders, "Inbox/Orders" folder is created.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class)
		/// Imap imp = new Imap();
		///
		/// // Connect to the server and log in the account.
		/// imp.Connect("imap4.company.com");
		/// imp.Login("jdoe@company.com", "secret");
		///
		/// // Determine what delimiter char is on the server.
		/// FolderCollection delim = imp.DownloadFolders(false, string.Empty, string.Empty);
		///
		/// string folderName = null;
		/// if (delim.Count == 0)
		/// {
		/// 	Console.WriteLine("Bad IMAP4 server");
		/// }
		/// else if (delim[0].Delimiter == null)
		/// {
		/// 	folderName = "Inbox/Orders";
		/// 	Console.WriteLine("Folder names are flat. Will create " + folderName + " folder.");
		/// }
		/// else
		/// {
		/// 	folderName = "Inbox" + delim[0].Delimiter + "Orders";
		/// 	Console.WriteLine("Will create " + folderName + " folder.");
		/// }
		///
		/// // Create folder
		/// imp.CreateFolder(folderName);
		/// Console.WriteLine(folderName + " folder successfully created.");
		///
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim imp As New Imap
		///
		/// ' Connect to the server and log in the account.
		/// imp.Connect("imap4.company.com")
		/// imp.Login("jdoe@company.com", "secret")
		///
		/// ' Determine what delimiter char is on the server.
		/// Dim delim As FolderCollection = _
		/// 	imp.DownloadFolders(False, String.Empty, String.Empty)
		///
		/// Dim folderName As String
		///
		/// If delim.Count = 0 Then
		/// 	Console.WriteLine("Bad IMAP4 server")
		/// ElseIf delim(0).Delimiter Is Nothing Then
		/// 	folderName = "Inbox/Orders"
		/// 	Console.WriteLine("Folder names are flat. Will create " &amp; folderName &amp; " folder.")
		/// Else
		/// 	folderName = "Inbox" &amp; delim(0).Delimiter &amp; "Orders"
		/// 	Console.WriteLine("Will create " &amp; folderName &amp; " folder.")
		/// End If
		///
		/// ' Create folder
		/// imp.CreateFolder(folderName)
		/// Console.WriteLine(folderName &amp; " folder successfully created.")
		///
		/// ' Disconnect from the server.
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D8E RID: 3470 RVA: 0x00033F0F File Offset: 0x00032F0F
		public bool CreateFolder(string folderName)
		{
			return this.v.a(true, folderName);
		}

		/// <summary>
		/// Deletes an existing folder (mailbox in IMAP4 terms) from the IMAP4 account.
		/// </summary>
		/// <param name="folderName">The full name of the folder to be deleted.</param>
		/// <returns><b>true</b> if the folder was deleted successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>The developer should specify the full name of the folder (including all parent folders' names
		/// if the folder is a a subfolder of another existing folder). See <see cref="M:MailBee.ImapMail.Imap.CreateFolder(System.String)" /> topic
		/// for details regarding folder names.</para>
		/// <note>If the folder contains subfolders, the mail server may not allow the client to delete it. It's permitted, however,
		/// to delete a folder which does not contain any subfolders but does contain some e-mail messages in it. The currently selected folder and
		/// Inbox folder cannot be deleted under any circumstances.</note>
		/// <para>To delete a folder asynchronously, see the sample code in <see cref="M:MailBee.ImapMail.Imap.BeginExecuteCustomCommand(System.String,System.String,System.AsyncCallback,System.Object)" /> topic.</para>
		/// </remarks>
		/// <example>This sample connects to the IMAP4 server, logs in the mail account, and removes
		/// all folders except Inbox, Sent, Drafts and their subfolders. If certain folders to be removed contain
		/// subfolders, these subfolders are removed first.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class)
		/// Imap imp = new Imap();
		///
		/// // Connect to the server and log in the account.
		/// imp.Connect("imap4.company.com");
		/// imp.Login("jdoe@company.com", "secret");
		///
		/// FolderCollection folders = null;
		///
		/// // We may need to iterate through folders collection multiple
		/// // times. For instance, if certain folder to be deleted contains
		/// // subfolders, we should delete this subfolders first and then
		/// // try again. However, using folders.Reverse() optimization
		/// // reduces the number of iterations. Without Reverse, subfolders
		/// // usually appear in the end of the list (thus, all parent folders
		/// // which are in the beginning of the list could not be deleted during
		/// // the first iteration). With Reverse, subfolders will come before
		/// // their parent folders in the list. Thus, if we use Reverse and
		/// // the mail server always returns parent folders before their
		/// // subfolders, we'll delete all the folders in a single pass.
		/// for (;;)
		/// {
		/// 	bool deletedAnything = false;
		/// 	int processedCount = 0;
		///
		/// 	// Get the list of folders in descending order (so that
		/// 	// subfolders come first). Alternatively, we could use
		/// 	// 'for' loop (instead of 'foreach') with descending
		/// 	// counter variable (i.e. i-- instead of i++).
		/// 	folders = imp.DownloadFolders();
		/// 	folders.Reverse();
		///
		/// 	foreach (Folder imapFolder in folders)
		/// 	{
		/// 		if (!imapFolder.IsValid)
		/// 		{
		/// 			Console.WriteLine("IMAP4 folder list is corrupted");
		/// 			break;
		/// 		}
		/// 		else
		/// 		{
		/// 			string folderName = imapFolder.Name.ToLower();
		///
		/// 			// Check folder names in case-insensitive manner...
		/// 			if (folderName == "inbox" ||
		/// 				folderName == "sent" ||
		/// 				folderName == "drafts")
		/// 			{
		/// 				processedCount++;
		/// 			}
		/// 			else
		/// 			{
		/// 				try
		/// 				{
		/// 					// ...but pass original name when deleting.
		/// 					imp.DeleteFolder(imapFolder.Name);
		///
		/// 					// Remember this deletion attempt succeeded.
		/// 					processedCount++;
		/// 					deletedAnything = true;
		/// 				}
		/// 				catch (MailBeeImapNegativeResponseException e)
		/// 				{
		/// 					// If the server responded with "NO" response,
		/// 					// it usually means the folder contains,
		/// 					// sub-folders so we need to delete them first
		/// 					// (i.e. that's normal situation). If, however,
		/// 					// the response is BAD, this is the real problem,
		/// 					// and we'll re-throw the exception in this case.
		/// 					if (e.CompletionResult != "NO")
		/// 					{
		/// 						throw;
		/// 					}
		/// 				}
		/// 			}
		/// 		}
		/// 	}
		///
		/// 	if (processedCount == folders.Count || !deletedAnything)
		/// 	{
		/// 		// If we successfully processed all the folders or
		/// 		// no folders have been deleted during the last iteration,
		/// 		// it means we deleted everything we should or could.
		/// 		break;
		/// 	}
		/// }
		///
		/// // Display the list of folders remained after performing clean-up.
		/// folders = imp.DownloadFolders();
		/// foreach (Folder imapFolder in folders)
		/// {
		/// 	Console.WriteLine(imapFolder.Name);
		/// }
		///
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim imp As New Imap
		///
		/// ' Connect to the server and log in the account.
		/// imp.Connect("imap4.company.com")
		/// imp.Login("jdoe@company.com", "secret")
		///
		/// Dim folders As FolderCollection = Nothing
		///
		/// ' We may need to iterate through folders collection multiple
		/// ' times. For instance, if certain folder to be deleted contains
		/// ' subfolders, we should delete this subfolders first and then
		/// ' try again. However, using folders.Reverse() optimization
		/// ' reduces the number of iterations. Without Reverse, subfolders
		/// ' usually appear in the end of the list (thus, all parent folders
		/// ' which are in the beginning of the list could not be deleted during
		/// ' the first iteration). With Reverse, subfolders will come before
		/// ' their parent folders in the list. Thus, if we use Reverse and
		/// ' the mail server always returns parent folders before their
		/// ' subfolders, we'll delete all the folders in a single pass.
		///
		/// Do
		/// 	Dim deletedAnything As Boolean = False
		/// 	Dim processedCount As Integer = 0
		///
		/// 	' Get the list of folders in descending order (so that
		/// 	' subfolders come first). Alternatively, we could use
		/// 	' 'For' loop (instead of 'For Each') with descending
		/// 	' counter variable (i.e. 'i -= 1' instead of 'i += 1').
		/// 	folders = imp.DownloadFolders()
		/// 	folders.Reverse()
		///
		/// 	For Each imapFolder As Folder In folders
		/// 		If Not imapFolder.IsValid Then
		/// 			Console.WriteLine("IMAP4 folder list is corrupted")
		/// 			Exit Do
		/// 		Else
		/// 			Dim folderName As String = imapFolder.Name.ToLower()
		///
		/// 			' Check folder names in case-insensitive manner...
		/// 			If folderName = "inbox" OrElse folderName = "sent" OrElse _
		/// 				folderName = "drafts" Then
		///
		/// 				processedCount += 1
		/// 			Else
		/// 				Try
		/// 					' ...but pass original name when deleting.
		/// 					imp.DeleteFolder(imapFolder.Name)
		///
		/// 					' Remember this deletion attempt succeeded.
		/// 					processedCount += 1
		/// 					deletedAnything = True
		///
		/// 				Catch e As MailBeeImapNegativeResponseException
		/// 					' If the server responded with "NO" response,
		/// 					' it usually means the folder contains,
		/// 					' sub-folders so we need to delete them first
		/// 					' (i.e. that's normal situation). If, however,
		/// 					' the response is BAD, this is the real problem,
		/// 					' and we'll re-throw the exception in this case.
		/// 					If e.CompletionResult &lt;&gt; "NO" Then
		/// 						Throw
		/// 					End If
		/// 				End Try
		/// 			End If
		/// 		End If
		/// 	Next
		///
		/// 	If processedCount = folders.Count OrElse Not deletedAnything Then
		/// 		' If we successfully processed all the folders or
		/// 		' no folders have been deleted during the last iteration,
		/// 		' it means we deleted everything we should or could.
		/// 		Exit Do
		/// 	End If
		/// Loop While True
		///
		/// ' Display the list of folders remained after performing clean-up.
		/// folders = imp.DownloadFolders()
		/// For Each imapFolder As Folder In folders
		/// 	Console.WriteLine(imapFolder.Name)
		/// Next
		///
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D8F RID: 3471 RVA: 0x00033F1E File Offset: 0x00032F1E
		public bool DeleteFolder(string folderName)
		{
			return this.v.f(true, folderName);
		}

		/// <summary>
		/// Renames an existing folder (mailbox in IMAP4 terms) of the IMAP4 account.
		/// </summary>
		/// <param name="oldName">The full name of the folder to be renamed.</param>
		/// <param name="newName">The new full name of the folder.</param>
		/// <returns><b>true</b> if the folder was renamed successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// The developer should specify the full names of the folder (including all parent folders' names
		/// if the folder is or should become a subfolder of another existing folder). See <see cref="M:MailBee.ImapMail.Imap.CreateFolder(System.String)" /> topic
		/// for details regarding folder names.
		/// <note>Inbox folder cannot be renamed.</note>
		/// <para>To rename a folder asynchronously, see the sample code in <see cref="M:MailBee.ImapMail.Imap.BeginExecuteCustomCommand(System.String,System.String,System.AsyncCallback,System.Object)" /> topic.</para>
		/// </remarks>
		/// <example>This sample connects to the IMAP4 server, logs in the mail account, and renames "Sent" to "Sent Items".
		/// Before renaming, the sample code checks if "Sent" exists and "Sent Items" does not already exist, and
		/// displays the corresponding warning is these conditions are not met.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class)
		/// Imap imp = new Imap();
		///
		/// // Connect to the server and log in the account.
		/// imp.Connect("imap4.company.com");
		/// imp.Login("jdoe@company.com", "secret");
		///
		/// // First, check if "Sent" exists and "Sent Items" does not exist. To
		/// // determine this, we'll will get the list of root level folders only
		/// // (we could have received all the folders, but it's more effecient
		/// // to download only root ones since we're going to rename a root level
		/// // folder into another root level name).
		///
		/// string sentFolderName = null;
		/// bool isSentItems = false;
		/// FolderCollection folders = imp.DownloadFolders(false, string.Empty, "%");
		///
		/// foreach (Folder imapFolder in folders)
		/// {
		/// 	string folderName = imapFolder.Name.ToLower();
		/// 	if (folderName == "sent")
		/// 	{
		/// 		sentFolderName = imapFolder.Name;
		/// 	} 
		/// 	else if (folderName == "sent items")
		/// 	{
		/// 		isSentItems = true;
		/// 	}
		/// }
		///
		/// if (sentFolderName == null)
		/// {
		/// 	Console.WriteLine("Sent folder does not exist.");
		/// }
		/// else if (isSentItems)
		/// {
		/// 	Console.WriteLine("'Sent Items' folder already exists.");
		/// }
		/// else
		/// {
		/// 	imp.RenameFolder(sentFolderName, "Sent Items");
		/// 	Console.WriteLine(sentFolderName + " renamed to 'Sent Items'.");
		/// }
		///
		/// imp.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim imp As New Imap
		///
		/// ' Connect to the server and log in the account.
		/// imp.Connect("imap4.company.com")
		/// imp.Login("jdoe@company.com", "secret")
		///
		/// ' First, check if "Sent" exists and "Sent Items" does not exist. To
		/// ' determine this, we'll will get the list of root level folders only
		/// ' (we could have received all the folders, but it's more efficient
		/// ' to download only root ones since we're going to rename a root level
		/// ' folder into another root level name).
		///
		/// Dim sentFolderName As String = Nothing
		/// Dim isSentItems As Boolean = False
		/// Dim folders As FolderCollection = _
		/// 	imp.DownloadFolders(False, String.Empty, "%")
		///
		/// For Each imapFolder As Folder In folders
		/// 	Dim folderName As String = imapFolder.Name.ToLower()
		/// 	If folderName = "sent" Then
		/// 		sentFolderName = imapFolder.Name
		/// 	ElseIf folderName = "sent items" Then
		/// 		isSentItems = True
		/// 	End If
		/// Next
		///
		/// If sentFolderName Is Nothing Then
		/// 	Console.WriteLine("Sent folder does not exist.")
		/// ElseIf isSentItems Then
		/// 	Console.WriteLine("'Sent Items' folder already exists.")
		/// Else
		/// 	imp.RenameFolder(sentFolderName, "Sent Items")
		/// 	Console.WriteLine(sentFolderName &amp; " renamed to 'Sent Items'.")
		/// End If
		///
		/// imp.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06000D90 RID: 3472 RVA: 0x00033F2D File Offset: 0x00032F2D
		public bool RenameFolder(string oldName, string newName)
		{
			return this.v.c(true, oldName, newName);
		}

		/// <summary>
		/// Subscribes to the specified folder (mailbox in IMAP4 terms) of the IMAP4 account.
		/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean)" />
		/// </summary>
		/// <param name="folderName">The full name of the folder to be subscribed.</param>
		/// <returns><b>true</b> if the folder was subscribed successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method adds the specified folder to the server's set of "active" or "subscribed" folders as returned by
		/// <see cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean)" /> method when <b>subscribedOnly</b> is set to <b>true</b>.</para>
		/// <para>
		/// The developer should specify the full name of the folder (including all parent folders' names
		/// if the folder is  subfolder of another existing folder). See <see cref="M:MailBee.ImapMail.Imap.CreateFolder(System.String)" /> topic
		/// for details regarding folder names.
		/// </para>
		/// <para>To subscribe to a folder asynchronously, see the sample code in <see cref="M:MailBee.ImapMail.Imap.BeginExecuteCustomCommand(System.String,System.String,System.AsyncCallback,System.Object)" /> topic.</para>
		/// </remarks>
		// Token: 0x06000D91 RID: 3473 RVA: 0x00033F3D File Offset: 0x00032F3D
		public bool SubscribeFolder(string folderName)
		{
			return this.v.b(true, folderName);
		}

		/// <summary>
		/// Unsubscribes the previously subscribed folder (mailbox in IMAP4 terms) of the IMAP4 account.
		/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean)" />
		/// </summary>
		/// <param name="folderName">The full name of the folder to be unsubscribed.</param>
		/// <returns><b>true</b> if the folder was unsubscribed successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method removes the specified folder from the server's set of "active" or "subscribed" folders as returned by
		/// <see cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean)" /> method when <b>subscribedOnly</b> is set to <b>true</b>.</para>
		/// <para>
		/// The developer should specify the full name of the folder (including all parent folders' names
		/// if the folder is  subfolder of another existing folder). See <see cref="M:MailBee.ImapMail.Imap.CreateFolder(System.String)" /> topic
		/// for details regarding folder names.
		/// </para>
		/// <para>To unsubscribe a folder asynchronously, see the sample code in <see cref="M:MailBee.ImapMail.Imap.BeginExecuteCustomCommand(System.String,System.String,System.AsyncCallback,System.Object)" /> topic.</para>
		/// </remarks>
		// Token: 0x06000D92 RID: 3474 RVA: 0x00033F4C File Offset: 0x00032F4C
		public bool UnsubscribeFolder(string folderName)
		{
			return this.v.d(true, folderName);
		}

		/// <summary>
		/// Selects the specified folder (mailbox in IMAP4 terms) for read-only access.
		/// <seealso cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" />
		/// <seealso cref="P:MailBee.ImapMail.Imap.IsFolderSelected" />
		/// </summary>
		/// <param name="folderName">The full name of the folder to be selected.</param>
		/// <returns><b>true</b> if the folder was selected successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>
		/// When the folder is selected for read-only access, the selected folder is identified as read-only.
		/// No changes to the permanent state of the folder, including per-user state, are permitted;
		/// in particular, when messages are downloaded, they won't lose the \Recent flag.</para>
		/// <para>To select the folder for read-write access, the developer should use <see cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" /> method.</para>
		/// <para>
		/// The developer should specify the full name of the folder (including all parent folders' names
		/// if the folder is  subfolder of another existing folder). See <see cref="M:MailBee.ImapMail.Imap.CreateFolder(System.String)" /> topic
		/// for details regarding folder names.
		/// </para>
		/// </remarks>
		/// <example>This sample connects to the IMAP4 server, logs in the mail account, selects Inbox folder in read-only mode, and downloads the last message
		/// without loosing \Recent flag (if the message has this flag set).
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("mail.domain.com");
		/// 		imp.Login("jdoe", "secret");
		///
		/// 		// Select the folder in read-only mode.
		/// 		imp.ExamineFolder("Inbox");
		///
		/// 		if (imp.MessageCount &gt; 0)
		/// 		{
		/// 			// Download and save last message into a file.
		/// 			// If the message is recent, it won't loose \Recent flag.
		/// 			MailMessage msg = imp.DownloadEntireMessage(imp.MessageCount, false);
		/// 			msg.SaveMessage(@"C:\Temp\msg.eml");
		/// 		}
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		///
		/// 	Sub Main(ByVal args As String())
		/// 		' The actual code (put it into a method of your class)
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("imap4.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		' Select the folder in read-only mode.
		/// 		imp.ExamineFolder("Inbox")
		///
		/// 		If imp.MessageCount &gt; 0 Then
		/// 			' Download and save last message into a file.
		/// 			' If the message is recent, it won't loose \Recent flag.
		/// 			Dim msg As MailMessage = imp.DownloadEntireMessage(imp.MessageCount, False)
		/// 			msg.SaveMessage("C:\Temp\msg.eml")
		/// 		End If
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000D93 RID: 3475 RVA: 0x00033F5B File Offset: 0x00032F5B
		public bool ExamineFolder(string folderName)
		{
			return this.v.a(true, folderName, true);
		}

		/// <summary>
		/// Selects the specified folder (mailbox in IMAP4 terms) for read-write access.
		/// <seealso cref="M:MailBee.ImapMail.Imap.ExamineFolder(System.String)" />
		/// <seealso cref="P:MailBee.ImapMail.Imap.IsFolderSelected" />
		/// </summary>
		/// <param name="folderName">The full name of the folder to be selected.</param>
		/// <returns><b>true</b> if the folder was selected successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To select the folder for read-only access, the developer should use <see cref="M:MailBee.ImapMail.Imap.ExamineFolder(System.String)" /> method.</para>
		/// <para>
		/// The developer should specify the full name of the folder (including all parent folders' names
		/// if the folder is  subfolder of another existing folder). See <see cref="M:MailBee.ImapMail.Imap.CreateFolder(System.String)" /> topic
		/// for details regarding folder names.
		/// </para>
		/// </remarks>
		/// <example>This sample connects to the IMAP4 server, logs in the mail account, selects Inbox folder, and marks all messages as seen (read).
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	 static void Main(string[] args)
		/// 	 {
		/// 		 Imap imp = new Imap();
		///
		/// 		 // Connect to the server and log in the account.
		/// 		 imp.Connect("imap.company.com");
		/// 		 imp.Login("jdoe", "secret");
		///
		/// 		 // Select the folder.
		/// 		 imp.SelectFolder("Inbox");
		///
		/// 		 imp.SetMessageFlags(Imap.AllMessages, false,
		/// 			 SystemMessageFlags.Seen, MessageFlagAction.Add);
		///
		/// 		 imp.Disconnect();
		/// 	 }
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		///
		/// 	Sub Main(ByVal args As String())
		/// 		' The actual code (put it into a method of your class)
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("imap4.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		' Select the folder.
		/// 		imp.SelectFolder("Inbox")
		///
		/// 		If imp.MessageCount &gt; 0 Then
		/// 			' Download and save last message into a file.
		/// 			' If the message is recent, it won't loose \Recent flag.
		/// 			Dim msg As MailBee.Mime.MailMessage = _
		/// 				imp.DownloadEntireMessage(imp.MessageCount, False)
		/// 			msg.SaveMessage("C:\Temp\msg.eml")
		/// 		End If
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000D94 RID: 3476 RVA: 0x00033F6B File Offset: 0x00032F6B
		public bool SelectFolder(string folderName)
		{
			return this.v.a(true, folderName, false);
		}

		/// <summary>
		/// Begins an asynchronous request for selecting a folder in an account on an IMAP4 server.
		/// <seealso cref="M:MailBee.ImapMail.Imap.ExamineFolder(System.String)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" />
		/// </summary>
		/// <param name="folderName">The full name of the folder to be selected.</param>
		/// <param name="readOnly">Indicates if the folder should be selected in read-only mode.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous select folder process.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" /> (if <paramref name="readOnly" /> is <b>false</b>) or
		/// <see cref="M:MailBee.ImapMail.Imap.ExamineFolder(System.String)" /> (if <paramref name="readOnly" /> is <b>true</b>).</remarks>
		/// <example>This sample demonstrates asynchronous selecting a folder and use of a callback function
		/// in a console application.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	// A callback function.
		/// 	private static void SelectFolderCallback(IAsyncResult result)
		/// 	{
		/// 		Imap imp = (Imap)result.AsyncState;
		/// 		imp.EndSelectFolder();
		/// 		Console.WriteLine("Overall size of all messages in the inbox is " +
		/// 			imp.GetFolderSize() + " bytes");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		imp.Connect("imap4.somehost.com");
		/// 		imp.Login("jdoe@somehost.com", "secret");
		///
		/// 		// Initiate an asynchronous select folder attempt.
		/// 		IAsyncResult ar = imp.BeginSelectFolder("Inbox", false,
		/// 			new AsyncCallback(SelectFolderCallback), imp);
		///
		/// 		// Simulate some lengthy work here. At the same time,
		/// 		// folder selection is executed on another thread.
		/// 		System.Threading.Thread.Sleep(3000);
		///
		/// 		// If the folder selection attempt is still in progress,
		/// 		// then wait until it's finished.
		/// 		while (imp.IsBusy) ar.AsyncWaitHandle.WaitOne();
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		///
		/// 	' A callback function.
		/// 	Private Sub SelectFolderCallback(ByVal result As IAsyncResult)
		/// 		Dim imp As Imap = CType(result.AsyncState, Imap)
		/// 		imp.EndSelectFolder()
		/// 		Console.WriteLine("Overall size of all messages in the inbox is " &amp; _
		/// 			imp.GetFolderSize() &amp; " bytes")
		/// 	End Sub
		///
		/// 	Sub Main()
		/// 		' The actual code (put it into a method of your class)
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("imap4.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		' Initiate an asynchronous select folder attempt.
		/// 		Dim ar As IAsyncResult = imp.BeginSelectFolder("Inbox", False, _
		/// 			New AsyncCallback(AddressOf SelectFolderCallback), imp)
		///
		/// 		' Simulate some lengthy work here. At the same time,
		/// 		' folder selection is executed on another thread.
		/// 		System.Threading.Thread.Sleep(3000)
		///
		/// 		' If the folder selection attempt is still in progress,
		/// 		' then wait until it's finished.
		/// 		While imp.IsBusy
		/// 			ar.AsyncWaitHandle.WaitOne()
		/// 		End While
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000D95 RID: 3477 RVA: 0x00033F7B File Offset: 0x00032F7B
		[Obsolete("This method is obsolete in .NET 4.5+. Use SelectFolderAsync instead.")]
		public IAsyncResult BeginSelectFolder(string folderName, bool readOnly, AsyncCallback callback, object state)
		{
			return this.v.a(folderName, readOnly, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous select folder request.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginSelectFolder(System.String,System.Boolean,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D96 RID: 3478 RVA: 0x00033F8D File Offset: 0x00032F8D
		public bool EndSelectFolder()
		{
			return this.v.v();
		}

		/// <summary>
		/// Unselects the currently selected folder and optionally removes all messages having \Deleted flag set from the folder.
		/// <seealso cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.Expunge(System.String,System.Boolean)" />
		/// </summary>
		/// <param name="expungeDeleted">If <b>true</b>, the messages marked as deleted will be permanently removed from the folder.</param>
		/// <returns><b>true</b> if the folder was unselected successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>If <paramref name="expungeDeleted" /> is <b>true</b>, this method sends CLOSE command to the IMAP4 server.
		/// This commands expunges all messages marked as deleted from the selected folder, and then unselects the folder.
		/// </para>
		/// <para>If <paramref name="expungeDeleted" /> is <b>false</b>, this method simply unselects the currently selected folder.
		/// No messages are expunged. Unselecting is performed either via UNSELECT command if the server supports UNSELECT capability
		/// or via SELECT command without argument if UNSELECT capability is not supported.</para>
		/// <note>Another way of keeping messages marked as deleted without expunging them is calling <see cref="M:MailBee.ImapMail.Imap.Disconnect" /> method or
		/// selecting another folder using <see cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" /> or <see cref="M:MailBee.ImapMail.Imap.ExamineFolder(System.String)" /> method.
		/// <c>Close(false)</c> should only be used when the developer needs to close the current folder but retain the connection
		/// and do not select another folder.
		/// </note>
		/// </remarks>
		// Token: 0x06000D97 RID: 3479 RVA: 0x00033F9A File Offset: 0x00032F9A
		public bool Close(bool expungeDeleted)
		{
			return this.v.a(true, expungeDeleted);
		}

		/// <summary>
		/// Unselects the currently selected folder and removes all messages having \Deleted flag set from the folder.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Disconnect" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.Expunge(System.String,System.Boolean)" />
		/// </summary>
		/// <returns><b>true</b> if the folder was unselected successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To avoid expunging messages marked as deleted, the developer should not call this method and simply close
		/// the connection with <see cref="M:MailBee.ImapMail.Imap.Disconnect" /> method. Another way is to select a different folder or simply unselect
		/// the current folder using <c>Close(false)</c> call.
		/// </para>
		/// <para>To expunge messages marked as deleted without unselecting the current folder, <see cref="M:MailBee.ImapMail.Imap.Expunge(System.String,System.Boolean)" /> method should be called.</para>
		/// </remarks>
		/// <example>This sample marks the first message in Sent folder as deleted, and then closes this folder expunging deleted messages.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("imap.company.com");
		/// 		imp.Login("jdoe", "secret");
		///
		/// 		// Select Sent folder.
		/// 		imp.SelectFolder("Sent");
		///
		/// 		// Mark message #1 as deleted.
		/// 		imp.SetMessageFlags("1", false,
		/// 			SystemMessageFlags.Deleted, MessageFlagAction.Add);
		///
		/// 		// Close the folder and expunge deleted messages.
		/// 		imp.Close();
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' The actual code (put it into a method of your class)
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("imap4.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		' Select Sent folder.
		/// 		imp.SelectFolder("Sent")
		///
		/// 		' Mark message #1 as deleted.
		/// 		imp.SetMessageFlags("1", False, _
		/// 			SystemMessageFlags.Deleted, MessageFlagAction.Add)
		///
		/// 		' Close the folder and expunge deleted messages.
		/// 		imp.Close()
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000D98 RID: 3480 RVA: 0x00033FA9 File Offset: 0x00032FA9
		public bool Close()
		{
			return this.v.a(true, true);
		}

		/// <summary>
		/// Begins an asynchronous request for closing (unselecting) the currently selected folder and optional removing of messages marked as deleted from this folder.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Close(System.Boolean)" />
		/// </summary>
		/// <param name="expungeDeleted">Indicates if the messages marked as deleted must be expunged.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous unselecting folder and expunging deleted messages process.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.Close(System.Boolean)" />.</remarks>
		/// <example>This WinForms sample demonstrates asynchronous unselecting the Inbox folder and expunging of all deleted messages if any.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // Put the code below inside your class.
		///
		/// Imap imp = null;
		/// bool finished = false;
		///
		/// // A callback function. Since it's called on Imap worker thread,
		/// // it cannot update controls on the form or otherwise access UI.
		/// // The only UI-related action permitted in worker thread is
		/// // displaying a message box (MessageBox.Show).
		/// // Any updates of UI must take place on message loop thread.
		/// // See BeginSearch method example on how to update UI in callbacks.
		/// private void CloseCallback(IAsyncResult result)
		/// {
		/// 	imp.EndClose();
		/// 	finished = true;
		/// }
		///
		/// // The actual code.
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	imp = new Imap();
		///
		/// 	// Connect to the server, login and select inbox.
		/// 	imp.Connect("mail.company.com");
		/// 	imp.Login("jdoe@company.com", "secret");
		/// 	imp.SelectFolder("Inbox");
		///
		/// 	// Start async close/expunge operation.
		/// 	imp.BeginClose(true, new AsyncCallback(CloseCallback), null);
		///
		/// 	// Wait until it's finished.
		/// 	while (!finished)
		/// 	{
		/// 		// Process events on message loop thread.
		/// 		// Alternatively, we could set imp.RaiseEventsOnMessageLoop
		/// 		// to false and use imp.Wait method to perform waiting.
		/// 		System.Threading.Thread.Sleep(1);
		/// 		Application.DoEvents();
		/// 	}
		///
		/// 	// Close the connection.
		/// 	imp.Disconnect();
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' Put the code below inside your class.
		/// Dim imp As Imap = Nothing
		/// Dim finished As Boolean = False
		///
		/// ' A callback function. Since it's called on Imap worker thread,
		/// ' it cannot update controls on the form or otherwise access UI.
		/// ' The only UI-related action permitted in worker thread is
		/// ' displaying a message box (MessageBox.Show).
		/// ' Any updates of UI must take place on message loop thread.
		/// ' See BeginSearch method example on how to update UI in callbacks.
		/// Private Sub CloseCallback(ByVal result As IAsyncResult)
		/// 	imp.EndClose()
		/// 	finished = True
		/// End Sub
		///
		/// ' The actual code.
		/// Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	Dim imp As New Imap
		///
		/// 	' Connect to the server, login and select inbox.
		/// 	imp.Connect("imap.domain.com")
		/// 	imp.Login("jdoe", "secret")
		/// 	imp.SelectFolder("Inbox")
		///
		/// 	' Start async close/expunge operation.
		/// 	imp.BeginClose(True, New AsyncCallback(AddressOf CloseCallback), Nothing)
		///
		/// 	' Wait until it's finished.
		/// 	While Not finished
		/// 		' Process events on message loop thread.
		/// 		' Alternatively, we could set imp.RaiseEventsOnMessageLoop
		/// 		' to false and use imp.Wait method to perform waiting.
		/// 		System.Threading.Thread.Sleep(1)
		/// 		Application.DoEvents()
		/// 	End While
		///
		/// 	' Close the connection.
		/// 	imp.Disconnect()
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06000D99 RID: 3481 RVA: 0x00033FB8 File Offset: 0x00032FB8
		[Obsolete("This method is obsolete in .NET 4.5+. Use CloseAsync instead.")]
		public IAsyncResult BeginClose(bool expungeDeleted, AsyncCallback callback, object state)
		{
			return this.v.a(expungeDeleted, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous close folder request.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginClose(System.Boolean,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000D9A RID: 3482 RVA: 0x00033FC8 File Offset: 0x00032FC8
		public bool EndClose()
		{
			return this.v.ak();
		}

		/// <overloads>Permanently removes the messages marked as deleted from the currently selected folder.</overloads>
		/// <summary>
		/// Permanently removes the messages marked as deleted from the currently selected folder.
		/// </summary>
		/// <param name="uidSet">The comma-separated list of UIDs of the messages to be deleted, or a null reference
		/// (<b>Nothing</b> in Visual Basic) if all messages marked as deleted should be removed.</param>
		/// <param name="forceUidExpunge">If <b>true</b> and <paramref name="uidSet" /> is not a null reference, allows
		/// MailBee to use UID EXPUNGE command only to expunge the messages. If <b>false</b>, MailBee is allowed to
		/// simulate UID EXPUNGE using standard commands if UID EXPUNGE is not supported by the server.</param>
		/// <returns><b>true</b> if the command succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeProtocolExtensionNotSupportedException">UID EXPUNGE required but not supported by the server and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This overload can be used to expunge the specified messages only. Often, it's required to remove certain message
		/// from the folder but leave other messages marked as deleted intact. The standard IMAP4 protocol does not allow this to be done but
		/// if the server supports UIDPLUS extension, it becomes possible (via UID EXPUNGE command).
		/// </para>
		/// <para>This method always issues EXPUNGE if <paramref name="uidSet" /> is not set. If <paramref name="uidSet" /> is not a null reference,
		/// the method will attempt to delete the messages having UIDs from <paramref name="uidSet" /> list and \Deleted flag set. If, however,
		/// UIDPLUS is not supported, the method will either simulate effect of UID EXPUNGE using a number of regular IMAP4 commands
		/// (if <paramref name="forceUidExpunge" /> is <b>false</b>)
		/// or report error and do not expunge any messages (if <paramref name="forceUidExpunge" /> is <b>true</b>).</para>
		/// <para>In most cases, it's ok to set <paramref name="forceUidExpunge" /> to <b>false</b>. The only reason for not doing so is
		/// when the component is used with the IMAP folder where messages are added very often by another clients. In this case, while the component
		/// executes a sequence of commands to expunge certain messages, another mail client can add, remove, or manage messages in the same folder.
		/// In this case, the folder state may go out of sync. In all other cases, if no other mail agents access the same folder at the same time,
		/// it's safe to use MailBee simulation of UID EXPUNGE command when it's not supported by the server.
		/// </para>
		/// </remarks>
		/// <example>This sample marks the first message in inbox as deleted, and then expunges it. It there are some other messages marked as deleted
		/// in inbox, they will not be expunged.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("imap.domain.com");
		/// 		imp.Login("jdoe@domain.com", "secret");
		///
		/// 		// Select Inbox folder.
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Mark message #1 as deleted.
		/// 		imp.SetMessageFlags("1", false,
		/// 			SystemMessageFlags.Deleted, MessageFlagAction.Add);
		///
		/// 		// To expunge specific message, we need to know its UID.
		/// 		EnvelopeCollection uidList = imp.DownloadEnvelopes("1", false, EnvelopeParts.Uid, 0);
		///
		/// 		if (uidList.Count &gt; 0)
		/// 		{
		/// 			// Expunge message #1 by its UID.
		/// 			imp.Expunge(uidList[0].Uid.ToString(), false);
		/// 		}
		///
		/// 		// We do not call Close() here to prevent remaining messages
		/// 		// marked as deleted from being expunged.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("imap4.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		' Select Inbox folder.
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Mark message #1 as deleted.
		/// 		imp.SetMessageFlags("1", False, _
		/// 			SystemMessageFlags.Deleted, MessageFlagAction.Add)
		///
		/// 		' To expunge specific message, we need to know its UID.
		/// 		Dim uidList As EnvelopeCollection = _
		/// 			imp.DownloadEnvelopes("1", False, EnvelopeParts.Uid, 0)
		///
		/// 		If uidList.Count &gt; 0 Then
		/// 			' Expunge message #1 by its UID.
		/// 			imp.Expunge(uidList(0).Uid.ToString(), False)
		/// 		End If
		///
		/// 		' We do not call Close() here to prevent remaining messages
		/// 		' marked as deleted from being expunged.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000D9B RID: 3483 RVA: 0x00033FD5 File Offset: 0x00032FD5
		public bool Expunge(string uidSet, bool forceUidExpunge)
		{
			return this.v.b(true, uidSet, forceUidExpunge);
		}

		/// <summary>
		/// Permanently removes all the messages marked as deleted from the currently selected folder.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Close(System.Boolean)" />
		/// </summary>
		/// <returns><b>true</b> if the command succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This overload can be used to expunge all messages marked as deleted from the current folder without closing it.</para>
		/// <para>To expunge only certain messages (so that some messages having \Deleted flag set would remain),
		/// the developer should use <see cref="M:MailBee.ImapMail.Imap.Expunge(System.String,System.Boolean)" /> overload.</para>
		/// <para>To expunge deleted messages asynchronously, see the sample code in <see cref="M:MailBee.ImapMail.Imap.BeginExecuteCustomCommand(System.String,System.String,System.AsyncCallback,System.Object)" /> topic.</para>
		/// </remarks>
		/// <example>This sample removes last 10 messages from Sent folder. If there were another messages marked as deleted in this folder,
		/// they will be removed as well.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("imap.domain.com");
		/// 		imp.Login("jdoe@domain.com", "secret");
		///
		/// 		// Select Sent folder.
		/// 		imp.SelectFolder("Sent");
		///
		/// 		// Mark last 10 messages as deleted.
		/// 		if (imp.MessageCount &gt;= 10)
		/// 		{
		/// 			string range = (imp.MessageCount - 9).ToString() + ":" + imp.MessageCount.ToString();
		/// 			imp.SetMessageFlags(range, false, SystemMessageFlags.Deleted, MessageFlagAction.Add);
		/// 		}
		///
		/// 		// Expunge all messages marked as deleted.
		/// 		imp.Expunge();
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("imap4.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		' Select Sent folder.
		/// 		imp.SelectFolder("Sent")
		///
		/// 		' Mark last 10 messages as deleted.
		/// 		If (imp.MessageCount &gt;= 10) Then
		/// 			Dim range As String = (imp.MessageCount - 9).ToString() &amp; _
		/// 				":" &amp; imp.MessageCount.ToString()
		/// 			imp.SetMessageFlags(range, False, SystemMessageFlags.Deleted, _
		/// 				MessageFlagAction.Add)
		/// 		End If
		///
		/// 		' Expunge all messages marked as deleted.
		/// 		imp.Expunge()
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000D9C RID: 3484 RVA: 0x00033FE5 File Offset: 0x00032FE5
		public bool Expunge()
		{
			return this.Expunge(null, false);
		}

		/// <summary>
		/// Gets the status of the specified folder without selecting it.
		/// </summary>
		/// <param name="folderName">The full name of the folder to get the status information of.</param>
		/// <returns><see cref="T:MailBee.ImapMail.FolderStatus" /> object if the status information was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// This method can be used to obtain the folder status information such as total count of messages, recent messages count, unseen messages count, etc without
		/// selecting the folder.
		/// </remarks>
		/// <example>This sample gets Inbox status information and displays unseen messages count. No folder is selected.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	 static void Main(string[] args)
		/// 	 {
		/// 		 Imap imp = new Imap();
		///
		/// 			// Connect to the server and log in the account.
		/// 			imp.Connect("imap.server.com");
		/// 			imp.Login("jdoe@server.com", "secret");
		///
		/// 			// Download Inbox folder status information.
		/// 			FolderStatus status = imp.GetFolderStatus("Inbox");
		///
		/// 			Console.WriteLine(status.UnseenCount + " unseen message(s) in inbox");
		///
		/// 			imp.Disconnect();
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("imap4.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		' Download Inbox folder status information.
		/// 		Dim status As FolderStatus = imp.GetFolderStatus("Inbox")
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000D9D RID: 3485 RVA: 0x00033FEF File Offset: 0x00032FEF
		public FolderStatus GetFolderStatus(string folderName)
		{
			return this.v.e(true, folderName);
		}

		/// <summary>
		/// Gets the quota (resource usage limit) of the specified folder.
		/// <seealso cref="M:MailBee.ImapMail.Imap.GetAccountQuota" />
		/// </summary>
		/// <param name="folderName">The full name of the folder to get the quota of.</param>
		/// <returns><see cref="T:MailBee.ImapMail.FolderQuota" /> object if the quota information was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeProtocolExtensionNotSupportedException">QUOTA not supported by the server and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>
		/// This method can be used to obtain the folder quota information such as maximum allowed size of the folder, the current size of the folder, etc.
		/// </para>
		/// <para>
		/// To get the quota set for the entire account on the IMAP4 server, the developer can use <see cref="M:MailBee.ImapMail.Imap.GetAccountQuota" /> method.
		/// </para>
		/// <note>
		/// This method uses QUOTA capability be supported by the IMAP4 server. The developer can check if QUOTA capability is supported
		/// using <see cref="M:MailBee.ImapMail.Imap.GetExtension(System.String)" /> method.
		/// </note>
		/// </remarks>
		/// <example>This sample gets Inbox folder quota information and displays the maximum allowed size of the folder
		/// (the top limit of the total size in bytes of all messages in the folder).
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("mail.company.com");
		/// 		imp.Login("jdoe@company.com", "secret");
		///
		/// 		if (imp.GetExtension("QUOTA") != null)
		/// 		{
		/// 			// Download Inbox folder quota information.
		/// 			FolderQuota quota = imp.GetFolderQuota("Inbox");
		///
		/// 			if (quota.MaxStorageSize &gt; -1)
		/// 			{
		/// 				Console.WriteLine(quota.MaxStorageSize +
		/// 					" is the maximum allowed total size (in bytes) " +
		/// 					"of all messages in the folder.");
		/// 			}
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("QUOTA capability not supported, sorry");
		/// 		}
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("imap4.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		If Not imp.GetExtension("QUOTA") Is Nothing Then
		/// 			' Download Inbox folder status information.
		/// 			Dim quota As FolderQuota = imp.GetFolderQuota("Inbox")
		///
		/// 			If quota.MaxStorageSize &gt; -1 Then
		/// 				Console.WriteLine(quota.MaxStorageSize &amp; _
		/// 				" is the maximum allowed total size (in bytes) " &amp; _
		/// 				"of all messages in the folder.")
		/// 			End If
		/// 		Else
		/// 			Console.WriteLine("QUOTA capability not supported, sorry")
		/// 		End If
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000D9E RID: 3486 RVA: 0x00033FFE File Offset: 0x00032FFE
		public FolderQuota GetFolderQuota(string folderName)
		{
			return this.v.c(true, folderName);
		}

		/// <summary>
		/// Gets the quota (resource usage limit) of the entire mail account on the server.
		/// <seealso cref="M:MailBee.ImapMail.Imap.GetFolderQuota(System.String)" />
		/// </summary>
		/// <returns><see cref="T:MailBee.ImapMail.FolderQuota" /> object if the quota information was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeProtocolExtensionNotSupportedException">QUOTA not supported by the server and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>
		/// This method can be used to obtain the account quota and current usage (in bytes). Also, the current and the maximum number of messages
		/// in the account can be set too. However, most servers limit account usage in bytes only. Number of messages is usually not limited and not counted.
		/// </para>
		/// <note>
		/// This method uses QUOTA capability be supported by the IMAP4 server. The developer can check if QUOTA capability is supported
		/// using <see cref="M:MailBee.ImapMail.Imap.GetExtension(System.String)" /> method. Also, some servers cannot return an account quota but they can return it for INBOX folder (however, this in fact designates
		/// the quota for the entire account). If you got such a server, use <c>GetFolderQuota("INBOX")</c> instead of <c>GetAccountQuota</c>.
		/// </note>
		/// </remarks>
		/// <example>This sample gets the account quota information and displays the maximum size (in bytes) and
		/// the current usage (in percent) of the account storage.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("imap.company.com");
		/// 		imp.Login("jdoe", "secret");
		///
		/// 		if (imp.GetExtension("QUOTA") != null)
		/// 		{
		/// 			// Download quota information for the entire account.
		/// 			FolderQuota quota = imp.GetAccountQuota();
		///
		/// 			if (quota.MaxStorageSize &gt; -1 &amp;&amp; quota.CurrentStorageSize &gt; -1)
		/// 			{
		/// 				long percent = (quota.CurrentStorageSize * 100) / quota.MaxStorageSize;
		/// 				Console.WriteLine("You are using " + percent.ToString() + "% of your " +
		/// 					quota.MaxStorageSize + " space");
		/// 			}
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("QUOTA capability not supported, sorry");
		/// 		}
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("imap4.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		If Not imp.GetExtension("QUOTA") Is Nothing Then
		/// 			' Download Inbox folder status information.
		/// 			Dim quota As FolderQuota = imp.GetAccountQuota()
		///
		/// 			If quota.MaxStorageSize &gt; -1 AndAlso quota.CurrentStorageSize &gt; -1 Then
		/// 				Console.WriteLine(quota.MaxStorageSize &amp; _
		/// 				" is the maximum allowed total size (in bytes) " &amp; _
		/// 				"of all messages in the folder.")
		/// 			End If
		/// 		Else
		/// 			Console.WriteLine("QUOTA capability not supported, sorry")
		/// 		End If
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000D9F RID: 3487 RVA: 0x0003400D File Offset: 0x0003300D
		public FolderQuota GetAccountQuota()
		{
			return this.GetFolderQuota(string.Empty);
		}

		/// <overloads>Downloads the list of IMAP folders.</overloads>
		/// <summary>
		/// Downloads the list of IMAP folders matching the specified criteria.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginDownloadFolders(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <param name="subscribedOnly">If <b>true</b>, only subscribed folders will be downloaded; otherwise, all the folders.</param>
		/// <param name="parentFolderName">The full name of the folder which subfolders must be downloaded, or a null reference (<b>Nothing</b> in Visual Basic) to download all the folders.</param>
		/// <param name="pattern">The exact or wildcard name (relative to <paramref name="parentFolderName" />) of the folder or folders to be downloaded, or a null reference (<b>Nothing</b> in Visual Basic) to download all the folders.</param>
		/// <returns><see cref="T:MailBee.ImapMail.FolderCollection" /> object if the folder list was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>
		/// This overload is the encapsulation of LIST and LSUB commands of the IMAP4 protocol described in RFC3501. It also supports XLIST command which can be used
		/// to get well-known folder flags like Sent, Drafts or Spam (Gmail and SPECIAL-USE capable servers can also support these flags
		/// with regular LIST/LSUB commands, see <see cref="P:MailBee.ImapMail.Imap.UseXList" /> topic for details).
		/// <paramref name="parentFolderName" /> parameter corresponds to 'reference name' argument of LIST/LSUB command,
		/// and <paramref name="pattern" /> parameter corresponds to 'mailbox name' argument.
		/// </para>
		/// <para>If <paramref name="parentFolderName" /> is null, 'reference name' will be empty string.</para>
		/// <para>If <paramref name="pattern" /> is null, 'mailbox name' will be "*" wildcard.</para>
		/// <para><paramref name="parentFolderName" /> specifies the root to returns subfolders for.</para>
		/// <para>"*" wildcard used as <paramref name="pattern" /> means all folders including subfolders of the given root. "%" wildcard
		/// will force the server to return only immediate subfolders of the given root, without their own subfolders. Wildcards can appear in patterns multiple times
		/// (see <see cref="M:MailBee.ImapMail.Imap.BeginDownloadFolders(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" /> topic for the sample code).</para>
		/// <para>The developer can refer to RFC3501 to find the further information regarding listing folders.</para>
		/// <para>
		/// This method fully supports international folder names in both <paramref name="parentFolderName" /> and <paramref name="pattern" /> parameters.
		/// </para>
		/// <para>If your IMAP server supports CHILDREN extension (most servers do), <see cref="F:MailBee.ImapMail.FolderFlags.HasChildren" /> and <see cref="F:MailBee.ImapMail.FolderFlags.HasNoChildren" /> flags make it
		/// easier to build the nested list of folders in case if you have too many folders to get them at once. E.g. you may get only one level
		/// and show [+] controls for folders having sub-folders. Without CHILDREN extension you'd have to download the second level of folders just to
		/// determine if the first level folders have subfolders or not.</para>
		/// </remarks>
		/// <example>
		/// <para>
		/// This sample downloads the list of Inbox's immediate subfolders (without sub-sub-folders) having names starting with "Order".
		/// Thus, "Inbox/Orders", "Inbox/Order", "Inbox/Orders April 2006" will be listed while "Orders", "Inbox/Other", "Inbox/Orders April 2006/29" will not.
		/// </para>
		/// <para>In this description, it's assumed "/" character is a delimiter of folder levels (some servers may use another delimiter, such as ".").
		/// However, the sample code correctly determines the delimiter and does not rely on assumption that the delimiter is "/".
		/// </para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("mail.company.com");
		/// 		imp.Login("jdoe@company.com", "secret");
		///
		/// 		// Download both subscribed and unsubscribed immediate subfolders
		/// 		// of Inbox, having names starting with "Order".
		/// 		FolderCollection folders = imp.DownloadFolders(false, "Inbox", "Order%");
		///
		/// 		// Display downloaded folders' names.
		/// 		foreach (Folder fold in folders)
		/// 		{
		/// 			Console.WriteLine(fold.Name);
		/// 		}
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("imap4.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		' Download both subscribed and unsubscribed immediate subfolders
		/// 		' of Inbox, having names starting with "Order".
		/// 		Dim folders As FolderCollection = imp.DownloadFolders(False, "Inbox", "Order%")
		///
		/// 		' Display downloaded folders' names.
		/// 		For Each fold As Folder In folders
		/// 			Console.WriteLine(fold.Name)
		/// 		Next
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DA0 RID: 3488 RVA: 0x0003401A File Offset: 0x0003301A
		public FolderCollection DownloadFolders(bool subscribedOnly, string parentFolderName, string pattern)
		{
			return this.v.a(true, subscribedOnly, parentFolderName, pattern);
		}

		/// <summary>
		/// Downloads the list of IMAP folders of the mail account.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginDownloadFolders(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <param name="subscribedOnly">If <b>true</b>, only subscribed folders will be downloaded; otherwise, all the folders.</param>
		/// <returns><see cref="T:MailBee.ImapMail.FolderCollection" /> object if the folder list was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// If <paramref name="subscribedOnly" /> is <b>false</b>, <see cref="P:MailBee.ImapMail.Imap.UseXList" /> is <b>true</b> and the server supports XLIST extension, extended folder flags like Drafts or Trash will be available.
		/// See <see cref="P:MailBee.ImapMail.Imap.UseXList" /> topic for details.
		/// <note>If the server supports SPECIAL-USE IMAP extension (Gmail does), extended flags will be available in all modes (both "list all folders" and "list subscribed-only folders"),
		/// even if <see cref="P:MailBee.ImapMail.Imap.UseXList" /> is disabled.</note>
		/// </remarks>
		/// <example>
		/// This sample downloads the list of all subscribed folders of the mail account, and displays their full names.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("mail.company.com");
		/// 		imp.Login("jdoe@company.com", "secret");
		///
		/// 		// Download only subscribed folders.
		/// 		FolderCollection folders = imp.DownloadFolders(true);
		///
		/// 		// Print full names of the folders.
		/// 		foreach (Folder fold in folders)
		/// 		{
		/// 			Console.WriteLine(fold.Name);
		/// 		}
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("imap4.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		' Download only subscribed folders.
		/// 		Dim folders As FolderCollection = imp.DownloadFolders(True)
		///
		/// 		' Print full names of the folders.
		/// 		For Each fold As Folder In folders
		/// 			Console.WriteLine(fold.Name)
		/// 		Next
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DA1 RID: 3489 RVA: 0x0003402B File Offset: 0x0003302B
		public FolderCollection DownloadFolders(bool subscribedOnly)
		{
			return this.DownloadFolders(subscribedOnly, null, null);
		}

		/// <summary>
		/// Downloads the list of all IMAP folders of the mail account.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginDownloadFolders(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><see cref="T:MailBee.ImapMail.FolderCollection" /> object if the folder list was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>If the server supports XLIST or SPECIAL-USE extensions (Gmail does), well-known folder flags like Drafts or Trash will be available.
		/// See <see cref="P:MailBee.ImapMail.Imap.UseXList" /> topic for details.</remarks>
		/// <example>
		/// This sample downloads the list of all folders of the mail account, and displays them with in user-friendly view
		/// with indentation of folder nesting levels.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("mail.server.com");
		/// 		imp.Login("jdoe", "secret");
		///
		/// 		// Download all the folders.
		/// 		FolderCollection folders = imp.DownloadFolders();
		///
		/// 		// Used for indentation of folder levels in the output.
		/// 		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		///
		/// 		foreach (Folder fold in folders)
		/// 		{
		/// 			// Indent each nesting level with two space characters.
		/// 			sb.Length = 0;
		/// 			sb.Append(' ', fold.NestingLevel * 2);
		///
		/// 			// Print formatted name of the folder.
		/// 			Console.WriteLine(sb.ToString() + fold.ShortName);
		/// 		}
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("imap4.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		' Download only subscribed folders.
		/// 		Dim folders As FolderCollection = imp.DownloadFolders()
		///
		/// 		' Used for indentation of folder levels in the output.
		/// 		Dim sb As New System.Text.StringBuilder
		///
		/// 		' Print full names of the folders.
		/// 		For Each fold As Folder In folders
		/// 			' Indent each nesting level with two space characters.
		/// 			sb.Length = 0
		/// 			sb.Append(" ", fold.NestingLevel * 2)
		///
		/// 			' Print formatted name of the folder.
		/// 			Console.WriteLine(sb.ToString() &amp; fold.ShortName)
		/// 		Next
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DA2 RID: 3490 RVA: 0x00034036 File Offset: 0x00033036
		public FolderCollection DownloadFolders()
		{
			return this.DownloadFolders(false);
		}

		/// <summary>
		/// Begins an asynchronous request for downloading IMAP folders matching the specified criteria.
		/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean,System.String,System.String)" />
		/// </summary>
		/// <param name="subscribedOnly">If <b>true</b>, only subscribed folders will be downloaded; otherwise, all the folders.</param>
		/// <param name="parentFolderName">The full name of the folder which subfolders must be downloaded, or a null reference (<b>Nothing</b> in Visual Basic) to download all the folders.</param>
		/// <param name="pattern">The exact or wildcard name (relative to <paramref name="parentFolderName" />) of the folder or folders to be downloaded, or a null reference (<b>Nothing</b> in Visual Basic) to download all the folders.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous download folder list process.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean,System.String,System.String)" />.</remarks>
		/// <example>This sample demonstrates asynchronous downloading of folders list using complex pattern in a console application.
		/// <see cref="M:MailBee.ImapMail.Imap.BeginDownloadFolders(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" /> method is called twice. First, to get a delimiter of folders level.
		/// Second, to get the list of folders which are subfolders of the 1st level. Thus, "Inbox/Orders" and "Sent Items/Personal" will be
		/// listed while "Inbox", "Sent Items", "Drafts", "Inbox/Orders/April 2006", "Inbox/Orders/April 2006/29" will not (because
		/// they are either parent folders or subfolders of deeper levels such as 2, 3, etc).
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		imp.Connect("mail.somehost.com");
		///
		/// 		imp.Login("jdoe", "secret");
		///
		/// 		// Initiate an asynchronous download folder list attempt.
		/// 		// This will download a single empty Folder element having only delimiter
		/// 		// field set. We need it in order to correctly combine pattern value for
		/// 		// subsequent folder list download.
		/// 		IAsyncResult ar = imp.BeginDownloadFolders(false, "", "", null, null);
		///
		/// 		// Simulate some lengthy work here. At the same time,
		/// 		// folders are being downloaded is executed on another thread.
		/// 		System.Threading.Thread.Sleep(3000);
		///
		/// 		// If the download is still in progress, then wait until it's finished,
		/// 		// and get the delimiter.
		/// 		FolderCollection folders = imp.EndDownloadFolders();
		///
		/// 		if (folders.Count == 0)
		/// 		{
		/// 			Console.WriteLine("Bad IMAP4 server.");
		/// 		}
		/// 		else
		/// 		{
		/// 			string delim = folders[0].Delimiter;
		///
		/// 			if (delim == null)
		/// 			{
		/// 				Console.WriteLine("Folder names are flat. Hierarchy is not supported.");
		/// 			}
		/// 			else
		/// 			{
		///
		/// 				// Initiate an asynchronous download folder list attempt.
		/// 				// Here, we request to download all 1st level subfolders of the account.
		/// 				ar = imp.BeginDownloadFolders(false, "", "%" + delim + "%", null, null);
		///
		/// 				// Simulate some lengthy work here. At the same time,
		/// 				// folders are being downloaded is executed on another thread.
		/// 				System.Threading.Thread.Sleep(3000);
		///
		/// 				// If the download is still in progress, then wait until it's finished,
		/// 				// and get the folders.
		/// 				folders = imp.EndDownloadFolders();
		///
		/// 				// Print folder names matching the specified criteria.
		/// 				foreach (Folder fold in folders)
		/// 				{
		/// 					Console.WriteLine(fold.Name);
		/// 				}
		/// 			}
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		imp.Connect("imap4.company.com")
		///
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		' Initiate an asynchronous download folder list attempt.
		/// 		' This will download a single empty Folder element having only delimiter
		/// 		' field set. We need it in order to correctly combine pattern value for
		/// 		' subsequent folder list download.
		/// 		Dim ar As IAsyncResult = imp.BeginDownloadFolders(False, "", "", Nothing, Nothing)
		///
		/// 		' Simulate some lengthy work here. At the same time,
		/// 		' folders are being downloaded is executed on another thread.
		/// 		System.Threading.Thread.Sleep(3000)
		///
		/// 		' If the download is still in progress, then wait until it's finished,
		/// 		' and get the delimiter.
		/// 		Dim folders As FolderCollection = imp.EndDownloadFolders()
		///
		/// 		If folders.Count = 0 Then
		/// 			Console.WriteLine("Bad IMAP4 server.")
		/// 		Else
		/// 			Dim delim As String = folders(0).Delimiter
		///
		/// 			If delim Is Nothing Then
		/// 				Console.WriteLine("Folder names are flat. Hierarchy is not supported.")
		/// 			Else
		/// 				' Initiate an asynchronous download folder list attempt.
		/// 				' Here, we request to download all 1st level subfolders of the account.
		/// 				ar = imp.BeginDownloadFolders(False, "", "%" &amp; delim &amp; "%", Nothing, Nothing)
		///
		/// 				' Simulate some lengthy work here. At the same time,
		/// 				' folders are being downloaded is executed on another thread.
		/// 				System.Threading.Thread.Sleep(3000)
		///
		/// 				' If the download is still in progress, then wait until it's finished,
		/// 				' and get the folders.
		/// 				folders = imp.EndDownloadFolders()
		///
		/// 				' Print folder names matching the specified criteria.
		/// 				For Each fold As Folder In folders
		/// 					Console.WriteLine(fold.Name)
		/// 				Next
		/// 			End If
		/// 		End If
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DA3 RID: 3491 RVA: 0x0003403F File Offset: 0x0003303F
		[Obsolete("This method is obsolete in .NET 4.5+. Use DownloadFoldersAsync instead.")]
		public IAsyncResult BeginDownloadFolders(bool subscribedOnly, string parentFolderName, string pattern, AsyncCallback callback, object state)
		{
			return this.v.a(subscribedOnly, parentFolderName, pattern, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous download folders request.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginDownloadFolders(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns>On success, a <see cref="T:MailBee.ImapMail.FolderCollection" /> object representing
		/// the downloaded folders; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000DA4 RID: 3492 RVA: 0x00034053 File Offset: 0x00033053
		public FolderCollection EndDownloadFolders()
		{
			return this.v.ae();
		}

		/// <summary>
		/// Gets a reference to the special folder of the specified kind.
		/// </summary>
		/// <param name="folders">A reference to the list of all folders in the IMAP account.</param>
		/// <param name="flag">The special folder kind.</param>
		/// <returns>A reference to the special folder, or a null reference (<b>Nothing</b> in Visual Basic) if no such folder was found in the provided list.</returns>
		/// <remarks>
		/// <para>This method itself does not make any network queries, it operates on an already retrieved folder list. To get the folder list, use <see cref="M:MailBee.ImapMail.Imap.DownloadFolders" /> method.</para>
		/// <para>Once you got the folder, you can use its <see cref="P:MailBee.ImapMail.Folder.Name" /> for other operations (like <see cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" />, <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" />, etc). Or, if you need to
		/// deal with international folder names, it's better to set <see cref="P:MailBee.ImapMail.Imap.Utf7EncodeFolderNames" /> to <b>false</b> and pass <see cref="P:MailBee.ImapMail.Folder.RawName" /> instead </para>
		/// <note>If the server does not support special folder flags, this method can be useless. The IMAP server must support SPECIAL-USE or XLIST extension for this to work.</note>
		/// </remarks>
		/// <example>This sample downloads the folders, then finds Sent Items folder and uploads a message there.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Logging is cool for debugging.
		/// 		imp.Log.Enabled = true;
		/// 		imp.Log.Filename = @"C:\Temp\log.txt";
		/// 		imp.Log.Clear();
		///
		/// 		// Connect/login.
		/// 		imp.Connect("imap.server.com");
		/// 		imp.Login("user@domain", "password");
		///
		/// 		// Create a message and fill it with some values (omitted for brevity).
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		// Get folders.
		/// 		FolderCollection fc = imp.DownloadFolders();
		///
		/// 		Folder f = imp.GetSpecialFolder(fc, FolderFlags.Sent);
		/// 		if (f != null)
		/// 		{
		/// 			// Upload a message into Sent Items folder. Folder names can be international.
		/// 			imp.Utf7EncodeFolderNames = false;
		/// 			imp.UploadMessage(msg, f.RawName, SystemMessageFlags.Seen);
		/// 		}
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.ImapMail
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap()
		///
		/// 		' Logging is cool for debugging.
		/// 		imp.Log.Enabled = True
		/// 		imp.Log.Filename = "C:\Temp\log.txt"
		/// 		imp.Log.Clear()
		///
		/// 		' Connect/login.
		/// 		imp.Connect("imap.server.com")
		/// 		imp.Login("user@domain", "password")
		///
		/// 		' Create a message and fill it with some values (omitted for brevity).
		/// 		Dim msg As New MailMessage()
		///
		/// 		' Get folders.
		/// 		Dim fc As FolderCollection = imp.DownloadFolders()
		///
		/// 		Dim f As Folder = imp.GetSpecialFolder(fc, FolderFlags.Sent)
		/// 		If f IsNot Nothing Then
		/// 			' Upload a message into Sent Items folder. Folder names can be international.
		/// 			imp.Utf7EncodeFolderNames = False
		/// 			imp.UploadMessage(msg, f.RawName, SystemMessageFlags.Seen)
		/// 		End If
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000DA5 RID: 3493 RVA: 0x00034060 File Offset: 0x00033060
		public Folder GetSpecialFolder(FolderCollection folders, FolderFlags flag)
		{
			if (folders == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			foreach (object obj in folders)
			{
				Folder folder = (Folder)obj;
				if ((folder.Flags & flag) > FolderFlags.None)
				{
					return folder;
				}
			}
			return null;
		}

		/// <overloads>Searches the currently selected folder for messages that meet the specified criteria.</overloads>
		/// <summary>
		/// Searches the currently selected folder for messages that meet the specified criteria.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginSearch(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" />
		/// <seealso cref="M:MailBee.ImapMail.ImapUtils.GmailSearch(System.String)" />
		/// </summary>
		/// <param name="returnUids">If <b>true</b>, search results will be returned as <see cref="T:MailBee.ImapMail.UidCollection" />; otherwise, as
		/// <see cref="T:MailBee.ImapMail.MessageNumberCollection" />.</param>
		/// <param name="searchCondition">Search expression in IMAP4 language, or a null reference (<b>Nothing</b> in Visual Basic) to make
		/// the method return all messages in the folder.</param>
		/// <param name="charset">Charset used in <paramref name="searchCondition" />, or a null reference to use US-ASCII setting.</param>
		/// <returns><see cref="T:MailBee.ImapMail.UidCollection" /> or <see cref="T:MailBee.ImapMail.MessageNumberCollection" /> object if the command succeeded; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>
		/// The developer must type-cast returned value to <see cref="T:MailBee.ImapMail.UidCollection" /> type (if <paramref name="returnUids" /> was <b>true</b>)
		/// or to <see cref="T:MailBee.ImapMail.MessageNumberCollection" /> (if <paramref name="returnUids" /> was <b>false</b>).
		/// </para>
		/// <para>
		/// If <paramref name="searchCondition" /> is specified, it must strictly match search expression rules defined by the IMAP4 protocol (RFC3501).
		/// MailBee simply passes this value to the server without alteration.
		/// </para>
		/// <para>
		/// When multiple keys are specified, the result is the intersection (AND function) of all the messages that match those keys. For example,
		/// the criteria <i>DELETED FROM "SMITH" SINCE 1-Feb-1994</i> refers to all deleted messages from Smith that were placed in the folder
		/// since February 1, 1994.  A search key can also be a parenthesized list of one or more search keys (e.g., for use with the OR and NOT keys).
		/// </para>
		/// <para><see cref="M:MailBee.ImapMail.ImapUtils.AllOf(System.String[])" /> (AND), <see cref="M:MailBee.ImapMail.ImapUtils.AnyOf(System.String[])" /> (OR), <see cref="M:MailBee.ImapMail.ImapUtils.Not(System.String)" /> (NOT) methods simplify building complex queries.</para>
		/// <para>When passing strings to search query, you should use the syntax like <c>"TEXT " + ImapUtils.ToQuotedString(textToSearch)</c> to enclose the text string in quotes.
		/// Or, when searching for non-English text, set <paramref name="charset" /> to "UTF-8" and instead of <see cref="M:MailBee.ImapMail.ImapUtils.ToQuotedString(System.String)" /> use <see cref="M:MailBee.ImapMail.ImapUtils.ToUtf8QuotedString(System.String)" />
		/// (with Gmail, use <see cref="M:MailBee.ImapMail.ImapUtils.ToLiteral(System.String)" />). This is true for all IMAP keys which search for text (such as BODY, CC, FROM, SUBJECT, TEXT, TO).</para>
		/// <para>
		/// The entire list of the currently defined IMAP4 search keys:
		/// <list type="table">
		/// <listheader><term>Key</term><term>Meaning</term></listheader>
		/// <item><description>&lt;sequence set&gt;</description><description>Messages with message sequence numbers
		/// corresponding to the specified message sequence number set. Examples: "1", "589, 1067", "1:*", "5,7,10:25,37:*", "3:4".
		/// Multiple values are delimited with commas (,). Colon (:) is used to specify a range. For instance, "1:10" designates message indices in the range from 1 to 10.
		/// "*" is a wildcard. When used in a range, sets higher boundary of the range to the index of the last message in the folder.</description></item>
		/// <item><description>ALL</description><description>All messages in the folder; the default initial key for ANDing.</description></item>
		/// <item><description>ANSWERED</description><description>Messages with the \Answered flag set.</description></item>
		/// <item><description>BCC &lt;string&gt;</description><description>Messages that contain the specified string in the envelope structure's BCC field.</description></item>
		/// <item><description>BEFORE &lt;date&gt;</description><description>Messages whose internal date (disregarding time and timezone) is earlier than the specified date.</description></item>
		/// <item><description>BODY &lt;string&gt;</description><description>Messages that contain the specified string in the body of the message.</description></item>
		/// <item><description>CC &lt;string&gt;</description><description>Messages that contain the specified string in the envelope structure's CC field.</description></item>
		/// <item><description>DELETED</description><description>Messages with the \Deleted flag set.</description></item>
		/// <item><description>DRAFT</description><description>Messages with the \Draft flag set.</description></item>
		/// <item><description>FLAGGED</description><description>Messages with the \Flagged flag set.</description></item>
		/// <item><description>FROM &lt;string&gt;</description><description>Messages that contain the specified string in the envelope structure's FROM field.</description></item>
		/// <item><description>HEADER &lt;field-name&gt; &lt;string&gt;</description><description>Messages that have a header with the specified field-name (as defined in [RFC-2822]) and that contains the specified string in the text of the header (what comes after the colon).  If the string to search is zero-length, this matches all messages that have a header line with the specified field-name regardless of the contents.</description></item>
		/// <item><description>KEYWORD &lt;flag&gt;</description><description>Messages with the specified keyword flag set.</description></item>
		/// <item><description>LARGER &lt;n&gt;</description><description>Messages with an [RFC-2822] size larger than the specified number of octets.</description></item>
		/// <item><description>NEW</description><description>Messages that have the \Recent flag set but not the \Seen flag. This is functionally equivalent to "(RECENT UNSEEN)".</description></item>
		/// <item><description>NOT &lt;search-key&gt;</description><description>Messages that do not match the specified search key.</description></item>
		/// <item><description>OLD</description><description>Messages that do not have the \Recent flag set. This is functionally equivalent to "NOT RECENT" (as opposed to "NOT NEW").</description></item>
		/// <item><description>ON &lt;date&gt;</description><description>Messages whose internal date (disregarding time and timezone) is within the specified date.</description></item>
		/// <item><description>OR &lt;search-key1&gt; &lt;search-key2&gt;</description><description>Messages that match either search key.</description></item>
		/// <item><description>RECENT</description><description>Messages that have the \Recent flag set.</description></item>
		/// <item><description>SEEN</description><description>Messages that have the \Seen flag set.</description></item>
		/// <item><description>SENTBEFORE &lt;date&gt;</description><description>Messages whose [RFC-2822] Date: header (disregarding time and timezone) is earlier than the specified date.</description></item>
		/// <item><description>SENTON &lt;date&gt;</description><description>Messages whose [RFC-2822] Date: header (disregarding time and timezone) is within the specified date.</description></item>
		/// <item><description>SENTSINCE &lt;date&gt;</description><description>Messages whose [RFC-2822] Date: header (disregarding time and timezone) is within or later than the specified date.</description></item>
		/// <item><description>SINCE &lt;date&gt;</description><description>Messages whose internal date (disregarding time and timezone) is within or later than the specified date.</description></item>
		/// <item><description>SMALLER &lt;n&gt;</description><description>Messages with an [RFC-2822] size smaller than the specified number of octets.</description></item>
		/// <item><description>SUBJECT &lt;string&gt;</description><description>Messages that contain the specified string in the envelope structure's SUBJECT field.</description></item>
		/// <item><description>TEXT &lt;string&gt;</description><description>Messages that contain the specified string in the header or body of the message.</description></item>
		/// <item><description>TO &lt;string&gt;</description><description>Messages that contain the specified string in the envelope structure's TO field.</description></item>
		/// <item><description>UID &lt;sequence set&gt;</description><description>Messages with unique identifiers corresponding to the specified unique identifier set. Sequence set ranges are permitted.</description></item>
		/// <item><description>UNANSWERED</description><description>Messages that do not have the \Answered flag set.</description></item>
		/// <item><description>UNDELETED</description><description>Messages that do not have the \Deleted flag set.</description></item>
		/// <item><description>UNDRAFT</description><description>Messages that do not have the \Draft flag set.</description></item>
		/// <item><description>UNFLAGGED</description><description>Messages that do not have the \Flagged flag set.</description></item>
		/// <item><description>UNKEYWORD &lt;flag&gt;</description><description>Messages that do not have the specified keyword flag set.</description></item>
		/// <item><description>UNSEEN</description><description>Messages that do not have the \Seen flag set.</description></item>
		/// </list>
		/// &lt;string&gt; means a quoted string (like <i>"Annual report"</i> or <i>"String with quote \" and backslash \\ inside"</i>). Certain
		/// key arguments specifying numbers (like <i>&lt;n&gt;</i>) must not be quoted.
		/// <para>Dates must be written in IMAP4 format and enclosed with quotes. Example: <i>"06-Apr-2006"</i>.
		/// See the sample code in <see cref="M:MailBee.ImapMail.Imap.BeginSearch(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" /> topic on how to perform search by date.</para>
		/// Angle brackets (i.e. <i>&lt;&gt;</i> in <i>&lt;string&gt;</i>) only indicate placeholder for
		/// actual value, they are not actually a part of the key. For instance, <i>TO &lt;string&gt;</i> means the actual key will look like <i>TO "jdoe@domain.com"</i>.
		/// </para>
		/// <note>Although searching is case-insensitive, some server implementations cannot perform search of strings containing
		/// international characters in case-insensitive manner even if the correct <paramref name="charset" /> value is specified.
		/// Also, most IMAP server implementations cannot find searched string when it appears in the message in encoded form
		/// (such as Base64, quoted-printable, etc). Due to this, text search via IMAP4 is not as reliable as downloading entire messages
		/// and performing search over local copies.</note>
		/// <para>If you are using <b>Gmail</b> and perform search of international text in non-ASCII charset (e.g. UTF-8),
		/// use <see cref="M:MailBee.ImapMail.ImapUtils.ToLiteral(System.String)" /> method instead of <see cref="M:MailBee.ImapMail.ImapUtils.ToQuotedString(System.String)" />.
		/// <b>Gmail does not support non-ASCII data in quoted strings.</b> See <a href="getting_started_with_imap_pop3.html#GmailIssues">Gmail IMAP and POP3 issues</a>
		/// topic on how to build search queries with <see cref="M:MailBee.ImapMail.ImapUtils.ToLiteral(System.String)" /> method.</para>
		/// <para>With Gmail, however, you have an option to use extended syntax of Gmail search. It supports non-ASCII as well. See <see cref="M:MailBee.ImapMail.ImapUtils.GmailSearch(System.String)" /> for details.</para>
		/// <para>Also, you can search for Gmail labels assigned to messages using <b>X-GM-LABELS</b> verb. For instance: <c>imap.Search(true, ImapUtils.AnyOf(@"X-GM-LABELS label1", @"X-GM-LABELS sent"), null)</c> (in C# syntax). This
		/// returns UIDs of all e-mails which have "label1" or "sent" labels set.</para>
		/// <note>MS Exchange (including Office 365) can search ASCII only. You cannot search for international content there. You can switch to Exchange Web Services (<see cref="!:Ews" />) when working with MS Exchange.</note>
		/// </remarks>
		/// <example>
		/// This sample highlights common practices of IMAP4 search. You can also find
		/// additional examples in <see cref="M:MailBee.ImapMail.Imap.BeginSearch(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" /> and <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> topics.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// In the log, you can find the actual search queries sent to the server.
		/// 		imp.Log.Filename = "C:\\Temp\\log.txt";
		/// 		imp.Log.Enabled = true;
		/// 		imp.Log.Clear();
		///
		/// 		imp.Connect("imap.company.com");
		/// 		imp.Login("jdoe@company.com", "secret");
		///
		/// 		// Select Inbox folder.
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		UidCollection uids = null;
		/// 		MessageNumberCollection msgNums = null;
		/// 		string input = null;
		///
		/// 		// Determine charset to use. This will let us perform search of
		/// 		// messages written in the charset of the current computer.
		/// 		string localComputerCharset = System.Text.Encoding.Default.WebName;
		///
		/// 		// -----------------------------------------------------------------
		/// 		// Section 1: Search in Subject field.
		/// 		// Demonstrates text search and usage of charsets (for international
		/// 		// applications) and quoted strings (for searching arbitrary text,
		/// 		// including spaces, quotes, and other special characters).
		/// 		// -----------------------------------------------------------------
		///
		/// 		Console.WriteLine("Input string to be searched in Subject field:");
		/// 		input = Console.ReadLine();
		///
		/// 		// 1.1: US-ASCII search (case-insensitive).
		///
		/// 		// 1.1.1: Search for UIDs.
		/// 		uids = (UidCollection)imp.Search(true,
		/// 			"SUBJECT " + ImapUtils.ToQuotedString(input), null);
		///
		/// 		Console.WriteLine();
		/// 		Console.WriteLine("UIDs of found messages (US-ASCII mode):");
		/// 		Console.WriteLine(uids.ToString());
		///
		/// 		// 1.1.2: Search for ordinal message numbers. This demonstrates
		/// 		// how to get search results as message numbers rather UIDs.
		/// 		msgNums = (MessageNumberCollection)imp.Search(false,
		/// 			"SUBJECT " + ImapUtils.ToQuotedString(input), null);
		///
		/// 		Console.WriteLine();
		/// 		Console.WriteLine("Message numbers of found messages (US-ASCII mode):");
		/// 		Console.WriteLine(msgNums.ToString());
		///
		/// 		// 1.2: Search with support of international characters of the current
		/// 		// computer's charset. US-ASCII characters will be searched in case-insensitive
		/// 		// manner but there is no such guarantee for non-US-ASCII characters.
		/// 		uids = (UidCollection)imp.Search(true,
		/// 			"SUBJECT " + ImapUtils.ToQuotedString(input),
		/// 			localComputerCharset);
		///
		/// 		Console.WriteLine();
		/// 		Console.WriteLine("UIDs of found messages (" + localComputerCharset + " mode):");
		/// 		Console.WriteLine(uids.ToString());
		///
		/// 		// 1.3: Search with support of UTF-8. This will let us perform search of any text in any language.
		/// 		uids = (UidCollection)imp.Search(true,
		/// 			"SUBJECT " + ImapUtils.ToUtf8QuotedString(input),
		/// 			System.Text.Encoding.UTF8.WebName);
		///
		/// 		Console.WriteLine();
		/// 		Console.WriteLine("UIDs of found messages (UTF-8 mode):");
		/// 		Console.WriteLine(uids.ToString());
		///
		/// 		// -----------------------------------------------------------------
		/// 		// Section 2: Search of messages with specific flags set.
		/// 		// Also demonstrates how to specify OR and AND conditions.
		/// 		// -----------------------------------------------------------------
		///
		/// 		// 2.1: Search for messages having \Deleted flag set.
		/// 		uids = (UidCollection)imp.Search(true, "DELETED", null);
		///
		/// 		Console.WriteLine();
		/// 		Console.WriteLine(@"UIDs of \Deleted messages:");
		/// 		Console.WriteLine(uids.ToString());
		///
		/// 		// 2.2: Search for messages having \Deleted or \Seen flags set.
		/// 		uids = (UidCollection)imp.Search(true, "OR DELETED SEEN", null);
		///
		/// 		Console.WriteLine();
		/// 		Console.WriteLine(@"UIDs of \Deleted or \Seen messages:");
		/// 		Console.WriteLine(uids.ToString());
		///
		/// 		// 2.3: Search for messages having \Deleted or \Seen or \Answered flags set.
		/// 		uids = (UidCollection)imp.Search(true, "OR (OR DELETED SEEN) ANSWERED", null);
		///
		/// 		Console.WriteLine();
		/// 		Console.WriteLine(@"UIDs of \Deleted or \Seen or \Answered messages:");
		/// 		Console.WriteLine(uids.ToString());
		///
		/// 		// 2.4: Search for messages having \Deleted or (\Seen and \Answered) flags set.
		/// 		uids = (UidCollection)imp.Search(true, "OR DELETED (SEEN ANSWERED)", null);
		///
		/// 		Console.WriteLine();
		/// 		Console.WriteLine(@"UIDs of \Deleted or (\Seen and \Answered) messages:");
		/// 		Console.WriteLine(uids.ToString());
		///
		/// 		// ------------------------------------------------------------------
		/// 		// Section 3: Search of messages meeting complex criteria.
		/// 		// The criteria set (in C# syntax):
		/// 		// (size &gt; 10000 || Flagged || !Spam) &amp;&amp; BodyContains(string).
		/// 		// I.e. the message is larger than 10000 bytes or flagged or not spam
		/// 		// (there is no standard \Spam attribute so custom $Spam attribute
		/// 		// is used) and, besides that, the message must contain the specified
		/// 		// string (taken from user input) in the body.
		/// 		// ------------------------------------------------------------------
		///
		/// 		uids = (UidCollection)imp.Search(true,
		/// 			"OR (OR LARGER 10000 FLAGGED) UNKEYWORD " + ImapUtils.ToQuotedString("$Spam") +
		/// 			" BODY " + ImapUtils.ToQuotedString(input), null);
		///
		/// 		Console.WriteLine();
		/// 		Console.WriteLine("UIDs of messages meeting complex criteria:");
		/// 		Console.WriteLine(uids.ToString());
		///
		/// 		// Using helper methods to repeat the same search:
		/// 		// (size &gt; 10000 || Flagged || !Spam) &amp;&amp; BodyContains(string).
		/// 		uids = (UidCollection)imp.Search(true,
		/// 			ImapUtils.AllOf(ImapUtils.AnyOf(
		/// 			"LARGER 10000", "FLAGGED", "UNKEYWORD " + ImapUtils.ToQuotedString("$Spam")),
		/// 			"BODY " + ImapUtils.ToQuotedString(input)), null);
		///
		/// 		Console.WriteLine();
		/// 		Console.WriteLine("The same search repeated with helper methods:");
		/// 		Console.WriteLine(uids.ToString());
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		' In the log, you can find the actual search queries sent to the server.
		/// 		imp.Log.Filename = "C:\Temp\log.txt"
		/// 		imp.Log.Enabled = True
		/// 		imp.Log.Clear()
		///
		/// 		imp.Connect("imap.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		' Select Inbox folder.
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		Dim uids As UidCollection = Nothing
		/// 		Dim msgNums As MessageNumberCollection = Nothing
		/// 		Dim input As String = Nothing
		///
		/// 		' Determine charset to use. This will let us perform search of
		/// 		' messages written in the charset of the current computer.
		/// 		Dim localComputerCharset As String = System.Text.Encoding.Default.WebName
		///
		/// 		' -----------------------------------------------------------------
		/// 		' Section 1: Search in Subject field.
		/// 		' Demonstrates text search and usage of charsets (for international
		/// 		' applications) and quoted strings (for searching arbitrary text,
		/// 		' including spaces, quotes, and other special characters).
		/// 		' -----------------------------------------------------------------
		///
		/// 		Console.WriteLine("Input string to be searched in Subject field:")
		/// 		input = Console.ReadLine()
		///
		/// 		' 1.1: US-ASCII search (case-insensitive).
		/// 		' 1.1.1: Search for UIDs.
		/// 		uids = CType(imp.Search(True, "SUBJECT " &amp; ImapUtils.ToQuotedString(input), _
		/// 			Nothing), UidCollection)
		///
		/// 		Console.WriteLine()
		/// 		Console.WriteLine("UIDs of found messages (US-ASCII mode):")
		/// 		Console.WriteLine(uids.ToString())
		///
		/// 		' 1.1.2: Search for ordinal message numbers. This demonstrates
		/// 		' how to get search results as message numbers rather UIDs.
		/// 		msgNums = CType(imp.Search(False, "SUBJECT " &amp; ImapUtils.ToQuotedString(input), _
		/// 			Nothing), MessageNumberCollection)
		///
		/// 		Console.WriteLine()
		/// 		Console.WriteLine("Message numbers of found messages (US-ASCII mode):")
		/// 		Console.WriteLine(msgNums.ToString())
		///
		/// 		' 1.2: Search with support of international characters of the current
		/// 		' computer's charset. US-ASCII characters will be searched in case-insensitive
		/// 		' manner but there is no such guarantee for non-US-ASCII characters.
		/// 		uids = CType(imp.Search(True, "SUBJECT " &amp; ImapUtils.ToQuotedString(input), _
		/// 			localComputerCharset), UidCollection)
		///
		/// 		Console.WriteLine()
		/// 		Console.WriteLine("UIDs of found messages (" &amp; localComputerCharset &amp; " mode):")
		/// 		Console.WriteLine(uids.ToString())
		///
		/// 		' 1.3: Search with support of UTF-8. This will let us perform search of any text in any language.
		/// 		uids = CType(imp.Search(True, "SUBJECT " &amp; ImapUtils.ToUtf8QuotedString(input), _
		/// 			System.Text.Encoding.UTF8.WebName), UidCollection)
		///
		/// 		Console.WriteLine()
		/// 		Console.WriteLine("UIDs of found messages (UTF-8 mode):")
		/// 		Console.WriteLine(uids.ToString())
		///
		/// 		' -----------------------------------------------------------------
		/// 		' Section 2: Search of messages with specific flags set.
		/// 		' Also demonstrates how to specify OR and AND conditions.
		/// 		' -----------------------------------------------------------------
		///
		/// 		' 2.1: Search for messages having \Deleted flag set.
		/// 		uids = CType(imp.Search(True, "DELETED", Nothing), UidCollection)
		///
		/// 		Console.WriteLine()
		/// 		Console.WriteLine("UIDs of \Deleted messages:")
		/// 		Console.WriteLine(uids.ToString())
		///
		/// 		' 2.2: Search for messages having \Deleted or \Seen flags set.
		/// 		uids = CType(imp.Search(True, "OR DELETED SEEN", Nothing), UidCollection)
		///
		/// 		Console.WriteLine()
		/// 		Console.WriteLine("UIDs of \Deleted or \Seen messages:")
		/// 		Console.WriteLine(uids.ToString())
		///
		/// 		' 2.3: Search for messages having \Deleted or \Seen or \Answered flags set.
		/// 		uids = CType(imp.Search(True, "OR (OR DELETED SEEN) ANSWERED", Nothing), UidCollection)
		///
		/// 		Console.WriteLine()
		/// 		Console.WriteLine("UIDs of \Deleted or \Seen or \Answered messages:")
		/// 		Console.WriteLine(uids.ToString())
		///
		/// 		' 2.4: Search for messages having \Deleted or (\Seen and \Answered) flags set.
		/// 		uids = CType(imp.Search(True, "OR DELETED (SEEN ANSWERED)", Nothing), UidCollection)
		///
		/// 		Console.WriteLine()
		/// 		Console.WriteLine("UIDs of \Deleted or (\Seen and \Answered) messages:")
		/// 		Console.WriteLine(uids.ToString())
		///
		/// 		' ------------------------------------------------------------------
		/// 		' Section 3: Search of messages meeting complex criteria.
		/// 		' The criteria set (in Visual Baisc syntax):
		/// 		' (size &gt; 10000 OrElse Flagged OrElse Not Spam) AndAlso BodyContains(string).
		/// 		' I.e. the message is larger than 10000 bytes or flagged or not spam
		/// 		' (there is no standard \Spam attribute so custom $Spam attribute
		/// 		' is used) and, besides that, the message must contain the specified
		/// 		' string (taken from user input) in the body.
		/// 		' ------------------------------------------------------------------
		///
		/// 		uids = CType(imp.Search(True, "OR (OR LARGER 10000 FLAGGED) UNKEYWORD " &amp; _
		/// 			ImapUtils.ToQuotedString("$Spam") &amp; " BODY " &amp; _
		/// 			ImapUtils.ToQuotedString(input), Nothing), UidCollection)
		///
		/// 		Console.WriteLine()
		/// 		Console.WriteLine("UIDs of messages meeting complex criteria:")
		/// 		Console.WriteLine(uids.ToString())
		///
		/// 		' Using helper methods to repeat the same search:
		/// 		' (size &gt; 10000 || Flagged || !Spam) &amp;&amp; BodyContains(string).
		/// 		uids = CType(imp.Search(True, _
		/// 			ImapUtils.AllOf(ImapUtils.AnyOf( _
		/// 			"LARGER 10000", "FLAGGED", "UNKEYWORD " + ImapUtils.ToQuotedString("$Spam")), _
		/// 			"BODY " + ImapUtils.ToQuotedString(input)), Nothing), UidCollection)
		///
		/// 		Console.WriteLine()
		/// 		Console.WriteLine("The same search repeated with helper methods:")
		/// 		Console.WriteLine(uids.ToString())
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DA6 RID: 3494 RVA: 0x000340CC File Offset: 0x000330CC
		public MessageIndexCollection Search(bool returnUids, string searchCondition, string charset)
		{
			return this.v.a(true, returnUids, searchCondition, charset, null);
		}

		/// <summary>
		/// Returns the collection of UIDs of all messages in the currently selected folder.
		/// <seealso cref="T:MailBee.ImapMail.UidCollection" />
		/// </summary>
		/// <returns><see cref="T:MailBee.ImapMail.UidCollection" /> object if the command succeeded; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// This method can be used to enumerate UID values of all messages in the folder.
		/// </remarks>
		/// <example>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		imp.Connect("mail.host.com");
		///
		/// 		imp.Login("jdoe@host.com", "secret");
		///
		/// 		// Select Inbox folder.
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Enumerate UIDs into uids variable.
		/// 		UidCollection uids = imp.Search();
		///
		/// 		// Print UID list as a message set (this message set can then be
		/// 		// supplied as messageIndexSet argument of Imap object methods).
		/// 		Console.WriteLine("uids as message set (i.e. message sequence):");
		/// 		Console.WriteLine(uids.ToString());
		///
		/// 		// Print each UID value individually.
		/// 		Console.WriteLine();
		/// 		Console.WriteLine("uids as a list of UIDs:");
		/// 		foreach (long uid in uids)
		/// 		{
		/// 			Console.WriteLine(uid);
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		imp.Connect("imap4.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		' Select Inbox folder.
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Enumerate UIDs into uids variable.
		/// 		Dim uids As UidCollection = imp.Search()
		///
		/// 		' Print UID list as a message set (this message set can then be
		/// 		' supplied as messageIndexSet argument of Imap object methods).
		/// 		Console.WriteLine("uids as message set (i.e. message sequence):")
		/// 		Console.WriteLine(uids.ToString())
		///
		/// 		' Print each UID value individually.
		/// 		Console.WriteLine()
		/// 		Console.WriteLine("uids as a list of UIDs:")
		/// 		For Each uid As Long In uids
		/// 			Console.WriteLine(uid)
		/// 		Next
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>		
		/// </example>
		// Token: 0x06000DA7 RID: 3495 RVA: 0x000340DE File Offset: 0x000330DE
		public UidCollection Search()
		{
			return (UidCollection)this.v.a(true, true, null, null, null);
		}

		/// <summary>
		/// Begins an asynchronous request for searching the currently selected folder for messages meeting the specified criteria.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />
		/// </summary>
		/// <param name="returnUids">If <b>true</b>, search results will be returned as <see cref="T:MailBee.ImapMail.UidCollection" />; otherwise, as
		/// <see cref="T:MailBee.ImapMail.MessageNumberCollection" />.</param>
		/// <param name="searchCondition">Search expression in IMAP4 language, or a null reference (<b>Nothing</b> in Visual Basic) to make
		/// the method return all messages in the folder.</param>
		/// <param name="charset">Charset used in <paramref name="searchCondition" />, or a null reference to use US-ASCII setting.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous search process.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />.</remarks>
		/// <example>This WinForms sample demonstrates asynchronous search of messages arrived into the Inbox folder since yesterday.
		/// Also, it demonstrates how to handle exceptions and update the application user interface (UI) when using callback functions
		/// (which are not directly allowed to update UI due to threading limitations).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // Put the code below inside your class.
		///
		/// // Declaration of delegate which will update UI.
		/// private delegate void UpdateUIDelegate(Imap imp);
		///
		/// // This method will be called as a delegate by Form.Invoke.
		/// // Since Form.Invoke always executes delegates on UI thread,
		/// // it's safe to update UI in this method (for instance, change
		/// // text in Label or Button controls, disable/enable/add/remove
		/// // controls, or do whatever you need to).
		/// private void UpdateUI(Imap imp)
		/// {
		/// 	// It's important to use exception handling here because otherwise
		/// 	// we could never know if exception was thrown. This is because this
		/// 	// method is called by SearchCallback which is executed on the worker
		/// 	// thread. If exception is thrown in UpdateUI method, Form.Invoke then
		/// 	// propagates it to SearchCallback by throwing TargetInvocationException
		/// 	// in SearchCallback. Now, because SearchCallback is executed on the worker
		/// 	// thread, this thread is terminated but no exception is thrown on the UI
		/// 	// thread. The worker thread just silently dies. Due to this, the developer
		/// 	// should carefully guard all code blocks in callback functions and any
		/// 	// methods called by these functions.
		/// 	// In this sample, we catch MailBeeException directly in UpdateUI. However,
		/// 	// we could also catch TargetInvocationException when calling Invoke in
		/// 	// SearchCallback and display .InnerException. The result would be the same
		/// 	// (because this sample can throw only MailBeeException in UpdateUI).
		/// 	// If UpdateUI method could also throw exceptions of other types, catching
		/// 	// TargetInvocationException when calling Invoke would also handle them all.
		/// 	// Thus, we need to either catch all exceptions inside the code of the method
		/// 	// being called by Form.Invoke or catch TargetInvocationException when calling
		/// 	// Form.Invoke itself.
		/// 	try
		/// 	{
		/// 		// Obtain ordinal message numbers of found messages and display them.
		/// 		MessageNumberCollection msgNums = (MessageNumberCollection)imp.EndSearch();
		/// 		MessageBox.Show(msgNums.ToString());
		/// 	}
		/// 	catch (MailBeeException e)
		/// 	{
		/// 		MessageBox.Show(e.Message);
		/// 	}
		///
		/// 	// Update form's caption area to demonstrate
		/// 	// that it's safe to update UI in this method.
		/// 	this.Text = "Search finished";
		/// }
		///
		/// // A callback function. Since it's called on Imap worker thread,
		/// // it cannot update controls on the form or otherwise access UI.
		/// // The only UI-related action permitted in worker thread is
		/// // displaying a message box (MessageBox.Show).
		/// // Any updates of UI must take place on message loop thread.
		/// private void SearchCallback(IAsyncResult result)
		/// {
		/// 	Imap imp = (Imap)result.AsyncState;
		///
		/// 	// To end search and display results on UI thread, we use
		/// 	// Form.Invoke passing Imap instance as a parameter.
		/// 	Invoke(new UpdateUIDelegate(UpdateUI), new object[] {imp});
		///
		/// 	// See comment in UpdateUI.
		/// 	try
		/// 	{
		/// 		imp.Disconnect();
		/// 	}
		/// 	catch (MailBeeException e)
		/// 	{
		/// 		MessageBox.Show(e.Message);
		/// 	}
		/// }
		///
		/// // The actual code.
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	Imap imp = new Imap();
		///
		/// 	// Connect to the server, login and select inbox.
		/// 	imp.Connect("imap4.mail.server.com");
		/// 	imp.Login("jdoe@server.com", "secret");
		/// 	imp.SelectFolder("Inbox");
		///
		/// 	// Start async search of messages received since yesterday.
		/// 	imp.BeginSearch(false,
		/// 		"SINCE \"" + ImapUtils.GetImapDateString(DateTime.Today.AddDays(-1)) + "\"",
		/// 		null, new AsyncCallback(SearchCallback), imp);
		///
		/// 	// Note: we do not wait until search is finished here.
		/// 	// Subsequent code calls will be made in SearchCallback.
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' Put the code below inside your class.
		///
		/// ' Declaration of delegate which will update UI.
		/// Private Delegate Sub UpdateUIDelegate(ByVal imp As Imap)
		///
		/// ' This method will be called as a delegate by Form.Invoke.
		/// ' Since Form.Invoke always executes delegates on UI thread,
		/// ' it's safe to update UI in this method (for instance, change
		/// ' text in Label or Button controls, disable/enable/add/remove
		/// ' controls, or do whatever you need to).
		/// Private Sub UpdateUI(ByVal imp As Imap)
		/// 	' It's important to use exception handling here because otherwise
		/// 	' we could never know if exception was thrown. This is because this
		/// 	' method is called by SearchCallback which is executed on the worker
		/// 	' thread. If exception is thrown in UpdateUI method, Form.Invoke then
		/// 	' propagates it to SearchCallback by throwing TargetInvocationException
		/// 	' in SearchCallback. Now, because SearchCallback is executed on the worker
		/// 	' thread, this thread is terminated but no exception is thrown on the UI
		/// 	' thread. The worker thread just silently dies. Due to this, the developer
		/// 	' should carefully guard all code blocks in callback functions and any
		/// 	' methods called by these functions.
		/// 	' In this sample, we catch MailBeeException directly in UpdateUI. However,
		/// 	' we could also catch TargetInvocationException when calling Invoke in
		/// 	' SearchCallback and display .InnerException. The result would be the same
		/// 	' (because this sample can throw only MailBeeException in UpdateUI).
		/// 	' If UpdateUI method could also throw exceptions of other types, catching
		/// 	' TargetInvocationException when calling Invoke would also handle them all.
		/// 	' Thus, we need to either catch all exceptions inside the code of the method
		/// 	' being called by Form.Invoke or catch TargetInvocationException when calling
		/// 	' Form.Invoke itself.
		/// 	Try
		/// 		' Obtain ordinal message numbers of found messages and display them.
		/// 		Dim msgNums As MessageNumberCollection = CType(imp.EndSearch(), MessageNumberCollection)
		/// 		MessageBox.Show(msgNums.ToString())
		/// 	Catch e As MailBeeException
		/// 		MessageBox.Show(e.Message)
		/// 	End Try
		///
		/// 	' Update form's caption area to demonstrate
		/// 	' that it's safe to update UI in this method.
		/// 	Me.Text = "Search finished"
		/// End Sub
		///
		/// ' A callback function. Since it's called on Imap worker thread,
		/// ' it cannot update controls on the form or otherwise access UI.
		/// ' The only UI-related action permitted in worker thread is
		/// ' displaying a message box (MessageBox.Show).
		/// ' Any updates of UI must take place on message loop thread.
		/// Private Sub SearchCallback(ByVal result As IAsyncResult)
		/// 	Dim imp As Imap = CType(result.AsyncState, Imap)
		///
		/// 	' To end search and display results on UI thread, we use
		/// 	' Form.Invoke passing Imap instance as a parameter.
		/// 	Invoke(New UpdateUIDelegate(AddressOf UpdateUI), New Object() {imp})
		///
		/// 	' See comment in UpdateUI.
		/// 	Try
		/// 		imp.Disconnect()
		/// 	Catch e As MailBeeException
		/// 		MessageBox.Show(e.Message)
		/// 	End Try
		/// End Sub
		///
		/// ' The actual code.
		/// Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	Dim imp As New Imap
		///
		/// 	' Connect to the server, login and select inbox.
		/// 	imp.Connect("imap4.mail.server.com")
		/// 	imp.Login("jdoe@server.com", "secret")
		/// 	imp.SelectFolder("Inbox")
		///
		/// 	' Start async search of messages received since yesterday.
		/// 	imp.BeginSearch(False, "SINCE """ &amp; _
		/// 		ImapUtils.GetImapDateString(DateTime.Today.AddDays(-1)) &amp; _
		/// 		"""", Nothing, New AsyncCallback(AddressOf SearchCallback), imp)
		///
		/// 	' Note: we do not wait until search is finished here.
		/// 	' Subsequent code calls will be made in SearchCallback.
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06000DA8 RID: 3496 RVA: 0x000340F5 File Offset: 0x000330F5
		[Obsolete("This method is obsolete in .NET 4.5+. Use SearchAsync instead.")]
		public IAsyncResult BeginSearch(bool returnUids, string searchCondition, string charset, AsyncCallback callback, object state)
		{
			return this.v.a(returnUids, searchCondition, charset, null, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous search request.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginSearch(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns>On success, a <see cref="T:MailBee.ImapMail.UidCollection" /> or <see cref="T:MailBee.ImapMail.MessageNumberCollection" /> object representing
		/// the indices (UIDs or ordinal message numbers) of the found messages; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>The type of the collection returned (<see cref="T:MailBee.ImapMail.UidCollection" /> or <see cref="T:MailBee.ImapMail.MessageNumberCollection" />) depends on
		/// the value of <i>returnUids</i> parameter of <see cref="M:MailBee.ImapMail.Imap.BeginSearch(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" /> method called to initiate the search.</remarks>
		// Token: 0x06000DA9 RID: 3497 RVA: 0x0003410A File Offset: 0x0003310A
		public MessageIndexCollection EndSearch()
		{
			return this.v.ai();
		}

		/// <summary>
		/// Searches the currently selected folder for messages that meet the specified criteria and returns them as a
		/// collection sorted by the specified condition.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginSortedSearch(System.Boolean,System.String,System.String,System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <param name="returnUids">If <b>true</b>, search results will be returned as <see cref="T:MailBee.ImapMail.UidCollection" />; otherwise, as
		/// <see cref="T:MailBee.ImapMail.MessageNumberCollection" />.</param>
		/// <param name="searchCondition">Search expression in IMAP4 language, or a null reference (<b>Nothing</b> in Visual Basic) to make
		/// the method return all messages in the folder.</param>
		/// <param name="charset">Charset used in <paramref name="searchCondition" />, or a null reference to use US-ASCII setting.</param>
		/// <param name="orderBy">Sorting order expression in IMAP4 language, or a null reference (<b>Nothing</b> in Visual Basic) to make
		/// the method downgrade to the regular <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />.</param>
		/// <returns><see cref="T:MailBee.ImapMail.UidCollection" /> or <see cref="T:MailBee.ImapMail.MessageNumberCollection" /> object if the command succeeded; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// All parameters except <paramref name="orderBy" /> have the same meaning as for <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> method.
		/// <note>Sorted search capability must be supported by the server ("sort" must be listed in <see cref="M:MailBee.ImapMail.Imap.GetExtensions" /> results).
		/// See "IMAP SORT" internet draft for more information.</note>
		/// <para>If <paramref name="orderBy" /> is specified, it must strictly match sort expression rules defined by "IMAP SORT" internet draft. MailBee simply passes this value to the server without alteration.</para>
		/// <para>Sorting is in ascending order. Earlier dates sort before later dates; smaller sizes sort before larger sizes; and strings are sorted according to ascending values established by their collation algorithm.</para>
		/// <para>To sort in descending order (e.g. "newer first"), prepend the sorting key with <i>REVERSE</i> (e.g. <i>REVERSE ARRIVAL</i>.</para>
		/// <para>If two or more messages exactly match according to the sorting criteria, these messages are sorted according to the order in which they appear in the mailbox. In other words, there is an implicit sort criterion of "sequence number".</para>
		/// <para>When multiple sort criteria are specified, the result is sorted in the priority order that the criteria appear. For example, "SUBJECT DATE" will sort messages in order by their base subject text; and for messages with the same base subject text will sort by their sent date.</para>
		/// <para>If the associated message header for a particular criterion is absent in the message, it is treated as the empty string. The empty string always collates before non-empty strings.</para>
		/// <para>The defined sort criteria are as follows:</para>
		/// <list type="table">
		/// <listheader><term>Key</term><term>Meaning</term></listheader>
		/// <item><description>ARRIVAL</description><description>Internal date and time of the message. This differs from the ON criteria in SEARCH, which uses just the internal date.</description></item>
		/// <item><description>CC</description><description>RFC-822 local-part of the first "cc" address.</description></item>
		/// <item><description>DATE</description><description>Sent date and time from the Date: header, adjusted by timezone. This differs from the SENTON criteria in SEARCH, which uses just the date and not the time, nor adjusts by time zone.</description></item>
		/// <item><description>FROM</description><description>RFC-822 local-part of the first "From" address.</description></item>
		/// <item><description>REVERSE</description><description>Followed by another sort criterion, has the effect of that criterion but in reverse (descending) order. Note: REVERSE only reverses a single criterion.</description></item>
		/// <item><description>SIZE</description><description>Size of the message in bytes.</description></item>
		/// <item><description>SUBJECT</description><description>Subject text.</description></item>
		/// <item><description>TO</description><description>RFC-822 local-part of the first "To" address.</description></item>
		/// </list>
		/// </remarks>
		/// <example>This sample performs sorted search in the inbox and downgrades to the regular search if SORT capability is not supported by the server.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com");
		/// 		imp.Login("jdoe@company.com", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Set to true if SORT extension is available.
		/// 		bool sortAvail = (imp.GetExtension("SORT") != null);
		///
		/// 		// If SORT is supported, order messages by FROM field first (primary sort condition)
		/// 		// and then order each group of messages coming from the same FROM by arrival date
		/// 		// in descending order (secondary sort condition). If SORT is not supported, orderBy
		/// 		// criteria will not be set and SortedSearch will downgrade to the regular Search.
		/// 		string orderByCriteria = sortAvail ? "FROM REVERSE ARRIVAL" : null;
		///
		/// 		// Get UIDs of all messages in the inbox, sorted accordingly orderByCriteria.
		/// 		UidCollection uids = (UidCollection)imp.SortedSearch(true, "ALL", null, orderByCriteria);
		///
		/// 		Console.WriteLine("SORT capability is " + (!sortAvail ? "NOT " : "") + "available");
		/// 		Console.WriteLine("UIDs found: " + uids.ToString());
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim imp As Imap = New Imap
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Set to true if SORT extension is available.
		/// 		Dim sortAvail As Boolean = (Not imp.GetExtension("SORT") Is Nothing)
		///
		/// 		' If SORT is supported, order messages by FROM field first (primary sort condition)
		/// 		' and then order each group of messages coming from the same FROM by arrival date
		/// 		' in descending order (secondary sort condition). If SORT is not supported, orderBy
		/// 		' criteria will not be set and SortedSearch will downgrade to the regular Search.
		/// 		Dim orderByCriteria As String = IIf(sortAvail, "FROM REVERSE ARRIVAL", Nothing)
		///
		/// 		' Get UIDs of all messages in the inbox, sorted accordingly orderByCriteria.
		/// 		Dim uids As UidCollection = CType(imp.SortedSearch(True, "ALL", Nothing, orderByCriteria), UidCollection)
		///
		/// 		Console.WriteLine("SORT capability is " &amp; IIf(Not sortAvail, "NOT ", "") &amp; "available")
		/// 		Console.WriteLine("UIDs found: " &amp; uids.ToString())
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000DAA RID: 3498 RVA: 0x00034117 File Offset: 0x00033117
		public MessageIndexCollection SortedSearch(bool returnUids, string searchCondition, string charset, string orderBy)
		{
			return this.v.a(true, returnUids, searchCondition, charset, orderBy);
		}

		/// <summary>
		/// Begins an asynchronous request for searching the currently selected folder for messages meeting the specified criteria
		/// and sorting them accordingly the specified sort condition.
		/// <seealso cref="M:MailBee.ImapMail.Imap.SortedSearch(System.Boolean,System.String,System.String,System.String)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginSearch(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <param name="returnUids">If <b>true</b>, search results will be returned as <see cref="T:MailBee.ImapMail.UidCollection" />; otherwise, as
		/// <see cref="T:MailBee.ImapMail.MessageNumberCollection" />.</param>
		/// <param name="searchCondition">Search expression in IMAP4 language, or a null reference (<b>Nothing</b> in Visual Basic) to make
		/// the method return all messages in the folder.</param>
		/// <param name="charset">Charset used in <paramref name="searchCondition" />, or a null reference to use US-ASCII setting.</param>
		/// <param name="orderBy">Sorting order expression in IMAP4 language, or a null reference (<b>Nothing</b> in Visual Basic) to make
		/// the method downgrade to the regular <see cref="M:MailBee.ImapMail.Imap.BeginSearch(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" />.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous search process.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.SortedSearch(System.Boolean,System.String,System.String,System.String)" />.</remarks>
		/// <example>This console sample demonstrates asynchronous search of messages arrived into the Inbox folder since yesterday
		/// and sorting them by their Subject line.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	// A callback function.
		/// 	private static void SortedSearchCallback(IAsyncResult result)
		/// 	{
		/// 		// Extract values from state object.
		/// 		Imap imp = (Imap)((object [])result.AsyncState)[0];
		/// 		bool sortAvail = (bool)((object [])result.AsyncState)[1];
		///
		/// 		// Display the outcome.
		/// 		Console.WriteLine("SORT capability is " + (!sortAvail ? "NOT " : "") + "available");
		/// 		try
		/// 		{
		/// 			Console.WriteLine("UIDs found: " + ((UidCollection)imp.EndSortedSearch()).ToString());
		/// 		}
		/// 		catch (Exception e)
		/// 		{
		/// 			// Catching exception here is recommended. Because callback function is a separate
		/// 			// thread, unhandled exception would silently terminate it without any message to
		/// 			// the user (and it would be hard to understand what exactly happened).
		/// 			Console.WriteLine("Exception occurred: " + e.Message);
		/// 			Console.WriteLine(e.StackTrace);
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("imap.domain.com");
		/// 		imp.Login("jdoe", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Set to true if SORT extension is available.
		/// 		bool sortAvail = (imp.GetExtension("SORT") != null);
		///
		/// 		// If SORT is supported, order messages by SUBJECT field. If SORT is not supported,
		/// 		// orderBy criteria will not be set and SortedSearch will downgrade to the regular Search.
		/// 		string orderByCriteria = sortAvail ? "SUBJECT" : null;
		///
		/// 		// Initiate an asynchronous request for getting UIDs of messages received since yesterday,
		/// 		// sorted accordingly orderByCriteria.
		/// 		IAsyncResult ar = imp.BeginSortedSearch(true,
		/// 			"SINCE \"" + ImapUtils.GetImapDateString(DateTime.Today.AddDays(-1)) + "\"",
		/// 			null, orderByCriteria,
		/// 			new AsyncCallback(SortedSearchCallback), new object[] {imp, sortAvail});
		///
		/// 		// Simulate some lengthy work here. At the same time,
		/// 		// folder selection is executed on another thread.
		/// 		System.Threading.Thread.Sleep(3000);
		///
		/// 		// If the folder selection attempt is still in progress,
		/// 		// then wait until it's finished.
		/// 		while (imp.IsBusy) ar.AsyncWaitHandle.WaitOne();
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// </example>
		// Token: 0x06000DAB RID: 3499 RVA: 0x0003412A File Offset: 0x0003312A
		[Obsolete("This method is obsolete in .NET 4.5+. Use SortedSearchAsync instead.")]
		public IAsyncResult BeginSortedSearch(bool returnUids, string searchCondition, string charset, string orderBy, AsyncCallback callback, object state)
		{
			return this.v.a(returnUids, searchCondition, charset, orderBy, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous sorted search request.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginSortedSearch(System.Boolean,System.String,System.String,System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns>On success, a <see cref="T:MailBee.ImapMail.UidCollection" /> or <see cref="T:MailBee.ImapMail.MessageNumberCollection" /> object representing
		/// the indices (UIDs or ordinal message numbers) of the found messages in the specified order; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>The type of the collection returned (<see cref="T:MailBee.ImapMail.UidCollection" /> or <see cref="T:MailBee.ImapMail.MessageNumberCollection" />) depends on
		/// the value of <i>returnUids</i> parameter of <see cref="M:MailBee.ImapMail.Imap.BeginSortedSearch(System.Boolean,System.String,System.String,System.String,System.AsyncCallback,System.Object)" /> method called to initiate the sorted search.</remarks>
		// Token: 0x06000DAC RID: 3500 RVA: 0x00034140 File Offset: 0x00033140
		public MessageIndexCollection EndSortedSearch()
		{
			return this.v.ai();
		}

		/// <summary>
		/// Fetches message envelopes, bodies, headers, flags, attributes, and other message-related information from the server.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginDownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[],System.AsyncCallback,System.Object)" />
		/// <seealso cref="T:MailBee.ImapMail.Envelope" />
		/// <seealso cref="T:MailBee.ImapMail.ImapBodyStructure" />
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="parts">Specifies which message elements or attributes to download.</param>
		/// <param name="bodyPreviewSize">If <paramref name="parts" /> includes <see cref="F:MailBee.ImapMail.EnvelopeParts.MessagePreview" /> flag, specifies
		/// the length of the message body section (in bytes) to be downloaded in addition to the message header section; if 0, only the message header
		/// is downloaded; if -1 or -2, the entire message is downloaded. -1 is the only option which also sets Seen flag marking the message as read.</param>
		/// <param name="extraHeaders">The array of names of message headers to be downloaded, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if additional headers are not needed.</param>
		/// <param name="extraItems">The array of additional FETCH request items to download, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if additional FETCH items are not needed.</param>
		/// <returns><see cref="T:MailBee.ImapMail.EnvelopeCollection" /> object if message envelopes were downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>Ordinal message numbers and UIDs are one-based (minimum value is 1, not 0). However, the returned <see cref="T:MailBee.ImapMail.EnvelopeCollection" /> is zero-based.
		/// The developer can use <see cref="P:MailBee.ImapMail.Envelope.MessageNumber" /> or <see cref="P:MailBee.ImapMail.Envelope.Uid" /> properties to obtain ordinal message numbers and UIDs of the downloaded
		/// envelopes.</para>
		/// <para>
		/// To specify multiple message numbers or UIDs in <paramref name="messageIndexSet" />, delimit them with comma (,) or use ranges (such as "5:10" which means "download messages in the range
		/// from message #5 to the message #10"). Wildcard character (*), can be used to specify range which spans till the last message in the folder. In particular, "1:*" means "download all messages in the folder".
		/// "1:*" is also declared as <see cref="F:MailBee.ImapMail.Imap.AllMessages" /> constant.
		/// </para>
		/// <para>Examples of valid message sequences: "1", "1:*", "1,2", "1:2", "5:10,12:45,99,101,105,141:*".</para>
		/// <note>A message sequence string may NOT contain whitespaces. The following is INCORRECT: "1, 2, 5". The correct one is: "1,2,5".</note>
		/// <para>When using a range of UIDs (<paramref name="indexIsUid" /> is <b>true</b>), it's important to understand the number of returned messages
		/// may be LESS than the length of the range (or even zero). This is because UIDs are not continuous. For instance, if the folder contains messages
		/// with UIDs 4, 5, 6, 10, and 22, the "1,2,8:20" sequence of UIDs corresponds to a single message with UID=10.</para>
		/// <para>
		/// <paramref name="parts" /> parameters can be used to specify which message elements to download. This allows the developer
		/// to request only required information from the server and thus reduce network traffic by not downloading unnecessary data.
		/// </para>
		/// <note>If certain message element, attribute, or group of elements/attributes is not requested from the server, the developer should not attempt
		/// to read the corresponding properties of <see cref="T:MailBee.ImapMail.Envelope" /> objects within the returned collection. For instance, if <paramref name="parts" /> didn't contain
		/// <see cref="F:MailBee.ImapMail.EnvelopeParts.Envelope" /> (or <see cref="F:MailBee.ImapMail.EnvelopeParts.MailBeeEnvelope" />, which is a superset of <see cref="F:MailBee.ImapMail.EnvelopeParts.Envelope" />),
		/// <see cref="P:MailBee.ImapMail.Envelope.From" />, <see cref="P:MailBee.ImapMail.Envelope.To" />, <see cref="P:MailBee.ImapMail.Envelope.Subject" />, and some other properties will not return useful information.
		/// See remarks in <see cref="T:MailBee.ImapMail.EnvelopeParts" /> topic for more information on dependencies
		/// between downloaded parts of FETCH response and related properties of <see cref="T:MailBee.ImapMail.Envelope" /> object.</note>
		/// <para>
		/// <paramref name="bodyPreviewSize" /> parameter makes sense only when <paramref name="parts" /> includes <see cref="F:MailBee.ImapMail.EnvelopeParts.MessagePreview" /> flag.
		/// When <paramref name="bodyPreviewSize" /> is 0, the component will download only header section of each message (accessible via <see cref="P:MailBee.ImapMail.Envelope.MessagePreview" /> property).
		/// If <paramref name="bodyPreviewSize" /> is larger than 0, the component will download the header and the specified count of bytes of the body.
		/// If <paramref name="bodyPreviewSize" /> is -1 or -2, the entire message is returned (-2 will keep UNSEEN status). Methods like <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessage(System.Int64,System.Boolean)" /> or <see cref="M:MailBee.ImapMail.Imap.DownloadMessageHeaders(System.String,System.Boolean)" />
		/// simply call <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> inside and then return <see cref="F:MailBee.ImapMail.EnvelopeParts.MessagePreview" /> values.
		/// </para>
		/// <para>
		/// <paramref name="extraHeaders" /> can be used to request certain additional header fields
		/// which are not included into ENVELOPE item of FETCH response
		/// and thus not present in <see cref="T:MailBee.ImapMail.Envelope" /> object properties. Alternatively, the developer may request
		/// downloading the message header by setting <see cref="F:MailBee.ImapMail.EnvelopeParts.MessagePreview" /> flag in <paramref name="parts" />.
		/// Thus, all header fields would be downloaded. However, if the developer wants to reduce traffic and do not download
		/// entire header sections of messages, <paramref name="extraHeaders" /> should be used to retrieve specific header fields.
		/// The typical usage of <paramref name="extraHeaders" /> is getting "Importance" or "X-Priority" headers.
		/// </para>
		/// <para>
		/// Values specified in <paramref name="extraItems" /> are passed to the IMAP4 server without alteration. Using <paramref name="extraItems" />,
		/// the developer can request any valid FETCH item from the server (for instance, the developer may request downloading the contents of certain attachment
		/// or text body part of the message via its <see cref="P:MailBee.ImapMail.ImapBodyStructure.PartID" />). The downloaded items can than
		/// be obtained via <see cref="M:MailBee.ImapMail.Envelope.GetEnvelopeItem(System.String,System.Boolean)" /> method call.
		/// </para>
		/// <para>When using <paramref name="extraItems" />, it's important to remember that item names in FETCH request
		/// can be different from their counterparts in the corresponding FETCH response. E.g. if requested item name is "BODY.PEEK[3.HEADER]&lt;0.100&gt;",
		/// the server will return "BODY[3.HEADER]&lt;0&gt;" name in the response. The developer may refer to the IMAP4
		/// protocol specification (RFC3501) for more information regarding FETCH requests and responses.</para>
		/// <note>Due to complexity of IMAP4 responses, some servers may return badly formed FETCH responses under certain circumstances.
		/// If MailBee detects this, it raises <see cref="E:MailBee.ImapMail.Imap.ErrorOccurred" /> event and sets <see cref="P:MailBee.ImapMail.Envelope.IsValid" /> to <b>false</b>.
		/// Since this is done on per-envelope basis, some <see cref="T:MailBee.ImapMail.Envelope" /> objects in the returned collection may have
		/// <see cref="P:MailBee.ImapMail.Envelope.IsValid" /> set to <b>false</b> while others - to <b>true</b>. Anyway, the component does not throw exception
		/// when it encounters invalid envelope. This allows the application to skip invalid response and successfully receive subsequent messages.</note>
		/// </remarks>
		/// <example>
		/// <para>
		/// This sample downloads "X-Priority" and "X-MS-Mail-Priority" header fields for all messages in Inbox, then finds out which messages have High priority,
		/// and downloads body structures for these messages. From the body structures, the sample code obtains which messages have attachments. Then, these
		/// messages are completely downloaded, and all attachments are saved into "C:\Temp" folder.
		/// </para>
		/// <para>The sample performs search of high priority messages via downloading headers just to highlight how to download
		/// custom headers. In real world, it's more effective to use <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> method for this. The sample allows the developer
		/// to change code path to using <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> via setting <c>searchViaEnvelopes</c> variable value to <b>false</b>.</para>
		/// <para>The sample also keeps track of invalid IMAP responses in <see cref="E:MailBee.ImapMail.Imap.ErrorOccurred" /> event handler.</para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	// ErrorOccurred event handler.
		/// 	private static void OnErrorOccurred(object sender, ErrorEventArgs e)
		/// 	{
		/// 		if (e.Reason is MailBeeImapInvalidEnvelopeException)
		/// 		{
		/// 			MailBeeImapInvalidEnvelopeException invEnvEx =
		/// 				(MailBeeImapInvalidEnvelopeException)e.Reason;
		///
		/// 			Console.WriteLine("Fetched data for message #" +
		/// 				invEnvEx.InvalidEnvelope.MessageNumber +
		/// 				" could not be completed parsed and will be ignored");
		/// 		}
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		imp.Connect("imap.somehost.com");
		///
		/// 		imp.Login("jdoe@somehost.com", "secret");
		///
		/// 		// Select Inbox folder.
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Subscribe to ErrorOccurred event to track invalid envelopes.
		/// 		// We could also subscribe before calling Login or Connect since
		/// 		// we check the type of occurred error in OnErrorOccurred handler.
		/// 		imp.ErrorOccurred += new ErrorEventHandler(OnErrorOccurred);
		///
		/// 		EnvelopeCollection envs = null;
		///
		/// 		// We'll collect UID of high priority messages in this collection. 
		/// 		UidCollection uids = new UidCollection();
		///
		/// 		// If true, we'll search high priority messages using DownloadEnvelopes().
		/// 		// Otherwise, we'll use Search() method (much more effective). Thus, this
		/// 		// sample highlights both approaches.
		/// 		bool searchViaEnvelopes = true;
		///
		/// 		// Download "X-Priority" and "X-MS-Mail-Priority" headers for each message.
		/// 		// We could have used Search() instead (just set searchViaEnvelopes=false).
		/// 		// Using Search() would be more effective. Imap.DownloadEnvelopes is used
		/// 		// here only to demonstrate how to get custom header fields from the server.
		/// 		if (searchViaEnvelopes)
		/// 		{
		/// 			envs = imp.DownloadEnvelopes(Imap.AllMessages, false,
		/// 				EnvelopeParts.Uid, 0, new string[] {"X-Priority", "X-MS-Mail-Priority"}, null);
		///
		/// 			// For each message, determine if it's high priority.
		/// 			foreach (Envelope env in envs)
		/// 			{
		/// 				bool highPriority = false;
		///
		/// 				if (env.IsValid)
		/// 				{
		/// 					string priority = env.ExtraHeaders["X-Priority"];
		/// 					if (priority != null &amp;&amp; priority.Length &gt; 0)
		/// 					{
		/// 						if (priority[0] == '1' || priority[0] == '2')
		/// 						{
		/// 							// X-Priority is High or Highest
		/// 							highPriority = true;
		/// 						}
		/// 					}
		/// 					else
		/// 					{
		/// 						priority = env.ExtraHeaders["X-MS-Mail-Priority"];
		/// 						if (priority != null &amp;&amp; string.Compare(priority, "High", true) == 0)
		/// 						{
		/// 							// X-MS-Mail-Priority is High
		/// 							highPriority = true;
		/// 						}
		/// 					}
		/// 				}
		///
		/// 				if (highPriority)
		/// 				{
		/// 					uids.Add(env.Uid);
		/// 				}
		/// 			}
		/// 		}
		/// 		else
		/// 		{
		/// 			// To search for High-Priority messages in the most effective way, set
		/// 			// searchViaEnvelopes=false in the beginning of this sample. Search() method
		/// 			// performs the same job as the code block above but produces much less
		/// 			// traffic and consumes less resources.
		/// 			uids = (UidCollection)imp.Search(true,"OR OR HEADER \"X-Priority\" \"1\" " +
		/// 				"HEADER \"X-Priority\" \"2\" HEADER \"X-MS-Mail-Priority\" \"High\"", null);
		/// 		}
		///
		/// 		if (uids.Count &gt; 0)
		/// 		{
		/// 			// Download envelope structures of high priority messages.
		/// 			envs = imp.DownloadEnvelopes(uids.ToString(), true,
		/// 				EnvelopeParts.BodyStructure, 0, null, null);
		///
		/// 			// We'll collect UID of high priority messages with attachments in this collection.
		/// 			uids = new UidCollection();
		///
		/// 			// For each message, determine if it has attachments.
		/// 			foreach (Envelope env in envs)
		/// 			{
		/// 				if (env.IsValid)
		/// 				{
		/// 					ImapBodyStructureCollection parts = env.BodyStructure.GetAllParts();
		/// 					foreach (ImapBodyStructure part in parts)
		/// 					{
		/// 						// Detect if this part is attachment.
		/// 						if ((part.Disposition != null &amp;&amp;
		/// 							part.Disposition.ToLower() == "attachment") ||
		/// 							(part.Filename != null &amp;&amp;
		/// 							part.Filename != string.Empty) ||
		/// 							(part.ContentType != null &amp;&amp;
		/// 							part.ContentType.ToLower() == "message/rfc822"))
		/// 						{
		/// 							uids.Add(env.Uid);
		/// 							break;
		/// 						}
		/// 					}
		/// 				}
		/// 			}
		///
		/// 			if (uids.Count &gt; 0)
		/// 			{
		/// 				// We could also call DownloadEntireMessages here. Internally,
		/// 				// DownloadEntireMessages would call DownloadEnvelopes with the same
		/// 				// parameters and returned MailMessageCollection where each MailMessage
		/// 				// would be taken from Envelope.MessagePreview.
		/// 				envs = imp.DownloadEnvelopes(uids.ToString(), true,
		/// 					EnvelopeParts.MessagePreview, -1, null, null);
		///
		/// 				foreach (Envelope env in envs)
		/// 				{
		/// 					if (env.IsValid)
		/// 					{
		/// 						// Save all attachments. Note: if the folder already contains
		/// 						// attachment with the given name, MailBee will generate unique name
		/// 						// (e.g. pic.gif will be saved as pic[1].gif if pic.gif already exists
		/// 						// in the target folder.
		/// 						env.MessagePreview.Attachments.SaveAll(@"C:\Temp");
		/// 					}
		/// 				}
		/// 			}
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	' ErrorOccurred event handler.
		/// 	Private Sub OnErrorOccurred(ByVal sender As Object, ByVal e As ErrorEventArgs)
		/// 		If (e.Reason Is GetType(MailBeeImapInvalidEnvelopeException)) Then
		/// 			Dim invEnvEx As MailBeeImapInvalidEnvelopeException = _
		/// 				CType(e.Reason, MailBeeImapInvalidEnvelopeException)
		///
		/// 			Console.WriteLine("Fetched data for message #" &amp; invEnvEx.InvalidEnvelope.MessageNumber &amp; _
		/// 				 " could not be completed parsed and will be ignored")
		/// 		End If
		/// 	End Sub
		///
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		imp.Connect("imap.somehost.com")
		///
		/// 		imp.Login("jdoe@somehost.com", "secret")
		///
		/// 		' Select Inbox folder.
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Subscribe to ErrorOccurred event to track invalid envelopes.
		/// 		' We could also subscribe before calling Login or Connect since
		/// 		' we check the type of occurred error in OnErrorOccurred handler.
		/// 		AddHandler imp.ErrorOccurred, AddressOf OnErrorOccurred
		///
		/// 		Dim envs As EnvelopeCollection = Nothing
		///
		/// 		' We'll collect UID of high priority messages in this collection. 
		/// 		Dim uids As New UidCollection
		///
		/// 		' If true, we'll search high priority messages using DownloadEnvelopes().
		/// 		' Otherwise, we'll use Search() method (much more effective). Thus, this
		/// 		' sample highlights both approaches.
		/// 		Dim searchViaEnvelopes As Boolean = True
		///
		/// 		' Download "X-Priority" and "X-MS-Mail-Priority" headers for each message.
		/// 		' We could have used Search() instead (just set searchViaEnvelopes=false).
		/// 		' Using Search() would be more effective. Imap.DownloadEnvelopes is used
		/// 		' here only to demonstrate how to get custom header fields from the server.
		/// 		If searchViaEnvelopes Then
		/// 			Dim arr As String() = {"X-Priority", "X-MS-Mail-Priority"}
		/// 			envs = imp.DownloadEnvelopes(Imap.AllMessages, False, EnvelopeParts.Uid, 0, arr, Nothing)
		///
		/// 			' For each message, determine if it's high priority.
		/// 			For Each env As Envelope In envs
		/// 				Dim highPriority As Boolean = False
		///
		/// 				If env.IsValid Then
		/// 					Dim priority As String = env.ExtraHeaders("X-Priority")
		/// 					If Not priority Is Nothing AndAlso priority.Length &gt; 0 Then
		/// 						If Left(priority, 1) = "1" OrElse Left(priority, 1) = "2" Then
		/// 							' X-Priority is High or Highest
		/// 							highPriority = True
		/// 						End If
		/// 					Else
		/// 						priority = env.ExtraHeaders("X-MS-Mail-Priority")
		/// 						If Not priority Is Nothing AndAlso String.Compare(priority, "High", True) = 0 Then
		/// 							' X-MS-Mail-Priority is High
		/// 							highPriority = True
		/// 						End If
		/// 					End If
		/// 				End If
		///
		/// 				If highPriority Then
		/// 					uids.Add(env.Uid)
		/// 				End If
		/// 			Next
		/// 		Else
		/// 			' To search for High-Priority messages in the most effective way, set
		/// 			' searchViaEnvelopes=false in the beginning of this sample. Search() method
		/// 			' performs the same job as the code block above but produces much less
		/// 			' traffic and consumes less resources.
		/// 			uids = imp.Search(True, "OR OR HEADER ""X-Priority"" ""1"" " &amp; _
		/// 				"HEADER ""X-Priority"" ""2"" HEADER ""X-MS-Mail-Priority"" ""High""", Nothing)
		///
		/// 			If uids.Count &gt; 0 Then
		/// 				' Download envelope structures of high priority messages.
		/// 				envs = imp.DownloadEnvelopes(uids.ToString(), True, EnvelopeParts.BodyStructure, _
		/// 					0, Nothing, Nothing)
		///
		/// 				' We'll collect UID of high priority messages with attachments in this collection.
		/// 				uids = New UidCollection
		///
		/// 				' For each message, determine if it has attachments.
		/// 				For Each env As Envelope In envs
		/// 					If env.IsValid Then
		/// 						Dim parts As ImapBodyStructureCollection = env.BodyStructure.GetAllParts()
		/// 						For Each part As ImapBodyStructure In parts
		/// 							' Detect if this part is attachment.
		/// 							If (Not part.Disposition Is Nothing AndAlso _
		/// 								part.Disposition.ToLower() = "attachment") OrElse _
		/// 								(Not part.Filename Is Nothing AndAlso _
		/// 								part.Filename &lt;&gt; String.Empty) OrElse _
		/// 								(Not part.ContentType Is Nothing AndAlso _
		/// 								part.ContentType.ToLower() = "message/rfc822") Then
		///
		/// 								uids.Add(env.Uid)
		/// 								Exit For
		/// 							End If
		/// 						Next
		/// 					End If
		/// 				Next
		///
		/// 				If uids.Count &gt; 0 Then
		/// 					' We could also call DownloadEntireMessages here. Internally,
		/// 					' DownloadEntireMessages would call DownloadEnvelopes with the same
		/// 					' parameters and returned MailMessageCollection where each MailMessage
		/// 					' would be taken from Envelope.MessagePreview.
		/// 					envs = imp.DownloadEnvelopes(uids.ToString(), True, EnvelopeParts.MessagePreview, _
		/// 							-1, Nothing, Nothing)
		///
		/// 					For Each env As Envelope In envs
		/// 						If env.IsValid Then
		/// 							' Save all attachments. Note: if the folder already contains
		/// 							' attachment with the given name, MailBee will generate unique name
		/// 							' (e.g. pic.gif will be saved as pic[1].gif if pic.gif already exists
		/// 							' in the target folder.
		/// 							env.MessagePreview.Attachments.SaveAll("C:\Temp")
		/// 						End If
		/// 					Next
		/// 				End If
		/// 			End If
		/// 		End If
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DAD RID: 3501 RVA: 0x0003414D File Offset: 0x0003314D
		public EnvelopeCollection DownloadEnvelopes(string messageIndexSet, bool indexIsUid, EnvelopeParts parts, int bodyPreviewSize, string[] extraHeaders, string[] extraItems)
		{
			return this.v.a(true, messageIndexSet, indexIsUid, parts, bodyPreviewSize, extraHeaders, extraItems);
		}

		/// <summary>
		/// Fetches message envelopes, bodies, headers, flags, attributes, etc from the server allowing you to request different items
		/// for every message in the list.
		/// </summary>
		/// <param name="messageIndices">The array of UIDs or message numbers of the messages to be fetched.</param>
		/// <param name="indicesAreUids">If <b>true</b>, <paramref name="messageIndices" /> holds UIDs; otherwise, ordinal message numbers.</param>
		/// <param name="parts">For every message to be fetched, denotes its <see cref="T:MailBee.ImapMail.EnvelopeParts" /> to be requested. If a null reference (<b>Nothing</b> in Visual Basic), MailBee will use <see cref="F:MailBee.ImapMail.EnvelopeParts.Uid" /> for all messages.</param>
		/// <param name="bodyPreviewSizes">For every message to be fetched, denotes how many bytes of the raw body part to download in addition to the raw header part. If a null reference, MailBee will use 0 for all messages.</param>
		/// <param name="extraHeaders">For every message to be fetched, denotes its extra MIME headers to be requested. If a null reference MailBee will not request any additional headers for any messages.</param>
		/// <param name="extraItems">For every message to be fetched, denotes its extra items to be requested. If a null reference MailBee will not request any additional items for any messages.</param>
		/// <returns><see cref="T:MailBee.ImapMail.EnvelopeCollection" /> object if message envelopes were downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="messageIndices" /> is a null reference (<b>Nothing</b> in Visual Basic) or empty;
		/// <paramref name="bodyPreviewSizes" />, <paramref name="extraHeaders" /> and <paramref name="extraItems" />
		/// have length different from <paramref name="messageIndices" /> length.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>Use this method if you want to download different elements for different messages and would like to have the entire operation complete
		/// as a single command (pipelined batch). Typical cases for that are downloading text bodies or certain types of attachments from multiple messages.
		/// For other cases (when you need the same items for all messages, like envelope, header, full message, etc), use <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method or its overloads.</para>
		/// <para>The main advantage of <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopesEx(System.Int64[],System.Boolean,MailBee.ImapMail.EnvelopeParts[],System.Int32[],System.String[][],System.String[][])" /> method is speed. You can do the same calling <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> multiple times
		/// (one call per message) each time requesting different message items. <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopesEx(System.Int64[],System.Boolean,MailBee.ImapMail.EnvelopeParts[],System.Int32[],System.String[][],System.String[][])" /> just makes it possible to send all the requests at once
		/// and thus save time on multiple round-trips FETCH requests to the server and FETCH responses back from it. If performance is not a concern,
		/// use <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />. See <see cref="M:MailBee.ImapMail.Envelope.GetEnvelopeItem(System.String,System.Boolean)" /> for example.</para>
		/// <para>Usually, <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopesEx(System.Int64[],System.Boolean,MailBee.ImapMail.EnvelopeParts[],System.Int32[],System.String[][],System.String[][])" /> method is used after <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> which requested body structures of the messages. Then you code analyzes these
		/// body structures, composes FETCH requests and the expected items in FETCH responses, and supplies the collected information to
		/// <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopesEx(System.Int64[],System.Boolean,MailBee.ImapMail.EnvelopeParts[],System.Int32[],System.String[][],System.String[][])" /> method.</para>
		/// </remarks>
		/// <example>
		/// Two samples in this topic (you may also find the sample in <see cref="M:MailBee.ImapMail.Imap.BeginDownloadEnvelopesEx(System.Int64[],System.Boolean,MailBee.ImapMail.EnvelopeParts[],System.Int32[],System.String[][],System.String[][],System.AsyncCallback,System.Object)" /> topic). The first sample downloads all images from all e-mails in inbox (not downloading anything else) and saves them to disk.
		/// <code lang="C#">
		/// using System;
		/// using System.Collections;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Enable logging for troubleshooting (for instance, you can see
		/// 		// if you send and receive correct FETCH requests and responses.
		/// 		imp.Log.Filename = @"C:\Temp\log.txt";
		/// 		imp.Log.Enabled = true;
		/// 		imp.Log.Clear();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com");
		/// 		imp.Login("user", "password");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Download body structure for all e-mails in the inbox.
		/// 		EnvelopeCollection envs = imp.DownloadEnvelopes(Imap.AllMessages, true,
		/// 			EnvelopeParts.BodyStructure, 0);
		///
		/// 		// The array of lists of FETCH keys to request from the server.
		/// 		string[][] fetchRequestKeyListArray = new string[envs.Count][];
		///
		/// 		// The array of lists of FETCH keys to expect from the server in return
		/// 		// to requests of items listed in each element of fetchRequestKeyListArray.
		/// 		string[][] fetchResponseKeyListArray = new string[envs.Count][];
		///
		/// 		// UIDs of the messages for which we received the body structure.
		/// 		long[] uids = new long[envs.Count];
		///
		/// 		for (int i = 0; i &lt; envs.Count; i++)
		/// 		{
		/// 			Envelope env = envs[i];
		///
		/// 			ArrayList fetchRequestKeyList = new ArrayList();
		/// 			ArrayList fetchResponseKeyList = new ArrayList();
		///
		/// 			// Get body structures of all MIME parts as flat list.
		/// 			ImapBodyStructureCollection parts = env.BodyStructure.GetAllParts();
		/// 			foreach (ImapBodyStructure part in parts)
		/// 			{
		/// 				if (part.ContentType.ToLower().IndexOf("image/") &gt; -1)
		/// 				{
		/// 					if (parts.Count &gt; 1)
		/// 					{
		/// 						// For each image, we request its MIME part header and body
		/// 						// (the IMAP4 protocol does not support getting the entire MIME
		/// 						// part as a single block of data). Also note using .MIME instead of .HEADER
		/// 						// because some mail servers don't support .HEADER syntax.
		/// 						fetchRequestKeyList.Add("BODY.PEEK[" + part.PartID + ".MIME]");
		/// 						fetchRequestKeyList.Add("BODY.PEEK[" + part.PartID + "]");
		///
		/// 						// For BODY.PEEK[...] request the server will return BODY[...] response.
		/// 						fetchResponseKeyList.Add("BODY[" + part.PartID + ".MIME]");
		/// 						fetchResponseKeyList.Add("BODY[" + part.PartID + "]");
		/// 					}
		/// 					else
		/// 					{
		/// 						fetchRequestKeyList.Add("BODY.PEEK[HEADER]");
		/// 						fetchRequestKeyList.Add("BODY.PEEK[TEXT]");
		///
		/// 						// For BODY.PEEK[...] request the server will return BODY[...] response.
		/// 						fetchResponseKeyList.Add("BODY[HEADER]");
		/// 						fetchResponseKeyList.Add("BODY[TEXT]");
		/// 					}
		/// 				}
		/// 			}
		///
		/// 			// Second time, we'll get message by its UID. This will avoid the situation
		/// 			// when new message arrives between two queries (and thus it could be possible
		/// 			// to download wrong message second time).
		/// 			uids[i] = env.Uid;
		///
		/// 			// Save the generated items for FETCH request and FETCH response.
		/// 			fetchRequestKeyListArray[i] = (string[])fetchRequestKeyList.ToArray(typeof(string));
		/// 			fetchResponseKeyListArray[i] = (string[])fetchResponseKeyList.ToArray(typeof(string));
		/// 		}
		///
		/// 		if (envs.Count &gt; 0)
		/// 		{
		/// 			// Download images.
		/// 			envs = imp.DownloadEnvelopesEx(uids, true,
		/// 				null, null, null,
		/// 				fetchRequestKeyListArray);
		///
		/// 			foreach (Envelope env in envs)
		/// 			{
		/// 				// We need this to find FETCH request and response keys
		/// 				// which correspond to the envelope being examined.
		/// 				int index = Array.IndexOf(uids, env.Uid);
		///
		/// 				if (index &lt; 0)
		/// 				{
		/// 					// For some odd reason, we got envelope we haven't requested.
		/// 					// Hope this will never happen. Anyway, skip such envelope.
		/// 					continue;
		/// 				}
		///
		/// 				string[] fetchRequestKeys = fetchRequestKeyListArray[index];
		/// 				string[] fetchResponseKeys = fetchResponseKeyListArray[index];
		///
		/// 				for (int i = 0; i &lt; fetchRequestKeys.Length; i += 2)
		/// 				{
		/// 					// Get MIME part header data.
		/// 					byte[] mimePartHeader = (byte[])env.GetEnvelopeItem(
		/// 						fetchResponseKeys[i], true);
		///
		/// 					// Get MIME part body data.
		/// 					byte[] mimePartBody = (byte[])env.GetEnvelopeItem(
		/// 						fetchResponseKeys[i + 1], true);
		///
		/// 					// Build MIME part data from header data and body data.
		/// 					byte[] mimePartData = new byte[mimePartHeader.Length + mimePartBody.Length];
		/// 					Buffer.BlockCopy(mimePartHeader, 0, mimePartData, 0, mimePartHeader.Length);
		/// 					Buffer.BlockCopy(mimePartBody, 0, mimePartData,
		/// 						mimePartHeader.Length, mimePartBody.Length);
		/// 					mimePartHeader = null;
		/// 					mimePartBody = null;
		///
		/// 					// Build Attachment object from the MIME part data.
		/// 					MimePart part = MimePart.Parse(mimePartData);
		/// 					Attachment picture = new Attachment(part);
		///
		/// 					// Save the image into C:\Temp folder.
		/// 					picture.SaveToFolder(@"C:\Temp", false);
		/// 				}
		/// 			}
		/// 		}
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Collections
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim imp As Imap = New Imap
		///
		/// 		' Enable logging for troubleshooting (for instance, you can see
		/// 		' if you send and receive correct FETCH requests and responses.
		/// 		imp.Log.Filename = "C:\Temp\log.txt"
		/// 		imp.Log.Enabled = True
		/// 		imp.Log.Clear()
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com")
		/// 		imp.Login("user", "password")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Download body structure for all e-mails in the inbox.
		/// 		Dim envs As EnvelopeCollection = imp.DownloadEnvelopes(Imap.AllMessages, True, _
		/// 		 EnvelopeParts.BodyStructure, 0)
		///
		/// 		' The array of lists of FETCH keys to request from the server.
		/// 		Dim fetchRequestKeyListArray()() As String = New String(envs.Count)() {}
		///
		/// 		' The array of lists of FETCH keys to expect from the server in return
		/// 		' to requests of items listed in each element of fetchRequestKeyListArray.
		/// 		Dim fetchResponseKeyListArray()() As String = New String(envs.Count)() {}
		///
		/// 		' UIDs of the messages for which we received the body structure.
		/// 		Dim uids() As Long = New Long(envs.Count) {}
		///
		/// 		Dim i As Integer
		/// 		For i = 0 To envs.Count - 1
		/// 			Dim env As Envelope = envs(i)
		///
		/// 			Dim fetchRequestKeyList As ArrayList = New ArrayList
		/// 			Dim fetchResponseKeyList As ArrayList = New ArrayList
		///
		/// 			' Get body structures of all MIME parts as flat list.
		/// 			Dim parts As ImapBodyStructureCollection = env.BodyStructure.GetAllParts()
		/// 			Dim part As ImapBodyStructure
		/// 			For Each part In parts
		/// 				If part.ContentType.ToLower().IndexOf("image/") &gt; -1 Then
		/// 					If parts.Count &gt; 1 Then
		/// 						' For each image, we request its MIME part header and body
		/// 						' (the IMAP4 protocol does not support getting the entire MIME
		/// 						' part as a single block of data). Also note using .MIME instead of .HEADER
		/// 						' because some mail servers don't support .HEADER syntax.
		/// 						fetchRequestKeyList.Add("BODY.PEEK[" + part.PartID + ".MIME]")
		/// 						fetchRequestKeyList.Add("BODY.PEEK[" + part.PartID + "]")
		///
		/// 						' For BODY.PEEK[...] request the server will return BODY[...] response.
		/// 						fetchResponseKeyList.Add("BODY[" + part.PartID + ".MIME]")
		/// 						fetchResponseKeyList.Add("BODY[" + part.PartID + "]")
		/// 					Else
		/// 						fetchRequestKeyList.Add("BODY.PEEK[HEADER]")
		/// 						fetchRequestKeyList.Add("BODY.PEEK[TEXT]")
		///
		/// 						' For BODY.PEEK[...] request the server will return BODY[...] response.
		/// 						fetchResponseKeyList.Add("BODY[HEADER]")
		/// 						fetchResponseKeyList.Add("BODY[TEXT]")
		/// 					End If
		/// 				End If
		/// 			Next
		///
		/// 			' Second time, we'll get message by its UID. This will avoid the situation
		/// 			' when new message arrives between two queries (and thus it could be possible
		/// 			' to download wrong message second time).
		/// 			uids(i) = env.Uid
		///
		/// 			' Save the generated items for FETCH request and FETCH response.
		/// 			fetchRequestKeyListArray(i) = CType(fetchRequestKeyList.ToArray(GetType(String)), String())
		/// 			fetchResponseKeyListArray(i) = CType(fetchResponseKeyList.ToArray(GetType(String)), String())
		/// 		Next
		///
		/// 		If envs.Count &gt; 0 Then
		/// 			' Download images.
		/// 			envs = imp.DownloadEnvelopesEx(uids, True, Nothing, Nothing, Nothing, fetchRequestKeyListArray)
		///
		/// 			Dim env As Envelope
		/// 			For Each env In envs
		/// 				' We need this to find FETCH request and response keys
		/// 				' which correspond to the envelope being examined.
		/// 				Dim index As Integer = Array.IndexOf(uids, env.Uid)
		///
		/// 				If index &lt; 0 Then
		/// 					' For some odd reason, we got envelope we haven't requested.
		/// 					' Hope this will never happen. Anyway, skip such envelope.
		/// 					' In VB 2005 and higher you can use Continue statement instead of Goto.
		/// 					GoTo ContinueHere
		/// 				End If
		///
		/// 				Dim fetchRequestKeys() As String = fetchRequestKeyListArray(index)
		/// 				Dim fetchResponseKeys() As String = fetchResponseKeyListArray(index)
		///
		/// 				Dim j As Integer
		/// 				For j = 0 To fetchRequestKeys.Length - 1 Step 2
		/// 					' Get MIME part header data.
		/// 					Dim mimePartHeader, mimePartBody As Byte()
		/// 					mimePartHeader = env.GetEnvelopeItem(CType(fetchResponseKeys(j), String), True)
		///
		/// 					' Get MIME part body data.
		/// 					mimePartBody = env.GetEnvelopeItem(CType(fetchResponseKeys(j + 1), String), True)
		///
		/// 					' Build MIME part data from header data and body data.
		/// 					Dim mimePartData As Byte()
		/// 					ReDim mimePartData(mimePartHeader.Length + mimePartBody.Length)
		/// 					Buffer.BlockCopy(mimePartHeader, 0, mimePartData, 0, mimePartHeader.Length)
		/// 					Buffer.BlockCopy(mimePartBody, 0, mimePartData, mimePartHeader.Length, mimePartBody.Length)
		/// 					mimePartHeader = Nothing
		/// 					mimePartBody = Nothing
		///
		/// 					' Build Attachment object from the MIME part data.
		/// 					Dim part As MimePart = MimePart.Parse(mimePartData)
		/// 					Dim picture As New Attachment(part)
		///
		/// 					' Save the image into C:\Temp folder.
		/// 					picture.SaveToFolder("C:\Temp", False)
		/// 				Next
		/// ContinueHere:
		/// 			Next
		/// 		End If
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// <hr></hr>
		/// The second example is very similar to the first one but it downloads HTML and plain-text bodies rather than images.
		/// <code lang="C#">
		///
		/// using System;
		/// using System.Collections;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Enable logging for troubleshooting (for instance, you can see
		/// 		// if you send and receive correct FETCH requests and responses.
		/// 		imp.Log.Filename = @"C:\Temp\log.txt";
		/// 		imp.Log.Enabled = true;
		/// 		imp.Log.Clear();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com");
		/// 		imp.Login("user", "password");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Download body structure for all e-mails in the inbox.
		/// 		EnvelopeCollection envs = imp.DownloadEnvelopes(Imap.AllMessages, true,
		/// 			EnvelopeParts.BodyStructure, 0);
		///
		/// 		// The array of lists of FETCH keys to request from the server.
		/// 		string[][] fetchRequestKeyListArray = new string[envs.Count][];
		///
		/// 		// The array of lists of FETCH keys to expect from the server in return
		/// 		// to requests of items listed in each element of fetchRequestKeyListArray.
		/// 		string[][] fetchResponseKeyListArray = new string[envs.Count][];
		///
		/// 		// UIDs of the messages for which we received the body structure.
		/// 		long[] uids = new long[envs.Count];
		///
		/// 		for (int i = 0; i &lt; envs.Count; i++)
		/// 		{
		/// 			Envelope env = envs[i];
		///
		/// 			ArrayList fetchRequestKeyList = new ArrayList();
		/// 			ArrayList fetchResponseKeyList = new ArrayList();
		///
		/// 			// Get body structures of all MIME parts as flat list.
		/// 			ImapBodyStructureCollection parts = env.BodyStructure.GetAllParts();
		/// 			foreach (ImapBodyStructure part in parts)
		/// 			{
		/// 				string contentType = part.ContentType.ToLower();
		/// 				string disposition = (part.Disposition == null ? string.Empty : part.Disposition.ToLower());
		/// 				if (disposition != "attachment" &amp;&amp;
		/// 					(contentType == "text/plain" || contentType == "text/html"))
		/// 				{
		/// 					if (parts.Count &gt; 1)
		/// 					{
		/// 						// For each text body part, we request its MIME part header and body
		/// 						// (the IMAP4 protocol does not support getting the entire MIME
		/// 						// part as a single block of data). Also note using .MIME instead of .HEADER
		/// 						// because some mail servers don't support .HEADER syntax.
		/// 						fetchRequestKeyList.Add("BODY.PEEK[" + part.PartID + ".MIME]");
		/// 						fetchRequestKeyList.Add("BODY.PEEK[" + part.PartID + "]");
		///
		/// 						// For BODY.PEEK[...] request the server will return BODY[...] response.
		/// 						fetchResponseKeyList.Add("BODY[" + part.PartID + ".MIME]");
		/// 						fetchResponseKeyList.Add("BODY[" + part.PartID + "]");
		/// 					}
		/// 					else
		/// 					{
		/// 						fetchRequestKeyList.Add("BODY.PEEK[HEADER]");
		/// 						fetchRequestKeyList.Add("BODY.PEEK[TEXT]");
		///
		/// 						// For BODY.PEEK[...] request the server will return BODY[...] response.
		/// 						fetchResponseKeyList.Add("BODY[HEADER]");
		/// 						fetchResponseKeyList.Add("BODY[TEXT]");
		/// 					}
		/// 				}
		/// 			}
		///
		/// 			// Second time, we'll get message by its UID. This will avoid the situation
		/// 			// when new message arrives between two queries (and thus it could be possible
		/// 			// to download wrong message second time).
		/// 			uids[i] = env.Uid;
		///
		/// 			// Save the generated items for FETCH request and FETCH response.
		/// 			fetchRequestKeyListArray[i] = (string[])fetchRequestKeyList.ToArray(typeof(string));
		/// 			fetchResponseKeyListArray[i] = (string[])fetchResponseKeyList.ToArray(typeof(string));
		/// 		}
		///
		/// 		if (envs.Count &gt; 0)
		/// 		{
		/// 			// Download text parts.
		/// 			envs = imp.DownloadEnvelopesEx(uids, true, null, null, null, fetchRequestKeyListArray);
		///
		/// 			foreach (Envelope env in envs)
		/// 			{
		/// 				// We need this to find FETCH request and response keys
		/// 				// which correspond to the envelope being examined.
		/// 				int index = Array.IndexOf(uids, env.Uid);
		///
		/// 				if (index &lt; 0)
		/// 				{
		/// 					// For some odd reason, we got envelope we haven't requested.
		/// 					// Hope this will never happen. Anyway, skip such envelope.
		/// 					continue;
		/// 				}
		///
		/// 				string[] fetchRequestKeys = fetchRequestKeyListArray[index];
		/// 				string[] fetchResponseKeys = fetchResponseKeyListArray[index];
		///
		/// 				for (int i = 0; i &lt; fetchRequestKeys.Length; i += 2)
		/// 				{
		/// 					// Get MIME part header data.
		/// 					byte[] mimePartHeader = (byte[])env.GetEnvelopeItem(
		/// 						fetchResponseKeys[i], true);
		///
		/// 					// Get MIME part body data.
		/// 					byte[] mimePartBody = (byte[])env.GetEnvelopeItem(
		/// 						fetchResponseKeys[i + 1], true);
		///
		/// 					// Build MIME part data from header data and body data.
		/// 					byte[] mimePartData = new byte[mimePartHeader.Length + mimePartBody.Length];
		/// 					Buffer.BlockCopy(mimePartHeader, 0, mimePartData, 0, mimePartHeader.Length);
		/// 					Buffer.BlockCopy(mimePartBody, 0, mimePartData,
		/// 						mimePartHeader.Length, mimePartBody.Length);
		/// 					mimePartHeader = null;
		/// 					mimePartBody = null;
		///
		/// 					// Build TextBodyPart object from the MIME part data.
		/// 					MimePart part = MimePart.Parse(mimePartData);
		/// 					TextBodyPart textPart = new TextBodyPart(part);
		///
		/// 					// Print content-type and text content of the message.
		/// 					Console.WriteLine("For message with UID=" + env.Uid);
		/// 					Console.WriteLine("Content-Type=" + part.ContentType);
		/// 					Console.WriteLine("The text follows...");
		/// 					Console.WriteLine(textPart.Text);
		/// 					Console.WriteLine("---------------------------------");
		/// 					Console.WriteLine();
		/// 				}
		/// 			}
		/// 		}
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Collections
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim imp As Imap = New Imap
		///
		/// 		' Enable logging for troubleshooting (for instance, you can see
		/// 		' if you send and receive correct FETCH requests and responses.
		/// 		imp.Log.Filename = "C:\Temp\log.txt"
		/// 		imp.Log.Enabled = True
		/// 		imp.Log.Clear()
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("localhost")
		/// 		imp.Login("alex", "12345")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Download body structure for all e-mails in the inbox.
		/// 		Dim envs As EnvelopeCollection = imp.DownloadEnvelopes(Imap.AllMessages, True, _
		/// 		 EnvelopeParts.BodyStructure, 0)
		///
		/// 		' The array of lists of FETCH keys to request from the server.
		/// 		Dim fetchRequestKeyListArray()() As String = New String(envs.Count)() {}
		///
		/// 		' The array of lists of FETCH keys to expect from the server in return
		/// 		' to requests of items listed in each element of fetchRequestKeyListArray.
		/// 		Dim fetchResponseKeyListArray()() As String = New String(envs.Count)() {}
		///
		/// 		' UIDs of the messages for which we received the body structure.
		/// 		Dim uids() As Long = New Long(envs.Count) {}
		///
		/// 		Dim i As Integer
		/// 		For i = 0 To envs.Count - 1
		/// 			Dim env As Envelope = envs(i)
		///
		/// 			Dim fetchRequestKeyList As ArrayList = New ArrayList
		/// 			Dim fetchResponseKeyList As ArrayList = New ArrayList
		///
		/// 			' Get body structures of all MIME parts as flat list.
		/// 			Dim parts As ImapBodyStructureCollection = env.BodyStructure.GetAllParts()
		/// 			Dim part As ImapBodyStructure
		/// 			For Each part In parts
		/// 				Dim contentType As String = part.ContentType.ToLower()
		/// 				Dim disposition As String = String.Empty
		/// 				If Not part.Disposition Is Nothing Then disposition = part.Disposition.ToLower()
		/// 				If disposition &lt;&gt; "attachment" AndAlso (contentType = "text/plain" Or contentType = "text/html") Then
		/// 					If parts.Count &gt; 1 Then
		/// 						' For each text body part, we request its MIME part header and body
		/// 						' (the IMAP4 protocol does not support getting the entire MIME
		/// 						' part as a single block of data). Also note using .MIME instead of .HEADER
		/// 						' because some mail servers don't support .HEADER syntax.
		/// 						fetchRequestKeyList.Add("BODY.PEEK[" + part.PartID + ".MIME]")
		/// 						fetchRequestKeyList.Add("BODY.PEEK[" + part.PartID + "]")
		///
		/// 						' For BODY.PEEK[...] request the server will return BODY[...] response.
		/// 						fetchResponseKeyList.Add("BODY[" + part.PartID + ".MIME]")
		/// 						fetchResponseKeyList.Add("BODY[" + part.PartID + "]")
		/// 					Else
		/// 						fetchRequestKeyList.Add("BODY.PEEK[HEADER]")
		/// 						fetchRequestKeyList.Add("BODY.PEEK[TEXT]")
		///
		/// 						' For BODY.PEEK[...] request the server will return BODY[...] response.
		/// 						fetchResponseKeyList.Add("BODY[HEADER]")
		/// 						fetchResponseKeyList.Add("BODY[TEXT]")
		/// 					End If
		/// 				End If
		/// 			Next
		///
		/// 			' Second time, we'll get message by its UID. This will avoid the situation
		/// 			' when new message arrives between two queries (and thus it could be possible
		/// 			' to download wrong message second time).
		/// 			uids(i) = env.Uid
		///
		/// 			' Save the generated items for FETCH request and FETCH response.
		/// 			fetchRequestKeyListArray(i) = CType(fetchRequestKeyList.ToArray(GetType(String)), String())
		/// 			fetchResponseKeyListArray(i) = CType(fetchResponseKeyList.ToArray(GetType(String)), String())
		/// 		Next
		///
		/// 		If envs.Count &gt; 0 Then
		/// 			' Download text parts.
		/// 			envs = imp.DownloadEnvelopesEx(uids, True, Nothing, Nothing, Nothing, fetchRequestKeyListArray)
		///
		/// 			Dim env As Envelope
		/// 			For Each env In envs
		/// 				' We need this to find FETCH request and response keys
		/// 				' which correspond to the envelope being examined.
		/// 				Dim index As Integer = Array.IndexOf(uids, env.Uid)
		///
		/// 				If index &lt; 0 Then
		/// 					' For some odd reason, we got envelope we haven't requested.
		/// 					' Hope this will never happen. Anyway, skip such envelope.
		/// 					' In VB 2005 and higher you can use Continue statement instead of Goto.
		/// 					GoTo ContinueHere
		/// 				End If
		///
		/// 				Dim fetchRequestKeys() As String = fetchRequestKeyListArray(index)
		/// 				Dim fetchResponseKeys() As String = fetchResponseKeyListArray(index)
		///
		/// 				Dim j As Integer
		/// 				For j = 0 To fetchRequestKeys.Length - 1 Step 2
		/// 					' Get MIME part header data.
		/// 					Dim mimePartHeader, mimePartBody As Byte()
		/// 					mimePartHeader = env.GetEnvelopeItem(CType(fetchResponseKeys(j), String), True)
		///
		/// 					' Get MIME part body data.
		/// 					mimePartBody = env.GetEnvelopeItem(CType(fetchResponseKeys(j + 1), String), True)
		///
		/// 					' Build MIME part data from header data and body data.
		/// 					Dim mimePartData As Byte()
		/// 					ReDim mimePartData(mimePartHeader.Length + mimePartBody.Length)
		/// 					Buffer.BlockCopy(mimePartHeader, 0, mimePartData, 0, mimePartHeader.Length)
		/// 					Buffer.BlockCopy(mimePartBody, 0, mimePartData, mimePartHeader.Length, mimePartBody.Length)
		/// 					mimePartHeader = Nothing
		/// 					mimePartBody = Nothing
		///
		/// 					' Build TextBodyPart object from the MIME part data.
		/// 					Dim part As MimePart = MimePart.Parse(mimePartData)
		/// 					Dim textPart As TextBodyPart = New TextBodyPart(part)
		///
		/// 					' Print content-type and text content of the message.
		/// 					Console.WriteLine("For message with UID=" &amp; env.Uid)
		/// 					Console.WriteLine("Content-Type=" &amp; part.ContentType)
		/// 					Console.WriteLine("The text follows...")
		/// 					Console.WriteLine(textPart.Text)
		/// 					Console.WriteLine("---------------------------------")
		/// 					Console.WriteLine()
		/// 				Next
		/// ContinueHere:
		/// 			Next
		/// 		End If
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000DAE RID: 3502 RVA: 0x00034164 File Offset: 0x00033164
		public EnvelopeCollection DownloadEnvelopesEx(long[] messageIndices, bool indicesAreUids, EnvelopeParts[] parts, int[] bodyPreviewSizes, string[][] extraHeaders, string[][] extraItems)
		{
			return this.v.a(true, messageIndices, indicesAreUids, parts, bodyPreviewSizes, extraHeaders, extraItems);
		}

		/// <summary>
		/// Fetches message envelopes, bodies, headers, flags, attributes, and other message-related information from the server.
		/// <seealso cref="T:MailBee.ImapMail.Envelope" />
		/// <seealso cref="T:MailBee.ImapMail.ImapBodyStructure" />
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="parts">Specifies which message elements or attributes to download.</param>
		/// <param name="bodyPreviewSize">If <paramref name="parts" /> includes <see cref="F:MailBee.ImapMail.EnvelopeParts.MessagePreview" /> flag, specifies
		/// the length of the message body section (in bytes) to be downloaded in addition to the message header section; if 0, only the message header
		/// is downloaded; if -1 or -2, the entire message is downloaded. -1 is the only option which also sets Seen flag marking the message as read.</param>
		/// <returns><see cref="T:MailBee.ImapMail.EnvelopeCollection" /> object if message envelopes were downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>Ordinal message numbers and UIDs are one-based (minimum value is 1, not 0). However, the returned <see cref="T:MailBee.ImapMail.EnvelopeCollection" /> is zero-based.
		/// The developer can use <see cref="P:MailBee.ImapMail.Envelope.MessageNumber" /> or <see cref="P:MailBee.ImapMail.Envelope.Uid" /> properties to obtain ordinal message numbers and UIDs of the downloaded
		/// envelopes.</para>
		/// <para>
		/// To specify multiple message numbers or UIDs in <paramref name="messageIndexSet" />, delimit them with comma (,) or use ranges (such as "5:10" which means "download messages in the range
		/// from message #5 to the message #10"). Wildcard character (*), can be used to specify range which spans till the last message in the folder. In particular, "1:*" means "download all messages in the folder".
		/// "1:*" is also declared as <see cref="F:MailBee.ImapMail.Imap.AllMessages" /> constant.
		/// </para>
		/// <para>Examples of valid message sequences: "1", "1:*", "1,2", "1:2", "5:10,12:45,99,101,105,141:*".</para>
		/// <note>A message sequence string may NOT contain whitespaces. The following is INCORRECT: "1, 2, 5". The correct one is: "1,2,5".</note>
		/// <para>When using a range of UIDs (<paramref name="indexIsUid" /> is <b>true</b>), it's important to understand the number of returned messages
		/// may be LESS than the length of the range (or even zero). This is because UIDs are not continuous. For instance, if the folder contains messages
		/// with UIDs 4, 5, 6, 10, and 22, the "1,2,8:20" sequence of UIDs corresponds to a single message with UID=10.</para>
		/// <para>
		/// <paramref name="parts" /> parameters can be used to specify which message elements to download. This allows the developer
		/// to request only required information from the server and thus reduce network traffic by not downloading unnecessary data.
		/// </para>
		/// <note>If certain message element, attribute, or group of elements/attributes is not requested from the server, the developer should not attempt
		/// to read the corresponding properties of <see cref="T:MailBee.ImapMail.Envelope" /> objects within the returned collection. For instance, if <paramref name="parts" /> didn't contain
		/// <see cref="F:MailBee.ImapMail.EnvelopeParts.Envelope" /> (or <see cref="F:MailBee.ImapMail.EnvelopeParts.MailBeeEnvelope" />, which is a superset of <see cref="F:MailBee.ImapMail.EnvelopeParts.Envelope" />),
		/// <see cref="P:MailBee.ImapMail.Envelope.From" />, <see cref="P:MailBee.ImapMail.Envelope.To" />, <see cref="P:MailBee.ImapMail.Envelope.Subject" />, and some other properties will not return useful information.
		/// See remarks in <see cref="T:MailBee.ImapMail.EnvelopeParts" /> topic for more information on dependencies
		/// between downloaded parts of FETCH response and related properties of <see cref="T:MailBee.ImapMail.Envelope" /> object.</note>
		/// <para>
		/// <paramref name="bodyPreviewSize" /> parameter makes sense only when <paramref name="parts" /> includes <see cref="F:MailBee.ImapMail.EnvelopeParts.MessagePreview" /> flag.
		/// When <paramref name="bodyPreviewSize" /> is 0, the component will download only header section of each message (accessible via <see cref="P:MailBee.ImapMail.Envelope.MessagePreview" /> property).
		/// If <paramref name="bodyPreviewSize" /> is larger than 0, the component will download the header and the specified count of bytes of the body.
		/// If <paramref name="bodyPreviewSize" /> is -1 or -2, the entire message is returned (-2 will keep UNSEEN status). Methods like <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessage(System.Int64,System.Boolean)" /> or <see cref="M:MailBee.ImapMail.Imap.DownloadMessageHeaders(System.String,System.Boolean)" />
		/// simply call <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> inside and then return <see cref="F:MailBee.ImapMail.EnvelopeParts.MessagePreview" /> values.
		/// </para>
		/// <note>Due to complexity of IMAP4 responses, some servers may return badly formed FETCH responses under certain circumstances.
		/// If MailBee detects this, it raises <see cref="E:MailBee.ImapMail.Imap.ErrorOccurred" /> event and sets <see cref="P:MailBee.ImapMail.Envelope.IsValid" /> to <b>false</b>.
		/// Since this is done on per-envelope basis, some <see cref="T:MailBee.ImapMail.Envelope" /> objects in the returned collection may have
		/// <see cref="P:MailBee.ImapMail.Envelope.IsValid" /> set to <b>false</b> while others - to <b>true</b>. Anyway, the component does not throw exception
		/// when it encounters invalid envelope. This allows the application to skip invalid response and successfully receive subsequent messages.</note>
		/// </remarks>
		/// <example>
		/// For each message in the Inbox, this sample downloads the message preview (the message header section + first 1000 bytes of the body), the body structure
		/// (to correctly determine if the message has attachments), and the date of receiving the message by the server.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		imp.Connect("mail.company.com");
		///
		/// 		imp.Login("jdoe", "secret");
		///
		/// 		// Select Inbox folder.
		/// 		imp.SelectFolder("Inbox");
		///
		/// 		// Download body structure (header + 1000 bytes of the body), message preview,
		/// 		// and the date assigned to the message by the server (usually, it's the date
		/// 		// when the message was received by the server).
		/// 		EnvelopeCollection envs = imp.DownloadEnvelopes(Imap.AllMessages, false,
		/// 			EnvelopeParts.BodyStructure | EnvelopeParts.MessagePreview | EnvelopeParts.InternalDate,
		/// 			1000);
		///
		/// 		foreach (Envelope env in envs)
		/// 		{
		/// 			Console.WriteLine("Message #" + env.MessageNumber + " info:");
		/// 			if (env.IsValid)
		/// 			{
		/// 				// Tell MailBee to create plain-text version of HTML message
		/// 				// if plain-text version is not available in the message.
		/// 				// It's important to set this before the message gets parsed
		/// 				// (which occurs automatically when any element of the message
		/// 				// is accessed though MailMessage object properties or methods).
		/// 				// If you change HtmlToPlainMode after the message has already been parsed,
		/// 				// call MailMessage.Parser.Apply to reparse the message with new settings.
		/// 				env.MessagePreview.Parser.HtmlToPlainMode = HtmlToPlainAutoConvert.IfNoPlain;
		///
		/// 				Console.WriteLine("From: " + env.MessagePreview.From.ToString());
		/// 				Console.WriteLine("To: " + env.MessagePreview.To.ToString());
		/// 				Console.WriteLine("Subject: " + env.MessagePreview.Subject);
		/// 				Console.WriteLine("Composed at: " + env.MessagePreview.Date);
		///
		/// 				// We use DateReceived from INTERNALDATE item of FETCH response.
		/// 				// We could have also used env.MessagePreview.DateReceived instead
		/// 				// (it's obtained from "Received:" headers of the message).
		/// 				// However, env.MessagePreview.DateReceived is DateTime.MinValue
		/// 				// when the message does not contain "Received:" headers.
		/// 				// INTERNALDATE, on other hand, is always available in IMAP4.
		/// 				// MailMessage.DateReceived still makes sense because INTERNALDATE
		/// 				// is not available in POP3, and examining "Received:" headers is
		/// 				// the only way of getting this info when using POP3 protocol.
		/// 				Console.WriteLine("Received at: " + env.DateReceived);
		///
		/// 				if (env.MessagePreview.Priority &gt;= MailPriority.High)
		/// 				{
		/// 					Console.WriteLine("The message is high priority");
		/// 				}
		///
		/// 				// Determine if the message has attachments.
		/// 				bool hasAttachments = false;
		/// 				ImapBodyStructureCollection parts = env.BodyStructure.GetAllParts();
		/// 				foreach (ImapBodyStructure part in parts)
		/// 				{
		/// 					// Detect if this part is attachment.
		/// 					if ((part.Disposition != null &amp;&amp; part.Disposition.ToLower() == "attachment") ||
		/// 						(part.Filename != null &amp;&amp; part.Filename != string.Empty) ||
		/// 						(part.ContentType != null &amp;&amp; part.ContentType.ToLower() == "message/rfc822"))
		/// 					{
		/// 						hasAttachments = true;
		/// 						break;
		/// 					}
		/// 				}
		/// 				if (hasAttachments)
		/// 				{
		/// 					Console.WriteLine("The message has attachments.");
		/// 				}
		///
		/// 				// Display first 250 characters of the text body. Note that we requested
		/// 				// 1000 bytes but now display only 250 characters. We request more than
		/// 				// we display because of:
		/// 				// - body section of MIME message may start with a block of additional
		/// 				// information which is not a part of text body. Usually, the length
		/// 				// of this block is 100-300 bytes.
		/// 				// - non-ASCII characters may occupy more than one byte.
		/// 				// In some cases, reading 1000 bytes may still be not enough to reach the
		/// 				// text body (for instance, if the message contains attachment which preceeds
		/// 				// the text body in the message source). In such rare cases, the body preview
		/// 				// will not be available (or, the developer may request more than 1000 bytes
		/// 				// of the body and thus increase network traffic). 
		/// 				string bodyPreview = env.MessagePreview.BodyPlainText;
		/// 				if (bodyPreview.Length &gt; 250)
		/// 				{
		/// 					bodyPreview = bodyPreview.Substring(0, 250);
		/// 				}
		/// 				Console.WriteLine();
		/// 				Console.WriteLine(bodyPreview);
		/// 			}
		/// 			else
		/// 			{
		/// 				Console.WriteLine("FETCH response contains some invalid data.");
		/// 			}
		/// 			Console.WriteLine("============================================================");
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		imp.Connect("mail.company.com")
		///
		/// 		imp.Login("jdoe", "secret")
		///
		/// 		' Select Inbox folder.
		/// 		imp.SelectFolder("Inbox")
		///
		/// 		' Download body structure (header + 1000 bytes of the body), message preview,
		/// 		' and the date assigned to the message by the server (usually, it's the date
		/// 		' when the message was received by the server).
		/// 		Dim envs As EnvelopeCollection = imp.DownloadEnvelopes(Imap.AllMessages, False, _
		/// 			EnvelopeParts.BodyStructure Or EnvelopeParts.MessagePreview Or EnvelopeParts.InternalDate, 1000)
		///
		/// 		For Each env As Envelope In envs
		/// 			Console.WriteLine("Message #" &amp; env.MessageNumber &amp; " info:")
		/// 			If env.IsValid Then
		/// 				' Tell MailBee to create plain-text version of HTML message
		/// 				' if plain-text version is not available in the message.
		/// 				' It's important to set this before the message gets parsed
		/// 				' (which occurs automatically when any element of the message
		/// 				' is accessed though MailMessage object properties or methods).
		/// 				' If you change HtmlToPlainMode after the message has already been parsed,
		/// 				' call MailMessage.Parser.Apply to re-parse the message with new settings.
		/// 				env.MessagePreview.Parser.HtmlToPlainMode = HtmlToPlainAutoConvert.IfNoPlain
		///
		/// 				Console.WriteLine("From: " &amp; env.MessagePreview.From.ToString())
		/// 				Console.WriteLine("To: " &amp; env.MessagePreview.To.ToString())
		/// 				Console.WriteLine("Subject: " &amp; env.MessagePreview.Subject)
		/// 				Console.WriteLine("Composed at: " &amp; env.MessagePreview.Date)
		///
		/// 				' We use DateReceived from INTERNALDATE item of FETCH response.
		/// 				' We could have also used env.MessagePreview.DateReceived instead
		/// 				' (it's obtained from "Received:" headers of the message).
		/// 				' However, env.MessagePreview.DateReceived is DateTime.MinValue
		/// 				' when the message does not contain "Received:" headers.
		/// 				' INTERNALDATE, on other hand, is always available in IMAP4.
		/// 				' MailMessage.DateReceived still makes sense because INTERNALDATE
		/// 				' is not available in POP3, and examining "Received:" headers is
		/// 				' the only way of getting this info when using POP3 protocol.
		/// 				Console.WriteLine("Received at: " &amp; env.DateReceived)
		///
		/// 				If env.MessagePreview.Priority &gt;= MailPriority.High Then
		/// 					Console.WriteLine("The message is high priority")
		/// 				End If
		///
		/// 				' Determine if the message has attachments.
		/// 				Dim hasAttachments As Boolean = False
		/// 				Dim parts As ImapBodyStructureCollection = env.BodyStructure.GetAllParts()
		/// 				For Each part As ImapBodyStructure In parts
		/// 					' Detect if this part is attachment.
		/// 					If (Not part.Disposition Is Nothing AndAlso part.Disposition.ToLower() = "attachment") OrElse _
		/// 						(Not part.Filename Is Nothing AndAlso part.Filename &lt;&gt; String.Empty) OrElse _
		/// 						(Not part.ContentType Is Nothing AndAlso part.ContentType.ToLower() = "message/rfc822") Then
		///
		/// 						hasAttachments = True
		/// 						Exit For
		/// 					End If
		/// 				Next
		/// 				If hasAttachments Then
		/// 					Console.WriteLine("The message has attachments.")
		/// 				End If
		///
		/// 				' Display first 250 characters of the text body. Note that we requested
		/// 				' 1000 bytes but now display only 250 characters. We request more than
		/// 				' we display because of:
		/// 				' - body section of MIME message may start with a block of additional
		/// 				' information which is not a part of text body. Usually, the length
		/// 				' of this block is 100-300 bytes.
		/// 				' - non-ASCII characters may occupy more than one byte.
		/// 				' In some cases, reading 1000 bytes may still be not enough to reach the
		/// 				' text body (for instance, if the message contains attachment which preceeds
		/// 				' the text body in the message source). In such rare cases, the body preview
		/// 				' will not be available (or, the developer may request more than 1000 bytes
		/// 				' of the body and thus increase network traffic). 
		/// 				Dim bodyPreview As String = env.MessagePreview.BodyPlainText
		/// 				If bodyPreview.Length &gt; 250 Then
		/// 					bodyPreview = bodyPreview.Substring(0, 250)
		/// 				End If
		/// 				Console.WriteLine()
		/// 				Console.WriteLine(bodyPreview)
		/// 			Else
		/// 				Console.WriteLine("FETCH response contains some invalid data.")
		/// 			End If
		///
		/// 			Console.WriteLine("============================================================")
		/// 		Next
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DAF RID: 3503 RVA: 0x0003417B File Offset: 0x0003317B
		public EnvelopeCollection DownloadEnvelopes(string messageIndexSet, bool indexIsUid, EnvelopeParts parts, int bodyPreviewSize)
		{
			return this.DownloadEnvelopes(messageIndexSet, indexIsUid, parts, bodyPreviewSize, null, null);
		}

		/// <summary>
		/// Fetches message envelopes from the server.
		/// <seealso cref="T:MailBee.ImapMail.Envelope" />
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <returns><see cref="T:MailBee.ImapMail.EnvelopeCollection" /> object if message envelopes were downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>Ordinal message numbers and UIDs are one-based (minimum value is 1, not 0). However, the returned <see cref="T:MailBee.ImapMail.EnvelopeCollection" /> is zero-based.
		/// The developer can use <see cref="P:MailBee.ImapMail.Envelope.MessageNumber" /> or <see cref="P:MailBee.ImapMail.Envelope.Uid" /> properties to obtain ordinal message numbers and UIDs of the downloaded
		/// envelopes.</para>
		/// <para>
		/// To specify multiple message numbers or UIDs in <paramref name="messageIndexSet" />, delimit them with comma (,) or use ranges (such as "5:10" which means "download messages in the range
		/// from message #5 to the message #10"). Wildcard character (*), can be used to specify range which spans till the last message in the folder. In particular, "1:*" means "download all messages in the folder".
		/// "1:*" is also declared as <see cref="F:MailBee.ImapMail.Imap.AllMessages" /> constant.
		/// </para>
		/// <para>Examples of valid message sequences: "1", "1:*", "1,2", "1:2", "5:10,12:45,99,101,105,141:*".</para>
		/// <note>A message sequence string may NOT contain whitespaces. The following is INCORRECT: "1, 2, 5". The correct one is: "1,2,5".</note>
		/// <para>When using a range of UIDs (<paramref name="indexIsUid" /> is <b>true</b>), it's important to understand the number of returned messages
		/// may be LESS than the length of the range (or even zero). This is because UIDs are not continuous. For instance, if the folder contains messages
		/// with UIDs 4, 5, 6, 10, and 22, the "1,2,8:20" sequence of UIDs corresponds to a single message with UID=10.</para>
		/// <para>
		/// <para>This method fetches the following items from the IMAP server: UID, FLAGS, INTERNALDATE, RFC822SIZE, ENVELOPE. To get additional information about messages
		/// (for instance, a body structure, non-standard header fields, attachments, a message header section, etc), the developer should use other overloads of this method.</para>
		/// </para>
		/// <note>Due to complexity of IMAP4 responses, some servers may return badly formed FETCH responses under certain circumstances.
		/// If MailBee detects this, it raises <see cref="E:MailBee.ImapMail.Imap.ErrorOccurred" /> event and sets <see cref="P:MailBee.ImapMail.Envelope.IsValid" /> to <b>false</b>.
		/// Since this is done on per-envelope basis, some <see cref="T:MailBee.ImapMail.Envelope" /> objects in the returned collection may have
		/// <see cref="P:MailBee.ImapMail.Envelope.IsValid" /> set to <b>false</b> while others - to <b>true</b>. Anyway, the component does not throw exception
		/// when it encounters invalid envelope. This allows the application to skip invalid response and successfully receive subsequent messages.</note>
		/// </remarks>
		/// <example>
		/// For each message in the Inbox, this sample downloads and displays the envelope information: From, Reply-To, To, CC, Subject, the date
		/// when the message was originally composed, and the date when the message was received by the server.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		imp.Connect("imap.server.com");
		///
		/// 		imp.Login("jdoe@server.com", "secret");
		///
		/// 		// Select Inbox folder.
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Download envelopes for last 10 messages in the inbox. If there are
		/// 		// less than 10 messages, we'll get envelopes for all of them. In this
		/// 		// sample, we define higher boundary of the range as imp.MessageCount
		/// 		// but we could also use "*" character for that.
		/// 		int start = imp.MessageCount - 9;
		/// 		if (start &lt; 1)
		/// 		{
		/// 			start = 1;
		/// 		}
		/// 		EnvelopeCollection envs = imp.DownloadEnvelopes(
		/// 			start.ToString() + ":" + imp.MessageCount.ToString(), false);
		///
		/// 		foreach (Envelope env in envs)
		/// 		{
		/// 			Console.WriteLine("Message #" + env.MessageNumber + " info:");
		/// 			if (env.IsValid)
		/// 			{
		/// 				Console.WriteLine("From: " + env.From.ToString());
		/// 				Console.WriteLine("Reply-To: " + env.ReplyTo.ToString());
		/// 				Console.WriteLine("To: " + env.To.ToString());
		/// 				Console.WriteLine("CC: " + env.Cc.ToString());
		/// 				Console.WriteLine("Subject: " + env.Subject);
		///
		/// 				// Check if the message does not have Date: header set. 
		/// 				if (env.Date == DateTime.MinValue)
		/// 				{
		/// 					Console.WriteLine("Composed at: " + env.Date);
		/// 				}
		/// 				else
		/// 				{
		/// 					Console.WriteLine("Composed at: N/A");
		/// 				}
		///
		/// 				Console.WriteLine("Received at: " + env.DateReceived);
		/// 			}
		/// 			else
		/// 			{
		/// 				Console.WriteLine("FETCH response contains some invalid data.");
		/// 			}
		/// 			Console.WriteLine("==============================================");
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		imp.Connect("imap.server.com")
		///
		/// 		imp.Login("jdoe@server.com", "secret")
		///
		/// 		' Select Inbox folder.
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Download envelopes for last 10 messages in the inbox. If there are
		/// 		' less than 10 messages, we'll get envelopes for all of them. In this
		/// 		' sample, we define higher boundary of the range as imp.MessageCount
		/// 		' but we could also use "*" character for that.
		/// 		Dim start As Integer = imp.MessageCount - 9
		/// 		If start &lt; 1 Then
		/// 			start = 1
		/// 		End If
		///
		/// 		Dim envs As EnvelopeCollection = imp.DownloadEnvelopes(start.ToString() &amp; _
		/// 			":" &amp; imp.MessageCount.ToString(), False)
		///
		/// 		For Each env As Envelope In envs
		/// 			Console.WriteLine("Message #" &amp; env.MessageNumber &amp; " info:")
		/// 			If env.IsValid Then
		/// 				Console.WriteLine("From: " &amp; env.From.ToString())
		/// 				Console.WriteLine("Reply-To: " &amp; env.ReplyTo.ToString())
		/// 				Console.WriteLine("To: " &amp; env.To.ToString())
		/// 				Console.WriteLine("CC: " &amp; env.Cc.ToString())
		/// 				Console.WriteLine("Subject: " &amp; env.Subject)
		///
		/// 				' Check if the message does not have Date: header set. 
		/// 				If env.Date = DateTime.MinValue Then
		/// 					Console.WriteLine("Composed at: " &amp; env.Date)
		/// 				Else
		/// 					Console.WriteLine("Composed at: N/A")
		/// 				End If
		///
		/// 				Console.WriteLine("Received at: " &amp; env.DateReceived)
		/// 			Else
		/// 				Console.WriteLine("FETCH response contains some invalid data.")
		/// 			End If
		/// 			Console.WriteLine("==============================================")
		/// 		Next
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End module
		/// </code>
		/// </example>
		// Token: 0x06000DB0 RID: 3504 RVA: 0x0003418A File Offset: 0x0003318A
		public EnvelopeCollection DownloadEnvelopes(string messageIndexSet, bool indexIsUid)
		{
			return this.DownloadEnvelopes(messageIndexSet, indexIsUid, EnvelopeParts.MailBeeEnvelope, 0);
		}

		/// <summary>
		/// Begins an asynchronous request for downloading the specified message elements
		/// (envelopes, flags, body structures, entire messages or message headers, etc) from the currently selected folder.
		/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadEntireMessages(System.String,System.Boolean)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadMessageHeaders(System.String,System.Boolean)" />
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="parts">Specifies which message elements or attributes to download.</param>
		/// <param name="bodyPreviewSize">If <paramref name="parts" /> includes <see cref="F:MailBee.ImapMail.EnvelopeParts.MessagePreview" /> flag, specifies
		/// the length of the message body section (in bytes) to be downloaded in addition to the message header section; if 0, only the message header
		/// is downloaded; if -1 or -2, the entire message is downloaded. -1 is the only option which also sets Seen flag marking the message as read.</param>
		/// <param name="extraHeaders">The array of names of message headers to be downloaded, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if additional headers are not needed.</param>
		/// <param name="extraItems">The array of additional FETCH request items to download, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if additional FETCH items are not needed.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous downloading of envelopes or other message elements.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />.</remarks>
		/// <example>This WinForms sample demonstrates asynchronous downloading of all new messages in the Inbox folder. The messages are downloaded completely
		/// (with attachments, text parts, etc) and saved into "C:\Temp" folder. The message flags are downloaded as well.
		/// For each message, the sample prints saved file name and flags into Output window (it's visible when the application
		/// is being run in debug mode).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // Put the code below inside your class.
		///
		/// // The actual code.
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	Imap imp = new Imap();
		///
		/// 	// We do not subscribe to any events in this sample, so we do not
		/// 	// need to care about them. However, if you decide to subscribe to
		/// 	// an event and your application will block message loop thread
		/// 	// using imp.Wait() method, you should uncomment the next line
		/// 	// to tell MailBee not to use message loop thread for raising events
		/// 	// and use imp.Wait() method instead of ar.AsyncWaitHandle.WaitOne(). 
		/// 	// imp.RaiseEventsViaMessageLoop = false;
		///
		/// 	// Connect to the server, login and select inbox.
		/// 	imp.Connect("imap4.server.com");
		/// 	imp.Login("jdoe", "secret");
		/// 	imp.SelectFolder("Inbox");
		///
		/// 	// Obtain UIDs of new messages (messages which are recent and unseen).
		/// 	UidCollection uids = (UidCollection)imp.Search(true, "NEW", null);
		///
		/// 	EnvelopeCollection envs = null;
		///
		/// 	if (uids.Count &gt; 0)
		/// 	{
		/// 		// Asynchronously download entire messages and their flags.
		/// 		IAsyncResult ar = imp.BeginDownloadEnvelopes(uids.ToString(), true,
		/// 			EnvelopeParts.MessagePreview | EnvelopeParts.Flags, -1,
		/// 			null, null, null, null);
		///
		/// 		// Wait until the asynchronous download completes. Note: this call
		/// 		// blocks UI. Thus, if you subscribe to any events, you'll got a
		/// 		// deadlock (because events will be raised only after message loop thread
		/// 		// gets un-blocked again, while WaitOne() method which blocked the message
		/// 		// loop will wait until all events get raised). The solution is to set
		/// 		// imp.RaiseEventsViaMessageLoop to false and use imp.Wait() method
		/// 		// instead of ar.AsyncWaitHandle.WaitOne() method.
		/// 		ar.AsyncWaitHandle.WaitOne();
		///
		/// 		// Get downloaded envelopes (messages + flags).
		/// 		envs = imp.EndDownloadEnvelopes();
		/// 	}
		///
		/// 	// Demonstrate that we may disconnect before finished with processing
		/// 	// of downloaded envelopes. Although in most samples we disconnect in
		/// 	// the very end of the code, it's more efficient to disconnect once the
		/// 	// connection is no longer needed. For instance, it may take considerable
		/// 	// amount of time to save downloaded messages in the folder (see below).
		/// 	// During this time, the connection with the server will just waste system
		/// 	// resources since the connection is not actually required any longer.
		/// 	// The same optimization can be applied to all other MailBee components.
		/// 	imp.Disconnect();
		///
		/// 	if (envs != null)
		/// 	{
		/// 		// Save all downloaded messages into "C:\Temp" folder.
		/// 		// Each filename is generated as message's UID + ".eml".
		/// 		foreach (Envelope env in envs)
		/// 		{
		/// 			string filename = env.Uid + ".eml";
		/// 			env.MessagePreview.SaveMessage(@"C:\Temp\" + filename);
		///
		/// 			// To see this report in VS.NET environment, run the sample
		/// 			// in debug mode and monitor the contents of Output window.
		/// 			System.Diagnostics.Debug.WriteLine("Message #" + env.MessageNumber +
		/// 				" having (" + env.Flags.ToString() + ") flags set was saved as " +
		/// 				filename);
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' Put the code below inside your class.
		///
		/// ' The actual code.
		/// Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	Dim imp As New Imap
		///
		/// 	' We do not subscribe to any events in this sample, so we do not
		/// 	' need to care about them. However, if you decide to subscribe to
		/// 	' an event and your application will block message loop thread
		/// 	' using imp.Wait() method, you should uncomment the next line
		/// 	' to tell MailBee not to use message loop thread for raising events
		/// 	' and use imp.Wait() method instead of ar.AsyncWaitHandle.WaitOne(). 
		/// 	' imp.RaiseEventsViaMessageLoop = false
		///
		/// 	' Connect to the server, login and select inbox.
		/// 	imp.Connect("imap4.server.com")
		/// 	imp.Login("jdoe", "secret")
		/// 	imp.SelectFolder("Inbox")
		///
		/// 	' Obtain UIDs of new messages (messages which are recent and unseen).
		/// 	Dim uids As UidCollection = CType(imp.Search(True, "NEW", Nothing), UidCollection)
		///
		/// 	Dim envs As EnvelopeCollection = Nothing
		///
		/// 	If uids.Count &gt; 0 Then
		/// 		' Asynchronously download entire messages and their flags.
		/// 		Dim ar As IAsyncResult = imp.BeginDownloadEnvelopes(uids.ToString(), True, _
		/// 			EnvelopeParts.MessagePreview Or EnvelopeParts.Flags, -1, _
		/// 			Nothing, Nothing, Nothing, Nothing)
		///
		/// 		' Wait until the asynchronous download completes. Note: this call
		/// 		' blocks UI. Thus, if you subscribe to any events, you'll got a
		/// 		' deadlock (because events will be raised only after message loop thread
		/// 		' gets un-blocked again, while WaitOne() method which blocked the message
		/// 		' loop will wait until all events get raised). The solution is to set
		/// 		' imp.RaiseEventsViaMessageLoop to false and use imp.Wait() method
		/// 		' instead of ar.AsyncWaitHandle.WaitOne() method.
		/// 		ar.AsyncWaitHandle.WaitOne()
		///
		/// 		' Get downloaded envelopes (messages + flags).
		/// 		envs = imp.EndDownloadEnvelopes()
		/// 	End If
		///
		/// 	' Demonstrate that we may disconnect before finished with processing
		/// 	' of downloaded envelopes. Although in most samples we disconnect in
		/// 	' the very end of the code, it's more efficient to disconnect once the
		/// 	' connection is no longer needed. For instance, it may take considerable
		/// 	' amount of time to save downloaded messages in the folder (see below).
		/// 	' During this time, the connection with the server will just waste system
		/// 	' resources since the connection is not actually required any longer.
		/// 	' The same optimization can be applied to all other MailBee components.
		/// 	imp.Disconnect()
		///
		/// 	If Not envs Is Nothing Then
		/// 		' Save all downloaded messages into "C:\Temp" folder.
		/// 		' Each filename is generated as message's UID + ".eml".
		/// 		For Each env As Envelope In envs
		/// 			Dim filename As String = env.Uid &amp; ".eml"
		/// 			env.MessagePreview.SaveMessage("C:\Temp\" &amp; filename)
		///
		/// 			' To see this report in VS.NET environment, run the sample
		/// 			' in debug mode and monitor the contents of Output window.
		/// 			System.Diagnostics.Debug.WriteLine("Message #" &amp; env.MessageNumber &amp; _
		/// 				" having (" &amp; env.Flags.ToString() &amp; ") flags set was saved as " &amp; filename)
		/// 		Next
		/// 	End If
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06000DB1 RID: 3505 RVA: 0x00034198 File Offset: 0x00033198
		[Obsolete("This method is obsolete in .NET 4.5+. Use DownloadEnvelopesAsync instead.")]
		public IAsyncResult BeginDownloadEnvelopes(string messageIndexSet, bool indexIsUid, EnvelopeParts parts, int bodyPreviewSize, string[] extraHeaders, string[] extraItems, AsyncCallback callback, object state)
		{
			return this.v.a(messageIndexSet, indexIsUid, parts, bodyPreviewSize, extraHeaders, extraItems, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous download envelopes request.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginDownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[],System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns>On success, a <see cref="T:MailBee.ImapMail.EnvelopeCollection" /> object representing
		/// the downloaded envelopes; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000DB2 RID: 3506 RVA: 0x000341BD File Offset: 0x000331BD
		public EnvelopeCollection EndDownloadEnvelopes()
		{
			return this.v.s();
		}

		/// <summary>
		/// Begins an asynchronous request for downloading the specified sets of message items (for each message, its own set of items can be requested) from the currently selected folder.
		/// </summary>
		/// <param name="messageIndices">The array of UIDs or message numbers of the messages to be fetched.</param>
		/// <param name="indicesAreUids">If <b>true</b>, <paramref name="messageIndices" /> holds UIDs; otherwise, ordinal message numbers.</param>
		/// <param name="parts">For every message to be fetched, denotes its <see cref="T:MailBee.ImapMail.EnvelopeParts" /> to be requested. If a null reference (<b>Nothing</b> in Visual Basic), MailBee will use <see cref="F:MailBee.ImapMail.EnvelopeParts.Uid" /> for all messages.</param>
		/// <param name="bodyPreviewSizes">For every message to be fetched, denotes how many bytes of the raw body part to download in addition to the raw header part. If a null reference, MailBee will use 0 for all messages.</param>
		/// <param name="extraHeaders">For every message to be fetched, denotes its extra MIME headers to be requested. If a null reference MailBee will not request any additional headers for any messages.</param>
		/// <param name="extraItems">For every message to be fetched, denotes its extra items to be requested. If a null reference MailBee will not request any additional items for any messages.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous downloading of envelopes or other message elements.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopesEx(System.Int64[],System.Boolean,MailBee.ImapMail.EnvelopeParts[],System.Int32[],System.String[][],System.String[][])" />. It's also a pipelined version of
		/// <see cref="M:MailBee.ImapMail.Imap.BeginDownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[],System.AsyncCallback,System.Object)" /> method. It allows the developer to request different FETCH items for different messages in a single command (batch).</remarks>
		/// <example>
		/// <para>This sample is very close to 2nd sample in <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopesEx(System.Int64[],System.Boolean,MailBee.ImapMail.EnvelopeParts[],System.Int32[],System.String[][],System.String[][])" /> topic (that sample gets HTML and plain-text bodies of all messages in the inbox).
		/// This sample gets only first 300 bytes of each plain-text and HTML body (i.e. preview).</para>
		/// <para>This text body preview is not related to <paramref name="bodyPreviewSizes" />.
		/// <paramref name="bodyPreviewSizes" /> specifies how much raw body to download. This raw body may contain lots of technical data like MIME boundaries and MIME part
		/// headers. Thus, you won't get much of useful information with <paramref name="bodyPreviewSizes" /> unless all your e-mails are simple and their raw body part is
		/// the same as their text part. In contrast, the example below accurately extracts exactly HTML and text body preview.</para>
		/// <code lang="C#">
		/// using System;
		/// using System.Collections;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Enable logging for troubleshooting (for instance, you can see
		/// 		// if you send and receive correct FETCH requests and responses.
		/// 		imp.Log.Filename = @"C:\Temp\log.txt";
		/// 		imp.Log.Enabled = true;
		/// 		imp.Log.Clear();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com");
		/// 		imp.Login("user", "password");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Download body structure for all e-mails in the inbox.
		/// 		// We'll use BeginDownloadEnvelopesEx later.
		/// 		imp.BeginDownloadEnvelopes(Imap.AllMessages, true,
		/// 			EnvelopeParts.BodyStructure, 0, null, null, null, null);
		/// 		EnvelopeCollection envs = imp.EndDownloadEnvelopes();
		///
		/// 		// The array of lists of FETCH keys to request from the server.
		/// 		string[][] fetchRequestKeyListArray = new string[envs.Count][];
		///
		/// 		// The array of lists of FETCH keys to expect from the server in return
		/// 		// to requests of items listed in each element of fetchRequestKeyListArray.
		/// 		string[][] fetchResponseKeyListArray = new string[envs.Count][];
		///
		/// 		// UIDs of the messages for which we received the body structure.
		/// 		long[] uids = new long[envs.Count];
		///
		/// 		for (int i = 0; i &lt; envs.Count; i++)
		/// 		{
		/// 			Envelope env = envs[i];
		///
		/// 			ArrayList fetchRequestKeyList = new ArrayList();
		/// 			ArrayList fetchResponseKeyList = new ArrayList();
		///
		/// 			// Get body structures of all MIME parts as flat list.
		/// 			ImapBodyStructureCollection parts = env.BodyStructure.GetAllParts();
		/// 			foreach (ImapBodyStructure part in parts)
		/// 			{
		/// 				string contentType = part.ContentType.ToLower();
		/// 				string disposition = (part.Disposition == null ? string.Empty : part.Disposition.ToLower());
		/// 				if (disposition != "attachment" &amp;&amp;
		/// 					(contentType == "text/plain" || contentType == "text/html"))
		/// 				{
		/// 					if (parts.Count &gt; 1)
		/// 					{
		/// 						// For each text body part, we request its MIME part header and the first 300 bytes
		/// 						// of the body. Also note using .MIME instead of .HEADER
		/// 						// because some mail servers don't support .HEADER syntax.
		/// 						fetchRequestKeyList.Add("BODY.PEEK[" + part.PartID + ".MIME]");
		/// 						fetchRequestKeyList.Add("BODY.PEEK[" + part.PartID + "]&lt;0.300&gt;");
		///
		/// 						// For BODY.PEEK[...] request the server will return BODY[...] response.
		/// 						fetchResponseKeyList.Add("BODY[" + part.PartID + ".MIME]");
		/// 						fetchResponseKeyList.Add("BODY[" + part.PartID + "]&lt;0&gt;");
		/// 					}
		/// 					else
		/// 					{
		/// 						fetchRequestKeyList.Add("BODY.PEEK[HEADER]");
		/// 						fetchRequestKeyList.Add("BODY.PEEK[TEXT]&lt;0.300&gt;");
		///
		/// 						// For BODY.PEEK[...] request the server will return BODY[...] response.
		/// 						fetchResponseKeyList.Add("BODY[HEADER]");
		/// 						fetchResponseKeyList.Add("BODY[TEXT]&lt;0&gt;");
		/// 					}
		/// 				}
		/// 			}
		///
		/// 			// Second time, we'll get message by its UID. This will avoid the situation
		/// 			// when new message arrives between two queries (and thus it could be possible
		/// 			// to download wrong message second time).
		/// 			uids[i] = env.Uid;
		///
		/// 			// Save the generated items for FETCH request and FETCH response.
		/// 			fetchRequestKeyListArray[i] = (string[])fetchRequestKeyList.ToArray(typeof(string));
		/// 			fetchResponseKeyListArray[i] = (string[])fetchResponseKeyList.ToArray(typeof(string));
		/// 		}
		///
		/// 		if (envs.Count &gt; 0)
		/// 		{
		/// 			// Download previews of text parts.
		/// 			imp.BeginDownloadEnvelopesEx(uids, true, null, null, null, fetchRequestKeyListArray, null, null);
		/// 			envs = imp.EndDownloadEnvelopesEx();
		///
		/// 			foreach (Envelope env in envs)
		/// 			{
		/// 				// We need this to find FETCH request and response keys
		/// 				// which correspond to the envelope being examined.
		/// 				int index = Array.IndexOf(uids, env.Uid);
		///
		/// 				if (index &lt; 0)
		/// 				{
		/// 					// For some odd reason, we got envelope we haven't requested.
		/// 					// Hope this will never happen. Anyway, skip such envelope.
		/// 					continue;
		/// 				}
		///
		/// 				string[] fetchRequestKeys = fetchRequestKeyListArray[index];
		/// 				string[] fetchResponseKeys = fetchResponseKeyListArray[index];
		///
		/// 				for (int i = 0; i &lt; fetchRequestKeys.Length; i += 2)
		/// 				{
		/// 					// Get MIME part header data.
		/// 					byte[] mimePartHeader = (byte[])env.GetEnvelopeItem(
		/// 						fetchResponseKeys[i], true);
		///
		/// 					// Get MIME part body data.
		/// 					byte[] mimePartBody = (byte[])env.GetEnvelopeItem(
		/// 						fetchResponseKeys[i + 1], true);
		///
		/// 					// Build MIME part data from header data and body data.
		/// 					byte[] mimePartData = new byte[mimePartHeader.Length + mimePartBody.Length];
		/// 					Buffer.BlockCopy(mimePartHeader, 0, mimePartData, 0, mimePartHeader.Length);
		/// 					Buffer.BlockCopy(mimePartBody, 0, mimePartData,
		/// 						mimePartHeader.Length, mimePartBody.Length);
		/// 					mimePartHeader = null;
		/// 					mimePartBody = null;
		///
		/// 					// Build TextBodyPart object from the MIME part data.
		/// 					MimePart part = MimePart.Parse(mimePartData);
		/// 					TextBodyPart textPart = new TextBodyPart(part);
		///
		/// 					// Print content-type and text content of the message.
		/// 					Console.WriteLine("For message with UID=" + env.Uid);
		/// 					Console.WriteLine("Content-Type=" + part.ContentType);
		/// 					Console.WriteLine("The text follows...");
		/// 					Console.WriteLine(textPart.Text);
		/// 					Console.WriteLine("---------------------------------");
		/// 					Console.WriteLine();
		/// 				}
		/// 			}
		/// 		}
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Collections
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim imp As Imap = New Imap
		///
		/// 		' Enable logging for troubleshooting (for instance, you can see
		/// 		' if you send and receive correct FETCH requests and responses.
		/// 		imp.Log.Filename = "C:\Temp\log.txt"
		/// 		imp.Log.Enabled = True
		/// 		imp.Log.Clear()
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com")
		/// 		imp.Login("user", "password")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Download body structure for all e-mails in the inbox.
		/// 		' We'll use BeginDownloadEnvelopesEx later.
		/// 		imp.BeginDownloadEnvelopes(Imap.AllMessages, True, EnvelopeParts.BodyStructure, 0, _
		/// 		 Nothing, Nothing, Nothing, Nothing)
		/// 		Dim envs As EnvelopeCollection = imp.EndDownloadEnvelopes()
		///
		/// 		' The array of lists of FETCH keys to request from the server.
		/// 		Dim fetchRequestKeyListArray()() As String = New String(envs.Count)() {}
		///
		/// 		' The array of lists of FETCH keys to expect from the server in return
		/// 		' to requests of items listed in each element of fetchRequestKeyListArray.
		/// 		Dim fetchResponseKeyListArray()() As String = New String(envs.Count)() {}
		///
		/// 		' UIDs of the messages for which we received the body structure.
		/// 		Dim uids() As Long = New Long(envs.Count) {}
		///
		/// 		Dim i As Integer
		/// 		For i = 0 To envs.Count - 1
		/// 			Dim env As Envelope = envs(i)
		///
		/// 			Dim fetchRequestKeyList As ArrayList = New ArrayList
		/// 			Dim fetchResponseKeyList As ArrayList = New ArrayList
		///
		/// 			' Get body structures of all MIME parts as flat list.
		/// 			Dim parts As ImapBodyStructureCollection = env.BodyStructure.GetAllParts()
		/// 			Dim part As ImapBodyStructure
		/// 			For Each part In parts
		/// 				Dim contentType As String = part.ContentType.ToLower()
		/// 				Dim disposition As String = String.Empty
		/// 				If Not part.Disposition Is Nothing Then disposition = part.Disposition.ToLower()
		/// 				If disposition &lt;&gt; "attachment" AndAlso (contentType = "text/plain" Or contentType = "text/html") Then
		/// 					If parts.Count &gt; 1 Then
		/// 						' For each text body part, we request its MIME part header and the first 300 bytes
		/// 						' of the body. Also note using .MIME instead of .HEADER
		/// 						' because some mail servers don't support .HEADER syntax.
		/// 						fetchRequestKeyList.Add("BODY.PEEK[" + part.PartID + ".MIME]")
		/// 						fetchRequestKeyList.Add("BODY.PEEK[" + part.PartID + "]&lt;0.300&gt;")
		///
		/// 						' For BODY.PEEK[...] request the server will return BODY[...] response.
		/// 						fetchResponseKeyList.Add("BODY[" + part.PartID + ".MIME]")
		/// 						fetchResponseKeyList.Add("BODY[" + part.PartID + "]&lt;0&gt;")
		/// 					Else
		/// 						fetchRequestKeyList.Add("BODY.PEEK[HEADER]")
		/// 						fetchRequestKeyList.Add("BODY.PEEK[TEXT]&lt;0.300&gt;")
		///
		/// 						' For BODY.PEEK[...] request the server will return BODY[...] response.
		/// 						fetchResponseKeyList.Add("BODY[HEADER]")
		/// 						fetchResponseKeyList.Add("BODY[TEXT]&lt;0&gt;")
		/// 					End If
		/// 				End If
		/// 			Next
		///
		/// 			' Second time, we'll get message by its UID. This will avoid the situation
		/// 			' when new message arrives between two queries (and thus it could be possible
		/// 			' to download wrong message second time).
		/// 			uids(i) = env.Uid
		///
		/// 			' Save the generated items for FETCH request and FETCH response.
		/// 			fetchRequestKeyListArray(i) = CType(fetchRequestKeyList.ToArray(GetType(String)), String())
		/// 			fetchResponseKeyListArray(i) = CType(fetchResponseKeyList.ToArray(GetType(String)), String())
		/// 		Next
		///
		/// 		If envs.Count &gt; 0 Then
		/// 			' Download previews of text parts.
		/// 			imp.BeginDownloadEnvelopesEx(uids, True, Nothing, Nothing, Nothing, fetchRequestKeyListArray, _
		/// 			 Nothing, Nothing)
		/// 			envs = imp.EndDownloadEnvelopesEx()
		///
		/// 			Dim env As Envelope
		/// 			For Each env In envs
		/// 				' We need this to find FETCH request and response keys
		/// 				' which correspond to the envelope being examined.
		/// 				Dim index As Integer = Array.IndexOf(uids, env.Uid)
		///
		/// 				If index &lt; 0 Then
		/// 					' For some odd reason, we got envelope we haven't requested.
		/// 					' Hope this will never happen. Anyway, skip such envelope.
		/// 					' In VB 2005 and higher you can use Continue statement instead of Goto.
		/// 					GoTo ContinueHere
		/// 				End If
		///
		/// 				Dim fetchRequestKeys() As String = fetchRequestKeyListArray(index)
		/// 				Dim fetchResponseKeys() As String = fetchResponseKeyListArray(index)
		///
		/// 				Dim j As Integer
		/// 				For j = 0 To fetchRequestKeys.Length - 1 Step 2
		/// 					' Get MIME part header data.
		/// 					Dim mimePartHeader, mimePartBody As Byte()
		/// 					mimePartHeader = env.GetEnvelopeItem(CType(fetchResponseKeys(j), String), True)
		///
		/// 					' Get MIME part body data.
		/// 					mimePartBody = env.GetEnvelopeItem(CType(fetchResponseKeys(j + 1), String), True)
		///
		/// 					' Build MIME part data from header data and body data.
		/// 					Dim mimePartData As Byte()
		/// 					ReDim mimePartData(mimePartHeader.Length + mimePartBody.Length)
		/// 					Buffer.BlockCopy(mimePartHeader, 0, mimePartData, 0, mimePartHeader.Length)
		/// 					Buffer.BlockCopy(mimePartBody, 0, mimePartData, mimePartHeader.Length, mimePartBody.Length)
		/// 					mimePartHeader = Nothing
		/// 					mimePartBody = Nothing
		///
		/// 					' Build TextBodyPart object from the MIME part data.
		/// 					Dim part As MimePart = MimePart.Parse(mimePartData)
		/// 					Dim textPart As TextBodyPart = New TextBodyPart(part)
		///
		/// 					' Print content-type and text content of the message.
		/// 					Console.WriteLine("For message with UID=" &amp; env.Uid)
		/// 					Console.WriteLine("Content-Type=" &amp; part.ContentType)
		/// 					Console.WriteLine("The text follows...")
		/// 					Console.WriteLine(textPart.Text)
		/// 					Console.WriteLine("---------------------------------")
		/// 					Console.WriteLine()
		/// 				Next
		/// ContinueHere:
		/// 			Next
		/// 		End If
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000DB3 RID: 3507 RVA: 0x000341CC File Offset: 0x000331CC
		[Obsolete("This method is obsolete in .NET 4.5+. Use DownloadEnvelopesExAsync instead.")]
		public IAsyncResult BeginDownloadEnvelopesEx(long[] messageIndices, bool indicesAreUids, EnvelopeParts[] parts, int[] bodyPreviewSizes, string[][] extraHeaders, string[][] extraItems, AsyncCallback callback, object state)
		{
			return this.v.a(messageIndices, indicesAreUids, parts, bodyPreviewSizes, extraHeaders, extraItems, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request of pipelined downloading envelopes.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginDownloadEnvelopesEx(System.Int64[],System.Boolean,MailBee.ImapMail.EnvelopeParts[],System.Int32[],System.String[][],System.String[][],System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns>On success, a <see cref="T:MailBee.ImapMail.EnvelopeCollection" /> object representing
		/// the downloaded envelopes; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000DB4 RID: 3508 RVA: 0x000341F1 File Offset: 0x000331F1
		public EnvelopeCollection EndDownloadEnvelopesEx()
		{
			return this.v.u();
		}

		/// <summary>
		/// Completely downloads the specified message from the server.
		/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadEntireMessages(System.String,System.Boolean)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />
		/// </summary>
		/// <param name="messageIndex">The ordinal position or UID of the message in the currently selected folder
		/// (for ordinal message numbers, can be negative, i.e. -1 denotes the last e-mail in the folder).</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndex" /> is treated as UID; otherwise, as ordinal message number.</param>
		/// <returns>On success, a <see cref="T:MailBee.Mime.MailMessage" /> object containing the entire message, including
		/// the message header, all the body parts and attachments;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>If more than one message is downloaded, it's recommended to use <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessages(System.String,System.Boolean)" />
		/// method when possible, since it is capable of downloading multiple messages in a batch.</para>
		/// <para>To make messages SEEN upon downloading, change <see cref="P:MailBee.ImapMail.Imap.SetSeenForEntireMessages" /> property value to <b>true</b> before calling this method.</para>
		/// <para>For advanced purposes, use <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />. With IMAP envelopes, you can get extra flags, and more.</para>
		/// </remarks>
		/// <example>This sample downloads the first message from an inbox on an IMAP4 server,
		/// saves it as index.htm file, and also saves the embedded pictures and other linked
		/// objects, making it possible to open index.htm file in a browser and have the message
		/// being correctly displayed (including all the graphics, styles, etc).
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("imap.somehost.com");
		/// 		imp.Login("jdoe@somehost.com", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Save message as C:\Temp\index.htm
		/// 		MailMessage msg = imp.DownloadEntireMessage(1, false);
		/// 		msg.Parser.PlainToHtmlMode = PlainToHtmlAutoConvert.IfNoHtml;
		/// 		msg.SaveHtmlAndRelatedFiles(@"C:\Temp\index.htm");
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("imap.somehost.com")
		/// 		imp.Login("jdoe@somehost.com", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Save message as C:\Temp\index.htm
		/// 		Dim msg As MailMessage = imp.DownloadEntireMessage(1, False)
		/// 		msg.Parser.PlainToHtmlMode = PlainToHtmlAutoConvert.IfNoHtml
		/// 		msg.SaveHtmlAndRelatedFiles("C:\Temp\index.htm")
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DB5 RID: 3509 RVA: 0x000341FE File Offset: 0x000331FE
		public MailMessage DownloadEntireMessage(long messageIndex, bool indexIsUid)
		{
			return this.v.a(true, messageIndex, indexIsUid, this.SetSeenForEntireMessages ? (-1) : (-2));
		}

		/// <summary>
		/// Completely downloads the specified messages from the server.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <returns>On success, a <see cref="T:MailBee.Mime.MailMessageCollection" /> containing the downloaded messages;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To learn how to specify a valid message sequence (<paramref name="messageIndexSet" /> value), see <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean)" /> topic.</para>
		/// <para>This method will download all the messages in a single network operation,
		/// which greatly increases performance and reduces network traffic.</para>
		/// <para>To make messages SEEN upon downloading, change <see cref="P:MailBee.ImapMail.Imap.SetSeenForEntireMessages" /> property value to <b>true</b> before calling this method.</para>
		/// <note>To track downloading messages, <see cref="E:MailBee.ImapMail.Imap.EnvelopeDownloaded" /> event should be used.
		/// There is no <b>MessageDownloaded</b> event since mail messages are actually downloaded within envelopes.
		/// Once an envelope is downloaded, the mail message data is extracted from it.
		/// Generally speaking, <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessages(System.String,System.Boolean)" /> is a kind of overload of <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method.
		/// </note>
		/// <para>For advanced purposes, use <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />. With IMAP envelopes, you can get extra flags, and more.</para>
		/// </remarks>
		/// <example>This console sample completely downloads the last 10 messages from the inbox, and displays the number
		/// of attachments for each downloaded message. <see cref="E:MailBee.ImapMail.Imap.EnvelopeDownloaded" /> event is used
		/// to track the download progress.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// EnvelopeDownloaded event handler.
		/// 	private static void OnEnvelopeDownloaded(object sender,
		/// 		ImapEnvelopeDownloadedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Message #" + e.MessageNumber + " downloaded");
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.domain.com");
		/// 		imp.Login("jdoe", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Subscribe to the EnvelopeDownloaded event.
		/// 		imp.EnvelopeDownloaded +=
		/// 			new ImapEnvelopeDownloadedEventHandler(OnEnvelopeDownloaded);
		///
		/// 		// Download the last 10 messages. Note: this sample does not check
		/// 		// if there are less than 10 messages in the inbox. See sample code
		/// 		// in DownloadEnvelopes(string, bool) overload for more information.
		/// 		MailMessageCollection msgs = imp.DownloadEntireMessages(
		/// 			(imp.MessageCount - 9).ToString() + ":*", false);
		///
		/// 		// Display some information about downloaded messages.
		/// 		foreach (MailMessage msg in msgs)
		/// 		{
		/// 			Console.WriteLine("Message #" + msg.IndexOnServer +
		/// 				" contains " + msg.Attachments.Count + " attachment(s)");
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	' EnvelopeDownloaded event handler.
		/// 	Private Sub OnEnvelopeDownloaded(ByVal sender As Object, _
		/// 		ByVal e As ImapEnvelopeDownloadedEventArgs)
		///
		/// 		Console.WriteLine("Message #" &amp; e.MessageNumber &amp; " downloaded")
		/// 	End Sub
		///
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.domain.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Subscribe to the EnvelopeDownloaded event.
		/// 		AddHandler imp.EnvelopeDownloaded, AddressOf OnEnvelopeDownloaded
		///
		/// 		' Download the last 10 messages. Note: this sample does not check
		/// 		' if there are less than 10 messages in the inbox. See sample code
		/// 		' in DownloadEnvelopes(string, bool) overload for more information.
		/// 		Dim msgs As MailMessageCollection = _
		/// 			imp.DownloadEntireMessages((imp.MessageCount - 9).ToString() &amp; ":*", False)
		///
		/// 		' Display some information about downloaded messages.
		/// 		For Each msg As MailMessage In msgs
		/// 			Console.WriteLine("Message #" &amp; msg.IndexOnServer &amp; " contains " &amp; _
		/// 				 msg.Attachments.Count &amp; " attachment(s)")
		/// 		Next
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DB6 RID: 3510 RVA: 0x0003421B File Offset: 0x0003321B
		public MailMessageCollection DownloadEntireMessages(string messageIndexSet, bool indexIsUid)
		{
			return this.v.a(true, messageIndexSet, indexIsUid, this.SetSeenForEntireMessages ? (-1) : (-2));
		}

		/// <summary>
		/// Downloads the header of each message in the specified set from the server.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <returns>On success, a <see cref="T:MailBee.Mime.MailMessageCollection" /> containing the downloaded messages;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To learn how to specify a valid message sequence (<paramref name="messageIndexSet" /> value), see <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean)" /> topic.</para>
		/// <para>This method will download all the message headers in a single network operation,
		/// which greatly increases performance and reduces network traffic. However, if the application needs message headers
		/// just to get common information about messages (From, To, Date, Subject, Size, etc), it's more
		/// efficient to use <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean)" /> method. Typically, IMAP4 ENVELOPE structure
		/// and related information is 200-400 bytes in size, while message header sections are usually larger 500 bytes.
		/// ENVELOPE structure, however, does not contain header fields which describe priority/importance of
		/// the message, attachments presence, etc. On other hand, the application may avoid downloading message header section and
		/// still obtain all the necessary information by requesting envelopes, body structures, and the required headers using
		/// <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method.</para>
		/// <note>To track downloading headers, <see cref="E:MailBee.ImapMail.Imap.EnvelopeDownloaded" /> event should be used.
		/// There is no <b>MessageDownloaded</b> event since mail messages are actually downloaded within envelopes.
		/// Once an envelope is downloaded, the mail message data is extracted from it.
		/// Generally speaking, <see cref="M:MailBee.ImapMail.Imap.DownloadMessageHeaders(System.String,System.Boolean)" /> is a kind of overload of <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method.
		/// </note>
		/// </remarks>
		/// <example>This console sample downloads message header sections of the last 5 messages in the inbox, and displays them.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.domain.com");
		/// 		imp.Login("jdoe@domain.com", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Download the last 5 message headers. Note: we do not check if
		/// 		// there are less than 5 messages in the inbox. See sample code
		/// 		// in DownloadEnvelopes(string, bool) overload for more details.
		/// 		MailMessageCollection msgs = imp.DownloadMessageHeaders(
		/// 			(imp.MessageCount - 4).ToString() + ":*", false);
		///
		/// 		// Display header sections of the downloaded message headers.
		/// 		foreach (MailMessage msg in msgs)
		/// 		{
		/// 			Console.WriteLine("Header section of message #" + msg.IndexOnServer);
		/// 			Console.WriteLine();
		/// 			Console.WriteLine(msg.RawHeader);
		/// 			Console.WriteLine("===============================================");
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.domain.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Download the last 5 message headers. Note: we do not check if
		/// 		' there are less than 5 messages in the inbox. See sample code
		/// 		' in DownloadEnvelopes(string, bool) overload for more details.
		/// 		Dim msgs As MailMessageCollection = _
		/// 			imp.DownloadMessageHeaders((imp.MessageCount - 4).ToString() &amp; ":*", False)
		///
		/// 		' Display header sections of the downloaded message headers.
		/// 		For Each msg As MailMessage In msgs
		/// 			Console.WriteLine("Header section of message #" &amp; msg.IndexOnServer)
		/// 			Console.WriteLine()
		/// 			Console.WriteLine(msg.RawHeader)
		/// 			Console.WriteLine("===============================================")
		/// 		Next
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DB7 RID: 3511 RVA: 0x00034238 File Offset: 0x00033238
		public MailMessageCollection DownloadMessageHeaders(string messageIndexSet, bool indexIsUid)
		{
			return this.v.a(true, messageIndexSet, indexIsUid, 0);
		}

		/// <summary>
		/// Downloads the size of each message in the currently selected folder and returns the total size
		/// occupied by all messages in this folder.
		/// </summary>
		/// <returns>On success, return the total size occupied by all messages in this folder; otherwise, -1.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// If the application needs to calculate the total size of all messages in all folders of the mail account,
		/// it should use QUOTA extension (<see cref="M:MailBee.ImapMail.Imap.GetAccountQuota" /> method) and fall back to
		/// multiple <see cref="M:MailBee.ImapMail.Imap.GetFolderSize" /> calls only if QUOTA is not supported. However, iterating through
		/// all the folders and downloading messages' sizes may take considerable amount of time. Also, it's not possible
		/// to determine sizes of non-selectable folders and sizes of folders themselves (without their contained messages)
		/// using non-QUOTA approach. Thus, the storage size obtained from <see cref="M:MailBee.ImapMail.Imap.GetAccountQuota" /> is usually larger (by 1% or so)
		/// than the size determined via a series of <see cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" /> and <see cref="M:MailBee.ImapMail.Imap.GetFolderSize" /> calls.
		/// <note><see cref="M:MailBee.ImapMail.Imap.GetFolderSize" /> method considers only messages belonging to the folder itself. If the folder contains any sub-folders,
		/// the sizes of messages in these subfolders will not be included into the returned value.</note>
		/// </remarks>
		/// <example>This sample attempts to gets the size of the currently used account storage using QUOTA extension.
		/// If QUOTA is not supported by the server, the sample selects all selectable folders in the account one by another,
		/// and calls <see cref="M:MailBee.ImapMail.Imap.GetFolderSize" /> for each folder.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("mail.company.com");
		/// 		imp.Login("jdoe@company.com", "secret");
		///
		/// 		long accountStorageUsedSize = -1;
		///
		/// 		if (imp.GetExtension("QUOTA") != null)
		/// 		{
		/// 			// This may still return -1 if the QUOTA is supported
		/// 			// in general but storage quota in bytes is not.
		/// 			accountStorageUsedSize = imp.GetAccountQuota().CurrentStorageSize;
		/// 		}
		///
		/// 		if (accountStorageUsedSize &lt; 0)
		/// 		{
		/// 			// Fall back to a series of SelectFolder/GetFolderSize calls.
		/// 			accountStorageUsedSize = 0;
		/// 			FolderCollection folders = imp.DownloadFolders();
		///
		/// 			foreach (Folder fold in folders)
		/// 			{
		/// 				// For each selectable folder, select it and
		/// 				// determine the total size of all messages.
		/// 				if ((fold.Flags &amp; FolderFlags.Noselect) == 0)
		/// 				{
		/// 					imp.SelectFolder(fold.Name);
		/// 					accountStorageUsedSize += imp.GetFolderSize();
		/// 				}
		/// 			}
		/// 		}
		///
		/// 		Console.WriteLine("Currently used account storage size is " +
		/// 			accountStorageUsedSize + " bytes");
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("mail.domain.com")
		/// 		imp.Login("jdoe", "secret")
		///
		/// 		Dim accountStorageUsedSize As Long = -1
		///
		/// 		If Not imp.GetExtension("QUOTA") Is Nothing Then
		/// 			' This may still return -1 if the QUOTA is supported
		/// 			' in general but storage quota in bytes is not.
		/// 			accountStorageUsedSize = imp.GetAccountQuota().CurrentStorageSize
		/// 		End If
		///
		/// 		If accountStorageUsedSize &lt; 0 Then
		/// 			' Fall back to a series of SelectFolder/GetFolderSize calls.
		/// 			accountStorageUsedSize = 0
		/// 			Dim folders As FolderCollection = imp.DownloadFolders()
		///
		/// 			For Each fold As Folder In folders
		/// 				' For each selectable folder, select it and
		/// 				' determine the total size of all messages.
		/// 				If (fold.Flags And FolderFlags.Noselect) = 0 Then
		/// 					imp.SelectFolder(fold.Name)
		/// 					accountStorageUsedSize += imp.GetFolderSize()
		/// 				End If
		/// 			Next
		/// 		End If
		///
		/// 		Console.WriteLine("Currently used account storage size is " &amp; _
		/// 			accountStorageUsedSize &amp; " bytes")
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DB8 RID: 3512 RVA: 0x00034249 File Offset: 0x00033249
		public long GetFolderSize()
		{
			return this.v.e(true);
		}

		/// <summary>
		/// Downloads the list of IMAP4 namespaces available for the currently logged mail user.
		/// </summary>
		/// <returns><see cref="T:MailBee.ImapMail.ImapNamespaceCollectionSet" /> object if the namespaces information was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeProtocolExtensionNotSupportedException">NAMESPACE not supported by the server and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>IMAP4 namespaces (if supported by your mail server) define prefixes you need to prepend folder names with when accessing
		/// folders of certain type (like Shared or Other Users' folders). Personal folders usually
		/// have no prefix but this can be different sometimes (usually, when more than one group of personal folders
		/// is available). Anyway, MailBee returns prefixes for all types of namespaces.</para>
		/// <para>Typical prefixes most commonly used by mail servers are: "" (empty string) for Personal, "~" for Other Users',
		/// "~public/" or "#" for Shared folders. This way, when you use no prefix (empty string), you automatically use Personal folders.</para>
		/// <para>Of course, the server returns namespace information which is only relevant to the given mail user. For instance,
		/// if the currently logged mail user does not have permission to access any Other Users' or Shared folders,
		/// the server won't return any information for these types of namespaces, and the corresponding properties of
		/// the returned <see cref="T:MailBee.ImapMail.ImapNamespaceCollectionSet" /> object will be a null reference. This is not an error.</para>
		/// <note>It's not necessarily required to issue <see cref="M:MailBee.ImapMail.Imap.GetNamespaces" /> command prior to selecting or other use of
		/// namespaces in folder names. If you already know the namespace without <see cref="M:MailBee.ImapMail.Imap.GetNamespaces" /> call, you can immediately use
		/// that namespace in folder names.</note>
		/// <para>To make sure the server does support namespaces, it's recommended to check this with <see cref="M:MailBee.ImapMail.Imap.GetExtension(System.String)" /> method
		/// passing NAMESPACE as a value, prior to calling <see cref="M:MailBee.ImapMail.Imap.GetNamespaces" />. If NAMESPACE is not supported, 
		/// this means only Personal folders are available, and the prefix is an empty string. Keep in mind that
		/// <see cref="M:MailBee.ImapMail.Imap.GetExtension(System.String)" /> method doesn't make any extra requests to the IMAP server, therefore using
		/// it to check if the server supports any extension is always safe and won't degrade performance at all.</para>
		/// <para>Also, note that even if the server lists certain namespace in the returned value, it does not yet mean
		/// you can actually select folders in that namespace because there may be none (empty namespace without any folders which belong to it).
		/// On other hand, the currently logged user may have access rights to select certain folder of another account but
		/// the server may not indicate this in the returned namespace results. This is all up to the server to decide.
		/// See the sample code below on how to find out which public folders are actually available to the currently logged mail user.</para>
		/// </remarks>
		/// <example>
		/// This sample downloads the list of all namespaces available for the given IMAP account. Then, it checks if that list of namespaces
		/// includes any Public (also known as Shared) namespaces. If yes, it uses this namespace name to download the list of all folders
		/// in that Public namespace (if there is more than one Public namespace, the last in the Public list is being used). Then, the sample
		/// picks the first folder in the downloaded Public folders list, selects this folder and reports the number of messages in it.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// When deal with selecting folders obtained from the results of DownloadFolders,
		/// 		// it's better to use this mode. This works around an ambiguity problem when
		/// 		// IMAP folder name contains international characters which are not UTF-7M encoded.
		/// 		// This is not specific to namespaces, it's just a better way to work with folder names.
		/// 		imp.Utf7EncodeFolderNames = false;
		///
		/// 		// Log file can be useful for debugging.
		/// 		imp.Log.Filename = @"C:\Temp\log.txt";
		/// 		imp.Log.Enabled = true;
		/// 		imp.Log.Clear();
		///
		/// 		imp.Connect("mail.server.com", 143);
		/// 		imp.Login("user", "password");
		///
		/// 		// IMAP namespace prefix. Empty value usually denotes Personal namespace which
		/// 		// is always available (when you specify no prefix, you in fact specify empty
		/// 		// prefix and thus select Personal namespace).
		/// 		string prefix = string.Empty;
		///
		/// 		if (imp.GetExtension("NAMESPACE") == null)
		/// 		{
		/// 			Console.WriteLine("Unlucky you. This server does not support NAMESPACE extension.");
		/// 		}
		/// 		else
		/// 		{
		/// 			// Get the last namespace in the list of available Public (Shared) namespaces.
		/// 			// Usually, there is only one or none at all.
		/// 			ImapNamespaceCollectionSet namespaceSet = imp.GetNamespaces();
		/// 			if (namespaceSet.Shared != null)
		/// 			{
		/// 				foreach (ImapNamespace ns in namespaceSet.Shared)
		/// 				{
		/// 					if (ns != null)
		/// 					{
		/// 						prefix = ns.Prefix;
		/// 					}
		/// 				}
		/// 			}
		///
		/// 			if (prefix == string.Empty)
		/// 			{
		/// 				Console.WriteLine("Namespace for public folders not set, will use a personal folder");
		/// 			}
		///
		/// 			// This syntax lists all the folders in the given namespace.
		/// 			FolderCollection folders = imp.DownloadFolders(false, null, prefix + "%");
		///
		/// 			if (folders.Count &gt; 0)
		/// 			{
		/// 				// Select the first folder from the retured list of public folders.
		/// 				// We do not need to prepend names with the prefix here because the server
		/// 				// always returns folder names with the prefix already contained in them.
		/// 				// Also note using RawName (not Name) when selecting a folder (this works
		/// 				// around issues with international folder names which are not UTF-7M encoded).
		/// 				imp.SelectFolder(folders[0].RawName);
		/// 				Console.WriteLine(imp.MessageCount.ToString() + " message(s) in " + folders[0].Name + " folder");
		/// 			}
		/// 			else
		/// 			{
		/// 				Console.WriteLine("No folders found in the public namespace");
		/// 			}
		/// 		}
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim imp As Imap = New Imap
		///
		/// 		' When deal with selecting folders obtained from the results of DownloadFolders,
		/// 		' it's better to use this mode. This works around an ambiguity problem when
		/// 		' IMAP folder name contains international characters which are not UTF-7M encoded.
		/// 		' This is not specific to namespaces, it's just a better way to work with folder names.
		/// 		imp.Utf7EncodeFolderNames = False
		///
		/// 		' Log file can be useful for debugging.
		/// 		imp.Log.Filename = "C:\Temp\log.txt"
		/// 		imp.Log.Enabled = True
		/// 		imp.Log.Clear()
		///
		/// 		imp.Connect("mail.server.com", 143)
		/// 		imp.Login("user", "password")
		///
		/// 		' IMAP namespace prefix. Empty value usually denotes Personal namespace which
		/// 		' is always available (when you specify no prefix, you in fact specify empty
		/// 		' prefix and thus select Personal namespace).
		/// 		Dim prefix As String = String.Empty
		///
		/// 		If imp.GetExtension("NAMESPACE") Is Nothing Then
		/// 			Console.WriteLine("Unlucky you. This server does not support NAMESPACE extension.")
		/// 		Else
		/// 			' Get the last namespace in the list of available Public (Shared) namespaces.
		/// 			' Usually, there is only one or none at all.
		/// 			Dim namespaceSet As ImapNamespaceCollectionSet = imp.GetNamespaces()
		/// 			If Not namespaceSet.Shared Is Nothing Then
		/// 				Dim ns As ImapNamespace
		/// 				For Each ns In namespaceSet.Shared
		/// 					If Not ns Is Nothing Then
		/// 						prefix = ns.Prefix
		/// 					End If
		/// 				Next
		/// 			End If
		///
		/// 			If prefix = String.Empty Then
		/// 				Console.WriteLine("Namespace for public folders not set, will use a personal folder")
		/// 			End If
		///
		/// 			' This syntax lists all the folders in the given namespace.
		/// 			Dim folders As FolderCollection = imp.DownloadFolders(False, Nothing, prefix + "%")
		///
		/// 			If folders.Count &gt; 0 Then
		/// 				' Select the first folder from the retured list of public folders.
		/// 				' We do not need to prepend names with the prefix here because the server
		/// 				' always returns folder names with the prefix already contained in them.
		/// 				' Also note using RawName (not Name) when selecting a folder (this works
		/// 				' around issues with international folder names which are not UTF-7M encoded).
		/// 				imp.SelectFolder(folders(0).RawName)
		/// 				Console.WriteLine(imp.MessageCount.ToString() + " message(s) in " + folders(0).Name + " folder")
		/// 			Else
		/// 				Console.WriteLine("No folders found in the public namespace")
		/// 			End If
		/// 		End If
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000DB9 RID: 3513 RVA: 0x00034257 File Offset: 0x00033257
		public ImapNamespaceCollectionSet GetNamespaces()
		{
			return this.v.i(true);
		}

		/// <summary>
		/// Uploads a mail message to the specified folder, assigns the specified date and flags to this message,
		/// and retrieves UID assigned to the uploaded message by the server.
		/// <seealso cref="T:MailBee.ImapMail.UidPlusResult" />
		/// </summary>
		/// <param name="msg">A reference to the <see cref="T:MailBee.Mime.MailMessage" /> object representing the message to be uploaded.</param>
		/// <param name="folderName">The full name of the folder to upload the message to.</param>
		/// <param name="flags">The string containing the message flags (in IMAP4 format) to be assigned to the message, or a null reference (<b>Nothing</b> in Visual Basic) to
		/// set default flags at the discretion of the server.</param>
		/// <param name="dateTimeString">The string containing datetime (in IMAP4 format) to be assigned to the INTERNALDATE attribute of the message
		/// (the date of receiving the message by the server), or a null reference to let the server assign its current datetime value.</param>
		/// <param name="batchMode">If <b>true</b> and LITERAL+ extension is supported by the server, the message will be
		/// uploaded in a single network operation; otherwise, in two operations.</param>
		/// <param name="result">A reference to the <see cref="T:MailBee.ImapMail.UidPlusResult" /> object to be filled with the outcome
		/// of the upload operation reported by UIDPLUS enabled server (the outcome includes the UID assigned to the uploaded message and the UIDVALIDITY of the folder the message was uploaded to),
		/// or a null reference if the application does not need this information.</param>
		/// <returns><b>true</b> if the message was uploaded successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method implements APPEND command of the IMAP4 protocol.</para>
		/// <para>To upload a file, the developer can first load it into <see cref="T:MailBee.Mime.MailMessage" /> object using <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" />
		/// method, and then call <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> passing a reference to this <see cref="T:MailBee.Mime.MailMessage" /> object. There is no extra overhead
		/// on parsing the message since <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" /> just reads a file into memory. The <see cref="T:MailBee.Mime.MailMessage" /> won't parse the contained message unless the application
		/// starts accessing its properties or methods (so-called "lazy" model).</para>
		/// <para>To upload a mail message just sent using <see cref="T:MailBee.SmtpMail.Smtp" /> component, the developer call <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method passing
		/// a reference to the <see cref="P:MailBee.SmtpMail.Smtp.Message" /> property.</para>
		/// <para>To get standard message flags as string in IMAP4 format (e.g. "\Seen \Flagged"), the developer can use <see cref="M:MailBee.ImapMail.MessageFlagSet.SystemFlagsToString(MailBee.ImapMail.SystemMessageFlags)" /> method.</para>
		/// <para>In addition to the flags specified by the application, the server also sets "\Recent" flag. Thus, the uploaded message will always have at least "\Recent" flag set.</para>
		/// <para>To get datetime string in IMAP4 format (e.g. "01-May-2004 05:26:59 -0600"), the developer can use <see cref="M:MailBee.ImapMail.ImapUtils.GetImapDateTimeString" /> method.</para>
		/// <para><paramref name="batchMode" /> value is ignored if the server does not support LITERAL+ extension. However, even if LITERAL+ is supported, the developer may still decide
		/// not to use batch mode if there is a risk that the server will reject the message due to its size. If this happens, the client will waste bandwidth transferring
		/// the entire message. If the client wouldn't have used the LITERAL+, this could have been avoided, because the server would have rejected the initial small request
		/// containing the length of the data to be uploaded, and thus second large request containing the actual message data would have never been sent. In general, however,
		/// if the application is not going to upload very large messages frequently, it's more effective to keep batch mode on. Other overloads of <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method
		/// always upload messages in batch mode if LITERAL+ is supported.</para>
		/// <para>When <paramref name="result" /> is specified and the server supports and correctly implements UIDPLUS extension, <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method will
		/// set the supplied <see cref="T:MailBee.ImapMail.UidPlusResult" /> object properties as below:
		/// <list type="table">
		/// <listheader><term>Property</term><term>Value</term></listheader>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.IsValid" /></description><description><b>true</b></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.IsSupported" /></description><description><b>true</b></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.SrcUids" /></description><description><b>null</b></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.SrcUidString" /></description><description><b>null</b></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.DestUids" /></description><description>The <see cref="T:MailBee.ImapMail.UidCollection" /> object containing a single value of the UID assigned to the uploaded message.</description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.DestUidString" /></description><description>The string containing the UID assigned to the uploaded message.</description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.DestUidValidity" /></description><description>The UIDVALIDITY of the folder the message was uploaded to.</description></item>
		/// </list>
		/// </para>
		/// <para>If UIDPLUS capability is not supported by the server, <see cref="P:MailBee.ImapMail.UidPlusResult.IsSupported" /> will be set to <b>false</b>.
		/// When working with the server which lacks UIDPLUS support, the application can obtain UID
		/// of the uploaded message from <see cref="P:MailBee.ImapMail.FolderStatus.UidNext" /> value of <see cref="T:MailBee.ImapMail.FolderStatus" /> object
		/// returned by <see cref="M:MailBee.ImapMail.Imap.GetFolderStatus(System.String)" /> method. However, the application must call
		/// <see cref="M:MailBee.ImapMail.Imap.GetFolderStatus(System.String)" /> method BEFORE making upload (see the sample).</para>
		/// <para>The developer can also try to avoid calling <see cref="M:MailBee.ImapMail.Imap.GetFolderStatus(System.String)" />
		/// method if the UIDNEXT value is already available in <see cref="P:MailBee.ImapMail.Imap.UidNext" /> property (the destination folder must be selected in this case,
		/// and some other restrictions apply, see remarks in <see cref="P:MailBee.ImapMail.Imap.UidNext" /> topic for more information).</para>
		/// <para>Some servers claim they support UIDPLUS but in fact there is no UIDPLUS data in the response (of the data has incorrect format). <see cref="P:MailBee.ImapMail.UidPlusResult.IsSupported" /> will still be <b>true</b>
		/// but <see cref="P:MailBee.ImapMail.UidPlusResult.IsValid" /> will be <b>false</b> in this case.</para>
		/// </remarks>
		/// <example>This sample loads the mail message from a file, and then uploads it to the Inbox folder on the server specifying "12-Apr-2006 19:30:00 +0100"
		/// as date of receiving the message by the server (INTERNALDATE), and setting "\Seen" and "\Flagged" flags (the server will also set "\Recent" flag). Finally,
		/// the UID value assigned to the message is displayed in the console. If UIDPLUS extension is supported,
		/// it's used. Otherwise, the application obtains the UID value downloading the status of Inbox folder prior to making upload.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("mail.server.com");
		/// 		imp.Login("jdoe", "secret");
		///
		/// 		// Load the message from C:\Temp\message.eml file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Temp\message.eml");
		///
		/// 		// Prepare the object that will receive upload results.
		/// 		UidPlusResult res = new UidPlusResult();
		///
		/// 		long uid = 0;
		///
		/// 		if (imp.GetExtension("UIDPLUS") == null)
		/// 		{
		/// 			FolderStatus status = imp.GetFolderStatus("Inbox");
		/// 			uid = status.UidNext;
		/// 		}
		///
		/// 		// Upload the message and fill res with upload results.
		/// 		imp.UploadMessage(msg, "Inbox",
		/// 			MessageFlagSet.SystemFlagsToString(
		/// 			SystemMessageFlags.Seen | SystemMessageFlags.Flagged),
		/// 			"12-Apr-2006 19:30:00 +0100", true, res);
		///
		/// 		if (res.IsSupported)
		/// 		{
		/// 			Console.WriteLine("UID of the uploaded message is " +
		/// 				res.DestUidString + ", UIDPLUS supported.");
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("UID of the uploaded message is " +
		/// 				uid.ToString() + ", UIDPLUS not supported.");
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.domain.com")
		/// 		imp.Login("jdoe", "secret")
		///
		/// 		' Load the message from C:\Temp\message.eml file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Temp\message.eml")
		///
		/// 		' Prepare the object that will receive upload results.
		/// 		Dim res As New UidPlusResult
		///
		/// 		Dim uid As Long = 0
		///
		/// 		If Not imp.GetExtension("UIDPLUS") Is Nothing Then
		/// 			Dim status As FolderStatus = imp.GetFolderStatus("Inbox")
		/// 			uid = status.UidNext
		/// 		End If
		///
		/// 		' Upload the message and fill res with upload results.
		/// 		imp.UploadMessage(msg, "Inbox", _
		/// 			MessageFlagSet.SystemFlagsToString( _
		/// 			SystemMessageFlags.Seen Or SystemMessageFlags.Flagged), _
		/// 			"12-Apr-2006 19:30:00 +0100", True, res)
		///
		/// 		If res.IsSupported Then
		/// 			Console.WriteLine("UID of the uploaded message is " &amp; _
		/// 			 res.DestUidString &amp; ", UIDPLUS supported.")
		/// 		Else
		/// 			Console.WriteLine("UID of the uploaded message is " &amp; _
		/// 			 uid.ToString() &amp; ", UIDPLUS not supported.")
		/// 		End If
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DBA RID: 3514 RVA: 0x00034265 File Offset: 0x00033265
		public bool UploadMessage(MailMessage msg, string folderName, string flags, string dateTimeString, bool batchMode, UidPlusResult result)
		{
			return this.v.a(true, msg, folderName, flags, dateTimeString, batchMode, result);
		}

		/// <summary>
		/// Uploads a mail message to the specified folder and assigns the specified date and flags to this message.
		/// </summary>
		/// <param name="msg">A reference to the <see cref="T:MailBee.Mime.MailMessage" /> object representing the message to be uploaded.</param>
		/// <param name="folderName">The full name of the folder to upload the message to.</param>
		/// <param name="flags">The string containing the message flags (in IMAP4 format) to be assigned to the message, or a null reference (<b>Nothing</b> in Visual Basic) to
		/// set default flags at the discretion of the server.</param>
		/// <param name="dateTimeString">The string containing datetime (in IMAP4 format) to be assigned to the INTERNALDATE attribute of the message
		/// (the date of receiving the message by the server), or a null reference to let the server assign its current datetime value.</param>
		/// <returns><b>true</b> if the message was uploaded successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method implements APPEND command of the IMAP4 protocol.</para>
		/// <para>To upload a file, the developer can first load it into <see cref="T:MailBee.Mime.MailMessage" /> object using <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" />
		/// method, and then call <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> passing a reference to this <see cref="T:MailBee.Mime.MailMessage" /> object. There is no extra overhead
		/// on parsing the message since <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" /> just reads a file into memory. The <see cref="T:MailBee.Mime.MailMessage" /> won't parse the contained message unless the application
		/// starts accessing its properties or methods (so-called "lazy" model).</para>
		/// <para>To upload a mail message just sent using <see cref="T:MailBee.SmtpMail.Smtp" /> component, the developer call <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method passing
		/// a reference to the <see cref="P:MailBee.SmtpMail.Smtp.Message" /> property.</para>
		/// <para>To obtain the UID value assigned to the uploaded message, the developer should either examine <see cref="P:MailBee.ImapMail.UidPlusResult.DestUidString" /> property
		/// of <see cref="T:MailBee.ImapMail.UidPlusResult" /> object passed in <i>res</i> parameter of <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method (the server must support UIDPLUS capability),
		/// or obtain <see cref="P:MailBee.ImapMail.FolderStatus.UidNext" /> value calling <see cref="M:MailBee.ImapMail.Imap.GetFolderStatus(System.String)" /> method before making upload (this approach is compatible with all servers).</para>
		/// <para>To get standard message flags as string in IMAP4 format (e.g. "\Seen \Flagged"), the developer can use <see cref="M:MailBee.ImapMail.MessageFlagSet.SystemFlagsToString(MailBee.ImapMail.SystemMessageFlags)" /> method.</para>
		/// <para>In addition to the flags specified by the application, the server also sets "\Recent" flag. Thus, the uploaded message will always have at least "\Recent" flag set.</para>
		/// <para>To get datetime string in IMAP4 format (e.g. "01-May-2004 05:26:59 -0600"), the developer can use <see cref="M:MailBee.ImapMail.ImapUtils.GetImapDateTimeString" /> method.</para>
		/// </remarks>
		/// <example>
		/// <para>This sample creates a new mail message and saves it into "Draft" folder (creating the folder if necessary)
		/// using the current datetime/timezone of the mail server.
		/// "\Draft" and non-standard "$Personal" flag are set (and the server will implicitly add "\Recent" flag).
		/// </para>
		/// <para>
		/// However, it may be forbidden by the server to set non-standard flags for messages.
		/// For this purpose, we check if <see cref="P:MailBee.ImapMail.Imap.PermanentFlags" /> includes <see cref="F:MailBee.ImapMail.SystemMessageFlags.CanCreate" /> flag.
		/// If not, we set "\Draft" flag only.
		/// <note>In this sample, we do not check if "$Personal" flag is already available. Real-world applications
		/// should first check if the specified non-standard flag is already available in <see cref="P:MailBee.ImapMail.Imap.PermanentFlags" /> and try
		/// to add new flag only if it's not already available.</note>
		/// </para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("mail.company.com");
		/// 		imp.Login("jdoe@company.com", "secret");
		///
		/// 		// Create a new message. Assume we need to save a draft of the message.
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		// Try to select Draft folder and create it if needed.
		/// 		// We do not need to select the folder for uploading but
		/// 		// we need to check if it's permitted to use non-system flags
		/// 		// (such as "$Personal") in this folder.
		/// 		try
		/// 		{
		/// 			imp.ExamineFolder("Draft");
		/// 		}
		/// 		catch (MailBeeImapNegativeResponseException e)
		/// 		{
		/// 			if (e.CompletionResult == "NO")
		/// 			{
		/// 				imp.CreateFolder("Draft");
		/// 				imp.ExamineFolder("Draft");
		/// 			}
		/// 			else
		/// 			{
		/// 				throw;
		/// 			}
		/// 		}
		///
		/// 		string flags = MessageFlagSet.SystemFlagsToString(SystemMessageFlags.Draft);
		///
		/// 		// Add "$Personal" flag if it's allowed for this folder.
		/// 		if ((imp.PermanentFlags.SystemFlags &amp; SystemMessageFlags.CanCreate) &gt; 0)
		/// 		{
		/// 			flags += " $Personal";
		/// 		}
		///
		/// 		// May close the folder since it's not needed any longer. This will not
		/// 		// expunge any deleted messages (which usually occurs on Close() call)
		/// 		// since we used ExamineFolder to select the folder. Unlike SelectFolder,
		/// 		// ExamineFolder selects folder in read-only mode.
		/// 		imp.Close();
		///
		/// 		// Upload the message and assign the current datetime and timezone
		/// 		// of the server as the date of receiving the message by the server
		/// 		// (INTERNALDATE in IMAP4 terms).
		/// 		imp.UploadMessage(msg, "Draft", flags, null);
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("mail.domain.com")
		/// 		imp.Login("jdoe", "secret")
		///
		/// 		' Create a new message. Assume we need to save a draft of the message.
		/// 		Dim msg As New MailMessage
		///
		/// 		' Try to select Draft folder and create it if needed.
		/// 		' We do not need to select the folder for uploading but
		/// 		' we need to check if it's permitted to use non-system flags
		/// 		' (such as "$Personal") in this folder.
		/// 		Try
		/// 			imp.ExamineFolder("Draft")
		/// 		Catch e As MailBeeImapNegativeResponseException
		/// 			If e.CompletionResult = "NO" Then
		/// 				imp.CreateFolder("Draft")
		/// 				imp.ExamineFolder("Draft")
		/// 			Else
		/// 				Throw
		/// 			End If
		/// 		End Try
		///
		/// 		Dim flags As String = MessageFlagSet.SystemFlagsToString(SystemMessageFlags.Draft)
		///
		/// 		' Add "$Personal" flag if it's allowed for this folder.
		/// 		If (imp.PermanentFlags.SystemFlags And SystemMessageFlags.CanCreate) &gt; 0 Then
		/// 			flags &amp;= " $Personal"
		/// 		End If
		///
		/// 		' May close the folder since it's not needed any longer. This will not
		/// 		' expunge any deleted messages (which usually occurs on Close() call)
		/// 		' since we used ExamineFolder to select the folder. Unlike SelectFolder,
		/// 		' ExamineFolder selects folder in read-only mode.
		/// 		imp.Close()
		///
		/// 		' Upload the message and assign the current datetime and timezone
		/// 		' of the server as the date of receiving the message by the server
		/// 		' (INTERNALDATE in IMAP4 terms).
		/// 		imp.UploadMessage(msg, "Draft", flags, CType(Nothing, String))
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DBB RID: 3515 RVA: 0x0003427C File Offset: 0x0003327C
		public bool UploadMessage(MailMessage msg, string folderName, string flags, string dateTimeString)
		{
			return this.UploadMessage(msg, folderName, flags, dateTimeString, true, null);
		}

		/// <summary>
		/// Uploads a mail message to the specified folder and assigns the specified date and flags to this message.
		/// </summary>
		/// <param name="msg">A reference to the <see cref="T:MailBee.Mime.MailMessage" /> object representing the message to be uploaded.</param>
		/// <param name="folderName">The full name of the folder to upload the message to.</param>
		/// <param name="flags">The string containing the message flags (in IMAP4 format) to be assigned to the message, or a null reference (<b>Nothing</b> in Visual Basic) to
		/// set default flags at the discretion of the server.</param>
		/// <param name="dt">The datetime to be assigned to the INTERNALDATE attribute of the message
		/// (the date of receiving the message by the server). If <see cref="F:System.DateTime.MinValue" />, the server will assign this date itself.</param>
		/// <returns><b>true</b> if the message was uploaded successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method implements APPEND command of the IMAP4 protocol.</para>
		/// <para>To upload a file, the developer can first load it into <see cref="T:MailBee.Mime.MailMessage" /> object using <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" />
		/// method, and then call <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> passing a reference to this <see cref="T:MailBee.Mime.MailMessage" /> object. There is no extra overhead
		/// on parsing the message since <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" /> just reads a file into memory. The <see cref="T:MailBee.Mime.MailMessage" /> won't parse the contained message unless the application
		/// starts accessing its properties or methods (so-called "lazy" model).</para>
		/// <para>To upload a mail message just sent using <see cref="T:MailBee.SmtpMail.Smtp" /> component, the developer call <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method passing
		/// a reference to the <see cref="P:MailBee.SmtpMail.Smtp.Message" /> property.</para>
		/// <para>To obtain the UID value assigned to the uploaded message, the developer should either examine <see cref="P:MailBee.ImapMail.UidPlusResult.DestUidString" /> property
		/// of <see cref="T:MailBee.ImapMail.UidPlusResult" /> object passed in <i>res</i> parameter of <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method (the server must support UIDPLUS capability),
		/// or obtain <see cref="P:MailBee.ImapMail.FolderStatus.UidNext" /> value calling <see cref="M:MailBee.ImapMail.Imap.GetFolderStatus(System.String)" /> method before making upload (this approach is compatible with all servers).</para>
		/// <para>To get standard message flags as string in IMAP4 format (e.g. "\Seen \Flagged"), the developer can use <see cref="M:MailBee.ImapMail.MessageFlagSet.SystemFlagsToString(MailBee.ImapMail.SystemMessageFlags)" /> method.</para>
		/// <para>In addition to the flags specified by the application, the server also sets "\Recent" flag. Thus, the uploaded message will always have at least "\Recent" flag set.</para>
		/// </remarks>
		/// <example>
		/// This sample creates a new mail message and saves it into "Draft" folder (creating the folder if necessary)
		/// assigning the current datetime/timezone of the local computer and setting
		/// "\Draft" flag. Also, the server will implicitly add "\Recent" flag.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("imap4.company.com");
		/// 		imp.Login("jdoe", "secret");
		///
		/// 		// Create a new message. Assume we need to save a draft of the message.
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		// Create Draft folder if needed.
		/// 		FolderCollection folders = imp.DownloadFolders(false, null, "Draft");
		/// 		if (folders.Count == 0)
		/// 		{
		/// 			imp.CreateFolder("Draft");
		/// 		}
		///
		/// 		// Upload the message and assign the current datetime and timezone
		/// 		// of the client as the date of receiving the message by the server
		/// 		// (INTERNALDATE in IMAP4 terms). 
		/// 		// "\Draft" string is set directly. Alternatively, we could have
		/// 		// used MessageFlagSet.SystemFlagsToString(SystemMessageFlags.Draft);
		/// 		imp.UploadMessage(msg, "Draft", @"\Draft", DateTime.Now);
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("mail.domain.com")
		/// 		imp.Login("jdoe", "secret")
		///
		/// 		' Create a new message. Assume we need to save a draft of the message.
		/// 		Dim msg As New MailMessage
		///
		/// 		' Create Draft folder if needed.
		/// 		Dim folders As FolderCollection = imp.DownloadFolders(False, Nothing, "Draft")
		///
		/// 		If (folders.Count = 0) Then
		/// 			imp.CreateFolder("Draft")
		/// 		End If
		///
		/// 		' Upload the message and assign the current datetime and timezone
		/// 		' of the client as the date of receiving the message by the server
		/// 		' (INTERNALDATE in IMAP4 terms). 
		/// 		' "\Draft" string is set directly. Alternatively, we could have
		/// 		' used MessageFlagSet.SystemFlagsToString(SystemMessageFlags.Draft)
		/// 		imp.UploadMessage(msg, "Draft", "\Draft", DateTime.Now)
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DBC RID: 3516 RVA: 0x0003428B File Offset: 0x0003328B
		public bool UploadMessage(MailMessage msg, string folderName, string flags, DateTime dt)
		{
			return this.UploadMessage(msg, folderName, flags, (dt == DateTime.MinValue) ? null : ImapUtils.GetImapDateTimeString(dt));
		}

		/// <summary>
		/// Uploads a mail message to the specified folder and assigns the specified flags to this message.
		/// <seealso cref="T:MailBee.SmtpMail.Smtp" />
		/// </summary>
		/// <param name="msg">A reference to the <see cref="T:MailBee.Mime.MailMessage" /> object representing the message to be uploaded.</param>
		/// <param name="folderName">The full name of the folder to upload the message to.</param>
		/// <param name="systemFlags">A set of flags to be assigned to the message.</param>
		/// <returns><b>true</b> if the message was uploaded successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method implements APPEND command of the IMAP4 protocol. The uploaded message will have the specified flags assigned + "\Recent" flag which
		/// is always added by the server for uploaded messages. The date of receiving the message by the server (INTERNALDATE in IMAP4 terms) will be
		/// set to the current datetime/timezone of the local computer (not the mail server).</para>
		/// <para>To upload a file, the developer can first load it into <see cref="T:MailBee.Mime.MailMessage" /> object using <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" />
		/// method, and then call <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> passing a reference to this <see cref="T:MailBee.Mime.MailMessage" /> object. There is no extra overhead
		/// on parsing the message since <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" /> just reads a file into memory. The <see cref="T:MailBee.Mime.MailMessage" /> won't parse the contained message unless the application
		/// starts accessing its properties or methods (so-called "lazy" model).</para>
		/// <para>To upload a mail message just sent using <see cref="T:MailBee.SmtpMail.Smtp" /> component, the developer call <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method passing
		/// a reference to the <see cref="P:MailBee.SmtpMail.Smtp.Message" /> property.</para>
		/// <para>To obtain the UID value assigned to the uploaded message, the developer should either examine <see cref="P:MailBee.ImapMail.UidPlusResult.DestUidString" /> property
		/// of <see cref="T:MailBee.ImapMail.UidPlusResult" /> object passed in <i>res</i> parameter of <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method (the server must support UIDPLUS capability),
		/// or obtain <see cref="P:MailBee.ImapMail.FolderStatus.UidNext" /> value calling <see cref="M:MailBee.ImapMail.Imap.GetFolderStatus(System.String)" /> method before making upload (this approach is compatible with all servers).</para>
		/// </remarks>
		/// <example>
		/// <para>This sample sends a mail message using <see cref="T:MailBee.SmtpMail.Smtp" /> component and
		/// then uploads it into "Sent" folder setting "\Seen" and "\Answered" flags. 
		/// </para>
		/// <para>
		/// The sample assumes "Sent" folder had already been created in the past.
		/// To learn how to make sure the folder exists, see
		/// <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.DateTime)" /> or
		/// <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String)" /> samples.
		/// </para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Send the message using Smtp object.
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Send directly (via MX lookup). To send via SMTP server,
		/// 		// comment the next line and uncomment 2nd or 3rd statement below.
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Uncomment to send via SMTP server not using SMTP authentication.
		/// 		// mailer.SmtpServers.Add("smtp.host.com");
		///
		/// 		// Uncomment to send via SMTP server using SMTP authentication.	
		/// 		// mailer.SmtpServers.Add("smtp.host.com", "jdoe", "secret");
		///
		/// 		mailer.From = new EmailAddress("jdoe@host.com", "John Doe");
		/// 		mailer.To.Add("sally@company.com", "Sally Smith");
		/// 		mailer.Subject = "Annual report";
		/// 		mailer.BodyPlainText = "The report contents";
		/// 		mailer.Send();
		///
		/// 		Imap imp = new Imap();
		///
		/// 		imp.Log.Filename = @"C:\Temp\log.txt";
		/// 		imp.Log.Enabled = true;
		/// 		imp.Log.Clear();
		///
		/// 		// Connect to the IMAP4 server and log in the account.
		/// 		imp.Connect("imap.host.com");
		/// 		imp.Login("jdoe", "secret");
		///
		/// 		// Upload the message just sent into "Sent" folder and set
		/// 		// \Seen and \Answered flags.
		/// 		imp.UploadMessage(mailer.Message, "Sent",
		/// 			SystemMessageFlags.Seen | SystemMessageFlags.Answered);
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		' Send the message using Smtp object.
		/// 		Dim mailer As New Smtp
		///
		/// 		' Send directly (via MX lookup). To send via SMTP server,
		/// 		' comment the next line and uncomment 2nd or 3rd statement below.
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Uncomment to send via SMTP server not using SMTP authentication.
		/// 		' mailer.SmtpServers.Add("smtp.host.com")
		///
		/// 		' Uncomment to send via SMTP server using SMTP authentication.	
		/// 		' mailer.SmtpServers.Add("smtp.host.com", "jdoe", "secret")
		///
		/// 		mailer.From = New EmailAddress("jdoe@host.com", "John Doe")
		/// 		mailer.To.Add("sally@company.com", "Sally Smith")
		/// 		mailer.Subject = "Annual report"
		/// 		mailer.BodyPlainText = "The report contents"
		/// 		mailer.Send()
		///
		/// 		Dim imp As New Imap
		///
		/// 		imp.Log.Filename = "C:\Temp\log.txt"
		/// 		imp.Log.Enabled = True
		/// 		imp.Log.Clear()
		///
		/// 		' Connect to the IMAP4 server and log in the account.
		/// 		imp.Connect("imap.host.com")
		/// 		imp.Login("jdoe", "secret")
		///
		/// 		' Upload the message just sent into "Sent" folder and set
		/// 		' \Seen and \Answered flags.
		/// 		imp.UploadMessage(mailer.Message, "Sent", _
		/// 			SystemMessageFlags.Seen Or SystemMessageFlags.Answered)
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DBD RID: 3517 RVA: 0x000342AE File Offset: 0x000332AE
		public bool UploadMessage(MailMessage msg, string folderName, SystemMessageFlags systemFlags)
		{
			return this.UploadMessage(msg, folderName, MessageFlagSet.SystemFlagsToString(systemFlags), DateTime.Now);
		}

		/// <summary>
		/// Uploads a mail message to the specified folder.
		/// </summary>
		/// <param name="msg">A reference to the <see cref="T:MailBee.Mime.MailMessage" /> object representing the message to be uploaded.</param>
		/// <param name="folderName">The full name of the folder to upload the message to.</param>
		/// <returns><b>true</b> if the message was uploaded successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method implements APPEND command of the IMAP4 protocol. For uploaded messages, the mail server automatically assigns "\Recent" flag.
		/// The date of receiving the message by the server (INTERNALDATE in IMAP4 terms) will be
		/// set to the current datetime/timezone of the local computer (not the mail server).</para>
		/// <para>To upload a file, the developer can first load it into <see cref="T:MailBee.Mime.MailMessage" /> object using <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" />
		/// method, and then call <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> passing a reference to this <see cref="T:MailBee.Mime.MailMessage" /> object. There is no extra overhead
		/// on parsing the message since <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" /> just reads a file into memory. The <see cref="T:MailBee.Mime.MailMessage" /> won't parse the contained message unless the application
		/// starts accessing its properties or methods (so-called "lazy" model).</para>
		/// <para>To upload a mail message just sent using <see cref="T:MailBee.SmtpMail.Smtp" /> component, the developer call <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method passing
		/// a reference to the <see cref="P:MailBee.SmtpMail.Smtp.Message" /> property (see <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,MailBee.ImapMail.SystemMessageFlags)" /> sample).</para>
		/// <para>To obtain the UID value assigned to the uploaded message, the developer should either examine <see cref="P:MailBee.ImapMail.UidPlusResult.DestUidString" /> property
		/// of <see cref="T:MailBee.ImapMail.UidPlusResult" /> object passed in <i>res</i> parameter of <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method (the server must support UIDPLUS capability),
		/// or obtain <see cref="P:MailBee.ImapMail.FolderStatus.UidNext" /> value calling <see cref="M:MailBee.ImapMail.Imap.GetFolderStatus(System.String)" /> method before making upload (this approach is compatible with all servers).</para>
		/// </remarks>
		/// <example>
		/// <para>This sample loads the message from a file and uploads it into "Archive" folder.
		/// </para>
		/// <para>
		/// The sample assumes "Archive" folder had already been created in the past.
		/// To learn how to make sure the folder exists, see
		/// <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.DateTime)" /> or
		/// <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String)" /> samples.
		/// </para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the IMAP4 server and log in the account.
		/// 		imp.Connect("mail.company.com");
		/// 		imp.Login("jdoe@company.com", "secret");
		///
		/// 		// Load the message from C:\Temp\message.eml file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Temp\message.eml");
		///
		/// 		// Upload the message into "Archive" folder.
		/// 		imp.UploadMessage(msg, "Archive");
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the IMAP4 server and log in the account.
		/// 		imp.Connect("mail.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		///
		/// 		' Load the message from C:\Temp\message.eml file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Temp\message.eml")
		///
		/// 		' Upload the message into "Archive" folder.
		/// 		imp.UploadMessage(msg, "Archive")
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DBE RID: 3518 RVA: 0x000342C3 File Offset: 0x000332C3
		public bool UploadMessage(MailMessage msg, string folderName)
		{
			return this.UploadMessage(msg, folderName, null, DateTime.Now);
		}

		/// <summary>
		/// Begins an asynchronous request for uploading the message into the specified folder on the server.
		/// <seealso cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" />
		/// </summary>
		/// <param name="msg">A reference to the <see cref="T:MailBee.Mime.MailMessage" /> object representing the message to be uploaded.</param>
		/// <param name="folderName">The full name of the folder to upload the message to.</param>
		/// <param name="flags">The string containing the message flags (in IMAP4 format) to be assigned to the message, or a null reference (<b>Nothing</b> in Visual Basic) to
		/// set default flags at the discretion of the server.</param>
		/// <param name="dateTimeString">The string containing datetime (in IMAP4 format) to be assigned to the INTERNALDATE attribute of the message
		/// (the date of receiving the message by the server), or a null reference to let the server assign its current datetime value.</param>
		/// <param name="batchMode">If <b>true</b> and LITERAL+ extension is supported by the server, the message will be
		/// uploaded in a single network operation; otherwise, in two operations.</param>
		/// <param name="result">A reference to the <see cref="T:MailBee.ImapMail.UidPlusResult" /> object to be filled with the outcome
		/// of the upload operation reported by UIDPLUS enabled server (the outcome includes the UID assigned to the uploaded message and the UIDVALIDITY of the folder the message was uploaded to),
		/// or a null reference if the application does not need this information.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous upload process.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" />.</remarks>
		/// <example>This sample demonstrates asynchronous uploading a message into "Draft" folder and use of a callback function
		/// in a console application.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// A callback function.
		/// 	private static void UploadMessageCallback(IAsyncResult result)
		/// 	{
		/// 		Imap imp = (Imap)result.AsyncState;
		///
		/// 		try
		/// 		{
		/// 			imp.EndUploadMessage();
		/// 			Console.WriteLine("The message was successfully uploaded");
		/// 		}
		/// 		catch (MailBeeException e)
		/// 		{
		/// 			// In callback functions (generally speaking, in worker threads),
		/// 			// it's better to handle exceptions. If exception is not handled,
		/// 			// the worker thread silently dies and the application may never
		/// 			// know that something went wrong.
		/// 			Console.WriteLine(e.Message);
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server and log in the account.
		/// 		imp.Connect("imap.somedomain.com");
		/// 		imp.Login("jdoe", "secret");
		///
		/// 		// Create a new message. Assume we need to save a draft of the message.
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		// Initiate an asynchronous upload attempt with the following settings:
		/// 		// - Object to download: msg
		/// 		// - Folder to download to: Draft
		/// 		// - Flags: \Draft
		/// 		// - Message date on server: datetime/timezone of the local computer
		/// 		// - batch mode: enabled
		/// 		// - obtain UID of uploaded message: no, thanks
		/// 		IAsyncResult ar = imp.BeginUploadMessage(msg, "Draft", @"\Draft",
		/// 			null, true, null, new AsyncCallback(UploadMessageCallback), imp);
		///
		/// 		// Simulate some lengthy work here. At the same time,
		/// 		// uploading occurs on another thread.
		/// 		System.Threading.Thread.Sleep(3000);
		///
		/// 		// If the upload process is still in progress,
		/// 		// then wait until it's finished.
		/// 		while (imp.IsBusy) ar.AsyncWaitHandle.WaitOne();
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	' A callback function.
		/// 	Private Sub UploadMessageCallback(ByVal result As IAsyncResult)
		/// 		Dim imp As Imap = CType(result.AsyncState, Imap)
		///
		/// 		Try
		/// 			imp.EndUploadMessage()
		/// 			Console.WriteLine("The message was successfully uploaded")
		/// 		Catch e As MailBeeException
		/// 			' In callback functions (generally speaking, in worker threads),
		/// 			' it's better to handle exceptions. If exception is not handled,
		/// 			' the worker thread silently dies and the application may never
		/// 			' know that something went wrong.
		/// 			Console.WriteLine(e.Message)
		/// 		End Try
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server and log in the account.
		/// 		imp.Connect("imap.somedomain.com")
		/// 		imp.Login("jdoe", "secret")
		///
		/// 		' Create a new message. Assume we need to save a draft of the message.
		/// 		Dim msg As New MailMessage
		///
		/// 		' Initiate an asynchronous upload attempt with the following settings:
		/// 		' - Object to download: msg
		/// 		' - Folder to download to: Draft
		/// 		' - Flags: \Draft
		/// 		' - Message date on server: datetime/timezone of the local computer
		/// 		' - batch mode: enabled
		/// 		' - obtain UID of uploaded message: no, thanks
		/// 		Dim ar As IAsyncResult = imp.BeginUploadMessage(msg, "Draft", "\Draft", _
		/// 			Nothing, True, Nothing, New AsyncCallback(AddressOf UploadMessageCallback), imp)
		///
		/// 		' Simulate some lengthy work here. At the same time,
		/// 		' uploading occurs on another thread.
		/// 		System.Threading.Thread.Sleep(3000)
		///
		/// 		' If the upload process is still in progress,
		/// 		' then wait until it's finished.
		/// 		While imp.IsBusy
		/// 			ar.AsyncWaitHandle.WaitOne()
		/// 		End While
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DBF RID: 3519 RVA: 0x000342D4 File Offset: 0x000332D4
		[Obsolete("This method is obsolete in .NET 4.5+. Use UploadMessageAsync instead.")]
		public IAsyncResult BeginUploadMessage(MailMessage msg, string folderName, string flags, string dateTimeString, bool batchMode, UidPlusResult result, AsyncCallback callback, object state)
		{
			return this.v.a(msg, folderName, flags, dateTimeString, batchMode, result, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous upload message request.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginUploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000DC0 RID: 3520 RVA: 0x000342F9 File Offset: 0x000332F9
		public bool EndUploadMessage()
		{
			return this.v.y();
		}

		/// <summary>
		/// Marks the specified messages in the currently selected folder as deleted.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <returns><b>true</b> if the messages have been marked as deleted successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To learn how to specify a valid message sequence (<paramref name="messageIndexSet" /> value), see <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean)" /> topic.</para>
		/// <note>
		/// This method just sets "\Deleted" flag for the specified messages. To purge deleted messages permanently,
		/// call <see cref="M:MailBee.ImapMail.Imap.Expunge(System.String,System.Boolean)" /> method or explicitly unselect the folder using <see cref="M:MailBee.ImapMail.Imap.Close(System.Boolean)" /> method.
		/// </note>
		/// <para>To learn now to undelete messages marked as deleted, see the sample in <see cref="M:MailBee.ImapMail.Imap.SetMessageFlags(System.String,System.Boolean,MailBee.ImapMail.SystemMessageFlags,MailBee.ImapMail.MessageFlagAction)" /> topic.</para>
		/// </remarks>
		/// <example>
		/// This sample marks the first message and the messages #5, #6, and #7 in the inbox as deleted.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.server.com");
		/// 		imp.Login("jdoe", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Mark messages as deleted.
		/// 		imp.DeleteMessages("1,5:7", false);
		///
		/// 		// Uncomment the next line to purge deleted messages.
		/// 		// imp.Close();
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.server.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Mark messages as deleted.
		/// 		imp.DeleteMessages("1,5:7", False)
		///
		/// 		' Uncomment the next line to purge deleted messages.
		/// 		' imp.Close()
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DC1 RID: 3521 RVA: 0x00034306 File Offset: 0x00033306
		public bool DeleteMessages(string messageIndexSet, bool indexIsUid)
		{
			return this.v.c(true, messageIndexSet, indexIsUid);
		}

		/// <summary>
		/// Sets or resets the specified flags for the specified messages in the currently selected folder.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="flags">The string containing IMAP4 flags to be set or reset.</param>
		/// <param name="action">The action to perform with the specified flags (set, reset, etc).</param>
		/// <param name="silentMode">If <b>true</b>, the server will NOT respond with the new values of flags of the affected messages;
		/// otherwise, the server will produce a series of untagged FETCH responses containing the updated flag lists of affected messages.</param>
		/// <returns><b>true</b> if the message flags have been updated successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To learn how to specify a valid message sequence (<paramref name="messageIndexSet" /> value), see <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean)" /> topic.</para>
		/// <para>To clear flag list for certain message(s), call this method passing a null reference or empty string as <paramref name="flags" /> value and
		/// <see cref="F:MailBee.ImapMail.MessageFlagAction.Replace" /> as <paramref name="action" /> value.</para>
		/// <para>MailBee ignores the FETCH response returned by the server when <paramref name="silentMode" /> is <b>false</b>. If the application needs to
		/// process this data, the developer can use <see cref="M:MailBee.ImapMail.Imap.GetServerResponses(System.String)" /> method to analyze the server response.</para>
		/// <para>Another reason to set <paramref name="silentMode" /> to <b>false</b> is to determine if the server really applied the
		/// specified flags by examining the log file (see the sample code below).</para>
		/// <para>Other overloads of <see cref="M:MailBee.ImapMail.Imap.SetMessageFlags(System.String,System.Boolean,System.String,MailBee.ImapMail.MessageFlagAction,System.Boolean)" /> method set <paramref name="silentMode" /> to <b>true</b>.
		/// </para>
		/// </remarks>
		/// <example>
		/// <para>This sample replaces all flags of the last message in the inbox with the non-standard "$Spam" flag.
		/// Also demonstrates how to quickly check if the server really applied the specified flags using log file or console output.
		/// </para>
		/// <note>
		/// This sample may throw an exception or do nothing if the mail server forbids using non-standard message flags. Or,
		/// the server may set the flag in memory but discard the state change when the current session ends.
		/// See the sample in <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String)" /> topic
		/// on how to programmatically determine whether the server allows using non-standard flags.
		/// </note>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Set where to save log file. However, we do
		/// 		// not enable logging here. We'll enable it
		/// 		// later for a single moment of setting flags.
		/// 		imp.Log.Filename = @"C:\Temp\log.txt";
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("imap.somedomain.com");
		/// 		imp.Login("jdoe", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		if (imp.MessageCount &gt; 0)
		/// 		{
		/// 			// Enable logging into a file to track
		/// 			// the status of setting flags.
		/// 			imp.Log.Enabled = true;
		///
		/// 			// Replace all flags of the last message with "$Spam" flag.
		/// 			// The developer can then take a look at C:\Temp\log.txt file
		/// 			// to find out if untagged "* FETCH (FLAGS)" response to
		/// 			// STORE command contains "$Spam" element. If it does, the
		/// 			// server indeed applied this flag to the message.
		/// 			imp.SetMessageFlags(imp.MessageCount.ToString(), false,
		/// 				"$Spam", MessageFlagAction.Replace, false);
		///
		/// 			// Disable logging again. Thus, the log file will be pretty
		/// 			// small, and the developer will be able to read it easily.
		/// 			imp.Log.Enabled = false;
		///
		/// 			// Demonstrate alternative way of analyzing FETCH responses.
		/// 			string[] flagResponses = imp.GetServerResponses("FETCH");
		/// 			foreach (string response in flagResponses)
		/// 			{
		/// 				Console.WriteLine(response);
		/// 			}
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("The inbox is empty");
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	' The actual code.
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		' Set where to save log file. However, we do
		/// 		' not enable logging here. We'll enable it
		/// 		' later for a single moment of setting flags.
		/// 		imp.Log.Filename = "C:\Temp\log.txt"
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("imap.somedomain.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		If imp.MessageCount &gt; 0 Then
		/// 			' Enable logging into a file to track
		/// 			' the status of setting flags.
		/// 			imp.Log.Enabled = True
		///
		/// 			' Replace all flags of the last message with "$Spam" flag.
		/// 			' The developer can then take a look at C:\Temp\log.txt file
		/// 			' to find out if untagged "* FETCH (FLAGS)" response to
		/// 			' STORE command contains "$Spam" element. If it does, the
		/// 			' server indeed applied this flag to the message.
		/// 			imp.SetMessageFlags(imp.MessageCount.ToString(), False, "$Spam", _
		/// 				MessageFlagAction.Replace, False)
		///
		/// 			' Disable logging again. Thus, the log file will be pretty
		/// 			' small, and the developer will be able to read it easily.
		/// 			imp.Log.Enabled = False
		///
		/// 			' Demonstrate alternative way of analyzing FETCH responses.
		/// 			Dim flagResponses As String() = imp.GetServerResponses("FETCH")
		/// 			For Each response As String In flagResponses
		/// 				Console.WriteLine(response)
		/// 			Next
		/// 		Else
		/// 			Console.WriteLine("The inbox is empty")
		/// 		End If
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DC2 RID: 3522 RVA: 0x00034316 File Offset: 0x00033316
		public bool SetMessageFlags(string messageIndexSet, bool indexIsUid, string flags, MessageFlagAction action, bool silentMode)
		{
			return this.v.a(true, messageIndexSet, indexIsUid, flags, action, silentMode);
		}

		/// <summary>
		/// Sets or resets the specified flags for the specified messages in the currently selected folder.
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="systemFlags">A set of flags to be set or reset.</param>
		/// <param name="action">The action to perform with the specified flags (set, reset, etc).</param>
		/// <returns><b>true</b> if the message flags have been updated successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// To learn how to specify a valid message sequence (<paramref name="messageIndexSet" /> value), see <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean)" /> topic.
		/// <note>This method can also set Gmail-specific labels for messages (see <see cref="T:MailBee.ImapMail.MessageFlagAction" /> topic for details).
		/// If the label contains international characters, you should encode it with UTF-7M unless it's already encoded. You can use
		/// <see cref="M:MailBee.ImapMail.ImapUtils.ToUtf7QuotedString(System.String)" /> method for that.</note>
		/// </remarks>
		/// <example>This sample undeletes all messages marked as deleted in the inbox folder.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("imap4.server.com");
		/// 		imp.Login("jdoe@server.com", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Get UIDs of deleted messages. We could have also skipped this
		/// 		// stage and just tell the server to remove \Deleted flag for
		/// 		// all messages (even for those message which do not have this
		/// 		// flag set - such messages won't be affected). We call Search()
		/// 		// method and then consume its results in SetMessageFlags() just
		/// 		// for purposes of illustration.
		/// 		UidCollection uids = (UidCollection)imp.Search(true, "DELETED", null);
		///
		/// 		if (uids.Count &gt; 0)
		/// 		{
		/// 			// Remove \Deleted flag from the deleted messages.
		/// 			imp.SetMessageFlags(uids.ToString(), true,
		/// 				SystemMessageFlags.Deleted, MessageFlagAction.Remove);
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("imap4.server.com")
		/// 		imp.Login("jdoe@server.com", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Get UIDs of deleted messages. We could have also skipped this
		/// 		' stage and just tell the server to remove \Deleted flag for
		/// 		' all messages (even for those message which do not have this
		/// 		' flag set - such messages won't be affected). We call Search()
		/// 		' method and then consume its results in SetMessageFlags() just
		/// 		' for purposes of illustration.
		/// 		Dim uids As UidCollection = CType(imp.Search(True, "DELETED", Nothing), UidCollection)
		///
		/// 		If uids.Count &gt; 0 Then
		/// 			' Remove \Deleted flag from the deleted messages.
		/// 			imp.SetMessageFlags(uids.ToString(), True, SystemMessageFlags.Deleted, MessageFlagAction.Remove)
		/// 		End If
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DC3 RID: 3523 RVA: 0x0003432B File Offset: 0x0003332B
		public bool SetMessageFlags(string messageIndexSet, bool indexIsUid, SystemMessageFlags systemFlags, MessageFlagAction action)
		{
			return this.SetMessageFlags(messageIndexSet, indexIsUid, global::a.f.b.a(systemFlags), action, true);
		}

		/// <summary>
		/// Begins an asynchronous request to set or reset the specified message flags for the specified messages in the currently selected folder.
		/// <seealso cref="M:MailBee.ImapMail.Imap.SetMessageFlags(System.String,System.Boolean,System.String,MailBee.ImapMail.MessageFlagAction,System.Boolean)" />
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="flags">The string containing IMAP4 flags to be set or reset.</param>
		/// <param name="action">The action to perform with the specified flags (set, reset, etc).</param>
		/// <param name="silentMode">If <b>true</b>, the server will NOT respond with the new values of flags of the affected messages;
		/// otherwise, the server will produce a series of untagged FETCH responses containing the updated flag lists of affected messages.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous setting message flags.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.SetMessageFlags(System.String,System.Boolean,System.String,MailBee.ImapMail.MessageFlagAction,System.Boolean)" />.</remarks>
		/// <example>
		/// <para>
		/// This WinForms samples deletes the first message in the inbox folder of the mail account asynchronously (in a worker thread).
		/// The sample then expunges the deleted messages (the expunge is also performed in worker thread).</para>
		/// <para>
		/// The sample also demonstrates how to wait for asynchronous operation completion without
		/// blocking user interface of the application (the user can click buttons, move windows, etc) during
		/// the asynchronous processing. However, the sample does not allow the user to click a button which starts
		/// the asynchronous operation if this operation is already in progress.
		/// </para>
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // Put the code below inside your class.
		///
		/// bool finished;
		/// bool started = false;
		///
		/// // A callback function. Since it's called on Imap worker thread,
		/// // it cannot display any messages or otherwise access UI.
		/// // Any updates of UI must take place on message loop thread.
		/// // See the sample in BeginSearch() topic on how to update UI in
		/// // such scenario.
		/// private void SetMessageFlagsCallback(IAsyncResult result)
		/// {
		/// 	Imap imp = (Imap)result.AsyncState;
		///
		/// 	// It's important to handle exceptions in worker threads. Otherwise,
		/// 	// the worker thread could silently die and the application would
		/// 	// have never known this had happened.
		/// 	try
		/// 	{
		/// 		imp.EndSetMessageFlags();
		/// 		imp.Expunge();
		/// 	}
		/// 	catch (MailBeeException e)
		/// 	{
		/// 		MessageBox.Show(e.Message);
		/// 	}
		/// 	finally
		/// 	{
		/// 		finished = true;
		/// 	}
		/// }
		///
		/// // Add button1 on the form to make this sample working.
		/// private void button1_Click(object sender, System.EventArgs e)
		/// {
		/// 	if (started)
		/// 	{
		/// 		MessageBox.Show("The operation is already in progress");
		/// 	}
		/// 	else
		/// 	{
		/// 		started = true;
		/// 	}
		///
		/// 	finished = false;
		///
		/// 	Imap imp = new Imap();
		///
		/// 	// Connect to the server, login and select inbox.
		/// 	imp.Connect("mail.company.com");
		/// 	imp.Login("jdoe", "secret");
		/// 	imp.SelectFolder("Inbox");
		///
		/// 	// Asynchronously mark the first message as deleted. Instead of
		/// 	// MessageFlagSet.SystemFlagsToString(SystemMessageFlags.Deleted),
		/// 	// we could simply use "\Deleted" (@"\Deleted" in C#).
		/// 	imp.BeginSetMessageFlags("1", false,
		/// 		MessageFlagSet.SystemFlagsToString(SystemMessageFlags.Deleted),
		/// 		MessageFlagAction.Add, true,
		/// 		new AsyncCallback(SetMessageFlagsCallback), imp);
		///
		/// 	// Wait until completion via periodic polling
		/// 	// of the completion status.
		/// 	while (!finished)
		/// 	{
		/// 		System.Threading.Thread.Sleep(1);
		///
		/// 		// It's not necessary to call DoEvents here since we do not
		/// 		// handle any MailBee events in this sample. However, if we did,
		/// 		// we would have needed this call to let the events be processed.
		/// 		// Alternatively, we could have set imp.RaiseEventsViaMessageLoop
		/// 		// to false and use imp.Wait() instead of Thread.Sleep() and
		/// 		// Application.DoEvents(). If using imp.Wait(), we would not need
		/// 		// to prevent this routine from being called again while it's
		/// 		// already being executed since imp.Wait() blocks UI and it would
		/// 		// be impossible to click a button until imp.Wait() completes.
		/// 		Application.DoEvents();
		/// 	}
		///
		/// 	// Disconnect from the server.
		/// 	imp.Disconnect();
		///
		/// 	started = false;
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' Put the code below inside your class.
		///
		/// Dim finished As Boolean
		/// Dim started As Boolean = False
		///
		/// ' A callback function. Since it's called on Imap worker thread,
		/// ' it cannot display any messages or otherwise access UI.
		/// ' Any updates of UI must take place on message loop thread.
		/// ' See the sample in BeginSearch() topic on how to update UI in
		/// ' such scenario.
		/// Private Sub SetMessageFlagsCallback(ByVal result As IAsyncResult)
		/// 	Dim imp As Imap = CType(result.AsyncState, Imap)
		///
		/// 	' It's important to handle exceptions in worker threads. Otherwise,
		/// 	' the worker thread could silently die and the application would
		/// 	' have never known this had happened.
		/// 	Try
		/// 		imp.EndSetMessageFlags()
		/// 		imp.Expunge()
		/// 	Catch e As MailBeeException
		/// 		MessageBox.Show(e.Message)
		/// 	Finally
		/// 		finished = True
		/// 	End Try
		/// End Sub
		///
		/// ' Add button1 on the form to make this sample working.
		/// Private Sub button1_Click(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	If started Then
		/// 		MessageBox.Show("The operation is already in progress")
		/// 	Else
		/// 		started = True
		/// 	End If
		///
		/// 	finished = False
		///
		/// 	Dim imp As New Imap
		///
		/// 	' Connect to the server, login and select inbox.
		/// 	imp.Connect("mail.company.com")
		/// 	imp.Login("jdoe", "secret")
		/// 	imp.SelectFolder("Inbox")
		///
		/// 	' Asynchronously mark the first message as deleted. Instead of
		/// 	' MessageFlagSet.SystemFlagsToString(SystemMessageFlags.Deleted),
		/// 	' we could simply use "\Deleted" ("\Deleted" in Visual Basic).
		/// 	imp.BeginSetMessageFlags("1", False, _
		/// 		MessageFlagSet.SystemFlagsToString(SystemMessageFlags.Deleted), _
		/// 		MessageFlagAction.Add, True, New AsyncCallback(AddressOf SetMessageFlagsCallback), imp)
		///
		/// 	' Wait until completion via periodic polling
		/// 	' of the completion status.
		/// 	While Not finished
		/// 		System.Threading.Thread.Sleep(1)
		///
		/// 		' It's not necessary to call DoEvents here since we do not
		/// 		' handle any MailBee events in this sample. However, if we did,
		/// 		' we would have needed this call to let the events be processed.
		/// 		' Alternatively, we could have set imp.RaiseEventsViaMessageLoop
		/// 		' to false and use imp.Wait() instead of Thread.Sleep() and
		/// 		' Application.DoEvents(). If using imp.Wait(), we would not need
		/// 		' to prevent this routine from being called again while it's
		/// 		' already being executed since imp.Wait() blocks UI and it would
		/// 		' be impossible to click a button until imp.Wait() completes.
		/// 		Application.DoEvents()
		/// 	End While
		///
		/// 	' Disconnect from the server.
		/// 	imp.Disconnect()
		///
		/// 	started = False
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06000DC4 RID: 3524 RVA: 0x0003433E File Offset: 0x0003333E
		[Obsolete("This method is obsolete in .NET 4.5+. Use SetMessageFlagsAsync instead.")]
		public IAsyncResult BeginSetMessageFlags(string messageIndexSet, bool indexIsUid, string flags, MessageFlagAction action, bool silentMode, AsyncCallback callback, object state)
		{
			return this.v.a(messageIndexSet, indexIsUid, flags, action, silentMode, callback, state);
		}

		/// <summary>
		/// Ends a pending asynchronous setting message flags request.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginSetMessageFlags(System.String,System.Boolean,System.String,MailBee.ImapMail.MessageFlagAction,System.Boolean,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000DC5 RID: 3525 RVA: 0x00034356 File Offset: 0x00033356
		public bool EndSetMessageFlags()
		{
			return this.v.ah();
		}

		/// <summary>
		/// Copies the specified messages from the currently selected folder to the specified folder,
		/// and retrieves UIDs assigned to the copied messages in the destination folder.
		/// <seealso cref="M:MailBee.ImapMail.Imap.MoveMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" />
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="targetFolderName">The full name of the destination folder.</param>
		/// <param name="result">A reference to the <see cref="T:MailBee.ImapMail.UidPlusResult" /> object to be filled with the outcome
		/// of the copy operation reported by UIDPLUS enabled server (the outcome includes the UIDs
		/// of the source messages being copied, the UIDs assigned to the copied messages in
		/// the destination folder, and the UIDVALIDITY of the destination folder),
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the application does not need this information.</param>
		/// <returns><b>true</b> if the messages were copied successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To learn how to specify a valid message sequence (<paramref name="messageIndexSet" /> value), see <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean)" /> topic.</para>
		/// <para>When <paramref name="result" /> is specified and the server supports UIDPLUS extension, <see cref="M:MailBee.ImapMail.Imap.CopyMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" /> method will
		/// set the supplied <see cref="T:MailBee.ImapMail.UidPlusResult" /> object properties as below:
		/// <list type="table">
		/// <listheader><term>Property</term><term>Value</term></listheader>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.IsValid" /></description><description><b>true</b></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.IsSupported" /></description><description><b>true</b></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.SrcUids" /></description><description>The <see cref="T:MailBee.ImapMail.UidCollection" /> object containing the UIDs of the messages being copied.</description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.SrcUidString" /></description><description>The string containing the message sequence of UIDs of the messages being copied.</description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.DestUids" /></description><description>The <see cref="T:MailBee.ImapMail.UidCollection" /> object containing the UIDs assigned to the copied messages in <paramref name="targetFolderName" /> folder.</description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.DestUidString" /></description><description>The string containing the message sequence of UIDs assigned to the copied messages in <paramref name="targetFolderName" /> folder.</description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.DestUidValidity" /></description><description>The UIDVALIDITY of the <paramref name="targetFolderName" /> folder.</description></item>
		/// </list>
		/// If UIDPLUS capability is not supported by the server, <see cref="P:MailBee.ImapMail.UidPlusResult.IsSupported" /> will be set to <b>false</b>.
		/// </para>
		/// </remarks>
		/// <example>This sample copies last 3 messages from the inbox folder to the Sent folder (it's assumed the Sent folder already exists and the inbox
		/// contains at least 3 messages). The UIDs assigned to the copied messages in the destination folder are displayed if UIDPLUS capability is supported by the server.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com");
		/// 		imp.Login("jdoe@company.com", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Prepare the object that will receive copying results.
		/// 		UidPlusResult res = new UidPlusResult();
		///
		/// 		string range = (imp.MessageCount - 2).ToString() + ":*";
		///
		/// 		// Copy the messages into "Sent" and fill res with copying results.
		/// 		imp.CopyMessages(range, false, "Sent", res);
		///
		/// 		if (res.IsSupported)
		/// 		{
		/// 			Console.WriteLine("UIDs assigned to the copied messages are " +
		/// 				res.DestUidString);
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("Sorry, UIDPLUS is not supported by the server");
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Prepare the object that will receive copying results.
		/// 		Dim res As New UidPlusResult
		/// 		Dim range As String = (imp.MessageCount - 2).ToString() &amp; ":*"
		///
		/// 		' Copy the messages into "Sent" and fill res with copying results.
		/// 		imp.CopyMessages(range, False, "Sent", res)
		///
		/// 		If res.IsSupported Then
		/// 			Console.WriteLine("UIDs assigned to the copied messages are " &amp; _
		/// 				res.DestUidString)
		/// 		Else
		/// 			Console.WriteLine("Sorry, UIDPLUS is not supported by the server")
		/// 		End If
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DC6 RID: 3526 RVA: 0x00034363 File Offset: 0x00033363
		public bool CopyMessages(string messageIndexSet, bool indexIsUid, string targetFolderName, UidPlusResult result)
		{
			return this.v.b(true, messageIndexSet, indexIsUid, targetFolderName, result);
		}

		/// <summary>
		/// Copies the specified messages from the currently selected folder to the specified folder.
		/// <seealso cref="M:MailBee.ImapMail.Imap.MoveMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" />
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="targetFolderName">The full name of the destination folder.</param>
		/// <returns><b>true</b> if the messages were copied successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>To learn how to specify a valid message sequence (<paramref name="messageIndexSet" /> value), see <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean)" /> topic.</remarks>
		/// <example>
		/// <para>This sample copies all messages from the inbox folder to the Sent folder.</para>
		/// <para>
		/// The sample assumes "Sent" folder had already been created in the past.
		/// To learn how to make sure the folder exists, see
		/// <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.DateTime)" /> or
		/// <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String)" /> samples.
		/// </para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("imap.company.com");
		/// 		imp.Login("jdoe@company.com", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Copy all messages in Inbox into Sent.
		/// 		imp.CopyMessages(Imap.AllMessages, false, "Sent");
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("imap.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Copy all messages in Inbox into Sent.
		/// 		imp.CopyMessages(Imap.AllMessages, False, "Sent")
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DC7 RID: 3527 RVA: 0x00034376 File Offset: 0x00033376
		public bool CopyMessages(string messageIndexSet, bool indexIsUid, string targetFolderName)
		{
			return this.CopyMessages(messageIndexSet, indexIsUid, targetFolderName, null);
		}

		/// <summary>
		/// Moves the specified messages from the currently selected folder to the specified folder,
		/// and retrieves UIDs assigned to the moved messages in the destination folder.
		/// <seealso cref="M:MailBee.ImapMail.Imap.CopyMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" />
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="targetFolderName">The full name of the destination folder.</param>
		/// <param name="result">A reference to the <see cref="T:MailBee.ImapMail.UidPlusResult" /> object to be filled with the outcome
		/// of the move operation reported by UIDPLUS enabled server (the outcome includes the UIDs
		/// of the source messages being moved, the UIDs assigned to the moved messages in
		/// the destination folder, and the UIDVALIDITY of the destination folder),
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the application does not need this information.</param>
		/// <returns><b>true</b> if the messages were moved successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To learn how to specify a valid message sequence (<paramref name="messageIndexSet" /> value), see <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean)" /> topic.</para>
		/// <para>When <paramref name="result" /> is specified and the server supports UIDPLUS extension, <see cref="M:MailBee.ImapMail.Imap.CopyMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" /> method will
		/// set the supplied <see cref="T:MailBee.ImapMail.UidPlusResult" /> object properties as below:
		/// <list type="table">
		/// <listheader><term>Property</term><term>Value</term></listheader>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.IsValid" /></description><description><b>true</b></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.IsSupported" /></description><description><b>true</b></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.SrcUids" /></description><description>The <see cref="T:MailBee.ImapMail.UidCollection" /> object containing the UIDs of the messages which had been moved from the source folder.</description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.SrcUidString" /></description><description>The string containing the message sequence of UIDs of the messages which had been moved from the source folder.</description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.DestUids" /></description><description>The <see cref="T:MailBee.ImapMail.UidCollection" /> object containing the UIDs assigned to the moved messages in <paramref name="targetFolderName" /> folder.</description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.DestUidString" /></description><description>The string containing the message sequence of UIDs assigned to the moved messages in <paramref name="targetFolderName" /> folder.</description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.UidPlusResult.DestUidValidity" /></description><description>The UIDVALIDITY of the <paramref name="targetFolderName" /> folder.</description></item>
		/// </list>
		/// If UIDPLUS capability is not supported by the server, <see cref="P:MailBee.ImapMail.UidPlusResult.IsSupported" /> will be set to <b>false</b>.
		/// </para>
		/// <note>The IMAP4 protocol might not directly support moving messages between folders (unless the server supports MOVE extension).
		/// If MOVE command is not supported by the server, MailBee emulates moving messages
		/// as a sequence of copying, marking copied messages as deleted in the source folder, and then expunging deleted messages.
		/// This operation performs quicker when the server supports UIDPLUS extension (because UIDPLUS allows the client to expunge specific
		/// "\Deleted" messages rather than all such messages in the folder).
		/// If UIDPLUS is not supported, it takes a bit longer to move messages since MailBee needs to preserve messages which have already had "\Deleted" flag set
		/// to the moment when <see cref="M:MailBee.ImapMail.Imap.MoveMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" /> method started. If MailBee just expunged the deleted messages from the folder,
		/// this would affect not only messages being copied but rather all messages which have already had "\Deleted" flag set.
		/// MailBee avoids this by temporary removing "\Deleted" flag from the messages which have already had this flag, and then restoring
		/// this flag back when the moving completes. However, when all messages in the folder are being moved, it's not required
		/// to care about remaining messages. Thus, when UIDPLUS is not supported, moving all messages is performed in less count of steps than moving
		/// specific messages only. Again, all of the above only makes sense when MOVE command is not supported. With MOVE command, moving messages is
		/// fast and straight-forward process.
		/// </note>
		/// </remarks>
		/// <example>This sample moves the first message from the inbox folder to the Sent folder (it's assumed the Sent folder already exists and the inbox
		/// contains at least 1 message). The UIDs assigned to the moved messages in the destination folder is displayed if UIDPLUS capability is supported by the server.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.somehost.com");
		/// 		imp.Login("jdoe", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Prepare the object that will receive moving results.
		/// 		UidPlusResult res = new UidPlusResult();
		///
		/// 		// Move the first message from Inbox into Sent.
		/// 		imp.MoveMessages("1", false, "Sent", res);
		///
		/// 		if (res.IsSupported)
		/// 		{
		/// 			Console.WriteLine("UID assigned to the moved message is " +
		/// 				res.DestUidString);
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("Sorry, UIDPLUS is not supported by the server");
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.somehost.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Prepare the object that will receive moving results.
		/// 		Dim res As New UidPlusResult
		///
		/// 		' Move the first message from Inbox into Sent.
		/// 		imp.MoveMessages("1", False, "Sent", res)
		///
		/// 		If res.IsSupported Then
		/// 			Console.WriteLine("UID assigned to the moved message is " &amp; res.DestUidString)
		/// 		Else
		/// 			Console.WriteLine("Sorry, UIDPLUS is not supported by the server")
		/// 		End If
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DC8 RID: 3528 RVA: 0x00034382 File Offset: 0x00033382
		public bool MoveMessages(string messageIndexSet, bool indexIsUid, string targetFolderName, UidPlusResult result)
		{
			return this.v.a(true, messageIndexSet, indexIsUid, targetFolderName, result);
		}

		/// <summary>
		/// Moves the specified messages from the currently selected folder to the specified folder.
		/// <seealso cref="M:MailBee.ImapMail.Imap.CopyMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" />
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="targetFolderName">The full name of the destination folder.</param>
		/// <returns><b>true</b> if the messages were moved successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To learn how to specify a valid message sequence (<paramref name="messageIndexSet" /> value), see <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean)" /> topic.</para>
		/// <note>The IMAP4 protocol might not directly support moving messages between folders (unless the server supports MOVE extension).
		/// If MOVE command is not supported by the server, MailBee emulates moving messages
		/// as a sequence of copying, marking copied messages as deleted in the source folder, and then expunging deleted messages.
		/// You can find more detailed description of this process in <see cref="M:MailBee.ImapMail.Imap.MoveMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" /> overload topic.</note>
		/// </remarks>
		/// <example>
		/// <para>This sample moves all seen (already read) messages from the Inbox folder into the Archive folder.</para>
		/// <para>
		/// The sample assumes "Archive" folder had already been created in the past.
		/// To learn how to make sure the folder exists, see
		/// <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.DateTime)" /> or
		/// <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String)" /> samples.
		/// </para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("imap.server.com");
		/// 		imp.Login("jdoe@server.com", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Find all messages which are already read.
		/// 		UidCollection uids = (UidCollection)imp.Search(true, "SEEN", null);
		///
		/// 		if (uids.Count &gt; 0)
		/// 		{
		/// 			// Move all SEEN messages into Archive.
		/// 			imp.MoveMessages(uids.ToString(), true, "Archive");
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.somehost.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Find all messages which are already read.
		/// 		Dim uids As UidCollection = CType(imp.Search(True, "SEEN", Nothing), UidCollection)
		///
		/// 		If uids.Count &gt; 0 Then
		/// 			' Move all SEEN messages into Archive.
		/// 			imp.MoveMessages(uids.ToString(), True, "Archive")
		/// 		End If
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DC9 RID: 3529 RVA: 0x00034395 File Offset: 0x00033395
		public bool MoveMessages(string messageIndexSet, bool indexIsUid, string targetFolderName)
		{
			return this.MoveMessages(messageIndexSet, indexIsUid, targetFolderName, null);
		}

		/// <summary>
		/// Begins an asynchronous request for copying or moving the specified messages from the currently selected folder to the specified folder.
		/// <seealso cref="M:MailBee.ImapMail.Imap.CopyMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.MoveMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" />
		/// </summary>
		/// <param name="messageIndexSet">A message sequence string containing ordinal message numbers or UIDs. Can be composed manually or using <see cref="M:MailBee.ImapMail.MessageIndexCollection.ToString" />.</param>
		/// <param name="indexIsUid">If <b>true</b>, <paramref name="messageIndexSet" /> is treated as a sequence of UIDs; otherwise, as a sequence of ordinal message numbers.</param>
		/// <param name="targetFolderName">The full name of the destination folder.</param>
		/// <param name="result">A reference to the <see cref="T:MailBee.ImapMail.UidPlusResult" /> object to be filled with the outcome
		/// of the copy/move operation reported by UIDPLUS enabled server (the outcome includes the UIDs
		/// of the source messages being copied/moved, the UIDs assigned to the copied/moved messages in
		/// the destination folder, and the UIDVALIDITY of the destination folder),
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the application does not need this information.</param>
		/// <param name="move">If <b>true</b>, the messages will be moved; otherwise, copied.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous copying or moving messages process.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.CopyMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" /> (if <paramref name="move" /> is <b>false</b>) or
		/// <see cref="M:MailBee.ImapMail.Imap.MoveMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" /> (if <paramref name="move" /> is <b>true</b>).</remarks>
		/// <example>
		/// <para>This console sample demonstrates asynchronous moving the first and the last messages from the Inbox folder into the Trash folder.
		/// A callback function is used as well.</para>
		/// <para>
		/// The sample assumes "Trash" folder had already been created in the past.
		/// To learn how to make sure the folder exists, see
		/// <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.DateTime)" /> or
		/// <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String)" /> samples.
		/// </para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	// A callback function.
		/// 	private static void CopyOrMoveMessagesCallback(IAsyncResult result)
		/// 	{
		/// 		Imap imp = (Imap)result.AsyncState;
		/// 		try
		/// 		{
		/// 			imp.EndCopyOrMoveMessages();
		/// 			Console.WriteLine("The messages moved successfully");
		/// 		}
		/// 		catch (MailBeeException e)
		/// 		{
		/// 			// In callback functions (generally speaking, in worker threads),
		/// 			// it's better to handle exceptions. If exception is not handled,
		/// 			// the worker thread silently dies and the application may never
		/// 			// know that something went wrong.
		/// 			Console.WriteLine(e.Message);
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("imap4.somehost.com");
		/// 		imp.Login("jdoe", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Initiate an asynchronous messages moving attempt.
		/// 		// We move the first and the last messages.
		/// 		IAsyncResult ar = imp.BeginCopyOrMoveMessages(
		/// 			"1," + imp.MessageCount.ToString(), false,
		/// 			"Trash", null, true,
		/// 			new AsyncCallback(CopyOrMoveMessagesCallback), imp);
		///
		/// 		// Simulate some lengthy work here. At the same time,
		/// 		// messages are moved on another thread.
		/// 		System.Threading.Thread.Sleep(3000);
		///
		/// 		// If the messages moving attempt is still in progress,
		/// 		// then wait until it's finished.
		/// 		while (imp.IsBusy) ar.AsyncWaitHandle.WaitOne();
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	' A callback function.
		/// 	Private Sub CopyOrMoveMessagesCallback(ByVal result As IAsyncResult)
		/// 		Dim imp As Imap
		/// 		imp = CType(result.AsyncState, Imap)
		///
		/// 		Try
		/// 			imp.EndCopyOrMoveMessages()
		/// 			Console.WriteLine("The messages moved successfully")
		/// 		Catch e As MailBeeException
		/// 			' In callback functions (generally speaking, in worker threads),
		/// 			' it's better to handle exceptions. If exception is not handled,
		/// 			' the worker thread silently dies and the application may never
		/// 			' know that something went wrong.
		/// 			Console.WriteLine(e.Message)
		/// 		End Try
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("imap4.somehost.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Initiate an asynchronous messages moving attempt.
		/// 		' We move the first and the last messages.
		/// 		Dim ar As IAsyncResult = imp.BeginCopyOrMoveMessages("1," &amp; _
		/// 			imp.MessageCount.ToString(), False, "Trash", Nothing, _
		/// 			True, AddressOf CopyOrMoveMessagesCallback, imp)
		///
		/// 		' Simulate some lengthy work here. At the same time,
		/// 		' messages are moved on another thread.
		/// 		System.Threading.Thread.Sleep(3000)
		///
		/// 		' If the messages moving attempt is still in progress,
		/// 		' then wait until it's finished.
		/// 		While imp.IsBusy
		/// 			ar.AsyncWaitHandle.WaitOne()
		/// 		End While
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000DCA RID: 3530 RVA: 0x000343A1 File Offset: 0x000333A1
		[Obsolete("This method is obsolete in .NET 4.5+. Use CopyMessagesAsync or MoveMessagesAsync instead.")]
		public IAsyncResult BeginCopyOrMoveMessages(string messageIndexSet, bool indexIsUid, string targetFolderName, UidPlusResult result, bool move, AsyncCallback callback, object state)
		{
			return this.v.a(messageIndexSet, indexIsUid, targetFolderName, result, move, callback, state);
		}

		/// <summary>
		/// Ends a pending asynchronous request for copying or moving messages.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginCopyOrMoveMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult,System.Boolean,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000DCB RID: 3531 RVA: 0x000343B9 File Offset: 0x000333B9
		public bool EndCopyOrMoveMessages()
		{
			return this.v.z();
		}

		/// <summary>
		/// Attempts to start idling mode which makes the client wait for any notifications
		/// from the server regarding the currently selected folder.
		/// <seealso cref="M:MailBee.ImapMail.Imap.StopIdle" />
		/// <seealso cref="E:MailBee.ImapMail.Imap.Idling" />
		/// <seealso cref="E:MailBee.ImapMail.Imap.MessageStatus" />
		/// <seealso cref="E:MailBee.ImapMail.Imap.ServerStatus" />
		/// </summary>
		/// <returns><b>true</b> if idling was finished successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>Once idling mode has started, MailBee will wait for any responses from the server until <see cref="M:MailBee.ImapMail.Imap.StopIdle" /> method
		/// has been called. The developer can use idling to monitor the current state of the folder and keep track of new or amended messages
		/// in the folder. Usually, the application listens to <see cref="E:MailBee.ImapMail.Imap.MessageStatus" /> and  <see cref="E:MailBee.ImapMail.Imap.ServerStatus" /> events
		/// for this. Also, the application can listen to <see cref="E:MailBee.ImapMail.Imap.Idling" /> event (which is raised 100 times per second) for performing
		/// any background activities if needed.</para>
		/// <para>This topic has a very simple code example of IDLE. You can find more advanced sample at <a href="http://www.afterlogic.com/files/IdleSample.zip">http://www.afterlogic.com/files/IdleSample.zip</a>.</para>
		/// <note>The mail server must support idling ("idle" capability must be listed in <see cref="M:MailBee.ImapMail.Imap.GetExtensions" /> results). IDLE extension
		/// is described in RFC 2177 document.</note>
		/// </remarks>
		/// <example>
		/// This WinForms sample demonstrates using IDLE. The sample also takes care of checking if
		/// IDLE is supported by the server, stoppping idling if requested or if the application is closed by the user.
		/// In order to run this sample, please put <c>button1</c> button on the form and attach <c>Form1_Closing</c> method to <c>Closing</c> event of the form.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // Put the code below inside your class.
		///
		/// // Imap object declared global because it's accessed from several methods.
		/// Imap imp = null;
		///
		/// bool finished = false;
		/// bool started = false;
		///
		/// // Idling event is used to keep UI responsive and stop idling is desired.
		/// private void imp_Idling(object sender, ImapIdlingEventArgs e)
		/// {
		/// 	Application.DoEvents();
		/// 	if (finished)
		/// 	{
		/// 		((Imap)sender).StopIdle();
		/// 		button1.Text = "Go idle";
		/// 	}
		/// }
		///
		/// // Monitor folder changes and save them in the log file.
		/// private void imp_MessageStatus(object sender, ImapMessageStatusEventArgs e)
		/// {
		/// 	((Imap)sender).Log.WriteLine("Got " + e.StatusID + " status update");
		/// }
		///
		/// // Start/stop idling.
		/// // Add button1 on the form to make this sample working.
		/// private void button1_Click(object sender, System.EventArgs e)
		/// {
		/// 	if (started)
		/// 	{
		/// 		finished = true;
		/// 	}
		/// 	else
		/// 	{
		/// 		started = true;
		///
		/// 		imp = new Imap();
		///
		/// 		// Enable logging into a file.
		/// 		imp.Log.Filename = @"C:\Temp\log.txt";
		/// 		imp.Log.Enabled = true;
		/// 		imp.Log.Clear();
		///
		/// 		// Connect to the server and check if IDLE is supported.
		/// 		imp.Connect("mail.domain.com");
		/// 		if (imp.GetExtension("IDLE") == null)
		/// 		{
		/// 			MessageBox.Show("IDLE not supported");
		/// 		}
		/// 		else
		/// 		{
		/// 			// Login and select inbox.
		/// 			imp.Login("jdoe", "secret");
		/// 			imp.SelectFolder("Inbox");
		///
		/// 			// Attach event handlers.
		/// 			imp.Idling += new ImapIdlingEventHandler(imp_Idling);
		/// 			imp.MessageStatus +=new ImapMessageStatusEventHandler(imp_MessageStatus);
		///
		/// 			button1.Text = "Stop idle";
		///
		/// 			// Go idle. This call will block until imp.StopIdle()
		/// 			// is called from elsewhere.
		/// 			imp.Idle();
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		imp.Disconnect();
		///
		/// 		started = false;
		/// 		finished = false;
		/// 	}
		/// }
		///
		/// // Finish idling if the user closes the application.
		/// // To make this method work, attach it to Closing event of the form.
		/// private void Form1_Closing(object sender,
		/// 	System.ComponentModel.CancelEventArgs e)
		/// {
		/// 	if (imp != null &amp;&amp; imp.IsBusy)
		/// 	{
		/// 		imp.StopIdle();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' Put the code below inside your class.
		///
		/// ' Imap object declared global because it's accessed from several methods.
		/// Dim imp As Imap = Nothing
		///
		/// Dim finished As Boolean = False
		/// Dim started As Boolean = False
		///
		/// ' Idling event is used to keep UI responsive and stop idling is desired.
		/// Private Sub imp_Idling(ByVal sender As Object, ByVal e As ImapIdlingEventArgs)
		/// 	Application.DoEvents()
		/// 	If finished Then
		/// 		CType(sender, Imap).StopIdle()
		/// 		button1.Text = "Go idle"
		/// 	End If
		/// End Sub
		///
		/// ' Monitor folder changes and save them in the log file.
		/// Private Sub imp_MessageStatus(ByVal sender As Object, ByVal e As ImapMessageStatusEventArgs)
		/// 	CType(sender, Imap).Log.WriteLine("Got " &amp; e.StatusID &amp; " status update")
		/// End Sub
		///
		/// ' Start/stop idling.
		/// ' Add button1 on the form to make this sample working.
		/// Private Sub button1_Click(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	If started Then
		/// 		finished = True
		/// 	Else
		/// 		started = True
		///
		/// 		imp = New Imap
		///
		/// 		' Enable logging into a file.
		/// 		imp.Log.Filename = "C:\Temp\log.txt"
		/// 		imp.Log.Enabled = True
		/// 		imp.Log.Clear()
		///
		/// 		' Connect to the server and check if IDLE is supported.
		/// 		imp.Connect("mail.domain.com")
		/// 		If imp.GetExtension("IDLE") Is Nothing Then
		/// 			MessageBox.Show("IDLE not supported")
		/// 		Else
		/// 			' Login and select inbox.
		/// 			imp.Login("jdoe", "secret")
		/// 			imp.SelectFolder("Inbox")
		///
		/// 			' Attach event handlers.
		/// 			AddHandler imp.Idling, AddressOf imp_Idling
		/// 			AddHandler imp.MessageStatus, AddressOf imp_MessageStatus
		///
		/// 			button1.Text = "Stop idle"
		///
		/// 			' Go idle. This call will block until imp.StopIdle()
		/// 			' is called from elsewhere.
		/// 			imp.Idle()
		/// 		End If
		///
		/// 		' Disconnect from the server.
		/// 		imp.Disconnect()
		///
		/// 		started = False
		/// 		finished = False
		/// 	End If
		/// End Sub
		///
		/// ' Finish idling if the user closes the application.
		/// ' To make this method work, attach it to Closing event of the form.
		/// Private Sub Form1_Closing(ByVal sender As Object, _
		/// 	ByVal e As System.ComponentModel.CancelEventArgs)
		/// 	If Not imp Is Nothing And imp.IsBusy Then
		/// 		imp.StopIdle()
		/// 	End If
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06000DCC RID: 3532 RVA: 0x000343C6 File Offset: 0x000333C6
		public bool Idle()
		{
			return this.v.f(true);
		}

		/// <summary>
		/// Begins an asynchronous request for starting idling mode.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Idle" />
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous idle process.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.ImapMail.Imap.Idle" />. However, unlike <see cref="M:MailBee.ImapMail.Imap.Idle" />,
		/// using <see cref="M:MailBee.ImapMail.Imap.BeginIdle(System.AsyncCallback,System.Object)" /> method usually does not require
		/// subscribing to <see cref="E:MailBee.ImapMail.Imap.Idling" /> event because <see cref="M:MailBee.ImapMail.Imap.BeginIdle(System.AsyncCallback,System.Object)" /> does not block and the application
		/// can use other techniques to keep UI responsive during idling.</remarks>
		/// <example>
		/// This WinForms sample is an asynchronous version of the sample listed in <see cref="M:MailBee.ImapMail.Imap.Idle" /> method documentation.
		/// <see cref="E:MailBee.ImapMail.Imap.Idling" /> event is not used but UI still does not freeze during idling.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// // Put the code below inside your class.
		///
		/// // Imap object declared global because it's accessed from several methods.
		/// Imap imp = null;
		///
		/// bool started = false;
		///
		/// // Monitor folder changes and save them in the log file.
		/// private void imp_MessageStatus(object sender, ImapMessageStatusEventArgs e)
		/// {
		/// 	((Imap)sender).Log.WriteLine("Got " + e.StatusID + " status update");
		/// }
		///
		/// // Start/stop idling.
		/// // Add button1 on the form to make this sample working.
		/// private void button1_Click(object sender, System.EventArgs e)
		/// {
		/// 	if (started)
		/// 	{
		/// 		// Stop idling.
		/// 		imp.StopIdle();
		/// 		imp.EndIdle();
		///
		/// 		// Disconnect from the server and revert to the original state.
		/// 		imp.Disconnect();
		/// 		button1.Text = "Go idle";
		/// 		started = false;
		/// 	}
		/// 	else
		/// 	{
		/// 		started = true;
		///
		/// 		imp = new Imap();
		///
		/// 		// Enable logging into a file.
		/// 		imp.Log.Filename = @"C:\Temp\log.txt";
		/// 		imp.Log.Enabled = true;
		/// 		imp.Log.Clear();
		///
		/// 		// Connect to the server and check if IDLE is supported.
		/// 		imp.Connect("mail.domain.com");
		/// 		if (imp.GetExtension("IDLE") == null)
		/// 		{
		/// 			MessageBox.Show("IDLE not supported");
		/// 			imp.Disconnect();
		/// 			started = false;
		/// 		}
		/// 		else
		/// 		{
		/// 			// Login and select inbox.
		/// 			imp.Login("jdoe", "secret");
		/// 			imp.SelectFolder("Inbox");
		///
		/// 			// Attach event handler.
		/// 			imp.MessageStatus +=new ImapMessageStatusEventHandler(imp_MessageStatus);
		///
		/// 			button1.Text = "Stop idle";
		///
		/// 			// Go idle in the background.
		/// 			imp.BeginIdle(null, null);
		/// 		}
		/// 	}
		/// }
		///
		/// // Finish idling if the user closes the application.
		/// // To make this method work, attach it to Closing event of the form.
		/// private void Form1_Closing(object sender,
		/// 	System.ComponentModel.CancelEventArgs e)
		/// {
		/// 	if (imp != null &amp;&amp; imp.IsBusy)
		/// 	{
		/// 		imp.StopIdle();
		/// 		imp.EndIdle();
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// ' Put the code below inside your class.
		///
		/// ' Imap object declared global because it's accessed from several methods.
		/// Dim imp As Imap = Nothing
		///
		/// Dim started As Boolean = False
		///
		/// ' Monitor folder changes and save them in the log file.
		/// Private Sub imp_MessageStatus(ByVal sender As Object, ByVal e As ImapMessageStatusEventArgs)
		/// 	CType(sender, Imap).Log.WriteLine("Got " &amp; e.StatusID &amp; " status update")
		/// End Sub
		///
		/// ' Start/stop idling.
		/// ' Add button1 on the form to make this sample working.
		/// Private Sub button1_Click(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	If started Then
		/// 		' Stop idling.
		/// 		imp.StopIdle()
		/// 		imp.EndIdle()
		///
		/// 		' Disconnect from the server and revert to the original state.
		/// 		imp.Disconnect()
		/// 		button1.Text = "Go idle"
		/// 		started = False
		/// 	Else
		/// 		started = True
		///
		/// 		imp = New Imap
		///
		/// 		' Enable logging into a file.
		/// 		imp.Log.Filename = "C:\Temp\log.txt"
		/// 		imp.Log.Enabled = True
		/// 		imp.Log.Clear()
		///
		/// 		' Connect to the server and check if IDLE is supported.
		/// 		imp.Connect("mail.domain.com")
		/// 		If imp.GetExtension("IDLE") Is Nothing Then
		/// 			MsgBox("IDLE not supported")
		/// 			imp.Disconnect()
		/// 			started = False
		/// 		Else
		/// 			' Login and select inbox.
		/// 			imp.Login("jdoe", "secret")
		/// 			imp.SelectFolder("Inbox")
		///
		/// 			' Attach event handler.
		/// 			AddHandler imp.MessageStatus, AddressOf imp_MessageStatus
		///
		/// 			button1.Text = "Stop idle"
		///
		/// 			' Go idle in the background.
		/// 			imp.BeginIdle(Nothing, Nothing)
		/// 		End If
		/// 	End If
		/// End Sub
		///
		/// ' Finish idling if the user closes the application.
		/// ' To make this method work, attach it to Closing event of the form.
		/// Private Sub Form1_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs)
		/// 	If Not imp Is Nothing And imp.IsBusy Then
		/// 		imp.StopIdle()
		/// 		imp.EndIdle()
		/// 		imp.Disconnect()
		/// 	End If
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06000DCD RID: 3533 RVA: 0x000343D4 File Offset: 0x000333D4
		[Obsolete("This method is obsolete in .NET 4.5+. Use IdleAsync instead.")]
		public IAsyncResult BeginIdle(AsyncCallback callback, object state)
		{
			return this.v.a(callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for idling termination.
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginIdle(System.AsyncCallback,System.Object)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.StopIdle" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.ImapMail.Imap.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>Because idling is multi-step process (requesting idle, idling, requesting for idling termination),
		/// <see cref="M:MailBee.ImapMail.Imap.EndIdle" /> call must be prepended with <see cref="M:MailBee.ImapMail.Imap.StopIdle" /> call which initiates request to
		/// terminate idling. Thus, <see cref="M:MailBee.ImapMail.Imap.EndIdle" /> itself finishes not idling itself (initiated with <see cref="M:MailBee.ImapMail.Imap.BeginIdle(System.AsyncCallback,System.Object)" />)
		/// but idling termination (IMAP4's DONE command, initiated with <see cref="M:MailBee.ImapMail.Imap.StopIdle" /> method).</remarks>
		// Token: 0x06000DCE RID: 3534 RVA: 0x000343E3 File Offset: 0x000333E3
		public bool EndIdle()
		{
			return this.v.am();
		}

		/// <summary>
		/// Notifies MailBee to terminate idling when appropriate.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Idle" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginIdle(System.AsyncCallback,System.Object)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.EndIdle" />
		/// </summary>
		/// <remarks>
		/// <para>Calling this method does not have immediate effect (although the method itself returns control instantly).
		/// It just notifies MailBee to start IDLE DONE procedure when finished processing the current responses.</para>
		/// <para>Calling this method when the component is not idling does nothing.</para></remarks>
		// Token: 0x06000DCF RID: 3535 RVA: 0x000343F0 File Offset: 0x000333F0
		public void StopIdle()
		{
			this.v.ad();
		}

		/// <summary>
		/// Gets if the component is in IDLE state.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Idle" />
		/// </summary>
		/// <value><b>true</b> if the component is passively waiting/receiving/processing responses from the server
		/// and not sending any commands to the server.</value>
		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x000343FD File Offset: 0x000333FD
		public bool IsIdle
		{
			get
			{
				return this.v.aa();
			}
		}

		/// <summary>
		/// Indicates if a folder is currently selected in the mail account.
		/// </summary>
		/// <value><b>true</b> if a folder has already been selected; otherwise, <b>false</b>.</value>
		/// <remarks>
		/// Many methods of the <see cref="T:MailBee.ImapMail.Imap" /> component require a folder be selected in order to perform successfully.
		/// To select a folder, the developer can use <see cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" /> or <see cref="M:MailBee.ImapMail.Imap.ExamineFolder(System.String)" />
		/// methods. An IMAP4 mail account is guaranteed to contain at least "Inbox" folder.</remarks>
		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x0003440A File Offset: 0x0003340A
		public bool IsFolderSelected
		{
			get
			{
				return this.v.al();
			}
		}

		/// <summary>
		/// Gets the number of messages in the currently selected folder.
		/// </summary>
		/// <value>The integer value containing the number of messages in the currently selected folder, or 0 if no folder is selected.</value>
		/// <remarks>Ordinal message number of the first message in a folder is 1 (not 0).
		/// Ordinal message number of the last message in a folder is <see cref="P:MailBee.ImapMail.Imap.MessageCount" />.</remarks>
		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x00034417 File Offset: 0x00033417
		public int MessageCount
		{
			get
			{
				return this.v.o();
			}
		}

		/// <summary>
		/// Gets the number of recent messages in the currently selected folder.
		/// </summary>
		/// <value>The integer value containing the number of messages having "\Recent" flag
		/// in the currently selected folder, or 0 if no folder is selected.</value>
		/// <remarks>
		/// <para>"\Recent" flag indicates a message is "recently" arrived in the folder.
		/// This session is the first session to have been notified about this message;
		/// if the session is read-write (the folder was selected using <see cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" /> method),
		/// subsequent sessions will not see "\Recent" set for this message. This flag can not be altered by the client.</para>
		/// <para>If it is not possible to determine whether or not this session is the first session to be notified about a message,
		/// then that message SHOULD be considered recent.</para>
		/// <para>If multiple connections have the same folder selected simultaneously,
		/// it is undefined which of these connections will see newly-arrived messages with "\Recent" set
		/// and which will see it without "\Recent" set.</para>
		/// <para>To prevent messages from loosing "\Recent" flag (i.e. to monitor a folder keeping its state unchanged), the developer
		/// should select a folder using <see cref="M:MailBee.ImapMail.Imap.ExamineFolder(System.String)" /> method instead of <see cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" />.</para>
		/// </remarks>
		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x00034424 File Offset: 0x00033424
		public int RecentCount
		{
			get
			{
				return this.v.w();
			}
		}

		/// <summary>
		/// Gets the ordinal message number of the first message which does not have "\Seen" flag set.
		/// </summary>
		/// <value>The integer value containing one-based message number of the first unseen message in the currently selected folder,
		/// or 0 if there are no unseen messages in the folder or no folder is selected.</value>
		/// <remarks>
		/// <para>Messages can be flagged with "\Seen" tag when they are downloaded completely, see <see cref="P:MailBee.ImapMail.Imap.SetSeenForEntireMessages" /> property on how to enable this.</para>
		/// <note>If the folder was selected in read-only mode (e.g. using <see cref="M:MailBee.ImapMail.Imap.ExamineFolder(System.String)" /> method), the message flags will NOT be affected
		/// under any circumstances.</note>
		/// </remarks>
		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x00034431 File Offset: 0x00033431
		public int Unseen
		{
			get
			{
				return this.v.ac();
			}
		}

		/// <summary>
		/// Gets the UIDVALIDITY value of the currently selected folder.
		/// </summary>
		/// <value>A 32-bit positive value containing the UIDVALIDITY of the currently selected folder,
		/// or 0 if no folder is selected.</value>
		/// <remarks>
		/// <para>
		/// If UIDs from an earlier session fail to persist in this session,
		/// the UIDVALIDITY value MUST be greater than the one used in the earlier session.
		/// </para>
		/// <para>Thus, the client should remember <see cref="P:MailBee.ImapMail.Imap.UidValidity" /> value of each folder and compare
		/// the saved value and new value on next session. If new value is larger, it means the mail server is
		/// not capable of keeping UIDs unchanged between sessions. In this case, the client cannot make any assumptions
		/// that UIDs obtained during the previous session correspond to UIDs of the same messages on this session.</para>
		/// <para>Nowadays, IMAP4 servers which fail to persist UIDs between session are very uncommon, and the UIDVALIDITY value is usually the same accross sessions.
		/// Nevertheless, the client should still check
		/// the UIDVALIDITY value due to the following reason: if, between two sessions, the folder was deleted and the folder with the same
		/// name was recreated, and this new folder was filled with some mails, their UIDs may coincide with UIDs
		/// of the messages in the original folder (which is now deleted). To avoid confusion,
		/// the application should check if UIDVALIDITY had changed.</para>
		/// </remarks>
		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x0003443E File Offset: 0x0003343E
		public long UidValidity
		{
			get
			{
				return this.v.ag();
			}
		}

		/// <summary>
		/// Gets the UID to be assigned to the next message in the currently selected folder.
		/// <seealso cref="T:MailBee.ImapMail.FolderStatus" />
		/// </summary>
		/// <value>A 32-bit positive value containing the UIDNEXT of the currently selected folder,
		/// or 0 if it's not available or no folder is selected.</value>
		/// <remarks>
		/// This value, if available, allows the application to predict the UID value
		/// that will be assigned to a new message in the folder.
		/// <para>For instance, if the application is
		/// going to upload a message into the folder and wants to know the UID assigned to this message,
		/// it can obtain this information passing <see cref="T:MailBee.ImapMail.UidPlusResult" /> object as <i>result</i>
		/// parameter of <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method.</para>
		/// <para>However, if the server does not support UIDPLUS extension, this won't work.
		/// If the server lacks UIDPLUS support, the application can query <see cref="P:MailBee.ImapMail.Imap.UidNext" />
		/// before making upload. If it's non-zero, this will be a value of UID to be assigned to the uploaded message.</para>
		/// <note><see cref="P:MailBee.ImapMail.Imap.UidNext" /> value is updated ONLY when a folder gets selected. Thus, if any messages arrived
		/// into the folder after it was selected, <see cref="P:MailBee.ImapMail.Imap.UidNext" /> won't reflect the next UID value any longer.
		/// To request the current UIDNEXT value explicitly, the application should obtain the current <see cref="T:MailBee.ImapMail.FolderStatus" />
		/// of the folder using <see cref="M:MailBee.ImapMail.Imap.GetFolderStatus(System.String)" /> method. This approach also has another advantage:
		/// some servers do not report UIDNEXT value on folder selection but they always report it when folder status is requested.
		/// </note>
		/// </remarks>
		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x0003444B File Offset: 0x0003344B
		public long UidNext
		{
			get
			{
				return this.v.m();
			}
		}

		/// <summary>
		/// Gets the flags that are applicable for the currently selected folder.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.ImapMail.MessageFlagSet" /> object representing
		/// the flags that are applicable for the currently selected folder.</value>
		/// <remarks>
		/// <para>
		/// If the folder is selected, the flag list contains the system-defined flags at
		/// a minimum (except "\Recent" flag which cannot be edited by the client). Typically,
		/// the following flags are returned: "\Answered", "\Flagged", "\Deleted", "\Seen", "\Draft".
		/// Also, this list may contain other flags specific to certain servers (like "$Spam", "$Personal", etc).
		/// </para>
		/// <para>If no folder is selected, the flag list will be empty.</para>
		/// <para>To access the flag list as a string, the developer can use <see cref="M:MailBee.ImapMail.MessageFlagSet.ToString" />
		/// method. To access the system-defined flags of the flag list, the <see cref="P:MailBee.ImapMail.MessageFlagSet.SystemFlags" />
		/// property can be used.</para>
		/// </remarks>
		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x00034458 File Offset: 0x00033458
		public MessageFlagSet Flags
		{
			get
			{
				return this.v.x();
			}
		}

		/// <summary>
		/// Gets the flags the client can change permanently.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.ImapMail.MessageFlagSet" /> object representing
		/// the currently selected folder flags that can changed by the client permanently.</value>
		/// <remarks>
		/// Any flags that are in the <see cref="P:MailBee.ImapMail.Imap.Flags" /> but not in the <see cref="P:MailBee.ImapMail.Imap.PermanentFlags" />,
		/// can not be set permanently (i.e. across sessions). If the client attempts to store a flag that is not in
		/// the <see cref="P:MailBee.ImapMail.Imap.PermanentFlags" /> list, the server will either ignore the change or store the
		/// state change for the remainder of the current session only. The <see cref="P:MailBee.ImapMail.Imap.PermanentFlags" /> list can also
		/// include the special flag "\*" (<see cref="F:MailBee.ImapMail.SystemMessageFlags.CanCreate" />), which indicates that
		/// it is possible to create new flags by attempting to apply those flags to the messages in the folder.
		/// </remarks>
		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x00034465 File Offset: 0x00033465
		public MessageFlagSet PermanentFlags
		{
			get
			{
				return this.v.af();
			}
		}

		/// <summary>
		/// Gets or sets whether MailBee should automatically encode folder names with UTF-7 Modified encoding.
		/// <seealso cref="P:MailBee.ImapMail.Folder.RawName" />
		/// <seealso cref="P:MailBee.ImapMail.FolderStatus.RawFolderName" />
		/// <seealso cref="M:MailBee.ImapMail.ImapUtils.FromUtf7String(System.String)" />
		/// <seealso cref="M:MailBee.ImapMail.ImapUtils.ToUtf7String(System.String)" />
		/// </summary>
		/// <value>If <b>true</b>, any method of <see cref="T:MailBee.ImapMail.Imap" /> component which can send requests
		/// containing folder names will automatically apply UTF-7 Modified transformation to these
		/// names; otherwise, MailBee will leave folder names intact. The default value is <b>true</b>.</value>
		/// <remarks>The developer might need to disable automatic UTF-7 Modified transformations when working
		/// with folders whose names do not comply with IMAP4 naming convention which requires non-ASCII characters
		/// be encoded with UTF-7M. In this case, the developer can use <see cref="P:MailBee.ImapMail.Folder.RawName" /> and <see cref="P:MailBee.ImapMail.FolderStatus.RawFolderName" />
		/// instead of <see cref="P:MailBee.ImapMail.Folder.Name" /> and <see cref="P:MailBee.ImapMail.FolderStatus.FolderName" /> when passing folder name to the <see cref="T:MailBee.ImapMail.Imap" /> class method,
		/// or <see cref="M:MailBee.ImapMail.ImapUtils.ToUtf7String(System.String)" /> and <see cref="M:MailBee.ImapMail.ImapUtils.FromUtf7String(System.String)" /> methods to manually perform UTF-7M transformations when desired.</remarks>
		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x00034472 File Offset: 0x00033472
		// (set) Token: 0x06000DDA RID: 3546 RVA: 0x0003447F File Offset: 0x0003347F
		public bool Utf7EncodeFolderNames
		{
			get
			{
				return this.v.an();
			}
			set
			{
				this.v.h(value);
			}
		}

		/// <summary>
		/// Gets or sets whether to use XLIST extension which allows the application to detect special folders like
		/// Sent, Drafts, Trash.
		/// </summary>
		/// <value>If <b>true</b>, MailBee will issue XLIST command instead of LIST when the application calls
		/// <see cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean,System.String,System.String)" /> method. If <b>false</b>, regular LIST command will be used (no flags denoting special folders will be available).
		/// The default value is <b>true</b> if the server supports XLIST.</value>
		/// <remarks>
		/// <para>Even if you set this property to <b>true</b>, it may still return <b>false</b> if the server does not support XLIST.
		/// Usually, you do not need to set it explicitly as MailBee will set it to <b>true</b>
		/// automatically if the server supports XLIST. MailBee reads the IMAP capabilities at the moment of connecting to the server (in some cases, it can re-read the capabilities
		/// later but this does not affect XLIST extension). It's safe to assume that once <see cref="M:MailBee.ImapMail.Imap.Connect(System.String,System.Int32,System.Net.Sockets.Socket,System.Net.EndPoint)" /> method finished, you can
		/// examine the value of <see cref="P:MailBee.ImapMail.Imap.UseXList" /> property to determine if the server supports well-known folder types.</para>
		/// <para>If you want to disable using XLIST, keep in mind that MailBee automatically sets this property to match the server capabilities when it encounters XLIST support in the server response (usually, during login),
		/// so you'll need to set it AFTER you logged in. For instance, just before <see cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean,System.String,System.String)" /> call.</para>
		/// <para>When <see cref="P:MailBee.ImapMail.Imap.UseXList" /> is <b>true</b>, and you called <see cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean,System.String,System.String)" /> method specifying <i>subscribedOnly</i>=<b>false</b>,
		/// you can then examine <see cref="P:MailBee.ImapMail.Folder.Flags" /> property of each <see cref="T:MailBee.ImapMail.Folder" /> object in the retured collection for extra flags,
		/// like <see cref="F:MailBee.ImapMail.FolderFlags.Drafts" /> or <see cref="F:MailBee.ImapMail.FolderFlags.Inbox" />.</para>
		/// <para>A better alternative to XLIST is SPECIAL-USE extension. If it's supported by the server, extended flags will be returned by the regular LIST command.
		/// Gmail supports both XLIST and SPECIAL-USE (although SPECIAL-USE does not appear in its CAPABILITITES list).</para>
		/// <note>
		/// <para>XLIST extension provides XLIST version of LIST command but no XLSUB command (LSUB lists subscribed-only folders).
		/// Thus, it's not possible to get extended flags only for subscribed folders,
		/// XLIST extension has no effect when you call <see cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean)" /> method passing <i>subscribedOnly</i> as <b>true</b>.</para>
		/// <para>However, this can be different with SPECIAL-USE capable servers and Gmail. Gmail provides extended folder flags for all commands: LIST, LSUB, XLIST.
		/// Most SPECIAL-USE capable servers support extended flags for both LIST and LSUB (although SPECIAL-USE RFC document requires this only for LIST).</para>
		/// </note>
		/// <para>With Gmail, as it in fact supports SPECIAL-USE, you can even set <see cref="P:MailBee.ImapMail.Imap.UseXList" />
		/// to <b>false</b> and still get all the flags. Small differences between LIST and XLIST output still exist in Gmail
		/// at the moment of writing (e.g. XLIST provides localized INBOX name
		/// when Gmail interface is not English while LIST always returns "INBOX").</para>
		/// </remarks>
		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x0003448D File Offset: 0x0003348D
		// (set) Token: 0x06000DDC RID: 3548 RVA: 0x0003449A File Offset: 0x0003349A
		public bool UseXList
		{
			get
			{
				return this.v.n();
			}
			set
			{
				this.v.c(value);
			}
		}

		/// <summary>
		/// Specifies if MailBee should also set SEEN flag when downloading entire messages.
		/// </summary>
		/// <value><b>true</b> if MailBee also sets SEEN flags when downloading entire messages; <b>false</b> if MailBee
		/// does not change message flags on downloading entire messages. The default value is <b>false</b>.</value>
		/// <remarks>By default, MailBee won't set SEEN flag when downloading a message. You can override this behavior with this property.
		/// <note>This property affects only <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessage(System.Int64,System.Boolean)" /> and <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessages(System.String,System.Boolean)" /> methods.
		/// Methods like <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32)" /> do not depend on this property and provide their own means
		/// of controlling whether to set SEEN flag or not.</note>
		/// </remarks>
		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x000344A8 File Offset: 0x000334A8
		// (set) Token: 0x06000DDE RID: 3550 RVA: 0x000344B0 File Offset: 0x000334B0
		public bool SetSeenForEntireMessages
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		/// <summary>
		/// Gets or sets whether MailBee should save currently downloaded envelopes in <see cref="P:MailBee.ImapMail.Imap.LastDownloadedEnvelopes" /> property.
		/// <seealso cref="P:MailBee.ImapMail.Imap.LastDownloadedEnvelopes" />
		/// </summary>
		/// <value>If <b>true</b>, any method of <see cref="T:MailBee.ImapMail.Imap" /> component which receives FETCH responses from the server
		/// (like <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />, <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessages(System.String,System.Boolean)" />, <see cref="M:MailBee.ImapMail.Imap.GetFolderSize" />, etc) will populate
		/// <see cref="P:MailBee.ImapMail.Imap.LastDownloadedEnvelopes" /> collection with <see cref="T:MailBee.ImapMail.Envelope" /> objects received and parsed during the method execution;
		/// if <b>false</b>, <see cref="P:MailBee.ImapMail.Imap.LastDownloadedEnvelopes" /> property will always return a null reference (<b>Nothing</b> in Visual Basic).
		/// The default value is <b>false</b>.</value>
		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x000344B9 File Offset: 0x000334B9
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x000344C6 File Offset: 0x000334C6
		public bool EnableLastDownloaded
		{
			get
			{
				return this.v.r();
			}
			set
			{
				this.v.d(value);
			}
		}

		/// <summary>
		/// Gets the collection of the envelopes downloaded to the current moment.
		/// <seealso cref="P:MailBee.ImapMail.Imap.EnableLastDownloaded" />
		/// </summary>
		/// <value>A reference to the collection of the envelopes downloaded to the current moment
		/// by the corresponding method of <see cref="T:MailBee.ImapMail.Imap" /> component, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if <see cref="P:MailBee.ImapMail.Imap.EnableLastDownloaded" /> is <b>false</b> or no method receiving envelopes has already been called
		/// (or if such method failed prior to starting receiving envelopes).</value>
		/// <remarks>
		/// <note>This is an advanced property which serves special purposes. It's activated via setting
		/// <see cref="P:MailBee.ImapMail.Imap.EnableLastDownloaded" /> prior to calling a method which requests envelopes from the server.</note>
		/// <para>This property can be used to get downloaded envelopes in the case if the
		/// corresponding method failed. <see cref="T:MailBee.ImapMail.Imap" /> methods throw an exception or return
		/// a null reference on failure. Sometimes, however, the developer still wishes to get envelopes which
		/// had already been received to the moment of failure (for instance, if 100 envelopes had been received
		/// and error occured for envelope #101). In this case, the developer can use this property to get envelopes
		/// which had already been received and parsed to the moment of the failure.</para>
		/// <para>When this collection is not needed any longer, the developer should set <see cref="P:MailBee.ImapMail.Imap.EnableLastDownloaded" />
		/// to <b>false</b> to free the resources. Also, <see cref="P:MailBee.ImapMail.Imap.LastDownloadedEnvelopes" /> will be reset to a null reference
		/// with a new call of any method requesting envelopes from the server.</para>
		/// </remarks>
		/// <example>
		/// <para>This sample demonstrates reliable approach to downloading messages from an IMAP4 account.
		/// The code tolerates disconnections and other errors which may occur during downloading messages.
		/// If any problem occurs, the code reconnects to the server if needed and attempts to download the
		/// remaining messages (already downloaded messages are not downloaded again, however).
		/// Also, the code execution won't end up in an endless loop in the case of permanent errors
		/// (if no messages had been downloaded at all, the code won't try again).</para>
		/// <para>To simulate connection drops during the IMAP4 session, the code suddenly closes the connection
		/// during getting message data from the server.</para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static int  traffic;
		/// 	static bool downloadingEnvelopes;
		///
		/// 	// We use Imap.DataReceived event to simulate connection drop during
		/// 	// getting message data from the server. We do this through closing
		/// 	// the connection after 50000 bytes of message data has been received from the
		/// 	// server. This may occur multiple times (for instance, if there is 1MB of mail
		/// 	// in the inbox, the connection will be dropped about 20 times).
		/// 	// If, however, there is a message larger than 50KB in the inbox, the download process
		/// 	// will stop because it would otherwise end up in an endless loop (because this code
		/// 	// always disconnects on getting 50-th KB of the data and it would never have received
		/// 	// such message completely).
		/// 	static void imp_DataReceived(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		if (downloadingEnvelopes)
		/// 		{
		/// 			traffic += e.Data.Length;
		///
		/// 			// Increase 50000 to a larger value if you wish to test this code with
		/// 			// a mailbox containing large messages (larger than 50KB).
		/// 			if (traffic &gt; 50000)
		/// 			{
		/// 				((Imap)sender).Log.WriteLine("SIMULATE CONNECTION DROP");
		/// 				((Imap)sender).GetSocket().Close();
		/// 			}
		/// 		}
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Enable logging IMAP4 session into a file. Useful for troubleshooting.
		/// 		// Also, this log can be used to track the history of disconnections and
		/// 		// reconnections during downloading messages.
		/// 		imp.Log.Filename = @"C:\Temp\log.txt";
		/// 		imp.Log.Enabled = true;
		/// 		imp.Log.Clear();
		///
		/// 		// Attach to a DataReceived event which will be used for simulating
		/// 		// connection failures.
		/// 		imp.DataReceived += new DataTransferEventHandler(imp_DataReceived);
		///
		/// 		// Will set it to true once either everything has been downloaded
		/// 		// or a permanent error has occurred.
		/// 		bool finished = false;
		///
		/// 		// Remember UID of the last message which had already been downloaded.
		/// 		// After reconnecting, we'll download envelopes with UIDs larger than
		/// 		// lastUid. For the first time, set it to 0 (which is less than UID of
		/// 		// any message because minimum value of UID is 1).
		/// 		long lastUid = 0;
		///
		/// 		// We'll collect downloaded messages in this collection.
		/// 		EnvelopeCollection envs = new EnvelopeCollection();
		///
		/// 		// Because we catch exceptions in this code but still want to know
		/// 		// which error has occurred in the case of permanent failure, we remember
		/// 		// the reason of it.
		/// 		MailBeeException permanentException = null;
		///
		/// 		// Enable cache of envelopes downloaded during execution of the last method.
		/// 		imp.EnableLastDownloaded = true;
		///
		/// 		do
		/// 		{
		/// 			// Prevent connection drop simulation when not downloading messages.
		/// 			downloadingEnvelopes = false;
		///
		/// 			// Connect or reconnect to the server if required (and login/select inbox).
		/// 			if (!imp.IsConnected)
		/// 			{
		/// 				imp.Connect("mail.domain.com");
		/// 			}
		/// 			if (!imp.IsLoggedIn)
		/// 			{
		/// 				imp.Login("jdoe", "secret");
		/// 			}
		/// 			if (!imp.IsFolderSelected)
		/// 			{
		/// 				imp.SelectFolder("INBOX");
		/// 			}
		///
		/// 			traffic = 0;
		///
		/// 			try
		/// 			{
		/// 				// Enable connection drop simulation.
		/// 				downloadingEnvelopes = true;
		///
		/// 				// Download the remaining messages.
		/// 				imp.DownloadEnvelopes((lastUid + 1).ToString() + ":*", true, EnvelopeParts.MessagePreview, -1);
		///
		/// 				// Disable connection drop simulation.
		/// 				downloadingEnvelopes = false;
		///
		/// 				// All's done.
		/// 				envs.Add(imp.LastDownloadedEnvelopes);
		/// 				finished = true;
		/// 			}
		/// 			catch (MailBeeException e)
		/// 			{
		/// 				downloadingEnvelopes = false;
		///
		/// 				if (imp.LastDownloadedEnvelopes == null ||
		/// 					imp.LastDownloadedEnvelopes.Count == 0)
		/// 				{
		/// 					// Haven't got any messages. Assume this is permanent error
		/// 					// (otherwise, we could get endless loop).
		/// 					finished = true;
		/// 					permanentException = e;
		/// 				}
		/// 				else
		/// 				{
		/// 					// Error has occurred but some envelopes have still been
		/// 					// downloaded. We'll proceed with getting the rest of messages.
		/// 					envs.Add(imp.LastDownloadedEnvelopes);
		///
		/// 					// Get last UID from the value of UID of the last downloaded message.
		/// 					lastUid = imp.LastDownloadedEnvelopes[imp.LastDownloadedEnvelopes.Count - 1].Uid;
		/// 				}
		/// 			}
		/// 		} while (!finished);
		///
		/// 		// Clear and disable the cache of the last downloaded envelopes.
		/// 		imp.EnableLastDownloaded = false;
		///
		/// 		if (imp.IsConnected)
		/// 		{
		/// 			// Attempt to disconnect (we need to catch MailBeeSocketObjectDisposedException
		/// 			// here because we simulated connection drop bypassing MailBee (using Socket.Close()
		/// 			// method) and Imap.IsConnected could remain true). In real world apps, this
		/// 			// is not required and Imap.IsConnected always reflects the actual state of
		/// 			// the connection.
		/// 			try
		/// 			{
		/// 				imp.Disconnect();
		/// 			}
		/// 			catch (MailBeeSocketObjectDisposedException) {}
		/// 		}
		///
		/// 		// Display UIDs of the downloaded messages.
		/// 		foreach (Envelope env in envs)
		/// 		{
		/// 			Console.Write(env.Uid + " ");
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Class Sample
		/// 	Shared traffic As Integer
		/// 	Shared downloadingEnvelopes As Boolean
		///
		/// 	' We use Imap.DataReceived event to simulate connection drop during
		/// 	' getting message data from the server. We do this through closing
		/// 	' the connection after 50000 bytes of message data has been received from the
		/// 	' server. This may occur multiple times (for instance, if there is 1MB of mail
		/// 	' in the inbox, the connection will be dropped about 20 times).
		/// 	' If, however, there is a message larger than 50KB in the inbox, the download process
		/// 	' will stop because it would otherwise end up in an endless loop (because this code
		/// 	' always disconnects on getting 50-th KB of the data and it would never have received
		/// 	' such message completely).
		/// 	Shared Sub imp_DataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		If downloadingEnvelopes Then
		/// 			traffic += e.Data.Length
		///
		/// 			' Increase 50000 to a larger value if you wish to test this code with
		/// 			' a mailbox containing large messages (larger than 50KB).
		/// 			If traffic &gt; 50000 Then
		/// 				CType(sender, Imap).Log.WriteLine("SIMULATE CONNECTION DROP")
		/// 				CType(sender, Imap).GetSocket().Close()
		/// 			End If
		/// 		End If
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim imp As Imap = New Imap
		///
		/// 		' Enable logging IMAP4 session into a file. Useful for troubleshooting.
		/// 		' Also, this log can be used to track the history of disconnections and
		/// 		' reconnections during downloading messages.
		/// 		imp.Log.Filename = "C:\Temp\log.txt"
		/// 		imp.Log.Enabled = True
		/// 		imp.Log.Clear()
		///
		/// 		' Attach to a DataReceived event which will be used for simulating
		/// 		' connection failures.
		/// 		AddHandler imp.DataReceived, AddressOf imp_DataReceived
		///
		/// 		' Will set it to true once either everything has been downloaded
		/// 		' or a permanent error has occurred.
		/// 		Dim finished As Boolean = False
		///
		/// 		' Remember UID of the last message which had already been downloaded.
		/// 		' After reconnecting, we'll download envelopes with UIDs larger than
		/// 		' lastUid. For the first time, set it to 0 (which is less than UID of
		/// 		' any message because minimum value of UID is 1).
		/// 		Dim lastUid As Long = 0
		///
		/// 		' We'll collect downloaded messages in this collection.
		/// 		Dim envs As EnvelopeCollection = New EnvelopeCollection
		///
		/// 		' Because we catch exceptions in this code but still want to know
		/// 		' which error has occurred in the case of permanent failure, we remember
		/// 		' the reason of it.
		/// 		Dim permanentException As MailBeeException = Nothing
		///
		/// 		' Enable cache of envelopes downloaded during execution of the last method.
		/// 		imp.EnableLastDownloaded = True
		///
		/// 		Do
		/// 			' Prevent connection drop simulation when not downloading messages.
		/// 			downloadingEnvelopes = False
		///
		/// 			' Connect or reconnect to the server if required (and login/select inbox).
		/// 			If Not imp.IsConnected Then
		/// 				imp.Connect("mail.domain.com")
		/// 			End If
		/// 			If Not imp.IsLoggedIn Then
		/// 				imp.Login("jdoe", "secret")
		/// 			End If
		/// 			If Not imp.IsFolderSelected Then
		/// 				imp.SelectFolder("INBOX")
		/// 			End If
		///
		/// 			traffic = 0
		///
		/// 			Try
		/// 				' Enable connection drop simulation.
		/// 				downloadingEnvelopes = True
		///
		/// 				' Download the remaining messages.
		/// 				imp.DownloadEnvelopes((lastUid + 1).ToString() &amp; ":*", True, EnvelopeParts.MessagePreview, -1)
		///
		/// 				' Disable connection drop simulation.
		/// 				downloadingEnvelopes = False
		///
		/// 				' All's done.
		/// 				envs.Add(imp.LastDownloadedEnvelopes)
		/// 				finished = True
		/// 			Catch e As MailBeeException
		/// 				downloadingEnvelopes = False
		///
		/// 				If imp.LastDownloadedEnvelopes Is Nothing Or imp.LastDownloadedEnvelopes.Count = 0 Then
		/// 					' Haven't got any messages. Assume this is permanent error
		/// 					' (otherwise, we could get endless loop).
		/// 					finished = True
		/// 					permanentException = e
		/// 				Else
		/// 					' Error has occurred but some envelopes have still been
		/// 					' downloaded. We'll proceed with getting the rest of messages.
		/// 					envs.Add(imp.LastDownloadedEnvelopes)
		///
		/// 					' Get last UID from the value of UID of the last downloaded message.
		/// 					lastUid = imp.LastDownloadedEnvelopes(imp.LastDownloadedEnvelopes.Count - 1).Uid
		/// 				End If
		/// 			End Try
		/// 		Loop While Not finished
		///
		/// 		' Clear and disable the cache of the last downloaded envelopes.
		/// 		imp.EnableLastDownloaded = False
		///
		/// 		If imp.IsConnected Then
		/// 			' Attempt to disconnect (we need to catch MailBeeSocketObjectDisposedException
		/// 			' here because we simulated connection drop bypassing MailBee (using Socket.Close()
		/// 			' method) and Imap.IsConnected could remain true). In real world apps, this
		/// 			' is not required and Imap.IsConnected always reflects the actual state of
		/// 			' the connection.
		/// 			Try
		/// 				imp.Disconnect()
		/// 			Catch e As MailBeeSocketObjectDisposedException
		/// 			End Try
		/// 		End If
		///
		/// 		' Display UIDs of the downloaded messages.
		/// 		Dim env As Envelope
		/// 		For Each env In envs
		/// 			Console.Write(env.Uid &amp; " ")
		/// 		Next
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x000344D4 File Offset: 0x000334D4
		public EnvelopeCollection LastDownloadedEnvelopes
		{
			get
			{
				return this.v.ab();
			}
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x000344E1 File Offset: 0x000334E1
		private static void a(string A_0)
		{
			Global.a(typeof(Imap), A_0);
		}

		/// <summary>
		/// Downloads the specified message (entire message or message header only) from the specified folder on the server,
		/// in a single line of code.
		/// <seealso cref="M:MailBee.ImapMail.Imap.QuickDownloadMessages(System.String,System.String,System.String,System.String,System.Int32)" />
		/// </summary>
		/// <param name="serverName">The name or IP address of the IMAP4 server.</param>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="folderName">The full name of the folder to download the message from.</param>
		/// <param name="messageNumber">The ordinal position of the message in the folder, starting at 1 (can be negative, i.e. -1 denotes the last e-mail in the inbox).</param>
		/// <param name="bodyPreviewSize">Number of bytes of the message source body to download
		/// in addition to the message source header, or -1 to download the entire message,
		/// or 0 to download the message header only.</param>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessage" /> object containing the downloaded message.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred.</exception>
		/// <remarks>
		/// <para>This method does not delete any messages in the folder.</para>
		/// <para>An account on the mail server is guaranteed to contain at least "Inbox" folder.
		/// The "Inbox" name is case-sensitive ("Inbox", "inbox", and "INBOX" are equivalent). Other folder names, however,
		/// may be case-senstive depending on the server implementation.</para>
		/// <para>The common use of this method is to quickly receive the message when its index
		/// in the folder is already known. For instance, <see cref="M:MailBee.ImapMail.Imap.QuickDownloadMessages(System.String,System.String,System.String,System.String,System.Int32)" /> method was
		/// used to download headers for all messages in the folder and build the message list where
		/// the user can click a particular message to view it completely. Once the user selected
		/// the message to be viewed, the application passes its index in the message list as
		/// a value of <paramref name="messageNumber" /> parameter of <see cref="M:MailBee.ImapMail.Imap.QuickDownloadMessage(System.String,System.String,System.String,System.String,System.Int32,System.Int32)" /> method
		/// to download the selected message (if the message list index is zero-based, the developer
		/// should also add 1 to the <paramref name="messageNumber" /> value).</para>
		/// <note>Static methods still require the valid license key to be assigned to <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see>
		/// property (by either setting in in the code or in the config file such as app.config). All samples
		/// in MailBee documentation assume the license key is already set in the config file.</note>
		/// <para>This method is not async, it's recommended (and in case of UWP platform it's mandatory) to use sync methods like <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopesAsync(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32)" />.</para>
		/// </remarks>
		/// <example>
		/// <para>This sample partially downloads the first message in the inbox (the header and
		/// the first 1000 bytes of the message source body are downloaded), and displays preview of
		/// the plain-text body of the message. This may be useful if the entire message is very large,
		/// and the user wants to take a look at the beginning of the body text in order
		/// to decide whether to download the entire message.</para>
		/// <para>If the message has HTML part but does not have plain-text part, the plain-text version will be generated automatically.</para>
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = Imap.QuickDownloadMessage("mail.server.com", "login", "password", "Inbox", 1, 1000);
		/// msg.Parser.HtmlToPlainMode = HtmlToPlainAutoConvert.IfNoPlain;
		/// Console.WriteLine(msg.BodyPlainText);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As MailMessage = Imap.QuickDownloadMessage("mail.server.com", "login", "password", "Inbox", 1, 1000)
		/// msg.Parser.HtmlToPlainMode = HtmlToPlainAutoConvert.IfNoPlain
		/// Console.WriteLine(msg.BodyPlainText)
		/// </code>
		/// </example>
		// Token: 0x06000DE3 RID: 3555 RVA: 0x000344F4 File Offset: 0x000334F4
		public static MailMessage QuickDownloadMessage(string serverName, string accountName, string password, string folderName, int messageNumber, int bodyPreviewSize)
		{
			Imap.a(null);
			global::a.f.t t = new global::a.f.t(null, null, new Logger(null), 0);
			t.av().e(serverName);
			t.av().c(accountName);
			t.av().d(password);
			t.fy();
			t.fo();
			t.f(folderName, false);
			MailMessage mailMessage = t.b((long)messageNumber, false, bodyPreviewSize, false);
			t.fz(true);
			return mailMessage;
		}

		/// <summary>
		/// Completely downloads the specified message from the specified folder on the server,
		/// in a single line of code.
		/// <seealso cref="M:MailBee.ImapMail.Imap.QuickDownloadMessages(System.String,System.String,System.String,System.String,System.Int32)" />
		/// </summary>
		/// <param name="serverName">The name or IP address of the IMAP4 server.</param>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="folderName">The full name of the folder to download the message from.</param>
		/// <param name="messageNumber">The ordinal position of the message in the folder, starting at 1
		/// (can be negative, i.e. -1 denotes the last e-mail in the inbox).</param>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessage" /> object containing the downloaded message (including the header
		/// and all the body parts and attachments).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred.</exception>
		/// <remarks>
		/// <para>This method does not delete any messages in the folder.</para>
		/// <para>An account on the mail server is guaranteed to contain at least "Inbox" folder.
		/// The "Inbox" name is case-sensitive ("Inbox", "inbox", and "INBOX" are equivalent). Other folder names, however,
		/// may be case-senstive depending on the server implementation.</para>
		/// <para>The common use of this method is to quickly receive the message when its index
		/// in the folder is already known. For instance, <see cref="M:MailBee.ImapMail.Imap.QuickDownloadMessages(System.String,System.String,System.String,System.String,System.Int32)" /> method was
		/// used to download headers for all messages in the folder and build the message list where
		/// the user can click a particular message to view it completely. Once the user selected
		/// the message to be viewed, the application passes its index in the message list as
		/// a value of <paramref name="messageNumber" /> parameter of <see cref="M:MailBee.ImapMail.Imap.QuickDownloadMessage(System.String,System.String,System.String,System.String,System.Int32,System.Int32)" /> method
		/// to download the selected message (if the message list index is zero-based, the developer
		/// should also add 1 to the <paramref name="messageNumber" /> value).</para>
		/// <note>Static methods still require the valid license key be assigned to <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see>
		/// property (by either setting in in the code or in the config file such as app.config). All samples
		/// in MailBee documentation assume the license key is already set in the config file.</note>
		/// <para>This method is not async, it's recommended (and in case of UWP platform it's mandatory) to use sync methods like <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessageAsync(System.Int64,System.Boolean)" />.</para>
		/// </remarks>
		/// <example>This sample downloads the first message in the inbox and saves it as .EML file to disk.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = Imap.QuickDownloadMessage("imap.domain.com",
		/// 	"login@domain.com", "password", "Inbox", 1);
		/// msg.SaveMessage(@"C:\Temp\message.eml");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As MailMessage = Imap.QuickDownloadMessage("imap.domain.com", _
		/// 	"login@domain.com", "password", "Inbox", 1)
		/// msg.SaveMessage("C:\Temp\message.eml")
		/// </code>
		/// </example>
		// Token: 0x06000DE4 RID: 3556 RVA: 0x00034562 File Offset: 0x00033562
		public static MailMessage QuickDownloadMessage(string serverName, string accountName, string password, string folderName, int messageNumber)
		{
			return Imap.QuickDownloadMessage(serverName, accountName, password, folderName, messageNumber, -1);
		}

		/// <summary>
		/// Downloads all the messages (entire messages or message headers only) in the specified folder on the server,
		/// in a single line of code.
		/// <seealso cref="M:MailBee.ImapMail.Imap.QuickDownloadMessage(System.String,System.String,System.String,System.String,System.Int32,System.Int32)" />
		/// </summary>
		/// <param name="serverName">The name or IP address of the IMAP4 server.</param>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="folderName">The full name of the folder to download the messages from.</param>
		/// <param name="bodyPreviewSize">Number of bytes of a message source body to download
		/// in addition to a message source header, or -1 to download entire messages,
		/// or 0 to download message headers only.</param>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessageCollection" /> object containing the downloaded messages.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred.</exception>
		/// <remarks>
		/// <para>This method does not delete any messages in the folder.</para>
		/// <para>An account on the mail server is guaranteed to contain at least "Inbox" folder.
		/// The "Inbox" name is case-sensitive ("Inbox", "inbox", and "INBOX" are equivalent). Other folder names, however,
		/// may be case-senstive depending on the server implementation.</para>
		/// <para>Since MailBee is capable of downloading multiple messages in a batch, using this method
		/// is much more efficient than calling <see cref="M:MailBee.ImapMail.Imap.QuickDownloadMessage(System.String,System.String,System.String,System.String,System.Int32,System.Int32)" /> method multiple times.</para>
		/// <note>Static methods still require the valid license key be assigned to <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see>
		/// property (by either setting in in the code or in the config file such as app.config). All samples
		/// in MailBee documentation assume the license key is already set in the config file.</note>
		/// <para>This method is not async, it's recommended (and in case of UWP platform it's mandatory) to use sync methods like <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopesAsync(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32)" />.</para>
		/// </remarks>
		/// <example>This sample downloads headers of all the messages in the inbox, and
		/// displays indices (ordinal positions in the inbox) of all messages which likely
		/// have any attachments.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessageCollection msgs = Imap.QuickDownloadMessages("mail.company.com", "login", "password", "Inbox", 0);
		/// foreach (MailMessage msg in msgs)
		/// {
		/// 	if (msg.HasAttachments)
		/// 	{
		/// 		Console.WriteLine("Message #" + msg.IndexOnServer +
		/// 			" seems to have any attachments");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msgs As MailMessageCollection = Imap.QuickDownloadMessages("mail.company.com", _
		/// 	"login", "password", "Inbox", 0)
		/// For Each msg As MailMessage In msgs
		/// 	If msg.HasAttachments Then
		/// 		Console.WriteLine("Message #" &amp; msg.IndexOnServer &amp; _
		/// 			" seems to have any attachments")
		/// 	End If	
		/// Next
		/// </code>
		/// </example>
		// Token: 0x06000DE5 RID: 3557 RVA: 0x00034570 File Offset: 0x00033570
		public static MailMessageCollection QuickDownloadMessages(string serverName, string accountName, string password, string folderName, int bodyPreviewSize)
		{
			Imap.a(null);
			global::a.f.t t = new global::a.f.t(null, null, new Logger(null), 0);
			t.av().e(serverName);
			t.av().c(accountName);
			t.av().d(password);
			t.fy();
			t.fo();
			t.f(folderName, false);
			MailMessageCollection mailMessageCollection = t.b("1:*", false, bodyPreviewSize, false);
			t.fz(true);
			return mailMessageCollection;
		}

		/// <summary>
		/// Completely downloads all the messages in the specified folder on the server,
		/// in a single line of code.
		/// <seealso cref="M:MailBee.ImapMail.Imap.QuickDownloadMessage(System.String,System.String,System.String,System.String,System.Int32,System.Int32)" />
		/// </summary>
		/// <param name="serverName">The name or IP address of the IMAP4 server.</param>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="folderName">The full name of the folder to download the messages from.</param>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessageCollection" /> object containing the downloaded messages.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred.</exception>
		/// <remarks>
		/// <para>This method does not delete any messages in the folder.</para>
		/// <para>An account on the mail server is guaranteed to contain at least "Inbox" folder.
		/// The "Inbox" name is case-sensitive ("Inbox", "inbox", and "INBOX" are equivalent). Other folder names, however,
		/// may be case-senstive depending on the server implementation.</para>
		/// <para>Since MailBee is capable of downloading multiple messages in a batch, using this method
		/// is much more efficient than calling <see cref="M:MailBee.ImapMail.Imap.QuickDownloadMessage(System.String,System.String,System.String,System.String,System.Int32,System.Int32)" /> method multiple times.</para>
		/// <note>Static methods still require the valid license key be assigned to <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see>
		/// property (by either setting in in the code or in the config file such as app.config). All samples
		/// in MailBee documentation assume the license key is already set in the config file.</note>
		/// <para>This method is not async, it's recommended (and in case of UWP platform it's mandatory) to use sync methods like <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessagesAsync(System.String,System.Boolean)" />.</para>
		/// </remarks>
		/// <example>This sample downloads all the messages in the inbox, and
		/// displays the index (an ordinal position in the inbox) and the attachments
		/// count of each message which has any attachments.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessageCollection msgs = Imap.QuickDownloadMessages("imap.host.com",
		/// 	"login", "password", "Inbox");
		/// foreach (MailMessage msg in msgs)
		/// {
		/// 	if (msg.HasAttachments)
		/// 	{
		/// 		Console.WriteLine("Message #" + msg.IndexOnServer +
		/// 			" has " + msg.Attachments.Count + " attachment(s)");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msgs As MailMessageCollection = Imap.QuickDownloadMessages("imap.host.com", _
		/// 	"login", "password", "Inbox")
		///
		/// For Each msg As MailMessage In msgs
		/// 	If msg.HasAttachments Then
		/// 		Console.WriteLine("Message #" &amp; msg.IndexOnServer &amp; " has " &amp; _
		/// 			msg.Attachments.Count &amp; " attachment(s)")
		/// 	End If
		/// Next
		/// </code>
		/// </example>
		// Token: 0x06000DE6 RID: 3558 RVA: 0x000345E0 File Offset: 0x000335E0
		public static MailMessageCollection QuickDownloadMessages(string serverName, string accountName, string password, string folderName)
		{
			return Imap.QuickDownloadMessages(serverName, accountName, password, folderName, -1);
		}

		/// <summary>
		/// Occurs when the <see cref="T:MailBee.MailBeeException" /> is thrown.
		/// </summary>
		/// <remarks>
		/// <para>When MailBee encounters any error, it throws the <see cref="T:MailBee.MailBeeException" />.
		/// However, MailBee can trap this exception if the error was not critical. For instance,
		/// if the IMAP4 server responds with a FETCH response containing envelope data which could not be completely parsed,
		/// the <see cref="T:MailBee.MailBeeException" /> will be thrown and then trapped by MailBee itself,
		/// but no exception will be thrown to the application code. Such errors are called <i>warnings</i>.</para>
		/// <para><see cref="E:MailBee.ImapMail.Imap.ErrorOccurred" /> event allows the developer to track both warnings and critical
		/// errors because it's raised for a particular exception even if MailBee will trap this
		/// exception and do not pass it to the application code.</para>
		/// </remarks>
		/// <example>This sample logs all the warnings and critical errors issued during the IMAP4 session into the console.
		/// If the connection succeeds and all envelopes are received without any errors, no output will be produced.
		/// The sample is written for a console application.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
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
		/// 		Imap imp = new Imap();
		///
		/// 		// Subscribe to the ErrorOccurred event.
		/// 		imp.ErrorOccurred += new ErrorEventHandler(OnErrorOccurred);
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com");
		/// 		imp.Login("jdoe@company.com", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Download envelopes. If any envelopes could not be completely parsed,
		/// 		// this will caused ErrorOccurred event be raised.
		/// 		EnvelopeCollection envs = imp.DownloadEnvelopes(Imap.AllMessages, false);
		///
		/// 		// Close the connection
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	' ErrorOccurred event handler.
		/// 	Private Sub OnErrorOccurred(ByVal sender As Object, ByVal e As ErrorEventArgs)
		/// 		' Check whether the error is critical or not.
		/// 		If (e.IsFinalError) Then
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
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Subscribe to the ErrorOccurred event.
		/// 		AddHandler imp.ErrorOccurred, AddressOf OnErrorOccurred
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com")
		/// 		imp.Login("jdoe@company.com", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Download envelopes. If any envelopes could not be completely parsed,
		/// 		' this will caused ErrorOccurred event be raised.
		/// 		Dim envs As EnvelopeCollection = imp.DownloadEnvelopes(Imap.AllMessages, False)
		///
		/// 		' Close the connection
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06000DE7 RID: 3559 RVA: 0x000345EC File Offset: 0x000335EC
		// (remove) Token: 0x06000DE8 RID: 3560 RVA: 0x00034624 File Offset: 0x00033624
		public event ErrorEventHandler ErrorOccurred
		{
			[CompilerGenerated]
			add
			{
				ErrorEventHandler errorEventHandler = this.d;
				ErrorEventHandler errorEventHandler2;
				do
				{
					errorEventHandler2 = errorEventHandler;
					ErrorEventHandler errorEventHandler3 = (ErrorEventHandler)Delegate.Combine(errorEventHandler2, value);
					errorEventHandler = Interlocked.CompareExchange<ErrorEventHandler>(ref this.d, errorEventHandler3, errorEventHandler2);
				}
				while (errorEventHandler != errorEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				ErrorEventHandler errorEventHandler = this.d;
				ErrorEventHandler errorEventHandler2;
				do
				{
					errorEventHandler2 = errorEventHandler;
					ErrorEventHandler errorEventHandler3 = (ErrorEventHandler)Delegate.Remove(errorEventHandler2, value);
					errorEventHandler = Interlocked.CompareExchange<ErrorEventHandler>(ref this.d, errorEventHandler3, errorEventHandler2);
				}
				while (errorEventHandler != errorEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when an entry is written into the log file (or into the memory buffer
		/// if <see cref="P:MailBee.ImapMail.Imap.Log">Imap.Log</see>.<see cref="P:MailBee.Logger.MemoryLog" /> is <b>true</b>).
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
		/// even in the <see cref="E:MailBee.ImapMail.Imap.LogNewEntry" /> event handler itself. This does not cause endless recursion which
		/// would otherwise occur if <see cref="M:MailBee.Logger.WriteLine(System.String)" /> method called in
		/// <see cref="E:MailBee.ImapMail.Imap.LogNewEntry" /> event handler raised this event again.</note>
		/// </remarks>
		/// <example>This sample enables logging the IMAP4 session into a file, and logs only
		/// those entries which indicate any data traffic between the client (MailBee) and the server.
		/// Other entries are discarded, and user-defined log entry is added instead.
		/// The sample is written for a console application.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	// LogNewEntry event handler
		/// 	private static void OnLogNewEntry(object sender, LogNewEntryEventArgs e)
		/// 	{
		/// 		if ( !(e.NewEntry.MessageType == LogMessageType.Recv ||
		/// 			e.NewEntry.MessageType == LogMessageType.Send) )
		/// 		{
		/// 			// Do not add this entry if it does not indicate any data transfer,
		/// 			// and put our own message instead.
		/// 			e.NewEntry.AddThisEntry = false;
		/// 			((Imap)sender).Log.WriteLine("UNWANTED MESSAGE REMOVED");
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
		/// 	// The actual code
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Enable logging the POP3 session into a file
		/// 		imp.Log.Enabled = true;
		/// 		imp.Log.Filename = @"C:\Temp\log.txt";
		/// 		imp.Log.Clear();
		///
		/// 		// Subscribe to the LogNewEntry event
		/// 		imp.LogNewEntry += new LogNewEntryEventHandler(OnLogNewEntry);
		///
		/// 		// Do something which would produce some network traffic
		/// 		imp.Connect("mail.domain.com");
		/// 		imp.Login("jdoe", "secret");
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	' LogNewEntry event handler
		/// 	Private Sub OnLogNewEntry(ByVal sender As Object, ByVal e As LogNewEntryEventArgs)
		/// 		If Not e.NewEntry.MessageType = LogMessageType.Recv OrElse _
		/// 			e.NewEntry.MessageType = LogMessageType.Send Then
		///
		/// 			' Do not add this entry if it does not indicate any data transfer,
		/// 			' and put our own message instead.
		/// 			e.NewEntry.AddThisEntry = False
		/// 			CType(sender, Imap).Log.WriteLine("UNWANTED MESSAGE REMOVED")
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
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Enable logging the POP3 session into a file
		/// 		imp.Log.Enabled = True
		/// 		imp.Log.Filename = "C:\Temp\log.txt"
		/// 		imp.Log.Clear()
		///
		/// 		' Subscribe to the LogNewEntry event
		/// 		AddHandler imp.LogNewEntry, AddressOf OnLogNewEntry
		///
		/// 		' Do something which would produce some network traffic
		/// 		imp.Connect("mail.domain.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06000DE9 RID: 3561 RVA: 0x0003465C File Offset: 0x0003365C
		// (remove) Token: 0x06000DEA RID: 3562 RVA: 0x00034694 File Offset: 0x00033694
		public event LogNewEntryEventHandler LogNewEntry
		{
			[CompilerGenerated]
			add
			{
				LogNewEntryEventHandler logNewEntryEventHandler = this.e;
				LogNewEntryEventHandler logNewEntryEventHandler2;
				do
				{
					logNewEntryEventHandler2 = logNewEntryEventHandler;
					LogNewEntryEventHandler logNewEntryEventHandler3 = (LogNewEntryEventHandler)Delegate.Combine(logNewEntryEventHandler2, value);
					logNewEntryEventHandler = Interlocked.CompareExchange<LogNewEntryEventHandler>(ref this.e, logNewEntryEventHandler3, logNewEntryEventHandler2);
				}
				while (logNewEntryEventHandler != logNewEntryEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				LogNewEntryEventHandler logNewEntryEventHandler = this.e;
				LogNewEntryEventHandler logNewEntryEventHandler2;
				do
				{
					logNewEntryEventHandler2 = logNewEntryEventHandler;
					LogNewEntryEventHandler logNewEntryEventHandler3 = (LogNewEntryEventHandler)Delegate.Remove(logNewEntryEventHandler2, value);
					logNewEntryEventHandler = Interlocked.CompareExchange<LogNewEntryEventHandler>(ref this.e, logNewEntryEventHandler3, logNewEntryEventHandler2);
				}
				while (logNewEntryEventHandler != logNewEntryEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when data is received from the IMAP4 server.
		/// <seealso cref="E:MailBee.ImapMail.Imap.EnvelopeDataChunkReceived" />
		/// <seealso cref="E:MailBee.ImapMail.Imap.LowLevelDataReceived" />
		/// </summary>
		/// <remarks>
		/// <para>Unlike <see cref="E:MailBee.ImapMail.Imap.LowLevelDataReceived" /> event, occurrence of this event
		/// indicates receiving IMAP4-related data only. For instance, if the transmission channel
		/// is SSL-encrypted, <see cref="E:MailBee.ImapMail.Imap.LowLevelDataReceived" /> event indicates receiving
		/// of encrypted data, while <see cref="E:MailBee.ImapMail.Imap.DataReceived" /> will be raised later
		/// (after decrypting the data). If the transmission channel is not encrypted or otherwise
		/// scrambled, <see cref="E:MailBee.ImapMail.Imap.DataReceived" /> and <see cref="E:MailBee.ImapMail.Imap.LowLevelDataReceived" /> are equivalent.</para>
		/// <para>Unlike <see cref="E:MailBee.ImapMail.Imap.EnvelopeDataChunkReceived" /> event, <see cref="E:MailBee.ImapMail.Imap.DataReceived" />
		/// will be raised when any IMAP4-related data is received, while <see cref="E:MailBee.ImapMail.Imap.EnvelopeDataChunkReceived" />
		/// event is raised only when FETCH response (containing IMAP4 envelopes, body structures, message data, etc)
		/// is downloaded.</para>
		/// <note>This event is also raised when zero-length data is received from the server.
		/// When the server sends zero-length data portion, it means the server closed the connection.
		/// This normally happens after <see cref="M:MailBee.ImapMail.Imap.Disconnect" /> method was called.</note>
		/// </remarks>
		/// <example>This sample prints all the data received from the server during IMAP4 session
		/// into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	// DataReceived event handler.
		/// 	private static void OnDataReceived(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		Console.WriteLine("[" + System.Text.Encoding.Default.GetString(e.Data) + "]");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Subscribe to the DataReceived event.
		/// 		imp.DataReceived += new DataTransferEventHandler(OnDataReceived);
		///
		/// 		// Do something which would produce some network traffic.
		/// 		imp.Connect("mail.domain.com");
		/// 		imp.Login("jdoe@domain.com", "secret");
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	' DataReceived event handler.
		/// 	Private Sub OnDataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		Console.WriteLine("[" &amp; System.Text.Encoding.Default.GetString(e.Data) &amp; "]")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Subscribe to the DataReceived event.
		/// 		AddHandler imp.DataReceived, AddressOf OnDataReceived
		///
		/// 		' Do something which would produce some network traffic.
		/// 		imp.Connect("mail.domain.com")
		/// 		imp.Login("jdoe@domain.com", "secret")
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x1400002C RID: 44
		// (add) Token: 0x06000DEB RID: 3563 RVA: 0x000346CC File Offset: 0x000336CC
		// (remove) Token: 0x06000DEC RID: 3564 RVA: 0x00034704 File Offset: 0x00033704
		public event DataTransferEventHandler DataReceived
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
		/// Occurs when data is sent to the IMAP4 server.
		/// <seealso cref="E:MailBee.ImapMail.Imap.LowLevelDataSent" />
		/// </summary>
		/// <remarks>Unlike <see cref="E:MailBee.ImapMail.Imap.LowLevelDataSent" /> event, occurrence of this event
		/// indicates sending IMAP4-related data only. For instance, if the transmission channel
		/// is SSL-encrypted, <see cref="E:MailBee.ImapMail.Imap.LowLevelDataSent" /> event indicates sending
		/// of any portion of encrypted data, while <see cref="E:MailBee.ImapMail.Imap.DataSent" /> will be raised later
		/// to indicate the entire request (which was previously sent as one or several encrypted
		/// data chunks) has been sent. If the transmission channel is not encrypted or otherwise
		/// scrambled, <see cref="E:MailBee.ImapMail.Imap.DataSent" /> and <see cref="E:MailBee.ImapMail.Imap.LowLevelDataSent" /> are equivalent.</remarks>
		/// <example>This sample prints all the data sent to the server during IMAP4 session
		/// into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	// DataSent event handler.
		/// 	private static void OnDataSent(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		Console.WriteLine("[" + System.Text.Encoding.Default.GetString(e.Data) + "]");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Subscribe to the DataSent event.
		/// 		imp.DataSent += new DataTransferEventHandler(OnDataSent);
		///
		/// 		// Do something which would produce some network traffic.
		/// 		imp.Connect("imap.host.com");
		/// 		imp.Login("jdoe", "secret");
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	' DataSent event handler.
		/// 	Private Sub OnDataSent(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		Console.WriteLine("[" &amp; System.Text.Encoding.Default.GetString(e.Data) &amp; "]")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Subscribe to the DataSent event.
		/// 		AddHandler imp.DataSent, AddressOf OnDataSent
		///
		/// 		' Do something which would produce some network traffic.
		/// 		imp.Connect("imap.host.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06000DED RID: 3565 RVA: 0x0003473C File Offset: 0x0003373C
		// (remove) Token: 0x06000DEE RID: 3566 RVA: 0x00034774 File Offset: 0x00033774
		public event DataTransferEventHandler DataSent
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
		/// Occurs when data is received from the connected socket.
		/// <seealso cref="E:MailBee.ImapMail.Imap.DataReceived" />
		/// </summary>
		/// <remarks>
		/// <para>If the transmission channel is encrypted, this event will be raised
		/// when any encrypted chunk of data is received. Thus, this event can be used to
		/// record the data which is actually received from the network.</para>
		/// <para>The typical use of this property is to calculate the network traffic
		/// produced during the IMAP4 session. SSL encryption increases the length of the
		/// transmitted data blocks, thus it's more accurate to calculate traffic by counting
		/// the length of data actually transmitted over the network.</para>
		/// <para>If the transmission channel is not encrypted or otherwise scrambled, this property
		/// is equivalent to <see cref="E:MailBee.ImapMail.Imap.DataReceived" />.</para>
		/// </remarks>
		/// <example>This sample calculates all incoming traffic from the server during the IMAP4 session,
		/// and prints the result into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// Total bytes received counter.
		/// 	private static int _totalBytes = 0;
		///
		/// 	// LowLevelDataReceived event handler.
		/// 	private static void OnLowLevelDataReceived(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		// Increment the counter.
		/// 		_totalBytes += e.Data.Length;
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Subscribe to the LowLevelDataReceived event.
		/// 		imp.LowLevelDataReceived += new DataTransferEventHandler(OnLowLevelDataReceived);
		///
		/// 		// Do something which would produce some network traffic.
		/// 		imp.Connect("mail.domain.com");
		/// 		imp.Login("jdoe", "secret");
		/// 		imp.SelectFolder("Inbox");
		/// 		MailMessageCollection msgs = imp.DownloadMessageHeaders(Imap.AllMessages, false);
		/// 		imp.Disconnect();
		///
		/// 		// Print the total number of bytes previously received from the server.
		/// 		Console.WriteLine(_totalBytes + " bytes received in all");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	' Total bytes received counter.
		/// 	Dim _totalBytes As Integer = 0
		///
		/// 	' LowLevelDataReceived event handler.
		/// 	Private Sub OnLowLevelDataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		' Increment the counter.
		/// 		_totalBytes += e.Data.Length
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Subscribe to the LowLevelDataReceived event.
		/// 		AddHandler imp.LowLevelDataReceived, AddressOf OnLowLevelDataReceived
		///
		/// 		' Do something which would produce some network traffic.
		/// 		imp.Connect("mail.domain.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.SelectFolder("Inbox")
		/// 		Dim msgs As MailMessageCollection = imp.DownloadMessageHeaders(Imap.AllMessages, False)
		/// 		imp.Disconnect()
		///
		/// 		' Print the total number of bytes previously received from the server.
		/// 		Console.WriteLine(_totalBytes &amp; " bytes received in all")
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06000DEF RID: 3567 RVA: 0x000347AC File Offset: 0x000337AC
		// (remove) Token: 0x06000DF0 RID: 3568 RVA: 0x000347E4 File Offset: 0x000337E4
		public event DataTransferEventHandler LowLevelDataReceived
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
		/// Occurs when data is sent to the connected socket.
		/// <seealso cref="E:MailBee.ImapMail.Imap.DataSent" />
		/// </summary>
		/// <remarks>
		/// <para>If the transmission channel is encrypted, this event will be raised
		/// each time an encrypted chunk of data is successfully sent. Thus, this event
		/// can be used to record the data which is actually sent to the network.</para>
		/// <para>The typical use of this property is to calculate the network traffic
		/// produced during the IMAP4 session. SSL encryption increases the length of the
		/// transmitted data blocks, thus it's more accurate to calculate traffic by counting
		/// the length of data actually transmitted over the network.</para>
		/// <para>If the transmission channel is not encrypted or otherwise scrambled, this property
		/// is equivalent to <see cref="E:MailBee.ImapMail.Imap.DataSent" />.</para>
		/// </remarks>
		/// <example>This sample calculates all outgoing traffic to the server during the IMAP4 session,
		/// and prints the result into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// Total bytes sent counter.
		/// 	private static int _totalBytes = 0;
		///
		/// 	// LowLevelDataSent event handler.
		/// 	private static void OnLowLevelDataSent(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		// Increment the counter.
		/// 		_totalBytes += e.Data.Length;
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Subscribe to the LowLevelDataSent event.
		/// 		imp.LowLevelDataSent += new DataTransferEventHandler(OnLowLevelDataSent);
		///
		/// 		// Do something which would produce some network traffic.
		/// 		imp.Connect("mail.domain.com");
		/// 		imp.Login("jdoe", "secret");
		/// 		imp.SelectFolder("Inbox");
		/// 		MailMessageCollection msgs =
		/// 			imp.DownloadMessageHeaders(Imap.AllMessages, false);
		/// 		imp.Disconnect();
		///
		/// 		// Print the total number of bytes previously sent to the server.
		/// 		Console.WriteLine(_totalBytes + " bytes sent in all");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	' Total bytes sent counter.
		/// 	Dim _totalBytes As Integer = 0
		///
		/// 	' LowLevelDataSent event handler.
		/// 	Private Sub OnLowLevelDataSent(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		' Increment the counter.
		/// 		_totalBytes += e.Data.Length
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Subscribe to the LowLevelDataSent event.
		/// 		AddHandler imp.LowLevelDataSent, AddressOf OnLowLevelDataSent
		///
		/// 		' Do something which would produce some network traffic.
		/// 		imp.Connect("mail.domain.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.SelectFolder("Inbox")
		/// 		Dim msgs As MailMessageCollection = imp.DownloadMessageHeaders(Imap.AllMessages, False)
		/// 		imp.Disconnect()
		///
		/// 		' Print the total number of bytes previously sent to the server.
		/// 		Console.WriteLine(_totalBytes &amp; " bytes sent in all")
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06000DF1 RID: 3569 RVA: 0x0003481C File Offset: 0x0003381C
		// (remove) Token: 0x06000DF2 RID: 3570 RVA: 0x00034854 File Offset: 0x00033854
		public event DataTransferEventHandler LowLevelDataSent
		{
			[CompilerGenerated]
			add
			{
				DataTransferEventHandler dataTransferEventHandler = this.i;
				DataTransferEventHandler dataTransferEventHandler2;
				do
				{
					dataTransferEventHandler2 = dataTransferEventHandler;
					DataTransferEventHandler dataTransferEventHandler3 = (DataTransferEventHandler)Delegate.Combine(dataTransferEventHandler2, value);
					dataTransferEventHandler = Interlocked.CompareExchange<DataTransferEventHandler>(ref this.i, dataTransferEventHandler3, dataTransferEventHandler2);
				}
				while (dataTransferEventHandler != dataTransferEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				DataTransferEventHandler dataTransferEventHandler = this.i;
				DataTransferEventHandler dataTransferEventHandler2;
				do
				{
					dataTransferEventHandler2 = dataTransferEventHandler;
					DataTransferEventHandler dataTransferEventHandler3 = (DataTransferEventHandler)Delegate.Remove(dataTransferEventHandler2, value);
					dataTransferEventHandler = Interlocked.CompareExchange<DataTransferEventHandler>(ref this.i, dataTransferEventHandler3, dataTransferEventHandler2);
				}
				while (dataTransferEventHandler != dataTransferEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the IMAP4 server name is successfully resolved into IP address(es).
		/// <seealso cref="E:MailBee.ImapMail.Imap.SocketConnected" />
		/// <seealso cref="E:MailBee.ImapMail.Imap.Connected" />
		/// </summary>
		/// <remarks>If the IMAP4 server name (<i>serverName</i> parameter of <see cref="M:MailBee.ImapMail.Imap.Connect(System.String,System.Int32,System.Net.Sockets.Socket,System.Net.EndPoint)" /> method)
		/// was already specified as an IP address, this event is still raised.
		/// <note>No checking if performed on whether the resolved IP address points to the live host.</note>
		/// </remarks>
		/// <example>This sample connects to the IMAP4 server host and prints all the IP addresses
		/// of this host into console. Most hosts, however, have only one IP address assigned.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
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
		/// 		Imap imp = new Imap();
		///
		/// 		// Subscribe to the HostResolved event.
		/// 		imp.HostResolved += new HostResolvedEventHandler(OnHostResolved);
		///
		/// 		imp.Connect("imap.company.com");
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	' HostResolved event handler.
		/// 	Private Sub OnHostResolved(ByVal sender As Object, ByVal e As HostResolvedEventArgs)
		/// 		For Each ip As System.Net.IPAddress In e.RemoteHost.AddressList
		/// 			Console.WriteLine(ip.ToString())
		/// 		Next
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Subscribe to the HostResolved event.
		/// 		AddHandler imp.HostResolved, AddressOf OnHostResolved
		///
		/// 		imp.Connect("imap.company.com")
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06000DF3 RID: 3571 RVA: 0x0003488C File Offset: 0x0003388C
		// (remove) Token: 0x06000DF4 RID: 3572 RVA: 0x000348C4 File Offset: 0x000338C4
		public event HostResolvedEventHandler HostResolved
		{
			[CompilerGenerated]
			add
			{
				HostResolvedEventHandler hostResolvedEventHandler = this.j;
				HostResolvedEventHandler hostResolvedEventHandler2;
				do
				{
					hostResolvedEventHandler2 = hostResolvedEventHandler;
					HostResolvedEventHandler hostResolvedEventHandler3 = (HostResolvedEventHandler)Delegate.Combine(hostResolvedEventHandler2, value);
					hostResolvedEventHandler = Interlocked.CompareExchange<HostResolvedEventHandler>(ref this.j, hostResolvedEventHandler3, hostResolvedEventHandler2);
				}
				while (hostResolvedEventHandler != hostResolvedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				HostResolvedEventHandler hostResolvedEventHandler = this.j;
				HostResolvedEventHandler hostResolvedEventHandler2;
				do
				{
					hostResolvedEventHandler2 = hostResolvedEventHandler;
					HostResolvedEventHandler hostResolvedEventHandler3 = (HostResolvedEventHandler)Delegate.Remove(hostResolvedEventHandler2, value);
					hostResolvedEventHandler = Interlocked.CompareExchange<HostResolvedEventHandler>(ref this.j, hostResolvedEventHandler3, hostResolvedEventHandler2);
				}
				while (hostResolvedEventHandler != hostResolvedEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when MailBee needs a new socket object for establishing a connection with the IMAP4 server.
		/// <seealso cref="E:MailBee.ImapMail.Imap.Connected" />
		/// </summary>
		/// <remarks>This event is raised just before MailBee will start making the connection (i.e. before <see cref="E:MailBee.ImapMail.Imap.SocketConnected" /> event).
		/// This lets you specify your own socket object in case if you need some special socket settings. For instance, configure SSL settings for new sockets in UWP apps.
		/// If you need this, set <see cref="P:MailBee.SocketCreatingEventArgs.NewSocket" /> property to the socket object needed in your event handler.
		/// <note>It's possible that this event will fire multiple times in case if the host has multple endpoints assigned. For instance, if the first endpoint was IPv6,
		/// the connection could not be made but second endpoint (IPv4) would succeed. On each call of this event handler, your code must supply a new, fresh socket object (otherwise MailBee
		/// will create its own). By default, however, MailBee tries IPv4 addresses first (see <see cref="P:MailBee.Global.PreferIPv4Hosts" />) so this situation is unlikely to happen.</note>
		/// </remarks>
		/// <example>This code snippet shows how to ignore some SSL certificate errors when making SSL/TLS connections in a UWP app (useful if you connect to local hosts with self-signed certificates, etc).
		/// <code lang="C#">
		/// // Event handler
		/// static void Imp_SocketCreating(object sender, SocketCreatingEventArgs e)
		/// {
		/// 	e.NewSocket = new StreamSocket();
		/// 	e.NewSocket.Control.IgnorableServerCertificateErrors.Add(ChainValidationResult.InvalidName);
		/// 	e.NewSocket.Control.IgnorableServerCertificateErrors.Add(ChainValidationResult.Untrusted);
		/// 	e.NewSocket.Control.IgnorableServerCertificateErrors.Add(ChainValidationResult.Expired);
		/// }
		///
		/// // Your async method
		/// ...
		/// Imap imp = new Imap();
		/// imp.SocketCreating += new SocketCreatingEventHandler(Imp_SocketCreating);
		/// await imp.ConnectAsync("imap.gmail.com", 993);
		/// ...
		/// </code>
		/// <code lang="VB">
		/// ' Event handler
		/// Sub Imp_SocketCreating(sender As Object, e As SocketCreatingEventArgs)
		/// 	e.NewSocket = New StreamSocket()
		/// 	e.NewSocket.Control.IgnorableServerCertificateErrors.Add(ChainValidationResult.InvalidName)
		/// 	e.NewSocket.Control.IgnorableServerCertificateErrors.Add(ChainValidationResult.Untrusted)
		/// 	e.NewSocket.Control.IgnorableServerCertificateErrors.Add(ChainValidationResult.Expired)
		/// End Sub
		///
		/// ' Your async method
		/// ...
		/// Dim imp As Imap = New Imap()
		/// AddHandler imp.SocketCreating, AddressOf Imp_SocketCreating
		/// Await imp.ConnectAsync("imap.gmail.com", 993)
		/// ...
		/// </code>
		/// </example>
		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06000DF5 RID: 3573 RVA: 0x000348FC File Offset: 0x000338FC
		// (remove) Token: 0x06000DF6 RID: 3574 RVA: 0x00034934 File Offset: 0x00033934
		public event SocketCreatingEventHandler SocketCreating
		{
			[CompilerGenerated]
			add
			{
				SocketCreatingEventHandler socketCreatingEventHandler = this.k;
				SocketCreatingEventHandler socketCreatingEventHandler2;
				do
				{
					socketCreatingEventHandler2 = socketCreatingEventHandler;
					SocketCreatingEventHandler socketCreatingEventHandler3 = (SocketCreatingEventHandler)Delegate.Combine(socketCreatingEventHandler2, value);
					socketCreatingEventHandler = Interlocked.CompareExchange<SocketCreatingEventHandler>(ref this.k, socketCreatingEventHandler3, socketCreatingEventHandler2);
				}
				while (socketCreatingEventHandler != socketCreatingEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SocketCreatingEventHandler socketCreatingEventHandler = this.k;
				SocketCreatingEventHandler socketCreatingEventHandler2;
				do
				{
					socketCreatingEventHandler2 = socketCreatingEventHandler;
					SocketCreatingEventHandler socketCreatingEventHandler3 = (SocketCreatingEventHandler)Delegate.Remove(socketCreatingEventHandler2, value);
					socketCreatingEventHandler = Interlocked.CompareExchange<SocketCreatingEventHandler>(ref this.k, socketCreatingEventHandler3, socketCreatingEventHandler2);
				}
				while (socketCreatingEventHandler != socketCreatingEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the IMAP4 server accepts the connection attempt and opens the transmission
		/// channel between the remote host (IMAP4 server) and the client (MailBee).
		/// <seealso cref="E:MailBee.ImapMail.Imap.Connected" />
		/// </summary>
		/// <remarks>This event is raised immediately after <see cref="T:System.Net.Sockets.Socket" />
		/// successfully connected to the IMAP4 server host. After the socket itself has been connected
		/// and this event raised, the client needs to receive some data from the server in order to
		/// complete the procedure of establishing connection with the IMAP4 server. If the connection
		/// must be SSL-encrypted, a few additional round-trips to the server required in order
		/// to completely establish the connection. Then, once the connection is fully initialized and
		/// ready for sending IMAP4 commands to the server, <see cref="E:MailBee.ImapMail.Imap.Connected" /> event is raised.
		/// </remarks>
		/// <example>This sample demonstrates the order in which events are raised during
		/// <see cref="M:MailBee.ImapMail.Imap.Connect(System.String,System.Int32,System.Net.Sockets.Socket,System.Net.EndPoint)" /> method call. The events used in this sample occur in the following order:
		/// <list type="number">
		/// <item><description><see cref="E:MailBee.ImapMail.Imap.HostResolved" /></description></item>
		/// <item><description><see cref="E:MailBee.ImapMail.Imap.SocketCreating" /></description></item>
		/// <item><description><see cref="E:MailBee.ImapMail.Imap.SocketConnected" /></description></item>
		/// <item><description><see cref="E:MailBee.ImapMail.Imap.LowLevelDataReceived" /></description></item>
		/// <item><description><see cref="E:MailBee.ImapMail.Imap.DataReceived" /></description></item>
		/// <item><description><see cref="E:MailBee.ImapMail.Imap.Connected" /></description></item>
		/// </list>
		/// <para>
		/// Once <see cref="M:MailBee.ImapMail.Imap.Connect(System.String,System.Int32,System.Net.Sockets.Socket,System.Net.EndPoint)" /> method finishes, all event handlers are removed in the code, thus
		/// <see cref="M:MailBee.ImapMail.Imap.Disconnect" /> method does not generate any events (but it would do if we didn't
		/// remove <see cref="E:MailBee.ImapMail.Imap.LowLevelDataReceived" /> and <see cref="E:MailBee.ImapMail.Imap.DataReceived" /> handlers).
		/// </para>
		/// <para><see cref="E:MailBee.ImapMail.Imap.DataSent" /> and <see cref="E:MailBee.ImapMail.Imap.LowLevelDataSent" /> events are not used in
		/// this sample because <see cref="M:MailBee.ImapMail.Imap.Connect(System.String,System.Int32,System.Net.Sockets.Socket,System.Net.EndPoint)" /> method does not send any data to the server.
		/// However, it would be different if SSL-encrypted connection was used.</para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	// HostResolved event handler.
		/// 	private static void OnHostResolved(object sender, HostResolvedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("The host name of the server was resolved into IP address.");
		/// 	}
		///
		/// 	// SocketConnected event handler.
		/// 	private static void OnSocketConnected(object sender, SocketConnectedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("The server accepted the connection.");
		/// 	}
		///
		/// 	// LowLevelDataReceived event handler.
		/// 	private static void OnLowLevelDataReceived(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		// Since SSL connection is not used, OnDataReceived and OnLowLevelDataReceived 
		/// 		// routines will produce the same output. This sample handles both events just 
		/// 		// to demonstrate that LowLevelDataReceived event is raised before the 
		/// 		// corresponding DataReceived event.
		/// 		// But in SSL case, DataReceived and LowLevelDataReceived event data would be 
		/// 		// completely different, and some LowLevelDataReceived events (such as ones 
		/// 		// occurred during the SSL handshake) would not be followed by DataReceived 
		/// 		// events at all, because the data sent or received during the SSL handshake 
		/// 		// does not relate to POP3 protocol and cannot be decoded into textual form.
		/// 		Console.WriteLine("Low level data received: [" +
		/// 			System.Text.Encoding.Default.GetString(e.Data) + "]");
		/// 	}
		///
		/// 	// DataReceived event handler.
		/// 	private static void OnDataReceived(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Data received: [" +
		/// 			System.Text.Encoding.Default.GetString(e.Data) + "]");
		/// 	}
		///
		/// 	// Connected event handler.
		/// 	private static void OnConnected(object sender, ConnectedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Successfully connected to the server.");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Subscribe to the events.
		/// 		imp.HostResolved += new HostResolvedEventHandler(OnHostResolved);
		/// 		imp.SocketConnected += new SocketConnectedEventHandler(OnSocketConnected);
		/// 		imp.LowLevelDataReceived += new DataTransferEventHandler(OnLowLevelDataReceived);
		/// 		imp.DataReceived += new DataTransferEventHandler(OnDataReceived);
		/// 		imp.Connected += new ConnectedEventHandler(OnConnected);
		///
		/// 		// Connect to the server and make the events get raised.
		/// 		imp.Connect("mail.company.com");
		///
		/// 		// Unsubscribe from the events.
		/// 		imp.HostResolved -= new HostResolvedEventHandler(OnHostResolved);
		/// 		imp.SocketConnected -= new SocketConnectedEventHandler(OnSocketConnected);
		/// 		imp.LowLevelDataReceived -= new DataTransferEventHandler(OnLowLevelDataReceived);
		/// 		imp.DataReceived -= new DataTransferEventHandler(OnDataReceived);
		/// 		imp.Connected -= new ConnectedEventHandler(OnConnected);
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	' HostResolved event handler.
		/// 	Private Sub OnHostResolved(ByVal sender As Object, ByVal e As HostResolvedEventArgs)
		/// 		Console.WriteLine("The host name of the server was resolved into IP address.")
		/// 	End Sub
		///
		/// 	' SocketConnected event handler.
		/// 	Private Sub OnSocketConnected(ByVal sender As Object, ByVal e As SocketConnectedEventArgs)
		/// 		Console.WriteLine("The server accepted the connection.")
		/// 	End Sub
		///
		/// 	' LowLevelDataReceived event handler.
		/// 	Private Sub OnLowLevelDataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		' Since SSL connection is not used, OnDataReceived and OnLowLevelDataReceived 
		/// 		' routines will produce the same output. This sample handles both events just 
		/// 		' to demonstrate that LowLevelDataReceived event is raised before the 
		/// 		' corresponding DataReceived event.
		/// 		' But in SSL case, DataReceived and LowLevelDataReceived event data would be 
		/// 		' completely different, and some LowLevelDataReceived events (such as ones 
		/// 		' occurred during the SSL handshake) would not be followed by DataReceived 
		/// 		' events at all, because the data sent or received during the SSL handshake 
		/// 		' does not relate to POP3 protocol and cannot be decoded into textual form.
		/// 		Console.WriteLine("Low level data received: [" &amp; System.Text.Encoding.Default.GetString(e.Data) &amp; "]")
		/// 	End Sub
		///
		/// 	' DataReceived event handler.
		/// 	Private Sub OnDataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		Console.WriteLine("Data received: [" &amp; System.Text.Encoding.Default.GetString(e.Data) &amp; "]")
		/// 	End Sub
		///
		/// 	' Connected event handler.
		/// 	Private Sub OnConnected(ByVal sender As Object, ByVal e As ConnectedEventArgs)
		/// 		Console.WriteLine("Successfully connected to the server.")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Subscribe to the events.
		/// 		AddHandler imp.HostResolved, AddressOf OnHostResolved
		/// 		AddHandler imp.SocketConnected, AddressOf OnSocketConnected
		/// 		AddHandler imp.LowLevelDataReceived, AddressOf OnLowLevelDataReceived
		/// 		AddHandler imp.DataReceived, AddressOf OnDataReceived
		/// 		AddHandler imp.Connected, AddressOf OnConnected
		///
		/// 		' Connect to the server and make the events get raised.
		/// 		imp.Connect("mail.company.com")
		///
		/// 		' Unsubscribe from the events.
		/// 		RemoveHandler imp.HostResolved, AddressOf OnHostResolved
		/// 		RemoveHandler imp.SocketConnected, AddressOf OnSocketConnected
		/// 		RemoveHandler imp.LowLevelDataReceived, AddressOf OnLowLevelDataReceived
		/// 		RemoveHandler imp.DataReceived, AddressOf OnDataReceived
		/// 		RemoveHandler imp.Connected, AddressOf OnConnected
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06000DF7 RID: 3575 RVA: 0x0003496C File Offset: 0x0003396C
		// (remove) Token: 0x06000DF8 RID: 3576 RVA: 0x000349A4 File Offset: 0x000339A4
		public event SocketConnectedEventHandler SocketConnected
		{
			[CompilerGenerated]
			add
			{
				SocketConnectedEventHandler socketConnectedEventHandler = this.l;
				SocketConnectedEventHandler socketConnectedEventHandler2;
				do
				{
					socketConnectedEventHandler2 = socketConnectedEventHandler;
					SocketConnectedEventHandler socketConnectedEventHandler3 = (SocketConnectedEventHandler)Delegate.Combine(socketConnectedEventHandler2, value);
					socketConnectedEventHandler = Interlocked.CompareExchange<SocketConnectedEventHandler>(ref this.l, socketConnectedEventHandler3, socketConnectedEventHandler2);
				}
				while (socketConnectedEventHandler != socketConnectedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SocketConnectedEventHandler socketConnectedEventHandler = this.l;
				SocketConnectedEventHandler socketConnectedEventHandler2;
				do
				{
					socketConnectedEventHandler2 = socketConnectedEventHandler;
					SocketConnectedEventHandler socketConnectedEventHandler3 = (SocketConnectedEventHandler)Delegate.Remove(socketConnectedEventHandler2, value);
					socketConnectedEventHandler = Interlocked.CompareExchange<SocketConnectedEventHandler>(ref this.l, socketConnectedEventHandler3, socketConnectedEventHandler2);
				}
				while (socketConnectedEventHandler != socketConnectedEventHandler2);
			}
		}

		/// <summary>
		/// <seealso cref="E:MailBee.ImapMail.Imap.SocketConnected" />
		/// Occurs when the connection with the server is successfully established.
		/// </summary>
		/// <remarks>This event indicates successful completion of the connection procedure, while
		/// <see cref="E:MailBee.ImapMail.Imap.SocketConnected" /> event (occurs before <see cref="E:MailBee.ImapMail.Imap.Connected" />) indicates
		/// the connection request from MailBee was accepted by the server, and the IMAP4
		/// connection procedure will now begin.</remarks>
		/// <example>This sample uses <see cref="E:MailBee.ImapMail.Imap.Connected" /> event to report
		/// the successful connection status into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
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
		/// 		Imap imp = new Imap();
		///
		/// 		// Subscribe to Connected event.
		/// 		imp.Connected += new ConnectedEventHandler(OnConnected);
		///
		/// 		imp.Connect("imap.domain.com");
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	' Connected event handler.
		/// 	Private Sub OnConnected(ByVal sender As Object, ByVal e As ConnectedEventArgs)
		/// 		Console.WriteLine("Successfully connected to the server.")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Subscribe to Connected event.
		/// 		AddHandler imp.Connected, AddressOf OnConnected
		///
		/// 		imp.Connect("imap.domain.com")
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06000DF9 RID: 3577 RVA: 0x000349DC File Offset: 0x000339DC
		// (remove) Token: 0x06000DFA RID: 3578 RVA: 0x00034A14 File Offset: 0x00033A14
		public event ConnectedEventHandler Connected
		{
			[CompilerGenerated]
			add
			{
				ConnectedEventHandler connectedEventHandler = this.m;
				ConnectedEventHandler connectedEventHandler2;
				do
				{
					connectedEventHandler2 = connectedEventHandler;
					ConnectedEventHandler connectedEventHandler3 = (ConnectedEventHandler)Delegate.Combine(connectedEventHandler2, value);
					connectedEventHandler = Interlocked.CompareExchange<ConnectedEventHandler>(ref this.m, connectedEventHandler3, connectedEventHandler2);
				}
				while (connectedEventHandler != connectedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				ConnectedEventHandler connectedEventHandler = this.m;
				ConnectedEventHandler connectedEventHandler2;
				do
				{
					connectedEventHandler2 = connectedEventHandler;
					ConnectedEventHandler connectedEventHandler3 = (ConnectedEventHandler)Delegate.Remove(connectedEventHandler2, value);
					connectedEventHandler = Interlocked.CompareExchange<ConnectedEventHandler>(ref this.m, connectedEventHandler3, connectedEventHandler2);
				}
				while (connectedEventHandler != connectedEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the connection with the server gets closed.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Disconnect" />
		/// </summary>
		/// <remarks>This event is raised in all the cases when the connection gets closed, including
		/// normal shutdown and failures.
		/// <note>If <see cref="M:MailBee.ImapMail.Imap.Abort" /> method is called, the connection is immediately
		/// closed, but no events (including <see cref="E:MailBee.ImapMail.Imap.Disconnected" />) are raised any longer.</note>
		/// </remarks>
		/// <example>This sample demonstrates that <see cref="E:MailBee.ImapMail.Imap.Disconnected" /> event raises even
		/// on failures (when <see cref="T:MailBee.MailBeeException" /> is thrown). The sample set very small timeout value
		/// (500 milliseconds), then attempts to connect to the IMAP4 server, log in the account, select Inbox folder, and
		/// download the first message. If the server or network connection is slow, the network operation will time out.
		/// Otherwise, it will succeed. But in both cases, <see cref="E:MailBee.ImapMail.Imap.Disconnected" /> will still be raised.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// Disconnected event handler.
		/// 	private static void OnDisconnected(object sender, DisconnectedEventArgs e)
		/// 	{
		/// 		if (e.IsNormalShutdown)
		/// 		{
		/// 			// LOGOUT command was sent to IMAP4 server.
		/// 			Console.WriteLine("Normally disconnected from the server.");
		/// 		}
		/// 		else
		/// 		{
		/// 			// Rough disconnect (due to failure). This will occur if the server
		/// 			// or network connection is quite slow and typical delay exceeds
		/// 			// 500 milliseconds timeout value which we set for this sample.
		/// 			Console.WriteLine("The connection was terminated.");
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Set relatively small timeout value. Under slow connection,
		/// 		// it may cause the connection to be closed due to timeout.
		/// 		imp.Timeout = 500;
		///
		/// 		// Subscribe to Disconnected event.
		/// 		imp.Disconnected += new DisconnectedEventHandler(OnDisconnected);
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.host.com");
		/// 		imp.Login("jdoe@host.com", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Download the first message in the inbox completely. If the connection is
		/// 		// slow, this may cause MailBee to terminate the connection and raise 
		/// 		// Disconnected event, and then throw MailBeeException (exceptions are 
		/// 		// enabled by default).
		/// 		MailMessage msg = imp.DownloadEntireMessage(1, false);
		///
		/// 		// Close the connection normally.
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	' Disconnected event handler.
		/// 	Private Sub OnDisconnected(ByVal sender As Object, ByVal e As DisconnectedEventArgs)
		/// 		If (e.IsNormalShutdown) Then
		/// 			' LOGOUT command was sent to IMAP4 server.
		/// 			Console.WriteLine("Normally disconnected from the server.")
		/// 		Else
		/// 			' Rough disconnect (due to failure). This will occur if the server
		/// 			' or network connection is quite slow and typical delay exceeds
		/// 			' 500 milliseconds timeout value which we set for this sample.
		/// 			Console.WriteLine("The connection was terminated.")
		/// 		End If
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Set relatively small timeout value. Under slow connection,
		/// 		' it may cause the connection to be closed due to timeout.
		/// 		imp.Timeout = 500
		///
		/// 		' Subscribe to Disconnected event.
		/// 		AddHandler imp.Disconnected, AddressOf OnDisconnected
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.host.com")
		/// 		imp.Login("jdoe@host.com", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Download the first message in the inbox completely. If the connection is
		/// 		' slow, this may cause MailBee to terminate the connection and raise 
		/// 		' Disconnected event, and then throw MailBeeException (exceptions are 
		/// 		' enabled by default).
		/// 		Dim msg As MailMessage = imp.DownloadEntireMessage(1, False)
		///
		/// 		' Close the connection normally.
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06000DFB RID: 3579 RVA: 0x00034A4C File Offset: 0x00033A4C
		// (remove) Token: 0x06000DFC RID: 3580 RVA: 0x00034A84 File Offset: 0x00033A84
		public event DisconnectedEventHandler Disconnected
		{
			[CompilerGenerated]
			add
			{
				DisconnectedEventHandler disconnectedEventHandler = this.n;
				DisconnectedEventHandler disconnectedEventHandler2;
				do
				{
					disconnectedEventHandler2 = disconnectedEventHandler;
					DisconnectedEventHandler disconnectedEventHandler3 = (DisconnectedEventHandler)Delegate.Combine(disconnectedEventHandler2, value);
					disconnectedEventHandler = Interlocked.CompareExchange<DisconnectedEventHandler>(ref this.n, disconnectedEventHandler3, disconnectedEventHandler2);
				}
				while (disconnectedEventHandler != disconnectedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				DisconnectedEventHandler disconnectedEventHandler = this.n;
				DisconnectedEventHandler disconnectedEventHandler2;
				do
				{
					disconnectedEventHandler2 = disconnectedEventHandler;
					DisconnectedEventHandler disconnectedEventHandler3 = (DisconnectedEventHandler)Delegate.Remove(disconnectedEventHandler2, value);
					disconnectedEventHandler = Interlocked.CompareExchange<DisconnectedEventHandler>(ref this.n, disconnectedEventHandler3, disconnectedEventHandler2);
				}
				while (disconnectedEventHandler != disconnectedEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the connection with the server becomes secure.
		/// <seealso cref="P:MailBee.ImapMail.Imap.SslMode" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.StartTls" />
		/// </summary>
		/// <remarks>This event is raised when TLS/SSL negotiation completes and TLS session successfully
		/// starts. Usually, this happens as a result of successful completion of <see cref="M:MailBee.ImapMail.Imap.StartTls" />
		/// method or if automatic TLS/SSL negotiation was requested via setting <see cref="P:MailBee.ImapMail.Imap.SslMode" /> property
		/// to non-<see cref="F:MailBee.Security.SslStartupMode.Manual" /> value.
		/// </remarks>
		/// <example>This console sample demonstrates that <see cref="E:MailBee.ImapMail.Imap.TlsStarted" /> event is raised during executing <see cref="M:MailBee.ImapMail.Imap.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" /> method
		/// when <see cref="P:MailBee.ImapMail.Imap.SslMode" /> property is set to <see cref="F:MailBee.Security.SslStartupMode.UseStartTls" /> value.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Security;
		///
		/// class Sample
		/// {
		/// 	// TlsStarted event handler.
		/// 	private static void OnTlsStarted(object sender, TlsStartedEventArgs e)
		/// 	{
		/// 		// This will happen during Login method execution.
		/// 		Console.WriteLine("TLS/SSL session started.");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Subscribe to TlsStarted event.
		/// 		imp.TlsStarted += new TlsStartedEventHandler(OnTlsStarted);
		///
		/// 		// Notify MailBee it should start TLS/SSL session when appropriate.
		/// 		// The connection is made to the regular port so that STARTTLS command
		/// 		// will be used to start TLS/SSL session.
		/// 		imp.SslMode = SslStartupMode.UseStartTls;
		///
		/// 		imp.Connect("imap.company.com");
		///
		/// 		Console.WriteLine("Connected to the server. Will login now...");
		///
		/// 		// TLS/SSL negotiation will take place here. Thus, user credentials
		/// 		// will be sent to the mail server already under secure TLS/SSL layer.
		/// 		imp.Login("jdoe", "secret");
		///
		/// 		Console.WriteLine("Logged in successfully.");
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Security
		///
		/// Module Sample
		/// 	' TlsStarted event handler.
		/// 	Private Sub OnTlsStarted(ByVal sender As Object, ByVal e As TlsStartedEventArgs)
		/// 		' This will happen during Login method execution.
		/// 		Console.WriteLine("TLS/SSL session started.")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Subscribe to TlsStarted event.
		/// 		AddHandler imp.TlsStarted, AddressOf OnTlsStarted
		///
		/// 		' Notify MailBee it should start TLS/SSL session when appropriate.
		/// 		' The connection is made to the regular port so that STARTTLS command
		/// 		' will be used to start TLS/SSL session.
		/// 		imp.SslMode = SslStartupMode.UseStartTls
		///
		/// 		imp.Connect("imap.company.com")
		///
		/// 		Console.WriteLine("Connected to the server. Will login now...")
		///
		/// 		' TLS/SSL negotiation will take place here. Thus, user credentials
		/// 		' will be sent to the mail server already under secure TLS/SSL layer.
		/// 		imp.Login("jdoe", "secret")
		///
		/// 		Console.WriteLine("Logged in successfully.")
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x14000035 RID: 53
		// (add) Token: 0x06000DFD RID: 3581 RVA: 0x00034ABC File Offset: 0x00033ABC
		// (remove) Token: 0x06000DFE RID: 3582 RVA: 0x00034AF4 File Offset: 0x00033AF4
		public event TlsStartedEventHandler TlsStarted
		{
			[CompilerGenerated]
			add
			{
				TlsStartedEventHandler tlsStartedEventHandler = this.o;
				TlsStartedEventHandler tlsStartedEventHandler2;
				do
				{
					tlsStartedEventHandler2 = tlsStartedEventHandler;
					TlsStartedEventHandler tlsStartedEventHandler3 = (TlsStartedEventHandler)Delegate.Combine(tlsStartedEventHandler2, value);
					tlsStartedEventHandler = Interlocked.CompareExchange<TlsStartedEventHandler>(ref this.o, tlsStartedEventHandler3, tlsStartedEventHandler2);
				}
				while (tlsStartedEventHandler != tlsStartedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				TlsStartedEventHandler tlsStartedEventHandler = this.o;
				TlsStartedEventHandler tlsStartedEventHandler2;
				do
				{
					tlsStartedEventHandler2 = tlsStartedEventHandler;
					TlsStartedEventHandler tlsStartedEventHandler3 = (TlsStartedEventHandler)Delegate.Remove(tlsStartedEventHandler2, value);
					tlsStartedEventHandler = Interlocked.CompareExchange<TlsStartedEventHandler>(ref this.o, tlsStartedEventHandler3, tlsStartedEventHandler2);
				}
				while (tlsStartedEventHandler != tlsStartedEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the component successfully authenticates the user on the server and logs
		/// in the user account.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" />
		/// </summary>
		/// <remarks>Usually, this event is raised on successful completion of <see cref="M:MailBee.ImapMail.Imap.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" /> method call.
		/// However, it's also raised when the server authenticates the client automatically
		/// (by external means, such as if the client connects from the trusted IP address) and sends PREAUTH response.</remarks>
		/// <example>This sample connects to the IMAP4 server and logs in the user account. The sample
		/// also checks if the <see cref="P:MailBee.ImapMail.Imap.IsLoggedIn" /> status was set to <b>true</b> after calling <see cref="M:MailBee.ImapMail.Imap.Connect(System.String,System.Int32,System.Net.Sockets.Socket,System.Net.EndPoint)" />.
		/// This is required to make sure the client has not already been authenticated via PREAUTH.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	private static string accountName = "Preauthenticated user";
		///
		/// 	// LoggedIn event handler.
		/// 	private static void OnLoggedIn(object sender, LoggedInEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Logged in as " + accountName);
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Subscribe to the LoggedIn event.
		/// 		imp.LoggedIn += new LoggedInEventHandler(OnLoggedIn);
		///
		/// 		// Connect to the server. It's possible the server will automatically
		/// 		// authenticate us in some cases. In other samples, we do not check
		/// 		// if the auto-login occurred but real-world applications should check this.
		/// 		imp.Connect("imap4.somedomain.com");
		///
		/// 		if (!imp.IsLoggedIn)
		/// 		{
		/// 			// Authenticate the user via Login()
		/// 			accountName = "jdoe";
		/// 			imp.Login(accountName, "secret");
		/// 		}
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Dim accountName As String = "Preauthenticated user"
		///
		/// 	' LoggedIn event handler.
		/// 	Private Sub OnLoggedIn(ByVal sender As Object, ByVal e As LoggedInEventArgs)
		/// 		Console.WriteLine("Logged in as " &amp; accountName)
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Subscribe to the LoggedIn event.
		/// 		AddHandler imp.LoggedIn, AddressOf OnLoggedIn
		///
		/// 		' Connect to the server. It's possible the server will automatically
		/// 		' authenticate us in some cases. In other samples, we do not check
		/// 		' if the auto-login occurred but real-world applications should check this.
		/// 		imp.Connect("imap4.somedomain.com")
		///
		/// 		If Not imp.IsLoggedIn Then
		/// 			' Authenticate the user via Login()
		/// 			accountName = "jdoe"
		/// 			imp.Login(accountName, "secret")
		/// 		End If
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x14000036 RID: 54
		// (add) Token: 0x06000DFF RID: 3583 RVA: 0x00034B2C File Offset: 0x00033B2C
		// (remove) Token: 0x06000E00 RID: 3584 RVA: 0x00034B64 File Offset: 0x00033B64
		public event LoggedInEventHandler LoggedIn
		{
			[CompilerGenerated]
			add
			{
				LoggedInEventHandler loggedInEventHandler = this.p;
				LoggedInEventHandler loggedInEventHandler2;
				do
				{
					loggedInEventHandler2 = loggedInEventHandler;
					LoggedInEventHandler loggedInEventHandler3 = (LoggedInEventHandler)Delegate.Combine(loggedInEventHandler2, value);
					loggedInEventHandler = Interlocked.CompareExchange<LoggedInEventHandler>(ref this.p, loggedInEventHandler3, loggedInEventHandler2);
				}
				while (loggedInEventHandler != loggedInEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				LoggedInEventHandler loggedInEventHandler = this.p;
				LoggedInEventHandler loggedInEventHandler2;
				do
				{
					loggedInEventHandler2 = loggedInEventHandler;
					LoggedInEventHandler loggedInEventHandler3 = (LoggedInEventHandler)Delegate.Remove(loggedInEventHandler2, value);
					loggedInEventHandler = Interlocked.CompareExchange<LoggedInEventHandler>(ref this.p, loggedInEventHandler3, loggedInEventHandler2);
				}
				while (loggedInEventHandler != loggedInEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when a FETCH response is received from the IMAP4 server and the method which receives
		/// mail messages or envelopes (such as <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />) is in progress.
		/// <seealso cref="E:MailBee.ImapMail.Imap.EnvelopeDataChunkReceived" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadMessageHeaders(System.String,System.Boolean)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadEntireMessage(System.Int64,System.Boolean)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadEntireMessages(System.String,System.Boolean)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />
		/// </summary>
		/// <remarks>
		/// <para>
		/// In the IMAP4 protocol, all message related information is returned as a series of FETCH responses (one response per each message).
		/// Each FETCH response may consist of various elements, and the most common of them is ENVELOPE. When processing the server response,
		/// MailBee parses every FETCH response into an <see cref="T:MailBee.ImapMail.Envelope" /> object.
		/// </para>
		/// <para>
		/// MailBee methods which download messages or envelopes raise <see cref="E:MailBee.ImapMail.Imap.EnvelopeDownloaded" /> event is raised each time a FETCH response was parsed and corresponding <see cref="T:MailBee.ImapMail.Envelope" />
		/// object created. Currently, the list of methods which raise <see cref="E:MailBee.ImapMail.Imap.EnvelopeDownloaded" /> and <see cref="E:MailBee.ImapMail.Imap.EnvelopeDataChunkReceived" /> events is as follows:
		/// <list type="bullet">
		/// <item><description><see cref="M:MailBee.ImapMail.Imap.DownloadMessageHeaders(System.String,System.Boolean)" /></description></item>
		/// <item><description><see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessage(System.Int64,System.Boolean)" /></description></item>
		/// <item><description><see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessages(System.String,System.Boolean)" /></description></item>
		/// <item><description><see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /></description></item>
		/// <item><description><see cref="M:MailBee.ImapMail.Imap.BeginDownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[],System.AsyncCallback,System.Object)" /></description></item>
		/// </list>
		/// </para>
		/// <para>
		/// Other methods never raise these events (even if deal with FETCH responses). For instance, <see cref="M:MailBee.ImapMail.Imap.GetFolderSize" /> method
		/// gets FETCH responses containing the size of each message for all messages in the folder. Although this method does receive FETCH
		/// responses, it does not raise <see cref="E:MailBee.ImapMail.Imap.EnvelopeDownloaded" /> and <see cref="E:MailBee.ImapMail.Imap.EnvelopeDataChunkReceived" /> events.
		/// </para>
		/// <para>
		/// The developer can use <see cref="P:MailBee.ImapMail.ImapEnvelopeDownloadedEventArgs.DownloadedEnvelope" /> property to access the downloaded envelope.
		/// <see cref="P:MailBee.ImapMail.Envelope.MessagePreview" /> contains a reference to the <see cref="T:MailBee.Mime.MailMessage" />
		/// object within the envelope.
		/// </para>
		/// <para><see cref="P:MailBee.ImapMail.ImapEnvelopeDownloadedEventArgs.DownloadedEnvelope" /> property is writable. For instance, the developer can set it to a null reference
		/// (<b>Nothing</b> in Visual Basic) to prevent this envelope from being added to the resulting collection. This can be used to filter
		/// incoming messages or to process messages directly in the event handler and avoid unnecessary memory overhead
		/// when the message is no longer needed.</para>
		/// <note>
		/// Sometimes, the mail server may send unilateral FETCH responses in addition to the requested ones. For instance,
		/// if the IMAP4 session lasts for a long period of time, and another client accesses the same folder simultaneously (for instance,
		/// downloads a message so it gets "\Seen" flag set), the server will also send unilateral FETCH response containing the updated flags
		/// of the amended message. Starting from MailBee.NET Objects v3.0, MailBee detects such unilateral responses and <see cref="E:MailBee.ImapMail.Imap.EnvelopeDownloaded" />
		/// event is NOT raised for them (<see cref="E:MailBee.ImapMail.Imap.MessageStatus" /> event is raised instead). Also, MailBee takes unilateral responses into account
		/// for calculating the folder statistics (total number of messages, number of unseen messages, etc).
		/// </note>
		/// </remarks>
		/// <example>This console sample displays the total size (via <see cref="M:MailBee.ImapMail.Imap.GetFolderSize" />) and the
		/// individual sizes (via <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />) of all messages in the folder.
		/// The logging into a file is enabled. The sample demonstrates <see cref="E:MailBee.ImapMail.Imap.EnvelopeDownloaded" /> is raised
		/// by <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method only (despite the fact that both <see cref="M:MailBee.ImapMail.Imap.GetFolderSize" />
		/// and <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> calls make the server to produce the same FETCH responses, the log file shows this).
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	// EnvelopeDownloaded event handler.
		/// 	private static void OnEnvelopeDownloaded(object sender,
		/// 		ImapEnvelopeDownloadedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Envelope (size and UID) of message #" +
		/// 			e.MessageNumber + " downloaded");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Enable logging to demonstrate GetFolderSize() and
		/// 		// DownloadEnvelopes(Imap.AllMessages, EnvelopeParts.Rfc822Size, 0)
		/// 		// produce the same requests and responses.
		/// 		imp.Log.Filename = @"C:\Temp\log.txt";
		/// 		imp.Log.Enabled = true;
		/// 		imp.Log.Clear();
		///
		/// 		// Subscribe to the EnvelopeDownloaded event.
		/// 		imp.EnvelopeDownloaded +=
		/// 			new ImapEnvelopeDownloadedEventHandler(OnEnvelopeDownloaded);
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.domain.com");
		/// 		imp.Login("jdoe", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Get the total size of all messages in the folder, and display it.
		/// 		Console.WriteLine("The total size of all messages in Inbox is: " +
		/// 			imp.GetFolderSize() + " bytes");
		///
		/// 		// Get the size of each message in the folder...
		/// 		EnvelopeCollection envs = imp.DownloadEnvelopes(Imap.AllMessages, false,
		/// 			EnvelopeParts.Rfc822Size, 0);
		///
		/// 		// ... and display it.
		/// 		foreach (Envelope env in envs)
		/// 		{
		/// 			Console.WriteLine("Size of message #" + env.MessageNumber + " is " +
		/// 				env.Size + " bytes");
		/// 		}
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	' EnvelopeDownloaded event handler.
		/// 	Private Sub OnEnvelopeDownloaded(ByVal sender As Object, ByVal e As ImapEnvelopeDownloadedEventArgs)
		/// 		Console.WriteLine("Envelope (size and UID) of message #" &amp; e.MessageNumber &amp; " downloaded")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Enable logging to demonstrate GetFolderSize() and
		/// 		' DownloadEnvelopes(Imap.AllMessages, EnvelopeParts.Rfc822Size, 0)
		/// 		' produce the same requests and responses.
		/// 		imp.Log.Filename = "C:\Temp\log.txt"
		/// 		imp.Log.Enabled = True
		/// 		imp.Log.Clear()
		///
		/// 		' Subscribe to the EnvelopeDownloaded event.
		/// 		AddHandler imp.EnvelopeDownloaded, AddressOf OnEnvelopeDownloaded
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Get the total size of all messages in the folder, and display it.
		/// 		Console.WriteLine("The total size of all messages in Inbox is: " &amp; _
		/// 			 imp.GetFolderSize() &amp; " bytes")
		///
		/// 		' Get the size of each message in the folder...
		/// 		Dim envs As EnvelopeCollection = imp.DownloadEnvelopes(Imap.AllMessages, _
		/// 			False, EnvelopeParts.Rfc822Size, 0)
		///
		/// 		' ... and display it.
		/// 		For Each env As Envelope In envs
		/// 			Console.WriteLine("Size of message #" &amp; env.MessageNumber &amp; _
		/// 				 " is " &amp; env.Size &amp; " bytes")
		/// 		Next
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x14000037 RID: 55
		// (add) Token: 0x06000E01 RID: 3585 RVA: 0x00034B9C File Offset: 0x00033B9C
		// (remove) Token: 0x06000E02 RID: 3586 RVA: 0x00034BD4 File Offset: 0x00033BD4
		public event ImapEnvelopeDownloadedEventHandler EnvelopeDownloaded
		{
			[CompilerGenerated]
			add
			{
				ImapEnvelopeDownloadedEventHandler imapEnvelopeDownloadedEventHandler = this.q;
				ImapEnvelopeDownloadedEventHandler imapEnvelopeDownloadedEventHandler2;
				do
				{
					imapEnvelopeDownloadedEventHandler2 = imapEnvelopeDownloadedEventHandler;
					ImapEnvelopeDownloadedEventHandler imapEnvelopeDownloadedEventHandler3 = (ImapEnvelopeDownloadedEventHandler)Delegate.Combine(imapEnvelopeDownloadedEventHandler2, value);
					imapEnvelopeDownloadedEventHandler = Interlocked.CompareExchange<ImapEnvelopeDownloadedEventHandler>(ref this.q, imapEnvelopeDownloadedEventHandler3, imapEnvelopeDownloadedEventHandler2);
				}
				while (imapEnvelopeDownloadedEventHandler != imapEnvelopeDownloadedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				ImapEnvelopeDownloadedEventHandler imapEnvelopeDownloadedEventHandler = this.q;
				ImapEnvelopeDownloadedEventHandler imapEnvelopeDownloadedEventHandler2;
				do
				{
					imapEnvelopeDownloadedEventHandler2 = imapEnvelopeDownloadedEventHandler;
					ImapEnvelopeDownloadedEventHandler imapEnvelopeDownloadedEventHandler3 = (ImapEnvelopeDownloadedEventHandler)Delegate.Remove(imapEnvelopeDownloadedEventHandler2, value);
					imapEnvelopeDownloadedEventHandler = Interlocked.CompareExchange<ImapEnvelopeDownloadedEventHandler>(ref this.q, imapEnvelopeDownloadedEventHandler3, imapEnvelopeDownloadedEventHandler2);
				}
				while (imapEnvelopeDownloadedEventHandler != imapEnvelopeDownloadedEventHandler2);
			}
		}

		/// <summary>
		/// Occurs on progress of downloading FETCH responses (containing message source data, envelopes, and other message-related information) from the server.
		/// <seealso cref="E:MailBee.ImapMail.Imap.DataReceived" />
		/// <seealso cref="E:MailBee.ImapMail.Imap.EnvelopeDownloaded" />
		/// </summary>
		/// <remarks>
		/// <para>This event is a special case of <see cref="E:MailBee.ImapMail.Imap.DataReceived" /> event. While
		/// <see cref="E:MailBee.ImapMail.Imap.DataReceived" /> event occurs when any data is received,
		/// <see cref="E:MailBee.ImapMail.Imap.EnvelopeDataChunkReceived" /> event indicates FETCH response containing envelope or message data is
		/// being received (see <see cref="E:MailBee.ImapMail.Imap.EnvelopeDownloaded" /> event for more information regarding FETCH responses).
		/// In other words, <see cref="E:MailBee.ImapMail.Imap.EnvelopeDataChunkReceived" /> event is a filtered version
		/// of more general <see cref="E:MailBee.ImapMail.Imap.DataReceived" /> event.</para>
		/// <para>When both <see cref="E:MailBee.ImapMail.Imap.DataReceived" /> and <see cref="E:MailBee.ImapMail.Imap.EnvelopeDataChunkReceived" />
		/// events are used, <see cref="E:MailBee.ImapMail.Imap.DataReceived" /> is raised first.</para>
		/// </remarks>
		/// <example>This sample completely downloads the last message in the inbox.
		/// Both <see cref="E:MailBee.ImapMail.Imap.DataReceived" /> and
		/// <see cref="E:MailBee.ImapMail.Imap.EnvelopeDataChunkReceived" /> events are handled, and the corresponding
		/// messages are printed into console when each of these events is raised. This sample
		/// demonstrates that <see cref="E:MailBee.ImapMail.Imap.DataReceived" /> is raised more often than
		/// <see cref="E:MailBee.ImapMail.Imap.EnvelopeDataChunkReceived" />.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// DataReceived event handler.
		/// 	private static void OnDataReceived(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		Console.WriteLine(e.Data.Length + " bytes received");
		/// 	}
		///
		/// 	// EnvelopeDataChunkReceived event handler.
		/// 	private static void OnEnvelopeDataChunkReceived(object sender,
		/// 		ImapEnvelopeDataChunkReceivedEventArgs e)
		/// 	{
		/// 		Console.WriteLine(e.BytesJustReceived +
		/// 			" bytes of the FETCH response series received");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Subscribe to events.
		/// 		imp.DataReceived += new DataTransferEventHandler(OnDataReceived);
		/// 		imp.EnvelopeDataChunkReceived +=
		/// 			new ImapEnvelopeDataChunkReceivedEventHandler(OnEnvelopeDataChunkReceived);
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("imap.company.com");
		/// 		imp.Login("jdoe@company.com", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Completely download the last message in the inbox.
		/// 		MailMessage msg = imp.DownloadEntireMessage(imp.MessageCount, false);
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	' DataReceived event handler.
		/// 	Private Sub OnDataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		Console.WriteLine(e.Data.Length &amp; " bytes received")
		/// 	End Sub
		///
		/// 	' EnvelopeDataChunkReceived event handler.
		/// 	Private Sub OnEnvelopeDataChunkReceived(ByVal sender As Object, ByVal e As ImapEnvelopeDataChunkReceivedEventArgs)
		/// 		Console.WriteLine(e.BytesJustReceived &amp; " bytes of the FETCH response series received")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Subscribe to events.
		/// 		AddHandler imp.DataReceived, AddressOf OnDataReceived
		/// 		AddHandler imp.EnvelopeDataChunkReceived, AddressOf OnEnvelopeDataChunkReceived
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Completely download the last message in the inbox.
		/// 		Dim msg As MailBee.Mime.MailMessage = imp.DownloadEntireMessage(imp.MessageCount, False)
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x14000038 RID: 56
		// (add) Token: 0x06000E03 RID: 3587 RVA: 0x00034C0C File Offset: 0x00033C0C
		// (remove) Token: 0x06000E04 RID: 3588 RVA: 0x00034C44 File Offset: 0x00033C44
		public event ImapEnvelopeDataChunkReceivedEventHandler EnvelopeDataChunkReceived
		{
			[CompilerGenerated]
			add
			{
				ImapEnvelopeDataChunkReceivedEventHandler imapEnvelopeDataChunkReceivedEventHandler = this.r;
				ImapEnvelopeDataChunkReceivedEventHandler imapEnvelopeDataChunkReceivedEventHandler2;
				do
				{
					imapEnvelopeDataChunkReceivedEventHandler2 = imapEnvelopeDataChunkReceivedEventHandler;
					ImapEnvelopeDataChunkReceivedEventHandler imapEnvelopeDataChunkReceivedEventHandler3 = (ImapEnvelopeDataChunkReceivedEventHandler)Delegate.Combine(imapEnvelopeDataChunkReceivedEventHandler2, value);
					imapEnvelopeDataChunkReceivedEventHandler = Interlocked.CompareExchange<ImapEnvelopeDataChunkReceivedEventHandler>(ref this.r, imapEnvelopeDataChunkReceivedEventHandler3, imapEnvelopeDataChunkReceivedEventHandler2);
				}
				while (imapEnvelopeDataChunkReceivedEventHandler != imapEnvelopeDataChunkReceivedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				ImapEnvelopeDataChunkReceivedEventHandler imapEnvelopeDataChunkReceivedEventHandler = this.r;
				ImapEnvelopeDataChunkReceivedEventHandler imapEnvelopeDataChunkReceivedEventHandler2;
				do
				{
					imapEnvelopeDataChunkReceivedEventHandler2 = imapEnvelopeDataChunkReceivedEventHandler;
					ImapEnvelopeDataChunkReceivedEventHandler imapEnvelopeDataChunkReceivedEventHandler3 = (ImapEnvelopeDataChunkReceivedEventHandler)Delegate.Remove(imapEnvelopeDataChunkReceivedEventHandler2, value);
					imapEnvelopeDataChunkReceivedEventHandler = Interlocked.CompareExchange<ImapEnvelopeDataChunkReceivedEventHandler>(ref this.r, imapEnvelopeDataChunkReceivedEventHandler3, imapEnvelopeDataChunkReceivedEventHandler2);
				}
				while (imapEnvelopeDataChunkReceivedEventHandler != imapEnvelopeDataChunkReceivedEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the IMAP4 server reports mailbox or server status information to the client.
		/// <seealso cref="E:MailBee.ImapMail.Imap.MessageStatus" />
		/// </summary>
		/// <remarks>
		/// <para>
		/// The server sends the status response to the client when a command is completed
		/// or there is a state change of the server or the currently folder, etc.
		/// </para>
		/// <para>MailBee raises this event when it receives any of the following responses from the server:
		/// OK, NO, BAD, PREAUTH, BYE, or FLAGS.</para>
		/// <para>
		/// The real-world application should subscribe to this event and at least check <see cref="P:MailBee.ImapMail.ImapServerStatusEventArgs.IsAlert" />
		/// property value. If it's <b>true</b>, it means the server sent [ALERT] response along with the human-readable message, and
		/// the application must present the supplied <see cref="P:MailBee.ImapMail.ImapServerStatusEventArgs.HumanReadable" />
		/// text to the user. For instance, the server may tell clients it's about to shutdown in a short while.
		/// </para>
		/// </remarks>
		/// <example>This sample connects to the server, logs in the account, selects inbox, and receives envelopes
		/// of all messages. If the server sends [ALERT] response during this time, it's displayed to the user.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	// ServerStatus event handler.
		/// 	private static void OnServerStatus(object sender,
		/// 		ImapServerStatusEventArgs e)
		/// 	{
		/// 		if (e.IsAlert)
		/// 		{
		/// 			Console.WriteLine("The server warns: " + e.HumanReadable);
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Subscribe to ServerStatus event.
		/// 		imp.ServerStatus +=
		/// 			new ImapServerStatusEventHandler(OnServerStatus);
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com");
		/// 		imp.Login("jdoe", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Download envelopes of all message in the inbox.
		/// 		EnvelopeCollection envs = imp.DownloadEnvelopes(Imap.AllMessages, false);
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	' ServerStatus event handler.
		/// 	Private Sub OnServerStatus(ByVal sender As Object, ByVal e As ImapServerStatusEventArgs)
		/// 		If e.IsAlert Then
		/// 			Console.WriteLine("The server warns: " &amp; e.HumanReadable)
		/// 		End If
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Subscribe to ServerStatus event.
		/// 		AddHandler imp.ServerStatus, AddressOf OnServerStatus
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("mail.company.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Download envelopes of all message in the inbox.
		/// 		Dim envs As EnvelopeCollection = imp.DownloadEnvelopes(Imap.AllMessages, False)
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x14000039 RID: 57
		// (add) Token: 0x06000E05 RID: 3589 RVA: 0x00034C7C File Offset: 0x00033C7C
		// (remove) Token: 0x06000E06 RID: 3590 RVA: 0x00034CB4 File Offset: 0x00033CB4
		public event ImapServerStatusEventHandler ServerStatus
		{
			[CompilerGenerated]
			add
			{
				ImapServerStatusEventHandler imapServerStatusEventHandler = this.s;
				ImapServerStatusEventHandler imapServerStatusEventHandler2;
				do
				{
					imapServerStatusEventHandler2 = imapServerStatusEventHandler;
					ImapServerStatusEventHandler imapServerStatusEventHandler3 = (ImapServerStatusEventHandler)Delegate.Combine(imapServerStatusEventHandler2, value);
					imapServerStatusEventHandler = Interlocked.CompareExchange<ImapServerStatusEventHandler>(ref this.s, imapServerStatusEventHandler3, imapServerStatusEventHandler2);
				}
				while (imapServerStatusEventHandler != imapServerStatusEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				ImapServerStatusEventHandler imapServerStatusEventHandler = this.s;
				ImapServerStatusEventHandler imapServerStatusEventHandler2;
				do
				{
					imapServerStatusEventHandler2 = imapServerStatusEventHandler;
					ImapServerStatusEventHandler imapServerStatusEventHandler3 = (ImapServerStatusEventHandler)Delegate.Remove(imapServerStatusEventHandler2, value);
					imapServerStatusEventHandler = Interlocked.CompareExchange<ImapServerStatusEventHandler>(ref this.s, imapServerStatusEventHandler3, imapServerStatusEventHandler2);
				}
				while (imapServerStatusEventHandler != imapServerStatusEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when the IMAP4 server informs the client of any changes to mail messages in the currently selected folder.
		/// <seealso cref="E:MailBee.ImapMail.Imap.ServerStatus" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.Idle" />
		/// </summary>
		/// <remarks>
		/// MailBee raises this event when any of the following is received from the server:
		/// <list type="bullet">
		/// <item><description>Unilateral FETCH response containing flag updates to a message (for instance, certain message was read or marked answered by another mail agent)</description></item>
		/// <item><description>EXISTS response informing the client of the new number of all messages in the folder</description></item>
		/// <item><description>RECENT response informing the client of the new number of recent messages in the folder</description></item>
		/// <item><description>EXPUNGE response containing message number of the mail message which had been permanently deleted from the mailbox</description></item>
		/// </list>
		/// This event is often used in conjunction with <see cref="E:MailBee.ImapMail.Imap.ServerStatus" /> event during idling (see <see cref="M:MailBee.ImapMail.Imap.Idle" />) for keeping the application informed of any changes in the monitored folder.
		/// </remarks>
		/// <example>The example is available in <see cref="M:MailBee.ImapMail.Imap.Idle" /> topic.</example>
		// Token: 0x1400003A RID: 58
		// (add) Token: 0x06000E07 RID: 3591 RVA: 0x00034CEC File Offset: 0x00033CEC
		// (remove) Token: 0x06000E08 RID: 3592 RVA: 0x00034D24 File Offset: 0x00033D24
		public event ImapMessageStatusEventHandler MessageStatus
		{
			[CompilerGenerated]
			add
			{
				ImapMessageStatusEventHandler imapMessageStatusEventHandler = this.t;
				ImapMessageStatusEventHandler imapMessageStatusEventHandler2;
				do
				{
					imapMessageStatusEventHandler2 = imapMessageStatusEventHandler;
					ImapMessageStatusEventHandler imapMessageStatusEventHandler3 = (ImapMessageStatusEventHandler)Delegate.Combine(imapMessageStatusEventHandler2, value);
					imapMessageStatusEventHandler = Interlocked.CompareExchange<ImapMessageStatusEventHandler>(ref this.t, imapMessageStatusEventHandler3, imapMessageStatusEventHandler2);
				}
				while (imapMessageStatusEventHandler != imapMessageStatusEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				ImapMessageStatusEventHandler imapMessageStatusEventHandler = this.t;
				ImapMessageStatusEventHandler imapMessageStatusEventHandler2;
				do
				{
					imapMessageStatusEventHandler2 = imapMessageStatusEventHandler;
					ImapMessageStatusEventHandler imapMessageStatusEventHandler3 = (ImapMessageStatusEventHandler)Delegate.Remove(imapMessageStatusEventHandler2, value);
					imapMessageStatusEventHandler = Interlocked.CompareExchange<ImapMessageStatusEventHandler>(ref this.t, imapMessageStatusEventHandler3, imapMessageStatusEventHandler2);
				}
				while (imapMessageStatusEventHandler != imapMessageStatusEventHandler2);
			}
		}

		/// <summary>
		/// Ticks every 10 milliseconds while in idle state.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Idle" />
		/// </summary>
		/// <remarks>
		/// This event is useful for performing background activities (such as UI updates)
		/// when the execution of the program is blocked within <see cref="M:MailBee.ImapMail.Imap.Idle" /> method call.
		/// </remarks>
		/// <example>The example is available in <see cref="M:MailBee.ImapMail.Imap.Idle" /> topic.</example>
		// Token: 0x1400003B RID: 59
		// (add) Token: 0x06000E09 RID: 3593 RVA: 0x00034D5C File Offset: 0x00033D5C
		// (remove) Token: 0x06000E0A RID: 3594 RVA: 0x00034D94 File Offset: 0x00033D94
		public event ImapIdlingEventHandler Idling
		{
			[CompilerGenerated]
			add
			{
				ImapIdlingEventHandler imapIdlingEventHandler = this.u;
				ImapIdlingEventHandler imapIdlingEventHandler2;
				do
				{
					imapIdlingEventHandler2 = imapIdlingEventHandler;
					ImapIdlingEventHandler imapIdlingEventHandler3 = (ImapIdlingEventHandler)Delegate.Combine(imapIdlingEventHandler2, value);
					imapIdlingEventHandler = Interlocked.CompareExchange<ImapIdlingEventHandler>(ref this.u, imapIdlingEventHandler3, imapIdlingEventHandler2);
				}
				while (imapIdlingEventHandler != imapIdlingEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				ImapIdlingEventHandler imapIdlingEventHandler = this.u;
				ImapIdlingEventHandler imapIdlingEventHandler2;
				do
				{
					imapIdlingEventHandler2 = imapIdlingEventHandler;
					ImapIdlingEventHandler imapIdlingEventHandler3 = (ImapIdlingEventHandler)Delegate.Remove(imapIdlingEventHandler2, value);
					imapIdlingEventHandler = Interlocked.CompareExchange<ImapIdlingEventHandler>(ref this.u, imapIdlingEventHandler3, imapIdlingEventHandler2);
				}
				while (imapIdlingEventHandler != imapIdlingEventHandler2);
			}
		}

		/// <summary>
		/// Specifies the message set (sequence) which includes all messages in the folder.
		/// </summary>
		/// <value>"1:*" string.</value>
		/// <remarks>
		/// This constant can be passed as <i>messageIndexSet</i> parameter
		/// value to <see cref="T:MailBee.ImapMail.Imap" /> class methods which accept this parameter (for instance, <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean)" />) to specify
		/// that ALL messages in the currently selected folder should be processed (downloaded, deleted, etc).
		/// </remarks>
		// Token: 0x040008D4 RID: 2260
		public const string AllMessages = "1:*";

		// Token: 0x040008D5 RID: 2261
		private bool a;

		// Token: 0x040008D6 RID: 2262
		[CompilerGenerated]
		private EventHandler b;

		// Token: 0x040008D7 RID: 2263
		private ISite c;

		// Token: 0x040008D8 RID: 2264
		[CompilerGenerated]
		private ErrorEventHandler d;

		// Token: 0x040008D9 RID: 2265
		[CompilerGenerated]
		private LogNewEntryEventHandler e;

		// Token: 0x040008DA RID: 2266
		[CompilerGenerated]
		private DataTransferEventHandler f;

		// Token: 0x040008DB RID: 2267
		[CompilerGenerated]
		private DataTransferEventHandler g;

		// Token: 0x040008DC RID: 2268
		[CompilerGenerated]
		private DataTransferEventHandler h;

		// Token: 0x040008DD RID: 2269
		[CompilerGenerated]
		private DataTransferEventHandler i;

		// Token: 0x040008DE RID: 2270
		[CompilerGenerated]
		private HostResolvedEventHandler j;

		// Token: 0x040008DF RID: 2271
		[CompilerGenerated]
		private SocketCreatingEventHandler k;

		// Token: 0x040008E0 RID: 2272
		[CompilerGenerated]
		private SocketConnectedEventHandler l;

		// Token: 0x040008E1 RID: 2273
		[CompilerGenerated]
		private ConnectedEventHandler m;

		// Token: 0x040008E2 RID: 2274
		[CompilerGenerated]
		private DisconnectedEventHandler n;

		// Token: 0x040008E3 RID: 2275
		[CompilerGenerated]
		private TlsStartedEventHandler o;

		// Token: 0x040008E4 RID: 2276
		[CompilerGenerated]
		private LoggedInEventHandler p;

		// Token: 0x040008E5 RID: 2277
		[CompilerGenerated]
		private ImapEnvelopeDownloadedEventHandler q;

		// Token: 0x040008E6 RID: 2278
		[CompilerGenerated]
		private ImapEnvelopeDataChunkReceivedEventHandler r;

		// Token: 0x040008E7 RID: 2279
		[CompilerGenerated]
		private ImapServerStatusEventHandler s;

		// Token: 0x040008E8 RID: 2280
		[CompilerGenerated]
		private ImapMessageStatusEventHandler t;

		// Token: 0x040008E9 RID: 2281
		[CompilerGenerated]
		private ImapIdlingEventHandler u;

		// Token: 0x040008EA RID: 2282
		private global::a.f.o v;

		// Token: 0x040008EB RID: 2283
		private bool w;
	}
}
