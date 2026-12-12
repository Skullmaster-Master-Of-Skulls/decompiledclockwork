using System;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;

namespace System.Web.Security
{
	/// <summary>Ensures that an authentication object is present in the context. This class cannot be inherited.</summary>
	// Token: 0x020005D3 RID: 1491
	public sealed class DefaultAuthenticationModule : IHttpModule
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Security.DefaultAuthenticationModule" /> class. </summary>
		// Token: 0x06004B80 RID: 19328 RVA: 0x000030B5 File Offset: 0x000012B5
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public DefaultAuthenticationModule()
		{
		}

		// Token: 0x06004B81 RID: 19329 RVA: 0x00100B92 File Offset: 0x000FED92
		[SecurityPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static DefaultAuthenticationModule CreateDefaultAuthenticationModuleWithAssert()
		{
			return new DefaultAuthenticationModule();
		}

		/// <summary>Occurs after the request has been authenticated.</summary>
		// Token: 0x14000127 RID: 295
		// (add) Token: 0x06004B82 RID: 19330 RVA: 0x00100B99 File Offset: 0x000FED99
		// (remove) Token: 0x06004B83 RID: 19331 RVA: 0x00100BD7 File Offset: 0x000FEDD7
		public event DefaultAuthenticationEventHandler Authenticate
		{
			add
			{
				if (HttpRuntime.UseIntegratedPipeline)
				{
					throw new PlatformNotSupportedException(SR.GetString("Method_Not_Supported_By_Iis_Integrated_Mode", new object[] { "DefaultAuthentication.Authenticate" }));
				}
				this._eventHandler = (DefaultAuthenticationEventHandler)Delegate.Combine(this._eventHandler, value);
			}
			remove
			{
				this._eventHandler = (DefaultAuthenticationEventHandler)Delegate.Remove(this._eventHandler, value);
			}
		}

		/// <summary>Releases all resources, other than memory, used by the <see cref="T:System.Web.Security.DefaultAuthenticationModule" />.</summary>
		// Token: 0x06004B84 RID: 19332 RVA: 0x00006164 File Offset: 0x00004364
		public void Dispose()
		{
		}

		/// <summary>Initializes the <see cref="T:System.Web.Security.DefaultAuthenticationModule" /> object.</summary>
		/// <param name="app">The current <see cref="T:System.Web.HttpApplication" /> instance. </param>
		// Token: 0x06004B85 RID: 19333 RVA: 0x00100BF0 File Offset: 0x000FEDF0
		public void Init(HttpApplication app)
		{
			if (HttpRuntime.UseIntegratedPipeline)
			{
				app.PostAuthenticateRequest += this.OnEnter;
				return;
			}
			app.DefaultAuthentication += this.OnEnter;
		}

		// Token: 0x06004B86 RID: 19334 RVA: 0x00100C1E File Offset: 0x000FEE1E
		private void OnAuthenticate(DefaultAuthenticationEventArgs e)
		{
			if (this._eventHandler != null)
			{
				this._eventHandler(this, e);
			}
		}

		// Token: 0x06004B87 RID: 19335 RVA: 0x00100C38 File Offset: 0x000FEE38
		[SecurityPermission(SecurityAction.Assert, ControlPrincipal = true)]
		private void OnEnter(object source, EventArgs eventArgs)
		{
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			if (context.Response.StatusCode > 200)
			{
				if (context.Response.StatusCode == 401)
				{
					this.WriteErrorMessage(context);
				}
				httpApplication.CompleteRequest();
				return;
			}
			if (context.User == null)
			{
				this.OnAuthenticate(new DefaultAuthenticationEventArgs(context));
				if (context.Response.StatusCode > 200)
				{
					if (context.Response.StatusCode == 401)
					{
						this.WriteErrorMessage(context);
					}
					httpApplication.CompleteRequest();
					return;
				}
			}
			if (context.User == null)
			{
				context.SetPrincipalNoDemand(new GenericPrincipal(new GenericIdentity(string.Empty, string.Empty), new string[0]), false);
			}
			Thread.CurrentPrincipal = context.User;
		}

		// Token: 0x06004B88 RID: 19336 RVA: 0x00100CFF File Offset: 0x000FEEFF
		private void WriteErrorMessage(HttpContext context)
		{
			context.Response.Write(AuthFailedErrorFormatter.GetErrorText());
			context.Response.GenerateResponseHeadersForHandler();
		}

		// Token: 0x040028B0 RID: 10416
		private DefaultAuthenticationEventHandler _eventHandler;
	}
}
