using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Indicating whether a property is required.
	/// </summary>
	// Token: 0x0200002F RID: 47
	public enum Required
	{
		/// <summary>
		/// The property is not required. The default state.
		/// </summary>
		// Token: 0x04000122 RID: 290
		Default,
		/// <summary>
		/// The property must be defined in JSON but can be a null value.
		/// </summary>
		// Token: 0x04000123 RID: 291
		AllowNull,
		/// <summary>
		/// The property must be defined in JSON and cannot be a null value.
		/// </summary>
		// Token: 0x04000124 RID: 292
		Always,
		/// <summary>
		/// The property is not required but it cannot be a null value.
		/// </summary>
		// Token: 0x04000125 RID: 293
		DisallowNull
	}
}
