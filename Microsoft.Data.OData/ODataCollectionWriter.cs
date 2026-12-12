using System;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for OData collection writers.
	/// </summary>
	// Token: 0x02000185 RID: 389
	public abstract class ODataCollectionWriter
	{
		/// <summary>Start writing a collection.</summary>
		/// <param name="collectionStart">The <see cref="T:Microsoft.Data.OData.ODataCollectionStart" /> representing the collection.</param>
		// Token: 0x06000AEF RID: 2799
		public abstract void WriteStart(ODataCollectionStart collectionStart);

		/// <summary>Asynchronously start writing a collection.</summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		/// <param name="collectionStart">The <see cref="T:Microsoft.Data.OData.ODataCollectionStart" /> representing the collection.</param>
		// Token: 0x06000AF0 RID: 2800
		public abstract Task WriteStartAsync(ODataCollectionStart collectionStart);

		/// <summary>Starts writing an entry.</summary>
		/// <param name="item">The collection item to write.</param>
		// Token: 0x06000AF1 RID: 2801
		public abstract void WriteItem(object item);

		/// <summary>Asynchronously start writing a collection item.</summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		/// <param name="item">The collection item to write.</param>
		// Token: 0x06000AF2 RID: 2802
		public abstract Task WriteItemAsync(object item);

		/// <summary>Finishes writing a collection.</summary>
		// Token: 0x06000AF3 RID: 2803
		public abstract void WriteEnd();

		/// <summary>Asynchronously finish writing a collection.</summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06000AF4 RID: 2804
		public abstract Task WriteEndAsync();

		/// <summary>Flushes the write buffer to the underlying stream.</summary>
		// Token: 0x06000AF5 RID: 2805
		public abstract void Flush();

		/// <summary>Flushes the write buffer to the underlying stream asynchronously.</summary>
		/// <returns>A task instance that represents the asynchronous operation.</returns>
		// Token: 0x06000AF6 RID: 2806
		public abstract Task FlushAsync();
	}
}
