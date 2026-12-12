using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using a;
using a.i;
using a.j;
using MailBee.Mime;
using MailBee.SmtpMail;

namespace MailBee.Security
{
	/// <summary>
	/// Provides methods for signing e-mails with DomainKeys and DKIM signatures and verifying
	/// signatures of incoming e-mails.
	/// </summary>
	/// <remarks>
	/// This class serves two purposes:
	/// <list type="bullet">
	/// <item><description>Signing e-mails to be sent out with DomainKeys (and/or DKIM) signature. The domain you're sending
	/// from (i.e. <i>company.com</i> if the From: address is <i>j.doe@company.com</i>) should have valid
	/// DomainKeys DNS TXT records containing the public key of your domain (this record should be placed
	/// not directly for sending domain but rather for its sub-domain called <i>selector</i>). The e-mails are signed with the private key
	/// for this domain. You can use <see cref="M:MailBee.Security.DomainKeys.Sign(MailBee.Mime.MailMessage,System.String[],System.String,System.Boolean,System.String)" /> method and its overloads to sign messages with your private key.
	/// This method also accepts <i>selector</i> parameter so that you can use any name for selector sub-domain. For instance,
	/// Gmail currently uses "gamma" as <i>selector</i> value so that the entire DomainKeys domain name is "gamma._domainkey.gmail.com"
	/// where "._domainkey." suffix is predefined by DomainKeys standard.
	/// It's important to understand there can be no actual host under that name, it's just a DNS record.</description></item>
	/// <item><description>Verifying DomainKeys (and/or DKIM) signatures of e-mails you receive. This involves using
	/// <see cref="T:MailBee.SmtpMail.Smtp" /> component for retrieving DomainKeys DNS record of the domain
	/// which sent the e-mail message in question, extracting the public key from that DNS record, and
	/// testing whether the signature matches that public key. No special DNS records are required on the receiving
	/// domain. Thus, you can always verify DomainKeys signatures regardless whether your domain has
	/// DomainKeys DNS record or not.</description></item>
	/// </list>
	/// <note>In many cases, you can use <see cref="M:MailBee.Mime.MailMessage.DomainKeysSign(System.Boolean,System.String[],System.String,System.Boolean,System.String,MailBee.Security.DomainKeysTypes)" /> and <see cref="M:MailBee.Mime.MailMessage.DomainKeysVerify" /> methods
	/// of <see cref="T:MailBee.Mime.MailMessage" /> class to deal with DomainKeys and DKIM signatures. They are easier to use than <see cref="T:MailBee.Security.DomainKeys" /> class
	/// and do not require you to supply <see cref="T:MailBee.SmtpMail.Smtp" /> object.</note>
	/// <para>If your domain does not have the necessary DNS TXT record holding DomainKeys data, you need to create one
	/// or contact your server administrator on this matter. You can create a public/private key pair
	/// with a tool such as OpenSSL. With OpenSSL, <b>be sure to set the private key length to 1024 bits or more</b>
	/// (DKIM itself does work with weaker keys but some providers like Gmail will not accept them).
	/// See RFC 4870 for more information on creating these keys.</para>
	/// <note>This class supports classic DomainKeys (DK) and newer DKIM technology. DK is always supported while
	/// DKIM support may require the system to support SHA256 algorithm. In case of a FIPS-compliant system, you should enable
	/// <see cref="P:MailBee.Global.FipsMode" /> and make sure you're using MailBee.NET.dll for .NET 4.0+.
	/// Read more on on SHA256 availability in <see cref="T:MailBee.Security.DomainKeysVerifyResult" /> topic.</note>
	/// <para>Although DK and DKIM are different technologies, DKIM uses the same DNS records, public/private keys
	/// and selectors as DK. Thus, checking both DK and DKIM signatures won't force <see cref="M:MailBee.Security.DomainKeys.Verify(MailBee.Mime.MailMessage,MailBee.SmtpMail.Smtp)" />
	/// method to send two DNS queries (for DK and DKIM). Only a single query regarding DomainKeys record will be made.</para>
	/// </remarks>
	/// <example>General examples are available in <see cref="M:MailBee.Security.DomainKeys.Sign(MailBee.Mime.MailMessage,System.String[],System.String,System.Boolean,System.String)" /> and <see cref="M:MailBee.Security.DomainKeys.Verify(MailBee.Mime.MailMessage,MailBee.SmtpMail.Smtp)" /> topics.
	/// Another <see cref="M:MailBee.Security.DomainKeys.Sign(MailBee.Mime.MailMessage,System.String[],System.Byte[],System.String)" /> example shows advanced usage
	/// of signing.</example>
	// Token: 0x02000104 RID: 260
	public class DomainKeys
	{
		/// <summary>
		/// Gets or sets whether the object will throw exceptions on errors.
		/// <seealso cref="P:MailBee.Security.DomainKeys.LastResult" />
		/// </summary>
		/// <value>
		/// <b>true</b> if the <see cref="T:MailBee.Security.DomainKeys" /> object will throw exceptions on errors; otherwise, <b>false</b>.
		/// The default value is <b>true</b>.
		/// </value>
		/// <remarks>
		/// If this property is set to <b>true</b> and an error occurs, an exception derived from <see cref="T:MailBee.MailBeeException" /> is thrown.
		/// Otherwise, the exception will not occur but the method which caused will report error (returning <b>false</b>, null reference, etc).
		/// Anyway, the code of the last occurred error will be contained in the <see cref="P:MailBee.Security.DomainKeys.LastResult" /> property. The list of
		/// all error codes is available in <see cref="T:MailBee.ErrorCodes" /> class overview.
		/// </remarks>
		/// <example>
		/// You can find examples of signing and verifying messages in <see cref="M:MailBee.Security.DomainKeys.Sign(MailBee.Mime.MailMessage,System.String[],System.String,System.Boolean,System.String)" /> and <see cref="M:MailBee.Security.DomainKeys.Verify(MailBee.Mime.MailMessage,MailBee.SmtpMail.Smtp)" /> topics.</example>
		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x00028B20 File Offset: 0x00027B20
		// (set) Token: 0x060008B6 RID: 2230 RVA: 0x00028B28 File Offset: 0x00027B28
		public bool ThrowExceptions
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
		/// Gets a numeric code of the last error.
		/// <seealso cref="T:MailBee.ErrorCodes" />
		/// <seealso cref="P:MailBee.Security.DomainKeys.ThrowExceptions" />
		/// </summary>
		/// <value>An integer value containing a numeric code of the last error. The default value is 0.</value>
		/// <remarks>The error code is one of constants defined in <see cref="T:MailBee.ErrorCodes" /> class.</remarks>
		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x00028B31 File Offset: 0x00027B31
		public int LastResult
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:MailBee.Security.DomainKeys" /> class.
		/// </summary>
		/// <remarks>This overload should not be used for web applications. ASP.NET web applications must use <see cref="M:MailBee.Security.DomainKeys.#ctor(System.Boolean)" /> overload.</remarks>
		// Token: 0x060008B8 RID: 2232 RVA: 0x00028B39 File Offset: 0x00027B39
		public DomainKeys()
		{
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:MailBee.Security.DomainKeys" /> class for use in web applications.
		/// </summary>
		/// <param name="isWebApp">Must be <b>true</b> if your application is a web (ASP.NET) application. Otherwise, <b>false</b>.</param>
		/// <remarks>Web applications use CryptoAPI in a different way. Thus, this overload allows you to specify if your code is
		/// a web application.</remarks>
		// Token: 0x060008B9 RID: 2233 RVA: 0x00028B48 File Offset: 0x00027B48
		public DomainKeys(bool isWebApp)
		{
			if (isWebApp)
			{
				this.e = new CspParameters();
				this.e.Flags = CspProviderFlags.UseMachineKeyStore;
			}
		}

		/// <summary>
		/// Signs a mail message with DomainKeys and DKIM signatures.
		/// </summary>
		/// <param name="msg">The mail message to be signed.</param>
		/// <param name="headersToSign">The array of the names of the headers to be included
		/// in the signature, or a null reference (<b>Nothing</b> in Visual Basic) if all the message
		/// headers should be included in the signature.</param>
		/// <param name="privateKeyStr">The contents or the filename of the DomainKeys/DKIM private key.</param>
		/// <param name="isFilename">If <b>true</b>, <paramref name="privateKeyStr" /> denotes the private key filename; otherwise, the contents.</param>
		/// <param name="selector">The prefix of the sub-domain serving DomainKeys/DKIM for the sender domain.</param>
		/// <returns>The signed mail message.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="msg" /> or <paramref name="privateKeyStr" /> or <paramref name="selector" /> is a null reference (<b>Nothing</b> in Visual Basic)
		/// or the message to be signed does not include the header specifying the sender (<i>Sender</i> or <i>From</i> header) or <paramref name="headersToSign" /> array (if not null) does not list the name of that header
		/// or the sender's e-mail address domain is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Security.DomainKeys.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To sign a message with DomainKeys/DKIM signatures, you must have a private key (for instance, you can create it with OpenSSL utility).</para>
		/// <para>The private key string (of file contents) looks like: <c>-----BEGIN RSA PRIVATE KEY-----Base64-encoded key-----END RSA PRIVATE KEY-----</c>. At least 1024-bit key length is recommended.</para>
		/// <para>The message to be signed must have <i>Sender</i> or <i>From</i> header and the e-mail address in that header must contain non-empty domain part.
		/// You can include all the headers into the signature (passing a null reference as
		/// <paramref name="headersToSign" /> value) so that any change in the headers the message originally had will make the signature invalid.
		/// Alternatively, you may include only certain headers into the signature (at least <i>Sender</i> or <i>From</i>) so that other headers can be changed. This is useful
		/// if the signature should not become invalid if you change some headers after the message has been signed. Typical case is when the mail server
		/// alters the headers of the signed message (changes <i>Date</i>, <i>Message-ID</i> or other headers).</para>
		/// <note>Be sure to enable <see cref="P:MailBee.Global.FipsMode" /> if the current system is FIPS-compliant.</note>
		/// </remarks>
		/// <example>
		/// This console sample composes a new mail message, signs it with DomainKeys/DKIM signatures
		/// (DomainKeys private key is taken from a file) and sends it out.
		/// <note>See <see cref="M:MailBee.Security.DomainKeys.Sign(MailBee.Mime.MailMessage,System.String[],System.String,System.Boolean,System.String)" /> example if you need to sign a message which may already contain
		/// <i>Date</i> or <i>Message-ID</i> headers which can be modified after the message gets sent (that sample contains alternative approach to the one
		/// listed in Remarks section).</note>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Security;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Compose a message.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.From.Email = "from@domain1.com";
		/// 		msg.To.Add("to@domain2.com");
		/// 		msg.Subject = "Hello";
		/// 		msg.BodyPlainText = "Hello, World!";
		///
		/// 		// We will send the message with this object.
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Sign the message and assign the signed message for sending.
		/// 		DomainKeys dk = new DomainKeys();
		/// 		mailer.Message = dk.Sign(msg, null, @"C:\Temp\rsa512.private", true, "dk");
		///
		/// 		// Send the message via SMTP server (authentication is used in this sample).
		/// 		mailer.SmtpServers.Add("mail.domain1.com", "from@domain1.com", "secret");
		/// 		mailer.Send();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Security
		/// Imports MailBee.SmtpMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Compose a message.
		/// 		Dim msg As New MailMessage
		/// 		msg.From.Email = "from@domain1.com"
		/// 		msg.To.Add("to@domain2.com")
		/// 		msg.Subject = "Hello"
		/// 		msg.BodyPlainText = "Hello, World!"
		///
		/// 		' We will send the message with this object.
		/// 		Dim mailer As New Smtp
		///
		/// 		' Sign the message and assign the signed message for sending.
		/// 		Dim dk As New DomainKeys
		/// 		mailer.Message = dk.Sign(msg, Nothing, "C:\Temp\rsa512.private", True, "dk")
		///
		/// 		' Send the message via SMTP server (authentication is used in this sample).
		/// 		mailer.SmtpServers.Add("mail.domain1.com", "from@domain1.com", "secret")
		/// 		mailer.Send()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x060008BA RID: 2234 RVA: 0x00028B71 File Offset: 0x00027B71
		public MailMessage Sign(MailMessage msg, string[] headersToSign, string privateKeyStr, bool isFilename, string selector)
		{
			return this.Sign(msg, headersToSign, privateKeyStr, isFilename, selector, DomainKeysTypes.Both);
		}

		/// <summary>
		/// Signs a mail message with DomainKeys and/or DKIM signatures.
		/// </summary>
		/// <param name="msg">The mail message to be signed.</param>
		/// <param name="headersToSign">The array of the names of the headers to be included
		/// in the signature, or a null reference (<b>Nothing</b> in Visual Basic) if all the message
		/// headers should be included in the signature.</param>
		/// <param name="privateKeyStr">The contents or the filename of the DomainKeys/DKIM private key.</param>
		/// <param name="isFilename">If <b>true</b>, <paramref name="privateKeyStr" /> denotes the private key filename; otherwise, the contents.</param>
		/// <param name="selector">The prefix of the sub-domain serving DomainKeys/DKIM for the sender domain.</param>
		/// <param name="dkTypes">Specifies which signatures to create (classic DK, newer DKIM, or both).</param>
		/// <returns>The signed mail message.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="msg" /> or <paramref name="privateKeyStr" /> or <paramref name="selector" /> is a null reference (<b>Nothing</b> in Visual Basic)
		/// or the message to be signed does not include the header specifying the sender (<i>Sender</i> or <i>From</i> or <i>X-Sender</i> header) or <paramref name="headersToSign" /> array (if not null) does not list the name of that header
		/// or the sender's e-mail address domain is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Security.DomainKeys.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This overload of <see cref="M:MailBee.Security.DomainKeys.Sign(MailBee.Mime.MailMessage,System.String[],System.String,System.Boolean,System.String)" /> allows you to select which methods to use
		/// (classic DK, newer DKIM, or both).
		/// <note>Be sure to enable <see cref="P:MailBee.Global.FipsMode" /> if the current system is FIPS-compliant.</note></remarks>
		// Token: 0x060008BB RID: 2235 RVA: 0x00028B81 File Offset: 0x00027B81
		public MailMessage Sign(MailMessage msg, string[] headersToSign, string privateKeyStr, bool isFilename, string selector, DomainKeysTypes dkTypes)
		{
			return this.a(msg, true, headersToSign, privateKeyStr, isFilename, selector, dkTypes);
		}

		/// <summary>
		/// Signs a mail message with DomainKeys and DKIM signatures.
		/// </summary>
		/// <param name="msg">The mail message to be signed.</param>
		/// <param name="headersToSign">The array of the names of the headers to be included
		/// in the signature, or a null reference (<b>Nothing</b> in Visual Basic) if all the message
		/// headers should be included in the signature.</param>
		/// <param name="privateKey">The binary contents of the DomainKeys/DKIM private key.</param>
		/// <param name="selector">The prefix of the sub-domain serving DomainKeys/DKIM for the sender domain.</param>
		/// <returns>The signed mail message.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="msg" /> or <paramref name="privateKey" /> or <paramref name="selector" /> is a null reference (<b>Nothing</b> in Visual Basic)
		/// or the message to be signed does not include the header specifying the sender (<i>Sender</i> or <i>From</i> or <i>X-Sender</i> header) or <paramref name="headersToSign" /> array (if not null) does not list the name of that header
		/// or the sender's e-mail address domain is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Security.DomainKeys.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This methods and its overloads are for advanced DomainKeys/DKIM signing. In most cases, you can choose
		/// <see cref="M:MailBee.Mime.MailMessage.DomainKeysSign(System.Boolean,System.String[],System.String,System.Boolean,System.String,MailBee.Security.DomainKeysTypes)" /> method which is easier to use (although not so flexible).
		/// Moreover, in ideal case it should be your your mail server's job to sign outgoing e-mails with DomainKeys/DKIM signatures. Use
		/// MailBee only if you cannot enable this feature on your mail server.</para>
		/// <para>To sign a message with DomainKeys/DKIM signatures, you must have a private key. For instance, you can create it with OpenSSL utility
		/// (see <see cref="T:MailBee.Security.DomainKeys" /> topic for more information). The key data is actually the bytes retrieved from base64 decoding of the key file.
		/// Thus, if you have a key file, you can directly use <see cref="M:MailBee.Security.DomainKeys.Sign(MailBee.Mime.MailMessage,System.String[],System.String,System.Boolean,System.String)" /> overload.</para>
		/// <note>When composing and sending a new message, no headers get changed after the message had been signed and the signature remains valid.
		/// See <see cref="M:MailBee.Security.DomainKeys.Sign(MailBee.Mime.MailMessage,System.String[],System.String,System.Boolean,System.String)" /> topic for a simple code sample.
		/// If you, however, sign an existing message (for instance, forwarding a message previously received from a POP3 server),
		/// then read the below on how to correctly create the signature.</note>
		/// <para>DK/DKIM standard requires the message to be signed must have <i>Sender</i> or <i>From</i> or <i>X-Sender</i> header and the e-mail address in that header must contain non-empty domain part.
		/// You can include all the headers into the signature (passing a null reference as <paramref name="headersToSign" /> value)
		/// so that any change in the headers the message originally had would make the signature invalid. In this case, you must set
		/// all the headers prior to signing the message and make sure MailBee won't change these headers during sending.</para>
		/// <para>Alternatively, you may include only certain headers into the signature (at least <i>Sender</i> or <i>From</i>)
		/// so that other headers can be changed. This is useful if you want to make sure the signature won't appear invalid
		/// when some headers get changed after the message has been signed. Typical case is when the mail server
		/// alters the headers of the signed message (changes <i>Date</i>, <i>Message-ID</i> or other headers).</para>
		/// <para>In other words, make sure that all headers listed in the signature have not changed their value after signing.
		/// To do this, either do not list these headers in the signature omitting them in <paramref name="headersToSign" /> array
		/// or add these headers to the message AFTER it has been signed. Adding new headers does not invalidate the signature, while changing
		/// the existing headers does.</para>
		/// <para>
		/// In the sample code to this topic, we take care of Date and Message-ID because we sign an existing message, not
		/// a new one. Thus, Date and Message-ID may already be present in the message being signed.
		/// Then, when MailBee sends the message, it by default sets Date and Message-ID to new values
		/// and this action makes the signature invalid. Four ways to prevent this:
		/// <list type="number">
		/// <item><description>Set Date and Message-ID manually BEFORE signing and suppress automatic
		/// setting of these values by MailBee during sending. The sample code to this topic uses this method.</description></item>
		/// <item><description>Simply clear Date and Message-ID prior to signing. This way, Date and Message-ID
		/// headers won't be included into the signature at all and thus automatic setting
		/// of these headers by MailBee during sending won't invalidate the signature. The recommended and the easiest method.</description></item>
		/// <item><description>Sign only certain headers of the message (using <paramref name="headersToSign" /> parameter).
		/// In this case, if Message-ID and Date headers are not included into the signature
		/// and you are free to modify them as you wish. Use this method if your mail server may change some headers
		/// and for some reason the message being signed already has these headers (i.e. you can't add them AFTER signing). </description></item>
		/// <item><description>Just suppress automatic setting of Message-ID and Date headers by MailBee
		/// during sending. In this case, the message being sent will retain the original
		/// Message-ID and Date values. This approach is not recommended because any e-mail ever sent
		/// should have unique Message-ID and having two messages with same Message-ID may
		/// cause some mail systems to think that such messages are duplicates.</description></item>
		/// </list>
		/// </para>
		/// <note>Be sure to enable <see cref="P:MailBee.Global.FipsMode" /> if the current system is FIPS-compliant.</note>
		/// </remarks>
		/// <example>
		/// This console sample loads a message from file, signs it with DomainKeys signature
		/// (DomainKeys private key is taken from a file), and sends it out. <i>Date</i> and <i>Message-ID</i>
		/// headers are assigned BEFORE signing because they may already exist in the loaded message and thus would be
		/// included in the signature. Later, when the message gets sent, they would be set automatically and thus the signature would become invalid.
		/// We overcome this by manual settings of these headers before signing and disabling their automatic setting at the moment of sending.
		/// <note>Alternatively, we could simply clear <i>Date</i> and <i>Message-ID</i> prior to signing to prevent inclusion of these headers into the signature.</note>
		/// <code lang="C#">
		/// using System;
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Security;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\msg.eml");
		///
		/// 		// Set new values of Date and Message-ID. These values will be included
		/// 		// into the signature.
		/// 		msg.Date = DateTime.Now;
		/// 		msg.SetUniqueMessageID(null);
		///
		/// 		// Here we load the private key from file only to demonstrate
		/// 		// how to use Sign method with binary array. We could simply use
		/// 		// another overload and pass a filename.
		/// 		byte[] privateKey = null;
		/// 		using (Stream stream = new FileStream(@"C:\Temp\private.der", FileMode.Open, FileAccess.Read))
		/// 		{
		/// 			privateKey = new byte[stream.Length];
		/// 			stream.Read(privateKey, 0, privateKey.Length);
		/// 		}
		///
		/// 		// We will send the message with this object.
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Sign the message and assign the signed message for sending.
		/// 		// We assume "dk" is sub-domain for which DomainKeys DNS record of the
		/// 		// sending domain is defined. I.e. if the sending domain is company.com
		/// 		// (email is sent from "someone@company.com"), then DNS records of
		/// 		// "dk._domainkey.company.com" domain must contain DomainKeys info.
		/// 		// "._domainkey." suffix is required by DomainKeys standard.
		/// 		DomainKeys dk = new DomainKeys();
		/// 		mailer.Message = dk.Sign(msg, null, privateKey, "dk");
		///
		/// 		// Suppress automatic setting of Date and Message-ID during sending.
		/// 		mailer.Message.Builder.SetDateOnSend = false;
		/// 		mailer.Message.Builder.SetMessageIDOnSend = false;
		///
		/// 		// Send the message via SMTP server (authentication is not used in this sample).
		/// 		mailer.SmtpServers.Add("mail.company.com");
		/// 		mailer.Send();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Security
		/// Imports MailBee.SmtpMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\msg.eml")
		///
		/// 		' Set new values of Date and Message-ID. These values will be included
		/// 		' into the signature.
		/// 		msg.Date = DateTime.Now
		/// 		msg.SetUniqueMessageID(Nothing)
		///
		/// 		' Here we load the private key from file only to demonstrate
		/// 		' how to use Sign method with binary array. We could simply use
		/// 		' another overload and pass a filename.
		/// 		Dim privateKey As Byte()
		/// 		Dim stream As stream
		/// 		Try
		/// 			stream = New FileStream("C:\Temp\private.der", FileMode.Open, FileAccess.Read)
		/// 			stream.Read(privateKey, 0, privateKey.Length)
		/// 		Finally
		/// 			If Not stream Is Nothing Then
		/// 				stream.Close()
		/// 			End If
		/// 		End Try
		///
		/// 		' We will send the message with this object.
		/// 		Dim mailer As New Smtp
		///
		/// 		' Sign the message and assign the signed message for sending.
		/// 		' We assume "dk" is sub-domain for which DomainKeys DNS record of the
		/// 		' sending domain is defined. I.e. if the sending domain is company.com
		/// 		' (email is sent from "someone@company.com"), then DNS records of
		/// 		' "dk._domainkey.company.com" domain must contain DomainKeys info.
		/// 		' "._domainkey." suffix is required by DomainKeys standard.
		/// 		Dim dk As New DomainKeys
		/// 		mailer.Message = dk.Sign(msg, Nothing, privateKey, "dk")
		///
		/// 		' Suppress automatic setting of Date and Message-ID during sending.
		/// 		mailer.Message.Builder.SetDateOnSend = False
		/// 		mailer.Message.Builder.SetMessageIDOnSend = False
		///
		/// 		' Send the message via SMTP server (authentication is not used in this sample).
		/// 		mailer.SmtpServers.Add("mail.company.com")
		/// 		mailer.Send()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x060008BC RID: 2236 RVA: 0x00028B93 File Offset: 0x00027B93
		public MailMessage Sign(MailMessage msg, string[] headersToSign, byte[] privateKey, string selector)
		{
			return this.Sign(msg, headersToSign, privateKey, selector, DomainKeysTypes.Both);
		}

		/// <summary>
		/// Signs a mail message with DomainKeys and/or DKIM signatures.
		/// </summary>
		/// <param name="msg">The mail message to be signed.</param>
		/// <param name="headersToSign">The array of the names of the headers to be included
		/// in the signature, or a null reference (<b>Nothing</b> in Visual Basic) if all the message
		/// headers should be included in the signature.</param>
		/// <param name="privateKey">The binary contents of the DomainKeys/DKIM private key.</param>
		/// <param name="selector">The prefix of the sub-domain serving DomainKeys/DKIM for the sender domain.</param>
		/// <param name="dkTypes">Specifies which signatures to create (classic DK, newer DKIM, or both).</param>
		/// <returns>The signed mail message.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="msg" /> or <paramref name="privateKey" /> or <paramref name="selector" /> is a null reference (<b>Nothing</b> in Visual Basic)
		/// or the message to be signed does not include the header specifying the sender (<i>Sender</i> or <i>From</i> or <i>X-Sender</i> header) or <paramref name="headersToSign" /> array (if not null) does not list the name of that header
		/// or the sender's e-mail address domain is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Security.DomainKeys.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This overload of <see cref="M:MailBee.Security.DomainKeys.Sign(MailBee.Mime.MailMessage,System.String[],System.Byte[],System.String)" /> allows you to select which methods to use
		/// (classic DK, newer DKIM, or both).
		/// <note>Be sure to enable <see cref="P:MailBee.Global.FipsMode" /> if the current system is FIPS-compliant.</note>
		/// </remarks>
		// Token: 0x060008BD RID: 2237 RVA: 0x00028BA1 File Offset: 0x00027BA1
		public MailMessage Sign(MailMessage msg, string[] headersToSign, byte[] privateKey, string selector, DomainKeysTypes dkTypes)
		{
			return this.a(msg, true, headersToSign, privateKey, selector, dkTypes);
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00028BB4 File Offset: 0x00027BB4
		internal MailMessage a(MailMessage A_0, bool A_1, string[] A_2, string A_3, bool A_4, string A_5, DomainKeysTypes A_6)
		{
			byte[] array = this.a(A_3, A_4);
			if (array == null)
			{
				return null;
			}
			return this.a(A_0, A_1, A_2, array, A_5, A_6);
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00028BE0 File Offset: 0x00027BE0
		internal MailMessage a(MailMessage A_0, bool A_1, string[] A_2, byte[] A_3, string A_4, DomainKeysTypes A_5)
		{
			global::a.j.ae ae = (((A_5 & DomainKeysTypes.DK) > (DomainKeysTypes)0) ? new global::a.j.ae(this.d, this.c) : null);
			global::a.j.al al = (((A_5 & DomainKeysTypes.DKIM) > (DomainKeysTypes)0) ? new global::a.j.al(this.d, this.c) : null);
			RSACryptoServiceProvider rsacryptoServiceProvider = null;
			if (ae != null)
			{
				ae.e = this.e;
				A_0 = ae.a(A_0, A_1, A_2, A_3, A_4, ref rsacryptoServiceProvider);
				if (A_0 == null)
				{
					this.d = ae.d;
					return null;
				}
			}
			if (al != null)
			{
				al.e = this.e;
				A_0 = al.a(A_0, A_1, A_2, A_3, A_4, ref rsacryptoServiceProvider);
				if (A_0 == null)
				{
					this.d = al.d;
					return null;
				}
			}
			return A_0;
		}

		/// <summary>
		/// Verifies the DomainKeys and DKIM signatures of the mail message.
		/// </summary>
		/// <param name="msg">The mail message to be verified.</param>
		/// <param name="dnsRequestor">The instance of <see cref="T:MailBee.SmtpMail.Smtp" /> class to be used for making DNS queries.</param>
		/// <returns>The result of the verification.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="msg" /> or <paramref name="dnsRequestor" /> is a null reference (<b>Nothing</b> in Visual Basic) or <paramref name="dnsRequestor" />.<see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Security.DomainKeys.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>In order to verify DomainKeys/DKIM signature of e-mails, this method has to make DNS queries
		/// to the DomainKeys server of the sender. MailBee uses <see cref="T:MailBee.SmtpMail.Smtp" /> class for this.
		/// Thus, you must have the appropriate license for <see cref="T:MailBee.SmtpMail.Smtp" /> component. Or, you can use <see cref="M:MailBee.Mime.MailMessage.DomainKeysVerify" />
		/// which is simpler to use and does not require <see cref="T:MailBee.SmtpMail.Smtp" /> license (but it's more limited in features).</para>
		/// <para>There is a chance your mail server may already check DomainKeys/DKIM signatures of incoming e-mails. If it's so, you
		/// should simply check extra headers which contain DomainKeys/DKIM checking results and get added by your mail server to the message.
		/// For instance, Gmail adds "Authentication-Results" header for that purpose.</para>
		/// <para>If your message has multiple DKIM signatures and you need to check them all, use <see cref="M:MailBee.Security.DomainKeys.Verify(MailBee.Mime.MailMessage,MailBee.SmtpMail.Smtp,MailBee.Mime.Header)" /> overload.</para>
		/// <note>This method may take significant time to execute because it needs to make a network operation - DNS query.
		/// Also, if there is a problem with the DNS server, it may fail (return <see cref="F:MailBee.Security.DomainKeysVerifyResult.DnsQueryFailed" />)
		/// even if the DomainKeys signature itself is correct. Also, if the message has both classic DomainKeys (DK) and newer DKIM signatures,
		/// the method will verify both of them to check if they match (this may double the execution time in case if DNS information for
		/// DK and DKIM records of the sending domain is different). If you wish to check only one type of DomainKeys
		/// signature, use <see cref="M:MailBee.Security.DomainKeys.Verify(MailBee.Mime.MailMessage,MailBee.SmtpMail.Smtp,MailBee.Security.DomainKeysTypes)" /> overload.</note>
		/// <para>This method is thread-safe: you can call <see cref="M:MailBee.Security.DomainKeys.Verify(MailBee.Mime.MailMessage,MailBee.SmtpMail.Smtp)" /> method for the same instance of <see cref="T:MailBee.Security.DomainKeys" /> class
		/// to speed up validating signatures of multiple e-mails. However, you should pass separate instance of
		/// <see cref="T:MailBee.SmtpMail.Smtp" /> class as <paramref name="dnsRequestor" /> value for each <see cref="M:MailBee.Security.DomainKeys.Verify(MailBee.Mime.MailMessage,MailBee.SmtpMail.Smtp)" /> method call.</para>
		/// <note>If the current system is FIPS-compliant and runs .NET 2.0/3.5 and the message contains only DKIM signature created using SHA256 algorithm,
		/// the method will return <see cref="F:MailBee.Security.DomainKeysVerifyResult.Sha256NotSupported" />
		/// or throw an exception if <see cref="P:MailBee.Security.DomainKeys.ThrowExceptions" /> is enabled.
		/// This can only occur with older .NET versions (before 4.0) because there was no FIPS-certified SHA256 implementation at that time.
		/// On a FIPS system, use MailBee.NET.dll for .NET 4.0+ to avoid these issues.
		/// All classic DK signatures and those DKIM signatures which use SHA1 algorithm are fully supported on all Windows platforms, including FIPS-compliant ones.
		/// You'll still need to enable <see cref="P:MailBee.Global.FipsMode" /> to use FIPS-compliant versions of security algorithms.</note>
		/// </remarks>
		/// <example>
		/// This sample loads an e-mail message from file, prepares <see cref="T:MailBee.SmtpMail.Smtp" /> object for making
		/// DNS queries and verifies that message.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Security;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file (we could also
		/// 		// get if from the mail server or elsewhere).
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\msg.eml");
		///
		/// 		// Prepare Smtp instance for making DNS queries.
		/// 		// We assume Smtp license key is already set in config file.
		/// 		Smtp mailer = new Smtp();
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		// Verify DomainKeys signature.
		/// 		DomainKeys dk = new DomainKeys();
		/// 		DomainKeysVerifyResult dkResult = dk.Verify(msg, mailer);
		/// 		Console.WriteLine(dkResult.ToString());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Security
		/// Imports MailBee.SmtpMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file (we could also
		/// 		' get if from the mail server or elsewhere).
		/// 		Dim msg As MailMessage = New MailMessage
		/// 		msg.LoadMessage("C:\Docs\msg.eml")
		///
		/// 		' Prepare Smtp instance for making DNS queries.
		/// 		' We assume Smtp license key is already set in config file.
		/// 		Dim mailer As Smtp = New Smtp
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		' Verify DomainKeys signature.
		/// 		Dim dk As DomainKeys = New DomainKeys
		/// 		Dim dkResult As DomainKeysVerifyResult = dk.Verify(msg, mailer)
		/// 		Console.WriteLine(dkResult.ToString())
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x060008C0 RID: 2240 RVA: 0x00028C8A File Offset: 0x00027C8A
		public DomainKeysVerifyResult Verify(MailMessage msg, Smtp dnsRequestor)
		{
			return this.Verify(msg, dnsRequestor, DomainKeysTypes.Both);
		}

		/// <summary>
		/// Verifies the DomainKeys and/or DKIM signatures of the mail message.
		/// </summary>
		/// <param name="msg">The mail message to be verified.</param>
		/// <param name="dnsRequestor">The instance of <see cref="T:MailBee.SmtpMail.Smtp" /> class to be used for making DNS queries.</param>
		/// <param name="dkTypes">Specifies which signatures to verify (classic DK, newer DKIM, or both).</param>
		/// <returns>The result of the verification.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="msg" /> or <paramref name="dnsRequestor" /> is a null reference (<b>Nothing</b> in Visual Basic) or
		/// <paramref name="dnsRequestor" />.<see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection is empty or
		/// <see cref="P:MailBee.Global.FipsMode" /> is enabled and DKIM verification is requested.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Security.DomainKeys.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This overload of <see cref="M:MailBee.Security.DomainKeys.Verify(MailBee.Mime.MailMessage,MailBee.SmtpMail.Smtp)" /> allows you to select which methods to use
		/// (classic DK, newer DKIM, or both).
		/// <note>If the current system is FIPS-compliant and runs .NET 2.0/3.5 and the message contains only DKIM signature created using SHA256 algorithm,
		/// the method will return <see cref="F:MailBee.Security.DomainKeysVerifyResult.Sha256NotSupported" />
		/// or throw an exception if <see cref="P:MailBee.Security.DomainKeys.ThrowExceptions" /> is enabled.
		/// This can only occur with older .NET versions (before 4.0) because there was no FIPS-certified SHA256 implementation at that time.
		/// On a FIPS system, use MailBee.NET.dll for &gt;NET 4.0+ to avoid these issues.
		/// All classic DK signatures and those DKIM signatures which use SHA1 algorithm are fully supported on all Windows platforms, including FIPS-compliant ones.
		/// You'll still need to enable <see cref="P:MailBee.Global.FipsMode" /> to use FIPS-compliant versions of security algorithms.</note>
		/// </remarks>
		// Token: 0x060008C1 RID: 2241 RVA: 0x00028C95 File Offset: 0x00027C95
		public DomainKeysVerifyResult Verify(MailMessage msg, Smtp dnsRequestor, DomainKeysTypes dkTypes)
		{
			return this.b(msg, dnsRequestor, dkTypes, null);
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00028CA4 File Offset: 0x00027CA4
		private DomainKeysVerifyResult b(MailMessage A_0, Smtp A_1, DomainKeysTypes A_2, Header A_3)
		{
			global::a.j.ae ae = (((A_2 & DomainKeysTypes.DK) > (DomainKeysTypes)0) ? new global::a.j.ae(this.d, this.c) : null);
			global::a.j.al al = (((A_2 & DomainKeysTypes.DKIM) > (DomainKeysTypes)0) ? new global::a.j.al(this.d, this.c) : null);
			DomainKeysVerifyResult domainKeysVerifyResult = DomainKeysVerifyResult.MessageNotSigned;
			DomainKeysVerifyResult domainKeysVerifyResult2 = DomainKeysVerifyResult.MessageNotSigned;
			if (ae != null)
			{
				domainKeysVerifyResult = ae.b(A_0, A_1, A_3);
			}
			if (al != null)
			{
				try
				{
					domainKeysVerifyResult2 = al.b(A_0, A_1, A_3);
				}
				catch (MailBeeDomainKeysException ex)
				{
					if (ex.InnerException is InvalidOperationException && domainKeysVerifyResult != DomainKeysVerifyResult.MessageNotSigned)
					{
						return domainKeysVerifyResult;
					}
					throw;
				}
			}
			return this.a(domainKeysVerifyResult, domainKeysVerifyResult2, ae, al);
		}

		/// <summary>
		/// Verifies the specified DomainKeys and/or DKIM signature of the mail message.
		/// </summary>
		/// <param name="msg">The mail message to be verified.</param>
		/// <param name="dnsRequestor">The instance of <see cref="T:MailBee.SmtpMail.Smtp" /> class to be used for making DNS queries.</param>
		/// <param name="dkHeader">The source message's DomainKey-Signature or DKIM-Signature to be verified.</param>
		/// <returns>The result of the verification.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="msg" /> or <paramref name="dnsRequestor" /> or <paramref name="dkHeader" /> is a null reference (<b>Nothing</b> in Visual Basic) or
		/// <paramref name="dnsRequestor" />.<see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection is empty or <see cref="P:MailBee.Global.FipsMode" /> is enabled and DKIM verification is requested.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Security.DomainKeys.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>
		/// This overload is useful if the message has multiple DKIM signatures and you want to verify them all.
		/// </para>
		/// <note>If the current system is FIPS-compliant and runs .NET 2.0/3.5 and the message contains only DKIM signature created using SHA256 algorithm,
		/// the method will return <see cref="F:MailBee.Security.DomainKeysVerifyResult.Sha256NotSupported" />
		/// or throw an exception if <see cref="P:MailBee.Security.DomainKeys.ThrowExceptions" /> is enabled.
		/// This can only occur with older .NET versions (before 4.0) because there was no FIPS-certified SHA256 implementation at that time.
		/// On a FIPS system, use MailBee.NET.dll for .NET 4.0+ to avoid these issues.
		/// All classic DK signatures and those DKIM signatures which use SHA1 algorithm are fully supported on all Windows platforms, including FIPS-compliant ones.
		/// You'll still need to enable <see cref="P:MailBee.Global.FipsMode" /> to use FIPS-compliant versions of security algorithms.</note>
		/// </remarks>
		/// <example>
		/// This sample loads an e-mail message from file, prepares <see cref="T:MailBee.SmtpMail.Smtp" /> object for making
		/// DNS queries and verifies all DKIM signatures in the message.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Security;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		///
		/// 		// Load the message from file (we could also
		/// 		// get if from the mail server or elsewhere).
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\msg.eml");
		///
		/// 		// Prepare Smtp instance for making DNS queries.
		/// 		// We assume Smtp license key is already set in config file.
		/// 		Smtp mailer = new Smtp();
		/// 		mailer.DnsServers.Autodetect();
		///
		/// 		DomainKeys dk = new DomainKeys();
		///
		/// 		// Get the collection of DKIM-Signature headers.
		/// 		HeaderCollection dkimHeaders = msg.Headers.Items("DKIM-Signature");
		/// 		if (dkimHeaders == null)
		/// 		{
		/// 			Console.WriteLine("Message has no DKIM signatures");
		/// 		}
		/// 		else
		/// 		{
		/// 			foreach (Header h in dkimHeaders)
		/// 			{
		/// 				// Verify each DKIM signature.
		/// 				DomainKeysVerifyResult dkResult = dk.Verify(msg, mailer, h);
		/// 				Console.WriteLine(dkResult.ToString());
		/// 			}
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Security
		/// Imports MailBee.SmtpMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file (we could also
		/// 		' get if from the mail server or elsewhere).
		/// 		Dim msg As MailMessage = New MailMessage
		/// 		msg.LoadMessage("C:\Docs\msg.eml")
		///
		/// 		' Prepare Smtp instance for making DNS queries.
		/// 		' We assume Smtp license key is already set in config file.
		/// 		Dim mailer As Smtp = New Smtp
		/// 		mailer.DnsServers.Autodetect()
		///
		/// 		Dim dk As DomainKeys = New DomainKeys
		///
		/// 		' Get the collection of DKIM-Signature headers.
		/// 		Dim dkimHeaders As HeaderCollection = msg.Headers.Items("DKIM-Signature")
		/// 		If dkimHeaders Is Nothing Then
		/// 			Console.WriteLine("Message has no DKIM signatures")
		/// 		Else
		/// 			For Each h As Header In dkimHeaders
		/// 				' Verify each DKIM signature.
		/// 				Dim dkResult As DomainKeysVerifyResult = dk.Verify(msg, mailer, h)
		/// 				Console.WriteLine(dkResult.ToString())
		/// 			Next
		/// 		End If
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x060008C3 RID: 2243 RVA: 0x00028D40 File Offset: 0x00027D40
		public DomainKeysVerifyResult Verify(MailMessage msg, Smtp dnsRequestor, Header dkHeader)
		{
			if (dkHeader == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			string text = dkHeader.Name.ToLower();
			if (text == "dkim-signature")
			{
				return this.b(msg, dnsRequestor, DomainKeysTypes.DKIM, dkHeader);
			}
			if (text == "domainkey-signature")
			{
				return this.b(msg, dnsRequestor, DomainKeysTypes.DK, dkHeader);
			}
			throw new MailBeeInvalidArgumentException(20);
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00028D9C File Offset: 0x00027D9C
		private DomainKeysVerifyResult a(DomainKeysVerifyResult A_0, DomainKeysVerifyResult A_1, global::a.j.ae A_2, global::a.j.al A_3)
		{
			if (A_0 == DomainKeysVerifyResult.MessageNotSigned && A_1 == DomainKeysVerifyResult.MessageNotSigned)
			{
				return DomainKeysVerifyResult.MessageNotSigned;
			}
			if (A_0 == DomainKeysVerifyResult.OK && A_1 == DomainKeysVerifyResult.OK)
			{
				return DomainKeysVerifyResult.OK;
			}
			if (A_2 != null && A_0 == DomainKeysVerifyResult.OK)
			{
				if (A_3 != null && A_1 != DomainKeysVerifyResult.MessageNotSigned && A_1 != DomainKeysVerifyResult.Sha256NotSupported)
				{
					return A_1;
				}
				return A_0;
			}
			else if (A_3 != null && A_1 == DomainKeysVerifyResult.OK)
			{
				if (A_2 != null && A_0 != DomainKeysVerifyResult.MessageNotSigned)
				{
					return A_0;
				}
				return A_1;
			}
			else
			{
				if (A_0 <= A_1)
				{
					return A_1;
				}
				return A_0;
			}
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00028DEC File Offset: 0x00027DEC
		internal byte[] a(string A_0, bool A_1)
		{
			byte[] array = null;
			if (A_1)
			{
				try
				{
					return this.f(A_0);
				}
				catch (MailBeeIOException)
				{
					this.d = 30;
					if (this.c)
					{
						throw;
					}
					return null;
				}
			}
			array = this.d(A_0);
			if (array == null)
			{
				this.d = 1130;
				if (this.c)
				{
					throw new MailBeeDomainKeysException(this.d);
				}
				return null;
			}
			return array;
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x00028E60 File Offset: 0x00027E60
		internal global::a.i.j a(Smtp A_0, string A_1, string A_2)
		{
			string[] txtData = A_0.GetTxtData(string.Format("{0}._domainkey.{1}", A_1, A_2));
			for (int i = 0; i < txtData.Length; i++)
			{
				if (txtData[i].IndexOf("\n") > -1)
				{
					txtData[i] = txtData[i].Replace("\n", " ");
				}
			}
			if (txtData != null && txtData.Length != 0)
			{
				return global::a.i.j.a(string.Join(string.Empty, txtData));
			}
			return null;
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x00028ED0 File Offset: 0x00027ED0
		internal HeaderCollection a(HeaderCollection A_0, string A_1)
		{
			HeaderCollection headerCollection = new HeaderCollection();
			int num = A_0.Count - 1;
			while (num >= 0 && string.Compare(A_0[num].Name, A_1, true) != 0)
			{
				headerCollection.a(0, A_0[num]);
				num--;
			}
			return headerCollection;
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x00028F1C File Offset: 0x00027F1C
		internal string c(string A_0)
		{
			if (A_0.StartsWith("rsa-"))
			{
				string text = A_0.Substring(4).ToLower();
				if (text == "sha1" || text == "sha256")
				{
					return text;
				}
			}
			return null;
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x00028F60 File Offset: 0x00027F60
		internal HashAlgorithm e(string A_0)
		{
			HashAlgorithm hashAlgorithm = null;
			if (!(A_0 == "sha1"))
			{
				if (!(A_0 == "sha256"))
				{
					return hashAlgorithm;
				}
			}
			else
			{
				if (Global.FipsMode)
				{
					return new SHA1CryptoServiceProvider();
				}
				try
				{
					return new SHA1Managed();
				}
				catch (InvalidOperationException)
				{
					return new SHA1CryptoServiceProvider();
				}
			}
			if (Global.FipsMode)
			{
				hashAlgorithm = new SHA256CryptoServiceProvider();
			}
			else
			{
				try
				{
					hashAlgorithm = new SHA256Managed();
				}
				catch (InvalidOperationException)
				{
					hashAlgorithm = new SHA256CryptoServiceProvider();
				}
			}
			return hashAlgorithm;
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x00028FEC File Offset: 0x00027FEC
		internal byte[] a(HashAlgorithm A_0, string A_1)
		{
			return this.a(A_0, A_1, Encoding.GetEncoding(1252));
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00029000 File Offset: 0x00028000
		internal byte[] a(HashAlgorithm A_0, string A_1, Encoding A_2)
		{
			byte[] bytes = A_2.GetBytes(A_1);
			return A_0.ComputeHash(bytes);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0002901C File Offset: 0x0002801C
		internal bool a(RSACryptoServiceProvider A_0, byte[] A_1, byte[] A_2, string A_3, byte[] A_4)
		{
			bool flag = false;
			if (A_3.StartsWith("rsa-") && A_3.Length > 4)
			{
				string text = CryptoConfig.MapNameToOID(A_3.Substring(4).ToUpper());
				if (text == null)
				{
					return false;
				}
				flag = A_0.VerifyHash(A_2, text, A_1);
			}
			return flag;
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00029068 File Offset: 0x00028068
		internal static RSACryptoServiceProvider b(byte[] A_0)
		{
			byte[] array = new byte[]
			{
				48, 13, 6, 9, 42, 134, 72, 134, 247, 13,
				1, 1, 1, 5, 0
			};
			new byte[15];
			BinaryReader binaryReader = new BinaryReader(new MemoryStream(A_0));
			RSACryptoServiceProvider rsacryptoServiceProvider;
			try
			{
				ushort num = binaryReader.ReadUInt16();
				if (num == 33072)
				{
					binaryReader.ReadByte();
				}
				else if (num == 33328)
				{
					binaryReader.ReadInt16();
				}
				else if (num != 31792 && num != 23600 && num != 19504)
				{
					return null;
				}
				if (!DomainKeys.a(binaryReader.ReadBytes(15), array))
				{
					rsacryptoServiceProvider = null;
				}
				else
				{
					num = binaryReader.ReadUInt16();
					if (num == 33027)
					{
						binaryReader.ReadByte();
					}
					else if (num == 33283)
					{
						binaryReader.ReadInt16();
					}
					else if (num != 27395 && num != 19203 && num != 15107)
					{
						return null;
					}
					if (binaryReader.ReadByte() != 0)
					{
						rsacryptoServiceProvider = null;
					}
					else
					{
						num = binaryReader.ReadUInt16();
						if (num == 33072)
						{
							binaryReader.ReadByte();
						}
						else if (num == 33328)
						{
							binaryReader.ReadInt16();
						}
						else if (num != 26672 && num != 18480 && num != 14384)
						{
							return null;
						}
						num = binaryReader.ReadUInt16();
						byte b = 0;
						byte b2;
						if (num == 33026)
						{
							b2 = binaryReader.ReadByte();
						}
						else if (num == 33282)
						{
							b = binaryReader.ReadByte();
							b2 = binaryReader.ReadByte();
						}
						else if (num == 24834)
						{
							b2 = 96;
						}
						else if (num == 16642)
						{
							b2 = 64;
						}
						else
						{
							if (num != 12546)
							{
								return null;
							}
							b2 = 48;
						}
						byte[] array2 = new byte[4];
						array2[0] = b2;
						array2[1] = b;
						int num2 = BitConverter.ToInt32(array2, 0);
						if (binaryReader.PeekChar() == 0)
						{
							binaryReader.ReadByte();
							if (num != 24834 && num != 16642 && num != 12546)
							{
								num2--;
							}
						}
						byte[] array3 = binaryReader.ReadBytes(num2);
						if (binaryReader.ReadByte() != 2)
						{
							rsacryptoServiceProvider = null;
						}
						else
						{
							int num3 = (int)binaryReader.ReadByte();
							byte[] array4 = binaryReader.ReadBytes(num3);
							RSACryptoServiceProvider rsacryptoServiceProvider2 = new RSACryptoServiceProvider();
							rsacryptoServiceProvider2.ImportParameters(new RSAParameters
							{
								Modulus = array3,
								Exponent = array4
							});
							rsacryptoServiceProvider = rsacryptoServiceProvider2;
						}
					}
				}
			}
			catch (Exception)
			{
				rsacryptoServiceProvider = null;
			}
			finally
			{
				binaryReader.Close();
			}
			return rsacryptoServiceProvider;
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x000292E4 File Offset: 0x000282E4
		internal RSACryptoServiceProvider c(byte[] A_0)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider;
			using (MemoryStream memoryStream = new MemoryStream(A_0))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					try
					{
						ushort num = binaryReader.ReadUInt16();
						if (num == 33072)
						{
							binaryReader.ReadByte();
						}
						else
						{
							if (num != 33328)
							{
								return null;
							}
							binaryReader.ReadInt16();
						}
						num = binaryReader.ReadUInt16();
						if (num != 258)
						{
							rsacryptoServiceProvider = null;
						}
						else if (binaryReader.ReadByte() != 0)
						{
							rsacryptoServiceProvider = null;
						}
						else
						{
							int num2 = DomainKeys.a(binaryReader);
							byte[] array = binaryReader.ReadBytes(num2);
							num2 = DomainKeys.a(binaryReader);
							byte[] array2 = binaryReader.ReadBytes(num2);
							num2 = DomainKeys.a(binaryReader);
							byte[] array3 = binaryReader.ReadBytes(num2);
							num2 = DomainKeys.a(binaryReader);
							byte[] array4 = binaryReader.ReadBytes(num2);
							num2 = DomainKeys.a(binaryReader);
							byte[] array5 = binaryReader.ReadBytes(num2);
							num2 = DomainKeys.a(binaryReader);
							byte[] array6 = binaryReader.ReadBytes(num2);
							num2 = DomainKeys.a(binaryReader);
							byte[] array7 = binaryReader.ReadBytes(num2);
							num2 = DomainKeys.a(binaryReader);
							byte[] array8 = binaryReader.ReadBytes(num2);
							RSACryptoServiceProvider rsacryptoServiceProvider2;
							if (this.e != null)
							{
								rsacryptoServiceProvider2 = new RSACryptoServiceProvider(this.e);
							}
							else
							{
								rsacryptoServiceProvider2 = new RSACryptoServiceProvider();
							}
							rsacryptoServiceProvider2.ImportParameters(new RSAParameters
							{
								Modulus = this.a(array),
								Exponent = array2,
								D = this.a(array3),
								P = this.a(array4),
								Q = this.a(array5),
								DP = this.a(array6),
								DQ = this.a(array7),
								InverseQ = this.a(array8)
							});
							rsacryptoServiceProvider = rsacryptoServiceProvider2;
						}
					}
					catch (IOException ex)
					{
						throw new MailBeeDomainKeysException(35, ex);
					}
				}
			}
			return rsacryptoServiceProvider;
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x00029520 File Offset: 0x00028520
		private byte[] a(byte[] A_0)
		{
			if (A_0.Length % 4 > 0)
			{
				int num = 4 - A_0.Length % 4;
				byte[] array = new byte[A_0.Length + num];
				for (int i = 0; i < num; i++)
				{
					array[i] = 0;
				}
				Buffer.BlockCopy(A_0, 0, array, num, A_0.Length);
				return array;
			}
			return A_0;
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00029568 File Offset: 0x00028568
		private static int a(BinaryReader A_0)
		{
			byte b = A_0.ReadByte();
			if (b != 2)
			{
				return 0;
			}
			b = A_0.ReadByte();
			int num;
			if (b == 129)
			{
				num = (int)A_0.ReadByte();
			}
			else if (b == 130)
			{
				byte b2 = A_0.ReadByte();
				byte b3 = A_0.ReadByte();
				byte[] array = new byte[4];
				array[0] = b3;
				array[1] = b2;
				num = BitConverter.ToInt32(array, 0);
			}
			else
			{
				num = (int)b;
			}
			long num2 = A_0.BaseStream.Position;
			byte b4 = A_0.ReadByte();
			A_0.BaseStream.Position = num2;
			while (b4 == 0)
			{
				A_0.ReadByte();
				num--;
				num2 = A_0.BaseStream.Position;
				b4 = A_0.ReadByte();
				A_0.BaseStream.Position = num2;
			}
			return num;
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x00029628 File Offset: 0x00028628
		private static bool a(byte[] A_0, byte[] A_1)
		{
			if (A_0.Length != A_1.Length)
			{
				return false;
			}
			int num = 0;
			for (int i = 0; i < A_0.Length; i++)
			{
				if (A_0[i] != A_1[num])
				{
					return false;
				}
				num++;
			}
			return true;
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x00029660 File Offset: 0x00028660
		internal byte[] f(string A_0)
		{
			byte[] array = global::a.ap.e(A_0);
			return this.d(Encoding.ASCII.GetString(array, 0, array.Length));
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0002968C File Offset: 0x0002868C
		internal byte[] d(string A_0)
		{
			A_0 = A_0.Trim();
			if (A_0.StartsWith("-----BEGIN RSA PRIVATE KEY-----") && A_0.EndsWith("-----END RSA PRIVATE KEY-----"))
			{
				string text = A_0.Substring("-----BEGIN RSA PRIVATE KEY-----".Length, A_0.Length - ("-----END RSA PRIVATE KEY-----".Length + "-----BEGIN RSA PRIVATE KEY-----".Length));
				text = text.Trim();
				try
				{
					return global::a.i.h.b(Encoding.ASCII.GetBytes(text));
				}
				catch (FormatException)
				{
				}
			}
			return null;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Security.DomainKeys.Verify(MailBee.Mime.MailMessage,MailBee.SmtpMail.Smtp)" />.
		/// </summary>
		/// <param name="msg">The mail message to be verified.</param>
		/// <param name="dnsRequestor">The instance of <see cref="T:MailBee.SmtpMail.Smtp" /> class to be used for making DNS queries.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is the result of the verification.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="msg" /> or <paramref name="dnsRequestor" /> is a null reference (<b>Nothing</b> in Visual Basic) or <paramref name="dnsRequestor" />.<see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Security.DomainKeys.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x060008D4 RID: 2260 RVA: 0x00029718 File Offset: 0x00028718
		public Task<DomainKeysVerifyResult> VerifyAsync(MailMessage msg, Smtp dnsRequestor)
		{
			return this.VerifyAsync(msg, dnsRequestor, DomainKeysTypes.Both);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Security.DomainKeys.Verify(MailBee.Mime.MailMessage,MailBee.SmtpMail.Smtp,MailBee.Security.DomainKeysTypes)" />.
		/// </summary>
		/// <param name="msg">The mail message to be verified.</param>
		/// <param name="dnsRequestor">The instance of <see cref="T:MailBee.SmtpMail.Smtp" /> class to be used for making DNS queries.</param>
		/// <param name="dkTypes">Specifies which signatures to verify (classic DK, newer DKIM, or both).</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is the result of the verification.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="msg" /> or <paramref name="dnsRequestor" /> is a null reference (<b>Nothing</b> in Visual Basic) or
		/// <paramref name="dnsRequestor" />.<see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection is empty or
		/// <see cref="P:MailBee.Global.FipsMode" /> is enabled and DKIM verification is requested.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Security.DomainKeys.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x060008D5 RID: 2261 RVA: 0x00029723 File Offset: 0x00028723
		public Task<DomainKeysVerifyResult> VerifyAsync(MailMessage msg, Smtp dnsRequestor, DomainKeysTypes dkTypes)
		{
			return this.a(msg, dnsRequestor, dkTypes, null);
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x00029730 File Offset: 0x00028730
		private Task<DomainKeysVerifyResult> a(MailMessage A_0, Smtp A_1, DomainKeysTypes A_2, Header A_3)
		{
			DomainKeys.b b;
			b.d = this;
			b.e = A_0;
			b.f = A_1;
			b.c = A_2;
			b.g = A_3;
			b.b = AsyncTaskMethodBuilder<DomainKeysVerifyResult>.Create();
			b.a = -1;
			AsyncTaskMethodBuilder<DomainKeysVerifyResult> asyncTaskMethodBuilder = b.b;
			asyncTaskMethodBuilder.Start<DomainKeys.b>(ref b);
			return b.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Security.DomainKeys.Verify(MailBee.Mime.MailMessage,MailBee.SmtpMail.Smtp,MailBee.Mime.Header)" />.
		/// </summary>
		/// <param name="msg">The mail message to be verified.</param>
		/// <param name="dnsRequestor">The instance of <see cref="T:MailBee.SmtpMail.Smtp" /> class to be used for making DNS queries.</param>
		/// <param name="dkHeader">The source message's DomainKey-Signature or DKIM-Signature to be verified.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is the result of the verification.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="msg" /> or <paramref name="dnsRequestor" /> is a null reference (<b>Nothing</b> in Visual Basic) or
		/// <paramref name="dnsRequestor" />.<see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection is empty or
		/// <see cref="P:MailBee.Global.FipsMode" /> is enabled and DKIM verification is requested.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Security.DomainKeys.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x060008D7 RID: 2263 RVA: 0x00029798 File Offset: 0x00028798
		public Task<DomainKeysVerifyResult> VerifyAsync(MailMessage msg, Smtp dnsRequestor, Header dkHeader)
		{
			if (dkHeader == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			string text = dkHeader.Name.ToLower();
			if (text == "dkim-signature")
			{
				return this.a(msg, dnsRequestor, DomainKeysTypes.DKIM, dkHeader);
			}
			if (text == "domainkey-signature")
			{
				return this.a(msg, dnsRequestor, DomainKeysTypes.DK, dkHeader);
			}
			throw new MailBeeInvalidArgumentException(20);
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x000297F4 File Offset: 0x000287F4
		internal Task<global::a.i.j> b(Smtp A_0, string A_1, string A_2)
		{
			DomainKeys.a a;
			a.c = A_0;
			a.d = A_1;
			a.e = A_2;
			a.b = AsyncTaskMethodBuilder<global::a.i.j>.Create();
			a.a = -1;
			AsyncTaskMethodBuilder<global::a.i.j> asyncTaskMethodBuilder = a.b;
			asyncTaskMethodBuilder.Start<DomainKeys.a>(ref a);
			return a.b.Task;
		}

		// Token: 0x040006ED RID: 1773
		private const string a = "-----BEGIN RSA PRIVATE KEY-----";

		// Token: 0x040006EE RID: 1774
		private const string b = "-----END RSA PRIVATE KEY-----";

		// Token: 0x040006EF RID: 1775
		internal bool c = true;

		// Token: 0x040006F0 RID: 1776
		internal int d;

		// Token: 0x040006F1 RID: 1777
		internal CspParameters e;
	}
}
