using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Core.Metadata.Edm
{
	/// <summary>
	/// The enumeration defining the type semantics used to resolve function overloads.
	/// These flags are defined in the provider manifest per function definition.
	/// </summary>
	// Token: 0x02000521 RID: 1313
	[SuppressMessage("Microsoft.Naming", "CA1717:OnlyFlagsEnumsShouldHavePluralNames")]
	public enum ParameterTypeSemantics
	{
		/// <summary>
		/// Allow Implicit Conversion between given and formal argument types (default).
		/// </summary>
		// Token: 0x040012AD RID: 4781
		AllowImplicitConversion,
		/// <summary>
		/// Allow Type Promotion between given and formal argument types.
		/// </summary>
		// Token: 0x040012AE RID: 4782
		AllowImplicitPromotion,
		/// <summary>
		/// Use strict Equivalence only.
		/// </summary>
		// Token: 0x040012AF RID: 4783
		ExactMatchOnly
	}
}
