using System;

namespace System.Web.Security
{
	/// <summary>Provides data for the AnonymousIdentification_Creating event. This class cannot be inherited.</summary>
	// Token: 0x020005D0 RID: 1488
	public sealed class AnonymousIdentificationEventArgs : EventArgs
	{
		/// <summary>Gets or sets the anonymous identifier for the user.</summary>
		/// <returns>The anonymous identifier for the user.</returns>
		// Token: 0x1700162E RID: 5678
		// (get) Token: 0x06004B57 RID: 19287 RVA: 0x000FF83B File Offset: 0x000FDA3B
		// (set) Token: 0x06004B58 RID: 19288 RVA: 0x000FF843 File Offset: 0x000FDA43
		public string AnonymousID
		{
			get
			{
				return this._AnonymousId;
			}
			set
			{
				this._AnonymousId = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpContext" /> object for the current HTTP request.</summary>
		/// <returns>The <see cref="T:System.Web.HttpContext" /> object for the current HTTP request.</returns>
		// Token: 0x1700162F RID: 5679
		// (get) Token: 0x06004B59 RID: 19289 RVA: 0x000FF84C File Offset: 0x000FDA4C
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Security.AnonymousIdentificationEventArgs" /> class.</summary>
		/// <param name="context">The context for the event.</param>
		// Token: 0x06004B5A RID: 19290 RVA: 0x000FF854 File Offset: 0x000FDA54
		public AnonymousIdentificationEventArgs(HttpContext context)
		{
			this._Context = context;
		}

		// Token: 0x040028A1 RID: 10401
		private string _AnonymousId;

		// Token: 0x040028A2 RID: 10402
		private HttpContext _Context;
	}
}
