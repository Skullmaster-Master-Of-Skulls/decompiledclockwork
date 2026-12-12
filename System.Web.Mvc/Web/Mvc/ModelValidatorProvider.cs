using System;
using System.Collections.Generic;

namespace System.Web.Mvc
{
	/// <summary>Provides a list of validators for a model.</summary>
	// Token: 0x020000E1 RID: 225
	public abstract class ModelValidatorProvider
	{
		/// <summary>Gets a list of validators.</summary>
		/// <returns>A list of validators.</returns>
		/// <param name="metadata">The metadata.</param>
		/// <param name="context">The context.</param>
		// Token: 0x060005D1 RID: 1489
		public abstract IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, ControllerContext context);
	}
}
