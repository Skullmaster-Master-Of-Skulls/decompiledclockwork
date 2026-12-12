using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http
{
	/// <summary>A collection of <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instances.</summary>
	// Token: 0x020000DE RID: 222
	public class HttpRouteCollection : ICollection<IHttpRoute>, IEnumerable<IHttpRoute>, IEnumerable, IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.HttpRouteCollection" /> class.</summary>
		// Token: 0x0600055E RID: 1374 RVA: 0x000116AB File Offset: 0x0000F8AB
		public HttpRouteCollection()
			: this("/")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.HttpRouteCollection" /> class.</summary>
		/// <param name="virtualPathRoot">The virtual path root.</param>
		// Token: 0x0600055F RID: 1375 RVA: 0x000116B8 File Offset: 0x0000F8B8
		public HttpRouteCollection(string virtualPathRoot)
		{
			if (virtualPathRoot == null)
			{
				throw Error.ArgumentNull("virtualPathRoot");
			}
			Uri uri = new Uri(HttpRouteCollection._referenceBaseAddress, virtualPathRoot);
			this._virtualPathRoot = "/" + uri.GetComponents(UriComponents.Path, UriFormat.Unescaped);
		}

		/// <summary>Gets the virtual path root.</summary>
		/// <returns>The virtual path root.</returns>
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00011719 File Offset: 0x0000F919
		public virtual string VirtualPathRoot
		{
			get
			{
				return this._virtualPathRoot;
			}
		}

		/// <summary>Gets the number of items in the collection.</summary>
		/// <returns>The number of items in the collection.</returns>
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x00011721 File Offset: 0x0000F921
		public virtual int Count
		{
			get
			{
				return this._collection.Count;
			}
		}

		/// <summary>Gets a value indicating whether the collection is read-only.</summary>
		/// <returns>true if the collection is read-only; otherwise, false.</returns>
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x0001172E File Offset: 0x0000F92E
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <returns>The  <see cref="T:System.Web.Http.Routing.IHttpRoute" /> at the specified index.</returns>
		/// <param name="index">The index.</param>
		// Token: 0x170001F6 RID: 502
		public virtual IHttpRoute this[int index]
		{
			get
			{
				return this._collection[index];
			}
		}

		/// <summary>Gets or sets the element with the specified route name.</summary>
		/// <returns>The  <see cref="T:System.Web.Http.Routing.IHttpRoute" /> at the specified index.</returns>
		/// <param name="name">The route name.</param>
		// Token: 0x170001F7 RID: 503
		public virtual IHttpRoute this[string name]
		{
			get
			{
				return this._dictionary[name];
			}
		}

		/// <summary>Gets the route data for a specified HTTP request.</summary>
		/// <returns>An<see cref="T:System.Web.Http.Routing.IHttpRouteData" /> instance that represents the route data.</returns>
		/// <param name="request">The HTTP request.</param>
		// Token: 0x06000565 RID: 1381 RVA: 0x00011750 File Offset: 0x0000F950
		public virtual IHttpRouteData GetRouteData(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			for (int i = 0; i < this._collection.Count; i++)
			{
				string virtualPathRoot = this.GetVirtualPathRoot(request.GetRequestContext());
				IHttpRouteData routeData = this._collection[i].GetRouteData(virtualPathRoot, request);
				if (routeData != null)
				{
					return routeData;
				}
			}
			return null;
		}

		/// <summary>Gets a virtual path.</summary>
		/// <returns>An <see cref="T:System.Web.Http.Routing.IHttpVirtualPathData" /> instance that represents the virtual path.</returns>
		/// <param name="request">The HTTP request.</param>
		/// <param name="name">The route name.</param>
		/// <param name="values">The route values.</param>
		// Token: 0x06000566 RID: 1382 RVA: 0x000117A8 File Offset: 0x0000F9A8
		public virtual IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, string name, IDictionary<string, object> values)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			IHttpRoute httpRoute;
			if (!this._dictionary.TryGetValue(name, out httpRoute))
			{
				throw Error.Argument("name", SRResources.RouteCollection_NameNotFound, new object[] { name });
			}
			IHttpVirtualPathData virtualPath = httpRoute.GetVirtualPath(request, values);
			if (virtualPath == null)
			{
				return null;
			}
			string text = this.GetVirtualPathRoot(request.GetRequestContext());
			if (!text.EndsWith("/", StringComparison.Ordinal))
			{
				text += "/";
			}
			return new HttpVirtualPathData(virtualPath.Route, text + virtualPath.VirtualPath);
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00011849 File Offset: 0x0000FA49
		private string GetVirtualPathRoot(HttpRequestContext requestContext)
		{
			if (requestContext != null)
			{
				return requestContext.VirtualPathRoot ?? string.Empty;
			}
			return this._virtualPathRoot;
		}

		/// <summary>Creates an <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance.</summary>
		/// <returns>The new <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance.</returns>
		/// <param name="routeTemplate">The route template.</param>
		/// <param name="defaults">An object that contains the default route parameters.</param>
		/// <param name="constraints">An object that contains the route constraints.</param>
		// Token: 0x06000568 RID: 1384 RVA: 0x00011864 File Offset: 0x0000FA64
		public IHttpRoute CreateRoute(string routeTemplate, object defaults, object constraints)
		{
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			return this.CreateRoute(routeTemplate, new HttpRouteValueDictionary(defaults), new HttpRouteValueDictionary(constraints), dictionary, null);
		}

		/// <summary>Creates an <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance.</summary>
		/// <returns>The new <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance.</returns>
		/// <param name="routeTemplate">The route template.</param>
		/// <param name="defaults">An object that contains the default route parameters.</param>
		/// <param name="constraints">An object that contains the route constraints.</param>
		/// <param name="dataTokens">The route data tokens.</param>
		// Token: 0x06000569 RID: 1385 RVA: 0x0001188C File Offset: 0x0000FA8C
		public IHttpRoute CreateRoute(string routeTemplate, IDictionary<string, object> defaults, IDictionary<string, object> constraints, IDictionary<string, object> dataTokens)
		{
			return this.CreateRoute(routeTemplate, defaults, constraints, dataTokens, null);
		}

		/// <summary>Creates an <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance.</summary>
		/// <returns>The new <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance.</returns>
		/// <param name="routeTemplate">The route template.</param>
		/// <param name="defaults">An object that contains the default route parameters.</param>
		/// <param name="constraints">An object that contains the route constraints.</param>
		/// <param name="dataTokens">The route data tokens.</param>
		/// <param name="handler">The message handler for the route.</param>
		// Token: 0x0600056A RID: 1386 RVA: 0x0001189C File Offset: 0x0000FA9C
		public virtual IHttpRoute CreateRoute(string routeTemplate, IDictionary<string, object> defaults, IDictionary<string, object> constraints, IDictionary<string, object> dataTokens, HttpMessageHandler handler)
		{
			HttpRouteValueDictionary httpRouteValueDictionary = new HttpRouteValueDictionary(defaults);
			HttpRouteValueDictionary httpRouteValueDictionary2 = new HttpRouteValueDictionary(constraints);
			HttpRouteValueDictionary httpRouteValueDictionary3 = new HttpRouteValueDictionary(dataTokens);
			foreach (KeyValuePair<string, object> keyValuePair in httpRouteValueDictionary2)
			{
				this.ValidateConstraint(routeTemplate, keyValuePair.Key, keyValuePair.Value);
			}
			return new HttpRoute(routeTemplate, httpRouteValueDictionary, httpRouteValueDictionary2, httpRouteValueDictionary3, handler);
		}

		/// <summary>Validates that a constraint is valid for an <see cref="T:System.Web.Http.Routing.IHttpRoute" /> created by a call to the <see cref="M:System.Web.Http.HttpRouteCollection.CreateRoute(System.String,System.Collections.Generic.IDictionary{System.String,System.Object},System.Collections.Generic.IDictionary{System.String,System.Object},System.Collections.Generic.IDictionary{System.String,System.Object},System.Net.Http.HttpMessageHandler)" /> method.</summary>
		/// <param name="routeTemplate">The route template.</param>
		/// <param name="name">The constraint name.</param>
		/// <param name="constraint">The constraint object.</param>
		// Token: 0x0600056B RID: 1387 RVA: 0x0001191C File Offset: 0x0000FB1C
		protected virtual void ValidateConstraint(string routeTemplate, string name, object constraint)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			if (constraint == null)
			{
				throw Error.ArgumentNull("constraint");
			}
			HttpRoute.ValidateConstraint(routeTemplate, name, constraint);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00011944 File Offset: 0x0000FB44
		void ICollection<IHttpRoute>.Add(IHttpRoute route)
		{
			throw Error.NotSupported(SRResources.Route_AddRemoveWithNoKeyNotSupported, new object[] { typeof(HttpRouteCollection).Name });
		}

		/// <summary>Adds an <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance to the collection.</summary>
		/// <param name="name">The name of the route.</param>
		/// <param name="route">The <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance to add to the collection.</param>
		// Token: 0x0600056D RID: 1389 RVA: 0x00011975 File Offset: 0x0000FB75
		public virtual void Add(string name, IHttpRoute route)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			if (route == null)
			{
				throw Error.ArgumentNull("route");
			}
			this._dictionary.Add(name, route);
			this._collection.Add(route);
		}

		/// <summary>Removes all items from  the collection.</summary>
		// Token: 0x0600056E RID: 1390 RVA: 0x000119AC File Offset: 0x0000FBAC
		public virtual void Clear()
		{
			this._dictionary.Clear();
			this._collection.Clear();
		}

		/// <summary>Determines whether the collection contains a specific <see cref="T:System.Web.Http.Routing.IHttpRoute" />.</summary>
		/// <returns>true if the <see cref="T:System.Web.Http.Routing.IHttpRoute" /> is found in the collection; otherwise, false.</returns>
		/// <param name="item">The object to locate in the collection.</param>
		// Token: 0x0600056F RID: 1391 RVA: 0x000119C4 File Offset: 0x0000FBC4
		public virtual bool Contains(IHttpRoute item)
		{
			if (item == null)
			{
				throw Error.ArgumentNull("item");
			}
			return this._collection.Contains(item);
		}

		/// <summary>Determines whether the collection contains an element with the specified key.</summary>
		/// <returns>true if the collection contains an element with the key; otherwise, false.</returns>
		/// <param name="name">The key to locate in the collection.</param>
		// Token: 0x06000570 RID: 1392 RVA: 0x000119E0 File Offset: 0x0000FBE0
		public virtual bool ContainsKey(string name)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			return this._dictionary.ContainsKey(name);
		}

		/// <summary>Copies the route names and <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instances of the collection to an array, starting at a particular array index.</summary>
		/// <param name="array">The array that is the destination of the elements copied from the collection.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x06000571 RID: 1393 RVA: 0x000119FC File Offset: 0x0000FBFC
		public virtual void CopyTo(IHttpRoute[] array, int arrayIndex)
		{
			this._collection.CopyTo(array, arrayIndex);
		}

		/// <summary>Copies the <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instances of the collection to an array, starting at a particular array index.</summary>
		/// <param name="array">The array that is the destination of the elements copied from the collection.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x06000572 RID: 1394 RVA: 0x00011A0B File Offset: 0x0000FC0B
		public virtual void CopyTo(KeyValuePair<string, IHttpRoute>[] array, int arrayIndex)
		{
			this._dictionary.CopyTo(array, arrayIndex);
		}

		/// <summary>Inserts an <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance into the collection.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="name">The route name.</param>
		/// <param name="value">The <see cref="T:System.Web.Http.Routing.IHttpRoute" /> to insert. The value cannot be null.</param>
		// Token: 0x06000573 RID: 1395 RVA: 0x00011A1C File Offset: 0x0000FC1C
		public virtual void Insert(int index, string name, IHttpRoute value)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			if (value == null)
			{
				throw Error.ArgumentNull("value");
			}
			if (this._collection[index] != null)
			{
				this._dictionary.Add(name, value);
				this._collection.Insert(index, value);
			}
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00011A70 File Offset: 0x0000FC70
		bool ICollection<IHttpRoute>.Remove(IHttpRoute route)
		{
			throw Error.NotSupported(SRResources.Route_AddRemoveWithNoKeyNotSupported, new object[] { typeof(HttpRouteCollection).Name });
		}

		/// <summary>Removes an <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance from the collection.</summary>
		/// <returns>true if the element is successfully removed; otherwise, false. This method also returns false if <paramref name="name" /> was not found in the collection.</returns>
		/// <param name="name">The name of the route to remove.</param>
		// Token: 0x06000575 RID: 1397 RVA: 0x00011AA4 File Offset: 0x0000FCA4
		public virtual bool Remove(string name)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			IHttpRoute httpRoute;
			if (this._dictionary.TryGetValue(name, out httpRoute))
			{
				bool flag = this._dictionary.Remove(name);
				this._collection.Remove(httpRoute);
				return flag;
			}
			return false;
		}

		/// <summary>Returns an enumerator that iterates through the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerator`1" /> that can be used to iterate through the collection.</returns>
		// Token: 0x06000576 RID: 1398 RVA: 0x00011AEC File Offset: 0x0000FCEC
		public virtual IEnumerator<IHttpRoute> GetEnumerator()
		{
			return this._collection.GetEnumerator();
		}

		/// <summary>Returns an enumerator that iterates through the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.</returns>
		// Token: 0x06000577 RID: 1399 RVA: 0x00011AFE File Offset: 0x0000FCFE
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.OnGetEnumerator();
		}

		/// <summary>Called internally to get the enumerator for the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x06000578 RID: 1400 RVA: 0x00011B06 File Offset: 0x0000FD06
		protected virtual IEnumerator OnGetEnumerator()
		{
			return this._collection.GetEnumerator();
		}

		/// <summary>Gets the <see cref="T:System.Web.Http.Routing.IHttpRoute" /> with the specified route name.</summary>
		/// <returns>true if the collection contains an element with the specified name; otherwise, false.</returns>
		/// <param name="name">The route name.</param>
		/// <param name="route">When this method returns, contains the <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance, if the route name is found; otherwise, null. This parameter is passed uninitialized.</param>
		// Token: 0x06000579 RID: 1401 RVA: 0x00011B18 File Offset: 0x0000FD18
		public virtual bool TryGetValue(string name, out IHttpRoute route)
		{
			return this._dictionary.TryGetValue(name, out route);
		}

		/// <summary>Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.</summary>
		// Token: 0x0600057A RID: 1402 RVA: 0x00011B27 File Offset: 0x0000FD27
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>Releases the unmanaged resources that are used by the object and, optionally, releases the managed resources.</summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		// Token: 0x0600057B RID: 1403 RVA: 0x00011B38 File Offset: 0x0000FD38
		protected virtual void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				if (disposing)
				{
					HashSet<IDisposable> hashSet = new HashSet<IDisposable>();
					foreach (IHttpRoute httpRoute in this)
					{
						if (httpRoute.Handler != null)
						{
							hashSet.Add(httpRoute.Handler);
						}
					}
					foreach (IDisposable disposable in hashSet)
					{
						disposable.Dispose();
					}
				}
				this._disposed = true;
			}
		}

		// Token: 0x0400018E RID: 398
		private static readonly Uri _referenceBaseAddress = new Uri("http://localhost");

		// Token: 0x0400018F RID: 399
		private readonly string _virtualPathRoot;

		// Token: 0x04000190 RID: 400
		private readonly List<IHttpRoute> _collection = new List<IHttpRoute>();

		// Token: 0x04000191 RID: 401
		private readonly IDictionary<string, IHttpRoute> _dictionary = new Dictionary<string, IHttpRoute>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000192 RID: 402
		private bool _disposed;
	}
}
