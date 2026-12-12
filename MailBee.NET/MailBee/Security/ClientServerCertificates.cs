using System;

namespace MailBee.Security
{
	/// <summary>
	/// Provides methods and properties for accessing client and server certificates 
	/// which are used in order to establish secure SSL connection with a mail server. 
	/// <seealso cref="T:MailBee.Security.Certificate" />
	/// </summary>
	/// <remarks>
	/// <para>You can use this class to assign the client certificate to be presented to the mail server
	/// during SSL handshakes, or to access the server certificate which becomes available to the client
	/// once SSL handshake is done, or both. Also, you can tell MailBee to automatically validate the
	/// server certificate against any of the available criteria and throw exception if the server certificate
	/// does not pass the test.</para>
	/// <para><see cref="T:MailBee.Security.ClientServerCertificates" /> instance is available through
	/// <see cref="P:MailBee.SmtpMail.SmtpServer.SslCertificates">SmtpServer.SslCertificates</see>,
	/// <see cref="P:MailBee.Pop3Mail.Pop3.SslCertificates">Pop3.SslCertificates</see>
	/// and <see cref="P:MailBee.ImapMail.Imap.SslCertificates">Imap.SslCertificates</see> properties.</para>
	/// <note>To use this class, make sure MailBee.NET Security is licensed (MailBee.NET Objects full bundle does include the license).</note>
	/// </remarks>
	/// <example>This sample attempts to select a client certificate to be presented to the mail server,
	/// connects to the server (dedicated SSL connection, not STARTTLS), and automatically validates the server certificate. If the server certificate
	/// is invalid, the sample reports what exactly is wrong with the server certificate.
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
	///
	/// 		// Start SSL handshake on "connecting to server" stage (dedicated port connection).
	/// 		// If you wish to use STARTTLS (regular port connection), select UseStartTls value
	/// 		// (port would be 110 and SSL handshake would occur later on StartTls or Login call).
	/// 		pop.SslMode = SslStartupMode.OnConnect;
	///
	/// 		// Open Personal store of certificates, attempt to find the certificate containing
	/// 		// "john" in the email address or name, and present this certificate to the server.
	/// 		CertificateStore store = new CertificateStore(CertificateStore.Personal,
	/// 			CertStoreType.System, null);
	/// 		CertificateCollection certs = store.FindCertificates("john",
	/// 			CertificateFields.EmailAddress | CertificateFields.Name);
	/// 		store.Dispose();
	/// 		if (certs.Count &gt; 0)
	/// 		{
	/// 			pop.SslCertificates.Client = certs[0];
	/// 			Console.WriteLine("Client certificate set.");
	/// 		}
	/// 		else
	/// 		{
	/// 			// Most servers do not require clients to authenticate themselves via SSL
	/// 			// certificates so that anonymous SSL connection usually works too unless
	/// 			// your server is an exception.
	/// 			Console.WriteLine("Client certificate not set, the connection will be anonymous.");
	/// 		}
	///
	/// 		// Tell MailBee to automatically validate the server certificate and
	/// 		// throw exception if any of the available conditions is not met.
	/// 		pop.SslCertificates.AutoValidation = CertificateValidationFlags.All;
	/// 		try
	/// 		{
	/// 			pop.Connect("mail.domain.com", 995);	// 995 is dedicated S/POP3 port.
	/// 			pop.Disconnect();
	/// 		}
	/// 		catch (MailBeeCertificateValidationException e)
	/// 		{
	/// 			// Server certificate is not valid.
	/// 			Console.WriteLine(e.Message);
	///
	/// 			// Build a string which lists the names of all the flags
	/// 			// the certificate validation process has failed for.
	/// 			string reasons = string.Empty;
	/// 			CertificateValidationFlags flags = e.Status;
	/// 			int mask = 1;
	/// 			while (flags &gt; 0)
	/// 			{
	/// 				CertificateValidationFlags flag = flags &amp; (CertificateValidationFlags)mask;
	/// 				if (flag != CertificateValidationFlags.None)
	/// 				{
	/// 					if (reasons.Length &gt; 0)
	/// 					{
	/// 						reasons += ", ";
	/// 					}
	/// 					reasons += flag.ToString();
	/// 					flags &amp;= (CertificateValidationFlags)~mask;
	/// 				}
	/// 				mask &lt;&lt;= 1;
	/// 			}
	///
	/// 			Console.WriteLine("Reasons: " + reasons);
	/// 		}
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
	/// 		Dim pop As Pop3 = New Pop3
	///
	/// 		' Start SSL handshake on "connecting to server" stage (dedicated port connection).
	/// 		' If you wish to use STARTTLS (regular port connection), select UseStartTls value
	/// 		' (port would be 110 and SSL handshake would occur later on StartTls or Login call).
	/// 		pop.SslMode = SslStartupMode.OnConnect
	///
	/// 		' Open Personal store of certificates, attempt to find the certificate containing
	/// 		' "john" in the email address or name, and present this certificate to the server.
	/// 		Dim store As CertificateStore = New CertificateStore(CertificateStore.Personal, _
	/// 						 CertStoreType.System, Nothing)
	/// 		Dim certs As CertificateCollection = store.FindCertificates("john", _
	/// 							CertificateFields.EmailAddress Or CertificateFields.Name)
	/// 		store.Dispose()
	/// 		If certs.Count &gt; 0 Then
	/// 			pop.SslCertificates.Client = certs(0)
	/// 			Console.WriteLine("Client certificate set.")
	/// 		Else
	/// 			' Most servers do not require clients to authenticate themselves via SSL
	/// 			' certificates so that anonymous SSL connection usually works too unless
	/// 			' your server is an exception.
	/// 			Console.WriteLine("Client certificate not set, the connection will be anonymous.")
	/// 		End If
	///
	/// 		' Tell MailBee to automatically validate the server certificate and
	/// 		' throw exception if any of the available conditions is not met.
	/// 		pop.SslCertificates.AutoValidation = CertificateValidationFlags.All
	/// 		Try
	/// 			pop.Connect("mail.domain.com", 995) ' 995 is dedicated S/POP3 port.
	/// 			pop.Disconnect()
	/// 		Catch e As MailBeeCertificateValidationException
	/// 			' Server certificate is not valid.
	/// 			Console.WriteLine(e.Message)
	///
	/// 			' Build a string which lists the names of all the flags
	/// 			' the certificate validation process has failed for.
	/// 			Dim reasons As String = String.Empty
	/// 			Dim flags As CertificateValidationFlags = e.Status
	/// 			Dim mask As Integer = 1
	/// 			While flags &gt; 0
	/// 				Dim flag As CertificateValidationFlags = flags &amp; CType(mask, CertificateValidationFlags)
	/// 				If flag &lt;&gt; CertificateValidationFlags.None Then
	/// 					If reasons.Length &gt; 0 Then
	/// 						reasons &amp;= ", "
	/// 					End If
	/// 					reasons &amp;= flag.ToString()
	/// 					flags = flags And CType(Not (mask), CertificateValidationFlags)
	/// 				End If
	/// 				mask &lt;&lt;= 1
	/// 			End While
	///
	/// 			Console.WriteLine("Reasons: " &amp; reasons)
	/// 		End Try
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	// Token: 0x02000100 RID: 256
	public class ClientServerCertificates : IDisposable
	{
		/// <summary>
		/// Gets or sets the flags against which the server certificate should be automatically validated.
		/// <seealso cref="M:MailBee.Security.Certificate.Validate" />
		/// <seealso cref="P:MailBee.Security.ClientServerCertificates.Server" />
		/// </summary>
		/// <value>A combination of one or more <see cref="T:MailBee.Security.CertificateValidationFlags" /> values.
		/// The default value is <see cref="F:MailBee.Security.CertificateValidationFlags.None" />.</value>
		/// <remarks>
		/// <para>If this property value is not <see cref="F:MailBee.Security.CertificateValidationFlags.None" /> and SSL handshake starts,
		/// MailBee will automatically validate the server certificate against all the flags specified.</para>
		/// <para>If the server certificate fails to pass validation against any of the flags specified, MailBee closes the connection and throws
		/// <see cref="T:MailBee.Security.MailBeeCertificateValidationException" />.</para>
		/// <note>This feature does not work in UWP apps. Use <see cref="E:MailBee.ImapMail.Imap.SocketCreating" /> event instead (similar event also exists for <see cref="T:MailBee.Pop3Mail.Pop3" /> and
		/// <see cref="T:MailBee.SmtpMail.Smtp" /> classes).</note>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Security.ClientServerCertificates" /> topic.</example>
		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000899 RID: 2201 RVA: 0x000283C0 File Offset: 0x000273C0
		// (set) Token: 0x0600089A RID: 2202 RVA: 0x000283C8 File Offset: 0x000273C8
		public CertificateValidationFlags AutoValidation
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
		/// Gets or sets whether the certificate revocation list is checked during authentication.
		/// </summary>
		/// <value>If <b>true</b>, the certificate revocation list is checked during authentication; otherwise, <b>false</b>.
		/// The default value is <b>false</b>.</value>
		/// <remarks>MailBee passes this value to <see cref="M:System.Net.Security.SslStream.AuthenticateAsClient(System.String,System.Security.Cryptography.X509Certificates.X509CertificateCollection,System.Security.Authentication.SslProtocols,System.Boolean)" /> method
		/// as <i>checkCertificateRevocation</i> parameter. Enabling this check can improve security but it comes at a cost
		/// of significant delays during authentication against some servers (up to 15 seconds).</remarks>
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x000283D1 File Offset: 0x000273D1
		// (set) Token: 0x0600089C RID: 2204 RVA: 0x000283D9 File Offset: 0x000273D9
		public bool CheckCertificateRevocation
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
		/// Gets or sets the client certificate.
		/// <seealso cref="P:MailBee.Security.ClientServerCertificates.Server" />
		/// </summary>
		/// <value>A <see cref="T:MailBee.Security.Certificate" /> object representing the client's certificate if specified by the application.
		/// The default value is a null reference (<b>Nothing</b> in Visual Basic).</value>
		/// <remarks>
		/// This certificate represents the client during the SSL handshake. If this certificate is not valid or missing,
		/// the server may break the connection. Most servers, however, do not require the client to
		/// present a certificate.
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Security.ClientServerCertificates" /> topic.</example>
		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x000283E2 File Offset: 0x000273E2
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x000283EA File Offset: 0x000273EA
		public Certificate Client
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
		/// Gets the server certificate.
		/// <seealso cref="P:MailBee.Security.ClientServerCertificates.Client" />
		/// </summary>
		/// <value>A <see cref="T:MailBee.Security.Certificate" /> object representing the certificate that was received 
		/// from the server once SSL handshake was completed, or a null reference (<b>Nothing</b> in Visual Basic) if
		/// SSL handshake is not yet completed or not connected to the server. The default value is a null reference.</value>
		/// <remarks>
		/// To tell MailBee to validate the server certificate automatically during SSL handshake, use <see cref="P:MailBee.Security.ClientServerCertificates.AutoValidation" /> property.
		/// To validate it manulally, use <see cref="M:MailBee.Security.Certificate.Validate" /> method of <see cref="P:MailBee.Security.ClientServerCertificates.Server" /> object once
		/// SSL handshake is done. You can also subscribe to <b>TlsStarted</b> event published by mailer components such as <see cref="T:MailBee.Pop3Mail.Pop3" />
		/// to catch the very moment when the SSL handshake is done.
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Security.ClientServerCertificates" /> topic.</example>
		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x000283F4 File Offset: 0x000273F4
		public Certificate Server
		{
			get
			{
				if (this.e == null && this.f != null)
				{
					this.e = new Certificate(this.f, CertFileType.Cer);
					this.e.NameMismatch = this.c;
					this.f = null;
				}
				return this.e;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x00028441 File Offset: 0x00027441
		internal byte[] ServerCertificateBytes
		{
			set
			{
				this.f = value;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (set) Token: 0x060008A1 RID: 2209 RVA: 0x0002844A File Offset: 0x0002744A
		internal bool NameMismatch
		{
			set
			{
				this.c = value;
			}
		}

		/// <summary>
		/// Releases the resources associated with the current <see cref="T:MailBee.Security.ClientServerCertificates" /> object.
		/// </summary>
		// Token: 0x060008A2 RID: 2210 RVA: 0x00028453 File Offset: 0x00027453
		public void Dispose()
		{
			GC.SuppressFinalize(this);
		}

		// Token: 0x040006D1 RID: 1745
		private CertificateValidationFlags a;

		// Token: 0x040006D2 RID: 1746
		private bool b;

		// Token: 0x040006D3 RID: 1747
		private bool c;

		// Token: 0x040006D4 RID: 1748
		private Certificate d;

		// Token: 0x040006D5 RID: 1749
		private Certificate e;

		// Token: 0x040006D6 RID: 1750
		private byte[] f;
	}
}
