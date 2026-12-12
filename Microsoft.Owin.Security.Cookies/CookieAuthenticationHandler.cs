using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Owin.Logging;
using Microsoft.Owin.Security.Infrastructure;

namespace Microsoft.Owin.Security.Cookies
{
	// Token: 0x02000004 RID: 4
	internal class CookieAuthenticationHandler : AuthenticationHandler<CookieAuthenticationOptions>
	{
		// Token: 0x06000002 RID: 2 RVA: 0x000020F0 File Offset: 0x000002F0
		public CookieAuthenticationHandler(ILogger logger)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			this._logger = logger;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000026DC File Offset: 0x000008DC
		protected override async Task<AuthenticationTicket> AuthenticateCoreAsync()
		{
			AuthenticationTicket ticket = null;
			AuthenticationTicket authenticationTicket;
			try
			{
				string cookie = base.Options.CookieManager.GetRequestCookie(base.Context, base.Options.CookieName);
				if (string.IsNullOrWhiteSpace(cookie))
				{
					authenticationTicket = null;
				}
				else
				{
					ticket = base.Options.TicketDataFormat.Unprotect(cookie);
					if (ticket == null)
					{
						this._logger.WriteWarning("Unprotect ticket failed", new string[0]);
						authenticationTicket = null;
					}
					else
					{
						if (base.Options.SessionStore != null)
						{
							Claim claim = ticket.Identity.Claims.FirstOrDefault<Claim>((Claim c) => c.Type.Equals("Microsoft.Owin.Security.Cookies-SessionId"));
							if (claim == null)
							{
								this._logger.WriteWarning("SessoinId missing", new string[0]);
								return null;
							}
							this._sessionKey = claim.Value;
							ticket = await base.Options.SessionStore.RetrieveAsync(this._sessionKey);
							if (ticket == null)
							{
								this._logger.WriteWarning("Identity missing in session store", new string[0]);
								return null;
							}
						}
						DateTimeOffset currentUtc = base.Options.SystemClock.UtcNow;
						DateTimeOffset? issuedUtc = ticket.Properties.IssuedUtc;
						DateTimeOffset? expiresUtc = ticket.Properties.ExpiresUtc;
						if (expiresUtc != null && expiresUtc.Value < currentUtc)
						{
							if (base.Options.SessionStore != null)
							{
								await base.Options.SessionStore.RemoveAsync(this._sessionKey);
							}
							authenticationTicket = null;
						}
						else
						{
							bool? allowRefresh = ticket.Properties.AllowRefresh;
							if (issuedUtc != null && expiresUtc != null && base.Options.SlidingExpiration && (allowRefresh == null || allowRefresh.Value))
							{
								TimeSpan timeSpan = currentUtc.Subtract(issuedUtc.Value);
								TimeSpan timeSpan2 = expiresUtc.Value.Subtract(currentUtc);
								if (timeSpan2 < timeSpan)
								{
									this._shouldRenew = true;
									this._renewIssuedUtc = currentUtc;
									TimeSpan timeSpan3 = expiresUtc.Value.Subtract(issuedUtc.Value);
									this._renewExpiresUtc = currentUtc.Add(timeSpan3);
								}
							}
							CookieValidateIdentityContext context = new CookieValidateIdentityContext(base.Context, ticket, base.Options);
							await base.Options.Provider.ValidateIdentity(context);
							authenticationTicket = new AuthenticationTicket(context.Identity, context.Properties);
						}
					}
				}
			}
			catch (Exception ex)
			{
				CookieExceptionContext cookieExceptionContext = new CookieExceptionContext(base.Context, base.Options, CookieExceptionContext.ExceptionLocation.AuthenticateAsync, ex, ticket);
				base.Options.Provider.Exception(cookieExceptionContext);
				if (cookieExceptionContext.Rethrow)
				{
					throw;
				}
				authenticationTicket = cookieExceptionContext.Ticket;
			}
			return authenticationTicket;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000032EC File Offset: 0x000014EC
		protected override async Task ApplyResponseGrantAsync()
		{
			AuthenticationResponseGrant signin = base.Helper.LookupSignIn(base.Options.AuthenticationType);
			bool shouldSignin = signin != null;
			AuthenticationResponseRevoke signout = base.Helper.LookupSignOut(base.Options.AuthenticationType, base.Options.AuthenticationMode);
			bool shouldSignout = signout != null;
			if (shouldSignin || shouldSignout || this._shouldRenew)
			{
				AuthenticationTicket model = await base.AuthenticateAsync();
				try
				{
					CookieOptions cookieOptions = new CookieOptions
					{
						Domain = base.Options.CookieDomain,
						HttpOnly = base.Options.CookieHttpOnly,
						Path = (base.Options.CookiePath ?? "/")
					};
					if (base.Options.CookieSecure == CookieSecureOption.SameAsRequest)
					{
						cookieOptions.Secure = base.Request.IsSecure;
					}
					else
					{
						cookieOptions.Secure = base.Options.CookieSecure == CookieSecureOption.Always;
					}
					if (shouldSignin)
					{
						CookieResponseSignInContext signInContext = new CookieResponseSignInContext(base.Context, base.Options, base.Options.AuthenticationType, signin.Identity, signin.Properties, cookieOptions);
						DateTimeOffset issuedUtc;
						if (signInContext.Properties.IssuedUtc != null)
						{
							issuedUtc = signInContext.Properties.IssuedUtc.Value;
						}
						else
						{
							issuedUtc = base.Options.SystemClock.UtcNow;
							signInContext.Properties.IssuedUtc = new DateTimeOffset?(issuedUtc);
						}
						if (signInContext.Properties.ExpiresUtc == null)
						{
							signInContext.Properties.ExpiresUtc = new DateTimeOffset?(issuedUtc.Add(base.Options.ExpireTimeSpan));
						}
						base.Options.Provider.ResponseSignIn(signInContext);
						if (signInContext.Properties.IsPersistent)
						{
							DateTimeOffset dateTimeOffset = signInContext.Properties.ExpiresUtc ?? issuedUtc.Add(base.Options.ExpireTimeSpan);
							signInContext.CookieOptions.Expires = new DateTime?(dateTimeOffset.UtcDateTime);
						}
						model = new AuthenticationTicket(signInContext.Identity, signInContext.Properties);
						if (base.Options.SessionStore != null)
						{
							if (this._sessionKey != null)
							{
								await base.Options.SessionStore.RemoveAsync(this._sessionKey);
							}
							this._sessionKey = await base.Options.SessionStore.StoreAsync(model);
							ClaimsIdentity identity = new ClaimsIdentity(new Claim[]
							{
								new Claim("Microsoft.Owin.Security.Cookies-SessionId", this._sessionKey)
							}, base.Options.AuthenticationType);
							model = new AuthenticationTicket(identity, null);
						}
						string cookieValue = base.Options.TicketDataFormat.Protect(model);
						base.Options.CookieManager.AppendResponseCookie(base.Context, base.Options.CookieName, cookieValue, signInContext.CookieOptions);
						CookieResponseSignedInContext signedInContext = new CookieResponseSignedInContext(base.Context, base.Options, base.Options.AuthenticationType, signInContext.Identity, signInContext.Properties);
						base.Options.Provider.ResponseSignedIn(signedInContext);
					}
					else if (shouldSignout)
					{
						if (base.Options.SessionStore != null && this._sessionKey != null)
						{
							await base.Options.SessionStore.RemoveAsync(this._sessionKey);
						}
						CookieResponseSignOutContext context = new CookieResponseSignOutContext(base.Context, base.Options, cookieOptions);
						base.Options.Provider.ResponseSignOut(context);
						base.Options.CookieManager.DeleteCookie(base.Context, base.Options.CookieName, context.CookieOptions);
					}
					else if (this._shouldRenew)
					{
						AuthenticationProperties properties = model.Properties;
						properties.IssuedUtc = new DateTimeOffset?(this._renewIssuedUtc);
						properties.ExpiresUtc = new DateTimeOffset?(this._renewExpiresUtc);
						if (base.Options.SessionStore != null && this._sessionKey != null)
						{
							await base.Options.SessionStore.RenewAsync(this._sessionKey, model);
							ClaimsIdentity identity2 = new ClaimsIdentity(new Claim[]
							{
								new Claim("Microsoft.Owin.Security.Cookies-SessionId", this._sessionKey)
							}, base.Options.AuthenticationType);
							model = new AuthenticationTicket(identity2, null);
						}
						string cookieValue2 = base.Options.TicketDataFormat.Protect(model);
						if (properties.IsPersistent)
						{
							cookieOptions.Expires = new DateTime?(this._renewExpiresUtc.UtcDateTime);
						}
						base.Options.CookieManager.AppendResponseCookie(base.Context, base.Options.CookieName, cookieValue2, cookieOptions);
					}
					base.Response.Headers.Set("Cache-Control", "no-cache");
					base.Response.Headers.Set("Pragma", "no-cache");
					base.Response.Headers.Set("Expires", "-1");
					bool shouldLoginRedirect = shouldSignin && base.Options.LoginPath.HasValue && base.Request.Path == base.Options.LoginPath;
					bool shouldLogoutRedirect = shouldSignout && base.Options.LogoutPath.HasValue && base.Request.Path == base.Options.LogoutPath;
					if ((shouldLoginRedirect || shouldLogoutRedirect) && base.Response.StatusCode == 200)
					{
						IReadableStringCollection query = base.Request.Query;
						string text = query.Get(base.Options.ReturnUrlParameter);
						if (!string.IsNullOrWhiteSpace(text) && CookieAuthenticationHandler.IsHostRelative(text))
						{
							CookieApplyRedirectContext cookieApplyRedirectContext = new CookieApplyRedirectContext(base.Context, base.Options, text);
							base.Options.Provider.ApplyRedirect(cookieApplyRedirectContext);
						}
					}
				}
				catch (Exception ex)
				{
					CookieExceptionContext cookieExceptionContext = new CookieExceptionContext(base.Context, base.Options, CookieExceptionContext.ExceptionLocation.ApplyResponseGrant, ex, model);
					base.Options.Provider.Exception(cookieExceptionContext);
					if (cookieExceptionContext.Rethrow)
					{
						throw;
					}
				}
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00003334 File Offset: 0x00001534
		private static bool IsHostRelative(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return false;
			}
			if (path.Length == 1)
			{
				return path[0] == '/';
			}
			return path[0] == '/' && path[1] != '/' && path[1] != '\\';
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00003388 File Offset: 0x00001588
		protected override Task ApplyResponseChallengeAsync()
		{
			if (base.Response.StatusCode != 401 || !base.Options.LoginPath.HasValue)
			{
				return Task.FromResult<int>(0);
			}
			AuthenticationResponseChallenge authenticationResponseChallenge = base.Helper.LookupChallenge(base.Options.AuthenticationType, base.Options.AuthenticationMode);
			try
			{
				if (authenticationResponseChallenge != null)
				{
					string text = authenticationResponseChallenge.Properties.RedirectUri;
					if (string.IsNullOrWhiteSpace(text))
					{
						string text2 = base.Request.PathBase + base.Request.Path + base.Request.QueryString;
						text = string.Concat(new object[]
						{
							base.Request.Scheme,
							Uri.SchemeDelimiter,
							base.Request.Host,
							base.Request.PathBase,
							base.Options.LoginPath,
							new QueryString(base.Options.ReturnUrlParameter, text2)
						});
					}
					CookieApplyRedirectContext cookieApplyRedirectContext = new CookieApplyRedirectContext(base.Context, base.Options, text);
					base.Options.Provider.ApplyRedirect(cookieApplyRedirectContext);
				}
			}
			catch (Exception ex)
			{
				CookieExceptionContext cookieExceptionContext = new CookieExceptionContext(base.Context, base.Options, CookieExceptionContext.ExceptionLocation.ApplyResponseChallenge, ex, null);
				base.Options.Provider.Exception(cookieExceptionContext);
				if (cookieExceptionContext.Rethrow)
				{
					throw;
				}
			}
			return Task.FromResult<object>(null);
		}

		// Token: 0x0400000A RID: 10
		private const string HeaderNameCacheControl = "Cache-Control";

		// Token: 0x0400000B RID: 11
		private const string HeaderNamePragma = "Pragma";

		// Token: 0x0400000C RID: 12
		private const string HeaderNameExpires = "Expires";

		// Token: 0x0400000D RID: 13
		private const string HeaderValueNoCache = "no-cache";

		// Token: 0x0400000E RID: 14
		private const string HeaderValueMinusOne = "-1";

		// Token: 0x0400000F RID: 15
		private const string SessionIdClaim = "Microsoft.Owin.Security.Cookies-SessionId";

		// Token: 0x04000010 RID: 16
		private readonly ILogger _logger;

		// Token: 0x04000011 RID: 17
		private bool _shouldRenew;

		// Token: 0x04000012 RID: 18
		private DateTimeOffset _renewIssuedUtc;

		// Token: 0x04000013 RID: 19
		private DateTimeOffset _renewExpiresUtc;

		// Token: 0x04000014 RID: 20
		private string _sessionKey;
	}
}
