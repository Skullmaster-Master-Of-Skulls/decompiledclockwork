using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Web.SessionState;

namespace System.Web
{
	/// <summary>Serves as the base class for classes that provides access to session-state values, session-level settings, and lifetime management methods.</summary>
	// Token: 0x02000034 RID: 52
	[TypeForwardedFrom("System.Web.Abstractions, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public abstract class HttpSessionStateBase : ICollection, IEnumerable
	{
		/// <summary>When overridden in a derived class, gets or sets the character-set identifier for the current session.</summary>
		/// <returns>The character-set identifier for the current session.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual int CodePage
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a reference to the current session-state object.</summary>
		/// <returns>The current session-state object.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpSessionStateBase Contents
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a value that indicates whether the application is configured for cookieless sessions.</summary>
		/// <returns>One of the cookie-mode values that indicate whether the application is configured for cookieless sessions.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpCookieMode CookieMode
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a value that indicates whether the session ID is embedded in the URL.</summary>
		/// <returns>
		///     <see langword="true" /> if the session ID is embedded in the URL; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool IsCookieless
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a value that indicates whether the session was created during the current request.</summary>
		/// <returns>
		///     <see langword="true" /> if the session was created during the current request; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700020C RID: 524
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool IsNewSession
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a value that indicates whether the session is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the session is read-only; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700020D RID: 525
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool IsReadOnly
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a collection of the keys for all values that are stored in the session-state collection.</summary>
		/// <returns>The session keys.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700020E RID: 526
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual NameObjectCollectionBase.KeysCollection Keys
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets or sets the locale identifier (LCID) of the current session.</summary>
		/// <returns>The LCID (culture) of the current session.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual int LCID
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the current session-state mode.</summary>
		/// <returns>The session-state mode.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual SessionStateMode Mode
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the unique identifier for the session.</summary>
		/// <returns>The unique session identifier.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string SessionID
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a collection of objects that are declared by <see langword="object" /> elements that are marked as server controls and scoped to the current session in the application's Global.asax file.</summary>
		/// <returns>The objects that are declared in the Global.asax file.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpStaticObjectsCollectionBase StaticObjects
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets or sets the time, in minutes, that can elapse between requests before the session-state provider ends the session.</summary>
		/// <returns>The time-out period, in minutes.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual int Timeout
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets or sets a session value by using the specified index.</summary>
		/// <param name="index">The index of the session value.</param>
		/// <returns>The session-state value that is stored at the specified index.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000214 RID: 532
		public virtual object this[int index]
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets or sets a session value by using the specified name.</summary>
		/// <param name="name">The key name of the session value.</param>
		/// <returns>The session-state value that has the specified name, or <see langword="null" /> if the item does not exist.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000215 RID: 533
		public virtual object this[string name]
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, cancels the current session.</summary>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600048B RID: 1163 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void Abandon()
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, adds an item to the session-state collection.</summary>
		/// <param name="name">The name of the item to add to the session-state collection.</param>
		/// <param name="value">The value of the item to add to the session-state collection.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600048C RID: 1164 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void Add(string name, object value)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, removes all keys and values from the session-state collection.</summary>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600048D RID: 1165 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void Clear()
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, deletes an item from the session-state collection.</summary>
		/// <param name="name">The name of the item to delete from the session-state collection.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600048E RID: 1166 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void Remove(string name)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, removes all keys and values from the session-state collection.</summary>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600048F RID: 1167 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void RemoveAll()
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, deletes the item at the specified index from the session-state collection.</summary>
		/// <param name="index">The index of the item to remove from the session-state collection.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000490 RID: 1168 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void RemoveAt(int index)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, copies the collection of session-state values to a one-dimensional array, starting at the specified index in the array.</summary>
		/// <param name="array">The array to copy session values to.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying starts.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000491 RID: 1169 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void CopyTo(Array array, int index)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, gets the number of items in the session-state collection.</summary>
		/// <returns>The number of items in the collection.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual int Count
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a value that indicates whether access to the collection of session-state values is synchronized (thread safe).</summary>
		/// <returns>
		///     <see langword="true" /> if access to the collection is synchronized (thread safe); otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool IsSynchronized
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets an object that can be used to synchronize access to the collection of session-state values.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual object SyncRoot
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, returns an enumerator that can be used to read all the session-state variable names in the current session.</summary>
		/// <returns>An enumerator that can iterate through the variable names in the session-state collection.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000495 RID: 1173 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual IEnumerator GetEnumerator()
		{
			throw new NotImplementedException();
		}
	}
}
