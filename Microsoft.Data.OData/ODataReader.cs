using System;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for OData readers.
	/// </summary>
	// Token: 0x02000159 RID: 345
	public abstract class ODataReader
	{
		/// <summary>Gets the current state of the reader. </summary>
		/// <returns>The current state of the reader.</returns>
		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600094B RID: 2379
		public abstract ODataReaderState State { get; }

		/// <summary>Gets the most recent <see cref="T:Microsoft.Data.OData.ODataItem" /> that has been read. </summary>
		/// <returns>The most recent <see cref="T:Microsoft.Data.OData.ODataItem" /> that has been read.</returns>
		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600094C RID: 2380
		public abstract ODataItem Item { get; }

		/// <summary> Reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload. </summary>
		/// <returns>true if more items were read; otherwise false.</returns>
		// Token: 0x0600094D RID: 2381
		public abstract bool Read();

		/// <summary> Asynchronously reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload. </summary>
		/// <returns>A task that when completed indicates whether more items were read.</returns>
		// Token: 0x0600094E RID: 2382
		public abstract Task<bool> ReadAsync();
	}
}
