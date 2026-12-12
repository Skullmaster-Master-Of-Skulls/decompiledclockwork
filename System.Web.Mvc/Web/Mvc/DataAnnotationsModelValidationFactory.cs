using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.Mvc
{
	/// <summary>Represents the method that creates a <see cref="T:System.Web.Mvc.DataAnnotationsModelValidatorProvider" /> instance.</summary>
	// Token: 0x02000142 RID: 322
	// (Invoke) Token: 0x06000840 RID: 2112
	public delegate ModelValidator DataAnnotationsModelValidationFactory(ModelMetadata metadata, ControllerContext context, ValidationAttribute attribute);
}
