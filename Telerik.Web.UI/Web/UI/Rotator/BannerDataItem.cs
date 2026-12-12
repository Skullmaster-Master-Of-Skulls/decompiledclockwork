using System;

namespace Telerik.Web.UI.Rotator
{
	/// <summary>
	/// Helper class that provides the the DataItem object when using the RadRotator in AdRotator mode (for displaying banners/ads).
	/// </summary>
	// Token: 0x02000E60 RID: 3680
	[Serializable]
	public class BannerDataItem
	{
		/// <summary>
		/// Gets or sets the location of the image.
		/// </summary>
		// Token: 0x17002C26 RID: 11302
		// (get) Token: 0x06008BAB RID: 35755 RVA: 0x001FC061 File Offset: 0x001FA261
		// (set) Token: 0x06008BAC RID: 35756 RVA: 0x001FC069 File Offset: 0x001FA269
		public string ImageUrl { get; set; }

		/// <summary>
		/// Gets or sets the alternate text of the image.
		/// </summary>
		// Token: 0x17002C27 RID: 11303
		// (get) Token: 0x06008BAD RID: 35757 RVA: 0x001FC072 File Offset: 0x001FA272
		// (set) Token: 0x06008BAE RID: 35758 RVA: 0x001FC07A File Offset: 0x001FA27A
		public string AlternateText { get; set; }

		/// <summary>
		/// Gets or sets the URL to which the user will be navigated when the item is clicked.
		/// </summary>
		// Token: 0x17002C28 RID: 11304
		// (get) Token: 0x06008BAF RID: 35759 RVA: 0x001FC083 File Offset: 0x001FA283
		// (set) Token: 0x06008BB0 RID: 35760 RVA: 0x001FC08B File Offset: 0x001FA28B
		public string NavigateUrl { get; set; }
	}
}
