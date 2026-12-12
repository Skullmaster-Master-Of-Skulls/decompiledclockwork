using System;

namespace System.ComponentModel
{
	/// <summary>Specifies values to indicate whether a property can be bound to a data element or another property.</summary>
	// Token: 0x02000519 RID: 1305
	public enum BindableSupport
	{
		/// <summary>The property is not bindable at design time.</summary>
		// Token: 0x0400290E RID: 10510
		No,
		/// <summary>The property is bindable at design time.</summary>
		// Token: 0x0400290F RID: 10511
		Yes,
		/// <summary>The property is set to the default.</summary>
		// Token: 0x04002910 RID: 10512
		Default
	}
}
