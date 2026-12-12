using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	/// <summary>A collection of <see cref="T:System.Web.UI.WebControls.ListItem" /> objects in a list control. This class cannot be inherited.</summary>
	// Token: 0x02000456 RID: 1110
	[Editor("System.Web.UI.Design.WebControls.ListItemsCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class ListItemCollection : ICollection, IEnumerable, IList, IStateManager
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ListItemCollection" /> class.</summary>
		// Token: 0x060035C6 RID: 13766 RVA: 0x000AE11C File Offset: 0x000AC31C
		public ListItemCollection()
		{
			this.listItems = new ArrayList();
			this.marked = false;
			this.saveAll = false;
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.ListItem" /> at the specified index in the collection.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.UI.WebControls.ListItem" /> to retrieve from the collection. </param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.ListItem" /> object at the specified index in the collection.</returns>
		// Token: 0x17000F9F RID: 3999
		public ListItem this[int index]
		{
			get
			{
				return (ListItem)this.listItems[index];
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.Item(System.Int32)" />.</summary>
		/// <param name="index">The zero-based index of the element to get. </param>
		/// <returns>The element as the specified index.</returns>
		// Token: 0x17000FA0 RID: 4000
		object IList.this[int index]
		{
			get
			{
				return this.listItems[index];
			}
			set
			{
				this.listItems[index] = (ListItem)value;
			}
		}

		/// <summary>Gets or sets the maximum number of items that the <see cref="T:System.Web.UI.WebControls.ListItemCollection" /> can store.</summary>
		/// <returns>The maximum number of items that the <see cref="T:System.Web.UI.WebControls.ListItemCollection" /> can store.</returns>
		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x060035CA RID: 13770 RVA: 0x000AE172 File Offset: 0x000AC372
		// (set) Token: 0x060035CB RID: 13771 RVA: 0x000AE17F File Offset: 0x000AC37F
		public int Capacity
		{
			get
			{
				return this.listItems.Capacity;
			}
			set
			{
				this.listItems.Capacity = value;
			}
		}

		/// <summary>Gets the number of <see cref="T:System.Web.UI.WebControls.ListItem" /> objects in the collection.</summary>
		/// <returns>The number of <see cref="T:System.Web.UI.WebControls.ListItem" /> objects in the collection.</returns>
		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x060035CC RID: 13772 RVA: 0x000AE18D File Offset: 0x000AC38D
		public int Count
		{
			get
			{
				return this.listItems.Count;
			}
		}

		/// <summary>Appends a <see cref="T:System.Web.UI.WebControls.ListItem" /> to the end of the collection that represents the specified string.</summary>
		/// <param name="item">A <see cref="T:System.String" /> that represents the item to add to the end of the collection. </param>
		// Token: 0x060035CD RID: 13773 RVA: 0x000AE19A File Offset: 0x000AC39A
		public void Add(string item)
		{
			this.Add(new ListItem(item));
		}

		/// <summary>Appends the specified <see cref="T:System.Web.UI.WebControls.ListItem" /> to the end of the collection.</summary>
		/// <param name="item">The <see cref="T:System.Web.UI.WebControls.ListItem" /> to append to the collection. </param>
		// Token: 0x060035CE RID: 13774 RVA: 0x000AE1A8 File Offset: 0x000AC3A8
		public void Add(ListItem item)
		{
			this.listItems.Add(item);
			if (this.marked)
			{
				item.Dirty = true;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Add(System.Object)" />.</summary>
		/// <param name="item">The <see cref="T:System.Object" /> to add to the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>The index at which the item has been added. </returns>
		// Token: 0x060035CF RID: 13775 RVA: 0x000AE1C8 File Offset: 0x000AC3C8
		int IList.Add(object item)
		{
			ListItem listItem = (ListItem)item;
			int num = this.listItems.Add(listItem);
			if (this.marked)
			{
				listItem.Dirty = true;
			}
			return num;
		}

		/// <summary>Adds the items in an array of <see cref="T:System.Web.UI.WebControls.ListItem" /> objects to the collection.</summary>
		/// <param name="items">An array of <see cref="T:System.Web.UI.WebControls.ListItem" /> objects that contain the items to add to the collection. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="items" /> is <see langword="null" />.</exception>
		// Token: 0x060035D0 RID: 13776 RVA: 0x000AE1FC File Offset: 0x000AC3FC
		public void AddRange(ListItem[] items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			foreach (ListItem listItem in items)
			{
				this.Add(listItem);
			}
		}

		/// <summary>Removes all <see cref="T:System.Web.UI.WebControls.ListItem" /> objects from the collection.</summary>
		// Token: 0x060035D1 RID: 13777 RVA: 0x000AE232 File Offset: 0x000AC432
		public void Clear()
		{
			this.listItems.Clear();
			if (this.marked)
			{
				this.saveAll = true;
			}
		}

		/// <summary>Determines whether the collection contains the specified item.</summary>
		/// <param name="item">A <see cref="T:System.Web.UI.WebControls.ListItem" /> to search for in the collection. </param>
		/// <returns>
		///     <see langword="true" /> if the collection contains the specified item; otherwise, <see langword="false" />.</returns>
		// Token: 0x060035D2 RID: 13778 RVA: 0x000AE24E File Offset: 0x000AC44E
		public bool Contains(ListItem item)
		{
			return this.listItems.Contains(item);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Contains(System.Object)" />.</summary>
		/// <param name="item">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Object" /> is found in the <see cref="T:System.Collections.IList" />; otherwise, <see langword="false" />. </returns>
		// Token: 0x060035D3 RID: 13779 RVA: 0x000AE25C File Offset: 0x000AC45C
		bool IList.Contains(object item)
		{
			return this.Contains((ListItem)item);
		}

		/// <summary>Copies the items from the <see cref="T:System.Web.UI.WebControls.ListItemCollection" /> to the specified <see cref="T:System.Array" />, starting with the specified index.</summary>
		/// <param name="array">A zero-based <see cref="T:System.Array" /> that receives the copied items from the <see cref="T:System.Web.UI.WebControls.ListItemCollection" />. </param>
		/// <param name="index">The first index in the specified <see cref="T:System.Array" /> to receive the items. </param>
		// Token: 0x060035D4 RID: 13780 RVA: 0x000AE26A File Offset: 0x000AC46A
		public void CopyTo(Array array, int index)
		{
			this.listItems.CopyTo(array, index);
		}

		/// <summary>Searches the collection for a <see cref="T:System.Web.UI.WebControls.ListItem" /> with a <see cref="P:System.Web.UI.WebControls.ListItem.Text" /> property that equals the specified text.</summary>
		/// <param name="text">The text to search for. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ListItem" /> that contains the text specified by the <paramref name="text" /> parameter.</returns>
		// Token: 0x060035D5 RID: 13781 RVA: 0x000AE27C File Offset: 0x000AC47C
		public ListItem FindByText(string text)
		{
			int num = this.FindByTextInternal(text, true);
			if (num != -1)
			{
				return (ListItem)this.listItems[num];
			}
			return null;
		}

		// Token: 0x060035D6 RID: 13782 RVA: 0x000AE2AC File Offset: 0x000AC4AC
		internal int FindByTextInternal(string text, bool includeDisabled)
		{
			int num = 0;
			foreach (object obj in this.listItems)
			{
				ListItem listItem = (ListItem)obj;
				if (listItem.Text.Equals(text) && (includeDisabled || listItem.Enabled))
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		/// <summary>Searches the collection for a <see cref="T:System.Web.UI.WebControls.ListItem" /> with a <see cref="P:System.Web.UI.WebControls.ListItem.Value" /> property that contains the specified value.</summary>
		/// <param name="value">The value to search for. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ListItem" /> that contains the value specified by the <paramref name="value" /> parameter.</returns>
		// Token: 0x060035D7 RID: 13783 RVA: 0x000AE328 File Offset: 0x000AC528
		public ListItem FindByValue(string value)
		{
			int num = this.FindByValueInternal(value, true);
			if (num != -1)
			{
				return (ListItem)this.listItems[num];
			}
			return null;
		}

		// Token: 0x060035D8 RID: 13784 RVA: 0x000AE358 File Offset: 0x000AC558
		internal int FindByValueInternal(string value, bool includeDisabled)
		{
			int num = 0;
			foreach (object obj in this.listItems)
			{
				ListItem listItem = (ListItem)obj;
				if (listItem.Value.Equals(value) && (includeDisabled || listItem.Enabled))
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		/// <summary>Returns a <see cref="T:System.Collections.IEnumerator" /> implemented object that contains all <see cref="T:System.Web.UI.WebControls.ListItem" /> objects in the <see cref="T:System.Web.UI.WebControls.ListItemCollection" />.</summary>
		/// <returns>A <see cref="T:System.Collections.IEnumerator" /> implemented object that contains all <see cref="T:System.Web.UI.WebControls.ListItem" /> objects in the <see cref="T:System.Web.UI.WebControls.ListItemCollection" />.</returns>
		// Token: 0x060035D9 RID: 13785 RVA: 0x000AE3D4 File Offset: 0x000AC5D4
		public IEnumerator GetEnumerator()
		{
			return this.listItems.GetEnumerator();
		}

		/// <summary>Determines the index value that represents the position of the specified <see cref="T:System.Web.UI.WebControls.ListItem" /> in the collection.</summary>
		/// <param name="item">A <see cref="T:System.Web.UI.WebControls.ListItem" /> to search for in the collection. </param>
		/// <returns>The index position of the specified <see cref="T:System.Web.UI.WebControls.ListItem" /> in the collection.</returns>
		// Token: 0x060035DA RID: 13786 RVA: 0x000AE3E1 File Offset: 0x000AC5E1
		public int IndexOf(ListItem item)
		{
			return this.listItems.IndexOf(item);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.IndexOf(System.Object)" />. </summary>
		/// <param name="item">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>The index of <paramref name="value" /> if found in the list; otherwise, -1. </returns>
		// Token: 0x060035DB RID: 13787 RVA: 0x000AE3EF File Offset: 0x000AC5EF
		int IList.IndexOf(object item)
		{
			return this.IndexOf((ListItem)item);
		}

		/// <summary>Inserts a <see cref="T:System.Web.UI.WebControls.ListItem" /> which represents the specified string in the collection at the specified index location.</summary>
		/// <param name="index">The location in the collection to insert the <see cref="T:System.Web.UI.WebControls.ListItem" />. </param>
		/// <param name="item">A <see cref="T:System.String" /> that represents the item to insert in the collection. </param>
		// Token: 0x060035DC RID: 13788 RVA: 0x000AE3FD File Offset: 0x000AC5FD
		public void Insert(int index, string item)
		{
			this.Insert(index, new ListItem(item));
		}

		/// <summary>Inserts the specified <see cref="T:System.Web.UI.WebControls.ListItem" /> in the collection at the specified index location.</summary>
		/// <param name="index">The location in the collection to insert the <see cref="T:System.Web.UI.WebControls.ListItem" />. </param>
		/// <param name="item">The <see cref="T:System.Web.UI.WebControls.ListItem" /> to add to the collection. </param>
		// Token: 0x060035DD RID: 13789 RVA: 0x000AE40C File Offset: 0x000AC60C
		public void Insert(int index, ListItem item)
		{
			this.listItems.Insert(index, item);
			if (this.marked)
			{
				this.saveAll = true;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Insert(System.Int32,System.Object)" />. </summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="item">The <see cref="T:System.Object" /> to insert into the <see cref="T:System.Collections.IList" />.</param>
		// Token: 0x060035DE RID: 13790 RVA: 0x000AE42A File Offset: 0x000AC62A
		void IList.Insert(int index, object item)
		{
			this.Insert(index, (ListItem)item);
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.IsFixedSize" />.</summary>
		/// <returns>
		///     <see langword="false" />. </returns>
		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x060035DF RID: 13791 RVA: 0x00007722 File Offset: 0x00005922
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.ListItemCollection" /> is read-only.</summary>
		/// <returns>
		///     <see langword="false" /> for all cases.</returns>
		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x060035E0 RID: 13792 RVA: 0x000AE439 File Offset: 0x000AC639
		public bool IsReadOnly
		{
			get
			{
				return this.listItems.IsReadOnly;
			}
		}

		/// <summary>Gets a value indicating whether access to the <see cref="T:System.Web.UI.WebControls.ListItemCollection" /> is synchronized (thread-safe).</summary>
		/// <returns>
		///     <see langword="false" /> for all cases.</returns>
		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x060035E1 RID: 13793 RVA: 0x000AE446 File Offset: 0x000AC646
		public bool IsSynchronized
		{
			get
			{
				return this.listItems.IsSynchronized;
			}
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.WebControls.ListItem" /> at the specified index from the collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.UI.WebControls.ListItem" /> to remove. </param>
		// Token: 0x060035E2 RID: 13794 RVA: 0x000AE453 File Offset: 0x000AC653
		public void RemoveAt(int index)
		{
			this.listItems.RemoveAt(index);
			if (this.marked)
			{
				this.saveAll = true;
			}
		}

		/// <summary>Removes a <see cref="T:System.Web.UI.WebControls.ListItem" /> from the collection that represents the specified string.</summary>
		/// <param name="item">A <see cref="T:System.String" /> that represents the item to remove from the collection. </param>
		// Token: 0x060035E3 RID: 13795 RVA: 0x000AE470 File Offset: 0x000AC670
		public void Remove(string item)
		{
			int num = this.IndexOf(new ListItem(item));
			if (num >= 0)
			{
				this.RemoveAt(num);
			}
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.ListItem" /> from the collection.</summary>
		/// <param name="item">The <see cref="T:System.Web.UI.WebControls.ListItem" /> to remove from the collection. </param>
		// Token: 0x060035E4 RID: 13796 RVA: 0x000AE498 File Offset: 0x000AC698
		public void Remove(ListItem item)
		{
			int num = this.IndexOf(item);
			if (num >= 0)
			{
				this.RemoveAt(num);
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Remove(System.Object)" />. </summary>
		/// <param name="item">The <see cref="T:System.Object" /> to remove from the <see cref="T:System.Collections.IList" />.</param>
		// Token: 0x060035E5 RID: 13797 RVA: 0x000AE4B8 File Offset: 0x000AC6B8
		void IList.Remove(object item)
		{
			this.Remove((ListItem)item);
		}

		/// <summary>Gets the object that can be used to synchronize access to the <see cref="T:System.Web.UI.WebControls.ListItemCollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x060035E6 RID: 13798 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IStateManager.IsTrackingViewState" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the server control is tracking its view state change; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x060035E7 RID: 13799 RVA: 0x000AE4C6 File Offset: 0x000AC6C6
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.marked;
			}
		}

		/// <summary>Loads the previously saved state.</summary>
		/// <param name="state">An <see cref="T:System.Object" /> that represents the state of the <see cref="T:System.Web.UI.WebControls.ListItemCollection" />.</param>
		// Token: 0x060035E8 RID: 13800 RVA: 0x000AE4CE File Offset: 0x000AC6CE
		void IStateManager.LoadViewState(object state)
		{
			this.LoadViewState(state);
		}

		// Token: 0x060035E9 RID: 13801 RVA: 0x000AE4D8 File Offset: 0x000AC6D8
		internal void LoadViewState(object state)
		{
			if (state != null)
			{
				if (state is Pair)
				{
					Pair pair = (Pair)state;
					ArrayList arrayList = (ArrayList)pair.First;
					ArrayList arrayList2 = (ArrayList)pair.Second;
					for (int i = 0; i < arrayList.Count; i++)
					{
						int num = (int)arrayList[i];
						if (num < this.Count)
						{
							this[num].LoadViewState(arrayList2[i]);
						}
						else
						{
							ListItem listItem = new ListItem();
							listItem.LoadViewState(arrayList2[i]);
							this.Add(listItem);
						}
					}
					return;
				}
				Triplet triplet = (Triplet)state;
				this.listItems = new ArrayList();
				this.saveAll = true;
				string[] array = (string[])triplet.First;
				string[] array2 = (string[])triplet.Second;
				bool[] array3 = (bool[])triplet.Third;
				for (int j = 0; j < array.Length; j++)
				{
					this.Add(new ListItem(array[j], array2[j], array3[j]));
				}
			}
		}

		/// <summary>Starts tracking state of changes.</summary>
		// Token: 0x060035EA RID: 13802 RVA: 0x000AE5E0 File Offset: 0x000AC7E0
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x060035EB RID: 13803 RVA: 0x000AE5E8 File Offset: 0x000AC7E8
		internal void TrackViewState()
		{
			this.marked = true;
			for (int i = 0; i < this.Count; i++)
			{
				this[i].TrackViewState();
			}
		}

		/// <summary>Returns object containing state changes. </summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the state of the <see cref="T:System.Web.UI.WebControls.ListItemCollection" />.</returns>
		// Token: 0x060035EC RID: 13804 RVA: 0x000AE619 File Offset: 0x000AC819
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x060035ED RID: 13805 RVA: 0x000AE624 File Offset: 0x000AC824
		internal object SaveViewState()
		{
			if (this.saveAll)
			{
				int count = this.Count;
				object[] array = new string[count];
				object[] array2 = array;
				array = new string[count];
				object[] array3 = array;
				bool[] array4 = new bool[count];
				for (int i = 0; i < count; i++)
				{
					array2[i] = this[i].Text;
					array3[i] = this[i].Value;
					array4[i] = this[i].Enabled;
				}
				return new Triplet(array2, array3, array4);
			}
			ArrayList arrayList = new ArrayList(4);
			ArrayList arrayList2 = new ArrayList(4);
			for (int j = 0; j < this.Count; j++)
			{
				object obj = this[j].SaveViewState();
				if (obj != null)
				{
					arrayList.Add(j);
					arrayList2.Add(obj);
				}
			}
			if (arrayList.Count > 0)
			{
				return new Pair(arrayList, arrayList2);
			}
			return null;
		}

		// Token: 0x040021CD RID: 8653
		private ArrayList listItems;

		// Token: 0x040021CE RID: 8654
		private bool marked;

		// Token: 0x040021CF RID: 8655
		private bool saveAll;
	}
}
