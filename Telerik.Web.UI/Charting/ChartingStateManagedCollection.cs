using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;
using System.Xml;

namespace Telerik.Charting
{
	/// <summary>
	/// Base class for all collections support view state tracking
	/// </summary>
	/// <typeparam name="T">Collection item type</typeparam>
	// Token: 0x02001708 RID: 5896
	public abstract class ChartingStateManagedCollection<T> : IDeserializableCollection, IList<T>, ICollection<T>, IEnumerable<T>, IChartingStateManager, IList, ICollection, IEnumerable where T : class, IChartingStateManagedItem, new()
	{
		/// <summary>
		/// Items list
		/// </summary>
		// Token: 0x170045D2 RID: 17874
		// (get) Token: 0x0600E507 RID: 58631 RVA: 0x0032E732 File Offset: 0x0032C932
		protected IList<T> List
		{
			get
			{
				return this.items;
			}
		}

		/// <summary>
		/// Link to first item in collection
		/// </summary>
		// Token: 0x170045D3 RID: 17875
		// (get) Token: 0x0600E508 RID: 58632 RVA: 0x0032E73C File Offset: 0x0032C93C
		internal T First
		{
			get
			{
				if (this.Count > 0)
				{
					return this.items[0];
				}
				return default(T);
			}
		}

		/// <summary>
		/// Link to last item in collection
		/// </summary>
		// Token: 0x170045D4 RID: 17876
		// (get) Token: 0x0600E509 RID: 58633 RVA: 0x0032E768 File Offset: 0x0032C968
		internal T Last
		{
			get
			{
				if (this.Count > 0)
				{
					return this.items[this.Count - 1];
				}
				return default(T);
			}
		}

		/// <summary>
		/// Item index in collection
		/// </summary>
		/// <param name="item">Item to get index of</param>
		/// <returns>Index</returns>
		// Token: 0x0600E50A RID: 58634 RVA: 0x0032E79B File Offset: 0x0032C99B
		public int IndexOf(T item)
		{
			return this.items.IndexOf(item);
		}

		/// <summary>
		/// Inserts item at the given index
		/// </summary>
		/// <param name="index">Index</param>
		/// <param name="item">Item to insert</param>
		// Token: 0x0600E50B RID: 58635 RVA: 0x0032E7AC File Offset: 0x0032C9AC
		public virtual void Insert(int index, T item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.OnInsert(index, item);
			if (index == -1)
			{
				this.items.Add(item);
			}
			else
			{
				this.items.Insert(index, item);
			}
			this.OnInsertComplete(index, item);
		}

		/// <summary>
		/// Removes item from collection at given index
		/// </summary>
		/// <param name="index">Index to remove at</param>
		// Token: 0x0600E50C RID: 58636 RVA: 0x0032E808 File Offset: 0x0032CA08
		public virtual void RemoveAt(int index)
		{
			T t = this.items[index];
			this.OnRemove(index, t);
			this.items.RemoveAt(index);
			try
			{
				this.OnRemoveComplete(index, t);
			}
			catch
			{
				this.items.Insert(index, t);
				throw;
			}
		}

		/// <summary>
		/// Gets the collection item at given index
		/// </summary>
		/// <param name="index">Index</param>
		/// <returns>Item of type "T"</returns>
		// Token: 0x170045D5 RID: 17877
		public virtual T this[int index]
		{
			get
			{
				return this.items[index];
			}
			set
			{
				this.items[index] = value;
			}
		}

		/// <summary>
		/// Adds new item in collection
		/// </summary>
		/// <param name="item">Item to add</param>
		// Token: 0x0600E50F RID: 58639 RVA: 0x0032E889 File Offset: 0x0032CA89
		public virtual void Add(T item)
		{
			if (this.items.IndexOf(item) == -1)
			{
				this.Insert(-1, item);
			}
		}

		/// <summary>
		/// Adds items range in collection
		/// </summary>
		/// <param name="itemsToAdd">Items array to add</param>
		// Token: 0x0600E510 RID: 58640 RVA: 0x0032E8A4 File Offset: 0x0032CAA4
		public virtual void AddRange(T[] itemsToAdd)
		{
			foreach (T t in itemsToAdd)
			{
				this.Add(t);
			}
		}

		/// <summary>
		/// Clears collection
		/// </summary>
		// Token: 0x0600E511 RID: 58641 RVA: 0x0032E8D0 File Offset: 0x0032CAD0
		public void Clear()
		{
			this.items.Clear();
			this.OnClearComplete();
		}

		/// <summary>
		/// Checks does collection contain the given item
		/// </summary>
		/// <param name="item">Item to check</param>
		/// <returns>True if item is a collection member</returns>
		// Token: 0x0600E512 RID: 58642 RVA: 0x0032E8E3 File Offset: 0x0032CAE3
		public virtual bool Contains(T item)
		{
			return this.items.Contains(item);
		}

		/// <summary>
		///     Copies the entire System.Collections.Generic.List&lt;T&gt; to a compatible one-dimensional
		///     array, starting at the specified index of the target array.
		/// </summary>
		/// <param name="array">The one-dimensional System.Array that is the destination of the elements</param>
		/// <param name="arrayIndex">The zero-based index in array at which copying begins</param>
		// Token: 0x0600E513 RID: 58643 RVA: 0x0032E8F1 File Offset: 0x0032CAF1
		public void CopyTo(T[] array, int arrayIndex)
		{
			this.items.CopyTo(array, arrayIndex);
		}

		/// <summary>
		/// Gets items count in collection
		/// </summary>
		// Token: 0x170045D6 RID: 17878
		// (get) Token: 0x0600E514 RID: 58644 RVA: 0x0032E900 File Offset: 0x0032CB00
		public int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		/// <summary>
		/// Gets true if collection is read-only
		/// </summary>
		// Token: 0x170045D7 RID: 17879
		// (get) Token: 0x0600E515 RID: 58645 RVA: 0x0032E90D File Offset: 0x0032CB0D
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Removes item from collection
		/// </summary>
		/// <param name="item">Item to remove</param>
		/// <returns>True in case of success</returns>
		// Token: 0x0600E516 RID: 58646 RVA: 0x0032E910 File Offset: 0x0032CB10
		public virtual bool Remove(T item)
		{
			return this.items.Remove(item);
		}

		/// <summary>
		/// Returns an enumerator that iterates through the System.Collections.Generic.List&gt;T&lt;.
		/// </summary>
		/// <returns>A System.Collections.Generic.List&gt;T&lt;.Enumerator for the System.Collections.Generic.List&gt;T&lt;.</returns>
		// Token: 0x0600E517 RID: 58647 RVA: 0x0032E91E File Offset: 0x0032CB1E
		public IEnumerator<T> GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		/// <summary>
		/// Returns an enumerator that iterates through the collection
		/// </summary>
		/// <returns>An System.Collections.IEnumerator object that can be used to iterate through the collection</returns>
		// Token: 0x0600E518 RID: 58648 RVA: 0x0032E930 File Offset: 0x0032CB30
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this.items).GetEnumerator();
		}

		/// <summary>
		/// Gets the view state tracking status
		/// </summary>
		// Token: 0x170045D8 RID: 17880
		// (get) Token: 0x0600E519 RID: 58649 RVA: 0x0032E93D File Offset: 0x0032CB3D
		bool IChartingStateManager.IsTrackingViewState
		{
			get
			{
				return this.tracking;
			}
		}

		/// <summary>
		/// Loads collection from view state
		/// </summary>
		/// <param name="state">View state to load from</param>
		// Token: 0x0600E51A RID: 58650 RVA: 0x0032E945 File Offset: 0x0032CB45
		void IChartingStateManager.LoadViewState(object state)
		{
			this.LoadViewState(state);
		}

		/// <summary>
		/// Loads collection from view state
		/// </summary>
		/// <param name="state">View state to load from</param>
		// Token: 0x0600E51B RID: 58651 RVA: 0x0032E950 File Offset: 0x0032CB50
		protected virtual void LoadViewState(object state)
		{
			if (state != null)
			{
				Pair pair = state as Pair;
				if (pair != null)
				{
					int num = (int)pair.First;
					object[] array = (object[])pair.Second;
					this.Clear();
					foreach (object obj in array)
					{
						T t = new T();
						t.TrackViewState();
						t.LoadViewState(obj);
						this.items.Add(t);
					}
				}
			}
		}

		/// <summary>
		/// Saves collection to a view state
		/// </summary>
		/// <returns>Saved state bag object</returns>
		// Token: 0x0600E51C RID: 58652 RVA: 0x0032E9D4 File Offset: 0x0032CBD4
		protected virtual object SaveViewState()
		{
			object[] array = new object[this.items.Count];
			for (int i = 0; i < this.items.Count; i++)
			{
				T t = this.items[i];
				this.SetItemDirty(t);
				array[i] = t.SaveViewState();
			}
			return new Pair(this.items.Count, array);
		}

		/// <summary>
		/// Saves collection to a view state
		/// </summary>
		/// <returns>Saved state bag object</returns>
		// Token: 0x0600E51D RID: 58653 RVA: 0x0032EA42 File Offset: 0x0032CC42
		object IChartingStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		/// <summary>
		/// Tracks view state changes
		/// </summary>
		// Token: 0x0600E51E RID: 58654 RVA: 0x0032EA4C File Offset: 0x0032CC4C
		void IChartingStateManager.TrackViewState()
		{
			this.tracking = true;
			foreach (T t in this.items)
			{
				IChartingStateManager chartingStateManager = t;
				chartingStateManager.TrackViewState();
			}
		}

		/// <summary>
		/// Sets is item in the dirty state
		/// </summary>
		// Token: 0x0600E51F RID: 58655 RVA: 0x0032EAAC File Offset: 0x0032CCAC
		internal void SetDirty()
		{
			foreach (T t in this.items)
			{
				this.SetItemDirty(t);
			}
		}

		/// <summary>
		/// Marks collection item dirty
		/// </summary>
		/// <param name="item">Item to mark</param>
		// Token: 0x0600E520 RID: 58656 RVA: 0x0032EB00 File Offset: 0x0032CD00
		protected virtual void SetItemDirty(T item)
		{
			item.SetDirty();
		}

		/// <summary>
		/// Adds new item in the IList
		/// </summary>
		/// <param name="value">Item to add</param>
		/// <returns>Item index in IList</returns>
		// Token: 0x0600E521 RID: 58657 RVA: 0x0032EB0F File Offset: 0x0032CD0F
		int IList.Add(object value)
		{
			this.Add(value as T);
			return this.Count - 1;
		}

		/// <summary>
		/// Clears IList items
		/// </summary>
		// Token: 0x0600E522 RID: 58658 RVA: 0x0032EB2A File Offset: 0x0032CD2A
		void IList.Clear()
		{
			this.Clear();
		}

		/// <summary>
		/// Checks does IList contain the given value
		/// </summary>
		/// <param name="value">Value to check</param>
		/// <returns>True if contains</returns>
		// Token: 0x0600E523 RID: 58659 RVA: 0x0032EB32 File Offset: 0x0032CD32
		bool IList.Contains(object value)
		{
			return this.Contains(value as T);
		}

		/// <summary>
		/// Gets the index of the object value in an IList
		/// </summary>
		/// <param name="value">Value to check</param>
		/// <returns>Index in IList or -1 if IList does not contain given value</returns>
		// Token: 0x0600E524 RID: 58660 RVA: 0x0032EB45 File Offset: 0x0032CD45
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as T);
		}

		/// <summary>
		/// Inserts new value in IList at given index
		/// </summary>
		/// <param name="index">Index to insert to</param>
		/// <param name="value">Value to insert</param>
		// Token: 0x0600E525 RID: 58661 RVA: 0x0032EB58 File Offset: 0x0032CD58
		void IList.Insert(int index, object value)
		{
			this.Insert(index, value as T);
		}

		/// <summary>
		/// Is IList fixed size. Returns False
		/// </summary>
		// Token: 0x170045D9 RID: 17881
		// (get) Token: 0x0600E526 RID: 58662 RVA: 0x0032EB6C File Offset: 0x0032CD6C
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Is IList is read-only
		/// </summary>
		// Token: 0x170045DA RID: 17882
		// (get) Token: 0x0600E527 RID: 58663 RVA: 0x0032EB6F File Offset: 0x0032CD6F
		bool IList.IsReadOnly
		{
			get
			{
				return this.IsReadOnly;
			}
		}

		/// <summary>
		/// Removes value from IList
		/// </summary>
		/// <param name="value">Value to remove</param>
		// Token: 0x0600E528 RID: 58664 RVA: 0x0032EB77 File Offset: 0x0032CD77
		void IList.Remove(object value)
		{
			this.Remove(value as T);
		}

		/// <summary>
		/// Removes value from IList at the given index
		/// </summary>
		/// <param name="index">Index to remove value at</param>
		// Token: 0x0600E529 RID: 58665 RVA: 0x0032EB8B File Offset: 0x0032CD8B
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		/// <summary>
		/// Gets or sets the value from/to IList at the give index
		/// </summary>
		/// <param name="index">Index to give element at</param>
		/// <returns>Value from IList</returns>
		// Token: 0x170045DB RID: 17883
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = value as T;
			}
		}

		/// <summary>
		///     Copies the entire ICollection to a compatible one-dimensional
		///     array, starting at the specified index of the target array.
		/// </summary>
		/// <param name="array">The one-dimensional System.Array that is the destination of the elements</param>
		/// <param name="index">The zero-based index in array at which copying begins</param>
		// Token: 0x0600E52C RID: 58668 RVA: 0x0032EBB6 File Offset: 0x0032CDB6
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>
		/// Gets the collection items count
		/// </summary>
		// Token: 0x170045DC RID: 17884
		// (get) Token: 0x0600E52D RID: 58669 RVA: 0x0032EBB8 File Offset: 0x0032CDB8
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		/// <summary>
		/// Checks is collection synchronized
		/// </summary>
		// Token: 0x170045DD RID: 17885
		// (get) Token: 0x0600E52E RID: 58670 RVA: 0x0032EBC0 File Offset: 0x0032CDC0
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets the collection root
		/// </summary>
		// Token: 0x170045DE RID: 17886
		// (get) Token: 0x0600E52F RID: 58671 RVA: 0x0032EBC3 File Offset: 0x0032CDC3
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		/// <summary>
		/// Item before insert event
		/// </summary>
		/// <param name="index">Index to insert at</param>
		/// <param name="value">Value to insert</param>
		// Token: 0x0600E530 RID: 58672 RVA: 0x0032EBC6 File Offset: 0x0032CDC6
		protected virtual void OnInsert(int index, object value)
		{
		}

		/// <summary>
		/// Item after insert event
		/// </summary>
		/// <param name="index">Index to insert at</param>
		/// <param name="value">Value to insert</param>
		// Token: 0x0600E531 RID: 58673 RVA: 0x0032EBC8 File Offset: 0x0032CDC8
		protected virtual void OnInsertComplete(int index, object value)
		{
		}

		/// <summary>
		/// Item before remove event
		/// </summary>
		/// <param name="index">Index to insert at</param>
		/// <param name="value">Value to insert</param>
		// Token: 0x0600E532 RID: 58674 RVA: 0x0032EBCA File Offset: 0x0032CDCA
		protected virtual void OnRemove(int index, object value)
		{
		}

		/// <summary>
		/// Item after remove event
		/// </summary>
		/// <param name="index">Index to insert at</param>
		/// <param name="value">Value to insert</param>
		// Token: 0x0600E533 RID: 58675 RVA: 0x0032EBCC File Offset: 0x0032CDCC
		protected virtual void OnRemoveComplete(int index, object value)
		{
		}

		/// <summary>
		/// Before collection clearing event
		/// </summary>
		// Token: 0x0600E534 RID: 58676 RVA: 0x0032EBCE File Offset: 0x0032CDCE
		protected virtual void OnClear()
		{
		}

		/// <summary>
		/// Collection after clean event
		/// </summary>
		// Token: 0x0600E535 RID: 58677 RVA: 0x0032EBD0 File Offset: 0x0032CDD0
		protected virtual void OnClearComplete()
		{
		}

		/// <summary>
		/// Populates collection from XML element
		/// </summary>
		/// <param name="rootElement">XmlElement to import from</param>
		// Token: 0x0600E536 RID: 58678 RVA: 0x0032EBD4 File Offset: 0x0032CDD4
		void IDeserializableCollection.PopulateFromXml(XmlElement rootElement)
		{
			this.Clear();
			foreach (object obj in rootElement.ChildNodes)
			{
				XmlElement xmlElement = (XmlElement)obj;
				T t = (T)((object)Activator.CreateInstance(typeof(T)));
				this.Add(t);
			}
		}

		/// <summary>
		/// Populates collection from XML element
		/// </summary>
		/// <param name="rootElement">XmlElement to import from</param>
		// Token: 0x0600E537 RID: 58679 RVA: 0x0032EC48 File Offset: 0x0032CE48
		internal void PopulateFromXml(XmlElement rootElement)
		{
			this.PopulateFromXml(rootElement);
		}

		/// <exclude />
		/// <excludetoc />
		/// <summary>
		/// ToString() override. Used in the properties grid to avoid object type showing.
		/// </summary>
		/// <returns>Empty string</returns>
		// Token: 0x0600E538 RID: 58680 RVA: 0x0032EC51 File Offset: 0x0032CE51
		public override string ToString()
		{
			return string.Empty;
		}

		// Token: 0x040041FF RID: 16895
		private List<T> items = new List<T>();

		// Token: 0x04004200 RID: 16896
		private bool tracking;
	}
}
