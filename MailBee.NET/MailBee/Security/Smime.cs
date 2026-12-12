using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography.Pkcs;
using a.d;
using a.i;
using a.j;
using MailBee.Mime;

namespace MailBee.Security
{
	/// <summary>
	/// Provides properties and methods for encrypting, decrypting, signing and verifying e-mail messages.
	/// </summary>
	/// <remarks>Using this class, you can perform the following operations with e-mail messages:
	/// <list type="bullet">
	/// <item><description>Encrypt or decrypt e-mails</description></item>
	/// <item><description>Sign e-mails with a digital signature</description></item>
	/// <item><description>Verify signatures of e-mails</description></item>
	/// </list>
	/// <para>The class by default uses FIPS compliant algorithms: RSA DES for encryption and SHA1 for signing.</para>
	/// <note>To use this class, make sure MailBee.NET Security is licensed (MailBee.NET Objects full bundle does include the license).</note>
	/// </remarks>
	/// <example>
	/// This sample retrieves the last e-mail from the specified POP3 account,
	/// decrypts it if it's encrypted and verifies its signature if any. Then, it prints
	/// the plain-text version of the message to the console.
	/// <code lang="C#">
	/// // To use the code below, import these namespaces at the top of your code
	/// using System;
	/// using MailBee;
	/// using MailBee.Pop3Mail;
	/// using MailBee.Mime;
	/// using MailBee.Security;
	///
	/// Smime objSmime = new Smime();
	/// Pop3 pop = new Pop3();
	/// pop.Connect("server", 110, true);
	/// pop.Login("login", "password");
	/// MailMessage msg = pop.DownloadEntireMessage(pop.InboxMessageCount);
	/// pop.Disconnect();
	///
	/// try
	/// {
	/// 	if (msg.IsEncrypted)
	/// 	{
	/// 		SmimeResult smResult = objSmime.DecryptAndVerify(msg, MessageVerificationFlags.All);
	/// 		if (smResult.VerificationResult &gt; 0)
	/// 		{
	/// 			Console.WriteLine("Verification failed");
	/// 		}
	/// 		else if (smResult.DecryptedMessage != null)
	/// 		{
	/// 			Console.WriteLine(smResult.DecryptedMessage.BodyPlainText);
	/// 		}
	/// 	}
	/// }
	/// catch (MailBeeException ex)
	/// {
	/// 	Console.WriteLine(ex.Message);
	/// }
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import these namespaces at the top of your code.
	/// Imports MailBee
	/// Imports MailBee.Pop3Mail
	/// Imports MailBee.Mime
	/// Imports MailBee.Security
	///
	/// Dim objSmime As Smime = New Smime
	/// Dim pop As Pop3 = New Pop3
	/// pop.Connect("server", 110, True)
	/// pop.Login("login", "password")
	/// Dim msg As MailMessage = pop.DownloadEntireMessage(pop.InboxMessageCount)
	/// pop.Disconnect()
	///
	/// Try
	/// 	If (msg.IsEncrypted) Then
	/// 		Dim smResult As SmimeResult = objSmime.DecryptAndVerify(msg, MessageVerificationFlags.All)
	/// 		If (smResult.VerificationResult &gt; 0) Then
	/// 			Console.WriteLine("Verification failed")
	/// 		ElseIf (Not IsNothing(smResult.DecryptedMessage)) Then
	/// 			Console.WriteLine(smResult.DecryptedMessage.BodyPlainText)
	/// 		End If
	/// 	End If
	/// Catch ex As MailBeeException
	/// 	Console.WriteLine(ex.Message)
	/// End Try
	/// </code>
	/// </example>
	// Token: 0x02000119 RID: 281
	public class Smime
	{
		/// <summary>
		/// Gets or sets if <see cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" /> or <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" /> methods should also populate <see cref="P:MailBee.Security.SmimeResult.SignedCmsResult" /> property.
		/// </summary>
		/// <value>If <b>true</b>, MailBee will populate <see cref="P:MailBee.Security.SmimeResult.SignedCmsResult" /> property with <see cref="T:System.Security.Cryptography.Pkcs.SignedCms" /> object in <see cref="T:MailBee.Security.SmimeResult" /> object
		/// returned by methods capable of message signature verification in case if the message does have signature. If <b>false</b>, <see cref="P:MailBee.Security.SmimeResult.SignedCmsResult" /> property
		/// will always remain a null reference (<b>Nothing</b> in Visual Basic). The default value is <b>false</b>.</value>
		/// <remarks>Instantiating <see cref="T:System.Security.Cryptography.Pkcs.SignedCms" /> object is an expensive operation so you should set this property to <b>true</b> only if you need the S/MIME message info which is not
		/// otherwise returned by other properties of <see cref="T:MailBee.Security.SmimeResult" /> class.</remarks>
		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x0002A198 File Offset: 0x00029198
		// (set) Token: 0x06000926 RID: 2342 RVA: 0x0002A1A0 File Offset: 0x000291A0
		public bool SetSignedCmsOnVerify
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

		/// <summary>
		/// Gets or sets if <see cref="M:MailBee.Security.Smime.Decrypt(MailBee.Mime.MailMessage)" /> or <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" /> methods should also populate <see cref="P:MailBee.Security.SmimeResult.EnvelopedCmsResult" /> property.
		/// </summary>
		/// <value>If <b>true</b>, MailBee will populate <see cref="P:MailBee.Security.SmimeResult.EnvelopedCmsResult" /> property with <see cref="T:System.Security.Cryptography.Pkcs.EnvelopedCms" /> object in <see cref="T:MailBee.Security.SmimeResult" /> object
		/// returned by methods capable of message signature verification in case if the message is encrypted. If <b>false</b>, <see cref="P:MailBee.Security.SmimeResult.EnvelopedCmsResult" /> property
		/// will always remain a null reference (<b>Nothing</b> in Visual Basic). The default value is <b>false</b>.</value>
		/// <remarks>Instantiating <see cref="T:System.Security.Cryptography.Pkcs.EnvelopedCms" /> object is an expensive operation so you should set this property to <b>true</b> only if you need the S/MIME message info which is not
		/// otherwise returned by other properties of <see cref="T:MailBee.Security.SmimeResult" /> class.</remarks>
		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x0002A1A9 File Offset: 0x000291A9
		// (set) Token: 0x06000928 RID: 2344 RVA: 0x0002A1B1 File Offset: 0x000291B1
		public bool SetEnvelopedCmsOnDecrypt
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		/// <summary>
		/// Creates an instance of <see cref="T:MailBee.Security.Smime" /> class.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET Security Powerup not licensed.</exception>
		/// <remarks>This overload requires the license key be already set (such as with <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property,
		/// app.config, web.config, or in Windows registry).</remarks>
		/// <overloads>Creates an instance of <see cref="T:MailBee.Security.Smime" /> class.</overloads>
		// Token: 0x06000929 RID: 2345 RVA: 0x0002A1BA File Offset: 0x000291BA
		public Smime()
			: this(null)
		{
		}

		/// <summary>
		/// Creates and unlocks an instance of <see cref="T:MailBee.Security.Smime" /> class.
		/// </summary>
		/// <param name="licenseKey">The license key. Can be a null reference (<b>Nothing</b> in Visual Basic) in case
		/// if the product is already unlocked (the license key was specified in app.config, web.config, Windows registry, or
		/// in <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property).</param>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET Security Powerup not licensed and the supplied license key is invalid.</exception>
		// Token: 0x0600092A RID: 2346 RVA: 0x0002A1C4 File Offset: 0x000291C4
		public Smime(string licenseKey)
		{
			if (Powerup.License == null)
			{
				Powerup.a(licenseKey);
			}
			if (!Powerup.License.d())
			{
				throw new MailBeeLicenseException(Powerup.License, typeof(Powerup));
			}
			this.ResetToDefaults();
		}

		/// <summary>
		/// Gets or sets the CSP to be used for cryptographic operations.
		/// <seealso cref="T:MailBee.Security.CryptoServiceProvider" />
		/// <seealso cref="M:MailBee.Security.Smime.ResetToDefaults" />
		/// </summary>
		/// <value>A reference to <see cref="T:MailBee.Security.CryptoServiceProvider" /> object representing the CSP to be used for cryptographic operations.
		/// The default CSP is <see cref="F:MailBee.Security.CryptoServiceProvider.Base" />.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>This property is for advanced use. Most applications do not need to change the default CSP.</remarks>
		/// <example>The example is available in <see cref="T:MailBee.Security.CryptoServiceProvider" /> topic.</example>
		// Token: 0x170002CE RID: 718
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x0002A213 File Offset: 0x00029213
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x0002A21B File Offset: 0x0002921B
		public CryptoServiceProvider Provider
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.a = value;
			}
		}

		/// <summary>
		/// Gets or sets the algorithm to use for encrypting messages.
		/// <seealso cref="P:MailBee.Security.Smime.HashAlgorithm" />
		/// <seealso cref="M:MailBee.Security.Smime.Encrypt(MailBee.Mime.MailMessage,MailBee.Security.CertificateCollection)" />
		/// </summary>
		/// <value>A reference to <see cref="T:MailBee.Security.Algorithm" /> object representing the algorithm to be used for encrypting messages.
		/// The default algorithm is RSA DES (szOID_RSA_DES_EDE3_CBC).</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>Usually, there is no need to change the default value of this property.</para>
		/// <para>In order to set this property, the developer can get <see cref="T:MailBee.Security.Algorithm" /> instance using <see cref="M:MailBee.Security.Algorithm.CreateInstanceByOid(System.String)" />
		/// or <see cref="M:MailBee.Security.Algorithm.CreateInstanceById(System.Int32)" /> methods.</para>
		/// </remarks>
		/// <example>This sample sets DES encryption algorithm if it's supported by the operating system.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespace at the top of your code
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smime objSmime = new Smime();
		/// Algorithm[] algs = objSmime.Provider.GetSupportedAlgorithms();
		/// Algorithm algDes = null;
		///
		/// // Iterate through all encryption algorithms supported by CSP
		/// foreach (Algorithm alg in algs)
		/// {
		/// 	if (alg.Name.ToLower() == "des")
		/// 	{
		/// 		algDes = alg;
		/// 		break;
		/// 	}
		/// }
		/// if (algDes != null)
		/// {
		/// 	objSmime.EncryptionAlgorithm = algDes;
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim objSmime As Smime = New Smime
		/// Dim algs() As Algorithm = objSmime.Provider.GetSupportedAlgorithms()
		/// Dim algDes As Algorithm = Nothing
		///
		/// ' Iterate through all encryption algorithms supported by CSP
		/// For Each alg As Algorithm In algs
		/// 	If (alg.Name.ToLower() = "des") Then
		/// 		algDes = alg
		/// 		Exit For
		/// 	End If
		/// Next
		/// If (Not IsNothing(algDes)) Then
		/// 	objSmime.EncryptionAlgorithm = algDes
		/// End If
		/// </code>
		/// </example>
		// Token: 0x170002CF RID: 719
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0002A22F File Offset: 0x0002922F
		// (set) Token: 0x0600092E RID: 2350 RVA: 0x0002A237 File Offset: 0x00029237
		public Algorithm EncryptionAlgorithm
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.b = value;
			}
		}

		/// <summary>
		/// Gets or sets the hash algorithm to use for signing messages with a digital signature.
		/// <seealso cref="M:MailBee.Security.Smime.Sign(MailBee.Mime.MailMessage,MailBee.Security.Certificate)" />
		/// </summary>
		/// <value>A reference to <see cref="T:MailBee.Security.Algorithm" /> object representing the hash algorithm to be used for signing messages.
		/// The default algorithm is SHA1.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>Usually, there is no need to change the default value of this property.</para>
		/// <para>In order to set this property, the developer can get <see cref="T:MailBee.Security.Algorithm" /> instance using <see cref="M:MailBee.Security.Algorithm.CreateInstanceByOid(System.String)" />
		/// or <see cref="M:MailBee.Security.Algorithm.CreateInstanceById(System.Int32)" /> methods.</para>
		/// </remarks>
		/// <example>This sample sets MD5 hash algorithm if it's supported by the operating system.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespace at the top of your code
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// Smime objSmime = new Smime();
		/// Algorithm[] algs = objSmime.Provider.GetSupportedAlgorithms();
		/// Algorithm algHash = null;
		///
		/// // Iterate through all hash algorithms supported by OS
		/// foreach (Algorithm alg in algs)
		/// {
		/// 	if (alg.Name.ToLower() == "md5")
		/// 	{
		/// 		algHash = alg;
		/// 		break;
		/// 	}
		/// }
		/// if (algHash != null)
		/// {
		/// 	objSmime.HashAlgorithm = algHash;
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim objSmime As Smime = New Smime
		/// Dim algs() As Algorithm = objSmime.Provider.GetSupportedAlgorithms()
		/// Dim algHash As Algorithm = Nothing
		///
		/// ' Iterate through all hash algorithms supported by OS
		/// For Each alg As Algorithm In algs
		/// 	If (alg.Name.ToLower() = "md5") Then
		/// 		algHash = alg
		/// 		Exit For
		/// 	End If
		/// Next
		/// If (Not IsNothing(algHash)) Then
		/// 	objSmime.HashAlgorithm = algHash
		/// End If
		/// </code>
		/// </example>
		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x0002A24B File Offset: 0x0002924B
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x0002A253 File Offset: 0x00029253
		public Algorithm HashAlgorithm
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.c = value;
			}
		}

		/// <summary>
		/// Gets or sets whether the object will throw exceptions on errors. 
		/// </summary>
		/// <value>A bool value indicating whether the object will throw exceptions
		/// on errors. The default value is <b>true</b>.</value>
		/// <remarks>When exceptions are disabled and an error occurs, the object methods return <b>false</b>
		/// (or a null reference (<b>Nothing</b> in Visual Basic) if the method normally returns
		/// an object). You can use <see cref="P:MailBee.Security.Smime.LastResult" /> members to get more information about the error.
		/// <note>
		/// Even if this property is set to <b>false</b>, the exceptions which occur
		/// due to errors in MailBee.NET usage will still be thrown.
		/// <para>
		/// Typical example of such errors is passing invalid arguments to methods. Such exceptions
		/// indicate programming errors in the application being developed, and thus cannot be supressed.
		/// </para>
		/// </note>
		/// </remarks>
		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x0002A267 File Offset: 0x00029267
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x0002A26F File Offset: 0x0002926F
		public bool ThrowExceptions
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
		/// Gets a numeric code of the last error.
		/// <seealso cref="P:MailBee.Security.Smime.ThrowExceptions" />
		/// </summary>
		/// <value>An integer value containing a numeric code of the last error. The default value is 0.</value>
		/// <remarks>The error code is one of constants defined in <see cref="T:MailBee.ErrorCodes" /> class.</remarks>
		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x0002A278 File Offset: 0x00029278
		public int LastResult
		{
			get
			{
				return this.e;
			}
		}

		/// <summary>
		/// Encrypts an e-mail message.
		/// <seealso cref="M:MailBee.Security.Smime.SignAndEncrypt(MailBee.Mime.MailMessage,MailBee.Security.Certificate,MailBee.Security.CertificateCollection)" />
		/// </summary>
		/// <param name="message">The original message which should be encrypted.</param>
		/// <param name="encryptionCerts">The collection of public certificates of all the recipients of the message.</param>
		/// <returns>A reference to the encrypted message if the encryption went successfully; a reference to the original message if it was already encrypted;
		/// a null reference (<b>Nothing</b> in Visual Basic) if the encryption failed.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="message" /> is a null reference (<b>Nothing</b> in Visual Basic) or <paramref name="encryptionCerts" /> is a null reference or an empty collection.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeSmimeWin32Exception">An error occurred and <see cref="P:MailBee.Security.Smime.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method encrypts the specified message using <see cref="P:MailBee.Security.Smime.EncryptionAlgorithm" /> and public keys of all the certificates in
		/// <paramref name="encryptionCerts" /> collection. If the e-mail message contains multiple recipients,
		/// this collection should contain all their certificates. Otherwise, those recipients which have no their certificates listed
		/// in <paramref name="encryptionCerts" /> will not be able to decrypt the message on their end.</para>
		/// <para>Thus, to encrypt a message, you need to have public certificates of its recipients. They can be stored
		/// in a file, in Windows registry, etc. You can check S/MIME Demo projects shipped with MailBee on how to
		/// open certificate stores and find out recipient certificates based on the recipient list of the message
		/// (which can be obtained with <see cref="M:MailBee.Mime.MailMessage.GetAllRecipients" /> method).</para>
		/// <para>The developer can also use <see cref="M:MailBee.Security.Smime.SignAndEncrypt(MailBee.Mime.MailMessage,MailBee.Security.Certificate,MailBee.Security.CertificateCollection)" /> method to encrypt a message and sign
		/// it with a digital signature in a single method call.</para>
		/// </remarks>
		/// <example>The following sample loads the message from disk, encrypts it with the recipient's certificate, and
		/// then saves it back to disk.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Temp\original.eml");
		///
		/// Smime objSmime = new Smime();
		///
		/// try
		/// {
		/// 	// Open the system certificate store which contains the recipients certificates.
		/// 	CertificateStore store = new CertificateStore(CertificateStore.OtherPeople, CertStoreType.System, null);
		/// 	// Search the recipient by e-mail.
		/// 	CertificateCollection encryptionCerts = store.FindCertificates("user1@domain.com", CertificateFields.EmailAddress);
		/// 	// Encrypt the message.
		/// 	MailMessage encMsg = objSmime.Encrypt(msg, encryptionCerts);
		/// 	// Save the encrypted message to the disk file.
		/// 	encMsg.SaveMessage(@"C:\Temp\encrypted.eml");
		/// 	Console.WriteLine("Done.");
		/// }
		/// catch (MailBeeException ex)
		/// {
		/// 	Console.WriteLine(ex.Message);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As MailMessage = New MailMessage
		/// msg.LoadMessage("C:\Temp\original.eml")
		///
		/// Dim objSmime As Smime = New Smime
		///
		/// Try
		/// 	' Open the system certificate store which contains the recipients certificates.
		/// 	Dim store As CertificateStore = New CertificateStore(CertificateStore.OtherPeople, CertStoreType.System, Nothing)
		/// 	' Search the recipient by e-mail.
		/// 	Dim encryptionCerts As CertificateCollection = store.FindCertificates("user1@domain.com", CertificateFields.EmailAddress)
		/// 	' Encrypt the message.
		/// 	Dim encMsg As MailMessage = objSmime.Encrypt(msg, encryptionCerts)
		/// 	' Save the encrypted message to disk.
		/// 	encMsg.SaveMessage("C:\Temp\encrypted.eml")
		/// 	Console.WriteLine("Done.")
		/// Catch ex As MailBeeException
		/// 	Console.WriteLine(ex.Message)
		/// End Try
		/// </code>
		/// </example>
		// Token: 0x06000934 RID: 2356 RVA: 0x0002A280 File Offset: 0x00029280
		public MailMessage Encrypt(MailMessage message, CertificateCollection encryptionCerts)
		{
			if (message == null)
			{
				this.e = 21;
				throw new MailBeeInvalidArgumentException(this.e);
			}
			this.e = 0;
			if (message.IsEncrypted)
			{
				return message;
			}
			string text = null;
			EmailAddressCollection emailAddressCollection = global::a.d.a.a(message, ref text);
			byte[] messageRawData = message.GetMessageRawData();
			if (emailAddressCollection != null)
			{
				message.Bcc = emailAddressCollection;
			}
			byte[] array = this.a(messageRawData, encryptionCerts);
			if (array != null)
			{
				HeaderCollection headerCollection = new HeaderCollection();
				foreach (object obj in message.Headers)
				{
					Header header = (Header)obj;
					headerCollection.b(header.i());
				}
				return Smime.a(headerCollection, array);
			}
			return null;
		}

		/// <summary>
		/// Signs an e-mail message with a digital signature.
		/// <seealso cref="M:MailBee.Security.Smime.SignAndEncrypt(MailBee.Mime.MailMessage,MailBee.Security.Certificate,MailBee.Security.CertificateCollection)" />
		/// </summary>
		/// <param name="message">The original e-mail message to be signed.</param>
		/// <param name="signingCert">The certificate to be used for signing the message. This certificate must contain a private key.</param>
		/// <returns>A reference to the signed message if the signing went successfully; a reference to the original message if it was already signed;
		/// a null reference (<b>Nothing</b> in Visual Basic) if the signing process failed.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="message" /> or <paramref name="signingCert" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeSmimeWin32Exception">An error occurred and <see cref="P:MailBee.Security.Smime.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>Make sure the <see cref="T:MailBee.Security.Certificate" /> used for signing has the same <see cref="P:MailBee.Security.Certificate.EmailAddress" /> as <see cref="P:MailBee.Mime.EmailAddress.Email" /> value of <see cref="P:MailBee.Mime.MailMessage.From">MailMessage.From</see>
		/// of the message being signed. Otherwise, the message will still be signed successfully but it might not be trusted by its recipients when it gets delivered.</para>
		/// <para>To create a signature, MailBee uses <see cref="P:MailBee.Security.Smime.HashAlgorithm" /> and the private key of <paramref name="signingCert" /> to calculate a hash of the message data.</para>
		/// <para>The developer can also use the <see cref="M:MailBee.Security.Smime.SignAndEncrypt(MailBee.Mime.MailMessage,MailBee.Security.Certificate,MailBee.Security.CertificateCollection)" /> method to sign and encrypt a message within a single method call.</para>
		/// </remarks>
		/// <example>The following sample loads the message from disk, signs it with the sender's certificate, and
		/// saves it back to disk.
		/// <code lang="C#">
		/// // To use the code below, import these namespace at the top of your code
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\original.eml");
		///
		/// Smime objSmime = new Smime();
		///
		/// try
		/// {
		/// 	// Load certificate from the specified file.
		/// 	Certificate signingCert = new Certificate(@"C:\Docs\cert.pfx", CertFileType.Pfx, "secret");
		/// 	// Sign the message.
		/// 	MailMessage signMsg = objSmime.Sign(msg, signingCert);
		/// 	// Save the signed message to disk.
		/// 	signMsg.SaveMessage(@"C:\Docs\signed.eml");
		/// 	Console.WriteLine("Done.");
		/// }
		/// catch (MailBeeException ex)
		/// {
		/// 	Console.WriteLine(ex.Message);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As MailMessage = New MailMessage
		/// msg.LoadMessage("C:\Docs\original.eml")
		///
		/// Dim objSmime As Smime = New Smime
		///
		/// Try
		/// 	' Load certificate from the specified file.
		/// 	Dim signingCert As Certificate = New Certificate("C:\Docs\cert.pfx", CertFileType.Pfx, "secret")
		/// 	' Sign the message.
		/// 	Dim signMsg As MailMessage = objSmime.Sign(msg, signingCert)
		/// 	' Save the signed message to disk.
		/// 	signMsg.SaveMessage("C:\Docs\signed.eml")
		/// 	Console.WriteLine("Done.")
		/// Catch ex As MailBeeException
		/// 	Console.WriteLine(ex.Message)
		/// End Try
		/// </code>
		/// </example>
		// Token: 0x06000935 RID: 2357 RVA: 0x0002A34C File Offset: 0x0002934C
		public MailMessage Sign(MailMessage message, Certificate signingCert)
		{
			if (signingCert == null || message == null)
			{
				this.e = 21;
				throw new MailBeeInvalidArgumentException(this.e);
			}
			this.e = 0;
			if (message.IsSigned)
			{
				return message;
			}
			byte[] array = this.a(message.Clone());
			HeaderCollection headerCollection = new HeaderCollection();
			foreach (object obj in message.Headers)
			{
				Header header = (Header)obj;
				headerCollection.b(header.i());
			}
			byte[] array2 = this.a(array, signingCert, null, false);
			return this.a(headerCollection, array, array2);
		}

		/// <summary>
		/// Decrypts an e-mail message if it's encrypted.
		/// <seealso cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" />
		/// </summary>
		/// <param name="message">The original encrypted message to be decrypted.</param>
		/// <returns>A reference to <see cref="T:MailBee.Security.SmimeResult" /> object containing either the decrypted message or the original message if it was not encrypted;
		/// a null reference (<b>Nothing</b> in Visual Basic) if the decryption process failed.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="message" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateStoreWin32Exception">A WinAPI error occurred during opening <see cref="F:MailBee.Security.CertificateStore.Personal" /> certificate store and <see cref="P:MailBee.Security.Smime.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeSmimeWin32Exception">A WinAPI error occurred while performing S/MIME operation and <see cref="P:MailBee.Security.Smime.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method looks for the appropriate certificate for decryption in the standard system certificate store named "MY" (<see cref="F:MailBee.Security.CertificateStore.Personal" />).
		/// The certificate must contain a private key. In the case if the required certificate resides in another store,
		/// use <see cref="M:MailBee.Security.Smime.Decrypt(MailBee.Mime.MailMessage,MailBee.Security.CertificateStore[])" /> overload.</para>
		/// <para>To access the decrypted message, use <see cref="P:MailBee.Security.SmimeResult.DecryptedMessage" /> property of the returned <see cref="T:MailBee.Security.SmimeResult" /> object.
		/// To get the certificate used for decryption, use <see cref="P:MailBee.Security.SmimeResult.DecryptionCertificate" /> property of the same object.</para>
		/// <para>To check if the original message was encrypted, examine <see cref="P:MailBee.Mime.MailMessage.IsEncrypted" /> property value of the original <see cref="T:MailBee.Mime.MailMessage" /> object.</para>
		/// <para>To decrypt and verify a message within a single method call, use <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" /> method or its overloads.</para>
		/// </remarks>
		/// <example>This sample loads the message from disk, decrypts it, and displays its content.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Temp\encrypted.eml");
		///
		/// Smime objSmime = new Smime();
		///
		/// try
		/// {
		/// 	// Decrypt the message.
		/// 	SmimeResult sResult = objSmime.Decrypt(msg);
		///
		/// 	// Display the content of decrypted message.
		/// 	if (sResult.DecryptedMessage != null)
		/// 	{
		/// 		Console.WriteLine(sResult.DecryptedMessage.BodyPlainText);
		/// 	}
		/// 	if (sResult.DecryptionCertificate != null)
		/// 	{
		/// 		Console.WriteLine(sResult.DecryptionCertificate.Subject);
		/// 	}
		/// }
		/// catch (MailBeeException ex)
		/// {
		/// 	Console.WriteLine(ex.Message);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As MailMessage = New MailMessage
		/// msg.LoadMessage("C:\Temp\encrypted.eml")
		///
		/// Dim objSmime As Smime = New Smime
		///
		/// Try
		/// 	' Decrypt the message.
		/// 	Dim sResult As SmimeResult = objSmime.Decrypt(msg)
		///
		/// 	' Display the content of decrypted message.
		/// 	If (Not IsNothing(sResult.DecryptedMessage)) Then
		/// 		Console.WriteLine(sResult.DecryptedMessage.BodyPlainText)
		/// 	End If
		/// 	If (Not IsNothing(sResult.DecryptionCertificate)) Then
		/// 		Console.WriteLine(sResult.DecryptionCertificate.Subject)
		/// 	End If
		/// Catch ex As MailBeeException
		/// 	Console.WriteLine(ex.Message)
		/// End Try
		/// </code>
		/// </example>
		// Token: 0x06000936 RID: 2358 RVA: 0x0002A404 File Offset: 0x00029404
		public SmimeResult Decrypt(MailMessage message)
		{
			if (message == null)
			{
				this.e = 21;
				throw new MailBeeInvalidArgumentException(this.e);
			}
			return this.Decrypt(message, null);
		}

		/// <summary>
		/// Decrypts an e-mail message if it's encrypted.
		/// <seealso cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" />
		/// </summary>
		/// <param name="message">The original encrypted message to be decrypted.</param>
		/// <param name="stores">The array of the certificate stores to be searched for the appropriate certificate for decrypting the message, or a null reference (<b>Nothing</b> in Visual Basic) if <see cref="F:MailBee.Security.CertificateStore.Personal" /> system storage should be used.</param>
		/// <returns>A reference to <see cref="T:MailBee.Security.SmimeResult" /> object containing either the decrypted message or the original message if it was not encrypted;
		/// a null reference (<b>Nothing</b> in Visual Basic) if the decryption process failed.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="message" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateStoreWin32Exception">A WinAPI error occurred during opening <see cref="F:MailBee.Security.CertificateStore.Personal" /> certificate store and <see cref="P:MailBee.Security.Smime.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeSmimeWin32Exception">A WinAPI error occurred while performing S/MIME operation and <see cref="P:MailBee.Security.Smime.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method looks for the appropriate certificate for decryption in the specified certificate stores.
		/// The certificate must contain a private key.</para>
		/// <para>To access the decrypted message, use <see cref="P:MailBee.Security.SmimeResult.DecryptedMessage" /> property of the returned <see cref="T:MailBee.Security.SmimeResult" /> object.
		/// To get the certificate used for decryption, use <see cref="P:MailBee.Security.SmimeResult.DecryptionCertificate" /> property of the same object.</para>
		/// <para>To check if the original message was encrypted, examine <see cref="P:MailBee.Mime.MailMessage.IsEncrypted" /> property value of the original <see cref="T:MailBee.Mime.MailMessage" /> object.</para>
		/// <para>To decrypt and verify a message within a single method call, use <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" /> method or its overloads.</para>
		/// </remarks>
		/// <example>This sample loads the message from the disk file, decrypts it, and displays its contents.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Temp\encrypted_only.eml");
		///
		/// Smime objSmime = new Smime();
		///
		/// try
		/// {
		/// 	CertificateStore[] stores = new CertificateStore[1];
		/// 	stores[0] = new CertificateStore(CertificateStore.Personal, CertStoreType.System, null);
		///
		/// 	// Decrypt the message.
		/// 	SmimeResult sResult = objSmime.Decrypt(msg, stores);
		///
		/// 	// Display the content of the message.
		/// 	if (sResult.DecryptedMessage != null)
		/// 	{
		/// 		Console.WriteLine(sResult.DecryptedMessage.BodyPlainText);
		/// 	}
		/// 	if (sResult.DecryptionCertificate != null)
		/// 	{
		/// 		Console.WriteLine(sResult.DecryptionCertificate.Subject);
		/// 	}
		/// }
		/// catch (MailBeeException ex)
		/// {
		/// 	Console.WriteLine(ex.Message);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As MailMessage = New MailMessage
		/// msg.LoadMessage("C:\Temp\encrypted_only.eml")
		///
		/// Dim objSmime As Smime = New Smime
		///
		/// Try
		/// 	Dim stores(0) As CertificateStore
		/// 	stores(0) = New CertificateStore(CertificateStore.Personal, CertStoreType.System, Nothing)
		///
		/// 	' Decrypt the message.
		/// 	Dim sResult As SmimeResult = objSmime.Decrypt(msg, stores)
		///
		/// 	' Display the content of the message.
		/// 	If (Not IsNothing(sResult.DecryptedMessage)) Then
		/// 		Console.WriteLine(sResult.DecryptedMessage.BodyPlainText)
		/// 	End If
		/// 	If (Not IsNothing(sResult.DecryptionCertificate)) Then
		/// 		Console.WriteLine(sResult.DecryptionCertificate.Subject)
		/// 	End If
		/// Catch ex As MailBeeException
		/// 	Console.WriteLine(ex.Message)
		/// End Try
		/// </code>
		/// </example>
		// Token: 0x06000937 RID: 2359 RVA: 0x0002A428 File Offset: 0x00029428
		public SmimeResult Decrypt(MailMessage message, CertificateStore[] stores)
		{
			if (message == null)
			{
				this.e = 21;
				throw new MailBeeInvalidArgumentException(this.e);
			}
			if (stores == null || stores.Length == 0)
			{
				stores = new CertificateStore[1];
				try
				{
					stores[0] = new CertificateStore("MY", CertStoreType.System, null);
				}
				catch (MailBeeException ex)
				{
					this.e = ex.ErrorCode;
					if (this.d)
					{
						throw;
					}
					return null;
				}
			}
			SmimeResult smimeResult = new SmimeResult();
			this.e = 0;
			if (message.IsEncrypted)
			{
				smimeResult = this.a(message.MimePart.PartValueAsBytes, stores);
				if (smimeResult != null && smimeResult.a != null && !smimeResult.a.Headers.Exists("MIME-Version"))
				{
					foreach (object obj in message.Headers)
					{
						Header header = (Header)obj;
						if (!smimeResult.a.Headers.Exists(header.Name) && header.Name.ToLower() != "content-disposition")
						{
							smimeResult.a.Headers.b(header);
						}
					}
					smimeResult.a.Builder.Apply();
				}
			}
			else
			{
				smimeResult.a = message;
			}
			return smimeResult;
		}

		/// <summary>
		/// Verifies if the signature of the specified e-mail message is valid.
		/// <seealso cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" />
		/// </summary>
		/// <param name="message">The message to be verified.</param>
		/// <param name="flags">A set of flags which specify the verification criteria.</param>
		/// <param name="extraStore">A reference to the certificate store containing additional certificates of the certification authorities,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if only the system default certification authorities should be used for validating
		/// the certificate of the message signature.</param>
		/// <returns>A reference to <see cref="T:MailBee.Security.SmimeResult" /> object containing either
		/// a bitwise combination of <see cref="T:MailBee.Security.MessageVerificationFlags" /> indicating which conditions of <paramref name="flags" /> criteria have not been passed the verification
		/// or <see cref="F:MailBee.Security.MessageVerificationFlags.None" /> if the verification completed successfully or the message was not signed.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="message" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>If the message has so-called "attached" signature, you'll need to check <see cref="P:MailBee.Security.SmimeResult.DecryptedMessage" /> of the returned value of this method in order
		/// to get access to the original (unsigned) message. This is because messages with attached signatures
		/// look like encrypted messages so it's required to decode such a message (like in decryption procedure) to get access to the original message. Therefore checking the signature may also extract
		/// the original message from it. If <see cref="P:MailBee.Security.SmimeResult.DecryptedMessage" /> is not set (null reference) in the returned value of this method, this means the message has so-called "detached"
		/// signature which is not encapsulated into the original message contents but simply added as attachment. In this case, <paramref name="message" /> input parameter already refers to the original message
		/// and there is no need to extract anything.</para>
		/// <para><paramref name="extraStore" /> usually needs to be set if the system default store lacks
		/// a certification authority which issued the certificate the message is signed with. This is common case for ASP.NET
		/// web applications because ASP.NET user has fewer certification authorities in its system default store than
		/// regular Windows users. See ASP.NET S/MIME Demo sample project shipped with MailBee for details.</para>
		/// <para>To check the message verification result, examine <see cref="P:MailBee.Security.SmimeResult.VerificationResult" /> property of the returned <see cref="T:MailBee.Security.SmimeResult" /> object.
		/// To access the signature certificate, use <see cref="P:MailBee.Security.SmimeResult.SignatureCertificate" /> property of the same object.</para>
		/// <para>To check if the original message had a digital signature, examine <see cref="P:MailBee.Mime.MailMessage.IsSigned" /> property value of the original <see cref="T:MailBee.Mime.MailMessage" /> object.</para>
		/// <para>To decrypt and verify a message within a single method call, use <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" /> method or its overloads.</para>
		/// <note>This method can be slow in case if the certificate refers to a non-existing domain name (or local domain name while the current machine is not in that network).</note>
		/// </remarks>
		/// <example>This sample verifies the message signature using all the available criteria.
		/// <code lang="C#">
		/// // To use the code below, import these namespace at the top of your code
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Temp\signed_only.eml");
		///
		/// Smime objSmime = new Smime();
		///
		/// try
		/// {
		/// 	// Verify the message.
		/// 	SmimeResult smResult = objSmime.Verify(msg, MessageVerificationFlags.All, null);
		/// 	MessageVerificationFlags resultOptions = smResult.VerificationResult;
		/// 	// Check for the errors.
		/// 	if (resultOptions != MessageVerificationFlags.None)
		/// 	{
		/// 		if ((resultOptions &amp; MessageVerificationFlags.CertificateRevoked) == MessageVerificationFlags.CertificateRevoked)
		/// 		{
		/// 			Console.WriteLine("Error! Certificate revoked...");
		/// 		}
		/// 		if ((resultOptions &amp; MessageVerificationFlags.MessageTampered) == MessageVerificationFlags.MessageTampered)
		/// 		{
		/// 			Console.WriteLine("Error! Message has been tampered...");
		/// 		}
		/// 		if ((resultOptions &amp; MessageVerificationFlags.SignatureExpired) == MessageVerificationFlags.SignatureExpired)
		/// 		{
		/// 			Console.WriteLine("Error! Signature expired...");
		/// 		}
		/// 		if ((resultOptions &amp; MessageVerificationFlags.SignerAndSenderDoNotMatch) == MessageVerificationFlags.SignerAndSenderDoNotMatch)
		/// 		{
		/// 			Console.WriteLine("Error! Signer and sender do not match...");
		/// 		}
		/// 		if ((resultOptions &amp; MessageVerificationFlags.Untrusted) == MessageVerificationFlags.Untrusted)
		/// 		{
		/// 			Console.WriteLine("Error! Untrusted certificate...");
		/// 		}
		/// 	}
		/// 	if (smResult.SignatureCertificate != null)
		/// 	{
		/// 		Console.WriteLine(smResult.SignatureCertificate.Subject);
		/// 	}
		/// }
		/// catch (MailBeeException ex)
		/// {
		/// 	Console.WriteLine(ex.Message);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As MailMessage = New MailMessage
		/// msg.LoadMessage("C:\Temp\signed_only.eml")
		///
		/// Dim objSmime As Smime = New Smime
		///
		/// Try
		/// 	' Verify the message.
		/// 	Dim smResult As SmimeResult = objSmime.Verify(msg, MessageVerificationFlags.All, Nothing)
		/// 	Dim resultOptions As MessageVerificationFlags = smResult.VerificationResult
		/// 	' Check for the errors.
		/// 	If (resultOptions &lt;&gt; MessageVerificationFlags.None) Then
		/// 		If ((resultOptions &amp; MessageVerificationFlags.CertificateRevoked) = MessageVerificationFlags.CertificateRevoked) Then
		/// 			Console.WriteLine("Error! Certificate revoked...")
		/// 		End If
		/// 		If ((resultOptions &amp; MessageVerificationFlags.MessageTampered) = MessageVerificationFlags.MessageTampered) Then
		/// 			Console.WriteLine("Error! Message has been tampered...")
		/// 		End If
		/// 		If ((resultOptions &amp; MessageVerificationFlags.SignatureExpired) = MessageVerificationFlags.SignatureExpired) Then
		/// 			Console.WriteLine("Error! Signature expired...")
		/// 		End If
		/// 		If ((resultOptions &amp; MessageVerificationFlags.SignerAndSenderDoNotMatch) = MessageVerificationFlags.SignerAndSenderDoNotMatch) Then
		/// 			Console.WriteLine("Error! Signer and sender do not match...")
		/// 		End If
		/// 		If ((resultOptions &amp; MessageVerificationFlags.Untrusted) = MessageVerificationFlags.Untrusted) Then
		/// 			Console.WriteLine("Error! Untrusted certificate...")
		/// 		End If
		/// 	End If
		/// 	If (Not IsNothing(smResult.SignatureCertificate)) Then
		/// 		Console.WriteLine(smResult.SignatureCertificate.Subject)
		/// 	End If
		/// Catch ex As MailBeeException
		/// 	Console.WriteLine(ex.Message)
		/// End Try
		/// </code>
		/// </example>
		// Token: 0x06000938 RID: 2360 RVA: 0x0002A598 File Offset: 0x00029598
		public SmimeResult Verify(MailMessage message, MessageVerificationFlags flags, CertificateStore extraStore)
		{
			return this.a(message, flags, extraStore, new SmimeResult());
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0002A5A8 File Offset: 0x000295A8
		internal SmimeResult a(MailMessage A_0, MessageVerificationFlags A_1, CertificateStore A_2, SmimeResult A_3)
		{
			if (A_0 == null)
			{
				this.e = 21;
				throw new MailBeeInvalidArgumentException(this.e);
			}
			this.e = 0;
			A_3.d = MessageVerificationFlags.None;
			if (A_0.IsSigned)
			{
				byte[] array = null;
				byte[] array2 = null;
				bool flag = false;
				if (A_0.AttachedSignatureVerified)
				{
					A_3.d = A_0.AttachedSignatureVerificationResult;
				}
				else
				{
					flag = Smime.c(A_0);
					Attachment attachment = (flag ? A_0.Attachments["smime.p7s"] : A_0.Attachments["smime.p7m"]);
					if (attachment == null)
					{
						A_3.d = MessageVerificationFlags.MessageTampered;
						return A_3;
					}
					array = attachment.GetData();
					array2 = new byte[0];
					if (flag)
					{
						if (A_0.MimePart.SubParts == null || A_0.MimePart.SubParts.Count <= 0 || A_0.MimePart.SubParts[0].RawBody == null)
						{
							A_3.d = MessageVerificationFlags.MessageTampered;
							return A_3;
						}
						array2 = A_0.MimePart.SubParts[0].RawBody;
					}
					else
					{
						if (A_0.MimePart.PartValueAsBytes == null)
						{
							A_3.d = MessageVerificationFlags.MessageTampered;
							return A_3;
						}
						array2 = A_0.MimePart.PartValueAsBytes;
					}
				}
				byte[] array3 = null;
				this.a(array2, array, A_0.From.Email, A_1, A_2, A_3, flag, out array3);
				if (array3 != null)
				{
					MailMessage mailMessage = new MailMessage(array3);
					A_3.a = mailMessage;
					if (!mailMessage.Headers.Exists("MIME-Version"))
					{
						foreach (object obj in A_0.Headers)
						{
							Header header = (Header)obj;
							if (!mailMessage.Headers.Exists(header.Name) && header.Name.ToLower() != "content-disposition")
							{
								mailMessage.Headers.b(header);
							}
						}
						mailMessage.Builder.Apply();
					}
				}
			}
			return A_3;
		}

		/// <summary>
		/// Signs and encrypts an e-mail message.
		/// <seealso cref="M:MailBee.Security.Smime.Sign(MailBee.Mime.MailMessage,MailBee.Security.Certificate)" />
		/// <seealso cref="M:MailBee.Security.Smime.Encrypt(MailBee.Mime.MailMessage,MailBee.Security.CertificateCollection)" />
		/// </summary>
		/// <param name="message">The original e-mail message to be signed and encrypted.</param>
		/// <param name="signingCert">The certificate to be used for signing the message. This certificate must contain a private key.</param>
		/// <param name="encryptionCerts">The collection of public certificates of all the recipients of the message.</param>
		/// <returns>A reference to the signed and encrypted message if the signing and encryption went successfully; a reference to the original message if it was already signed and encrypted;
		/// a null reference (<b>Nothing</b> in Visual Basic) if the signing or encryption failed.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="message" /> or <paramref name="signingCert" /> is a null reference (<b>Nothing</b> in Visual Basic) or <paramref name="encryptionCerts" /> is a null reference or an empty collection.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeSmimeWin32Exception">An error occurred and <see cref="P:MailBee.Security.Smime.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>See <see cref="M:MailBee.Security.Smime.Sign(MailBee.Mime.MailMessage,MailBee.Security.Certificate)" /> and <see cref="M:MailBee.Security.Smime.Encrypt(MailBee.Mime.MailMessage,MailBee.Security.CertificateCollection)" /> topics for details on signing and encryption process.</remarks>
		/// <example>This sample signs and encrypts a message.
		/// <code lang="C#">
		/// // To use the code below, import these namespace at the top of your code
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Temp\original.eml");
		///
		/// Smime objSmime = new Smime();
		///
		/// try
		/// {
		/// 	// Search for the sender certificate in the system certificate store.
		/// 	CertificateStore myStore = new CertificateStore(CertificateStore.Personal, CertStoreType.System, null);
		/// 	CertificateCollection signingCerts = myStore.FindCertificates("user@afterlogic.com", CertificateFields.EmailAddress);
		/// 	Certificate signingCert = null;
		/// 	if (signingCerts.Count &gt; 0) signingCert = signingCerts[0];
		/// 	// Get the recipients certificates from the the system certificate store.
		/// 	CertificateCollection encryptionCerts = new CertificateStore(CertificateStore.OtherPeople, CertStoreType.System, null).GetAllCertificates();
		/// 	// Sign and encrypt the message.
		/// 	MailMessage signEncMsg = objSmime.SignAndEncrypt(msg, signingCert, encryptionCerts);
		/// 	// Save the resulting message.
		/// 	signEncMsg.SaveMessage(@"C:\Temp\result.eml");
		/// }
		/// catch (MailBeeException ex)
		/// {
		/// 	Console.WriteLine(ex.Message);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As MailMessage = New MailMessage
		/// msg.LoadMessage("C:\Temp\original.eml")
		///
		/// Dim objSmime As Smime = New Smime
		///
		/// Try
		/// 	' Search for the sender certificate in the system certificate store.
		/// 	Dim myStore As CertificateStore = New CertificateStore(CertificateStore.Personal, CertStoreType.System, Nothing)
		/// 	Dim signingCerts As CertificateCollection = myStore.FindCertificates("user@afterlogic.com", CertificateFields.EmailAddress)
		/// 	Dim signingCert As Certificate = Nothing
		/// 	If (signingCerts.Count &gt; 0) Then
		/// 		signingCert = signingCerts(0)
		/// 	End If
		/// 	' Get the recipients certificates from the the system certificate store.
		/// 	Dim encryptionCerts As CertificateCollection = New CertificateStore(CertificateStore.OtherPeople, CertStoreType.System, Nothing).GetAllCertificates()
		/// 	' Sign and encrypt the message.
		/// 	Dim signEncMsg As MailMessage = objSmime.SignAndEncrypt(msg, signingCert, encryptionCerts)
		/// 	' Save the resulting message.
		/// 	signEncMsg.SaveMessage("C:\Temp\result.eml")
		/// Catch ex As MailBeeException
		/// 	Console.WriteLine(ex.Message)
		/// End Try
		/// </code>
		/// </example>
		// Token: 0x0600093A RID: 2362 RVA: 0x0002A7B8 File Offset: 0x000297B8
		public MailMessage SignAndEncrypt(MailMessage message, Certificate signingCert, CertificateCollection encryptionCerts)
		{
			MailMessage mailMessage = this.Sign(message, signingCert);
			if (mailMessage != null)
			{
				return this.Encrypt(mailMessage, encryptionCerts);
			}
			return null;
		}

		/// <summary>
		/// Decrypts an e-mail message if it's encrypted and verifies its signature if it's signed.
		/// <seealso cref="M:MailBee.Security.Smime.Decrypt(MailBee.Mime.MailMessage)" />
		/// <seealso cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" />
		/// </summary>
		/// <param name="message">The original message to be decrypted and verified.</param>
		/// <param name="flags">A set of flags which specify the verification criteria.</param>
		/// <returns>A reference to <see cref="T:MailBee.Security.SmimeResult" /> object containing either the decrypted message or the original message if it was not encrypted;
		/// a null reference (<b>Nothing</b> in Visual Basic) if the decryption process failed.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="message" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateStoreWin32Exception">A WinAPI error occurred during opening <see cref="F:MailBee.Security.CertificateStore.Personal" /> certificate store and <see cref="P:MailBee.Security.Smime.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeSmimeWin32Exception">A WinAPI error occurred while performing S/MIME operation and <see cref="P:MailBee.Security.Smime.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>The returned <see cref="T:MailBee.Security.SmimeResult" /> object provides access to the return values of this method, including
		/// <see cref="P:MailBee.Security.SmimeResult.DecryptedMessage" />, <see cref="P:MailBee.Security.SmimeResult.DecryptionCertificate" />, <see cref="P:MailBee.Security.SmimeResult.VerificationResult" />,
		/// and <see cref="P:MailBee.Security.SmimeResult.SignatureCertificate" />.</para>
		/// <para>Thus, to access the decrypted message, use <see cref="P:MailBee.Security.SmimeResult.DecryptedMessage" /> property;
		/// to get the certificate used for decryption, use <see cref="P:MailBee.Security.SmimeResult.DecryptionCertificate" /> property.</para>
		/// <para>To check the result of the message signature verification, examine <see cref="P:MailBee.Security.SmimeResult.VerificationResult" /> property value.
		/// To access the signature certificate, use <see cref="P:MailBee.Security.SmimeResult.SignatureCertificate" /> property.</para>
		/// <para>See <see cref="M:MailBee.Security.Smime.Decrypt(MailBee.Mime.MailMessage)" /> and <see cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" /> topics for more details on decryption and verification process.</para>
		/// </remarks>
		/// <example>The sample loads the message from the disk file, decrypts and verifies it.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Temp\encrypted.eml");
		///
		/// Smime objSmime = new Smime();
		///
		/// try
		/// {
		/// 	// Verify the message.
		/// 	SmimeResult smResult = objSmime.DecryptAndVerify(msg, MessageVerificationFlags.All);
		/// 	MessageVerificationFlags resultOptions = smResult.VerificationResult;
		/// 	// Check whether verification has been passed successfully.
		/// 	if (resultOptions != MessageVerificationFlags.None)
		/// 	{
		/// 		if ((resultOptions &amp; MessageVerificationFlags.CertificateRevoked) == MessageVerificationFlags.CertificateRevoked)
		/// 		{
		/// 			Console.WriteLine("Error! Certificate revoked...");
		/// 		}
		/// 		if ((resultOptions &amp; MessageVerificationFlags.MessageTampered) == MessageVerificationFlags.MessageTampered)
		/// 		{
		/// 			Console.WriteLine("Error! Message has been tampered...");
		/// 		}
		/// 		if ((resultOptions &amp; MessageVerificationFlags.SignatureExpired) == MessageVerificationFlags.SignatureExpired)
		/// 		{
		/// 			Console.WriteLine("Error! Signature expired...");
		/// 		}
		/// 		if ((resultOptions &amp; MessageVerificationFlags.SignerAndSenderDoNotMatch) == MessageVerificationFlags.SignerAndSenderDoNotMatch)
		/// 		{
		/// 			Console.WriteLine("Error! Signer and sender do not match...");
		/// 		}
		/// 		if ((resultOptions &amp; MessageVerificationFlags.Untrusted) == MessageVerificationFlags.Untrusted)
		/// 		{
		/// 			Console.WriteLine("Error! Untrusted certificate...");
		/// 		}
		/// 	}
		/// 	if (smResult.SignatureCertificate != null)
		/// 	{
		/// 		Console.WriteLine(smResult.SignatureCertificate.Subject);
		/// 	}
		/// 	if (smResult.DecryptionCertificate != null)
		/// 	{
		/// 		Console.WriteLine(smResult.DecryptionCertificate.Subject);
		/// 	}
		/// 	if (smResult.DecryptedMessage != null)
		/// 	{
		/// 		Console.WriteLine(smResult.DecryptedMessage.BodyPlainText);
		/// 	}
		/// }
		/// catch (MailBeeException ex)
		/// {
		/// 	Console.WriteLine(ex.Message);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As MailMessage = New MailMessage
		/// msg.LoadMessage("C:\Temp\encrypted.eml")
		///
		/// Dim objSmime As Smime = New Smime
		///
		/// Try
		/// 	' Verify the message.
		/// 	Dim smResult As SmimeResult = objSmime.DecryptAndVerify(msg, MessageVerificationFlags.All)
		/// 	Dim resultOptions As MessageVerificationFlags = smResult.VerificationResult
		/// 	' Check whether verification has been passed successfully.
		/// 	If (resultOptions &lt;&gt; MessageVerificationFlags.None) Then
		/// 		If ((resultOptions &amp; MessageVerificationFlags.CertificateRevoked) = MessageVerificationFlags.CertificateRevoked) Then
		/// 			Console.WriteLine("Error! Certificate revoked...")
		/// 		End If
		/// 		If ((resultOptions &amp; MessageVerificationFlags.MessageTampered) = MessageVerificationFlags.MessageTampered) Then
		/// 			Console.WriteLine("Error! Message has been tampered...")
		/// 		End If
		/// 		If ((resultOptions &amp; MessageVerificationFlags.SignatureExpired) = MessageVerificationFlags.SignatureExpired) Then
		/// 			Console.WriteLine("Error! Signature expired...")
		/// 		End If
		/// 		If ((resultOptions &amp; MessageVerificationFlags.SignerAndSenderDoNotMatch) = MessageVerificationFlags.SignerAndSenderDoNotMatch) Then
		/// 			Console.WriteLine("Error! Signer and sender do not match...")
		/// 		End If
		/// 		If ((resultOptions &amp; MessageVerificationFlags.Untrusted) = MessageVerificationFlags.Untrusted) Then
		/// 			Console.WriteLine("Error! Untrusted certificate...")
		/// 		End If
		/// 	End If
		/// 	If (Not IsNothing(smResult.SignatureCertificate)) Then
		/// 		Console.WriteLine(smResult.SignatureCertificate.Subject)
		/// 	End If
		/// 	If (Not IsNothing(smResult.DecryptionCertificate)) Then
		/// 		Console.WriteLine(smResult.DecryptionCertificate.Subject)
		/// 	End If
		/// 	If (Not IsNothing(smResult.DecryptedMessage)) Then
		/// 		Console.WriteLine(smResult.DecryptedMessage.BodyPlainText)
		/// 	End If
		/// Catch ex As MailBeeException
		/// 	Console.WriteLine(ex.Message)
		/// End Try
		/// </code>
		/// </example>
		// Token: 0x0600093B RID: 2363 RVA: 0x0002A7DB File Offset: 0x000297DB
		public SmimeResult DecryptAndVerify(MailMessage message, MessageVerificationFlags flags)
		{
			return this.DecryptAndVerify(message, flags, null, null);
		}

		/// <summary>
		/// Decrypts an e-mail message if it's encrypted and verifies its signature if it's signed.
		/// <seealso cref="M:MailBee.Security.Smime.Decrypt(MailBee.Mime.MailMessage)" />
		/// <seealso cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" />
		/// </summary>
		/// <param name="message">The original message to be decrypted and verified.</param>
		/// <param name="flags">A set of flags which specify the verification criteria.</param>
		/// <param name="storesForDecrypt">The array of the certificate stores to be searched for the appropriate certificate for decrypting the message, or a null reference (<b>Nothing</b> in Visual Basic) if <see cref="F:MailBee.Security.CertificateStore.Personal" /> system storage should be used.</param>
		/// <param name="extraStoreForVerify">A reference to the certificate store containing additional certificates of the certification authorities,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if only the system default certification authorities should be used for validating
		/// the certificate of the message signature.</param>
		/// <returns>A reference to <see cref="T:MailBee.Security.SmimeResult" /> object containing either the decrypted message or the original message if it was not encrypted;
		/// a null reference (<b>Nothing</b> in Visual Basic) if the decryption process failed.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="message" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateStoreWin32Exception">A WinAPI error occurred during opening <see cref="F:MailBee.Security.CertificateStore.Personal" /> certificate store and <see cref="P:MailBee.Security.Smime.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeSmimeWin32Exception">A WinAPI error occurred while performing S/MIME operation and <see cref="P:MailBee.Security.Smime.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>The returned <see cref="T:MailBee.Security.SmimeResult" /> object provides access to the return values of this method, including
		/// <see cref="P:MailBee.Security.SmimeResult.DecryptedMessage" />, <see cref="P:MailBee.Security.SmimeResult.DecryptionCertificate" />, <see cref="P:MailBee.Security.SmimeResult.VerificationResult" />,
		/// and <see cref="P:MailBee.Security.SmimeResult.SignatureCertificate" />.</para>
		/// <para>Thus, to access the decrypted message, use <see cref="P:MailBee.Security.SmimeResult.DecryptedMessage" /> property;
		/// to get the certificate used for decryption, use <see cref="P:MailBee.Security.SmimeResult.DecryptionCertificate" /> property.</para>
		/// <para>To check the result of the message signature verification, examine <see cref="P:MailBee.Security.SmimeResult.VerificationResult" /> property value.
		/// To access the signature certificate, use <see cref="P:MailBee.Security.SmimeResult.SignatureCertificate" /> property.</para>
		/// <para>See <see cref="M:MailBee.Security.Smime.Decrypt(MailBee.Mime.MailMessage)" /> and <see cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" /> topics for more details on decryption and verification process.</para>
		/// </remarks>
		/// <example>This sample loads the message from the disk file, decrypts and verifies it.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Temp\encrypted.eml");
		///
		/// Smime objSmime = new Smime();
		///
		/// try
		/// {
		/// 	// Verify the message.
		/// 	SmimeResult smResult = objSmime.DecryptAndVerify(msg, MessageVerificationFlags.All,
		/// 		new CertificateStore[] {new CertificateStore(CertificateStore.Personal, CertStoreType.System, null)}, null);
		/// 	MessageVerificationFlags resultOptions = smResult.VerificationResult;
		/// 	// Check whether verification has been passed successfully.
		/// 	if (resultOptions != MessageVerificationFlags.None)
		/// 	{
		/// 		if ((resultOptions &amp; MessageVerificationFlags.CertificateRevoked) == MessageVerificationFlags.CertificateRevoked)
		/// 		{
		/// 			Console.WriteLine("Error! Certificate revoked...");
		/// 		}
		/// 		if ((resultOptions &amp; MessageVerificationFlags.MessageTampered) == MessageVerificationFlags.MessageTampered)
		/// 		{
		/// 			Console.WriteLine("Error! Message has been tampered...");
		/// 		}
		/// 		if ((resultOptions &amp; MessageVerificationFlags.SignatureExpired) == MessageVerificationFlags.SignatureExpired)
		/// 		{
		/// 			Console.WriteLine("Error! Signature expired...");
		/// 		}
		/// 		if ((resultOptions &amp; MessageVerificationFlags.SignerAndSenderDoNotMatch) == MessageVerificationFlags.SignerAndSenderDoNotMatch)
		/// 		{
		/// 			Console.WriteLine("Error! Signer and sender do not match...");
		/// 		}
		/// 		if ((resultOptions &amp; MessageVerificationFlags.Untrusted) == MessageVerificationFlags.Untrusted)
		/// 		{
		/// 			Console.WriteLine("Error! Untrusted certificate...");
		/// 		}
		/// 	}
		/// 	if (smResult.SignatureCertificate != null)
		/// 	{
		/// 		Console.WriteLine(smResult.SignatureCertificate.Subject);
		/// 	}
		/// 	if (smResult.DecryptionCertificate != null)
		/// 	{
		/// 		Console.WriteLine(smResult.DecryptionCertificate.Subject);
		/// 	}
		/// 	if (smResult.DecryptedMessage != null)
		/// 	{
		/// 		Console.WriteLine(smResult.DecryptedMessage.BodyPlainText);
		/// 	}
		/// }
		/// catch (MailBeeException ex)
		/// {
		/// 	Console.WriteLine(ex.Message);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As MailMessage = New MailMessage
		/// msg.LoadMessage("C:\Temp\encrypted.eml")
		///
		/// Dim objSmime As Smime = New Smime
		///
		/// Try
		/// 	' Verify the message.
		/// 	Dim smResult As SmimeResult = objSmime.DecryptAndVerify(msg, MessageVerificationFlags.All, _
		/// 		New CertificateStore() {New CertificateStore(CertificateStore.Personal, CertStoreType.System, Nothing)}, Nothing)
		/// 	Dim resultOptions As MessageVerificationFlags = smResult.VerificationResult
		/// 	' Check whether verification has been passed successfully.
		/// 	If (resultOptions &lt;&gt; MessageVerificationFlags.None) Then
		/// 		If ((resultOptions &amp; MessageVerificationFlags.CertificateRevoked) = MessageVerificationFlags.CertificateRevoked) Then
		/// 			Console.WriteLine("Error! Certificate revoked...")
		/// 		End If
		/// 		If ((resultOptions &amp; MessageVerificationFlags.MessageTampered) = MessageVerificationFlags.MessageTampered) Then
		/// 			Console.WriteLine("Error! Message has been tampered...")
		/// 		End If
		/// 		If ((resultOptions &amp; MessageVerificationFlags.SignatureExpired) = MessageVerificationFlags.SignatureExpired) Then
		/// 			Console.WriteLine("Error! Signature expired...")
		/// 		End If
		/// 		If ((resultOptions &amp; MessageVerificationFlags.SignerAndSenderDoNotMatch) = MessageVerificationFlags.SignerAndSenderDoNotMatch) Then
		/// 			Console.WriteLine("Error! Signer and sender do not match...")
		/// 		End If
		/// 		If ((resultOptions &amp; MessageVerificationFlags.Untrusted) = MessageVerificationFlags.Untrusted) Then
		/// 			Console.WriteLine("Error! Untrusted certificate...")
		/// 		End If
		/// 	End If
		/// 	If (Not IsNothing(smResult.SignatureCertificate)) Then
		/// 		Console.WriteLine(smResult.SignatureCertificate.Subject)
		/// 	End If
		/// 	If (Not IsNothing(smResult.DecryptionCertificate)) Then
		/// 		Console.WriteLine(smResult.DecryptionCertificate.Subject)
		/// 	End If
		/// 	If (Not IsNothing(smResult.DecryptedMessage)) Then
		/// 		Console.WriteLine(smResult.DecryptedMessage.BodyPlainText)
		/// 	End If
		/// Catch ex As MailBeeException
		/// 	Console.WriteLine(ex.Message)
		/// End Try
		/// </code>
		/// </example>
		// Token: 0x0600093C RID: 2364 RVA: 0x0002A7E8 File Offset: 0x000297E8
		public SmimeResult DecryptAndVerify(MailMessage message, MessageVerificationFlags flags, CertificateStore[] storesForDecrypt, CertificateStore extraStoreForVerify)
		{
			SmimeResult smimeResult = this.Decrypt(message, storesForDecrypt);
			if (smimeResult != null && smimeResult.a != null)
			{
				return this.a(smimeResult.a, flags, extraStoreForVerify, smimeResult);
			}
			return smimeResult;
		}

		/// <summary>
		/// Resets S/MIME settings to default values.
		/// </summary>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.Security.MailBeeCryptoProviderWin32Exception">Failed to create an instance of <see cref="T:MailBee.Security.CryptoServiceProvider" /> representing the default CSP and <see cref="P:MailBee.Security.Smime.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method reverts <see cref="P:MailBee.Security.Smime.Provider" /> property value back to the default CSP (<see cref="F:MailBee.Security.CryptoServiceProvider.Base" />).</para>
		/// <para>The algorithm to use for encryption (<see cref="P:MailBee.Security.Smime.EncryptionAlgorithm" /> property) is set to RSA DES (szOID_RSA_DES_EDE3_CBC).</para>
		/// <para>The algorithm to use for signing messages (<see cref="P:MailBee.Security.Smime.HashAlgorithm" /> property) is set to SHA1 (szOID_OIWSEC_sha1).</para>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Security.CryptoServiceProvider" /> topic.</example>
		// Token: 0x0600093D RID: 2365 RVA: 0x0002A81C File Offset: 0x0002981C
		public bool ResetToDefaults()
		{
			this.e = 0;
			this.b = Algorithm.CreateInstanceByOid("1.2.840.113549.3.7");
			this.c = Algorithm.CreateInstanceByOid("1.3.14.3.2.26");
			try
			{
				this.a = new CryptoServiceProvider();
			}
			catch (MailBeeException ex)
			{
				this.e = ex.ErrorCode;
				if (this.d)
				{
					throw;
				}
				return false;
			}
			return true;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0002A88C File Offset: 0x0002988C
		internal static bool c(MailMessage A_0)
		{
			return string.Compare(A_0.ContentType, "multipart/signed", true) == 0;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0002A8A4 File Offset: 0x000298A4
		internal static bool b(MailMessage A_0)
		{
			bool flag = false;
			A_0.Parser.ParseHeaderOnly = true;
			bool flag2 = A_0.NeedToReparse;
			if (string.Compare(A_0.ContentType, "application/pkcs7-mime", true) == 0 || string.Compare(A_0.ContentType, "application/x-pkcs7-mime", true) == 0)
			{
				Header header = A_0.Headers.a("Content-Type");
				global::a.i.n n = ((header.HeaderParameters == null) ? null : header.HeaderParameters.b("smime-type"));
				if (n != null && string.Compare(n.c(), "signed-data", true) == 0)
				{
					flag = true;
				}
			}
			A_0.Parser.ParseHeaderOnly = false;
			A_0.NeedToReparse = flag2;
			return flag;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0002A948 File Offset: 0x00029948
		internal static MailMessage a(HeaderCollection A_0, byte[] A_1)
		{
			MailMessage mailMessage = new MailMessage();
			mailMessage.Headers.Clear();
			mailMessage.Headers.a(A_0);
			mailMessage.MimePart.PartValueAsBytes = A_1;
			Header header = mailMessage.Headers.a("Content-Type");
			if (header != null)
			{
				header.Value = "application/pkcs7-mime";
				header.HeaderParameters = ((header.HeaderParameters != null) ? header.HeaderParameters : new global::a.i.j());
				header.HeaderParameters.b();
				header.HeaderParameters.c(new global::a.i.n("smime-type", "enveloped-data"));
				header.HeaderParameters.c(new global::a.i.n("name", "smime.p7m"));
			}
			else
			{
				header = new Header("Content-Type", "application/pkcs7-mime");
				header.HeaderParameters = ((header.HeaderParameters != null) ? header.HeaderParameters : new global::a.i.j());
				header.HeaderParameters.c(new global::a.i.n("smime-type", "enveloped-data"));
				header.HeaderParameters.c(new global::a.i.n("name", "smime.p7m"));
				mailMessage.Headers.b(header);
			}
			Header header2 = mailMessage.Headers.a("Content-Disposition");
			if (header2 != null)
			{
				header2.Value = "attachment";
				header2.HeaderParameters = ((header2.HeaderParameters != null) ? header2.HeaderParameters : new global::a.i.j());
				header2.HeaderParameters.b();
				header2.HeaderParameters.c(new global::a.i.n("name", "smime.p7m"));
			}
			else
			{
				header2 = new Header("Content-Disposition", "attachment");
				header2.HeaderParameters = ((header2.HeaderParameters != null) ? header2.HeaderParameters : new global::a.i.j());
				header2.HeaderParameters.c(new global::a.i.n("name", "smime.p7m"));
				mailMessage.Headers.b(header2);
			}
			mailMessage.MimePart.MimePartTransferEncoding = MailTransferEncoding.Base64;
			mailMessage.Builder.Apply();
			return new MailMessage(mailMessage.GetMessageRawData());
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0002AB40 File Offset: 0x00029B40
		private MailMessage a(HeaderCollection A_0, byte[] A_1, byte[] A_2)
		{
			MailMessage mailMessage = new MailMessage();
			mailMessage.Headers.Clear();
			mailMessage.Headers.a(A_0);
			mailMessage.MimePart.SubPartsInternal.b(MimePart.Parse(A_1));
			MimePart mimePart = new MimePart(mailMessage);
			Header header = mimePart.Headers.a("Content-Type");
			if (header != null)
			{
				header.Value = "application/pkcs7-signature";
				header.HeaderParameters = ((header.HeaderParameters != null) ? header.HeaderParameters : new global::a.i.j());
				header.HeaderParameters.b();
				header.HeaderParameters.c(new global::a.i.n("name", "smime.p7m"));
			}
			else
			{
				header = new Header("Content-Type", "application/pkcs7-signature");
				header.HeaderParameters = ((header.HeaderParameters != null) ? header.HeaderParameters : new global::a.i.j());
				header.HeaderParameters.c(new global::a.i.n("name", "smime.p7s"));
				mimePart.Headers.b(header);
			}
			Header header2 = mimePart.Headers.a("Content-Disposition");
			if (header2 != null)
			{
				header2.Value = "attachment";
				header2.HeaderParameters = ((header2.HeaderParameters != null) ? header2.HeaderParameters : new global::a.i.j());
				header2.HeaderParameters.b();
				header2.HeaderParameters.c(new global::a.i.n("filename", "smime.p7s"));
			}
			else
			{
				header2 = new Header("Content-Disposition", "attachment");
				header2.HeaderParameters = ((header2.HeaderParameters != null) ? header2.HeaderParameters : new global::a.i.j());
				header2.HeaderParameters.c(new global::a.i.n("filename", "smime.p7s"));
				mimePart.Headers.b(header2);
			}
			mimePart.MimePartTransferEncoding = MailTransferEncoding.Base64;
			mimePart.PartValueAsBytes = A_2;
			mailMessage.MimePart.SubPartsInternal.b(mimePart);
			header = mailMessage.Headers.a("Content-Type");
			if (header != null)
			{
				header.Value = "multipart/signed";
				header.HeaderParameters = ((header.HeaderParameters != null) ? header.HeaderParameters : new global::a.i.j());
				header.HeaderParameters.b();
				header.HeaderParameters.c(new global::a.i.n("protocol", "application/pkcs7-signature"));
				header.HeaderParameters.c(new global::a.i.n("micalg", (this.c.Name != null && this.c.Name.Length > 0) ? this.c.Name : "unknown"));
				header.HeaderParameters.c(new global::a.i.n("boundary", mailMessage.x()));
			}
			mailMessage.Builder.Apply();
			return new MailMessage(mailMessage.GetMessageRawData());
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0002ADEF File Offset: 0x00029DEF
		private byte[] a(MailMessage A_0)
		{
			global::a.i.k.b(A_0.Headers);
			return A_0.GetMessageRawData();
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0002AE04 File Offset: 0x00029E04
		[SecuritySafeCritical]
		private SmimeResult a(byte[] A_0, CertificateStore[] A_1)
		{
			if (A_0 == null)
			{
				this.e = 21;
				throw new MailBeeInvalidArgumentException(this.e);
			}
			if (A_1 == null || A_1.Length == 0)
			{
				A_1 = new CertificateStore[1];
				try
				{
					A_1[0] = new CertificateStore("MY", CertStoreType.System, null);
				}
				catch (MailBeeException ex)
				{
					this.e = ex.ErrorCode;
					if (this.d)
					{
						throw;
					}
					return null;
				}
			}
			SmimeResult smimeResult = new SmimeResult();
			this.e = 0;
			IntPtr[] array = new IntPtr[A_1.Length];
			for (int i = 0; i < A_1.Length; i++)
			{
				if (A_1[i] != null)
				{
					array[i] = A_1[i].Handle;
				}
			}
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			uint num = (uint)A_0.Length;
			IntPtr intPtr3 = IntPtr.Zero;
			uint num2 = 0U;
			t t = default(t);
			t.a = (uint)Marshal.SizeOf(t.GetType());
			t.b = 65537U;
			t.c = (uint)array.Length;
			GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			t.d = gchandle.AddrOfPinnedObject();
			IntPtr zero = IntPtr.Zero;
			try
			{
				intPtr = Marshal.AllocHGlobal((int)t.a);
				Marshal.StructureToPtr(t, intPtr, true);
				intPtr2 = Marshal.AllocHGlobal((int)num);
				Marshal.Copy(A_0, 0, intPtr2, (int)num);
				if (ab.a.CryptDecryptMessage(intPtr, intPtr2, num, intPtr3, ref num2, ref zero) == 0)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					this.e = 1103;
					if (this.d)
					{
						throw new MailBeeSmimeWin32Exception(lastWin32Error);
					}
					return null;
				}
				else
				{
					intPtr3 = Marshal.AllocHGlobal((int)num2);
					if (ab.a.CryptDecryptMessage(intPtr, intPtr2, num, intPtr3, ref num2, ref zero) == 0)
					{
						int lastWin32Error2 = Marshal.GetLastWin32Error();
						this.e = 1103;
						if (this.d)
						{
							throw new MailBeeSmimeWin32Exception(lastWin32Error2);
						}
						return null;
					}
					else
					{
						if (zero != IntPtr.Zero)
						{
							smimeResult.b = new Certificate(zero);
						}
						byte[] array2 = new byte[num2];
						Marshal.Copy(intPtr3, array2, 0, (int)num2);
						MailMessage mailMessage = new MailMessage(array2);
						if (Smime.b(mailMessage))
						{
							Attachment attachment = mailMessage.Attachments["smime.p7m"];
							if (attachment != null)
							{
								byte[] array3 = null;
								this.a(null, attachment.GetData(), null, MessageVerificationFlags.MessageTampered | MessageVerificationFlags.SignatureExpired | MessageVerificationFlags.CertificateRevoked, null, smimeResult, false, out array3);
								if (array3 != null)
								{
									mailMessage = new MailMessage(array3);
									mailMessage.z();
									mailMessage.AttachedSignatureVerified = true;
									mailMessage.AttachedSignatureVerificationResult = smimeResult.d;
								}
							}
						}
						smimeResult.a = mailMessage;
					}
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
				if (intPtr2 != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr2);
				}
				if (intPtr3 != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr3);
				}
				gchandle.Free();
			}
			if (this.g)
			{
				smimeResult.f = new EnvelopedCms();
				smimeResult.f.Decode(A_0);
			}
			return smimeResult;
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0002B108 File Offset: 0x0002A108
		[SecuritySafeCritical]
		private byte[] a(byte[] A_0, CertificateCollection A_1)
		{
			if (A_0 == null)
			{
				this.e = 21;
				throw new MailBeeInvalidArgumentException(this.e);
			}
			if (A_1 == null || A_1.Count == 0)
			{
				this.e = 22;
				throw new MailBeeInvalidArgumentException(this.e);
			}
			this.e = 0;
			IntPtr[] array = new IntPtr[A_1.Count];
			for (int i = 0; i < A_1.Count; i++)
			{
				array[i] = A_1[i].Handle;
			}
			am am = default(am);
			am.a = (uint)Marshal.SizeOf(am);
			am.b = 65537U;
			am.c = this.a.Handle;
			am.d.a = Marshal.StringToHGlobalAnsi(this.b.Oid);
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			uint num = (uint)A_0.Length;
			IntPtr intPtr3 = IntPtr.Zero;
			uint num2 = 0U;
			GCHandle gchandle = default(GCHandle);
			byte[] array2;
			try
			{
				intPtr2 = Marshal.AllocHGlobal((int)num);
				Marshal.Copy(A_0, 0, intPtr2, (int)num);
				intPtr = Marshal.AllocHGlobal((int)am.a);
				Marshal.StructureToPtr(am, intPtr, true);
				gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
				IntPtr intPtr4 = gchandle.AddrOfPinnedObject();
				if (ab.a.CryptEncryptMessage(intPtr, (uint)array.Length, intPtr4, intPtr2, num, intPtr3, ref num2) == 0)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					this.e = 1103;
					if (this.d)
					{
						throw new MailBeeSmimeWin32Exception(lastWin32Error);
					}
					array2 = null;
				}
				else
				{
					intPtr3 = Marshal.AllocHGlobal((int)num2);
					if (ab.a.CryptEncryptMessage(intPtr, (uint)array.Length, intPtr4, intPtr2, num, intPtr3, ref num2) == 0)
					{
						int lastWin32Error2 = Marshal.GetLastWin32Error();
						this.e = 1103;
						if (this.d)
						{
							throw new MailBeeSmimeWin32Exception(lastWin32Error2);
						}
						array2 = null;
					}
					else
					{
						byte[] array3 = new byte[num2];
						Marshal.Copy(intPtr3, array3, 0, array3.Length);
						array2 = array3;
					}
				}
			}
			finally
			{
				if (am.d.a != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(am.d.a);
				}
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
				if (intPtr3 != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr3);
				}
				if (intPtr2 != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr2);
				}
				gchandle.Free();
			}
			return array2;
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0002B358 File Offset: 0x0002A358
		[SecuritySafeCritical]
		private byte[] a(byte[] A_0, Certificate A_1, Certificate[] A_2, bool A_3)
		{
			if (A_1 == null || A_0 == null)
			{
				this.e = 21;
				throw new MailBeeInvalidArgumentException(this.e);
			}
			this.e = 0;
			byte[] array = null;
			uint num = (uint)A_0.Length;
			IntPtr intPtr = Marshal.AllocHGlobal((int)num);
			Marshal.Copy(A_0, 0, intPtr, (int)num);
			ArrayList arrayList = new ArrayList();
			arrayList.Add(A_1.Handle);
			if (A_2 != null)
			{
				foreach (Certificate certificate in A_2)
				{
					arrayList.Add(certificate.Handle);
				}
			}
			IntPtr[] array2 = (IntPtr[])arrayList.ToArray(typeof(IntPtr));
			global::a.j.i i2 = default(global::a.j.i);
			i2.a = (uint)Marshal.SizeOf(i2);
			i2.b = 65537U;
			i2.c = A_1.Handle;
			i2.d.a = Marshal.StringToHGlobalAnsi(this.c.Oid);
			i2.d.b.a = 0U;
			i2.f = (uint)array2.Length;
			GCHandle gchandle = GCHandle.Alloc(array2, GCHandleType.Pinned);
			i2.g = gchandle.AddrOfPinnedObject();
			i2.j = 0U;
			i2.o = 0U;
			i2.h = 0U;
			i2.l = 0U;
			i2.n = 0U;
			i2.e = IntPtr.Zero;
			i2.k = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			int num2 = ((!A_3) ? 1 : 0);
			uint num3 = 1U;
			IntPtr[] array3 = new IntPtr[] { intPtr };
			uint[] array4 = new uint[] { num };
			IntPtr intPtr3 = IntPtr.Zero;
			uint num4 = 0U;
			GCHandle gchandle2 = default(GCHandle);
			GCHandle gchandle3 = default(GCHandle);
			try
			{
				intPtr2 = Marshal.AllocHGlobal((int)i2.a);
				Marshal.StructureToPtr(i2, intPtr2, true);
				gchandle2 = GCHandle.Alloc(array3, GCHandleType.Pinned);
				IntPtr intPtr4 = gchandle2.AddrOfPinnedObject();
				gchandle3 = GCHandle.Alloc(array4, GCHandleType.Pinned);
				IntPtr intPtr5 = gchandle3.AddrOfPinnedObject();
				if (ab.a.CryptSignMessage(intPtr2, num2, num3, intPtr4, intPtr5, intPtr3, ref num4) == 0)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					this.e = 1103;
					if (this.d)
					{
						throw new MailBeeSmimeWin32Exception(lastWin32Error);
					}
					return null;
				}
				else
				{
					intPtr3 = Marshal.AllocHGlobal((int)num4);
					if (ab.a.CryptSignMessage(intPtr2, num2, num3, intPtr4, intPtr5, intPtr3, ref num4) == 0)
					{
						int lastWin32Error2 = Marshal.GetLastWin32Error();
						this.e = 1103;
						if (this.d)
						{
							throw new MailBeeSmimeWin32Exception(lastWin32Error2);
						}
						return null;
					}
					else
					{
						array = new byte[num4];
						Marshal.Copy(intPtr3, array, 0, (int)num4);
					}
				}
			}
			finally
			{
				if (i2.d.a != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(i2.d.a);
				}
				if (intPtr2 != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr2);
				}
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
				if (intPtr3 != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr3);
				}
				gchandle2.Free();
				gchandle3.Free();
			}
			gchandle.Free();
			return array;
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0002B678 File Offset: 0x0002A678
		[SecuritySafeCritical]
		private void a(byte[] A_0, byte[] A_1, string A_2, MessageVerificationFlags A_3, CertificateStore A_4, SmimeResult A_5, bool A_6, out byte[] A_7)
		{
			A_7 = null;
			if (A_1 != null && (A_0 == null && A_6))
			{
				this.e = 21;
				throw new MailBeeInvalidArgumentException(this.e);
			}
			if (A_1 != null)
			{
				aw aw = default(aw);
				aw.a = (uint)Marshal.SizeOf(aw);
				aw.b = 65537U;
				aw.c = IntPtr.Zero;
				aw.d = IntPtr.Zero;
				aw.e = IntPtr.Zero;
				IntPtr intPtr = Marshal.AllocHGlobal((int)aw.a);
				Marshal.StructureToPtr(aw, intPtr, true);
				IntPtr zero = IntPtr.Zero;
				if (A_6)
				{
					IntPtr intPtr2 = IntPtr.Zero;
					uint num = (uint)A_1.Length;
					IntPtr intPtr3 = IntPtr.Zero;
					uint num2 = (uint)A_0.Length;
					intPtr2 = Marshal.AllocHGlobal((int)num);
					Marshal.Copy(A_1, 0, intPtr2, (int)num);
					intPtr3 = Marshal.AllocHGlobal((int)num2);
					Marshal.Copy(A_0, 0, intPtr3, (int)num2);
					IntPtr[] array = new IntPtr[] { intPtr3 };
					uint[] array2 = new uint[] { num2 };
					GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
					IntPtr intPtr4 = gchandle.AddrOfPinnedObject();
					if (ab.a.CryptVerifyDetachedMessageSignature(intPtr, 0U, intPtr2, num, 1U, intPtr4, ref array2[0], ref zero) == 0)
					{
						A_5.d |= MessageVerificationFlags.MessageTampered;
					}
					if (zero != IntPtr.Zero)
					{
						A_5.c = new Certificate(zero);
					}
					Marshal.FreeHGlobal(intPtr);
					if (intPtr2 != IntPtr.Zero)
					{
						Marshal.FreeHGlobal(intPtr2);
					}
					if (intPtr3 != IntPtr.Zero)
					{
						Marshal.FreeHGlobal(intPtr3);
					}
					gchandle.Free();
				}
				else
				{
					IntPtr intPtr5 = IntPtr.Zero;
					uint num3 = (uint)A_1.Length;
					IntPtr intPtr6 = IntPtr.Zero;
					uint num4 = 0U;
					intPtr5 = Marshal.AllocHGlobal((int)num3);
					Marshal.Copy(A_1, 0, intPtr5, (int)num3);
					if (ab.a.CryptVerifyMessageSignature(intPtr, 0U, intPtr5, num3, intPtr6, ref num4, ref zero) == 0)
					{
						A_5.d |= MessageVerificationFlags.MessageTampered;
					}
					intPtr6 = Marshal.AllocHGlobal((int)num4);
					if (ab.a.CryptVerifyMessageSignature(intPtr, 0U, intPtr5, num3, intPtr6, ref num4, ref zero) == 0)
					{
						A_5.d |= MessageVerificationFlags.MessageTampered;
					}
					A_7 = new byte[num4];
					if (intPtr6 != IntPtr.Zero)
					{
						Marshal.Copy(intPtr6, A_7, 0, (int)num4);
					}
					if (zero != IntPtr.Zero)
					{
						A_5.c = new Certificate(zero);
					}
					Marshal.FreeHGlobal(intPtr);
					if (intPtr5 != IntPtr.Zero)
					{
						Marshal.FreeHGlobal(intPtr5);
					}
					if (intPtr6 != IntPtr.Zero)
					{
						Marshal.FreeHGlobal(intPtr6);
					}
				}
			}
			if (A_5.c != null)
			{
				if ((A_3 & MessageVerificationFlags.CertificateRevoked) > MessageVerificationFlags.None && Certificate.a(A_5.c))
				{
					A_5.d |= MessageVerificationFlags.CertificateRevoked;
				}
				if ((A_3 & MessageVerificationFlags.SignatureExpired) > MessageVerificationFlags.None && A_5.c.ValidToDate < DateTime.Now)
				{
					A_5.d |= MessageVerificationFlags.SignatureExpired;
				}
				if ((A_3 & MessageVerificationFlags.SignerAndSenderDoNotMatch) > MessageVerificationFlags.None && A_2 != null && string.Compare(A_5.c.EmailAddress, A_2, true) != 0)
				{
					A_5.d |= MessageVerificationFlags.SignerAndSenderDoNotMatch;
				}
				if ((A_3 & MessageVerificationFlags.Untrusted) > MessageVerificationFlags.None && A_5.c.Validate(A_4) != CertificateValidationFlags.None)
				{
					A_5.d |= MessageVerificationFlags.Untrusted;
				}
				if (this.f)
				{
					if (A_6)
					{
						A_5.e = new SignedCms(new ContentInfo(A_0));
						A_5.e.Decode(A_1);
						return;
					}
					A_5.e = new SignedCms();
					A_5.e.Decode(A_1);
				}
			}
		}

		// Token: 0x0400070F RID: 1807
		private CryptoServiceProvider a;

		// Token: 0x04000710 RID: 1808
		private Algorithm b;

		// Token: 0x04000711 RID: 1809
		private Algorithm c;

		// Token: 0x04000712 RID: 1810
		private bool d = true;

		// Token: 0x04000713 RID: 1811
		private int e;

		// Token: 0x04000714 RID: 1812
		private bool f;

		// Token: 0x04000715 RID: 1813
		private bool g;
	}
}
