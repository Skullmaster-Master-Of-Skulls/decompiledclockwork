using System;

namespace System.Web.Security
{
	/// <summary>Provides data for the DefaultAuthentication_OnAuthenticate event. This class cannot be inherited.</summary>
	// Token: 0x020005E3 RID: 1507
	public sealed class DefaultAuthenticationEventArgs : EventArgs
	{
		/// <summary>Gets the <see cref="T:System.Web.HttpContext" /> object for the current HTTP request.</summary>
		/// <returns>The <see cref="T:System.Web.HttpContext" /> object for the current HTTP request.</returns>
		// Token: 0x1700166A RID: 5738
		// (get) Token: 0x06004C18 RID: 19480 RVA: 0x00103DE2 File Offset: 0x00101FE2
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Security.DefaultAuthenticationEventArgs" /> class.</summary>
		/// <param name="context">The context for the event. </param>
		// Token: 0x06004C19 RID: 19481 RVA: 0x00103DEA File Offset: 0x00101FEA
		public DefaultAuthenticationEventArgs(HttpContext context)
		{
			this._Context = context;
		}

		// Token: 0x040028F2 RID: 10482
		private HttpContext _Context;
	}
}
