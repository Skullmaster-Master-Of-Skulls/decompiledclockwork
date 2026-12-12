using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// An interface that allows the creator of a reader/writer to listen for status changes of the created reader/writer.
	/// </summary>
	// Token: 0x02000153 RID: 339
	internal interface IODataReaderWriterListener
	{
		/// <summary>
		/// This method notifies the implementer of this interface that the created reader is in Exception state.
		/// </summary>
		// Token: 0x06000921 RID: 2337
		void OnException();

		/// <summary>
		/// This method notifies the implementer of this interface that the created reader is in Completed state.
		/// </summary>
		// Token: 0x06000922 RID: 2338
		void OnCompleted();
	}
}
