using System;
using System.Collections;

namespace Telerik.Web.UI
{
	/// <summary>
	///     A collection of <see cref="T:Telerik.Web.UI.ColorPickerItem">ColorPickerItem</see> objects in a
	///     <see cref="T:Telerik.Web.UI.RadColorPicker">RadColorPicker</see> control.
	/// </summary>
	/// <remarks>
	/// 	<para>The <strong>ColorPickerItemCollection</strong> class represents a collection of
	///     <strong>ColorPickerItem</strong> objects. The <strong>ColorPickerItem</strong> objects in turn represent 
	///     Colors items within a <strong>RadColorPicker</strong> control.</para>
	/// 	<list type="bullet">
	/// 		<item>
	///             Use the <see cref="T:Telerik.Web.UI.ColorPickerItemCollection">indexer</see> to programmatically retrieve a
	///             single ColorPickerItem from the collection, using array notation.
	///         </item>
	/// 		<item>
	///             Use the <strong>Count</strong> property to determine the total
	///             number of Items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.StronglyTypedStateManagedCollection`1.Add(`0)">Add</see> method to add Items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.StronglyTypedStateManagedCollection`1.Remove(`0)">Remove</see> method to remove Items from the
	///             collection.
	///         </item>
	/// 	</list>
	/// </remarks>
	/// <moduleiscollection />
	// Token: 0x02001809 RID: 6153
	public class ColorPickerItemCollection : StronglyTypedStateManagedCollection<ColorPickerItem>
	{
		/// <exclude /> 
		/// <excludetoc />
		// Token: 0x0600EFCC RID: 61388 RVA: 0x00369D95 File Offset: 0x00367F95
		protected override void SetDirtyObject(object o)
		{
			((StateManager)o).SetDirty();
		}

		/// <summary>
		/// Adds colors to the palette of RadColorPicker.
		/// </summary>
		/// <param name="items">A collection of ColorPickerItem objects.</param>
		// Token: 0x0600EFCD RID: 61389 RVA: 0x00369DA2 File Offset: 0x00367FA2
		public virtual void AddRange(ColorPickerItemCollection items)
		{
			this.AddRange((ColorPickerItem[])new ArrayList(items).ToArray(typeof(ColorPickerItem)));
		}
	}
}
