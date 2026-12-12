using System;

namespace System.Web.ModelBinding
{
	/// <summary>Represents a factory for validators that are based on the <see cref="T:System.ComponentModel.DataAnnotations.IValidatableObject" /> interface.</summary>
	// Token: 0x02000647 RID: 1607
	// (Invoke) Token: 0x06004F6B RID: 20331
	public delegate ModelValidator DataAnnotationsValidatableObjectAdapterFactory(ModelMetadata metadata, ModelBindingExecutionContext context);
}
