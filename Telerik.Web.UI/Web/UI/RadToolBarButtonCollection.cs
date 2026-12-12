using System;
using System.Collections.Generic;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	///     A collection of <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> objects in
	///     <see cref="T:Telerik.Web.UI.RadToolBarDropDown">RadToolBarDropDown</see> and
	/// 	<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see>.
	/// </summary>
	/// <remarks>
	/// 	<para>The <strong>RadToolBarButtonCollection</strong> class represents a collection of
	///     <strong>RadToolBarButton</strong> objects. The <strong>RadToolBarButton</strong> objects
	/// 	in turn represent buttons within a <see cref="T:Telerik.Web.UI.RadToolBarDropDown">RadToolBarDropDown</see> or
	/// 	a <see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see>.</para>
	/// 	<list type="bullet">
	/// 		<item>
	///             Use the <see cref="P:Telerik.Web.UI.RadToolBarButtonCollection.Item(System.Int32)">indexer</see> to programmatically retrieve a
	///             single RadToolBarButton from the collection, using array notation.
	///         </item>
	/// 		<item>
	///             Use the <strong>Count</strong> property to determine the total
	///             number of buttons in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadToolBarButtonCollection.Add(Telerik.Web.UI.RadToolBarButton)">Add</see> method to add buttons to the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadToolBarButtonCollection.Remove(Telerik.Web.UI.RadToolBarButton)">Remove</see> method to remove buttons from the
	///             collection.
	///         </item>
	/// 	</list>
	/// </remarks>
	// Token: 0x02001B53 RID: 6995
	public class RadToolBarButtonCollection : RadToolBarItemCollection
	{
		/// <summary>
		/// Initializes a new instance of the
		/// <see cref="T:Telerik.Web.UI.RadToolBarButtonCollection">RadToolBarButtonCollection</see> class.
		/// </summary>
		/// <param name="parent">The owner of the collection.</param>
		// Token: 0x06010F2D RID: 69421 RVA: 0x003C0790 File Offset: 0x003BE990
		public RadToolBarButtonCollection(Control parent)
			: base(parent)
		{
		}

		/// <summary>
		/// 	Gets the <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> object at the specified index in 
		/// 	the current <see cref="T:Telerik.Web.UI.RadToolBarButtonCollection">RadToolBarButtonCollection</see>.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index of the <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> to retrieve.
		/// </param>
		/// <returns>
		/// 	The <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> at the specified index in the 
		/// 	current <see cref="T:Telerik.Web.UI.RadToolBarButtonCollection">RadToolBarButtonCollection</see>.
		/// </returns>
		// Token: 0x170052C1 RID: 21185
		public RadToolBarButton this[int index]
		{
			get
			{
				return (RadToolBarButton)base[index];
			}
		}

		/// <summary>
		/// Appends the specified <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> object to the end of the
		/// current <see cref="T:Telerik.Web.UI.RadToolBarButtonCollection">RadToolBarButtonCollection</see>.
		/// </summary>
		/// <param name="item">
		/// The <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> to append to the end of the current
		/// <see cref="T:Telerik.Web.UI.RadToolBarButtonCollection">RadToolBarButtonCollection</see>.
		/// </param>
		/// <example>
		/// 	The following example demonstrates how to programmatically add toolbar buttons to a
		///     <strong>RadToolBarDropDown</strong>.
		/// 	<code lang="CS">
		/// 		RadToolBarDropDown manageDropDown = new RadToolBarDropDown("Manage");
		///
		/// 		RadToolBarButton manageUsersButton = new RadToolBarButton("Users");
		/// 		manageDropDown.Buttons.Add(manageUsersButton);
		///
		/// 		RadToolBarButton manageOrdersButton = new RadToolBarButton("Orders");
		/// 		manageDropDown.Buttons.Add(manageOrdersButton);
		///
		/// 		RadToolBar1.Items.Add(manageDropDown);
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim manageDropDown As RadToolBarDropDown = New RadToolBarDropDown("Manage")
		///
		/// 		Dim manageUsersButton As RadToolBarButton = New RadToolBarButton("Users")
		/// 		manageDropDown.Buttons.Add(manageUsersButton)
		///
		/// 		Dim manageOrdersButton As RadToolBarButton = New RadToolBarButton("Orders")
		/// 		manageDropDown.Buttons.Add(manageOrdersButton)
		///
		/// 		RadToolBar1.Items.Add(manageDropDown)
		///     </code>
		/// </example>
		// Token: 0x06010F2F RID: 69423 RVA: 0x003C07A7 File Offset: 0x003BE9A7
		public void Add(RadToolBarButton item)
		{
			base.Add(item);
		}

		/// <summary>
		///     Searches the <strong>RadToolBarButtonCollection</strong> for the first
		///     <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> with a <see cref="P:Telerik.Web.UI.RadToolBarItem.Text">Text</see> property equal to
		///     the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> which <see cref="P:Telerik.Web.UI.RadToolBarItem.Text">Text</see> property is equal
		///     to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. This method is not recursive. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="text">The value to search for.</param>
		// Token: 0x06010F30 RID: 69424 RVA: 0x003C07B0 File Offset: 0x003BE9B0
		public RadToolBarButton FindButtonByText(string text)
		{
			return base.FindChildByText<RadToolBarButton>(text);
		}

		/// <summary>
		///     Searches the <strong>RadToolBarButtonCollection</strong> for the first
		///     <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> with a <see cref="P:Telerik.Web.UI.RadToolBarButton.Value">Value</see> property equal
		///     to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> whose <see cref="P:Telerik.Web.UI.RadToolBarButton.Value">Value</see> property is
		///     equal to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. This method is not recursive. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="value">The value to search for.</param>
		// Token: 0x06010F31 RID: 69425 RVA: 0x003C07B9 File Offset: 0x003BE9B9
		public RadToolBarButton FindButtonByValue(string value)
		{
			return base.FindChildByValue<RadToolBarButton>(value);
		}

		/// <summary>
		/// Searches the items in the collection for a <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see>
		/// which contains the specified attribute and attribute value.
		/// </summary>
		/// <param name="attributeName">The name of the target attribute.</param>
		/// <param name="attributeValue">The value of the target attribute</param>
		/// <returns>The <c>RadToolBarButton</c> that matches the specified arguments.
		/// 	Null (Nothing) is returned if no node is found.</returns>
		/// <remarks>This method is not recursive.</remarks>
		// Token: 0x06010F32 RID: 69426 RVA: 0x003C07C2 File Offset: 0x003BE9C2
		public RadToolBarButton FindButtonByAttribute(string attributeName, string attributeValue)
		{
			return base.FindChildByAttribute<RadToolBarButton>(attributeName, attributeValue);
		}

		/// <summary>
		/// 	Determines whether the specified <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> object
		/// 	is in the current <see cref="T:Telerik.Web.UI.RadToolBarButtonCollection">RadToolBarButtonCollection</see>.
		/// </summary>
		/// <param name="button">
		/// 	The <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> object to find.
		/// </param>
		/// <returns>
		/// 	<c>true</c> if the current collection contains the specified
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> object; otherwise, false.
		/// </returns>
		// Token: 0x06010F33 RID: 69427 RVA: 0x003C07CC File Offset: 0x003BE9CC
		public bool Contains(RadToolBarButton button)
		{
			return base.Contains(button);
		}

		/// <summary>
		/// Appends the specified array of <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> objects
		/// to the end of the current <see cref="T:Telerik.Web.UI.RadToolBarButtonCollection">RadToolBarButtonCollection</see>.
		/// </summary>
		/// <example>
		///     The following example demonstrates how to use the <strong>AddRange</strong> method
		///     to add multiple buttons in a single step. 
		/// 	<code lang="CS">
		/// 		RadToolBarDropDown manageDropDown = new RadToolBarDropDown("Manage");
		/// 		RadToolBarButton[] buttons = new RadToolBarButton[] { new RadToolBarButton("Users"),
		/// 					new RadToolBarButton("Orders")};
		///
		/// 		manageDropDown.Buttons.AddRange(buttons);
		///
		/// 		RadToolBar1.Items.Add(manageDropDown);
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim manageDropDown As RadToolBarDropDown = New RadToolBarDropDown("Manage")
		///         Dim buttons() As RadToolBarButton = {New RadToolBarButton("Users"),
		/// 					New RadToolBarButton("Orders")}
		///
		/// 		manageDropDown.Buttons.AddRange(buttons)
		///
		/// 		RadToolBar1.Items.Add(manageDropDown)
		///     </code>
		/// </example>
		/// <param name="buttons">
		///     The array of <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> objects to append to
		/// 	the end of the current <see cref="T:Telerik.Web.UI.RadToolBarButtonCollection">RadToolBarButtonCollection</see>.
		/// </param>
		// Token: 0x06010F34 RID: 69428 RVA: 0x003C07D8 File Offset: 0x003BE9D8
		public void AddRange(IEnumerable<RadToolBarButton> buttons)
		{
			IList<ControlItem> list = new List<ControlItem>();
			foreach (RadToolBarButton radToolBarButton in buttons)
			{
				list.Add(radToolBarButton);
			}
			base.AddRange(list);
		}

		/// <summary>
		/// Determines the index of the specified <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> object in
		/// 	the collection.
		/// </summary>
		/// <param name="button">
		/// 	The <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> to locate.
		/// </param>
		/// <returns>
		/// 	The zero-based index of a toolbar button within the current
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarButtonCollection">RadToolBarButtonCollection</see>, 
		/// 	if found; otherwise, -1.
		/// </returns>
		// Token: 0x06010F35 RID: 69429 RVA: 0x003C0830 File Offset: 0x003BEA30
		public int IndexOf(RadToolBarButton button)
		{
			return base.IndexOf(button);
		}

		/// <summary>
		/// Inserts the specified <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> object in the current 
		/// <see cref="T:Telerik.Web.UI.RadToolBarButtonCollection">RadToolBarButtonCollection</see> at the specified index location.
		/// </summary>
		/// <param name="index">The zero-based index location at which to insert the
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see>.</param>
		/// <param name="button">The <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> to insert.</param>
		// Token: 0x06010F36 RID: 69430 RVA: 0x003C0839 File Offset: 0x003BEA39
		public void Insert(int index, RadToolBarButton button)
		{
			base.Insert(index, button);
		}

		/// <summary>
		/// 	Removes the specified <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> object from the current
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarButtonCollection">RadToolBarButtonCollection</see>.
		/// </summary>
		/// <param name="button">
		/// 	The <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> object to remove.
		/// </param>
		// Token: 0x06010F37 RID: 69431 RVA: 0x003C0843 File Offset: 0x003BEA43
		public void Remove(RadToolBarButton button)
		{
			base.Remove(button);
		}

		/// <summary>
		/// Removes the <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> object at the specified index 
		/// from the current <see cref="T:Telerik.Web.UI.RadToolBarButtonCollection">RadToolBarButtonCollection</see>.
		/// </summary>
		/// <param name="index">The zero-based index of the button to remove.</param>
		// Token: 0x06010F38 RID: 69432 RVA: 0x003C084C File Offset: 0x003BEA4C
		public new void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x06010F39 RID: 69433 RVA: 0x003C085C File Offset: 0x003BEA5C
		protected override void SetOwner(ControlItem item)
		{
			RadToolBarButton radToolBarButton = item as RadToolBarButton;
			IControlItemContainer owner = radToolBarButton.Owner;
			if (owner != null && owner.Items.Contains(item) && owner != base.Parent)
			{
				owner.Items.Remove(item);
			}
			radToolBarButton.Owner = (IRadToolBarItemContainer)base.Parent;
		}
	}
}
