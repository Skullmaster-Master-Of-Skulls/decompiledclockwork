using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI
{
	/// <summary>Provides a base class for all strongly typed collections that manage <see cref="T:System.Web.UI.IStateManager" /> objects.</summary>
	// Token: 0x02000301 RID: 769
	public abstract class StateManagedCollection : IList, ICollection, IEnumerable, IStateManager
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.StateManagedCollection" /> class. </summary>
		// Token: 0x06002385 RID: 9093 RVA: 0x00073960 File Offset: 0x00071B60
		protected StateManagedCollection()
		{
			this._collectionItems = new ArrayList();
		}

		/// <summary>Gets the number of elements contained in the <see cref="T:System.Web.UI.StateManagedCollection" /> collection.</summary>
		/// <returns>The number of elements contained in the <see cref="T:System.Web.UI.StateManagedCollection" />.</returns>
		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06002386 RID: 9094 RVA: 0x00073973 File Offset: 0x00071B73
		public int Count
		{
			get
			{
				return this._collectionItems.Count;
			}
		}

		/// <summary>Removes all items from the <see cref="T:System.Web.UI.StateManagedCollection" /> collection.</summary>
		// Token: 0x06002387 RID: 9095 RVA: 0x00073980 File Offset: 0x00071B80
		public void Clear()
		{
			this.OnClear();
			this._collectionItems.Clear();
			this.OnClearComplete();
			if (this._tracking)
			{
				this._saveAll = true;
			}
		}

		/// <summary>Copies the elements of the <see cref="T:System.Web.UI.StateManagedCollection" /> collection to an array, starting at a particular array index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from the <see cref="T:System.Web.UI.StateManagedCollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="array" /> is multidimensional.- or -
		///         <paramref name="index" /> is greater than or equal to the length of <paramref name="array" />.- or -The number of elements in the source <see cref="T:System.Web.UI.StateManagedCollection" /> is greater than the available space from the <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		// Token: 0x06002388 RID: 9096 RVA: 0x000739A8 File Offset: 0x00071BA8
		public void CopyTo(Array array, int index)
		{
			this._collectionItems.CopyTo(array, index);
		}

		/// <summary>When overridden in a derived class, creates an instance of a class that implements <see cref="T:System.Web.UI.IStateManager" />. The type of object created is based on the specified member of the collection returned by the <see cref="M:System.Web.UI.StateManagedCollection.GetKnownTypes" /> method.</summary>
		/// <param name="index">The index, from the ordered list of types returned by <see cref="M:System.Web.UI.StateManagedCollection.GetKnownTypes" />, of the type of <see cref="T:System.Web.UI.IStateManager" /> to create.</param>
		/// <returns>An instance of a class derived from <see cref="T:System.Web.UI.IStateManager" />, according to the <paramref name="index" /> provided.</returns>
		/// <exception cref="T:System.InvalidOperationException">In all cases when not overridden in a derived class.</exception>
		// Token: 0x06002389 RID: 9097 RVA: 0x000739B7 File Offset: 0x00071BB7
		protected virtual object CreateKnownType(int index)
		{
			throw new InvalidOperationException(SR.GetString("StateManagedCollection_NoKnownTypes"));
		}

		/// <summary>Returns an iterator that iterates through the <see cref="T:System.Web.UI.StateManagedCollection" /> collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the <see cref="T:System.Web.UI.StateManagedCollection" />.</returns>
		// Token: 0x0600238A RID: 9098 RVA: 0x000739C8 File Offset: 0x00071BC8
		public IEnumerator GetEnumerator()
		{
			return this._collectionItems.GetEnumerator();
		}

		/// <summary>When overridden in a derived class, gets an array of <see cref="T:System.Web.UI.IStateManager" /> types that the <see cref="T:System.Web.UI.StateManagedCollection" /> collection can contain.</summary>
		/// <returns>An ordered array of <see cref="T:System.Type" /> objects that identify the types of <see cref="T:System.Web.UI.IStateManager" /> objects the collection can contain. The default implementation returns <see langword="null" />.</returns>
		// Token: 0x0600238B RID: 9099 RVA: 0x0000298D File Offset: 0x00000B8D
		protected virtual Type[] GetKnownTypes()
		{
			return null;
		}

		// Token: 0x0600238C RID: 9100 RVA: 0x000739D8 File Offset: 0x00071BD8
		private int GetKnownTypeCount()
		{
			Type[] knownTypes = this.GetKnownTypes();
			if (knownTypes == null)
			{
				return 0;
			}
			return knownTypes.Length;
		}

		// Token: 0x0600238D RID: 9101 RVA: 0x000739F4 File Offset: 0x00071BF4
		private void InsertInternal(int index, object o)
		{
			if (o == null)
			{
				throw new ArgumentNullException("o");
			}
			if (((IStateManager)this).IsTrackingViewState)
			{
				((IStateManager)o).TrackViewState();
				this.SetDirtyObject(o);
			}
			this.OnInsert(index, o);
			int num;
			if (index == -1)
			{
				num = this._collectionItems.Add(o);
			}
			else
			{
				num = index;
				this._collectionItems.Insert(index, o);
			}
			try
			{
				this.OnInsertComplete(index, o);
			}
			catch
			{
				this._collectionItems.RemoveAt(num);
				throw;
			}
		}

		// Token: 0x0600238E RID: 9102 RVA: 0x00073A80 File Offset: 0x00071C80
		private void LoadAllItemsFromViewState(object savedState)
		{
			Pair pair = (Pair)savedState;
			if (pair.Second is Pair)
			{
				Pair pair2 = (Pair)pair.Second;
				object[] array = (object[])pair.First;
				int[] array2 = (int[])pair2.First;
				ArrayList arrayList = (ArrayList)pair2.Second;
				this.Clear();
				for (int i = 0; i < array.Length; i++)
				{
					object obj;
					if (array2 == null)
					{
						obj = this.CreateKnownType(0);
					}
					else
					{
						int num = array2[i];
						if (num < this.GetKnownTypeCount())
						{
							obj = this.CreateKnownType(num);
						}
						else
						{
							string text = (string)arrayList[num - this.GetKnownTypeCount()];
							Type type = Type.GetType(text);
							obj = Activator.CreateInstance(type);
						}
					}
					((IStateManager)obj).TrackViewState();
					((IStateManager)obj).LoadViewState(array[i]);
					((IList)this).Add(obj);
				}
				return;
			}
			object[] array3 = (object[])pair.First;
			int[] array4 = (int[])pair.Second;
			this.Clear();
			for (int j = 0; j < array3.Length; j++)
			{
				int num2 = 0;
				if (array4 != null)
				{
					num2 = array4[j];
				}
				object obj2 = this.CreateKnownType(num2);
				((IStateManager)obj2).TrackViewState();
				((IStateManager)obj2).LoadViewState(array3[j]);
				((IList)this).Add(obj2);
			}
		}

		// Token: 0x0600238F RID: 9103 RVA: 0x00073BDC File Offset: 0x00071DDC
		private void LoadChangedItemsFromViewState(object savedState)
		{
			Triplet triplet = (Triplet)savedState;
			if (triplet.Third is Pair)
			{
				Pair pair = (Pair)triplet.Third;
				ArrayList arrayList = (ArrayList)triplet.First;
				ArrayList arrayList2 = (ArrayList)triplet.Second;
				ArrayList arrayList3 = (ArrayList)pair.First;
				ArrayList arrayList4 = (ArrayList)pair.Second;
				for (int i = 0; i < arrayList.Count; i++)
				{
					int num = (int)arrayList[i];
					if (num < this.Count)
					{
						((IStateManager)((IList)this)[num]).LoadViewState(arrayList2[i]);
					}
					else
					{
						object obj;
						if (arrayList3 == null)
						{
							obj = this.CreateKnownType(0);
						}
						else
						{
							int num2 = (int)arrayList3[i];
							if (num2 < this.GetKnownTypeCount())
							{
								obj = this.CreateKnownType(num2);
							}
							else
							{
								string text = (string)arrayList4[num2 - this.GetKnownTypeCount()];
								Type type = Type.GetType(text);
								obj = Activator.CreateInstance(type);
							}
						}
						((IStateManager)obj).TrackViewState();
						((IStateManager)obj).LoadViewState(arrayList2[i]);
						((IList)this).Add(obj);
					}
				}
				return;
			}
			ArrayList arrayList5 = (ArrayList)triplet.First;
			ArrayList arrayList6 = (ArrayList)triplet.Second;
			ArrayList arrayList7 = (ArrayList)triplet.Third;
			for (int j = 0; j < arrayList5.Count; j++)
			{
				int num3 = (int)arrayList5[j];
				if (num3 < this.Count)
				{
					((IStateManager)((IList)this)[num3]).LoadViewState(arrayList6[j]);
				}
				else
				{
					int num4 = 0;
					if (arrayList7 != null)
					{
						num4 = (int)arrayList7[j];
					}
					object obj2 = this.CreateKnownType(num4);
					((IStateManager)obj2).TrackViewState();
					((IStateManager)obj2).LoadViewState(arrayList6[j]);
					((IList)this).Add(obj2);
				}
			}
		}

		/// <summary>When overridden in a derived class, performs additional work before the <see cref="M:System.Web.UI.StateManagedCollection.Clear" /> method removes all items from the collection.</summary>
		// Token: 0x06002390 RID: 9104 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OnClear()
		{
		}

		/// <summary>When overridden in a derived class, performs additional work after the <see cref="M:System.Web.UI.StateManagedCollection.Clear" /> method finishes removing all items from the collection.</summary>
		// Token: 0x06002391 RID: 9105 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OnClearComplete()
		{
		}

		/// <summary>When overridden in a derived class, validates an element of the <see cref="T:System.Web.UI.StateManagedCollection" /> collection.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.IStateManager" /> to validate.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06002392 RID: 9106 RVA: 0x00073DDE File Offset: 0x00071FDE
		protected virtual void OnValidate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
		}

		/// <summary>When overridden in a derived class, performs additional work before the <see cref="M:System.Web.UI.StateManagedCollection.System#Collections#IList#Insert(System.Int32,System.Object)" /> or <see cref="M:System.Web.UI.StateManagedCollection.System#Collections#IList#Add(System.Object)" /> method adds an item to the collection.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted by the <see cref="M:System.Web.UI.StateManagedCollection.System#Collections#IList#Insert(System.Int32,System.Object)" /> method.</param>
		/// <param name="value">The object to insert into the <see cref="T:System.Web.UI.StateManagedCollection" />.</param>
		// Token: 0x06002393 RID: 9107 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OnInsert(int index, object value)
		{
		}

		/// <summary>When overridden in a derived class, performs additional work after the <see cref="M:System.Web.UI.StateManagedCollection.System#Collections#IList#Insert(System.Int32,System.Object)" /> or <see cref="M:System.Web.UI.StateManagedCollection.System#Collections#IList#Add(System.Object)" /> method adds an item to the collection.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> is inserted by the <see cref="M:System.Web.UI.StateManagedCollection.System#Collections#IList#Insert(System.Int32,System.Object)" /> method.</param>
		/// <param name="value">The object inserted into the <see cref="T:System.Web.UI.StateManagedCollection" />.</param>
		// Token: 0x06002394 RID: 9108 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OnInsertComplete(int index, object value)
		{
		}

		/// <summary>When overridden in a derived class, performs additional work before the <see cref="M:System.Web.UI.StateManagedCollection.System#Collections#IList#Remove(System.Object)" /> or <see cref="M:System.Web.UI.StateManagedCollection.System#Collections#IList#RemoveAt(System.Int32)" /> method removes the specified item from the collection.</summary>
		/// <param name="index">The zero-based index of the item to remove, which is used when <see cref="M:System.Web.UI.StateManagedCollection.System#Collections#IList#RemoveAt(System.Int32)" /> is called.</param>
		/// <param name="value">The object to remove from the <see cref="T:System.Web.UI.StateManagedCollection" />, which is used when <see cref="M:System.Web.UI.StateManagedCollection.System#Collections#IList#Remove(System.Object)" /> is called.</param>
		// Token: 0x06002395 RID: 9109 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OnRemove(int index, object value)
		{
		}

		/// <summary>When overridden in a derived class, performs additional work after the <see cref="M:System.Web.UI.StateManagedCollection.System#Collections#IList#Remove(System.Object)" /> or <see cref="M:System.Web.UI.StateManagedCollection.System#Collections#IList#RemoveAt(System.Int32)" /> method removes the specified item from the collection.</summary>
		/// <param name="index">The zero-based index of the item to remove, which is used when <see cref="M:System.Web.UI.StateManagedCollection.System#Collections#IList#RemoveAt(System.Int32)" /> is called.</param>
		/// <param name="value">The object removed from the <see cref="T:System.Web.UI.StateManagedCollection" />, which is used when <see cref="M:System.Web.UI.StateManagedCollection.System#Collections#IList#Remove(System.Object)" /> is called.</param>
		// Token: 0x06002396 RID: 9110 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OnRemoveComplete(int index, object value)
		{
		}

		// Token: 0x06002397 RID: 9111 RVA: 0x00073DF0 File Offset: 0x00071FF0
		private object SaveAllItemsToViewState()
		{
			bool flag = false;
			int count = this._collectionItems.Count;
			int[] array = new int[count];
			object[] array2 = new object[count];
			ArrayList arrayList = null;
			IDictionary dictionary = null;
			int knownTypeCount = this.GetKnownTypeCount();
			for (int i = 0; i < count; i++)
			{
				object obj = this._collectionItems[i];
				this.SetDirtyObject(obj);
				array2[i] = ((IStateManager)obj).SaveViewState();
				if (array2[i] != null)
				{
					flag = true;
				}
				Type type = obj.GetType();
				int num = -1;
				if (knownTypeCount != 0)
				{
					num = ((IList)this.GetKnownTypes()).IndexOf(type);
				}
				if (num != -1)
				{
					array[i] = num;
				}
				else
				{
					if (arrayList == null)
					{
						arrayList = new ArrayList();
						dictionary = new HybridDictionary();
					}
					object obj2 = dictionary[type];
					if (obj2 == null)
					{
						arrayList.Add(type.AssemblyQualifiedName);
						obj2 = arrayList.Count + knownTypeCount - 1;
						dictionary[type] = obj2;
					}
					array[i] = (int)obj2;
				}
			}
			if (!this._hadItems && !flag)
			{
				return null;
			}
			if (arrayList == null)
			{
				if (knownTypeCount == 1)
				{
					array = null;
				}
				return new Pair(array2, array);
			}
			return new Pair(array2, new Pair(array, arrayList));
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x00073F20 File Offset: 0x00072120
		private object SaveChangedItemsToViewState()
		{
			bool flag = false;
			int count = this._collectionItems.Count;
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			ArrayList arrayList4 = null;
			IDictionary dictionary = null;
			int knownTypeCount = this.GetKnownTypeCount();
			for (int i = 0; i < count; i++)
			{
				object obj = this._collectionItems[i];
				object obj2 = ((IStateManager)obj).SaveViewState();
				if (obj2 != null)
				{
					flag = true;
					arrayList.Add(i);
					arrayList2.Add(obj2);
					Type type = obj.GetType();
					int num = -1;
					if (knownTypeCount != 0)
					{
						num = ((IList)this.GetKnownTypes()).IndexOf(type);
					}
					if (num != -1)
					{
						arrayList3.Add(num);
					}
					else
					{
						if (arrayList4 == null)
						{
							arrayList4 = new ArrayList();
							dictionary = new HybridDictionary();
						}
						object obj3 = dictionary[type];
						if (obj3 == null)
						{
							arrayList4.Add(type.AssemblyQualifiedName);
							obj3 = arrayList4.Count + knownTypeCount - 1;
							dictionary[type] = obj3;
						}
						arrayList3.Add(obj3);
					}
				}
			}
			if (!this._hadItems && !flag)
			{
				return null;
			}
			if (arrayList4 == null)
			{
				if (knownTypeCount == 1)
				{
					arrayList3 = null;
				}
				return new Triplet(arrayList, arrayList2, arrayList3);
			}
			return new Triplet(arrayList, arrayList2, new Pair(arrayList3, arrayList4));
		}

		/// <summary>Forces the entire <see cref="T:System.Web.UI.StateManagedCollection" /> collection to be serialized into view state. </summary>
		// Token: 0x06002399 RID: 9113 RVA: 0x0007406F File Offset: 0x0007226F
		public void SetDirty()
		{
			this._saveAll = true;
		}

		/// <summary>When overridden in a derived class, instructs an <see langword="object" /> contained by the collection to record its entire state to view state, rather than recording only change information.</summary>
		/// <param name="o">The <see cref="T:System.Web.UI.IStateManager" /> that should serialize itself completely.</param>
		// Token: 0x0600239A RID: 9114
		protected abstract void SetDirtyObject(object o);

		/// <summary>Returns an iterator that iterates through the <see cref="T:System.Web.UI.StateManagedCollection" /> collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the <see cref="T:System.Web.UI.StateManagedCollection" />.</returns>
		// Token: 0x0600239B RID: 9115 RVA: 0x00074078 File Offset: 0x00072278
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>Gets the number of elements contained in the <see cref="T:System.Web.UI.StateManagedCollection" /> collection.</summary>
		/// <returns>The number of elements in the <see cref="T:System.Web.UI.StateManagedCollection" />.</returns>
		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x0600239C RID: 9116 RVA: 0x00074080 File Offset: 0x00072280
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.StateManagedCollection" /> collection is synchronized (thread safe). This method returns <see langword="false" /> in all cases.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x0600239D RID: 9117 RVA: 0x00007722 File Offset: 0x00005922
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Web.UI.StateManagedCollection" /> collection. This method returns <see langword="null" /> in all cases.</summary>
		/// <returns>
		///     <see langword="null" /> in all cases.</returns>
		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x0600239E RID: 9118 RVA: 0x0000298D File Offset: 0x00000B8D
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.StateManagedCollection" /> collection has a fixed size. This method returns <see langword="false" /> in all cases.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x0600239F RID: 9119 RVA: 0x00007722 File Offset: 0x00005922
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.StateManagedCollection" /> collection is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.StateManagedCollection" /> is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x060023A0 RID: 9120 RVA: 0x00074088 File Offset: 0x00072288
		bool IList.IsReadOnly
		{
			get
			{
				return this._collectionItems.IsReadOnly;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.IStateManager" /> element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get.</param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified <paramref name="index" /> is out of range of the collection.</exception>
		// Token: 0x170009F8 RID: 2552
		object IList.this[int index]
		{
			get
			{
				return this._collectionItems[index];
			}
			set
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("StateManagedCollection_InvalidIndex"));
				}
				((IList)this).RemoveAt(index);
				((IList)this).Insert(index, value);
			}
		}

		/// <summary>Adds an item to the <see cref="T:System.Web.UI.StateManagedCollection" /> collection.</summary>
		/// <param name="value">The<see langword=" object " />to add to the <see cref="T:System.Web.UI.StateManagedCollection" />.</param>
		/// <returns>The position at which the new element was inserted.</returns>
		/// <exception cref="T:System.ArgumentNullException">The specified <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x060023A3 RID: 9123 RVA: 0x000740D6 File Offset: 0x000722D6
		int IList.Add(object value)
		{
			this.OnValidate(value);
			this.InsertInternal(-1, value);
			return this._collectionItems.Count - 1;
		}

		/// <summary>Removes all items from the <see cref="T:System.Web.UI.StateManagedCollection" /> collection.</summary>
		// Token: 0x060023A4 RID: 9124 RVA: 0x000740F4 File Offset: 0x000722F4
		void IList.Clear()
		{
			this.Clear();
		}

		/// <summary>Determines whether the <see cref="T:System.Web.UI.StateManagedCollection" /> collection contains a specific value.</summary>
		/// <param name="value">The <see langword="object" /> to locate in the <see cref="T:System.Web.UI.StateManagedCollection" />.</param>
		/// <returns>
		///     <see langword="true" /> if the object is found in the <see cref="T:System.Web.UI.StateManagedCollection" />; otherwise, <see langword="false" />. If <see langword="null" /> is passed for the value parameter, <see langword="false" /> is returned.</returns>
		// Token: 0x060023A5 RID: 9125 RVA: 0x000740FC File Offset: 0x000722FC
		bool IList.Contains(object value)
		{
			if (value == null)
			{
				return false;
			}
			this.OnValidate(value);
			return this._collectionItems.Contains(value);
		}

		/// <summary>Determines the index of a specified item in the <see cref="T:System.Web.UI.StateManagedCollection" /> collection.</summary>
		/// <param name="value">The object to locate in the <see cref="T:System.Web.UI.StateManagedCollection" />.</param>
		/// <returns>The index of <paramref name="value" />, if it is found in the list; otherwise, -1.</returns>
		// Token: 0x060023A6 RID: 9126 RVA: 0x00074116 File Offset: 0x00072316
		int IList.IndexOf(object value)
		{
			if (value == null)
			{
				return -1;
			}
			this.OnValidate(value);
			return this._collectionItems.IndexOf(value);
		}

		/// <summary>Inserts an item into the <see cref="T:System.Web.UI.StateManagedCollection" /> collection at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The object to insert into the <see cref="T:System.Web.UI.StateManagedCollection" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified <paramref name="index" /> is out of range of the collection.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.UI.StateManagedCollection" /> is read-only.</exception>
		/// <exception cref="T:System.ArgumentNullException">The specified <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x060023A7 RID: 9127 RVA: 0x00074130 File Offset: 0x00072330
		void IList.Insert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (index < 0 || index > this.Count)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("StateManagedCollection_InvalidIndex"));
			}
			this.OnValidate(value);
			this.InsertInternal(index, value);
			if (this._tracking)
			{
				this._saveAll = true;
			}
		}

		/// <summary>Removes the first occurrence of the specified object from the <see cref="T:System.Web.UI.StateManagedCollection" /> collection.</summary>
		/// <param name="value">The object to remove from the <see cref="T:System.Web.UI.StateManagedCollection" />.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.UI.StateManagedCollection" /> is read-only.</exception>
		// Token: 0x060023A8 RID: 9128 RVA: 0x0007418B File Offset: 0x0007238B
		void IList.Remove(object value)
		{
			if (value == null)
			{
				return;
			}
			this.OnValidate(value);
			((IList)this).RemoveAt(((IList)this).IndexOf(value));
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.IStateManager" /> element at the specified index.</summary>
		/// <param name="index">The zero-based index of the item to remove.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.UI.StateManagedCollection" /> is read-only.</exception>
		// Token: 0x060023A9 RID: 9129 RVA: 0x000741A8 File Offset: 0x000723A8
		void IList.RemoveAt(int index)
		{
			object obj = this._collectionItems[index];
			this.OnRemove(index, obj);
			this._collectionItems.RemoveAt(index);
			try
			{
				this.OnRemoveComplete(index, obj);
			}
			catch
			{
				this._collectionItems.Insert(index, obj);
				throw;
			}
			if (this._tracking)
			{
				this._saveAll = true;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.StateManagedCollection" /> collection is saving changes to its view state.</summary>
		/// <returns>
		///     <see langword="true" /> if the collection is marked to save its own state and the state of all the <see cref="T:System.Web.UI.IStateManager" /> items it contains; otherwise, <see langword="false" />.</returns>
		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x060023AA RID: 9130 RVA: 0x00074210 File Offset: 0x00072410
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._tracking;
			}
		}

		/// <summary>Restores the previously saved view state of the <see cref="T:System.Web.UI.StateManagedCollection" /> collection and the <see cref="T:System.Web.UI.IStateManager" /> items it contains.</summary>
		/// <param name="savedState">An object that represents the collection and collection elements' state to restore.</param>
		// Token: 0x060023AB RID: 9131 RVA: 0x00074218 File Offset: 0x00072418
		void IStateManager.LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				if (savedState is Triplet)
				{
					this.LoadChangedItemsFromViewState(savedState);
					return;
				}
				this.LoadAllItemsFromViewState(savedState);
			}
		}

		/// <summary>Saves the changes to the <see cref="T:System.Web.UI.StateManagedCollection" /> collection and each <see cref="T:System.Web.UI.IStateManager" /> object it contains since the time the page was posted back to the server.</summary>
		/// <returns>The object that contains the changes to the view state of the <see cref="T:System.Web.UI.StateManagedCollection" /> and the items it contains. If no view state is associated with the collection and its elements, this method returns <see langword="null" />.</returns>
		// Token: 0x060023AC RID: 9132 RVA: 0x00074234 File Offset: 0x00072434
		object IStateManager.SaveViewState()
		{
			if (this._saveAll)
			{
				return this.SaveAllItemsToViewState();
			}
			return this.SaveChangedItemsToViewState();
		}

		/// <summary>Causes the <see cref="T:System.Web.UI.StateManagedCollection" /> collection and each of the <see cref="T:System.Web.UI.IStateManager" /> objects it contains to track changes to their view state so they can be persisted across requests for the same page.</summary>
		// Token: 0x060023AD RID: 9133 RVA: 0x0007424C File Offset: 0x0007244C
		void IStateManager.TrackViewState()
		{
			if (!((IStateManager)this).IsTrackingViewState)
			{
				this._hadItems = this.Count > 0;
				this._tracking = true;
				foreach (object obj in this._collectionItems)
				{
					IStateManager stateManager = (IStateManager)obj;
					stateManager.TrackViewState();
				}
			}
		}

		// Token: 0x04001CC0 RID: 7360
		private ArrayList _collectionItems;

		// Token: 0x04001CC1 RID: 7361
		private bool _tracking;

		// Token: 0x04001CC2 RID: 7362
		private bool _saveAll;

		// Token: 0x04001CC3 RID: 7363
		private bool _hadItems;
	}
}
