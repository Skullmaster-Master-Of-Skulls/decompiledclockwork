using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a collection of model validators.</summary>
	// Token: 0x02000660 RID: 1632
	public abstract class ModelValidatorProvider
	{
		/// <summary>Gets a collection of validators for the model.</summary>
		/// <param name="metadata">The metadata.</param>
		/// <param name="context">The execution context.</param>
		/// <returns>The validators.</returns>
		// Token: 0x06005028 RID: 20520
		public abstract IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, ModelBindingExecutionContext context);
	}
}
