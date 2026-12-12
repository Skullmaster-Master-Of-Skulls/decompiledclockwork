using System;

namespace System.Web.ModelBinding
{
	/// <summary>Provides an attribute that specifies that a property is required for model binding.</summary>
	// Token: 0x02000630 RID: 1584
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public sealed class BindRequiredAttribute : BindingBehaviorAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.BindRequiredAttribute" /> class.</summary>
		// Token: 0x06004EDC RID: 20188 RVA: 0x00112314 File Offset: 0x00110514
		public BindRequiredAttribute()
			: base(BindingBehavior.Required)
		{
		}
	}
}
