using System;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary> Represents the behavior of readers when reading property with null value. </summary>
	// Token: 0x020001CD RID: 461
	public enum ODataNullValueBehaviorKind
	{
		/// <summary>
		/// The default behavior - this means validate the null value against the declared type
		/// and then report the null value.
		/// </summary>
		// Token: 0x040004BB RID: 1211
		Default,
		/// <summary>
		/// This means to not report the value and not validate it against the model.
		/// </summary>
		/// <remarks>
		/// This setting can be used to correctly work with clients that send null values
		/// for uninitialized properties in requests instead of omitting them altogether.
		/// </remarks>
		// Token: 0x040004BC RID: 1212
		IgnoreValue,
		/// <summary>
		/// This means to report the value, but not validate it against the model.
		/// </summary>
		// Token: 0x040004BD RID: 1213
		DisableValidation
	}
}
