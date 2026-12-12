using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines how conflict resolutions are handled in update operations.
	/// </summary>
	// Token: 0x020001EF RID: 495
	public enum ConflictResolutionMode
	{
		/// <summary>
		/// Local property changes are discarded.
		/// </summary>
		// Token: 0x04000D65 RID: 3429
		NeverOverwrite,
		/// <summary>
		/// Local property changes are applied to the server unless the server-side copy is more recent than the local copy.
		/// </summary>
		// Token: 0x04000D66 RID: 3430
		AutoResolve,
		/// <summary>
		/// Local property changes overwrite server-side changes. 
		/// </summary>
		// Token: 0x04000D67 RID: 3431
		AlwaysOverwrite
	}
}
