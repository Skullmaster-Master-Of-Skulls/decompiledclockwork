using System;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>Base class for OData collection writers.</summary>
	// Token: 0x02000197 RID: 407
	public abstract class ODataParameterWriter
	{
		/// <summary>Start writing a parameter payload.</summary>
		// Token: 0x06000C23 RID: 3107
		public abstract void WriteStart();

		/// <summary>Asynchronously start writing a parameter payload.</summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06000C24 RID: 3108
		public abstract Task WriteStartAsync();

		/// <summary>Start writing a value parameter.</summary>
		/// <param name="parameterName">The name of the parameter to write.</param>
		/// <param name="parameterValue">The value of the parameter to write.</param>
		// Token: 0x06000C25 RID: 3109
		public abstract void WriteValue(string parameterName, object parameterValue);

		/// <summary>Asynchronously start writing a value parameter.</summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		/// <param name="parameterName">The name of the parameter to write.</param>
		/// <param name="parameterValue">The value of the parameter to write.</param>
		// Token: 0x06000C26 RID: 3110
		public abstract Task WriteValueAsync(string parameterName, object parameterValue);

		/// <summary>Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write the value of a collection parameter.</summary>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" />.</returns>
		/// <param name="parameterName">The name of the collection parameter to write.</param>
		// Token: 0x06000C27 RID: 3111
		public abstract ODataCollectionWriter CreateCollectionWriter(string parameterName);

		/// <summary>Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write the value of a collection parameter.</summary>
		/// <returns>The asynchronously created <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" />.</returns>
		/// <param name="parameterName">The name of the collection parameter to write.</param>
		// Token: 0x06000C28 RID: 3112
		public abstract Task<ODataCollectionWriter> CreateCollectionWriterAsync(string parameterName);

		/// <summary>Finish writing a parameter payload.</summary>
		// Token: 0x06000C29 RID: 3113
		public abstract void WriteEnd();

		/// <summary>Asynchronously finish writing a parameter payload.</summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06000C2A RID: 3114
		public abstract Task WriteEndAsync();

		/// <summary>Flushes the write buffer to the underlying stream.</summary>
		// Token: 0x06000C2B RID: 3115
		public abstract void Flush();

		/// <summary>Asynchronously flushes the write buffer to the underlying stream.</summary>
		/// <returns>A task instance that represents the asynchronous operation.</returns>
		// Token: 0x06000C2C RID: 3116
		public abstract Task FlushAsync();
	}
}
