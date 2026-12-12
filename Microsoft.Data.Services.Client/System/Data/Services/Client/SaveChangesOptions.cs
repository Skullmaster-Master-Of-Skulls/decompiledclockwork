using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// options when saving changes
	/// </summary>
	// Token: 0x0200011E RID: 286
	[Flags]
	public enum SaveChangesOptions
	{
		/// <summary>default option, using multiple requests to the server stopping on the first failure</summary>
		// Token: 0x04000583 RID: 1411
		None = 0,
		/// <summary>save the changes in a single changeset in a batch request.</summary>
		// Token: 0x04000584 RID: 1412
		Batch = 1,
		/// <summary>save all the changes using multiple requests</summary>
		// Token: 0x04000585 RID: 1413
		ContinueOnError = 2,
		/// <summary>Use replace semantics when doing update.</summary>
		// Token: 0x04000586 RID: 1414
		ReplaceOnUpdate = 4,
		/// <summary>Use PATCH verb when doing update (retains the merge semantics).</summary>
		// Token: 0x04000587 RID: 1415
		PatchOnUpdate = 8,
		/// <summary>save each change independently in a batch request.</summary>
		// Token: 0x04000588 RID: 1416
		BatchWithIndependentOperations = 16
	}
}
