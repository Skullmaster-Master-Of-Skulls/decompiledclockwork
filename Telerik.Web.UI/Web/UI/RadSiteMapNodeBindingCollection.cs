using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	Defines the relationship between a data item and the RadSiteMap node it is binding to in a 
	/// 	<see cref="T:Telerik.Web.UI.RadSiteMap">RadSiteMap</see>control. 
	/// </summary>
	// Token: 0x02001AB9 RID: 6841
	public class RadSiteMapNodeBindingCollection : NavigationItemBindingCollection
	{
		/// <summary>
		/// 	Gets the <see cref="T:Telerik.Web.UI.RadSiteMapNodeBinding" /> object at the specified index in 
		/// 	the current <see cref="T:Telerik.Web.UI.RadSiteMapNodeBindingCollection" />.
		/// </summary>
		/// <param name="index">
		/// 	The zero-based index of the <see cref="T:Telerik.Web.UI.RadSiteMapNodeBinding" /> to retrieve.
		/// </param>
		/// <returns>
		/// 	The <see cref="T:Telerik.Web.UI.RadSiteMapNodeBinding" /> at the specified index in the 
		/// 	current <see cref="T:Telerik.Web.UI.RadSiteMapNodeBindingCollection" />.
		/// </returns>
		// Token: 0x17005062 RID: 20578
		public RadSiteMapNodeBinding this[int index]
		{
			get
			{
				return (RadSiteMapNodeBinding)base[index];
			}
			set
			{
				base[index] = value;
			}
		}
	}
}
