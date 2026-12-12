using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.SessionState
{
	/// <summary>Defines the contract to implement a custom session-state container.</summary>
	// Token: 0x0200012B RID: 299
	public interface IHttpSessionState
	{
		/// <summary>Gets the unique session identifier for the session.</summary>
		/// <returns>The session ID.</returns>
		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x060011CE RID: 4558
		string SessionID { get; }

		/// <summary>Gets and sets the time-out period (in minutes) allowed between requests before the session-state provider terminates the session.</summary>
		/// <returns>The time-out period, in minutes.</returns>
		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x060011CF RID: 4559
		// (set) Token: 0x060011D0 RID: 4560
		int Timeout { get; set; }

		/// <summary>Gets a value indicating whether the session was created with the current request.</summary>
		/// <returns>
		///     <see langword="true" /> if the session was created with the current request; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x060011D1 RID: 4561
		bool IsNewSession { get; }

		/// <summary>Gets the current session-state mode.</summary>
		/// <returns>One of the <see cref="T:System.Web.SessionState.SessionStateMode" /> values.</returns>
		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x060011D2 RID: 4562
		SessionStateMode Mode { get; }

		/// <summary>Gets a value indicating whether the session ID is embedded in the URL or stored in an HTTP cookie.</summary>
		/// <returns>
		///     <see langword="true" /> if the session is embedded in the URL; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x060011D3 RID: 4563
		bool IsCookieless { get; }

		/// <summary>Gets a value that indicates whether the application is configured for cookieless sessions.</summary>
		/// <returns>One of the <see cref="T:System.Web.HttpCookieMode" /> values that indicate whether the application is configured for cookieless sessions. The default is <see cref="F:System.Web.HttpCookieMode.UseCookies" />.</returns>
		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x060011D4 RID: 4564
		HttpCookieMode CookieMode { get; }

		/// <summary>Ends the current session.</summary>
		// Token: 0x060011D5 RID: 4565
		void Abandon();

		/// <summary>Gets or sets the locale identifier (LCID) of the current session.</summary>
		/// <returns>A <see cref="T:System.Globalization.CultureInfo" /> instance that specifies the culture of the current session.</returns>
		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x060011D6 RID: 4566
		// (set) Token: 0x060011D7 RID: 4567
		int LCID { get; set; }

		/// <summary>Gets or sets the code-page identifier for the current session.</summary>
		/// <returns>The code-page identifier for the current session.</returns>
		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x060011D8 RID: 4568
		// (set) Token: 0x060011D9 RID: 4569
		int CodePage { get; set; }

		/// <summary>Gets a collection of objects declared by <see langword="&lt;object Runat=&quot;Server&quot; Scope=&quot;Session&quot;/&gt;" /> tags within the ASP.NET application file Global.asax.</summary>
		/// <returns>An <see cref="T:System.Web.HttpStaticObjectsCollection" /> containing objects declared in the Global.asax file.</returns>
		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x060011DA RID: 4570
		HttpStaticObjectsCollection StaticObjects { get; }

		/// <summary>Gets or sets a session-state item value by name.</summary>
		/// <param name="name">The key name of the session-state item value. </param>
		/// <returns>The session-state item value specified in the <paramref name="name" /> parameter.</returns>
		// Token: 0x1700058E RID: 1422
		object this[string name] { get; set; }

		/// <summary>Gets or sets a session-state item value by numerical index.</summary>
		/// <param name="index">The numerical index of the session-state item value. </param>
		/// <returns>The session-state item value specified in the <paramref name="index" /> parameter.</returns>
		// Token: 0x1700058F RID: 1423
		object this[int index] { get; set; }

		/// <summary>Adds a new item to the session-state collection.</summary>
		/// <param name="name">The name of the item to add to the session-state collection. </param>
		/// <param name="value">The value of the item to add to the session-state collection. </param>
		// Token: 0x060011DF RID: 4575
		void Add(string name, object value);

		/// <summary>Deletes an item from the session-state item collection.</summary>
		/// <param name="name">The name of the item to delete from the session-state item collection. </param>
		// Token: 0x060011E0 RID: 4576
		void Remove(string name);

		/// <summary>Deletes an item at a specified index from the session-state item collection.</summary>
		/// <param name="index">The index of the item to remove from the session-state collection. </param>
		// Token: 0x060011E1 RID: 4577
		void RemoveAt(int index);

		/// <summary>Clears all values from the session-state item collection.</summary>
		// Token: 0x060011E2 RID: 4578
		void Clear();

		/// <summary>Clears all values from the session-state item collection.</summary>
		// Token: 0x060011E3 RID: 4579
		void RemoveAll();

		/// <summary>Gets the number of items in the session-state item collection.</summary>
		/// <returns>The number of items in the session-state item collection.</returns>
		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x060011E4 RID: 4580
		int Count { get; }

		/// <summary>Gets a collection of the keys for all values stored in the session-state item collection.</summary>
		/// <returns>The <see cref="T:System.Collections.Specialized.NameObjectCollectionBase.KeysCollection" /> that contains all the session-item keys.</returns>
		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x060011E5 RID: 4581
		NameObjectCollectionBase.KeysCollection Keys { get; }

		/// <summary>Returns an enumerator that can be used to read all the session-state item values in the current session.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can iterate through the values in the session-state item collection.</returns>
		// Token: 0x060011E6 RID: 4582
		IEnumerator GetEnumerator();

		/// <summary>Copies the collection of session-state item values to a one-dimensional array, starting at the specified index in the array.</summary>
		/// <param name="array">The <see cref="T:System.Array" /> that receives the session values. </param>
		/// <param name="index">The index in <paramref name="array" /> where copying starts. </param>
		// Token: 0x060011E7 RID: 4583
		void CopyTo(Array array, int index);

		/// <summary>Gets an object that can be used to synchronize access to the collection of session-state values.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x060011E8 RID: 4584
		object SyncRoot { get; }

		/// <summary>Gets a value indicating whether the session is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the session is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x060011E9 RID: 4585
		bool IsReadOnly { get; }

		/// <summary>Gets a value indicating whether access to the collection of session-state values is synchronized (thread safe).</summary>
		/// <returns>
		///     <see langword="true" /> if access to the collection is synchronized (thread safe); otherwise, <see langword="false" />.</returns>
		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x060011EA RID: 4586
		bool IsSynchronized { get; }
	}
}
