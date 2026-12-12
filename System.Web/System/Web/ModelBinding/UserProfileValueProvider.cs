using System;

namespace System.Web.ModelBinding
{
	/// <summary>Represents a value provider for user profiles.</summary>
	// Token: 0x02000690 RID: 1680
	public sealed class UserProfileValueProvider : SimpleValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.UserProfileValueProvider" /> class.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		// Token: 0x0600511A RID: 20762 RVA: 0x00116CE6 File Offset: 0x00114EE6
		public UserProfileValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
			: base(modelBindingExecutionContext)
		{
		}

		// Token: 0x0600511B RID: 20763 RVA: 0x00117424 File Offset: 0x00115624
		protected override object FetchValue(string key)
		{
			return base.ModelBindingExecutionContext.HttpContext.Profile;
		}
	}
}
