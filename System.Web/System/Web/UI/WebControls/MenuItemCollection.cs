using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of menu items in a <see cref="T:System.Web.UI.WebControls.Menu" /> control. This class cannot be inherited.</summary>
	// Token: 0x02000471 RID: 1137
	public sealed class MenuItemCollection : ICollection, IEnumerable, IStateManager
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> class using the default values.</summary>
		// Token: 0x06003825 RID: 14373 RVA: 0x000B6BFA File Offset: 0x000B4DFA
		public MenuItemCollection()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> class using the specified parent menu item (or owner).</summary>
		/// <param name="owner">A <see cref="T:System.Web.UI.WebControls.MenuItem" /> that represents the parent menu item of the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" />.</param>
		// Token: 0x06003826 RID: 14374 RVA: 0x000B6C03 File Offset: 0x000B4E03
		public MenuItemCollection(MenuItem owner)
		{
			this._owner = owner;
			this._list = new List<MenuItem>();
		}

		/// <summary>Gets the number of menu items contained in the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object.</summary>
		/// <returns>The number of menu items contained in the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object.</returns>
		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x06003827 RID: 14375 RVA: 0x000B6C1D File Offset: 0x000B4E1D
		public int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		/// <summary>Gets a value indicating whether access to the <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object is synchronized (thread safe).</summary>
		/// <returns>Always returns <see langword="false" />.</returns>
		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x06003828 RID: 14376 RVA: 0x000B6C2A File Offset: 0x000B4E2A
		public bool IsSynchronized
		{
			get
			{
				return ((ICollection)this._list).IsSynchronized;
			}
		}

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x06003829 RID: 14377 RVA: 0x000B6C37 File Offset: 0x000B4E37
		private List<MenuItemCollection.LogItem> Log
		{
			get
			{
				if (this._log == null)
				{
					this._log = new List<MenuItemCollection.LogItem>();
				}
				return this._log;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object.</summary>
		/// <returns>An <see cref="T:System.Object" /> that can be used to synchronize access to the <see cref="T:System.Web.UI.WebControls.MenuItemCollection" />.</returns>
		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x0600382A RID: 14378 RVA: 0x000B6C52 File Offset: 0x000B4E52
		public object SyncRoot
		{
			get
			{
				return ((ICollection)this._list).SyncRoot;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.MenuItem" /> object at the specified index in the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.UI.WebControls.MenuItem" /> to retrieve.</param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.MenuItem" /> at the specified index in the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" />.</returns>
		// Token: 0x1700107C RID: 4220
		public MenuItem this[int index]
		{
			get
			{
				return this._list[index];
			}
		}

		/// <summary>Appends the specified <see cref="T:System.Web.UI.WebControls.MenuItem" /> object to the end of the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object.</summary>
		/// <param name="child">The <see cref="T:System.Web.UI.WebControls.MenuItem" /> to append to the end of the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="child" /> is <see langword="null" />.</exception>
		// Token: 0x0600382C RID: 14380 RVA: 0x000B6C6D File Offset: 0x000B4E6D
		public void Add(MenuItem child)
		{
			this.AddAt(this._list.Count, child);
		}

		/// <summary>Inserts the specified <see cref="T:System.Web.UI.WebControls.MenuItem" /> object in the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object at the specified index location.</summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:System.Web.UI.WebControls.MenuItem" />.</param>
		/// <param name="child">The <see cref="T:System.Web.UI.WebControls.MenuItem" /> to insert.</param>
		// Token: 0x0600382D RID: 14381 RVA: 0x000B6C84 File Offset: 0x000B4E84
		public void AddAt(int index, MenuItem child)
		{
			if (child == null)
			{
				throw new ArgumentNullException("child");
			}
			if (child.Owner != null && child.Parent == null)
			{
				child.Owner.Items.Remove(child);
			}
			if (child.Parent != null)
			{
				child.Parent.ChildItems.Remove(child);
			}
			if (this._owner != null)
			{
				child.SetParent(this._owner);
				child.SetOwner(this._owner.Owner);
			}
			this._list.Insert(index, child);
			this._version++;
			if (this._isTrackingViewState)
			{
				((IStateManager)child).TrackViewState();
				child.SetDirty();
			}
			this.Log.Add(new MenuItemCollection.LogItem(MenuItemCollection.LogItemType.Insert, index, this._isTrackingViewState));
		}

		/// <summary>Removes all items from the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object.</summary>
		// Token: 0x0600382E RID: 14382 RVA: 0x000B6D48 File Offset: 0x000B4F48
		public void Clear()
		{
			if (this.Count == 0)
			{
				return;
			}
			if (this._owner != null)
			{
				Menu owner = this._owner.Owner;
				if (owner != null)
				{
					for (MenuItem menuItem = owner.SelectedItem; menuItem != null; menuItem = menuItem.Parent)
					{
						if (this.Contains(menuItem))
						{
							owner.SetSelectedItem(null);
							break;
						}
					}
				}
			}
			foreach (MenuItem menuItem2 in this._list)
			{
				menuItem2.SetParent(null);
			}
			this._list.Clear();
			this._version++;
			if (this._isTrackingViewState)
			{
				this.Log.Clear();
			}
			this.Log.Add(new MenuItemCollection.LogItem(MenuItemCollection.LogItemType.Clear, 0, this._isTrackingViewState));
		}

		/// <summary>Copies all the items from the <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index in the target array.</summary>
		/// <param name="array">A zero-based <see cref="T:System.Array" /> that receives the copied items from the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" />.</param>
		/// <param name="index">The position in the target array at which to start receiving the copied content.</param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="array" /> is not an array of <see cref="T:System.Web.UI.WebControls.MenuItem" /> objects.</exception>
		// Token: 0x0600382F RID: 14383 RVA: 0x000B6E24 File Offset: 0x000B5024
		public void CopyTo(Array array, int index)
		{
			if (!(array is MenuItem[]))
			{
				throw new ArgumentException(SR.GetString("MenuItemCollection_InvalidArrayType"), "array");
			}
			this._list.CopyTo((MenuItem[])array, index);
		}

		/// <summary>Copies all the items from the <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object to a compatible one-dimensional array of <see cref="T:System.Web.UI.WebControls.MenuItem" /> objects, starting at the specified index in the target array.</summary>
		/// <param name="array">A zero-based array of <see cref="T:System.Web.UI.WebControls.MenuItem" /> objects that receives the copied items from the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" />.</param>
		/// <param name="index">The position in the target array at which to start receiving the copied content.</param>
		// Token: 0x06003830 RID: 14384 RVA: 0x000B6E55 File Offset: 0x000B5055
		public void CopyTo(MenuItem[] array, int index)
		{
			this._list.CopyTo(array, index);
		}

		/// <summary>Determines whether the specified <see cref="T:System.Web.UI.WebControls.MenuItem" /> object is in the collection.</summary>
		/// <param name="c">The <see cref="T:System.Web.UI.WebControls.MenuItem" /> to find.</param>
		/// <returns>
		///     <see langword="true" /> if the specified <see cref="T:System.Web.UI.WebControls.MenuItem" /> object is contained in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003831 RID: 14385 RVA: 0x000B6E64 File Offset: 0x000B5064
		public bool Contains(MenuItem c)
		{
			return this._list.Contains(c);
		}

		// Token: 0x06003832 RID: 14386 RVA: 0x000B6E74 File Offset: 0x000B5074
		internal MenuItem FindItem(string[] path, int pos)
		{
			if (pos == path.Length)
			{
				return this._owner;
			}
			string text = TreeView.UnEscape(path[pos]);
			for (int i = 0; i < this.Count; i++)
			{
				MenuItem menuItem = this._list[i];
				if (menuItem.Value == text)
				{
					return menuItem.ChildItems.FindItem(path, pos + 1);
				}
			}
			return null;
		}

		/// <summary>Returns an enumerator that can be used to iterate through the items in the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object.</summary>
		/// <returns>An enumerator that can be used to iterate through the items in the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" />.</returns>
		// Token: 0x06003833 RID: 14387 RVA: 0x000B6ED4 File Offset: 0x000B50D4
		public IEnumerator GetEnumerator()
		{
			return new MenuItemCollection.MenuItemCollectionEnumerator(this);
		}

		/// <summary>Determines the index of the specified <see cref="T:System.Web.UI.WebControls.MenuItem" /> object in the collection.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.MenuItem" /> to locate.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> within the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x06003834 RID: 14388 RVA: 0x000B6EDC File Offset: 0x000B50DC
		public int IndexOf(MenuItem value)
		{
			return this._list.IndexOf(value);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.MenuItem" /> object from the <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.MenuItem" /> object to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06003835 RID: 14389 RVA: 0x000B6EEC File Offset: 0x000B50EC
		public void Remove(MenuItem value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int num = this._list.IndexOf(value);
			if (num != -1)
			{
				this.RemoveAt(num);
			}
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.WebControls.MenuItem" /> object at the specified index location from the current <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object.</summary>
		/// <param name="index">The zero-based index location of the menu item to remove.</param>
		// Token: 0x06003836 RID: 14390 RVA: 0x000B6F20 File Offset: 0x000B5120
		public void RemoveAt(int index)
		{
			MenuItem menuItem = this._list[index];
			Menu owner = menuItem.Owner;
			if (owner != null)
			{
				for (MenuItem menuItem2 = owner.SelectedItem; menuItem2 != null; menuItem2 = menuItem2.Parent)
				{
					if (menuItem2 == menuItem)
					{
						owner.SetSelectedItem(null);
						break;
					}
				}
			}
			menuItem.SetParent(null);
			this._list.RemoveAt(index);
			this._version++;
			this.Log.Add(new MenuItemCollection.LogItem(MenuItemCollection.LogItemType.Remove, index, this._isTrackingViewState));
		}

		// Token: 0x06003837 RID: 14391 RVA: 0x000B6FA0 File Offset: 0x000B51A0
		internal void SetDirty()
		{
			foreach (MenuItemCollection.LogItem logItem in this.Log)
			{
				logItem.Tracked = true;
			}
			for (int i = 0; i < this.Count; i++)
			{
				this[i].SetDirty();
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object is saving changes to its view state.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is marked to save its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x06003838 RID: 14392 RVA: 0x000B7010 File Offset: 0x000B5210
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTrackingViewState;
			}
		}

		/// <summary>Loads the <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object's previously saved view state.</summary>
		/// <param name="state">An <see cref="T:System.Object" /> that contains the saved view state values.</param>
		// Token: 0x06003839 RID: 14393 RVA: 0x000B7018 File Offset: 0x000B5218
		void IStateManager.LoadViewState(object state)
		{
			object[] array = (object[])state;
			if (array != null)
			{
				if (array[0] != null)
				{
					string text = (string)array[0];
					string[] array2 = text.Split(new char[] { ',' });
					for (int i = 0; i < array2.Length; i++)
					{
						string[] array3 = array2[i].Split(new char[] { ':' });
						MenuItemCollection.LogItemType logItemType = (MenuItemCollection.LogItemType)int.Parse(array3[0], CultureInfo.InvariantCulture);
						int num = int.Parse(array3[1], CultureInfo.InvariantCulture);
						if (logItemType == MenuItemCollection.LogItemType.Insert)
						{
							this.AddAt(num, new MenuItem());
						}
						else if (logItemType == MenuItemCollection.LogItemType.Remove)
						{
							this.RemoveAt(num);
						}
						else if (logItemType == MenuItemCollection.LogItemType.Clear)
						{
							this.Clear();
						}
					}
				}
				for (int j = 0; j < array.Length - 1; j++)
				{
					if (array[j + 1] != null && this[j] != null)
					{
						((IStateManager)this[j]).LoadViewState(array[j + 1]);
					}
				}
			}
		}

		/// <summary>Saves the changes to view state to an <see cref="T:System.Object" />.</summary>
		/// <returns>The <see cref="T:System.Object" /> that contains the view state changes.</returns>
		// Token: 0x0600383A RID: 14394 RVA: 0x000B7100 File Offset: 0x000B5300
		object IStateManager.SaveViewState()
		{
			object[] array = new object[this.Count + 1];
			bool flag = false;
			if (this._log != null && this._log.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				for (int i = 0; i < this._log.Count; i++)
				{
					MenuItemCollection.LogItem logItem = this._log[i];
					if (logItem.Tracked)
					{
						stringBuilder.Append((int)logItem.Type);
						stringBuilder.Append(":");
						stringBuilder.Append(logItem.Index);
						if (i < this._log.Count - 1)
						{
							stringBuilder.Append(",");
						}
						num++;
					}
				}
				if (num > 0)
				{
					array[0] = stringBuilder.ToString();
					flag = true;
				}
			}
			for (int j = 0; j < this.Count; j++)
			{
				array[j + 1] = ((IStateManager)this[j]).SaveViewState();
				if (array[j + 1] != null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return null;
			}
			return array;
		}

		/// <summary>Instructs the <see cref="T:System.Web.UI.WebControls.MenuItemCollection" /> object to track changes to its view state.</summary>
		// Token: 0x0600383B RID: 14395 RVA: 0x000B7204 File Offset: 0x000B5404
		void IStateManager.TrackViewState()
		{
			this._isTrackingViewState = true;
			for (int i = 0; i < this.Count; i++)
			{
				((IStateManager)this[i]).TrackViewState();
			}
		}

		// Token: 0x04002271 RID: 8817
		private List<MenuItem> _list;

		// Token: 0x04002272 RID: 8818
		private MenuItem _owner;

		// Token: 0x04002273 RID: 8819
		private int _version;

		// Token: 0x04002274 RID: 8820
		private bool _isTrackingViewState;

		// Token: 0x04002275 RID: 8821
		private List<MenuItemCollection.LogItem> _log;

		// Token: 0x020009AB RID: 2475
		private class LogItem
		{
			// Token: 0x06006BD1 RID: 27601 RVA: 0x00181CA9 File Offset: 0x0017FEA9
			public LogItem(MenuItemCollection.LogItemType type, int index, bool tracked)
			{
				this._type = type;
				this._index = index;
				this._tracked = tracked;
			}

			// Token: 0x17001DBA RID: 7610
			// (get) Token: 0x06006BD2 RID: 27602 RVA: 0x00181CC6 File Offset: 0x0017FEC6
			public int Index
			{
				get
				{
					return this._index;
				}
			}

			// Token: 0x17001DBB RID: 7611
			// (get) Token: 0x06006BD3 RID: 27603 RVA: 0x00181CCE File Offset: 0x0017FECE
			// (set) Token: 0x06006BD4 RID: 27604 RVA: 0x00181CD6 File Offset: 0x0017FED6
			public bool Tracked
			{
				get
				{
					return this._tracked;
				}
				set
				{
					this._tracked = value;
				}
			}

			// Token: 0x17001DBC RID: 7612
			// (get) Token: 0x06006BD5 RID: 27605 RVA: 0x00181CDF File Offset: 0x0017FEDF
			public MenuItemCollection.LogItemType Type
			{
				get
				{
					return this._type;
				}
			}

			// Token: 0x0400394D RID: 14669
			private MenuItemCollection.LogItemType _type;

			// Token: 0x0400394E RID: 14670
			private int _index;

			// Token: 0x0400394F RID: 14671
			private bool _tracked;
		}

		// Token: 0x020009AC RID: 2476
		private enum LogItemType
		{
			// Token: 0x04003951 RID: 14673
			Insert,
			// Token: 0x04003952 RID: 14674
			Remove,
			// Token: 0x04003953 RID: 14675
			Clear
		}

		// Token: 0x020009AD RID: 2477
		private class MenuItemCollectionEnumerator : IEnumerator
		{
			// Token: 0x06006BD6 RID: 27606 RVA: 0x00181CE7 File Offset: 0x0017FEE7
			internal MenuItemCollectionEnumerator(MenuItemCollection list)
			{
				this.list = list;
				this.index = -1;
				this.version = list._version;
			}

			// Token: 0x06006BD7 RID: 27607 RVA: 0x00181D0C File Offset: 0x0017FF0C
			public bool MoveNext()
			{
				if (this.version != this.list._version)
				{
					throw new InvalidOperationException(SR.GetString("ListEnumVersionMismatch"));
				}
				if (this.index < this.list.Count - 1)
				{
					this.index++;
					this.currentElement = this.list[this.index];
					return true;
				}
				this.index = this.list.Count;
				return false;
			}

			// Token: 0x17001DBD RID: 7613
			// (get) Token: 0x06006BD8 RID: 27608 RVA: 0x00181D8A File Offset: 0x0017FF8A
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17001DBE RID: 7614
			// (get) Token: 0x06006BD9 RID: 27609 RVA: 0x00181D94 File Offset: 0x0017FF94
			public MenuItem Current
			{
				get
				{
					if (this.index == -1)
					{
						throw new InvalidOperationException(SR.GetString("ListEnumCurrentOutOfRange"));
					}
					if (this.index >= this.list.Count)
					{
						throw new InvalidOperationException(SR.GetString("ListEnumCurrentOutOfRange"));
					}
					return this.currentElement;
				}
			}

			// Token: 0x06006BDA RID: 27610 RVA: 0x00181DE3 File Offset: 0x0017FFE3
			public void Reset()
			{
				if (this.version != this.list._version)
				{
					throw new InvalidOperationException(SR.GetString("ListEnumVersionMismatch"));
				}
				this.currentElement = null;
				this.index = -1;
			}

			// Token: 0x04003954 RID: 14676
			private MenuItemCollection list;

			// Token: 0x04003955 RID: 14677
			private int index;

			// Token: 0x04003956 RID: 14678
			private int version;

			// Token: 0x04003957 RID: 14679
			private MenuItem currentElement;
		}
	}
}
