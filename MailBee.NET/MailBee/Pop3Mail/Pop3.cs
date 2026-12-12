using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using a;
using a.a;
using MailBee.Mime;
using MailBee.Proxy;
using MailBee.Security;

namespace MailBee.Pop3Mail
{
	/// <summary>
	/// Provides properties and methods for connecting to a POP3 server and
	/// downloading and deleting e-mail messages from a user account inbox.
	/// </summary>
	/// <remarks>You can perform the following operations using this class:
	/// <list type="bullet">
	/// <item><description>Download entire messages with body and attachments</description></item>
	/// <item><description>Download message headers (and optionally, the part of message bodies)</description></item>
	/// <item><description>Delete messages from the POP3 server</description></item>
	/// <item><description>Send user-defined commands to the POP3 server</description></item>
	/// <item><description>Login to a user account using a number of authentication methods (including secure methods and <see cref="T:MailBee.OAuth2" />)</description></item>
	/// <item><description>Take advantage of POP3 pipelining which dramatically speeds up batch retrieval or deleting messages</description></item>
	/// <item><description>Collect inbox statistics like number of messages and total size of all messages</description></item>
	/// <item><description>Download entire messages or message headers with a single line of code (using static methods)</description></item>
	/// <item><description>Establish secure connection with TLS/SSL enabled POP3 server</description></item>
	/// <item><description>Establish connection via a proxy server (SOCKS4, SOCKS5, and HTTP proxy are supported)</description></item>
	/// </list>
	/// </remarks>
	/// <example>This sample connects to a POP3 server, logs in using the most secure method
	/// supported by this server, downloads headers for the first 10 messages in the inbox, and prints From:, To:, and
	/// Subject: field values for every message into Console.
	/// <code lang="C#">
	/// // To use the code below, import MailBee namespaces at the top of your code
	/// using MailBee;
	/// using MailBee.Pop3Mail;
	/// using MailBee.Mime;
	///
	/// // The actual code (put it into a method of your class).
	/// Pop3 pop = new Pop3();
	/// pop.Connect("mail.domain.com");
	/// pop.Login("jdoe", "secret");
	/// MailMessageCollection msgs = pop.DownloadMessageHeaders(1, 10);
	/// foreach (MailMessage msg in msgs)
	/// {
	/// 	Console.WriteLine("From: " + msg.From.Email + ", To: " + msg.To.AsString + ", Subject: " + msg.Subject);
	/// }
	/// pop.Disconnect();
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespaces at the top of your code
	/// Imports MailBee
	/// Imports MailBee.Pop3Mail
	/// Imports MailBee.Mime
	///
	/// ' The actual code (put it into a method of your class).
	/// Dim pop As New Pop3
	/// pop.Connect("mail.domain.com")
	/// pop.Login("jdoe", "secret")
	/// Dim msgs As MailMessageCollection = pop.DownloadMessageHeaders(1, 10)
	/// For Each msg As MailMessage In msgs
	/// 	Console.WriteLine("From: " &amp; msg.From.Email &amp; ", To: " &amp; msg.To.AsString &amp; ", Subject: " &amp; msg.Subject)
	/// Next
	/// pop.Disconnect()
	/// </code>
	/// </example>
	// Token: 0x0200057A RID: 1402
	public class Pop3 : IComponent
	{
		/// <summary>
		/// Creates an instance of <see cref="T:MailBee.Pop3Mail.Pop3" /> class.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET POP3 not licensed.</exception>
		/// <remarks>This overload requires the license key be already set (such as with <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property,
		/// app.config, web.config, or in Windows registry).</remarks>
		/// <overloads>Creates an instance of <see cref="T:MailBee.Pop3Mail.Pop3" /> class.</overloads>
		// Token: 0x06002E6C RID: 11884 RVA: 0x000DEBD0 File Offset: 0x000DDBD0
		public Pop3()
			: this(null)
		{
		}

		/// <summary>
		/// Creates and unlocks an instance of <see cref="T:MailBee.Pop3Mail.Pop3" /> class.
		/// </summary>
		/// <param name="licenseKey">The license key. Can be a null reference (<b>Nothing</b> in Visual Basic) in case
		/// if the product is already unlocked (the license key was specified in app.config, web.config, Windows registry, or
		/// in <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property).</param>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET POP3 not licensed and the supplied license key is invalid.</exception>
		// Token: 0x06002E6D RID: 11885 RVA: 0x000DEBDC File Offset: 0x000DDBDC
		public Pop3(string licenseKey)
		{
			this.r = new global::a.a.h(this);
			Pop3.a(licenseKey);
			this.b = null;
			this.s = false;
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
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.Connect(System.String,System.Int32,System.Boolean)" />.
		/// </summary>
		/// <param name="serverName">The name or IP address of the POP3 server.</param>
		/// <param name="port">The port on which to communicate with the server. The standard POP3 port is 110. For TLS/SSL connections, dedicated port is 995
		/// (however, TLS/SSL connections via regular port are possible too, see <see cref="P:MailBee.Pop3Mail.Pop3.SslMode" /> and <see cref="M:MailBee.Pop3Mail.Pop3.StartTls" /> topics).</param>
		/// <param name="pipelining">Specifies whether to use commands pipelining if it's supported by the server.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if a connection attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E6E RID: 11886 RVA: 0x000DEC7F File Offset: 0x000DDC7F
		public Task<bool> ConnectAsync(string serverName, int port, bool pipelining)
		{
			return this.r.a(serverName, port, pipelining);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.Connect(System.String,System.Int32)" />.
		/// </summary>
		/// <param name="serverName">The name or IP address of the POP3 server.</param>
		/// <param name="port">The port on which to communicate with the server. The standard POP3 port is 110. For TLS/SSL connections, dedicated port is 995
		/// (however, TLS/SSL connections via regular port are possible too, see <see cref="P:MailBee.Pop3Mail.Pop3.SslMode" /> and <see cref="M:MailBee.Pop3Mail.Pop3.StartTls" /> topics).</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if a connection attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E6F RID: 11887 RVA: 0x000DEC8F File Offset: 0x000DDC8F
		public Task<bool> ConnectAsync(string serverName, int port)
		{
			return this.r.a(serverName, port);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.Connect(System.String)" />.
		/// </summary>
		/// <param name="serverName">The name or IP address of the POP3 server.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if a connection attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E70 RID: 11888 RVA: 0x000DEC9E File Offset: 0x000DDC9E
		public Task<bool> ConnectAsync(string serverName)
		{
			return this.r.t(serverName);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.Disconnect" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E71 RID: 11889 RVA: 0x000DECAC File Offset: 0x000DDCAC
		public Task<bool> DisconnectAsync()
		{
			return this.r.my();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" />.
		/// </summary>
		/// <param name="targetName">The Service Principal Name (SPN) of the POP3 server. Only used with GSSAPI authentication method.
		/// If an empty string, NTLM method will be used for GSSAPI. If a null reference (<b>Nothing</b> in Visual Basic),
		/// MailBee will autodetect SPN as "POP3/<i>serverName</i>" and use Kerberos for GSSAPI. If set to a non-empty string, MailBee will also select Kerberos for GSSAPI and use this value as SPN.</param>
		/// <param name="domain">The user account domain on the server. Only used with NTLM and GSSAPI authentication methods. You can leave it a null reference to use the current domain.</param>
		/// <param name="accountName">The user account name on the server (can be empty for NTLM and GSSAPI).</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when logging in a mailbox.</param>
		/// <param name="authOptions">Specifies the options which affect login process.</param>
		/// <param name="authUserDefined">A reference to the instance of user defined authentication method,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if user defined authentication is not used.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if a login attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E72 RID: 11890 RVA: 0x000DECB9 File Offset: 0x000DDCB9
		public Task<bool> LoginAsync(string targetName, string domain, string accountName, string password, AuthenticationMethods authMethods, AuthenticationOptions authOptions, SaslMethod authUserDefined)
		{
			return this.r.a(targetName, domain, accountName, password, authMethods, authOptions, authUserDefined);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" />.
		/// </summary>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when logging in a mailbox.</param>
		/// <param name="authOptions">Specifies the options which affect login process.</param>
		/// <param name="authUserDefined">A reference to the instance of user defined authentication method,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if user defined authentication is not used.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if a login attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E73 RID: 11891 RVA: 0x000DECD1 File Offset: 0x000DDCD1
		public Task<bool> LoginAsync(string accountName, string password, AuthenticationMethods authMethods, AuthenticationOptions authOptions, SaslMethod authUserDefined)
		{
			return this.r.a(accountName, password, authMethods, authOptions, authUserDefined);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,MailBee.AuthenticationMethods)" />.
		/// </summary>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when logging in a mailbox.
		/// or a null reference (<b>Nothing</b> in Visual Basic) if user defined authentication is not used.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if a login attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E74 RID: 11892 RVA: 0x000DECE5 File Offset: 0x000DDCE5
		public Task<bool> LoginAsync(string accountName, string password, AuthenticationMethods authMethods)
		{
			return this.r.a(accountName, password, authMethods);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String)" />.
		/// </summary>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if a login attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E75 RID: 11893 RVA: 0x000DECF5 File Offset: 0x000DDCF5
		public Task<bool> LoginAsync(string accountName, string password)
		{
			return this.r.g(accountName, password);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.StartTls" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if TLS/SSL negotiation succeeded and the connection is now secured with TLS/SSL layer; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E76 RID: 11894 RVA: 0x000DED04 File Offset: 0x000DDD04
		public Task<bool> StartTlsAsync()
		{
			return this.r.m0();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.Noop" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E77 RID: 11895 RVA: 0x000DED11 File Offset: 0x000DDD11
		public Task<bool> NoopAsync()
		{
			return this.r.mz();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.Noop2" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E78 RID: 11896 RVA: 0x000DED1E File Offset: 0x000DDD1E
		public Task<bool> Noop2Async()
		{
			return this.r.ac();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.ResetDeletes" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E79 RID: 11897 RVA: 0x000DED2B File Offset: 0x000DDD2B
		public Task<bool> ResetDeletesAsync()
		{
			return this.r.x();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.Last" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is the message number of the last message ever accessed, or 0 if no messages have ever
		/// been accessed in the mailbox; on failure, -1�</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E7A RID: 11898 RVA: 0x000DED38 File Offset: 0x000DDD38
		public Task<int> LastAsync()
		{
			return this.r.aa();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.GetExtensions" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is the key-value list of the server capabilities, or a null reference
		/// (<b>Nothing</b> in Visual Basic) if the capabilities list is not available.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E7B RID: 11899 RVA: 0x000DED45 File Offset: 0x000DDD45
		public Task<StringDictionary> GetExtensionsAsync()
		{
			return this.r.y();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.GetSupportedAuthMethods" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is a set of flags indicating which authentication methods are supported by the server.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E7C RID: 11900 RVA: 0x000DED52 File Offset: 0x000DDD52
		public Task<AuthenticationMethods> GetSupportedAuthMethodsAsync()
		{
			return this.r.z();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.DeleteMessage(System.Int32)" />.
		/// </summary>
		/// <param name="index">The ordinal position of the message in the inbox.
		/// It must be in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />.
		/// Can be negative in the range from -1 to -<see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />, i.e. -1 denotes the last e-mail in the inbox.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the message has been flagged for deletion; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E7D RID: 11901 RVA: 0x000DED5F File Offset: 0x000DDD5F
		public Task<bool> DeleteMessageAsync(int index)
		{
			return this.r.c(index);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.DeleteMessages(System.Int32,System.Int32)" />.
		/// </summary>
		/// <param name="startIndex">The ordinal position (in the inbox) of the first message
		/// in the range being deleted.</param>
		/// <param name="count">Number of messages to be flagged for deletion, or -1 to
		/// indicate that all messages in the range <paramref name="startIndex" /> to
		/// <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" /> must be flagged for deletion.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the messages have been flagged for deletion
		/// or <paramref name="count" /> is 0; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E7E RID: 11902 RVA: 0x000DED6D File Offset: 0x000DDD6D
		public Task<bool> DeleteMessagesAsync(int startIndex, int count)
		{
			return this.r.f(startIndex, count);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.DeleteMessages" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the messages have been flagged for deletion or the inbox
		/// is empty; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E7F RID: 11903 RVA: 0x000DED7C File Offset: 0x000DDD7C
		public Task<bool> DeleteMessagesAsync()
		{
			return this.r.f(-1, -1);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessage(System.Int32)" />.
		/// </summary>
		/// <param name="index">The ordinal position of the message in the inbox.
		/// It must be in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />.
		/// Can be negative in the range from -1 to -<see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />, i.e. -1 denotes the last e-mail in the inbox.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// On success, the value of <i>TResult</i> parameter is a <see cref="T:MailBee.Mime.MailMessage" /> object containing the entire message, including
		/// the message header, all the body parts and attachments;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E80 RID: 11904 RVA: 0x000DED8B File Offset: 0x000DDD8B
		public Task<MailMessage> DownloadEntireMessageAsync(int index)
		{
			return this.r.e(index, -1);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessages" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// On success, the value of <i>TResult</i> parameter is a <see cref="T:MailBee.Mime.MailMessageCollection" /> containing the downloaded messages;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E81 RID: 11905 RVA: 0x000DED9A File Offset: 0x000DDD9A
		public Task<MailMessageCollection> DownloadEntireMessagesAsync()
		{
			return this.r.c(-1, -1, -1);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessages(System.Int32,System.Int32)" />.
		/// </summary>
		/// <param name="startIndex">The ordinal position (in the inbox) of the first message
		/// in the range to be downloaded.</param>
		/// <param name="count">Number of messages to be downloaded, or -1 to
		/// indicate that all messages in the range <paramref name="startIndex" /> to
		/// <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" /> must be downloaded.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// On success, the value of <i>TResult</i> parameter is a <see cref="T:MailBee.Mime.MailMessageCollection" /> containing the downloaded messages;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E82 RID: 11906 RVA: 0x000DEDAA File Offset: 0x000DDDAA
		public Task<MailMessageCollection> DownloadEntireMessagesAsync(int startIndex, int count)
		{
			return this.r.c(startIndex, count, -1);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeader(System.Int32)" />.
		/// </summary>
		/// <param name="index">The ordinal position of the message in the inbox.
		/// It must be in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />.
		/// Can be negative in the range from -1 to -<see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />, i.e. -1 denotes the last e-mail in the inbox.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// On success, the value of <i>TResult</i> parameter is a <see cref="T:MailBee.Mime.MailMessage" /> object containing the downloaded message header;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E83 RID: 11907 RVA: 0x000DEDBA File Offset: 0x000DDDBA
		public Task<MailMessage> DownloadMessageHeaderAsync(int index)
		{
			return this.r.e(index, 0);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeader(System.Int32,System.Int32)" />.
		/// </summary>
		/// <param name="index">The ordinal position of the message in the inbox.
		/// It must be in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />.
		/// Can be negative in the range from -1 to -<see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />, i.e. -1 denotes the last e-mail in the inbox.</param>
		/// <param name="bodyLineCount">Number of lines of the message source body to download
		/// in addition to the message source header, or -1 to download the entire message.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// On success, the value of <i>TResult</i> parameter is a <see cref="T:MailBee.Mime.MailMessage" /> object containing the downloaded partial message;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E84 RID: 11908 RVA: 0x000DEDC9 File Offset: 0x000DDDC9
		public Task<MailMessage> DownloadMessageHeaderAsync(int index, int bodyLineCount)
		{
			return this.r.e(index, bodyLineCount);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// On success, the value of <i>TResult</i> parameter is a <see cref="T:MailBee.Mime.MailMessageCollection" /> object containing the downloaded message headers;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E85 RID: 11909 RVA: 0x000DEDD8 File Offset: 0x000DDDD8
		public Task<MailMessageCollection> DownloadMessageHeadersAsync()
		{
			return this.r.c(-1, -1, 0);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32)" />.
		/// </summary>
		/// <param name="startIndex">The ordinal position (in the inbox) of the first message
		/// in the range to be downloaded.</param>
		/// <param name="count">Number of messages to be downloaded, or -1 to
		/// indicate that all messages in the range <paramref name="startIndex" /> to
		/// <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" /> must be downloaded.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// On success, the value of <i>TResult</i> parameter is a <see cref="T:MailBee.Mime.MailMessageCollection" /> object containing the downloaded message headers;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E86 RID: 11910 RVA: 0x000DEDE8 File Offset: 0x000DDDE8
		public Task<MailMessageCollection> DownloadMessageHeadersAsync(int startIndex, int count)
		{
			return this.r.c(startIndex, count, 0);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32,System.Int32)" />.
		/// </summary>
		/// <param name="startIndex">The ordinal position (in the inbox) of the first message
		/// in the range to be downloaded.</param>
		/// <param name="count">Number of messages to be downloaded, or -1 to
		/// indicate that all messages in the range <paramref name="startIndex" /> to
		/// <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" /> must be downloaded.</param>
		/// <param name="bodyLineCount">Number of lines of the message source body to download
		/// in addition to the message source header, or -1 to download the entire messages.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// On success, the value of <i>TResult</i> parameter is a <see cref="T:MailBee.Mime.MailMessageCollection" /> object containing the downloaded message headers;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E87 RID: 11911 RVA: 0x000DEDF8 File Offset: 0x000DDDF8
		public Task<MailMessageCollection> DownloadMessageHeadersAsync(int startIndex, int count, int bodyLineCount)
		{
			return this.r.c(startIndex, count, bodyLineCount);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.ExecuteCustomCommand(System.String,System.Boolean)" />.
		/// </summary>
		/// <param name="commandString">User-defined command text (including line terminator).</param>
		/// <param name="multiLineResponse"><b>true</b> if the given command returns multi-line response
		/// on success; <b>false</b> if the given command always produces single-line response.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the command was executed successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E88 RID: 11912 RVA: 0x000DEE08 File Offset: 0x000DDE08
		public Task<bool> ExecuteCustomCommandAsync(string commandString, bool multiLineResponse)
		{
			return this.r.c(commandString, multiLineResponse);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.GetMessageSizes" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is a zero-based array of lengths (in bytes) of all messages in the inbox
		/// or a null reference (<b>Nothing</b> in Visual Basic) in case of an error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E89 RID: 11913 RVA: 0x000DEE17 File Offset: 0x000DDE17
		public Task<int[]> GetMessageSizesAsync()
		{
			return this.r.af();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Pop3Mail.Pop3.GetMessageUids" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is a zero-based array of Unique-ID strings of all messages in the inbox
		/// or a null reference (<b>Nothing</b> in Visual Basic) in case of an error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002E8A RID: 11914 RVA: 0x000DEE24 File Offset: 0x000DDE24
		public Task<string[]> GetMessageUidsAsync()
		{
			return this.r.ae();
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
		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06002E8B RID: 11915 RVA: 0x000DEE31 File Offset: 0x000DDE31
		// (set) Token: 0x06002E8C RID: 11916 RVA: 0x000DEE3D File Offset: 0x000DDE3D
		[Obsolete("This property is obsolete. Use MailBee.Global.LicenseKey instead.")]
		public static string LicenseKey
		{
			get
			{
				return Resources.Instance.LicenseKeyIsWriteOnlyWarning;
			}
			set
			{
				Global.u = bn.a(value, typeof(Pop3));
			}
		}

		/// <summary>
		/// Gets the number of days left to the date of the trial license key expiration.
		/// </summary>
		/// <value>An integer value which contains the number of days left to the date of
		/// the trial license key expiration, or -1 if the permanent license key is used.</value>
		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06002E8D RID: 11917 RVA: 0x000DEE54 File Offset: 0x000DDE54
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
		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06002E8E RID: 11918 RVA: 0x000DEE60 File Offset: 0x000DDE60
		// (set) Token: 0x06002E8F RID: 11919 RVA: 0x000DEE72 File Offset: 0x000DDE72
		public ISynchronizeInvoke SynchronizingObject
		{
			get
			{
				return this.r.bp().d();
			}
			set
			{
				this.r.bp().a(value);
			}
		}

		/// <summary>
		/// Gets the version of the MailBee assembly.
		/// </summary>
		/// <value>A string which contains the version of the MailBee assembly in
		/// MajorVersion.MinorVersion.Revision.Build format.</value>
		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06002E90 RID: 11920 RVA: 0x000DEE85 File Offset: 0x000DDE85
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
		/// to call <see cref="M:MailBee.Pop3Mail.Pop3.Disconnect" /> method to close the connections and free the resources.</remarks>
		// Token: 0x06002E91 RID: 11921 RVA: 0x000DEE8C File Offset: 0x000DDE8C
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
		/// call <see cref="M:MailBee.Pop3Mail.Pop3.Dispose" /> method of the base class.</remarks>
		// Token: 0x06002E92 RID: 11922 RVA: 0x000DEE95 File Offset: 0x000DDE95
		protected virtual void Dispose(bool disposing)
		{
			if (!this.s)
			{
				if (disposing)
				{
					this.r.bo();
					if (this.a != null)
					{
						this.a(this, EventArgs.Empty);
					}
				}
				this.s = true;
			}
		}

		/// <summary>
		/// Occurs after the component was disposed.
		/// </summary>
		// Token: 0x1400003F RID: 63
		// (add) Token: 0x06002E93 RID: 11923 RVA: 0x000DEED0 File Offset: 0x000DDED0
		// (remove) Token: 0x06002E94 RID: 11924 RVA: 0x000DEF08 File Offset: 0x000DDF08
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
		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06002E95 RID: 11925 RVA: 0x000DEF3D File Offset: 0x000DDF3D
		// (set) Token: 0x06002E96 RID: 11926 RVA: 0x000DEF45 File Offset: 0x000DDF45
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

		// Token: 0x06002E97 RID: 11927 RVA: 0x000DEF4E File Offset: 0x000DDF4E
		internal bool m()
		{
			return this.c != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.ErrorOccurred" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.ErrorOccurred" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002E98 RID: 11928 RVA: 0x000DEF59 File Offset: 0x000DDF59
		protected internal void OnErrorOccurred(ErrorEventArgs args)
		{
			this.r.bp().a(this.c, this, args);
		}

		// Token: 0x06002E99 RID: 11929 RVA: 0x000DEF73 File Offset: 0x000DDF73
		internal bool o()
		{
			return this.d != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.LogNewEntry" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.LogNewEntry" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002E9A RID: 11930 RVA: 0x000DEF7E File Offset: 0x000DDF7E
		protected internal void OnLogNewEntry(LogNewEntryEventArgs args)
		{
			this.r.bp().a(this.d, this, args);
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
		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06002E9B RID: 11931 RVA: 0x000DEF98 File Offset: 0x000DDF98
		public bool IsBusy
		{
			get
			{
				return this.r.bc();
			}
		}

		/// <summary>
		/// Forces MailBee to cancel all pending operations and close all opened connections
		/// as soon as possible.
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.IsAborted" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.ResetState" />
		/// </summary>
		/// <remarks>
		/// <para>A method which was in progress when <see cref="M:MailBee.Pop3Mail.Pop3.Abort" /> method has been called
		/// will throw <see cref="T:MailBee.MailBeeUserAbortException" />
		/// (unless <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is not <b>false</b>).
		/// If the component was not doing any work at the moment (<see cref="P:MailBee.Pop3Mail.Pop3.IsBusy" /> was <b>false</b>),
		/// the connection is aborted but no exception is thrown.</para>
		/// <para>This method tries to abort the current network operation immediately, which works for all cases except of
		/// resolving a domain name into IP address. Due to .NET framework limitations, this operation cannot be aborted.
		/// Thus, sometimes you may experience a several seconds delay between calling this method and getting <see cref="T:MailBee.MailBeeUserAbortException" />
		/// (the time needed for DNS resolve to complete).</para>
		/// <note>No events will be raised after this method has been called.</note>
		/// To restore the component from the aborted state, the developer can use <see cref="M:MailBee.Pop3Mail.Pop3.ResetState" />
		/// method.
		/// </remarks>
		// Token: 0x06002E9C RID: 11932 RVA: 0x000DEFA5 File Offset: 0x000DDFA5
		public void Abort()
		{
			this.r.bd();
		}

		/// <summary>
		/// Waits until the currently running (if any) asynchronous method is finished.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException"><see cref="P:MailBee.Pop3Mail.Pop3.RaiseEventsViaMessageLoop" /> is <b>true</b></exception>
		/// <remarks>
		/// <note>.NET 4.5+ apps should use XXXAsync methods which can be awaited. The current method is suitable for BeginXXX/EndXXX methods only which
		/// are now deprecated.</note>
		/// This method should only be used in WinForms applications in the scenarios when the application message loop
		/// is blocked and events raised by asynchronous methods get no chance to be processed.
		/// <note type="caution"><see cref="P:MailBee.Pop3Mail.Pop3.RaiseEventsViaMessageLoop" /> property
		/// must be set to <b>false</b> prior to using this method. This is required in order
		/// to switch event marshalling mechanism from sending events to the application message loop
		/// to the internal thread-independent event processor.</note>
		/// <para>Usually, when the developer uses asynchronous methods which might raise events,
		/// it's not possible to use methods like <see cref="M:System.Threading.WaitHandle.WaitOne(System.Int32,System.Boolean)" />,
		/// since they would block the message loop and thus prevent events (which are raised
		/// on the message loop thread) from getting processed. <see cref="M:MailBee.Pop3Mail.Pop3.Wait" /> method provides an alternative
		/// approach which addresses the problem.</para>
		/// <para>Another alternative (in WinForms application) to using <see cref="M:MailBee.Pop3Mail.Pop3.Wait" /> method
		/// is to never block the application message loop. See <see cref="M:MailBee.Pop3Mail.Pop3.BeginExecuteCustomCommand(System.String,System.Boolean,System.AsyncCallback,System.Object)" />
		/// method for the code example.</para>
		/// <note>In many cases, it's easier not to use events at all but derive a new class from
		/// <see cref="T:MailBee.Pop3Mail.Pop3" /> class and override corresponding <i>OnEventName</i> method in order
		/// to get the developer-supplied code executed. See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method
		/// documentation for more information.</note>
		/// </remarks>
		// Token: 0x06002E9D RID: 11933 RVA: 0x000DEFB2 File Offset: 0x000DDFB2
		[Obsolete("This method is obsolete in .NET 4.5+.")]
		public void Wait()
		{
			this.r.bg();
		}

		/// <summary>
		/// Waits the completion of the currently running (if any) asynchronous method
		/// for the specified amount of time.
		/// </summary>
		/// <param name="timeoutInterval">The amount of time (in milliseconds) the method will wait
		/// completion of the currently running asynchronous method before returning <b>false</b>.</param>
		/// <returns><b>true</b> if the asynchronous method has finished execution during the specified
		/// amount of time, <b>false</b> if it's still running.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException"><see cref="P:MailBee.Pop3Mail.Pop3.RaiseEventsViaMessageLoop" /> is <b>true</b></exception>
		/// <remarks>
		/// <note>.NET 4.5+ apps should use XXXAsync methods which can be awaited. The current method is suitable for BeginXXX/EndXXX methods only which
		/// are now deprecated.</note>
		/// This method should only be used in WinForms applications in the scenarios when the application message loop
		/// is blocked and events raised by asynchronous methods get no chance to be processed.
		/// <note type="caution"><see cref="P:MailBee.Pop3Mail.Pop3.RaiseEventsViaMessageLoop" /> property
		/// must be set to <b>false</b> prior to using this method. This is required in order
		/// to switch event marshalling mechanism from sending events to the application message loop
		/// to the internal thread-independent event processor.</note>
		/// Usually, when the developer wants to use asynchronous methods which might raise events
		/// in a WinForm application,
		/// it's not possible to use methods like <see cref="M:System.Threading.WaitHandle.WaitOne(System.Int32,System.Boolean)" />,
		/// since they would block the message loop and thus prevent events (which are raised
		/// on the message loop thread) from getting processed. <see cref="M:MailBee.Pop3Mail.Pop3.Wait" /> method provides an alternative
		/// approach which addresses the problem.
		/// <note>The developer can also use this method with <paramref name="timeoutInterval" /> set to 0 in
		/// order to process currently pending MailBee events. This is useful if some lengthy work
		/// is performed on the message loop thread, and the developer wants to periodically
		/// let MailBee events get processed and then continue the lengthy work without waiting
		/// for the completion of the asynchronous method. See <see cref="M:MailBee.Pop3Mail.Pop3.BeginConnect(System.String,System.Int32,System.Boolean,System.AsyncCallback,System.Object)" /> method
		/// for examples.</note>
		/// Another alternative (in WinForms application) to using <see cref="M:MailBee.Pop3Mail.Pop3.Wait" /> method
		/// is to never block the application message loop. See <see cref="M:MailBee.Pop3Mail.Pop3.BeginExecuteCustomCommand(System.String,System.Boolean,System.AsyncCallback,System.Object)" />
		/// method for the code example.
		/// <note>In many cases, it's easier not to use events at all but derive a new class from
		/// <see cref="T:MailBee.Pop3Mail.Pop3" /> class and override corresponding <i>OnEventName</i> method in order
		/// to get the developer-supplied code executed. See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method
		/// documentation for more information.</note> 
		/// </remarks>
		// Token: 0x06002E9E RID: 11934 RVA: 0x000DEFBF File Offset: 0x000DDFBF
		[Obsolete("This method is obsolete in .NET 4.5+.")]
		public bool Wait(int timeoutInterval)
		{
			return this.r.g(timeoutInterval);
		}

		/// <summary>
		/// Indicates whether <see cref="M:MailBee.Pop3Mail.Pop3.Abort" /> method has been called for the component.
		/// </summary>
		/// <value><b>true</b> if <see cref="M:MailBee.Pop3Mail.Pop3.Abort" /> method has already been called;
		/// otherwise, <b>false</b>. The default value is <b>false</b>.</value>
		/// <remarks>
		/// <para>In aborted state, the component does not raise any events, and most methods, if called,
		/// will immediately return an error or throw an exception.</para>
		/// <para><see cref="M:MailBee.Pop3Mail.Pop3.ResetState" /> method can be used to restore the component
		/// back to operational state.</para>
		/// </remarks>
		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06002E9F RID: 11935 RVA: 0x000DEFCD File Offset: 0x000DDFCD
		public bool IsAborted
		{
			get
			{
				return this.r.bf();
			}
		}

		/// <summary>
		/// Returns a textual description of the last error.
		/// </summary>
		/// <returns>A string value containing a textual description of the last error.</returns>
		/// <remarks>Error descriptions can be localized or edited by deriving from <see cref="T:MailBee.Resources" />
		/// class.</remarks>
		// Token: 0x06002EA0 RID: 11936 RVA: 0x000DEFDA File Offset: 0x000DDFDA
		public string GetErrorDescription()
		{
			return this.r.l1();
		}

		/// <summary>
		/// Gets a numeric code of the last error.
		/// </summary>
		/// <value>An integer value containing a numeric code of the last error. The default value is 0.</value>
		/// <remarks>The error code is one of constants defined in <see cref="T:MailBee.ErrorCodes" /> class.</remarks>
		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06002EA1 RID: 11937 RVA: 0x000DEFE7 File Offset: 0x000DDFE7
		public int LastResult
		{
			get
			{
				return this.r.l2();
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
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Log.Enabled = true;
		/// pop.Log.Filename = @"C:\Temp\log.txt";
		/// pop.Connect("mail.domain.com");
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Log.Enabled = True
		/// pop.Log.Filename = "C:\Temp\log.txt"
		/// pop.Connect("mail.domain.com")
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06002EA2 RID: 11938 RVA: 0x000DEFF4 File Offset: 0x000DDFF4
		public Logger Log
		{
			get
			{
				return this.r.bi();
			}
		}

		/// <summary>
		/// Gets or sets whether the component will raise any events. 
		/// </summary>
		/// <value>A bool value indicating whether the component will raise any events.
		/// The default value is <b>true</b>.</value>
		/// <remarks>If this propery is <b>false</b>, <i>OnEventName</i> methods will also not be called.</remarks>
		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06002EA3 RID: 11939 RVA: 0x000DF001 File Offset: 0x000DE001
		// (set) Token: 0x06002EA4 RID: 11940 RVA: 0x000DF00E File Offset: 0x000DE00E
		public bool RaiseEvents
		{
			get
			{
				return this.r.bq();
			}
			set
			{
				this.r.k(value);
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
		/// this property to <b>false</b> and use <see cref="M:MailBee.Pop3Mail.Pop3.Wait" /> method to wait until
		/// asynchronous MailBee method is finished. See <see cref="M:MailBee.Pop3Mail.Pop3.Wait" /> method for more information.
		/// <para>The above also applies to synchronous methods if they are called on worker (non-UI) threads.
		/// If, however, the application does not use asynchronous methods of MailBee (and never calls its
		/// synchronous methods on non-UI threads), it should NOT attempt to set <see cref="P:MailBee.Pop3Mail.Pop3.RaiseEventsViaMessageLoop" />
		/// to <b>false</b> or use <see cref="M:MailBee.Pop3Mail.Pop3.Wait" /> method.</para>
		/// <note>If you develop non-WinForms application (such as web or console application),
		/// you do not need to set this property or use <see cref="M:MailBee.Pop3Mail.Pop3.Wait" /> method regardless
		/// if the application uses worker threads or not.</note>
		/// Another alternative (in WinForms application) to using <see cref="M:MailBee.Pop3Mail.Pop3.Wait" /> method
		/// is to never block the application message loop. See <see cref="M:MailBee.Pop3Mail.Pop3.BeginExecuteCustomCommand(System.String,System.Boolean,System.AsyncCallback,System.Object)" />
		/// method for the code example.</remarks>
		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06002EA5 RID: 11941 RVA: 0x000DF01C File Offset: 0x000DE01C
		// (set) Token: 0x06002EA6 RID: 11942 RVA: 0x000DF029 File Offset: 0x000DE029
		public bool RaiseEventsViaMessageLoop
		{
			get
			{
				return this.r.bb();
			}
			set
			{
				this.r.j(value);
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
		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06002EA7 RID: 11943 RVA: 0x000DF037 File Offset: 0x000DE037
		// (set) Token: 0x06002EA8 RID: 11944 RVA: 0x000DF044 File Offset: 0x000DE044
		public Encoding RequestEncoding
		{
			get
			{
				return this.r.bk();
			}
			set
			{
				this.r.lt(value);
			}
		}

		/// <summary>
		/// Gets or sets the encoding used to convert a byte data received from the server into a string.
		/// </summary>
		/// <value>A reference to the encoding object used to convert a byte data received from the server
		/// into a string. The default value is <see cref="P:MailBee.Global.DefaultEncoding" />.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><i>value</i> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06002EA9 RID: 11945 RVA: 0x000DF052 File Offset: 0x000DE052
		// (set) Token: 0x06002EAA RID: 11946 RVA: 0x000DF05F File Offset: 0x000DE05F
		public Encoding ResponseEncoding
		{
			get
			{
				return this.r.bm();
			}
			set
			{
				this.r.lu(value);
			}
		}

		/// <summary>
		/// Gets or sets whether the component will throw exceptions on errors.
		/// </summary>
		/// <value>A bool value indicating whether the component will throw exceptions
		/// on errors. The default value is <b>true</b>.</value>
		/// <remarks>When exceptions are disabled and an error occurs, the component methods return <b>false</b>
		/// (or a null reference (<b>Nothing</b> in Visual Basic) if the method normally returns
		/// an object). You can use <see cref="P:MailBee.Pop3Mail.Pop3.LastResult" />,
		/// <see cref="M:MailBee.Pop3Mail.Pop3.GetErrorDescription" />, <see cref="M:MailBee.Pop3Mail.Pop3.GetServerResponse" />,
		/// <see cref="M:MailBee.Pop3Mail.Pop3.GetSocketError" /> members to get more information about the error.
		/// <note>Even if this property is set to <b>false</b>, the exceptions which occur
		/// due to errors in MailBee usage will still be thrown. Typical examples of such
		/// errors are: passing invalid arguments to methods, calling methods or settings
		/// properties in illegal state (for instance, an attempt to start an asynchronous
		/// method while another asynchronous method is not yet finished), etc. Such exceptions
		/// indicate programming errors in the application being developed, and thus cannot be
		/// supressed.</note>
		/// <para>
		/// <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> property does not control whether to throw exceptions which occur due to
		/// logging errors (such as "log file cannot be written to", etc). To control whether logging
		/// exceptions should be thrown, the developer can use <see cref="P:MailBee.Logger.DisableOnException">Log.DisableOnException</see>
		/// property.
		/// </para>
		/// </remarks>
		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06002EAB RID: 11947 RVA: 0x000DF06D File Offset: 0x000DE06D
		// (set) Token: 0x06002EAC RID: 11948 RVA: 0x000DF07A File Offset: 0x000DE07A
		public bool ThrowExceptions
		{
			get
			{
				return this.r.be();
			}
			set
			{
				this.r.ls(value);
			}
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x000DF088 File Offset: 0x000DE088
		internal bool a()
		{
			return this.e != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.DataReceived" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002EAE RID: 11950 RVA: 0x000DF093 File Offset: 0x000DE093
		protected internal void OnDataReceived(DataTransferEventArgs args)
		{
			this.r.bp().a(this.e, this, args);
		}

		// Token: 0x06002EAF RID: 11951 RVA: 0x000DF0AD File Offset: 0x000DE0AD
		internal bool e()
		{
			return this.f != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.DataSent" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.DataSent" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002EB0 RID: 11952 RVA: 0x000DF0B8 File Offset: 0x000DE0B8
		protected internal void OnDataSent(DataTransferEventArgs args)
		{
			this.r.bp().a(this.f, this, args);
		}

		/// <summary>
		/// Returns the underlying <see cref="T:System.Net.Sockets.Socket" /> MailBee uses for the
		/// current network connection.
		/// </summary>
		/// <returns>A reference to the underlying <see cref="T:System.Net.Sockets.Socket" /> MailBee uses for the
		/// current network connection, or a null reference if there is no active connection.</returns>
		/// <remarks>In case of UWP edition, this method returns <b>StreamSocket</b> instead.</remarks>
		// Token: 0x06002EB1 RID: 11953 RVA: 0x000DF0D2 File Offset: 0x000DE0D2
		public Socket GetSocket()
		{
			return this.r.lv();
		}

		/// <summary>
		/// Returns the underlying <see cref="T:System.IO.Stream" /> MailBee uses for the
		/// current network connection.
		/// </summary>
		/// <returns>A reference to the underlying <see cref="T:System.IO.Stream" /> MailBee uses for the
		/// current network connection, or a null reference (<b>Nothing</b> in Visual Basic) if there is no active
		/// connection.</returns>
		/// <remarks>Typically this will be an instance of a class inherited from <see cref="T:System.Net.Sockets.NetworkStream" /> or <see cref="T:System.Net.Security.SslStream" />.</remarks>
		// Token: 0x06002EB2 RID: 11954 RVA: 0x000DF0DF File Offset: 0x000DE0DF
		public Stream GetStream()
		{
			return this.r.ba();
		}

		/// <summary>
		/// Returns a Win32 error code of the last socket-related error.
		/// </summary>
		/// <returns>An integer value containing the last socket-related error code, or 0 if there is no error.</returns>
		/// <remarks>This error code is obtained from <see cref="P:System.ComponentModel.Win32Exception.NativeErrorCode" />.</remarks>
		// Token: 0x06002EB3 RID: 11955 RVA: 0x000DF0EC File Offset: 0x000DE0EC
		public int GetSocketError()
		{
			return this.r.lw();
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x000DF0F9 File Offset: 0x000DE0F9
		internal bool g()
		{
			return this.g != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataReceived" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataReceived" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002EB5 RID: 11957 RVA: 0x000DF104 File Offset: 0x000DE104
		protected internal void OnLowLevelDataReceived(DataTransferEventArgs args)
		{
			this.r.bp().a(this.g, this, args);
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x000DF11E File Offset: 0x000DE11E
		internal bool b()
		{
			return this.h != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataSent" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataSent" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002EB7 RID: 11959 RVA: 0x000DF129 File Offset: 0x000DE129
		protected internal void OnLowLevelDataSent(DataTransferEventArgs args)
		{
			this.r.bp().a(this.h, this, args);
		}

		// Token: 0x06002EB8 RID: 11960 RVA: 0x000DF143 File Offset: 0x000DE143
		internal bool d()
		{
			return this.i != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.HostResolved" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.HostResolved" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002EB9 RID: 11961 RVA: 0x000DF14E File Offset: 0x000DE14E
		protected internal void OnHostResolved(HostResolvedEventArgs args)
		{
			this.r.bp().a(this.i, this, args);
		}

		// Token: 0x06002EBA RID: 11962 RVA: 0x000DF168 File Offset: 0x000DE168
		internal bool k()
		{
			return this.j != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.SocketCreating" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.SocketCreating" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002EBB RID: 11963 RVA: 0x000DF173 File Offset: 0x000DE173
		protected internal void OnSocketCreating(SocketCreatingEventArgs args)
		{
			this.r.bp().a(this.j, this, args);
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x000DF18D File Offset: 0x000DE18D
		internal bool h()
		{
			return this.k != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.SocketConnected" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.SocketConnected" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002EBD RID: 11965 RVA: 0x000DF198 File Offset: 0x000DE198
		protected internal void OnSocketConnected(SocketConnectedEventArgs args)
		{
			this.r.bp().a(this.k, this, args);
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x000DF1B2 File Offset: 0x000DE1B2
		internal bool c()
		{
			return this.l != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.Connected" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.Connected" />
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.RaiseEventsViaMessageLoop" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>
		/// <para>When <see cref="P:MailBee.Pop3Mail.Pop3.RaiseEventsViaMessageLoop" /> is <b>true</b> (i.e. default value),
		/// MailBee uses this method to raise <see cref="E:MailBee.Pop3Mail.Pop3.Connected" /> event. In WinForms application,
		/// the event will be raised on the message loop thread. In other applications (such as
		/// web or console applications), threading is not a concern, and the current thread
		/// MailBee is running on will be used.</para>
		/// <para>You can override this method in a derived class to force MailBee execute your own code
		/// instead of raising <see cref="E:MailBee.Pop3Mail.Pop3.Connected" /> event. This may help to avoid threading issues
		/// in WinForms applications (because events may not be raised if the message loop thread
		/// is blocked for some reason, while calling overridden methods does not depend on the message
		/// loop thread state).</para>
		/// <para>Another solution of this problem is setting <see cref="P:MailBee.Pop3Mail.Pop3.RaiseEventsViaMessageLoop" /> to <b>false</b>
		/// and using <see cref="M:MailBee.Pop3Mail.Pop3.Wait" /> method to block the message loop thread if needed. This way, you do not need
		/// to derive any descendant class from <see cref="T:MailBee.Pop3Mail.Pop3" /> class.</para>
		/// </remarks>
		// Token: 0x06002EBF RID: 11967 RVA: 0x000DF1BD File Offset: 0x000DE1BD
		protected internal void OnConnected(ConnectedEventArgs args)
		{
			this.r.bp().a(this.l, this, args);
		}

		// Token: 0x06002EC0 RID: 11968 RVA: 0x000DF1D7 File Offset: 0x000DE1D7
		internal bool j()
		{
			return this.m != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.Disconnected" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.Disconnected" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002EC1 RID: 11969 RVA: 0x000DF1E2 File Offset: 0x000DE1E2
		protected internal void OnDisconnected(DisconnectedEventArgs args)
		{
			this.r.bp().a(this.m, this, args);
		}

		// Token: 0x06002EC2 RID: 11970 RVA: 0x000DF1FC File Offset: 0x000DE1FC
		internal bool l()
		{
			return this.n != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.TlsStarted" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.TlsStarted" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002EC3 RID: 11971 RVA: 0x000DF207 File Offset: 0x000DE207
		protected internal void OnTlsStarted(TlsStartedEventArgs args)
		{
			this.r.bp().a(this.n, this, args);
		}

		// Token: 0x06002EC4 RID: 11972 RVA: 0x000DF221 File Offset: 0x000DE221
		internal bool f()
		{
			return this.o != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.LoggedIn" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.LoggedIn" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002EC5 RID: 11973 RVA: 0x000DF22C File Offset: 0x000DE22C
		protected internal void OnLoggedIn(LoggedInEventArgs args)
		{
			this.r.bp().a(this.o, this, args);
		}

		/// <summary>
		/// Disconnects from the POP3 server and releases any used resources.
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>On successful completion of this method, all the messages marked as deleted
		/// during the POP3 session are physically deleted by the server. If this method fails,
		/// the connection is still closed and all network resources are freed, but it's undefined
		/// whether the messages marked for deletion were really deleted or not.</remarks>
		/// <example>This sample deletes the first message in the inbox.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class)
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		/// pop.DeleteMessage(1);
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		/// pop.DeleteMessage(1)
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EC6 RID: 11974 RVA: 0x000DF246 File Offset: 0x000DE246
		public bool Disconnect()
		{
			return this.r.lo(true);
		}

		/// <summary>
		/// Begins an asynchronous request for a disconnection from the server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.Disconnect" />
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous disconnection.</returns>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.Pop3Mail.Pop3.Disconnect" />.</remarks>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		// Token: 0x06002EC7 RID: 11975 RVA: 0x000DF254 File Offset: 0x000DE254
		[Obsolete("This method is obsolete in .NET 4.5+. Use DisconnectAsync instead.")]
		public IAsyncResult BeginDisconnect(AsyncCallback callback, object state)
		{
			return this.r.lp(callback, state);
		}

		/// <summary>
		/// Ends a pending asynchronous disconnection request.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.BeginDisconnect(System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002EC8 RID: 11976 RVA: 0x000DF263 File Offset: 0x000DE263
		public bool EndDisconnect()
		{
			return this.r.az();
		}

		/// <summary>
		/// Sends a NOOP command to the server.
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This method is useful for keeping the connection alive when there is no real activity.
		/// However, some POP3 servers may ignore this command and still close the connection.
		/// If this is the case, you may use <see cref="M:MailBee.Pop3Mail.Pop3.Noop2" /> method instead.</remarks>
		// Token: 0x06002EC9 RID: 11977 RVA: 0x000DF270 File Offset: 0x000DE270
		public bool Noop()
		{
			return this.r.lq(true);
		}

		/// <summary>
		/// Resets the internal state of the component.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This method will close the connection if it's open, and will remove <see cref="P:MailBee.Pop3Mail.Pop3.IsAborted" />
		/// status if <see cref="M:MailBee.Pop3Mail.Pop3.Abort" /> method was previously called. Typically, the developer may use this
		/// method to reuse the component after it went into aborted state due to <see cref="M:MailBee.Pop3Mail.Pop3.Abort" /> method call.</remarks>
		// Token: 0x06002ECA RID: 11978 RVA: 0x000DF27E File Offset: 0x000DE27E
		public void ResetState()
		{
			this.r.cb();
		}

		/// <summary>
		/// Returns a reference to the key-value list of the server capabilities.
		/// </summary>
		/// <returns>The key-value list of the server capabilities, or a null reference
		/// (<b>Nothing</b> in Visual Basic) if the capabilities list is not available.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// You should already be connected to the POP3 server in order to use this method.
		/// If the server does not support CAPA command, the capabilities list will not be
		/// available. In this case, you can still try to call <see cref="M:MailBee.Pop3Mail.Pop3.GetSupportedAuthMethods" /> to get at least
		/// the list of supported authentication methods (AUTH command responsible
		/// for this is more widely supported than CAPA).
		/// <note>If CAPA command has already been issued (for instance, this
		/// method has already been called or MailBee downloaded this list for its own purpose
		/// (such as to determine whether pipelining is supported by the server), this method
		/// will immediately return the cached results.</note>
		/// <para>In the returned <see cref="T:System.Collections.Specialized.StringDictionary" />,
		/// each key is a capability name (always lowercase). Its value is either empty string
		/// (if the capability has no parameters) or space-delimited list of the parameters.</para>
		/// </remarks>
		/// <example>This sample displays the list of all capabilities supported by the server.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class)
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// System.Collections.Specialized.StringDictionary caps = pop.GetExtensions();
		/// if (caps == null)
		/// {
		/// 	Console.WriteLine("The given POP3 server does not support CAPA command");
		/// }
		/// else
		/// {
		/// 	foreach (string cap in caps.Keys)
		/// 	{
		/// 		string val = caps[cap];
		/// 		if (val != string.Empty)
		/// 		{
		/// 			// Print capability name and parameters
		/// 			Console.WriteLine(cap + " " + val);
		/// 		}
		/// 		else
		/// 		{
		/// 			// For parameterless capabilities, print capability name only
		/// 			Console.WriteLine(cap);
		/// 		}
		/// 	}
		/// }
		/// pop.Disconnect();
		///
		/// // The output (the actual content will be different for a particular mail server).
		/// user
		/// top
		/// stls
		/// last
		/// sasl LOGIN PLAIN CRAM-MD5 DIGEST-MD5 MSN NTLM
		/// uidl
		/// pipelining
		///
		/// In the output above, only "sasl" capability has parameters.
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// Dim caps As System.Collections.Specialized.StringDictionary = pop.GetExtensions()
		/// If caps Is Nothing Then
		/// 	Console.WriteLine("The given POP3 server does not support CAPA command")
		/// Else
		/// 	Dim cap As String
		/// 	Dim val As String
		/// 	For Each cap In caps.Keys
		/// 		val = caps(cap)
		/// 		If val &lt;&gt; String.Empty Then
		/// 			' Print capability name and parameters.
		/// 			Console.WriteLine(cap &amp; " " &amp; val)
		/// 		Else
		/// 			' For parameterless capabilities, print capability name only.
		/// 			Console.WriteLine(cap)
		/// 		End If
		/// 	Next
		/// End If
		/// pop.Disconnect()
		///
		/// ' The output (the actual content will be different for a particular mail server).
		/// user
		/// top
		/// stls
		/// last
		/// sasl LOGIN PLAIN CRAM-MD5 DIGEST-MD5 MSN NTLM
		/// uidl
		/// pipelining
		///
		/// In the output above, only "sasl" capability has parameters.
		/// </code>
		/// </example>
		// Token: 0x06002ECB RID: 11979 RVA: 0x000DF28B File Offset: 0x000DE28B
		public StringDictionary GetExtensions()
		{
			return this.r.ke();
		}

		/// <summary>
		/// Returns the name or parameters of the specified POP3 capability.
		/// </summary>
		/// <param name="name">The name of the capability. This name is case-insensitive, e.g. <i>pipelining</i> and <i>PIPELINING</i> mean the same.</param>
		/// <returns>If the specified capability is parameterless, the return value is the name
		/// of the capability itself. If the capability has parameters, the return value
		/// is a string which contains the parameters list as returned by the server.
		/// If the server does not support CAPA command (see <see cref="M:MailBee.Pop3Mail.Pop3.GetExtensions" /> for
		/// more information) or the given capability is not supported, the return value is a
		/// null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>The POP3 server (if supports CAPA command) always returns the list of all
		/// capabilities at once. Thus, all subsequent calls to <see cref="M:MailBee.Pop3Mail.Pop3.GetExtension(System.String)" />,
		/// <see cref="M:MailBee.Pop3Mail.Pop3.GetExtensions" />, or <see cref="M:MailBee.Pop3Mail.Pop3.GetExtensionValue(System.String)" /> methods will use
		/// the cached version of the capability data, and no round-trips to the server will be
		/// made.
		/// <note>This method may issue a network operation if the list of supported extensions has not yet been downloaded from the POP3 server.
		/// To make sure you have the local copy of the list, call <see cref="M:MailBee.Pop3Mail.Pop3.GetExtensions" /> first (or its async version).</note>
		/// </remarks>
		/// <example>This sample displays whether the server supports POP3 pipelining.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class)
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// string ext = pop.GetExtension("pipelining");
		/// if (ext == null)
		/// {
		/// 	Console.WriteLine("The given POP3 server does not support pipelining");
		/// }
		/// else
		/// {
		/// 	Console.WriteLine("Pipelining is supported");
		/// }
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// Dim ext As String
		/// ext = pop.GetExtension("pipelining")
		/// If ext Is Nothing Then
		/// 	Console.WriteLine("The given POP3 server does not support pipelining")
		/// Else
		/// 	Console.WriteLine("Pipelining is supported")
		/// End If
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002ECC RID: 11980 RVA: 0x000DF298 File Offset: 0x000DE298
		public string GetExtension(string name)
		{
			return this.r.kf(name);
		}

		/// <summary>
		/// Returns the parameters of the specified POP3 capability, or an empty string
		/// if the capability has no parameters.
		/// </summary>
		/// <param name="name">The name of the capability. This name is case-insensitive, e.g. <i>pipelining</i> and <i>PIPELINING</i> mean the same.</param>
		/// <returns>If the specified capability is parameterless, the return value is
		/// <see cref="F:System.String.Empty" />. If the capability has parameters, the return value
		/// is a string which contains the parameters list as returned by the server.
		/// If the server does not support CAPA command (see <see cref="M:MailBee.Pop3Mail.Pop3.GetExtensions" /> for
		/// more information) or the given capability is not supported, the return value is a
		/// null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This method can be used to retrieve additional information about the given
		/// capability. However, if you wish to get the list of SASL authentication methods
		/// supported by the server, you may also use <see cref="M:MailBee.Pop3Mail.Pop3.GetSupportedAuthMethods" /> method
		/// for this. <see cref="M:MailBee.Pop3Mail.Pop3.GetSupportedAuthMethods" /> method can succeed even if the server does
		/// not support CAPA command but supports AUTH command (which is often the case).
		/// <note>This method may issue a network operation if the list of supported extensions has not yet been downloaded from the POP3 server.
		/// To make sure you have the local copy of the list, call <see cref="M:MailBee.Pop3Mail.Pop3.GetExtensions" /> first (or its async version).</note>
		/// </remarks>
		// Token: 0x06002ECD RID: 11981 RVA: 0x000DF2A6 File Offset: 0x000DE2A6
		public string GetExtensionValue(string name)
		{
			return this.r.kg(name);
		}

		/// <summary>
		/// Returns the last response from the server.
		/// </summary>
		/// <returns>A string value which contains the last response from the server, or a null
		/// reference (<b>Nothing</b> in Visual Basic) if not connected to the server or if the previous response was considered large
		/// (a downloaded e-mail) and it was removed from memory during to avoid wasting resources.</returns>
		// Token: 0x06002ECE RID: 11982 RVA: 0x000DF2B4 File Offset: 0x000DE2B4
		public string GetServerResponse()
		{
			return this.r.l0();
		}

		/// <summary>
		/// Returns a set of flags indicating which authentication methods are supported by the server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.GetExtensions" />
		/// </summary>
		/// <returns>A set of flags indicating which authentication methods are supported by the server.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This method performs round-trip to the server only if the list of authentication
		/// methods has not already been downloaded. Since this list is a part of the server capabilities,
		/// it will already be available in the local cache if the server capabilities have already been
		/// downloaded during this connection (for instance, due to <see cref="M:MailBee.Pop3Mail.Pop3.GetExtensions" /> method call).
		/// If the list of supported authentication methods is already available in the local cache,
		/// this method will immediately return the cached results.
		/// <note>If the POP3 server does not support CAPA command and the client already logged in the mailbox, it's not possible
		/// to get the list of supported authentication methods (unless it has already been downloaded prior to logging in). This is because
		/// AUTH command (which returns the list of authentication methods available) cannot be issued once the client has logged in.</note>
		/// </remarks>
		/// <example>This sample indicates whether APOP authentication is supported by the server.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// AuthenticationMethods authMethods = pop.GetSupportedAuthMethods();
		///
		/// if ((authMethods &amp; AuthenticationMethods.Apop) &gt; 0)
		/// {
		/// 	Console.WriteLine("APOP secure authentication is supported");
		/// }
		/// else
		/// {
		/// 	Console.WriteLine("The POP3 server does not support APOP");
		/// }
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// Dim authMethods As AuthenticationMethods = pop.GetSupportedAuthMethods()
		///
		/// If ((authMethods And AuthenticationMethods.Apop) &gt; 0) Then
		/// 	Console.WriteLine("APOP secure authentication is supported")
		/// Else
		/// 	Console.WriteLine("The POP3 server does not support APOP")
		/// End If
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002ECF RID: 11983 RVA: 0x000DF2C1 File Offset: 0x000DE2C1
		public AuthenticationMethods GetSupportedAuthMethods()
		{
			return this.r.kh();
		}

		/// <summary>
		/// Gets or sets how the component should establish TLS/SSL connection with the mail server.
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.SslProtocol" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.StartTls" />
		/// </summary>
		/// <value>One of <see cref="T:MailBee.Security.SslStartupMode" /> values specifying if and how
		/// the component should establish TLS/SSL connection with the mail server. The default value is
		/// <see cref="F:MailBee.Security.SslStartupMode.Manual" /> which means the connection won't be established
		/// in TLS/SSL mode unless the developer manually calls <see cref="M:MailBee.Pop3Mail.Pop3.StartTls" /> method.</value>
		/// <remarks>
		/// <para><see cref="P:MailBee.Global.AutodetectPortAndSslMode" /> property may cause MailBee to automatically enable TLS/SSL for some well-known hosts or ports
		/// even if <see cref="P:MailBee.Pop3Mail.Pop3.SslMode" /> property has its default value.</para>
		/// <note>Not all mail servers support TLS/SSL functionality. Also, some servers support only newest TLS versions
		/// (see <see cref="P:MailBee.Pop3Mail.Pop3.SslProtocol" /> topic for details).</note>
		/// </remarks>
		/// <example>This sample connects to the mail server on regular port 110, then switches
		/// the connection into TLS/SSL mode using STLS command, logs in the mail account and downloads the
		/// first mail message in this account.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Security;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.SslMode = SslStartupMode.UseStartTls;
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		/// if (pop.InboxMessageCount &gt; 0)
		/// {
		/// 	MailMessage msg = pop.DownloadEntireMessage(pop.InboxMessageCount);
		/// 	Console.WriteLine(msg.Attachments.Count + " attachment(s) in the message.");
		/// }
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Security
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.SslMode = SslStartupMode.UseStartTls
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		/// If pop.InboxMessageCount &gt; 0 Then
		/// 	MailMessage msg = pop.DownloadEntireMessage(pop.InboxMessageCount);
		/// 	Console.WriteLine(msg.Attachments.Count &amp; " attachment(s) in the message.");
		/// End If
		/// pop.Disconnect();
		/// </code>
		/// </example>
		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06002ED0 RID: 11984 RVA: 0x000DF2CE File Offset: 0x000DE2CE
		// (set) Token: 0x06002ED1 RID: 11985 RVA: 0x000DF2DB File Offset: 0x000DE2DB
		public SslStartupMode SslMode
		{
			get
			{
				return this.r.aq();
			}
			set
			{
				this.r.a(value);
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
		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06002ED2 RID: 11986 RVA: 0x000DF2E9 File Offset: 0x000DE2E9
		// (set) Token: 0x06002ED3 RID: 11987 RVA: 0x000DF2F6 File Offset: 0x000DE2F6
		public SecurityProtocol SslProtocol
		{
			get
			{
				return this.r.@as();
			}
			set
			{
				this.r.a(value);
			}
		}

		/// <summary>
		/// Provides access to the client and server SSL certificate settings.
		/// <seealso cref="T:MailBee.Security.Certificate" />
		/// <seealso cref="T:MailBee.Security.CertificateStore" />
		/// </summary>
		/// <value>A reference to the client and server SSL certificate settings.</value>
		/// <remarks>
		/// <para>The following code should be used to access the server certificate (assuming <c>pop</c> is
		/// a <see cref="T:MailBee.Pop3Mail.Pop3" /> component instance): <c>pop.SslCertificates.Server</c>. To set the client
		/// certificate, the developer should assign <c>pop.SslCertificates.Client</c> property.</para>
		/// </remarks>
		/// <example>
		/// This console sample establishes secure connection with the mail server using the private certificate
		/// of the client and then displays various information about the server certificate. The client certificate
		/// is taken from a file (MailBee can also read certificates from the registry, see <see cref="T:MailBee.Security.CertificateStore" /> class description for
		/// details).
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Security;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Pop3 pop = new Pop3();
		/// 		pop.SslMode = SslStartupMode.OnConnect;
		/// 		pop.SslCertificates.Client = new Certificate(@"C:\my.pfx", CertFileType.Pfx, "secret");
		/// 		pop.Connect("mail.domain.com", 995);
		/// 		Console.WriteLine("The server certificate info");
		/// 		Console.WriteLine("===========================");
		/// 		Console.WriteLine("Issued by:	" + pop.SslCertificates.Server.IssuedBy);
		/// 		Console.WriteLine("Issued to:	" + pop.SslCertificates.Server.IssuedTo);
		/// 		Console.WriteLine("Valid from:	" + pop.SslCertificates.Server.ValidFromDate);
		/// 		Console.WriteLine("Valid to:	" + pop.SslCertificates.Server.ValidToDate);
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Security
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim pop As New Pop3
		/// 		pop.SslMode = SslStartupMode.OnConnect
		/// 		pop.SslCertificates.Client = New Certificate("C:\my.pfx", CertFileType.Pfx, "secret")
		/// 		pop.Connect("mail.domain.com", 995)
		/// 		Console.WriteLine("The server certificate info")
		/// 		Console.WriteLine("===========================")
		/// 		Console.WriteLine("Issued by:	" &amp; pop.SslCertificates.Server.IssuedBy)
		/// 		Console.WriteLine("Issued to:	" &amp; pop.SslCertificates.Server.IssuedTo)
		/// 		Console.WriteLine("Valid from:	" &amp; pop.SslCertificates.Server.ValidFromDate)
		/// 		Console.WriteLine("Valid to:	" &amp; pop.SslCertificates.Server.ValidToDate)
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06002ED4 RID: 11988 RVA: 0x000DF304 File Offset: 0x000DE304
		public ClientServerCertificates SslCertificates
		{
			get
			{
				return this.r.at();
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
		/// using MailBee.Pop3Mail;
		/// using MailBee.Proxy;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Pop3 pop = new Pop3();
		/// 		pop.Proxy.Name = "proxy.server.com";
		/// 		pop.Proxy.Protocol = ProxyProtocol.Http;
		/// 		pop.Proxy.Port = 808;
		/// 		pop.Proxy.AccountName = "jdoe";
		/// 		pop.Proxy.Password = "secret";
		/// 		pop.Connect("mail.company.com");
		/// 		Console.WriteLine("Connected via a proxy server");
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Proxy
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim pop As New Pop3
		/// 		pop.Proxy.Name = "proxy.server.com"
		/// 		pop.Proxy.Protocol = ProxyProtocol.Http
		/// 		pop.Proxy.Port = 808
		/// 		pop.Proxy.AccountName = "jdoe"
		/// 		pop.Proxy.Password = "secret"
		/// 		pop.Connect("mail.company.com")
		/// 		Console.WriteLine("Connected via a proxy server")
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06002ED5 RID: 11989 RVA: 0x000DF311 File Offset: 0x000DE311
		public ProxyServer Proxy
		{
			get
			{
				return this.r.ap();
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
		/// <see cref="M:MailBee.Pop3Mail.Pop3.Noop" />. If the method throws an exception, this means the server has closed the connection. If no exception occurred,
		/// the connection is still up.</para>
		/// </remarks>
		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06002ED6 RID: 11990 RVA: 0x000DF31E File Offset: 0x000DE31E
		public bool IsConnected
		{
			get
			{
				return this.r.lx();
			}
		}

		/// <summary>
		/// Indicates whether the current connection (if any) iss secured with TLS/SSL layer.
		/// </summary>
		/// <value><b>true</b> if the current connection is TLS/SSL; <b>false</b> if the connection is not secure.</value>
		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06002ED7 RID: 11991 RVA: 0x000DF32B File Offset: 0x000DE32B
		public bool IsSslConnection
		{
			get
			{
				return this.r.ly();
			}
		}

		/// <summary>
		/// Indicates whether the component has already successfully authenticated on the server
		/// and logged in the user account.
		/// </summary>
		/// <value><b>true</b> if already logged in the user account on the server; otherwise, <b>false</b>.</value>
		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06002ED8 RID: 11992 RVA: 0x000DF338 File Offset: 0x000DE338
		public bool IsLoggedIn
		{
			get
			{
				return this.r.lz();
			}
		}

		/// <overloads>Connects to a POP3 server.</overloads>
		/// <summary>
		/// Connects to a POP3 server.
		/// </summary>
		/// <param name="serverName">The name or IP address of the POP3 server.</param>
		/// <param name="port">The port on which to communicate with the server. The standard POP3 port is 110. For TLS/SSL connections, dedicated port is 995
		/// (however, TLS/SSL connections via regular port are possible too, see <see cref="P:MailBee.Pop3Mail.Pop3.SslMode" /> and <see cref="M:MailBee.Pop3Mail.Pop3.StartTls" /> topics).</param>
		/// <param name="pipelining">Specifies whether to use commands pipelining if it's supported by the server.</param>
		/// <returns><b>true</b> if a connection attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>If <paramref name="pipelining" /> is <b>true</b> and the server supports pipelining,
		/// MailBee will join POP3 commands in batches whenever possible, providing major performance
		/// boost in scenarios when multiple messages are downloaded or deleted at once. The methods
		/// which take advantage of pipelining are: <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32,System.Int32)" />,
		/// <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessages(System.Int32,System.Int32)" />, <see cref="M:MailBee.Pop3Mail.Pop3.DeleteMessages(System.Int32,System.Int32)" />, and their
		/// asynchronous versions (<see cref="M:MailBee.Pop3Mail.Pop3.BeginDownloadMessages(System.Int32,System.Int32,System.Int32,System.AsyncCallback,System.Object)" />, <see cref="M:MailBee.Pop3Mail.Pop3.BeginDeleteMessages(System.Int32,System.Int32,System.AsyncCallback,System.Object)" />).
		/// The performance may increase 10+ times if many messages (20 and more) are processed.
		/// <note>By default, MailBee can autodetect if the mail server you're connecting to requires SSL connection (this works for
		/// well-known mail services like gmail.com or live.com). To disable SSL mode and port autodetection,
		/// set <see cref="P:MailBee.Global.AutodetectPortAndSslMode" /> to <b>false</b>.</note>
		/// </remarks>
		/// <example>This sample connects to the POP3 server, downloads headers for the first 5 messages, and
		/// displays them. If the server supports pipelining, all 5 message headers will be downloaded
		/// in a single round-trip to the server.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com", 110, true);
		/// pop.Login("jdoe", "secret");
		/// MailMessageCollection msgHeaders = pop.DownloadMessageHeaders(1, 5);
		/// foreach (MailMessage msgHeader in msgHeaders)
		/// {
		/// 	Console.WriteLine("Message #" + msgHeader.IndexOnServer + ":\r\n" + msgHeader.RawHeader);
		/// }
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim pop As Pop3
		/// pop.Connect("mail.domain.com", 110, True)
		/// pop.Login("jdoe", "secret")
		/// Dim msgHeaders As MailMessageCollection
		/// msgHeaders = pop.DownloadMessageHeaders(1, 5)
		/// For Each msgHeader As MailMessage In msgHeaders
		/// 	Console.WriteLine("Message #" &amp; msgHeader.IndexOnServer &amp; ":\r\n" &amp; msgHeader.RawHeader)
		/// Next
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002ED9 RID: 11993 RVA: 0x000DF345 File Offset: 0x000DE345
		public bool Connect(string serverName, int port, bool pipelining)
		{
			return this.r.a(true, serverName, port, pipelining);
		}

		/// <summary>
		/// Connects to a POP3 server.
		/// </summary>
		/// <param name="serverName">The name or IP address of the POP3 server.</param>
		/// <param name="port">The port on which to communicate with the server. The standard POP3 port is 110. For TLS/SSL connections, dedicated port is 995
		/// (however, TLS/SSL connections via regular port are possible too, see <see cref="P:MailBee.Pop3Mail.Pop3.SslMode" /> and <see cref="M:MailBee.Pop3Mail.Pop3.StartTls" /> topics).</param>
		/// <returns><b>true</b> if a connection attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>If <see cref="P:MailBee.Global.Pipelining" /> is <b>true</b> and the server supports pipelining,
		/// MailBee will use it and join POP3 commands in batches whenever possible (see
		/// <see cref="M:MailBee.Pop3Mail.Pop3.Connect(System.String,System.Int32,System.Boolean)" /> overload for more information).
		/// <note>By default, MailBee can autodetect if the mail server you're connecting to requires SSL connection (this works for
		/// well-known mail services like gmail.com or live.com). To disable SSL mode and port autodetection,
		/// set <see cref="P:MailBee.Global.AutodetectPortAndSslMode" /> to <b>false</b>.</note>
		/// </remarks>
		/// <example>This sample connects to the POP3 server, downloads the last message entirely,
		/// and displays filenames of all attachments.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com", 110);
		/// pop.Login("jdoe", "secret");
		/// MailMessage msg = pop.DownloadEntireMessage(pop.InboxMessageCount);
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	Console.WriteLine(attach.Filename);
		/// }
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com", 110)
		/// pop.Login("jdoe", "secret")
		/// Dim msg As MailMessage
		/// msg = pop.DownloadEntireMessage(pop.InboxMessageCount)
		/// For Each attach As Attachment In msg.Attachments
		/// 	Console.WriteLine(attach.Filename)
		/// Next
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EDA RID: 11994 RVA: 0x000DF356 File Offset: 0x000DE356
		public bool Connect(string serverName, int port)
		{
			return this.r.a(true, serverName, port);
		}

		/// <summary>
		/// Connects to a POP3 server on the standard POP3 port (110).
		/// </summary>
		/// <param name="serverName">The name or IP address of the POP3 server.</param>
		/// <returns><b>true</b> if a connection attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>If <see cref="P:MailBee.Global.Pipelining" /> is <b>true</b> and the server supports pipelining,
		/// MailBee will use it and join POP3 commands in batches whenever possible (see
		/// <see cref="M:MailBee.Pop3Mail.Pop3.Connect(System.String,System.Int32,System.Boolean)" /> overload for more information).
		/// <note>By default, MailBee can autodetect if the mail server you're connecting to requires SSL connection (this works for
		/// well-known mail services like gmail.com or live.com). To disable SSL mode and port autodetection,
		/// set <see cref="P:MailBee.Global.AutodetectPortAndSslMode" /> to <b>false</b>.</note> 
		/// </remarks>
		/// <example>This sample connects to the POP3 server, downloads the last message entirely,
		/// and displays its body text. If the message is HTML formatted, plain-text version is displayed.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		/// MailMessage msg = pop.DownloadEntireMessage(pop.InboxMessageCount);
		/// Console.WriteLine(msg.BodyPlainText);
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		/// Dim msg As MailMessage
		/// msg = pop.DownloadEntireMessage(pop.InboxMessageCount)
		/// Console.WriteLine(msg.BodyPlainText)
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EDB RID: 11995 RVA: 0x000DF366 File Offset: 0x000DE366
		public bool Connect(string serverName)
		{
			return this.r.g(true, serverName);
		}

		/// <summary>
		/// Begins an asynchronous request for a connecting to a POP3 server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.Connect(System.String,System.Int32,System.Boolean)" />
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.RaiseEventsViaMessageLoop" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.Wait" />
		/// </summary>
		/// <param name="serverName">The name or IP address of the POP3 server.</param>
		/// <param name="port">The port on which to communicate with the server. The standard POP3 port is 110.</param>
		/// <param name="pipelining">Specifies whether to use commands pipelining if it's supported by the server.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous connection.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>
		/// <para>This method is an asynchronous version of <see cref="M:MailBee.Pop3Mail.Pop3.Connect(System.String,System.Int32,System.Boolean)" />.</para>
		/// <para>A reference to the <paramref name="state" /> object will be available in the events raised
		/// by this method through the <see cref="P:MailBee.CommonEventArgs.State" /> property value. This is also valid
		/// for the rest of asynchronous methods in MailBee.</para>
		/// </remarks>
		/// <example>Asynchronous connecting to a POP3 server in WinForms application. This sample
		/// also handles <see cref="E:MailBee.Pop3Mail.Pop3.Connected" /> event. <see cref="M:MailBee.Pop3Mail.Pop3.Wait" /> method is used to wait
		/// for the asynchronous method completion, since .NET's standard
		/// <see cref="M:System.Threading.WaitHandle.WaitOne(System.Int32,System.Boolean)" /> cannot process events.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // Put the code below inside your class
		///
		/// // "Connected" event handler
		/// private void OnConnected(object sender, ConnectedEventArgs e)
		/// {
		/// 	MessageBox.Show("Connected to the server");
		/// }
		///
		/// // The actual code
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	Pop3 pop = new Pop3();
		///
		/// 	// Let MailBee process events
		/// 	pop.RaiseEventsViaMessageLoop = false;
		///
		/// 	pop.Connected += new ConnectedEventHandler(OnConnected);
		///
		/// 	// Initiate an asynchronous connection
		/// 	pop.BeginConnect("pop.somehost.com", 110, true, null, null);
		///
		/// 	// Simulate some lengthy work here...
		/// 	for (int i = 0; i &lt; 100; i++)
		/// 	{
		/// 		// Make a portion of the work
		/// 		System.Threading.Thread.Sleep(10);
		///
		/// 		// Process events which were raised during execution of the work above
		/// 		pop.Wait(0);
		/// 	}
		///
		/// 	// If the connection was not established during execution of the lengthy 
		/// 	// work, wait until it's established
		/// 	pop.Wait();
		///
		/// 	// End the connection request
		/// 	pop.EndConnect();
		///
		/// 	// Connected to the server!
		///
		/// 	// Disconnect from the server
		/// 	pop.Disconnect();
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' Put the code below inside your class.
		///
		/// ' "Connected" event handler
		/// Private Sub OnConnected(ByVal sender As System.Object, ByVal e As ConnectedEventArgs)
		/// 	MsgBox("Connected to the server")
		/// End Sub
		///
		/// ' The actual code
		/// Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As ConnectedEventArgs)
		/// 	Dim pop As New Pop3
		///
		/// 	' Let MailBee process events
		/// 	pop.RaiseEventsViaMessageLoop = False
		///
		/// 	AddHandler pop.Connected, AddressOf OnConnected
		///
		/// 	' Initiate an asynchronous connection
		/// 	pop.BeginConnect("pop.somehost.com", 110, True, Nothing, Nothing)
		///
		/// 	' Simulate some lengthy work here...
		/// 	Dim i As Integer
		/// 	For i = 1 To 100
		/// 		' Make a portion of the work
		/// 		System.Threading.Thread.Sleep(10)
		///
		/// 		' Process events which were raised during execution of the work above
		/// 		pop.Wait(0)
		/// 	Next
		///
		/// 	' If the connection was not established during execution of the lengthy 
		/// 	' work, wait until it's established
		/// 	pop.Wait()
		///
		/// 	' End the connection request
		/// 	pop.EndConnect()
		///
		/// 	' Connected to the server!
		///
		/// 	' Disconnect from the server
		/// 	pop.Disconnect()
		/// End Sub
		/// </code>
		/// </example>
		/// <example>Asynchronous connecting to a POP3 server in non-WinForms application.
		/// Applications which do not have message loop (such as console or web applications)
		/// can raise events on any thread and do not require any special events processing.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// "Connected" event handler
		/// 	private static void OnConnected(object sender, ConnectedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Connected to the server");
		/// 	}
		///
		/// 	// The actual code
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Pop3 pop = new Pop3();
		///
		/// 		pop.Connected += new ConnectedEventHandler(OnConnected);
		///
		/// 		// Initiate an asynchronous connection
		/// 		pop.BeginConnect("pop.somehost.com", 110, true, null, null);
		///
		/// 		// Simulate some lengthy work here...
		/// 		System.Threading.Thread.Sleep(1000);
		///
		/// 		// If the connection was not established during execution of the lengthy work,
		/// 		// wait until it's established, and end the connection request
		/// 		pop.EndConnect();
		///
		/// 		// Connected to the server!
		///
		/// 		// Disconnect from the server
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Public Class Sample
		/// 	' "Connected" event handler
		/// 	Public Shared Sub OnConnected(ByVal sender As System.Object, ByVal e As ConnectedEventArgs)
		/// 		Console.WriteLine("Connected to the server")
		/// 	End Sub
		///
		/// 	' The actual code
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		/// 		AddHandler pop.Connected, AddressOf OnConnected
		///
		/// 		' Initiate an asynchronous connection
		/// 		pop.BeginConnect("pop.somehost.com", 110, True, Nothing, Nothing)
		///
		/// 		' Simulate some lengthy work here...
		/// 		System.Threading.Thread.Sleep(1000)
		///
		/// 		' If the connection was not established during execution of the lengthy work,
		/// 		' wait until it's established, and end the connection request
		/// 		pop.EndConnect()
		///
		/// 		' Connected to the server!
		///
		/// 		' Disconnect from the server
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06002EDC RID: 11996 RVA: 0x000DF375 File Offset: 0x000DE375
		[Obsolete("This method is obsolete in .NET 4.5+. Use ConnectAsync instead.")]
		public IAsyncResult BeginConnect(string serverName, int port, bool pipelining, AsyncCallback callback, object state)
		{
			return this.r.a(serverName, port, pipelining, null, null, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous connection request.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.BeginConnect(System.String,System.Int32,System.Boolean,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002EDD RID: 11997 RVA: 0x000DF38B File Offset: 0x000DE38B
		public bool EndConnect()
		{
			return this.r.ar();
		}

		/// <summary>
		/// Requests the mail server to start TLS/SSL negotiation and protect the connection with
		/// security layer.
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.SslMode" />
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.SslProtocol" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.BeginStartTls(System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if TLS/SSL negotiation succeeded and the connection is now secured with TLS/SSL layer; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// As alternative to calling <see cref="M:MailBee.Pop3Mail.Pop3.StartTls" /> method, the developer can ask MailBee to start
		/// TLS/SSL negotiation automatically by setting <see cref="P:MailBee.Pop3Mail.Pop3.SslMode" /> property value to <see cref="F:MailBee.Security.SslStartupMode.OnConnect" />
		/// or <see cref="F:MailBee.Security.SslStartupMode.UseStartTls" />.
		/// <note>Not all mail servers support TLS/SSL functionality.</note>
		/// </remarks>
		/// <example>
		/// This sample attempts to establish TLS/SSL connection with the POP3 server and displays the number
		/// of messages in the inbox on success.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// if (!pop.IsSslConnection)
		/// {
		/// 	pop.StartTls();
		/// }
		/// pop.Login("jdoe", "secret");
		/// Console.WriteLine(pop.InboxMessageCount);
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3 
		/// pop.Connect("mail.domain.com")
		/// If Not pop.IsSslConnection Then
		/// 	pop.StartTls()
		/// End If
		/// pop.Login("jdoe", "secret")
		/// Console.WriteLine(pop.InboxMessageCount)
		/// pop.Disconnect()
		/// </code>		
		/// </example>
		// Token: 0x06002EDE RID: 11998 RVA: 0x000DF398 File Offset: 0x000DE398
		public bool StartTls()
		{
			return this.r.lr(true);
		}

		/// <summary>
		/// Begins an asynchronous request to start TLS/SSL negotiation with the server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.StartTls" />
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous TLS/SSL negotiation.</returns>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.Pop3Mail.Pop3.StartTls" />.</remarks>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <example>
		/// Asynchronous TLS/SSL negotiation with the POP3 server in WinForms application. This sample
		/// also handles <see cref="E:MailBee.Pop3Mail.Pop3.TlsStarted" /> event. <see cref="M:MailBee.Pop3Mail.Pop3.Wait" /> method is used to wait
		/// for the asynchronous method completion, since .NET's standard
		/// <see cref="M:System.Threading.WaitHandle.WaitOne(System.Int32,System.Boolean)" /> cannot process events.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // Put the code below inside your class
		///
		/// // TlsStarted event handler
		/// private void OnTlsStarted(object sender, TlsStartedEventArgs e)
		/// {
		/// 	MessageBox.Show("TLS/SSL negotiation complete. Secure connection is ready.");
		/// }
		///
		/// // The actual code
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	Pop3 pop = new Pop3();
		///
		/// 	// Let MailBee process events
		/// 	pop.RaiseEventsViaMessageLoop = false;
		///
		/// 	pop.TlsStarted += new TlsStartedEventHandler(OnTlsStarted);
		///
		/// 	pop.Connect("mail.domain.com");
		///
		/// 	// Initiate an asynchronous TLS/SSL negotiation
		/// 	pop.BeginStartTls(null, null);
		///
		/// 	// Simulate some lengthy work here...
		/// 	for (int i = 0; i &lt; 100; i++)
		/// 	{
		/// 		// Make a portion of the work
		/// 		System.Threading.Thread.Sleep(10);
		///
		/// 		// Process events which were raised during execution of the work above
		/// 		pop.Wait(0);
		/// 	}
		///
		/// 	// If the connection was not established during execution of the lengthy 
		/// 	// work, wait until it's established
		/// 	pop.Wait();
		///
		/// 	// End the connection request
		/// 	pop.EndStartTls();
		///
		/// 	// The connection is now under TLS/SSL layer!
		/// 	// Disconnect from the server
		/// 	pop.Disconnect();
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail;
		///
		/// ' Put the code below inside your class
		///
		/// ' TlsStarted event handler
		/// Private Shared Sub OnTlsStarted(ByVal sender As Object, ByVal e As TlsStartedEventArgs)
		/// 	MsgBox("TLS/SSL negotiation complete. Secure connection is ready.")
		/// End Sub
		///
		/// ' The actual code
		/// Private Shared Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	Dim pop As New Pop3
		///
		/// 	' Let MailBee process events
		/// 	pop.RaiseEventsViaMessageLoop = False
		///
		/// 	AddHandler pop.TlsStarted, AddressOf OnTlsStarted
		///
		/// 	pop.Connect("mail.domain.com")
		///
		/// 	' Initiate an asynchronous TLS/SSL negotiation
		/// 	pop.BeginStartTls(Nothing, Nothing)
		///
		/// 	' Simulate some lengthy work here...
		/// 	Dim i As Integer
		/// 	For i = 1 To 100
		/// 		' Make a portion of the work
		/// 		System.Threading.Thread.Sleep(10)
		///
		/// 		' Process events which were raised during execution of the work above
		/// 		pop.Wait(0)
		/// 	Next
		///
		/// 	' If the connection was not established during execution of the lengthy 
		/// 	' work, wait until it's established.
		/// 	pop.Wait()
		///
		/// 	' End the connection request.
		/// 	pop.EndStartTls()
		///
		/// 	' The connection is now under TLS/SSL layer!
		/// 	' Disconnect from the server
		/// 	pop.Disconnect()
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06002EDF RID: 11999 RVA: 0x000DF3A6 File Offset: 0x000DE3A6
		[Obsolete("This method is obsolete in .NET 4.5+. Use StartTlsAsync instead.")]
		public IAsyncResult BeginStartTls(AsyncCallback callback, object state)
		{
			return this.r.e(callback, state);
		}

		/// <summary>
		/// Ends a pending asynchronous TLS/SSL negotiation request.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.BeginStartTls(System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002EE0 RID: 12000 RVA: 0x000DF3B5 File Offset: 0x000DE3B5
		public bool EndStartTls()
		{
			return this.r.a8();
		}

		/// <summary>
		/// Logs in a mailbox on the POP3 server.
		/// <seealso cref="T:MailBee.SaslMethod" />
		/// </summary>
		/// <param name="targetName">The Service Principal Name (SPN) of the POP3 server. Only used with GSSAPI authentication method.
		/// If an empty string, NTLM method will be used for GSSAPI. If a null reference (<b>Nothing</b> in Visual Basic),
		/// MailBee will autodetect SPN as "POP3/<i>serverName</i>" and use Kerberos for GSSAPI. If set to a non-empty string, MailBee will also select Kerberos for GSSAPI and use this value as SPN.</param>
		/// <param name="domain">The user account domain on the server. Only used with NTLM and GSSAPI authentication methods. You can leave it a null reference to use the current domain.</param>
		/// <param name="accountName">The user account name on the server (can be empty for NTLM and GSSAPI).</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when logging in a mailbox.</param>
		/// <param name="authOptions">Specifies the options which affect login process.</param>
		/// <param name="authUserDefined">A reference to the instance of user defined authentication method,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if user defined authentication is not used.</param>
		/// <returns><b>true</b> if a login attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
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
		/// USER/PASS authentication in the worst case) if better methods are not available.</para>
		/// </remarks>
		/// <example>This sample connects to a POP3 server and attempts to log in a user account
		/// using SASL GSSAPI method in Integrated Windows Authentication mode and NTLM is selected as the underlying implementation
		/// because <paramref name="targetName" /> is an empty string.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("", null, null, null, AuthenticationMethods.SaslGssApi, 
		/// 	AuthenticationOptions.TryUnsupportedMethods, null);
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("", Nothing, Nothing, Nothing, AuthenticationMethods.SaslGssApi, _
		/// 	AuthenticationOptions.TryUnsupportedMethods, Nothing)
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EE1 RID: 12001 RVA: 0x000DF3C4 File Offset: 0x000DE3C4
		public bool Login(string targetName, string domain, string accountName, string password, AuthenticationMethods authMethods, AuthenticationOptions authOptions, SaslMethod authUserDefined)
		{
			return this.r.a(true, targetName, domain, accountName, password, authMethods, authOptions, authUserDefined);
		}

		/// <summary>
		/// Logs in a mailbox on the POP3 server.
		/// <seealso cref="T:MailBee.SaslMethod" />
		/// </summary>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when logging in a mailbox.</param>
		/// <param name="authOptions">Specifies the options which affect login process.</param>
		/// <param name="authUserDefined">A reference to the instance of user defined authentication method,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if user defined authentication is not used.</param>
		/// <returns><b>true</b> if a login attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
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
		/// USER/PASS authentication in the worst case) if better methods are not available.</para>
		/// </remarks>
		/// <example>This sample connects to a POP3 server and attempts to log in a user account
		/// using SASL NTLM method in Integrated Windows Authentication mode (passing credentials of the currently logged Windows user) even if
		/// NTLM is not listed in the server capabilities (the server may still support NTLM while not advertizing this).
		/// Use of other authentication methods is not allowed by this sample (they do not support obtaining
		/// the current Windows user's credentials and thus will raise exception is empty credentials are supplied by the caller).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login(null, null, AuthenticationMethods.SaslNtlm, 
		/// 	AuthenticationOptions.TryUnsupportedMethods, null);
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login(Nothing, Nothing, AuthenticationMethods.SaslNtlm, _
		/// 	AuthenticationOptions.TryUnsupportedMethods, Nothing)
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EE2 RID: 12002 RVA: 0x000DF3E8 File Offset: 0x000DE3E8
		public bool Login(string accountName, string password, AuthenticationMethods authMethods, AuthenticationOptions authOptions, SaslMethod authUserDefined)
		{
			return this.r.a(true, accountName, password, authMethods, authOptions, authUserDefined);
		}

		/// <summary>
		/// Logs in a mailbox on the POP3 server.
		/// </summary>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when logging in a mailbox.</param>
		/// <returns><b>true</b> if a login attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// Authentication methods are tried from more secure to less secure. If <paramref name="authMethods" />
		/// is set to <see cref="F:MailBee.AuthenticationMethods.Auto" />, MailBee will try to use the most secure method
		/// supported by the server but will downgrade to less secure methods (to the simplest
		/// USER/PASS authentication in the worst case) if better methods are not available.
		/// </remarks>
		/// <example>This sample connects to a POP3 server and logs in a user account
		/// using secure authentication methods only. Use of insecure methods is not allowed.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret",
		/// 	AuthenticationMethods.Apop | AuthenticationMethods.SaslCramMD5 | AuthenticationMethods.SaslNtlm);
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret", _
		/// 	AuthenticationMethods.Apop Or AuthenticationMethods.SaslCramMD5 Or AuthenticationMethods.SaslNtlm)
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EE3 RID: 12003 RVA: 0x000DF3FD File Offset: 0x000DE3FD
		public bool Login(string accountName, string password, AuthenticationMethods authMethods)
		{
			return this.r.a(true, accountName, password, authMethods);
		}

		/// <summary>
		/// Logs in a mailbox on the POP3 server.
		/// </summary>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <returns><b>true</b> if a login attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method will try to authenticate using the best (the most secure) authentication method
		/// supported by the server, but will downgrade to less secure methods (to the simplest
		/// USER/PASS authentication in the worst case) if better methods are not available.</para>
		/// <para>You can also force using a particular authentication method with <see cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,MailBee.AuthenticationMethods)" /> overload passing a method
		/// like <see cref="F:MailBee.AuthenticationMethods.Regular" />.</para>
		/// <note>If <see cref="P:MailBee.Global.SafeMode" /> is <b>true</b>, MailBee will use the simplest USER/PASS authentication
		/// by default (<see cref="F:MailBee.AuthenticationMethods.Regular" /> option). This can often help to troubleshoot login problems (many mail servers implement
		/// secure authentication methods incorrectly).</note>
		/// </remarks>
		/// <example>This sample connects to a POP3 server, logs in a user account, and displays
		/// the total number of messages in an inbox.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		/// Console.WriteLine(pop.InboxMessageCount + " message(s) in inbox");
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		/// Console.WriteLine(pop.InboxMessageCount &amp; " message(s) in inbox")
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EE4 RID: 12004 RVA: 0x000DF40E File Offset: 0x000DE40E
		public bool Login(string accountName, string password)
		{
			return this.r.f(true, accountName, password);
		}

		/// <summary>
		/// Begins an asynchronous request for a logging in an account on a POP3 server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.BeginConnect(System.String,System.Int32,System.Boolean,System.AsyncCallback,System.Object)" />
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
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" />.</remarks>
		/// <example>This sample demonstrates asynchronous logging in a mailbox and use of a callback function
		/// in a console application.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// class Sample
		/// {
		/// 	// A callback function.
		/// 	private static void LoginCallback(IAsyncResult result)
		/// 	{
		/// 		Pop3 pop = (Pop3)result.AsyncState;
		/// 		pop.EndLogin();
		/// 		Console.WriteLine("Overall size of all messages in the inbox is " +
		/// 			pop.InboxSize + " bytes");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Pop3 pop = new Pop3();
		///
		/// 		pop.Connect("pop.somehost.com");
		///
		/// 		// Initiate an asynchronous login attempt.
		/// 		IAsyncResult ar = pop.BeginLogin(null, null, "jdoe", "secret",
		/// 			AuthenticationMethods.Auto, AuthenticationOptions.None,
		/// 			null, new AsyncCallback(LoginCallback), pop);
		///
		/// 		// Simulate some lengthy work here. At the same time,
		/// 		// login is executed on another thread.
		/// 		System.Threading.Thread.Sleep(3000);
		///
		/// 		// If the login attempt is still in progress, then wait until it's finished.
		/// 		while (pop.IsBusy) ar.AsyncWaitHandle.WaitOne();
		///
		/// 		// Disconnect from the server.
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// Class Sample
		/// 	' A callback function.
		/// 	Private Shared Sub LoginCallback(ByVal result As IAsyncResult)
		/// 		Dim pop As New Pop3
		/// 		pop = result.AsyncState
		/// 		pop.EndLogin()
		/// 		Console.WriteLine("Overall size of all messages in the inbox is " &amp; _
		/// 			pop.InboxSize &amp; " bytes")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		/// 		pop.Connect("pop.somehost.com")
		///
		/// 		' Initiate an asynchronous login attempt.
		/// 		Dim ar = pop.BeginLogin(Nothing, Nothing, "jdoe", "secret", _
		/// 			AuthenticationMethods.Auto, AuthenticationOptions.None, _
		/// 			Nothing, New AsyncCallback(AddressOf LoginCallback), pop)
		///
		/// 		' Simulate some lengthy work here. At the same time 
		/// 		' login is executed on another thread.
		/// 		System.Threading.Thread.Sleep(3000)
		///
		/// 		' If the login attempt is still in progress, then wait until it's finished.
		/// 		While pop.IsBusy
		/// 			ar.AsyncWaitHandle.WaitOne()
		/// 		End While
		///
		/// 		' Disconnect from the server.
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06002EE5 RID: 12005 RVA: 0x000DF420 File Offset: 0x000DE420
		[Obsolete("This method is obsolete in .NET 4.5+. Use LoginAsync instead.")]
		public IAsyncResult BeginLogin(string targetName, string domain, string accountName, string password, AuthenticationMethods authMethods, AuthenticationOptions authOptions, SaslMethod authUserDefined, AsyncCallback callback, object state)
		{
			return this.r.a(targetName, domain, accountName, password, authMethods, authOptions, authUserDefined, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous login request.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.BeginLogin(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002EE6 RID: 12006 RVA: 0x000DF447 File Offset: 0x000DE447
		public bool EndLogin()
		{
			return this.r.au();
		}

		/// <summary>
		/// Gets or sets the amount of time (in milliseconds) the component will wait for a response from the server.
		/// </summary>
		/// <value>The amount of time (in milliseconds) the component will wait for data to be received from the server
		/// before returning an error, or zero to wait indefinitely. The default value is <see cref="P:MailBee.Global.DefaultTimeout" />.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><see cref="P:MailBee.Pop3Mail.Pop3.Timeout" /> is negative.</exception>
		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06002EE7 RID: 12007 RVA: 0x000DF454 File Offset: 0x000DE454
		// (set) Token: 0x06002EE8 RID: 12008 RVA: 0x000DF461 File Offset: 0x000DE461
		public int Timeout
		{
			get
			{
				return this.r.ao();
			}
			set
			{
				this.r.f(value);
			}
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x000DF46F File Offset: 0x000DE46F
		internal bool i()
		{
			return this.p != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.MessageDownloaded" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.MessageDownloaded" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002EEA RID: 12010 RVA: 0x000DF47A File Offset: 0x000DE47A
		protected internal void OnMessageDownloaded(Pop3MessageDownloadedEventArgs args)
		{
			this.r.bp().a(this.p, this, args);
		}

		// Token: 0x06002EEB RID: 12011 RVA: 0x000DF494 File Offset: 0x000DE494
		internal bool n()
		{
			return this.q != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.Pop3Mail.Pop3.MessageDataChunkReceived" /> event.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.MessageDataChunkReceived" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002EEC RID: 12012 RVA: 0x000DF49F File Offset: 0x000DE49F
		protected internal void OnMessageDataChunkReceived(Pop3MessageDataChunkReceivedEventArgs args)
		{
			this.r.bp().a(this.q, this, args);
		}

		/// <summary>
		/// Flags the specified message for deletion from the server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DeleteMessages(System.Int32,System.Int32)" />
		/// </summary>
		/// <param name="index">The ordinal position of the message in the inbox.
		/// It must be in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />.
		/// Can be negative in the range from -1 to -<see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />, i.e. -1 denotes the last e-mail in the inbox.</param>
		/// <returns><b>true</b> if the message has been flagged for deletion; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// If more than one message is deleted, it's recommended to use <see cref="M:MailBee.Pop3Mail.Pop3.DeleteMessages(System.Int32,System.Int32)" />
		/// method when possible, since it can operate much faster if the server
		/// supports pipelining.
		/// <note>Messages flagged for deletion are actually removed from the server
		/// on <see cref="M:MailBee.Pop3Mail.Pop3.Disconnect" /> method call. Until this moment, the developer can remove
		/// the deletion status for all messages flagged as deleted by calling
		/// <see cref="M:MailBee.Pop3Mail.Pop3.ResetDeletes" /> method.</note></remarks>
		/// <example>This sample deletes the first message from a user account on a POP3 server.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		/// pop.DeleteMessage(1);
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		/// pop.DeleteMessage(1)
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EED RID: 12013 RVA: 0x000DF4B9 File Offset: 0x000DE4B9
		public bool DeleteMessage(int index)
		{
			return this.r.a(true, index);
		}

		/// <summary>
		/// Begins an asynchronous request for flagging the specified message for deletion from the server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DeleteMessage(System.Int32)" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.BeginDeleteMessages(System.Int32,System.Int32,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <param name="index">The ordinal position of the message in the inbox.
		/// It must be in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />.
		/// Can be negative in the range from -1 to -<see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />, i.e. -1 denotes the last e-mail in the inbox.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous flagging the message for deletion.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.Pop3Mail.Pop3.DeleteMessage(System.Int32)" />.</remarks>
		/// <example>This WinForms sample demonstrates asynchronous flagging the last message for deletion
		/// and use of a callback function.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // Put the code below inside your class.
		///
		/// // A callback function.
		/// private void DeleteMessageCallback(IAsyncResult result)
		/// {
		/// 	Pop3 pop = (Pop3)result.AsyncState;
		/// 	pop.EndDeleteMessage();
		/// 	MessageBox.Show("Last message flagged as deleted");
		/// }
		///
		/// // The actual code.
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	Pop3 pop = new Pop3();
		///
		/// 	// Let MailBee process events.
		/// 	pop.RaiseEventsViaMessageLoop = false;
		///
		/// 	pop.Connect("pop.somehost.com");
		/// 	pop.Login("jdoe", "secret");
		///
		/// 	// Initiate an asynchronous deletion attempt.
		/// 	pop.BeginDeleteMessage(pop.InboxMessageCount, _
		/// 		new AsyncCallback(DeleteMessageCallback), pop);
		///
		/// 	// Simulate some lengthy work here...
		/// 	for (int i = 0; i &lt; 100; i++)
		/// 	{
		/// 		// Make a portion of the work.
		/// 		System.Threading.Thread.Sleep(10);
		///
		/// 		// Process events which were raised during execution of the work above.
		/// 		pop.Wait(0);
		/// 	}
		///
		/// 	// If flagging the message is still in progress, wait until it's done.
		/// 	pop.Wait();
		///
		/// 	// Disconnect from the server.
		/// 	pop.Disconnect();
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' Put the code below inside your class.
		///
		/// ' A callback function.
		/// Private Sub DeleteMessageCallback(ByVal result As IAsyncResult)
		/// 	Dim pop As New Pop3
		/// 	pop = result.AsyncState
		/// 	pop.EndDeleteMessage()
		/// 	MsgBox("Last message flagged as deleted")
		/// End Sub
		///
		/// ' The actual code.
		/// Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	Dim pop As New Pop3
		///
		/// 	' Let MailBee process events.
		/// 	pop.RaiseEventsViaMessageLoop = False
		///
		/// 	pop.Connect("pop.somehost.com")
		/// 	pop.Login("jdoe", "secret")
		///
		/// 	' Initiate an asynchronous deletion attempt.
		/// 	pop.BeginDeleteMessage(pop.InboxMessageCount, _
		/// 		New AsyncCallback(AddressOf DeleteMessageCallback), pop)
		///
		/// 	' Simulate some lengthy work here...
		/// 	Dim i As Integer
		/// 	For i = 1 To 100
		/// 		' Make a portion of the work.
		/// 		System.Threading.Thread.Sleep(10)
		///
		/// 		' Process events which were raised during execution of the work above.
		/// 		pop.Wait(0)
		/// 	Next
		///
		/// 	' If flagging the message is still in progress, wait until it's done.
		/// 	pop.Wait()
		///
		/// 	' Disconnect from the server.
		/// 	pop.Disconnect()
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06002EEE RID: 12014 RVA: 0x000DF4C8 File Offset: 0x000DE4C8
		[Obsolete("This method is obsolete in .NET 4.5+. Use DeleteMessageAsync instead.")]
		public IAsyncResult BeginDeleteMessage(int index, AsyncCallback callback, object state)
		{
			return this.r.a(index, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for flagging the message for deletion.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.BeginDeleteMessage(System.Int32,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002EEF RID: 12015 RVA: 0x000DF4D8 File Offset: 0x000DE4D8
		public bool EndDeleteMessage()
		{
			return this.r.p();
		}

		/// <overloads>Flags messages for deletion from the server.</overloads>
		/// <summary>
		/// Flags the specified range of messages for deletion from the server.
		/// </summary>
		/// <param name="startIndex">The ordinal position (in the inbox) of the first message
		/// in the range being deleted.</param>
		/// <param name="count">Number of messages to be flagged for deletion, or -1 to
		/// indicate that all messages in the range <paramref name="startIndex" /> to
		/// <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" /> must be flagged for deletion.</param>
		/// <returns><b>true</b> if the messages have been flagged for deletion
		/// or <paramref name="count" /> is 0; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// If the POP3 server supports pipelining, this method will flag all the messages in the
		/// specified range in a single network operation, which greatly increases performance
		/// and reduces network traffic.
		/// <note>Messages flagged for deletion are actually removed from the server
		/// on <see cref="M:MailBee.Pop3Mail.Pop3.Disconnect" /> method call. Until this moment, the developer can remove
		/// the deletion status for all messages flagged as deleted by calling
		/// <see cref="M:MailBee.Pop3Mail.Pop3.ResetDeletes" /> method.</note></remarks>
		/// <example>This sample deletes all the messages in the inbox starting at message #10.
		/// The messages in the range from 1 to 9 are not affected.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		/// pop.DeleteMessages(10, -1);
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		/// pop.DeleteMessages(10, -1)
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EF0 RID: 12016 RVA: 0x000DF4E5 File Offset: 0x000DE4E5
		public bool DeleteMessages(int startIndex, int count)
		{
			return this.r.b(true, startIndex, count);
		}

		/// <summary>
		/// Flags all the messages in the inbox for deletion from the server.
		/// </summary>
		/// <returns><b>true</b> if the messages have been flagged for deletion or the inbox
		/// is empty; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// If the POP3 server supports pipelining, this method will flag all the messages in a single network operation,
		/// which greatly increases performance and reduces network traffic.
		/// <note>Messages flagged for deletion are actually removed from the server
		/// on <see cref="M:MailBee.Pop3Mail.Pop3.Disconnect" /> method call. Until this moment, the developer can remove
		/// the deletion status for all messages flagged as deleted by calling
		/// <see cref="M:MailBee.Pop3Mail.Pop3.ResetDeletes" /> method.</note></remarks>
		/// <example>This sample deletes all the messages in the inbox.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		/// pop.DeleteMessages();
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		/// pop.DeleteMessages()
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EF1 RID: 12017 RVA: 0x000DF4F5 File Offset: 0x000DE4F5
		public bool DeleteMessages()
		{
			return this.r.b(true, -1, -1);
		}

		/// <summary>
		/// Begins an asynchronous request for flagging the specified range of messages for deletion from the server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DeleteMessages(System.Int32,System.Int32)" />
		/// </summary>
		/// <param name="startIndex">The ordinal position (in the inbox) of the first message
		/// in the range being deleted.</param>
		/// <param name="count">Number of messages to be flagged for deletion, or -1 to
		/// indicate that all messages in the range <paramref name="startIndex" /> to
		/// <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" /> must be flagged for deletion.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous flagging the messages for deletion.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.Pop3Mail.Pop3.DeleteMessages(System.Int32,System.Int32)" />.</remarks>
		/// <example>This WinForms sample demonstrates asynchronous flagging 5 last messages in the inbox for deletion.
		/// No callback function is used.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // Put the code below inside your class.
		///
		/// // The actual code.
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	Pop3 pop = new Pop3();
		///
		/// 	// Let MailBee process events.
		/// 	pop.RaiseEventsViaMessageLoop = false;
		///
		/// 	pop.Connect("pop.somehost.com");
		/// 	pop.Login("jdoe", "secret");
		///
		/// 	// Initiate an asynchronous deletion attempt.
		/// 	pop.BeginDeleteMessages(pop.InboxMessageCount - 4, 5, null, null);
		///
		/// 	// Simulate some lengthy work here...
		/// 	for (int i = 0; i &lt; 100; i++)
		/// 	{
		/// 		// Make a portion of the work.
		/// 		System.Threading.Thread.Sleep(10);
		///
		/// 		// Process events which were raised during execution of the work above.
		/// 		pop.Wait(0);
		/// 	}
		///
		/// 	// End the message flagging operation. If it's in progress at the moment 
		/// 	// this method starts, it will wait until it's done first.
		/// 	pop.EndDeleteMessages();
		///
		/// 	// Disconnect from the server.
		/// 	pop.Disconnect();
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' Put the code below inside your class.
		///
		/// ' The actual code.
		/// Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	Dim pop As New Pop3
		///
		/// 	' Let MailBee process events.
		/// 	pop.RaiseEventsViaMessageLoop = False
		///
		/// 	pop.Connect("pop.somehost.com")
		/// 	pop.Login("jdoe", "secret")
		///
		/// 	' Initiate an asynchronous deletion attempt.
		/// 	pop.BeginDeleteMessages(pop.InboxMessageCount - 4, 5, Nothing, Nothing)
		///
		/// 	' Simulate some lengthy work here...
		/// 	Dim i As Integer
		/// 	For i = 1 To 100
		/// 		' Make a portion of the work.
		/// 		System.Threading.Thread.Sleep(10)
		///
		/// 		' Process events which were raised during execution of the work above.
		/// 		pop.Wait(0)
		/// 	Next
		///
		/// 	' End the message flagging operation. If it's in progress at the moment 
		/// 	' this method starts, it will wait until it's done first.
		/// 	pop.EndDeleteMessages()
		///
		/// 	' Disconnect from the server.
		/// 	pop.Disconnect()
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06002EF2 RID: 12018 RVA: 0x000DF505 File Offset: 0x000DE505
		[Obsolete("This method is obsolete in .NET 4.5+. Use DeleteMessagesAsync instead.")]
		public IAsyncResult BeginDeleteMessages(int startIndex, int count, AsyncCallback callback, object state)
		{
			return this.r.b(startIndex, count, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for flagging the range of messages for deletion.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.BeginDeleteMessages(System.Int32,System.Int32,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002EF3 RID: 12019 RVA: 0x000DF517 File Offset: 0x000DE517
		public bool EndDeleteMessages()
		{
			return this.r.q();
		}

		/// <summary>
		/// Completely downloads the specified message from the server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessages(System.Int32,System.Int32)" />
		/// </summary>
		/// <param name="index">The ordinal position of the message in the inbox.
		/// It must be in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />.
		/// Can be negative in the range from -1 to -<see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />, i.e. -1 denotes the last e-mail in the inbox.</param>
		/// <returns>On success, a <see cref="T:MailBee.Mime.MailMessage" /> object containing the entire message, including
		/// the message header, all the body parts and attachments;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>If more than one message is downloaded, it's recommended to use <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessages(System.Int32,System.Int32)" />
		/// method when possible, since it can operate faster if the server
		/// supports pipelining and many small messages are downloaded.</para>
		/// <para>However, if you're dealing with large e-mails (more than 1MB), it's recommended to download and process them one-by-one
		/// to avoid out-of-memory issues. Also, set <see cref="F:MailBee.Pop3Mail.Pop3InboxPreloadOptions.List" /> flag in
		/// <see cref="P:MailBee.Pop3Mail.Pop3.InboxPreloadOptions" /> property value prior to calling <see cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" /> method. This will eliminate
		/// memory buffer re-allocations during downloading. You can also use both <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessage(System.Int32)" /> method
		/// to download large e-mails and <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessages(System.Int32,System.Int32)" /> overload to download ranges of smaller
		/// e-mails between larger ones.</para>
		/// </remarks>
		/// <example>This sample downloads the last message from an inbox on a POP3 server,
		/// saves it as index.htm file, and also saves the embedded pictures and other linked
		/// objects, making it possible to open index.htm file in a browser and have the message
		/// being correctly displayed (including all the graphics, styles, etc).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		/// MailMessage msg = pop.DownloadEntireMessage(pop.InboxMessageCount);
		/// msg.Parser.PlainToHtmlMode = PlainToHtmlAutoConvert.IfNoHtml;
		/// msg.SaveHtmlAndRelatedFiles(@"C:\Temp\index.htm");
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		/// Dim msg As MailMessage
		/// msg = pop.DownloadEntireMessage(pop.InboxMessageCount)
		/// msg.Parser.PlainToHtmlMode = PlainToHtmlAutoConvert.IfNoHtml
		/// msg.SaveHtmlAndRelatedFiles("C:\Temp\index.htm")
		/// pop.Disconnect()
		/// </code>		
		/// </example>
		// Token: 0x06002EF4 RID: 12020 RVA: 0x000DF524 File Offset: 0x000DE524
		public MailMessage DownloadEntireMessage(int index)
		{
			return this.r.a(true, index, -1);
		}

		/// <summary>
		/// Downloads the header of the specified message from the server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32,System.Int32)" />
		/// </summary>
		/// <param name="index">The ordinal position of the message in the inbox.
		/// It must be in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />.
		/// Can be negative in the range from -1 to -<see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />, i.e. -1 denotes the last e-mail in the inbox.</param>
		/// <returns>On success, a <see cref="T:MailBee.Mime.MailMessage" /> object containing the downloaded message header;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// If more than one message header is downloaded, it's recommended to use <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32,System.Int32)" />
		/// method when possible, since it can operate much faster if the server supports pipelining.
		/// </remarks>
		/// <example>This sample downloads header of the last message from an inbox on a POP3 server,
		/// and prints e-mail addresses of all the recipients of this message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		/// MailMessage msg = pop.DownloadMessageHeader(pop.InboxMessageCount);
		/// EmailAddressCollection recipients = msg.GetAllRecipients();
		/// foreach (EmailAddress address in recipients)
		/// {
		/// 	Console.WriteLine(address.Email);
		/// }
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		/// Dim msg As MailMessage
		/// msg = pop.DownloadMessageHeader(pop.InboxMessageCount)
		/// Dim recipients As EmailAddressCollection
		/// recipients = msg.GetAllRecipients()
		/// For Each address As EmailAddress In recipients
		/// 	Console.WriteLine(address.Email)
		/// Next
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EF5 RID: 12021 RVA: 0x000DF534 File Offset: 0x000DE534
		public MailMessage DownloadMessageHeader(int index)
		{
			return this.r.a(true, index, 0);
		}

		/// <summary>
		/// Downloads the header and the specified number of body lines of the message on the server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32,System.Int32)" />
		/// </summary>
		/// <param name="index">The ordinal position of the message in the inbox.
		/// It must be in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />.
		/// Can be negative in the range from -1 to -<see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />, i.e. -1 denotes the last e-mail in the inbox.</param>
		/// <param name="bodyLineCount">Number of lines of the message source body to download
		/// in addition to the message source header, or -1 to download the entire message.</param>
		/// <returns>On success, a <see cref="T:MailBee.Mime.MailMessage" /> object containing the downloaded partial message;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>When <paramref name="bodyLineCount" /> is 0, only the message header is downloaded. When
		/// <paramref name="bodyLineCount" /> is -1, this method is equivalent to <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessage(System.Int32)" />
		/// method.</para>
		/// <para>Setting <paramref name="bodyLineCount" /> to a positive value allows the developer
		/// to implement message body preview feature. In this case, it's recommended
		/// to set <paramref name="bodyLineCount" /> &gt;= 20 since the first 5-15 lines of the message source body
		/// are often filled with the special information and do not contain the actual body text.</para>
		/// <para>If <paramref name="bodyLineCount" /> is set to a certain value (such as 100),
		/// small messages having less than 100 lines in the message source body will be downloaded
		/// completely. Larger messages will be parsed partially. For instance, if 100 body lines of the
		/// message have been received, and the message contains an attachment which starts at 80-th line
		/// and ends at 150-th line of the message source body (so it has not fitted in the 100 lines received),
		/// MailBee will still add this attachment into <see cref="P:MailBee.Mime.MailMessage.Attachments" />
		/// collection, but the attachment binary data will obviously be incomplete.</para>
		/// <note>If more than one message header is downloaded, it's recommended to use <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32,System.Int32)" />
		/// method when possible, since it can operate much faster if the server supports pipelining.</note>
		/// </remarks>
		/// <example>This sample downloads the header and 20 lines of the message source body for the last message in an inbox
		/// on a POP3 server, and prints the message body text (if any) MailBee managed to extract
		/// from the downloaded 20 lines of the message source body.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		/// MailMessage msg = pop.DownloadMessageHeader(pop.InboxMessageCount, 20);
		/// Console.WriteLine(msg.BodyPlainText);
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		/// Dim msg As MailMessage
		/// msg = pop.DownloadMessageHeader(pop.InboxMessageCount, 20)
		/// Console.WriteLine(msg.BodyPlainText)
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EF6 RID: 12022 RVA: 0x000DF544 File Offset: 0x000DE544
		public MailMessage DownloadMessageHeader(int index, int bodyLineCount)
		{
			return this.r.a(true, index, bodyLineCount);
		}

		/// <summary>
		/// Begins an asynchronous request for downloading the specified message header or entire message from the server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessage(System.Int32)" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeader(System.Int32)" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.BeginDownloadMessages(System.Int32,System.Int32,System.Int32,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <param name="index">The ordinal position of the message in the inbox.
		/// It must be in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />.
		/// Can be negative in the range from -1 to -<see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />, i.e. -1 denotes the last e-mail in the inbox.</param>
		/// <param name="bodyLineCount">Number of lines of the message source body to download
		/// in addition to the message source header, or -1 to download the entire message.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous downloading the message.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>
		/// <para>This method is an asynchronous version of <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeader(System.Int32)" />.</para>
		/// <para>If multiple messages or message headers are downloaded, it's recommended to use
		/// <see cref="M:MailBee.Pop3Mail.Pop3.BeginDownloadMessages(System.Int32,System.Int32,System.Int32,System.AsyncCallback,System.Object)" /> method, since it can operate much faster if the server supports pipelining.</para>
		/// </remarks>
		/// <example>This WinForms sample demonstrates asynchronous downloading of the first message in the inbox.
		/// No callback function is used. Once the message is downloaded, all the attachments to
		/// the message are saved into C:\Temp folder.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // Put the code below inside your class.
		///
		/// // The actual code.
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	Pop3 pop = new Pop3();
		///
		/// 	// Let MailBee process events.
		/// 	pop.RaiseEventsViaMessageLoop = false;
		///
		/// 	pop.Connect("pop.somehost.com");
		/// 	pop.Login("jdoe", "secret");
		///
		/// 	// Initiate an asynchronous download attempt.
		/// 	// bodyLineCount = -1 to indicate the entire message must be downloaded.
		/// 	pop.BeginDownloadMessage(1, -1, null, null);
		///
		/// 	// Simulate some lengthy work here...
		/// 	for (int i = 0; i &lt; 100; i++)
		/// 	{
		/// 		// Make a portion of the work.
		/// 		System.Threading.Thread.Sleep(10);
		///
		/// 		// Process events which were raised during execution of the work above.
		/// 		pop.Wait(0);
		/// 	}
		///
		/// 	// End the message download operation and return MailMessage object.
		/// 	// If the operation is still in progress at the moment when 
		/// 	// this method starts, the method will wait until the operation completion.
		/// 	MailMessage msg = pop.EndDownloadMessage();
		///
		/// 	// Save all attachments into C:\Temp folder.
		/// 	msg.Attachments.SaveAll(@"C:\Temp");
		///
		/// 	// Disconnect from the server.
		/// 	pop.Disconnect();
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' Put the code below inside your class.
		///
		/// ' The actual code.
		/// Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	Dim pop As New Pop3
		///
		/// 	' Let MailBee process events.
		/// 	pop.RaiseEventsViaMessageLoop = False
		///
		/// 	pop.Connect("pop.somehost.com")
		/// 	pop.Login("jdoe", "secret")
		///
		/// 	' Initiate an asynchronous download attempt.
		/// 	' bodyLineCount = -1 to indicate the entire message must be downloaded.
		/// 	pop.BeginDownloadMessage(1, -1, Nothing, Nothing)
		///
		/// 	' Simulate some lengthy work here...
		/// 	Dim i As Integer
		/// 	For i = 1 To 100
		/// 		' Make a portion of the work.
		/// 		System.Threading.Thread.Sleep(10)
		///
		/// 		' Process events which were raised during execution of the work above.
		/// 		pop.Wait(0)
		/// 	Next
		///
		/// 	' End the message download operation and return MailMessage object.
		/// 	' If the operation is still in progress at the moment when 
		/// 	' this method starts, the method will wait until the operation completion.
		/// 	Dim msg As MailMessage
		/// 	msg = pop.EndDownloadMessage()
		///
		/// 	' Save all attachments into C:\Temp folder.
		/// 	msg.Attachments.SaveAll("C:\Temp")
		///
		/// 	' Disconnect from the server.
		/// 	pop.Disconnect()
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06002EF7 RID: 12023 RVA: 0x000DF554 File Offset: 0x000DE554
		[Obsolete("This method is obsolete in .NET 4.5+. Use DownloadEntireMessageAsync or DownloadMessageHeaderAsync instead.")]
		public IAsyncResult BeginDownloadMessage(int index, int bodyLineCount, AsyncCallback callback, object state)
		{
			return this.r.a(index, bodyLineCount, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for downloading the message and returns
		/// the downloaded message.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.BeginDownloadMessage(System.Int32,System.Int32,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns>On success, a <see cref="T:MailBee.Mime.MailMessage" /> object representing the downloaded message;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002EF8 RID: 12024 RVA: 0x000DF566 File Offset: 0x000DE566
		public MailMessage EndDownloadMessage()
		{
			return this.r.ab();
		}

		/// <overloads>Completely downloads all or the specified messages from the server.</overloads>
		/// <summary>
		/// Completely downloads the messages in the specified range from the server.
		/// </summary>
		/// <param name="startIndex">The ordinal position (in the inbox) of the first message
		/// in the range to be downloaded.</param>
		/// <param name="count">Number of messages to be downloaded, or -1 to
		/// indicate that all messages in the range <paramref name="startIndex" /> to
		/// <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" /> must be downloaded.</param>
		/// <returns>On success, a <see cref="T:MailBee.Mime.MailMessageCollection" /> containing the downloaded messages;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>If the POP3 server supports pipelining, this method will download all the messages in a single network operation,
		/// which greatly increases performance and reduces network traffic.</para>
		/// <note>As this method downloads multiple e-mails at once, you must have plenty of memory to have such operation done.
		/// In case of out-of-memory issues, reduce <paramref name="count" /> or download large emails individually.</note>
		/// <para>You can use <see cref="M:MailBee.Pop3Mail.Pop3.GetMessageSizes" /> method
		/// to learn the sizes of all e-mails in the inbox without downloading them. For instance, if you found that you have 10 small e-mails less than
		/// 10MB total, then a large 100MB e-mail, then many small e-mails 500MB total, you can first download 10 small emails with
		/// a single call of <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessages(System.Int32,System.Int32)" /> overload, process them, then download a large e-mail with <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessage(System.Int32)" />
		/// method, process it, and then use <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessages(System.Int32,System.Int32)" /> overload again several times to get e-mails
		/// downloaded in approx. 100MB groups. This way, you won't need to download each and every e-mail one-by-one (which would
		/// defeat the idea of using pipelining) and still won't use too much memory. Small e-mails will be downloaded in a batch while
		/// large ones will get downloaded on their own.</para>
		/// </remarks>
		/// <example>This sample completely downloads the last 10 messages from the inbox, and displays the number
		/// of attachments for each downloaded message. <see cref="E:MailBee.Pop3Mail.Pop3.MessageDownloaded" /> event is used
		/// to track the download progress. The sample is written for a console application.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// MessageDownloaded event handler.
		/// 	private static void OnMessageDownloaded(object sender, Pop3MessageDownloadedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Message #" + e.MessageNumber + " downloaded");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Pop3 pop = new Pop3();
		/// 		pop.Connect("mail.domain.com");
		/// 		pop.Login("jdoe", "secret");
		///
		/// 		// Subscribe to the MessageDownloaded event.
		/// 		pop.MessageDownloaded += new Pop3MessageDownloadedEventHandler(OnMessageDownloaded);
		///
		/// 		// Download the messages.
		/// 		MailMessageCollection msgs = pop.DownloadEntireMessages(pop.InboxMessageCount - 9, 10);
		///
		/// 		// Display some information about downloaded messages.
		/// 		foreach (MailMessage msg in msgs)
		/// 		{
		/// 			Console.WriteLine("Message #" + msg.IndexOnServer +
		/// 				" contains " + msg.Attachments.Count + " attachment(s)");
		/// 		}
		///
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	' MessageDownloaded event handler.
		/// 	Private Shared Sub OnMessageDownloaded(ByVal sender As Object, ByVal e As Pop3MessageDownloadedEventArgs)
		/// 		Console.WriteLine("Message #" &amp; e.MessageNumber &amp; " downloaded")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As Pop3
		/// 		pop.Connect("mail.domain.com")
		/// 		pop.Login("jdoe", "secret")
		///
		/// 		' Subscribe to the MessageDownloaded event.
		/// 		AddHandler pop.MessageDownloaded, AddressOf OnMessageDownloaded
		///
		/// 		' Download the messages.
		/// 		Dim msgs As MailMessageCollection
		/// 		msgs = pop.DownloadEntireMessages(pop.InboxMessageCount - 9, 10)
		///
		/// 		' Display some information about downloaded messages.
		/// 		For Each msg As MailMessage In msgs
		/// 			Console.WriteLine("Message #" &amp; msg.IndexOnServer &amp; _
		/// 				" contains " &amp; msg.Attachments.Count &amp; " attachment(s)")
		/// 		Next
		///
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06002EF9 RID: 12025 RVA: 0x000DF573 File Offset: 0x000DE573
		public MailMessageCollection DownloadEntireMessages(int startIndex, int count)
		{
			return this.r.a(true, startIndex, count, -1);
		}

		/// <summary>
		/// Completely downloads all the messages from the inbox on the server.
		/// </summary>
		/// <returns>On success, a <see cref="T:MailBee.Mime.MailMessageCollection" /> containing the downloaded messages;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>If the POP3 server supports pipelining, this method will download all the messages in a single network operation,
		/// which greatly increases performance and reduces network traffic.</para>
		/// <note>As this method downloads all e-mails in the inbox, you must have plenty of memory to have such operation done.
		/// In case of out-of-memory issues, download large emails individually.</note>
		/// <para>You can use <see cref="M:MailBee.Pop3Mail.Pop3.GetMessageSizes" /> method
		/// to learn the sizes of all e-mails in the inbox without downloading them. For instance, if you found that you have 10 small e-mails less than
		/// 10MB total, then a large 100MB e-mail, then many small e-mails 500MB total, you can first download 10 small emails with
		/// a single call of <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessages(System.Int32,System.Int32)" /> overload, process them, then download a large e-mail with <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessage(System.Int32)" />
		/// method, process it, and then use <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessages(System.Int32,System.Int32)" /> overload again several times to get e-mails
		/// downloaded in approx. 100MB groups. This way, you won't need to download each and every e-mail one-by-one (which would
		/// defeat the idea of using pipelining) and still won't use too much memory. Small e-mails will be downloaded in a batch while
		/// large ones will get downloaded on their own.</para>
		/// </remarks>
		/// <example>This sample completely downloads all the messages from the inbox, and displays the filename and data size
		/// for each of the attachments of each downloaded message. <see cref="E:MailBee.Pop3Mail.Pop3.MessageDataChunkReceived" /> event is used
		/// to track the download progress. The sample is written for a console application.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// MessageDataChunkReceived event handler.
		/// 	private static void OnMessageDataChunkReceived(object sender,
		/// 		Pop3MessageDataChunkReceivedEventArgs e)
		/// 	{
		/// 		Console.WriteLine(e.BytesJustReceived +
		/// 			" bytes of the message #" + e.MessageNumber + " received");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Pop3 pop = new Pop3();
		/// 		pop.Connect("mail.domain.com");
		/// 		pop.Login("jdoe", "secret");
		///
		/// 		// Subscribe to the MessageDataChunkReceived event.
		/// 		pop.MessageDataChunkReceived +=
		/// 			new Pop3MessageDataChunkReceivedEventHandler(OnMessageDataChunkReceived);
		///
		/// 		// Download the messages.
		/// 		MailMessageCollection msgs = pop.DownloadEntireMessages();
		///
		/// 		// Display some information about downloaded messages.
		/// 		foreach (MailMessage msg in msgs)
		/// 		{
		/// 			string attachFilenames = string.Empty;
		/// 			if (msg.Attachments.Count == 0)
		/// 			{
		/// 				attachFilenames = "no";
		/// 			}
		/// 			else
		/// 			{
		/// 				foreach (Attachment attach in msg.Attachments)
		/// 				{
		/// 					if (attachFilenames != string.Empty)
		/// 					{
		/// 						attachFilenames += "; ";
		/// 					}
		/// 					attachFilenames += attach.Filename;
		/// 				}
		/// 			}
		/// 			Console.WriteLine("Message #" + msg.IndexOnServer +
		/// 				" contains " + attachFilenames + " attachment(s)");
		/// 		}
		///
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	' MessageDataChunkReceived event handler.
		/// 	Private Shared Sub OnMessageDataChunkReceived(ByVal sender As Object, _
		/// 		ByVal e As Pop3MessageDataChunkReceivedEventArgs)
		/// 		Console.WriteLine(e.BytesJustReceived &amp; _
		/// 			" bytes of the message #" &amp; e.MessageNumber &amp; " received")
		/// 	End Sub
		///
		/// 	' The actual code
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As Pop3
		/// 		pop.Connect("mail.domain.com")
		/// 		pop.Login("jdoe", "secret")
		///
		/// 		' Subscribe to the MessageDataChunkReceived event.
		/// 		AddHandler pop.MessageDataChunkReceived, AddressOf OnMessageDataChunkReceived
		///
		/// 		' Download the messages
		/// 		Dim msgs As MailMessageCollection
		/// 		msgs = pop.DownloadEntireMessages()
		///
		/// 		' Display some information about downloaded messages.
		/// 		For Each msg As MailMessage In msgs
		/// 			Dim attachFilenames As String
		/// 			attachFilenames = String.Empty
		/// 			If msg.Attachments.Count = 0 Then
		/// 				attachFilenames = "no"
		/// 			Else
		/// 				For Each attach As Attachment In msg.Attachments
		/// 					If attachFilenames &lt;&gt; String.Empty Then
		/// 						attachFilenames &amp;= "; "
		/// 					End If
		/// 					attachFilenames &amp;= attach.Filename
		/// 				Next
		/// 			End If
		/// 			Console.WriteLine("Message #" &amp; msg.IndexOnServer &amp; _
		/// 				" contains " &amp; msg.Attachments.Count &amp; " attachment(s)")
		/// 		Next
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06002EFA RID: 12026 RVA: 0x000DF584 File Offset: 0x000DE584
		public MailMessageCollection DownloadEntireMessages()
		{
			return this.r.a(true, -1, -1, -1);
		}

		/// <overloads>Downloads headers of all or the specified messages from the server.</overloads>
		/// <summary>
		/// Downloads the header and the specified number of body lines of each message in the specified range from the server.
		/// </summary>
		/// <param name="startIndex">The ordinal position (in the inbox) of the first message
		/// in the range to be downloaded.</param>
		/// <param name="count">Number of messages to be downloaded, or -1 to
		/// indicate that all messages in the range <paramref name="startIndex" /> to
		/// <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" /> must be downloaded.</param>
		/// <param name="bodyLineCount">Number of lines of the message source body to download
		/// in addition to the message source header, or -1 to download the entire messages.</param>
		/// <returns>On success, a <see cref="T:MailBee.Mime.MailMessageCollection" /> object containing the downloaded partial messages;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>When <paramref name="bodyLineCount" /> is 0, only the message header is downloaded. When
		/// <paramref name="bodyLineCount" /> is -1, this method is equivalent to <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessage(System.Int32)" />
		/// method.</para>
		/// <para>Setting <paramref name="bodyLineCount" /> to a positive value allows the developer
		/// to implement message body preview feature. In this case, it's recommended
		/// to set <paramref name="bodyLineCount" /> &gt;= 20 since the first 5-15 lines of the message source body
		/// are often filled with the special information and do not contain the actual body text.</para>
		/// <para>If <paramref name="bodyLineCount" /> is set to a certain value (such as 100),
		/// small messages having less than 100 lines in the message source body will be downloaded
		/// completely. Larger messages will be parsed partially. For instance, if 100 body lines of the
		/// message have been received, and the message contains an attachment which starts at 80-th line
		/// and ends at 150-th line of the message source body (so it has not fitted in the 100 lines received),
		/// MailBee will still add this attachment into <see cref="P:MailBee.Mime.MailMessage.Attachments" />
		/// collection, but the attachment binary data will obviously be incomplete.</para>
		/// <note>If the POP3 server supports pipelining, this method will download all the messages in a single
		/// network operation, which greatly increases performance and reduces network traffic.</note>
		/// </remarks>
		/// <example>This sample downloads the header and 300 lines (approx. 20-30 KBytes) of the message source body for every message in an inbox
		/// on a POP3 server, and displays whether the messages probably contain attachments or not.
		/// <note>If no attachment is found in a partial message, there is still no guarantee
		/// the message would not contain attachments if was downloaded completely; the message may just have
		/// a large body text section which spans more than 300 lines in the entire message.
		/// If more body lines (such as 1000) are downloaded with the header, 
		/// attachment detection quality will be higher, but at the cost of increased network traffic with the server.
		/// Another approach is to use <see cref="P:MailBee.Mime.MailMessage.HasAttachments" /> property, however, it's still
		/// not 100% accurate, because it may indicate the message does have attachments if it actually doesn't but the message
		/// header reports the message has at least one attachment.</note> 
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		/// MailMessageCollection msgs = pop.DownloadMessageHeaders(1, -1, 300);
		/// foreach (MailMessage msg in msgs)
		/// {
		/// 	string attachmentStatus = msg.Attachments.Count == 0 ? "no" : "some";
		/// 	Console.WriteLine("Message #" + msg.IndexOnServer + " probably contains " + attachmentStatus + " attachment(s)");
		/// }
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		/// Dim msgs As MailMessageCollection
		/// msgs = pop.DownloadMessageHeaders(1, -1, 300)
		/// For Each msg As MailMessage In msgs
		/// 	Dim attachmentStatus As String
		/// 	If msg.Attachments.Count = 0 Then
		/// 		attachmentStatus = "no"
		/// 	Else
		/// 		attachmentStatus = "some"
		/// 	End If
		/// 	Console.WriteLine("Message #" &amp; msg.IndexOnServer &amp; " probably contains " &amp; _
		/// 		attachmentStatus &amp; " attachment(s)")
		/// Next
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EFB RID: 12027 RVA: 0x000DF595 File Offset: 0x000DE595
		public MailMessageCollection DownloadMessageHeaders(int startIndex, int count, int bodyLineCount)
		{
			return this.r.a(true, startIndex, count, bodyLineCount);
		}

		/// <summary>
		/// Downloads the header of each message in the specified range from the server.
		/// </summary>
		/// <param name="startIndex">The ordinal position (in the inbox) of the first message
		/// in the range to be downloaded.</param>
		/// <param name="count">Number of messages to be downloaded, or -1 to
		/// indicate that all messages in the range <paramref name="startIndex" /> to
		/// <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" /> must be downloaded.</param>
		/// <returns>On success, a <see cref="T:MailBee.Mime.MailMessageCollection" /> object containing the downloaded message headers;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// If the POP3 server supports pipelining, this method will download all the messages in a single
		/// network operation, which greatly increases performance and reduces network traffic.
		/// </remarks>
		/// <example>This sample downloads headers of the last 10 messages in the mailbox, and displays
		/// the following information for each message:
		/// <list type="bullet">
		/// <item><description>Subject: field</description></item>
		/// <item><description>Date and time when the message was created</description></item>
		/// <item><description>Date and time when the message was delivered to the mailbox</description></item>
		/// </list>
		/// The message information is displayed in descending order (from newer messages to older ones).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		///
		/// // Download headers of the last 10 messages.
		/// MailMessageCollection msgs = pop.DownloadMessageHeaders(pop.InboxMessageCount - 9, 10);
		///
		/// // Reverse the order of the elements to make newer messages appear first in the collection.
		/// msgs.Reverse();
		///
		/// // Display Date, DateReceived, and Subject.
		/// foreach (MailMessage msg in msgs)
		/// {
		/// 	Console.WriteLine("Message #" + msg.IndexOnServer + ", created at " + msg.Date + " and received at " + msg.DateReceived + ", has Subject: " + msg.Subject);
		/// }
		///
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		///
		/// ' Download headers of the last 10 messages.
		/// Dim msgs As MailMessageCollection = pop.DownloadMessageHeaders(pop.InboxMessageCount - 9, 10)
		///
		/// ' Reverse the order of the elements to make newer messages appear first in the collection.
		/// msgs.Reverse()
		///
		/// ' Display Date, DateReceived, and Subject.
		/// For Each msg As MailMessage In msgs
		/// 	Console.WriteLine("Message #" &amp; msg.IndexOnServer &amp; ", created at " &amp; msg.Date &amp; " and received at " &amp; msg.DateReceived &amp; ", has Subject: " &amp; msg.Subject)
		/// Next
		///
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EFC RID: 12028 RVA: 0x000DF5A6 File Offset: 0x000DE5A6
		public MailMessageCollection DownloadMessageHeaders(int startIndex, int count)
		{
			return this.r.a(true, startIndex, count, 0);
		}

		/// <summary>
		/// Downloads headers of all messages in the inbox on the server.
		/// </summary>
		/// <returns>On success, a <see cref="T:MailBee.Mime.MailMessageCollection" /> object containing the downloaded message headers;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// If the POP3 server supports pipelining, this method will download all the messages in a single
		/// network operation, which greatly increases performance and reduces network traffic.
		/// </remarks>
		/// <example>This sample downloads headers of all the messages in the mailbox, and displays
		/// the following information for each message:
		/// <list type="bullet">
		/// <item><description>The display name of the sender (or the e-mail address if the display name is not available)</description></item>
		/// <item><description>The display names of the recipients (or the e-mail address when the particular display name is not available)</description></item>
		/// </list>
		/// The message information is displayed in descending order (from newer messages to older ones).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		///
		/// // Download headers of all the messages in the inbox.
		/// MailMessageCollection msgs = pop.DownloadMessageHeaders();
		///
		/// // Reverse the order of the elements to make newer messages appear first in the collection.
		/// msgs.Reverse();
		///
		/// foreach (MailMessage msg in msgs)
		/// {
		/// 	// Get the sender.
		/// 	string sender = msg.From.DisplayName;
		/// 	if (sender == string.Empty)
		/// 	{
		/// 		sender = msg.From.Email;
		/// 	}
		///
		/// 	// Get the list of recipients.
		/// 	string recipients = string.Empty;
		/// 	foreach (EmailAddress address in msg.GetAllRecipients())
		/// 	{
		/// 		string recipient = address.DisplayName;
		/// 		if (recipient == string.Empty)
		/// 		{
		/// 			recipient = address.Email; 
		/// 		}
		///
		/// 		if (recipients == string.Empty)
		/// 		{
		/// 			recipients += recipient;
		/// 		}
		/// 		else
		/// 		{
		/// 			recipients += ", " + recipient;
		/// 		}
		/// 	}
		///
		/// 	Console.WriteLine("Message #" + msg.IndexOnServer + " was originally sent by " + sender + " to " + recipients);
		/// }
		///
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		///
		/// ' Download headers of all the messages in the inbox.
		/// Dim msgs As MailMessageCollection
		/// msgs = pop.DownloadMessageHeaders()
		///
		/// ' Reverse the order of the elements to make newer messages appear first in the collection.
		/// msgs.Reverse()
		///
		/// For Each msg As MailMessage In msgs
		/// 	' Get the sender.
		/// 	Dim sender As String
		/// 	sender = msg.From.DisplayName
		/// 	If sender = String.Empty Then
		/// 		sender = msg.From.Email
		/// 	End If
		///
		/// 	' Get the list of recipients.
		/// 	Dim recipients As String
		/// 	recipients = String.Empty
		/// 	For Each address As EmailAddress In msg.GetAllRecipients()
		/// 		Dim recipient As String = address.DisplayName
		/// 		If recipient = String.Empty Then
		/// 			recipient = address.Email
		/// 		End If
		///
		/// 		If recipients = String.Empty Then
		/// 			recipients = recipients &amp; recipient
		/// 		Else
		/// 			recipients = recipients &amp; ", " &amp; recipient
		/// 		End If
		/// 	Next
		///
		/// 	Console.WriteLine("Message #" &amp; msg.IndexOnServer &amp; " was originally sent by " &amp; sender &amp; " to " &amp; recipients)
		/// Next
		///
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002EFD RID: 12029 RVA: 0x000DF5B7 File Offset: 0x000DE5B7
		public MailMessageCollection DownloadMessageHeaders()
		{
			return this.r.a(true, -1, -1, 0);
		}

		/// <summary>
		/// Begins an asynchronous request for downloading the entire or partial messages in the specified range from the server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessages(System.Int32,System.Int32)" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32,System.Int32)" />
		/// </summary>
		/// <param name="startIndex">The ordinal position (in the inbox) of the first message
		/// in the range to be downloaded.</param>
		/// <param name="count">Number of messages to be downloaded, or -1 to
		/// indicate that all messages in the range <paramref name="startIndex" /> to
		/// <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" /> must be downloaded.</param>
		/// <param name="bodyLineCount">Number of lines of the message source body to download
		/// in addition to the message source header, or -1 to download the entire messages.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous downloading the message.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32,System.Int32)" />.</remarks>
		/// <example>This sample asynchronously downloads headers of all the messages in the inbox. Then,
		/// it displays the following information about each message:
		/// <list type="bullet">
		/// <item><description>The length in bytes of the downloaded header data</description></item>
		/// <item><description>The length in bytes of the actual message data on the server (it would be the length
		/// of the message if the entire message was downloaded)</description></item>
		/// </list>
		/// <see cref="E:MailBee.Pop3Mail.Pop3.MessageDataChunkReceived" /> event is handled in order to track the download progress.
		/// No callback function is used. The sample is written for a console application.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// MessageDataChunkReceived event handler.
		/// 	private static void OnMessageDataChunkReceived(object sender,
		/// 		Pop3MessageDataChunkReceivedEventArgs e)
		/// 	{
		/// 		Console.WriteLine(e.BytesJustReceived + " bytes of the message #" +
		/// 			e.MessageNumber + " received");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Pop3 pop = new Pop3();
		/// 		pop.Connect("pop.somehost.com");
		/// 		pop.Login("jdoe", "secret");
		///
		/// 		// Subscribe to MessageDataChunkReceived event.
		/// 		pop.MessageDataChunkReceived +=
		/// 			new Pop3MessageDataChunkReceivedEventHandler(OnMessageDataChunkReceived);
		///
		/// 		// Initiate an asynchronous download attempt.
		/// 		pop.BeginDownloadMessages(1, -1, 0, null, null);
		///
		/// 		// Simulate some lengthy work here. At the same time,
		/// 		// the messages are downloaded on another thread.
		/// 		System.Threading.Thread.Sleep(3000);
		///
		/// 		// End the messages download operation and return MailMessageCollection object.
		/// 		// If the operation is still in progress at the moment when 
		/// 		// this method starts, the method will wait until the operation completion.
		/// 		MailMessageCollection msgs = pop.EndDownloadMessages();
		///
		/// 		foreach (MailMessage msg in msgs)
		/// 		{
		/// 			Console.WriteLine("Message #" + msg.IndexOnServer +
		/// 				": the length of the entire message is " + msg.SizeOnServer +
		/// 				" bytes, the length of the downloaded header is " + msg.Size + " bytes.");
		/// 		}
		///
		/// 		// Disconnect from the server.
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	' MessageDataChunkReceived event handler.
		/// 	Private Shared Sub OnMessageDataChunkReceived(ByVal sender As Object, _
		/// 		ByVal e As Pop3MessageDataChunkReceivedEventArgs)
		/// 		Console.WriteLine(e.BytesJustReceived &amp; " bytes of the message #" &amp; _
		/// 			e.MessageNumber &amp; " received")
		/// 	End Sub
		///
		/// 	' The actual code
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As Pop3
		/// 		pop.Connect("pop.somehost.com")
		/// 		pop.Login("jdoe", "secret")
		///
		/// 		' Subscribe to MessageDataChunkReceived event.
		/// 		AddHandler pop.MessageDataChunkReceived, AddressOf OnMessageDataChunkReceived
		///
		/// 		' Initiate an asynchronous download attempt.
		/// 		pop.BeginDownloadMessages(1, -1, 0, Nothing, Nothing)
		///
		/// 		' Simulate some lengthy work here. At the same time,
		/// 		' the messages are downloaded on another thread.
		/// 		System.Threading.Thread.Sleep(3000)
		///
		/// 		' End the messages download operation and return MailMessageCollection object.
		/// 		' If the operation is still in progress at the moment when 
		/// 		' this method starts, the method will wait until the operation completion.
		/// 		Dim msgs As MailMessageCollection
		/// 		msgs = pop.EndDownloadMessages()
		///
		/// 		For Each msg As MailMessage In msgs
		/// 			Console.WriteLine("Message #" + msg.IndexOnServer &amp; _
		/// 				": the length of the entire message is " &amp; msg.SizeOnServer &amp; _
		/// 				" bytes, the length of the downloaded header is " &amp; msg.Size &amp; " bytes.")
		/// 		Next
		///
		/// 		' Disconnect from the server.
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06002EFE RID: 12030 RVA: 0x000DF5C8 File Offset: 0x000DE5C8
		[Obsolete("This method is obsolete in .NET 4.5+. Use DownloadEntireMessagesAsync or DownloadMessageHeadersAsync instead.")]
		public IAsyncResult BeginDownloadMessages(int startIndex, int count, int bodyLineCount, AsyncCallback callback, object state)
		{
			return this.r.a(startIndex, count, bodyLineCount, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for downloading the messages and returns
		/// the downloaded messages.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.BeginDownloadMessages(System.Int32,System.Int32,System.Int32,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns>On success, a <see cref="T:MailBee.Mime.MailMessageCollection" /> object representing
		/// the downloaded messages; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002EFF RID: 12031 RVA: 0x000DF5DC File Offset: 0x000DE5DC
		public MailMessageCollection EndDownloadMessages()
		{
			return this.r.w();
		}

		/// <summary>
		/// Sends user-defined command to the server and receives the server response to this command.
		/// </summary>
		/// <param name="commandString">User-defined command text (including line terminator).</param>
		/// <param name="multiLineResponse"><b>true</b> if the given command returns multi-line response
		/// on success; <b>false</b> if the given command always produces single-line response.</param>
		/// <returns><b>true</b> if the command was executed successfully; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>The developer can use <see cref="M:MailBee.Pop3Mail.Pop3.GetServerResponse" /> method to obtain the response
		/// data returned by the server.</remarks>
		/// <example>This sample connects to the POP3 server, issues HELP command, and displays
		/// the server response to this command. If HELP command is not supported by the server,
		/// MailBee will throw <see cref="T:MailBee.Pop3Mail.MailBeePop3NegativeResponseException" />. It's caught in
		/// the sample code, and the proper error message is displayed.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// try
		/// {
		/// 	// Send HELP command (it produces a single-line response).
		/// 	pop.ExecuteCustomCommand("HELP\r\n", false);
		/// 	Console.WriteLine(pop.GetServerResponse());
		/// }
		/// catch (MailBeePop3NegativeResponseException e)
		/// {
		/// 	// The given POP3 server does not support HELP command.
		/// 	Console.WriteLine(e.Message);
		/// 	Console.WriteLine("Server response is: " + pop.GetServerResponse());
		/// }
		/// pop.Disconnect();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// Try
		/// 	' Send HELP command (it produces a single-line response).
		/// 	pop.ExecuteCustomCommand("HELP" &amp; vbCrLf, False)
		/// Catch e As MailBeePop3NegativeResponseException
		/// 	' The given POP3 server does not support HELP command.
		/// 	Console.WriteLine(e.Message)
		/// 	Console.WriteLine("Server response is: " &amp; pop.GetServerResponse())
		/// End Try
		/// pop.Disconnect()
		/// </code>
		/// </example> 
		// Token: 0x06002F00 RID: 12032 RVA: 0x000DF5E9 File Offset: 0x000DE5E9
		public bool ExecuteCustomCommand(string commandString, bool multiLineResponse)
		{
			return this.r.a(true, commandString, multiLineResponse);
		}

		/// <summary>
		/// Begins an asynchronous request for sending the specified user-defined command to the server and getting the response.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.ExecuteCustomCommand(System.String,System.Boolean)" />
		/// </summary>
		/// <param name="commandString">User-defined command text (including line terminator).</param>
		/// <param name="multiLineResponse"><b>true</b> if the given command returns multi-line response
		/// on success; <b>false</b> if the given command always produces single-line response.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous user-defined command execution.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">There is already an operation in progress.</exception>
		/// <remarks>This method is an asynchronous version of <see cref="M:MailBee.Pop3Mail.Pop3.ExecuteCustomCommand(System.String,System.Boolean)" />.</remarks>
		/// <example>Sending a mail message to the POP3 server in WinForms application
		/// (the POP3 server must support XTND XMIT extension). Sending itself is performed in a few stages:
		/// <list type="number">
		/// <item><description>Send XTND XMIT command</description></item>
		/// <item><description>If the server returned positive response indicating XTND XMIT extension
		/// is supported, send message source data (encoded as multi-line POP3 request)</description></item>
		/// <item><description>If the server returned positive response, the message was accepted for delivery</description></item>
		/// </list>
		/// Callback functions are actively used, and the application message loop never gets blocked
		/// (no waiting for an asynchronous method completion is used). Thus, we do need to care about
		/// dead-locks which would occur if an event was raised while the message loop was blocked
		/// by somewhat like <see cref="M:System.Threading.WaitHandle.WaitOne(System.Int32,System.Boolean)" /> method call.
		/// This sample's code does not handle any events, but it's safe to use them if needed.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // Put the code below inside your class.
		///
		/// // XTND XMIT callback function.
		/// private void XtndXmitCallback(IAsyncResult result)
		/// {
		/// 	Pop3 pop = (Pop3)result.AsyncState;
		///
		/// 	// Process the results of XTND XMIT command.
		/// 	try
		/// 	{
		/// 		pop.EndExecuteCustomCommand();
		/// 	}
		/// 	catch (MailBeePop3NegativeResponseException)
		/// 	{
		/// 		MessageBox.Show("XTND XMIT command is not supported. The server responded: " +
		/// 			pop.GetServerResponse());
		/// 		pop.Disconnect();
		/// 		return;
		/// 	}
		///
		/// 	// Create a mail message to be sent.
		/// 	MailMessage msg = new MailMessage();
		/// 	msg.From.Email = "jdoe@mydomain.com";
		/// 	msg.To.AsString = "kathy@herdomain.com";
		/// 	msg.Subject = "Meeting request";
		/// 	msg.BodyPlainText = "Hi, Kathy,\r\nCan we meet tomorrow?\r\n\r\nRegards,\r\nJohn";
		///
		/// 	// Encode the mail message source as multi-line POP3 request.
		/// 	string messageSource = System.Text.Encoding.Default.GetString(msg.GetMessageRawData());
		/// 	messageSource = messageSource.Replace("\r\n.", "\r\n..");
		///
		/// 	// Send the mail message asynchronously.
		/// 	pop.BeginExecuteCustomCommand(messageSource + "\r\n.\r\n",
		/// 		false, new AsyncCallback(SubmissionCallback), pop);
		/// }
		///
		/// // Mail message submission callback function.
		/// private void SubmissionCallback(IAsyncResult result)
		/// {
		/// 	Pop3 pop = (Pop3)result.AsyncState;
		///
		/// 	// Process the results of the mail message submission.
		/// 	try
		/// 	{
		/// 		pop.EndExecuteCustomCommand();
		/// 		MessageBox.Show("Message submitted for delivery");
		/// 	}
		/// 	catch (MailBeePop3NegativeResponseException)
		/// 	{
		/// 		MessageBox.Show("Message was not submitted. The server responded: " +
		/// 			pop.GetServerResponse());
		/// 	}
		///
		/// 	pop.Disconnect();
		/// }
		///
		/// // The actual code.
		/// private void Form1_Load(object sender, System.EventArgs e)
		/// {
		/// 	Pop3 pop = new Pop3();
		///
		/// 	pop.Connect("pop.mydomain.com");
		/// 	pop.Login("jdoe", "secret");
		///
		/// 	// Issue XTND XMIT command asynchronously.
		/// 	pop.BeginExecuteCustomCommand("XTND XMIT\r\n", false,
		/// 		new AsyncCallback(XtndXmitCallback), pop);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' Put the code below inside your class.
		///
		/// ' XTND XMIT callback function.
		/// Private Sub XtndXmitCallback(ByVal result As IAsyncResult)
		/// 	Dim pop As New Pop3
		/// 	pop = result.AsyncState
		///
		/// 	' Process the results of XTND XMIT command.
		/// 	Try
		/// 		pop.EndExecuteCustomCommand()
		/// 	Catch MailBeePop3NegativeResponseException As Exception
		/// 		MsgBox("XTND XMIT command is not supported. The server responded: " &amp; _
		/// 			pop.GetServerResponse())
		/// 		pop.Disconnect()
		/// 		Return
		/// 	End Try
		///
		/// 	' Create a mail message to be sent.
		/// 	Dim msg As New MailMessage
		/// 	msg.From.Email = "jdoe@mydomain.com"
		/// 	msg.To.AsString = "kathy@herdomain.com"
		/// 	msg.Subject = "Meeting request"
		/// 	msg.BodyPlainText = "Hi, Kathy,\r\nCan we meet tomorrow?\r\n\r\nRegards,\r\nJohn"
		///
		/// 	' Encode the mail message source as multi-line POP3 request.
		/// 	Dim messageSource As String = System.Text.Encoding.Default.GetString(msg.GetMessageRawData())
		/// 	messageSource = messageSource.Replace("\r\n.", "\r\n..")
		///
		/// 	' Send the mail message asynchronously.
		/// 	pop.BeginExecuteCustomCommand(messageSource + "\r\n.\r\n", False, _
		/// 		New AsyncCallback(AddressOf SubmissionCallback), pop)
		/// End Sub
		///
		/// ' Mail message submission callback function.
		/// Private Sub SubmissionCallback(ByVal result As IAsyncResult)
		/// 	Dim pop As New Pop3
		/// 	pop = result.AsyncState
		///
		/// 	' Process the results of the mail message submission.
		/// 	Try
		/// 		pop.EndExecuteCustomCommand()
		/// 		MsgBox("Message submitted for delivery")
		/// 	Catch MailBeePop3NegativeResponseException As Exception
		/// 		MsgBox("Message was not submitted. The server responded: " &amp; _
		/// 			pop.GetServerResponse())
		/// 	End Try
		///
		/// 	pop.Disconnect()
		/// End Sub
		///
		/// ' The actual code.
		/// Private Sub Form11_Load(ByVal sender As Object, ByVal e As System.EventArgs)
		/// 	Dim pop As New Pop3
		/// 	pop.Connect("pop.mydomain.com")
		/// 	pop.Login("jdoe", "secret")
		///
		/// 	' Issue XTND XMIT command asynchronously.
		/// 	pop.BeginExecuteCustomCommand("XTND XMIT\r\n", False, _
		/// 		New AsyncCallback(AddressOf XtndXmitCallback), pop)
		/// End Sub
		/// </code>
		/// </example>
		// Token: 0x06002F01 RID: 12033 RVA: 0x000DF5F9 File Offset: 0x000DE5F9
		[Obsolete("This method is obsolete in .NET 4.5+. Use ExecuteCustomCommandAsync instead.")]
		public IAsyncResult BeginExecuteCustomCommand(string commandString, bool multiLineResponse, AsyncCallback callback, object state)
		{
			return this.r.a(commandString, multiLineResponse, callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for sending user-defined command to the server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.BeginExecuteCustomCommand(System.String,System.Boolean,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002F02 RID: 12034 RVA: 0x000DF60B File Offset: 0x000DE60B
		public bool EndExecuteCustomCommand()
		{
			return this.r.s();
		}

		/// <summary>
		/// Sends a command to the POP3 server to keep the connection alive.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.Noop" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>The developer can use this method to keep the POP3 server from timing out the connection
		/// when there is no real activity. This method actually sends STAT command to the server.
		/// This seems to be more reliable solution than the standard NOOP command which is ignored
		/// by some POP3 servers.</remarks>
		// Token: 0x06002F03 RID: 12035 RVA: 0x000DF618 File Offset: 0x000DE618
		public bool Noop2()
		{
			return this.r.c(true);
		}

		/// <summary>
		/// Resets the POP3 session, and cancels the deleted status for all messages
		/// flagged for deletion in the inbox.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DeleteMessage(System.Int32)" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.Disconnect" />
		/// </summary>
		/// <returns><b>true</b> if the method succeeds; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>The developer can use this method to cancel purging messages which were
		/// flagged for deletion during the current POP3 session. Normally, messages flagged for
		/// deletion are purged (permanently deleted) when <see cref="M:MailBee.Pop3Mail.Pop3.Disconnect" /> method is called
		/// and the POP3 session is closed.</remarks>
		// Token: 0x06002F04 RID: 12036 RVA: 0x000DF626 File Offset: 0x000DE626
		public bool ResetDeletes()
		{
			return this.r.f(true);
		}

		/// <summary>
		/// Gets the message number of the last message ever accessed in this mailbox during actual
		/// or all prior POP3 sessions.
		/// </summary>
		/// <returns>On success, the message number of the last message ever accessed, or 0 if no messages have ever
		/// been accessed in the mailbox; on failure, -1.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>Although LAST command was originally intended for locating new messages,
		/// it was deprecated in subsequent revisions of the POP3 protocol due. Use of this
		/// command is not recommended.</remarks>
		// Token: 0x06002F05 RID: 12037 RVA: 0x000DF634 File Offset: 0x000DE634
		public int Last()
		{
			return this.r.d(true);
		}

		/// <summary>
		/// Gets the total size (in bytes) occupied by all the messages in the inbox.
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />
		/// </summary>
		/// <value>The total size (in bytes) occupied by all the messages in the inbox, or
		/// 0 if not yet logged in the user account on the server.</value>
		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06002F06 RID: 12038 RVA: 0x000DF642 File Offset: 0x000DE642
		public long InboxSize
		{
			get
			{
				return this.r.o();
			}
		}

		/// <summary>
		/// Gets the number of messages in the inbox.
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.InboxSize" />
		/// </summary>
		/// <value>The number of messages in the inbox, or
		/// 0 if not yet logged in the user account on the server.</value>
		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06002F07 RID: 12039 RVA: 0x000DF64F File Offset: 0x000DE64F
		public int InboxMessageCount
		{
			get
			{
				return this.r.r();
			}
		}

		/// <summary>
		/// Gets the length (in bytes) of the specified message in the inbox.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.GetMessageSizes" />
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.InboxPreloadOptions" />
		/// </summary>
		/// <param name="index">The ordinal position of the message in the inbox.
		/// It must be in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />.
		/// Can be negative in the range from -1 to -<see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />, i.e. -1 denotes the last e-mail in the inbox.</param>
		/// <returns>The length (in bytes) of the specified message in the inbox.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">The message index is not in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" /> (by absolute value).</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <note>This method may issue a network operation if the message list has not yet been downloaded from the POP3 server during login (see <see cref="P:MailBee.Pop3Mail.Pop3.InboxPreloadOptions" />).
		/// To make sure you have the local copy of the list, call <see cref="M:MailBee.Pop3Mail.Pop3.GetMessageSizes" /> first (or its async version).</note>
		/// </remarks>
		// Token: 0x06002F08 RID: 12040 RVA: 0x000DF65C File Offset: 0x000DE65C
		public int GetMessageSize(int index)
		{
			return this.r.e(index);
		}

		/// <summary>
		/// Gets the array of lengths (in bytes) of all messages in the inbox. The array is zero-based.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.GetMessageSize(System.Int32)" />
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.InboxPreloadOptions" />
		/// </summary>
		/// <returns>A zero-based array of lengths (in bytes) of all messages in the inbox, or a null reference (<b>Nothing</b> in Visual Basic) in case of an error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>Since the lower index in a .NET array is 0 while the lower message number in the inbox is 1,
		/// indices in the lengths array are -1 to the message numbers.</remarks>
		/// <example>This sample displays the size in bytes of the first and the last message in the inbox.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		///
		/// int[] lengths = pop.GetMessageSizes();
		/// Console.WriteLine("Message #1 is the size of " + lengths[0] + " bytes");
		/// Console.WriteLine("Message #" + pop.InboxMessageCount +
		/// 	" is the size of " + lengths[pop.InboxMessageCount - 1] + " bytes");
		///
		/// pop.Disconnect();
		/// </code> 
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		///
		/// Dim lengths As Integer() = pop.GetMessageSizes()
		/// Console.WriteLine("Message #1 is the size of " &amp; lengths(0) &amp; " bytes")
		/// Console.WriteLine("Message #" &amp; pop.InboxMessageCount &amp; _
		/// 	" is the size of " &amp; lengths(pop.InboxMessageCount - 1) &amp; " bytes")
		///
		/// pop.Disconnect()
		/// </code> 
		/// </example>
		// Token: 0x06002F09 RID: 12041 RVA: 0x000DF66A File Offset: 0x000DE66A
		public int[] GetMessageSizes()
		{
			return this.r.ad();
		}

		/// <summary>
		/// Gets the message number of the message to which the specified Unique-ID is assigned.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.GetMessageUidFromIndex(System.Int32)" />
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.InboxPreloadOptions" />
		/// </summary>
		/// <param name="uid">Unique-ID string assigned to the message in the inbox.</param>
		/// <returns>The message number (in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />)
		/// of the message to which the server has assigned the specified Unique-ID,
		/// or 0 if the inbox does not contain the message with the given Unique-ID.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">The <paramref name="uid" />
		/// is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// Unique-ID values are case-sensitive. <i>SomeValue</i> and <i>SOMEVALUE</i>
		/// are NOT equivalent.
		/// <note>This method may issue a network operation if the UID list has not yet been downloaded from the POP3 server during login (see <see cref="P:MailBee.Pop3Mail.Pop3.InboxPreloadOptions" />).
		/// To make sure you have the local copy of the list, call <see cref="M:MailBee.Pop3Mail.Pop3.GetMessageUids" /> first (or its async version).</note>
		/// </remarks>
		// Token: 0x06002F0A RID: 12042 RVA: 0x000DF677 File Offset: 0x000DE677
		public int GetMessageIndexFromUid(string uid)
		{
			return this.r.a(uid);
		}

		/// <summary>
		/// Gets the Unique-ID string assigned to the specified message in the inbox on the server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.GetMessageIndexFromUid(System.String)" />
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.InboxPreloadOptions" />
		/// </summary>
		/// <param name="index">The message number (in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />) of the message.
		/// Can be negative in the range from -1 to -<see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />, i.e. -1 denotes the last e-mail in the inbox.</param>
		/// <returns>The Unique-ID string assigned to the specified message in the inbox on the server.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">The message index is not in the range from 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" /> (by absolute value).</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>Unique-ID is not the same value as <see cref="P:MailBee.Mime.MailMessage.MessageID" />.
		/// Unique-ID is assigned to each message in the inbox by the POP3 server, while
		/// <see cref="P:MailBee.Mime.MailMessage.MessageID" /> value is assigned to the message by
		/// the mail composing program. For instance, if the same message was placed into the inbox
		/// twice, both copies will have the same <see cref="P:MailBee.Mime.MailMessage.MessageID" /> value, but
		/// Unique-ID values will be different.</para>
		/// <para>Unique-ID's is the preferred way of implementation of downloading new mails
		/// mechanism.</para>
		/// <note>This method may issue a network operation if the UID list has not yet been downloaded from the POP3 server during login (see <see cref="P:MailBee.Pop3Mail.Pop3.InboxPreloadOptions" />).
		/// To make sure you have the local copy of the list, call <see cref="M:MailBee.Pop3Mail.Pop3.GetMessageUids" /> first (or its async version).</note>
		/// </remarks>
		// Token: 0x06002F0B RID: 12043 RVA: 0x000DF685 File Offset: 0x000DE685
		public string GetMessageUidFromIndex(int index)
		{
			return this.r.d(index);
		}

		/// <summary>
		/// Gets the array of Unique-ID's of all messages in the inbox. The array is zero-based.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.GetMessageUidFromIndex(System.Int32)" />
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.InboxPreloadOptions" />
		/// </summary>
		/// <returns>A zero-based array of Unique-ID strings of all messages in the inbox
		/// or a null reference (<b>Nothing</b> in Visual Basic) in case of an error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Pop3Mail.Pop3.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>Since the lower index in a .NET array is 0 while the lower message number in the inbox is 1,
		/// indices in the Unique-ID's array are -1 to the message numbers.</remarks>
		/// <example>This sample displays Unique-ID values of the first and the last message in the inbox.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// // The actual code (put it into a method of your class).
		/// Pop3 pop = new Pop3();
		/// pop.Connect("mail.domain.com");
		/// pop.Login("jdoe", "secret");
		///
		/// string[] uids = pop.GetMessageUids();
		/// Console.WriteLine("Unique-ID of message #1 is " + uids[0]);
		/// Console.WriteLine("Unique-ID of message #" + pop.InboxMessageCount +
		/// 	" is " + uids[pop.InboxMessageCount - 1]);
		///
		/// pop.Disconnect();
		/// </code> 
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim pop As New Pop3
		/// pop.Connect("mail.domain.com")
		/// pop.Login("jdoe", "secret")
		///
		/// Dim uids As String() = pop.GetMessageUids()
		/// Console.WriteLine("Unique-ID of message #1 is " &amp; uids(0))
		/// Console.WriteLine("Unique-ID of message #" &amp; pop.InboxMessageCount &amp; _
		/// 	" is " &amp; uids(pop.InboxMessageCount - 1))
		///
		/// pop.Disconnect()
		/// </code>
		/// </example>
		// Token: 0x06002F0C RID: 12044 RVA: 0x000DF693 File Offset: 0x000DE693
		public string[] GetMessageUids()
		{
			return this.r.t();
		}

		/// <summary>
		/// Gets or sets the status of whether MailBee will download the list of message
		/// sizes and/or the list of message lengths during logging in the inbox.
		/// </summary>
		/// <value>A set of flags indicating which elements of the inbox statistics must be
		/// downloaded immediately after the successful login operation. The default value is
		/// <see cref="F:MailBee.Pop3Mail.Pop3InboxPreloadOptions.None" />.</value>
		/// <remarks>
		/// <para>By default, MailBee automatically downloads the required elements
		/// the inbox statistics when appropriate. However, in some cases, the developer
		/// may prefer to have this data preloaded. For instance, if you're downloading large e-mails (more than 1MB),
		/// pre-downloading their sizes will help MailBee to pre-allocate a buffer of the required length and avoid any
		/// re-allocations during the download process.</para>
		/// <note>This property has effect only if set BEFORE <see cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" /> method call.</note>
		/// </remarks>
		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06002F0D RID: 12045 RVA: 0x000DF6A0 File Offset: 0x000DE6A0
		// (set) Token: 0x06002F0E RID: 12046 RVA: 0x000DF6AD File Offset: 0x000DE6AD
		public Pop3InboxPreloadOptions InboxPreloadOptions
		{
			get
			{
				return this.r.ag();
			}
			set
			{
				this.r.a(value);
			}
		}

		/// <summary>
		/// Gets or sets whether MailBee should save currently downloaded messages in <see cref="P:MailBee.Pop3Mail.Pop3.LastDownloadedMessages" /> property.
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.LastDownloadedMessages" />
		/// </summary>
		/// <value>If <b>true</b>, any method of <see cref="T:MailBee.Pop3Mail.Pop3" /> component which receives mail messages or message headers (RETR or TOP responses) from the server
		/// (like <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessages(System.Int32,System.Int32)" />, <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32,System.Int32)" />, <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessage(System.Int32)" />, and <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeader(System.Int32)" />) will populate
		/// <see cref="P:MailBee.Pop3Mail.Pop3.LastDownloadedMessages" /> collection with <see cref="T:MailBee.Mime.MailMessage" /> objects received and parsed during the method execution;
		/// if <b>false</b>, <see cref="P:MailBee.Pop3Mail.Pop3.LastDownloadedMessages" /> property will always return a null reference (<b>Nothing</b> in Visual Basic).
		/// The default value is <b>false</b>.</value>
		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06002F0F RID: 12047 RVA: 0x000DF6BB File Offset: 0x000DE6BB
		// (set) Token: 0x06002F10 RID: 12048 RVA: 0x000DF6C8 File Offset: 0x000DE6C8
		public bool EnableLastDownloaded
		{
			get
			{
				return this.r.u();
			}
			set
			{
				this.r.e(value);
			}
		}

		/// <summary>
		/// Gets the collection of the messages downloaded to the current moment.
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.EnableLastDownloaded" />
		/// </summary>
		/// <value>A reference to the collection of the mail messages downloaded to the current moment
		/// by the corresponding method of <see cref="T:MailBee.Pop3Mail.Pop3" /> component, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if <see cref="P:MailBee.Pop3Mail.Pop3.EnableLastDownloaded" /> is <b>false</b> or no method receiving mail messages has already been called
		/// (or if such method failed prior to starting receiving messages).</value>
		/// <remarks>
		/// <note>This is an advanced property which serves special purposes. It's activated via setting
		/// <see cref="P:MailBee.Pop3Mail.Pop3.EnableLastDownloaded" /> prior to calling a method which requests mail messages from the server.</note>
		/// <para>This property can be used to get downloaded mail messages in the case if the
		/// corresponding method failed. <see cref="T:MailBee.Pop3Mail.Pop3" /> methods throw an exception or return
		/// a null reference on failure. Sometimes, however, the developer still wishes to get messages which
		/// had already been received to the moment of failure (for instance, if 100 messages had been received
		/// and error occured for message #101). In this case, the developer can use this property to get messages
		/// which had already been received and parsed to the moment of the failure.</para>
		/// <para>When this collection is not needed any longer, the developer should set <see cref="P:MailBee.Pop3Mail.Pop3.EnableLastDownloaded" />
		/// to <b>false</b> to free the resources. Also, <see cref="P:MailBee.Pop3Mail.Pop3.LastDownloadedMessages" /> will be reset to a null reference
		/// with a new call of any method requesting mail messages from the server.</para>
		/// </remarks>
		/// <example>
		/// <para>This sample demonstrates reliable approach to downloading messages from a POP3 account.
		/// The code tolerates disconnections and other errors which may occur during downloading messages.
		/// If any problem occurs, the code reconnects to the server if needed and attempts to download the
		/// remaining messages (already downloaded messages are not downloaded again, however).
		/// Also, the code execution won't end up in an endless loop in the case of permanent errors
		/// (if no messages had been downloaded at all, the code won't try again).</para>
		/// <para>To simulate connection drops during the POP3 session, the code suddenly closes the connection
		/// during getting message data from the server.</para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Pop3Mail;
		///
		/// class Sample
		/// {
		/// 	static int  traffic;
		/// 	static bool downloadingMsgs;
		///
		/// 	// We use Pop3.DataReceived event to simulate connection drop during
		/// 	// getting message data from the server. We do this through closing
		/// 	// the connection after 50000 bytes of message data has been received from the
		/// 	// server. This may occur multiple times (for instance, if there is 1MB of mail
		/// 	// in the inbox, the connection will be dropped about 20 times).
		/// 	// If, however, there is a message larger than 50KB in the inbox, the download process
		/// 	// will stop because it would otherwise end up in an endless loop (because this code
		/// 	// always disconnects on getting 50-th KB of the data and it would never have received
		/// 	// such message completely).
		/// 	static void pop_DataReceived(object sender, DataTransferEventArgs e)
		/// 	{
		/// 		if (downloadingMsgs)
		/// 		{
		/// 			traffic += e.Data.Length;
		///
		/// 			// Increase 50000 to a larger value if you wish to test this code with
		/// 			// a mailbox containing large messages (larger than 50KB).
		/// 			if (traffic &gt; 50000)
		/// 			{
		/// 				((Pop3)sender).Log.WriteLine("SIMULATE CONNECTION DROP");
		/// 				((Pop3)sender).GetSocket().Close();
		/// 			}
		/// 		}
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Initialize Pop3 object and make it automatically load UIDs of all messages on the server.
		/// 		Pop3 pop = new Pop3();
		/// 		pop.InboxPreloadOptions = Pop3InboxPreloadOptions.Uidl;
		///
		/// 		// Enable logging POP3 session into a file. Useful for troubleshooting.
		/// 		// Also, this log can be used to track the history of disconnections and
		/// 		// reconnections during downloading messages.
		/// 		pop.Log.Filename = @"C:\Temp\log.txt";
		/// 		pop.Log.Enabled = true;
		/// 		pop.Log.Clear();
		///
		/// 		// Attach to a DataReceived event which will be used for simulating
		/// 		// connection failures.
		/// 		pop.DataReceived += new DataTransferEventHandler(pop_DataReceived);
		///
		/// 		// Will set it to true once either everything has been downloaded
		/// 		// or a permanent error has occurred.
		/// 		bool finished = false;
		///
		/// 		// Remember UID of the last message which had already been downloaded.
		/// 		// After reconnecting, we'll download messages with UIDs corresponding to
		/// 		// subsequent messages. For the first time, set it to null to indicate no
		/// 		// messages had already been downloaded.
		/// 		string lastUid = null;
		///
		/// 		// We'll collect downloaded messages in this collection.
		/// 		MailMessageCollection msgs = new MailMessageCollection();
		///
		/// 		// Because we catch exceptions in this code but still want to know
		/// 		// which error has occurred in the case of permanent failure, we remember
		/// 		// the reason of it.
		/// 		MailBeeException permanentException = null;
		///
		/// 		// Enable cache of messages downloaded during execution of the last method.
		/// 		pop.EnableLastDownloaded = true;
		///
		/// 		do
		/// 		{
		/// 			// Prevent connection drop simulation when not downloading messages.
		/// 			downloadingMsgs = false;
		///
		/// 			// Connect or reconnect to the server if required (and login/select inbox).
		/// 			if (!pop.IsConnected)
		/// 			{
		/// 				pop.Connect("pop.company.com");
		/// 			}
		/// 			if (!pop.IsLoggedIn)
		/// 			{
		/// 				pop.Login("jdoe", "secret");
		/// 			}
		///
		/// 			traffic = 0;
		///
		/// 			try
		/// 			{
		/// 				// Enable connection drop simulation.
		/// 				downloadingMsgs = true;
		///
		/// 				int lastMsgNumber = 0;
		/// 				if (lastUid != null)
		/// 				{
		/// 					lastMsgNumber = pop.GetMessageIndexFromUid(lastUid);
		/// 				}
		///
		/// 				if (lastMsgNumber &lt; pop.InboxMessageCount)
		/// 				{
		/// 					// Download the remaining messages.
		/// 					pop.DownloadEntireMessages(lastMsgNumber + 1, -1);
		/// 					msgs.Add(pop.LastDownloadedMessages);
		/// 				}
		///
		/// 				// Disable connection drop simulation.
		/// 				downloadingMsgs = false;
		///
		/// 				// All's done.
		/// 				finished = true;
		/// 			}
		/// 			catch (MailBeeException e)
		/// 			{
		/// 				downloadingMsgs = false;
		///
		/// 				if (pop.LastDownloadedMessages == null ||
		/// 					pop.LastDownloadedMessages.Count == 0)
		/// 				{
		/// 					// Haven't got any messages. Assume this is permanent error
		/// 					// (otherwise, we could get endless loop).
		/// 					finished = true;
		/// 					permanentException = e;
		/// 				}
		/// 				else
		/// 				{
		/// 					// Error has occurred but some messages have still been
		/// 					// downloaded. We'll proceed with getting the rest of messages.
		/// 					msgs.Add(pop.LastDownloadedMessages);
		///
		/// 					// Get last UID from the value of UID of the last downloaded message.
		/// 					lastUid = (string)pop.LastDownloadedMessages[pop.LastDownloadedMessages.Count - 1].UidOnServer;
		/// 				}
		/// 			}
		/// 		} while (!finished);
		///
		/// 		// Clear and disable the cache of the last downloaded messages.
		/// 		pop.EnableLastDownloaded = false;
		///
		/// 		if (pop.IsConnected)
		/// 		{
		/// 			// Attempt to disconnect (we need to catch MailBeeSocketObjectDisposedException
		/// 			// here because we simulated connection drop bypassing MailBee (using Socket.Close()
		/// 			// method) and Pop3.IsConnected could remain true). In real world apps, this
		/// 			// is not required and Pop3.IsConnected always reflects the actual state of
		/// 			// the connection.
		/// 			try
		/// 			{
		/// 				pop.Disconnect();
		/// 			}
		/// 			catch (MailBeeSocketObjectDisposedException) {}
		/// 		}
		///
		/// 		// Display UIDs of the downloaded messages.
		/// 		foreach (MailMessage msg in msgs)
		/// 		{
		/// 			Console.Write((string)msg.UidOnServer + " ");
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Pop3Mail
		///
		/// Class Sample
		/// 	Shared traffic As Integer
		/// 	Shared downloadingMsgs As Boolean
		///
		/// 	' We use Pop3.DataReceived event to simulate connection drop during
		/// 	' getting message data from the server. We do this through closing
		/// 	' the connection after 50000 bytes of message data has been received from the
		/// 	' server. This may occur multiple times (for instance, if there is 1MB of mail
		/// 	' in the inbox, the connection will be dropped about 20 times).
		/// 	' If, however, there is a message larger than 50KB in the inbox, the download process
		/// 	' will stop because it would otherwise end up in an endless loop (because this code
		/// 	' always disconnects on getting 50-th KB of the data and it would never have received
		/// 	' such message completely).
		/// 	Shared Sub pop_DataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		If downloadingMsgs Then
		/// 			traffic += e.Data.Length
		///
		/// 			' Increase 50000 to a larger value if you wish to test this code with
		/// 			' a mailbox containing large messages (larger than 50KB).
		/// 			If traffic &gt; 50000 Then
		/// 				CType(sender, Pop3).Log.WriteLine("SIMULATE CONNECTION DROP")
		/// 				CType(sender, Pop3).GetSocket().Close()
		/// 			End If
		/// 		End If
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		' Initialize Pop3 object and make it automatically load UIDs of all messages on the server.
		/// 		Dim pop As Pop3 = New Pop3
		/// 		pop.InboxPreloadOptions = Pop3InboxPreloadOptions.Uidl
		///
		/// 		' Enable logging POP3 session into a file. Useful for troubleshooting.
		/// 		' Also, this log can be used to track the history of disconnections and
		/// 		' reconnections during downloading messages.
		/// 		pop.Log.Filename = "C:\Temp\log.txt"
		/// 		pop.Log.Enabled = True
		/// 		pop.Log.Clear()
		///
		/// 		' Attach to a DataReceived event which will be used for simulating
		/// 		' connection failures.
		/// 		AddHandler pop.DataReceived, AddressOf pop_DataReceived
		///
		/// 		' Will set it to true once either everything has been downloaded
		/// 		' or a permanent error has occurred.
		/// 		Dim finished As Boolean = False
		///
		/// 		' Remember UID of the last message which had already been downloaded.
		/// 		' After reconnecting, we'll download messages with UIDs corresponding to
		/// 		' subsequent messages. For the first time, set it to null to indicate no
		/// 		' messages had already been downloaded.
		/// 		Dim lastUid As String = Nothing
		///
		/// 		' We'll collect downloaded messages in this collection.
		/// 		Dim msgs As MailMessageCollection = New MailMessageCollection
		///
		/// 		' Because we catch exceptions in this code but still want to know
		/// 		' which error has occurred in the case of permanent failure, we remember
		/// 		' the reason of it.
		/// 		Dim permanentException As MailBeeException = Nothing
		///
		/// 		' Enable cache of messages downloaded during execution of the last method.
		/// 		pop.EnableLastDownloaded = True
		///
		/// 		Do
		/// 			' Prevent connection drop simulation when not downloading messages.
		/// 			downloadingMsgs = False
		///
		/// 			' Connect or reconnect to the server if required (and login/select inbox).
		/// 			If Not pop.IsConnected Then
		/// 				pop.Connect("pop.company.com")
		/// 			End If
		/// 			If Not pop.IsLoggedIn Then
		/// 				pop.Login("jdoe", "secret")
		/// 			End If
		///
		/// 			traffic = 0
		///
		/// 			Try
		/// 				' Enable connection drop simulation.
		/// 				downloadingMsgs = True
		///
		/// 				Dim lastMsgNumber As Integer = 0
		/// 				If Not lastUid Is Nothing Then
		/// 					lastMsgNumber = pop.GetMessageIndexFromUid(lastUid)
		/// 				End If
		///
		/// 				If lastMsgNumber &lt; pop.InboxMessageCount Then
		/// 					' Download the remaining messages.
		/// 					pop.DownloadEntireMessages(lastMsgNumber + 1, -1)
		/// 					msgs.Add(pop.LastDownloadedMessages)
		/// 				End If
		///
		/// 				' Disable connection drop simulation.
		/// 				downloadingMsgs = False
		///
		/// 				' All's done.
		/// 				finished = True
		/// 			Catch e As MailBeeException
		/// 				downloadingMsgs = False
		///
		/// 				If pop.LastDownloadedMessages Is Nothing Or pop.LastDownloadedMessages.Count = 0 Then
		/// 					' Haven't got any messages. Assume this is permanent error
		/// 					' (otherwise, we could get endless loop).
		/// 					finished = True
		/// 					permanentException = e
		/// 				Else
		/// 					' Error has occurred but some messages have still been
		/// 					' downloaded. We'll proceed with getting the rest of messages.
		/// 					msgs.Add(pop.LastDownloadedMessages)
		///
		/// 					' Get last UID from the value of UID of the last downloaded message.
		/// 					lastUid = CType(pop.LastDownloadedMessages(pop.LastDownloadedMessages.Count - 1).UidOnServer, String)
		/// 				End If
		/// 			End Try
		/// 		Loop While Not finished
		///
		/// 		' Clear and disable the cache of the last downloaded messages.
		/// 		pop.EnableLastDownloaded = False
		///
		/// 		If pop.IsConnected Then
		/// 			' Attempt to disconnect (we need to catch MailBeeSocketObjectDisposedException
		/// 			' here because we simulated connection drop bypassing MailBee (using Socket.Close()
		/// 			' method) and Pop3.IsConnected could remain true). In real world apps, this
		/// 			' is not required and Pop3.IsConnected always reflects the actual state of
		/// 			' the connection.
		/// 			Try
		/// 				pop.Disconnect()
		/// 			Catch e As MailBeeSocketObjectDisposedException
		/// 			End Try
		/// 		End If
		///
		/// 		' Display UIDs of the downloaded messages.
		/// 		Dim msg As MailMessage
		/// 		For Each msg In msgs
		/// 			Console.Write(CType(msg.UidOnServer, String) &amp; " ")
		/// 		Next
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06002F11 RID: 12049 RVA: 0x000DF6D6 File Offset: 0x000DE6D6
		public MailMessageCollection LastDownloadedMessages
		{
			get
			{
				return this.r.v();
			}
		}

		// Token: 0x06002F12 RID: 12050 RVA: 0x000DF6E3 File Offset: 0x000DE6E3
		private static void a(string A_0)
		{
			Global.a(typeof(Pop3), A_0);
		}

		/// <summary>
		/// Downloads the specified message (entire message or message header only) from the server,
		/// in a single line of code.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.QuickDownloadMessages(System.String,System.String,System.String,System.Int32)" />
		/// </summary>
		/// <param name="serverName">The name or IP address of the POP3 server.</param>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="index">The ordinal position of the message in the inbox, starting at 1 (can be negative, i.e. -1 denotes the last e-mail in the inbox).</param>
		/// <param name="bodyLineCount">Number of lines of the message source body to download
		/// in addition to the message source header, or -1 to download the entire message,
		/// or 0 to download the message header only.</param>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessage" /> object containing the downloaded message.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred.</exception>
		/// <remarks>
		/// <para>This method does not delete any messages in the inbox.</para>
		/// <para>The common use of this method is to quickly receive the message or its part when its index
		/// in the inbox is already known. For instance, <see cref="M:MailBee.Pop3Mail.Pop3.QuickDownloadMessages(System.String,System.String,System.String,System.Int32)" /> method was
		/// used to download headers for all messages in the inbox and build the message list where
		/// the user can click a particular message to view it in more detail. Once the user selected
		/// the message to be viewed, the application passes its index in the message list as
		/// a value of <paramref name="index" /> parameter of <see cref="M:MailBee.Pop3Mail.Pop3.QuickDownloadMessage(System.String,System.String,System.String,System.Int32,System.Int32)" /> method
		/// to download the selected message or its part (if the message list index is zero-based,
		/// the developer should also add 1 to the <paramref name="index" /> value).</para>
		/// <note>Static methods still require the valid license key to be assigned to <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see>
		/// property (by either setting in in the code or in the config file such as app.config). All samples
		/// in MailBee documentation assume the license key is already set in the config file.</note>
		/// <para>This method is not async, it's recommended (and in case of UWP platform it's mandatory) to use sync methods like <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessagesAsync(System.Int32,System.Int32)" />.</para>
		/// </remarks>
		/// <example>
		/// <para>This sample partially downloads the first message in the inbox (the header and
		/// the first 100 lines of the message source body are downloaded), and displays preview of
		/// the plain-text body of the message. This may be useful if the entire message is very large,
		/// and the user wants to take a look at the beginning of the body text in order
		/// to decide whether to download the entire message.</para>
		/// <para>If the message has HTML part but does not have plain-text part, the plain-text version will be generated automatically.</para>
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = Pop3.QuickDownloadMessage("pop.server.com",
		/// 	"login", "password", 1, 100);
		/// msg.Parser.HtmlToPlainMode = HtmlToPlainAutoConvert.IfNoPlain;
		/// Console.WriteLine(msg.BodyPlainText);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As MailMessage = Pop3.QuickDownloadMessage("pop.server.com", _
		/// 	"login", "password", 1, 100)
		/// msg.Parser.HtmlToPlainMode = HtmlToPlainAutoConvert.IfNoPlain
		/// Console.WriteLine(msg.BodyPlainText)
		/// </code>
		/// </example>
		// Token: 0x06002F13 RID: 12051 RVA: 0x000DF6F8 File Offset: 0x000DE6F8
		public static MailMessage QuickDownloadMessage(string serverName, string accountName, string password, int index, int bodyLineCount)
		{
			Pop3.a(null);
			global::a.a.c c = new global::a.a.c(null, null, new Logger(null), 0);
			c.av().e(serverName);
			c.av().c(accountName);
			c.av().d(password);
			c.fy();
			c.fo();
			MailMessage mailMessage = c.c(index, bodyLineCount);
			c.fz(true);
			return mailMessage;
		}

		/// <summary>
		/// Completely downloads the specified message from the server,
		/// in a single line of code.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.QuickDownloadMessages(System.String,System.String,System.String,System.Int32)" />
		/// </summary>
		/// <param name="serverName">The name or IP address of the POP3 server.</param>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="index">The ordinal position of the message in the inbox, starting at 1 (can be negative, i.e. -1 denotes the last e-mail in the inbox).</param>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessage" /> object containing the downloaded message (including the header
		/// and all the body parts and attachments).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred.</exception>
		/// <remarks>
		/// <para>This method does not delete any messages in the inbox.</para>
		/// <para>The common use of this method is to quickly receive the message when its index
		/// in the inbox is already known. For instance, <see cref="M:MailBee.Pop3Mail.Pop3.QuickDownloadMessages(System.String,System.String,System.String,System.Int32)" /> method was
		/// used to download headers for all messages in the inbox and build the message list where
		/// the user can click a particular message to view it completely. Once the user selected
		/// the message to be viewed, the application passes its index in the message list as
		/// a value of <paramref name="index" /> parameter of <see cref="M:MailBee.Pop3Mail.Pop3.QuickDownloadMessage(System.String,System.String,System.String,System.Int32,System.Int32)" /> method
		/// to download the selected message (if the message list index is zero-based, the developer
		/// should also add 1 to the <paramref name="index" /> value).</para>
		/// <note>Static methods still require the valid license key be assigned to <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see>
		/// property (by either setting in in the code or in the config file such as app.config). All samples
		/// in MailBee documentation assume the license key is already set in the config file.</note>
		/// <para>This method is not async, it's recommended (and in case of UWP platform it's mandatory) to use sync methods like <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessageAsync(System.Int32)" />.</para>
		/// </remarks>
		/// <example>This sample downloads the first message in the inbox and saves it as .EML file to disk.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = Pop3.QuickDownloadMessage("pop.server.com",
		/// 	"login", "password", 1);
		/// msg.SaveMessage(@"C:\Temp\message.eml");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As MailMessage = Pop3.QuickDownloadMessage("pop.server.com", _
		/// 	"login", "password", 1)
		/// msg.SaveMessage("C:\Temp\message.eml")
		/// </code>
		/// </example>
		// Token: 0x06002F14 RID: 12052 RVA: 0x000DF75A File Offset: 0x000DE75A
		public static MailMessage QuickDownloadMessage(string serverName, string accountName, string password, int index)
		{
			return Pop3.QuickDownloadMessage(serverName, accountName, password, index, -1);
		}

		/// <summary>
		/// Downloads all the messages (entire messages or message headers only) in the inbox on the server,
		/// in a single line of code.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.QuickDownloadMessage(System.String,System.String,System.String,System.Int32,System.Int32)" />
		/// </summary>
		/// <param name="serverName">The name or IP address of the POP3 server.</param>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <param name="bodyLineCount">Number of lines of a message source body to download
		/// in addition to a message source header, or -1 to download entire messages,
		/// or 0 to download message headers only.</param>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessageCollection" /> object containing the downloaded messages.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred.</exception>
		/// <remarks>
		/// <para>This method does not delete any messages in the inbox.</para>
		/// <para>If the POP3 server supports pipelining, this method will download all the messages in a single network operation,
		/// which greatly increases performance and reduces network traffic.</para>
		/// <note>Static methods still require the valid license key be assigned to <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see>
		/// property (by either setting in in the code or in the config file such as app.config). All samples
		/// in MailBee documentation assume the license key is already set in the config file.</note>
		/// <para>This method is not async, it's recommended (and in case of UWP platform it's mandatory) to use sync methods like <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeadersAsync(System.Int32,System.Int32,System.Int32)" />.</para>
		/// </remarks>
		/// <example>This sample downloads headers of all the messages in the inbox, and
		/// displays indices (ordinal positions in the inbox) of all messages which likely
		/// have any attachments.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessageCollection msgs = Pop3.QuickDownloadMessages("pop.server.com",
		/// 	"login", "password", 0);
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
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msgs As MailMessageCollection = Pop3.QuickDownloadMessages("pop.server.com", _
		/// 	"login", "password", 0)
		/// For Each msg As MailMessage In msgs
		/// 	If msg.HasAttachments Then
		/// 		Console.WriteLine("Message #" &amp; msg.IndexOnServer &amp; _
		/// 			" seems to have any attachments")
		/// 	End If	
		/// Next
		/// </code>
		/// </example>
		// Token: 0x06002F15 RID: 12053 RVA: 0x000DF768 File Offset: 0x000DE768
		public static MailMessageCollection QuickDownloadMessages(string serverName, string accountName, string password, int bodyLineCount)
		{
			Pop3.a(null);
			global::a.a.c c = new global::a.a.c(null, null, new Logger(null), 0);
			c.av().e(serverName);
			c.av().c(accountName);
			c.av().d(password);
			c.fy();
			c.fo();
			MailMessageCollection mailMessageCollection = c.b(-1, -1, bodyLineCount);
			c.fz(true);
			return mailMessageCollection;
		}

		/// <summary>
		/// Completely downloads all the messages in the inbox on the server,
		/// in a single line of code.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.QuickDownloadMessage(System.String,System.String,System.String,System.Int32,System.Int32)" />
		/// </summary>
		/// <param name="serverName">The name or IP address of the POP3 server.</param>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The password of the user account on the server.</param>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessageCollection" /> object containing the downloaded messages.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred.</exception>
		/// <remarks>
		/// <para>This method does not delete any messages in the inbox.</para>
		/// <para>If the POP3 server supports pipelining, this method will download all the messages in a single network operation,
		/// which greatly increases performance and reduces network traffic.</para>
		/// <note>Static methods still require the valid license key be assigned to <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see>
		/// property (by either setting in in the code or in the config file such as app.config). All samples
		/// in MailBee documentation assume the license key is already set in the config file.</note>
		/// <para>This method is not async, it's recommended (and in case of UWP platform it's mandatory) to use sync methods like <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessagesAsync" />.</para>
		/// </remarks>
		/// <example>This sample downloads all the messages in the inbox, and
		/// displays the index (an ordinal position in the inbox) and the attachments
		/// count of each message which has any attachments.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessageCollection msgs = Pop3.QuickDownloadMessages("pop.server.com",
		/// 	"login", "password");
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
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msgs As MailMessageCollection = Pop3.QuickDownloadMessages("pop.server.com", _
		/// 	"login", "password")
		/// For Each msg As MailMessage In msgs
		/// 	If msg.HasAttachments Then
		/// 		Console.WriteLine("Message #" &amp; msg.IndexOnServer &amp; _
		/// 			" has " &amp; msg.Attachments.Count &amp; " attachment(s)")
		/// 	End If
		/// Next
		/// </code>
		/// </example>
		// Token: 0x06002F16 RID: 12054 RVA: 0x000DF7CA File Offset: 0x000DE7CA
		public static MailMessageCollection QuickDownloadMessages(string serverName, string accountName, string password)
		{
			return Pop3.QuickDownloadMessages(serverName, accountName, password, -1);
		}

		/// <summary>
		/// Occurs when the <see cref="T:MailBee.MailBeeException" /> is thrown.
		/// </summary>
		/// <remarks>
		/// <para>When MailBee encounters any error, it throws the <see cref="T:MailBee.MailBeeException" />.
		/// However, MailBee can trap this exception if the error was not critical. For instance,
		/// if the POP3 server responds with a negative reply to an optional POP3 command (such as
		/// CAPA), the <see cref="T:MailBee.MailBeeException" /> will be thrown and then trapped by MailBee itself,
		/// but no exception will be thrown to the application code. Such errors are called <i>warnings</i>.</para>
		/// <para><see cref="E:MailBee.Pop3Mail.Pop3.ErrorOccurred" /> event allows the developer to track both warnings and critical
		/// errors because it's raised for a particular exception even if MailBee will trap this
		/// exception and do not pass it to the application code.</para>
		/// </remarks>
		/// <example>This sample logs all the warnings and critical errors issued during the POP3 session into the console.
		/// If the connection succeeds and the POP3 server does support CAPA command, no output will be produced.
		/// The sample is written for a console application.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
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
		/// 		Pop3 pop = new Pop3();
		///
		/// 		// Subscribe to the ErrorOccurred event.
		/// 		pop.ErrorOccurred += new ErrorEventHandler(OnErrorOccurred);
		///
		/// 		// Connect to the server.
		/// 		pop.Connect("mail.domain.com");
		///
		/// 		// Request any data which needs CAPA command to be issued 
		/// 		// in order to obtain the required information. The list of supported 
		/// 		// authentication methods can serve this purpose. If CAPA command 
		/// 		// fails (but the server responds, i.e. the connection itself is still valid),
		/// 		// MailBee will not throw any exception to the application code  
		/// 		// (but ErrorOccurred event will still be raised) and will try to issue 
		/// 		// AUTH command to get the list of supported authentication methods.
		/// 		// If AUTH command fails too, it's still not a critical error. SASL 
		/// 		// authentication methods will just not be available.
		/// 		AuthenticationMethods authMethods = pop.GetSupportedAuthMethods();
		///
		/// 		// Close the connection
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports Pop3Mail
		///
		/// Public Class Sample
		/// 	' ErrorOccurred event handler.
		/// 	Private Shared Sub OnErrorOccurred(ByVal sender As Object, ByVal e As ErrorEventArgs)
		/// 		' Check whether the error is critical or not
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
		/// 	' The actual code
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		///
		/// 		' Subscribe to the ErrorOccurred event.
		/// 		AddHandler pop.ErrorOccurred, AddressOf OnErrorOccurred
		///
		/// 		' Connect to the server.
		/// 		pop.Connect("mail.domain.com")
		///
		/// 		' Request any data which needs CAPA command to be issued 
		/// 		' in order to obtain the required information. The list of supported 
		/// 		' authentication methods can serve this purpose. If CAPA command 
		/// 		' fails (but the server responds, i.e. the connection itself is still valid),
		/// 		' MailBee will not throw any exception to the application code 
		/// 		' (but ErrorOccurred event will still be raised) and will try to issue 
		/// 		' AUTH command to get the list of supported authentication methods.
		/// 		' If AUTH command fails too, it's still not a critical error. SASL 
		/// 		' authentication methods will just not be available.
		/// 		Dim authMethodrs As AuthenticationMethods = pop.GetSupportedAuthMethods()
		///
		/// 		' Close the connection.
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000040 RID: 64
		// (add) Token: 0x06002F17 RID: 12055 RVA: 0x000DF7D8 File Offset: 0x000DE7D8
		// (remove) Token: 0x06002F18 RID: 12056 RVA: 0x000DF810 File Offset: 0x000DE810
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
		/// if <see cref="P:MailBee.Pop3Mail.Pop3.Log">Pop3.Log</see>.<see cref="P:MailBee.Logger.MemoryLog" /> is <b>true</b>).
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
		/// even in the <see cref="E:MailBee.Pop3Mail.Pop3.LogNewEntry" /> event handler itself. This does not cause endless recursion which
		/// would otherwise occur if <see cref="M:MailBee.Logger.WriteLine(System.String)" /> method called in
		/// <see cref="E:MailBee.Pop3Mail.Pop3.LogNewEntry" /> event handler raised this event again.</note>
		/// </remarks>
		/// <example>This sample enables logging the POP3 session into a file, and logs only
		/// those entries which indicate any data traffic between the client (MailBee) and the server.
		/// Other entries are discarded, and user-defined log entry is added instead.
		/// The sample is written for a console application.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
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
		/// 			((Pop3)sender).Log.WriteLine("UNWANTED MESSAGE REMOVED");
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
		/// 		Pop3 pop = new Pop3();
		///
		/// 		// Enable logging the POP3 session into a file.
		/// 		pop.Log.Enabled = true;
		/// 		pop.Log.Filename = @"C:\Temp\log.txt";
		/// 		pop.Log.Clear();
		///
		/// 		// Subscribe to the LogNewEntry event.
		/// 		pop.LogNewEntry += new LogNewEntryEventHandler(OnLogNewEntry);
		///
		/// 		// Do something which would produce some network traffic.
		/// 		pop.Connect("mail.domain.com");
		/// 		pop.Login("jdoe", "secret");
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// Public Class Sample
		/// 	' LogNewEntry event handler.
		/// 	Private Shared Sub OnLogNewEntry(ByVal sender As Object, ByVal e As LogNewEntryEventArgs)
		/// 		If Not (e.NewEntry.MessageType = LogMessageType.Recv Or _
		/// 			e.NewEntry.MessageType = LogMessageType.Send) Then
		/// 			' Do not add this entry if it does not indicate any data transfer,
		/// 			' and put our own message instead.
		/// 			e.NewEntry.AddThisEntry = False
		/// 			sender.Log.WriteLine("UNWANTED MESSAGE REMOVED");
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
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		///
		/// 		' Enable logging the POP3 session into a file.
		/// 		pop.Log.Enabled = True
		/// 		pop.Log.Filename = "C:\Temp\log.txt"
		/// 		pop.Log.Clear()
		///
		/// 		' Subscribe to the LogNewEntry event.
		/// 		AddHandler pop.LogNewEntry, AddressOf OnLogNewEntry
		///
		/// 		' Do something which would produce some network traffic.
		/// 		pop.Connect("mail.domain.com")
		/// 		pop.Login("jdoe", "secret")
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000041 RID: 65
		// (add) Token: 0x06002F19 RID: 12057 RVA: 0x000DF848 File Offset: 0x000DE848
		// (remove) Token: 0x06002F1A RID: 12058 RVA: 0x000DF880 File Offset: 0x000DE880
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
		/// Occurs when data is received from the POP3 server.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.MessageDataChunkReceived" />
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataReceived" />
		/// </summary>
		/// <remarks>
		/// <para>Unlike <see cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataReceived" /> event, occurrence of this event
		/// indicates receiving POP3-related data only. For instance, if the transmission channel
		/// is SSL-encrypted, <see cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataReceived" /> event indicates receiving
		/// of encrypted data, while <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived" /> will be raised later
		/// (after decrypting the data). If the transmission channel is not encrypted or otherwise
		/// scrambled, <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived" /> and <see cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataReceived" /> are equivalent.</para>
		/// <para>Unlike <see cref="E:MailBee.Pop3Mail.Pop3.MessageDataChunkReceived" /> event, <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived" />
		/// will be raised when any POP3-related data is received, while <see cref="E:MailBee.Pop3Mail.Pop3.MessageDataChunkReceived" />
		/// event is raised only when message header or entire message data is downloaded.</para>
		/// <note>This event is also raised when zero-length data is received from the server.
		/// When the server sends zero-length data portion, it means the server closed the connection.
		/// This normally happens after <see cref="M:MailBee.Pop3Mail.Pop3.Disconnect" /> method was called.</note>
		/// </remarks>
		/// <example>This sample prints all the data received from the server during POP3 session
		/// into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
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
		/// 		Pop3 pop = new Pop3();
		///
		/// 		// Subscribe to the DataReceived event.
		/// 		pop.DataReceived += new DataTransferEventHandler(OnDataReceived);
		///
		/// 		// Do something which would produce some network traffic.
		/// 		pop.Connect("mail.domain.com");
		/// 		pop.Login("jdoe", "secret");
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// Class Sample
		/// 	' DataReceived event handler.
		/// 	Private Shared Sub OnDataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		Console.WriteLine("[" &amp; System.Text.Encoding.Default.GetString(e.Data) &amp; "]")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		///
		/// 		' Subscribe to the DataReceived event.
		/// 		AddHandler pop.DataReceived, AddressOf OnDataReceived
		///
		/// 		' Do something which would produce some network traffic.
		/// 		pop.Connect("mail.domain.com")
		/// 		pop.Login("jdoe", "secret")
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000042 RID: 66
		// (add) Token: 0x06002F1B RID: 12059 RVA: 0x000DF8B8 File Offset: 0x000DE8B8
		// (remove) Token: 0x06002F1C RID: 12060 RVA: 0x000DF8F0 File Offset: 0x000DE8F0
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
		/// Occurs when data is sent to the POP3 server.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataSent" />
		/// </summary>
		/// <remarks>Unlike <see cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataSent" /> event, occurrence of this event
		/// indicates sending POP3-related data only. For instance, if the transmission channel
		/// is SSL-encrypted, <see cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataSent" /> event indicates sending
		/// of any portion of encrypted data, while <see cref="E:MailBee.Pop3Mail.Pop3.DataSent" /> will be raised later
		/// to indicate the entire request (which was previously sent as one or several encrypted
		/// data chunks) has been sent. If the transmission channel is not encrypted or otherwise
		/// scrambled, <see cref="E:MailBee.Pop3Mail.Pop3.DataSent" /> and <see cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataSent" /> are equivalent.</remarks>
		/// <example>This sample prints all the data sent to the server during POP3 session
		/// into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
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
		/// 		Pop3 pop = new Pop3();
		///
		/// 		// Subscribe to the DataSent event.
		/// 		pop.DataSent += new DataTransferEventHandler(OnDataSent);
		///
		/// 		// Do something which would produce some network traffic.
		/// 		pop.Connect("mail.domain.com");
		/// 		pop.Login("jdoe", "secret");
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// Class Sample
		/// 	' DataSent event handler.
		/// 	Private Shared Sub OnDataSent(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		Console.WriteLine("[" &amp; System.Text.Encoding.Default.GetString(e.Data) &amp; "]")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		///
		/// 		' Subscribe to the DataReceived event.
		/// 		AddHandler pop.DataReceived, AddressOf OnDataSent
		///
		/// 		' Do something which would produce some network traffic.
		/// 		pop.Connect("mail.domain.com")
		/// 		pop.Login("jdoe", "secret")
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000043 RID: 67
		// (add) Token: 0x06002F1D RID: 12061 RVA: 0x000DF928 File Offset: 0x000DE928
		// (remove) Token: 0x06002F1E RID: 12062 RVA: 0x000DF960 File Offset: 0x000DE960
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
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.DataReceived" />
		/// </summary>
		/// <remarks>
		/// <para>If the transmission channel is encrypted, this event will be raised
		/// when any encrypted chunk of data is received. Thus, this event can be used to
		/// record the data which is actually received from the network.</para>
		/// <para>The typical use of this property is to calculate the network traffic
		/// produced during the POP3 session. SSL encryption increases the length of the
		/// transmitted data blocks, thus it's more accurate to calculate traffic by counting
		/// the length of data actually transmitted over the network.</para>
		/// <para>If the transmission channel is not encrypted or otherwise scrambled, this property
		/// is equivalent to <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived" />.</para>
		/// </remarks>
		/// <example>This sample calculates all incoming traffic from the server during the POP3 session,
		/// and prints the result into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// Total bytes received counter.
		/// 	private static int _totalBytes = 0;
		///
		/// 	// LowLevelDataReceived event handler.
		/// 	private static void OnLowLevelDataReceived(object sender,
		/// 		DataTransferEventArgs e)
		/// 	{
		/// 		// Increment the counter.
		/// 		_totalBytes += e.Data.Length;
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Pop3 pop = new Pop3();
		///
		/// 		// Subscribe to the LowLevelDataReceived event.
		/// 		pop.LowLevelDataReceived += new DataTransferEventHandler(OnLowLevelDataReceived);
		///
		/// 		// Do something which would produce some network traffic.
		/// 		pop.Connect("mail.domain.com");
		/// 		pop.Login("jdoe", "secret");
		/// 		MailMessageCollection msgs = pop.DownloadMessageHeaders();
		/// 		pop.Disconnect();
		///
		/// 		// Print the total number of bytes previously received from the server.
		/// 		Console.WriteLine(_totalBytes + " bytes received in all");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	' Total bytes received counter.
		/// 	Private Shared _totalBytes = 0
		///
		/// 	' LowLevelDataReceived event handler.
		/// 	Private Shared Sub OnLowLevelDataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		' Increment the counter.
		/// 		_totalBytes += e.Data.Length
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		///
		/// 		' Subscribe to the LowLevelDataReceived event.
		/// 		AddHandler pop.LowLevelDataReceived, AddressOf OnLowLevelDataReceived
		///
		/// 		' Do something which would produce some network traffic.
		/// 		pop.Connect("pop.somehost.com")
		/// 		pop.Login("jdoe", "secret")
		///
		/// 		Dim msgs As MailMessageCollection
		/// 		msgs = pop.DownloadMessageHeaders()
		/// 		pop.Disconnect()
		///
		/// 		' Print the total number of bytes previously received from the server.
		/// 		Console.WriteLine(_totalBytes &amp; " bytes received in all")
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000044 RID: 68
		// (add) Token: 0x06002F1F RID: 12063 RVA: 0x000DF998 File Offset: 0x000DE998
		// (remove) Token: 0x06002F20 RID: 12064 RVA: 0x000DF9D0 File Offset: 0x000DE9D0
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
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.DataSent" />
		/// </summary>
		/// <remarks>
		/// <para>If the transmission channel is encrypted, this event will be raised
		/// each time an encrypted chunk of data is successfully sent. Thus, this event
		/// can be used to record the data which is actually sent to the network.</para>
		/// <para>The typical use of this property is to calculate the network traffic
		/// produced during the POP3 session. SSL encryption increases the length of the
		/// transmitted data blocks, thus it's more accurate to calculate traffic by counting
		/// the length of data actually transmitted over the network.</para>
		/// <para>If the transmission channel is not encrypted or otherwise scrambled, this property
		/// is equivalent to <see cref="E:MailBee.Pop3Mail.Pop3.DataSent" />.</para>
		/// </remarks>
		/// <example>This sample calculates all outgoing traffic to the server during the POP3 session,
		/// and prints the result into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// Total bytes sent counter.
		/// 	private static int _totalBytes = 0;
		///
		/// 	// LowLevelDataSent event handler.
		/// 	private static void OnLowLevelDataSent(object sender,
		/// 		DataTransferEventArgs e)
		/// 	{
		/// 		_totalBytes += e.Data.Length;
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Pop3 pop = new Pop3();
		///
		/// 		// Subscribe to the LowLevelDataSent event.
		/// 		pop.LowLevelDataSent += new DataTransferEventHandler(OnLowLevelDataSent);
		///
		/// 		// Do something which would produce some network traffic.
		/// 		pop.Connect("mail.domain.com");
		/// 		pop.Login("jdoe", "secret");
		/// 		MailMessageCollection msgs = pop.DownloadMessageHeaders();
		/// 		pop.Disconnect();
		///
		/// 		// Print the total number of bytes previously sent to the server.
		/// 		Console.WriteLine(_totalBytes + " bytes sent in all");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	' Total bytes sent counter.
		/// 	Private Shared _totalBytes = 0
		///
		/// 	' LowLevelDataSent event handler.
		/// 	Private Shared Sub OnLowLevelDataSent(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		_totalBytes += e.Data.Length
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		///
		/// 		' Subscribe to the LowLevelDataSent event.
		/// 		AddHandler pop.LowLevelDataSent, AddressOf OnLowLevelDataSent
		///
		/// 		' Do something which would produce some network traffic.
		/// 		pop.Connect("pop.somehost.com")
		/// 		pop.Login("jdoe", "secret")
		/// 		Dim msgs As MailMessageCollection
		/// 		msgs = pop.DownloadMessageHeaders()
		/// 		pop.Disconnect()
		///
		/// 		' Print the total number of bytes previously received from the server.
		/// 		Console.WriteLine(_totalBytes &amp; " bytes received in all")
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06002F21 RID: 12065 RVA: 0x000DFA08 File Offset: 0x000DEA08
		// (remove) Token: 0x06002F22 RID: 12066 RVA: 0x000DFA40 File Offset: 0x000DEA40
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
		/// Occurs when the POP3 server name is successully resolved into IP address(es).
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.SocketConnected" />
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.Connected" />
		/// </summary>
		/// <remarks>If the POP3 server name (<i>serverName</i> parameter of <see cref="M:MailBee.Pop3Mail.Pop3.Connect(System.String,System.Int32,System.Boolean)" /> method)
		/// was already specified as an IP address, this event is still raised.
		/// <note>No checking if performed on whether the resolved IP address points to the live host.</note>
		/// </remarks>
		/// <example>This sample connects to the POP3 server host and prints all the IP addresses
		/// of this host into console. Most hosts, however, have only one IP address assigned.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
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
		/// 		Pop3 pop = new Pop3();
		///
		/// 		// Subscribe to the HostResolved event.
		/// 		pop.HostResolved += new HostResolvedEventHandler(OnHostResolved);
		///
		/// 		pop.Connect("mail.domain.com");
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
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
		/// 		Dim pop As New Pop3
		///
		/// 		' Subscribe to the LowLevelDataSent event.
		/// 		AddHandler pop.HostResolved, AddressOf OnHostResolved
		///
		/// 		pop.Connect("mail.domain.com")
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000046 RID: 70
		// (add) Token: 0x06002F23 RID: 12067 RVA: 0x000DFA78 File Offset: 0x000DEA78
		// (remove) Token: 0x06002F24 RID: 12068 RVA: 0x000DFAB0 File Offset: 0x000DEAB0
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
		/// Occurs when MailBee needs a new socket object for establishing a connection with the POP3 server.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.Connected" />
		/// </summary>
		/// <remarks>This event is raised just before MailBee will start making the connection (i.e. before <see cref="E:MailBee.Pop3Mail.Pop3.SocketConnected" /> event).
		/// This lets you specify your own socket object in case if you need some special socket settings.
		/// If you need this, set <see cref="P:MailBee.SocketCreatingEventArgs.NewSocket" /> property to the socket object needed in your event handler.
		/// <note>It's possible that this event will fire multiple times in case if the host has multple endpoints assigned. For instance, if the first endpoint was IPv6,
		/// the connection could not be made but second endpoint (IPv4) would succeed. On each call of this event handler, your code must supply a new, fresh socket object (otherwise MailBee
		/// will create its own). By default, however, MailBee tries IPv4 addresses first (see <see cref="P:MailBee.Global.PreferIPv4Hosts" />) so this situation is unlikely to happen.</note>
		/// </remarks>
		/// <example><see cref="E:MailBee.ImapMail.Imap.SocketCreating">Imap.SocketCreating</see> topic contains similar code snippet which shows the idea how to use this event.</example>
		// Token: 0x14000047 RID: 71
		// (add) Token: 0x06002F25 RID: 12069 RVA: 0x000DFAE8 File Offset: 0x000DEAE8
		// (remove) Token: 0x06002F26 RID: 12070 RVA: 0x000DFB20 File Offset: 0x000DEB20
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
		/// Occurs when the POP3 server accepts the connection attempt and opens the transmission
		/// channel between the remote host (POP3 server) and the client (MailBee).
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.Connected" />
		/// </summary>
		/// <remarks>This event is raised immediately after <see cref="T:System.Net.Sockets.Socket" />
		/// successfully connected to the POP3 server host. After the socket itself has been connected
		/// and this event raised, the client needs to receive some data from the server in order to
		/// complete the procedure of establishing connection with the POP3 server. If the connection
		/// must be SSL-encrypted, a few additional round-trips to the server required in order
		/// to completely establish the connection. Then, once the connection is fully initialized and
		/// ready for sending POP3 commands to the server, <see cref="E:MailBee.Pop3Mail.Pop3.Connected" /> event is raised.
		/// </remarks>
		/// <example>This sample demonstrates the order in which events are raised during
		/// <see cref="M:MailBee.Pop3Mail.Pop3.Connect(System.String,System.Int32,System.Boolean)" /> method call. The events used in this sample occur in the following order:
		/// <list type="number">
		/// <item><description><see cref="E:MailBee.Pop3Mail.Pop3.HostResolved" /></description></item>
		/// <item><description><see cref="E:MailBee.Pop3Mail.Pop3.SocketCreating" /></description></item>
		/// <item><description><see cref="E:MailBee.Pop3Mail.Pop3.SocketConnected" /></description></item>
		/// <item><description><see cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataReceived" /></description></item>
		/// <item><description><see cref="E:MailBee.Pop3Mail.Pop3.DataReceived" /></description></item>
		/// <item><description><see cref="E:MailBee.Pop3Mail.Pop3.Connected" /></description></item>
		/// </list>
		/// <para>
		/// Once <see cref="M:MailBee.Pop3Mail.Pop3.Connect(System.String,System.Int32,System.Boolean)" /> method finishes, all event handlers are removed in the code, thus
		/// <see cref="M:MailBee.Pop3Mail.Pop3.Disconnect" /> method does not generate any events (but it would do if we didn't
		/// remove <see cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataReceived" /> and <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived" /> handlers).
		/// </para>
		/// <para><see cref="E:MailBee.Pop3Mail.Pop3.DataSent" /> and <see cref="E:MailBee.Pop3Mail.Pop3.LowLevelDataSent" /> events are not used in
		/// this sample because <see cref="M:MailBee.Pop3Mail.Pop3.Connect(System.String,System.Int32,System.Boolean)" /> method does not send any data to the server.
		/// However, it would be different if SSL-encrypted connection was used.</para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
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
		/// 		Pop3 pop = new Pop3();
		///
		/// 		// Subscribe to the events.
		/// 		pop.HostResolved += new HostResolvedEventHandler(OnHostResolved);
		/// 		pop.SocketConnected += new SocketConnectedEventHandler(OnSocketConnected);
		/// 		pop.LowLevelDataReceived += new DataTransferEventHandler(OnLowLevelDataReceived);
		/// 		pop.DataReceived += new DataTransferEventHandler(OnDataReceived);
		/// 		pop.Connected += new ConnectedEventHandler(OnConnected);
		///
		/// 		// Connect to the server and make the events get raised.
		/// 		pop.Connect("mail.domain.com");
		///
		/// 		// Unsubscribe from the events.
		/// 		pop.HostResolved -= new HostResolvedEventHandler(OnHostResolved);
		/// 		pop.SocketConnected -= new SocketConnectedEventHandler(OnSocketConnected);
		/// 		pop.LowLevelDataReceived -= new DataTransferEventHandler(OnLowLevelDataReceived);
		/// 		pop.DataReceived -= new DataTransferEventHandler(OnDataReceived);
		/// 		pop.Connected -= new ConnectedEventHandler(OnConnected);
		///
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// Class Sample
		/// 	' HostResolved event handler.
		/// 	Private Shared Sub OnHostResolved(ByVal sender As Object, ByVal e As HostResolvedEventArgs)
		/// 		Console.WriteLine("The host name of the server was resolved into IP address.")
		/// 	End Sub
		///
		/// 	Private Shared Sub OnSocketConnected(ByVal sender As Object, ByVal e As SocketConnectedEventArgs)
		/// 		' SocketConnected event handler.
		/// 		Console.WriteLine("The server accepted the connection.")
		/// 	End Sub
		///
		/// 	' LowLevelDataReceived event handler.
		/// 	Private Shared Sub OnLowLevelDataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		' Since SSL connection is not used, OnDataReceived and OnLowLevelDataReceived 
		/// 		' routines will produce the same output. This sample handles both events just 
		/// 		' to demonstrate that LowLevelDataReceived event is raised before the 
		/// 		' corresponding DataReceived event.
		/// 		' But in SSL case, DataReceived and LowLevelDataReceived event data would be 
		/// 		' completely different, and some LowLevelDataReceived events (such as ones 
		/// 		' occurred during the SSL handshake) would not be followed by DataReceived 
		/// 		' events at all, because the data sent or received during the SSL handshake 
		/// 		' does not relate to POP3 protocol and cannot be decoded into textual form.
		/// 		Console.WriteLine("Low level data received: [" &amp; _
		/// 			System.Text.Encoding.Default.GetString(e.Data) &amp; "]")
		/// 	End Sub
		///
		/// 	' DataReceived event handler.
		/// 	Private Shared Sub OnDataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		Console.WriteLine("Data received: [" &amp; _
		/// 			System.Text.Encoding.Default.GetString(e.Data) &amp; "]")
		/// 	End Sub
		///
		/// 	Private Shared Sub OnConnected(ByVal sender As Object, ByVal e As ConnectedEventArgs)
		/// 		Console.WriteLine("Successfully connected to the server.")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		///
		/// 		' Subscribe to the LowLevelDataSent event.
		/// 		AddHandler pop.HostResolved, AddressOf OnHostResolved
		/// 		AddHandler pop.SocketConnected, AddressOf OnSocketConnected
		/// 		AddHandler pop.LowLevelDataReceived, AddressOf OnLowLevelDataReceived
		/// 		AddHandler pop.DataReceived, AddressOf OnDataReceived
		/// 		AddHandler pop.Connected, AddressOf OnConnected
		///
		/// 		' Connect to the server and make the events get raised.
		/// 		pop.Connect("mail.domain.com")
		///
		/// 		' Unsubscribe from the events.
		/// 		RemoveHandler pop.HostResolved, AddressOf OnHostResolved
		/// 		RemoveHandler pop.SocketConnected, AddressOf OnSocketConnected
		/// 		RemoveHandler pop.LowLevelDataReceived, AddressOf OnLowLevelDataReceived
		/// 		RemoveHandler pop.DataReceived, AddressOf OnDataReceived
		/// 		RemoveHandler pop.Connected, AddressOf OnConnected
		///
		/// 		pop.Disconnect()
		/// 	End Sub
		///  End Class
		/// </code>
		/// </example>
		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06002F27 RID: 12071 RVA: 0x000DFB58 File Offset: 0x000DEB58
		// (remove) Token: 0x06002F28 RID: 12072 RVA: 0x000DFB90 File Offset: 0x000DEB90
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
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.SocketConnected" />
		/// Occurs when the connection with the server is successfully established.
		/// </summary>
		/// <remarks>This event indicates successful completion of the connection procedure, while
		/// <see cref="E:MailBee.Pop3Mail.Pop3.SocketConnected" /> event (occurs before <see cref="E:MailBee.Pop3Mail.Pop3.Connected" />) indicates
		/// the connection request from MailBee was accepted by the server, and the POP3
		/// connection procedure will now begin.</remarks>
		/// <example>This sample uses <see cref="E:MailBee.Pop3Mail.Pop3.Connected" /> event to report
		/// the successful connection status into console.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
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
		/// 		Pop3 pop = new Pop3();
		///
		/// 		// Subscribe to Connected event.
		/// 		pop.Connected += new ConnectedEventHandler(OnConnected);
		///
		/// 		pop.Connect("mail.domain.com");
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// Class Sample
		/// 	' Connected event handler.
		/// 	Private Shared Sub OnConnected(ByVal sender As Object, ByVal e As ConnectedEventArgs)
		/// 		Console.WriteLine("Successfully connected to the server.")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		///
		/// 		' Subscribe to Connected event.
		/// 		AddHandler pop.Connected, AddressOf OnConnected
		///
		/// 		pop.Connect("mail.domain.com")
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000049 RID: 73
		// (add) Token: 0x06002F29 RID: 12073 RVA: 0x000DFBC8 File Offset: 0x000DEBC8
		// (remove) Token: 0x06002F2A RID: 12074 RVA: 0x000DFC00 File Offset: 0x000DEC00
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
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.Disconnect" />
		/// </summary>
		/// <remarks>This event is raised in all the cases when the connection gets closed, including
		/// normal shutdown and failures.
		/// <note>If <see cref="M:MailBee.Pop3Mail.Pop3.Abort" /> method is called, the connection is immediately
		/// closed, but no events (including <see cref="E:MailBee.Pop3Mail.Pop3.Disconnected" />) are raised any longer.</note>
		/// </remarks>
		/// <example>This sample demonstrates that <see cref="E:MailBee.Pop3Mail.Pop3.Disconnected" /> event raises even
		/// on failures (when <see cref="T:MailBee.MailBeeException" /> is thrown). The sample connects to the
		/// POP3 server and then sends invalid data to the server. The server does not
		/// respond and the network operation times out.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// class Sample
		/// {
		/// 	// Disconnected event handler.
		/// 	private static void OnDisconnected(object sender, DisconnectedEventArgs e)
		/// 	{
		/// 		if (e.IsNormalShutdown)
		/// 		{
		/// 			// QUIT command was sent to POP3 server.
		/// 			Console.WriteLine("Normally disconnected from the server.");
		/// 		}
		/// 		else
		/// 		{
		/// 			// Rough disconnect (due to failure). If any messages have been 
		/// 			// flagged for deletion, they will possibly not be deleted.
		/// 			Console.WriteLine("The connection was terminated.");
		/// 		}
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Pop3 pop = new Pop3();
		///
		/// 		// Subscribe to Disconnected event.
		/// 		pop.Disconnected += new DisconnectedEventHandler(OnDisconnected);
		///
		/// 		pop.Connect("mail.domain.com");
		///
		/// 		// We do not want to wait too long. Set one second as timeout value.
		/// 		pop.Timeout = 1000;
		///
		/// 		// Simulate connection error by sending a request to which the POP3
		/// 		// server will never respond (due to a lack of "\r\n" in the request data).
		/// 		// This will cause MailBee to terminate the connection and raise 
		/// 		// Disconnected event, and then throw MailBeeException (exceptions are 
		/// 		// enabled by default).
		/// 		pop.ExecuteCustomCommand("NONSENSE", false);
		///
		/// 		// This line will probably never execute (unless the server 
		/// 		// suddenly responds to NONSENSE sequence of bytes).
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// Class Sample
		/// 	' Disconnected event handler.
		/// 	Private Shared Sub OnDisconnected(ByVal sender As Object, ByVal e As DisconnectedEventArgs)
		/// 		If e.IsNormalShutdown Then
		/// 			' QUIT command was sent to POP3 server.
		/// 			Console.WriteLine("Normally disconnected from the server.")
		/// 		Else
		/// 			' Rough disconnect (due to failure). If any messages have been 
		/// 			' flagged for deletion, they will possibly not be deleted.
		/// 			Console.WriteLine("The connection was terminated.")
		/// 		End If
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		///
		/// 		' Subscribe to the LoggedIn event.
		/// 		AddHandler pop.Disconnected, AddressOf OnDisconnected
		///
		/// 		pop.Connect("mail.domain.com")
		///
		/// 		' We do not want to wait too long. Set one second as timeout value.
		/// 		pop.Timeout = 1000
		///
		/// 		' Simulate connection error by sending a request to which the POP3 
		/// 		' server will never respond (due to a lack of "\r\n" in the request data).
		/// 		' This will cause MailBee to terminate the connection and raise 
		/// 		' Disconnected event, and then throw MailBeeException (exceptions are 
		/// 		' enabled by default).
		/// 		pop.ExecuteCustomCommand("NONSENSE", False)
		///
		/// 		' This line will probably never execute (unless the server 
		/// 		' suddenly responds to NONSENSE sequence of bytes).
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1400004A RID: 74
		// (add) Token: 0x06002F2B RID: 12075 RVA: 0x000DFC38 File Offset: 0x000DEC38
		// (remove) Token: 0x06002F2C RID: 12076 RVA: 0x000DFC70 File Offset: 0x000DEC70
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
		/// <seealso cref="P:MailBee.Pop3Mail.Pop3.SslMode" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.StartTls" />
		/// </summary>
		/// <remarks>This event is raised when TLS/SSL negotiation completes and TLS session successfully
		/// starts. Usually, this happens as a result of successful completion of <see cref="M:MailBee.Pop3Mail.Pop3.StartTls" />
		/// method or if automatic TLS/SSL negotiation was requested via setting <see cref="P:MailBee.Pop3Mail.Pop3.SslMode" /> property
		/// to non-<see cref="F:MailBee.Security.SslStartupMode.Manual" /> value.
		/// </remarks>
		/// <example>This console sample demonstrates that <see cref="E:MailBee.Pop3Mail.Pop3.TlsStarted" /> event is raised during executing <see cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" /> method
		/// when <see cref="P:MailBee.Pop3Mail.Pop3.SslMode" /> property is set to <see cref="F:MailBee.Security.SslStartupMode.UseStartTls" /> value.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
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
		/// 		Pop3 pop = new Pop3();
		///
		/// 		// Subscribe to TlsStarted event.
		/// 		pop.TlsStarted += new TlsStartedEventHandler(OnTlsStarted);
		///
		/// 		// Notify MailBee it should start TLS/SSL session when appropriate.
		/// 		// The connection is made to the regular port so that STLS command
		/// 		// will be used to start TLS/SSL session.
		/// 		pop.SslMode = SslStartupMode.UseStartTls;
		///
		/// 		pop.Connect("mail.domain.com");
		///
		/// 		Console.WriteLine("Connected to the server. Will login now...");
		///
		/// 		// TLS/SSL negotiation will take place here. Thus, user credentials
		/// 		// will be sent to the mail server already under secure TLS/SSL layer.
		/// 		pop.Login("jdoe@domain.com", "secret");
		///
		/// 		Console.WriteLine("Logged in successfully.");
		///
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Security
		///
		/// Public Class Sample
		/// 	' TlsStarted event handler.
		/// 	Private Shared Sub OnTlsStarted(ByVal sender As Object, ByVal e As TlsStartedEventArgs)
		/// 		' This will happen during Login method execution.
		/// 		Console.WriteLine("TLS/SSL session started.")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		///
		/// 		' Subscribe to TlsStarted event.
		/// 		AddHandler pop.TlsStarted, AddressOf OnTlsStarted
		///
		/// 		' Notify MailBee it should start TLS/SSL session when appropriate.
		/// 		' The connection is made to the regular port so that STLS command
		/// 		' will be used to start TLS/SSL session.
		/// 		pop.SslMode = SslStartupMode.UseStartTls
		///
		/// 		pop.Connect("mail.domain.com")
		///
		/// 		Console.WriteLine("Connected to the server. Will login now...")
		///
		/// 		' TLS/SSL negotiation will take place here. Thus, user credentials
		/// 		' will be sent to the mail server already under secure TLS/SSL layer.
		/// 		pop.Login("jdoe@domain.com", "secret")
		///
		/// 		Console.WriteLine("Logged in successfully.")
		///
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1400004B RID: 75
		// (add) Token: 0x06002F2D RID: 12077 RVA: 0x000DFCA8 File Offset: 0x000DECA8
		// (remove) Token: 0x06002F2E RID: 12078 RVA: 0x000DFCE0 File Offset: 0x000DECE0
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
		/// Occurs when the component successfully authenticates the user on the server and logs
		/// in the user account.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" />
		/// </summary>
		/// <remarks>After raising this event, the component will download the mailbox statistics
		/// from the mail server (number of messages in the mailbox, and other information as
		/// specified by <see cref="P:MailBee.Pop3Mail.Pop3.InboxPreloadOptions" /> property setting.</remarks>
		/// <example>This sample connects to the POP3 server, logs in the user account, and downloads
		/// the complete mailbox statistics. The sample demonstrates there is a delay between
		/// <see cref="E:MailBee.Pop3Mail.Pop3.LoggedIn" /> event occurence and <see cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" /> method completion,
		/// which is the amount of time spent on downloading the mailbox statistics after
		/// completion of the authentication process.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		///
		/// class Sample
		/// {
		/// 	// LoggedIn event handler.
		/// 	private static void OnLoggedIn(object sender, LoggedInEventArgs e)
		/// 	{
		/// 		Console.WriteLine("Successfully logged in the user account at " +
		/// 			(DateTime.Now - DateTime.Today));
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Pop3 pop = new Pop3();
		///
		/// 		// Subscribe to the LoggedIn event.
		/// 		pop.LoggedIn += new LoggedInEventHandler(OnLoggedIn);
		///
		/// 		pop.Connect("mail.domain.com");
		///
		/// 		// Set "download the complete mailbox statistics" mode to increase the delay 
		/// 		// between LoggedIn event and Login method completion 
		/// 		pop.InboxPreloadOptions = Pop3InboxPreloadOptions.List | Pop3InboxPreloadOptions.Uidl;
		///
		/// 		// Authenticate the user, log in the mailbox, and download the mailbox statistics.
		/// 		pop.Login("jdoe", "secret");
		///
		/// 		Console.WriteLine("The user account statistics received at " +
		/// 			(DateTime.Now - DateTime.Today));
		///
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		///
		/// Class Sample
		/// 	' LoggedIn event handler.
		/// 	Private Shared Sub OnLoggedIn(ByVal sender As Object, ByVal e As LoggedInEventArgs)
		/// 		Dim DNow As DateTime = DateTime.Now
		/// 		Dim DToday As DateTime = DateTime.Today
		/// 		Console.WriteLine("Successfully logged in the user account at " &amp; _
		/// 			DateDiff(DateInterval.Hour, DateTime.Now, DateTime.Today))
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		///
		/// 		' Subscribe to the LoggedIn event.
		/// 		AddHandler pop.LoggedIn, AddressOf OnLoggedIn
		///
		/// 		pop.Connect("mail.domain.com")
		///
		/// 		' Set "download the complete mailbox statistics" mode to increase the delay 
		/// 		' between LoggedIn event and Login method completion.
		/// 		pop.InboxPreloadOptions = Pop3InboxPreloadOptions.List Or Pop3InboxPreloadOptions.Uidl
		///
		/// 		' Authenticate the user, log in the mailbox, and download the mailbox statistics.
		/// 		pop.Login("jdoe", "secret")
		///
		/// 		Console.WriteLine("The user account statistics received at " &amp; _
		/// 			DateDiff(DateInterval.Hour, DateTime.Now, DateTime.Today))
		///
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1400004C RID: 76
		// (add) Token: 0x06002F2F RID: 12079 RVA: 0x000DFD18 File Offset: 0x000DED18
		// (remove) Token: 0x06002F30 RID: 12080 RVA: 0x000DFD50 File Offset: 0x000DED50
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
		/// Occurs when a message was downloaded from the server.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessage(System.Int32)" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessages(System.Int32,System.Int32)" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeader(System.Int32)" />
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32,System.Int32)" />
		/// </summary>
		/// <remarks>
		/// <para>If only message headers were requested for download (e.g. <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32,System.Int32)" /> method
		/// was called), this event is raised when a message header is downloaded.</para>
		/// <para>When multiple messages are downloaded, this event is raised for every message
		/// (or message header) which was downloaded.</para>
		/// </remarks>
		/// <example>This sample downloads headers of the last 10 messages in the inbox.
		/// For each downloaded header, the corresponding status message is displayed.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	// MessageDownloaded event handler.
		/// 	private static void OnMessageDownloaded(object sender,
		/// 		Pop3MessageDownloadedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("The header of the message #" + e.MessageNumber +
		/// 			" has been downloaded");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Pop3 pop = new Pop3();
		///
		/// 		// Subscribe to the MessageDownloaded event.
		/// 		pop.MessageDownloaded +=
		/// 			new Pop3MessageDownloadedEventHandler(OnMessageDownloaded);
		///
		/// 		pop.Connect("mail.domain.com");
		/// 		pop.Login("jdoe", "secret");
		///
		/// 		// Download headers of the last 10 messages in the inbox.
		/// 		MailMessageCollection msgs = pop.DownloadMessageHeaders(pop.InboxMessageCount - 9, 10);
		///
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	' MessageDownloaded event handler.
		/// 	Private Shared Sub OnMessageDownloaded(ByVal sender As Object, _
		/// 		ByVal e As Pop3MessageDownloadedEventArgs)
		/// 		Console.WriteLine("The header of the message #" &amp; e.MessageNumber &amp; _
		/// 			" has been downloaded")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		///
		/// 		' Subscribe to the MessageDownloaded event.
		/// 		AddHandler pop.MessageDownloaded, AddressOf OnMessageDownloaded
		///
		/// 		pop.Connect("mail.domain.com")
		/// 		pop.Login("jdoe", "secret")
		///
		/// 		' Download headers of the last 10 messages in the inbox.
		/// 		Dim msgs As MailMessageCollection = pop.DownloadMessageHeaders(pop.InboxMessageCount - 9, 10)
		///
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06002F31 RID: 12081 RVA: 0x000DFD88 File Offset: 0x000DED88
		// (remove) Token: 0x06002F32 RID: 12082 RVA: 0x000DFDC0 File Offset: 0x000DEDC0
		public event Pop3MessageDownloadedEventHandler MessageDownloaded
		{
			[CompilerGenerated]
			add
			{
				Pop3MessageDownloadedEventHandler pop3MessageDownloadedEventHandler = this.p;
				Pop3MessageDownloadedEventHandler pop3MessageDownloadedEventHandler2;
				do
				{
					pop3MessageDownloadedEventHandler2 = pop3MessageDownloadedEventHandler;
					Pop3MessageDownloadedEventHandler pop3MessageDownloadedEventHandler3 = (Pop3MessageDownloadedEventHandler)Delegate.Combine(pop3MessageDownloadedEventHandler2, value);
					pop3MessageDownloadedEventHandler = Interlocked.CompareExchange<Pop3MessageDownloadedEventHandler>(ref this.p, pop3MessageDownloadedEventHandler3, pop3MessageDownloadedEventHandler2);
				}
				while (pop3MessageDownloadedEventHandler != pop3MessageDownloadedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				Pop3MessageDownloadedEventHandler pop3MessageDownloadedEventHandler = this.p;
				Pop3MessageDownloadedEventHandler pop3MessageDownloadedEventHandler2;
				do
				{
					pop3MessageDownloadedEventHandler2 = pop3MessageDownloadedEventHandler;
					Pop3MessageDownloadedEventHandler pop3MessageDownloadedEventHandler3 = (Pop3MessageDownloadedEventHandler)Delegate.Remove(pop3MessageDownloadedEventHandler2, value);
					pop3MessageDownloadedEventHandler = Interlocked.CompareExchange<Pop3MessageDownloadedEventHandler>(ref this.p, pop3MessageDownloadedEventHandler3, pop3MessageDownloadedEventHandler2);
				}
				while (pop3MessageDownloadedEventHandler != pop3MessageDownloadedEventHandler2);
			}
		}

		/// <summary>
		/// Occurs on progress of downloading message source data from the server.
		/// <seealso cref="E:MailBee.Pop3Mail.Pop3.DataReceived" />
		/// </summary>
		/// <remarks>
		/// <para>This event is a special case of <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived" /> event. While
		/// <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived" /> event occurs when any data is received,
		/// <see cref="E:MailBee.Pop3Mail.Pop3.MessageDataChunkReceived" /> event indicates message data is being received.
		/// In other words, <see cref="E:MailBee.Pop3Mail.Pop3.MessageDataChunkReceived" /> event is a filtered version
		/// of more general <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived" /> event.</para>
		/// <para>When both <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived" /> and <see cref="E:MailBee.Pop3Mail.Pop3.MessageDataChunkReceived" />
		/// events are used, <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived" /> is raised first.</para>
		/// </remarks>
		/// <example>This sample completely downloads the last message in the inbox, and deletes
		/// it from the server. Both <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived" /> and
		/// <see cref="E:MailBee.Pop3Mail.Pop3.MessageDataChunkReceived" /> events are handled, and the corresponding
		/// messages are printed into console when each of these events is raised. This sample
		/// demonstrates that <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived" /> is raised more often than
		/// <see cref="E:MailBee.Pop3Mail.Pop3.MessageDataChunkReceived" />.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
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
		/// 	// MessageDataChunkReceived event handler.
		/// 	private static void OnMessageDataChunkReceived(object sender,
		/// 		Pop3MessageDataChunkReceivedEventArgs e)
		/// 	{
		/// 		Console.WriteLine(e.BytesJustReceived + " bytes of the message #" + 
		/// 			e.MessageNumber + " received");
		/// 	}
		///
		/// 	// The actual code.
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Pop3 pop = new Pop3();
		///
		/// 		// Subscribe to events.
		/// 		pop.DataReceived += new DataTransferEventHandler(OnDataReceived);
		/// 		pop.MessageDataChunkReceived +=
		/// 			new Pop3MessageDataChunkReceivedEventHandler(OnMessageDataChunkReceived);
		///
		/// 		pop.Connect("mail.domain.com");
		/// 		pop.Login("jdoe", "secret");
		///
		/// 		// Completely download the last message in the inbox.
		/// 		MailMessage msg = pop.DownloadEntireMessage(pop.InboxMessageCount);
		///
		/// 		pop.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	' Connected event handler.
		/// 	Private Shared Sub OnDataReceived(ByVal sender As Object, ByVal e As DataTransferEventArgs)
		/// 		Console.WriteLine(e.Data.Length &amp; " bytes received")
		/// 	End Sub
		///
		/// 	Private Shared Sub OnMessageDataChunkReceived(ByVal sender As Object, _
		/// 		ByVal e As Pop3MessageDataChunkReceivedEventArgs)
		/// 		Console.WriteLine(e.BytesJustReceived &amp; " bytes of the message #" &amp; _
		/// 			e.MessageNumber &amp; " received")
		/// 	End Sub
		///
		/// 	' The actual code.
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim pop As New Pop3
		///
		/// 		' Subscribe to events.
		/// 		AddHandler pop.DataReceived, AddressOf OnDataReceived
		/// 		AddHandler pop.MessageDataChunkReceived, _
		/// 			AddressOf OnMessageDataChunkReceived
		///
		/// 		pop.Connect("mail.domain.com")
		/// 		pop.Login("jdoe", "secret")
		///
		/// 		' Completely download the last message in the inbox.
		/// 		Dim msg As MailMessage
		/// 		msg = pop.DownloadEntireMessage(pop.InboxMessageCount)
		///
		/// 		pop.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x1400004E RID: 78
		// (add) Token: 0x06002F33 RID: 12083 RVA: 0x000DFDF8 File Offset: 0x000DEDF8
		// (remove) Token: 0x06002F34 RID: 12084 RVA: 0x000DFE30 File Offset: 0x000DEE30
		public event Pop3MessageDataChunkReceivedEventHandler MessageDataChunkReceived
		{
			[CompilerGenerated]
			add
			{
				Pop3MessageDataChunkReceivedEventHandler pop3MessageDataChunkReceivedEventHandler = this.q;
				Pop3MessageDataChunkReceivedEventHandler pop3MessageDataChunkReceivedEventHandler2;
				do
				{
					pop3MessageDataChunkReceivedEventHandler2 = pop3MessageDataChunkReceivedEventHandler;
					Pop3MessageDataChunkReceivedEventHandler pop3MessageDataChunkReceivedEventHandler3 = (Pop3MessageDataChunkReceivedEventHandler)Delegate.Combine(pop3MessageDataChunkReceivedEventHandler2, value);
					pop3MessageDataChunkReceivedEventHandler = Interlocked.CompareExchange<Pop3MessageDataChunkReceivedEventHandler>(ref this.q, pop3MessageDataChunkReceivedEventHandler3, pop3MessageDataChunkReceivedEventHandler2);
				}
				while (pop3MessageDataChunkReceivedEventHandler != pop3MessageDataChunkReceivedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				Pop3MessageDataChunkReceivedEventHandler pop3MessageDataChunkReceivedEventHandler = this.q;
				Pop3MessageDataChunkReceivedEventHandler pop3MessageDataChunkReceivedEventHandler2;
				do
				{
					pop3MessageDataChunkReceivedEventHandler2 = pop3MessageDataChunkReceivedEventHandler;
					Pop3MessageDataChunkReceivedEventHandler pop3MessageDataChunkReceivedEventHandler3 = (Pop3MessageDataChunkReceivedEventHandler)Delegate.Remove(pop3MessageDataChunkReceivedEventHandler2, value);
					pop3MessageDataChunkReceivedEventHandler = Interlocked.CompareExchange<Pop3MessageDataChunkReceivedEventHandler>(ref this.q, pop3MessageDataChunkReceivedEventHandler3, pop3MessageDataChunkReceivedEventHandler2);
				}
				while (pop3MessageDataChunkReceivedEventHandler != pop3MessageDataChunkReceivedEventHandler2);
			}
		}

		// Token: 0x04001FE3 RID: 8163
		[CompilerGenerated]
		private EventHandler a;

		// Token: 0x04001FE4 RID: 8164
		private ISite b;

		// Token: 0x04001FE5 RID: 8165
		[CompilerGenerated]
		private ErrorEventHandler c;

		// Token: 0x04001FE6 RID: 8166
		[CompilerGenerated]
		private LogNewEntryEventHandler d;

		// Token: 0x04001FE7 RID: 8167
		[CompilerGenerated]
		private DataTransferEventHandler e;

		// Token: 0x04001FE8 RID: 8168
		[CompilerGenerated]
		private DataTransferEventHandler f;

		// Token: 0x04001FE9 RID: 8169
		[CompilerGenerated]
		private DataTransferEventHandler g;

		// Token: 0x04001FEA RID: 8170
		[CompilerGenerated]
		private DataTransferEventHandler h;

		// Token: 0x04001FEB RID: 8171
		[CompilerGenerated]
		private HostResolvedEventHandler i;

		// Token: 0x04001FEC RID: 8172
		[CompilerGenerated]
		private SocketCreatingEventHandler j;

		// Token: 0x04001FED RID: 8173
		[CompilerGenerated]
		private SocketConnectedEventHandler k;

		// Token: 0x04001FEE RID: 8174
		[CompilerGenerated]
		private ConnectedEventHandler l;

		// Token: 0x04001FEF RID: 8175
		[CompilerGenerated]
		private DisconnectedEventHandler m;

		// Token: 0x04001FF0 RID: 8176
		[CompilerGenerated]
		private TlsStartedEventHandler n;

		// Token: 0x04001FF1 RID: 8177
		[CompilerGenerated]
		private LoggedInEventHandler o;

		// Token: 0x04001FF2 RID: 8178
		[CompilerGenerated]
		private Pop3MessageDownloadedEventHandler p;

		// Token: 0x04001FF3 RID: 8179
		[CompilerGenerated]
		private Pop3MessageDataChunkReceivedEventHandler q;

		// Token: 0x04001FF4 RID: 8180
		private global::a.a.h r;

		// Token: 0x04001FF5 RID: 8181
		private bool s;
	}
}
