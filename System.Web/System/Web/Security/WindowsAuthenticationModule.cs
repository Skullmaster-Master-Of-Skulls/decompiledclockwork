using System;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Security
{
	/// <summary>Sets the identity of the user for an ASP.NET application when Windows authentication is enabled. This class cannot be inherited.</summary>
	// Token: 0x020005FB RID: 1531
	public sealed class WindowsAuthenticationModule : IHttpModule
	{
		/// <summary>Creates an instance of the <see cref="T:System.Web.Security.WindowsAuthenticationModule" /> class.</summary>
		// Token: 0x06004D60 RID: 19808 RVA: 0x000030B5 File Offset: 0x000012B5
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public WindowsAuthenticationModule()
		{
		}

		/// <summary>Occurs when the application authenticates the current request.</summary>
		// Token: 0x1400012C RID: 300
		// (add) Token: 0x06004D61 RID: 19809 RVA: 0x0010CB4E File Offset: 0x0010AD4E
		// (remove) Token: 0x06004D62 RID: 19810 RVA: 0x0010CB67 File Offset: 0x0010AD67
		public event WindowsAuthenticationEventHandler Authenticate
		{
			add
			{
				this._eventHandler = (WindowsAuthenticationEventHandler)Delegate.Combine(this._eventHandler, value);
			}
			remove
			{
				this._eventHandler = (WindowsAuthenticationEventHandler)Delegate.Remove(this._eventHandler, value);
			}
		}

		/// <summary>Releases all resources, other than memory, used by the <see cref="T:System.Web.Security.WindowsAuthenticationModule" />.</summary>
		// Token: 0x06004D63 RID: 19811 RVA: 0x00006164 File Offset: 0x00004364
		public void Dispose()
		{
		}

		/// <summary>Initializes the <see cref="T:System.Web.Security.WindowsAuthenticationModule" /> object.</summary>
		/// <param name="app">The current <see cref="T:System.Web.HttpApplication" /> instance. </param>
		// Token: 0x06004D64 RID: 19812 RVA: 0x0010CB80 File Offset: 0x0010AD80
		public void Init(HttpApplication app)
		{
			app.AuthenticateRequest += this.OnEnter;
		}

		// Token: 0x06004D65 RID: 19813 RVA: 0x0010CB94 File Offset: 0x0010AD94
		private void OnAuthenticate(WindowsAuthenticationEventArgs e)
		{
			if (this._eventHandler != null)
			{
				this._eventHandler(this, e);
			}
			if (e.Context.User == null)
			{
				if (e.User != null)
				{
					e.Context.User = e.User;
					return;
				}
				if (e.Identity == WindowsAuthenticationModule.AnonymousIdentity)
				{
					e.Context.SetPrincipalNoDemand(WindowsAuthenticationModule.AnonymousPrincipal, false);
					return;
				}
				e.Context.SetPrincipalNoDemand(new WindowsPrincipal(e.Identity), false);
			}
		}

		// Token: 0x06004D66 RID: 19814 RVA: 0x0010CC14 File Offset: 0x0010AE14
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true, ControlPrincipal = true)]
		private void OnEnter(object source, EventArgs eventArgs)
		{
			if (!WindowsAuthenticationModule.IsEnabled)
			{
				return;
			}
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			WindowsIdentity windowsIdentity = null;
			if (HttpRuntime.UseIntegratedPipeline)
			{
				WindowsPrincipal windowsPrincipal = context.User as WindowsPrincipal;
				if (windowsPrincipal != null)
				{
					windowsIdentity = windowsPrincipal.Identity as WindowsIdentity;
					context.SetPrincipalNoDemand(null, false);
				}
			}
			else
			{
				string text = context.WorkerRequest.GetServerVariable("LOGON_USER");
				string text2 = context.WorkerRequest.GetServerVariable("AUTH_TYPE");
				if (text == null)
				{
					text = string.Empty;
				}
				if (text2 == null)
				{
					text2 = string.Empty;
				}
				if (text.Length == 0 && (text2.Length == 0 || StringUtil.EqualsIgnoreCase(text2, "basic")))
				{
					windowsIdentity = WindowsAuthenticationModule.AnonymousIdentity;
				}
				else
				{
					windowsIdentity = new WindowsIdentity(context.WorkerRequest.GetUserToken(), text2, WindowsAccountType.Normal, true);
				}
			}
			if (windowsIdentity != null)
			{
				this.OnAuthenticate(new WindowsAuthenticationEventArgs(windowsIdentity, context));
			}
		}

		// Token: 0x170016BF RID: 5823
		// (get) Token: 0x06004D67 RID: 19815 RVA: 0x0010CCEF File Offset: 0x0010AEEF
		internal static bool IsEnabled
		{
			get
			{
				if (!WindowsAuthenticationModule._fAuthChecked)
				{
					WindowsAuthenticationModule._fAuthRequired = AuthenticationConfig.Mode == AuthenticationMode.Windows;
					WindowsAuthenticationModule._fAuthChecked = true;
				}
				return WindowsAuthenticationModule._fAuthRequired;
			}
		}

		// Token: 0x0400294E RID: 10574
		private WindowsAuthenticationEventHandler _eventHandler;

		// Token: 0x0400294F RID: 10575
		private static bool _fAuthChecked;

		// Token: 0x04002950 RID: 10576
		private static bool _fAuthRequired;

		// Token: 0x04002951 RID: 10577
		private static readonly WindowsIdentity AnonymousIdentity = WindowsIdentity.GetAnonymous();

		// Token: 0x04002952 RID: 10578
		internal static readonly WindowsPrincipal AnonymousPrincipal = new WindowsPrincipal(WindowsAuthenticationModule.AnonymousIdentity);
	}
}
