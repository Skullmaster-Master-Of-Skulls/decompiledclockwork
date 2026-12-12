using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	///     A collection of <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> objects in a
	///     <see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see> control.
	/// </summary>
	/// <remarks>
	/// 	<para>The <strong>RadMenuItemCollection</strong> class represents a collection of
	///     <strong>RadMenuItem</strong> objects. The <strong>RadMenuItem</strong> objects in turn represent 
	///     menu items within a <strong>RadMenu</strong> control.</para>
	/// 	<list type="bullet">
	/// 		<item>
	///             Use the <see cref="P:Telerik.Web.UI.RadMenuItemCollection.Item(System.Int32)">indexer</see> to programmatically retrieve a
	///             single RadMenuItem from the collection, using array notation.
	///         </item>
	/// 		<item>
	///             Use the <strong>Count</strong> property to determine the total
	///             number of menu items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadMenuItemCollection.Add(Telerik.Web.UI.RadMenuItem)">Add</see> method to add menu items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadMenuItemCollection.Remove(Telerik.Web.UI.RadMenuItem)">Remove</see> method to remove menu items from the
	///             collection.
	///         </item>
	/// 	</list>
	/// </remarks>
	/// <moduleiscollection />
	// Token: 0x020011BC RID: 4540
	public class RadMenuItemCollection : ControlItemCollection, IList<RadMenuItem>, ICollection<RadMenuItem>, IEnumerable<RadMenuItem>, IEnumerable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadMenuItemCollection" /> class.
		/// </summary>
		/// <param name="parent">The owner of the collection.</param>
		// Token: 0x0600BAB2 RID: 47794 RVA: 0x00298B7C File Offset: 0x00296D7C
		public RadMenuItemCollection(Control parent)
			: base(parent)
		{
		}

		/// <summary>
		/// 	Gets the <see cref="T:Telerik.Web.UI.RadMenuItem" /> object at the specified index in 
		/// 	the current <see cref="T:Telerik.Web.UI.RadMenuItemCollection" />.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index of the <see cref="T:Telerik.Web.UI.RadMenuItem" /> to retrieve.
		/// </param>
		/// <returns>
		/// 	The <see cref="T:Telerik.Web.UI.RadMenuItem" /> at the specified index in the 
		/// 	current <see cref="T:Telerik.Web.UI.RadMenuItemCollection" />.
		/// </returns>
		// Token: 0x17003C40 RID: 15424
		public RadMenuItem this[int index]
		{
			get
			{
				return (RadMenuItem)base[index];
			}
			set
			{
				base[index] = value;
			}
		}

		/// <summary>
		/// 	Appends the specified <see cref="T:Telerik.Web.UI.RadMenuItem" /> object to the end of the current <see cref="T:Telerik.Web.UI.RadMenuItemCollection" />.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadMenuItem" /> to append to the end of the current <see cref="T:Telerik.Web.UI.RadMenuItemCollection" />.
		/// </param>
		/// <example>
		/// 	The following example demonstrates how to programmatically add items in a
		///     <strong>RadMenu</strong> control.
		/// 	<code lang="CS">
		/// 		RadMenuItem newsItem = new RadMenuItem("News");
		/// 		RadMenu1.Items.Add(newsItem);
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim newsItem As RadMenuItem = New RadMenuItem("News")
		/// 		RadMenu1.Items.Add(newsItem)
		///     </code>
		/// </example>
		// Token: 0x0600BAB5 RID: 47797 RVA: 0x00298B9D File Offset: 0x00296D9D
		public virtual void Add(RadMenuItem item)
		{
			base.Add(item);
		}

		/// <summary>
		///     Searches the <strong>RadMenuItemCollection</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> with a <see cref="P:Telerik.Web.UI.RadMenuItem.Text">Text</see> property equal to
		///     the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> whose <see cref="P:Telerik.Web.UI.RadMenuItem.Text">Text</see> property is equal
		///     to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. This method is not recursive. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="text">The value to search for.</param>
		// Token: 0x0600BAB6 RID: 47798 RVA: 0x00298BA6 File Offset: 0x00296DA6
		public RadMenuItem FindItemByText(string text)
		{
			return base.FindChildByText<RadMenuItem>(text);
		}

		/// <summary>
		///     Searches the <strong>RadMenu</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> with a <see cref="P:Telerik.Web.UI.RadMenuItem.Text">Text</see> property equal to
		///     the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> whose <see cref="P:Telerik.Web.UI.RadMenuItem.Text">Text</see> property is equal
		///     to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="text">The value to search for.</param> 
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x0600BAB7 RID: 47799 RVA: 0x00298BAF File Offset: 0x00296DAF
		public RadMenuItem FindItemByText(string text, bool ignoreCase)
		{
			return base.FindChildByText<RadMenuItem>(text, ignoreCase);
		}

		/// <summary>
		///     Searches the <strong>RadMenuItemCollection</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> with a <see cref="P:Telerik.Web.UI.RadMenuItem.Value">Value</see> property equal
		///     to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> whose <see cref="P:Telerik.Web.UI.RadMenuItem.Value">Value</see> property is
		///     equal to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. This method is not recursive. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="value">The value to search for.</param>
		// Token: 0x0600BAB8 RID: 47800 RVA: 0x00298BB9 File Offset: 0x00296DB9
		public RadMenuItem FindItemByValue(string value)
		{
			return base.FindChildByValue<RadMenuItem>(value);
		}

		/// <summary>
		///     Searches the <strong>RadMenu</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> with a <see cref="P:Telerik.Web.UI.RadMenuItem.Value">Value</see> property equal
		///     to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> whose <see cref="P:Telerik.Web.UI.RadMenuItem.Value">Value</see> property is
		///     equal to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="value">The value to search for.</param>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x0600BAB9 RID: 47801 RVA: 0x00298BC2 File Offset: 0x00296DC2
		public RadMenuItem FindItemByValue(string value, bool ignoreCase)
		{
			return base.FindChildByValue<RadMenuItem>(value, ignoreCase);
		}

		/// <summary>
		/// Searches the items in the collection for a <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> which contains the specified attribute and attribute value.
		/// </summary>
		/// <param name="attributeName">The name of the target attribute.</param>
		/// <param name="attributeValue">The value of the target attribute</param>
		/// <returns>The <c>RadMenuItem</c> that matches the specified arguments. Null (Nothing) is returned if no node is found.</returns>
		/// <remarks>This method is not recursive.</remarks>
		// Token: 0x0600BABA RID: 47802 RVA: 0x00298BCC File Offset: 0x00296DCC
		public RadMenuItem FindItemByAttribute(string attributeName, string attributeValue)
		{
			return base.FindChildByAttribute<RadMenuItem>(attributeName, attributeValue);
		}

		/// <summary>
		/// Returns  the first <strong>RadMenuItem</strong> 
		/// that matches the conditions defined by the specified predicate.
		/// The predicate should returns a boolean value.
		/// </summary>
		/// <example>
		/// The following example demonstrates how to use the <strong>FindItem</strong> method.
		/// <code lang="CS">	
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     RadMenu1.FindItem(ItemWithEqualsTextAndValue);
		/// }
		/// private static bool ItemWithEqualsTextAndValue(RadMenuItem item)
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
		///     RadMenu1.FindItem(ItemWithEqualsTextAndValue)
		/// End Sub
		/// Private Shared Function ItemWithEqualsTextAndValue(ByVal item As RadMenuItem) As Boolean
		///     If item.Text = item.Value Then
		///         Return True
		///     Else
		///         Return False
		///     End If
		/// End Function
		/// </code>
		/// </example>
		/// <param name="match">The Predicate &lt;&gt; that defines the conditions of the element to search for.</param>
		// Token: 0x0600BABB RID: 47803 RVA: 0x00298BD6 File Offset: 0x00296DD6
		public RadMenuItem FindItem(Predicate<RadMenuItem> match)
		{
			return base.FindChild<RadMenuItem>(match);
		}

		/// <summary>
		/// 	Determines whether the specified <see cref="T:Telerik.Web.UI.RadMenuItem" /> object is in the current 
		/// 	<see cref="T:Telerik.Web.UI.RadMenuItemCollection" />.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadMenuItem" /> object to find.
		/// </param>
		/// <returns>
		/// 	<c>true</c> if the current collection contains the specified <see cref="T:Telerik.Web.UI.RadMenuItem" /> object; 
		/// 	otherwise, false.
		/// </returns>
		// Token: 0x0600BABC RID: 47804 RVA: 0x00298BDF File Offset: 0x00296DDF
		public virtual bool Contains(RadMenuItem item)
		{
			return base.Contains(item);
		}

		/// <summary>
		/// Copies the contents of the current <see cref="T:Telerik.Web.UI.RadMenuItemCollection" /> into the 
		/// specified array of <see cref="T:Telerik.Web.UI.RadMenuItem" /> objects.
		/// </summary>
		/// <param name="array">The target array.</param>
		/// <param name="index">The index to start copying from.</param>
		// Token: 0x0600BABD RID: 47805 RVA: 0x00298BE8 File Offset: 0x00296DE8
		public virtual void CopyTo(RadMenuItem[] array, int index)
		{
			base.CopyTo(array, index);
		}

		/// <summary>Appends the specified array of <see cref="T:Telerik.Web.UI.RadMenuItem" /> objects to the end of the 
		/// current <see cref="T:Telerik.Web.UI.RadMenuItemCollection" />.
		/// </summary>
		/// <example>
		///     The following example demonstrates how to use the <strong>AddRange</strong> method
		///     to add multiple items in a single step. 
		///     <code lang="CS">
		/// 		RadMenuItem[] items = new RadMenuItem[] { new RadMenuItem("First"), new RadMenuItem("Second"), new RadMenuItem("Third") };
		/// 		RadMenu1.Items.AddRange(items);
		///     </code>
		/// 	<code lang="VB">
		///         Dim items() As RadMenuItem = {New RadMenuItem("First"), New RadMenuItem("Second"), New RadMenuItem("Third")}
		///         RadMenu1.Items.AddRange(items)
		///     </code>
		/// </example>
		/// <param name="items">
		///     The array of <see cref="T:Telerik.Web.UI.RadMenuItem" /> to append to the end of the current <see cref="T:Telerik.Web.UI.RadMenuItemCollection" />.
		/// </param>
		// Token: 0x0600BABE RID: 47806 RVA: 0x00298BF4 File Offset: 0x00296DF4
		public virtual void AddRange(IEnumerable<RadMenuItem> items)
		{
			IList<ControlItem> list = new List<ControlItem>();
			foreach (RadMenuItem radMenuItem in items)
			{
				list.Add(radMenuItem);
			}
			base.AddRange(list);
		}

		/// <summary>
		/// Determines the index of the specified <see cref="T:Telerik.Web.UI.RadMenuItem" /> object in the collection.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadMenuItem" /> to locate.
		/// </param>
		/// <returns>
		/// 	The zero-based index of item within the current <see cref="T:Telerik.Web.UI.RadMenuItemCollection" />,
		/// 	if found; otherwise, -1.
		/// </returns>
		// Token: 0x0600BABF RID: 47807 RVA: 0x00298C4C File Offset: 0x00296E4C
		public virtual int IndexOf(RadMenuItem item)
		{
			return base.IndexOf(item);
		}

		/// <summary>
		/// Inserts the specified <see cref="T:Telerik.Web.UI.RadMenuItem" /> object in the current 
		/// <see cref="T:Telerik.Web.UI.RadMenuItemCollection" /> at the specified index location.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index location at which to insert the <see cref="T:Telerik.Web.UI.RadMenuItem" />.
		/// </param>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadMenuItem" /> to insert.
		/// </param>
		// Token: 0x0600BAC0 RID: 47808 RVA: 0x00298C55 File Offset: 0x00296E55
		public virtual void Insert(int index, RadMenuItem item)
		{
			base.Insert(index, item);
		}

		/// <summary>
		/// 	Removes the specified <see cref="T:Telerik.Web.UI.RadMenuItem" /> object from the current
		/// 	<see cref="T:Telerik.Web.UI.RadMenuItemCollection" />.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> object to remove.
		/// </param>
		// Token: 0x0600BAC1 RID: 47809 RVA: 0x00298C5F File Offset: 0x00296E5F
		public virtual void Remove(RadMenuItem item)
		{
			base.Remove(item);
			item.Owner = null;
		}

		/// <summary>
		/// Removes the <see cref="T:Telerik.Web.UI.RadMenuItem" /> object at the specified index 
		/// from the current <see cref="T:Telerik.Web.UI.RadMenuItemCollection" />.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index of the index to remove.
		/// </param>
		// Token: 0x0600BAC2 RID: 47810 RVA: 0x00298C6F File Offset: 0x00296E6F
		public new void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x0600BAC3 RID: 47811 RVA: 0x00298C80 File Offset: 0x00296E80
		protected override void SetOwner(ControlItem item)
		{
			RadMenuItem radMenuItem = item as RadMenuItem;
			IRadMenuItemContainer owner = radMenuItem.Owner;
			if (owner != null && owner.Items.Contains(item) && owner != base.Parent)
			{
				owner.Items.Remove(item);
			}
			radMenuItem.Owner = (IRadMenuItemContainer)base.Parent;
		}

		// Token: 0x0600BAC4 RID: 47812 RVA: 0x00298CD2 File Offset: 0x00296ED2
		int IList<RadMenuItem>.IndexOf(RadMenuItem item)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600BAC5 RID: 47813 RVA: 0x00298CD9 File Offset: 0x00296ED9
		void IList<RadMenuItem>.Insert(int index, RadMenuItem item)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600BAC6 RID: 47814 RVA: 0x00298CE0 File Offset: 0x00296EE0
		void IList<RadMenuItem>.RemoveAt(int index)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17003C41 RID: 15425
		RadMenuItem IList<RadMenuItem>.this[int index]
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600BAC9 RID: 47817 RVA: 0x00298CF5 File Offset: 0x00296EF5
		void ICollection<RadMenuItem>.Add(RadMenuItem item)
		{
			this.Add(item);
		}

		// Token: 0x0600BACA RID: 47818 RVA: 0x00298CFE File Offset: 0x00296EFE
		void ICollection<RadMenuItem>.Clear()
		{
			base.Clear();
		}

		// Token: 0x0600BACB RID: 47819 RVA: 0x00298D06 File Offset: 0x00296F06
		bool ICollection<RadMenuItem>.Contains(RadMenuItem item)
		{
			return this.Contains(item);
		}

		// Token: 0x0600BACC RID: 47820 RVA: 0x00298D0F File Offset: 0x00296F0F
		void ICollection<RadMenuItem>.CopyTo(RadMenuItem[] array, int arrayIndex)
		{
			this.CopyTo(array, arrayIndex);
		}

		// Token: 0x17003C42 RID: 15426
		// (get) Token: 0x0600BACD RID: 47821 RVA: 0x00298D19 File Offset: 0x00296F19
		int ICollection<RadMenuItem>.Count
		{
			get
			{
				return base.Count;
			}
		}

		// Token: 0x17003C43 RID: 15427
		// (get) Token: 0x0600BACE RID: 47822 RVA: 0x00298D21 File Offset: 0x00296F21
		bool ICollection<RadMenuItem>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600BACF RID: 47823 RVA: 0x00298D24 File Offset: 0x00296F24
		bool ICollection<RadMenuItem>.Remove(RadMenuItem item)
		{
			bool flag = this.Contains(item);
			this.Remove(item);
			return flag;
		}

		// Token: 0x0600BAD0 RID: 47824 RVA: 0x00298E84 File Offset: 0x00297084
		IEnumerator<RadMenuItem> IEnumerable<RadMenuItem>.GetEnumerator()
		{
			foreach (object obj in this)
			{
				RadMenuItem menuItem = (RadMenuItem)obj;
				yield return menuItem;
			}
			yield break;
		}

		// Token: 0x0600BAD1 RID: 47825 RVA: 0x00298FE0 File Offset: 0x002971E0
		IEnumerator IEnumerable.GetEnumerator()
		{
			foreach (object obj in this)
			{
				RadMenuItem menuItem = (RadMenuItem)obj;
				yield return menuItem;
			}
			yield break;
		}
	}
}
