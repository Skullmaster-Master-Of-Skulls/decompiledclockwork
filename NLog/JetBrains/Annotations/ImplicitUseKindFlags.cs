using System;

namespace JetBrains.Annotations
{
	// Token: 0x0200000D RID: 13
	[Flags]
	internal enum ImplicitUseKindFlags
	{
		// Token: 0x0400000C RID: 12
		Default = 7,
		/// <summary>Only entity marked with attribute considered used</summary>
		// Token: 0x0400000D RID: 13
		Access = 1,
		/// <summary>Indicates implicit assignment to a member</summary>
		// Token: 0x0400000E RID: 14
		Assign = 2,
		/// <summary>
		/// Indicates implicit instantiation of a type with fixed constructor signature.
		/// That means any unused constructor parameters won't be reported as such.
		/// </summary>
		// Token: 0x0400000F RID: 15
		InstantiatedWithFixedConstructorSignature = 4,
		/// <summary>Indicates implicit instantiation of a type</summary>
		// Token: 0x04000010 RID: 16
		InstantiatedNoFixedConstructorSignature = 8
	}
}
