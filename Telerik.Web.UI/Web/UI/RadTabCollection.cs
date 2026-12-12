using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	///     A collection of <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> objects in a
	///     <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control.
	/// </summary>
	/// <remarks>
	/// 	The <strong>RadTabCollection</strong> class represents a collection of
	///     <strong>RadTab</strong> objects.
	/// 	<list type="bullet">
	/// 		<item>
	///             Use the <see cref="P:Telerik.Web.UI.RadTabCollection.Item(System.Int32)">indexer</see> to programmatically retrieve a
	///             single RadTab from the collection, using array notation.
	///         </item>
	/// 		<item>
	///             Use the <strong>Count</strong> property to determine the total
	///             number of menu items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadTabCollection.Add(Telerik.Web.UI.RadTab)">Add</see> method to add tabs in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadTabCollection.Remove(Telerik.Web.UI.RadTab)">Remove</see> method to remove tabs from the
	///             collection.
	///         </item>
	/// 	</list>
	/// </remarks>
	/// <moduleiscollection />
	// Token: 0x02001ADC RID: 6876
	public class RadTabCollection : ControlItemCollection, IEnumerable<RadTab>, IEnumerable
	{
		// Token: 0x1700511F RID: 20767
		// (get) Token: 0x06010AAC RID: 68268 RVA: 0x003B6EE0 File Offset: 0x003B50E0
		internal IRadTabContainer Owner
		{
			get
			{
				return base.Parent as IRadTabContainer;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see> class.
		/// </summary>
		/// <param name="parent">The owner of the collection.</param>
		// Token: 0x06010AAD RID: 68269 RVA: 0x003B6EED File Offset: 0x003B50ED
		public RadTabCollection(Control parent)
			: base(parent)
		{
		}

		/// <summary>
		/// Appends the specified <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> object to the end of the current <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see>.
		/// </summary>
		/// <param name="tab">
		/// The <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> to append to the end of the current <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see>.
		/// </param>
		/// <example>
		/// 	The following example demonstrates how to programmatically add tabs in a
		///     <strong>RadTabStrip</strong> control.
		/// 	<code lang="CS">
		/// 		RadTab newsTab = new RadTab("News");
		/// 		RadTabStrip1.Tabs.Add(newsTab);
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim newsTab As RadTab = New RadTab("News")
		/// 		RadTabStrip1.Tabs.Add(newsTab)
		///     </code>
		/// </example>
		// Token: 0x06010AAE RID: 68270 RVA: 0x003B6EF6 File Offset: 0x003B50F6
		public void Add(RadTab tab)
		{
			base.Add(tab);
		}

		/// <summary>Appends the specified array of <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> objects to the end of the 
		/// current <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see>.
		/// </summary>
		/// <example>
		///     The following example demonstrates how to use the <strong>AddRange</strong> method
		///     to add multiple tabs in a single step. 
		///     <code lang="CS">
		/// 		RadTab[] tabs = new RadTab[] { new RadTab("First"), new RadTab("Second"), new RadTab("Third") };
		/// 		RadTabStrip1.Tabs.AddRange(tabs);
		///     </code>
		/// 	<code lang="VB">
		///         Dim tabs() As RadTab = {New RadTab("First"), New RadTab("Second"), New RadTab("Third")}
		///         RadTabStrip1.Tabs.AddRange(tabs)
		///     </code>
		/// </example>
		/// <param name="tabs">
		///     The array of <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> o append to the end of the current 
		/// <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see>.
		/// </param>
		// Token: 0x06010AAF RID: 68271 RVA: 0x003B6F00 File Offset: 0x003B5100
		public void AddRange(RadTab[] tabs)
		{
			foreach (RadTab radTab in tabs)
			{
				this.Add(radTab);
			}
		}

		/// <summary>
		/// Inserts the specified <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> object in the current 
		/// <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see> at the specified index location.
		/// </summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:Telerik.Web.UI.RadTab">RadTab</see>.</param>
		/// <param name="tab">The <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> to insert.</param>
		// Token: 0x06010AB0 RID: 68272 RVA: 0x003B6F28 File Offset: 0x003B5128
		public void Insert(int index, RadTab tab)
		{
			base.Insert(index, tab);
		}

		/// <summary>
		/// Determines the index of the specified <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> object in the collection.
		/// </summary>
		/// <param name="tab">
		/// 	The <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> to locate.
		/// </param>
		/// <returns>
		/// 	The zero-based index of tab within the current <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see>, 
		/// 	if found; otherwise, -1.
		/// </returns>
		// Token: 0x06010AB1 RID: 68273 RVA: 0x003B6F32 File Offset: 0x003B5132
		public int IndexOf(RadTab tab)
		{
			return base.IndexOf(tab);
		}

		/// <summary>
		/// 	Determines whether the specified <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> object is in the current 
		/// 	<see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see>.
		/// </summary>
		/// <param name="tab">
		/// 	The <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> object to find.
		/// </param>
		/// <returns>
		/// 	<c>true</c> if the current collection contains the specified <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> object; 
		/// 	otherwise, false.
		/// </returns>
		// Token: 0x06010AB2 RID: 68274 RVA: 0x003B6F3B File Offset: 0x003B513B
		public bool Contains(RadTab tab)
		{
			return base.Contains(tab);
		}

		/// <summary>
		/// 	Removes the specified <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> object from the current
		/// 	<see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see>.
		/// </summary>
		/// <param name="tab">
		/// 	The <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> object to remove.
		/// </param>
		// Token: 0x06010AB3 RID: 68275 RVA: 0x003B6F44 File Offset: 0x003B5144
		public void Remove(RadTab tab)
		{
			base.Remove(tab);
			tab.Owner = null;
		}

		/// <summary>
		/// Removes the <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> object at the specified index 
		/// from the current <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see>.
		/// </summary>
		/// <param name="index">The zero-based index of the tab to remove.</param>
		// Token: 0x06010AB4 RID: 68276 RVA: 0x003B6F54 File Offset: 0x003B5154
		public new void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		/// <summary>
		///     Searches the <strong>RadTabStrip</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see> property is equal
		///     to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see> property is equal to the specifed 
		/// 	value. If a tab is not found, null (Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="value">
		/// 	The value to search for.
		/// </param>
		// Token: 0x06010AB5 RID: 68277 RVA: 0x003B6F63 File Offset: 0x003B5163
		public RadTab FindTabByValue(string value)
		{
			return base.FindChildByValue<RadTab>(value);
		}

		/// <summary>
		///     Searches the <strong>RadTabStrip</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see> property is equal
		///     to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see> property is equal to the specifed 
		/// 	value. If a tab is not found, null (Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="value">
		/// 	The value to search for.
		/// </param>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x06010AB6 RID: 68278 RVA: 0x003B6F6C File Offset: 0x003B516C
		public RadTab FindTabByValue(string value, bool ignoreCase)
		{
			return base.FindChildByValue<RadTab>(value, ignoreCase);
		}

		/// <summary>
		///     Searches the <strong>RadTabStrip</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> property is equal to
		///     the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> property is equal
		///     to the specified value. If a tab is not found, null (Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="text">The value to search for.</param>
		// Token: 0x06010AB7 RID: 68279 RVA: 0x003B6F76 File Offset: 0x003B5176
		public RadTab FindTabByText(string text)
		{
			return base.FindChildByText<RadTab>(text);
		}

		/// <summary>
		///     Searches the <strong>RadTabStrip</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> property is equal to
		///     the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> property is equal
		///     to the specified value. If a tab is not found, null (Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="text">The value to search for.</param>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x06010AB8 RID: 68280 RVA: 0x003B6F7F File Offset: 0x003B517F
		public RadTab FindTabByText(string text, bool ignoreCase)
		{
			return base.FindChildByText<RadTab>(text, ignoreCase);
		}

		/// <summary>
		/// Returns  the first <strong>RadTab</strong> 
		/// that matches the conditions defined by the specified predicate.
		/// The predicate should returns a boolean value.
		/// </summary>
		/// <example>
		/// The following example demonstrates how to use the <strong>FindTab</strong> method.
		/// <code lang="CS">	
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     RadTabStrip1.FindTab(ItemWithEqualsTextAndValue);
		/// }
		/// private static bool ItemWithEqualsTextAndValue(RadTab tab)
		/// {
		///     if (tab.Text == tab.Value)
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
		///     RadTabStrip1.FindTab(ItemWithEqualsTextAndValue)
		/// End Sub
		/// Private Shared Function ItemWithEqualsTextAndValue(ByVal tab As RadTab) As Boolean
		///     If tab.Text = tab.Value Then
		///         Return True
		///     Else
		///         Return False
		///     End If
		/// End Function
		/// </code>
		/// </example>
		/// <param name="match">The Predicate &lt;&gt; that defines the conditions of the element to search for.</param>
		// Token: 0x06010AB9 RID: 68281 RVA: 0x003B6F89 File Offset: 0x003B5189
		public RadTab FindTab(Predicate<RadTab> match)
		{
			return base.FindChild<RadTab>(match);
		}

		/// <summary>
		/// 	Gets the <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> object at the specified index in 
		/// 	the current <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see>.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index of the <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> to retrieve.
		/// </param>
		/// <returns>
		/// 	The <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> at the specified index in the 
		/// 	current <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see>.
		/// </returns>
		// Token: 0x17005120 RID: 20768
		public RadTab this[int index]
		{
			get
			{
				return (RadTab)base[index];
			}
			set
			{
				base[index] = value;
			}
		}

		// Token: 0x06010ABC RID: 68284 RVA: 0x003B70EC File Offset: 0x003B52EC
		IEnumerator<RadTab> IEnumerable<RadTab>.GetEnumerator()
		{
			foreach (object obj in this)
			{
				RadTab tab = (RadTab)obj;
				yield return tab;
			}
			yield break;
		}

		// Token: 0x06010ABD RID: 68285 RVA: 0x003B7108 File Offset: 0x003B5308
		protected override void OnInsert(int index, object value)
		{
			this._cachedSelectedTab = this.Owner.SelectedTab;
			base.OnInsert(index, value);
		}

		// Token: 0x06010ABE RID: 68286 RVA: 0x003B7123 File Offset: 0x003B5323
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			if (this._cachedSelectedTab != null)
			{
				this._cachedSelectedTab.Selected = true;
			}
		}

		// Token: 0x06010ABF RID: 68287 RVA: 0x003B7144 File Offset: 0x003B5344
		protected override void SetOwner(ControlItem item)
		{
			RadTab radTab = (RadTab)item;
			if (radTab.Owner != null && radTab.Owner.Tabs.Contains(radTab) && radTab.Owner != base.Parent)
			{
				radTab.Owner.Tabs.Remove(radTab);
			}
			radTab.Owner = (IRadTabContainer)base.Parent;
			radTab.ApplySelection();
		}

		// Token: 0x04004A61 RID: 19041
		private RadTab _cachedSelectedTab;
	}
}
