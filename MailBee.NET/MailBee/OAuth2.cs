using System;
using System.Collections.Specialized;

namespace MailBee
{
	/// <summary>
	/// This class provides methods for OAuth 2.0 authentication process.
	/// </summary>
	/// <remarks>
	/// <para>OAuth enables websites or applications to access users' mailboxes and profile data without requiring users
	/// to disclose their credentials to these web sites or applications.
	/// It means that a 3d party application doesn't need to get the username and the password to access data via API
	/// from the restricted application.</para>
	/// <para>For instance, your application can ask the user to authorize its attempt to access data in their Gmail or Outlook.com mailbox.
	/// MailBee provides your application with the URL on Google or Microsoft web site which should be opened in the browser. The page asks the user if they confirm that
	/// your application is trusted to access their mailbox. If the user confirms that, Google or Microsoft returns the authorization key.
	/// The application then use this key to get an access token from Google or Microsoft server, and then you can then use it with OAuth 2.0 method when logging in Gmail or Microsoft account
	/// of the user. The same will work for any OAuth 2.0 capable provider which supports XOAUTH2 extension in their IMAP or SMTP service.</para>
	/// <para>The methods of this class help you complete OAuth 2.0 authorization process and get OAuth keys which can be used
	/// for authentication on IMAP/SMTP servers that support XOAUTH2 extension. You can also use this class to get OAuth 2.0 keys for
	/// other purposes with any software capable of OAuth 2.0 authentication because the produced keys are not specific to MailBee.</para>
	/// <note>You can refer to <a href="OAuth2.html">OAuth 2.0 in Windows and ASP.NET MVC apps</a> topic for detailed
	/// tutorials on using OAuth 2.0 with Outlook.com, Live.com, Hotmail.com, Gmail (including Google Apps specific case, Service Accounts).
	/// The tutorials cover many related aspects such as refresh tokens, passing OAuth authorization code from OAuth providers' web sites to the application,
	/// IIS configuration, etc.</note>
	/// </remarks>
	/// <example>
	/// <para>This sample authenticates client in Gmail IMAP via OAuth 2.0 using DotNetOpenAuth library (.NET 3.5+).
	/// User should get registered their application as described here: <a href="https://developers.google.com/api-client-library/dotnet/guide/aaa_oauth" target="_blank">https://developers.google.com/api-client-library/dotnet/guide/aaa_oauth</a>
	/// and specify the keys received from Google in the application code (<c>clientID</c> and <c>clientSecret</c> variables) along with their e-mail address. The keys can be generated in Google Developers Console at <a href="https://console.developers.google.com" target="_blank">https://console.developers.google.com</a>,
	/// where you select your project and then "APIs &amp; auth" / "Credentials".</para>
	/// <para>Another and better way of doing OAuth 2.0 with Google is using Google API Auth Client library described in <a href="OAuth2GoogleRegularAccountsInstalledApps.html">OAuth 2.0 for Google Regular Accounts (installed applications)</a> tutorial.
	/// Note that Google API requires .NET 4.0 or higher. You can find the example at <see cref="M:MailBee.OAuth2.GetXOAuthKeyStatic(System.String,System.String)" /> topic.</para>
	/// <code lang="C#">
	/// using System;
	/// using System.Collections.Specialized;
	/// using MailBee;
	/// using MailBee.ImapMail;
	/// using DotNetOpenAuth.OAuth2;
	///
	/// class Sample
	/// {
	/// 	static string GetAccessToken(string clientID, string clientSecret, string key)
	/// 	{
	/// 		UserAgentClient consumer;
	/// 		IAuthorizationState grantedAccess;
	///
	/// 		// Second: Fetch Access Token
	/// 		StringDictionary parameters2 = new StringDictionary();
	/// 		parameters2.Add(OAuth2.RedirectUriKey, "urn:ietf:wg:oauth:2.0:oob");
	///
	/// 		string uri = "https://accounts.google.com/o/oauth2/token";
	///
	/// 		AuthorizationServerDescription server = new AuthorizationServerDescription();
	/// 		server.TokenEndpoint = new Uri(uri);
	/// 		server.ProtocolVersion = ProtocolVersion.V20;
	///
	/// 		consumer = new UserAgentClient(server, clientID, clientSecret);
	///
	/// 		consumer.ClientCredentialApplicator = ClientCredentialApplicator.PostParameter(clientSecret);
	///
	/// 		IAuthorizationState authorizationState = new AuthorizationState(null);
	///
	/// 		if (parameters2.ContainsKey(OAuth2.RedirectUriKey))
	/// 		{
	/// 			authorizationState.Callback = new Uri(parameters2[OAuth2.RedirectUriKey]);
	/// 		}
	///
	/// 		// Build a generic URL containing the auth code.
	/// 		// This is done here as we cannot modify the DotNetOpenAuth library 
	/// 		// and the underlying method only allows parsing an URL as a method 
	/// 		// of retrieving the AuthorizationState.
	/// 		string url = "http://example.com/?code=" + key;
	///
	/// 		try
	/// 		{
	/// 			grantedAccess = consumer.ProcessUserAuthorization(new Uri(url), authorizationState);
	/// 		}
	/// 		catch (DotNetOpenAuth.Messaging.ProtocolException e)
	/// 		{
	/// 			Console.WriteLine(e.Message);
	/// 			return null;
	/// 		}
	///
	/// 		return grantedAccess.AccessToken;
	/// 	}
	///
	/// 	static void Main(string[] args)
	/// 	{
	/// 		string clientID = "somewhat like 628470012345.apps.googleusercontent.com";
	/// 		string clientSecret = "somewhat like 8IbRSofadFQ7ThjClxp8GBa2";
	/// 		string userEmail = "john.doe@gmail.com";
	///
	/// 		OAuth2 myOAuth2 = new OAuth2(clientID, clientSecret);
	///
	/// 		StringDictionary parameters1 = new StringDictionary();
	/// 		parameters1.Add(OAuth2.Scope, "https://mail.google.com/");
	/// 		parameters1.Add(OAuth2.RedirectUriKey, "urn:ietf:wg:oauth:2.0:oob");
	/// 		parameters1.Add(OAuth2.ResponseTypeKey, "code");
	///
	/// 		// First: Redirect to Authorization and Fire up the browser
	/// 		System.Diagnostics.Process.Start(
	/// 			myOAuth2.AuthorizeToken("https://accounts.google.com/o/oauth2/auth", parameters1));
	///
	/// 		Console.Write("Please enter the Authorization key from Google: ");
	/// 		string key = Console.ReadLine().Trim();
	///
	/// 		// Second: Fetch Access Token
	/// 		string accessToken = GetAccessToken(clientID, clientSecret, key);
	/// 		if (accessToken == null)
	/// 		{
	/// 			return;
	/// 		}
	///
	/// 		// Get XOAuth key for IMAP.
	/// 		string imapXOAuthKey = myOAuth2.GetXOAuthKey(userEmail, accessToken);
	///
	/// 		Imap imp = new Imap();
	///
	/// 		// In the log, you can find the actual search queries sent to the server.
	/// 		imp.Log.Filename = "C:\\Temp\\log.txt";
	/// 		imp.Log.Enabled = true;
	/// 		imp.Log.Clear();
	///
	/// 		imp.Connect("imap.gmail.com", 993);
	/// 		imp.Login(null, imapXOAuthKey, AuthenticationMethods.SaslOAuth2, AuthenticationOptions.None, null);
	/// 		imp.SelectFolder("INBOX");
	///
	/// 		Console.WriteLine(imp.MessageCount.ToString() + " message(s) in INBOX");
	///
	/// 		imp.Disconnect();
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// Imports System.Collections.Specialized
	/// Imports MailBee
	/// Imports MailBee.ImapMail
	/// Imports DotNetOpenAuth.OAuth2
	///
	/// Class Sample
	/// 	Shared Function GetAccessToken(clientID As String, clientSecret As String, key As String) As String
	/// 		Dim consumer As UserAgentClient
	/// 		Dim grantedAccess As IAuthorizationState
	///
	/// 		' Second: Fetch Access Token
	/// 		Dim parameters2 As New StringDictionary()
	/// 		parameters2.Add(OAuth2.RedirectUriKey, "urn:ietf:wg:oauth:2.0:oob")
	///
	/// 		Dim uri As String = "https://accounts.google.com/o/oauth2/token"
	///
	/// 		Dim server As New AuthorizationServerDescription
	/// 		With server
	/// 			.TokenEndpoint = New Uri(uri)
	/// 			.ProtocolVersion = ProtocolVersion.V20
	/// 		End With
	///
	/// 		consumer = New UserAgentClient(server, clientID, clientSecret)
	///
	/// 		consumer.ClientCredentialApplicator = ClientCredentialApplicator.PostParameter(clientSecret)
	///
	/// 		Dim authorizationState As IAuthorizationState = New AuthorizationState(Nothing)
	///
	/// 		If parameters2.ContainsKey(OAuth2.RedirectUriKey) Then
	/// 			authorizationState.Callback = New Uri(parameters2(OAuth2.RedirectUriKey))
	/// 		End If
	///
	/// 		' Build a generic URL containing the auth code.
	/// 		' This is done here as we cannot modify the DotNetOpenAuth library 
	/// 		' and the underlying method only allows parsing an URL as a method 
	/// 		' of retrieving the AuthorizationState.
	/// 		Dim url As String = "http://example.com/?code=" &amp; key
	///
	/// 		Try
	/// 			grantedAccess = consumer.ProcessUserAuthorization(New Uri(url), authorizationState)
	/// 		Catch e As DotNetOpenAuth.Messaging.ProtocolException
	/// 			Console.WriteLine(e.Message)
	/// 			Return Nothing
	/// 		End Try
	///
	/// 		Return grantedAccess.AccessToken
	/// 	End Function
	///
	/// 	Shared Sub Main()
	/// 		Dim clientID As String = "somewhat like 628470012345.apps.googleusercontent.com"
	/// 		Dim clientSecret As String = "somewhat like 8IbRSofadFQ7ThjClxp8GBa2"
	/// 		Dim userEmail As String = "john.doe@gmail.com"
	///
	/// 		Dim myOAuth2 As New OAuth2(clientID, clientSecret)
	///
	/// 		Dim parameters1 As New StringDictionary()
	/// 		parameters1.Add(OAuth2.Scope, "https://mail.google.com/")
	/// 		parameters1.Add(OAuth2.RedirectUriKey, "urn:ietf:wg:oauth:2.0:oob")
	/// 		parameters1.Add(OAuth2.ResponseTypeKey, "code")
	///
	/// 		' First: Redirect to Authorization and Fire up the browser
	/// 		System.Diagnostics.Process.Start(myOAuth2.AuthorizeToken("https://accounts.google.com/o/oauth2/auth", parameters1))
	///
	/// 		Console.Write("Please enter the Authorization key from Google: ")
	/// 		Dim key As String = Console.ReadLine().Trim()
	///
	/// 		' Second: Fetch Access Token
	/// 		Dim accessToken As String = GetAccessToken(clientID, clientSecret, key)
	/// 		If accessToken Is Nothing Then
	/// 			Return
	/// 		End If
	///
	/// 		' Get XOAuth key for IMAP.
	/// 		Dim imapXOAuthKey As String = myOAuth2.GetXOAuthKey(userEmail, accessToken)
	///
	/// 		Dim imp As New Imap()
	///
	/// 		' In the log, you can find the actual search queries sent to the server.
	/// 		imp.Log.Filename = "C:\Temp\log.txt"
	/// 		imp.Log.Enabled = True
	/// 		imp.Log.Clear()
	///
	/// 		imp.Connect("imap.gmail.com", 993)
	/// 		imp.Login(Nothing, imapXOAuthKey, AuthenticationMethods.SaslOAuth2, AuthenticationOptions.None, Nothing)
	/// 		imp.SelectFolder("INBOX")
	///
	/// 		Console.WriteLine(imp.MessageCount.ToString() &amp; " message(s) in INBOX")
	///
	/// 		imp.Disconnect()
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	// Token: 0x0200001B RID: 27
	public class OAuth2
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:MailBee.OAuth2" /> object with a client key pair.
		/// </summary>
		/// <param name="clientId">A string value with a client public Id.</param>
		/// <param name="clientSecret">A string value with a client secret key.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="clientId" /> or <paramref name="clientSecret" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or an empty string.
		/// </exception>
		// Token: 0x060000F7 RID: 247 RVA: 0x00007256 File Offset: 0x00006256
		public OAuth2(string clientId, string clientSecret)
		{
			if (clientId == null || clientId == string.Empty || clientSecret == null || clientSecret == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			this.a = clientId;
			this.b = clientSecret;
		}

		/// <summary>
		/// Fetches Request Authorize from the specified URI (URL).
		/// </summary>
		/// <param name="uri">An URI for sending HTTP request.</param>
		/// <param name="parameters">A <see cref="T:System.Collections.Specialized.StringDictionary" /> object with the parameters' list.</param>
		/// <returns>A string with the URI for authentication process in the end user's browser.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="uri" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.
		/// <paramref name="parameters" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.
		/// </exception>
		/// <example>See <see cref="T:MailBee.OAuth2" /> topic for the example.</example>
		// Token: 0x060000F8 RID: 248 RVA: 0x00007294 File Offset: 0x00006294
		public string AuthorizeToken(string uri, StringDictionary parameters)
		{
			if (uri == null || uri == string.Empty || parameters == null)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			StringDictionary stringDictionary = new StringDictionary();
			foreach (object obj in parameters.Keys)
			{
				string text = (string)obj;
				stringDictionary[text] = OAuth.a(parameters[text]);
			}
			parameters = stringDictionary;
			parameters.Add("client_id", this.a);
			return string.Format("{0}?{1}", uri, OAuth.a(parameters));
		}

		/// <summary>
		/// Fetches XOAuth key for the specified e-mail address.
		/// </summary>
		/// <param name="email">E-mail address, like <i>user@domain.com</i>.</param>
		/// <param name="accessToken">Access token (<c>GetAccessToken</c> method in the code example creates it).</param>
		/// <returns>A string with URI for XOAuth authentication process for IMAP/SMTP.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="email" /> or <paramref name="accessToken" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.
		/// </exception>
		/// <example>See <see cref="T:MailBee.OAuth2" /> topic for the example.</example>
		// Token: 0x060000F9 RID: 249 RVA: 0x00007340 File Offset: 0x00006340
		public string GetXOAuthKey(string email, string accessToken)
		{
			return OAuth2.GetXOAuthKeyStatic(email, accessToken);
		}

		/// <summary>
		/// The version of <see cref="M:MailBee.OAuth2.GetXOAuthKey(System.String,System.String)" /> which does not require you to create an instance of <see cref="T:MailBee.OAuth2" /> class.
		/// </summary>
		/// <param name="email">E-mail address, like <i>user@domain.com</i>.</param>
		/// <param name="accessToken">Access token.</param>
		/// <returns>A string with URI for XOAUTH2 authentication process for IMAP/SMTP.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="email" /> or <paramref name="accessToken" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.
		/// </exception>
		/// <remarks>When using Google API Auth Client library, the only required method of <see cref="T:MailBee.OAuth2" /> class is <see cref="M:MailBee.OAuth2.GetXOAuthKeyStatic(System.String,System.String)" />, you don't need
		/// to use other methods of this class. For that purpose, this static (<b>Shared</b> in Visual Basic) version exists.</remarks>
		/// <example>
		/// <para>Two samples in this topic. You can find more samples and explanations in <a href="OAuth2.html">OAuth 2.0 in Windows and ASP.NET MVC apps</a> guide.</para>
		/// <para>The first sample performs OAUTH2 authentication using Google Service accounts (common method for Google Apps).
		/// You'll need to reference Google API Auth Client library (with NuGet). Note that at least .NET 4.0 is required for this library.</para>
		/// <code lang="C#">
		/// using System;
		/// using System.Security.Cryptography.X509Certificates;
		/// using Google.Apis.Auth.OAuth2;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// public class Program
		/// {
		/// 	public static void Main(string[] args)
		/// 	{
		/// 		String serviceAccountEmail = "88...-...7j@developer.gserviceaccount.com";
		/// 		string userEmail = "user@some-googleapps-domain.com";
		///
		/// 		var certificate = new X509Certificate2(@"C:\Temp\a...0-privatekey.p12",
		/// 			"secret", X509KeyStorageFlags.Exportable);
		///
		/// 		ServiceAccountCredential credential = new ServiceAccountCredential(
		/// 			new ServiceAccountCredential.Initializer(serviceAccountEmail)
		/// 		{
		/// 			User = userEmail,
		/// 			Scopes = new[] { "https://mail.google.com/" }
		/// 		}.FromCertificate(certificate));
		///
		/// 		if (credential.RequestAccessTokenAsync(System.Threading.CancellationToken.None).Result)
		/// 		{
		/// 			string imapXOAuthKey = OAuth2.GetXOAuthKeyStatic(userEmail, credential.Token.AccessToken);
		///
		/// 			Imap imp = new Imap();
		///
		/// 			// Logging is not necessary but useful for debugging.
		/// 			imp.Log.Enabled = true;
		/// 			imp.Log.Filename = @"C:\Temp\log.txt";
		/// 			imp.Log.Clear();
		///
		/// 			imp.Connect("imap.gmail.com");
		/// 			imp.Login(userEmail, imapXOAuthKey, AuthenticationMethods.SaslOAuth2,
		/// 				AuthenticationOptions.None, null);
		/// 			imp.SelectFolder("Inbox");
		/// 			imp.Disconnect();
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.Security.Cryptography.X509Certificates
		/// Imports Google.Apis.Auth.OAuth2
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Public Class Program
		/// 	Public Shared Sub Main(args As String())
		/// 		Dim serviceAccountEmail As String = "88...-...7j@developer.gserviceaccount.com"
		/// 		Dim userEmail As String = "user@some-googleapps-domain.com"
		///
		/// 		Dim certificate = New X509Certificate2("C:\Temp\a...0-privatekey.p12", _
		/// 			"secret", X509KeyStorageFlags.Exportable)
		///
		/// 		Dim credential As New ServiceAccountCredential(
		/// 			New ServiceAccountCredential.Initializer(serviceAccountEmail) With { _
		/// 			.User = userEmail, _
		/// 			.Scopes = New String() {"https://mail.google.com/"} _
		/// 		}.FromCertificate(certificate))
		///
		/// 		If credential.RequestAccessTokenAsync(System.Threading.CancellationToken.None).Result Then
		/// 			Dim imapXOAuthKey As String = OAuth2.GetXOAuthKeyStatic(userEmail, credential.Token.AccessToken)
		///
		/// 			Dim imp As New Imap()
		///
		/// 			' Logging is not necessary but useful for debugging.
		/// 			imp.Log.Enabled = True
		/// 			imp.Log.Filename = "C:\Temp\log.txt"
		/// 			imp.Log.Clear()
		///
		/// 			imp.Connect("imap.gmail.com")
		/// 			imp.Login(userEmail, imapXOAuthKey, AuthenticationMethods.SaslOAuth2, _
		/// 				AuthenticationOptions.None, Nothing)
		/// 			imp.SelectFolder("Inbox")
		/// 			imp.Disconnect()
		/// 		End If
		/// 	End Sub
		/// End Class
		/// </code>
		/// The second sample connects to a regular Google account. In its IMAP part, it's similar to the sample in <see cref="T:MailBee.OAuth2" /> topic but uses
		/// Google API Auth Client library instead of DotNetOpenAuth.dll. The key advantage is that no user input is required (copy-paste from the browser to the console).
		/// Also, it shows OAuth2 usage with SMTP, not just IMAP.
		/// <code lang="C#">
		/// using System;
		/// using Google.Apis.Auth.OAuth2;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.SmtpMail;
		///
		/// public class Program
		/// {
		/// 	public static void Main(string[] args)
		/// 	{
		/// 		string userEmail = "john.doe@gmail.com";
		///
		/// 		UserCredential credential;
		/// 		credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
		/// 			new ClientSecrets
		/// 			{
		/// 				ClientId = "somewhat like 628470012345.apps.googleusercontent.com",
		/// 				ClientSecret = "somewhat like 8IbRSofadFQ7ThjClxp8GBa2"
		/// 			},
		/// 			new[] { "https://mail.google.com/" },
		/// 			"user",
		/// 			System.Threading.CancellationToken.None).Result;
		///
		/// 		string xoauthKey = OAuth2.GetXOAuthKeyStatic(userEmail, credential.Token.AccessToken);
		///
		/// 		bool useImap = true; // Set to false to use SMTP instead of IMAP.
		///
		/// 		if (useImap)
		/// 		{
		/// 			Imap imp = new Imap();
		///
		/// 			// Logging is not necessary but useful for debugging.
		/// 			imp.Log.Enabled = true;
		/// 			imp.Log.Filename = @"C:\Temp\log.txt";
		/// 			imp.Log.Clear();
		///
		/// 			imp.Connect("imap.gmail.com");
		/// 			imp.Login(userEmail, xoauthKey, AuthenticationMethods.SaslOAuth2,
		/// 				AuthenticationOptions.None, null);
		/// 			imp.SelectFolder("Inbox");
		/// 			imp.Disconnect();
		/// 			Console.WriteLine("SUCCEEDED");
		/// 		}
		/// 		else
		/// 		{
		/// 			Smtp mailer = new Smtp();
		/// 			mailer.SmtpServers.Add("smtp.gmail.com", userEmail, xoauthKey, AuthenticationMethods.SaslOAuth2);
		///
		/// 			// Logging is not necessary but useful for debugging.
		/// 			mailer.Log.Enabled = true;
		/// 			mailer.Log.Filename = @"C:\Temp\log.txt";
		/// 			mailer.Log.Clear();
		///
		/// 			mailer.From.Email = userEmail;
		/// 			mailer.To.Add(userEmail);
		/// 			mailer.Subject = "empty email to myself";
		///
		/// 			mailer.Send();
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.Security.Cryptography.X509Certificates
		/// Imports Google.Apis.Auth.OAuth2
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.SmtpMail
		///
		/// Public Class Program
		/// 	Public Shared Sub Main(args As String())
		/// 		Dim userEmail As String = "john.doe@gmail.com"
		///
		/// 		Dim credential As UserCredential
		/// 		credential = GoogleWebAuthorizationBroker.AuthorizeAsync(New ClientSecrets() With { _
		/// 				.ClientId = "somewhat like 628470012345.apps.googleusercontent.com", _
		/// 				.ClientSecret = "somewhat like 8IbRSofadFQ7ThjClxp8GBa2" _
		/// 			}, New String() {"https://mail.google.com/"}, "user", _
		/// 			System.Threading.CancellationToken.None).Result
		///
		/// 		Dim xoauthKey As String = OAuth2.GetXOAuthKeyStatic(userEmail, credential.Token.AccessToken)
		///
		/// 		Dim useImap As Boolean = True ' Set to false to use SMTP instead of IMAP.
		/// 		If useImap Then
		/// 			Dim imp As New Imap()
		///
		/// 			' Logging is not necessary but useful for debugging.
		/// 			imp.Log.Enabled = True
		/// 			imp.Log.Filename = "C:\Temp\log.txt"
		/// 			imp.Log.Clear()
		///
		/// 			imp.Connect("imap.gmail.com")
		/// 			imp.Login(userEmail, xoauthKey, AuthenticationMethods.SaslOAuth2, _
		/// 				AuthenticationOptions.None, Nothing)
		/// 			imp.SelectFolder("Inbox")
		/// 			imp.Disconnect()
		/// 			Console.WriteLine("SUCCEEDED")
		/// 		Else
		/// 			Dim mailer As New Smtp()
		/// 			mailer.SmtpServers.Add("smtp.gmail.com", userEmail, xoauthKey, _
		/// 				AuthenticationMethods.SaslOAuth2)
		///
		/// 			' Logging is not necessary but useful for debugging.
		/// 			mailer.Log.Enabled = True
		/// 			mailer.Log.Filename = "C:\Temp\log.txt"
		/// 			mailer.Log.Clear()
		///
		/// 			mailer.From.Email = userEmail
		/// 			mailer.To.Add(userEmail)
		/// 			mailer.Subject = "empty email to myself"
		///
		/// 			mailer.Send()
		/// 		End If
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x060000FA RID: 250 RVA: 0x00007349 File Offset: 0x00006349
		public static string GetXOAuthKeyStatic(string email, string accessToken)
		{
			if (email == null || email == string.Empty || accessToken == null || accessToken == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			return string.Format("user={0}{2}auth=Bearer {1}{2}{2}", email, accessToken, '\u0001');
		}

		/// <summary>
		/// The name of Scope parameter.
		/// </summary>
		/// <value>"scope" string.</value>
		// Token: 0x0400009C RID: 156
		public const string Scope = "scope";

		/// <summary>
		/// The name of Client-ID-Key parameter.
		/// </summary>
		/// <value>"client_id" string.</value>
		// Token: 0x0400009D RID: 157
		public const string ClientIdKey = "client_id";

		/// <summary>
		/// The name of Redirect-Uri-Key parameter.
		/// </summary>
		/// <value>"redirect_uri" string.</value>
		// Token: 0x0400009E RID: 158
		public const string RedirectUriKey = "redirect_uri";

		/// <summary>
		/// The name of Response-Type-Key parameter.
		/// </summary>
		/// <value>"response_type" string.</value>
		// Token: 0x0400009F RID: 159
		public const string ResponseTypeKey = "response_type";

		// Token: 0x040000A0 RID: 160
		private string a;

		// Token: 0x040000A1 RID: 161
		private string b;
	}
}
