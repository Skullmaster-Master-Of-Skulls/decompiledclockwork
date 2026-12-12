using System;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	///     A collection of <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> objects in a
	///     <see cref="T:Telerik.Web.UI.RadPanelBar">RadPanelBar</see> control.
	/// </summary>
	/// <remarks>
	/// 	The <strong>RadPanelItemCollection</strong> class represents a collection of
	///     <strong>RadPanelItem</strong> objects.
	/// 	<list type="bullet">
	/// 		<item>
	///             Use the <see cref="P:Telerik.Web.UI.RadPanelItemCollection.Item(System.Int32)">indexer</see> to programmatically retrieve a
	///             single RadPanelItem from the collection, using array notation.
	///         </item>
	/// 		<item>
	///             Use the <strong>Count</strong> property to determine the total
	///             number of panel items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadPanelItemCollection.Add(Telerik.Web.UI.RadPanelItem)">Add</see> method to add items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadPanelItemCollection.Remove(Telerik.Web.UI.RadPanelItem)">Remove</see> method to remove items from the
	///             collection.
	///         </item>
	/// 	</list>
	/// </remarks>
	/// <moduleiscollection />
	// Token: 0x02001B4C RID: 6988
	public class RadPanelItemCollection : ControlItemCollection
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadPanelItemCollection">RadPanelItemCollection</see> class.
		/// </summary>
		/// <param name="parent">The owner of the collection.</param>
		// Token: 0x06010EBE RID: 69310 RVA: 0x003BFA8E File Offset: 0x003BDC8E
		public RadPanelItemCollection(Control parent)
			: base(parent)
		{
		}

		/// <summary>
		/// 	Gets the <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> object at the specified index in 
		/// 	the current <see cref="T:Telerik.Web.UI.RadPanelItemCollection">RadPanelItemCollection</see>.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index of the <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> to retrieve.
		/// </param>
		/// <returns>
		/// 	The <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> at the specified index in the 
		/// 	current <see cref="T:Telerik.Web.UI.RadPanelItemCollection">RadPanelItemCollection</see>.
		/// </returns>
		// Token: 0x170052A2 RID: 21154
		public RadPanelItem this[int index]
		{
			get
			{
				return (RadPanelItem)base[index];
			}
			set
			{
				base[index] = value;
			}
		}

		/// <summary>
		/// Appends the specified <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> object to the end of the current <see cref="T:Telerik.Web.UI.RadPanelItemCollection">RadPanelItemCollection</see>.
		/// </summary>
		/// <param name="item">
		/// The <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> to append to the end of the current <see cref="T:Telerik.Web.UI.RadPanelItemCollection">RadPanelItemCollection</see>.
		/// </param>
		/// <example>
		/// 	The following example demonstrates how to programmatically add items in a
		///     <strong>RadPanelBar</strong> control.
		/// 	<code lang="CS">
		/// 		RadPanelItem newsItem = new RadPanelItem("News");
		/// 		RadPanelBar1.Items.Add(newsItem);
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim newsItem As RadPanelItem = New RadPanelItem("News")
		/// 		RadPanelBar1.Items.Add(newsItem)
		///     </code>
		/// </example>
		// Token: 0x06010EC1 RID: 69313 RVA: 0x003BFAAF File Offset: 0x003BDCAF
		public void Add(RadPanelItem item)
		{
			base.Add(item);
		}

		/// <summary>Appends the specified array of <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> objects to the end of the 
		/// current <see cref="T:Telerik.Web.UI.RadPanelItemCollection">RadPanelItemCollection</see>.
		/// </summary>
		/// <example>
		///     The following example demonstrates how to use the <strong>AddRange</strong> method
		///     to add multiple items in a single step. 
		///     <code lang="CS">
		/// 		RadPanelItem[] items = new RadPanelItem[] { new RadPanelItem("First"), new RadPanelItem("Second"), new RadPanelItem("Third") };
		/// 		RadPanelBar1.Items.AddRange(items);
		///     </code>
		/// 	<code lang="VB">
		///         Dim items() As RadPanelItem = {New RadPanelItem("First"), New RadPanelItem("Second"), New RadPanelItem("Third")}
		///         RadPanelBar1.Items.AddRange(items)
		///     </code>
		/// </example>
		/// <param name="items">
		///     The array of <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> o append to the end of the current 
		/// <see cref="T:Telerik.Web.UI.RadPanelItemCollection">RadPanelItemCollection</see>.
		/// </param>
		// Token: 0x06010EC2 RID: 69314 RVA: 0x003BFAB8 File Offset: 0x003BDCB8
		public void AddRange(RadPanelItem[] items)
		{
			foreach (RadPanelItem radPanelItem in items)
			{
				this.Add(radPanelItem);
			}
		}

		/// <summary>
		/// 	Removes the specified <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> object from the current
		/// 	<see cref="T:Telerik.Web.UI.RadPanelItemCollection">RadPanelItemCollection</see>.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> object to remove.
		/// </param>
		// Token: 0x06010EC3 RID: 69315 RVA: 0x003BFAE0 File Offset: 0x003BDCE0
		public void Remove(RadPanelItem item)
		{
			base.Remove(item);
			item.Owner = null;
		}

		/// <summary>
		/// Removes the <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> object at the specified index 
		/// from the current <see cref="T:Telerik.Web.UI.RadPanelItemCollection">RadPanelItemCollection</see>.
		/// </summary>
		/// <param name="index">The zero-based index of the item to remove.</param>
		// Token: 0x06010EC4 RID: 69316 RVA: 0x003BFAF0 File Offset: 0x003BDCF0
		public new void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		/// <summary>
		/// Determines the index of the specified <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> object in the collection.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> to locate.
		/// </param>
		/// <returns>
		/// 	The zero-based index of item within the current <see cref="T:Telerik.Web.UI.RadPanelItemCollection">RadPanelItemCollection</see>, 
		/// 	if found; otherwise, -1.
		/// </returns>
		// Token: 0x06010EC5 RID: 69317 RVA: 0x003BFAFF File Offset: 0x003BDCFF
		public int IndexOf(RadPanelItem item)
		{
			return base.IndexOf(item);
		}

		/// <summary>
		/// 	Determines whether the specified <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> object is in the current 
		/// 	<see cref="T:Telerik.Web.UI.RadPanelItemCollection">RadPanelItemCollection</see>.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> object to find.
		/// </param>
		/// <returns>
		/// 	<c>true</c> if the current collection contains the specified <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> object; 
		/// 	otherwise, false.
		/// </returns>
		// Token: 0x06010EC6 RID: 69318 RVA: 0x003BFB08 File Offset: 0x003BDD08
		public bool Contains(RadPanelItem item)
		{
			return base.Contains(item);
		}

		/// <summary>
		/// Inserts the specified <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> object in the current 
		/// <see cref="T:Telerik.Web.UI.RadPanelItemCollection">RadPanelItemCollection</see> at the specified index location.
		/// </summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see>.</param>
		/// <param name="item">The <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> to insert.</param>
		// Token: 0x06010EC7 RID: 69319 RVA: 0x003BFB11 File Offset: 0x003BDD11
		public void Insert(int index, RadPanelItem item)
		{
			base.Insert(index, item);
		}

		/// <summary>
		/// Searches all nodes for a <cee cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</cee> with a <see cref="P:Telerik.Web.UI.RadPanelItem.Text">Text</see> property
		/// equal to the specified text.
		/// </summary>
		/// <param name="text">The text to search for</param>
		/// <returns>A <c>RadPanelItem</c> whose <c>Text</c> property equals to the specified argument. Null (Nothing) is returned when no matching node is found.</returns>
		/// <remarks>This method is not recursive.</remarks>
		// Token: 0x06010EC8 RID: 69320 RVA: 0x003BFB1B File Offset: 0x003BDD1B
		public RadPanelItem FindItemByText(string text)
		{
			return base.FindChildByText<RadPanelItem>(text);
		}

		/// <summary>
		/// Searches all nodes for a <cee cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</cee> with a <see cref="P:Telerik.Web.UI.RadPanelItem.Value">Value</see> property
		/// equal to the specified value.
		/// </summary>
		/// <param name="value">The value to search for</param>
		/// <returns>A <c>RadPanelItem</c> whose <c>Value</c> property equals to the specified argument. Null (Nothing) is returned when no matching node is found.</returns>
		/// <remarks>This method is not recursive.</remarks>
		// Token: 0x06010EC9 RID: 69321 RVA: 0x003BFB24 File Offset: 0x003BDD24
		public RadPanelItem FindItemByValue(string value)
		{
			return base.FindChildByValue<RadPanelItem>(value);
		}

		/// <summary>
		/// Searches the nodes in the collection for a <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> which contains the specified attribute and attribute value.
		/// </summary>
		/// <param name="attributeName">The name of the target attribute.</param>
		/// <param name="attributeValue">The value of the target attribute</param>
		/// <returns>The <c>RadPanelItem</c> that matches the specified arguments. Null (Nothing) is returned if no node is found.</returns>
		/// <remarks>This method is not recursive.</remarks>
		// Token: 0x06010ECA RID: 69322 RVA: 0x003BFB2D File Offset: 0x003BDD2D
		public RadPanelItem FindItemByAttribute(string attributeName, string attributeValue)
		{
			return base.FindChildByAttribute<RadPanelItem>(attributeName, attributeValue);
		}

		/// <summary>
		/// Returns  the first <strong>RadPanelItem</strong> 
		/// that matches the conditions defined by the specified predicate.
		/// The predicate should returns a boolean value.
		/// </summary>
		/// <example>
		/// The following example demonstrates how to use the <strong>FindItem</strong> method.
		/// <code lang="CS">	
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     RadPanel1.FindItem(ItemWithEqualsTextAndValue);
		/// }
		/// private static bool ItemWithEqualsTextAndValue(RadPanelItem item)
		/// {
		///     if (item.Text == item.Value)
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
		///     RadPanel1.FindItem(ItemWithEqualsTextAndValue)
		/// End Sub
		/// Private Shared Function ItemWithEqualsTextAndValue(ByVal item As RadPanelItem) As Boolean
		///     If item.Text = item.Value Then
		///         Return True
		///     Else
		///         Return False
		///     End If
		/// End Function
		/// </code>
		/// </example>
		/// <param name="match">The Predicate &lt;&gt; that defines the conditions of the element to search for.</param>
		// Token: 0x06010ECB RID: 69323 RVA: 0x003BFB37 File Offset: 0x003BDD37
		public RadPanelItem FindItem(Predicate<RadPanelItem> match)
		{
			return base.FindChild<RadPanelItem>(match);
		}

		/// <summary>
		///     Searches the <strong>RadPanelbar</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> with a <see cref="P:Telerik.Web.UI.RadPanelItem.Text">Text</see> property equal to
		///     the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> whose <see cref="P:Telerik.Web.UI.RadPanelItem.Text">Text</see> property is equal
		///     to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="text">The value to search for.</param> 
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x06010ECC RID: 69324 RVA: 0x003BFB40 File Offset: 0x003BDD40
		public RadPanelItem FindItemByText(string text, bool ignoreCase)
		{
			return base.FindChildByText<RadPanelItem>(text, ignoreCase);
		}

		/// <summary>
		///     Searches the <strong>RadPanelbar</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> with a <see cref="P:Telerik.Web.UI.RadPanelItem.Value">Value</see> property equal
		///     to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> whose <see cref="P:Telerik.Web.UI.RadPanelItem.Value">Value</see> property is
		///     equal to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="value">The value to search for.</param>  
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x06010ECD RID: 69325 RVA: 0x003BFB4A File Offset: 0x003BDD4A
		public RadPanelItem FindItemByValue(string value, bool ignoreCase)
		{
			return base.FindChildByValue<RadPanelItem>(value, ignoreCase);
		}

		// Token: 0x06010ECE RID: 69326 RVA: 0x003BFB54 File Offset: 0x003BDD54
		protected override void SetOwner(ControlItem item)
		{
			RadPanelItem radPanelItem = item as RadPanelItem;
			IRadPanelItemContainer owner = radPanelItem.Owner;
			if (owner != null && owner.Items.Contains(item) && owner != base.Parent)
			{
				owner.Items.Remove(item);
			}
			radPanelItem.Owner = (IRadPanelItemContainer)base.Parent;
			radPanelItem.ApplySelection();
		}
	}
}
