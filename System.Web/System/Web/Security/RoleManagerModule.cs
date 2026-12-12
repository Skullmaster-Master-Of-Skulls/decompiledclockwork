using System;
using System.Security.Permissions;
using System.Security.Principal;

namespace System.Web.Security
{
	/// <summary>Manages a <see cref="T:System.Web.Security.RolePrincipal" /> instance for the current user. This class cannot be inherited.</summary>
	// Token: 0x020005F2 RID: 1522
	public sealed class RoleManagerModule : IHttpModule
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.Security.RoleManagerModule" /> class.</summary>
		// Token: 0x06004CBB RID: 19643 RVA: 0x000030B5 File Offset: 0x000012B5
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public RoleManagerModule()
		{
		}

		/// <summary>A global application event that is raised when the <see cref="T:System.Web.Security.RoleManagerModule" /> is ready to create a <see cref="T:System.Web.Security.RolePrincipal" /> that represents the current user.</summary>
		// Token: 0x1400012B RID: 299
		// (add) Token: 0x06004CBC RID: 19644 RVA: 0x001061CD File Offset: 0x001043CD
		// (remove) Token: 0x06004CBD RID: 19645 RVA: 0x001061F5 File Offset: 0x001043F5
		public event RoleManagerEventHandler GetRoles
		{
			add
			{
				HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
				this._eventHandler = (RoleManagerEventHandler)Delegate.Combine(this._eventHandler, value);
			}
			remove
			{
				this._eventHandler = (RoleManagerEventHandler)Delegate.Remove(this._eventHandler, value);
			}
		}

		/// <summary>Called by the HTTP runtime to dispose of the role-manager module.</summary>
		// Token: 0x06004CBE RID: 19646 RVA: 0x00006164 File Offset: 0x00004364
		public void Dispose()
		{
		}

		/// <summary>Associates the role manager with the specified application.</summary>
		/// <param name="app">The <see cref="T:System.Web.HttpApplication" /> to associate the <see cref="T:System.Web.Security.RoleManagerModule" /> with.</param>
		// Token: 0x06004CBF RID: 19647 RVA: 0x0010620E File Offset: 0x0010440E
		public void Init(HttpApplication app)
		{
			if (Roles.Enabled)
			{
				app.PostAuthenticateRequest += this.OnEnter;
				app.EndRequest += this.OnLeave;
			}
		}

		// Token: 0x06004CC0 RID: 19648 RVA: 0x0010623C File Offset: 0x0010443C
		private void OnEnter(object source, EventArgs eventArgs)
		{
			if (!Roles.Enabled)
			{
				if (HttpRuntime.UseIntegratedPipeline)
				{
					((HttpApplication)source).Context.DisableNotifications(RequestNotification.EndRequest, (RequestNotification)0);
				}
				return;
			}
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			if (this._eventHandler != null)
			{
				RoleManagerEventArgs e = new RoleManagerEventArgs(context);
				this._eventHandler(this, e);
				if (e.RolesPopulated)
				{
					return;
				}
			}
			if (Roles.CacheRolesInCookie)
			{
				if (context.User.Identity.IsAuthenticated && (!Roles.CookieRequireSSL || context.Request.IsSecureConnection))
				{
					try
					{
						HttpCookie httpCookie = context.Request.Cookies[Roles.CookieName];
						if (httpCookie != null)
						{
							string value = httpCookie.Value;
							if (value != null && value.Length > 4096)
							{
								Roles.DeleteCookie();
							}
							else
							{
								if (!string.IsNullOrEmpty(Roles.CookiePath) && Roles.CookiePath != "/")
								{
									httpCookie.Path = Roles.CookiePath;
								}
								httpCookie.Domain = Roles.Domain;
								context.SetPrincipalNoDemand(this.CreateRolePrincipalWithAssert(context.User.Identity, value));
							}
						}
						goto IL_0149;
					}
					catch
					{
						goto IL_0149;
					}
				}
				if (context.Request.Cookies[Roles.CookieName] != null)
				{
					Roles.DeleteCookie();
				}
				if (HttpRuntime.UseIntegratedPipeline)
				{
					context.DisableNotifications(RequestNotification.EndRequest, (RequestNotification)0);
				}
			}
			IL_0149:
			if (!(context.User is RolePrincipal))
			{
				context.SetPrincipalNoDemand(this.CreateRolePrincipalWithAssert(context.User.Identity, null));
			}
			HttpApplication.SetCurrentPrincipalWithAssert(context.User);
		}

		// Token: 0x06004CC1 RID: 19649 RVA: 0x001063D4 File Offset: 0x001045D4
		[SecurityPermission(SecurityAction.Assert, ControlPrincipal = true)]
		private RolePrincipal CreateRolePrincipalWithAssert(IIdentity identity, string encryptedTicket = null)
		{
			if (encryptedTicket == null)
			{
				return new RolePrincipal(identity);
			}
			return new RolePrincipal(identity, encryptedTicket);
		}

		// Token: 0x06004CC2 RID: 19650 RVA: 0x001063E8 File Offset: 0x001045E8
		private void OnLeave(object source, EventArgs eventArgs)
		{
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			if (!Roles.Enabled || !Roles.CacheRolesInCookie || context.Response.HeadersWritten)
			{
				return;
			}
			if (context.User == null || !(context.User is RolePrincipal) || !context.User.Identity.IsAuthenticated)
			{
				return;
			}
			if (Roles.CookieRequireSSL && !context.Request.IsSecureConnection)
			{
				if (context.Request.Cookies[Roles.CookieName] != null)
				{
					Roles.DeleteCookie();
				}
				return;
			}
			RolePrincipal rolePrincipal = (RolePrincipal)context.User;
			if (rolePrincipal.CachedListChanged && context.Request.Browser.Cookies)
			{
				string text = rolePrincipal.ToEncryptedTicket();
				if (string.IsNullOrEmpty(text) || text.Length > 4096)
				{
					Roles.DeleteCookie();
					return;
				}
				HttpCookie httpCookie = new HttpCookie(Roles.CookieName, text);
				httpCookie.HttpOnly = true;
				httpCookie.Path = Roles.CookiePath;
				httpCookie.Domain = Roles.Domain;
				if (Roles.CreatePersistentCookie)
				{
					httpCookie.Expires = rolePrincipal.ExpireDate;
				}
				httpCookie.Secure = Roles.CookieRequireSSL;
				context.Response.Cookies.Add(httpCookie);
			}
		}

		// Token: 0x04002911 RID: 10513
		private const int MAX_COOKIE_LENGTH = 4096;

		// Token: 0x04002912 RID: 10514
		private RoleManagerEventHandler _eventHandler;
	}
}
