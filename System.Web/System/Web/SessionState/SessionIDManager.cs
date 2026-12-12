using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Security;
using System.Web.Util;

namespace System.Web.SessionState
{
	/// <summary>Manages unique identifiers for ASP.NET session state.</summary>
	// Token: 0x02000128 RID: 296
	public class SessionIDManager : ISessionIDManager
	{
		/// <summary>Gets the maximum length of a valid session identifier.</summary>
		/// <returns>The maximum length of a valid session identifier.</returns>
		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x060011B8 RID: 4536 RVA: 0x00031AFA File Offset: 0x0002FCFA
		public static int SessionIDMaxLength
		{
			get
			{
				return 80;
			}
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x00031B00 File Offset: 0x0002FD00
		private void OneTimeInit()
		{
			SessionStateSection sessionState = RuntimeConfig.GetAppConfig().SessionState;
			SessionIDManager.s_appPath = HostingEnvironment.ApplicationVirtualPathObject.VirtualPathString;
			SessionIDManager.s_iSessionId = SessionIDManager.s_appPath.Length;
			SessionIDManager.s_config = sessionState;
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x060011BA RID: 4538 RVA: 0x00031B3C File Offset: 0x0002FD3C
		private static SessionStateSection Config
		{
			get
			{
				if (SessionIDManager.s_config == null)
				{
					throw new HttpException(SR.GetString("SessionIDManager_uninit"));
				}
				return SessionIDManager.s_config;
			}
		}

		/// <summary>Initializes the <see cref="T:System.Web.SessionState.SessionIDManager" /> object with information from configuration files.</summary>
		// Token: 0x060011BB RID: 4539 RVA: 0x00031B5C File Offset: 0x0002FD5C
		public void Initialize()
		{
			if (SessionIDManager.s_config == null)
			{
				SessionIDManager.s_lock.AcquireWriterLock();
				try
				{
					if (SessionIDManager.s_config == null)
					{
						this.OneTimeInit();
					}
				}
				finally
				{
					SessionIDManager.s_lock.ReleaseWriterLock();
				}
			}
			this._isInherited = !(base.GetType() == typeof(SessionIDManager));
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x00031BC4 File Offset: 0x0002FDC4
		internal void GetCookielessSessionID(HttpContext context, bool allowRedirect, out bool cookieless)
		{
			HttpRequest request = context.Request;
			cookieless = CookielessHelperClass.UseCookieless(context, allowRedirect, SessionIDManager.Config.Cookieless);
			context.Items["AspCookielessBoolSession"] = cookieless;
			if (cookieless)
			{
				string text = context.CookielessHelper.GetCookieValue('S');
				if (text == null)
				{
					text = string.Empty;
				}
				text = this.Decode(text);
				if (!this.ValidateInternal(text, false))
				{
					return;
				}
				context.Items.Add("AspCookielessSession", text);
			}
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x00031C44 File Offset: 0x0002FE44
		private static HttpCookie CreateSessionCookie(string id)
		{
			return new HttpCookie(SessionIDManager.Config.CookieName, id)
			{
				Path = "/",
				SameSite = SessionIDManager.Config.CookieSameSite,
				HttpOnly = true
			};
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x00031C88 File Offset: 0x0002FE88
		internal static bool CheckIdLength(string id, bool throwOnFail)
		{
			bool flag = true;
			if (id.Length > 80)
			{
				if (throwOnFail)
				{
					throw new HttpException(SR.GetString("Session_id_too_long", new object[]
					{
						80.ToString(CultureInfo.InvariantCulture),
						id
					}));
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x00031CD3 File Offset: 0x0002FED3
		private bool ValidateInternal(string id, bool throwOnIdCheck)
		{
			return SessionIDManager.CheckIdLength(id, throwOnIdCheck) && this.Validate(id);
		}

		/// <summary>Gets a value indicating whether a session identifier is valid.</summary>
		/// <param name="id">The session identifier to validate. </param>
		/// <returns>
		///     <see langword="true" /> if the session identifier is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x060011C0 RID: 4544 RVA: 0x00031CE7 File Offset: 0x0002FEE7
		public virtual bool Validate(string id)
		{
			return SessionId.IsLegit(id);
		}

		/// <summary>Encodes the session identifier for saving to either a cookie or the URL.</summary>
		/// <param name="id">The session identifier to encode. </param>
		/// <returns>The encoded session identifier.</returns>
		// Token: 0x060011C1 RID: 4545 RVA: 0x00031CEF File Offset: 0x0002FEEF
		public virtual string Encode(string id)
		{
			if (this._isInherited)
			{
				return HttpUtility.UrlEncode(id);
			}
			return id;
		}

		/// <summary>Decodes a URL-encoded session identifier obtained from a cookie or the URL.</summary>
		/// <param name="id">The session identifier to decode. </param>
		/// <returns>The decoded session identifier.</returns>
		// Token: 0x060011C2 RID: 4546 RVA: 0x00031D01 File Offset: 0x0002FF01
		public virtual string Decode(string id)
		{
			if (this._isInherited)
			{
				return HttpUtility.UrlDecode(id);
			}
			return id.ToLower(CultureInfo.InvariantCulture);
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x00031D20 File Offset: 0x0002FF20
		internal bool UseCookieless(HttpContext context)
		{
			if (SessionIDManager.Config.Cookieless == HttpCookieMode.UseCookies)
			{
				return false;
			}
			object obj = context.Items["AspCookielessBoolSession"];
			return (bool)obj;
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x00031D53 File Offset: 0x0002FF53
		private void CheckInitializeRequestCalled(HttpContext context)
		{
			if (context.Items["AspSessionIDManagerInitializeRequestCalled"] == null)
			{
				throw new HttpException(SR.GetString("SessionIDManager_InitializeRequest_not_called"));
			}
		}

		/// <summary>Performs per-request initialization of the <see cref="T:System.Web.SessionState.SessionIDManager" /> object.</summary>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> object that contains information about the current request.</param>
		/// <param name="suppressAutoDetectRedirect">
		///       <see langword="true" /> to redirect to determine cookie support; otherwise, <see langword="false" /> to suppress automatic redirection to determine cookie support.</param>
		/// <param name="supportSessionIDReissue">When this method returns, contains a Boolean that indicates whether the <see cref="T:System.Web.SessionState.SessionIDManager" /> object supports issuing new session IDs when the original ID is out of date. This parameter is passed uninitialized.</param>
		/// <returns>
		///     <see langword="true" /> to indicate the <see cref="T:System.Web.SessionState.SessionIDManager" /> object has done a redirect to determine cookie support; otherwise, <see langword="false" />.</returns>
		// Token: 0x060011C5 RID: 4549 RVA: 0x00031D78 File Offset: 0x0002FF78
		public bool InitializeRequest(HttpContext context, bool suppressAutoDetectRedirect, out bool supportSessionIDReissue)
		{
			if (context.Items["AspSessionIDManagerInitializeRequestCalled"] != null)
			{
				supportSessionIDReissue = this.UseCookieless(context);
				return false;
			}
			context.Items["AspSessionIDManagerInitializeRequestCalled"] = true;
			if (SessionIDManager.Config.Cookieless == HttpCookieMode.UseCookies)
			{
				supportSessionIDReissue = false;
				return false;
			}
			bool flag;
			this.GetCookielessSessionID(context, !suppressAutoDetectRedirect, out flag);
			supportSessionIDReissue = flag;
			return context.Response.IsRequestBeingRedirected;
		}

		/// <summary>Gets the session-identifier value from the current Web request.</summary>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" /> object that references server objects used to process HTTP requests (for example, the <see cref="P:System.Web.HttpContext.Request" /> and <see cref="P:System.Web.HttpContext.Response" /> properties).</param>
		/// <returns>The current <see cref="P:System.Web.SessionState.HttpSessionState.SessionID" />.</returns>
		/// <exception cref="T:System.Web.HttpException">The length of the session-identifier value retrieved from the HTTP request exceeds the <see cref="P:System.Web.SessionState.SessionIDManager.SessionIDMaxLength" /> value.</exception>
		// Token: 0x060011C6 RID: 4550 RVA: 0x00031DE8 File Offset: 0x0002FFE8
		public string GetSessionID(HttpContext context)
		{
			string text = null;
			this.CheckInitializeRequestCalled(context);
			if (this.UseCookieless(context))
			{
				text = (string)context.Items["AspCookielessSession"];
			}
			else
			{
				HttpCookie httpCookie = context.Request.Cookies[SessionIDManager.Config.CookieName];
				if (httpCookie != null && httpCookie.Value != null)
				{
					text = this.Decode(httpCookie.Value);
					if (text != null && !this.ValidateInternal(text, false))
					{
						text = null;
					}
				}
			}
			return text;
		}

		/// <summary>Creates a unique session identifier for the session.</summary>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" /> object that references server objects used to process HTTP requests (for example, the <see cref="P:System.Web.HttpContext.Request" /> and <see cref="P:System.Web.HttpContext.Response" /> properties).</param>
		/// <returns>A unique session identifier.</returns>
		// Token: 0x060011C7 RID: 4551 RVA: 0x00031E62 File Offset: 0x00030062
		public virtual string CreateSessionID(HttpContext context)
		{
			return SessionId.Create(ref this._randgen);
		}

		/// <summary>Saves a newly created session identifier to the HTTP response.</summary>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" /> object that references server objects used to process HTTP requests (for example, the <see cref="P:System.Web.HttpContext.Request" /> and <see cref="P:System.Web.HttpContext.Response" /> properties).</param>
		/// <param name="id">The session identifier. </param>
		/// <param name="redirected">When this method returns, contains a Boolean value that is<see langword=" true" /> if the response is redirected to the current URL with the session identifier added to the URL; otherwise, <see langword="false" />. </param>
		/// <param name="cookieAdded">When this method returns, contains a Boolean value that is<see langword=" true" /> if a cookie has been added to the HTTP response; otherwise, <see langword="false" />. </param>
		/// <exception cref="T:System.Web.HttpException">The response has already been sent.-or-The session ID passed to this method failed validation. </exception>
		// Token: 0x060011C8 RID: 4552 RVA: 0x00031E70 File Offset: 0x00030070
		public void SaveSessionID(HttpContext context, string id, out bool redirected, out bool cookieAdded)
		{
			redirected = false;
			cookieAdded = false;
			this.CheckInitializeRequestCalled(context);
			if (context.Response.HeadersWritten)
			{
				throw new HttpException(SR.GetString("Cant_save_session_id_because_response_was_flushed"));
			}
			if (!this.ValidateInternal(id, true))
			{
				throw new HttpException(SR.GetString("Cant_save_session_id_because_id_is_invalid", new object[] { id }));
			}
			string text = this.Encode(id);
			if (!this.UseCookieless(context))
			{
				HttpCookie httpCookie = SessionIDManager.CreateSessionCookie(text);
				context.Response.Cookies.Add(httpCookie);
				cookieAdded = true;
				return;
			}
			context.CookielessHelper.SetCookieValue('S', text);
			HttpRequest request = context.Request;
			string text2 = request.Path;
			string queryStringText = request.QueryStringText;
			if (!string.IsNullOrEmpty(queryStringText))
			{
				text2 = text2 + "?" + queryStringText;
			}
			context.Response.Redirect(text2, false);
			context.ApplicationInstance.CompleteRequest();
			redirected = true;
		}

		/// <summary>Deletes the session-identifier cookie from the HTTP response.</summary>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" /> object that references server objects used to process HTTP requests (for example, the <see cref="P:System.Web.HttpContext.Request" /> and <see cref="P:System.Web.HttpContext.Response" /> properties).</param>
		// Token: 0x060011C9 RID: 4553 RVA: 0x00031F50 File Offset: 0x00030150
		public void RemoveSessionID(HttpContext context)
		{
			context.Response.Cookies.RemoveCookie(SessionIDManager.Config.CookieName);
		}

		// Token: 0x04001402 RID: 5122
		private const int COOKIELESS_SESSION_LENGTH = 26;

		// Token: 0x04001403 RID: 5123
		internal const string COOKIELESS_SESSION_KEY = "AspCookielessSession";

		// Token: 0x04001404 RID: 5124
		internal const string COOKIELESS_BOOL_SESSION_KEY = "AspCookielessBoolSession";

		// Token: 0x04001405 RID: 5125
		internal const string ASP_SESSIONID_MANAGER_INITIALIZEREQUEST_CALLED_KEY = "AspSessionIDManagerInitializeRequestCalled";

		// Token: 0x04001406 RID: 5126
		private static string s_appPath;

		// Token: 0x04001407 RID: 5127
		private static int s_iSessionId;

		// Token: 0x04001408 RID: 5128
		internal const HttpCookieMode COOKIEMODE_DEFAULT = HttpCookieMode.UseCookies;

		// Token: 0x04001409 RID: 5129
		internal const string SESSION_COOKIE_DEFAULT = "ASP.NET_SessionId";

		// Token: 0x0400140A RID: 5130
		internal const int SESSION_ID_LENGTH_LIMIT = 80;

		// Token: 0x0400140B RID: 5131
		private static ReadWriteSpinLock s_lock;

		// Token: 0x0400140C RID: 5132
		private static SessionStateSection s_config;

		// Token: 0x0400140D RID: 5133
		private bool _isInherited;

		// Token: 0x0400140E RID: 5134
		private RandomNumberGenerator _randgen;
	}
}
