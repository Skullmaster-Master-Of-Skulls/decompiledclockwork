using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Defines the properties and methods that must be implemented by any list control that repeats a list of items.</summary>
	// Token: 0x02000449 RID: 1097
	public interface IRepeatInfoUser
	{
		/// <summary>Gets a value indicating whether the list control contains a heading section.</summary>
		/// <returns>
		///     <see langword="true" /> if the list control contains a heading section; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x0600350A RID: 13578
		bool HasHeader { get; }

		/// <summary>Gets a value indicating whether the list control contains a footer section.</summary>
		/// <returns>
		///     <see langword="true" /> if the list control contains a footer section; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x0600350B RID: 13579
		bool HasFooter { get; }

		/// <summary>Gets a value indicating whether the list control contains a separator between items in the list.</summary>
		/// <returns>
		///     <see langword="true" /> if the list control contains a separator; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x0600350C RID: 13580
		bool HasSeparators { get; }

		/// <summary>Gets the number of items in the list control.</summary>
		/// <returns>The number of items in the list control.</returns>
		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x0600350D RID: 13581
		int RepeatedItemCount { get; }

		/// <summary>Retrieves the style of the specified item type at the specified index in the list control.</summary>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> enumeration values. </param>
		/// <param name="repeatIndex">An ordinal index that specifies the location of the item in the list control. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that represents the style of the specified item type at the specified index in the list control.</returns>
		// Token: 0x0600350E RID: 13582
		Style GetItemStyle(ListItemType itemType, int repeatIndex);

		/// <summary>Renders an item in the list with the specified information.</summary>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> enumeration values. </param>
		/// <param name="repeatIndex">An ordinal index that specifies the location of the item in the list control. </param>
		/// <param name="repeatInfo">A <see cref="T:System.Web.UI.WebControls.RepeatInfo" /> that represents the information used to render the item in the list. </param>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client. </param>
		// Token: 0x0600350F RID: 13583
		void RenderItem(ListItemType itemType, int repeatIndex, RepeatInfo repeatInfo, HtmlTextWriter writer);
	}
}
