using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the hold action.
	/// </summary>
	// Token: 0x0200020E RID: 526
	public enum HoldAction
	{
		/// <summary>
		/// Create new hold
		/// </summary>
		// Token: 0x04000E42 RID: 3650
		Create,
		/// <summary>
		/// Update query associated with a hold
		/// </summary>
		// Token: 0x04000E43 RID: 3651
		Update,
		/// <summary>
		/// Release the hold
		/// </summary>
		// Token: 0x04000E44 RID: 3652
		Remove
	}
}
