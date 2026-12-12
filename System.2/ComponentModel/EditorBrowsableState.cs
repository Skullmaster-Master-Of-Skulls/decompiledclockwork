using System;

namespace System.ComponentModel
{
	/// <summary>Specifies the browsable state of a property or method from within an editor.</summary>
	// Token: 0x0200054B RID: 1355
	[global::__DynamicallyInvokable]
	public enum EditorBrowsableState
	{
		/// <summary>The property or method is always browsable from within an editor.</summary>
		// Token: 0x0400298C RID: 10636
		[global::__DynamicallyInvokable]
		Always,
		/// <summary>The property or method is never browsable from within an editor.</summary>
		// Token: 0x0400298D RID: 10637
		[global::__DynamicallyInvokable]
		Never,
		/// <summary>The property or method is a feature that only advanced users should see. An editor can either show or hide such properties.</summary>
		// Token: 0x0400298E RID: 10638
		[global::__DynamicallyInvokable]
		Advanced
	}
}
