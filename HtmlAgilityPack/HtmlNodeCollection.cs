using System;
using System.Collections;
using System.Collections.Generic;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents a combined list and collection of HTML nodes.
	/// </summary>
	// Token: 0x0200000F RID: 15
	public class HtmlNodeCollection : IList<HtmlNode>, ICollection<HtmlNode>, IEnumerable<HtmlNode>, IEnumerable
	{
		/// <summary>
		/// Initialize the HtmlNodeCollection with the base parent node
		/// </summary>
		/// <param name="parentnode">The base node of the collection</param>
		// Token: 0x06000130 RID: 304 RVA: 0x0000A350 File Offset: 0x00008550
		public HtmlNodeCollection(HtmlNode parentnode)
		{
			this._parentnode = parentnode;
		}

		/// <summary>
		/// Gets a given node from the list.
		/// </summary>
		// Token: 0x1700003C RID: 60
		public int this[HtmlNode node]
		{
			get
			{
				int nodeIndex = this.GetNodeIndex(node);
				if (nodeIndex == -1)
				{
					throw new ArgumentOutOfRangeException("node", "Node \"" + node.CloneNode(false).OuterHtml + "\" was not found in the collection");
				}
				return nodeIndex;
			}
		}

		/// <summary>
		/// Get node with tag name
		/// </summary>
		/// <param name="nodeName"></param>
		/// <returns></returns>
		// Token: 0x1700003D RID: 61
		public HtmlNode this[string nodeName]
		{
			get
			{
				nodeName = nodeName.ToLower();
				for (int i = 0; i < this._items.Count; i++)
				{
					if (this._items[i].Name.Equals(nodeName))
					{
						return this._items[i];
					}
				}
				return null;
			}
		}

		/// <summary>
		/// Gets the number of elements actually contained in the list.
		/// </summary>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000A3F2 File Offset: 0x000085F2
		public int Count
		{
			get
			{
				return this._items.Count;
			}
		}

		/// <summary>
		/// Is collection read only
		/// </summary>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000134 RID: 308 RVA: 0x000024AD File Offset: 0x000006AD
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets the node at the specified index.
		/// </summary>
		// Token: 0x17000040 RID: 64
		public HtmlNode this[int index]
		{
			get
			{
				return this._items[index];
			}
			set
			{
				this._items[index] = value;
			}
		}

		/// <summary>
		/// Add node to the collection
		/// </summary>
		/// <param name="node"></param>
		// Token: 0x06000137 RID: 311 RVA: 0x0000A41C File Offset: 0x0000861C
		public void Add(HtmlNode node)
		{
			this._items.Add(node);
		}

		/// <summary>
		/// Clears out the collection of HtmlNodes. Removes each nodes reference to parentnode, nextnode and prevnode
		/// </summary>
		// Token: 0x06000138 RID: 312 RVA: 0x0000A42C File Offset: 0x0000862C
		public void Clear()
		{
			foreach (HtmlNode htmlNode in this._items)
			{
				htmlNode.ParentNode = null;
				htmlNode.NextSibling = null;
				htmlNode.PreviousSibling = null;
			}
			this._items.Clear();
		}

		/// <summary>
		/// Gets existence of node in collection
		/// </summary>
		/// <param name="item"></param>
		/// <returns></returns>
		// Token: 0x06000139 RID: 313 RVA: 0x0000A498 File Offset: 0x00008698
		public bool Contains(HtmlNode item)
		{
			return this._items.Contains(item);
		}

		/// <summary>
		/// Copy collection to array
		/// </summary>
		/// <param name="array"></param>
		/// <param name="arrayIndex"></param>
		// Token: 0x0600013A RID: 314 RVA: 0x0000A4A6 File Offset: 0x000086A6
		public void CopyTo(HtmlNode[] array, int arrayIndex)
		{
			this._items.CopyTo(array, arrayIndex);
		}

		/// <summary>
		/// Get Enumerator
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600013B RID: 315 RVA: 0x0000A4B5 File Offset: 0x000086B5
		IEnumerator<HtmlNode> IEnumerable<HtmlNode>.GetEnumerator()
		{
			return this._items.GetEnumerator();
		}

		/// <summary>
		/// Get Explicit Enumerator
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600013C RID: 316 RVA: 0x0000A4B5 File Offset: 0x000086B5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._items.GetEnumerator();
		}

		/// <summary>
		/// Get index of node
		/// </summary>
		/// <param name="item"></param>
		/// <returns></returns>
		// Token: 0x0600013D RID: 317 RVA: 0x0000A4C7 File Offset: 0x000086C7
		public int IndexOf(HtmlNode item)
		{
			return this._items.IndexOf(item);
		}

		/// <summary>
		/// Insert node at index
		/// </summary>
		/// <param name="index"></param>
		/// <param name="node"></param>
		// Token: 0x0600013E RID: 318 RVA: 0x0000A4D8 File Offset: 0x000086D8
		public void Insert(int index, HtmlNode node)
		{
			HtmlNode htmlNode = null;
			HtmlNode htmlNode2 = null;
			if (index > 0)
			{
				htmlNode2 = this._items[index - 1];
			}
			if (index < this._items.Count)
			{
				htmlNode = this._items[index];
			}
			this._items.Insert(index, node);
			if (htmlNode2 != null)
			{
				if (node == htmlNode2)
				{
					throw new InvalidProgramException("Unexpected error.");
				}
				htmlNode2._nextnode = node;
			}
			if (htmlNode != null)
			{
				htmlNode._prevnode = node;
			}
			node._prevnode = htmlNode2;
			if (htmlNode == node)
			{
				throw new InvalidProgramException("Unexpected error.");
			}
			node._nextnode = htmlNode;
			node._parentnode = this._parentnode;
		}

		/// <summary>
		/// Remove node
		/// </summary>
		/// <param name="item"></param>
		/// <returns></returns>
		// Token: 0x0600013F RID: 319 RVA: 0x0000A570 File Offset: 0x00008770
		public bool Remove(HtmlNode item)
		{
			int num = this._items.IndexOf(item);
			this.RemoveAt(num);
			return true;
		}

		/// <summary>
		/// Remove <see cref="T:HtmlAgilityPack.HtmlNode" /> at index
		/// </summary>
		/// <param name="index"></param>
		// Token: 0x06000140 RID: 320 RVA: 0x0000A594 File Offset: 0x00008794
		public void RemoveAt(int index)
		{
			HtmlNode htmlNode = null;
			HtmlNode htmlNode2 = null;
			HtmlNode htmlNode3 = this._items[index];
			HtmlNode htmlNode4 = this._parentnode ?? htmlNode3._parentnode;
			if (index > 0)
			{
				htmlNode2 = this._items[index - 1];
			}
			if (index < this._items.Count - 1)
			{
				htmlNode = this._items[index + 1];
			}
			this._items.RemoveAt(index);
			if (htmlNode2 != null)
			{
				if (htmlNode == htmlNode2)
				{
					throw new InvalidProgramException("Unexpected error.");
				}
				htmlNode2._nextnode = htmlNode;
			}
			if (htmlNode != null)
			{
				htmlNode._prevnode = htmlNode2;
			}
			htmlNode3._prevnode = null;
			htmlNode3._nextnode = null;
			htmlNode3._parentnode = null;
			if (htmlNode4 != null)
			{
				htmlNode4.SetChanged();
			}
		}

		/// <summary>
		/// Get first instance of node in supplied collection
		/// </summary>
		/// <param name="items"></param>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x06000141 RID: 321 RVA: 0x0000A644 File Offset: 0x00008844
		public static HtmlNode FindFirst(HtmlNodeCollection items, string name)
		{
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)items))
			{
				if (htmlNode.Name.ToLower().Contains(name))
				{
					return htmlNode;
				}
				if (htmlNode.HasChildNodes)
				{
					HtmlNode htmlNode2 = HtmlNodeCollection.FindFirst(htmlNode.ChildNodes, name);
					if (htmlNode2 != null)
					{
						return htmlNode2;
					}
				}
			}
			return null;
		}

		/// <summary>
		/// Add node to the end of the collection
		/// </summary>
		/// <param name="node"></param>
		// Token: 0x06000142 RID: 322 RVA: 0x0000A6BC File Offset: 0x000088BC
		public void Append(HtmlNode node)
		{
			HtmlNode htmlNode = null;
			if (this._items.Count > 0)
			{
				htmlNode = this._items[this._items.Count - 1];
			}
			this._items.Add(node);
			node._prevnode = htmlNode;
			node._nextnode = null;
			node._parentnode = this._parentnode;
			if (htmlNode == null)
			{
				return;
			}
			if (htmlNode == node)
			{
				throw new InvalidProgramException("Unexpected error.");
			}
			htmlNode._nextnode = node;
		}

		/// <summary>
		/// Get first instance of node with name
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x06000143 RID: 323 RVA: 0x0000A732 File Offset: 0x00008932
		public HtmlNode FindFirst(string name)
		{
			return HtmlNodeCollection.FindFirst(this, name);
		}

		/// <summary>
		/// Get index of node
		/// </summary>
		/// <param name="node"></param>
		/// <returns></returns>
		// Token: 0x06000144 RID: 324 RVA: 0x0000A73C File Offset: 0x0000893C
		public int GetNodeIndex(HtmlNode node)
		{
			for (int i = 0; i < this._items.Count; i++)
			{
				if (node == this._items[i])
				{
					return i;
				}
			}
			return -1;
		}

		/// <summary>
		/// Add node to the beginning of the collection
		/// </summary>
		/// <param name="node"></param>
		// Token: 0x06000145 RID: 325 RVA: 0x0000A774 File Offset: 0x00008974
		public void Prepend(HtmlNode node)
		{
			HtmlNode htmlNode = null;
			if (this._items.Count > 0)
			{
				htmlNode = this._items[0];
			}
			this._items.Insert(0, node);
			if (node == htmlNode)
			{
				throw new InvalidProgramException("Unexpected error.");
			}
			node._nextnode = htmlNode;
			node._prevnode = null;
			node._parentnode = this._parentnode;
			if (htmlNode != null)
			{
				htmlNode._prevnode = node;
			}
		}

		/// <summary>
		/// Remove node at index
		/// </summary>
		/// <param name="index"></param>
		/// <returns></returns>
		// Token: 0x06000146 RID: 326 RVA: 0x0000A7DE File Offset: 0x000089DE
		public bool Remove(int index)
		{
			this.RemoveAt(index);
			return true;
		}

		/// <summary>
		/// Replace node at index
		/// </summary>
		/// <param name="index"></param>
		/// <param name="node"></param>
		// Token: 0x06000147 RID: 327 RVA: 0x0000A7E8 File Offset: 0x000089E8
		public void Replace(int index, HtmlNode node)
		{
			HtmlNode htmlNode = null;
			HtmlNode htmlNode2 = null;
			HtmlNode htmlNode3 = this._items[index];
			if (index > 0)
			{
				htmlNode2 = this._items[index - 1];
			}
			if (index < this._items.Count - 1)
			{
				htmlNode = this._items[index + 1];
			}
			this._items[index] = node;
			if (htmlNode2 != null)
			{
				if (node == htmlNode2)
				{
					throw new InvalidProgramException("Unexpected error.");
				}
				htmlNode2._nextnode = node;
			}
			if (htmlNode != null)
			{
				htmlNode._prevnode = node;
			}
			node._prevnode = htmlNode2;
			if (htmlNode == node)
			{
				throw new InvalidProgramException("Unexpected error.");
			}
			node._nextnode = htmlNode;
			node._parentnode = this._parentnode;
			htmlNode3._prevnode = null;
			htmlNode3._nextnode = null;
			htmlNode3._parentnode = null;
		}

		/// <summary>
		/// Get all node descended from this collection
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000148 RID: 328 RVA: 0x0000A8A4 File Offset: 0x00008AA4
		public IEnumerable<HtmlNode> Descendants()
		{
			foreach (HtmlNode htmlNode in this._items)
			{
				foreach (HtmlNode htmlNode2 in htmlNode.Descendants())
				{
					yield return htmlNode2;
				}
				IEnumerator<HtmlNode> enumerator2 = null;
			}
			List<HtmlNode>.Enumerator enumerator = default(List<HtmlNode>.Enumerator);
			yield break;
			yield break;
		}

		/// <summary>
		/// Get all node descended from this collection with matching name
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000149 RID: 329 RVA: 0x0000A8B4 File Offset: 0x00008AB4
		public IEnumerable<HtmlNode> Descendants(string name)
		{
			foreach (HtmlNode htmlNode in this._items)
			{
				foreach (HtmlNode htmlNode2 in htmlNode.Descendants(name))
				{
					yield return htmlNode2;
				}
				IEnumerator<HtmlNode> enumerator2 = null;
			}
			List<HtmlNode>.Enumerator enumerator = default(List<HtmlNode>.Enumerator);
			yield break;
			yield break;
		}

		/// <summary>
		/// Gets all first generation elements in collection
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600014A RID: 330 RVA: 0x0000A8CB File Offset: 0x00008ACB
		public IEnumerable<HtmlNode> Elements()
		{
			foreach (HtmlNode htmlNode in this._items)
			{
				foreach (HtmlNode htmlNode2 in ((IEnumerable<HtmlNode>)htmlNode.ChildNodes))
				{
					yield return htmlNode2;
				}
				IEnumerator<HtmlNode> enumerator2 = null;
			}
			List<HtmlNode>.Enumerator enumerator = default(List<HtmlNode>.Enumerator);
			yield break;
			yield break;
		}

		/// <summary>
		/// Gets all first generation elements matching name
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x0600014B RID: 331 RVA: 0x0000A8DB File Offset: 0x00008ADB
		public IEnumerable<HtmlNode> Elements(string name)
		{
			foreach (HtmlNode htmlNode in this._items)
			{
				foreach (HtmlNode htmlNode2 in htmlNode.Elements(name))
				{
					yield return htmlNode2;
				}
				IEnumerator<HtmlNode> enumerator2 = null;
			}
			List<HtmlNode>.Enumerator enumerator = default(List<HtmlNode>.Enumerator);
			yield break;
			yield break;
		}

		/// <summary>
		/// All first generation nodes in collection
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600014C RID: 332 RVA: 0x0000A8F2 File Offset: 0x00008AF2
		public IEnumerable<HtmlNode> Nodes()
		{
			foreach (HtmlNode htmlNode in this._items)
			{
				foreach (HtmlNode htmlNode2 in ((IEnumerable<HtmlNode>)htmlNode.ChildNodes))
				{
					yield return htmlNode2;
				}
				IEnumerator<HtmlNode> enumerator2 = null;
			}
			List<HtmlNode>.Enumerator enumerator = default(List<HtmlNode>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x0400006F RID: 111
		private readonly HtmlNode _parentnode;

		// Token: 0x04000070 RID: 112
		private readonly List<HtmlNode> _items = new List<HtmlNode>();
	}
}
