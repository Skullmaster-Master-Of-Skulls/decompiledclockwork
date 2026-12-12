using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Web.Util;

namespace System.Web.Security
{
	/// <summary>Provides a class to be used by <see cref="T:System.Web.Security.PassportAuthenticationModule" />. It provides a way for an application to access the <see cref="M:System.Web.Security.PassportIdentity.Ticket(System.String)" /> method. This class cannot be inherited. This class is deprecated.</summary>
	// Token: 0x020005ED RID: 1517
	[Obsolete("This type is obsolete. The Passport authentication product is no longer supported and has been superseded by Live ID.")]
	public sealed class PassportIdentity : IIdentity, IDisposable
	{
		// Token: 0x17001687 RID: 5767
		// (get) Token: 0x06004C71 RID: 19569 RVA: 0x00104F1C File Offset: 0x0010311C
		internal bool WWWAuthHeaderSet
		{
			get
			{
				return this._WWWAuthHeaderSet;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Security.PassportIdentity" /> class. This class is deprecated.</summary>
		// Token: 0x06004C72 RID: 19570 RVA: 0x00104F24 File Offset: 0x00103124
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public PassportIdentity()
		{
			HttpContext httpContext = HttpContext.Current;
			if (PassportIdentity._iPassportVer == 0)
			{
				PassportIdentity._iPassportVer = UnsafeNativeMethods.PassportVersion();
			}
			if (PassportIdentity._iPassportVer < 3)
			{
				string text = httpContext.Request.QueryString["t"];
				string text2 = httpContext.Request.QueryString["p"];
				HttpCookie httpCookie = httpContext.Request.Cookies["MSPAuth"];
				HttpCookie httpCookie2 = httpContext.Request.Cookies["MSPProf"];
				HttpCookie httpCookie3 = httpContext.Request.Cookies["MSPProfC"];
				string text3 = ((httpCookie != null && httpCookie.Value != null) ? httpCookie.Value : string.Empty);
				string text4 = ((httpCookie2 != null && httpCookie2.Value != null) ? httpCookie2.Value : string.Empty);
				string text5 = ((httpCookie3 != null && httpCookie3.Value != null) ? httpCookie3.Value : string.Empty);
				StringBuilder stringBuilder = new StringBuilder(1028);
				StringBuilder stringBuilder2 = new StringBuilder(1028);
				text3 = HttpUtility.UrlDecode(text3);
				text4 = HttpUtility.UrlDecode(text4);
				text5 = HttpUtility.UrlDecode(text5);
				int num = UnsafeNativeMethods.PassportCreate(text, text2, text3, text4, text5, stringBuilder, stringBuilder2, 1024, ref this._iPassport);
				if (this._iPassport == IntPtr.Zero)
				{
					throw new COMException(SR.GetString("Could_not_create_passport_identity"), num);
				}
				string text6 = PassportIdentity.UrlEncodeCookie(stringBuilder.ToString());
				string text7 = PassportIdentity.UrlEncodeCookie(stringBuilder2.ToString());
				if (text6.Length > 1)
				{
					httpContext.Response.AppendHeader("Set-Cookie", text6);
				}
				if (text7.Length > 1)
				{
					httpContext.Response.AppendHeader("Set-Cookie", text7);
				}
			}
			else
			{
				string text8 = string.Concat(new string[]
				{
					httpContext.Request.HttpMethod,
					" ",
					httpContext.Request.RawUrl,
					" ",
					httpContext.Request.ServerVariables["SERVER_PROTOCOL"],
					"\r\n"
				});
				StringBuilder stringBuilder3 = new StringBuilder(4092);
				int num2 = UnsafeNativeMethods.PassportCreateHttpRaw(text8, httpContext.Request.ServerVariables["ALL_RAW"], httpContext.Request.IsSecureConnection ? 1 : 0, stringBuilder3, 4090, ref this._iPassport);
				if (this._iPassport == IntPtr.Zero)
				{
					throw new COMException(SR.GetString("Could_not_create_passport_identity"), num2);
				}
				string text9 = stringBuilder3.ToString();
				this.SetHeaders(httpContext, text9);
			}
			this._Authenticated = this.GetIsAuthenticated(-1, -1, -1);
			if (!this._Authenticated)
			{
				this._Name = string.Empty;
			}
		}

		// Token: 0x06004C73 RID: 19571 RVA: 0x001051E8 File Offset: 0x001033E8
		private void SetHeaders(HttpContext context, string strResponseHeaders)
		{
			int num;
			for (int i = 0; i < strResponseHeaders.Length; i = num + 2)
			{
				num = strResponseHeaders.IndexOf('\r', i);
				if (num < 0)
				{
					num = strResponseHeaders.Length;
				}
				string text = strResponseHeaders.Substring(i, num - i);
				int num2 = text.IndexOf(':');
				if (num2 > 0)
				{
					string text2 = text.Substring(0, num2);
					string text3 = text.Substring(num2 + 1);
					context.Response.AppendHeader(text2, text3);
				}
			}
		}

		// Token: 0x06004C74 RID: 19572 RVA: 0x00105258 File Offset: 0x00103458
		~PassportIdentity()
		{
			UnsafeNativeMethods.PassportDestroy(this._iPassport);
			this._iPassport = IntPtr.Zero;
		}

		// Token: 0x06004C75 RID: 19573 RVA: 0x00105294 File Offset: 0x00103494
		private static string UrlEncodeCookie(string strIn)
		{
			if (strIn == null || strIn.Length < 1)
			{
				return string.Empty;
			}
			int num = strIn.IndexOf('=');
			if (num < 0)
			{
				return HttpUtility.AspCompatUrlEncode(strIn);
			}
			num++;
			int num2 = strIn.IndexOf(';', num);
			if (num2 < 0)
			{
				return HttpUtility.AspCompatUrlEncode(strIn);
			}
			string text = strIn.Substring(0, num);
			string text2 = strIn.Substring(num, num2 - num);
			string text3 = strIn.Substring(num2, strIn.Length - num2);
			return text + HttpUtility.AspCompatUrlEncode(text2) + text3;
		}

		/// <summary>Gets the name of the current user. This class is deprecated.</summary>
		/// <returns>The name of the current user, which is the Passport Unique Identifier (PUID).</returns>
		// Token: 0x17001688 RID: 5768
		// (get) Token: 0x06004C76 RID: 19574 RVA: 0x00105314 File Offset: 0x00103514
		public string Name
		{
			get
			{
				if (this._Name == null)
				{
					if (PassportIdentity._iPassportVer >= 3)
					{
						this._Name = this.HexPUID;
					}
					else if (this.HasProfile("core"))
					{
						this._Name = int.Parse(this["MemberIDHigh"], CultureInfo.InvariantCulture).ToString("X8", CultureInfo.InvariantCulture) + int.Parse(this["MemberIDLow"], CultureInfo.InvariantCulture).ToString("X8", CultureInfo.InvariantCulture);
					}
					else
					{
						this._Name = string.Empty;
					}
				}
				return this._Name;
			}
		}

		/// <summary>Gets the type of authentication used to identify the user. This class is deprecated.</summary>
		/// <returns>The string "Passport".</returns>
		// Token: 0x17001689 RID: 5769
		// (get) Token: 0x06004C77 RID: 19575 RVA: 0x001053BB File Offset: 0x001035BB
		public string AuthenticationType
		{
			get
			{
				return "Passport";
			}
		}

		/// <summary>Gets a value indicating whether the user is authenticated against a Passport authority. This class is deprecated.</summary>
		/// <returns>
		///     <see langword="true" /> if the user is authenticated against a central site responsible for Passport authentication; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700168A RID: 5770
		// (get) Token: 0x06004C78 RID: 19576 RVA: 0x001053C2 File Offset: 0x001035C2
		public bool IsAuthenticated
		{
			get
			{
				return this._Authenticated;
			}
		}

		/// <summary>Gets Passport profile attributes. This class is deprecated.</summary>
		/// <param name="strProfileName">The Passport profile attribute to return. </param>
		/// <returns>The Passport profile attribute.</returns>
		// Token: 0x1700168B RID: 5771
		public string this[string strProfileName]
		{
			get
			{
				object profileObject = this.GetProfileObject(strProfileName);
				if (profileObject == null)
				{
					return string.Empty;
				}
				if (profileObject is string)
				{
					return (string)profileObject;
				}
				return profileObject.ToString();
			}
		}

		/// <summary>Indicates whether the user is authenticated by a central site responsible for Passport authentication. This class is deprecated.</summary>
		/// <param name="iTimeWindow">Specifies the interval during which members must have last logged on to the calling domain. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="bForceLogin">Determines how the <paramref name="iTimeWindow" /> parameter is used. </param>
		/// <param name="bCheckSecure">Enables checking for an encrypted logon. SSL sign-in is not available as an option in the current version Login servers, so the value passed in is ignored at the server. </param>
		/// <returns>
		///     <see langword="true" /> if the user is authenticated by a Passport authority; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004C7A RID: 19578 RVA: 0x001053FF File Offset: 0x001035FF
		public bool GetIsAuthenticated(int iTimeWindow, bool bForceLogin, bool bCheckSecure)
		{
			return this.GetIsAuthenticated(iTimeWindow, bForceLogin ? 1 : 0, bCheckSecure ? 10 : 0);
		}

		/// <summary>Indicates whether the user is authenticated by a Passport authority. This class is deprecated.</summary>
		/// <param name="iTimeWindow">Specifies the interval during which members must have last logged on to the calling domain. A value of -1 indicates that Passport should use the default value, 0 represents <see langword="false" />, and 1 represents <see langword="true" />. </param>
		/// <param name="iForceLogin">Determines how the <paramref name="iTimeWindow" /> parameter is used. A value of -1 indicates that Passport should use the default value, 0 represents <see langword="false" />, and 1 represents <see langword="true" />. </param>
		/// <param name="iCheckSecure">Enables checking for an encrypted logon. A value of -1 indicates that Passport should use the default value, 0 represents <see langword="false" />, and 1 represents <see langword="true" />.A value of 10 or 100 for Passport version 2.1 Login servers specify SecureLevel 10 or 100 for the Passport Manager IsAuthenticated method. See the Passport version 2.1 SDK documentation for more information.SSL sign-in is not available as an option for Passport version 1.4 Login servers. The value of <paramref name="iCheckSecure" /> is ignored at the server. </param>
		/// <returns>
		///     <see langword="true" /> if the user is authenticated by a central site responsible for Passport authentication; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004C7B RID: 19579 RVA: 0x00105418 File Offset: 0x00103618
		public bool GetIsAuthenticated(int iTimeWindow, int iForceLogin, int iCheckSecure)
		{
			int num = UnsafeNativeMethods.PassportIsAuthenticated(this._iPassport, iTimeWindow, iForceLogin, iCheckSecure);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return num == 0;
		}

		/// <summary>Returns Passport profile information for the specified profile attribute. This class is deprecated.</summary>
		/// <param name="strProfileName">The Passport profile attribute to return. </param>
		/// <returns>The value of the Passport profile attribute specified by the <paramref name="strProfileName" /> parameter.</returns>
		// Token: 0x06004C7C RID: 19580 RVA: 0x00105450 File Offset: 0x00103650
		public object GetProfileObject(string strProfileName)
		{
			object obj = new object();
			int num = UnsafeNativeMethods.PassportGetProfile(this._iPassport, strProfileName, out obj);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return obj;
		}

		/// <summary>Gets a value indicating the error state associated with the current Passport ticket. This class is deprecated.</summary>
		/// <returns>A 32-bit signed integer indicating the current error state.</returns>
		// Token: 0x1700168C RID: 5772
		// (get) Token: 0x06004C7D RID: 19581 RVA: 0x00105488 File Offset: 0x00103688
		public int Error
		{
			get
			{
				return UnsafeNativeMethods.PassportGetError(this._iPassport);
			}
		}

		/// <summary>Gets information on a Passport server connection and query string. This class is deprecated.</summary>
		/// <returns>
		///     <see langword="true" /> if a connection is coming back from the Passport server (logon, update, or registration) and if the Passport data contained on the query string is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700168D RID: 5773
		// (get) Token: 0x06004C7E RID: 19582 RVA: 0x00105498 File Offset: 0x00103698
		public bool GetFromNetworkServer
		{
			get
			{
				int num = UnsafeNativeMethods.PassportGetFromNetworkServer(this._iPassport);
				if (num < 0)
				{
					throw new COMException(SR.GetString("Passport_method_failed"), num);
				}
				return num == 0;
			}
		}

		/// <summary>Returns the Passport domain from the member name string. This class is deprecated.</summary>
		/// <param name="strMemberName">The name of the Passport member </param>
		/// <returns>The Passport domain for the specified member.</returns>
		// Token: 0x06004C7F RID: 19583 RVA: 0x001054CC File Offset: 0x001036CC
		public string GetDomainFromMemberName(string strMemberName)
		{
			StringBuilder stringBuilder = new StringBuilder(1028);
			int num = UnsafeNativeMethods.PassportDomainFromMemberName(this._iPassport, strMemberName, stringBuilder, 1024);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return stringBuilder.ToString();
		}

		/// <summary>Indicates whether a given profile attribute exists in this user's profile. This class is deprecated.</summary>
		/// <param name="strProfile">The Passport profile attribute to query. </param>
		/// <returns>
		///     <see langword="true" /> if the profile attribute <paramref name="strProfile" /> exists in this user's profile; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004C80 RID: 19584 RVA: 0x00105514 File Offset: 0x00103714
		public bool HasProfile(string strProfile)
		{
			int num = UnsafeNativeMethods.PassportHasProfile(this._iPassport, strProfile);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return num == 0;
		}

		/// <summary>Indicates whether a given flag is set in this user's profile. This class is deprecated.</summary>
		/// <param name="iFlagMask">The Passport profile flag to query. </param>
		/// <returns>
		///     <see langword="true" /> if the Passport profile flag <paramref name="iFlagMask" /> is set in this user's profile; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004C81 RID: 19585 RVA: 0x00105548 File Offset: 0x00103748
		public bool HasFlag(int iFlagMask)
		{
			int num = UnsafeNativeMethods.PassportHasFlag(this._iPassport, iFlagMask);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return num == 0;
		}

		/// <summary>Indicates whether full consent is granted in this user's profile. This class is deprecated.</summary>
		/// <param name="bNeedFullConsent">
		///       <see langword="true" /> to indicate full consent is required for Passport Authentication; otherwise, <see langword="false" />. </param>
		/// <param name="bNeedBirthdate">
		///       <see langword="true" /> to indicate the user's birthdate is required for Passport Authentication; otherwise, <see langword="false" />. </param>
		/// <returns>
		///     <see langword="true" /> if full consent is granted in this user's profile.</returns>
		// Token: 0x06004C82 RID: 19586 RVA: 0x0010557C File Offset: 0x0010377C
		public bool HaveConsent(bool bNeedFullConsent, bool bNeedBirthdate)
		{
			int num = UnsafeNativeMethods.PassportHasConsent(this._iPassport, bNeedFullConsent ? 1 : 0, bNeedBirthdate ? 1 : 0);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return num == 0;
		}

		/// <summary>Gets a specific Passport logon option. This class is deprecated.</summary>
		/// <param name="strOpt">The logon option to query. </param>
		/// <returns>The Passport logon option <paramref name="strOpt" />.</returns>
		// Token: 0x06004C83 RID: 19587 RVA: 0x001055BC File Offset: 0x001037BC
		public object GetOption(string strOpt)
		{
			object obj = new object();
			int num = UnsafeNativeMethods.PassportGetOption(this._iPassport, strOpt, out obj);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return obj;
		}

		/// <summary>Sets a specific Passport logon option. This class is deprecated.</summary>
		/// <param name="strOpt">The option to set. </param>
		/// <param name="vOpt">The value to set. </param>
		// Token: 0x06004C84 RID: 19588 RVA: 0x001055F4 File Offset: 0x001037F4
		public void SetOption(string strOpt, object vOpt)
		{
			int num = UnsafeNativeMethods.PassportSetOption(this._iPassport, strOpt, vOpt);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
		}

		/// <summary>Returns the Passport logout URL string. This class is deprecated.</summary>
		/// <returns>The Passport logout URL string.</returns>
		// Token: 0x06004C85 RID: 19589 RVA: 0x00105624 File Offset: 0x00103824
		public string LogoutURL()
		{
			return this.LogoutURL(null, null, -1, null, -1);
		}

		/// <summary>Returns the Passport logout URL string using the specified parameters. This class is deprecated.</summary>
		/// <param name="szReturnURL">See IPassportManager3.LogoutUrl for more details. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="szCOBrandArgs">See IPassportManager3.LogoutUrl for more details. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iLangID">See IPassportManager3.LogoutUrl for more details. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strDomain">See IPassportManager3.LogoutUrl for more details. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iUseSecureAuth">See IPassportManager3.LogoutUrl for more details. Pass -1 to indicate that Passport should use the default value. </param>
		/// <returns>The Passport logout URL string.</returns>
		// Token: 0x06004C86 RID: 19590 RVA: 0x00105634 File Offset: 0x00103834
		public string LogoutURL(string szReturnURL, string szCOBrandArgs, int iLangID, string strDomain, int iUseSecureAuth)
		{
			StringBuilder stringBuilder = new StringBuilder(4096);
			int num = UnsafeNativeMethods.PassportLogoutURL(this._iPassport, szReturnURL, szCOBrandArgs, iLangID, strDomain, iUseSecureAuth, stringBuilder, 4096);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return stringBuilder.ToString();
		}

		/// <summary>Gets information on whether the Passport member's password was saved. This class is deprecated.</summary>
		/// <returns>
		///     <see langword="true" /> if the Passport member's ticket indicates that the password was saved on the Passport logon page the last time the ticket was refreshed; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700168E RID: 5774
		// (get) Token: 0x06004C87 RID: 19591 RVA: 0x00105680 File Offset: 0x00103880
		public bool HasSavedPassword
		{
			get
			{
				int num = UnsafeNativeMethods.PassportGetHasSavedPassword(this._iPassport);
				if (num < 0)
				{
					throw new COMException(SR.GetString("Passport_method_failed"), num);
				}
				return num == 0;
			}
		}

		/// <summary>Gets a value indicating whether the query string includes a Passport ticket as a cookie. This class is deprecated.</summary>
		/// <returns>
		///     <see langword="true" /> if the query string includes a Passport ticket as a cookie; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700168F RID: 5775
		// (get) Token: 0x06004C88 RID: 19592 RVA: 0x001056B4 File Offset: 0x001038B4
		public bool HasTicket
		{
			get
			{
				int num = UnsafeNativeMethods.PassportHasTicket(this._iPassport);
				if (num < 0)
				{
					throw new COMException(SR.GetString("Passport_method_failed"), num);
				}
				return num == 0;
			}
		}

		/// <summary>Gets the time, in seconds, since the last ticket was issued or refreshed. This class is deprecated.</summary>
		/// <returns>The time, in seconds, since the last ticket was issued or refreshed.</returns>
		// Token: 0x17001690 RID: 5776
		// (get) Token: 0x06004C89 RID: 19593 RVA: 0x001056E8 File Offset: 0x001038E8
		public int TicketAge
		{
			get
			{
				int num = UnsafeNativeMethods.PassportGetTicketAge(this._iPassport);
				if (num < 0)
				{
					throw new COMException(SR.GetString("Passport_method_failed"), num);
				}
				return num;
			}
		}

		/// <summary>Gets the time, in seconds, since a member's logon to the Passport logon server. This class is deprecated.</summary>
		/// <returns>The time, in seconds, since a member's logon to the Passport logon server.</returns>
		// Token: 0x17001691 RID: 5777
		// (get) Token: 0x06004C8A RID: 19594 RVA: 0x00105718 File Offset: 0x00103918
		public int TimeSinceSignIn
		{
			get
			{
				int num = UnsafeNativeMethods.PassportGetTimeSinceSignIn(this._iPassport);
				if (num < 0)
				{
					throw new COMException(SR.GetString("Passport_method_failed"), num);
				}
				return num;
			}
		}

		/// <summary>Returns an HTML fragment containing an image tag for a Passport link. This class is deprecated.</summary>
		/// <returns>An HTML fragment containing an image tag for a Passport link.</returns>
		// Token: 0x06004C8B RID: 19595 RVA: 0x00105748 File Offset: 0x00103948
		public string LogoTag()
		{
			return this.LogoTag(null, -1, -1, null, -1, -1, null, -1, -1);
		}

		/// <summary>Returns an HTML fragment containing an HTML &lt;img&gt; tag for a Passport link. This class is deprecated.</summary>
		/// <param name="strReturnUrl">Sets the URL of the location to which the Login server should redirect members after they log on. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <returns>An HTML fragment containing an image tag for a Passport link.</returns>
		// Token: 0x06004C8C RID: 19596 RVA: 0x00105764 File Offset: 0x00103964
		public string LogoTag(string strReturnUrl)
		{
			return this.LogoTag(strReturnUrl, -1, -1, null, -1, -1, null, -1, -1);
		}

		/// <summary>Returns an HTML fragment containing an image tag for a Passport link. This class is deprecated.</summary>
		/// <returns>An HTML fragment containing an image tag for a Passport link.</returns>
		// Token: 0x06004C8D RID: 19597 RVA: 0x00105780 File Offset: 0x00103980
		public string LogoTag2()
		{
			return this.LogoTag2(null, -1, -1, null, -1, -1, null, -1, -1);
		}

		/// <summary>Returns an HTML fragment containing an HTML &lt;img&gt; tag for a Passport link. This class is deprecated.</summary>
		/// <param name="strReturnUrl">Sets the URL of the location to which the Login server should redirect members after they log on. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <returns>An HTML fragment containing an image tag for a Passport link.</returns>
		// Token: 0x06004C8E RID: 19598 RVA: 0x0010579C File Offset: 0x0010399C
		public string LogoTag2(string strReturnUrl)
		{
			return this.LogoTag2(strReturnUrl, -1, -1, null, -1, -1, null, -1, -1);
		}

		/// <summary>Returns an HTML fragment containing an HTML &lt;img&gt; tag for a Passport link. This class is deprecated.</summary>
		/// <param name="strReturnUrl">Sets the URL of the location to which the Login server should redirect members after they log on. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iTimeWindow">Specifies the interval during which members must have last logged on. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="fForceLogin">Determines how the <paramref name="iTimeWindow" /> parameter gets used. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strCoBrandedArgs">Specifies variables to be appended as query string variables to the URL of the participant's Cobranding Template script page. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iLangID">Specifies the language to be used for the logon page that is displayed to the member. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="fSecure">Declares whether this method is being called from an HTTPS (SSL) page. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strNameSpace">Specifies the domain in which the Passport should be created. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iKPP">Specifies data collection policies for purposes of Children's Online Privacy Protection Act (COPPA) compliance. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="bUseSecureAuth">Declares whether the actual logon UI should be served HTTPS from the Passport domain authority. Pass -1 to indicate that Passport should use the default value. </param>
		/// <returns>An HTML fragment containing an image tag for a Passport link.</returns>
		// Token: 0x06004C8F RID: 19599 RVA: 0x001057B8 File Offset: 0x001039B8
		public string LogoTag(string strReturnUrl, int iTimeWindow, bool fForceLogin, string strCoBrandedArgs, int iLangID, bool fSecure, string strNameSpace, int iKPP, bool bUseSecureAuth)
		{
			return this.LogoTag(strReturnUrl, iTimeWindow, fForceLogin ? 1 : 0, strCoBrandedArgs, iLangID, fSecure ? 1 : 0, strNameSpace, iKPP, bUseSecureAuth ? 10 : 0);
		}

		/// <summary>Returns an HTML fragment containing an HTML &lt;img&gt; tag for a Passport link. This class is deprecated.</summary>
		/// <param name="strReturnUrl">Sets the URL of the location to which the Login server should redirect members after they log on. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iTimeWindow">Specifies the interval during which members must have last logged on. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="iForceLogin">Determines how the <paramref name="iTimeWindow" /> parameter gets used. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strCoBrandedArgs">Specifies variables to be appended as query string variables to the URL of the participant's Cobranding Template script page. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iLangID">Specifies the language to be used for the logon page that is displayed to the member. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="iSecure">Declares whether this method is being called from an HTTPS (SSL) page. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strNameSpace">Specifies the domain in which the Passport should be created. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iKPP">Specifies data collection policies for purposes of Children's Online Privacy Protection Act (COPPA) compliance. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="iUseSecureAuth">Declares whether the actual logon UI should be served HTTPS from the Passport domain authority. Pass -1 to indicate that Passport should use the default value. </param>
		/// <returns>An HTML fragment containing an image tag for a Passport link.</returns>
		// Token: 0x06004C90 RID: 19600 RVA: 0x001057F0 File Offset: 0x001039F0
		public string LogoTag(string strReturnUrl, int iTimeWindow, int iForceLogin, string strCoBrandedArgs, int iLangID, int iSecure, string strNameSpace, int iKPP, int iUseSecureAuth)
		{
			StringBuilder stringBuilder = new StringBuilder(4092);
			int num = UnsafeNativeMethods.PassportLogoTag(this._iPassport, strReturnUrl, iTimeWindow, iForceLogin, strCoBrandedArgs, iLangID, iSecure, strNameSpace, iKPP, iUseSecureAuth, stringBuilder, 4090);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return stringBuilder.ToString();
		}

		/// <summary>Returns an HTML fragment containing an HTML &lt;img&gt; tag for a Passport link. This class is deprecated.</summary>
		/// <param name="strReturnUrl">Sets the URL of the location to which the Login server should redirect members after they log on. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iTimeWindow">Specifies the interval during which members must have last logged on. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="fForceLogin">Determines how the <paramref name="iTimeWindow" /> parameter gets used. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strCoBrandedArgs">Specifies variables to be appended as query string variables to the URL of the participant's Cobranding Template script page. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iLangID">Specifies the language to be used for the logon page that is displayed to the member. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="fSecure">Declares whether this method is being called from an HTTPS (SSL) page. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strNameSpace">Specifies the domain in which the Passport should be created. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iKPP">Specifies data collection policies for purposes of Children's Online Privacy Protection Act (COPPA) compliance. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="bUseSecureAuth">Declares whether the actual logon UI should be served HTTPS from the Passport domain authority. Pass -1 to indicate that Passport should use the default value. </param>
		/// <returns>An HTML fragment containing an image tag for a Passport link.</returns>
		// Token: 0x06004C91 RID: 19601 RVA: 0x00105844 File Offset: 0x00103A44
		public string LogoTag2(string strReturnUrl, int iTimeWindow, bool fForceLogin, string strCoBrandedArgs, int iLangID, bool fSecure, string strNameSpace, int iKPP, bool bUseSecureAuth)
		{
			return this.LogoTag2(strReturnUrl, iTimeWindow, fForceLogin ? 1 : 0, strCoBrandedArgs, iLangID, fSecure ? 1 : 0, strNameSpace, iKPP, bUseSecureAuth ? 10 : 0);
		}

		/// <summary>Returns an HTML fragment containing an HTML &lt;img&gt; tag for a Passport link. This class is deprecated.</summary>
		/// <param name="strReturnUrl">Sets the URL of the location to which the Login server should redirect members after they log on. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iTimeWindow">Specifies the interval during which members must have last logged on. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="iForceLogin">Determines how the <paramref name="iTimeWindow" /> parameter gets used. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strCoBrandedArgs">Specifies variables to be appended as query string variables to the URL of the participant's Cobranding Template script page. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iLangID">Specifies the language to be used for the logon page that is displayed to the member. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="iSecure">Declares whether this method is being called from an HTTPS (SSL) page. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strNameSpace">Specifies the domain in which the Passport should be created. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iKPP">Specifies data collection policies for purposes of Children's Online Privacy Protection Act (COPPA) compliance. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="iUseSecureAuth">Declares whether the actual logon UI should be served HTTPS from the Passport domain authority. Pass -1 to indicate that Passport should use the default value. </param>
		/// <returns>An HTML fragment containing an image tag for a Passport link.</returns>
		// Token: 0x06004C92 RID: 19602 RVA: 0x0010587C File Offset: 0x00103A7C
		public string LogoTag2(string strReturnUrl, int iTimeWindow, int iForceLogin, string strCoBrandedArgs, int iLangID, int iSecure, string strNameSpace, int iKPP, int iUseSecureAuth)
		{
			StringBuilder stringBuilder = new StringBuilder(4092);
			int num = UnsafeNativeMethods.PassportLogoTag2(this._iPassport, strReturnUrl, iTimeWindow, iForceLogin, strCoBrandedArgs, iLangID, iSecure, strNameSpace, iKPP, iUseSecureAuth, stringBuilder, 4090);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return stringBuilder.ToString();
		}

		/// <summary>Returns a string containing the Login server URL for a member, as well as with optional information sent to the Login server in the query string. This class is deprecated.</summary>
		/// <returns>The Login server URL for a member, as well as optional information sent to the Login server in the query string.</returns>
		// Token: 0x06004C93 RID: 19603 RVA: 0x001058D0 File Offset: 0x00103AD0
		public string AuthUrl()
		{
			return this.AuthUrl(null, -1, -1, null, -1, null, -1, -1);
		}

		/// <summary>Returns a string containing the Login server URL for a member, along with optional information sent to the Login server in the query string. This class is deprecated.</summary>
		/// <param name="strReturnUrl">The URL of the location that the Login server should redirect to after logon is complete. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <returns>The Login server URL for a member, as well as the optional information sent to the Login server in the query string.</returns>
		// Token: 0x06004C94 RID: 19604 RVA: 0x001058EC File Offset: 0x00103AEC
		public string AuthUrl(string strReturnUrl)
		{
			return this.AuthUrl(strReturnUrl, -1, -1, null, -1, null, -1, -1);
		}

		/// <summary>Returns a string containing the Login server URL for a member, as well as optional information sent to the Login server in the query string. This class is deprecated.</summary>
		/// <returns>The Login server URL for a member, as well as optional information sent to the Login server in the query string.</returns>
		// Token: 0x06004C95 RID: 19605 RVA: 0x00105908 File Offset: 0x00103B08
		public string AuthUrl2()
		{
			return this.AuthUrl2(null, -1, -1, null, -1, null, -1, -1);
		}

		/// <summary>Returns a string containing the Login server URL for a member, as well as optional information sent to the Login server in the query string. This class is deprecated.</summary>
		/// <param name="strReturnUrl">The URL of the location that the Login server should redirect to after logon is complete. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <returns>The Login server URL for a member, as well as the optional information sent to the Login server in the query string.</returns>
		// Token: 0x06004C96 RID: 19606 RVA: 0x00105924 File Offset: 0x00103B24
		public string AuthUrl2(string strReturnUrl)
		{
			return this.AuthUrl2(strReturnUrl, -1, -1, null, -1, null, -1, -1);
		}

		/// <summary>Returns the authentication server URL for a member. This class is deprecated.</summary>
		/// <param name="strReturnUrl">Sets the URL of the location that the Login server should redirect to after logon is complete. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iTimeWindow">Specifies the interval during which members must have last logged on. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="fForceLogin">Determines how the <paramref name="iTimeWindow" /> parameter will be used. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strCoBrandedArgs">Specifies variables to be appended to the URL of the Cobranding Template script page that was specified at initial participant registration. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iLangID">Specifies the language in which the required domain authority page should be displayed. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strNameSpace">Specifies the domain in which the Passport should be created. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iKPP">Specifies data collection policies for purposes of Children's Online Privacy Protection Act (COPPA) compliance. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="bUseSecureAuth">Declares whether the actual logon UI should be served HTTPS from the Passport domain authority. Pass -1 to indicate that Passport should use the default value. </param>
		/// <returns>The Login server URL for a member, as well as the optional information sent to the Login server in the query string.</returns>
		// Token: 0x06004C97 RID: 19607 RVA: 0x00105940 File Offset: 0x00103B40
		public string AuthUrl(string strReturnUrl, int iTimeWindow, bool fForceLogin, string strCoBrandedArgs, int iLangID, string strNameSpace, int iKPP, bool bUseSecureAuth)
		{
			StringBuilder stringBuilder = new StringBuilder(4092);
			int num = UnsafeNativeMethods.PassportAuthURL(this._iPassport, strReturnUrl, iTimeWindow, fForceLogin ? 1 : 0, strCoBrandedArgs, iLangID, strNameSpace, iKPP, bUseSecureAuth ? 10 : 0, stringBuilder, 4090);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return stringBuilder.ToString();
		}

		/// <summary>Returns a string containing the Login server URL for a member, as well as the optional information sent to the Login server in the query string. This class is deprecated.</summary>
		/// <param name="strReturnUrl">Sets the URL of the location that the Login server should redirect to after logon is complete. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iTimeWindow">Specifies the interval during which members must have last logged on. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="fForceLogin">Determines how the <paramref name="iTimeWindow" /> parameter will be used. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strCoBrandedArgs">Specifies variables to be appended to the URL of the Cobranding Template script page that was specified at initial participant registration. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iLangID">Specifies the language in which the required domain authority page should be displayed. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strNameSpace">Specifies the domain in which the Passport should be created. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iKPP">Specifies data collection policies for purposes of Children's Online Privacy Protection Act (COPPA) compliance. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="bUseSecureAuth">Declares whether the actual logon UI should be served HTTPS from the Passport domain authority. Pass -1 to indicate that Passport should use the default value. </param>
		/// <returns>The Login server URL for a member, as well as the optional information sent to the Login server in the query string.</returns>
		// Token: 0x06004C98 RID: 19608 RVA: 0x001059A0 File Offset: 0x00103BA0
		public string AuthUrl2(string strReturnUrl, int iTimeWindow, bool fForceLogin, string strCoBrandedArgs, int iLangID, string strNameSpace, int iKPP, bool bUseSecureAuth)
		{
			StringBuilder stringBuilder = new StringBuilder(4092);
			int num = UnsafeNativeMethods.PassportAuthURL2(this._iPassport, strReturnUrl, iTimeWindow, fForceLogin ? 1 : 0, strCoBrandedArgs, iLangID, strNameSpace, iKPP, bUseSecureAuth ? 10 : 0, stringBuilder, 4090);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return stringBuilder.ToString();
		}

		/// <summary>Returns a string containing the Login server URL for a member, along with the optional information sent to the Login server in the query string. This class is deprecated.</summary>
		/// <param name="strReturnUrl">Sets the URL of the location that the Login server should redirect to after logon is complete. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iTimeWindow">Specifies the interval during which members must have last logged on. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="iForceLogin">Determines how the <paramref name="iTimeWindow" /> parameter will be used. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strCoBrandedArgs">Specifies variables to be appended to the URL of the Cobranding Template script page that was specified at initial participant registration. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iLangID">Specifies the language in which the required domain authority page should be displayed. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strNameSpace">Specifies the domain in which the Passport should be created. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iKPP">Specifies data collection policies for purposes of Children's Online Privacy Protection Act (COPPA) compliance. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="iUseSecureAuth">Declares whether the actual Login UI should be served HTTPS from the Passport domain authority. Pass -1 to indicate that Passport should use the default value. </param>
		/// <returns>The Login server URL for a member, as well as the optional information sent to the Login server in the query string.</returns>
		// Token: 0x06004C99 RID: 19609 RVA: 0x00105A00 File Offset: 0x00103C00
		public string AuthUrl(string strReturnUrl, int iTimeWindow, int iForceLogin, string strCoBrandedArgs, int iLangID, string strNameSpace, int iKPP, int iUseSecureAuth)
		{
			StringBuilder stringBuilder = new StringBuilder(4092);
			int num = UnsafeNativeMethods.PassportAuthURL(this._iPassport, strReturnUrl, iTimeWindow, iForceLogin, strCoBrandedArgs, iLangID, strNameSpace, iKPP, iUseSecureAuth, stringBuilder, 4090);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return stringBuilder.ToString();
		}

		/// <summary>Retrieves a string containing the Login server URL for a member, as well as the optional information sent to the Login server in the query string. This class is deprecated.</summary>
		/// <param name="strReturnUrl">Sets the URL of the location that the Login server should redirect to after logon is complete. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iTimeWindow">Specifies the interval during which members must have last logged on. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="iForceLogin">Determines how the <paramref name="iTimeWindow" /> parameter will be used. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strCoBrandedArgs">Specifies variables to be appended to the URL of the Cobranding Template script page that was specified at initial participant registration. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iLangID">Specifies the language in which the required domain authority page should be displayed. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strNameSpace">Specifies the domain in which the Passport should be created. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iKPP">Specifies data collection policies for purposes of Children's Online Privacy Protection Act (COPPA) compliance. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="iUseSecureAuth">Declares whether the actual logon UI should be served HTTPS from the Passport domain authority. Pass -1 to indicate that Passport should use the default value. </param>
		/// <returns>The Login server URL for a member, as well as the optional information sent to the Login server in the query string.</returns>
		// Token: 0x06004C9A RID: 19610 RVA: 0x00105A54 File Offset: 0x00103C54
		public string AuthUrl2(string strReturnUrl, int iTimeWindow, int iForceLogin, string strCoBrandedArgs, int iLangID, string strNameSpace, int iKPP, int iUseSecureAuth)
		{
			StringBuilder stringBuilder = new StringBuilder(4092);
			int num = UnsafeNativeMethods.PassportAuthURL2(this._iPassport, strReturnUrl, iTimeWindow, iForceLogin, strCoBrandedArgs, iLangID, strNameSpace, iKPP, iUseSecureAuth, stringBuilder, 4090);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return stringBuilder.ToString();
		}

		/// <summary>Logs the user on, either by generating a 302 redirect URL or by initiating a Passport-aware client authentication exchange. This class is deprecated.</summary>
		/// <param name="szRetURL">The URL to which the Login server should redirect users after sign in is complete. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iTimeWindow">The time value, in seconds. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="fForceLogin">
		///       <see langword="true" /> to have the Login server compare the <paramref name="iTimeWindow" /> parameter against the time since the user last signed in; <see langword="false" /> to have the Login server compare <paramref name="iTimeWindow" /> against the last time the Ticket was refreshed. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="szCOBrandArgs">A string specifying variables to be appended as query string variables to the URL of the participant's Cobranding Template script page. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iLangID">A locale identifier (LCID) specifying the language in which the Login page should be displayed. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strNameSpace">A domain name space to which you want to direct users without Passports to register. The specified name space must appear as a "domain name" entry in the Partner.xml Component Configuration Document (CCD). The typical default name space is "passport.com". Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iKPP">Pass -1 to indicate that Passport should use the default value. This parameter is only relevant when implementing Kids Passport service; however, Kids Passport service cannot currently support use of this method. </param>
		/// <param name="fUseSecureAuth">SSL sign-in is not available as an option in the current version Login servers. Passport Manager methods include SSL sign-in parameters and they may be required for syntax, but they are currently ignored at the server. Check the Passport Web site for updates on the status of SSL sign-in. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="oExtraParams">Name-value pairs to be inserted directly into the challenge authentication header, specifically for Passport-aware authentication interaction. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <returns>An integer result code.</returns>
		// Token: 0x06004C9B RID: 19611 RVA: 0x00105AA8 File Offset: 0x00103CA8
		public int LoginUser(string szRetURL, int iTimeWindow, bool fForceLogin, string szCOBrandArgs, int iLangID, string strNameSpace, int iKPP, bool fUseSecureAuth, object oExtraParams)
		{
			return this.LoginUser(szRetURL, iTimeWindow, fForceLogin ? 1 : 0, szCOBrandArgs, iLangID, strNameSpace, iKPP, fUseSecureAuth ? 10 : 0, oExtraParams);
		}

		/// <summary>Logs the user on, either by generating a 302 redirect URL or initiating a Passport-aware client authentication exchange. This class is deprecated.</summary>
		/// <param name="szRetURL">The URL to which the Login server should redirect users after sign in is complete. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iTimeWindow">The time value, in seconds. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="fForceLogin">Indicates whether the Login server should compare the <paramref name="iTimeWindow" /> parameter against the time since the user last signed in or against the last time the Ticket was refreshed. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="szCOBrandArgs">A string specifying variables to be appended as query string variables to the URL of the participant's Cobranding Template script page. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iLangID">A locale identifier (LCID) specifying the language in which the Login page should be displayed. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strNameSpace">A domain name space to which you want to direct users without Passports to register. The specified name space must appear as a "domain name" entry in the Partner.xml Component Configuration Document (CCD). The typical default name space is "passport.com". Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iKPP">Pass -1 to indicate that Passport should use the default value. This parameter is only relevant when implementing Kids Passport service; however, Kids Passport service cannot currently support use of this method. </param>
		/// <param name="iUseSecureAuth">SSL sign-in is not available as an option in the current version Login servers. Passport Manager methods include SSL sign-in parameters and they may be required for syntax, but they are currently ignored at the server. Check the Passport Web site for updates on the status of SSL sign-in. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="oExtraParams">Name-value pairs to be inserted directly into the challenge authentication header, specifically for Passport-aware authentication interaction. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <returns>An integer result code.</returns>
		// Token: 0x06004C9C RID: 19612 RVA: 0x00105AD8 File Offset: 0x00103CD8
		public int LoginUser(string szRetURL, int iTimeWindow, int fForceLogin, string szCOBrandArgs, int iLangID, string strNameSpace, int iKPP, int iUseSecureAuth, object oExtraParams)
		{
			string text = this.GetLoginChallenge(szRetURL, iTimeWindow, fForceLogin, szCOBrandArgs, iLangID, strNameSpace, iKPP, iUseSecureAuth, oExtraParams);
			if (text == null || text.Length < 1)
			{
				return -1;
			}
			HttpContext httpContext = HttpContext.Current;
			this.SetHeaders(httpContext, text);
			this._WWWAuthHeaderSet = true;
			text = httpContext.Request.Headers["Accept-Auth"];
			if (text != null && text.Length > 0 && text.IndexOf("Passport", StringComparison.Ordinal) >= 0)
			{
				httpContext.Response.StatusCode = 401;
				httpContext.Response.End();
				return 0;
			}
			text = this.AuthUrl(szRetURL, iTimeWindow, fForceLogin, szCOBrandArgs, iLangID, strNameSpace, iKPP, iUseSecureAuth);
			if (!string.IsNullOrEmpty(text))
			{
				httpContext.Response.Redirect(text, false);
				return 0;
			}
			return -1;
		}

		/// <summary>Logs the user on, either by generating a 302 redirect URL or initiating a Passport-aware client authentication exchange. This class is deprecated.</summary>
		/// <returns>An integer result code.</returns>
		// Token: 0x06004C9D RID: 19613 RVA: 0x00105B98 File Offset: 0x00103D98
		public int LoginUser()
		{
			return this.LoginUser(null, -1, -1, null, -1, null, -1, -1, null);
		}

		/// <summary>Logs the user on, either by generating a 302 redirect URL or initiating a Passport-aware client authentication exchange. This class is deprecated.</summary>
		/// <param name="strReturnUrl">The URL to which the Login server should redirect users after sign in is complete. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <returns>An integer result code.</returns>
		// Token: 0x06004C9E RID: 19614 RVA: 0x00105BB4 File Offset: 0x00103DB4
		public int LoginUser(string strReturnUrl)
		{
			return this.LoginUser(strReturnUrl, -1, -1, null, -1, null, -1, -1, null);
		}

		/// <summary>Logs the user on, either by generating a 302 redirect URL or initiating a Passport-aware client authentication exchange. This class is deprecated.</summary>
		/// <returns>A string representing the Passport Login Challenge.</returns>
		// Token: 0x06004C9F RID: 19615 RVA: 0x00105BD0 File Offset: 0x00103DD0
		public string GetLoginChallenge()
		{
			return this.GetLoginChallenge(null, -1, -1, null, -1, null, -1, -1, null);
		}

		/// <summary>Logs the user on by outputting the appropriate headers to either a 302 redirect URL or the initiation of a Passport-aware client authentication exchange. This class is deprecated.</summary>
		/// <param name="strReturnUrl">See Passport documentation for IPassportManager3.GetLoginChallenge. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <returns>A string representing the Passport Login Challenge.</returns>
		// Token: 0x06004CA0 RID: 19616 RVA: 0x00105BEC File Offset: 0x00103DEC
		public string GetLoginChallenge(string strReturnUrl)
		{
			return this.GetLoginChallenge(strReturnUrl, -1, -1, null, -1, null, -1, -1, null);
		}

		/// <summary>Logs the user on, either by generating a 302 redirect URL or initiating a Passport-aware client authentication exchange. This class is deprecated.</summary>
		/// <param name="szRetURL">See Passport documentation for IPassportManager3.GetLoginChallenge. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iTimeWindow">See Passport documentation for IPassportManager3.GetLoginChallenge. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="fForceLogin">See Passport documentation for IPassportManager3.GetLoginChallenge. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="szCOBrandArgs">See Passport documentation for IPassportManager3.GetLoginChallenge. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iLangID">See Passport documentation for IPassportManager3.GetLoginChallenge. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="strNameSpace">See Passport documentation for IPassportManager3.GetLoginChallenge. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <param name="iKPP">See Passport documentation for IPassportManager3.GetLoginChallenge. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="iUseSecureAuth">See Passport documentation for IPassportManager3.GetLoginChallenge. Pass -1 to indicate that Passport should use the default value. </param>
		/// <param name="oExtraParams">See Passport documentation for IPassportManager3.GetLoginChallenge. Pass <see langword="null" /> to indicate that Passport should use the default value. </param>
		/// <returns>A string representing the Passport Login Challenge.</returns>
		// Token: 0x06004CA1 RID: 19617 RVA: 0x00105C08 File Offset: 0x00103E08
		public string GetLoginChallenge(string szRetURL, int iTimeWindow, int fForceLogin, string szCOBrandArgs, int iLangID, string strNameSpace, int iKPP, int iUseSecureAuth, object oExtraParams)
		{
			StringBuilder stringBuilder = new StringBuilder(4092);
			int num = UnsafeNativeMethods.PassportGetLoginChallenge(this._iPassport, szRetURL, iTimeWindow, fForceLogin, szCOBrandArgs, iLangID, strNameSpace, iKPP, iUseSecureAuth, oExtraParams, stringBuilder, 4090);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			string text = stringBuilder.ToString();
			if (text != null && !StringUtil.StringStartsWith(text, "WWW-Authenticate"))
			{
				text = "WWW-Authenticate: " + text;
			}
			return text;
		}

		/// <summary>Provides information for a Passport domain by querying the Passport manager for the requested domain attribute. This class is deprecated.</summary>
		/// <param name="strAttribute">The name of the attribute value to retrieve. </param>
		/// <param name="iLCID">The language in which various Passport network pages should be displayed to the member. </param>
		/// <param name="strDomain">The domain authority name to query for an attribute. </param>
		/// <returns>A string representing the requested attribute.</returns>
		// Token: 0x06004CA2 RID: 19618 RVA: 0x00105C7C File Offset: 0x00103E7C
		public string GetDomainAttribute(string strAttribute, int iLCID, string strDomain)
		{
			StringBuilder stringBuilder = new StringBuilder(1028);
			int num = UnsafeNativeMethods.PassportGetDomainAttribute(this._iPassport, strAttribute, iLCID, strDomain, stringBuilder, 1024);
			if (num >= 0)
			{
				return stringBuilder.ToString();
			}
			throw new COMException(SR.GetString("Passport_method_failed"), num);
		}

		/// <summary>Gets information on a specific attribute of the Passport authentication ticket. This class is deprecated.</summary>
		/// <param name="strAttribute">A string identifying the Passport authentication ticket to return. </param>
		/// <returns>An object representing an attribute of the Passport authentication ticket.</returns>
		// Token: 0x06004CA3 RID: 19619 RVA: 0x00105CC4 File Offset: 0x00103EC4
		public object Ticket(string strAttribute)
		{
			object obj = new object();
			int num = UnsafeNativeMethods.PassportTicket(this._iPassport, strAttribute, out obj);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return obj;
		}

		/// <summary>Gets the contents of a registry key under the HKLM\SW\Microsoft\Passport hive. This class is deprecated.</summary>
		/// <param name="strAttribute">The name of the registry key. </param>
		/// <returns>The contents of the registry key.</returns>
		// Token: 0x06004CA4 RID: 19620 RVA: 0x00105CFC File Offset: 0x00103EFC
		public object GetCurrentConfig(string strAttribute)
		{
			object obj = new object();
			int num = UnsafeNativeMethods.PassportGetCurrentConfig(this._iPassport, strAttribute, out obj);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return obj;
		}

		/// <summary>Gets the Passport Unique Identifier (PUID) for the currently authenticated user, in hexadecimal form. This class is deprecated.</summary>
		/// <returns>The PUID for the currently authenticated user, in hexadecimal form.</returns>
		// Token: 0x17001692 RID: 5778
		// (get) Token: 0x06004CA5 RID: 19621 RVA: 0x00105D34 File Offset: 0x00103F34
		public string HexPUID
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				int num = UnsafeNativeMethods.PassportHexPUID(this._iPassport, stringBuilder, 1024);
				if (num >= 0)
				{
					return stringBuilder.ToString();
				}
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Web.Security.PassportIdentity" /> class. This class is deprecated.</summary>
		// Token: 0x06004CA6 RID: 19622 RVA: 0x00105D79 File Offset: 0x00103F79
		void IDisposable.Dispose()
		{
			if (this._iPassport != IntPtr.Zero)
			{
				UnsafeNativeMethods.PassportDestroy(this._iPassport);
			}
			this._iPassport = IntPtr.Zero;
			GC.SuppressFinalize(this);
		}

		/// <summary>Logs off the given Passport member from the current session. This class is deprecated.</summary>
		/// <param name="strSignOutDotGifFileName">An HTML fragment containing an image for the user to click on to sign out. </param>
		// Token: 0x06004CA7 RID: 19623 RVA: 0x00105DAC File Offset: 0x00103FAC
		public static void SignOut(string strSignOutDotGifFileName)
		{
			HttpContext httpContext = HttpContext.Current;
			string[] array = new string[] { "MSPAuth", "MSPProf", "MSPConsent", "MSPSecAuth", "MSPProfC" };
			string[] array2 = new string[] { "TicketDomain", "TicketDomain", "ProfileDomain", "SecureDomain", "TicketDomain" };
			string[] array3 = new string[] { "TicketPath", "TicketPath", "ProfilePath", "SecurePath", "TicketPath" };
			string[] array4 = new string[5];
			string[] array5 = new string[5];
			httpContext.Response.ClearHeaders();
			try
			{
				PassportIdentity passportIdentity;
				if (httpContext.User.Identity is PassportIdentity)
				{
					passportIdentity = (PassportIdentity)httpContext.User.Identity;
				}
				else
				{
					passportIdentity = new PassportIdentity();
				}
				if (passportIdentity != null && PassportIdentity._iPassportVer >= 3)
				{
					for (int i = 0; i < 5; i++)
					{
						object currentConfig = passportIdentity.GetCurrentConfig(array2[i]);
						if (currentConfig != null && currentConfig is string)
						{
							array4[i] = (string)currentConfig;
						}
					}
					for (int i = 0; i < 5; i++)
					{
						object currentConfig2 = passportIdentity.GetCurrentConfig(array3[i]);
						if (currentConfig2 != null && currentConfig2 is string)
						{
							array5[i] = (string)currentConfig2;
						}
					}
				}
			}
			catch
			{
			}
			for (int i = 0; i < 5; i++)
			{
				HttpCookie httpCookie = new HttpCookie(array[i], string.Empty);
				httpCookie.Expires = new DateTime(1998, 1, 1);
				if (array4[i] != null && array4[i].Length > 0)
				{
					httpCookie.Domain = array4[i];
				}
				if (array5[i] != null && array5[i].Length > 0)
				{
					httpCookie.Path = array5[i];
				}
				else
				{
					httpCookie.Path = "/";
				}
				httpContext.Response.Cookies.Add(httpCookie);
			}
			httpContext.Response.Expires = -1;
			httpContext.Response.Cache.SetCacheability(HttpCacheability.NoCache);
			httpContext.Response.AppendHeader("Pragma", "no-cache");
			httpContext.Response.ContentType = "image/gif";
			httpContext.Response.WriteFile(strSignOutDotGifFileName);
			string text = httpContext.Request.QueryString["ru"];
			if (text != null && text.Length > 1)
			{
				httpContext.Response.Redirect(text, false);
			}
		}

		/// <summary>Encrypts data using the Passport participant key for the current site. This class is deprecated.</summary>
		/// <param name="strData">The data to be encrypted. </param>
		/// <returns>Data encrypted using the Passport participant key for the current site.</returns>
		// Token: 0x06004CA8 RID: 19624 RVA: 0x00106044 File Offset: 0x00104244
		public static string Encrypt(string strData)
		{
			return PassportIdentity.CallPassportCryptFunction(0, strData);
		}

		/// <summary>Decrypts data using the Passport participant key for the current site. This class is deprecated.</summary>
		/// <param name="strData">The data to be decrypted. </param>
		/// <returns>Data decrypted using the Passport participant key for the current site.</returns>
		// Token: 0x06004CA9 RID: 19625 RVA: 0x0010604D File Offset: 0x0010424D
		public static string Decrypt(string strData)
		{
			return PassportIdentity.CallPassportCryptFunction(1, strData);
		}

		/// <summary>Compresses data. This class is deprecated.</summary>
		/// <param name="strData">The data to be compressed. </param>
		/// <returns>The compressed data.</returns>
		// Token: 0x06004CAA RID: 19626 RVA: 0x00106056 File Offset: 0x00104256
		public static string Compress(string strData)
		{
			return PassportIdentity.CallPassportCryptFunction(2, strData);
		}

		/// <summary>Decompresses data that has been compressed by the <see cref="M:System.Web.Security.PassportIdentity.Compress(System.String)" /> method. This class is deprecated.</summary>
		/// <param name="strData">The data to be decompressed. </param>
		/// <returns>The decompressed data.</returns>
		// Token: 0x06004CAB RID: 19627 RVA: 0x0010605F File Offset: 0x0010425F
		public static string Decompress(string strData)
		{
			return PassportIdentity.CallPassportCryptFunction(3, strData);
		}

		/// <summary>Sets the key being used for Passport encryption and decryption. This class is deprecated.</summary>
		/// <param name="strHost">The host name or IP address. </param>
		/// <returns>An integer result code.</returns>
		// Token: 0x06004CAC RID: 19628 RVA: 0x00106068 File Offset: 0x00104268
		public static int CryptPutHost(string strHost)
		{
			int num = UnsafeNativeMethods.PassportCryptPut(0, strHost);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return num;
		}

		/// <summary>Sets the key being used for Passport encryption and decryption by referring to the site-name label assigned to that key when the key was first installed. This class is deprecated.</summary>
		/// <param name="strSite">The site label. </param>
		/// <returns>An integer result code.</returns>
		// Token: 0x06004CAD RID: 19629 RVA: 0x00106094 File Offset: 0x00104294
		public static int CryptPutSite(string strSite)
		{
			int num = UnsafeNativeMethods.PassportCryptPut(1, strSite);
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return num;
		}

		/// <summary>Gets the state of a flag indicating if the Passport Manager is in a valid state for encryption. This class is deprecated.</summary>
		/// <returns>
		///     <see langword="true" /> if the key used for encryption and decryption is valid and if the Passport Manager is in a valid state for encryption; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004CAE RID: 19630 RVA: 0x001060C0 File Offset: 0x001042C0
		public static bool CryptIsValid()
		{
			int num = UnsafeNativeMethods.PassportCryptIsValid();
			if (num < 0)
			{
				throw new COMException(SR.GetString("Passport_method_failed"), num);
			}
			return num == 0;
		}

		// Token: 0x06004CAF RID: 19631 RVA: 0x001060EC File Offset: 0x001042EC
		private static string CallPassportCryptFunction(int iFunctionID, string strData)
		{
			int num = ((strData == null || strData.Length < 512) ? 512 : strData.Length);
			StringBuilder stringBuilder;
			int num2;
			for (;;)
			{
				num *= 2;
				stringBuilder = new StringBuilder(num);
				num2 = UnsafeNativeMethods.PassportCrypt(iFunctionID, strData, stringBuilder, num);
				if (num2 == 0)
				{
					break;
				}
				if (num2 != -2147024774 && num2 < 0)
				{
					goto Block_5;
				}
				if (num2 != -2147024774 || num >= 10485760)
				{
					goto IL_006C;
				}
			}
			return stringBuilder.ToString();
			Block_5:
			throw new COMException(SR.GetString("Passport_method_failed"), num2);
			IL_006C:
			return null;
		}

		// Token: 0x04002908 RID: 10504
		private string _Name;

		// Token: 0x04002909 RID: 10505
		private bool _Authenticated;

		// Token: 0x0400290A RID: 10506
		private IntPtr _iPassport;

		// Token: 0x0400290B RID: 10507
		private static int _iPassportVer;

		// Token: 0x0400290C RID: 10508
		private bool _WWWAuthHeaderSet;
	}
}
