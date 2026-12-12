using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Enumeration of all possible states of an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.
	/// </summary>
	// Token: 0x0200023D RID: 573
	public enum ODataCollectionReaderState
	{
		/// <summary>The reader is at the start; nothing has been read yet.</summary>
		/// <remarks>In this state, the Item property of the <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> returns null.</remarks>
		// Token: 0x0400069D RID: 1693
		Start,
		/// <summary>
		/// The reader has started reading and is reading the start element of the collection wrapper (if any).
		/// No items have been read.
		/// </summary>
		/// <remarks>
		/// In this state, the Item property of the <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> returns 
		/// an instance of <see cref="T:Microsoft.Data.OData.ODataCollectionStart" />.
		/// </remarks>
		// Token: 0x0400069E RID: 1694
		CollectionStart,
		/// <summary>
		/// The reader read an item from the collection.
		/// </summary>
		/// <remarks>In this state, the Item property of the <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> returns the read item (a primitive value, an ODataComplexValue or null).</remarks>
		// Token: 0x0400069F RID: 1695
		Value,
		/// <summary>
		/// The reader has finished reading and is reading the end element of the collection wrapper (if any).
		/// All items have been read.
		/// </summary>
		/// <remarks>
		/// In this state, the Item property of the <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> returns the same
		/// instance of <see cref="T:Microsoft.Data.OData.ODataCollectionStart" /> as in state CollectionStart.
		/// </remarks>
		// Token: 0x040006A0 RID: 1696
		CollectionEnd,
		/// <summary>The reader has thrown an exception; nothing can be read from the reader anymore.</summary>
		/// <remarks>
		/// In this state, the Item property of the <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> returns null.
		/// </remarks>
		// Token: 0x040006A1 RID: 1697
		Exception,
		/// <summary>The reader has completed; nothing can be read anymore.</summary>
		/// <remarks>
		/// In this state, the Item property of the <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> returns null.
		/// </remarks>
		// Token: 0x040006A2 RID: 1698
		Completed
	}
}
