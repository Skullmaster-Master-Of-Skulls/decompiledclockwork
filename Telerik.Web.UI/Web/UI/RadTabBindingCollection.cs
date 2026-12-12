using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	Represents a collection of <see cref="T:Telerik.Web.UI.RadTabBinding" /> objects.
	/// </summary>
	// Token: 0x02001ADA RID: 6874
	public class RadTabBindingCollection : NavigationItemBindingCollection
	{
		/// <summary>
		/// 	Gets the <see cref="T:Telerik.Web.UI.RadTabBinding" /> object at the specified index from the collection.
		/// </summary>
		/// <returns>
		/// 	The <see cref="T:Telerik.Web.UI.RadTabBinding" />at the specified index in the collection.
		/// </returns>
		/// <param name="index">
		/// 	The zero-based index of the <see cref="T:Telerik.Web.UI.RadTabBinding" /> to retrieve.
		/// </param>
		// Token: 0x170050F9 RID: 20729
		public RadTabBinding this[int index]
		{
			get
			{
				return (RadTabBinding)base[index];
			}
			set
			{
				base[index] = value;
			}
		}
	}
}
