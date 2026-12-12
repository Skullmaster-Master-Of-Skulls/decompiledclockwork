using System;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for OData writers.
	/// </summary>
	// Token: 0x020001A4 RID: 420
	public abstract class ODataWriter
	{
		/// <summary>Starts the writing of a feed.</summary>
		/// <param name="feed">The feed or collection to write.</param>
		// Token: 0x06000CC4 RID: 3268
		public abstract void WriteStart(ODataFeed feed);

		/// <summary> Asynchronously start writing a feed. </summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		/// <param name="feed">The feed or collection to write.</param>
		// Token: 0x06000CC5 RID: 3269
		public abstract Task WriteStartAsync(ODataFeed feed);

		/// <summary>Starts the writing of an entry.</summary>
		/// <param name="entry">The entry or item to write.</param>
		// Token: 0x06000CC6 RID: 3270
		public abstract void WriteStart(ODataEntry entry);

		/// <summary> Asynchronously start writing an entry. </summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		/// <param name="entry">The entry or item to write.</param>
		// Token: 0x06000CC7 RID: 3271
		public abstract Task WriteStartAsync(ODataEntry entry);

		/// <summary>Starts the writing of a navigation link.</summary>
		/// <param name="navigationLink">The navigation link to write.</param>
		// Token: 0x06000CC8 RID: 3272
		public abstract void WriteStart(ODataNavigationLink navigationLink);

		/// <summary> Asynchronously start writing a navigation link. </summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		/// <param name="navigationLink">The navigation link to writer.</param>
		// Token: 0x06000CC9 RID: 3273
		public abstract Task WriteStartAsync(ODataNavigationLink navigationLink);

		/// <summary>Finishes the writing of a feed, an entry, or a navigation link.</summary>
		// Token: 0x06000CCA RID: 3274
		public abstract void WriteEnd();

		/// <summary> Asynchronously finish writing a feed, entry, or navigation link. </summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06000CCB RID: 3275
		public abstract Task WriteEndAsync();

		/// <summary> Writes an entity reference link, which is used to represent binding to an existing resource in a request payload. </summary>
		/// <param name="entityReferenceLink">The entity reference link to write.</param>
		/// <remarks>
		/// This method can only be called for writing request messages. The entity reference link must be surrounded
		/// by a navigation link written through WriteStart/WriteEnd.
		/// The <see cref="P:Microsoft.Data.OData.ODataNavigationLink.Url" /> will be ignored in that case and the Uri from the <see cref="P:Microsoft.Data.OData.ODataEntityReferenceLink.Url" /> will be used
		/// as the binding URL to be written.
		/// </remarks>
		// Token: 0x06000CCC RID: 3276
		public abstract void WriteEntityReferenceLink(ODataEntityReferenceLink entityReferenceLink);

		/// <summary> Asynchronously writes an entity reference link, which is used to represent binding to an existing resource in a request payload. </summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		/// <param name="entityReferenceLink">The entity reference link to write.</param>
		/// <remarks>
		/// This method can only be called for writing request messages. The entity reference link must be surrounded
		/// by a navigation link written through WriteStart/WriteEnd.
		/// The <see cref="P:Microsoft.Data.OData.ODataNavigationLink.Url" /> will be ignored in that case and the Uri from the <see cref="P:Microsoft.Data.OData.ODataEntityReferenceLink.Url" /> will be used
		/// as the binding URL to be written.
		/// </remarks>
		// Token: 0x06000CCD RID: 3277
		public abstract Task WriteEntityReferenceLinkAsync(ODataEntityReferenceLink entityReferenceLink);

		/// <summary>Flushes the write buffer to the underlying stream.</summary>
		// Token: 0x06000CCE RID: 3278
		public abstract void Flush();

		/// <summary>Flushes the write buffer to the underlying stream asynchronously.</summary>
		/// <returns>A task instance that represents the asynchronous operation.</returns>
		// Token: 0x06000CCF RID: 3279
		public abstract Task FlushAsync();
	}
}
