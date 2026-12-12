using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web.Configuration;
using System.Web.Management;

namespace System.Web.Security
{
	/// <summary>Verifies that the user has permission to access the URL requested. This class cannot be inherited.</summary>
	// Token: 0x020005F8 RID: 1528
	public sealed class UrlAuthorizationModule : IHttpModule
	{
		/// <summary>Creates an instance of the <see cref="T:System.Web.Security.UrlAuthorizationModule" /> class.</summary>
		// Token: 0x06004D4E RID: 19790 RVA: 0x000030B5 File Offset: 0x000012B5
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public UrlAuthorizationModule()
		{
		}

		/// <summary>Initializes the <see cref="T:System.Web.Security.UrlAuthorizationModule" /> object.</summary>
		/// <param name="app">The current <see cref="T:System.Web.HttpApplication" /> instance. </param>
		// Token: 0x06004D4F RID: 19791 RVA: 0x0010C7E0 File Offset: 0x0010A9E0
		public void Init(HttpApplication app)
		{
			app.AuthorizeRequest += this.OnEnter;
		}

		/// <summary>Releases all resources, other than memory, used by the <see cref="T:System.Web.Security.UrlAuthorizationModule" />.</summary>
		// Token: 0x06004D50 RID: 19792 RVA: 0x00006164 File Offset: 0x00004364
		public void Dispose()
		{
		}

		/// <summary>Determines whether the user has access to the requested file.</summary>
		/// <param name="virtualPath">The virtual path to the file.</param>
		/// <param name="user">An <see cref="T:System.Security.Principal.IPrincipal" /> object representing the current user.</param>
		/// <param name="verb">The HTTP verb used to make the request.</param>
		/// <returns>
		///     <see langword="true" /> if the current user can access the file; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="virtualPath" /> is <see langword="null" />.- or -
		///         <paramref name="user" /> is <see langword="null" />.- or -
		///         <paramref name="verb" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="virtualPath" /> is outside of the application root path.</exception>
		// Token: 0x06004D51 RID: 19793 RVA: 0x0010C7F4 File Offset: 0x0010A9F4
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static bool CheckUrlAccessForPrincipal(string virtualPath, IPrincipal user, string verb)
		{
			if (virtualPath == null)
			{
				throw new ArgumentNullException("virtualPath");
			}
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (verb == null)
			{
				throw new ArgumentNullException("verb");
			}
			verb = verb.Trim();
			VirtualPath virtualPath2 = VirtualPath.Create(virtualPath);
			if (!virtualPath2.IsWithinAppRoot)
			{
				throw new ArgumentException(SR.GetString("Virtual_path_outside_application_not_supported"), "virtualPath");
			}
			if (!UrlAuthorizationModule.s_EnabledDetermined)
			{
				if (!HttpRuntime.UseIntegratedPipeline)
				{
					HttpModulesSection httpModules = RuntimeConfig.GetConfig().HttpModules;
					int count = httpModules.Modules.Count;
					for (int i = 0; i < count; i++)
					{
						HttpModuleAction httpModuleAction = httpModules.Modules[i];
						if (Type.GetType(httpModuleAction.Type, false) == typeof(UrlAuthorizationModule))
						{
							UrlAuthorizationModule.s_Enabled = true;
							break;
						}
					}
				}
				else
				{
					List<ModuleConfigurationInfo> integratedModuleList = HttpApplication.IntegratedModuleList;
					foreach (ModuleConfigurationInfo moduleConfigurationInfo in integratedModuleList)
					{
						if (Type.GetType(moduleConfigurationInfo.Type, false) == typeof(UrlAuthorizationModule))
						{
							UrlAuthorizationModule.s_Enabled = true;
							break;
						}
					}
				}
				UrlAuthorizationModule.s_EnabledDetermined = true;
			}
			if (!UrlAuthorizationModule.s_Enabled)
			{
				return true;
			}
			AuthorizationSection authorization = RuntimeConfig.GetConfig(virtualPath2).Authorization;
			return authorization.EveryoneAllowed || authorization.IsUserAllowed(user, verb);
		}

		// Token: 0x06004D52 RID: 19794 RVA: 0x0010C960 File Offset: 0x0010AB60
		internal static void ReportUrlAuthorizationFailure(HttpContext context, object webEventSource)
		{
			context.Response.StatusCode = 401;
			UrlAuthorizationModule.WriteErrorMessage(context);
			if (context.User != null && context.User.Identity.IsAuthenticated)
			{
				WebBaseEvent.RaiseSystemEvent(webEventSource, 4007);
			}
			context.ApplicationInstance.CompleteRequest();
		}

		// Token: 0x06004D53 RID: 19795 RVA: 0x0010C9B4 File Offset: 0x0010ABB4
		private void OnEnter(object source, EventArgs eventArgs)
		{
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			if (context.SkipAuthorization)
			{
				if (context.User == null || !context.User.Identity.IsAuthenticated)
				{
					PerfCounters.IncrementCounter(AppPerfCounter.ANONYMOUS_REQUESTS);
				}
				return;
			}
			AuthorizationSection authorization = RuntimeConfig.GetConfig(context).Authorization;
			if (!authorization.EveryoneAllowed && !authorization.IsUserAllowed(context.User, context.Request.RequestType))
			{
				UrlAuthorizationModule.ReportUrlAuthorizationFailure(context, this);
				return;
			}
			if (context.User == null || !context.User.Identity.IsAuthenticated)
			{
				PerfCounters.IncrementCounter(AppPerfCounter.ANONYMOUS_REQUESTS);
			}
			WebBaseEvent.RaiseSystemEvent(this, 4003);
		}

		// Token: 0x06004D54 RID: 19796 RVA: 0x0010CA5A File Offset: 0x0010AC5A
		private static void WriteErrorMessage(HttpContext context)
		{
			context.Response.Write(UrlAuthFailedErrorFormatter.GetErrorText());
			context.Response.GenerateResponseHeadersForHandler();
		}

		// Token: 0x06004D55 RID: 19797 RVA: 0x0010CA78 File Offset: 0x0010AC78
		internal static bool RequestRequiresAuthorization(HttpContext context)
		{
			if (context.SkipAuthorization)
			{
				return false;
			}
			AuthorizationSection authorization = RuntimeConfig.GetConfig(context).Authorization;
			if (UrlAuthorizationModule._AnonUser == null)
			{
				UrlAuthorizationModule._AnonUser = new GenericPrincipal(new GenericIdentity(string.Empty, string.Empty), new string[0]);
			}
			return !authorization.IsUserAllowed(UrlAuthorizationModule._AnonUser, context.Request.RequestType);
		}

		// Token: 0x06004D56 RID: 19798 RVA: 0x0010CADC File Offset: 0x0010ACDC
		internal static bool IsUserAllowedToPath(HttpContext context, VirtualPath virtualPath)
		{
			AuthorizationSection authorization = RuntimeConfig.GetConfig(context, virtualPath).Authorization;
			return authorization.EveryoneAllowed || authorization.IsUserAllowed(context.User, context.Request.RequestType);
		}

		// Token: 0x04002948 RID: 10568
		private static bool s_EnabledDetermined;

		// Token: 0x04002949 RID: 10569
		private static bool s_Enabled;

		// Token: 0x0400294A RID: 10570
		private static GenericPrincipal _AnonUser;
	}
}
