using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the sensitivity of an item.
	/// </summary>
	// Token: 0x0200023E RID: 574
	public enum Sensitivity
	{
		/// <summary>
		/// The item has a normal sensitivity.
		/// </summary>
		// Token: 0x04000FF3 RID: 4083
		Normal,
		/// <summary>
		/// The item is personal.
		/// </summary>
		// Token: 0x04000FF4 RID: 4084
		Personal,
		/// <summary>
		/// The item is private.
		/// </summary>
		// Token: 0x04000FF5 RID: 4085
		Private,
		/// <summary>
		/// The item is confidential.
		/// </summary>
		// Token: 0x04000FF6 RID: 4086
		Confidential
	}
}
