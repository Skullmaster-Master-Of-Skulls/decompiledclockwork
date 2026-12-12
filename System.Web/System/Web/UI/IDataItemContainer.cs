using System;

namespace System.Web.UI
{
	/// <summary>Enables data-bound control containers to identify a data item object for simplified data-binding operations.</summary>
	// Token: 0x0200029E RID: 670
	public interface IDataItemContainer : INamingContainer
	{
		/// <summary>When implemented, gets an <see langword="object" /> that is used in simplified data-binding operations.</summary>
		/// <returns>An <see langword="object" /> that represents the value to use when data-binding operations are performed.</returns>
		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001F7A RID: 8058
		object DataItem { get; }

		/// <summary>When implemented, gets the index of the data item bound to a control.</summary>
		/// <returns>An <see langword="Integer" /> representing the index of the data item in the data source.</returns>
		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06001F7B RID: 8059
		int DataItemIndex { get; }

		/// <summary>When implemented, gets the position of the data item as displayed in a control.</summary>
		/// <returns>An <see langword="Integer" /> representing the position of the data item as displayed in a control.</returns>
		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06001F7C RID: 8060
		int DisplayIndex { get; }
	}
}
