using System;

namespace System.Web.ModelBinding
{
	/// <summary>Enumerates model-binding behavior options.</summary>
	// Token: 0x0200062D RID: 1581
	public enum BindingBehavior
	{
		/// <summary>The property should be model bound if a value is available from the value provider.</summary>
		// Token: 0x04002A50 RID: 10832
		Optional,
		/// <summary>The property should be excluded from model binding.</summary>
		// Token: 0x04002A51 RID: 10833
		Never,
		/// <summary>The property is required for model binding.</summary>
		// Token: 0x04002A52 RID: 10834
		Required
	}
}
