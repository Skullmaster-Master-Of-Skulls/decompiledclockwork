using System;

namespace Hangfire.Annotations
{
	// Token: 0x0200009C RID: 156
	[Flags]
	public enum ImplicitUseKindFlags
	{
		// Token: 0x04000163 RID: 355
		Default = 7,
		/// <summary>Only entity marked with attribute considered used</summary>
		// Token: 0x04000164 RID: 356
		Access = 1,
		/// <summary>Indicates implicit assignment to a member</summary>
		// Token: 0x04000165 RID: 357
		Assign = 2,
		/// <summary>
		/// Indicates implicit instantiation of a type with fixed constructor signature.
		/// That means any unused constructor parameters won't be reported as such.
		/// </summary>
		// Token: 0x04000166 RID: 358
		InstantiatedWithFixedConstructorSignature = 4,
		/// <summary>Indicates implicit instantiation of a type</summary>
		// Token: 0x04000167 RID: 359
		InstantiatedNoFixedConstructorSignature = 8
	}
}
