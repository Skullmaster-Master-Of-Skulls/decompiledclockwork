using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents a collection of <see cref="T:Telerik.Web.UI.RadSiteMapNode" /> objects in a <see cref="T:Telerik.Web.UI.RadSiteMap" /> control.
	/// </summary>
	// Token: 0x02001ABA RID: 6842
	public class RadSiteMapNodeCollection : ControlItemCollection, IList<RadSiteMapNode>, ICollection<RadSiteMapNode>, IEnumerable<RadSiteMapNode>, IEnumerable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadSiteMapNodeCollection" /> class.
		/// </summary>
		/// <param name="parent">The parent <see cref="T:Telerik.Web.UI.RadSiteMap" /> control.</param>
		// Token: 0x0601089D RID: 67741 RVA: 0x003B11E4 File Offset: 0x003AF3E4
		public RadSiteMapNodeCollection(Control parent)
			: base(parent)
		{
		}

		/// <summary>
		/// Gets or sets the <see cref="T:Telerik.Web.UI.RadSiteMapNode" /> at the specified index.
		/// </summary>
		// Token: 0x17005063 RID: 20579
		public RadSiteMapNode this[int index]
		{
			get
			{
				return (RadSiteMapNode)base[index];
			}
			set
			{
				base[index] = value;
			}
		}

		/// <summary>
		/// Appends a node to the collection.
		/// </summary>
		/// <param name="node">The node to add to the collection.</param>
		// Token: 0x060108A0 RID: 67744 RVA: 0x003B1205 File Offset: 0x003AF405
		public void Add(RadSiteMapNode node)
		{
			base.Add(node);
		}

		/// <summary>Appends the specified array of <see cref="T:Telerik.Web.UI.RadSiteMapNode" /> objects to the end of the 
		/// current <see cref="T:Telerik.Web.UI.RadSiteMapNodeCollection" />.
		/// </summary>
		/// <example>
		///     The following example demonstrates how to use the <strong>AddRange</strong> method
		///     to add multiple nodes in a single step. 
		///     <code lang="CS">
		/// 		RadSiteMapNode[] nodes = new RadSiteMapNode[] { new RadSiteMapNode("First"), new RadSiteMapNode("Second"), new RadSiteMapNode("Third") };
		/// 		RadSiteMap1.Nodes.AddRange(nodes);
		///     </code>
		/// 	<code lang="VB">
		///         Dim nodes() As RadSiteMapNode = {New RadSiteMapNode("First"), New RadSiteMapNode("Second"), New RadSiteMapNode("Third")}
		///         RadSiteMap1.Nodes.AddRange(nodes)
		///     </code>
		/// </example>
		/// <param name="nodes">
		///     The array of <see cref="T:Telerik.Web.UI.RadSiteMapNode" /> to append to the end of the current 
		/// 	<see cref="T:Telerik.Web.UI.RadSiteMapNodeCollection" />.
		/// </param>
		// Token: 0x060108A1 RID: 67745 RVA: 0x003B1210 File Offset: 0x003AF410
		public virtual void AddRange(IEnumerable<RadSiteMapNode> nodes)
		{
			IList<ControlItem> list = new List<ControlItem>();
			foreach (RadSiteMapNode radSiteMapNode in nodes)
			{
				list.Add(radSiteMapNode);
			}
			base.AddRange(list);
		}

		/// <summary>
		/// Inserts a node to the collection at the specified index.
		/// </summary>
		/// <param name="index">The zero-based index at which <paramref name="node" /> should be inserted.</param>
		/// <param name="node">The node to insert into the collection.</param>
		// Token: 0x060108A2 RID: 67746 RVA: 0x003B1268 File Offset: 0x003AF468
		public void Insert(int index, RadSiteMapNode node)
		{
			base.Insert(index, node);
		}

		/// <summary>
		/// Removes the specified node from the collection.
		/// </summary>
		/// <param name="node">The node to remove from the collection.</param>
		// Token: 0x060108A3 RID: 67747 RVA: 0x003B1272 File Offset: 0x003AF472
		public void Remove(RadSiteMapNode node)
		{
			base.Remove(node);
		}

		/// <summary>
		/// Searches all nodes for a <cee cref="T:Telerik.Web.UI.RadSiteMapNode">RadSiteMapNode</cee> with a <see cref="P:Telerik.Web.UI.RadSiteMapNode.Text">Text</see> property
		/// equal to the specified text.
		/// </summary>
		/// <param name="text">The text to search for</param>
		/// <returns>A <c>RadSiteMapNode</c> whose <c>Text</c> property equals to the specified argument.
		/// Null (Nothing) is returned when no matching node is found.</returns>
		/// <remarks>This method is not recursive.</remarks>
		// Token: 0x060108A4 RID: 67748 RVA: 0x003B127B File Offset: 0x003AF47B
		public RadSiteMapNode FindNodeByText(string text)
		{
			return base.FindChildByText<RadSiteMapNode>(text);
		}

		/// <summary>
		/// Searches all nodes for a <cee cref="T:Telerik.Web.UI.RadSiteMapNode">RadSiteMapNode</cee> with a <see cref="P:Telerik.Web.UI.RadSiteMapNode.Text">Text</see> property
		/// equal to the specified text.
		/// </summary>
		/// <param name="text">The text to search for</param>
		/// <returns>A <c>RadSiteMapNode</c> whose <c>Text</c> property equals to the specified argument
		///  Null (Nothing) is returned when no matching node is found.</returns>
		/// <remarks>This method is not recursive.</remarks> 
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x060108A5 RID: 67749 RVA: 0x003B1284 File Offset: 0x003AF484
		public RadSiteMapNode FindNodeByText(string text, bool ignoreCase)
		{
			return base.FindChildByText<RadSiteMapNode>(text, ignoreCase);
		}

		/// <summary>
		/// Returns  the first <strong>RadSiteMapNode</strong> 
		/// that matches the conditions defined by the specified predicate.
		/// The predicate should returns a boolean value.
		/// </summary>
		/// <example>
		/// The following example demonstrates how to use the <strong>FindNode</strong> method.
		/// <code lang="CS">	
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     RadSiteMap1.FindNode(NodeWithEqualsTextAndValue);
		/// }
		/// private static bool NodeWithEqualsTextAndValue(RadSiteMapNode node)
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
		///     RadSiteMap1.FindNode(NodeWithEqualsTextAndValue)
		/// End Sub
		/// Private Shared Function NodeWithEqualsTextAndValue(ByVal node As RadSiteMapNode) As Boolean
		///     If node.Text = node.Value Then
		///         Return True
		///     Else
		///         Return False
		///     End If
		/// End Function
		/// </code>
		/// </example>
		/// <param name="match">The Predicate &lt;RadSiteMapNode&gt; that defines the conditions of the element to search for.</param>
		// Token: 0x060108A6 RID: 67750 RVA: 0x003B128E File Offset: 0x003AF48E
		public RadSiteMapNode FindNode(Predicate<RadSiteMapNode> match)
		{
			return base.FindChild<RadSiteMapNode>(match);
		}

		// Token: 0x060108A7 RID: 67751 RVA: 0x003B1298 File Offset: 0x003AF498
		protected override void SetOwner(ControlItem node)
		{
			RadSiteMapNode radSiteMapNode = node as RadSiteMapNode;
			IRadSiteMapNodeContainer owner = radSiteMapNode.Owner;
			if (owner != null && owner.Nodes.Contains(node) && owner != base.Parent)
			{
				owner.Nodes.Remove(node);
			}
			radSiteMapNode.Owner = (IRadSiteMapNodeContainer)base.Parent;
		}

		// Token: 0x060108A8 RID: 67752 RVA: 0x003B142C File Offset: 0x003AF62C
		IEnumerator<RadSiteMapNode> IEnumerable<RadSiteMapNode>.GetEnumerator()
		{
			foreach (object obj in this)
			{
				RadSiteMapNode node = (RadSiteMapNode)obj;
				yield return node;
			}
			yield break;
		}

		// Token: 0x060108A9 RID: 67753 RVA: 0x003B1448 File Offset: 0x003AF648
		bool ICollection<RadSiteMapNode>.Contains(RadSiteMapNode node)
		{
			return this.Contains(node);
		}

		// Token: 0x060108AA RID: 67754 RVA: 0x003B1451 File Offset: 0x003AF651
		void ICollection<RadSiteMapNode>.CopyTo(RadSiteMapNode[] array, int arrayIndex)
		{
			this.CopyTo(array, arrayIndex);
		}

		// Token: 0x060108AB RID: 67755 RVA: 0x003B145B File Offset: 0x003AF65B
		bool ICollection<RadSiteMapNode>.Remove(RadSiteMapNode node)
		{
			this.Remove(node);
			return true;
		}

		// Token: 0x17005064 RID: 20580
		// (get) Token: 0x060108AC RID: 67756 RVA: 0x003B1465 File Offset: 0x003AF665
		bool ICollection<RadSiteMapNode>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060108AD RID: 67757 RVA: 0x003B1468 File Offset: 0x003AF668
		int IList<RadSiteMapNode>.IndexOf(RadSiteMapNode node)
		{
			return this.IndexOf(node);
		}

		// Token: 0x060108AE RID: 67758 RVA: 0x003B1471 File Offset: 0x003AF671
		void IList<RadSiteMapNode>.Insert(int index, RadSiteMapNode node)
		{
			this.Insert(index, node);
		}

		// Token: 0x060108AF RID: 67759 RVA: 0x003B147B File Offset: 0x003AF67B
		void IList<RadSiteMapNode>.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x060108B0 RID: 67760 RVA: 0x003B1484 File Offset: 0x003AF684
		void ICollection<RadSiteMapNode>.Clear()
		{
			base.Clear();
		}

		// Token: 0x060108B1 RID: 67761 RVA: 0x003B148C File Offset: 0x003AF68C
		int ICollection<RadSiteMapNode>.get_Count()
		{
			return base.Count;
		}
	}
}
