using System;
using System.Security.Permissions;
using System.Security.Principal;

namespace System.Web.Security
{
	/// <summary>The event argument passed to the <see cref="E:System.Web.Security.PassportAuthenticationModule.Authenticate" /> event by a <see cref="T:System.Web.Security.PassportAuthenticationModule" />. Since there is already an identity at this point, this is useful mainly for attaching a custom <see cref="T:System.Security.Principal.IPrincipal" /> object to the context using the supplied identity. This class is deprecated.</summary>
	// Token: 0x020005E9 RID: 1513
	[Obsolete("This type is obsolete. The Passport authentication product is no longer supported and has been superseded by Live ID.")]
	public sealed class PassportAuthenticationEventArgs : EventArgs
	{
		/// <summary>Gets or sets the <see cref="T:System.Security.Principal.IPrincipal" /> object to be associated with the request. This class is deprecated.</summary>
		/// <returns>The <see cref="T:System.Security.Principal.IPrincipal" /> object to be associated with the request.</returns>
		// Token: 0x1700167D RID: 5757
		// (get) Token: 0x06004C58 RID: 19544 RVA: 0x00104B41 File Offset: 0x00102D41
		// (set) Token: 0x06004C59 RID: 19545 RVA: 0x00104B49 File Offset: 0x00102D49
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

		/// <summary>Gets the <see cref="T:System.Web.HttpContext" /> object for the current HTTP request. This class is deprecated.</summary>
		/// <returns>The <see cref="T:System.Web.HttpContext" /> object for the current HTTP request.</returns>
		// Token: 0x1700167E RID: 5758
		// (get) Token: 0x06004C5A RID: 19546 RVA: 0x00104B52 File Offset: 0x00102D52
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		/// <summary>Gets an authenticated Passport identity. This class is deprecated.</summary>
		/// <returns>An authenticated Passport identity.</returns>
		// Token: 0x1700167F RID: 5759
		// (get) Token: 0x06004C5B RID: 19547 RVA: 0x00104B5A File Offset: 0x00102D5A
		public PassportIdentity Identity
		{
			get
			{
				return this._Identity;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Security.PassportAuthenticationEventArgs" /> class. This class is deprecated.</summary>
		/// <param name="identity">The identity object </param>
		/// <param name="context">The context for the event. </param>
		// Token: 0x06004C5C RID: 19548 RVA: 0x00104B62 File Offset: 0x00102D62
		public PassportAuthenticationEventArgs(PassportIdentity identity, HttpContext context)
		{
			this._Identity = identity;
			this._Context = context;
		}

		// Token: 0x04002901 RID: 10497
		private IPrincipal _User;

		// Token: 0x04002902 RID: 10498
		private HttpContext _Context;

		// Token: 0x04002903 RID: 10499
		private PassportIdentity _Identity;
	}
}
