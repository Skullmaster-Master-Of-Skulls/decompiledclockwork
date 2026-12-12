using System;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for OData collection readers.
	/// </summary>
	// Token: 0x0200014B RID: 331
	public abstract class ODataCollectionReader
	{
		/// <summary>Gets the current state of the reader.</summary>
		/// <returns>The current state of the reader.</returns>
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060008E5 RID: 2277
		public abstract ODataCollectionReaderState State { get; }

		/// <summary>Gets the most recent item that has been read.</summary>
		/// <returns>The most recent item that has been read.</returns>
		/// <remarks>
		/// This property returns an <see cref="T:Microsoft.Data.OData.ODataCollectionStart" /> when in state ODataCollectionReaderState.CollectionStart
		/// or ODataCollectionReaderState.CollectionEnd. It returns either a primitive value, an <see cref="T:Microsoft.Data.OData.ODataComplexValue" /> or 'null' when
		/// in state ODataCollectionReaderState.Value and 'null' in all other states.
		/// </remarks>
		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060008E6 RID: 2278
		public abstract object Item { get; }

		/// <summary>Reads the next item from the message payload. </summary>
		/// <returns>True if more items were read; otherwise false.</returns>
		// Token: 0x060008E7 RID: 2279
		public abstract bool Read();

		/// <summary>Asynchronously reads the next item from the message payload.</summary>
		/// <returns>A task that when completed indicates whether more items were read.</returns>
		// Token: 0x060008E8 RID: 2280
		public abstract Task<bool> ReadAsync();
	}
}
