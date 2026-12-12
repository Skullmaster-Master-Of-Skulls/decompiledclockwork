using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// An enumeration representing the result of a scan operation through 
	/// the batch reader stream's buffer.
	/// </summary>
	// Token: 0x020001D9 RID: 473
	internal enum ODataBatchReaderStreamScanResult
	{
		/// <summary>No match with the requested boundary was found (not even a partial one).</summary>
		// Token: 0x04000505 RID: 1285
		NoMatch,
		/// <summary>A partial match with the requested boundary was found.</summary>
		// Token: 0x04000506 RID: 1286
		PartialMatch,
		/// <summary>A complete match with the requested boundary was found.</summary>
		/// <remarks>
		/// This is only returned if we could also check whether the boundary is an end
		/// boundary or not; otherwise a partial match is returned.
		/// </remarks>
		// Token: 0x04000507 RID: 1287
		Match
	}
}
