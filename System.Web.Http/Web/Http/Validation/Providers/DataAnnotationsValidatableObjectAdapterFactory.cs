using System;
using System.Collections.Generic;

namespace System.Web.Http.Validation.Providers
{
	/// <summary>Provides a factory for validators that are based on <see cref="T:System.ComponentModel.DataAnnotations.IValidatableObject" />.</summary>
	// Token: 0x0200018D RID: 397
	// (Invoke) Token: 0x06000A37 RID: 2615
	public delegate ModelValidator DataAnnotationsValidatableObjectAdapterFactory(IEnumerable<ModelValidatorProvider> validatorProviders);
}
