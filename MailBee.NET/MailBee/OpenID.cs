using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using a;

namespace MailBee
{
	/// <summary>
	/// This class provides methods for OpenID authentication process. It can be used with
	/// <see cref="T:MailBee.OAuth" /> class for hybrid OpenID + OAuth authentication.
	/// </summary>
	/// <remarks>
	/// <para>OpenID + OAuth hybrid method makes it possible to access certain data (like e-mails) in the user account
	/// without requiring the user to enter their e-mail address and password, provided that the user is already
	/// logged into their account by other means.</para>
	/// <para>For instance, if the user is logged in their Gmail account on that computer and the user accesses
	/// your web application, it can get access to the e-mails in that account if the user permits this. The user
	/// just needs to click a button (confirmation from Google to grant access to the user's data to your web application), 
	/// it's not required to enter the login or password. Also, your application does not get access to your account's password,
	/// only to your account's data.</para>
	/// <para>To make requests for approval, your application must be registered on the web site of a service provider.
	/// E.g. if you want to let users grant you with the access to their Gmail mailboxes, you'll need to register your
	/// application with Google, or with Yahoo in order to access Yahoo Mail accounts. In return, the service provider
	/// assigns you a <b>consumer key</b> and <b>consumer secret</b> you'll need to pass to the service each time you make a request for a user's data.</para>
	/// <para>See "Federated Login for Google Account Users" on Google web site for additional information on how to
	/// register your site in Google.</para>
	/// <note>This class provides helper classes which support OpenID + OAuth implementations of Google and Yahoo.
	/// You can, however, add any other implementation which sets OpenID/OAuth parameters as required by your service
	/// provider. For that, create and populate <i>parameters</i> object in the samples below not using <see cref="M:MailBee.OpenID.GetParamsForGoogleOpenIdWithOAuth" />
	/// or <see cref="M:MailBee.OpenID.GetParamsForYahooOpenIdWithOAuth" /> methods. Or, you can use these methods and then adjust
	/// the resulting object in case if the implementation you're working with is very close to Google or Yahoo
	/// (for instance, simply requires adding an extra parameter).</note>
	/// </remarks>
	/// <example>
	/// <para>This topic contains samples for both Google (Gmail) and Yahoo below.</para>
	/// <para>
	/// The first web sample authenticates client in Gmail IMAP via OpenID + OAuth authentication.
	/// It has two pages: "Default.aspx" and "WebForm1.aspx". User opens "Default.aspx" and
	/// is get redirected to OpenID server page on Google web site (where the user can grant access to their data to your application).
	/// Then, Google redirects the user's browser to "WebForm1.aspx" which actually accesses the user's e-mail account via IMAP.</para>
	/// <para><i>"http://[yourhost]/hybrid/WebForm1.aspx"</i> designates the URL of "WebForm1.aspx" page (so that Google would know
	/// where it should redirect the user after passing the authorization stage).</para>
	/// <para>If user sets "Remember this approval" checkbox on Google authentication page, next time
	/// Google will not ask to allow site request for getting Gmail access rights and will get access
	/// by default. GMail XOAuth key also may be stored by application for logging in GMail without authentication process.
	/// </para>
	/// <code lang="C#">
	/// // Default.aspx.cs
	///
	/// // To use the code below, import the following namespaces at the top of your code.
	/// using MailBee;
	///
	/// // The actual code (put it into a method of your class).
	///
	/// // Get OpenID server name.
	/// string openIdSrv = OpenID.GetOpenIDServer("https://www.google.com/accounts/o8/id");
	///
	/// StringDictionary parameters = OpenID.GetParamsForGoogleOpenIdWithOAuth();
	///
	/// parameters["openid.return_to"] = "http://[yourhost]/hybrid/WebForm1.aspx";
	/// parameters["openid.realm"] = "http://[yourhost]/hybrid/";
	/// parameters["openid.oauth.consumer"] = "[consumer_key]";
	///
	/// Response.Redirect(OpenID.GetRedirectURL(openIdSrv, parameters));
	///
	/// // WebForm1.aspx.cs
	///
	/// // To use the code below, import the following namespaces at the top of your code.
	/// using MailBee;
	/// using MailBee.ImapMail;
	///
	/// // The actual code (put it into a method of your class).
	///
	/// // Input consumerKey/consumerSecret from Google here.
	/// string consumerKey = "";
	/// string consumerSecret = "";
	///
	/// OAuth myOAuth = new OAuth(consumerKey, consumerSecret);
	///
	/// // Enables OpenID + OAuth extension.
	/// myOAuth.EnableOpenIDHybrid = true;
	///
	/// // Request OAuth access key from
	/// myOAuth.AccessToken("https://www.google.com/accounts/OAuthGetAccessToken",
	/// 	Request.QueryString["openid.ext2.request_token"]);
	///
	/// Response.Write("&lt;b&gt;Access Token:&lt;/b&gt; " + myOAuth.Token + "&lt;br/&gt;");
	/// Response.Write("&lt;b&gt;Access Token Secret:&lt;/b&gt; " + myOAuth.TokenSecret + "&lt;br/&gt;&lt;br/&gt;");
	///
	/// string imapXOAuthKey = myOAuth.GetXOAuthKey(
	/// 	string.Format("https://mail.google.com/mail/b/{0}/imap/", Request.QueryString["openid.ext1.value.email"]));
	///
	/// Response.Write("&lt;b&gt;GMail XOAuth key:&lt;/b&gt; " + imapXOAuthKey + "&lt;br/&gt;&lt;br/&gt;");
	///
	/// // Last: Login to Gmail IMAP server using XOAuth.
	/// Imap imp = new Imap();
	///
	/// // Connect to the server, login and select inbox.
	/// imp.Connect("imap.gmail.com", 993);
	/// imp.Login(null, imapXOAuthKey, AuthenticationMethods.SaslOAuth, AuthenticationOptions.None, null);
	/// imp.SelectFolder("INBOX");
	///
	/// Response.Write("&lt;b&gt;Gmail connected successfully via OpenID+XOAuth&lt;/b&gt;");
	///
	/// // Processing of INBOX emails here.
	/// //...
	/// imp.Disconnect();
	/// </code>
	/// <code lang="VB">
	/// ' Default.aspx.vb
	///
	/// ' To use the code below, import the following namespaces at the top of your code.
	/// Imports MailBee
	///
	/// ' The actual code (put it into a method of your class).
	///
	/// ' Get OpenID server name.
	/// Dim openIdSrv As String = OpenID.GetOpenIDServer("https://www.google.com/accounts/o8/id")
	///
	/// Dim parameters As StringDictionary = OpenID.GetParamsForGoogleOpenIdWithOAuth()
	///
	/// parameters("openid.return_to") = "http://[yourhost]/hybrid/WebForm1.aspx"
	/// parameters("openid.realm") = "http://[yourhost]/hybrid/"
	/// parameters("openid.oauth.consumer") = "[consumer_key]"
	///
	/// Response.Redirect(OpenID.GetRedirectURL(openIdSrv, parameters))
	///
	/// ' WebForm1.aspx.vb
	///
	/// ' To use the code below, import the following namespaces at the top of your code.
	/// Imports MailBee
	/// Imports MailBee.ImapMail
	///
	/// ' The actual code (put it into a method of your class).
	///
	/// ' Input consumerKey/consumerSecret from Google here.
	/// Dim consumerKey As String = ""
	/// Dim consumerSecret As String = ""
	///
	/// Dim myOAuth As OAuth = New OAuth(consumerKey, consumerSecret)
	///
	/// ' Enables OpenID + OAuth extension.
	/// myOAuth.EnableOpenIDHybrid = True
	///
	/// ' Request OAuth access key from
	/// myOAuth.AccessToken("https://www.google.com/accounts/OAuthGetAccessToken", _
	///  Request.QueryString("openid.ext2.request_token"))
	///
	/// Response.Write("&lt;b&gt;Access Token:&lt;/b&gt; " + myOAuth.Token + "&lt;br/&gt;")
	/// Response.Write("&lt;b&gt;Access Token Secret:&lt;/b&gt; " + myOAuth.TokenSecret + "&lt;br/&gt;&lt;br/&gt;")
	///
	/// Dim imapXOAuthKey As String = myOAuth.GetXOAuthKey( _
	///  String.Format("https://mail.google.com/mail/b/{0}/imap/", Request.QueryString("openid.ext1.value.email")))
	///
	/// Response.Write("&lt;b&gt;GMail XOAuth key:&lt;/b&gt; " + imapXOAuthKey + "&lt;br/&gt;&lt;br/&gt;")
	///
	/// ' Last: Login to Gmail IMAP server using XOAuth.
	/// Dim imp As Imap = New Imap
	///
	/// ' Connect to the server, login and select inbox.
	/// imp.Connect("imap.gmail.com", 993)
	/// imp.Login(Nothing, imapXOAuthKey, AuthenticationMethods.SaslOAuth, AuthenticationOptions.None, Nothing)
	/// imp.SelectFolder("INBOX")
	///
	/// Response.Write("&lt;b&gt;Gmail connected successfully via OpenID+XOAuth&lt;/b&gt;")
	///
	/// ' Processing of INBOX emails here.
	/// '...
	/// imp.Disconnect()
	/// </code>
	/// </example>
	/// <example>
	/// <hr></hr>
	/// <para>This web sample authenticates the client in Yahoo via OpenID + OAuth authentication.
	/// It works in much the same way as Google/Gmail version but it does not include the last step of connecting via IMAP (currently, Yahoo
	/// only supports HTTP access for OpenID + OAuth, such as for accessing Yahoo web services, although this may change in the future).</para>
	/// <para>See "Yahoo! OAuth Quick Start Guide" on Yahoo web site for additional information on how to register your site in Yahoo.</para>
	/// <code lang="C#">
	/// // Default.aspx.cs
	///
	/// // To use the code below, import the following namespaces at the top of your code.
	/// using MailBee;
	///
	/// string openIdSrv = "https://open.login.yahooapis.com/openid/op/auth";
	///
	/// StringDictionary parameters = OpenID.GetParamsForYahooOpenIdWithOAuth();
	///
	/// parameters["openid.return_to"] = "http://[yourhost]/hybrid/WebForm1.aspx";
	/// parameters["openid.realm"] = "http://[yourhost]/hybrid/";
	/// parameters["openid.oauth.consumer"] = "[consumer_key]";
	///
	/// Response.Redirect(OpenID.GetRedirectURL(openIdSrv, parameters));
	///
	/// // WebForm1.aspx.cs
	///
	/// // To use the code below, import the following namespaces at the top of your code.
	/// using MailBee;
	///
	/// // Input consumerKey/consumerSecret from Yahoo here.
	/// string consumerKey = "";
	/// string consumerSecret = "";
	///
	/// OAuth myOAuth = new OAuth(consumerKey, consumerSecret);
	///
	/// // Enables OpenID + OAuth extension.
	/// myOAuth.EnableOpenIDHybrid = true;
	///
	/// myOAuth.AccessToken("https://api.login.yahoo.com/oauth/v2/get_token",
	/// 	Request.QueryString["openid.oauth.request_token"]);
	///
	/// Response.Write("&lt;b&gt;Access Token:&lt;/b&gt; " + myOAuth.Token + "&lt;br/&gt;");
	/// Response.Write("&lt;b&gt;Access Token Secret:&lt;/b&gt; " + myOAuth.TokenSecret);
	/// </code>
	/// <code lang="VB">
	/// ' Default.aspx.vb
	///
	/// ' To use the code below, import the following namespaces at the top of your code.
	/// Imports MailBee
	///
	/// ' The actual code (put it into a method of your class).
	/// Dim openIdSrv As String = "https://open.login.yahooapis.com/openid/op/auth"
	///
	/// Dim parameters As StringDictionary = OpenID.GetParamsForYahooOpenIdWithOAuth()
	///
	/// parameters("openid.return_to") = "http://[yourhost]/hybrid/WebForm1.aspx"
	/// parameters("openid.realm") = "http://[yourhost]/hybrid/"
	/// parameters("openid.oauth.consumer") = "[consumer_key]"
	///
	/// Response.Redirect(OpenID.GetRedirectURL(openIdSrv, parameters))
	///
	/// ' WebForm1.aspx.vb
	///
	/// ' To use the code below, import the following namespaces at the top of your code.
	/// Imports MailBee
	///
	/// ' The actual code (put it into a method of your class).
	///
	/// ' Input consumerKey/consumerSecret from Yahoo here.
	/// Dim consumerKey As String = ""
	/// Dim consumerSecret As String = ""
	///
	/// Dim myOAuth As OAuth = New OAuth(consumerKey, consumerSecret)
	///
	/// ' Enables OpenID + OAuth extension.
	/// myOAuth.EnableOpenIDHybrid = True
	///
	/// myOAuth.AccessToken("https://api.login.yahoo.com/oauth/v2/get_token", _
	///  Request.QueryString("openid.oauth.request_token"))
	///
	/// Response.Write("&lt;b&gt;Access Token:&lt;/b&gt; " + myOAuth.Token + "&lt;br/&gt;")
	/// Response.Write("&lt;b&gt;Access Token Secret:&lt;/b&gt; " + myOAuth.TokenSecret)
	/// </code>
	/// </example>
	// Token: 0x0200001C RID: 28
	[Obsolete("This class is now obsolete as OpenID technology itself.")]
	public class OpenID
	{
		// Token: 0x060000FB RID: 251 RVA: 0x00007385 File Offset: 0x00006385
		private OpenID()
		{
		}

		/// <summary>
		/// Gets OpenID server URI from OpenID URI string.
		/// </summary>
		/// <param name="openIdKeyUri">A string with OpenID link.</param>
		/// <returns>A string with OpenID server URI.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="openIdKeyUri" /> is invalid
		/// or a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x060000FC RID: 252 RVA: 0x00007390 File Offset: 0x00006390
		public static string GetOpenIDServer(string openIdKeyUri)
		{
			if (openIdKeyUri == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			WebRequest webRequest = null;
			HttpWebResponse httpWebResponse = null;
			Stream stream = null;
			StreamReader streamReader = null;
			string text = string.Empty;
			try
			{
				webRequest = WebRequest.Create(openIdKeyUri);
			}
			catch (UriFormatException)
			{
				throw new MailBeeInvalidArgumentException(44);
			}
			try
			{
				httpWebResponse = (HttpWebResponse)webRequest.GetResponse();
				stream = httpWebResponse.GetResponseStream();
				streamReader = new StreamReader(stream);
				text = streamReader.ReadToEnd();
			}
			catch (IOException ex)
			{
				throw new MailBeeStreamException(30, ex);
			}
			catch (WebException ex2)
			{
				throw new MailBeeWebException(34, ex2);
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
			return OpenID.a(text);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00007460 File Offset: 0x00006460
		private static string a(string A_0)
		{
			if (A_0 == null)
			{
				return null;
			}
			if (A_0.IndexOf("<xrds:") != -1)
			{
				Match match = new Regex("<URI>([^>]*)</URI>", RegexOptions.IgnoreCase).Match(A_0);
				if (match.Success)
				{
					return match.Groups[1].Value;
				}
			}
			else
			{
				Match match2 = new Regex("<link[^>]*rel=['\"]openid.server['\"][^>]*href=['\"]([^'\"]+)['\"][^>]*/?>", RegexOptions.IgnoreCase).Match(A_0);
				if (match2.Success)
				{
					return match2.Groups[1].Value;
				}
				match2 = new Regex("<link[^>]*href='\"([^'\"]+)['\"][^>]*rel=['\"]openid.server['\"][^>]*/?>").Match(A_0);
				if (match2.Success)
				{
					return match2.Groups[1].Value;
				}
			}
			return null;
		}

		/// <summary>
		/// Creates a collection with OpenID requests for Yahoo OpenID + OAuth.
		/// </summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringDictionary" /> object filled with the parameters specific for
		/// Yahoo's implementation of OpenID + OAuth.</returns>
		/// <remarks>
		/// <para>The returned <see cref="T:System.Collections.Specialized.StringDictionary" /> object contains the following parameters:
		/// <list type="table">
		/// <item><term>openid.ns</term><description>http://specs.openid.net/auth/2.0</description></item>
		/// <item><term>openid.claimed_id</term><description>http://specs.openid.net/auth/2.0/identifier_select</description></item>
		/// <item><term>openid.identity</term><description>http://specs.openid.net/auth/2.0/identifier_select</description></item>
		/// <item><term>openid.mode</term><description>checkid_setup</description></item>
		/// <item><term>openid.ns.oauth</term><description>http://specs.openid.net/extensions/oauth/1.0</description></item>
		/// </list>
		/// <note>At the moment of writing, Yahoo does not yet support OpenID + OAuth for IMAP or SMTP (only for HTTP).</note>
		/// </para>
		/// <para>An OpenID request parameter list depends on a particular target server implementation (Yahoo, Google, etc).
		/// You can change the default parameters or create and fill your own collection.
		/// </para>
		/// </remarks>
		// Token: 0x060000FE RID: 254 RVA: 0x00007504 File Offset: 0x00006504
		public static StringDictionary GetParamsForYahooOpenIdWithOAuth()
		{
			StringDictionary stringDictionary = new StringDictionary();
			stringDictionary["openid.ns"] = "http://specs.openid.net/auth/2.0";
			stringDictionary["openid.claimed_id"] = "http://specs.openid.net/auth/2.0/identifier_select";
			stringDictionary["openid.identity"] = "http://specs.openid.net/auth/2.0/identifier_select";
			stringDictionary["openid.mode"] = "checkid_setup";
			stringDictionary["openid.ns.oauth"] = "http://specs.openid.net/extensions/oauth/1.0";
			return stringDictionary;
		}

		/// <summary>
		/// Creates a collection with OpenID request parameters for Google OpenID + OAuth.
		/// </summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringDictionary" /> object filled with the parameters specific for Google's implementation of OpenID + OAuth.</returns>
		/// <remarks>
		/// <para>A <see cref="T:System.Collections.Specialized.StringDictionary" /> object contains the following parameters:
		/// <list type="table">
		/// <item><term>openid.ns</term><description>http://specs.openid.net/auth/2.0</description></item>
		/// <item><term>openid.claimed_id</term><description>http://specs.openid.net/auth/2.0/identifier_select</description></item>
		/// <item><term>openid.identity</term><description>http://specs.openid.net/auth/2.0/identifier_select</description></item>
		/// <item><term>openid.mode</term><description>checkid_setup</description></item>
		/// <item><term>openid.ns.ui</term><description>http://specs.openid.net/extensions/ui/1.0</description></item>
		/// <item><term>openid.ns.ext1</term><description>http://openid.net/srv/ax/1.0</description></item>
		/// <item><term>openid.ext1.mode</term><description>fetch_request</description></item>
		/// <item><term>openid.ext1.type.email</term><description>http://schema.openid.net/contact/email</description></item>
		/// <item><term>openid.ext1.type.first</term><description>http://schema.openid.net/namePerson/first</description></item>
		/// <item><term>openid.ext1.type.last</term><description>http://schema.openid.net/namePerson/last</description></item>
		/// <item><term>openid.ext1.type.country</term><description>http://schema.openid.net/contact/country/home</description></item>
		/// <item><term>openid.ext1.type.lang</term><description>http://axschema.org/pref/language</description></item>
		/// <item><term>openid.ext1.required</term><description>email,first,last</description></item>
		/// <item><term>openid.ns.oauth</term><description>http://specs.openid.net/extensions/oauth/1.0</description></item>
		/// <item><term>openid.oauth.scope</term><description>https://mail.google.com/</description></item>
		/// </list>
		/// </para>
		/// <para>An OpenID request parameter list depends on a particular target server implementation (Yahoo, Google, etc).
		/// You can change the default parameters or create and fill your own collection.
		/// </para>
		/// </remarks>
		// Token: 0x060000FF RID: 255 RVA: 0x00007568 File Offset: 0x00006568
		public static StringDictionary GetParamsForGoogleOpenIdWithOAuth()
		{
			StringDictionary stringDictionary = new StringDictionary();
			stringDictionary["openid.ns"] = "http://specs.openid.net/auth/2.0";
			stringDictionary["openid.claimed_id"] = "http://specs.openid.net/auth/2.0/identifier_select";
			stringDictionary["openid.identity"] = "http://specs.openid.net/auth/2.0/identifier_select";
			stringDictionary["openid.mode"] = "checkid_setup";
			stringDictionary["openid.ns.ui"] = "http://specs.openid.net/extensions/ui/1.0";
			stringDictionary["openid.ns.ext1"] = "http://openid.net/srv/ax/1.0";
			stringDictionary["openid.ext1.mode"] = "fetch_request";
			stringDictionary["openid.ext1.type.email"] = "http://schema.openid.net/contact/email";
			stringDictionary["openid.ext1.type.first"] = "http://schema.openid.net/namePerson/first";
			stringDictionary["openid.ext1.type.last"] = "http://schema.openid.net/namePerson/last";
			stringDictionary["openid.ext1.type.country"] = "http://schema.openid.net/contact/country/home";
			stringDictionary["openid.ext1.type.lang"] = "http://axschema.org/pref/language";
			stringDictionary["openid.ext1.required"] = "email,first,last";
			stringDictionary["openid.ns.oauth"] = "http://specs.openid.net/extensions/oauth/1.0";
			stringDictionary["openid.oauth.scope"] = "https://mail.google.com/";
			return stringDictionary;
		}

		/// <summary>
		/// Gets the URL on an OpenID server where your web application should redirect the user's browser to.  
		/// </summary>
		/// <param name="openIdServerUrl">A string with OpenID server URL.</param>
		/// <param name="parameters">A <see cref="T:System.Collections.Specialized.StringDictionary" /> with the OpenID request parameters.</param>
		/// <returns>A string containing the URL of the authorization page on the OpenID server.</returns>
		/// <remarks>You'll redirect the user to this page on the OpenID server where the user will be
		/// able to grant permissions to your web application.</remarks>
		// Token: 0x06000100 RID: 256 RVA: 0x0000766C File Offset: 0x0000666C
		public static string GetRedirectURL(string openIdServerUrl, StringDictionary parameters)
		{
			if (openIdServerUrl == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in parameters.Keys)
			{
				string text = (string)obj;
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("&");
				}
				stringBuilder.Append(text + "=" + au.g(parameters[text]));
			}
			return openIdServerUrl + "?" + stringBuilder.ToString();
		}
	}
}
