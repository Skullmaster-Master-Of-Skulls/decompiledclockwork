using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	Represents a collection of <see cref="T:Telerik.Web.UI.RadMenuItemBinding" /> objects.
	/// </summary>
	// Token: 0x02001B40 RID: 6976
	public class RadMenuItemBindingCollection : NavigationItemBindingCollection
	{
		/// <summary>
		/// 	Gets the <see cref="T:Telerik.Web.UI.RadMenuItemBinding" /> object at the specified index from the collection.
		/// </summary>
		/// <returns>
		/// 	The <see cref="T:Telerik.Web.UI.RadMenuItemBinding" />at the specified index in the collection.
		/// </returns>
		/// <param name="index">
		/// 	The zero-based index of the <see cref="T:Telerik.Web.UI.RadMenuItemBinding" /> to retrieve.
		/// </param>
		// Token: 0x17005234 RID: 21044
		public RadMenuItemBinding this[int index]
		{
			get
			{
				return (RadMenuItemBinding)base[index];
			}
			set
			{
				base[index] = value;
			}
		}
	}
}
