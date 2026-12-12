using System;

namespace Microsoft.Data.OData
{
	/// <summary>Enumeration with all the states the batch reader can be in.</summary>
	// Token: 0x020001DC RID: 476
	public enum ODataBatchReaderState
	{
		/// <summary>The state the batch reader is in after having been created.</summary>
		// Token: 0x04000518 RID: 1304
		Initial,
		/// <summary>The batch reader detected an operation.</summary>
		/// <remarks>In this state the start boundary, the request/response line 
		/// and the operation headers have already been read.</remarks>
		// Token: 0x04000519 RID: 1305
		Operation,
		/// <summary>The batch reader detected the start of a change set.</summary>
		/// <remarks>In this state the start boundary and the change set 
		/// headers have already been read.</remarks>
		// Token: 0x0400051A RID: 1306
		ChangesetStart,
		/// <summary>The batch reader completed reading a change set.</summary>
		// Token: 0x0400051B RID: 1307
		ChangesetEnd,
		/// <summary>The batch reader completed reading the batch payload.</summary>
		/// <remarks>The batch reader cannot be used in this state anymore.</remarks>
		// Token: 0x0400051C RID: 1308
		Completed,
		/// <summary>The batch reader encountered an error reading the batch payload.</summary>
		/// <remarks>The batch reader cannot be used in this state anymore.</remarks>
		// Token: 0x0400051D RID: 1309
		Exception
	}
}
