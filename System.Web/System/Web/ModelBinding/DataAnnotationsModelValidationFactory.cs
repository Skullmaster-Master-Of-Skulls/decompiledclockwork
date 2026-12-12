using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	/// <summary>Represents the method that creates a <see cref="T:System.Web.ModelBinding.DataAnnotationsModelValidatorProvider" /> instance.</summary>
	// Token: 0x02000646 RID: 1606
	// (Invoke) Token: 0x06004F67 RID: 20327
	public delegate ModelValidator DataAnnotationsModelValidationFactory(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute);
}
