using System;
using System.Collections.Generic;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	///     A collection of <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> objects in a
	///     <see cref="T:Telerik.Web.UI.RadSlider">RadSlider</see> control.
	/// </summary>
	/// <remarks>
	/// 	The <strong>RadSliderItemCollection</strong> class represents a collection of
	///     <strong>RadSliderItem</strong> objects.
	/// 	<list type="bullet">
	/// 		<item>
	///             Use the <see cref="P:Telerik.Web.UI.RadSliderItemCollection.Item(System.Int32)">indexer</see> to programmatically retrieve a
	///             single RadSliderItem from the collection, using array notation.
	///         </item>
	/// 		<item>
	///             Use the <strong>Count</strong> property to determine the total
	///             number of slider items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadSliderItemCollection.Add(Telerik.Web.UI.RadSliderItem)">Add</see> method to add items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadSliderItemCollection.Remove(Telerik.Web.UI.RadSliderItem)">Remove</see> method to remove items from the
	///             collection.
	///         </item>
	/// 	</list>
	/// </remarks>
	/// <moduleiscollection />
	// Token: 0x02001AC6 RID: 6854
	public class RadSliderItemCollection : ControlItemCollection
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadSliderItemCollection">RadSliderItemCollection</see> class.
		/// </summary>
		/// <param name="parent">The owner of the collection.</param>
		// Token: 0x0601096F RID: 67951 RVA: 0x003B356C File Offset: 0x003B176C
		public RadSliderItemCollection(Control parent)
			: base(parent)
		{
		}

		// Token: 0x06010970 RID: 67952 RVA: 0x003B357C File Offset: 0x003B177C
		internal RadSliderItemCollection(Control parent, bool synchronizeItemsWithControls)
			: base(parent)
		{
			this.synchronizeItemsWithControls = synchronizeItemsWithControls;
		}

		// Token: 0x06010971 RID: 67953 RVA: 0x003B3593 File Offset: 0x003B1793
		protected override void AddItemToParentControls(int index, ControlItem item)
		{
			if (index >= 0)
			{
				index += 2;
			}
			base.AddItemToParentControls(index, item);
		}

		// Token: 0x06010972 RID: 67954 RVA: 0x003B35A6 File Offset: 0x003B17A6
		protected override void OnInsertComplete(int index, object value)
		{
			if (this.synchronizeItemsWithControls)
			{
				base.OnInsertComplete(index, value);
			}
		}

		// Token: 0x06010973 RID: 67955 RVA: 0x003B35B8 File Offset: 0x003B17B8
		protected override void OnRemoveComplete(int index, object value)
		{
			if (this.synchronizeItemsWithControls)
			{
				base.OnRemoveComplete(index, value);
			}
		}

		// Token: 0x06010974 RID: 67956 RVA: 0x003B35CA File Offset: 0x003B17CA
		protected override void OnClear()
		{
			if (this.synchronizeItemsWithControls)
			{
				base.OnClear();
			}
		}

		/// <summary>
		/// 	Gets the <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> object at the specified index in 
		/// 	the current <see cref="T:Telerik.Web.UI.RadSliderItemCollection">RadSliderItemCollection</see>.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index of the <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> to retrieve.
		/// </param>
		/// <returns>
		/// 	The <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> at the specified index in the 
		/// 	current <see cref="T:Telerik.Web.UI.RadSliderItemCollection">RadSliderItemCollection</see>.
		/// </returns>
		// Token: 0x170050AC RID: 20652
		public RadSliderItem this[int index]
		{
			get
			{
				return (RadSliderItem)base[index];
			}
			set
			{
				base[index] = value;
			}
		}

		/// <summary>
		/// Appends the specified <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> object to the end of the current <see cref="T:Telerik.Web.UI.RadSliderItemCollection">RadSliderItemCollection</see>.
		/// </summary>
		/// <param name="item">
		/// The <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> to append to the end of the current <see cref="T:Telerik.Web.UI.RadSliderItemCollection">RadSliderItemCollection</see>.
		/// </param>
		// Token: 0x06010977 RID: 67959 RVA: 0x003B35F2 File Offset: 0x003B17F2
		public virtual void Add(RadSliderItem item)
		{
			base.Add(item);
		}

		/// <summary>
		/// Finds the first <strong>RadSliderItem</strong> with <strong>Text</strong> that
		/// matches the given text value.
		/// </summary>
		/// <returns>
		/// 	<font size="1">The first <strong>RadSliderItem</strong> that matches the
		/// specified text value.</font>
		/// </returns>
		/// <param name="text">The string to search for.</param>
		// Token: 0x06010978 RID: 67960 RVA: 0x003B35FB File Offset: 0x003B17FB
		public RadSliderItem FindItemByText(string text)
		{
			return base.FindChildByText<RadSliderItem>(text);
		}

		/// <summary>
		/// Finds the first <strong>RadSliderItem</strong> with <strong>Value</strong> that
		/// matches the given value.
		/// </summary>
		/// <returns>
		/// 	<font size="1">The first <strong>RadSliderItem</strong> that matches the
		/// specified value.</font>
		/// </returns>
		/// <param name="value">The value to search for.</param>
		// Token: 0x06010979 RID: 67961 RVA: 0x003B3604 File Offset: 0x003B1804
		public RadSliderItem FindItemByValue(string value)
		{
			return base.FindChildByValue<RadSliderItem>(value);
		}

		/// <summary>
		/// Searches the items in the collection for a <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> which contains the specified attribute and attribute value.
		/// </summary>
		/// <param name="attributeName">The name of the target attribute.</param>
		/// <param name="attributeValue">The value of the target attribute</param>
		/// <returns>The <c>RadSliderItem</c> that matches the specified arguments. Null (Nothing) is returned if no node is found.</returns>
		// Token: 0x0601097A RID: 67962 RVA: 0x003B360D File Offset: 0x003B180D
		public RadSliderItem FindItemByAttribute(string attributeName, string attributeValue)
		{
			return base.FindChildByAttribute<RadSliderItem>(attributeName, attributeValue);
		}

		/// <summary>
		/// 	Determines whether the specified <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> object is in the current 
		/// 	<see cref="T:Telerik.Web.UI.RadSliderItemCollection">RadSliderItemCollection</see>.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> object to find.
		/// </param>
		/// <returns>
		/// 	<c>true</c> if the current collection contains the specified <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> object; 
		/// 	otherwise, false.
		/// </returns>
		// Token: 0x0601097B RID: 67963 RVA: 0x003B3617 File Offset: 0x003B1817
		public virtual bool Contains(RadSliderItem item)
		{
			return base.Contains(item);
		}

		/// <summary>Appends the specified array of <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> objects to the end of the 
		/// current <see cref="T:Telerik.Web.UI.RadSliderItemCollection">RadSliderItemCollection</see>.
		/// </summary>
		/// <param name="items">
		///     The array of <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> to append to the end of the current 
		/// <see cref="T:Telerik.Web.UI.RadSliderItemCollection">RadSliderItemCollection</see>.
		/// </param>
		// Token: 0x0601097C RID: 67964 RVA: 0x003B3620 File Offset: 0x003B1820
		public virtual void AddRange(IEnumerable<RadSliderItem> items)
		{
			IList<ControlItem> list = new List<ControlItem>();
			foreach (RadSliderItem radSliderItem in items)
			{
				list.Add(radSliderItem);
			}
			base.AddRange(list);
		}

		/// <summary>
		/// Determines the index of the specified <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> object in the collection.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> to locate.
		/// </param>
		/// <returns>
		/// 	The zero-based index of item within the current <see cref="T:Telerik.Web.UI.RadSliderItemCollection">RadSliderItemCollection</see>, 
		/// 	if found; otherwise, -1.
		/// </returns>
		// Token: 0x0601097D RID: 67965 RVA: 0x003B3678 File Offset: 0x003B1878
		public virtual int IndexOf(RadSliderItem item)
		{
			return base.IndexOf(item);
		}

		/// <summary>
		/// Inserts the specified <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> object in the current 
		/// <see cref="T:Telerik.Web.UI.RadSliderItemCollection">RadSliderItemCollection</see> at the specified index location.
		/// </summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see>.</param>
		/// <param name="item">The <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> to insert.</param>
		// Token: 0x0601097E RID: 67966 RVA: 0x003B3681 File Offset: 0x003B1881
		public virtual void Insert(int index, RadSliderItem item)
		{
			base.Insert(index, item);
		}

		/// <summary>
		/// 	Removes the specified <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> object from the current
		/// 	<see cref="T:Telerik.Web.UI.RadSliderItemCollection">RadSliderItemCollection</see>.
		/// </summary>
		/// <param name="item">
		/// 	The <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> object to remove.
		/// </param>
		// Token: 0x0601097F RID: 67967 RVA: 0x003B368B File Offset: 0x003B188B
		public virtual void Remove(RadSliderItem item)
		{
			base.Remove(item);
			item.Owner = null;
		}

		/// <summary>
		/// 	Removes the specified <see cref="T:Telerik.Web.UI.RadSliderItem">RadSliderItem</see> object from the current
		/// 	<see cref="T:Telerik.Web.UI.RadSliderItemCollection">RadSliderItemCollection</see>.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index of the index to remove.
		/// </param>
		// Token: 0x06010980 RID: 67968 RVA: 0x003B369B File Offset: 0x003B189B
		public virtual void Remove(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x06010981 RID: 67969 RVA: 0x003B36AC File Offset: 0x003B18AC
		protected override void SetOwner(ControlItem item)
		{
			RadSliderItem radSliderItem = item as RadSliderItem;
			RadSlider owner = radSliderItem.Owner;
			if (owner != null && owner.Items.Contains(item) && owner != base.Parent)
			{
				owner.Items.Remove(item);
			}
			radSliderItem.Owner = (RadSlider)base.Parent;
		}

		// Token: 0x04004A24 RID: 18980
		private readonly bool synchronizeItemsWithControls = true;
	}
}
