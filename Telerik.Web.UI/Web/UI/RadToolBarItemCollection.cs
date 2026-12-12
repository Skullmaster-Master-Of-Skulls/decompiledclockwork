using System;
using System.Collections.Generic;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	///     A collection of <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> objects in a
	///     <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control.
	/// </summary>
	/// <remarks>
	/// 	<para>The <strong>RadToolBarItemCollection</strong> class represents a collection of
	///     <strong>RadToolBarItem</strong> objects. The <strong>RadToolBarItem</strong> objects
	/// 	in turn represent items (buttons, dropdowns or split buttons) within a
	/// 	<strong>RadToolBar</strong> control.</para> <list type="bullet">
	/// 		<item>
	///             Use the <see cref="P:Telerik.Web.UI.RadToolBarItemCollection.Item(System.Int32)">indexer</see> to programmatically retrieve a
	///             single RadToolBarItem from the collection, using array notation.
	///         </item>
	/// 		<item>
	///             Use the <strong>Count</strong> property to determine the total
	///             number of toolbar items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadToolBarItemCollection.Add(Telerik.Web.UI.RadToolBarItem)">Add</see> method to add toolbar items to the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadToolBarItemCollection.Remove(Telerik.Web.UI.RadToolBarItem)">Remove</see> method to remove toolbar items from the
	///             collection.
	///         </item>
	/// 	</list>
	/// </remarks>
	// Token: 0x02001B52 RID: 6994
	public class RadToolBarItemCollection : ControlItemCollection
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadToolBarItemCollection">RadToolBarItemCollection</see> class.
		/// </summary>
		/// <param name="parent">The owner of the collection.</param>
		// Token: 0x06010F1D RID: 69405 RVA: 0x003C064D File Offset: 0x003BE84D
		public RadToolBarItemCollection(Control parent)
			: base(parent)
		{
		}

		/// <summary>
		/// 	Gets the <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> object at the specified index in 
		/// 	the current <see cref="T:Telerik.Web.UI.RadToolBarItemCollection">RadToolBarItemCollection</see>.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index of the <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> to retrieve.
		/// </param>
		/// <returns>
		/// 	The <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> at the specified index in the 
		/// 	current <see cref="T:Telerik.Web.UI.RadToolBarItemCollection">RadToolBarItemCollection</see>.
		/// </returns>
		// Token: 0x170052C0 RID: 21184
		public RadToolBarItem this[int index]
		{
			get
			{
				return (RadToolBarItem)base[index];
			}
		}

		/// <summary>
		/// Appends the specified <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> object to the end of the
		/// current <see cref="T:Telerik.Web.UI.RadToolBarItemCollection">RadToolBarItemCollection</see>.
		/// </summary>
		/// <param name="item">
		/// The <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> to append to the end of the current
		/// <see cref="T:Telerik.Web.UI.RadToolBarItemCollection">RadToolBarItemCollection</see>.
		/// </param>
		/// <example>
		/// 	The following example demonstrates how to programmatically add toolbar buttons in a
		///     <strong>RadToolBar</strong> control.
		/// 	<code lang="CS">
		/// 		RadToolBarButton createNewButton = new RadToolBarButton("CreateNew");
		/// 		RadToolBar1.Items.Add(createNewButton);
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim createNewButton As RadToolBarButton = New RadToolBarButton("CreateNew")
		/// 		RadToolBar1.Items.Add(createNewButton)
		///     </code>
		/// </example>
		// Token: 0x06010F1F RID: 69407 RVA: 0x003C0664 File Offset: 0x003BE864
		public void Add(RadToolBarItem item)
		{
			base.Add(item);
		}

		/// <summary>
		///     Searches the <strong>ToolBarItemCollection</strong> for the first
		///     <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> with a <see cref="P:Telerik.Web.UI.RadToolBarItem.Text">Text</see> property equal to
		///     the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> which <see cref="P:Telerik.Web.UI.RadToolBarItem.Text">Text</see> property is equal
		///     to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. This method is not recursive. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="text">The value to search for.</param>
		// Token: 0x06010F20 RID: 69408 RVA: 0x003C066D File Offset: 0x003BE86D
		public RadToolBarItem FindItemByText(string text)
		{
			return base.FindChildByText<RadToolBarItem>(text);
		}

		/// <summary>
		///     Searches the <strong>ToolBarItemCollection</strong> for the first button item
		///     (<see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> or
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see>) with a
		/// 	<see cref="P:Telerik.Web.UI.RadToolBarButton.Value">Value</see> property equal
		///     to the specified value.
		/// </summary>
		/// <returns>
		///     A button item which <see cref="P:Telerik.Web.UI.RadToolBarButton.Value">Value</see> property is
		///     equal to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. This method is not recursive. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="value">The value to search for.</param>
		// Token: 0x06010F21 RID: 69409 RVA: 0x003C0676 File Offset: 0x003BE876
		public RadToolBarItem FindItemByValue(string value)
		{
			return base.FindChildByValue<RadToolBarItem>(value);
		}

		/// <summary>
		///     Searches the <strong>ToolBarItemCollection</strong> for the first
		///     <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> with a <see cref="P:Telerik.Web.UI.RadToolBarItem.Text">Text</see> property equal to
		///     the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> which <see cref="P:Telerik.Web.UI.RadToolBarItem.Text">Text</see> property is equal
		///     to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. This method is not recursive. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="text">The value to search for.</param>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x06010F22 RID: 69410 RVA: 0x003C067F File Offset: 0x003BE87F
		public RadToolBarItem FindItemByText(string text, bool ignoreCase)
		{
			return base.FindChildByText<RadToolBarItem>(text, ignoreCase);
		}

		/// <summary>
		///     Searches the <strong>ToolBarItemCollection</strong> for the first button item
		///     (<see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> or
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see>) with a
		/// 	<see cref="P:Telerik.Web.UI.RadToolBarButton.Value">Value</see> property equal
		///     to the specified value.
		/// </summary>
		/// <returns>
		///     A button item which <see cref="P:Telerik.Web.UI.RadToolBarButton.Value">Value</see> property is
		///     equal to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. This method is not recursive. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="value">The value to search for.</param>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x06010F23 RID: 69411 RVA: 0x003C0689 File Offset: 0x003BE889
		public RadToolBarItem FindItemByValue(string value, bool ignoreCase)
		{
			return base.FindChildByValue<RadToolBarItem>(value, ignoreCase);
		}

		/// <summary>
		/// Searches the items in the collection for a <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> which contains the specified attribute and attribute value.
		/// </summary>
		/// <param name="attributeName">The name of the target attribute.</param>
		/// <param name="attributeValue">The value of the target attribute</param>
		/// <returns>The <c>RadToolBarItem</c> that matches the specified arguments. Null (Nothing) is returned if no node is found.</returns>
		/// <remarks>This method is not recursive.</remarks>
		// Token: 0x06010F24 RID: 69412 RVA: 0x003C0693 File Offset: 0x003BE893
		public RadToolBarItem FindItemByAttribute(string attributeName, string attributeValue)
		{
			return base.FindChildByAttribute<RadToolBarItem>(attributeName, attributeValue);
		}

		/// <summary>
		/// Returns  the first <strong>RadToolBarItem</strong> 
		/// that matches the conditions defined by the specified predicate.
		/// The predicate should returns a boolean value.
		/// </summary>
		/// <example>
		/// The following example demonstrates how to use the <strong>FindItem</strong> method.
		/// <code lang="CS">	
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     RadToolBar1.FindItem(ItemWithEqualsTextAndValue);
		/// }
		/// private static bool ItemWithEqualsTextAndValue(RadToolBarItem item)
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
		///     RadToolBar1.FindItem(ItemWithEqualsTextAndValue)
		/// End Sub
		/// Private Shared Function ItemWithEqualsTextAndValue(ByVal item As RadToolBarItem) As Boolean
		///     If item.Text = item.Value Then
		///         Return True
		///     Else
		///         Return False
		///     End If
		/// End Function
		/// </code>
		/// </example>
		/// <param name="match">The Predicate &lt;&gt; that defines the conditions of the element to search for.</param>
		// Token: 0x06010F25 RID: 69413 RVA: 0x003C069D File Offset: 0x003BE89D
		public RadToolBarItem FindItem(Predicate<RadToolBarItem> match)
		{
			return base.FindChild<RadToolBarItem>(match);
		}

		/// <summary>
		/// 	Determines whether the specified <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> object is in the current 
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarItemCollection">RadToolBarItemCollection</see>.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> object to find.
		/// </param>
		/// <returns>
		/// 	<c>true</c> if the current collection contains the specified
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> object; otherwise, false.
		/// </returns>
		// Token: 0x06010F26 RID: 69414 RVA: 0x003C06A6 File Offset: 0x003BE8A6
		public bool Contains(RadToolBarItem item)
		{
			return base.Contains(item);
		}

		/// <summary>
		/// Appends the specified array of <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> objects
		/// to the end of the current <see cref="T:Telerik.Web.UI.RadToolBarItemCollection">RadToolBarItemCollection</see>.
		/// </summary>
		/// <example>
		///     The following example demonstrates how to use the <strong>AddRange</strong> method
		///     to add multiple items in a single step. 
		///     <code lang="CS">
		/// 		RadToolBarItem[] items = new RadToolBarItem[] { new RadToolBarButton("Create New"),
		/// 					new RadToolBarDropDown("Manage"),
		/// 					new RadToolBarSplitButton("Register Purchase")};
		/// 		RadToolBar1.Items.AddRange(items);
		///     </code>
		/// 	<code lang="VB">
		///         Dim items() As RadToolBarItem = {New RadToolBarButton("Create New"),
		/// 					New RadToolBarDropDown("Manage"),
		/// 					New RadToolBarSplitButton("Register Purchase")}
		///         RadToolBar1.Items.AddRange(items)
		///     </code>
		/// </example>
		/// <param name="items">
		///     The array of <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> objects to append to the end of the current 
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarItemCollection">RadToolBarItemCollection</see>.
		/// </param>
		// Token: 0x06010F27 RID: 69415 RVA: 0x003C06B0 File Offset: 0x003BE8B0
		public void AddRange(IEnumerable<RadToolBarItem> items)
		{
			IList<ControlItem> list = new List<ControlItem>();
			foreach (RadToolBarItem radToolBarItem in items)
			{
				list.Add(radToolBarItem);
			}
			base.AddRange(list);
		}

		/// <summary>
		/// Determines the index of the specified <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> object in
		/// 	the collection.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> to locate.
		/// </param>
		/// <returns>
		/// 	The zero-based index of a toolbar item within the current
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarItemCollection">RadToolBarItemCollection</see>, 
		/// 	if found; otherwise, -1.
		/// </returns>
		// Token: 0x06010F28 RID: 69416 RVA: 0x003C0708 File Offset: 0x003BE908
		public int IndexOf(RadToolBarItem item)
		{
			return base.IndexOf(item);
		}

		/// <summary>
		/// Inserts the specified <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> object in the current 
		/// <see cref="T:Telerik.Web.UI.RadToolBarItemCollection">RadToolBarItemCollection</see> at the specified index location.
		/// </summary>
		/// <param name="index">The zero-based index location at which to insert the
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see>.</param>
		/// <param name="item">The <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> to insert.</param>
		// Token: 0x06010F29 RID: 69417 RVA: 0x003C0711 File Offset: 0x003BE911
		public void Insert(int index, RadToolBarItem item)
		{
			base.Insert(index, item);
		}

		/// <summary>
		/// 	Removes the specified <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> object from the current
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarItemCollection">RadToolBarItemCollection</see>.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> object to remove.
		/// </param>
		// Token: 0x06010F2A RID: 69418 RVA: 0x003C071B File Offset: 0x003BE91B
		public void Remove(RadToolBarItem item)
		{
			base.Remove(item);
		}

		/// <summary>
		/// Removes the <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> object at the specified index 
		/// from the current <see cref="T:Telerik.Web.UI.RadToolBarItemCollection">RadToolBarItemCollection</see>.
		/// </summary>
		/// <param name="index">The zero-based index of the item to remove.</param>
		// Token: 0x06010F2B RID: 69419 RVA: 0x003C0724 File Offset: 0x003BE924
		public new void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x06010F2C RID: 69420 RVA: 0x003C0734 File Offset: 0x003BE934
		protected override void SetOwner(ControlItem item)
		{
			RadToolBarItem radToolBarItem = item as RadToolBarItem;
			RadToolBarButton radToolBarButton = item as RadToolBarButton;
			IRadToolBarItemContainer toolBar = radToolBarItem.ToolBar;
			if (toolBar != null && toolBar.Items.Contains(item) && toolBar != base.Parent)
			{
				toolBar.Items.Remove(item);
			}
			if (radToolBarButton != null)
			{
				radToolBarButton.Owner = (RadToolBar)base.Parent;
			}
		}
	}
}
