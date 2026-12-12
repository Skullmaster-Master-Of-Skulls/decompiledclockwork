using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace System.Web.Mvc
{
	/// <summary>Provides an adapter for the MinLengthAttribute attribute.</summary>
	// Token: 0x02000046 RID: 70
	public class MinLengthAttributeAdapter : DataAnnotationsModelValidator<MinLengthAttribute>
	{
		/// <summary>Initializes a new instance of the MinLenghtAttribute class.</summary>
		/// <param name="metadata">The model metadata.</param>
		/// <param name="context">The controller context.</param>
		/// <param name="attribute">The minimum length attribute.</param>
		// Token: 0x06000159 RID: 345 RVA: 0x0000661E File Offset: 0x0000481E
		public MinLengthAttributeAdapter(ModelMetadata metadata, ControllerContext context, MinLengthAttribute attribute)
			: base(metadata, context, attribute)
		{
		}

		/// <summary>Gets a list of client validation rules for the minimum length check.</summary>
		/// <returns>A list of client validation rules for a check.</returns>
		// Token: 0x0600015A RID: 346 RVA: 0x0000662C File Offset: 0x0000482C
		public override IEnumerable<ModelClientValidationRule> GetClientValidationRules()
		{
			return new ModelClientValidationMinLengthRule[]
			{
				new ModelClientValidationMinLengthRule(base.ErrorMessage, base.Attribute.Length)
			};
		}
	}
}
