using System;
using System.Collections.Generic;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	///     A collection of <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> objects in a
	///     <see cref="T:Telerik.Web.UI.RadTreeView" /> control.
	/// </summary>
	/// <remarks>
	/// 	The <strong>RadTreeNodeCollection</strong> class represents a collection of
	///     <strong>RadTreeNode</strong> objects.
	/// 	<list type="bullet">
	/// 		<item>
	///             Use the <see cref="P:Telerik.Web.UI.RadTreeNodeCollection.Item(System.Int32)">indexer</see> to programmatically retrieve a
	///             single RadTreeNode from the collection, using array notation.
	///         </item>
	/// 		<item>
	///             Use the <strong>Count</strong> property to determine the total
	///             number of menu items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadTreeNodeCollection.Add(Telerik.Web.UI.RadTreeNode)">Add</see> method to add nodes in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadTreeNodeCollection.Remove(Telerik.Web.UI.RadTreeNode)">Remove</see> method to remove nodes from the
	///             collection.
	///         </item>
	/// 	</list>
	/// </remarks>
	/// <moduleiscollection />
	// Token: 0x0200129E RID: 4766
	public class RadTreeNodeCollection : ControlItemCollection
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadTreeNodeCollection" /> class.
		/// </summary>
		/// <param name="parent">The owner of the collection.</param>
		// Token: 0x0600C7C0 RID: 51136 RVA: 0x002C7994 File Offset: 0x002C5B94
		public RadTreeNodeCollection(Control parent)
			: base(parent)
		{
		}

		/// <summary>
		/// 	Gets the <see cref="T:Telerik.Web.UI.RadTreeNode" />object at the specified index in 
		/// 	the current <see cref="T:Telerik.Web.UI.RadTreeNodeCollection" />.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index of the <see cref="T:Telerik.Web.UI.RadTreeNode" /> to retrieve.
		/// </param>
		/// <returns>
		/// 	The <see cref="T:Telerik.Web.UI.RadTreeNode" /> at the specified index in the 
		/// 	current <see cref="T:Telerik.Web.UI.RadTreeNodeCollection" />.
		/// </returns>
		// Token: 0x1700408F RID: 16527
		public RadTreeNode this[int index]
		{
			get
			{
				return (RadTreeNode)base[index];
			}
			set
			{
				base[index] = value;
			}
		}

		/// <summary>
		/// 	Appends the specified <see cref="T:Telerik.Web.UI.RadTreeNode" /> object to the end of the current 
		/// 	<see cref="T:Telerik.Web.UI.RadTreeNodeCollection" />.
		/// </summary>
		/// <param name="node">
		/// 	The <see cref="T:Telerik.Web.UI.RadTreeNode" /> to append to the end of the current 
		/// 	<see cref="T:Telerik.Web.UI.RadTreeNodeCollection" />.
		/// </param>
		/// <example>
		/// 	The following example demonstrates how to programmatically add nodes in a <see cref="T:Telerik.Web.UI.RadTreeView" /> control.
		/// 	<code lang="CS">
		/// 		RadTreeNode newsNode = new RadTreeNode("News");
		/// 		RadTreeView1.Nodes.Add(newsNode);
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim newsNode As RadTreeNode = New RadTreeNode("News")
		/// 		RadTreeView1.Nodes.Add(newsNode)
		///     </code>
		/// </example>
		// Token: 0x0600C7C3 RID: 51139 RVA: 0x002C79B5 File Offset: 0x002C5BB5
		public void Add(RadTreeNode node)
		{
			if (!this.Contains(node))
			{
				base.Add(node);
			}
		}

		/// <summary>
		/// 	Removes the specified <see cref="T:Telerik.Web.UI.RadTreeNode" /> object from the current
		/// 	<see cref="T:Telerik.Web.UI.RadTreeNodeCollection" />.
		/// </summary>
		/// <param name="node">
		/// 	The <see cref="T:Telerik.Web.UI.RadTreeNode" /> object to remove.
		/// </param>
		// Token: 0x0600C7C4 RID: 51140 RVA: 0x002C79C7 File Offset: 0x002C5BC7
		public void Remove(RadTreeNode node)
		{
			base.Remove(node);
			node.Owner = null;
		}

		/// <summary>
		/// Removes the <see cref="T:Telerik.Web.UI.RadTreeNode" /> object at the specified index 
		/// from the current <see cref="T:Telerik.Web.UI.RadTreeNodeCollection" />.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index of the node to remove.
		/// </param>
		// Token: 0x0600C7C5 RID: 51141 RVA: 0x002C79D7 File Offset: 0x002C5BD7
		public new void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		/// <summary>
		/// 	Determines whether the specified <see cref="T:Telerik.Web.UI.RadTreeNode" /> object is in the current 
		/// 	<see cref="T:Telerik.Web.UI.RadTreeNodeCollection" />.
		/// </summary>
		/// <param name="node">
		/// 	The <see cref="T:Telerik.Web.UI.RadTreeNode" /> object to find.
		/// </param>
		/// <returns>
		/// 	<c>true</c> if the current collection contains the specified <see cref="T:Telerik.Web.UI.RadTreeNode" /> object; 
		/// 	otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600C7C6 RID: 51142 RVA: 0x002C79E6 File Offset: 0x002C5BE6
		public virtual bool Contains(RadTreeNode node)
		{
			return base.Contains(node);
		}

		/// <summary>
		/// 	Copies the <see cref="T:Telerik.Web.UI.RadTreeNode" /> instances stored in the current
		/// 	<see cref="T:Telerik.Web.UI.RadTreeNodeCollection" /> object to an System.Array object, beginning at the specified 
		/// 	index location in the System.Array. 
		/// </summary>
		/// <param name="array">The System.Array to copy the <see cref="T:Telerik.Web.UI.RadTreeNode" /> instances to.</param>
		/// <param name="index">The zero-based relative index in array where copying begins.</param>
		// Token: 0x0600C7C7 RID: 51143 RVA: 0x002C79EF File Offset: 0x002C5BEF
		public virtual void CopyTo(RadTreeNode[] array, int index)
		{
			base.CopyTo(array, index);
		}

		/// <summary>Appends the specified array of <see cref="T:Telerik.Web.UI.RadTreeNode" /> objects to the end of the 
		/// current <see cref="T:Telerik.Web.UI.RadTreeNodeCollection" />.
		/// </summary>
		/// <example>
		///     The following example demonstrates how to use the <strong>AddRange</strong> method
		///     to add multiple nodes in a single step. 
		///     <code lang="CS">
		/// 		RadTreeNode[] nodes = new RadTreeNode[] { new RadTreeNode("First"), new RadTreeNode("Second"), new RadTreeNode("Third") };
		/// 		RadTreeView1.Nodes.AddRange(nodes);
		///     </code>
		/// 	<code lang="VB">
		///         Dim nodes() As RadTreeNode = {New RadTreeNode("First"), New RadTreeNode("Second"), New RadTreeNode("Third")}
		///         RadTreeView1.Nodes.AddRange(nodes)
		///     </code>
		/// </example>
		/// <param name="nodes">
		///     The array of <see cref="T:Telerik.Web.UI.RadTreeNode" /> to append to the end of the current 
		/// 	<see cref="T:Telerik.Web.UI.RadTreeNodeCollection" />.
		/// </param>
		// Token: 0x0600C7C8 RID: 51144 RVA: 0x002C79FC File Offset: 0x002C5BFC
		public virtual void AddRange(IEnumerable<RadTreeNode> nodes)
		{
			IList<ControlItem> list = new List<ControlItem>();
			foreach (RadTreeNode radTreeNode in nodes)
			{
				if (!this.Contains(radTreeNode))
				{
					list.Add(radTreeNode);
				}
			}
			base.AddRange(list);
		}

		/// <summary>
		/// Determines the index of the specified <see cref="T:Telerik.Web.UI.RadTreeNode" /> object in the collection.
		/// </summary>
		/// <param name="node">
		/// 	The <see cref="T:Telerik.Web.UI.RadTreeNode" /> to locate.
		/// </param>
		/// <returns>
		/// 	The zero-based index of tab within the current <see cref="T:Telerik.Web.UI.RadTreeNodeCollection" />, 
		/// 	if found; otherwise, -1.
		/// </returns>
		// Token: 0x0600C7C9 RID: 51145 RVA: 0x002C7A5C File Offset: 0x002C5C5C
		public virtual int IndexOf(RadTreeNode node)
		{
			return base.IndexOf(node);
		}

		/// <summary>
		/// 	Inserts the specified <see cref="T:Telerik.Web.UI.RadTreeNode" /> object in the current 
		/// 	<see cref="T:Telerik.Web.UI.RadTreeNodeCollection" /> at the specified index location.
		/// </summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:Telerik.Web.UI.RadTreeNode" />.</param>
		/// <param name="node">The <see cref="T:Telerik.Web.UI.RadTreeNode" /> to insert.</param>
		// Token: 0x0600C7CA RID: 51146 RVA: 0x002C7A65 File Offset: 0x002C5C65
		public virtual void Insert(int index, RadTreeNode node)
		{
			if (!this.Contains(node))
			{
				base.Insert(index, node);
			}
		}

		/// <summary>
		/// Searches all nodes for a <cee cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</cee> with a <see cref="P:Telerik.Web.UI.RadTreeNode.Text">Text</see> property
		/// equal to the specified text.
		/// </summary>
		/// <param name="text">The text to search for</param>
		/// <returns>A <c>RadTreeNode</c> whose <c>Text</c> property equals to the specified argument. Null (Nothing) is returned when no matching node is found.</returns>
		/// <remarks>This method is not recursive.</remarks>
		// Token: 0x0600C7CB RID: 51147 RVA: 0x002C7A78 File Offset: 0x002C5C78
		public RadTreeNode FindNodeByText(string text)
		{
			return base.FindChildByText<RadTreeNode>(text);
		}

		/// <summary>
		/// Searches all nodes for a <cee cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</cee> with a <see cref="P:Telerik.Web.UI.RadTreeNode.Text">Text</see> property
		/// equal to the specified text.
		/// </summary>
		/// <param name="text">The text to search for</param>
		/// <returns>A <c>RadTreeNode</c> whose <c>Text</c> property equals to the specified argument. Null (Nothing) is returned when no matching node is found.</returns>
		/// <remarks>This method is not recursive.</remarks> 
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x0600C7CC RID: 51148 RVA: 0x002C7A81 File Offset: 0x002C5C81
		public RadTreeNode FindNodeByText(string text, bool ignoreCase)
		{
			return base.FindChildByText<RadTreeNode>(text, ignoreCase);
		}

		/// <summary>
		/// Searches all nodes for a <cee cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</cee> with a <see cref="P:Telerik.Web.UI.RadTreeNode.Value">Value</see> property
		/// equal to the specified value.
		/// </summary>
		/// <param name="value">The value to search for</param>
		/// <returns>A <c>RadTreeNode</c> whose <c>Value</c> property equals to the specified argument. Null (Nothing) is returned when no matching node is found.</returns>
		/// <remarks>This method is not recursive.</remarks>
		// Token: 0x0600C7CD RID: 51149 RVA: 0x002C7A8B File Offset: 0x002C5C8B
		public RadTreeNode FindNodeByValue(string value)
		{
			return base.FindChildByValue<RadTreeNode>(value);
		}

		/// <summary>
		/// Searches all nodes for a <cee cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</cee> with a <see cref="P:Telerik.Web.UI.RadTreeNode.Value">Value</see> property
		/// equal to the specified value.
		/// </summary>
		/// <param name="value">The value to search for</param>
		/// <returns>A <c>RadTreeNode</c> whose <c>Value</c> property equals to the specified argument. Null (Nothing) is returned when no matching node is found.</returns>
		/// <remarks>This method is not recursive.</remarks>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x0600C7CE RID: 51150 RVA: 0x002C7A94 File Offset: 0x002C5C94
		public RadTreeNode FindNodeByValue(string value, bool ignoreCase)
		{
			return base.FindChildByValue<RadTreeNode>(value, ignoreCase);
		}

		/// <summary>
		/// Searches the nodes in the collection for a <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> which contains the specified attribute and attribute value.
		/// </summary>
		/// <param name="attributeName">The name of the target attribute.</param>
		/// <param name="attributeValue">The value of the target attribute</param>
		/// <returns>The <c>RadTreeNode</c> that matches the specified arguments. Null (Nothing) is returned if no node is found.</returns>
		/// <remarks>This method is not recursive.</remarks>
		// Token: 0x0600C7CF RID: 51151 RVA: 0x002C7A9E File Offset: 0x002C5C9E
		public RadTreeNode FindNodeByAttribute(string attributeName, string attributeValue)
		{
			return base.FindChildByAttribute<RadTreeNode>(attributeName, attributeValue);
		}

		/// <summary>
		/// Returns  the first <strong>RadTreeNode</strong> 
		/// that matches the conditions defined by the specified predicate.
		/// The predicate should returns a boolean value.
		/// </summary>
		/// <example>
		/// The following example demonstrates how to use the <strong>FindNode</strong> method.
		/// <code lang="CS">	
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     RadTreeView1.FindNode(NodeWithEqualsTextAndValue);
		/// }
		/// private static bool NodeWithEqualsTextAndValue(RadTreeNode node)
		/// {
		///     if (node.Text == node.Value)
		///     {
		///         return true;
		///     }
		///     else
		///     {
		///         return false;
		///     }
		/// }
		/// </code>
		/// <code lang="VB">
		/// Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs)
		///     RadTreeView1.FindNode(NodeWithEqualsTextAndValue)
		/// End Sub
		/// Private Shared Function NodeWithEqualsTextAndValue(ByVal node As RadTreeNode) As Boolean
		///     If node.Text = node.Value Then
		///         Return True
		///     Else
		///         Return False
		///     End If
		/// End Function
		/// </code>
		/// </example>
		/// <param name="match">The Predicate &lt;&gt; that defines the conditions of the element to search for.</param>
		// Token: 0x0600C7D0 RID: 51152 RVA: 0x002C7AA8 File Offset: 0x002C5CA8
		public RadTreeNode FindNode(Predicate<RadTreeNode> match)
		{
			return base.FindChild<RadTreeNode>(match);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600C7D1 RID: 51153 RVA: 0x002C7AB4 File Offset: 0x002C5CB4
		protected override void SetOwner(ControlItem item)
		{
			RadTreeNode radTreeNode = item as RadTreeNode;
			IRadTreeNodeContainer owner = radTreeNode.Owner;
			if (owner != null && owner.Nodes.Contains(item) && owner != base.Parent)
			{
				owner.Nodes.Remove(item);
			}
			radTreeNode.Owner = (IRadTreeNodeContainer)base.Parent;
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600C7D2 RID: 51154 RVA: 0x002C7B06 File Offset: 0x002C5D06
		protected override void AddItemToParentControls(int index, ControlItem item)
		{
			index = this.AdjustControlIndexDependingOnContextMenusCount(index);
			base.AddItemToParentControls(index, item);
		}

		// Token: 0x0600C7D3 RID: 51155 RVA: 0x002C7B1C File Offset: 0x002C5D1C
		private int AdjustControlIndexDependingOnContextMenusCount(int index)
		{
			RadTreeView radTreeView = base.Parent as RadTreeView;
			if (radTreeView != null && index == -1)
			{
				index = radTreeView.Nodes.Count - 1;
			}
			return index;
		}
	}
}
