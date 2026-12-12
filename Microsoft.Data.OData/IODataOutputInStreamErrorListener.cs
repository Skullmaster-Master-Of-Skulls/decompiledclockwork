using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// An interface that allows the implementations of the writers to get notified if an in-stream error is to be written.
	/// </summary>
	// Token: 0x02000186 RID: 390
	internal interface IODataOutputInStreamErrorListener
	{
		/// <summary>
		/// This method notifies the listener, that an in-stream error is to be written.
		/// </summary>
		/// <remarks>
		/// This listener can choose to fail, if the currently written payload doesn't support in-stream error at this position.
		/// If the listener returns, the writer should not allow any more writing, since the in-stream error is the last thing in the payload.
		/// </remarks>
		// Token: 0x06000AF8 RID: 2808
		void OnInStreamError();
	}
}
