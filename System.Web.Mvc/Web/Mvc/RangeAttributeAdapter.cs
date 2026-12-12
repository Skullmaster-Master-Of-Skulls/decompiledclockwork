using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace System.Web.Mvc
{
	/// <summary>Provides an adapter for the <see cref="T:System.ComponentModel.DataAnnotations.RangeAttribute" /> attribute.</summary>
	// Token: 0x02000114 RID: 276
	public class RangeAttributeAdapter : DataAnnotationsModelValidator<RangeAttribute>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DataAnnotations.RangeAttribute" /> class.</summary>
		/// <param name="metadata">The model metadata.</param>
		/// <param name="context">The controller context.</param>
		/// <param name="attribute">The range attribute.</param>
		// Token: 0x06000758 RID: 1880 RVA: 0x00013C6A File Offset: 0x00011E6A
		public RangeAttributeAdapter(ModelMetadata metadata, ControllerContext context, RangeAttribute attribute)
			: base(metadata, context, attribute)
		{
		}

		/// <summary>Gets a list of client validation rules for a range check.</summary>
		/// <returns>A list of client validation rules for a range check.</returns>
		// Token: 0x06000759 RID: 1881 RVA: 0x00013C78 File Offset: 0x00011E78
		public override IEnumerable<ModelClientValidationRule> GetClientValidationRules()
		{
			string errorMessage = base.ErrorMessage;
			return new ModelClientValidationRangeRule[]
			{
				new ModelClientValidationRangeRule(errorMessage, base.Attribute.Minimum, base.Attribute.Maximum)
			};
		}
	}
}
