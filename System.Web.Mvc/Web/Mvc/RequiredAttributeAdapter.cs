using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace System.Web.Mvc
{
	/// <summary>Provides an adapter for the <see cref="T:System.Runtime.CompilerServices.RequiredAttributeAttribute" /> attribute.</summary>
	// Token: 0x02000116 RID: 278
	public class RequiredAttributeAdapter : DataAnnotationsModelValidator<RequiredAttribute>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.RequiredAttributeAttribute" /> class.</summary>
		/// <param name="metadata">The model metadata.</param>
		/// <param name="context">The controller context.</param>
		/// <param name="attribute">The required attribute.</param>
		// Token: 0x0600075C RID: 1884 RVA: 0x00013CEE File Offset: 0x00011EEE
		public RequiredAttributeAdapter(ModelMetadata metadata, ControllerContext context, RequiredAttribute attribute)
			: base(metadata, context, attribute)
		{
		}

		/// <summary>Gets a list of required-value client validation rules.</summary>
		/// <returns>A list of required-value client validation rules.</returns>
		// Token: 0x0600075D RID: 1885 RVA: 0x00013CFC File Offset: 0x00011EFC
		public override IEnumerable<ModelClientValidationRule> GetClientValidationRules()
		{
			return new ModelClientValidationRequiredRule[]
			{
				new ModelClientValidationRequiredRule(base.ErrorMessage)
			};
		}
	}
}
