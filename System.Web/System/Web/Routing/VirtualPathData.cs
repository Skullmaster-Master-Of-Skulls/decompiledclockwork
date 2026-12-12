using System;
using System.Runtime.CompilerServices;

namespace System.Web.Routing
{
	/// <summary>Represents information about the route and virtual path that are the result of generating a URL with the ASP.NET routing framework.</summary>
	// Token: 0x02000155 RID: 341
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class VirtualPathData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.VirtualPathData" /> class. </summary>
		/// <param name="route">The object that is used to generate the URL.</param>
		/// <param name="virtualPath">The generated URL.</param>
		// Token: 0x060013A1 RID: 5025 RVA: 0x00038C63 File Offset: 0x00036E63
		public VirtualPathData(RouteBase route, string virtualPath)
		{
			this.Route = route;
			this.VirtualPath = virtualPath;
		}

		/// <summary>Gets the collection of custom values for the route definition.</summary>
		/// <returns>A collection of custom values for a route.</returns>
		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060013A2 RID: 5026 RVA: 0x00038C84 File Offset: 0x00036E84
		public RouteValueDictionary DataTokens
		{
			get
			{
				return this._dataTokens;
			}
		}

		/// <summary>Gets or sets the route that is used to create the URL.</summary>
		/// <returns>An object that represents the route that matched the parameters that were used to generate a URL.</returns>
		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060013A3 RID: 5027 RVA: 0x00038C8C File Offset: 0x00036E8C
		// (set) Token: 0x060013A4 RID: 5028 RVA: 0x00038C94 File Offset: 0x00036E94
		public RouteBase Route { get; set; }

		/// <summary>Gets or sets the URL that was created from the route definition.</summary>
		/// <returns>The URL that was generated from a route.</returns>
		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x060013A5 RID: 5029 RVA: 0x00038C9D File Offset: 0x00036E9D
		// (set) Token: 0x060013A6 RID: 5030 RVA: 0x00038CAE File Offset: 0x00036EAE
		public string VirtualPath
		{
			get
			{
				return this._virtualPath ?? string.Empty;
			}
			set
			{
				this._virtualPath = value;
			}
		}

		// Token: 0x040014E4 RID: 5348
		private string _virtualPath;

		// Token: 0x040014E5 RID: 5349
		private RouteValueDictionary _dataTokens = new RouteValueDictionary();
	}
}
