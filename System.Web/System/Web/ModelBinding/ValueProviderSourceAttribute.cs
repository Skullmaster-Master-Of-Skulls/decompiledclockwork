using System;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a base class for value-provider attributes that can be used in method parameters to specify the source of values for model binding, such as <see cref="T:System.Web.ModelBinding.FormAttribute" />, <see cref="T:System.Web.ModelBinding.QueryStringAttribute" />, and <see cref="T:System.Web.ModelBinding.ViewStateAttribute" />.</summary>
	// Token: 0x0200066E RID: 1646
	public abstract class ValueProviderSourceAttribute : Attribute, IValueProviderSource, IModelNameProvider
	{
		/// <summary>Returns the value provider.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <returns>The value provider.</returns>
		// Token: 0x06005057 RID: 20567
		public abstract IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext);

		/// <summary>When implemented in a derived class, returns the name of the model. The default is <see langword="null" />.</summary>
		/// <returns>The name of the model.</returns>
		// Token: 0x06005058 RID: 20568 RVA: 0x0000298D File Offset: 0x00000B8D
		public virtual string GetModelName()
		{
			return null;
		}
	}
}
