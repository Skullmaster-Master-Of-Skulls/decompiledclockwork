using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Enumeration of all possible states of an <see cref="T:Microsoft.Data.OData.ODataReader" />.
	/// </summary>
	// Token: 0x0200024B RID: 587
	public enum ODataReaderState
	{
		/// <summary>The reader is at the start; nothing has been read yet.</summary>
		/// <remarks>In this state the Item property of the <see cref="T:Microsoft.Data.OData.ODataReader" /> returns null.</remarks>
		// Token: 0x040006B8 RID: 1720
		Start,
		/// <summary>The start of a feed has been read.</summary>
		/// <remarks>
		/// In this state the Item property of the <see cref="T:Microsoft.Data.OData.ODataReader" /> returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataFeed" /> but no properties may be filled in until the FeedEnd state is reached.
		/// </remarks>
		// Token: 0x040006B9 RID: 1721
		FeedStart,
		/// <summary>The end of a feed has been read.</summary>
		/// <remarks>
		/// In this state the Item property of the <see cref="T:Microsoft.Data.OData.ODataReader" /> returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataFeed" /> with all properties filled in.
		/// </remarks>
		// Token: 0x040006BA RID: 1722
		FeedEnd,
		/// <summary>The start of an entry has been read.</summary>
		/// <remarks>
		/// In this state the Item property of the <see cref="T:Microsoft.Data.OData.ODataReader" /> returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataEntry" /> but no properties may be filled in until the EntryEnd state is reached.
		/// </remarks>
		// Token: 0x040006BB RID: 1723
		EntryStart,
		/// <summary>The end of an entry has been read.</summary>
		/// <remarks>
		/// In this state the Item property of the <see cref="T:Microsoft.Data.OData.ODataReader" /> returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataEntry" /> with all properties filled in.
		/// </remarks>
		// Token: 0x040006BC RID: 1724
		EntryEnd,
		/// <summary>The start of a navigation link has been read.</summary>
		/// <remarks>
		/// In this state the Item property of the <see cref="T:Microsoft.Data.OData.ODataReader" /> returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataNavigationLink" /> but no properties may be filled in until the LinkEnd state is reached.
		/// </remarks>
		// Token: 0x040006BD RID: 1725
		NavigationLinkStart,
		/// <summary>The end of a navigation link has been read.</summary>
		/// <remarks>
		/// In this state the Item property of the <see cref="T:Microsoft.Data.OData.ODataReader" /> returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataNavigationLink" /> with all properties filled in.
		/// </remarks>
		// Token: 0x040006BE RID: 1726
		NavigationLinkEnd,
		/// <summary>An entity reference link was read.</summary>
		/// <remarks>
		/// In this state the Item property of the <see cref="T:Microsoft.Data.OData.ODataReader" /> returns
		/// an <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> which is fully populated.
		/// Note that there's no End state for this item.
		/// </remarks>
		// Token: 0x040006BF RID: 1727
		EntityReferenceLink,
		/// <summary>The reader has thrown an exception; nothing can be read from the reader anymore.</summary>
		/// <remarks>
		/// In this state the Item property of the <see cref="T:Microsoft.Data.OData.ODataReader" /> returns null.
		/// </remarks>
		// Token: 0x040006C0 RID: 1728
		Exception,
		/// <summary>The reader has completed; nothing can be read anymore.</summary>
		/// <remarks>
		/// In this state the Item property of the <see cref="T:Microsoft.Data.OData.ODataReader" /> returns null.
		/// </remarks>
		// Token: 0x040006C1 RID: 1729
		Completed
	}
}
