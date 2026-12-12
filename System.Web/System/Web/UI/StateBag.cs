using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Manages the view state of ASP.NET server controls, including pages. This class cannot be inherited.</summary>
	// Token: 0x020002FF RID: 767
	public sealed class StateBag : IStateManager, IDictionary, ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.StateBag" /> class. This is the default constructor for this class.</summary>
		// Token: 0x0600235E RID: 9054 RVA: 0x000735B0 File Offset: 0x000717B0
		public StateBag()
			: this(false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.StateBag" /> class that allows stored state values to be case-insensitive.</summary>
		/// <param name="ignoreCase">
		///       <see langword="true" /> to ignore case; otherwise, <see langword="false" />. </param>
		// Token: 0x0600235F RID: 9055 RVA: 0x000735B9 File Offset: 0x000717B9
		public StateBag(bool ignoreCase)
		{
			this.marked = false;
			this.ignoreCase = ignoreCase;
			this.bag = this.CreateBag();
		}

		/// <summary>Gets the number of <see cref="T:System.Web.UI.StateItem" /> objects in the <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		/// <returns>The number of items in the <see cref="T:System.Web.UI.StateBag" />.</returns>
		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06002360 RID: 9056 RVA: 0x000735DB File Offset: 0x000717DB
		public int Count
		{
			get
			{
				return this.bag.Count;
			}
		}

		/// <summary>Gets a collection of keys representing the items in the <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		/// <returns>The collection of keys.</returns>
		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06002361 RID: 9057 RVA: 0x000735E8 File Offset: 0x000717E8
		public ICollection Keys
		{
			get
			{
				return this.bag.Keys;
			}
		}

		/// <summary>Gets a collection of the view-state values stored in the <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		/// <returns>The collection of view-state values.</returns>
		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06002362 RID: 9058 RVA: 0x000735F5 File Offset: 0x000717F5
		public ICollection Values
		{
			get
			{
				return this.bag.Values;
			}
		}

		/// <summary>Gets or sets the value of an item stored in the <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		/// <param name="key">The key for the item. </param>
		/// <returns>The specified item in the <see cref="T:System.Web.UI.StateBag" /> object.</returns>
		// Token: 0x170009E8 RID: 2536
		public object this[string key]
		{
			get
			{
				if (string.IsNullOrEmpty(key))
				{
					throw ExceptionUtil.ParameterNullOrEmpty("key");
				}
				StateItem stateItem = this.bag[key] as StateItem;
				if (stateItem != null)
				{
					return stateItem.Value;
				}
				return null;
			}
			set
			{
				this.Add(key, value);
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IDictionary.Item(System.Object)" />.</summary>
		/// <param name="key">The key of the element to get.</param>
		/// <returns>The element with the specified <paramref name="key" />.</returns>
		// Token: 0x170009E9 RID: 2537
		object IDictionary.this[object key]
		{
			get
			{
				return this[(string)key];
			}
			set
			{
				this[(string)key] = value;
			}
		}

		// Token: 0x06002367 RID: 9063 RVA: 0x00073669 File Offset: 0x00071869
		private IDictionary CreateBag()
		{
			return new HybridDictionary(this.ignoreCase);
		}

		/// <summary>Adds a new <see cref="T:System.Web.UI.StateItem" /> object to the <see cref="T:System.Web.UI.StateBag" /> object. If the item already exists in the <see cref="T:System.Web.UI.StateBag" /> object, this method updates the value of the item.</summary>
		/// <param name="key">The attribute name for the <see cref="T:System.Web.UI.StateItem" />. </param>
		/// <param name="value">The value of the item to add to the <see cref="T:System.Web.UI.StateBag" />. </param>
		/// <returns>Returns a <see cref="T:System.Web.UI.StateItem" /> that represents the object added to view state.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="key" /> is <see langword="null" />.- or -The number of characters in <paramref name="key" /> is 0. </exception>
		// Token: 0x06002368 RID: 9064 RVA: 0x00073678 File Offset: 0x00071878
		public StateItem Add(string key, object value)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("key");
			}
			StateItem stateItem = this.bag[key] as StateItem;
			if (stateItem == null)
			{
				if (value != null || this.marked)
				{
					stateItem = new StateItem(value);
					this.bag.Add(key, stateItem);
				}
			}
			else if (value == null && !this.marked)
			{
				this.bag.Remove(key);
			}
			else
			{
				stateItem.Value = value;
			}
			if (stateItem != null && this.marked)
			{
				stateItem.IsDirty = true;
			}
			return stateItem;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IDictionary.Add(System.Object,System.Object)" />.</summary>
		/// <param name="key">The <see cref="T:System.Object" /> to use as the key of the element to add.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to use as the value of the element to add. </param>
		// Token: 0x06002369 RID: 9065 RVA: 0x00073701 File Offset: 0x00071901
		void IDictionary.Add(object key, object value)
		{
			this.Add((string)key, value);
		}

		/// <summary>Removes all items from the current <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		// Token: 0x0600236A RID: 9066 RVA: 0x00073711 File Offset: 0x00071911
		public void Clear()
		{
			this.bag.Clear();
		}

		/// <summary>Returns an enumerator that iterates over all the key/value pairs of the <see cref="T:System.Web.UI.StateItem" /> objects stored in the <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		/// <returns>The enumerator to iterate through the state bag.</returns>
		// Token: 0x0600236B RID: 9067 RVA: 0x0007371E File Offset: 0x0007191E
		public IDictionaryEnumerator GetEnumerator()
		{
			return this.bag.GetEnumerator();
		}

		/// <summary>Checks a <see cref="T:System.Web.UI.StateItem" /> object stored in the <see cref="T:System.Web.UI.StateBag" /> object to evaluate whether it has been modified since the call to <see cref="M:System.Web.UI.Control.TrackViewState" />.</summary>
		/// <param name="key">The key of the item to check. </param>
		/// <returns>
		///     <see langword="true" /> if the item has been modified; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600236C RID: 9068 RVA: 0x0007372C File Offset: 0x0007192C
		public bool IsItemDirty(string key)
		{
			StateItem stateItem = this.bag[key] as StateItem;
			return stateItem != null && stateItem.IsDirty;
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x0600236D RID: 9069 RVA: 0x00073756 File Offset: 0x00071956
		internal bool IsTrackingViewState
		{
			get
			{
				return this.marked;
			}
		}

		// Token: 0x0600236E RID: 9070 RVA: 0x00073760 File Offset: 0x00071960
		internal void LoadViewState(object state)
		{
			if (state != null)
			{
				ArrayList arrayList = (ArrayList)state;
				for (int i = 0; i < arrayList.Count; i += 2)
				{
					string value = ((IndexedString)arrayList[i]).Value;
					object obj = arrayList[i + 1];
					this.Add(value, obj);
				}
			}
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x000737AD File Offset: 0x000719AD
		internal void TrackViewState()
		{
			this.marked = true;
		}

		/// <summary>Removes the specified key/value pair from the <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		/// <param name="key">The item to remove. </param>
		// Token: 0x06002370 RID: 9072 RVA: 0x000737B6 File Offset: 0x000719B6
		public void Remove(string key)
		{
			this.bag.Remove(key);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IDictionary.Remove(System.Object)" />.</summary>
		/// <param name="key">The key of the element to remove. </param>
		// Token: 0x06002371 RID: 9073 RVA: 0x000737C4 File Offset: 0x000719C4
		void IDictionary.Remove(object key)
		{
			this.Remove((string)key);
		}

		// Token: 0x06002372 RID: 9074 RVA: 0x000737D4 File Offset: 0x000719D4
		internal object SaveViewState()
		{
			ArrayList arrayList = null;
			if (this.bag.Count != 0)
			{
				IDictionaryEnumerator enumerator = this.bag.GetEnumerator();
				while (enumerator.MoveNext())
				{
					StateItem stateItem = (StateItem)enumerator.Value;
					if (stateItem.IsDirty)
					{
						if (arrayList == null)
						{
							arrayList = new ArrayList();
						}
						arrayList.Add(new IndexedString((string)enumerator.Key));
						arrayList.Add(stateItem.Value);
					}
				}
			}
			return arrayList;
		}

		/// <summary>Sets the state of the <see cref="T:System.Web.UI.StateBag" /> object as well as the <see cref="P:System.Web.SessionState.ISessionStateItemCollection.Dirty" /> property of each of the <see cref="T:System.Web.UI.StateItem" /> objects contained by it.</summary>
		/// <param name="dirty">
		///       <see langword="true" /> to mark the state of the collection and its items as modified; otherwise, <see langword="false" />.</param>
		// Token: 0x06002373 RID: 9075 RVA: 0x00073848 File Offset: 0x00071A48
		public void SetDirty(bool dirty)
		{
			if (this.bag.Count != 0)
			{
				foreach (object obj in this.bag.Values)
				{
					StateItem stateItem = (StateItem)obj;
					stateItem.IsDirty = dirty;
				}
			}
		}

		/// <summary>Sets the <see cref="P:System.Web.SessionState.ISessionStateItemCollection.Dirty" /> property for the specified <see cref="T:System.Web.UI.StateItem" /> object in the <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		/// <param name="key">The key that identifies which <see cref="T:System.Web.UI.StateItem" /> in the <see cref="T:System.Web.UI.StateBag" /> to set. </param>
		/// <param name="dirty">
		///       <see langword="true" /> to mark the state of the item as modified; otherwise, <see langword="false" />.</param>
		// Token: 0x06002374 RID: 9076 RVA: 0x000738B4 File Offset: 0x00071AB4
		public void SetItemDirty(string key, bool dirty)
		{
			StateItem stateItem = this.bag[key] as StateItem;
			if (stateItem != null)
			{
				stateItem.IsDirty = dirty;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IDictionary.IsFixedSize" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> object has a fixed size; otherwise, <see langword="false" />.</returns>
		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06002375 RID: 9077 RVA: 0x00007722 File Offset: 0x00005922
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IDictionary.IsReadOnly" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> object is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06002376 RID: 9078 RVA: 0x00007722 File Offset: 0x00005922
		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.ICollection.IsSynchronized" />.</summary>
		/// <returns>
		///     <see langword="true" /> if access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread safe); otherwise, <see langword="false" />.</returns>
		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06002377 RID: 9079 RVA: 0x00007722 File Offset: 0x00005922
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.ICollection.SyncRoot" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</returns>
		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06002378 RID: 9080 RVA: 0x00004335 File Offset: 0x00002535
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IDictionary.Contains(System.Object)" />.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.IDictionary" /> object.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> contains an element with the key; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002379 RID: 9081 RVA: 0x000738DD File Offset: 0x00071ADD
		bool IDictionary.Contains(object key)
		{
			return this.bag.Contains((string)key);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IEnumerable.GetEnumerator" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x0600237A RID: 9082 RVA: 0x000738F0 File Offset: 0x00071AF0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IDictionary)this).GetEnumerator();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.ICollection.CopyTo(System.Array,System.Int32)" />.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ICollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x0600237B RID: 9083 RVA: 0x000738F8 File Offset: 0x00071AF8
		void ICollection.CopyTo(Array array, int index)
		{
			this.Values.CopyTo(array, index);
		}

		/// <summary>Gets a value indicating whether state changes are being tracked.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.StateBag" /> is marked to save changes to its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x0600237C RID: 9084 RVA: 0x00073907 File Offset: 0x00071B07
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		/// <summary>Restores the previously saved view state of the <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		/// <param name="state">An object that represents the <see cref="T:System.Web.UI.StateBag" /> state to restore. </param>
		// Token: 0x0600237D RID: 9085 RVA: 0x0007390F File Offset: 0x00071B0F
		void IStateManager.LoadViewState(object state)
		{
			this.LoadViewState(state);
		}

		/// <summary>Causes the <see cref="T:System.Web.UI.StateBag" /> object to track changes to its state so that it can be persisted across requests.</summary>
		// Token: 0x0600237E RID: 9086 RVA: 0x00073918 File Offset: 0x00071B18
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		/// <summary>Saves the changes to the <see cref="T:System.Web.UI.StateBag" /> object since the time the page was posted back to the server.</summary>
		/// <returns>The object that contains the changes to the view state of the <see cref="T:System.Web.UI.StateBag" />. If there are no changes, or there are no <see cref="T:System.Web.UI.StateItem" /> elements in the <see cref="T:System.Web.UI.StateBag" />, this method returns <see langword="null" />.</returns>
		// Token: 0x0600237F RID: 9087 RVA: 0x00073920 File Offset: 0x00071B20
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x04001CBB RID: 7355
		private IDictionary bag;

		// Token: 0x04001CBC RID: 7356
		private bool marked;

		// Token: 0x04001CBD RID: 7357
		private bool ignoreCase;
	}
}
