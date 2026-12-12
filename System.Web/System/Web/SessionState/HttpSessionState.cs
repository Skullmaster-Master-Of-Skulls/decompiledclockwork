using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.SessionState
{
	/// <summary>Provides access to session-state values as well as session-level settings and lifetime management methods.</summary>
	// Token: 0x0200012C RID: 300
	public sealed class HttpSessionState : ICollection, IEnumerable
	{
		// Token: 0x060011EB RID: 4587 RVA: 0x00032160 File Offset: 0x00030360
		internal HttpSessionState(IHttpSessionState container)
		{
			this._container = container;
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x060011EC RID: 4588 RVA: 0x0003216F File Offset: 0x0003036F
		internal IHttpSessionState Container
		{
			get
			{
				return this._container;
			}
		}

		/// <summary>Gets the unique identifier for the session.</summary>
		/// <returns>The unique session identifier.</returns>
		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x060011ED RID: 4589 RVA: 0x00032177 File Offset: 0x00030377
		public string SessionID
		{
			get
			{
				return this._container.SessionID;
			}
		}

		/// <summary>Gets and sets the amount of time, in minutes, allowed between requests before the session-state provider terminates the session.</summary>
		/// <returns>The time-out period, in minutes.</returns>
		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x060011EE RID: 4590 RVA: 0x00032184 File Offset: 0x00030384
		// (set) Token: 0x060011EF RID: 4591 RVA: 0x00032191 File Offset: 0x00030391
		public int Timeout
		{
			get
			{
				return this._container.Timeout;
			}
			set
			{
				this._container.Timeout = value;
			}
		}

		/// <summary>Gets a value indicating whether the session was created with the current request.</summary>
		/// <returns>
		///     <see langword="true" /> if the session was created with the current request; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x060011F0 RID: 4592 RVA: 0x0003219F File Offset: 0x0003039F
		public bool IsNewSession
		{
			get
			{
				return this._container.IsNewSession;
			}
		}

		/// <summary>Gets the current session-state mode.</summary>
		/// <returns>One of the <see cref="T:System.Web.SessionState.SessionStateMode" /> values.</returns>
		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x060011F1 RID: 4593 RVA: 0x000321AC File Offset: 0x000303AC
		public SessionStateMode Mode
		{
			get
			{
				return this._container.Mode;
			}
		}

		/// <summary>Gets a value indicating whether the session ID is embedded in the URL or stored in an HTTP cookie.</summary>
		/// <returns>
		///     <see langword="true" /> if the session is embedded in the URL; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x060011F2 RID: 4594 RVA: 0x000321B9 File Offset: 0x000303B9
		public bool IsCookieless
		{
			get
			{
				return this._container.IsCookieless;
			}
		}

		/// <summary>Gets a value that indicates whether the application is configured for cookieless sessions.</summary>
		/// <returns>One of the <see cref="T:System.Web.HttpCookieMode" /> values that indicate whether the application is configured for cookieless sessions. The default is <see cref="F:System.Web.HttpCookieMode.UseCookies" />.</returns>
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060011F3 RID: 4595 RVA: 0x000321C6 File Offset: 0x000303C6
		public HttpCookieMode CookieMode
		{
			get
			{
				return this._container.CookieMode;
			}
		}

		/// <summary>Cancels the current session.</summary>
		// Token: 0x060011F4 RID: 4596 RVA: 0x000321D3 File Offset: 0x000303D3
		public void Abandon()
		{
			this._container.Abandon();
		}

		/// <summary>Gets or sets the locale identifier (LCID) of the current session.</summary>
		/// <returns>A <see cref="T:System.Globalization.CultureInfo" /> instance that specifies the culture of the current session.</returns>
		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060011F5 RID: 4597 RVA: 0x000321E0 File Offset: 0x000303E0
		// (set) Token: 0x060011F6 RID: 4598 RVA: 0x000321ED File Offset: 0x000303ED
		public int LCID
		{
			get
			{
				return this._container.LCID;
			}
			set
			{
				this._container.LCID = value;
			}
		}

		/// <summary>Gets or sets the character-set identifier for the current session.</summary>
		/// <returns>The character-set identifier for the current session.</returns>
		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x000321FB File Offset: 0x000303FB
		// (set) Token: 0x060011F8 RID: 4600 RVA: 0x00032208 File Offset: 0x00030408
		public int CodePage
		{
			get
			{
				return this._container.CodePage;
			}
			set
			{
				this._container.CodePage = value;
			}
		}

		/// <summary>Gets a reference to the current session-state object.</summary>
		/// <returns>The current <see cref="T:System.Web.SessionState.HttpSessionState" />.</returns>
		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x00004335 File Offset: 0x00002535
		public HttpSessionState Contents
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets a collection of objects declared by <see langword="&lt;object Runat=&quot;Server&quot; Scope=&quot;Session&quot;/&gt;" /> tags within the ASP.NET application file Global.asax.</summary>
		/// <returns>An <see cref="T:System.Web.HttpStaticObjectsCollection" /> containing objects declared in the Global.asax file.</returns>
		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060011FA RID: 4602 RVA: 0x00032216 File Offset: 0x00030416
		public HttpStaticObjectsCollection StaticObjects
		{
			get
			{
				return this._container.StaticObjects;
			}
		}

		/// <summary>Gets or sets a session value by name.</summary>
		/// <param name="name">The key name of the session value. </param>
		/// <returns>The session-state value with the specified name, or <see langword="null" /> if the item does not exist.</returns>
		// Token: 0x170005A0 RID: 1440
		public object this[string name]
		{
			get
			{
				return this._container[name];
			}
			set
			{
				this._container[name] = value;
			}
		}

		/// <summary>Gets or sets a session value by numerical index.</summary>
		/// <param name="index">The numerical index of the session value. </param>
		/// <returns>The session-state value stored at the specified index, or <see langword="null" /> if the item does not exist.</returns>
		// Token: 0x170005A1 RID: 1441
		public object this[int index]
		{
			get
			{
				return this._container[index];
			}
			set
			{
				this._container[index] = value;
			}
		}

		/// <summary>Adds a new item to the session-state collection.</summary>
		/// <param name="name">The name of the item to add to the session-state collection. </param>
		/// <param name="value">The value of the item to add to the session-state collection. </param>
		// Token: 0x060011FF RID: 4607 RVA: 0x00032231 File Offset: 0x00030431
		public void Add(string name, object value)
		{
			this._container[name] = value;
		}

		/// <summary>Deletes an item from the session-state collection.</summary>
		/// <param name="name">The name of the item to delete from the session-state collection. </param>
		// Token: 0x06001200 RID: 4608 RVA: 0x0003225D File Offset: 0x0003045D
		public void Remove(string name)
		{
			this._container.Remove(name);
		}

		/// <summary>Deletes an item at a specified index from the session-state collection.</summary>
		/// <param name="index">The index of the item to remove from the session-state collection. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.- or -
		///         <paramref name="index" /> is equal to or greater than <see cref="P:System.Web.SessionState.HttpSessionState.Count" />.</exception>
		// Token: 0x06001201 RID: 4609 RVA: 0x0003226B File Offset: 0x0003046B
		public void RemoveAt(int index)
		{
			this._container.RemoveAt(index);
		}

		/// <summary>Removes all keys and values from the session-state collection.</summary>
		// Token: 0x06001202 RID: 4610 RVA: 0x00032279 File Offset: 0x00030479
		public void Clear()
		{
			this._container.Clear();
		}

		/// <summary>Removes all keys and values from the session-state collection.</summary>
		// Token: 0x06001203 RID: 4611 RVA: 0x00032286 File Offset: 0x00030486
		public void RemoveAll()
		{
			this.Clear();
		}

		/// <summary>Gets the number of items in the session-state collection.</summary>
		/// <returns>The number of items in the collection.</returns>
		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001204 RID: 4612 RVA: 0x0003228E File Offset: 0x0003048E
		public int Count
		{
			get
			{
				return this._container.Count;
			}
		}

		/// <summary>Gets a collection of the keys for all values stored in the session-state collection.</summary>
		/// <returns>The <see cref="T:System.Collections.Specialized.NameObjectCollectionBase.KeysCollection" /> that contains all the session keys.</returns>
		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001205 RID: 4613 RVA: 0x0003229B File Offset: 0x0003049B
		public NameObjectCollectionBase.KeysCollection Keys
		{
			get
			{
				return this._container.Keys;
			}
		}

		/// <summary>Returns an enumerator that can be used to read all the session-state variable names in the current session.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can iterate through the variable names in the session-state collection.</returns>
		// Token: 0x06001206 RID: 4614 RVA: 0x000322A8 File Offset: 0x000304A8
		public IEnumerator GetEnumerator()
		{
			return this._container.GetEnumerator();
		}

		/// <summary>Copies the collection of session-state values to a one-dimensional array, starting at the specified index in the array.</summary>
		/// <param name="array">The <see cref="T:System.Array" /> that receives the session values. </param>
		/// <param name="index">The zero-based index in <paramref name="array" /> from which copying starts. </param>
		// Token: 0x06001207 RID: 4615 RVA: 0x000322B5 File Offset: 0x000304B5
		public void CopyTo(Array array, int index)
		{
			this._container.CopyTo(array, index);
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection of session-state values.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001208 RID: 4616 RVA: 0x000322C4 File Offset: 0x000304C4
		public object SyncRoot
		{
			get
			{
				return this._container.SyncRoot;
			}
		}

		/// <summary>Gets a value indicating whether the session is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the session is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001209 RID: 4617 RVA: 0x000322D1 File Offset: 0x000304D1
		public bool IsReadOnly
		{
			get
			{
				return this._container.IsReadOnly;
			}
		}

		/// <summary>Gets a value indicating whether access to the collection of session-state values is synchronized (thread safe).</summary>
		/// <returns>
		///     <see langword="true" /> if access to the collection is synchronized (thread safe); otherwise, <see langword="false" />.</returns>
		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x000322DE File Offset: 0x000304DE
		public bool IsSynchronized
		{
			get
			{
				return this._container.IsSynchronized;
			}
		}

		// Token: 0x0400141C RID: 5148
		private IHttpSessionState _container;
	}
}
