using System;
using System.Security.Permissions;
using System.Security.Principal;

namespace System.Web.Security
{
	/// <summary>Provides data for the WindowsAuthentication_OnAuthenticate event. This class cannot be inherited.</summary>
	// Token: 0x020005F9 RID: 1529
	public sealed class WindowsAuthenticationEventArgs : EventArgs
	{
		/// <summary>Gets or sets the <see cref="T:System.Security.Principal.IPrincipal" /> object to be associated with the current request.</summary>
		/// <returns>The <see cref="T:System.Security.Principal.IPrincipal" /> object to be associated with the current request.</returns>
		// Token: 0x170016BC RID: 5820
		// (get) Token: 0x06004D57 RID: 19799 RVA: 0x0010CB17 File Offset: 0x0010AD17
		// (set) Token: 0x06004D58 RID: 19800 RVA: 0x0010CB1F File Offset: 0x0010AD1F
		public IPrincipal User
		{
			get
			{
				return this._User;
			}
			[SecurityPermission(SecurityAction.Demand, ControlPrincipal = true)]
			set
			{
				this._User = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpContext" /> object for the current HTTP request.</summary>
		/// <returns>The <see cref="T:System.Web.HttpContext" /> object for the current HTTP request.</returns>
		// Token: 0x170016BD RID: 5821
		// (get) Token: 0x06004D59 RID: 19801 RVA: 0x0010CB28 File Offset: 0x0010AD28
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		/// <summary>Gets the Windows identity passed to the <see cref="T:System.Web.Security.WindowsAuthenticationEventArgs" /> constructor.</summary>
		/// <returns>The Windows identity passed to the <see cref="T:System.Web.Security.WindowsAuthenticationEventArgs" /> constructor.</returns>
		// Token: 0x170016BE RID: 5822
		// (get) Token: 0x06004D5A RID: 19802 RVA: 0x0010CB30 File Offset: 0x0010AD30
		public WindowsIdentity Identity
		{
			get
			{
				return this._Identity;
			}
		}

		/// <summary>Initializes a newly created instance of the <see cref="T:System.Web.Security.WindowsAuthenticationEventArgs" /> class.</summary>
		/// <param name="identity">The Windows identity object. </param>
		/// <param name="context">The context for the event. </param>
		// Token: 0x06004D5B RID: 19803 RVA: 0x0010CB38 File Offset: 0x0010AD38
		public WindowsAuthenticationEventArgs(WindowsIdentity identity, HttpContext context)
		{
			this._Identity = identity;
			this._Context = context;
		}

		// Token: 0x0400294B RID: 10571
		private IPrincipal _User;

		// Token: 0x0400294C RID: 10572
		private HttpContext _Context;

		// Token: 0x0400294D RID: 10573
		private WindowsIdentity _Identity;
	}
}
