using System;
using System.Collections.Generic;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation
{
	/// <summary>Provides a list of validators for a model.</summary>
	// Token: 0x0200018A RID: 394
	public abstract class ModelValidatorProvider
	{
		/// <summary>Gets a list of validators associated with this <see cref="T:System.Web.Http.Validation.ModelValidatorProvider" />.</summary>
		/// <returns>The list of validators.</returns>
		/// <param name="metadata">The metadata.</param>
		/// <param name="validatorProviders">The validator providers.</param>
		// Token: 0x06000A2A RID: 2602
		public abstract IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders);
	}
}
