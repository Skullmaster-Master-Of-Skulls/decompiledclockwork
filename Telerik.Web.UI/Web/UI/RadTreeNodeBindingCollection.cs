using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	Defines the relationship between a data item and the menu item it is binding to in a 
	/// 	<see cref="T:Telerik.Web.UI.RadMenu" />control. 
	/// </summary>
	// Token: 0x02001B69 RID: 7017
	public class RadTreeNodeBindingCollection : NavigationItemBindingCollection
	{
		/// <summary>
		/// 	Gets the <see cref="T:Telerik.Web.UI.RadTreeNodeBinding" /> object at the specified index in 
		/// 	the current <see cref="T:Telerik.Web.UI.RadTreeNodeBindingCollection" />.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index of the <see cref="T:Telerik.Web.UI.RadTreeNodeBinding" /> to retrieve.
		/// </param>
		/// <returns>
		/// 	The <see cref="T:Telerik.Web.UI.RadTreeNodeBinding" /> at the specified index in the 
		/// 	current <see cref="T:Telerik.Web.UI.RadTreeNodeBindingCollection" />.
		/// </returns>
		// Token: 0x17005306 RID: 21254
		public RadTreeNodeBinding this[int index]
		{
			get
			{
				return (RadTreeNodeBinding)base[index];
			}
			set
			{
				base[index] = value;
			}
		}
	}
}
