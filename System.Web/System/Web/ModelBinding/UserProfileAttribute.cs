using System;

namespace System.Web.ModelBinding
{
	/// <summary>Represents an attribute that specifies that values for model binding are provided by a user profile.</summary>
	// Token: 0x0200068F RID: 1679
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class UserProfileAttribute : Attribute, IValueProviderSource
	{
		/// <summary>Gets the value provider.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <returns>A new instance of the <see cref="T:System.Web.ModelBinding.UserProfileValueProvider" /> class.</returns>
		// Token: 0x06005118 RID: 20760 RVA: 0x0011740E File Offset: 0x0011560E
		public IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new UserProfileValueProvider(modelBindingExecutionContext);
		}
	}
}
