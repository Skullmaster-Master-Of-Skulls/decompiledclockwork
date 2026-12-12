using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Web.Hosting;
using System.Web.UI;

namespace System.Web.Routing
{
	/// <summary>Provides a collection of routes for ASP.NET routing.</summary>
	// Token: 0x0200014A RID: 330
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class RouteCollection : Collection<RouteBase>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.RouteCollection" /> class. </summary>
		// Token: 0x06001336 RID: 4918 RVA: 0x000379E8 File Offset: 0x00035BE8
		public RouteCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.RouteCollection" /> class by using the specified virtual path provider. </summary>
		/// <param name="virtualPathProvider">A provider for retrieving resources from a virtual file system.</param>
		// Token: 0x06001337 RID: 4919 RVA: 0x00037A0B File Offset: 0x00035C0B
		public RouteCollection(VirtualPathProvider virtualPathProvider)
		{
			this.VPP = virtualPathProvider;
		}

		/// <summary>Gets or sets a value that indicates whether trailing slashes are added when virtual paths are normalized.</summary>
		/// <returns>
		///     <see langword="true" /> if trailing slashes are added; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001338 RID: 4920 RVA: 0x00037A35 File Offset: 0x00035C35
		// (set) Token: 0x06001339 RID: 4921 RVA: 0x00037A3D File Offset: 0x00035C3D
		public bool AppendTrailingSlash { get; set; }

		/// <summary>Gets or sets a value that indicates whether URLs are converted to lower case when virtual paths are normalized.</summary>
		/// <returns>
		///     <see langword="true" /> to convert URLs to lower case; otherwise <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x0600133A RID: 4922 RVA: 0x00037A46 File Offset: 0x00035C46
		// (set) Token: 0x0600133B RID: 4923 RVA: 0x00037A4E File Offset: 0x00035C4E
		public bool LowercaseUrls { get; set; }

		/// <summary>Gets or sets a value that indicates whether ASP.NET routing should handle URLs that match an existing file.</summary>
		/// <returns>
		///     <see langword="true" /> if ASP.NET routing handles all requests, even those that match an existing file; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x00037A57 File Offset: 0x00035C57
		// (set) Token: 0x0600133D RID: 4925 RVA: 0x00037A5F File Offset: 0x00035C5F
		public bool RouteExistingFiles { get; set; }

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x0600133E RID: 4926 RVA: 0x00037A68 File Offset: 0x00035C68
		// (set) Token: 0x0600133F RID: 4927 RVA: 0x00037A7E File Offset: 0x00035C7E
		private VirtualPathProvider VPP
		{
			get
			{
				if (this._vpp == null)
				{
					return HostingEnvironment.VirtualPathProvider;
				}
				return this._vpp;
			}
			set
			{
				this._vpp = value;
			}
		}

		/// <summary>Gets the route in the collection that has the specified name.</summary>
		/// <param name="name">The value that identifies the route to get.</param>
		/// <returns>An object that has the specified name, or <see langword="null" /> if <paramref name="name" /> is <see langword="null" />, is an empty string, or does not match any route in the collection.</returns>
		// Token: 0x170005DB RID: 1499
		public RouteBase this[string name]
		{
			get
			{
				if (string.IsNullOrEmpty(name))
				{
					return null;
				}
				RouteBase routeBase;
				if (this._namedMap.TryGetValue(name, out routeBase))
				{
					return routeBase;
				}
				return null;
			}
		}

		/// <summary>Adds a route to the end of the <see cref="T:System.Web.Routing.RouteCollection" /> object and assigns the specified name to the route.</summary>
		/// <param name="name">The value that identifies the route. The value can be <see langword="null" /> or an empty string.</param>
		/// <param name="item">The route to add to the end of the collection.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="item" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="name" /> is already used in the collection.</exception>
		// Token: 0x06001341 RID: 4929 RVA: 0x00037AB4 File Offset: 0x00035CB4
		public void Add(string name, RouteBase item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (!string.IsNullOrEmpty(name) && this._namedMap.ContainsKey(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentUICulture, SR.GetString("RouteCollection_DuplicateName"), new object[] { name }), "name");
			}
			base.Add(item);
			if (!string.IsNullOrEmpty(name))
			{
				this._namedMap[name] = item;
			}
			Route route = item as Route;
			if (route != null && route.RouteHandler != null)
			{
				TelemetryLogger.LogHttpHandler(route.RouteHandler.GetType());
			}
		}

		/// <summary>Provides a way to define routes for Web Forms applications.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeUrl">The URL pattern for the route.</param>
		/// <param name="physicalFile">The physical URL for the route.</param>
		/// <returns>The route that is added to the route collection.</returns>
		// Token: 0x06001342 RID: 4930 RVA: 0x00037B4C File Offset: 0x00035D4C
		public Route MapPageRoute(string routeName, string routeUrl, string physicalFile)
		{
			return this.MapPageRoute(routeName, routeUrl, physicalFile, true, null, null, null);
		}

		/// <summary>Provides a way to define routes for Web Forms applications.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeUrl">The URL pattern for the route.</param>
		/// <param name="physicalFile">The physical URL for the route.</param>
		/// <param name="checkPhysicalUrlAccess">A value that indicates whether ASP.NET should validate that the user has authority to access the physical URL (the route URL is always checked). This parameter sets the <see cref="P:System.Web.Routing.PageRouteHandler.CheckPhysicalUrlAccess" /> property.</param>
		/// <returns>The route that is added to the route collection.</returns>
		// Token: 0x06001343 RID: 4931 RVA: 0x00037B5B File Offset: 0x00035D5B
		public Route MapPageRoute(string routeName, string routeUrl, string physicalFile, bool checkPhysicalUrlAccess)
		{
			return this.MapPageRoute(routeName, routeUrl, physicalFile, checkPhysicalUrlAccess, null, null, null);
		}

		/// <summary>Provides a way to define routes for Web Forms applications.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeUrl">The URL pattern for the route.</param>
		/// <param name="physicalFile">The physical URL for the route.</param>
		/// <param name="checkPhysicalUrlAccess">A value that indicates whether ASP.NET should validate that the user has authority to access the physical URL (the route URL is always checked). This parameter sets the <see cref="P:System.Web.Routing.PageRouteHandler.CheckPhysicalUrlAccess" /> property.</param>
		/// <param name="defaults">Default values for the route parameters.</param>
		/// <returns>The route that is added to the route collection.</returns>
		// Token: 0x06001344 RID: 4932 RVA: 0x00037B6B File Offset: 0x00035D6B
		public Route MapPageRoute(string routeName, string routeUrl, string physicalFile, bool checkPhysicalUrlAccess, RouteValueDictionary defaults)
		{
			return this.MapPageRoute(routeName, routeUrl, physicalFile, checkPhysicalUrlAccess, defaults, null, null);
		}

		/// <summary>Provides a way to define routes for Web Forms applications.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeUrl">The URL pattern for the route.</param>
		/// <param name="physicalFile">The physical URL for the route.</param>
		/// <param name="checkPhysicalUrlAccess">A value that indicates whether ASP.NET should validate that the user has authority to access the physical URL (the route URL is always checked). This parameter sets the <see cref="P:System.Web.Routing.PageRouteHandler.CheckPhysicalUrlAccess" /> property.</param>
		/// <param name="defaults">Default values for the route.</param>
		/// <param name="constraints">Constraints that a URL request must meet in order to be processed as this route.</param>
		/// <returns>The route that is added to the route collection.</returns>
		// Token: 0x06001345 RID: 4933 RVA: 0x00037B7C File Offset: 0x00035D7C
		public Route MapPageRoute(string routeName, string routeUrl, string physicalFile, bool checkPhysicalUrlAccess, RouteValueDictionary defaults, RouteValueDictionary constraints)
		{
			return this.MapPageRoute(routeName, routeUrl, physicalFile, checkPhysicalUrlAccess, defaults, constraints, null);
		}

		/// <summary>Provides a way to define routes for Web Forms applications.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeUrl">The URL pattern for the route.</param>
		/// <param name="physicalFile">The physical URL for the route.</param>
		/// <param name="checkPhysicalUrlAccess">A value that indicates whether ASP.NET should validate that the user has authority to access the physical URL (the route URL is always checked). This parameter sets the <see cref="P:System.Web.Routing.PageRouteHandler.CheckPhysicalUrlAccess" /> property.</param>
		/// <param name="defaults">Default values for the route parameters.</param>
		/// <param name="constraints">Constraints that a URL request must meet in order to be processed as this route.</param>
		/// <param name="dataTokens">Values that are associated with the route that are not used to determine whether a route matches a URL pattern.</param>
		/// <returns>The route that is added to the route collection.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="routeUrl" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001346 RID: 4934 RVA: 0x00037B90 File Offset: 0x00035D90
		public Route MapPageRoute(string routeName, string routeUrl, string physicalFile, bool checkPhysicalUrlAccess, RouteValueDictionary defaults, RouteValueDictionary constraints, RouteValueDictionary dataTokens)
		{
			if (routeUrl == null)
			{
				throw new ArgumentNullException("routeUrl");
			}
			Route route = new Route(routeUrl, defaults, constraints, dataTokens, new PageRouteHandler(physicalFile, checkPhysicalUrlAccess));
			this.Add(routeName, route);
			return route;
		}

		/// <summary>Removes all the elements from the <see cref="T:System.Web.Routing.RouteCollection" /> object.</summary>
		// Token: 0x06001347 RID: 4935 RVA: 0x00037BC9 File Offset: 0x00035DC9
		protected override void ClearItems()
		{
			this._namedMap.Clear();
			base.ClearItems();
		}

		/// <summary>Provides an object for managing thread safety when you retrieve an object from the collection.</summary>
		/// <returns>An object that manages thread safety.</returns>
		// Token: 0x06001348 RID: 4936 RVA: 0x00037BDC File Offset: 0x00035DDC
		public IDisposable GetReadLock()
		{
			this._rwLock.EnterReadLock();
			return new RouteCollection.ReadLockDisposable(this._rwLock);
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x00037BF4 File Offset: 0x00035DF4
		private RequestContext GetRequestContext(RequestContext requestContext)
		{
			if (requestContext != null)
			{
				return requestContext;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				throw new InvalidOperationException(SR.GetString("RouteCollection_RequiresContext"));
			}
			return new RequestContext(new HttpContextWrapper(httpContext), new RouteData());
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x00037C30 File Offset: 0x00035E30
		private bool IsRouteToExistingFile(HttpContextBase httpContext)
		{
			string appRelativeCurrentExecutionFilePath = httpContext.Request.AppRelativeCurrentExecutionFilePath;
			return appRelativeCurrentExecutionFilePath != "~/" && this.VPP != null && (this.VPP.FileExists(appRelativeCurrentExecutionFilePath) || this.VPP.DirectoryExists(appRelativeCurrentExecutionFilePath));
		}

		/// <summary>Returns information about the route in the collection that matches the specified values.</summary>
		/// <param name="httpContext">An object that encapsulates information about the HTTP request.</param>
		/// <returns>An object that contains the values from the route definition.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="context" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Web.HttpContextBase.Request" /> property of the object in the <paramref name="context" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600134B RID: 4939 RVA: 0x00037C7C File Offset: 0x00035E7C
		public RouteData GetRouteData(HttpContextBase httpContext)
		{
			if (httpContext == null)
			{
				throw new ArgumentNullException("httpContext");
			}
			if (httpContext.Request == null)
			{
				throw new ArgumentException(SR.GetString("RouteTable_ContextMissingRequest"), "httpContext");
			}
			if (base.Count == 0)
			{
				return null;
			}
			bool flag = false;
			bool flag2 = false;
			if (!this.RouteExistingFiles)
			{
				flag = this.IsRouteToExistingFile(httpContext);
				flag2 = true;
				if (flag)
				{
					return null;
				}
			}
			using (this.GetReadLock())
			{
				foreach (RouteBase routeBase in this)
				{
					RouteData routeData = routeBase.GetRouteData(httpContext);
					if (routeData != null)
					{
						if (!routeBase.RouteExistingFiles)
						{
							if (!flag2)
							{
								flag = this.IsRouteToExistingFile(httpContext);
							}
							if (flag)
							{
								return null;
							}
						}
						return routeData;
					}
				}
			}
			return null;
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x00037D64 File Offset: 0x00035F64
		private string NormalizeVirtualPath(RequestContext requestContext, string virtualPath)
		{
			string text = Util.GetUrlWithApplicationPath(requestContext.HttpContext, virtualPath);
			if (this.LowercaseUrls || this.AppendTrailingSlash)
			{
				int num = text.IndexOfAny(new char[] { '?', '#' });
				string text2;
				string text3;
				if (num >= 0)
				{
					text2 = text.Substring(0, num);
					text3 = text.Substring(num);
				}
				else
				{
					text2 = text;
					text3 = "";
				}
				if (this.LowercaseUrls)
				{
					text2 = text2.ToLowerInvariant();
				}
				if (this.AppendTrailingSlash && !text2.EndsWith("/"))
				{
					text2 += "/";
				}
				text = text2 + text3;
			}
			return text;
		}

		/// <summary>Returns information about the URL path that is associated with the route, given the specified context and parameter values.</summary>
		/// <param name="requestContext">An object that encapsulates information about the requested route.</param>
		/// <param name="values">An object that contains the parameters for a route.</param>
		/// <returns>An object that contains information about the URL path that is associated with the route.</returns>
		// Token: 0x0600134D RID: 4941 RVA: 0x00037E00 File Offset: 0x00036000
		public VirtualPathData GetVirtualPath(RequestContext requestContext, RouteValueDictionary values)
		{
			requestContext = this.GetRequestContext(requestContext);
			using (this.GetReadLock())
			{
				foreach (RouteBase routeBase in this)
				{
					VirtualPathData virtualPath = routeBase.GetVirtualPath(requestContext, values);
					if (virtualPath != null)
					{
						virtualPath.VirtualPath = this.NormalizeVirtualPath(requestContext, virtualPath.VirtualPath);
						return virtualPath;
					}
				}
			}
			return null;
		}

		/// <summary>Returns information about the URL path that is associated with the named route, given the specified context, route name, and parameter values.</summary>
		/// <param name="requestContext">An object that encapsulates information about the requested route.</param>
		/// <param name="name">The name of the route to use when information about the URL path is retrieved.</param>
		/// <param name="values">An object that contains the parameters for a route.</param>
		/// <returns>An object that contains information about the URL path that is associated with the route.</returns>
		/// <exception cref="T:System.ArgumentException">No route could be found that has the name specified in the <paramref name="name" /> parameter.</exception>
		// Token: 0x0600134E RID: 4942 RVA: 0x00037E90 File Offset: 0x00036090
		public VirtualPathData GetVirtualPath(RequestContext requestContext, string name, RouteValueDictionary values)
		{
			requestContext = this.GetRequestContext(requestContext);
			if (string.IsNullOrEmpty(name))
			{
				return this.GetVirtualPath(requestContext, values);
			}
			RouteBase routeBase;
			bool flag;
			using (this.GetReadLock())
			{
				flag = this._namedMap.TryGetValue(name, out routeBase);
			}
			if (!flag)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentUICulture, SR.GetString("RouteCollection_NameNotFound"), new object[] { name }), "name");
			}
			VirtualPathData virtualPath = routeBase.GetVirtualPath(requestContext, values);
			if (virtualPath != null)
			{
				virtualPath.VirtualPath = this.NormalizeVirtualPath(requestContext, virtualPath.VirtualPath);
				return virtualPath;
			}
			return null;
		}

		/// <summary>Provides an object for managing thread safety when you add or remove elements in the collection.</summary>
		/// <returns>An object that manages thread safety.</returns>
		// Token: 0x0600134F RID: 4943 RVA: 0x00037F38 File Offset: 0x00036138
		public IDisposable GetWriteLock()
		{
			this._rwLock.EnterWriteLock();
			return new RouteCollection.WriteLockDisposable(this._rwLock);
		}

		/// <summary>Defines a URL pattern that should not be checked for matches against routes.</summary>
		/// <param name="url">The URL pattern to be ignored.</param>
		// Token: 0x06001350 RID: 4944 RVA: 0x00037F50 File Offset: 0x00036150
		public void Ignore(string url)
		{
			this.Ignore(url, null);
		}

		/// <summary>Defines a URL pattern that should not be checked for matches against routes if a request URL meets the specified constraints.</summary>
		/// <param name="url">The URL pattern to be ignored.</param>
		/// <param name="constraints">Additional criteria that determine whether a request that matches the URL pattern will be ignored.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="url" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001351 RID: 4945 RVA: 0x00037F5C File Offset: 0x0003615C
		public void Ignore(string url, object constraints)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			RouteCollection.IgnoreRouteInternal ignoreRouteInternal = new RouteCollection.IgnoreRouteInternal(url)
			{
				Constraints = new RouteValueDictionary(constraints)
			};
			base.Add(ignoreRouteInternal);
		}

		/// <summary>Inserts the specified route into the <see cref="T:System.Web.Routing.RouteCollection" /> object at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="item" /> is inserted.</param>
		/// <param name="item">The route to insert.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="item" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="item" /> is already in the collection.</exception>
		// Token: 0x06001352 RID: 4946 RVA: 0x00037F94 File Offset: 0x00036194
		protected override void InsertItem(int index, RouteBase item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (base.Contains(item))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("RouteCollection_DuplicateEntry"), new object[0]), "item");
			}
			base.InsertItem(index, item);
		}

		/// <summary>Removes the route from the <see cref="T:System.Web.Routing.RouteCollection" /> object at the specified index.</summary>
		/// <param name="index">The zero-based index of the route to remove.</param>
		// Token: 0x06001353 RID: 4947 RVA: 0x00037FE5 File Offset: 0x000361E5
		protected override void RemoveItem(int index)
		{
			this.RemoveRouteName(index);
			base.RemoveItem(index);
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x00037FF8 File Offset: 0x000361F8
		private void RemoveRouteName(int index)
		{
			RouteBase routeBase = base[index];
			foreach (KeyValuePair<string, RouteBase> keyValuePair in this._namedMap)
			{
				if (keyValuePair.Value == routeBase)
				{
					this._namedMap.Remove(keyValuePair.Key);
					break;
				}
			}
		}

		/// <summary>Replaces the route at the specified index.</summary>
		/// <param name="index">The zero-based index of the route to replace.</param>
		/// <param name="item">The route to add at the specified index.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="item" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="item" /> is already in the collection.</exception>
		// Token: 0x06001355 RID: 4949 RVA: 0x0003806C File Offset: 0x0003626C
		protected override void SetItem(int index, RouteBase item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (base.Contains(item))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("RouteCollection_DuplicateEntry"), new object[0]), "item");
			}
			this.RemoveRouteName(index);
			base.SetItem(index, item);
		}

		// Token: 0x040014D1 RID: 5329
		private Dictionary<string, RouteBase> _namedMap = new Dictionary<string, RouteBase>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x040014D2 RID: 5330
		private VirtualPathProvider _vpp;

		// Token: 0x040014D3 RID: 5331
		private ReaderWriterLockSlim _rwLock = new ReaderWriterLockSlim();

		// Token: 0x02000908 RID: 2312
		private class ReadLockDisposable : IDisposable
		{
			// Token: 0x060068D9 RID: 26841 RVA: 0x001759D8 File Offset: 0x00173BD8
			public ReadLockDisposable(ReaderWriterLockSlim rwLock)
			{
				this._rwLock = rwLock;
			}

			// Token: 0x060068DA RID: 26842 RVA: 0x001759E7 File Offset: 0x00173BE7
			void IDisposable.Dispose()
			{
				this._rwLock.ExitReadLock();
			}

			// Token: 0x04003711 RID: 14097
			private ReaderWriterLockSlim _rwLock;
		}

		// Token: 0x02000909 RID: 2313
		private class WriteLockDisposable : IDisposable
		{
			// Token: 0x060068DB RID: 26843 RVA: 0x001759F4 File Offset: 0x00173BF4
			public WriteLockDisposable(ReaderWriterLockSlim rwLock)
			{
				this._rwLock = rwLock;
			}

			// Token: 0x060068DC RID: 26844 RVA: 0x00175A03 File Offset: 0x00173C03
			void IDisposable.Dispose()
			{
				this._rwLock.ExitWriteLock();
			}

			// Token: 0x04003712 RID: 14098
			private ReaderWriterLockSlim _rwLock;
		}

		// Token: 0x0200090A RID: 2314
		private sealed class IgnoreRouteInternal : Route
		{
			// Token: 0x060068DD RID: 26845 RVA: 0x00175A10 File Offset: 0x00173C10
			public IgnoreRouteInternal(string url)
				: base(url, new StopRoutingHandler())
			{
			}

			// Token: 0x060068DE RID: 26846 RVA: 0x0000298D File Offset: 0x00000B8D
			public override VirtualPathData GetVirtualPath(RequestContext requestContext, RouteValueDictionary routeValues)
			{
				return null;
			}
		}
	}
}
