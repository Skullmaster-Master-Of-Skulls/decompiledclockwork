using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.Configuration;
using System.Web.Security.Cryptography;

namespace System.Web.Security
{
	/// <summary>Manages anonymous identifiers for the ASP.NET application.</summary>
	// Token: 0x020005CD RID: 1485
	public sealed class AnonymousIdentificationModule : IHttpModule
	{
		/// <summary>Creates an instance of the <see cref="T:System.Web.Security.AnonymousIdentificationModule" /> class.</summary>
		// Token: 0x06004B46 RID: 19270 RVA: 0x000030B5 File Offset: 0x000012B5
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public AnonymousIdentificationModule()
		{
		}

		/// <summary>Occurs when a new anonymous identifier is created.</summary>
		// Token: 0x14000126 RID: 294
		// (add) Token: 0x06004B47 RID: 19271 RVA: 0x000FF021 File Offset: 0x000FD221
		// (remove) Token: 0x06004B48 RID: 19272 RVA: 0x000FF03A File Offset: 0x000FD23A
		public event AnonymousIdentificationEventHandler Creating
		{
			add
			{
				this._CreateNewIdEventHandler = (AnonymousIdentificationEventHandler)Delegate.Combine(this._CreateNewIdEventHandler, value);
			}
			remove
			{
				this._CreateNewIdEventHandler = (AnonymousIdentificationEventHandler)Delegate.Remove(this._CreateNewIdEventHandler, value);
			}
		}

		/// <summary>Clears the anonymous cookie or identifier associated with a session.</summary>
		/// <exception cref="T:System.NotSupportedException">Calling <see cref="M:System.Web.Security.AnonymousIdentificationModule.ClearAnonymousIdentifier" /> when the anonymous identification is not enabled.-or-The user for the current request is anonymous.</exception>
		// Token: 0x06004B49 RID: 19273 RVA: 0x000FF054 File Offset: 0x000FD254
		public static void ClearAnonymousIdentifier()
		{
			if (!AnonymousIdentificationModule.s_Initialized)
			{
				AnonymousIdentificationModule.Initialize();
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return;
			}
			if (!AnonymousIdentificationModule.s_Enabled || !httpContext.Request.IsAuthenticated)
			{
				throw new NotSupportedException(SR.GetString("Anonymous_ClearAnonymousIdentifierNotSupported"));
			}
			bool flag = false;
			if (httpContext.CookielessHelper.GetCookieValue('A') != null)
			{
				httpContext.CookielessHelper.SetCookieValue('A', null);
				flag = true;
			}
			if (!CookielessHelperClass.UseCookieless(httpContext, false, AnonymousIdentificationModule.s_CookieMode) || httpContext.Request.Browser.Cookies)
			{
				string text = string.Empty;
				if (httpContext.Request.Browser["supportsEmptyStringInCookieValue"] == "false")
				{
					text = "NoCookie";
				}
				HttpCookie httpCookie = new HttpCookie(AnonymousIdentificationModule.s_CookieName, text);
				httpCookie.HttpOnly = true;
				httpCookie.Path = AnonymousIdentificationModule.s_CookiePath;
				httpCookie.Secure = AnonymousIdentificationModule.s_RequireSSL;
				if (AnonymousIdentificationModule.s_Domain != null)
				{
					httpCookie.Domain = AnonymousIdentificationModule.s_Domain;
				}
				httpCookie.Expires = new DateTime(1999, 10, 12);
				httpContext.Response.Cookies.RemoveCookie(AnonymousIdentificationModule.s_CookieName);
				httpContext.Response.Cookies.Add(httpCookie);
			}
			if (flag)
			{
				httpContext.Response.Redirect(httpContext.Request.RawUrl, false);
			}
		}

		/// <summary>Releases all resources, other than memory, used by the <see cref="T:System.Web.Security.AnonymousIdentificationModule" />.</summary>
		// Token: 0x06004B4A RID: 19274 RVA: 0x00006164 File Offset: 0x00004364
		public void Dispose()
		{
		}

		/// <summary>Initializes the <see cref="T:System.Web.Security.AnonymousIdentificationModule" /> object.</summary>
		/// <param name="app">The current <see cref="T:System.Web.HttpApplication" /> instance. </param>
		// Token: 0x06004B4B RID: 19275 RVA: 0x000FF19B File Offset: 0x000FD39B
		public void Init(HttpApplication app)
		{
			if (!AnonymousIdentificationModule.s_Initialized)
			{
				AnonymousIdentificationModule.Initialize();
			}
			if (AnonymousIdentificationModule.s_Enabled)
			{
				app.PostAuthenticateRequest += this.OnEnter;
			}
		}

		// Token: 0x06004B4C RID: 19276 RVA: 0x000FF1C4 File Offset: 0x000FD3C4
		private void OnEnter(object source, EventArgs eventArgs)
		{
			if (!AnonymousIdentificationModule.s_Initialized)
			{
				AnonymousIdentificationModule.Initialize();
			}
			if (!AnonymousIdentificationModule.s_Enabled)
			{
				return;
			}
			bool flag = false;
			string text = null;
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			bool isAuthenticated = context.Request.IsAuthenticated;
			bool flag2;
			if (isAuthenticated)
			{
				flag2 = CookielessHelperClass.UseCookieless(context, false, AnonymousIdentificationModule.s_CookieMode);
			}
			else
			{
				flag2 = CookielessHelperClass.UseCookieless(context, true, AnonymousIdentificationModule.s_CookieMode);
			}
			if (AnonymousIdentificationModule.s_RequireSSL && !context.Request.IsSecureConnection && !flag2)
			{
				HttpCookie httpCookie = context.Request.Cookies[AnonymousIdentificationModule.s_CookieName];
				if (httpCookie != null)
				{
					httpCookie = new HttpCookie(AnonymousIdentificationModule.s_CookieName, string.Empty);
					httpCookie.HttpOnly = true;
					httpCookie.Path = AnonymousIdentificationModule.s_CookiePath;
					httpCookie.Secure = AnonymousIdentificationModule.s_RequireSSL;
					if (AnonymousIdentificationModule.s_Domain != null)
					{
						httpCookie.Domain = AnonymousIdentificationModule.s_Domain;
					}
					httpCookie.Expires = new DateTime(1999, 10, 12);
					if (context.Request.Browser["supportsEmptyStringInCookieValue"] == "false")
					{
						httpCookie.Value = "NoCookie";
					}
					context.Response.Cookies.Add(httpCookie);
				}
				return;
			}
			if (!flag2)
			{
				HttpCookie httpCookie = context.Request.Cookies[AnonymousIdentificationModule.s_CookieName];
				if (httpCookie != null)
				{
					text = httpCookie.Value;
					httpCookie.Path = AnonymousIdentificationModule.s_CookiePath;
					if (AnonymousIdentificationModule.s_Domain != null)
					{
						httpCookie.Domain = AnonymousIdentificationModule.s_Domain;
					}
				}
			}
			else
			{
				text = context.CookielessHelper.GetCookieValue('A');
			}
			AnonymousIdData decodedValue = AnonymousIdentificationModule.GetDecodedValue(text);
			if (decodedValue != null && decodedValue.AnonymousId != null)
			{
				context.Request.AnonymousID = decodedValue.AnonymousId;
			}
			if (isAuthenticated)
			{
				return;
			}
			if (context.Request.AnonymousID == null)
			{
				if (this._CreateNewIdEventHandler != null)
				{
					AnonymousIdentificationEventArgs e = new AnonymousIdentificationEventArgs(context);
					this._CreateNewIdEventHandler(this, e);
					context.Request.AnonymousID = e.AnonymousID;
				}
				if (string.IsNullOrEmpty(context.Request.AnonymousID))
				{
					context.Request.AnonymousID = Guid.NewGuid().ToString("D", CultureInfo.InvariantCulture);
				}
				else if (context.Request.AnonymousID.Length > 128)
				{
					throw new HttpException(SR.GetString("Anonymous_id_too_long"));
				}
				if (AnonymousIdentificationModule.s_RequireSSL && !context.Request.IsSecureConnection && !flag2)
				{
					return;
				}
				flag = true;
			}
			DateTime utcNow = DateTime.UtcNow;
			if (!flag && AnonymousIdentificationModule.s_SlidingExpiration)
			{
				if (decodedValue == null || decodedValue.ExpireDate < utcNow)
				{
					flag = true;
				}
				else
				{
					double totalSeconds = (decodedValue.ExpireDate - utcNow).TotalSeconds;
					if (totalSeconds < (double)(AnonymousIdentificationModule.s_CookieTimeout * 60 / 2))
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				DateTime dateTime = utcNow.AddMinutes((double)AnonymousIdentificationModule.s_CookieTimeout);
				text = AnonymousIdentificationModule.GetEncodedValue(new AnonymousIdData(context.Request.AnonymousID, dateTime));
				if (text.Length > 512)
				{
					throw new HttpException(SR.GetString("Anonymous_id_too_long_2"));
				}
				if (!flag2)
				{
					HttpCookie httpCookie = new HttpCookie(AnonymousIdentificationModule.s_CookieName, text);
					httpCookie.HttpOnly = true;
					httpCookie.Expires = dateTime;
					httpCookie.Path = AnonymousIdentificationModule.s_CookiePath;
					httpCookie.Secure = AnonymousIdentificationModule.s_RequireSSL;
					if (AnonymousIdentificationModule.s_Domain != null)
					{
						httpCookie.Domain = AnonymousIdentificationModule.s_Domain;
					}
					context.Response.Cookies.Add(httpCookie);
					return;
				}
				context.CookielessHelper.SetCookieValue('A', text);
				context.Response.Redirect(context.Request.RawUrl);
			}
		}

		/// <summary>Gets a value indicating whether anonymous identification is enabled for the ASP.NET application.</summary>
		/// <returns>
		///     <see langword="true" /> if anonymous identification is enabled for the ASP.NET application; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700162D RID: 5677
		// (get) Token: 0x06004B4D RID: 19277 RVA: 0x000FF554 File Offset: 0x000FD754
		public static bool Enabled
		{
			get
			{
				if (!AnonymousIdentificationModule.s_Initialized)
				{
					AnonymousIdentificationModule.Initialize();
				}
				return AnonymousIdentificationModule.s_Enabled;
			}
		}

		// Token: 0x06004B4E RID: 19278 RVA: 0x000FF568 File Offset: 0x000FD768
		private static void Initialize()
		{
			if (AnonymousIdentificationModule.s_Initialized)
			{
				return;
			}
			object obj = AnonymousIdentificationModule.s_InitLock;
			lock (obj)
			{
				if (!AnonymousIdentificationModule.s_Initialized)
				{
					AnonymousIdentificationSection anonymousIdentification = RuntimeConfig.GetAppConfig().AnonymousIdentification;
					AnonymousIdentificationModule.s_Enabled = anonymousIdentification.Enabled;
					AnonymousIdentificationModule.s_CookieName = anonymousIdentification.CookieName;
					AnonymousIdentificationModule.s_CookiePath = anonymousIdentification.CookiePath;
					AnonymousIdentificationModule.s_CookieTimeout = (int)anonymousIdentification.CookieTimeout.TotalMinutes;
					AnonymousIdentificationModule.s_RequireSSL = anonymousIdentification.CookieRequireSSL;
					AnonymousIdentificationModule.s_SlidingExpiration = anonymousIdentification.CookieSlidingExpiration;
					AnonymousIdentificationModule.s_Protection = anonymousIdentification.CookieProtection;
					AnonymousIdentificationModule.s_CookieMode = anonymousIdentification.Cookieless;
					AnonymousIdentificationModule.s_Domain = anonymousIdentification.Domain;
					AnonymousIdentificationModule.s_Modifier = Encoding.UTF8.GetBytes("AnonymousIdentification");
					if (AnonymousIdentificationModule.s_CookieTimeout < 1)
					{
						AnonymousIdentificationModule.s_CookieTimeout = 1;
					}
					if (AnonymousIdentificationModule.s_CookieTimeout > 1051200)
					{
						AnonymousIdentificationModule.s_CookieTimeout = 1051200;
					}
					AnonymousIdentificationModule.s_Initialized = true;
				}
			}
		}

		// Token: 0x06004B4F RID: 19279 RVA: 0x000FF66C File Offset: 0x000FD86C
		private static string GetEncodedValue(AnonymousIdData data)
		{
			if (data == null)
			{
				return null;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(data.AnonymousId);
			byte[] bytes2 = BitConverter.GetBytes(bytes.Length);
			byte[] bytes3 = BitConverter.GetBytes(data.ExpireDate.ToFileTimeUtc());
			byte[] array = new byte[12 + bytes.Length];
			Buffer.BlockCopy(bytes3, 0, array, 0, 8);
			Buffer.BlockCopy(bytes2, 0, array, 8, 4);
			Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
			return CookieProtectionHelper.Encode(AnonymousIdentificationModule.s_Protection, array, Purpose.AnonymousIdentificationModule_Ticket);
		}

		// Token: 0x06004B50 RID: 19280 RVA: 0x000FF6E8 File Offset: 0x000FD8E8
		private static AnonymousIdData GetDecodedValue(string data)
		{
			if (data == null || data.Length < 1 || data.Length > 512)
			{
				return null;
			}
			try
			{
				byte[] array = CookieProtectionHelper.Decode(AnonymousIdentificationModule.s_Protection, data, Purpose.AnonymousIdentificationModule_Ticket);
				if (array == null || array.Length < 13)
				{
					return null;
				}
				DateTime dateTime = DateTime.FromFileTimeUtc(BitConverter.ToInt64(array, 0));
				if (dateTime < DateTime.UtcNow)
				{
					return null;
				}
				int num = BitConverter.ToInt32(array, 8);
				if (num < 0 || num > array.Length - 12)
				{
					return null;
				}
				string @string = Encoding.UTF8.GetString(array, 12, num);
				if (@string.Length > 128)
				{
					return null;
				}
				return new AnonymousIdData(@string, dateTime);
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x04002890 RID: 10384
		private const int MAX_ENCODED_COOKIE_STRING = 512;

		// Token: 0x04002891 RID: 10385
		private const int MAX_ID_LENGTH = 128;

		// Token: 0x04002892 RID: 10386
		private AnonymousIdentificationEventHandler _CreateNewIdEventHandler;

		// Token: 0x04002893 RID: 10387
		private static bool s_Initialized = false;

		// Token: 0x04002894 RID: 10388
		private static bool s_Enabled = false;

		// Token: 0x04002895 RID: 10389
		private static string s_CookieName = ".ASPXANONYMOUS";

		// Token: 0x04002896 RID: 10390
		private static string s_CookiePath = "/";

		// Token: 0x04002897 RID: 10391
		private static int s_CookieTimeout = 100000;

		// Token: 0x04002898 RID: 10392
		private static bool s_RequireSSL = false;

		// Token: 0x04002899 RID: 10393
		private static string s_Domain = null;

		// Token: 0x0400289A RID: 10394
		private static bool s_SlidingExpiration = true;

		// Token: 0x0400289B RID: 10395
		private static byte[] s_Modifier = null;

		// Token: 0x0400289C RID: 10396
		private static object s_InitLock = new object();

		// Token: 0x0400289D RID: 10397
		private static HttpCookieMode s_CookieMode = HttpCookieMode.UseDeviceProfile;

		// Token: 0x0400289E RID: 10398
		private static CookieProtection s_Protection = CookieProtection.None;
	}
}
