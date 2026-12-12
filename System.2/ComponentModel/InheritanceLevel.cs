using System;

namespace System.ComponentModel
{
	/// <summary>Defines identifiers for types of inheritance levels.</summary>
	// Token: 0x020005BC RID: 1468
	public enum InheritanceLevel
	{
		/// <summary>The object is inherited.</summary>
		// Token: 0x04002AAA RID: 10922
		Inherited = 1,
		/// <summary>The object is inherited, but has read-only access.</summary>
		// Token: 0x04002AAB RID: 10923
		InheritedReadOnly,
		/// <summary>The object is not inherited.</summary>
		// Token: 0x04002AAC RID: 10924
		NotInherited
	}
}
