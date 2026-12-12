using System;

namespace System.Web
{
	/// <summary>Represents the method that will handle the <see cref="E:System.Web.SiteMapProvider.SiteMapResolve" /> event of a specific instance of the <see cref="T:System.Web.SiteMapProvider" /> or static <see cref="T:System.Web.SiteMap" /> class.</summary>
	/// <param name="sender">The source of the event, an instance of the <see cref="T:System.Web.SiteMapProvider" /> class.</param>
	/// <param name="e">A <see cref="T:System.Web.SiteMapResolveEventArgs" /> that contains the event data.</param>
	/// <returns>The <see cref="T:System.Web.SiteMapNode" /> that represents the result of the <see cref="T:System.Web.SiteMapResolveEventHandler" /> operation.</returns>
	// Token: 0x020000F4 RID: 244
	// (Invoke) Token: 0x06000E8D RID: 3725
	public delegate SiteMapNode SiteMapResolveEventHandler(object sender, SiteMapResolveEventArgs e);
}
