using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using a;

namespace MailBee
{
	/// <summary>
	/// This class provides methods for OAuth 1.0 authentication process.
	/// </summary>
	/// <remarks>
	/// OAuth 1.0 is now considered deprecated. Use <see cref="T:MailBee.OAuth2" /> whenever possible.
	/// <a href="OAuth2.html">OAuth 2.0 in Windows and ASP.NET MVC apps</a> guide provides
	/// lots of samples and detailed explanations on various aspects of OAuth 2.0 usage with Microsoft and Google providers.
	/// </remarks>
	/// <example>
	/// <para>Examples section contains several samples of using 2-legged and 3-legged OAuth with GMail IMAP and SMTP.</para>
	/// <para>The first sample authenticates client in Gmail IMAP via 2-legged OAuth.</para>
	/// <code lang="C#">
	/// using System;
	/// using System.Collections.Specialized;
	/// using MailBee;
	/// using MailBee.ImapMail;
	///
	/// class Sample
	/// {
	/// 	static void Main(string[] args)
	/// 	{
	/// 		string consumerKey = "";
	/// 		string consumerSecret = "";
	/// 		string userEmail = "e-mail@gmail.com";
	///
	/// 		OAuth myOAuth = new OAuth(consumerKey, consumerSecret);
	///
	/// 		StringDictionary parameters = new StringDictionary();
	/// 		parameters.Add("xoauth_requestor_id", userEmail);
	///
	/// 		// Get XOAuth key for IMAP.
	/// 		string imapXOAuthKey = myOAuth.GetXOAuthKey(
	/// 			string.Format("https://mail.google.com/mail/b/{0}/imap/", userEmail));
	///
	/// 		// Last: Login to Gmail IMAP server using XOAuth.
	/// 		Imap imp = new Imap();
	///
	/// 		// Connect to the server, login and select inbox.
	/// 		imp.Connect("imap.gmail.com", 993);
	/// 		imp.Login(null, imapXOAuthKey, AuthenticationMethods.SaslOAuth, AuthenticationOptions.None, null);
	/// 		imp.SelectFolder("INBOX");
	///
	/// 		// Processing of INBOX emails here.
	/// 		//...
	/// 		imp.Disconnect();
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// Imports System
	/// Imports System.Collections.Specialized
	/// Imports MailBee
	/// Imports MailBee.ImapMail
	///
	/// Class Sample
	/// 	Shared Sub Main(ByVal args() As String)
	/// 		Dim consumerKey As String = ""
	/// 		Dim consumerSecret As String = ""
	/// 		Dim userEmail As String = "e-mail@gmail.com"
	///
	/// 		Dim myOAuth As OAuth = New OAuth(consumerKey, consumerSecret)
	///
	/// 		Dim parameters As StringDictionary = New StringDictionary
	/// 		parameters.Add("xoauth_requestor_id", userEmail)
	///
	/// 		' Get XOAuth key for IMAP.
	/// 		Dim imapXOAuthKey As String = myOAuth.GetXOAuthKey( _
	/// 			String.Format("https://mail.google.com/mail/b/{0}/imap/", userEmail))
	///
	/// 		' Last: Login to Gmail IMAP server using XOAuth.
	/// 		Dim imp As Imap = New Imap
	///
	/// 		' Connect to the server, login and select inbox.
	/// 		imp.Connect("imap.gmail.com", 993)
	/// 		imp.Login(Nothing, imapXOAuthKey, AuthenticationMethods.SaslOAuth, AuthenticationOptions.None, Nothing)
	/// 		imp.SelectFolder("INBOX")
	///
	/// 		' Processing of INBOX emails here.
	/// 		'...
	/// 		imp.Disconnect()
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	/// <example><hr></hr>This sample authenticates client in Gmail IMAP via 3-legged OAuth with "anonymous" consumer key pairs.
	/// User may get registered his/her site for an e-mail account and specify keys from Google
	/// "Registration for Web Applications" page.
	/// <code lang="C#">
	/// using System;
	/// using System.Collections.Specialized;
	/// using MailBee;
	/// using MailBee.ImapMail;
	///
	/// class Sample
	/// {
	/// 	static void Main(string[] args)
	/// 	{
	/// 		Console.Write("Please enter your email: ");
	/// 		string userEmail = Console.ReadLine().Trim();
	///
	/// 		OAuth myOAuth = new OAuth("anonymous", "anonymous");
	///
	/// 		StringDictionary parameters = new StringDictionary();
	/// 		parameters.Add("scope", "https://mail.google.com/");
	/// 		parameters.Add(OAuth.OAuthCallbackKey, "oob");
	///
	/// 		// First: Fetch Request Token
	/// 		myOAuth.RequestToken("https://www.google.com/accounts/OAuthGetRequestToken", parameters);
	///
	/// 		// Second: Redirect to Authorization and Fire up the browser
	/// 		System.Diagnostics.Process.Start(
	/// 			myOAuth.AuthorizeToken("https://www.google.com/accounts/OAuthAuthorizeToken"));
	///
	/// 		Console.Write("Please enter the key: ");
	/// 		string key = Console.ReadLine().Trim();
	///
	/// 		// Third: Fetch Access Token
	/// 		myOAuth.AccessToken("https://www.google.com/accounts/OAuthGetAccessToken", key);
	///
	/// 		// Get XOAuth key for IMAP.
	/// 		string imapXOAuthKey = myOAuth.GetXOAuthKey(
	/// 			string.Format("https://mail.google.com/mail/b/{0}/imap/", userEmail));
	///
	/// 		// Last: Login to Gmail IMAP server using XOAuth.
	/// 		Imap imp = new Imap();
	///
	/// 		// Connect to the server, login and select inbox.
	/// 		imp.Connect("imap.gmail.com", 993);
	/// 		imp.Login(null, imapXOAuthKey, AuthenticationMethods.SaslOAuth, AuthenticationOptions.None, null);
	/// 		imp.SelectFolder("INBOX");
	///
	/// 		// Processing of INBOX emails here.
	/// 		//...
	/// 		imp.Disconnect();
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// Imports System
	/// Imports System.Collections.Specialized
	/// Imports MailBee
	/// Imports MailBee.ImapMail
	///
	/// Class Sample
	/// 	Shared Sub Main(ByVal args() As String)
	/// 		Console.Write("Please enter your email: ")
	/// 		Dim userEmail As String = Console.ReadLine().Trim()
	///
	/// 		Dim myOAuth As OAuth = New OAuth("anonymous", "anonymous")
	///
	/// 		Dim parameters As StringDictionary = New StringDictionary
	/// 		parameters.Add("scope", "https://mail.google.com/")
	/// 		parameters.Add(OAuth.OAuthCallbackKey, "oob")
	///
	/// 		' First: Fetch Request Token
	/// 		myOAuth.RequestToken("https://www.google.com/accounts/OAuthGetRequestToken", parameters)
	///
	/// 		' Second: Redirect to Authorization and Fire up the browser
	/// 		System.Diagnostics.Process.Start( _
	/// 			myOAuth.AuthorizeToken("https://www.google.com/accounts/OAuthAuthorizeToken"))
	///
	/// 		Console.Write("Please enter the key: ")
	/// 		Dim key As String = Console.ReadLine().Trim()
	///
	/// 		' Third: Fetch Access Token
	/// 		myOAuth.AccessToken("https://www.google.com/accounts/OAuthGetAccessToken", key)
	///
	/// 		' Get XOAuth key for IMAP.
	/// 		Dim imapXOAuthKey As String = myOAuth.GetXOAuthKey( _
	/// 			String.Format("https://mail.google.com/mail/b/{0}/imap/", userEmail))
	///
	/// 		' Last: Login to Gmail IMAP server using XOAuth.
	/// 		Dim imp As Imap = New Imap
	///
	/// 		' Connect to the server, login and select inbox.
	/// 		imp.Connect("imap.gmail.com", 993)
	/// 		imp.Login(Nothing, imapXOAuthKey, AuthenticationMethods.SaslOAuth, AuthenticationOptions.None, Nothing)
	/// 		imp.SelectFolder("INBOX")
	///
	/// 		' Processing of INBOX emails here.
	/// 		'...
	/// 		imp.Disconnect()
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	/// <example><hr></hr>This sample authenticates client in Gmail SMTP via 3-legged OAuth with "anonymous" consumer key pairs
	/// and sends e-mail message.
	/// <code lang="C#">
	/// using System;
	/// using System.Collections.Specialized;
	/// using MailBee;
	/// using MailBee.SmtpMail;
	///
	/// class Sample
	/// {
	/// 	static void Main(string[] args)
	/// 	{
	/// 		Console.Write("Please enter your email: ");
	/// 		string userEmail = Console.ReadLine().Trim();
	///
	/// 		OAuth myOAuth = new OAuth("anonymous", "anonymous");
	///
	/// 		StringDictionary parameters = new StringDictionary();
	/// 		parameters.Add("scope", "https://mail.google.com/");
	/// 		parameters.Add(OAuth.OAuthCallbackKey, "oob");
	///
	/// 		// First: Fetch Request Token
	/// 		myOAuth.RequestToken("https://www.google.com/accounts/OAuthGetRequestToken", parameters);
	///
	/// 		// Second: Redirect to Authorization and Fire up the browser
	/// 		System.Diagnostics.Process.Start(
	/// 			myOAuth.AuthorizeToken("https://www.google.com/accounts/OAuthAuthorizeToken"));
	///
	/// 		Console.Write("Please enter the key: ");
	/// 		string key = Console.ReadLine().Trim();
	///
	/// 		// Third: Fetch Access Token
	/// 		myOAuth.AccessToken("https://www.google.com/accounts/OAuthGetAccessToken", key);
	///
	/// 		// Get XOAuth key for IMAP.
	/// 		string smtpXOAuthKey = myOAuth.GetXOAuthKey(
	/// 			string.Format("https://mail.google.com/mail/b/{0}/smtp/", userEmail));
	///
	/// 		// Last: Login to Gmail SMTP server using XOAuth.
	///
	/// 		// Connect to the server, login and send e-mail.
	/// 		SmtpServer server = new SmtpServer("smtp.gmail.com", 465, 0);
	/// 		server.AuthMethods = AuthenticationMethods.SaslOAuth;
	/// 		server.AccountName = null;
	/// 		server.Password = smtpXOAuthKey;
	///
	/// 		Smtp mailer = new Smtp();
	///
	/// 		mailer.From.AsString = userEmail;
	/// 		mailer.To.Add("e-mail@host.com");
	/// 		mailer.Subject = "My subject";
	/// 		mailer.BodyPlainText = "Text body";
	///
	/// 		mailer.SmtpServers.Add(server);
	/// 		mailer.Send();
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// Imports System
	/// Imports System.Collections.Specialized
	/// Imports MailBee
	/// Imports MailBee.SmtpMail
	///
	/// Class Sample
	/// 	Shared Sub Main(ByVal args() As String)
	/// 		Console.Write("Please enter your email: ")
	/// 		Dim userEmail As String = Console.ReadLine().Trim()
	///
	/// 		Dim myOAuth As OAuth = New OAuth("anonymous", "anonymous")
	///
	/// 		Dim parameters As StringDictionary = New StringDictionary
	/// 		parameters.Add("scope", "https://mail.google.com/")
	/// 		parameters.Add(OAuth.OAuthCallbackKey, "oob")
	///
	/// 		' First: Fetch Request Token
	/// 		myOAuth.RequestToken("https://www.google.com/accounts/OAuthGetRequestToken", parameters)
	///
	/// 		' Second: Redirect to Authorization and Fire up the browser
	/// 		System.Diagnostics.Process.Start( _
	/// 			myOAuth.AuthorizeToken("https://www.google.com/accounts/OAuthAuthorizeToken"))
	///
	/// 		Console.Write("Please enter the key: ")
	/// 		Dim key As String = Console.ReadLine().Trim()
	///
	/// 		' Third: Fetch Access Token
	/// 		myOAuth.AccessToken("https://www.google.com/accounts/OAuthGetAccessToken", key)
	///
	/// 		' Get XOAuth key for IMAP.
	/// 		Dim smtpXOAuthKey As String = myOAuth.GetXOAuthKey( _
	/// 			String.Format("https://mail.google.com/mail/b/{0}/smtp/", userEmail))
	///
	/// 		' Last: Login to Gmail SMTP server using XOAuth.
	///
	/// 		' Connect to the server, login and send e-mail.
	/// 		Dim server As SmtpServer = New SmtpServer("smtp.gmail.com", 465, 0)
	/// 		server.AuthMethods = AuthenticationMethods.SaslOAuth
	/// 		server.AccountName = Nothing
	/// 		server.Password = smtpXOAuthKey
	///
	/// 		Dim mailer As Smtp = New Smtp
	///
	/// 		mailer.From.AsString = userEmail
	/// 		mailer.To.Add("e-mail@host.com")
	/// 		mailer.Subject = "My subject"
	/// 		mailer.BodyPlainText = "Text body"
	///
	/// 		mailer.SmtpServers.Add(server)
	/// 		mailer.Send()
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	/// <example><hr></hr>This sample authenticates client in Yahoo OAuth with keys, received after application
	/// registration in Yahoo. See <a href="http://developer.yahoo.com/oauth/guide/oauth-guide.html">Yahoo! OAuth Quick Start Guide</a>
	/// for additional information.
	/// <code lang="C#">
	/// using System;
	/// using System.Collections.Specialized;
	/// using MailBee;
	///
	/// class Sample
	/// {
	/// 	static void Main(string[] args)
	/// 	{
	/// 		string consumerKey = "";
	/// 		string consumerSecret = "";
	///
	/// 		Console.Write("Please enter your email: ");
	/// 		string userEmail = Console.ReadLine().Trim();
	///
	/// 		OAuth myOAuth = new OAuth(consumerKey, consumerSecret);
	///
	/// 		StringDictionary parameters = new StringDictionary();
	/// 		parameters.Add(OAuth.OAuthCallbackKey, "oob");
	///
	/// 		// First: Fetch Request Token
	/// 		myOAuth.RequestToken("https://api.login.yahoo.com/oauth/v2/get_request_token", parameters);
	///
	/// 		// Second: Redirect to Authorization and Fire up the browser
	/// 		System.Diagnostics.Process.Start(
	/// 			myOAuth.AuthorizeToken("https://api.login.yahoo.com/oauth/v2/request_auth"));
	///
	/// 		Console.Write("Please enter the key: ");
	/// 		string key = Console.ReadLine().Trim();
	///
	/// 		// Third: Fetch Access Token
	/// 		myOAuth.AccessToken("https://api.login.yahoo.com/oauth/v2/get_token", key);
	///
	/// 		Console.WriteLine("Token: " + myOAuth.Token);
	/// 		Console.WriteLine("Token Secret: " + myOAuth.TokenSecret);
	/// 		Console.ReadLine();
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// Imports System.Collections.Specialized
	/// Imports MailBee
	///
	/// Class Sample
	/// 	Shared Sub Main(ByVal args() As String)
	/// 		Dim consumerKey As String = ""
	/// 		Dim consumerSecret As String = ""
	///
	/// 		Console.Write("Please enter your email: ")
	/// 		Dim userEmail As String = Console.ReadLine().Trim()
	///
	/// 		Dim myOAuth As OAuth = New OAuth(consumerKey, consumerSecret)
	///
	/// 		Dim parameters As StringDictionary = New StringDictionary
	/// 		parameters.Add(OAuth.OAuthCallbackKey, "oob")
	///
	/// 		' First: Fetch Request Token
	/// 		myOAuth.RequestToken("https://api.login.yahoo.com/oauth/v2/get_request_token", parameters)
	///
	/// 		' Second: Redirect to Authorization and Fire up the browser
	/// 		System.Diagnostics.Process.Start( _
	/// 		 myOAuth.AuthorizeToken("https://api.login.yahoo.com/oauth/v2/request_auth"))
	///
	/// 		Console.Write("Please enter the key: ")
	/// 		Dim key As String = Console.ReadLine().Trim()
	///
	/// 		' Third: Fetch Access Token
	/// 		myOAuth.AccessToken("https://api.login.yahoo.com/oauth/v2/get_token", key)
	///
	/// 		Console.WriteLine("Token: " + myOAuth.Token)
	/// 		Console.WriteLine("Token Secret: " + myOAuth.TokenSecret)
	/// 		Console.ReadLine()
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	// Token: 0x02000019 RID: 25
	public class OAuth
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x00006860 File Offset: 0x00005860
		private OAuth(string A_0, string A_1, OAuth.a A_2)
		{
			if (A_0 == null || A_0 == string.Empty || A_1 == null || A_1 == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			this.p = A_0;
			this.q = A_1;
			this.w = A_2;
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:MailBee.OAuth" /> object with a consumer key pair.
		/// </summary>
		/// <param name="consumerKey">A string value with a consumer public key.</param>
		/// <param name="consumerSecret">A string value with a consumer secret key.</param>
		/// <remarks>For GMail 3-legged IMAP/SMTP OAuth you can use <i>"anonymous", "anonymous"</i> key pair or
		/// get a registered site for an e-mail account and specify the keys from Google
		/// "Registration for Web Applications" page.
		/// For GMail 2-legged OAuth you should register and get key pair from Google.</remarks>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="consumerKey" /> or <paramref name="consumerSecret" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or an empty string.
		/// </exception>
		// Token: 0x060000E2 RID: 226 RVA: 0x000068C6 File Offset: 0x000058C6
		public OAuth(string consumerKey, string consumerSecret)
			: this(consumerKey, consumerSecret, OAuth.a.a)
		{
		}

		/// <summary>
		/// Enables or disables OpenID + OAuth mode.
		/// <seealso cref="T:MailBee.OpenID" />
		/// </summary>
		/// <value>
		/// The default value is <b>false</b> which means that OpenID + OAuth mode is disabled.
		/// </value>
		/// <remarks>
		/// This mode should be enabled for using with <see cref="T:MailBee.OpenID" /> class.
		/// </remarks>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x000068D1 File Offset: 0x000058D1
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x000068D9 File Offset: 0x000058D9
		public bool EnableOpenIDHybrid
		{
			get
			{
				return this.z;
			}
			set
			{
				this.z = value;
			}
		}

		/// <overloads>Fetches Request Token from the specified URI.</overloads>
		/// <summary>
		/// Fetches Request Token from the specified URI.
		/// </summary>
		/// <param name="uri">An URI (URL) for sending HTTP request.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="uri" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeDataParsingException">An URI has incorrect format.</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeWebException">HTTP connection error occurred.</exception>
		/// <example>See <see cref="T:MailBee.OAuth" /> topic for the example.</example>
		// Token: 0x060000E5 RID: 229 RVA: 0x000068E2 File Offset: 0x000058E2
		public void RequestToken(string uri)
		{
			this.RequestToken(uri, null);
		}

		/// <summary>
		/// Fetches Request Token from the specified URI passing extra parameters in that URI.
		/// </summary>
		/// <param name="uri">An URI for sending HTTP request.</param>
		/// <param name="parameters">A <see cref="T:System.Collections.Specialized.StringDictionary" /> object with the parameters list.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="uri" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeDataParsingException">An URI has incorrect format.</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeWebException">HTTP connection error occurred.</exception>
		/// <example>See <see cref="T:MailBee.OAuth" /> topic for the example.</example>
		// Token: 0x060000E6 RID: 230 RVA: 0x000068EC File Offset: 0x000058EC
		public void RequestToken(string uri, StringDictionary parameters)
		{
			if (uri == null || uri == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			if (parameters == null)
			{
				parameters = new StringDictionary();
			}
			this.u = this.a();
			this.t = this.b();
			string text2;
			string text3;
			string text = this.b(this.a(uri, parameters, out text2, out text3));
			text3 += string.Format("&{0}={1}", "oauth_signature", OAuth.a(text));
			StringDictionary stringDictionary = this.c(string.Format("{0}?{1}", text2, text3));
			this.r = stringDictionary["oauth_token"];
			this.s = stringDictionary["oauth_token_secret"];
			this.x = true;
		}

		/// <overloads>Fetches Authorize Token from the specified URI.</overloads>
		/// <summary>
		/// Fetches Request Authorize from the specified URI (URL).
		/// </summary>
		/// <param name="uri">A URI for producing HTTP request string.</param>
		/// <returns>A string with the URI for authentication process in the end user's browser.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="uri" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException"><see cref="M:MailBee.OAuth.RequestToken(System.String)" /> should be called first.</exception>
		/// <example>See <see cref="T:MailBee.OAuth" /> topic for the example.</example>
		// Token: 0x060000E7 RID: 231 RVA: 0x0000699E File Offset: 0x0000599E
		public string AuthorizeToken(string uri)
		{
			return this.AuthorizeToken(uri, null);
		}

		/// <summary>
		/// Fetches Request Authorize from the specified URI passing extra parameters in that URI.
		/// </summary>
		/// <param name="uri">A URI for producing HTTP request string.</param>
		/// <param name="parameters">A <see cref="T:System.Collections.Specialized.StringDictionary" /> object with the parameters list.</param>
		/// <returns>A string with URI for authentication process in client browser.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="uri" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException"><see cref="M:MailBee.OAuth.RequestToken(System.String)" /> should be called first.</exception>
		/// <example>See <see cref="T:MailBee.OAuth" /> topic for the example.</example>
		// Token: 0x060000E8 RID: 232 RVA: 0x000069A8 File Offset: 0x000059A8
		public string AuthorizeToken(string uri, StringDictionary parameters)
		{
			if (uri == null || uri == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			if (!this.x)
			{
				throw new MailBeeInvalidStateException(11);
			}
			if (parameters == null)
			{
				parameters = new StringDictionary();
			}
			string text2;
			string text3;
			string text = this.b(this.a(uri, parameters, out text2, out text3));
			text3 += string.Format("&{0}={1}", "oauth_signature", OAuth.a(text));
			this.x = false;
			this.y = true;
			return string.Format("{0}?{1}", text2, text3);
		}

		/// <overloads>Fetches Access Token from the specified URI.</overloads>
		/// <summary>
		/// Fetches Request Access from the specified URI
		/// </summary>
		/// <param name="uri">A URI for sending HTTP request.</param>
		/// <param name="key">A string with the verification code from the end user's browser authentication process.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="uri" /> or <paramref name="key" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or an empty string.
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeDataParsingException">A URI has incorrect format.</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeWebException">HTTP connection error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException"><see cref="M:MailBee.OAuth.AuthorizeToken(System.String)" /> should be called first.</exception>
		/// <example>See <see cref="T:MailBee.OAuth" /> topic for the example.</example>
		// Token: 0x060000E9 RID: 233 RVA: 0x00006A30 File Offset: 0x00005A30
		public void AccessToken(string uri, string key)
		{
			this.AccessToken(uri, key, null);
		}

		/// <summary>
		/// Fetches Request Access from the specified URI passing extra parameters in that URI.
		/// </summary>
		/// <param name="uri">An URI for sending HTTP request.</param>
		/// <param name="key">A string with the verification code from the end user's browser authentication process.</param>
		/// <param name="parameters">A <see cref="T:System.Collections.Specialized.StringDictionary" /> object with the parameters list.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="uri" /> or <paramref name="key" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or an empty string.
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeDataParsingException">A URI has incorrect format.</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeWebException">HTTP connection error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException"><see cref="M:MailBee.OAuth.AuthorizeToken(System.String)" /> should be called first.</exception>
		/// <example>See <see cref="T:MailBee.OAuth" /> topic for the example.</example>
		// Token: 0x060000EA RID: 234 RVA: 0x00006A3C File Offset: 0x00005A3C
		public void AccessToken(string uri, string key, StringDictionary parameters)
		{
			if (uri == null || key == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (uri == string.Empty || key == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			if (!this.z && !this.y)
			{
				throw new MailBeeInvalidStateException(11);
			}
			if (parameters == null)
			{
				parameters = new StringDictionary();
			}
			this.u = this.a();
			this.t = this.b();
			if (!this.z)
			{
				parameters.Add("oauth_verifier", key);
			}
			else
			{
				parameters.Add("oauth_token", key);
			}
			string text2;
			string text3;
			string text = this.b(this.a(uri, parameters, out text2, out text3));
			text3 += string.Format("&{0}={1}", "oauth_signature", OAuth.a(text));
			StringDictionary stringDictionary = this.c(string.Format("{0}?{1}", text2, text3));
			this.r = stringDictionary["oauth_token"];
			this.s = stringDictionary["oauth_token_secret"];
			this.y = false;
		}

		/// <summary>
		/// Gets token key from OAuth provider.
		/// </summary>
		/// <value>A string with token key.</value>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00006B40 File Offset: 0x00005B40
		public string Token
		{
			get
			{
				return this.r;
			}
		}

		/// <summary>
		/// Gets token secret key from OAuth provider.
		/// </summary>
		/// <value>A string with token secret key.</value>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00006B48 File Offset: 0x00005B48
		public string TokenSecret
		{
			get
			{
				return this.s;
			}
		}

		/// <overloads>Fetches XOAuth Key from the specified URI for IMAP/SMTP authentication.</overloads>
		/// <summary>
		/// Fetches XOAuth key from the specified URI.
		/// </summary>
		/// <param name="uri">An URI for producing XOAuth key string.</param>
		/// <returns>A string with URI for XOAuth authentication process for IMAP/SMTP.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="uri" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.
		/// </exception>
		/// <example>See <see cref="T:MailBee.OAuth" /> topic for the example.</example>
		// Token: 0x060000ED RID: 237 RVA: 0x00006B50 File Offset: 0x00005B50
		public string GetXOAuthKey(string uri)
		{
			return this.GetXOAuthKey(uri, new StringDictionary());
		}

		/// <summary>
		/// Fetches XOAuth key from the specified URI passing extra parameters in that URI.
		/// </summary>
		/// <param name="uri">A URI for producing XOAuth key string.</param>
		/// <param name="parameters">A <see cref="T:System.Collections.Specialized.StringDictionary" /> object with parameters list.</param>
		/// <returns>A string with the URI for XOAuth authentication process for IMAP/SMTP.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="uri" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.
		/// </exception>
		/// <remarks>The return value of this method is what you then supply as a password when calling <b>Login</b>
		/// method of IMAP or SMTP component. Moreover, this value can be used not only with MailBee, you can pass it
		/// as OAuth key to any implementation of XOAUTH authentication.</remarks>
		/// <example>See <see cref="T:MailBee.OAuth" /> topic for the example.</example>
		// Token: 0x060000EE RID: 238 RVA: 0x00006B60 File Offset: 0x00005B60
		public string GetXOAuthKey(string uri, StringDictionary parameters)
		{
			if (uri == null || uri == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			string text2;
			string text3;
			string text = this.b(this.a(uri, parameters, out text2, out text3));
			text3 += string.Format("&{0}={1}", "oauth_signature", OAuth.a(text));
			string[] array = text3.Split(new char[] { '&' });
			StringBuilder stringBuilder = new StringBuilder();
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split(new char[] { '=' }, 2);
				stringBuilder.Append((stringBuilder.ToString() == string.Empty) ? string.Format("{0}=\"{1}\"", array3[0], array3[1]) : string.Format(",{0}=\"{1}\"", array3[0], array3[1]));
			}
			return string.Format("GET {0} {1}", text2, stringBuilder.ToString());
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006C48 File Offset: 0x00005C48
		private StringDictionary c(string A_0)
		{
			WebRequest webRequest = null;
			HttpWebResponse httpWebResponse = null;
			Stream stream = null;
			StreamReader streamReader = null;
			string text = string.Empty;
			try
			{
				webRequest = WebRequest.Create(A_0);
			}
			catch (UriFormatException ex)
			{
				throw new MailBeeDataParsingException(44, ex);
			}
			try
			{
				httpWebResponse = (HttpWebResponse)webRequest.GetResponse();
				stream = httpWebResponse.GetResponseStream();
				streamReader = new StreamReader(stream);
				text = streamReader.ReadToEnd();
			}
			catch (IOException ex2)
			{
				throw new MailBeeStreamException(30, ex2);
			}
			catch (WebException ex3)
			{
				throw new MailBeeWebException(34, ex3);
			}
			finally
			{
				if (streamReader != null)
				{
					streamReader.Close();
				}
				if (stream != null)
				{
					stream.Close();
				}
				if (httpWebResponse != null)
				{
					httpWebResponse.Close();
				}
			}
			StringDictionary stringDictionary = new StringDictionary();
			string[] array = text.Split(new char[] { '&' });
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(new char[] { '=' }, 2);
				if (array2.Length == 2)
				{
					stringDictionary.Add(array2[0], array2[1]);
				}
			}
			return stringDictionary;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00006D64 File Offset: 0x00005D64
		private string a(string A_0, StringDictionary A_1, out string A_2, out string A_3)
		{
			if (A_0 == null || A_0 == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			StringDictionary stringDictionary = new StringDictionary();
			foreach (object obj in A_1.Keys)
			{
				string text = (string)obj;
				stringDictionary[text] = OAuth.a(A_1[text]);
			}
			A_1 = stringDictionary;
			Uri uri = new Uri(A_0);
			this.a(A_1, uri.Query);
			A_1.Add("oauth_version", "1.0");
			A_1.Add("oauth_nonce", this.u);
			A_1.Add("oauth_timestamp", this.t);
			switch (this.w)
			{
			case OAuth.a.a:
				A_1.Add("oauth_signature_method", "HMAC-SHA1");
				break;
			case OAuth.a.b:
				A_1.Add("oauth_signature_method", "PLAINTEXT");
				break;
			case OAuth.a.c:
				A_1.Add("oauth_signature_method", "RSA-SHA1");
				break;
			}
			A_1.Add("oauth_consumer_key", OAuth.a(this.p));
			if (this.r != null)
			{
				A_1.Add("oauth_token", this.r);
			}
			A_3 = OAuth.a(A_1);
			A_2 = string.Format("{0}://{1}", uri.Scheme, uri.Host);
			if ((!(uri.Scheme == "http") || uri.Port != 80) && (!(uri.Scheme == "https") || uri.Port != 443))
			{
				A_2 = A_2 + ":" + uri.Port;
			}
			A_2 += uri.AbsolutePath;
			return string.Format("GET&{0}&{1}", OAuth.a(A_2), OAuth.a(A_3));
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00006F50 File Offset: 0x00005F50
		private string b(string A_0)
		{
			switch (this.w)
			{
			case OAuth.a.a:
			{
				HMACSHA1 hmacsha = new HMACSHA1();
				hmacsha.Key = Encoding.ASCII.GetBytes(string.Format("{0}&{1}", OAuth.a(this.q), (this.s == string.Empty) ? string.Empty : this.s));
				byte[] bytes = Encoding.ASCII.GetBytes(A_0);
				return Convert.ToBase64String(hmacsha.ComputeHash(bytes));
			}
			case OAuth.a.b:
				return au.g(string.Format("{0}&{1}", this.q, this.s));
			case OAuth.a.c:
				throw new NotImplementedException();
			default:
				throw new ArgumentException("Unknown signature type", "signatureType");
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00007010 File Offset: 0x00006010
		private void a(StringDictionary A_0, string A_1)
		{
			if (A_1.StartsWith("?"))
			{
				A_1 = A_1.Remove(0, 1);
			}
			if (A_1 != null && A_1 != string.Empty)
			{
				foreach (string text in A_1.Split(new char[] { '&' }))
				{
					if (text != null && text != string.Empty && !text.StartsWith("oauth_"))
					{
						string[] array2 = text.Split(new char[] { '=' }, 2);
						if (array2.Length == 2)
						{
							A_0.Add(array2[0], array2[1]);
						}
						else
						{
							A_0.Add(text, string.Empty);
						}
					}
				}
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000070BC File Offset: 0x000060BC
		internal static string a(StringDictionary A_0)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in A_0.Keys)
			{
				string text = (string)obj;
				arrayList.Add(string.Format("{0}={1}", text, A_0[text]));
			}
			StringBuilder stringBuilder = new StringBuilder();
			arrayList.Sort();
			for (int i = 0; i < arrayList.Count; i++)
			{
				stringBuilder.Append(arrayList[i]);
				if (i < arrayList.Count - 1)
				{
					stringBuilder.Append("&");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00007180 File Offset: 0x00006180
		internal static string a(string A_0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in A_0)
			{
				if ("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-_.~".IndexOf(c) != -1)
				{
					stringBuilder.Append(c);
				}
				else
				{
					stringBuilder.Append("%" + string.Format("{0:X2}", (int)c));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000071F0 File Offset: 0x000061F0
		private string b()
		{
			return Convert.ToInt64((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalSeconds).ToString();
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000722C File Offset: 0x0000622C
		private string a()
		{
			return this.v.Next(123400, 9999999).ToString();
		}

		// Token: 0x0400007D RID: 125
		private const string a = "HMAC-SHA1";

		// Token: 0x0400007E RID: 126
		private const string b = "PLAINTEXT";

		// Token: 0x0400007F RID: 127
		private const string c = "RSA-SHA1";

		// Token: 0x04000080 RID: 128
		private const string d = "1.0";

		// Token: 0x04000081 RID: 129
		private const string e = "oauth_";

		// Token: 0x04000082 RID: 130
		private const string f = "oauth_consumer_key";

		/// <summary>
		/// The parameter name for setting callback URI.
		/// </summary>
		// Token: 0x04000083 RID: 131
		public const string OAuthCallbackKey = "oauth_callback";

		// Token: 0x04000084 RID: 132
		private const string g = "oauth_version";

		// Token: 0x04000085 RID: 133
		private const string h = "oauth_signature_method";

		// Token: 0x04000086 RID: 134
		private const string i = "oauth_signature";

		// Token: 0x04000087 RID: 135
		private const string j = "oauth_timestamp";

		// Token: 0x04000088 RID: 136
		private const string k = "oauth_nonce";

		// Token: 0x04000089 RID: 137
		private const string l = "oauth_token";

		// Token: 0x0400008A RID: 138
		private const string m = "oauth_token_secret";

		// Token: 0x0400008B RID: 139
		private const string n = "oauth_verifier";

		// Token: 0x0400008C RID: 140
		private const string o = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-_.~";

		// Token: 0x0400008D RID: 141
		private string p;

		// Token: 0x0400008E RID: 142
		private string q;

		// Token: 0x0400008F RID: 143
		private string r;

		// Token: 0x04000090 RID: 144
		private string s = string.Empty;

		// Token: 0x04000091 RID: 145
		private string t;

		// Token: 0x04000092 RID: 146
		private string u;

		// Token: 0x04000093 RID: 147
		private Random v = new Random();

		// Token: 0x04000094 RID: 148
		private OAuth.a w;

		// Token: 0x04000095 RID: 149
		private bool x;

		// Token: 0x04000096 RID: 150
		private bool y;

		// Token: 0x04000097 RID: 151
		private bool z;

		// Token: 0x0200001A RID: 26
		private enum a
		{
			// Token: 0x04000099 RID: 153
			a,
			// Token: 0x0400009A RID: 154
			b,
			// Token: 0x0400009B RID: 155
			c
		}
	}
}
