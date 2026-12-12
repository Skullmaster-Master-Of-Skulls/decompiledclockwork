using System;
using System.Security.Permissions;
using System.Security.Principal;

namespace System.Web.Security
{
	/// <summary>Provides data for the FormsAuthentication_OnAuthenticate event. This class cannot be inherited.</summary>
	// Token: 0x020005DD RID: 1501
	public sealed class FormsAuthenticationEventArgs : EventArgs
	{
		/// <summary>Gets or sets the <see cref="T:System.Security.Principal.IPrincipal" /> object to be associated with the current request.</summary>
		/// <returns>The <see cref="T:System.Security.Principal.IPrincipal" /> object to be associated with the current request.</returns>
		// Token: 0x17001658 RID: 5720
		// (get) Token: 0x06004BEB RID: 19435 RVA: 0x00102FE4 File Offset: 0x001011E4
		// (set) Token: 0x06004BEC RID: 19436 RVA: 0x00102FEC File Offset: 0x001011EC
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
		// Token: 0x17001659 RID: 5721
		// (get) Token: 0x06004BED RID: 19437 RVA: 0x00102FF5 File Offset: 0x001011F5
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Security.FormsAuthenticationEventArgs" /> class.</summary>
		/// <param name="context">The context for the event. </param>
		// Token: 0x06004BEE RID: 19438 RVA: 0x00102FFD File Offset: 0x001011FD
		public FormsAuthenticationEventArgs(HttpContext context)
		{
			this._Context = context;
		}

		// Token: 0x040028DD RID: 10461
		private IPrincipal _User;

		// Token: 0x040028DE RID: 10462
		private HttpContext _Context;
	}
}
