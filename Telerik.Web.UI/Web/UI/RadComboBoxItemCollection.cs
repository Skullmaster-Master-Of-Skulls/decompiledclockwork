using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;
using Telerik.Web.UI.ComboBox;

namespace Telerik.Web.UI
{
	/// <summary>
	///     A collection of <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> objects in a
	///     <see cref="T:Telerik.Web.UI.RadComboBox">RadComboBox</see> control.
	/// </summary>
	/// <remarks>
	/// 	The <strong>RadComboBoxItemCollection</strong> class represents a collection of
	///     <strong>RadComboBoxItem</strong> objects.
	/// 	<list type="bullet">
	/// 		<item>
	///             Use the <see cref="P:Telerik.Web.UI.RadComboBoxItemCollection.Item(System.Int32)">indexer</see> to programmatically retrieve a
	///             single RadComboBoxItem from the collection, using array notation.
	///         </item>
	/// 		<item>
	///             Use the <strong>Count</strong> property to determine the total
	///             number of combo items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadComboBoxItemCollection.Add(Telerik.Web.UI.RadComboBoxItem)">Add</see> method to add items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadComboBoxItemCollection.Remove(Telerik.Web.UI.RadComboBoxItem)">Remove</see> method to remove items from the
	///             collection.
	///         </item>
	/// 	</list>
	/// </remarks>
	/// <moduleiscollection />
	// Token: 0x0200101C RID: 4124
	public class RadComboBoxItemCollection : ControlItemCollection, IList<RadComboBoxItem>, ICollection<RadComboBoxItem>, IEnumerable<RadComboBoxItem>, IEnumerable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadComboBoxItemCollection">RadComboBoxItemCollection</see> class.
		/// </summary>
		/// <param name="parent">The owner of the collection.</param>
		// Token: 0x0600A2CA RID: 41674 RVA: 0x00243E28 File Offset: 0x00242028
		public RadComboBoxItemCollection(Control parent)
			: base(parent)
		{
		}

		// Token: 0x0600A2CB RID: 41675 RVA: 0x00243E31 File Offset: 0x00242031
		protected override void AddItemToParentControls(int index, ControlItem item)
		{
			if (index >= 0)
			{
				index += 2;
			}
			base.AddItemToParentControls(index, item);
		}

		/// <summary>
		/// 	Gets the <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> object at the specified index in 
		/// 	the current <see cref="T:Telerik.Web.UI.RadComboBoxItemCollection">RadComboBoxItemCollection</see>.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index of the <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> to retrieve.
		/// </param>
		/// <returns>
		/// 	The <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> at the specified index in the 
		/// 	current <see cref="T:Telerik.Web.UI.RadComboBoxItemCollection">RadComboBoxItemCollection</see>.
		/// </returns>
		// Token: 0x1700337A RID: 13178
		public RadComboBoxItem this[int index]
		{
			get
			{
				RadComboBoxItem radComboBoxItem2;
				try
				{
					RadComboBoxItem radComboBoxItem = (RadComboBoxItem)base[index];
					radComboBoxItem2 = radComboBoxItem;
				}
				catch (ArgumentOutOfRangeException)
				{
					throw new ArgumentOutOfRangeException("index", string.Concat(new object[]
					{
						base.Parent.ID,
						": Items selection is out of range. Index ",
						index,
						" is not available in the Items collection."
					}));
				}
				return radComboBoxItem2;
			}
			set
			{
				base[index] = value;
			}
		}

		/// <summary>
		/// Appends the specified <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> object to the end of the current <see cref="T:Telerik.Web.UI.RadComboBoxItemCollection">RadComboBoxItemCollection</see>.
		/// </summary>
		/// <param name="item">
		/// The <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> to append to the end of the current <see cref="T:Telerik.Web.UI.RadComboBoxItemCollection">RadComboBoxItemCollection</see>.
		/// </param>
		/// <example>
		/// 	The following example demonstrates how to programmatically add items in a
		///     <strong>RadComboBox</strong> control.
		/// 	<code lang="CS">
		/// 		RadComboBoxItem newsItem = new RadComboBoxItem("News");
		/// 		RadComboBox1.Items.Add(newsItem);
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim newsItem As RadPanelItem = New RadComboBoxItem("News")
		/// 		RadComboBox1.Items.Add(newsItem)
		///     </code>
		/// </example>
		// Token: 0x0600A2CE RID: 41678 RVA: 0x00243EBE File Offset: 0x002420BE
		public virtual void Add(RadComboBoxItem item)
		{
			if (item.GetType() == typeof(RadComboBoxDefaultItem))
			{
				throw new Exception("A default item could not be added manually in the RadComboBoxItemCollection");
			}
			base.Add(item);
		}

		/// <summary>
		/// Appends an item to the collection.
		/// </summary>
		/// <param name="text">The text of the new item.</param>
		// Token: 0x0600A2CF RID: 41679 RVA: 0x00243EEC File Offset: 0x002420EC
		public virtual void Add(string text)
		{
			RadComboBoxItem radComboBoxItem = new RadComboBoxItem(text);
			base.Add(radComboBoxItem);
		}

		/// <summary>
		/// Finds the first <strong>RadComboBoxItem</strong> with <strong>Text</strong> that
		/// matches the given text value.
		/// </summary>
		/// <returns>
		/// 	<font size="1">The first <strong>RadComboBoxItem</strong> that matches the
		/// specified text value.</font>
		/// </returns>
		/// <param name="text">The string to search for.</param>
		/// <remarks>This method is not recursive.</remarks>
		// Token: 0x0600A2D0 RID: 41680 RVA: 0x00243F07 File Offset: 0x00242107
		public RadComboBoxItem FindItemByText(string text)
		{
			return base.FindChildByText<RadComboBoxItem>(text);
		}

		/// <summary>
		/// Finds the first <strong>RadComboBoxItem</strong> with <strong>Value</strong> that
		/// matches the given value.
		/// </summary>
		/// <returns>
		/// 	<font size="1">The first <strong>RadComboBoxItem</strong> that matches the
		/// specified value.</font>
		/// </returns>
		/// <param name="value">The value to search for.</param>
		/// <remarks>This methods is not recursive.</remarks>
		// Token: 0x0600A2D1 RID: 41681 RVA: 0x00243F10 File Offset: 0x00242110
		public RadComboBoxItem FindItemByValue(string value)
		{
			return base.FindChildByValue<RadComboBoxItem>(value);
		}

		/// <summary>
		/// Searches the items in the collection for a <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> which contains the specified attribute and attribute value.
		/// </summary>
		/// <param name="attributeName">The name of the target attribute.</param>
		/// <param name="attributeValue">The value of the target attribute</param>
		/// <returns>The <c>RadComboBoxItem</c> that matches the specified arguments. Null (Nothing) is returned if no node is found.</returns>
		/// <remarks>This method is not recursive.</remarks>
		// Token: 0x0600A2D2 RID: 41682 RVA: 0x00243F19 File Offset: 0x00242119
		public RadComboBoxItem FindItemByAttribute(string attributeName, string attributeValue)
		{
			return base.FindChildByAttribute<RadComboBoxItem>(attributeName, attributeValue);
		}

		/// <summary>
		/// Finds the first <strong>RadComboBoxItem</strong> with <strong>Text</strong> that
		/// matches the given text value.
		/// </summary>
		/// <returns>
		/// 	<font size="1">The first <strong>RadComboBoxItem</strong> that matches the
		/// specified text value.</font>
		/// </returns>
		/// <example>
		/// 	<code lang="VB" title="[New Example]">
		/// Dim item As RadComboBoxItem = RadComboBox1.FindItemByText("New York",true)
		///     </code>
		/// 	<code lang="CS" title="[New Example]">
		/// RadComboBoxItem item = RadComboBox1.FindItemByText("New York",true);
		///     </code>
		/// </example>
		/// <param name="text">The string to search for.</param>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x0600A2D3 RID: 41683 RVA: 0x00243F23 File Offset: 0x00242123
		public RadComboBoxItem FindItemByText(string text, bool ignoreCase)
		{
			return base.FindChildByText<RadComboBoxItem>(text, ignoreCase);
		}

		/// <summary>
		/// Finds the first <strong>RadComboBoxItem</strong> with <strong>Value</strong> that
		/// matches the given value.
		/// </summary>
		/// <returns>
		/// 	<font size="1">The first <strong>RadComboBoxItem</strong> that matches the
		/// specified value.</font>
		/// </returns>
		/// <example>
		/// 	<code lang="VB" title="[New Example]">
		/// Dim item As RadComboBoxItem = RadComboBox1.FindItemByValue("1", true)
		///     </code>
		/// 	<code lang="CS" title="[New Example]">
		/// RadComboBoxItem item = RadComboBox1.FindItemByValue("1", true);
		///     </code>
		/// </example>
		/// <param name="value">The value to search for.</param>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x0600A2D4 RID: 41684 RVA: 0x00243F2D File Offset: 0x0024212D
		public RadComboBoxItem FindItemByValue(string value, bool ignoreCase)
		{
			return base.FindChildByValue<RadComboBoxItem>(value, ignoreCase);
		}

		/// <summary>
		/// Returns the index of the first <strong>RadComboBoxItem</strong> with
		/// <strong>Text</strong> that matches the given text value.
		/// </summary>
		/// <param name="text">The string to search for.</param>
		// Token: 0x0600A2D5 RID: 41685 RVA: 0x00243F37 File Offset: 0x00242137
		public int FindItemIndexByText(string text)
		{
			return this.FindItemIndexByText(text, false);
		}

		/// <summary>
		/// Returns the index of the first <strong>RadComboBoxItem</strong> with
		/// <strong>Text</strong> that matches the given text value.
		/// </summary>
		/// <param name="text">The string to search for.</param>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x0600A2D6 RID: 41686 RVA: 0x00243F44 File Offset: 0x00242144
		public int FindItemIndexByText(string text, bool ignoreCase)
		{
			RadComboBoxItem radComboBoxItem = this.FindItemByText(text, ignoreCase);
			if (radComboBoxItem == null)
			{
				return -1;
			}
			return this.IndexOf(radComboBoxItem);
		}

		/// <summary>
		/// Returns the index of the first <strong>RadComboBoxItem</strong> with
		/// <strong>Value</strong> that matches the given value.
		/// </summary>
		/// <param name="value">The value to search for.</param>
		// Token: 0x0600A2D7 RID: 41687 RVA: 0x00243F66 File Offset: 0x00242166
		public int FindItemIndexByValue(string value)
		{
			return this.FindItemIndexByValue(value, false);
		}

		/// <summary>
		/// Returns the index of the first <strong>RadComboBoxItem</strong> with
		/// <strong>Value</strong> that matches the given value.
		/// </summary>
		/// <param name="value">The value to search for.</param>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x0600A2D8 RID: 41688 RVA: 0x00243F70 File Offset: 0x00242170
		public int FindItemIndexByValue(string value, bool ignoreCase)
		{
			if (string.IsNullOrEmpty(value))
			{
				return -1;
			}
			RadComboBoxItem radComboBoxItem = this.FindItemByValue(value, ignoreCase);
			if (radComboBoxItem == null)
			{
				return -1;
			}
			return this.IndexOf(radComboBoxItem);
		}

		/// <summary>
		/// Returns  the first <strong>RadComboBoxItem</strong> 
		/// that matches the conditions defined by the specified predicate.
		/// The predicate should returns a boolean value.
		/// </summary>
		/// <example>
		/// The following example demonstrates how to use the <strong>FindItem</strong> method.
		/// <code lang="CS">	
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     RadComboBox1.FindItem(ItemWithEqualsTextAndValue);
		/// }
		/// private static bool ItemWithEqualsTextAndValue(RadComboBoxItem item)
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
		///     RadComboBox1.FindItem(ItemWithEqualsTextAndValue)
		/// End Sub
		/// Private Shared Function ItemWithEqualsTextAndValue(ByVal item As RadComboBoxItem) As Boolean
		///     If item.Text = item.Value Then
		///         Return True
		///     Else
		///         Return False
		///     End If
		/// End Function
		///     </code>
		/// </example>
		/// <param name="match">The Predicate &lt;&gt; that defines the conditions of the element to search for.</param>
		// Token: 0x0600A2D9 RID: 41689 RVA: 0x00243F9C File Offset: 0x0024219C
		public RadComboBoxItem FindItem(Predicate<RadComboBoxItem> match)
		{
			return base.FindChild<RadComboBoxItem>(match);
		}

		/// <summary>
		/// 	Determines whether the specified <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> object is in the current 
		/// 	<see cref="T:Telerik.Web.UI.RadComboBoxItemCollection">RadComboBoxItemCollection</see>.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> object to find.
		/// </param>
		/// <returns>
		/// 	<c>true</c> if the current collection contains the specified <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> object; 
		/// 	otherwise, false.
		/// </returns>
		// Token: 0x0600A2DA RID: 41690 RVA: 0x00243FA5 File Offset: 0x002421A5
		public virtual bool Contains(RadComboBoxItem item)
		{
			return base.Contains(item);
		}

		/// <summary>Appends the specified array of <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> objects to the end of the 
		/// current <see cref="T:Telerik.Web.UI.RadComboBoxItemCollection">RadComboBoxItemCollection</see>.
		/// </summary>
		/// <example>
		///     The following example demonstrates how to use the <strong>AddRange</strong> method
		///     to add multiple items in a single step. 
		///     <code lang="CS">
		/// 		RadComboBoxItem[] items = new RadComboBoxItem[] { new RadComboBoxItem("First"), new RadComboBoxItem("Second"), new RadComboBoxItem("Third") };
		/// 		RadComboBox1.Items.AddRange(items);
		///     </code>
		/// 	<code lang="VB">
		///         Dim items() As RadComboBoxItem = {New RadComboBoxItem("First"), New RadComboBoxItem("Second"), New RadComboBoxItem("Third")}
		///         RadComboBox1.Items.AddRange(items)
		///     </code>
		/// </example>
		/// <param name="items">
		///     The array of <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> o append to the end of the current 
		/// <see cref="T:Telerik.Web.UI.RadComboBoxItemCollection">RadComboBoxItemCollection</see>.
		/// </param>
		// Token: 0x0600A2DB RID: 41691 RVA: 0x00243FB0 File Offset: 0x002421B0
		public virtual void AddRange(IEnumerable<RadComboBoxItem> items)
		{
			IList<ControlItem> list = new List<ControlItem>();
			foreach (RadComboBoxItem radComboBoxItem in items)
			{
				if (radComboBoxItem.GetType() == typeof(RadComboBoxDefaultItem))
				{
					throw new Exception("A default item could not be added manually in the RadComboBoxItemCollection");
				}
				list.Add(radComboBoxItem);
			}
			base.AddRange(list);
		}

		/// <summary>
		/// Determines the index of the specified <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> object in the collection.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> to locate.
		/// </param>
		/// <returns>
		/// 	The zero-based index of item within the current <see cref="T:Telerik.Web.UI.RadComboBoxItemCollection">RadComboBoxItemCollection</see>, 
		/// 	if found; otherwise, -1.
		/// </returns>
		// Token: 0x0600A2DC RID: 41692 RVA: 0x00244028 File Offset: 0x00242228
		public virtual int IndexOf(RadComboBoxItem item)
		{
			return base.IndexOf(item);
		}

		/// <summary>
		/// Inserts the specified <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> object in the current 
		/// <see cref="T:Telerik.Web.UI.RadComboBoxItemCollection">RadComboBoxItemCollection</see> at the specified index location.
		/// </summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see>.</param>
		/// <param name="item">The <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> to insert.</param>
		// Token: 0x0600A2DD RID: 41693 RVA: 0x00244031 File Offset: 0x00242231
		public virtual void Insert(int index, RadComboBoxItem item)
		{
			if (item.GetType() == typeof(RadComboBoxDefaultItem))
			{
				throw new Exception("A default item could not be added manually in the RadComboBoxItemCollection");
			}
			base.Insert(index, item);
		}

		/// <summary>
		/// Inserts an item to the collection at the specified index.
		/// </summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see>.</param>
		/// <param name="text">The text of the new item.</param>
		// Token: 0x0600A2DE RID: 41694 RVA: 0x00244060 File Offset: 0x00242260
		public virtual void Insert(int index, string text)
		{
			RadComboBoxItem radComboBoxItem = new RadComboBoxItem(text);
			base.Insert(index, radComboBoxItem);
		}

		// Token: 0x0600A2DF RID: 41695 RVA: 0x0024407C File Offset: 0x0024227C
		internal void InsertItem(int index, RadComboBoxItem item)
		{
			base.Insert(index, item);
		}

		/// <summary>
		/// 	Removes the specified <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> object from the current
		/// 	<see cref="T:Telerik.Web.UI.RadComboBoxItemCollection">RadComboBoxItemCollection</see>.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> object to remove.
		/// </param>
		// Token: 0x0600A2E0 RID: 41696 RVA: 0x00244086 File Offset: 0x00242286
		public virtual void Remove(RadComboBoxItem item)
		{
			base.Remove(item);
			item.Owner = null;
		}

		/// <summary>
		/// 	Removes the specified <see cref="T:Telerik.Web.UI.RadComboBoxItem">RadComboBoxItem</see> object from the current
		/// 	<see cref="T:Telerik.Web.UI.RadComboBoxItemCollection">RadComboBoxItemCollection</see>.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index of the index to remove.
		/// </param>
		// Token: 0x0600A2E1 RID: 41697 RVA: 0x00244096 File Offset: 0x00242296
		public virtual void Remove(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x0600A2E2 RID: 41698 RVA: 0x002440A8 File Offset: 0x002422A8
		protected override void SetOwner(ControlItem item)
		{
			RadComboBoxItem radComboBoxItem = (RadComboBoxItem)item;
			RadComboBox owner = radComboBoxItem.Owner;
			if (owner != null && owner.Items.Contains(item) && owner != base.Parent)
			{
				owner.Items.Remove(item);
			}
			radComboBoxItem.Owner = (RadComboBox)base.Parent;
		}

		/// <summary>
		/// 	Sort the items from <see>RadComboBoxItemCollection</see>.
		/// </summary>
		// Token: 0x0600A2E3 RID: 41699 RVA: 0x002440FC File Offset: 0x002422FC
		public void Sort()
		{
			List<ControlItem> list = new List<ControlItem>();
			foreach (object obj in this)
			{
				ControlItem controlItem = (ControlItem)obj;
				list.Add(controlItem);
			}
			ArrayList.Adapter(list).Sort();
			base.Clear();
			this.AddRange(list);
		}

		/// <summary>
		/// 	Sort the items from <see>RadComboBoxItemCollection</see>.
		/// </summary>
		/// <param name="comparer">
		/// An object from IComparer interface.
		/// </param>
		// Token: 0x0600A2E4 RID: 41700 RVA: 0x00244170 File Offset: 0x00242370
		public void Sort(IComparer comparer)
		{
			List<ControlItem> list = new List<ControlItem>();
			foreach (object obj in this)
			{
				ControlItem controlItem = (ControlItem)obj;
				list.Add(controlItem);
			}
			ArrayList.Adapter(list).Sort(comparer);
			base.Clear();
			this.AddRange(list);
		}

		// Token: 0x0600A2E5 RID: 41701 RVA: 0x002441E4 File Offset: 0x002423E4
		bool ICollection<RadComboBoxItem>.Contains(RadComboBoxItem item)
		{
			return this.Contains(item);
		}

		// Token: 0x0600A2E6 RID: 41702 RVA: 0x002441ED File Offset: 0x002423ED
		void ICollection<RadComboBoxItem>.CopyTo(RadComboBoxItem[] array, int arrayIndex)
		{
			this.CopyTo(array, arrayIndex);
		}

		// Token: 0x0600A2E7 RID: 41703 RVA: 0x002441F7 File Offset: 0x002423F7
		bool ICollection<RadComboBoxItem>.Remove(RadComboBoxItem item)
		{
			this.Remove(item);
			return true;
		}

		// Token: 0x1700337B RID: 13179
		// (get) Token: 0x0600A2E8 RID: 41704 RVA: 0x00244201 File Offset: 0x00242401
		bool ICollection<RadComboBoxItem>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600A2E9 RID: 41705 RVA: 0x00244204 File Offset: 0x00242404
		int IList<RadComboBoxItem>.IndexOf(RadComboBoxItem item)
		{
			return this.IndexOf(item);
		}

		// Token: 0x0600A2EA RID: 41706 RVA: 0x0024420D File Offset: 0x0024240D
		void IList<RadComboBoxItem>.Insert(int index, RadComboBoxItem item)
		{
			this.Insert(index, item);
		}

		// Token: 0x0600A2EB RID: 41707 RVA: 0x00244217 File Offset: 0x00242417
		void IList<RadComboBoxItem>.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x0600A2EC RID: 41708 RVA: 0x00244360 File Offset: 0x00242560
		IEnumerator<RadComboBoxItem> IEnumerable<RadComboBoxItem>.GetEnumerator()
		{
			foreach (object obj in this)
			{
				RadComboBoxItem item = (RadComboBoxItem)obj;
				yield return item;
			}
			yield break;
		}

		// Token: 0x0600A2ED RID: 41709 RVA: 0x0024437C File Offset: 0x0024257C
		void ICollection<RadComboBoxItem>.Clear()
		{
			base.Clear();
		}

		// Token: 0x0600A2EE RID: 41710 RVA: 0x00244384 File Offset: 0x00242584
		int ICollection<RadComboBoxItem>.get_Count()
		{
			return base.Count;
		}
	}
}
