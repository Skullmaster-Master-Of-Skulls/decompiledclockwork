using System;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web.Configuration;
using System.Web.Handlers;
using System.Web.Management;

namespace System.Web.Security
{
	/// <summary>Sets the identity of the user for an ASP.NET application when forms authentication is enabled. This class cannot be inherited.</summary>
	// Token: 0x020005DF RID: 1503
	public sealed class FormsAuthenticationModule : IHttpModule
	{
		// Token: 0x1700165A RID: 5722
		// (get) Token: 0x06004BF3 RID: 19443 RVA: 0x0010300C File Offset: 0x0010120C
		internal static bool FormsAuthRequired
		{
			get
			{
				return FormsAuthenticationModule._fAuthRequired;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Security.FormsAuthenticationModule" /> class. </summary>
		// Token: 0x06004BF4 RID: 19444 RVA: 0x000030B5 File Offset: 0x000012B5
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public FormsAuthenticationModule()
		{
		}

		/// <summary>Occurs when the application authenticates the current request.</summary>
		// Token: 0x14000128 RID: 296
		// (add) Token: 0x06004BF5 RID: 19445 RVA: 0x00103013 File Offset: 0x00101213
		// (remove) Token: 0x06004BF6 RID: 19446 RVA: 0x0010302C File Offset: 0x0010122C
		public event FormsAuthenticationEventHandler Authenticate
		{
			add
			{
				this._eventHandler = (FormsAuthenticationEventHandler)Delegate.Combine(this._eventHandler, value);
			}
			remove
			{
				this._eventHandler = (FormsAuthenticationEventHandler)Delegate.Remove(this._eventHandler, value);
			}
		}

		/// <summary>Releases all resources, other than memory, used by the <see cref="T:System.Web.Security.FormsAuthenticationModule" />.</summary>
		// Token: 0x06004BF7 RID: 19447 RVA: 0x00006164 File Offset: 0x00004364
		public void Dispose()
		{
		}

		/// <summary>Initializes the <see cref="T:System.Web.Security.FormsAuthenticationModule" /> object.</summary>
		/// <param name="app">The current <see cref="T:System.Web.HttpApplication" /> instance. </param>
		// Token: 0x06004BF8 RID: 19448 RVA: 0x00103048 File Offset: 0x00101248
		public void Init(HttpApplication app)
		{
			if (!FormsAuthenticationModule._fAuthChecked)
			{
				FormsAuthenticationModule._fAuthRequired = AuthenticationConfig.Mode == AuthenticationMode.Forms;
				FormsAuthenticationModule._fAuthChecked = true;
			}
			if (FormsAuthenticationModule._fAuthRequired)
			{
				FormsAuthentication.Initialize();
				app.AuthenticateRequest += this.OnEnter;
				app.EndRequest += this.OnLeave;
			}
		}

		// Token: 0x06004BF9 RID: 19449 RVA: 0x001030A0 File Offset: 0x001012A0
		private void OnAuthenticate(FormsAuthenticationEventArgs e)
		{
			HttpCookie httpCookie = null;
			if (this._eventHandler != null)
			{
				this._eventHandler(this, e);
			}
			if (e.Context.User != null)
			{
				return;
			}
			if (e.User != null)
			{
				e.Context.SetPrincipalNoDemand(e.User);
				return;
			}
			bool flag = false;
			FormsAuthenticationTicket formsAuthenticationTicket = FormsAuthenticationModule.ExtractTicketFromCookie(e.Context, FormsAuthentication.FormsCookieName, out flag);
			if (formsAuthenticationTicket == null || formsAuthenticationTicket.Expired)
			{
				return;
			}
			FormsAuthenticationTicket formsAuthenticationTicket2 = formsAuthenticationTicket;
			if (FormsAuthentication.SlidingExpiration)
			{
				formsAuthenticationTicket2 = FormsAuthentication.RenewTicketIfOld(formsAuthenticationTicket);
			}
			e.Context.SetPrincipalNoDemand(new GenericPrincipal(new FormsIdentity(formsAuthenticationTicket2), new string[0]));
			if (!flag && !formsAuthenticationTicket2.CookiePath.Equals("/"))
			{
				httpCookie = e.Context.Request.Cookies[FormsAuthentication.FormsCookieName];
				if (httpCookie != null)
				{
					httpCookie.Path = formsAuthenticationTicket2.CookiePath;
				}
			}
			if (formsAuthenticationTicket2 != formsAuthenticationTicket)
			{
				if (flag && formsAuthenticationTicket2.CookiePath != "/" && formsAuthenticationTicket2.CookiePath.Length > 1)
				{
					FormsAuthenticationTicket formsAuthenticationTicket3 = FormsAuthenticationTicket.FromUtc(formsAuthenticationTicket2.Version, formsAuthenticationTicket2.Name, formsAuthenticationTicket2.IssueDateUtc, formsAuthenticationTicket2.ExpirationUtc, formsAuthenticationTicket2.IsPersistent, formsAuthenticationTicket2.UserData, "/");
					formsAuthenticationTicket2 = formsAuthenticationTicket3;
				}
				string text = FormsAuthentication.Encrypt(formsAuthenticationTicket2, !flag);
				if (flag)
				{
					e.Context.CookielessHelper.SetCookieValue('F', text);
					e.Context.Response.Redirect(e.Context.Request.RawUrl);
					return;
				}
				if (httpCookie != null)
				{
					httpCookie = e.Context.Request.Cookies[FormsAuthentication.FormsCookieName];
				}
				if (httpCookie == null)
				{
					httpCookie = new HttpCookie(FormsAuthentication.FormsCookieName, text);
					httpCookie.Path = formsAuthenticationTicket2.CookiePath;
				}
				if (formsAuthenticationTicket2.IsPersistent)
				{
					httpCookie.Expires = formsAuthenticationTicket2.Expiration;
				}
				httpCookie.Value = text;
				httpCookie.Secure = FormsAuthentication.RequireSSL;
				httpCookie.HttpOnly = true;
				if (FormsAuthentication.CookieDomain != null)
				{
					httpCookie.Domain = FormsAuthentication.CookieDomain;
				}
				httpCookie.SameSite = FormsAuthentication.CookieSameSite;
				e.Context.Response.Cookies.Remove(httpCookie.Name);
				e.Context.Response.Cookies.Add(httpCookie);
			}
		}

		// Token: 0x06004BFA RID: 19450 RVA: 0x001032D0 File Offset: 0x001014D0
		private void OnEnter(object source, EventArgs eventArgs)
		{
			this._fOnEnterCalled = true;
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			this.OnAuthenticate(new FormsAuthenticationEventArgs(context));
			CookielessHelperClass cookielessHelper = context.CookielessHelper;
			if (AuthenticationConfig.AccessingLoginPage(context, FormsAuthentication.LoginUrl))
			{
				context.SetSkipAuthorizationNoDemand(true, false);
				cookielessHelper.RedirectWithDetectionIfRequired(null, FormsAuthentication.CookieMode);
			}
			if (!context.SkipAuthorization)
			{
				context.SetSkipAuthorizationNoDemand(AssemblyResourceLoader.IsValidWebResourceRequest(context), false);
			}
		}

		// Token: 0x06004BFB RID: 19451 RVA: 0x0010333C File Offset: 0x0010153C
		private void OnLeave(object source, EventArgs eventArgs)
		{
			if (!this._fOnEnterCalled)
			{
				return;
			}
			this._fOnEnterCalled = false;
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			if (context.Response.StatusCode != 401)
			{
				return;
			}
			if (context.Response.SuppressFormsAuthenticationRedirect)
			{
				return;
			}
			string rawUrl = context.Request.RawUrl;
			if (rawUrl.IndexOf("?" + FormsAuthentication.ReturnUrlVar + "=", StringComparison.Ordinal) != -1 || rawUrl.IndexOf("&" + FormsAuthentication.ReturnUrlVar + "=", StringComparison.Ordinal) != -1)
			{
				return;
			}
			string text = null;
			if (!string.IsNullOrEmpty(FormsAuthentication.LoginUrl))
			{
				text = AuthenticationConfig.GetCompleteLoginUrl(context, FormsAuthentication.LoginUrl);
			}
			if (text == null || text.Length <= 0)
			{
				throw new HttpException(SR.GetString("Auth_Invalid_Login_Url"));
			}
			CookielessHelperClass cookielessHelper = context.CookielessHelper;
			string text2;
			if (text.IndexOf('?') >= 0)
			{
				text = FormsAuthentication.RemoveQueryStringVariableFromUrl(text, FormsAuthentication.ReturnUrlVar);
				text2 = string.Concat(new string[]
				{
					text,
					"&",
					FormsAuthentication.ReturnUrlVar,
					"=",
					HttpUtility.UrlEncode(rawUrl, context.Request.ContentEncoding)
				});
			}
			else
			{
				text2 = string.Concat(new string[]
				{
					text,
					"?",
					FormsAuthentication.ReturnUrlVar,
					"=",
					HttpUtility.UrlEncode(rawUrl, context.Request.ContentEncoding)
				});
			}
			int num = rawUrl.IndexOf('?');
			if (num >= 0 && num < rawUrl.Length - 1)
			{
				text2 = text2 + "&" + rawUrl.Substring(num + 1);
			}
			cookielessHelper.SetCookieValue('F', null);
			cookielessHelper.RedirectWithDetectionIfRequired(text2, FormsAuthentication.CookieMode);
			context.Response.Redirect(text2, false);
		}

		// Token: 0x06004BFC RID: 19452 RVA: 0x00103500 File Offset: 0x00101700
		private static FormsAuthenticationTicket ExtractTicketFromCookie(HttpContext context, string name, out bool cookielessTicket)
		{
			FormsAuthenticationTicket formsAuthenticationTicket = null;
			string text = null;
			bool flag = false;
			bool flag2 = false;
			FormsAuthenticationTicket formsAuthenticationTicket2;
			try
			{
				try
				{
					cookielessTicket = CookielessHelperClass.UseCookieless(context, false, FormsAuthentication.CookieMode);
					if (cookielessTicket)
					{
						text = context.CookielessHelper.GetCookieValue('F');
					}
					else
					{
						HttpCookie httpCookie = context.Request.Cookies[name];
						if (httpCookie != null)
						{
							text = httpCookie.Value;
						}
					}
					if (text != null && text.Length > 1)
					{
						try
						{
							formsAuthenticationTicket = FormsAuthentication.Decrypt(text);
						}
						catch
						{
							if (cookielessTicket)
							{
								context.CookielessHelper.SetCookieValue('F', null);
							}
							else
							{
								context.Request.Cookies.Remove(name);
							}
							flag2 = true;
						}
						if (formsAuthenticationTicket == null)
						{
							flag2 = true;
						}
						if (formsAuthenticationTicket != null && !formsAuthenticationTicket.Expired && (cookielessTicket || !FormsAuthentication.RequireSSL || context.Request.IsSecureConnection))
						{
							return formsAuthenticationTicket;
						}
						if (formsAuthenticationTicket != null && formsAuthenticationTicket.Expired)
						{
							flag = true;
						}
						formsAuthenticationTicket = null;
						if (cookielessTicket)
						{
							context.CookielessHelper.SetCookieValue('F', null);
						}
						else
						{
							context.Request.Cookies.Remove(name);
						}
					}
					if (FormsAuthentication.EnableCrossAppRedirects)
					{
						text = context.Request.QueryString[name];
						if (text != null && text.Length > 1)
						{
							if (!cookielessTicket && FormsAuthentication.CookieMode == HttpCookieMode.AutoDetect)
							{
								cookielessTicket = CookielessHelperClass.UseCookieless(context, true, FormsAuthentication.CookieMode);
							}
							try
							{
								formsAuthenticationTicket = FormsAuthentication.Decrypt(text);
							}
							catch
							{
								flag2 = true;
							}
							if (formsAuthenticationTicket == null)
							{
								flag2 = true;
							}
						}
						if (formsAuthenticationTicket == null || formsAuthenticationTicket.Expired)
						{
							text = context.Request.Form[name];
							if (text != null && text.Length > 1)
							{
								if (!cookielessTicket && FormsAuthentication.CookieMode == HttpCookieMode.AutoDetect)
								{
									cookielessTicket = CookielessHelperClass.UseCookieless(context, true, FormsAuthentication.CookieMode);
								}
								try
								{
									formsAuthenticationTicket = FormsAuthentication.Decrypt(text);
								}
								catch
								{
									flag2 = true;
								}
								if (formsAuthenticationTicket == null)
								{
									flag2 = true;
								}
							}
						}
					}
					if (formsAuthenticationTicket == null || formsAuthenticationTicket.Expired)
					{
						if (formsAuthenticationTicket != null && formsAuthenticationTicket.Expired)
						{
							flag = true;
						}
						formsAuthenticationTicket2 = null;
					}
					else
					{
						if (FormsAuthentication.RequireSSL && !context.Request.IsSecureConnection)
						{
							throw new HttpException(SR.GetString("Connection_not_secure_creating_secure_cookie"));
						}
						if (cookielessTicket)
						{
							if (formsAuthenticationTicket.CookiePath != "/")
							{
								FormsAuthenticationTicket formsAuthenticationTicket3 = FormsAuthenticationTicket.FromUtc(formsAuthenticationTicket.Version, formsAuthenticationTicket.Name, formsAuthenticationTicket.IssueDateUtc, formsAuthenticationTicket.ExpirationUtc, formsAuthenticationTicket.IsPersistent, formsAuthenticationTicket.UserData, "/");
								formsAuthenticationTicket = formsAuthenticationTicket3;
								text = FormsAuthentication.Encrypt(formsAuthenticationTicket);
							}
							context.CookielessHelper.SetCookieValue('F', text);
							string text2 = FormsAuthentication.RemoveQueryStringVariableFromUrl(context.Request.RawUrl, name);
							context.Response.Redirect(text2);
						}
						else
						{
							HttpCookie httpCookie2 = new HttpCookie(name, text);
							httpCookie2.HttpOnly = true;
							httpCookie2.Path = formsAuthenticationTicket.CookiePath;
							if (formsAuthenticationTicket.IsPersistent)
							{
								httpCookie2.Expires = formsAuthenticationTicket.Expiration;
							}
							httpCookie2.Secure = FormsAuthentication.RequireSSL;
							if (FormsAuthentication.CookieDomain != null)
							{
								httpCookie2.Domain = FormsAuthentication.CookieDomain;
							}
							httpCookie2.SameSite = FormsAuthentication.CookieSameSite;
							context.Response.Cookies.Remove(httpCookie2.Name);
							context.Response.Cookies.Add(httpCookie2);
						}
						formsAuthenticationTicket2 = formsAuthenticationTicket;
					}
				}
				finally
				{
					if (flag2)
					{
						WebBaseEvent.RaiseSystemEvent(null, 4005, 50201);
					}
					else if (flag)
					{
						WebBaseEvent.RaiseSystemEvent(null, 4005, 50202);
					}
				}
			}
			catch
			{
				throw;
			}
			return formsAuthenticationTicket2;
		}

		// Token: 0x06004BFD RID: 19453 RVA: 0x00006164 File Offset: 0x00004364
		private static void Trace(string str)
		{
		}

		// Token: 0x040028DF RID: 10463
		private static bool _fAuthChecked;

		// Token: 0x040028E0 RID: 10464
		private static bool _fAuthRequired;

		// Token: 0x040028E1 RID: 10465
		private bool _fOnEnterCalled;

		// Token: 0x040028E2 RID: 10466
		private FormsAuthenticationEventHandler _eventHandler;
	}
}
