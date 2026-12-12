using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.Mvc
{
	/// <summary>Provides an empty validation provider for models that do not require a validator.</summary>
	// Token: 0x02000145 RID: 325
	public class EmptyModelValidatorProvider : ModelValidatorProvider
	{
		/// <summary>Gets the empty model validator.</summary>
		/// <returns>The empty model validator.</returns>
		/// <param name="metadata">The metadata.</param>
		/// <param name="context">The context.</param>
		// Token: 0x0600086B RID: 2155 RVA: 0x0001747D File Offset: 0x0001567D
		public override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, ControllerContext context)
		{
			return Enumerable.Empty<ModelValidator>();
		}
	}
}
