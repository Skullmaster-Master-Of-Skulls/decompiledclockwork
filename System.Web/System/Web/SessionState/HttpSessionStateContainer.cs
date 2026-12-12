using System;
using System.Collections;
using System.Collections.Specialized;
using System.Text;
using System.Threading;

namespace System.Web.SessionState
{
	/// <summary>Contains session-state values as well as session-level settings for the current request.</summary>
	// Token: 0x0200012E RID: 302
	public class HttpSessionStateContainer : IHttpSessionState
	{
		/// <summary>Creates a new <see cref="T:System.Web.SessionState.HttpSessionStateContainer" /> object and initializes it with the specified settings and values.</summary>
		/// <param name="id">A session identifier for the new session. If <see langword="null" />, an <see cref="T:System.ArgumentException" /> is thrown.</param>
		/// <param name="sessionItems">An <see cref="T:System.Web.SessionState.ISessionStateItemCollection" /> that contains the session values for the new session-state provider.</param>
		/// <param name="staticObjects">An <see cref="T:System.Web.HttpStaticObjectsCollection" /> that specifies the objects declared by <see langword="&lt;object Runat=&quot;Server&quot; Scope=&quot;Session&quot;/&gt;" /> tags within the ASP.NET application file Global.asax.</param>
		/// <param name="timeout">The amount of time, in minutes, allowed between requests before the session-state provider terminates the session.</param>
		/// <param name="newSession">
		///       <see langword="true" /> to indicate the session was created with the current request; otherwise, <see langword="false" />. </param>
		/// <param name="cookieMode">The <see cref="P:System.Web.SessionState.HttpSessionStateContainer.CookieMode" /> for the new session-state provider.</param>
		/// <param name="mode">One of the <see cref="T:System.Web.SessionState.SessionStateMode" /> values that specifies the current session-state mode. </param>
		/// <param name="isReadonly">
		///       <see langword="true" /> to indicate the session is read-only; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="id" /> is <see langword="null" />.</exception>
		// Token: 0x0600120B RID: 4619 RVA: 0x000322EC File Offset: 0x000304EC
		public HttpSessionStateContainer(string id, ISessionStateItemCollection sessionItems, HttpStaticObjectsCollection staticObjects, int timeout, bool newSession, HttpCookieMode cookieMode, SessionStateMode mode, bool isReadonly)
			: this(null, id, sessionItems, staticObjects, timeout, newSession, cookieMode, mode, isReadonly)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x0003231C File Offset: 0x0003051C
		internal HttpSessionStateContainer(SessionStateModule stateModule, string id, ISessionStateItemCollection sessionItems, HttpStaticObjectsCollection staticObjects, int timeout, bool newSession, HttpCookieMode cookieMode, SessionStateMode mode, bool isReadonly)
		{
			this._stateModule = stateModule;
			this._id = id;
			this._sessionItems = sessionItems;
			this._staticObjects = staticObjects;
			this._timeout = timeout;
			this._newSession = newSession;
			this._cookieMode = cookieMode;
			this._mode = mode;
			this._isReadonly = isReadonly;
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x000030B5 File Offset: 0x000012B5
		internal HttpSessionStateContainer()
		{
		}

		/// <summary>Gets the unique identifier for the session.</summary>
		/// <returns>The unique session identifier.</returns>
		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x0600120E RID: 4622 RVA: 0x00032374 File Offset: 0x00030574
		public string SessionID
		{
			get
			{
				if (this._id == null)
				{
					this._id = this._stateModule.DelayedGetSessionId();
				}
				return this._id;
			}
		}

		/// <summary>Gets and sets the amount of time, in minutes, allowed between requests before the session-state provider terminates the session.</summary>
		/// <returns>The time-out period, in minutes.</returns>
		/// <exception cref="T:System.ArgumentException">An attempt was made to set the <see cref="P:System.Web.SessionState.HttpSessionStateContainer.Timeout" /> value to an integer value less than 1.- or -An attempt was made to set the <see cref="P:System.Web.SessionState.HttpSessionStateContainer.Timeout" /> value to an integer value greater than the maximum allowed when <see cref="P:System.Web.SessionState.HttpSessionState.Mode" /> is set to <see cref="F:System.Web.SessionState.SessionStateMode.InProc" /> or <see cref="F:System.Web.SessionState.SessionStateMode.StateServer" />. The maximum allowed is 525,600 (one year). </exception>
		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x0600120F RID: 4623 RVA: 0x00032395 File Offset: 0x00030595
		// (set) Token: 0x06001210 RID: 4624 RVA: 0x000323A0 File Offset: 0x000305A0
		public int Timeout
		{
			get
			{
				return this._timeout;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentException(SR.GetString("Timeout_must_be_positive"));
				}
				if (value > 525600 && (this.Mode == SessionStateMode.InProc || this.Mode == SessionStateMode.StateServer))
				{
					throw new ArgumentException(SR.GetString("Invalid_cache_based_session_timeout"));
				}
				this._timeout = value;
			}
		}

		/// <summary>Gets a value indicating whether the session was created with the current request.</summary>
		/// <returns>
		///     <see langword="true" /> if the session was created with the current request; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06001211 RID: 4625 RVA: 0x000323F2 File Offset: 0x000305F2
		public bool IsNewSession
		{
			get
			{
				return this._newSession;
			}
		}

		/// <summary>Gets the current session-state mode.</summary>
		/// <returns>One of the <see cref="T:System.Web.SessionState.SessionStateMode" /> values.</returns>
		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06001212 RID: 4626 RVA: 0x000323FA File Offset: 0x000305FA
		public SessionStateMode Mode
		{
			get
			{
				return this._mode;
			}
		}

		/// <summary>Gets a value indicating whether the session ID is embedded in the URL or stored in an HTTP cookie.</summary>
		/// <returns>
		///     <see langword="true" /> if the session is embedded in the URL; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x00032402 File Offset: 0x00030602
		public bool IsCookieless
		{
			get
			{
				if (this._stateModule != null)
				{
					return this._stateModule.SessionIDManagerUseCookieless;
				}
				return this.CookieMode == HttpCookieMode.UseUri;
			}
		}

		/// <summary>Gets a value that indicates whether the application is configured for cookieless sessions.</summary>
		/// <returns>One of the <see cref="T:System.Web.HttpCookieMode" /> values that indicates whether the application is configured for cookieless sessions. The default is <see cref="F:System.Web.HttpCookieMode.UseCookies" />.</returns>
		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06001214 RID: 4628 RVA: 0x00032421 File Offset: 0x00030621
		public HttpCookieMode CookieMode
		{
			get
			{
				return this._cookieMode;
			}
		}

		/// <summary>Marks the current session as abandoned.</summary>
		// Token: 0x06001215 RID: 4629 RVA: 0x00032429 File Offset: 0x00030629
		public void Abandon()
		{
			this._abandon = true;
		}

		/// <summary>Gets or sets the locale identifier (LCID) of the current session.</summary>
		/// <returns>A <see cref="T:System.Globalization.CultureInfo" /> instance that specifies the culture of the current session.</returns>
		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06001216 RID: 4630 RVA: 0x00032432 File Offset: 0x00030632
		// (set) Token: 0x06001217 RID: 4631 RVA: 0x00032443 File Offset: 0x00030643
		public int LCID
		{
			get
			{
				return Thread.CurrentThread.CurrentCulture.LCID;
			}
			set
			{
				Thread.CurrentThread.CurrentCulture = HttpServerUtility.CreateReadOnlyCultureInfo(value);
			}
		}

		/// <summary>Gets or sets the character-set identifier for the current session.</summary>
		/// <returns>The character-set identifier for the current session.</returns>
		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06001218 RID: 4632 RVA: 0x00032455 File Offset: 0x00030655
		// (set) Token: 0x06001219 RID: 4633 RVA: 0x0003247D File Offset: 0x0003067D
		public int CodePage
		{
			get
			{
				if (HttpContext.Current != null)
				{
					return HttpContext.Current.Response.ContentEncoding.CodePage;
				}
				return Encoding.Default.CodePage;
			}
			set
			{
				if (HttpContext.Current != null)
				{
					HttpContext.Current.Response.ContentEncoding = Encoding.GetEncoding(value);
				}
			}
		}

		/// <summary>Gets a value indicating whether the current session has been abandoned.</summary>
		/// <returns>
		///     <see langword="true" /> if the current session has been abandoned; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x0600121A RID: 4634 RVA: 0x0003249B File Offset: 0x0003069B
		public bool IsAbandoned
		{
			get
			{
				return this._abandon;
			}
		}

		/// <summary>Gets a collection of objects declared by <see langword="&lt;object Runat=&quot;Server&quot; Scope=&quot;Session&quot;/&gt;" /> tags within the ASP.NET application file Global.asax.</summary>
		/// <returns>An <see cref="T:System.Web.HttpStaticObjectsCollection" /> containing objects declared in the Global.asax file.</returns>
		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x0600121B RID: 4635 RVA: 0x000324A3 File Offset: 0x000306A3
		public HttpStaticObjectsCollection StaticObjects
		{
			get
			{
				return this._staticObjects;
			}
		}

		/// <summary>Gets or sets a session value by name.</summary>
		/// <param name="name">The key name of the session value. </param>
		/// <returns>The session-state value with the specified name.</returns>
		// Token: 0x170005B1 RID: 1457
		public object this[string name]
		{
			get
			{
				return this._sessionItems[name];
			}
			set
			{
				this._sessionItems[name] = value;
			}
		}

		/// <summary>Gets or sets a session value by numerical index.</summary>
		/// <param name="index">The numerical index of the session value. </param>
		/// <returns>The session-state value stored at the specified index.</returns>
		// Token: 0x170005B2 RID: 1458
		public object this[int index]
		{
			get
			{
				return this._sessionItems[index];
			}
			set
			{
				this._sessionItems[index] = value;
			}
		}

		/// <summary>Adds a new item to the session-state collection.</summary>
		/// <param name="name">The name of the item to add to the session-state collection. </param>
		/// <param name="value">The value of the item to add to the session-state collection. </param>
		// Token: 0x06001220 RID: 4640 RVA: 0x000324B9 File Offset: 0x000306B9
		public void Add(string name, object value)
		{
			this._sessionItems[name] = value;
		}

		/// <summary>Deletes an item from the session-state collection.</summary>
		/// <param name="name">The name of the item to delete from the session-state collection. </param>
		// Token: 0x06001221 RID: 4641 RVA: 0x000324E5 File Offset: 0x000306E5
		public void Remove(string name)
		{
			this._sessionItems.Remove(name);
		}

		/// <summary>Deletes an item at a specified index from the session-state collection.</summary>
		/// <param name="index">The index of the item to remove from the session-state collection. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.- or -
		///         <paramref name="index" /> is equal to or greater than <see cref="P:System.Web.SessionState.HttpSessionStateContainer.Count" />.</exception>
		// Token: 0x06001222 RID: 4642 RVA: 0x000324F3 File Offset: 0x000306F3
		public void RemoveAt(int index)
		{
			this._sessionItems.RemoveAt(index);
		}

		/// <summary>Removes all values and keys from the session-state collection.</summary>
		// Token: 0x06001223 RID: 4643 RVA: 0x00032501 File Offset: 0x00030701
		public void Clear()
		{
			this._sessionItems.Clear();
		}

		/// <summary>Clears all session-state values.</summary>
		// Token: 0x06001224 RID: 4644 RVA: 0x0003250E File Offset: 0x0003070E
		public void RemoveAll()
		{
			this.Clear();
		}

		/// <summary>Gets the number of items in the session-state collection.</summary>
		/// <returns>The number of items in the collection.</returns>
		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06001225 RID: 4645 RVA: 0x00032516 File Offset: 0x00030716
		public int Count
		{
			get
			{
				return this._sessionItems.Count;
			}
		}

		/// <summary>Gets a collection of the keys for all values stored in the session-state collection.</summary>
		/// <returns>The <see cref="T:System.Collections.Specialized.NameObjectCollectionBase.KeysCollection" /> that contains all the session keys.</returns>
		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06001226 RID: 4646 RVA: 0x00032523 File Offset: 0x00030723
		public NameObjectCollectionBase.KeysCollection Keys
		{
			get
			{
				return this._sessionItems.Keys;
			}
		}

		/// <summary>Returns an enumerator that can be used to read all the session-state variable names in the current session.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can iterate through the variable names in the session-state collection.</returns>
		// Token: 0x06001227 RID: 4647 RVA: 0x00032530 File Offset: 0x00030730
		public IEnumerator GetEnumerator()
		{
			return this._sessionItems.GetEnumerator();
		}

		/// <summary>Copies the collection of session-state values to a one-dimensional array, starting at the specified index in the array.</summary>
		/// <param name="array">The <see cref="T:System.Array" /> that receives the session values. </param>
		/// <param name="index">The zero-based index in <paramref name="array" /> from which copying starts. </param>
		// Token: 0x06001228 RID: 4648 RVA: 0x00032540 File Offset: 0x00030740
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection of session-state values.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06001229 RID: 4649 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets a value indicating whether the session is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the session is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x0600122A RID: 4650 RVA: 0x00032570 File Offset: 0x00030770
		public bool IsReadOnly
		{
			get
			{
				return this._isReadonly;
			}
		}

		/// <summary>Gets a value indicating whether access to the collection of session-state values is synchronized (thread safe).</summary>
		/// <returns>Always <see langword="false" />, because thread-safe <see cref="T:System.Web.SessionState.HttpSessionStateContainer" /> objects are not supported.</returns>
		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x0600122B RID: 4651 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001422 RID: 5154
		private string _id;

		// Token: 0x04001423 RID: 5155
		private ISessionStateItemCollection _sessionItems;

		// Token: 0x04001424 RID: 5156
		private HttpStaticObjectsCollection _staticObjects;

		// Token: 0x04001425 RID: 5157
		private int _timeout;

		// Token: 0x04001426 RID: 5158
		private bool _newSession;

		// Token: 0x04001427 RID: 5159
		private HttpCookieMode _cookieMode;

		// Token: 0x04001428 RID: 5160
		private SessionStateMode _mode;

		// Token: 0x04001429 RID: 5161
		private bool _abandon;

		// Token: 0x0400142A RID: 5162
		private bool _isReadonly;

		// Token: 0x0400142B RID: 5163
		private SessionStateModule _stateModule;
	}
}
