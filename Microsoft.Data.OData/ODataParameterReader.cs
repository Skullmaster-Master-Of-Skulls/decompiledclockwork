using System;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary> Base class for OData parameter readers. </summary>
	// Token: 0x02000152 RID: 338
	public abstract class ODataParameterReader
	{
		/// <summary> Gets the current state of the reader. </summary>
		/// <returns> The current state of the reader. </returns>
		// Token: 0x1700022D RID: 557
		// (get) Token: 0x0600091A RID: 2330
		public abstract ODataParameterReaderState State { get; }

		/// <summary> Gets the name of the current parameter that is being read. </summary>
		/// <returns> The name of the current parameter that is being read. </returns>
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600091B RID: 2331
		public abstract string Name { get; }

		/// <summary> Gets the value of the current parameter that is being read. </summary>
		/// <returns> The value of the current parameter that is being read. </returns>
		/// <remarks>
		/// This property returns a primitive value, an ODataComplexValue or null when State is ODataParameterReaderState.Value.
		/// This property returns null when State is ODataParameterReaderState.Entry, ODataParameterReaderState.Feed or ODataParameterReaderState.Collection.
		/// </remarks>
		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600091C RID: 2332
		public abstract object Value { get; }

		/// <summary> Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection value when the state is ODataParameterReaderState.Collection. </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection value when the state is ODataParameterReaderState.Collection.</returns>
		/// <remarks>
		/// When the state is ODataParameterReaderState.Collection, the Name property of the <see cref="T:Microsoft.Data.OData.ODataParameterReader" /> returns the name of the parameter
		/// and the Value property of the <see cref="T:Microsoft.Data.OData.ODataParameterReader" /> returns null. Calling this method in any other state will cause an ODataException to be thrown.
		/// </remarks>
		// Token: 0x0600091D RID: 2333
		public abstract ODataCollectionReader CreateCollectionReader();

		/// <summary> Reads the next parameter from the message payload. </summary>
		/// <returns>true if more items were read; otherwise false.</returns>
		// Token: 0x0600091E RID: 2334
		public abstract bool Read();

		/// <summary> Asynchronously reads the next item from the message payload. </summary>
		/// <returns>A task that when completed indicates whether more items were read.</returns>
		// Token: 0x0600091F RID: 2335
		public abstract Task<bool> ReadAsync();
	}
}
