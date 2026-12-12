using System;
using System.Security.Permissions;
using System.Web.Configuration;
using System.Web.Handlers;

namespace System.Web.Security
{
	/// <summary>Provides a wrapper around Passport Authentication services. This class cannot be inherited. This class is deprecated.</summary>
	// Token: 0x020005EB RID: 1515
	[Obsolete("This type is obsolete. The Passport authentication product is no longer supported and has been superseded by Live ID.")]
	public sealed class PassportAuthenticationModule : IHttpModule
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.Security.PassportAuthenticationModule" /> class. This class is deprecated.</summary>
		// Token: 0x06004C61 RID: 19553 RVA: 0x000030B5 File Offset: 0x000012B5
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public PassportAuthenticationModule()
		{
		}

		/// <summary>Raised during authentication. This is a Global.asax event that must be named <see langword="PassportAuthentication_OnAuthenticate" />. This class is deprecated</summary>
		// Token: 0x1400012A RID: 298
		// (add) Token: 0x06004C62 RID: 19554 RVA: 0x00104B78 File Offset: 0x00102D78
		// (remove) Token: 0x06004C63 RID: 19555 RVA: 0x00104B91 File Offset: 0x00102D91
		public event PassportAuthenticationEventHandler Authenticate
		{
			add
			{
				this._eventHandler = (PassportAuthenticationEventHandler)Delegate.Combine(this._eventHandler, value);
			}
			remove
			{
				this._eventHandler = (PassportAuthenticationEventHandler)Delegate.Remove(this._eventHandler, value);
			}
		}

		/// <summary>Disposes of the module derived from <see cref="T:System.Web.IHttpModule" /> when called by the <see cref="T:System.Web.HttpRuntime" />. This class is deprecated.</summary>
		// Token: 0x06004C64 RID: 19556 RVA: 0x00006164 File Offset: 0x00004364
		public void Dispose()
		{
		}

		/// <summary>Initializes the module derived from <see cref="T:System.Web.IHttpModule" /> when called by the <see cref="T:System.Web.HttpRuntime" />. This class is deprecated</summary>
		/// <param name="app">The <see cref="T:System.Web.HttpApplication" /> module </param>
		// Token: 0x06004C65 RID: 19557 RVA: 0x00104BAA File Offset: 0x00102DAA
		public void Init(HttpApplication app)
		{
			app.AuthenticateRequest += this.OnEnter;
			app.EndRequest += this.OnLeave;
		}

		// Token: 0x06004C66 RID: 19558 RVA: 0x00104BD0 File Offset: 0x00102DD0
		private void OnAuthenticate(PassportAuthenticationEventArgs e)
		{
			if (this._eventHandler != null)
			{
				this._eventHandler(this, e);
				if (e.Context.User == null && e.User != null)
				{
					InternalSecurityPermissions.ControlPrincipal.Demand();
					e.Context.User = e.User;
				}
			}
			if (e.Context.User == null)
			{
				InternalSecurityPermissions.ControlPrincipal.Demand();
				e.Context.User = new PassportPrincipal(e.Identity, new string[0]);
			}
		}

		// Token: 0x06004C67 RID: 19559 RVA: 0x00104C58 File Offset: 0x00102E58
		private void OnEnter(object source, EventArgs eventArgs)
		{
			if (PassportAuthenticationModule._fAuthChecked && !PassportAuthenticationModule._fAuthRequired)
			{
				return;
			}
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			if (!PassportAuthenticationModule._fAuthChecked)
			{
				AuthenticationSection authentication = RuntimeConfig.GetAppConfig().Authentication;
				PassportAuthenticationModule._fAuthRequired = AuthenticationConfig.Mode == AuthenticationMode.Passport;
				PassportAuthenticationModule._LoginUrl = authentication.Passport.RedirectUrl;
				PassportAuthenticationModule._fAuthChecked = true;
			}
			if (!PassportAuthenticationModule._fAuthRequired)
			{
				return;
			}
			PassportIdentity passportIdentity = new PassportIdentity();
			this.OnAuthenticate(new PassportAuthenticationEventArgs(passportIdentity, context));
			context.SetSkipAuthorizationNoDemand(AuthenticationConfig.AccessingLoginPage(context, PassportAuthenticationModule._LoginUrl), false);
			if (!context.SkipAuthorization)
			{
				context.SkipAuthorization = AssemblyResourceLoader.IsValidWebResourceRequest(context);
			}
		}

		// Token: 0x06004C68 RID: 19560 RVA: 0x00104CF8 File Offset: 0x00102EF8
		private void OnLeave(object source, EventArgs eventArgs)
		{
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			if (!PassportAuthenticationModule._fAuthChecked || !PassportAuthenticationModule._fAuthRequired || context.User == null || context.User.Identity == null || !(context.User.Identity is PassportIdentity))
			{
				return;
			}
			PassportIdentity passportIdentity = (PassportIdentity)context.User.Identity;
			if (context.Response.StatusCode != 401 || passportIdentity.WWWAuthHeaderSet)
			{
				return;
			}
			if (PassportAuthenticationModule._LoginUrl == null || PassportAuthenticationModule._LoginUrl.Length < 1 || string.Compare(PassportAuthenticationModule._LoginUrl, "internal", StringComparison.Ordinal) == 0)
			{
				context.Response.Clear();
				context.Response.StatusCode = 200;
				if (!ErrorFormatter.RequiresAdaptiveErrorReporting(context))
				{
					string text = context.Request.Url.ToString();
					int num = text.IndexOf('?');
					if (num >= 0)
					{
						text = text.Substring(0, num);
					}
					string text2 = passportIdentity.LogoTag2(HttpUtility.UrlEncode(text, context.Request.ContentEncoding));
					string @string = SR.GetString("PassportAuthFailed", new object[] { text2 });
					context.Response.Write(@string);
					return;
				}
				ErrorFormatter errorFormatter = new PassportAuthFailedErrorFormatter();
				context.Response.Write(errorFormatter.GetAdaptiveErrorMessage(context, true));
				return;
			}
			else
			{
				string completeLoginUrl = AuthenticationConfig.GetCompleteLoginUrl(context, PassportAuthenticationModule._LoginUrl);
				if (completeLoginUrl == null || completeLoginUrl.Length <= 0)
				{
					throw new HttpException(SR.GetString("Invalid_Passport_Redirect_URL"));
				}
				string text3 = context.Request.Url.ToString();
				string text4;
				if (completeLoginUrl.IndexOf('?') >= 0)
				{
					text4 = "&";
				}
				else
				{
					text4 = "?";
				}
				string text5 = completeLoginUrl + text4 + "ReturnUrl=" + HttpUtility.UrlEncode(text3, context.Request.ContentEncoding);
				int num2 = text3.IndexOf('?');
				if (num2 >= 0 && num2 < text3.Length - 1)
				{
					text5 = text5 + "&" + text3.Substring(num2 + 1);
				}
				context.Response.Redirect(text5, false);
				return;
			}
		}

		// Token: 0x04002904 RID: 10500
		private PassportAuthenticationEventHandler _eventHandler;

		// Token: 0x04002905 RID: 10501
		private static bool _fAuthChecked;

		// Token: 0x04002906 RID: 10502
		private static bool _fAuthRequired;

		// Token: 0x04002907 RID: 10503
		private static string _LoginUrl;
	}
}
