using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.TreeNode" /> objects in the <see cref="T:System.Web.UI.WebControls.TreeView" /> control. This class cannot be inherited.</summary>
	// Token: 0x020004FC RID: 1276
	public sealed class TreeNodeCollection : ICollection, IEnumerable, IStateManager
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> class using the default values.</summary>
		// Token: 0x06003FF6 RID: 16374 RVA: 0x000CE68E File Offset: 0x000CC88E
		public TreeNodeCollection()
			: this(null, true)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> class using the specified parent node (or owner).</summary>
		/// <param name="owner">The <see cref="T:System.Web.UI.WebControls.TreeNode" /> object that represents the parent node of the collection. </param>
		// Token: 0x06003FF7 RID: 16375 RVA: 0x000CE698 File Offset: 0x000CC898
		public TreeNodeCollection(TreeNode owner)
			: this(owner, true)
		{
		}

		// Token: 0x06003FF8 RID: 16376 RVA: 0x000CE6A2 File Offset: 0x000CC8A2
		internal TreeNodeCollection(TreeNode owner, bool updateParent)
		{
			this._owner = owner;
			this._list = new List<TreeNode>();
			this._updateParent = updateParent;
		}

		/// <summary>Gets the number of items in the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> object.</summary>
		/// <returns>The number of items in the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" />.</returns>
		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x06003FF9 RID: 16377 RVA: 0x000CE6C3 File Offset: 0x000CC8C3
		public int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		/// <summary>Gets a value indicating whether access to the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> is synchronized (thread safe).</summary>
		/// <returns>
		///     <see langword="false" />.</returns>
		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x06003FFA RID: 16378 RVA: 0x000CE6D0 File Offset: 0x000CC8D0
		public bool IsSynchronized
		{
			get
			{
				return ((ICollection)this._list).IsSynchronized;
			}
		}

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x06003FFB RID: 16379 RVA: 0x000CE6DD File Offset: 0x000CC8DD
		private List<TreeNodeCollection.LogItem> Log
		{
			get
			{
				if (this._log == null)
				{
					this._log = new List<TreeNodeCollection.LogItem>();
				}
				return this._log;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> object.</summary>
		/// <returns>A <see cref="T:System.Object" /> that can be used to synchronize access to the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" />.</returns>
		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x06003FFC RID: 16380 RVA: 0x000CE6F8 File Offset: 0x000CC8F8
		public object SyncRoot
		{
			get
			{
				return ((ICollection)this._list).SyncRoot;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.TreeNode" /> object at the specified index in the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> object.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to retrieve. </param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.TreeNode" /> object at the specified index in the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" />.</returns>
		// Token: 0x170012B7 RID: 4791
		public TreeNode this[int index]
		{
			get
			{
				return this._list[index];
			}
		}

		/// <summary>Appends the specified <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to the end of the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> object.</summary>
		/// <param name="child">The <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to append. </param>
		// Token: 0x06003FFE RID: 16382 RVA: 0x000CE713 File Offset: 0x000CC913
		public void Add(TreeNode child)
		{
			this.AddAt(this.Count, child);
		}

		/// <summary>Inserts the specified <see cref="T:System.Web.UI.WebControls.TreeNode" /> object in a <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> object at the specified index location.</summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:System.Web.UI.WebControls.TreeNode" /> object. </param>
		/// <param name="child">The <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to add. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="child" /> is <see langword="null" />.</exception>
		// Token: 0x06003FFF RID: 16383 RVA: 0x000CE724 File Offset: 0x000CC924
		public void AddAt(int index, TreeNode child)
		{
			if (child == null)
			{
				throw new ArgumentNullException("child");
			}
			if (this._updateParent)
			{
				if (child.Owner != null && child.Parent == null)
				{
					child.Owner.Nodes.Remove(child);
				}
				if (child.Parent != null)
				{
					child.Parent.ChildNodes.Remove(child);
				}
				if (this._owner != null)
				{
					child.SetParent(this._owner);
					child.SetOwner(this._owner.Owner);
				}
			}
			this._list.Insert(index, child);
			this._version++;
			if (this._isTrackingViewState)
			{
				((IStateManager)child).TrackViewState();
				child.SetDirty();
			}
			this.Log.Add(new TreeNodeCollection.LogItem(TreeNodeCollection.LogItemType.Insert, index, this._isTrackingViewState));
		}

		/// <summary>Empties the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> object.</summary>
		// Token: 0x06004000 RID: 16384 RVA: 0x000CE7F0 File Offset: 0x000CC9F0
		public void Clear()
		{
			if (this.Count == 0)
			{
				return;
			}
			if (this._owner != null)
			{
				TreeView owner = this._owner.Owner;
				if (owner != null)
				{
					if (owner.CheckedNodes.Count != 0)
					{
						owner.CheckedNodes.Clear();
					}
					for (TreeNode treeNode = owner.SelectedNode; treeNode != null; treeNode = treeNode.Parent)
					{
						if (this.Contains(treeNode))
						{
							owner.SetSelectedNode(null);
							break;
						}
					}
				}
			}
			foreach (TreeNode treeNode2 in this._list)
			{
				treeNode2.SetParent(null);
			}
			this._list.Clear();
			this._version++;
			if (this._isTrackingViewState)
			{
				this.Log.Clear();
			}
			this.Log.Add(new TreeNodeCollection.LogItem(TreeNodeCollection.LogItemType.Clear, 0, this._isTrackingViewState));
		}

		/// <summary>Copies all the items from the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> object to a compatible one-dimensional array of <see cref="T:System.Web.UI.WebControls.TreeNode" /> objects, starting at the specified index in the target array.</summary>
		/// <param name="nodeArray">A zero-based array of <see cref="T:System.Web.UI.WebControls.TreeNode" /> objects that receives the copied items from the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" />.</param>
		/// <param name="index">The position in the target array at which to start receiving the copied content.</param>
		// Token: 0x06004001 RID: 16385 RVA: 0x00095A9D File Offset: 0x00093C9D
		public void CopyTo(TreeNode[] nodeArray, int index)
		{
			((ICollection)this).CopyTo(nodeArray, index);
		}

		/// <summary>Determines whether the specified <see cref="T:System.Web.UI.WebControls.TreeNode" /> object is in the collection.</summary>
		/// <param name="c">The <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to find. </param>
		/// <returns>
		///     <see langword="true" /> if the specified <see cref="T:System.Web.UI.WebControls.TreeNode" /> object is contained in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004002 RID: 16386 RVA: 0x000CE8E4 File Offset: 0x000CCAE4
		public bool Contains(TreeNode c)
		{
			return this._list.Contains(c);
		}

		// Token: 0x06004003 RID: 16387 RVA: 0x000CE8F4 File Offset: 0x000CCAF4
		internal TreeNode FindNode(string[] path, int pos)
		{
			if (pos == path.Length)
			{
				return this._owner;
			}
			string text = TreeView.UnEscape(path[pos]);
			for (int i = 0; i < this.Count; i++)
			{
				TreeNode treeNode = this[i];
				if (treeNode.Value == text)
				{
					return treeNode.ChildNodes.FindNode(path, pos + 1);
				}
			}
			return null;
		}

		/// <summary>Returns an enumerator that can be used to iterate through a <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> object.</summary>
		/// <returns>An enumerator that can be used to iterate through the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" />.</returns>
		// Token: 0x06004004 RID: 16388 RVA: 0x000CE94F File Offset: 0x000CCB4F
		public IEnumerator GetEnumerator()
		{
			return new TreeNodeCollection.TreeNodeCollectionEnumerator(this);
		}

		/// <summary>Determines the index of the specified <see cref="T:System.Web.UI.WebControls.TreeNode" /> object.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to locate. </param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> within the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x06004005 RID: 16389 RVA: 0x000CE957 File Offset: 0x000CCB57
		public int IndexOf(TreeNode value)
		{
			return this._list.IndexOf(value);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.TreeNode" /> object from the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> object.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to remove. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06004006 RID: 16390 RVA: 0x000CE968 File Offset: 0x000CCB68
		public void Remove(TreeNode value)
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

		/// <summary>Removes the <see cref="T:System.Web.UI.WebControls.TreeNode" /> object at the specified index location from the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> object.</summary>
		/// <param name="index">The zero-based index location of the node to remove. </param>
		// Token: 0x06004007 RID: 16391 RVA: 0x000CE99C File Offset: 0x000CCB9C
		public void RemoveAt(int index)
		{
			TreeNode treeNode = this._list[index];
			if (this._updateParent)
			{
				TreeView owner = treeNode.Owner;
				if (owner != null)
				{
					if (owner.CheckedNodes.Count != 0)
					{
						TreeNodeCollection.UnCheckUnSelectRecursive(treeNode);
					}
					else
					{
						for (TreeNode treeNode2 = owner.SelectedNode; treeNode2 != null; treeNode2 = treeNode2.Parent)
						{
							if (treeNode2 == treeNode)
							{
								owner.SetSelectedNode(null);
								break;
							}
						}
					}
				}
				treeNode.SetParent(null);
			}
			this._list.RemoveAt(index);
			this._version++;
			this.Log.Add(new TreeNodeCollection.LogItem(TreeNodeCollection.LogItemType.Remove, index, this._isTrackingViewState));
		}

		// Token: 0x06004008 RID: 16392 RVA: 0x000CEA38 File Offset: 0x000CCC38
		internal void SetDirty()
		{
			foreach (TreeNodeCollection.LogItem logItem in this.Log)
			{
				logItem.Tracked = true;
			}
			for (int i = 0; i < this.Count; i++)
			{
				this[i].SetDirty();
			}
		}

		// Token: 0x06004009 RID: 16393 RVA: 0x000CEAA8 File Offset: 0x000CCCA8
		private static void UnCheckUnSelectRecursive(TreeNode node)
		{
			TreeNodeCollection checkedNodes = node.Owner.CheckedNodes;
			if (node.Checked)
			{
				checkedNodes.Remove(node);
			}
			TreeNode treeNode = node.Owner.SelectedNode;
			if (node == treeNode)
			{
				node.Owner.SetSelectedNode(null);
				treeNode = null;
			}
			if (treeNode != null || checkedNodes.Count != 0)
			{
				foreach (object obj in node.ChildNodes)
				{
					TreeNode treeNode2 = (TreeNode)obj;
					TreeNodeCollection.UnCheckUnSelectRecursive(treeNode2);
				}
			}
		}

		/// <summary>Copies all the items from the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> object to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index in the target array.</summary>
		/// <param name="array">A zero-based <see cref="T:System.Array" /> object that receives the copied items from the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" />. </param>
		/// <param name="index">The position in the target array at which to start receiving the copied content. </param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="array" /> is not an array of <see cref="T:System.Web.UI.WebControls.TreeNode" /> objects.</exception>
		// Token: 0x0600400A RID: 16394 RVA: 0x000CEB48 File Offset: 0x000CCD48
		void ICollection.CopyTo(Array array, int index)
		{
			if (!(array is TreeNode[]))
			{
				throw new ArgumentException(SR.GetString("TreeNodeCollection_InvalidArrayType"), "array");
			}
			this._list.CopyTo((TreeNode[])array, index);
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> object is saving changes to its view state.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is marked to save its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x0600400B RID: 16395 RVA: 0x000CEB79 File Offset: 0x000CCD79
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTrackingViewState;
			}
		}

		/// <summary>Loads the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> object's previously saved view state.</summary>
		/// <param name="state">A <see cref="T:System.Object" /> that contains the saved view state values. </param>
		// Token: 0x0600400C RID: 16396 RVA: 0x000CEB84 File Offset: 0x000CCD84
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
						TreeNodeCollection.LogItemType logItemType = (TreeNodeCollection.LogItemType)int.Parse(array3[0], CultureInfo.InvariantCulture);
						int num = int.Parse(array3[1], CultureInfo.InvariantCulture);
						if (logItemType == TreeNodeCollection.LogItemType.Insert)
						{
							if (this._owner != null && this._owner.Owner != null)
							{
								this.AddAt(num, this._owner.Owner.CreateNode());
							}
							else
							{
								this.AddAt(num, new TreeNode());
							}
						}
						else if (logItemType == TreeNodeCollection.LogItemType.Remove)
						{
							this.RemoveAt(num);
						}
						else if (logItemType == TreeNodeCollection.LogItemType.Clear)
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

		/// <summary>Saves the changes to view state to a <see cref="T:System.Object" />.</summary>
		/// <returns>The <see cref="T:System.Object" /> that contains the view state changes.</returns>
		// Token: 0x0600400D RID: 16397 RVA: 0x000CECA0 File Offset: 0x000CCEA0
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
					TreeNodeCollection.LogItem logItem = this._log[i];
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

		/// <summary>Instructs the <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> to track changes to its view state.</summary>
		// Token: 0x0600400E RID: 16398 RVA: 0x000CEDA4 File Offset: 0x000CCFA4
		void IStateManager.TrackViewState()
		{
			this._isTrackingViewState = true;
			for (int i = 0; i < this.Count; i++)
			{
				((IStateManager)this[i]).TrackViewState();
			}
		}

		// Token: 0x04002461 RID: 9313
		private List<TreeNode> _list;

		// Token: 0x04002462 RID: 9314
		private TreeNode _owner;

		// Token: 0x04002463 RID: 9315
		private bool _updateParent;

		// Token: 0x04002464 RID: 9316
		private int _version;

		// Token: 0x04002465 RID: 9317
		private bool _isTrackingViewState;

		// Token: 0x04002466 RID: 9318
		private List<TreeNodeCollection.LogItem> _log;

		// Token: 0x020009C7 RID: 2503
		private class LogItem
		{
			// Token: 0x06006C57 RID: 27735 RVA: 0x001836F3 File Offset: 0x001818F3
			public LogItem(TreeNodeCollection.LogItemType type, int index, bool tracked)
			{
				this._type = type;
				this._index = index;
				this._tracked = tracked;
			}

			// Token: 0x17001DE1 RID: 7649
			// (get) Token: 0x06006C58 RID: 27736 RVA: 0x00183710 File Offset: 0x00181910
			public int Index
			{
				get
				{
					return this._index;
				}
			}

			// Token: 0x17001DE2 RID: 7650
			// (get) Token: 0x06006C59 RID: 27737 RVA: 0x00183718 File Offset: 0x00181918
			// (set) Token: 0x06006C5A RID: 27738 RVA: 0x00183720 File Offset: 0x00181920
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

			// Token: 0x17001DE3 RID: 7651
			// (get) Token: 0x06006C5B RID: 27739 RVA: 0x00183729 File Offset: 0x00181929
			public TreeNodeCollection.LogItemType Type
			{
				get
				{
					return this._type;
				}
			}

			// Token: 0x040039A9 RID: 14761
			private TreeNodeCollection.LogItemType _type;

			// Token: 0x040039AA RID: 14762
			private int _index;

			// Token: 0x040039AB RID: 14763
			private bool _tracked;
		}

		// Token: 0x020009C8 RID: 2504
		private enum LogItemType
		{
			// Token: 0x040039AD RID: 14765
			Insert,
			// Token: 0x040039AE RID: 14766
			Remove,
			// Token: 0x040039AF RID: 14767
			Clear
		}

		// Token: 0x020009C9 RID: 2505
		private class TreeNodeCollectionEnumerator : IEnumerator
		{
			// Token: 0x06006C5C RID: 27740 RVA: 0x00183731 File Offset: 0x00181931
			internal TreeNodeCollectionEnumerator(TreeNodeCollection list)
			{
				this.list = list;
				this.index = -1;
				this.version = list._version;
			}

			// Token: 0x06006C5D RID: 27741 RVA: 0x00183754 File Offset: 0x00181954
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

			// Token: 0x17001DE4 RID: 7652
			// (get) Token: 0x06006C5E RID: 27742 RVA: 0x001837D2 File Offset: 0x001819D2
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17001DE5 RID: 7653
			// (get) Token: 0x06006C5F RID: 27743 RVA: 0x001837DC File Offset: 0x001819DC
			public TreeNode Current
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

			// Token: 0x06006C60 RID: 27744 RVA: 0x0018382B File Offset: 0x00181A2B
			public void Reset()
			{
				if (this.version != this.list._version)
				{
					throw new InvalidOperationException(SR.GetString("ListEnumVersionMismatch"));
				}
				this.currentElement = null;
				this.index = -1;
			}

			// Token: 0x040039B0 RID: 14768
			private TreeNodeCollection list;

			// Token: 0x040039B1 RID: 14769
			private int index;

			// Token: 0x040039B2 RID: 14770
			private int version;

			// Token: 0x040039B3 RID: 14771
			private TreeNode currentElement;
		}
	}
}
