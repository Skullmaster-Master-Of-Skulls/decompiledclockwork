using System;

namespace System.Web
{
	/// <summary>Provides data for an event that is raised by calling the <see cref="P:System.Web.SiteMapProvider.CurrentNode" /> property of the <see cref="T:System.Web.SiteMapProvider" /> class. </summary>
	// Token: 0x020000F5 RID: 245
	public class SiteMapResolveEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.SiteMapResolveEventArgs" /> class using the specified <see cref="T:System.Web.HttpContext" /> and <see cref="T:System.Web.SiteMapProvider" /> objects. </summary>
		/// <param name="context">An <see cref="T:System.Web.HttpContext" /> that represents the context of the current page request.</param>
		/// <param name="provider">The <see cref="T:System.Web.SiteMapProvider" /> that raised the <see cref="E:System.Web.SiteMapProvider.SiteMapResolve" /> event.</param>
		// Token: 0x06000E90 RID: 3728 RVA: 0x00029929 File Offset: 0x00027B29
		public SiteMapResolveEventArgs(HttpContext context, SiteMapProvider provider)
		{
			this._context = context;
			this._provider = provider;
		}

		/// <summary>Gets the <see cref="T:System.Web.SiteMapProvider" /> object that raised the <see cref="E:System.Web.SiteMapProvider.SiteMapResolve" /> event. </summary>
		/// <returns>The <see cref="T:System.Web.SiteMapProvider" /> that raised the event; otherwise, <see langword="null" />, if no provider is specified during the <see langword="EventArgs" /> object construction.</returns>
		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x0002993F File Offset: 0x00027B3F
		public SiteMapProvider Provider
		{
			get
			{
				return this._provider;
			}
		}

		/// <summary>Gets the context of the page request that the requested node represents.</summary>
		/// <returns>An <see cref="T:System.Web.HttpContext" />, if one is specified; otherwise, <see langword="null" />.</returns>
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x00029947 File Offset: 0x00027B47
		public HttpContext Context
		{
			get
			{
				return this._context;
			}
		}

		// Token: 0x040005A7 RID: 1447
		private HttpContext _context;

		// Token: 0x040005A8 RID: 1448
		private SiteMapProvider _provider;
	}
}
