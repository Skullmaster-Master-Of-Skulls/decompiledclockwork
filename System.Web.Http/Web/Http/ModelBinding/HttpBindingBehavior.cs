using System;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Enumerates the behavior of the HTTP binding.</summary>
	// Token: 0x0200013D RID: 317
	public enum HttpBindingBehavior
	{
		/// <summary>The optional binding behavior</summary>
		// Token: 0x0400024A RID: 586
		Optional,
		/// <summary>Never use HTTP binding.</summary>
		// Token: 0x0400024B RID: 587
		Never,
		/// <summary>HTTP binding is required.</summary>
		// Token: 0x0400024C RID: 588
		Required
	}
}
