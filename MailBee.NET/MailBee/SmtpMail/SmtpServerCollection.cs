using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents a sorted collection of <see cref="T:MailBee.SmtpMail.SmtpServer" /> objects.
	/// </summary>
	/// <remarks>
	/// <para>When <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection is populated
	/// with at least one SMTP relay server of the same or higher priority than the top priority DNS server in
	/// <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection (or <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection is empty),
	/// <see cref="T:MailBee.SmtpMail.Smtp" /> component will attempt to send the mail message to the first SMTP relay server in
	/// <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection. If it fails, MailBee will attempt to connect
	/// and send to lower priority SMTP relay servers. If this fails too and <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" />
	/// collection is not empty, the mail message will be sent in direct send mode.</para>
	/// <para>If the top priority SMTP relay server has lower priority than the top priority
	/// DNS server in <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection, <see cref="T:MailBee.SmtpMail.Smtp" /> component will attempt
	/// to send the mail message in direct send mode, and then try to send to SMTP relay servers
	/// if certain recipients failed during direct send.</para>
	/// <para>When <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method is called (rather than <see cref="M:MailBee.SmtpMail.Smtp.Send" />),
	/// the <see cref="T:MailBee.SmtpMail.Smtp" /> component will attempt to connect to the SMTP relay servers in the same way
	/// as described above. However, if all SMTP relay servers failed, no attempt to perform direct send
	/// is made (because <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method does not send any mail messages, it only connects to
	/// an SMTP relay server). In other words, when the connection is established via explicit
	/// call to <see cref="M:MailBee.SmtpMail.Smtp.Connect" /> method, direct send mode and <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection
	/// are never used.</para>
	/// </remarks>
	// Token: 0x02000172 RID: 370
	[Serializable]
	public class SmtpServerCollection : SortableByPriorityCollection
	{
		/// <summary>
		/// Gets or sets the element at the specified index.
		/// </summary>
		/// <param name="index">The zero-based index of the entry to get or set.</param>
		/// <value>The element at the specified index.</value>
		// Token: 0x170003F9 RID: 1017
		public SmtpServer this[int index]
		{
			get
			{
				return (SmtpServer)base.List[index];
			}
			set
			{
				base.List[index] = value;
				base.SortByPriority();
			}
		}

		/// <summary>
		/// Adds an <see cref="T:MailBee.SmtpMail.SmtpServer" /> to the collection and sorts the collection
		/// according to the elements priorities.
		/// </summary>
		/// <param name="server">An <see cref="T:MailBee.SmtpMail.SmtpServer" /> to be added to the collection.
		/// The value cannot be a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <remarks>It's recommended to add elements from higher priority to lower priority.
		/// Thus, the elements will stay in the same order as they were added.</remarks>
		// Token: 0x06000C8C RID: 3212 RVA: 0x00031F2B File Offset: 0x00030F2B
		public void Add(SmtpServer server)
		{
			base.List.Add(server);
			base.SortByPriority();
		}

		/// <summary>
		/// Adds a top (0) priority SMTP relay server under the specified host name (or IP address string) to the collection
		/// and sorts the collection according to the elements priorities.
		/// </summary>
		/// <param name="serverName">The host name or IP address string of the SMTP relay server to be added to the collection.
		/// The value cannot be a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>A reference to <see cref="T:MailBee.SmtpMail.SmtpServer" /> object which was created
		/// based on the given parameter values and then added to the collection.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="serverName" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception> 
		// Token: 0x06000C8D RID: 3213 RVA: 0x00031F40 File Offset: 0x00030F40
		public SmtpServer Add(string serverName)
		{
			SmtpServer smtpServer = new SmtpServer(serverName);
			base.List.Add(smtpServer);
			base.SortByPriority();
			return smtpServer;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.SmtpMail.SmtpServer" /> class with
		/// the given host name (or IP address string), port number and priority value,
		/// adds this instance into the collection, and sorts the collection according to the elements priorities.
		/// </summary>
		/// <param name="serverName">The host name or IP address string of the SMTP relay server to be added to the collection.
		/// The value cannot be a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <param name="serverPort">The port on which to communicate with the SMTP relay server. The standard SMTP port is 25.</param>
		/// <param name="priority">A preference of the SMTP relay server. Lower values are preferred.</param>
		/// <returns>A reference to <see cref="T:MailBee.SmtpMail.SmtpServer" /> object which was created
		/// based on the given parameter values and then added to the collection.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="serverName" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or <paramref name="serverPort" /> is an invalid port number.</exception>
		/// <remarks>It's recommended to add elements from higher priority to lower priority.
		/// Thus, the elements will stay in the same order as they were added.</remarks>
		// Token: 0x06000C8E RID: 3214 RVA: 0x00031F68 File Offset: 0x00030F68
		public SmtpServer Add(string serverName, int serverPort, int priority)
		{
			SmtpServer smtpServer = new SmtpServer(serverName, serverPort, priority);
			base.List.Add(smtpServer);
			base.SortByPriority();
			return smtpServer;
		}

		/// <summary>
		/// Adds a top (0) priority SMTP relay server under the specified host name (or IP address string) to the collection,
		/// enables ESMTP authentication for this server, and sorts the collection according to the elements priorities.
		/// </summary>
		/// <param name="serverName">The host name or IP address string of the SMTP relay server to be added to the collection.
		/// The value cannot be a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The user account password on the server.</param>
		/// <returns>A reference to <see cref="T:MailBee.SmtpMail.SmtpServer" /> object which was created
		/// based on the given parameter values and then added to the collection.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="serverName" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>This method automatically sets <see cref="P:MailBee.SmtpMail.SmtpServer.AuthMethods" /> property
		/// value to <see cref="F:MailBee.AuthenticationMethods.Auto" />.</remarks>
		// Token: 0x06000C8F RID: 3215 RVA: 0x00031F94 File Offset: 0x00030F94
		public SmtpServer Add(string serverName, string accountName, string password)
		{
			SmtpServer smtpServer = new SmtpServer(serverName, accountName, password);
			base.List.Add(smtpServer);
			base.SortByPriority();
			return smtpServer;
		}

		/// <summary>
		/// Adds a top (0) priority SMTP relay server under the specified host name (or IP address string) to the collection,
		/// enables ESMTP authentication for this server using the specified methods, and sorts the collection according to the elements priorities.
		/// </summary>
		/// <param name="serverName">The host name or IP address string of the SMTP relay server to be added to the collection.
		/// The value cannot be a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <param name="accountName">The user account name on the server.</param>
		/// <param name="password">The user account password on the server.</param>
		/// <param name="authMethods">A set of authentication methods which can be used when authenticating the user on the server.</param>
		/// <returns>A reference to <see cref="T:MailBee.SmtpMail.SmtpServer" /> object which was created
		/// based on the given parameter values and then added to the collection.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="serverName" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x06000C90 RID: 3216 RVA: 0x00031FC0 File Offset: 0x00030FC0
		public SmtpServer Add(string serverName, string accountName, string password, AuthenticationMethods authMethods)
		{
			SmtpServer smtpServer = new SmtpServer(serverName, accountName, password, authMethods);
			base.List.Add(smtpServer);
			base.SortByPriority();
			return smtpServer;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.SmtpMail.SmtpServer" /> class with the given
		/// parameter values, adds this instance to the collection, and sorts the collection according to the elements priorities.
		/// </summary>
		/// <param name="serverName">The host name or IP address of the SMTP relay server.</param>
		/// <param name="serverPort">The port on which to communicate with the SMTP relay server. The standard SMTP port is 25.</param>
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
		/// <returns>A reference to <see cref="T:MailBee.SmtpMail.SmtpServer" /> object which was created
		/// based on the given parameter values and then added to the collection.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="serverName" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or <paramref name="serverPort" /> is an invalid port number.</exception>
		// Token: 0x06000C91 RID: 3217 RVA: 0x00031FEC File Offset: 0x00030FEC
		public SmtpServer Add(string serverName, int serverPort, int priority, int timeout, bool pipelining, AuthenticationMethods authMethods, string accountName, string password, bool allowRefusedRecipients, string helloDomain, ExtendedSmtpOptions smtpOptions)
		{
			SmtpServer smtpServer = new SmtpServer(serverName, serverPort, priority, timeout, pipelining, authMethods, accountName, password, allowRefusedRecipients, helloDomain, smtpOptions);
			base.List.Add(smtpServer);
			base.SortByPriority();
			return smtpServer;
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00032026 File Offset: 0x00031026
		internal void a(SmtpServer A_0)
		{
			base.List.Add(A_0);
		}

		/// <summary>
		/// Removes the specified <see cref="T:MailBee.SmtpMail.SmtpServer" /> object from the collection.
		/// </summary>
		/// <param name="server">A reference to the <see cref="T:MailBee.SmtpMail.SmtpServer" /> object to be removed.</param>
		// Token: 0x06000C93 RID: 3219 RVA: 0x00032035 File Offset: 0x00031035
		public void Remove(SmtpServer server)
		{
			base.List.Remove(server);
		}
	}
}
