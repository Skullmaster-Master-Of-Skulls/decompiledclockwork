using System;

namespace System.Web.ModelBinding
{
	/// <summary>Provides an attribute that specifies that model binding should exclude a property.</summary>
	// Token: 0x0200062F RID: 1583
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public sealed class BindNeverAttribute : BindingBehaviorAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.BindNeverAttribute" /> class.</summary>
		// Token: 0x06004EDB RID: 20187 RVA: 0x0011230B File Offset: 0x0011050B
		public BindNeverAttribute()
			: base(BindingBehavior.Never)
		{
		}
	}
}
